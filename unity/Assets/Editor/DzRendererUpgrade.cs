using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.EditorTools
{
    /// <summary>
    /// One-shot editor upgrade that appends and tunes the URP Screen Space Ambient Occlusion
    /// renderer feature on DZ_Renderer.asset. Run with:
    ///   Unity -batchmode -quit -projectPath unity -executeMethod DeadlineZero.EditorTools.DzRendererUpgrade.AddSsao
    /// Idempotent: a second run only re-applies the settings.
    /// </summary>
    public static class DzRendererUpgrade
    {
        private const string RendererPath = "Assets/Settings/DZ_Renderer.asset";

        public static void AddSsao()
        {
            UniversalRendererData data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (data == null)
            {
                Debug.LogError("DZ_RENDERER_SSAO_FAIL renderer_missing");
                EditorApplication.Exit(1);
                return;
            }
            ScreenSpaceAmbientOcclusion feature = null;
            var existing = data.rendererFeatures;
            for (int i = 0; i < existing.Count; i++)
            {
                ScreenSpaceAmbientOcclusion found = existing[i] as ScreenSpaceAmbientOcclusion;
                if (found != null)
                {
                    feature = found;
                    break;
                }
            }
            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                feature.name = "ScreenSpaceAmbientOcclusion";
                AssetDatabase.AddObjectToAsset(feature, data);
                SerializedObject so = new SerializedObject(data);
                SerializedProperty list = so.FindProperty("m_RendererFeatures");
                SerializedProperty map = so.FindProperty("m_RendererFeatureMap");
                if (list == null || map == null)
                {
                    Debug.LogError("DZ_RENDERER_SSAO_FAIL properties_missing");
                    EditorApplication.Exit(1);
                    return;
                }
                int index = list.arraySize;
                list.InsertArrayElementAtIndex(index);
                list.GetArrayElementAtIndex(index).objectReferenceValue = feature;
                map.InsertArrayElementAtIndex(index);
                string guid;
                long localId;
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out guid, out localId);
                map.GetArrayElementAtIndex(index).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            SerializedObject fso = new SerializedObject(feature);
            SetBool(fso, "m_Active", true);
            // Mobile-balanced SSAO: depth source (no normals prepass), half resolution, medium
            // samples, Gaussian blur, subtle strength so authored directional lighting still reads.
            SetInt(fso, "m_Settings.AOMethod", 0);
            SetBool(fso, "m_Settings.Downsample", true);
            SetBool(fso, "m_Settings.AfterOpaque", false);
            SetInt(fso, "m_Settings.Source", 0);
            SetInt(fso, "m_Settings.NormalSamples", 1);
            SetFloat(fso, "m_Settings.Intensity", 2.0f);
            SetFloat(fso, "m_Settings.DirectLightingStrength", 0.4f);
            SetFloat(fso, "m_Settings.Radius", 0.4f);
            SetInt(fso, "m_Settings.Samples", 1);
            SetInt(fso, "m_Settings.BlurQuality", 1);
            SetFloat(fso, "m_Settings.Falloff", 70f);
            fso.ApplyModifiedPropertiesWithoutUndo();
            // Populates Reload-backed shader + blue-noise texture references in editor context
            // (ResourceReloader runs inside Create()), so the serialized feature is build-ready.
            feature.Create();

            EditorUtility.SetDirty(feature);
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("DZ_RENDERER_SSAO_OK feature=" + feature.name + " active=" + feature.isActive
                + " features=" + data.rendererFeatures.Count);
        }

        private static SerializedProperty Resolve(SerializedObject so, string path)
        {
            SerializedProperty prop = so.FindProperty(path);
            if (prop != null)
            {
                return prop;
            }
            string[] parts = path.Split('.');
            prop = so.FindProperty(parts[0]);
            for (int i = 1; i < parts.Length && prop != null; i++)
            {
                prop = prop.FindPropertyRelative(parts[i]);
            }
            return prop;
        }

        private static void SetInt(SerializedObject so, string path, int value)
        {
            SerializedProperty prop = Resolve(so, path);
            if (prop != null)
            {
                prop.intValue = value;
            }
            else
            {
                Debug.LogWarning("DZ_RENDERER_SSAO_PROP_MISSING " + path);
            }
        }

        private static void SetBool(SerializedObject so, string path, bool value)
        {
            SerializedProperty prop = Resolve(so, path);
            if (prop != null)
            {
                prop.boolValue = value;
            }
            else
            {
                Debug.LogWarning("DZ_RENDERER_SSAO_PROP_MISSING " + path);
            }
        }

        private static void SetFloat(SerializedObject so, string path, float value)
        {
            SerializedProperty prop = Resolve(so, path);
            if (prop != null)
            {
                prop.floatValue = value;
            }
            else
            {
                Debug.LogWarning("DZ_RENDERER_SSAO_PROP_MISSING " + path);
            }
        }
    }
}
