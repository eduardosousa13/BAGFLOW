using System;
using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AirportBaggageSimulator.EditorTools
{
    /// <summary>Explicit two-phase verification through Unity's Test Runner API. Never starts on project open.</summary>
    [InitializeOnLoad]
    public static class EditorVerificationRunner
    {
        private const string ActiveKey="BAGFLOW.Verification.Active";
        private const string PhaseKey="BAGFLOW.Verification.Phase";
        private const string PassKey="BAGFLOW.Verification.Passed";
        private const string FailKey="BAGFLOW.Verification.Failed";
        private const string Request="Temp/bagflow-verification.request";
        private const string Status="Temp/bagflow-verification-status.json";
        private static TestRunnerApi api;
        private static double nextPoll;
        private static EditorWindow gameWindow;
        static EditorVerificationRunner()
        {
            api=ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new ResultsCallback());
            EditorApplication.update += Poll;
        }
        private static void Poll()
        {
            if(SessionState.GetBool(ActiveKey,false) && EditorApplication.isPlaying) {
                if(gameWindow==null) gameWindow=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
                gameWindow.Repaint();EditorApplication.QueuePlayerLoopUpdate();
            }
            if(EditorApplication.timeSinceStartup<nextPoll)return;
            nextPoll=EditorApplication.timeSinceStartup+1;
            if(!File.Exists(Request))return;
            string action=File.ReadAllText(Request).Trim();
            if(action=="inspect") { File.Delete(Request);WriteStatus("inspected",0,0);return; }
            if(action=="refresh" || action=="refresh_play") { File.WriteAllText(Request,action=="refresh"?"run":"play_only");AssetDatabase.Refresh();nextPoll=EditorApplication.timeSinceStartup+3;return; }
            if(action!="run" && action!="play" && action!="play_only") { File.Delete(Request);return; }
            if(EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(EditorUtility.scriptCompilationFailed) { File.Delete(Request);WriteStatus("compilation_failed",0,1);return; }
            File.Delete(Request);
            if(action=="play")Begin(TestMode.PlayMode);else if(action=="play_only")RunPlayOnly();else Run();
        }
        [MenuItem("BAGFLOW/Validation/Run complete EditMode and PlayMode verification")]
        public static void Run()
        {
            if(SessionState.GetBool(ActiveKey,false))return;
            SessionState.SetInt(PassKey,0);SessionState.SetInt(FailKey,0);
            Begin(TestMode.EditMode);
        }
        [MenuItem("BAGFLOW/Validation/Run PlayMode verification only")]
        public static void RunPlayOnly()
        {
            if(SessionState.GetBool(ActiveKey,false))return;
            SessionState.SetInt(PassKey,0);SessionState.SetInt(FailKey,0);Begin(TestMode.PlayMode);
        }
        private static void Begin(TestMode mode)
        {
            SessionState.SetBool(ActiveKey,true);SessionState.SetString(PhaseKey,mode==TestMode.EditMode?"edit":"play");
            EditorSettings.enterPlayModeOptionsEnabled=false;
            // Native player updates must continue while reading results in another application.
            PlayerSettings.runInBackground=true;
            gameWindow=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
            gameWindow.Show();gameWindow.Focus();
            PlayModeWindow.SetCustomRenderingResolution(1920,1080,"BAGFLOW verification");
            WriteStatus("running_"+SessionState.GetString(PhaseKey,"edit"),0,0);
            var names=mode==TestMode.PlayMode?new[]{"BAGFLOW.PlayModeTests"}:new[]{
                "BAGFLOW.EditModeTests","BAGFLOW.SimulationTests","BAGFLOW.ExportTests",
                "BAGFLOW.PresentationTests","BAGFLOW.RealIntegrationTests","BAGFLOW.FinalIntegrationTests"};
            try { api.Execute(new ExecutionSettings(new Filter { testMode=mode,assemblyNames=names })); }
            catch(Exception e) { SessionState.SetBool(ActiveKey,false);WriteStatus("failed_to_start",0,1);Debug.LogException(e); }
        }
        private static void WriteStatus(string state,int passed,int failed)
        {
            File.WriteAllText(Status,JsonUtility.ToJson(new Report { state=state,passed=passed,failed=failed,
                playing=EditorApplication.isPlaying,compiling=EditorApplication.isCompiling,updating=EditorApplication.isUpdating,
                scene=SceneManager.GetActiveScene().path,utc=DateTime.UtcNow.ToString("o") },true));
        }
        [Serializable] private sealed class Report { public string state,scene,utc;public int passed,failed;public bool playing,compiling,updating; }
        private sealed class ResultsCallback : ICallbacks
        {
            public void RunStarted(ITestAdaptor tests) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }
            public void RunFinished(ITestResultAdaptor result)
            {
                if(!SessionState.GetBool(ActiveKey,false))return;
                string phase=SessionState.GetString(PhaseKey,"edit");
                TestRunnerApi.SaveResultToFile(result,"Temp/bagflow-"+(phase=="edit"?"editor":"play")+"-verification.xml");
                int passed=SessionState.GetInt(PassKey,0)+result.PassCount;
                int failed=SessionState.GetInt(FailKey,0)+result.FailCount+(result.PassCount+result.FailCount==0?1:0);
                SessionState.SetInt(PassKey,passed);SessionState.SetInt(FailKey,failed);
                SessionState.SetBool(ActiveKey,false);
                if(phase=="edit") {
                    WriteStatus("waiting_play",passed,failed);File.WriteAllText(Request,"play");nextPoll=EditorApplication.timeSinceStartup+3;
                } else WriteStatus("finished",passed,failed);
                Debug.Log("BAGFLOW verification "+phase+": passed="+result.PassCount+" failed="+result.FailCount+" cumulative="+passed+"/"+(passed+failed));
            }
        }
    }
}
