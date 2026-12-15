using System;
using UnityEditor;
using UnityEngine;

namespace AirportBaggageSimulator.EditorTools
{
    /// <summary>Persists the same upgrade used by old prefabs at runtime, preserving existing file IDs
    /// and the main scene's serialized composition references. Runs once when the old prefab is found.</summary>
    [InitializeOnLoad]
    public static class VisualAssetsUpgrade
    {
        static VisualAssetsUpgrade() { EditorApplication.delayCall += UpgradeIfNeeded; }
        private static void UpgradeIfNeeded()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += UpgradeIfNeeded; return; }
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(BagflowUiBuilder.UiPrefabPath);
            if(prefab!=null && (prefab.transform.Find("IndustrialLayoutV1")==null || prefab.transform.Find("IndustrialPaletteV2")==null)) Upgrade();
        }
        [MenuItem("BAGFLOW/Visual/Upgrade saved visual assets")]
        public static void Upgrade()
        {
            var rounded=AssetDatabase.LoadAssetAtPath<Sprite>(BagflowUiBuilder.RoundedPath);
            var circle=AssetDatabase.LoadAssetAtPath<Sprite>(BagflowUiBuilder.CirclePath);
            if(rounded==null || circle==null) throw new InvalidOperationException("Saved UI sprites are missing; run BAGFLOW/M4/Build Prefabs and VisualSandbox first.");
            UiTheme.Rounded=rounded; UiTheme.Circle=circle;
            UpgradePrefab(BagflowUiBuilder.BagPrefabPath,root=>root.GetComponent<BaggageSpriteView>().PrepareAppearance());
            UpgradePrefab(BagflowUiBuilder.UiPrefabPath,root=>{ var ui=root.GetComponent<BagflowUi>();IndustrialLayout.Apply(ui);ui.Dashboard.Render(null); });
            AssetDatabase.SaveAssets();
            Debug.Log("BAGFLOW: visual assets upgraded; existing scene bindings preserved.");
        }
        public static void UpgradeBatch()
        {
            try { Upgrade(); EditorApplication.Exit(0); }
            catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
        private static void UpgradePrefab(string path,Action<GameObject> update)
        {
            var root=PrefabUtility.LoadPrefabContents(path);
            try { update(root); PrefabUtility.SaveAsPrefabAsset(root,path); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}
