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
        private const string TestApkPath = "build/Android/deadline-zero-unity-test.apk";
        private const string ReportPath = "build/Android/unity-ci-report.txt";
        private const string TestReportPath = "build/Android/unity-ci-report-test.txt";

        /// <summary>GitHub Actions / GameCI entry point (Development build, in-game console).</summary>
        public static void BuildCi()
        {
            Run(BuildOptions.Development, ApkPath, ReportPath, "DZ_CI_REPORT", "UNITY_ANDROID_BUILD");
        }

        /// <summary>Phone-test entry point: same pipeline without the Development overlay/console.</summary>
        public static void BuildTest()
        {
            Run(BuildOptions.None, TestApkPath, TestReportPath, "DZ_TEST_REPORT", "UNITY_ANDROID_TEST_BUILD");
        }

        /// <summary>Local compatibility entry point (old workflow name).</summary>
        public static void BuildDebug()
        {
            BuildCi();
        }

        private static void Run(BuildOptions options, string apkPath, string reportPath, string reportTag, string logTag)
        {
            if (!File.Exists("Assets/Scenes/Boot.unity")
                || !File.Exists("Assets/Settings/DZ_URP_Mobile.asset")
                || !File.Exists("Assets/Settings/DZ_PostGrade.mat"))
            {
                DzProjectSetup.Run();
            }
            Directory.CreateDirectory("build/Android");

            DzMigrationProbes.RunAll();

            var playerOptions = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Boot.unity" },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = options
            };
            BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
            if (report.summary.result != BuildResult.Succeeded)
            {
                File.WriteAllText(reportPath,
                    reportTag + "_FAIL result=" + report.summary.result +
                    " errors=" + report.summary.totalErrors + "\n");
                Debug.LogError(logTag + "_FAIL " + report.summary.result);
                EditorApplication.Exit(1);
                return;
            }
            File.WriteAllText(reportPath,
                reportTag + "_OK apk=" + apkPath +
                " size=" + report.summary.totalSize +
                " unity=" + Application.unityVersion +
                " probes=" + DzMigrationProbes.ProbeCount + "\n");
            Debug.Log(logTag + "_OK apk=" + apkPath +
                      " size=" + report.summary.totalSize +
                      " probes=" + DzMigrationProbes.ProbeCount);
        }
    }
}
