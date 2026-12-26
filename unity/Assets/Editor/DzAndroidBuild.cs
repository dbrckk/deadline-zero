using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    public static class DzAndroidBuild
    {
        private const string ApkPath = "build/Android/deadline-zero-unity-debug.apk";
        private const string ReportPath = "build/Android/unity-ci-report.txt";

        /// <summary>Single Unity batchmode entry point for GitHub Actions / GameCI.</summary>
        public static void BuildCi()
        {
            if (!File.Exists("Assets/Scenes/Boot.unity")
                || !File.Exists("Assets/Settings/DZ_URP_Mobile.asset")
                || !File.Exists("Assets/Settings/DZ_PostGrade.mat"))
            {
                DzProjectSetup.Run();
            }
            Directory.CreateDirectory("build/Android");

            DzMigrationProbes.RunAll();

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Boot.unity" },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                File.WriteAllText(ReportPath,
                    "DZ_CI_REPORT_FAIL result=" + report.summary.result +
                    " errors=" + report.summary.totalErrors + "\n");
                Debug.LogError("UNITY_ANDROID_BUILD_FAIL " + report.summary.result);
                EditorApplication.Exit(1);
                return;
            }
            File.WriteAllText(ReportPath,
                "DZ_CI_REPORT_OK apk=" + ApkPath +
                " size=" + report.summary.totalSize +
                " unity=" + Application.unityVersion +
                " probes=" + DzMigrationProbes.ProbeCount + "\n");
            Debug.Log("UNITY_ANDROID_BUILD_OK apk=" + ApkPath +
                      " size=" + report.summary.totalSize);
        }

        /// <summary>Local compatibility entry point (old workflow name).</summary>
        public static void BuildDebug()
        {
            BuildCi();
        }
    }
}
