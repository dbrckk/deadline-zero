using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    public static class DzAndroidBuild
    {
        public static void BuildDebug()
        {
            if (!File.Exists("Assets/Scenes/Boot.unity") || !File.Exists("Assets/Settings/DZ_URP_Mobile.asset"))
            {
                DzProjectSetup.Run();
            }
            Directory.CreateDirectory("build/Android");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Boot.unity" },
                locationPathName = "build/Android/deadline-zero-unity-debug.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("UNITY_ANDROID_BUILD_FAIL " + report.summary.result);
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log($"UNITY_ANDROID_BUILD_OK apk={options.locationPathName} size={report.summary.totalSize}");
        }
    }
}
