using System.IO;
using UnityEditor;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    public static class DzTmpSetup
    {
        public static void EnsureTmpEssentials()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0)
            {
                return;
            }
            string[] candidates =
            {
                "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage"
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    AssetDatabase.ImportPackage(candidates[i], false);
                    AssetDatabase.Refresh();
                    Debug.Log("DZ_TMP_IMPORTED " + candidates[i]);
                    return;
                }
            }
            Debug.LogWarning("DZ_TMP_ESSENTIALS_NOT_FOUND: install TMP Essential Resources from Window > TextMeshPro");
        }
    }
}
