using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.EditorTools
{
    public static class DzProjectSetup
    {
        public static void Run()
        {
            Directory.CreateDirectory("Assets/Settings");
            Directory.CreateDirectory("Assets/Scenes");

            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, "Assets/Settings/DZ_Renderer.asset");
            var create = typeof(UniversalRenderPipelineAsset).GetMethod(
                "Create", BindingFlags.Public | BindingFlags.Static, null,
                new[] { typeof(UniversalRendererData) }, null);
            if (create == null)
            {
                Debug.LogError("DZ_URP_CREATE_METHOD_MISSING: UniversalRenderPipelineAsset.Create(UniversalRendererData) not found");
                EditorApplication.Exit(1);
                return;
            }
            var pipeline = (UniversalRenderPipelineAsset)create.Invoke(null, new object[] { renderer });
            pipeline.name = "DZ_URP_Mobile";
            AssetDatabase.CreateAsset(pipeline, "Assets/Settings/DZ_URP_Mobile.asset");
            // Keep the regenerated mobile pipeline aligned with the committed quality pass (v4).
            var serialized = new SerializedObject(pipeline);
            SetInt(serialized, "m_MSAA", 2);
            SetBool(serialized, "m_SoftShadowsSupported", true);
            SetInt(serialized, "m_MainLightShadowmapResolution", 2048);
            SetFloat(serialized, "m_ShadowDistance", 28f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;

            PlayerSettings.productName = "Deadline: Zero";
            PlayerSettings.companyName = "Deadline Zero";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.deadlinezero.game");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.Vulkan
            });
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            DzTmpSetup.EnsureTmpEssentials();
            AssetDatabase.Refresh();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var boot = new GameObject("Boot");
            boot.AddComponent<DzBootMarker>();
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),
                "Assets/Scenes/Boot.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Boot.unity", true) };
            AssetDatabase.SaveAssets();
            DzPostGradeFeatureSetup.Install();
            DzRendererUpgrade.AddSsao();
            Debug.Log("DZ_SETUP_OK product=Deadline Zero width=720 height=1280 orientation=Portrait urp=Assets/Settings/DZ_URP_Mobile.asset");
        }

        private static void SetInt(SerializedObject so, string property, int value)
        {
            SerializedProperty prop = so.FindProperty(property);
            if (prop != null)
            {
                prop.intValue = value;
            }
        }

        private static void SetBool(SerializedObject so, string property, bool value)
        {
            SerializedProperty prop = so.FindProperty(property);
            if (prop != null)
            {
                prop.boolValue = value;
            }
        }

        private static void SetFloat(SerializedObject so, string property, float value)
        {
            SerializedProperty prop = so.FindProperty(property);
            if (prop != null)
            {
                prop.floatValue = value;
            }
        }
    }
}
