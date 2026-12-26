using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DeadlineZero.Gameplay;
using DeadlineZero.UI;
using DeadlineZero.Visuals;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    /// <summary>
    /// Batchmode play-mode smoke: opens Boot.unity, lets GameRoot boot the Home screen,
    /// deploys a run, runs ~8 s of real time, then reports runtime exceptions and UI counts.
    /// Run WITHOUT -quit: EditorApplication.Exit() is called by the harness.
    /// The active flag survives the play-mode domain reload through SessionState.
    /// </summary>
    public static class DzPlaySmoke
    {
        private const string LogPath = "build/Android/play-smoke.log";
        private const string ScenePath = "Assets/Scenes/Boot.unity";
        private const string ActiveKey = "DZ_PLAY_SMOKE_ACTIVE";
        private const double BootDeploySeconds = 1.5;
        private const double RunSeconds = 8.0;

        private static readonly List<string> Errors = new List<string>();
        private static double _startedAt;
        private static int _frames;
        private static bool _started;
        private static bool _deployed;
        private static bool _listening;

        [InitializeOnLoadMethod]
        private static void Register()
        {
            if (!SessionState.GetBool(ActiveKey, false))
            {
                return;
            }
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            if (EditorApplication.isPlaying && !_started)
            {
                BeginListening();
            }
        }

        public static void Run()
        {
            Directory.CreateDirectory("build/Android");
            SessionState.SetBool(ActiveKey, true);
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                BeginListening();
            }
        }

        private static void BeginListening()
        {
            Errors.Clear();
            _started = false;
            _deployed = false;
            _frames = 0;
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
            _listening = true;
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        private static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null
                && condition != null && condition.Contains("RenderTexture.Create failed"))
            {
                // Headless batchmode (-nographics) cannot create RenderTexture; device builds can.
                return;
            }
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
            {
                Errors.Add(type + ": " + condition + "\n" + FirstLines(stackTrace, 4));
            }
        }

        private static string FirstLines(string text, int count)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }
            string[] lines = text.Split('\n');
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lines.Length && i < count; i++)
            {
                sb.AppendLine(lines[i]);
            }
            return sb.ToString();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying)
            {
                return;
            }
            if (!_started)
            {
                _started = true;
                _startedAt = EditorApplication.timeSinceStartup;
            }
            _frames++;
            double elapsed = EditorApplication.timeSinceStartup - _startedAt;
            if (!_deployed && elapsed >= BootDeploySeconds)
            {
                _deployed = true;
                HomeScreenController home = UnityEngine.Object.FindFirstObjectByType<HomeScreenController>();
                if (home != null && HomeScreenController.DeployHandler != null)
                {
                    HomeScreenController.DeployHandler(home.Profile);
                }
            }
            if (elapsed < RunSeconds)
            {
                return;
            }
            Finish();
        }

        private static void Finish()
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            if (_listening)
            {
                Application.logMessageReceived -= OnLog;
                _listening = false;
            }
            SessionState.EraseBool(ActiveKey);
            TextMeshProUGUI[] labels = UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            int withText = 0;
            int withFont = 0;
            for (int i = 0; i < labels.Length; i++)
            {
                if (!string.IsNullOrEmpty(labels[i].text))
                {
                    withText++;
                }
                if (labels[i].font != null)
                {
                    withFont++;
                }
            }
            Enemy[] enemies = UnityEngine.Object.FindObjectsByType<Enemy>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            DzEnemyAnimator[] animators = UnityEngine.Object.FindObjectsByType<DzEnemyAnimator>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            int availableAnimators = 0;
            for (int i = 0; i < animators.Length; i++)
            {
                if (animators[i].Available)
                {
                    availableAnimators++;
                }
            }
            StringBuilder summary = new StringBuilder();
            summary.Append("DZ_PLAY_SMOKE frames=").Append(_frames)
                .Append(" labels=").Append(labels.Length)
                .Append(" labels_with_text=").Append(withText)
                .Append(" labels_with_font=").Append(withFont)
                .Append(" enemies=").Append(enemies.Length)
                .Append(" animators=").Append(availableAnimators)
                .Append(" exceptions=").Append(Errors.Count);
            string detail = summary + "\n" + string.Join("\n", Errors);
            File.WriteAllText(LogPath, detail);
            if (Errors.Count > 0 || withText == 0 || withFont == 0 || enemies.Length == 0)
            {
                Debug.LogError("DZ_PLAY_SMOKE_FAIL " + summary);
                EditorApplication.isPlaying = false;
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("DZ_PLAY_SMOKE_OK " + summary);
            EditorApplication.isPlaying = false;
            EditorApplication.Exit(0);
        }
    }
}
