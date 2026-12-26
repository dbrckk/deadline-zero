using System.IO;
using DeadlineZero.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.EditorTools
{
    /// <summary>
    /// Editor setup helper: installs DzPostGradeFeature on Assets/Settings/DZ_Renderer.asset,
    /// creates the shared DZ_PostGrade material, configures the URP asset shadow map to 1024
    /// with a single orthogonal cascade (distance 24) and registers the DZ shaders as always
    /// included so Shader.Find works in player builds.
    /// </summary>
    public static class DzPostGradeFeatureSetup
    {
        public const string RendererAssetPath = "Assets/Settings/DZ_Renderer.asset";
        public const string PipelineAssetPath = "Assets/Settings/DZ_URP_Mobile.asset";
        public const string MaterialAssetPath = "Assets/Settings/DZ_PostGrade.mat";
        public const string FeatureName = "DzPostGradeFeature";
        public const int UrpShadowResolution = 1024;
        public const float UrpShadowDistance = 24.0f;

        private static readonly string[] ShaderNames =
        {
            DzAssetLibrary.FloorShaderName,
            DzAssetLibrary.PostGradeShaderName,
            DzAssetLibrary.CharacterFinishShaderName,
            DzAssetLibrary.EnemyGradeShaderName,
            DzAssetLibrary.ProjectileTrailShaderName,
            DzAssetLibrary.HazardTelegraphShaderName,
            DzAssetLibrary.LightPoolShaderName
        };

        [MenuItem("Deadline Zero/Rendering/Install Post Grade Feature")]
        public static void Install()
        {
            Directory.CreateDirectory("Assets/Settings");

            Shader shader = Shader.Find(DzAssetLibrary.PostGradeShaderName);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialAssetPath);
            if (material == null && shader != null)
            {
                material = new Material(shader);
                material.name = "DZ_PostGrade";
                AssetDatabase.CreateAsset(material, MaterialAssetPath);
            }
            else if (material != null && shader != null && material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }

            ScriptableRendererData rendererData = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererAssetPath);
            if (rendererData == null)
            {
                Debug.LogError("DZ_POSTGRADE_SETUP_FAIL renderer=" + RendererAssetPath);
                return;
            }

            DzPostGradeFeature feature = null;
            for (int i = 0; i < rendererData.rendererFeatures.Count; i++)
            {
                DzPostGradeFeature existing = rendererData.rendererFeatures[i] as DzPostGradeFeature;
                if (existing != null)
                {
                    feature = existing;
                    break;
                }
            }

            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<DzPostGradeFeature>();
                feature.name = FeatureName;
                feature.passMaterial = material;
                feature.renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
                AssetDatabase.AddObjectToAsset(feature, rendererData);

                SerializedObject serializedRenderer = new SerializedObject(rendererData);
                SerializedProperty features = serializedRenderer.FindProperty("m_RendererFeatures");
                SerializedProperty featureMap = serializedRenderer.FindProperty("m_RendererFeatureMap");
                if (features != null)
                {
                    int index = features.arraySize;
                    features.arraySize = index + 1;
                    features.GetArrayElementAtIndex(index).objectReferenceValue = feature;
                    if (featureMap != null)
                    {
                        featureMap.arraySize = index + 1;
                        featureMap.GetArrayElementAtIndex(index).longValue = feature.GetInstanceID();
                    }
                    serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
                }
                else
                {
                    rendererData.rendererFeatures.Add(feature);
                }
                EditorUtility.SetDirty(rendererData);
            }
            else if (feature.passMaterial == null && material != null)
            {
                feature.passMaterial = material;
                EditorUtility.SetDirty(feature);
            }

            ConfigureUrpAsset();
            AddAlwaysIncludedShaders();
            AssetDatabase.SaveAssets();
            Debug.Log("DZ_POSTGRADE_SETUP_OK feature=1 material=" + MaterialAssetPath);
        }

        public static void ConfigureUrpAsset()
        {
            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (pipeline == null)
            {
                return;
            }
            SerializedObject serializedPipeline = new SerializedObject(pipeline);
            SerializedProperty shadowResolution = serializedPipeline.FindProperty("m_MainLightShadowmapResolution");
            if (shadowResolution != null)
            {
                shadowResolution.intValue = UrpShadowResolution;
            }
            SerializedProperty shadowDistance = serializedPipeline.FindProperty("m_ShadowDistance");
            if (shadowDistance != null)
            {
                shadowDistance.floatValue = UrpShadowDistance;
            }
            SerializedProperty cascadeCount = serializedPipeline.FindProperty("m_ShadowCascadeCount");
            if (cascadeCount != null)
            {
                cascadeCount.intValue = 1;
            }
            serializedPipeline.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }

        public static void AddAlwaysIncludedShaders()
        {
            Object graphicsSettings = AssetDatabase.LoadAssetAtPath<Object>("ProjectSettings/GraphicsSettings.asset");
            if (graphicsSettings == null)
            {
                graphicsSettings = Unsupported.GetSerializedAssetInterfaceSingleton("GraphicsSettings");
            }
            if (graphicsSettings == null)
            {
                return;
            }
            SerializedObject serializedGraphics = new SerializedObject(graphicsSettings);
            SerializedProperty array = serializedGraphics.FindProperty("m_AlwaysIncludedShaders");
            if (array == null)
            {
                return;
            }
            bool changed = false;
            for (int s = 0; s < ShaderNames.Length; s++)
            {
                Shader shader = Shader.Find(ShaderNames[s]);
                if (shader == null)
                {
                    continue;
                }
                bool present = false;
                for (int i = 0; i < array.arraySize; i++)
                {
                    if (array.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                    {
                        present = true;
                        break;
                    }
                }
                if (present)
                {
                    continue;
                }
                int index = array.arraySize;
                array.arraySize = index + 1;
                array.GetArrayElementAtIndex(index).objectReferenceValue = shader;
                changed = true;
            }
            if (changed)
            {
                serializedGraphics.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(graphicsSettings);
            }
        }
    }
}
