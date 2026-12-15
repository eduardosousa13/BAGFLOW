using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AirportBaggageSimulator.Tests
{
    public sealed class FinalSceneVisualAcceptanceTests
    {
        [UnityTest]
        public IEnumerator SavedSceneRemainsReadableAndSelectableAtReferenceResolutions()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/MainSimulation.unity", LoadSceneMode.Single);
            var scene = SceneManager.GetSceneByPath("Assets/Scenes/MainSimulation.unity");
            var ui = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<BagflowUi>()).Single();
            var controller = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SimulationController>()).Single();
            string output = Path.GetFullPath("Temp/bagflow-visual-evidence");
            Directory.CreateDirectory(output);
            try
            {
                // Wait for the actual lifecycle rather than assuming a single editor tick is a game frame.
                var composition=controller.GetComponent<SimulationComposition>();
                double bootDeadline=EditorApplication.timeSinceStartup+5;
                while(composition.Engine==null && EditorApplication.timeSinceStartup<bootDeadline) {
                    EditorApplication.QueuePlayerLoopUpdate();yield return null;
                }
                Assert.IsNotNull(composition.Engine,"The real Start did not compose within five seconds.");
                ui.Controls.ApplyPreset(3);
                ui.Controls.Fields.BaggageCount.text = "60";
                ui.Controls.ClickStart();
                Assert.IsTrue(ui.Controls.IsRunning, ui.Controls.ErrorText);
                bool blocked = false;
                for (int i = 0; i < 1200 && ui.Controls.IsRunning; i++)
                {
                    controller.Advance(.1);
                    if (ui.World.Belt.IsBlocked && ui.World.GetComponentsInChildren<BaggageSpriteView>().Any(b => b.IsHeavy))
                    { blocked = true; break; }
                }
                Assert.IsTrue(blocked, "Expected a seeded blockage with a visible heavy bag.");
                ui.Controls.ClickPauseResume();
                Assert.AreEqual("EM PAUSA", ui.Dashboard.Status);
                var heavy = ui.World.GetComponentsInChildren<BaggageSpriteView>().First(b => b.IsHeavy);
                ui.World.SelectBag(heavy.BagId);
                StringAssert.Contains("PESO ELEVADO", ui.World.Details.Content);
                foreach (var size in new[] { new Vector2Int(1920,1080), new Vector2Int(1366,768) })
                {
                    PlayModeWindow.SetCustomRenderingResolution((uint)size.x,(uint)size.y,"BAGFLOW verification");
                    double deadline=EditorApplication.timeSinceStartup+5;
                    while((Screen.width!=size.x || Screen.height!=size.y) && EditorApplication.timeSinceStartup<deadline) { EditorApplication.QueuePlayerLoopUpdate(); yield return null; }
                    Canvas.ForceUpdateCanvases();
                    Assert.AreEqual(size.x, Screen.width);
                    Assert.AreEqual(size.y, Screen.height);
                    foreach (var button in ui.Controls.GetComponentsInChildren<Button>())
                        AssertOnScreen(button.GetComponent<RectTransform>());
                    foreach (var field in ui.Controls.GetComponentsInChildren<InputField>())
                        AssertOnScreen(field.GetComponent<RectTransform>());
                    Assert.AreEqual(heavy.BagId,ui.World.SelectedBagId);
                    Assert.IsTrue(heavy.IsSelected);
                    yield return Capture(Path.Combine(output,"main-"+size.x+"x"+size.y+".png"));
                    ui.Controls.ToggleAdvanced();
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    foreach (var field in ui.transform.Find("AdvancedPanel/Card").GetComponentsInChildren<InputField>())
                        AssertOnScreen(field.GetComponent<RectTransform>());
                    yield return Capture(Path.Combine(output,"advanced-"+size.x+"x"+size.y+".png"));
                    ui.Controls.ToggleAdvanced();
                }
                // A second view demonstrates a developed FIFO queue and both the main/secondary metrics.
                ui.Controls.ApplyPreset(0);
                ui.Controls.ClickStart();
                while(composition.Engine.GetSnapshot().SimulationTimeSeconds<200)controller.Advance(.1);
                ui.Controls.ClickPauseResume();
                Assert.Greater(composition.Engine.GetSnapshot().Metrics.QueueLength,0);
                Assert.Greater(composition.Engine.GetSnapshot().Metrics.Completed,0);
                var selected=ui.World.GetComponentsInChildren<BaggageSpriteView>().First();
                ui.World.SelectBag(selected.BagId);
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1366,768)}) {
                    PlayModeWindow.SetCustomRenderingResolution((uint)size.x,(uint)size.y,"BAGFLOW verification");
                    double deadline=EditorApplication.timeSinceStartup+5;
                    while((Screen.width!=size.x || Screen.height!=size.y) && EditorApplication.timeSinceStartup<deadline)yield return null;
                    Assert.AreEqual(size.x,Screen.width);Assert.AreEqual(size.y,Screen.height);
                    Canvas.ForceUpdateCanvases();
                    yield return Capture(Path.Combine(output,"queue-"+size.x+"x"+size.y+".png"));
                }
            }
            finally
            {
                PlayModeWindow.SetCustomRenderingResolution(1920,1080,"BAGFLOW verification");
                foreach (var root in scene.GetRootGameObjects()) Object.DestroyImmediate(root);
            }
        }

        private static IEnumerator Capture(string path)
        {
            if(File.Exists(path))File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            double deadline=EditorApplication.timeSinceStartup+5;
            while(!File.Exists(path) && EditorApplication.timeSinceStartup<deadline) { EditorApplication.QueuePlayerLoopUpdate();yield return null; }
            Assert.IsTrue(File.Exists(path),"Screenshot did not finish: "+path);
        }

        private static void AssertOnScreen(RectTransform rect)
        {
            var corners = new Vector3[4]; rect.GetWorldCorners(corners);
            foreach (var corner in corners)
            {
                var p = RectTransformUtility.WorldToScreenPoint(null,corner);
                Assert.That(p.x,Is.InRange(-1f,Screen.width+1f),rect.name+" horizontal bounds");
                Assert.That(p.y,Is.InRange(-1f,Screen.height+1f),rect.name+" vertical bounds");
            }
        }
    }
}
