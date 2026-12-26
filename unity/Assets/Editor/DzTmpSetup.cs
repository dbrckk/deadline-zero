using System.IO;
using UnityEditor;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    public static class DzTmpSetup
    {
        private const string SettingsAssetPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        public static void EnsureTmpEssentials()
        {
            if (File.Exists(SettingsAssetPath) || AssetDatabase.FindAssets("t:TMP_Settings").Length > 0)
            {
                return;
            }
            string packageRoot = ResolveUguiPackageRoot();
            if (!string.IsNullOrEmpty(packageRoot))
            {
                string candidate = Path.Combine(packageRoot, "Package Resources", "TMP Essential Resources.unitypackage");
                if (File.Exists(candidate))
                {
                    AssetDatabase.ImportPackage(candidate, false);
                    AssetDatabase.Refresh();
                    Debug.Log("DZ_TMP_IMPORTED " + candidate);
                    return;
                }
            }
            Debug.LogError("DZ_TMP_ESSENTIALS_NOT_FOUND: vendor Assets/TextMesh Pro (TMP Essential Resources) before building");
        }

        private static string ResolveUguiPackageRoot()
        {
            UnityEditor.PackageManager.PackageInfo info =
                UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
            return info != null ? info.resolvedPath : "";
        }
    }
}
