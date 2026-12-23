using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using DeadlineZero.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Pause / settings overlay ported from godot/scripts/Hud.gd's pause panel and the extra
    /// comfort toggles from godot/scripts/Home.gd (colorblind, large text, performance mode).
    /// Persists every change through DzGameSettings so the loadout stays in sync with the camp.
    /// </summary>
    public sealed class PauseMenuController : MonoBehaviour
    {
        public event Action ResumeRequested;
        public event Action QuitToCampRequested;
        public event Action<float> MasterVolumeChanged;
        public event Action<float> SfxVolumeChanged;
        public event Action<float> MusicVolumeChanged;
        public event Action<bool> HapticsChanged;
        public event Action<bool> ReducedFlashesChanged;
        public event Action<bool> CameraShakeChanged;
        public event Action<bool> HitStopChanged;
        public event Action<bool> ColorblindChanged;
        public event Action<bool> LargeTextChanged;
        public event Action<bool> PerformanceModeChanged;
        public event Action<GameSettingsData> SettingsChanged;
        public event Action<GameSettingsData> SettingsSaved;

        private string _settingsPath;
        private RectTransform _root;
        private CanvasGroup _group;
        private bool _built;
        private bool _abandonConfirmed;
        private TextMeshProUGUI _titleLabel;
        private TextMeshProUGUI _buildLabel;
        private TextMeshProUGUI _abandonLabel;
        private HudButtonVisual _abandonVisual;

        public bool IsVisible
        {
            get { return _root != null && _root.gameObject.activeSelf; }
        }

        public string SettingsPath
        {
            get { return string.IsNullOrEmpty(_settingsPath) ? DzGameSettings.DefaultPath : _settingsPath; }
            set { _settingsPath = value; }
        }

        public GameSettingsData Settings { get; private set; }

        public Slider MasterSlider { get; private set; }
        public Slider SfxSlider { get; private set; }
        public Slider MusicSlider { get; private set; }
        public Toggle HapticsToggle { get; private set; }
        public Toggle ReducedFlashesToggle { get; private set; }
        public Toggle CameraShakeToggle { get; private set; }
        public Toggle HitStopToggle { get; private set; }
        public Toggle ColorblindToggle { get; private set; }
        public Toggle LargeTextToggle { get; private set; }
        public Toggle PerformanceToggle { get; private set; }
        public Button ResumeButton { get; private set; }
        public Button AbandonButton { get; private set; }
        public TextMeshProUGUI BuildSummaryLabel
        {
            get { return _buildLabel; }
        }

        private void Awake()
        {
            Build();
        }

        private void OnDestroy()
        {
            if (_root != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_root.gameObject);
                }
                else
                {
                    DestroyImmediate(_root.gameObject);
                }
                _root = null;
            }
        }

        /// <summary>Scene lookup; all labels use DzLocale so language switches before Build are honoured.</summary>
        public void Build()
        {
            if (_built)
            {
                return;
            }
            _built = true;
            if (Settings == null)
            {
                Settings = DzGameSettings.Load(SettingsPath);
            }

            Canvas canvas = HudStyle.EnsureCanvas(gameObject);
            _root = HudBuilder.Stretch("PauseMenuRoot", canvas.transform);
            _group = _root.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = true;
            _group.interactable = true;

            HudBuilder.Scrim("PauseScrim", _root, new Color(0.002f, 0.006f, 0.010f, 0.55f), true);

            Image panelBorder;
            Image panel = HudBuilder.Panel(
                "PausePanel",
                _root,
                new Color(0.018f, 0.028f, 0.038f, 0.98f),
                new Color(0.20f, 0.78f, 1.0f, 0.72f),
                2,
                12,
                out panelBorder,
                true);
            HudBuilder.PlaceCenter(panel.rectTransform, 640f, 620f);
            Shadow panelShadow = panel.gameObject.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            panelShadow.effectDistance = new Vector2(0f, -4f);
            panelShadow.useGraphicAlpha = true;

            Transform p = panel.transform;

            _titleLabel = HudBuilder.LabelAt(
                "PauseTitle",
                p,
                DzLocale.T("SYSTEM PAUSED"),
                30,
                new Color(0.72f, 0.92f, 1.0f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -16f), new Vector2(600f, 38f));

            _buildLabel = HudBuilder.LabelAt(
                "PauseBuildLabel",
                p,
                "BUILD // NO UPGRADES YET",
                14,
                new Color(0.58f, 0.80f, 0.90f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -62f), new Vector2(600f, 44f),
                true);

            // Audio column
            BuildSliderRow(p, "MASTER VOLUME", 116f, 0.85f, out Slider master);
            BuildSliderRow(p, "SFX VOLUME", 188f, 0.90f, out Slider sfx);
            BuildSliderRow(p, "MUSIC VOLUME", 260f, 0.62f, out Slider music);
            MasterSlider = master;
            SfxSlider = sfx;
            MusicSlider = music;

            // Comfort column
            HudBuilder.LabelAt(
                "ComfortLabel",
                p,
                DzLocale.T("COMFORT"),
                16,
                new Color(0.68f, 0.86f, 0.94f, 1f),
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(328f, -116f), new Vector2(280f, 22f));

            float toggleY = 142f;
            HapticsToggle = BuildToggleRow(p, "HapticsToggle", "HAPTICS", toggleY, true);
            toggleY += 48f;
            ReducedFlashesToggle = BuildToggleRow(p, "ReducedFlashesToggle", "REDUCED FLASHES", toggleY, false);
            toggleY += 48f;
            CameraShakeToggle = BuildToggleRow(p, "CameraShakeToggle", "CAMERA SHAKE", toggleY, true);
            toggleY += 48f;
            HitStopToggle = BuildToggleRow(p, "HitStopToggle", "HIT STOP", toggleY, true);
            toggleY += 48f;
            ColorblindToggle = BuildToggleRow(p, "ColorblindToggle", "COLORBLIND MODE", toggleY, false);
            toggleY += 48f;
            LargeTextToggle = BuildToggleRow(p, "LargeTextToggle", "LARGE TEXT", toggleY, false);
            toggleY += 48f;
            PerformanceToggle = BuildToggleRow(p, "PerformanceToggle", "PERFORMANCE MODE", toggleY, false);

            TextMeshProUGUI resumeLabel;
            HudButtonVisual resumeVisual;
            ResumeButton = HudBuilder.Button(
                "ResumeButton",
                p,
                DzLocale.T("RESUME"),
                21,
                new Color(0.020f, 0.085f, 0.115f, 0.98f),
                new Color(0.10f, 0.72f, 0.92f, 0.90f),
                new Color(0.035f, 0.16f, 0.20f, 1.0f),
                new Color(0.28f, 0.92f, 1.0f, 1.0f),
                new Color(0.035f, 0.16f, 0.20f, 1.0f),
                new Color(0.28f, 0.92f, 1.0f, 1.0f),
                new Color(0.82f, 0.96f, 1.0f, 1f),
                new Color(0.92f, 1.0f, 1.0f, 1f),
                Color.white,
                2,
                6,
                out resumeLabel,
                out resumeVisual);
            HudBuilder.PlaceTopLeft(ResumeButton.GetComponent<RectTransform>(), 190f, 490f, 260f, 58f);
            ResumeButton.onClick.AddListener(OnResumePressed);

            AbandonButton = HudBuilder.Button(
                "AbandonRunButton",
                p,
                DzLocale.T("ABANDON RUN"),
                14,
                new Color(0.060f, 0.022f, 0.020f, 0.98f),
                new Color(1.0f, 0.42f, 0.28f, 0.62f),
                new Color(0.115f, 0.040f, 0.032f, 1.0f),
                new Color(1.0f, 0.58f, 0.40f, 0.95f),
                new Color(0.115f, 0.040f, 0.032f, 1.0f),
                new Color(1.0f, 0.58f, 0.40f, 0.95f),
                new Color(1.0f, 0.72f, 0.58f, 1f),
                new Color(1.0f, 0.80f, 0.68f, 1f),
                Color.white,
                1,
                8,
                out _abandonLabel,
                out _abandonVisual);
            HudBuilder.PlaceTopLeft(AbandonButton.GetComponent<RectTransform>(), 210f, 558f, 220f, 44f);
            AbandonButton.onClick.AddListener(OnAbandonPressed);

            WireEvents();
            ApplySettings(Settings);
            _root.gameObject.SetActive(false);
        }

        private void BuildSliderRow(Transform parent, string labelText, float y, float defaultValue, out Slider slider)
        {
            HudBuilder.LabelAt(
                labelText + "Label",
                parent,
                DzLocale.T(labelText),
                16,
                new Color(0.90f, 0.95f, 0.98f, 1f),
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(32f, -y), new Vector2(280f, 22f));

            Image fill;
            slider = HudBuilder.Slider(labelText + "Slider", parent, defaultValue, 0f, 1f, 0.05f, out fill);
            HudBuilder.PlaceTopLeft(slider.GetComponent<RectTransform>(), 32f, y + 22f, 260f, 40f);
        }

        private Toggle BuildToggleRow(Transform parent, string name, string labelKey, float y, bool defaultValue)
        {
            Image check;
            Toggle toggle = HudBuilder.Toggle(name, parent, DzLocale.T(labelKey), defaultValue, out check);
            HudBuilder.PlaceTopLeft(toggle.GetComponent<RectTransform>(), 328f, y, 276f, 44f);
            return toggle;
        }

        private void WireEvents()
        {
            MasterSlider.onValueChanged.AddListener(delegate(float v)
            {
                float snapped = SnapVolume(v);
                if (!Mathf.Approximately(snapped, v))
                {
                    MasterSlider.SetValueWithoutNotify(snapped);
                }
                Settings.MasterVolume = snapped;
                PersistAndNotify(delegate { MasterVolumeChanged?.Invoke(Settings.MasterVolume); });
            });
            SfxSlider.onValueChanged.AddListener(delegate(float v)
            {
                float snapped = SnapVolume(v);
                if (!Mathf.Approximately(snapped, v))
                {
                    SfxSlider.SetValueWithoutNotify(snapped);
                }
                Settings.SfxVolume = snapped;
                PersistAndNotify(delegate { SfxVolumeChanged?.Invoke(Settings.SfxVolume); });
            });
            MusicSlider.onValueChanged.AddListener(delegate(float v)
            {
                float snapped = SnapVolume(v);
                if (!Mathf.Approximately(snapped, v))
                {
                    MusicSlider.SetValueWithoutNotify(snapped);
                }
                Settings.MusicVolume = snapped;
                PersistAndNotify(delegate { MusicVolumeChanged?.Invoke(Settings.MusicVolume); });
            });

            HapticsToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.HapticsEnabled = on;
                PersistAndNotify(delegate { HapticsChanged?.Invoke(on); });
            });
            ReducedFlashesToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.ReducedFlashes = on;
                PersistAndNotify(delegate { ReducedFlashesChanged?.Invoke(on); });
            });
            CameraShakeToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.CameraShakeEnabled = on;
                PersistAndNotify(delegate { CameraShakeChanged?.Invoke(on); });
            });
            HitStopToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.HitStopEnabled = on;
                PersistAndNotify(delegate { HitStopChanged?.Invoke(on); });
            });
            ColorblindToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.ColorblindSafe = on;
                PersistAndNotify(delegate { ColorblindChanged?.Invoke(on); });
            });
            LargeTextToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.LargeText = on;
                PersistAndNotify(delegate { LargeTextChanged?.Invoke(on); });
            });
            PerformanceToggle.onValueChanged.AddListener(delegate(bool on)
            {
                Settings.PerformanceMode = on;
                PersistAndNotify(delegate { PerformanceModeChanged?.Invoke(on); });
            });
        }

        private static float SnapVolume(float value)
        {
            return Mathf.Clamp01(Mathf.Round(Mathf.Clamp01(value) / 0.05f) * 0.05f);
        }

        private void PersistAndNotify(Action notify)
        {
            SaveSettings();
            if (notify != null)
            {
                notify();
            }
            SettingsChanged?.Invoke(Settings);
        }

        private void OnResumePressed()
        {
            ResumeRequested?.Invoke();
        }

        private void OnAbandonPressed()
        {
            if (!_abandonConfirmed)
            {
                _abandonConfirmed = true;
                SetAbandonLabel(DzLocale.T("TAP AGAIN TO ABANDON"));
                return;
            }
            ResetAbandon();
            QuitToCampRequested?.Invoke();
        }

        private void SetAbandonLabel(string text)
        {
            if (_abandonLabel != null)
            {
                _abandonLabel.text = text;
            }
        }

        private void ResetAbandon()
        {
            _abandonConfirmed = false;
            SetAbandonLabel(DzLocale.T("ABANDON RUN"));
        }

        public void Show(string buildSummary = null)
        {
            Build();
            if (!string.IsNullOrEmpty(buildSummary) && _buildLabel != null)
            {
                _buildLabel.text = buildSummary;
            }
            ResetAbandon();
            _root.SetAsLastSibling();
            _root.gameObject.SetActive(true);
            if (_group != null)
            {
                _group.alpha = 1f;
                _group.interactable = true;
                _group.blocksRaycasts = true;
            }
        }

        public void Hide()
        {
            ResetAbandon();
            if (_root != null)
            {
                _root.gameObject.SetActive(false);
            }
        }

        public void SetBuildSummary(string buildSummary)
        {
            if (_buildLabel != null && buildSummary != null)
            {
                _buildLabel.text = buildSummary;
            }
        }

        /// <summary>Applies a full settings object to the UI without emitting change events or saving.</summary>
        public void ApplySettings(GameSettingsData settings)
        {
            Build();
            if (settings == null)
            {
                settings = new GameSettingsData();
            }
            Settings = settings.Clone();
            MasterSlider.SetValueWithoutNotify(Settings.MasterVolume);
            SfxSlider.SetValueWithoutNotify(Settings.SfxVolume);
            MusicSlider.SetValueWithoutNotify(Settings.MusicVolume);
            HudBuilder.SetToggleVisual(HapticsToggle, Settings.HapticsEnabled);
            HudBuilder.SetToggleVisual(ReducedFlashesToggle, Settings.ReducedFlashes);
            HudBuilder.SetToggleVisual(CameraShakeToggle, Settings.CameraShakeEnabled);
            HudBuilder.SetToggleVisual(HitStopToggle, Settings.HitStopEnabled);
            HudBuilder.SetToggleVisual(ColorblindToggle, Settings.ColorblindSafe);
            HudBuilder.SetToggleVisual(LargeTextToggle, Settings.LargeText);
            HudBuilder.SetToggleVisual(PerformanceToggle, Settings.PerformanceMode);
        }

        public bool SaveSettings()
        {
            if (Settings == null)
            {
                Settings = new GameSettingsData();
            }
            bool ok = DzGameSettings.Save(SettingsPath, Settings);
            SettingsSaved?.Invoke(Settings);
            return ok;
        }

        public void SyncReducedFlashes(bool enabled)
        {
            EnsureSettings();
            Settings.ReducedFlashes = enabled;
            if (ReducedFlashesToggle != null)
            {
                HudBuilder.SetToggleVisual(ReducedFlashesToggle, enabled);
            }
        }

        public void SyncColorblind(bool enabled)
        {
            EnsureSettings();
            Settings.ColorblindSafe = enabled;
            if (ColorblindToggle != null)
            {
                HudBuilder.SetToggleVisual(ColorblindToggle, enabled);
            }
        }

        public void SyncLargeText(bool enabled)
        {
            EnsureSettings();
            Settings.LargeText = enabled;
            if (LargeTextToggle != null)
            {
                HudBuilder.SetToggleVisual(LargeTextToggle, enabled);
            }
        }

        public void SyncHaptics(bool enabled)
        {
            EnsureSettings();
            Settings.HapticsEnabled = enabled;
            if (HapticsToggle != null)
            {
                HudBuilder.SetToggleVisual(HapticsToggle, enabled);
            }
        }

        public void SyncCameraShake(bool enabled)
        {
            EnsureSettings();
            Settings.CameraShakeEnabled = enabled;
            if (CameraShakeToggle != null)
            {
                HudBuilder.SetToggleVisual(CameraShakeToggle, enabled);
            }
        }

        public void SyncHitStop(bool enabled)
        {
            EnsureSettings();
            Settings.HitStopEnabled = enabled;
            if (HitStopToggle != null)
            {
                HudBuilder.SetToggleVisual(HitStopToggle, enabled);
            }
        }

        public void SyncPerformanceMode(bool enabled)
        {
            EnsureSettings();
            Settings.PerformanceMode = enabled;
            if (PerformanceToggle != null)
            {
                HudBuilder.SetToggleVisual(PerformanceToggle, enabled);
            }
        }

        private void EnsureSettings()
        {
            if (Settings == null)
            {
                Settings = new GameSettingsData();
            }
        }

        public void ApplyLargeText(bool enabled)
        {
            Build();
            HudStyle.ApplyLargeText(_root, enabled);
        }

        /// <summary>
        /// Port of Main.gd's _pause_build_summary(): weapon title followed by owned upgrade titles
        /// and stack counts ("BUILD // VANGUARD // HEAVY ROUNDS x2  ·  ...").
        /// </summary>
        public static string BuildBuildSummary(string weaponId, IDictionary<string, int> stacks)
        {
            WeaponDef weapon = LoadoutCatalog.Weapon(weaponId);
            string weaponTitle = weapon != null ? DzLocale.T(weapon.Title) : (weaponId ?? string.Empty);
            List<string> parts = new List<string>();
            foreach (KeyValuePair<string, UpgradeDef> pair in UpgradeCatalog.UPGRADES)
            {
                int count = 0;
                if (stacks != null && stacks.ContainsKey(pair.Key))
                {
                    count = stacks[pair.Key];
                }
                if (count <= 0)
                {
                    continue;
                }
                string title = DzLocale.T(pair.Value.Title);
                parts.Add(count == 1 ? title : title + " x" + count);
            }
            if (parts.Count == 0)
            {
                return "BUILD // " + weaponTitle + " // NO UPGRADES YET";
            }
            return "BUILD // " + weaponTitle + " // " + string.Join("  ·  ", parts.ToArray());
        }
    }
}
