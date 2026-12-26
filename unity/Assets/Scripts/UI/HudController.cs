using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Core;
using DeadlineZero.Data;
using DeadlineZero.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeadlineZero.UI
{
    /// <summary>
    /// Combat HUD ported from godot/scripts/Hud.gd. Builds the full UGUI hierarchy in code
    /// (vital panel, sector banner, pause/pulse buttons, kill chain, toasts, boss bar with ghost
    /// lag, damage feedback, offscreen threat arrows, touch stick, onboarding) and hosts the
    /// pause, upgrade-choice and run-end overlays.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        public event Action PulseRequested;
        public event Action DashRequested;
        public event Action PauseRequested;
        public event Action ResumeRequested;
        public event Action RestartRequested;
        public event Action CampRequested;
        public event Action NextSectorRequested;
        public event Action<int> UpgradeChosen;
        public event Action UpgradeRerollRequested;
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

        private readonly Color _vignetteBase = new Color(0.58f, 0.015f, 0f, 0.30f);
        private readonly Color _hpBaseColor = new Color(0.16f, 0.72f, 0.88f, 0.98f);

        private bool _built;
        private RectTransform _root;
        private float _safeTop;
        private float _safeBottom;
        private bool _reducedFlashes;
        private bool _colorblindSafe;

        // Overlays
        private Image _impactImage;
        private Coroutine _impactRoutine;
        private Image _vignetteImage;
        private Coroutine _vignetteRoutine;
        private RectTransform _arcRoot;
        private Image _arcShadow;
        private Image _arcOuter;
        private Image _arcCore;
        private Vector2 _arcDirection = Vector2.down;
        private float _arcStrength;
        private bool _arcReduced;

        // Touch stick
        private RectTransform _touchStickRoot;
        private RectTransform _touchStickKnob;

        // Onboarding
        private Image _onboardingPanel;
        private TextMeshProUGUI _onboardingLabel;
        private Coroutine _tutorialHintRoutine;

        // Vital panel
        private Image _vitalPanel;
        private Image _vitalBorder;
        private Image _vitalLeftAccent;
        private Image _hpFill;
        private TextMeshProUGUI _healthValueText;
        private RectTransform _xpBarRect;
        private Image _xpFill;
        private Image _xpBgImage;
        private Image _xpBorderImage;
        private TextMeshProUGUI _statusText;
        private Coroutine _xpPulseRoutine;
        private readonly Color _xpBgBase = new Color(0.045f, 0.055f, 0.065f, 0.90f);
        private readonly Color _xpFillBase = new Color(0.52f, 0.36f, 0.92f, 0.96f);
        private Color _xpBorderBase = new Color(0.18f, 0.82f, 1.0f, 0.50f);
        private Color _xpCurrentTint = Color.white;

        // Wave banner
        private Image _wavePanel;
        private RectTransform _wavePanelRect;
        private Image _waveBorder;
        private TextMeshProUGUI _waveText;
        private TextMeshProUGUI _wavePhaseText;
        private Color _wavePhaseBaseColor = new Color(0.58f, 0.88f, 0.97f, 1f);
        private string _currentWaveText = string.Empty;
        private string _currentWavePhaseText = string.Empty;
        private float _lastHealthShown = float.NaN;
        private float _lastHealthMaxShown = float.NaN;
        private int _lastProgressXp = -1;
        private int _lastProgressNext = -1;
        private int _lastProgressLevel = -1;
        private int _lastProgressKills = -1;
        private int _lastProgressThreats = -1;
        private int _lastProgressSeconds = -1;
        private int _lastPulseReadyState = -1;
        private int _lastPulseTenths = -1;
        private int _lastDashReadyState = -1;
        private int _lastDashTenths = -1;
        private int _lastDashTotalTenths = -1;
        private Coroutine _waveTransitionRoutine;
        private Coroutine _wavePhaseRoutine;

        // Kill chain
        private TextMeshProUGUI _killChainText;
        private Color _killChainBaseColor = new Color(1.0f, 0.78f, 0.30f, 1f);
        private Coroutine _killChainRoutine;

        // Pickup / evolution toasts
        private TextMeshProUGUI _pickupToast;
        private Coroutine _pickupToastRoutine;
        private Coroutine _healthPickupColorRoutine;
        private Image _evolutionPanel;
        private CanvasGroup _evolutionGroup;
        private RectTransform _evolutionRect;
        private TextMeshProUGUI _evolutionTitle;
        private TextMeshProUGUI _evolutionDetail;
        private Coroutine _evolutionRoutine;

        // Buttons
        private Button _pauseButton;
        private HudButtonVisual _pauseVisual;
        private Button _pulseButton;
        private HudButtonVisual _pulseVisual;
        private TextMeshProUGUI _pulseLabel;
        private Image _pulseCooldownFill;
        private Button _dashButton;
        private HudButtonVisual _dashVisual;
        private TextMeshProUGUI _dashLabel;
        private Image _dashCooldownFill;

        // Low health / threat / boss
        private Image _lowHealthPanel;
        private TextMeshProUGUI _lowHealthText;
        private Image _threatPanel;
        private TextMeshProUGUI _threatText;
        private Image _bossPanel;
        private TextMeshProUGUI _bossNameText;
        private TextMeshProUGUI _bossPhaseText;
        private Color _bossPhaseBaseColor = new Color(1.0f, 0.62f, 0.22f, 1f);
        private Image _bossFill;
        private Image _bossGhostFill;
        private float _bossHpMax = 1f;
        private float _bossGhostRatio = 1f;
        private Coroutine _bossGhostRoutine;
        private Coroutine _bossPhaseRoutine;

        public PauseMenuController PauseMenu { get; private set; }
        public UpgradeChoiceController UpgradeChoice { get; private set; }
        public RunEndController RunEnd { get; private set; }

        public RectTransform Root
        {
            get { return _root; }
        }

        public Button PauseButton
        {
            get { return _pauseButton; }
        }

        public Button PulseButton
        {
            get { return _pulseButton; }
        }

        public TextMeshProUGUI PulseButtonText
        {
            get { return _pulseLabel; }
        }

        public Image PulseCooldownFill
        {
            get { return _pulseCooldownFill; }
        }

        public float PulseCooldownValue
        {
            get { return _pulseCooldownFill != null ? _pulseCooldownFill.fillAmount : 0f; }
        }

        public float PulseCooldownFillAmount
        {
            get { return PulseCooldownValue; }
        }

        public Button DashButton
        {
            get { return _dashButton; }
        }

        public TextMeshProUGUI DashButtonText
        {
            get { return _dashLabel; }
        }

        public Image DashCooldownFill
        {
            get { return _dashCooldownFill; }
        }

        public float DashCooldownValue
        {
            get { return _dashCooldownFill != null ? _dashCooldownFill.fillAmount : 0f; }
        }

        public Image HealthBarFill
        {
            get { return _hpFill; }
        }

        public Image XpBarFill
        {
            get { return _xpFill; }
        }

        public TextMeshProUGUI HealthValueText
        {
            get { return _healthValueText; }
        }

        public TextMeshProUGUI StatusText
        {
            get { return _statusText; }
        }

        public TextMeshProUGUI WaveText
        {
            get { return _waveText; }
        }

        public TextMeshProUGUI WavePhaseText
        {
            get { return _wavePhaseText; }
        }

        public TextMeshProUGUI KillChainText
        {
            get { return _killChainText; }
        }

        public TextMeshProUGUI BossNameText
        {
            get { return _bossNameText; }
        }

        public TextMeshProUGUI BossPhaseText
        {
            get { return _bossPhaseText; }
        }

        public Image BossHealthFill
        {
            get { return _bossFill; }
        }

        public Image BossGhostFill
        {
            get { return _bossGhostFill; }
        }

        public bool BossVisible
        {
            get { return _bossPanel != null && _bossPanel.gameObject.activeSelf; }
        }

        public TextMeshProUGUI EvolutionToastTitleText
        {
            get { return _evolutionTitle; }
        }

        public TextMeshProUGUI EvolutionToastDetailText
        {
            get { return _evolutionDetail; }
        }

        public bool EvolutionToastVisible
        {
            get { return _evolutionPanel != null && _evolutionPanel.gameObject.activeSelf; }
        }

        public bool PauseVisible
        {
            get { return PauseMenu != null && PauseMenu.IsVisible; }
        }

        public bool UpgradeVisible
        {
            get { return UpgradeChoice != null && UpgradeChoice.IsVisible; }
        }

        public bool RunEndVisible
        {
            get { return RunEnd != null && RunEnd.IsVisible; }
        }

        public bool IsReducedFlashes
        {
            get { return _reducedFlashes; }
        }

        public bool IsColorblindSafe
        {
            get { return _colorblindSafe; }
        }

        private void Awake()
        {
            Build();
        }

        /// <summary>Creates a ready-to-use HUD object (also safe to call from editor probes).</summary>
        public static HudController Create(Transform parent = null)
        {
            GameObject go = new GameObject("HudController", typeof(RectTransform));
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            HudController hud = go.AddComponent<HudController>();
            hud.Build();
            return hud;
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

        // ------------------------------------------------------------------
        // Build
        // ------------------------------------------------------------------

        public void Build()
        {
            if (_built)
            {
                return;
            }
            _built = true;
            _safeTop = HudStyle.SafeTop();
            _safeBottom = HudStyle.SafeBottom();

            Canvas canvas = HudStyle.EnsureCanvas(gameObject);
            _root = HudBuilder.Stretch("HudRoot", canvas.transform);

            BuildFullScreenOverlays();
            BuildTouchStick();
            BuildOnboarding();
            BuildVitalPanel();
            BuildWaveBanner();
            BuildKillChain();
            BuildPickupToast();
            BuildEvolutionToast();
            BuildTopRightButtons();
            BuildActionButtons();
            BuildLowHealthPanel();
            BuildThreatPanel();
            BuildBossPanel();
            BuildControllers();

            _root.gameObject.SetActive(true);
        }

        private void BuildFullScreenOverlays()
        {
            _impactImage = HudBuilder.Image("ImpactFlash", _root, new Color(1f, 1f, 1f, 0f), false);
            _impactImage.rectTransform.offsetMin = Vector2.zero;
            _impactImage.rectTransform.offsetMax = Vector2.zero;
            _impactImage.gameObject.SetActive(false);

            _vignetteImage = HudBuilder.Image("DamageVignette", _root, _vignetteBase, false);
            _vignetteImage.rectTransform.offsetMin = Vector2.zero;
            _vignetteImage.rectTransform.offsetMax = Vector2.zero;
            _vignetteImage.gameObject.SetActive(false);

            _arcRoot = HudBuilder.Stretch("DamageDirectionArc", _root);
            _arcShadow = HudBuilder.Image("ArcShadow", _arcRoot, new Color(0.02f, 0.01f, 0.01f, 0f), false);
            PrepareArcImage(_arcShadow, HudStyle.ArcSprite(14f, 0.42f));
            _arcOuter = HudBuilder.Image("ArcOuter", _arcRoot, new Color(1f, 0.14f, 0.06f, 0f), false);
            PrepareArcImage(_arcOuter, HudStyle.ArcSprite(8f, 0.42f));
            _arcCore = HudBuilder.Image("ArcCore", _arcRoot, new Color(1f, 0.80f, 0.58f, 0f), false);
            PrepareArcImage(_arcCore, HudStyle.ArcSprite(2.4f, 0.42f * 0.72f));
            _arcRoot.gameObject.SetActive(false);
        }

        private void PrepareArcImage(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.raycastTarget = false;
            HudBuilder.SetLayout(
                image.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(640f, 640f));
        }

        private void BuildTouchStick()
        {
            _touchStickRoot = HudBuilder.TopLeft("TouchStick", _root, 0f, 0f, 112f, 112f);
            Image baseFill = HudBuilder.Circle("TouchStickBase", _touchStickRoot, new Color(0.015f, 0.035f, 0.045f, 0.34f));
            baseFill.rectTransform.offsetMin = Vector2.zero;
            baseFill.rectTransform.offsetMax = Vector2.zero;
            Image baseBorder = HudBuilder.Circle("TouchStickBaseBorder", _touchStickRoot, new Color(0.18f, 0.78f, 1.0f, 0.52f), true);
            baseBorder.rectTransform.offsetMin = Vector2.zero;
            baseBorder.rectTransform.offsetMax = Vector2.zero;

            _touchStickKnob = HudBuilder.TopLeft("TouchStickKnob", _touchStickRoot, 35f, 35f, 42f, 42f);
            Image knobFill = HudBuilder.Circle("TouchStickKnobFill", _touchStickKnob, new Color(0.10f, 0.62f, 0.88f, 0.74f));
            knobFill.rectTransform.offsetMin = Vector2.zero;
            knobFill.rectTransform.offsetMax = Vector2.zero;
            Image knobBorder = HudBuilder.Circle("TouchStickKnobBorder", _touchStickKnob, new Color(0.54f, 0.92f, 1.0f, 0.88f), true);
            knobBorder.rectTransform.offsetMin = Vector2.zero;
            knobBorder.rectTransform.offsetMax = Vector2.zero;
            _touchStickRoot.gameObject.SetActive(false);
        }

        private void BuildOnboarding()
        {
            Image border;
            _onboardingPanel = HudBuilder.Panel(
                "OnboardingHint",
                _root,
                new Color(0.008f, 0.022f, 0.030f, 0.92f),
                new Color(0.12f, 0.70f, 0.90f, 0.74f),
                1,
                7,
                out border,
                false);
            HudBuilder.SetLayout(
                _onboardingPanel.rectTransform,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 136f),
                new Vector2(664f, 54f));

            Image leftAccent = HudBuilder.Image("LeftAccent", _onboardingPanel.transform, new Color(0.12f, 0.70f, 0.90f, 0.74f), false);
            HudBuilder.PlaceTopLeft(leftAccent.rectTransform, 0f, 0f, 4f, 54f);

            _onboardingLabel = HudBuilder.LabelStretch(
                "OnboardingLabel",
                _onboardingPanel.transform,
                HudStyle.IsFrench()
                    ? "GLISSER POUR BOUGER  •  TIR AUTO  •  BOUTONS DASH / PULSE"
                    : "DRAG TO MOVE  •  AUTO-FIRE  •  DASH / PULSE BUTTONS",
                13,
                new Color(0.78f, 0.93f, 0.98f, 1f),
                TextAlignmentOptions.Center,
                false);
            HudBuilder.SetOffsets(_onboardingLabel.rectTransform, new Vector2(16f, 0f), new Vector2(-16f, 0f));
            _onboardingPanel.gameObject.SetActive(false);
        }

        private void BuildVitalPanel()
        {
            Color borderColor = new Color(0.12f, 0.52f, 0.72f, 0.62f);
            _vitalPanel = HudBuilder.Panel(
                "VitalPanel",
                _root,
                new Color(0.010f, 0.020f, 0.028f, 0.94f),
                borderColor,
                1,
                6,
                out _vitalBorder,
                false);
            HudBuilder.PlaceTopLeft(_vitalPanel.rectTransform, 16f, _safeTop, 360f, 92f);

            _vitalLeftAccent = HudBuilder.Image("VitalLeftBorder", _vitalPanel.transform, new Color(0.12f, 0.52f, 0.72f, 0.62f), false);
            HudBuilder.PlaceTopLeft(_vitalLeftAccent.rectTransform, 0f, 0f, 3f, 92f);

            Transform v = _vitalPanel.transform;
            HudBuilder.LabelAt(
                "CombatLinkLabel",
                v,
                DzLocale.T("SURVIVOR // COMBAT LINK"),
                13,
                new Color(0.68f, 0.93f, 1f, 1f),
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(12f, -3f), new Vector2(250f, 18f));

            HudBuilder.LabelAt(
                "SignalLabel",
                v,
                DzLocale.T("ONLINE"),
                12,
                new Color(0.70f, 1f, 0.82f, 1f),
                TextAlignmentOptions.Right,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-11f, -3f), new Vector2(90f, 18f));

            Image accent = HudBuilder.Image("VitalAccent", v, new Color(0.10f, 0.58f, 0.80f, 0.90f), false);
            HudBuilder.PlaceTopLeft(accent.rectTransform, 12f, 22f, 74f, 2f);

            // HP bar (20px) with a dark centre pill so white HP text stays readable on any fill.
            Image hpBorder;
            RectTransform hpRoot = HudBuilder.Bar(
                "HealthBar",
                v,
                new Color(0.06f, 0.075f, 0.085f, 0.94f),
                3,
                _hpBaseColor,
                3,
                false,
                Color.clear,
                0,
                out _hpFill,
                out hpBorder);
            HudBuilder.PlaceTopLeft(hpRoot, 12f, 26f, 337f, 20f);

            Image hpBacking = HudBuilder.Panel(
                "HealthValueBacking",
                hpRoot,
                new Color(0f, 0.012f, 0.020f, 0.80f),
                Color.clear,
                0,
                4,
                out _,
                false);
            HudBuilder.PlaceCenter(hpBacking.rectTransform, 136f, 18f);

            _healthValueText = HudBuilder.LabelStretch(
                "HealthValueLabel",
                hpRoot,
                "HP 100 / 100",
                14,
                Color.white,
                TextAlignmentOptions.Center,
                false,
                0.10f,
                new Color(0f, 0f, 0f, 0.96f));

            // XP bar (12px)
            RectTransform xpRoot = HudBuilder.Bar(
                "XpBar",
                v,
                _xpBgBase,
                2,
                _xpFillBase,
                2,
                true,
                _xpBorderBase,
                1,
                out _xpFill,
                out _xpBorderImage);
            HudBuilder.PlaceTopLeft(xpRoot, 12f, 49f, 337f, 12f);
            _xpBarRect = xpRoot;
            Transform xpBgTransform = xpRoot.Find("Background");
            if (xpBgTransform != null)
            {
                _xpBgImage = xpBgTransform.GetComponent<Image>();
            }

            _statusText = HudBuilder.LabelAt(
                "CombatStatus",
                v,
                "LV 1   KILLS 0",
                17,
                new Color(0.94f, 0.98f, 1f, 1f),
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(12f, -62f), new Vector2(337f, 22f));
        }

        private void BuildWaveBanner()
        {
            _wavePanel = HudBuilder.Panel(
                "WavePanel",
                _root,
                new Color(0.010f, 0.020f, 0.028f, 0.76f),
                Color.clear,
                0,
                7,
                out _,
                false);
            _wavePanelRect = _wavePanel.rectTransform;
            HudBuilder.PlaceTopCenter(_wavePanelRect, 0f, 108f + _safeTop, 340f, 58f, true);

            _waveBorder = HudBuilder.Image("WaveBorder", _wavePanel.transform, new Color(0.16f, 0.56f, 0.72f, 0.46f), false);
            HudBuilder.SetLayout(
                _waveBorder.rectTransform,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                Vector2.zero,
                new Vector2(0f, 2f));

            _waveText = HudBuilder.LabelAt(
                "WaveLabel",
                _wavePanel.transform,
                "QUARANTINE YARD",
                21,
                new Color(0.90f, 0.95f, 0.98f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(8f, -2f), new Vector2(324f, 32f));

            _wavePhaseText = HudBuilder.LabelAt(
                "WavePhaseLabel",
                _wavePanel.transform,
                "THREAT PHASE 01 // BREACH",
                12,
                _wavePhaseBaseColor,
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(8f, -33f), new Vector2(324f, 18f));
        }

        private void BuildKillChain()
        {
            _killChainText = HudBuilder.LabelAt(
                "KillChainLabel",
                _root,
                string.Empty,
                20,
                _killChainBaseColor,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -(174f + _safeTop + 15f)),
                new Vector2(320f, 30f),
                false,
                0.12f,
                new Color(0f, 0f, 0f, 0.88f));
            _killChainText.gameObject.SetActive(false);
        }

        private void BuildPickupToast()
        {
            _pickupToast = HudBuilder.LabelAt(
                "PickupToast",
                _root,
                string.Empty,
                15,
                new Color(0.46f, 1.0f, 0.72f, 1f),
                TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0.5f),
                new Vector2(18f, -(_safeTop + 92f + 12f)),
                new Vector2(168f, 24f),
                false,
                0.10f,
                new Color(0f, 0f, 0f, 0.88f));
            _pickupToast.gameObject.SetActive(false);
        }

        private void BuildEvolutionToast()
        {
            Image border;
            _evolutionPanel = HudBuilder.Panel(
                "EvolutionToast",
                _root,
                new Color(0.035f, 0.028f, 0.014f, 0.96f),
                new Color(1.0f, 0.78f, 0.28f, 0.95f),
                2,
                8,
                out border,
                false);
            _evolutionRect = _evolutionPanel.rectTransform;
            HudBuilder.PlaceTopCenter(_evolutionRect, 0f, 236f + _safeTop, 560f, 64f, true);
            _evolutionGroup = _evolutionPanel.gameObject.AddComponent<CanvasGroup>();

            _evolutionTitle = HudBuilder.LabelAt(
                "EvolutionToastTitle",
                _evolutionPanel.transform,
                "EVOLUTION ONLINE",
                20,
                new Color(1.0f, 0.90f, 0.52f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(16f, -6f), new Vector2(528f, 26f),
                false,
                0.10f,
                new Color(0f, 0f, 0f, 0.85f));

            _evolutionDetail = HudBuilder.LabelAt(
                "EvolutionToastDetail",
                _evolutionPanel.transform,
                string.Empty,
                13,
                new Color(0.95f, 0.92f, 0.80f, 1f),
                TextAlignmentOptions.Center,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(16f, -33f), new Vector2(528f, 26f),
                true,
                0.10f,
                new Color(0f, 0f, 0f, 0.80f));
            _evolutionPanel.gameObject.SetActive(false);
        }

        private void BuildTopRightButtons()
        {
            TextMeshProUGUI pauseLabel;
            _pauseButton = HudBuilder.Button(
                "PauseButton",
                _root,
                "Ⅱ",
                18,
                new Color(0.010f, 0.020f, 0.028f, 0.90f),
                new Color(0.16f, 0.56f, 0.72f, 0.46f),
                new Color(0.025f, 0.075f, 0.10f, 0.96f),
                new Color(0.24f, 0.78f, 1.0f, 0.78f),
                new Color(0.025f, 0.075f, 0.10f, 0.96f),
                new Color(0.24f, 0.78f, 1.0f, 0.78f),
                new Color(0.78f, 0.90f, 0.96f, 1f),
                new Color(0.86f, 0.95f, 1.0f, 1f),
                Color.white,
                1,
                6,
                out pauseLabel,
                out _pauseVisual);
            HudBuilder.PlaceTopRight(_pauseButton.GetComponent<RectTransform>(), 16f, _safeTop, 46f, 46f);
            _pauseButton.onClick.AddListener(delegate { PauseRequested?.Invoke(); });
        }

        private void BuildActionButtons()
        {
            // Thumb-reachable bottom-right action row: DASH (92x58) + PULSE (158x58), 8px gap.
            RectTransform actionRow = HudBuilder.CreateRect(
                "ActionButtons",
                _root,
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(-16f, 24f + _safeBottom),
                new Vector2(258f, 58f));

            _dashButton = HudBuilder.Button(
                "DashButton",
                actionRow,
                "⟫ DASH",
                13,
                new Color(0.012f, 0.030f, 0.040f, 0.94f),
                new Color(0.36f, 0.62f, 0.74f, 0.78f),
                new Color(0.030f, 0.080f, 0.105f, 0.98f),
                new Color(0.46f, 0.84f, 0.96f, 0.96f),
                new Color(0.030f, 0.080f, 0.105f, 0.98f),
                new Color(0.46f, 0.84f, 0.96f, 0.96f),
                new Color(0.86f, 0.96f, 1.0f, 1f),
                new Color(0.96f, 1.0f, 1.0f, 1f),
                new Color(0.72f, 0.90f, 0.98f, 1f),
                1,
                7,
                out _dashLabel,
                out _dashVisual);
            HudBuilder.SetLayout(
                _dashButton.GetComponent<RectTransform>(),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(92f, 58f));
            RectTransform dashLabelRect = _dashButton.transform.Find("Label") as RectTransform;
            if (dashLabelRect != null)
            {
                HudBuilder.SetOffsets(dashLabelRect, new Vector2(6f, 3f), new Vector2(-6f, -10f));
            }
            _dashButton.onClick.AddListener(delegate { DashRequested?.Invoke(); });

            _dashCooldownFill = BuildCooldownBar(_dashButton.transform, "DashCooldownBar", 8f, new Color(0.58f, 0.86f, 0.96f, 0.95f));

            _pulseButton = HudBuilder.Button(
                "PulseButton",
                actionRow,
                "◈ PULSE // READY",
                13,
                new Color(0.012f, 0.040f, 0.056f, 0.96f),
                new Color(0.24f, 0.86f, 1.0f, 0.86f),
                new Color(0.030f, 0.095f, 0.130f, 0.98f),
                new Color(0.42f, 0.96f, 1.0f, 0.96f),
                new Color(0.030f, 0.095f, 0.130f, 0.98f),
                new Color(0.42f, 0.96f, 1.0f, 0.96f),
                new Color(0.88f, 0.99f, 1.0f, 1f),
                new Color(0.96f, 1.0f, 1.0f, 1f),
                new Color(0.72f, 0.92f, 0.98f, 1f),
                1,
                7,
                out _pulseLabel,
                out _pulseVisual);
            HudBuilder.SetLayout(
                _pulseButton.GetComponent<RectTransform>(),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(100f, 0f),
                new Vector2(158f, 58f));
            RectTransform pulseLabelRect = _pulseButton.transform.Find("Label") as RectTransform;
            if (pulseLabelRect != null)
            {
                HudBuilder.SetOffsets(pulseLabelRect, new Vector2(8f, 3f), new Vector2(-8f, -10f));
            }
            _pulseButton.onClick.AddListener(delegate { PulseRequested?.Invoke(); });

            _pulseCooldownFill = BuildCooldownBar(_pulseButton.transform, "PulseCooldownBar", 10f, new Color(0.62f, 0.97f, 1.0f, 0.95f));
        }

        private static Image BuildCooldownBar(Transform parent, string name, float sideMargin, Color fillColor)
        {
            RectTransform bar = HudBuilder.CreateRect(
                name,
                parent,
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 7f),
                new Vector2(-sideMargin * 2f, 4f));
            Image bg = HudBuilder.Image("Background", bar, new Color(0f, 0f, 0f, 0f), false);
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;
            Image fill = HudBuilder.Image("Fill", bar, fillColor, false);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;
            fill.sprite = HudStyle.WhiteSprite();
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 1f;
            return fill;
        }

        private void BuildLowHealthPanel()
        {
            Image border;
            _lowHealthPanel = HudBuilder.Panel(
                "LowHealthPanel",
                _root,
                new Color(0.16f, 0.015f, 0.01f, 0.96f),
                new Color(1.0f, 0.18f, 0.08f, 0.98f),
                2,
                8,
                out border,
                false);
            HudBuilder.SetLayout(
                _lowHealthPanel.rectTransform,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 234f),
                new Vector2(420f, 52f));

            _lowHealthText = HudBuilder.LabelStretch(
                "LowHealthLabel",
                _lowHealthPanel.transform,
                DzLocale.T("CRITICAL INTEGRITY"),
                19,
                new Color(1.0f, 0.58f, 0.44f, 1f),
                TextAlignmentOptions.Center);
            _lowHealthPanel.gameObject.SetActive(false);
        }

        private void BuildThreatPanel()
        {
            Image border;
            _threatPanel = HudBuilder.Panel(
                "ThreatPanel",
                _root,
                new Color(0.06f, 0.025f, 0.01f, 0.88f),
                new Color(1.0f, 0.42f, 0.08f, 0.86f),
                2,
                8,
                out border,
                false);
            HudBuilder.SetLayout(
                _threatPanel.rectTransform,
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-30f, 0f),
                new Vector2(180f, 68f));

            _threatText = HudBuilder.LabelStretch(
                "ThreatLabel",
                _threatPanel.transform,
                "→  ELITE  18m",
                18,
                new Color(1.0f, 0.56f, 0.22f, 1f),
                TextAlignmentOptions.Center);
            _threatPanel.gameObject.SetActive(false);
        }

        private void BuildBossPanel()
        {
            Image border;
            _bossPanel = HudBuilder.Panel(
                "BossPanel",
                _root,
                new Color(0.025f, 0.035f, 0.045f, 0.96f),
                new Color(0.92f, 0.28f, 0.12f, 0.72f),
                2,
                6,
                out border,
                false);
            HudBuilder.PlaceTopCenter(_bossPanel.rectTransform, 0f, 160f + _safeTop, 660f, 78f, false);

            RectTransform header = HudBuilder.CreateRect(
                "BossHeader",
                _bossPanel.transform,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -13f),
                new Vector2(0f, 24f));
            HorizontalLayoutGroup headerLayout = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerLayout.childAlignment = TextAnchor.MiddleCenter;
            headerLayout.spacing = 32f;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = false;

            _bossNameText = HudBuilder.LabelStretch(
                "BossNameLabel",
                header,
                "REVENANT PRIME",
                18,
                new Color(1.0f, 0.82f, 0.42f, 1f),
                TextAlignmentOptions.Center);
            _bossPhaseText = HudBuilder.LabelStretch(
                "BossPhaseLabel",
                header,
                DzLocale.T("PHASE I // HUNT"),
                13,
                new Color(1.0f, 0.42f, 0.26f, 1f),
                TextAlignmentOptions.Center);
            _bossPhaseText.rectTransform.pivot = new Vector2(0.5f, 0.5f);

            RectTransform hpStack = HudBuilder.CreateRect(
                "BossHealthStack",
                _bossPanel.transform,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -40f),
                new Vector2(620f, 20f));

            Image ghostBorder;
            RectTransform ghostRoot = HudBuilder.Bar(
                "BossHealthGhostBar",
                hpStack,
                new Color(0.012f, 0.017f, 0.022f, 0.98f),
                4,
                new Color(0.60f, 0.22f, 0.06f, 0.92f),
                3,
                true,
                new Color(0.24f, 0.10f, 0.06f, 0.88f),
                2,
                out _bossGhostFill,
                out ghostBorder);
            HudBuilder.SetLayout(ghostRoot, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            Image hpBorder;
            RectTransform bossBar = HudBuilder.Bar(
                "BossHealthBar",
                hpStack,
                new Color(0.012f, 0.017f, 0.022f, 0f),
                4,
                new Color(0.96f, 0.58f, 0.12f, 0.98f),
                3,
                false,
                Color.clear,
                0,
                out _bossFill,
                out hpBorder);
            HudBuilder.SetLayout(bossBar, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            BuildBossNotch(hpStack, 0.30f, "BossPhaseNotch_3");
            BuildBossNotch(hpStack, 0.65f, "BossPhaseNotch_2");

            _bossGhostRatio = 1f;
            _bossPanel.gameObject.SetActive(false);
        }

        private void BuildBossNotch(Transform parent, float ratio, string name)
        {
            Image notch = HudBuilder.Image(name, parent, new Color(0.98f, 0.86f, 0.62f, 0.80f), false);
            HudBuilder.SetLayout(
                notch.rectTransform,
                new Vector2(ratio, 0f),
                new Vector2(ratio, 1f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(2f, 0f));
        }

        private void BuildControllers()
        {
            GameObject pauseHost = new GameObject("PauseMenuHost", typeof(RectTransform));
            pauseHost.GetComponent<RectTransform>().SetParent(_root, false);
            PauseMenu = pauseHost.AddComponent<PauseMenuController>();
            PauseMenu.Build();
            PauseMenu.ResumeRequested += delegate
            {
                HidePause();
                ResumeRequested?.Invoke();
            };
            PauseMenu.QuitToCampRequested += delegate
            {
                HidePause();
                CampRequested?.Invoke();
            };
            PauseMenu.MasterVolumeChanged += delegate(float v) { MasterVolumeChanged?.Invoke(v); };
            PauseMenu.SfxVolumeChanged += delegate(float v) { SfxVolumeChanged?.Invoke(v); };
            PauseMenu.MusicVolumeChanged += delegate(float v) { MusicVolumeChanged?.Invoke(v); };
            PauseMenu.HapticsChanged += delegate(bool on) { HapticsChanged?.Invoke(on); };
            PauseMenu.ReducedFlashesChanged += delegate(bool on)
            {
                SetReducedFlashes(on);
                ReducedFlashesChanged?.Invoke(on);
            };
            PauseMenu.CameraShakeChanged += delegate(bool on) { CameraShakeChanged?.Invoke(on); };
            PauseMenu.HitStopChanged += delegate(bool on) { HitStopChanged?.Invoke(on); };
            PauseMenu.ColorblindChanged += delegate(bool on)
            {
                SetColorblindSafe(on);
                ColorblindChanged?.Invoke(on);
            };
            PauseMenu.LargeTextChanged += delegate(bool on)
            {
                SetLargeText(on);
                LargeTextChanged?.Invoke(on);
            };
            PauseMenu.PerformanceModeChanged += delegate(bool on) { PerformanceModeChanged?.Invoke(on); };
            PauseMenu.SettingsChanged += delegate(GameSettingsData s) { SettingsChanged?.Invoke(s); };
            PauseMenu.SettingsSaved += delegate(GameSettingsData s) { SettingsSaved?.Invoke(s); };

            GameObject upgradeHost = new GameObject("UpgradeChoiceHost", typeof(RectTransform));
            upgradeHost.GetComponent<RectTransform>().SetParent(_root, false);
            UpgradeChoice = upgradeHost.AddComponent<UpgradeChoiceController>();
            UpgradeChoice.Build();
            UpgradeChoice.UpgradeChosen += delegate(int index) { UpgradeChosen?.Invoke(index); };
            UpgradeChoice.UpgradeRerollRequested += delegate { UpgradeRerollRequested?.Invoke(); };

            GameObject runEndHost = new GameObject("RunEndHost", typeof(RectTransform));
            runEndHost.GetComponent<RectTransform>().SetParent(_root, false);
            RunEnd = runEndHost.AddComponent<RunEndController>();
            RunEnd.Build();
            RunEnd.ReplayRequested += delegate { RestartRequested?.Invoke(); };
            RunEnd.HomeRequested += delegate { CampRequested?.Invoke(); };
            RunEnd.NextSectorRequested += delegate { NextSectorRequested?.Invoke(); };
        }

        // ------------------------------------------------------------------
        // Vital / progress / pulse
        // ------------------------------------------------------------------

        public void SetPulseState(bool readyNow, float cooldownLeft)
        {
            int readyState = readyNow ? 1 : 0;
            int tenths = readyNow ? 0 : Mathf.RoundToInt(Mathf.Max(cooldownLeft, 0f) * 10f);
            if (_pulseLabel == null || (readyState == _lastPulseReadyState && tenths == _lastPulseTenths))
            {
                return;
            }
            _lastPulseReadyState = readyState;
            _lastPulseTenths = tenths;
            if (readyNow)
            {
                _pulseLabel.text = "◈ " + DzLocale.T("PULSE // READY");
                if (_pulseVisual != null)
                {
                    _pulseVisual.SetFontColors(
                        new Color(0.88f, 0.99f, 1.0f, 1f),
                        new Color(0.96f, 1.0f, 1.0f, 1f),
                        new Color(0.72f, 0.92f, 0.98f, 1f));
                }
                if (_pulseCooldownFill != null)
                {
                    _pulseCooldownFill.fillAmount = 1f;
                    _pulseCooldownFill.color = new Color(0.62f, 0.97f, 1.0f, 1.0f);
                }
            }
            else
            {
                _pulseLabel.text = "◈ " + string.Format(
                    CultureInfo.InvariantCulture,
                    "PULSE // {0:0.0}s",
                    Mathf.Max(cooldownLeft, 0f));
                if (_pulseVisual != null)
                {
                    _pulseVisual.SetFontColors(
                        new Color(0.62f, 0.74f, 0.80f, 1f),
                        new Color(0.92f, 1.0f, 1.0f, 1f),
                        Color.white);
                }
                if (_pulseCooldownFill != null)
                {
                    _pulseCooldownFill.fillAmount = Mathf.Clamp01(1f - cooldownLeft / PulseSkill.COOLDOWN);
                    _pulseCooldownFill.color = new Color(0.42f, 0.62f, 0.70f, 0.95f);
                }
            }
        }

        public void SetDashState(bool readyNow, float cooldownLeft, float cooldownTotal = PlayerController.DASH_COOLDOWN_SECONDS)
        {
            int readyState = readyNow ? 1 : 0;
            int tenths = readyNow ? 0 : Mathf.RoundToInt(Mathf.Max(cooldownLeft, 0f) * 10f);
            int totalTenths = Mathf.RoundToInt(Mathf.Max(cooldownTotal, 0.01f) * 10f);
            if (_dashLabel == null || (readyState == _lastDashReadyState && tenths == _lastDashTenths
                && totalTenths == _lastDashTotalTenths))
            {
                return;
            }
            _lastDashReadyState = readyState;
            _lastDashTenths = tenths;
            _lastDashTotalTenths = totalTenths;
            if (readyNow)
            {
                _dashLabel.text = "⟫ " + DzLocale.T("DASH");
                if (_dashVisual != null)
                {
                    _dashVisual.SetFontColors(
                        new Color(0.86f, 0.96f, 1.0f, 1f),
                        new Color(0.96f, 1.0f, 1.0f, 1f),
                        new Color(0.72f, 0.90f, 0.98f, 1f));
                }
                if (_dashCooldownFill != null)
                {
                    _dashCooldownFill.fillAmount = 1f;
                    _dashCooldownFill.color = new Color(0.58f, 0.86f, 0.96f, 1f);
                }
            }
            else
            {
                _dashLabel.text = "⟫ " + string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:0.0}s",
                    Mathf.Max(cooldownLeft, 0f));
                if (_dashVisual != null)
                {
                    _dashVisual.SetFontColors(
                        new Color(0.56f, 0.68f, 0.74f, 1f),
                        new Color(0.92f, 1.0f, 1.0f, 1f),
                        Color.white);
                }
                if (_dashCooldownFill != null)
                {
                    _dashCooldownFill.fillAmount = Mathf.Clamp01(1f - cooldownLeft / Mathf.Max(cooldownTotal, 0.01f));
                    _dashCooldownFill.color = new Color(0.40f, 0.58f, 0.66f, 0.95f);
                }
            }
        }

        public void SetHealth(float value, float maximum)
        {
            if (value == _lastHealthShown && maximum == _lastHealthMaxShown)
            {
                return;
            }
            _lastHealthShown = value;
            _lastHealthMaxShown = maximum;
            float maxHealth = Mathf.Max(1f, maximum);
            if (_hpFill != null)
            {
                HudBuilder.SetBarFill(_hpFill, value / maxHealth);
            }
            if (_healthValueText != null)
            {
                _healthValueText.text = DzLocale.Format(
                    "HP %d / %d",
                    RoundInt(value),
                    RoundInt(maximum));
            }
            float ratio = Mathf.Clamp01(value / maxHealth);
            bool low = value > 0f && ratio <= 0.30f;
            if (_lowHealthPanel != null)
            {
                _lowHealthPanel.gameObject.SetActive(low);
                if (low && _lowHealthText != null)
                {
                    _lowHealthText.text = DzLocale.FormatRaw(
                        "%s  •  %d%%",
                        DzLocale.T("CRITICAL INTEGRITY"),
                        RoundInt(ratio * 100f));
                }
            }
        }

        public void SetProgress(int xp, int nextXp, int level, int kills, float elapsed, int threats = 0)
        {
            int total = (int)elapsed;
            if (xp == _lastProgressXp && nextXp == _lastProgressNext && level == _lastProgressLevel
                && kills == _lastProgressKills && threats == _lastProgressThreats
                && total == _lastProgressSeconds)
            {
                return;
            }
            _lastProgressXp = xp;
            _lastProgressNext = nextXp;
            _lastProgressLevel = level;
            _lastProgressKills = kills;
            _lastProgressThreats = threats;
            _lastProgressSeconds = total;
            if (_xpFill != null)
            {
                HudBuilder.SetBarFill(_xpFill, (float)xp / Mathf.Max(1, nextXp));
            }
            if (_statusText != null)
            {
                _statusText.text = DzLocale.Format(
                    "LV %d   KILLS %d   THREATS %d   %02d:%02d",
                    level,
                    kills,
                    threats,
                    total / 60,
                    total % 60);
            }
        }

        public void PulseXpCollection(int amount)
        {
            if (_xpFill == null || _xpBarRect == null)
            {
                return;
            }
            StopRoutine(ref _xpPulseRoutine);
            float strength = Mathf.Clamp01((float)amount / 35f);
            Color rewardTint = new Color(0.65f, 1.0f, 0.78f, 1f);
            if (amount >= 30)
            {
                rewardTint = new Color(1.0f, 0.76f, 0.34f, 1f);
            }
            else if (amount >= 8)
            {
                rewardTint = new Color(0.42f, 0.84f, 1.0f, 1f);
            }
            float startScaleY = 1.32f + strength * 0.24f;
            _xpBarRect.localScale = new Vector3(1f, startScaleY, 1f);
            ApplyXpTint(rewardTint);
            if (!Application.isPlaying)
            {
                _xpBarRect.localScale = Vector3.one;
                return;
            }

            _xpPulseRoutine = StartAnim(XpPulseRoutine(startScaleY, rewardTint));
        }

        private IEnumerator XpPulseRoutine(float startScaleY, Color startTint)
        {
            float elapsed = 0f;
            const float total = 0.18f;
            while (elapsed < total)
            {
                elapsed += Time.unscaledDeltaTime;
                float scaleT = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.16f));
                float colorT = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.18f));
                if (_xpBarRect != null)
                {
                    float y = Mathf.LerpUnclamped(startScaleY, 1f, scaleT);
                    _xpBarRect.localScale = new Vector3(1f, y, 1f);
                }
                ApplyXpTint(Color.Lerp(startTint, Color.white, colorT));
                yield return null;
            }
            if (_xpBarRect != null)
            {
                _xpBarRect.localScale = Vector3.one;
            }
            ApplyXpTint(Color.white);
            _xpPulseRoutine = null;
        }

        private void ApplyXpTint(Color tint)
        {
            _xpCurrentTint = tint;
            if (_xpBgImage != null)
            {
                _xpBgImage.color = HudStyle.Multiply(_xpBgBase, tint);
            }
            if (_xpFill != null)
            {
                _xpFill.color = HudStyle.Multiply(_xpFillBase, tint);
            }
            if (_xpBorderImage != null)
            {
                _xpBorderImage.color = HudStyle.Multiply(_xpBorderBase, tint);
            }
        }

        // ------------------------------------------------------------------
        // Wave banner
        // ------------------------------------------------------------------

        public void SetWave(string text)
        {
            if (_waveText == null)
            {
                return;
            }
            string waveText = text ?? string.Empty;
            if (waveText == _currentWaveText)
            {
                return;
            }
            _currentWaveText = waveText;
            _waveText.text = waveText;
            PulseWaveTransition(waveText);
        }

        private void PulseWaveTransition(string text)
        {
            if (_wavePanelRect == null || _waveText == null)
            {
                return;
            }
            StopRoutine(ref _waveTransitionRoutine);
            bool urgent = text.Contains("BOSS") || text.Contains("OVERRUN");
            Color accent = urgent
                ? new Color(1.0f, 0.34f, 0.12f, 1f)
                : new Color(0.22f, 0.76f, 0.94f, 1f);
            _wavePanelRect.localScale = new Vector3(0.94f, 0.94f, 1f);
            Color startColor = Color.Lerp(accent, Color.white, 0.16f);
            _waveText.color = startColor;
            Color targetColor = new Color(0.90f, 0.95f, 0.98f, 1f);
            if (!Application.isPlaying)
            {
                _wavePanelRect.localScale = Vector3.one;
                _waveText.color = targetColor;
                return;
            }
            _waveTransitionRoutine = StartAnim(WaveTransitionRoutine(startColor, targetColor));
        }

        private IEnumerator WaveTransitionRoutine(Color startColor, Color targetColor)
        {
            float elapsed = 0f;
            while (elapsed < 0.36f)
            {
                elapsed += Time.unscaledDeltaTime;
                float scaleT = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.24f));
                float colorT = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.36f));
                if (_wavePanelRect != null)
                {
                    float s = Mathf.LerpUnclamped(0.94f, 1f, scaleT);
                    _wavePanelRect.localScale = new Vector3(s, s, 1f);
                }
                if (_waveText != null)
                {
                    _waveText.color = Color.Lerp(startColor, targetColor, colorT);
                }
                yield return null;
            }
            if (_wavePanelRect != null)
            {
                _wavePanelRect.localScale = Vector3.one;
            }
            if (_waveText != null)
            {
                _waveText.color = targetColor;
            }
            _waveTransitionRoutine = null;
        }

        public void SetWavePhase(string phaseText)
        {
            if (_wavePhaseText == null)
            {
                return;
            }
            string text = phaseText ?? string.Empty;
            if (text == _currentWavePhaseText)
            {
                return;
            }
            bool first = string.IsNullOrEmpty(_currentWavePhaseText);
            _currentWavePhaseText = text;
            _wavePhaseText.text = text;
            if (first)
            {
                return;
            }
            StopRoutine(ref _wavePhaseRoutine);
            _wavePhaseText.color = HudStyle.WithAlpha(_wavePhaseBaseColor, 0.45f);
            if (!Application.isPlaying)
            {
                _wavePhaseText.color = _wavePhaseBaseColor;
                return;
            }
            _wavePhaseRoutine = StartAnim(WavePhaseRoutine());
        }

        private IEnumerator WavePhaseRoutine()
        {
            float elapsed = 0f;
            while (elapsed < 0.32f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.32f));
                if (_wavePhaseText != null)
                {
                    _wavePhaseText.color = HudStyle.WithAlpha(_wavePhaseBaseColor, Mathf.Lerp(0.45f, 1f, t));
                }
                yield return null;
            }
            if (_wavePhaseText != null)
            {
                _wavePhaseText.color = _wavePhaseBaseColor;
            }
            _wavePhaseRoutine = null;
        }

        public void ApplyStageAccent(Color accent)
        {
            _wavePhaseBaseColor = Color.Lerp(accent, Color.white, 0.30f);
            if (_wavePhaseText != null)
            {
                _wavePhaseText.color = _wavePhaseBaseColor;
            }
            Color vitalBorder = new Color(accent.r * 0.62f, accent.g * 0.66f, accent.b * 0.74f, 0.70f);
            if (_vitalBorder != null)
            {
                _vitalBorder.color = vitalBorder;
            }
            if (_vitalLeftAccent != null)
            {
                _vitalLeftAccent.color = vitalBorder;
            }
            if (_waveBorder != null)
            {
                _waveBorder.color = new Color(accent.r, accent.g, accent.b, 0.52f);
            }
            if (_pauseVisual != null)
            {
                _pauseVisual.SetBorderColors(
                    new Color(accent.r, accent.g, accent.b, 0.48f),
                    new Color(accent.r, accent.g, accent.b, 0.85f),
                    new Color(accent.r, accent.g, accent.b, 0.85f));
            }
            _xpBorderBase = new Color(accent.r, accent.g, accent.b, 0.62f);
            ApplyXpTint(_xpCurrentTint);
        }

        // ------------------------------------------------------------------
        // Kill chain / pickups / evolution toast
        // ------------------------------------------------------------------

        public void ShowKillChain(int chainCount)
        {
            if (_killChainText == null || chainCount < 2)
            {
                return;
            }
            StopRoutine(ref _killChainRoutine);
            bool overdrive = chainCount >= 5;
            _killChainText.text = string.Format(
                CultureInfo.InvariantCulture,
                overdrive ? "OVERDRIVE  x{0}" : "KILL CHAIN  x{0}",
                chainCount);
            Color color = new Color(1.0f, 0.78f, 0.30f, 1f);
            if (chainCount >= 20)
            {
                color = new Color(1.0f, 0.24f, 0.12f, 1f);
            }
            else if (chainCount >= 10)
            {
                color = new Color(1.0f, 0.50f, 0.16f, 1f);
            }
            else if (overdrive)
            {
                color = new Color(1.0f, 0.86f, 0.32f, 1f);
            }
            _killChainBaseColor = color;
            _killChainText.color = color;
            _killChainText.gameObject.SetActive(true);
            float pop = chainCount % 5 == 0 ? 1.22f : 1.08f;
            _killChainText.rectTransform.localScale = new Vector3(pop, pop, 1f);
            if (!Application.isPlaying)
            {
                _killChainText.rectTransform.localScale = Vector3.one;
                return;
            }
            _killChainRoutine = StartAnim(KillChainPopRoutine(pop));
        }

        private IEnumerator KillChainPopRoutine(float pop)
        {
            float elapsed = 0f;
            while (elapsed < 0.16f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.16f));
                if (_killChainText != null)
                {
                    float s = Mathf.LerpUnclamped(pop, 1f, t);
                    _killChainText.rectTransform.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }
            if (_killChainText != null)
            {
                _killChainText.rectTransform.localScale = Vector3.one;
            }
            _killChainRoutine = null;
        }

        public void ClearKillChain()
        {
            if (_killChainText == null || !_killChainText.gameObject.activeSelf)
            {
                return;
            }
            StopRoutine(ref _killChainRoutine);
            if (!Application.isPlaying)
            {
                HideKillChain();
                return;
            }
            _killChainRoutine = StartAnim(KillChainFadeRoutine());
        }

        private IEnumerator KillChainFadeRoutine()
        {
            float elapsed = 0f;
            while (elapsed < 0.22f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_killChainText != null)
                {
                    _killChainText.color = HudStyle.WithAlpha(_killChainBaseColor, 1f - Mathf.Clamp01(elapsed / 0.22f));
                }
                yield return null;
            }
            if (_killChainText != null)
            {
                _killChainText.gameObject.SetActive(false);
                _killChainText.color = _killChainBaseColor;
                _killChainText.rectTransform.localScale = Vector3.one;
            }
            _killChainRoutine = null;
        }

        public void HideKillChain()
        {
            StopRoutine(ref _killChainRoutine);
            if (_killChainText != null)
            {
                _killChainText.gameObject.SetActive(false);
                _killChainText.color = HudStyle.WithAlpha(_killChainBaseColor, 1f);
                _killChainText.rectTransform.localScale = Vector3.one;
            }
        }

        public void ShowHealthPickup(int healed)
        {
            if (_pickupToast != null)
            {
                StopRoutine(ref _pickupToastRoutine);
                _pickupToast.text = HudStyle.IsFrench()
                    ? string.Format(CultureInfo.InvariantCulture, "MEDKIT  +{0} PV", healed)
                    : string.Format(CultureInfo.InvariantCulture, "MEDKIT  +{0} HP", healed);
                _pickupToast.gameObject.SetActive(true);
                _pickupToast.color = HudStyle.WithAlpha(new Color(0.46f, 1.0f, 0.72f, 1f), 1f);
                _pickupToast.rectTransform.localScale = new Vector3(1.12f, 1.12f, 1f);
                _pickupToastRoutine = StartAnim(PickupToastRoutine());
            }
            if (_hpFill != null)
            {
                StopRoutine(ref _healthPickupColorRoutine);
                Color green = new Color(0.30f, 1.0f, 0.60f, 0.98f);
                _hpFill.color = green;
                _healthPickupColorRoutine = StartAnim(HealthPickupColorRoutine(green));
            }
        }

        private IEnumerator PickupToastRoutine()
        {
            float elapsed = 0f;
            while (elapsed < 0.16f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.16f));
                if (_pickupToast != null)
                {
                    float s = Mathf.LerpUnclamped(1.12f, 1f, t);
                    _pickupToast.rectTransform.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }
            if (_pickupToast != null)
            {
                _pickupToast.rectTransform.localScale = Vector3.one;
            }
            yield return new WaitForSecondsRealtime(0.68f);
            elapsed = 0f;
            Color start = new Color(0.46f, 1.0f, 0.72f, 1f);
            while (elapsed < 0.18f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_pickupToast != null)
                {
                    _pickupToast.color = HudStyle.WithAlpha(start, 1f - Mathf.Clamp01(elapsed / 0.18f));
                }
                yield return null;
            }
            if (_pickupToast != null)
            {
                _pickupToast.gameObject.SetActive(false);
                _pickupToast.color = start;
            }
            _pickupToastRoutine = null;
        }

        private IEnumerator HealthPickupColorRoutine(Color green)
        {
            yield return new WaitForSecondsRealtime(0.28f);
            float elapsed = 0f;
            while (elapsed < 0.48f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.48f));
                if (_hpFill != null)
                {
                    _hpFill.color = Color.Lerp(green, _hpBaseColor, t);
                }
                yield return null;
            }
            if (_hpFill != null)
            {
                _hpFill.color = _hpBaseColor;
            }
            _healthPickupColorRoutine = null;
        }

        public void HideHealthPickup()
        {
            StopRoutine(ref _pickupToastRoutine);
            if (_pickupToast != null)
            {
                _pickupToast.gameObject.SetActive(false);
                _pickupToast.color = new Color(0.46f, 1.0f, 0.72f, 1f);
                _pickupToast.rectTransform.localScale = Vector3.one;
            }
            StopRoutine(ref _healthPickupColorRoutine);
            if (_hpFill != null)
            {
                _hpFill.color = _hpBaseColor;
            }
        }

        public void ShowEvolutionToast(string title, string detail, string prefix = "EVOLUTION ONLINE")
        {
            if (_evolutionPanel == null)
            {
                return;
            }
            StopRoutine(ref _evolutionRoutine);
            _evolutionTitle.text = (prefix ?? string.Empty) + "  //  " + (title ?? string.Empty);
            _evolutionDetail.text = detail ?? string.Empty;
            _evolutionPanel.gameObject.SetActive(true);
            if (_evolutionGroup != null)
            {
                _evolutionGroup.alpha = 0f;
            }
            if (_evolutionRect != null)
            {
                _evolutionRect.localScale = new Vector3(0.94f, 0.94f, 1f);
            }
            if (!Application.isPlaying)
            {
                if (_evolutionGroup != null)
                {
                    _evolutionGroup.alpha = 1f;
                }
                if (_evolutionRect != null)
                {
                    _evolutionRect.localScale = Vector3.one;
                }
                return;
            }
            _evolutionRoutine = StartAnim(EvolutionToastRoutine());
        }

        private IEnumerator EvolutionToastRoutine()
        {
            float elapsed = 0f;
            const float introDuration = 0.18f;
            while (elapsed < introDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_evolutionGroup != null)
                {
                    _evolutionGroup.alpha = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.12f));
                }
                if (_evolutionRect != null)
                {
                    float t = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.18f));
                    float s = Mathf.LerpUnclamped(0.94f, 1f, t);
                    _evolutionRect.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }
            if (_evolutionGroup != null)
            {
                _evolutionGroup.alpha = 1f;
            }
            if (_evolutionRect != null)
            {
                _evolutionRect.localScale = Vector3.one;
            }
            yield return new WaitForSecondsRealtime(1.15f);
            float fade = 0f;
            while (fade < 0.32f)
            {
                fade += Time.unscaledDeltaTime;
                if (_evolutionGroup != null)
                {
                    float t = HudTween.OutQuad(Mathf.Clamp01(fade / 0.32f));
                    _evolutionGroup.alpha = 1f - t;
                }
                yield return null;
            }
            if (_evolutionGroup != null)
            {
                _evolutionGroup.alpha = 0f;
            }
            if (_evolutionPanel != null)
            {
                _evolutionPanel.gameObject.SetActive(false);
            }
            _evolutionRoutine = null;
        }

        public void HideEvolutionToast()
        {
            StopRoutine(ref _evolutionRoutine);
            if (_evolutionPanel != null)
            {
                _evolutionPanel.gameObject.SetActive(false);
            }
            if (_evolutionGroup != null)
            {
                _evolutionGroup.alpha = 1f;
            }
            if (_evolutionRect != null)
            {
                _evolutionRect.localScale = Vector3.one;
            }
        }

        // ------------------------------------------------------------------
        // Damage feedback / boss / threats
        // ------------------------------------------------------------------

        public void ShowImpactFlash(bool critical, bool killed, bool boss)
        {
            if (_impactImage == null)
            {
                return;
            }
            StopRoutine(ref _impactRoutine);
            float alpha = 0.055f;
            Color tint = new Color(0.68f, 0.90f, 1.0f, alpha);
            if (critical)
            {
                alpha = 0.10f;
                tint = new Color(1.0f, 0.74f, 0.20f, alpha);
            }
            if (killed)
            {
                alpha = Mathf.Max(alpha, 0.13f);
                tint = new Color(1.0f, 0.38f, 0.16f, alpha);
            }
            if (boss)
            {
                alpha = Mathf.Max(alpha, 0.18f);
                tint = new Color(1.0f, 0.12f, 0.055f, alpha);
            }
            if (_reducedFlashes)
            {
                tint.a *= 0.32f;
            }
            Color start = tint;
            _impactImage.color = start;
            _impactImage.gameObject.SetActive(true);
            float duration = _reducedFlashes
                ? (boss ? 0.07f : 0.055f)
                : (boss ? 0.16f : 0.11f);
            _impactRoutine = StartAnim(ImpactFlashRoutine(start, duration));
        }

        private IEnumerator ImpactFlashRoutine(Color start, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_impactImage != null)
                {
                    _impactImage.color = HudStyle.WithAlpha(start, start.a * (1f - Mathf.Clamp01(elapsed / duration)));
                }
                yield return null;
            }
            if (_impactImage != null)
            {
                _impactImage.gameObject.SetActive(false);
                _impactImage.color = HudStyle.WithAlpha(start, 0f);
            }
            _impactRoutine = null;
        }

        public void PulseDamageScreen()
        {
            if (_vignetteImage == null)
            {
                return;
            }
            StopRoutine(ref _vignetteRoutine);
            _vignetteImage.gameObject.SetActive(true);
            float startAlpha = _vignetteBase.a * (_reducedFlashes ? 0.32f : 1f);
            _vignetteImage.color = HudStyle.WithAlpha(_vignetteBase, startAlpha);
            float duration = _reducedFlashes ? 0.12f : 0.26f;
            _vignetteRoutine = StartAnim(DamageVignetteRoutine(startAlpha, duration));
        }

        private IEnumerator DamageVignetteRoutine(float startAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_vignetteImage != null)
                {
                    float t = HudTween.OutQuad(Mathf.Clamp01(elapsed / duration));
                    _vignetteImage.color = HudStyle.WithAlpha(_vignetteBase, Mathf.Lerp(startAlpha, 0f, t));
                }
                yield return null;
            }
            if (_vignetteImage != null)
            {
                _vignetteImage.gameObject.SetActive(false);
                _vignetteImage.color = _vignetteBase;
            }
            _vignetteRoutine = null;
        }

        public void PulseDirectionalDamage(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }
            _arcDirection = direction.normalized;
            _arcReduced = _reducedFlashes;
            _arcStrength = 1f;
            if (_arcRoot != null)
            {
                _arcRoot.gameObject.SetActive(true);
                float angle = Mathf.Atan2(-_arcDirection.y, _arcDirection.x) * Mathf.Rad2Deg;
                _arcRoot.localEulerAngles = new Vector3(0f, 0f, angle);
            }
            ApplyArcVisual();
        }

        private void Update()
        {
            if (_arcStrength > 0f)
            {
                _arcStrength = Mathf.Max(0f, _arcStrength - Mathf.Max(Time.deltaTime, 0f) * (_arcReduced ? 3.2f : 2.0f));
                if (_arcStrength <= 0f)
                {
                    ClearDirectionalDamage();
                }
                else
                {
                    ApplyArcVisual();
                }
            }
        }

        private void ApplyArcVisual()
        {
            if (_arcRoot == null)
            {
                return;
            }
            float alpha = (_arcReduced ? 0.55f : 1f) * _arcStrength;
            Color outerColor = _colorblindSafe
                ? new Color(1.0f, 0.62f, 0.08f, alpha)
                : new Color(1.0f, 0.14f, 0.06f, alpha);
            Color coreColor = _colorblindSafe
                ? new Color(0.72f, 0.92f, 1.0f, alpha * 0.92f)
                : new Color(1.0f, 0.80f, 0.58f, alpha * 0.92f);
            if (_arcShadow != null)
            {
                _arcShadow.color = new Color(0.02f, 0.01f, 0.01f, 0.62f * alpha);
            }
            if (_arcOuter != null)
            {
                _arcOuter.color = outerColor;
            }
            if (_arcCore != null)
            {
                _arcCore.color = coreColor;
            }
        }

        private void ClearDirectionalDamage()
        {
            _arcStrength = 0f;
            if (_arcRoot != null)
            {
                _arcRoot.gameObject.SetActive(false);
            }
        }

        public void SetOffscreenThreat(Vector2 direction, string threatKind, float distance)
        {
            if (_threatPanel == null || _threatText == null)
            {
                return;
            }
            if (direction.sqrMagnitude < 0.001f)
            {
                HideOffscreenThreat();
                return;
            }
            Vector2 normalized = direction.normalized;
            string arrow = DirectionArrow(normalized);
            _threatText.text = string.Format(
                CultureInfo.InvariantCulture,
                "{0}  {1}  {2}m",
                arrow,
                (threatKind ?? string.Empty).ToUpperInvariant(),
                RoundInt(distance));
            _threatPanel.gameObject.SetActive(true);
        }

        public void HideOffscreenThreat()
        {
            if (_threatPanel != null)
            {
                _threatPanel.gameObject.SetActive(false);
            }
        }

        private static string DirectionArrow(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x);
            int octant = (int)Math.Round(angle / (Mathf.PI / 4f), MidpointRounding.AwayFromZero);
            switch (octant)
            {
                case 0:
                    return "→";
                case 1:
                    return "↘";
                case 2:
                    return "↓";
                case 3:
                    return "↙";
                case 4:
                case -4:
                    return "←";
                case -3:
                    return "↖";
                case -2:
                    return "↑";
                case -1:
                    return "↗";
                default:
                    return "→";
            }
        }

        public void ShowBoss(string bossName, float maximum)
        {
            if (_bossPanel == null)
            {
                return;
            }
            _bossHpMax = Mathf.Max(1f, maximum);
            if (_bossNameText != null)
            {
                _bossNameText.text = bossName ?? string.Empty;
            }
            StopRoutine(ref _bossGhostRoutine);
            StopRoutine(ref _bossPhaseRoutine);
            HudBuilder.SetBarFill(_bossFill, 1f);
            _bossGhostRatio = 1f;
            HudBuilder.SetBarFill(_bossGhostFill, 1f);
            if (_bossPhaseText != null)
            {
                _bossPhaseText.text = DzLocale.T("THREAT LOCK");
                _bossPhaseBaseColor = new Color(1.0f, 0.62f, 0.22f, 1f);
                _bossPhaseText.color = _bossPhaseBaseColor;
                _bossPhaseText.rectTransform.localScale = Vector3.one;
            }
            if (_bossFill != null)
            {
                _bossFill.color = new Color(0.96f, 0.58f, 0.12f, 0.98f);
            }
            _bossPanel.gameObject.SetActive(true);
        }

        public void SetBossHealth(float value, float maximum)
        {
            if (_bossPanel == null || _bossFill == null)
            {
                return;
            }
            _bossHpMax = Mathf.Max(1f, maximum);
            float clamped = Mathf.Clamp(value, 0f, _bossHpMax);
            float ratio = clamped / _bossHpMax;
            HudBuilder.SetBarFill(_bossFill, ratio);

            if (_bossGhostFill != null)
            {
                if (_bossGhostRatio < ratio)
                {
                    _bossGhostRatio = ratio;
                    HudBuilder.SetBarFill(_bossGhostFill, _bossGhostRatio);
                }
                StopRoutine(ref _bossGhostRoutine);
                float startRatio = _bossGhostRatio;
                if (!Application.isPlaying)
                {
                    _bossGhostRatio = ratio;
                    HudBuilder.SetBarFill(_bossGhostFill, ratio);
                }
                else
                {
                    _bossGhostRoutine = StartAnim(BossGhostRoutine(startRatio, ratio));
                }
            }

            StopRoutine(ref _bossPhaseRoutine);
            if (_bossPhaseText != null)
            {
                if (ratio <= 0.30f)
                {
                    _bossPhaseText.text = DzLocale.T("PHASE III // EXECUTE");
                    _bossPhaseBaseColor = new Color(1.0f, 0.18f, 0.18f, 1f);
                }
                else if (ratio <= 0.65f)
                {
                    _bossPhaseText.text = DzLocale.T("PHASE II // ENRAGED");
                    _bossPhaseBaseColor = new Color(1.0f, 0.42f, 0.18f, 1f);
                }
                else
                {
                    _bossPhaseText.text = DzLocale.T("PHASE I // HUNT");
                    _bossPhaseBaseColor = new Color(1.0f, 0.68f, 0.28f, 1f);
                }
                _bossPhaseText.color = _bossPhaseBaseColor;
                _bossPhaseText.rectTransform.localScale = Vector3.one;
            }

            if (ratio <= 0.30f)
            {
                _bossFill.color = new Color(0.96f, 0.16f, 0.055f, 0.98f);
            }
            else if (ratio <= 0.65f)
            {
                _bossFill.color = new Color(0.98f, 0.34f, 0.075f, 0.98f);
            }
            else
            {
                _bossFill.color = new Color(0.96f, 0.58f, 0.12f, 0.98f);
            }

            if (clamped <= 0f)
            {
                StopRoutine(ref _bossGhostRoutine);
                _bossPanel.gameObject.SetActive(false);
            }
        }

        private IEnumerator BossGhostRoutine(float startRatio, float targetRatio)
        {
            yield return new WaitForSecondsRealtime(0.14f);
            float elapsed = 0f;
            while (elapsed < 0.42f)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.42f));
                _bossGhostRatio = Mathf.LerpUnclamped(startRatio, targetRatio, t);
                HudBuilder.SetBarFill(_bossGhostFill, _bossGhostRatio);
                yield return null;
            }
            _bossGhostRatio = targetRatio;
            HudBuilder.SetBarFill(_bossGhostFill, _bossGhostRatio);
            _bossGhostRoutine = null;
        }

        public void PulseBossPhase(int phase)
        {
            if (_bossPhaseText == null)
            {
                return;
            }
            StopRoutine(ref _bossPhaseRoutine);
            Color phaseColor = phase == 2
                ? new Color(1.0f, 0.44f, 0.18f, 1f)
                : new Color(1.0f, 0.12f, 0.15f, 1f);
            _bossPhaseBaseColor = phaseColor;
            Color startColor = Color.Lerp(phaseColor, Color.white, 0.18f);
            _bossPhaseText.color = startColor;
            _bossPhaseText.rectTransform.localScale = new Vector3(1.10f, 1.10f, 1f);
            if (!Application.isPlaying)
            {
                _bossPhaseText.color = phaseColor;
                _bossPhaseText.rectTransform.localScale = Vector3.one;
                return;
            }
            _bossPhaseRoutine = StartAnim(BossPhasePulseRoutine(startColor, phaseColor));
        }

        private IEnumerator BossPhasePulseRoutine(Color startColor, Color phaseColor)
        {
            float elapsed = 0f;
            while (elapsed < 0.34f)
            {
                elapsed += Time.unscaledDeltaTime;
                float scaleT = HudTween.OutBack(Mathf.Clamp01(elapsed / 0.34f));
                float colorT = HudTween.OutQuad(Mathf.Clamp01(elapsed / 0.34f));
                if (_bossPhaseText != null)
                {
                    float s = Mathf.LerpUnclamped(1.10f, 1f, scaleT);
                    _bossPhaseText.rectTransform.localScale = new Vector3(s, s, 1f);
                    _bossPhaseText.color = Color.Lerp(startColor, phaseColor, colorT);
                }
                yield return null;
            }
            if (_bossPhaseText != null)
            {
                _bossPhaseText.rectTransform.localScale = Vector3.one;
                _bossPhaseText.color = phaseColor;
            }
            _bossPhaseRoutine = null;
        }

        public void HideBoss()
        {
            StopRoutine(ref _bossGhostRoutine);
            StopRoutine(ref _bossPhaseRoutine);
            if (_bossPanel != null)
            {
                _bossPanel.gameObject.SetActive(false);
            }
        }

        // ------------------------------------------------------------------
        // Touch stick / onboarding / toggles
        // ------------------------------------------------------------------

        public void ShowTouchStick(Vector2 origin)
        {
            if (_touchStickRoot == null || _touchStickKnob == null)
            {
                return;
            }
            Vector2 viewport = GetViewportSize();
            const float half = 56f;
            float x = Mathf.Clamp(origin.x, half + 8f, Mathf.Max(half + 8f, viewport.x - half - 8f));
            float y = Mathf.Clamp(origin.y, half + 8f, Mathf.Max(half + 8f, viewport.y - half - 8f));
            _touchStickRoot.anchoredPosition = new Vector2(x - half, -(y - half));
            _touchStickKnob.anchoredPosition = new Vector2(35f, -35f);
            _touchStickRoot.gameObject.SetActive(true);
        }

        public void UpdateTouchStick(Vector2 origin, Vector2 inputVector)
        {
            if (_touchStickRoot == null || _touchStickKnob == null)
            {
                return;
            }
            if (!_touchStickRoot.gameObject.activeSelf)
            {
                ShowTouchStick(origin);
            }
            const float travelRadius = (112f - 42f) * 0.5f - 4f;
            Vector2 displacement = Vector2.ClampMagnitude(inputVector, 1f) * Mathf.Max(travelRadius, 0f);
            _touchStickKnob.anchoredPosition = new Vector2(35f + displacement.x, -35f - displacement.y);
        }

        public void HideTouchStick()
        {
            if (_touchStickRoot != null)
            {
                _touchStickRoot.gameObject.SetActive(false);
            }
        }

        private Vector2 GetViewportSize()
        {
            if (_root != null)
            {
                Rect rect = _root.rect;
                if (rect.width > 1f && rect.height > 1f)
                {
                    return new Vector2(rect.width, rect.height);
                }
            }
            return new Vector2(HudStyle.DESIGN_WIDTH, HudStyle.DESIGN_HEIGHT);
        }

        public void ShowOnboardingHint(string text = "")
        {
            if (_onboardingPanel == null)
            {
                return;
            }
            if (!string.IsNullOrEmpty(text) && _onboardingLabel != null)
            {
                _onboardingLabel.text = text;
            }
            StopRoutine(ref _tutorialHintRoutine);
            _onboardingPanel.gameObject.SetActive(true);
        }

        public void ShowTutorialHint(string text, float duration = 4.5f)
        {
            if (_onboardingPanel == null || _onboardingLabel == null)
            {
                return;
            }
            _onboardingLabel.text = text ?? string.Empty;
            _onboardingPanel.gameObject.SetActive(true);
            StopRoutine(ref _tutorialHintRoutine);
            _tutorialHintRoutine = StartAnim(TutorialHintRoutine(duration));
        }

        private IEnumerator TutorialHintRoutine(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            HideOnboardingHint();
        }

        public void HideOnboardingHint()
        {
            StopRoutine(ref _tutorialHintRoutine);
            if (_onboardingPanel != null)
            {
                _onboardingPanel.gameObject.SetActive(false);
            }
        }

        public void SetColorblindSafe(bool enabled)
        {
            _colorblindSafe = enabled;
            if (_lowHealthText != null)
            {
                _lowHealthText.color = enabled
                    ? new Color(0.55f, 0.86f, 1.0f, 1f)
                    : new Color(1.0f, 0.48f, 0.36f, 1f);
            }
            if (PauseMenu != null)
            {
                PauseMenu.SyncColorblind(enabled);
            }
            ApplyArcVisual();
        }

        public void SetReducedFlashes(bool enabled)
        {
            _reducedFlashes = enabled;
            if (PauseMenu != null)
            {
                PauseMenu.SyncReducedFlashes(enabled);
            }
        }

        public void SetLargeText(bool enabled)
        {
            HudStyle.ApplyLargeText(_root, enabled);
            if (PauseMenu != null)
            {
                PauseMenu.SyncLargeText(enabled);
                PauseMenu.ApplyLargeText(enabled);
            }
            if (UpgradeChoice != null)
            {
                UpgradeChoice.ApplyLargeText(enabled);
            }
            if (RunEnd != null)
            {
                RunEnd.ApplyLargeText(enabled);
            }
        }

        // ------------------------------------------------------------------
        // Overlay integration
        // ------------------------------------------------------------------

        public void ShowUpgrade(IList<UpgradePresentation> items, int rerollsAvailable = 0)
        {
            HideEvolutionToast();
            Build();
            if (UpgradeChoice != null)
            {
                UpgradeChoice.Show(items, rerollsAvailable);
            }
        }

        public void ShowUpgrade(IList<string> ids, string affinity, int rerollsAvailable = 0)
        {
            HideEvolutionToast();
            Build();
            if (UpgradeChoice != null)
            {
                UpgradeChoice.Show(ids, affinity, rerollsAvailable);
            }
        }

        public void HideUpgrade()
        {
            if (UpgradeChoice != null)
            {
                UpgradeChoice.Hide();
            }
        }

        public void ShowPause(string buildSummary = null)
        {
            Build();
            if (PauseMenu != null)
            {
                PauseMenu.Show(buildSummary);
            }
        }

        public void HidePause()
        {
            if (PauseMenu != null)
            {
                PauseMenu.Hide();
            }
        }

        public void HideRunEnd()
        {
            if (RunEnd != null)
            {
                RunEnd.Hide();
            }
        }

        private void PrepareForRunEnd()
        {
            HideKillChain();
            HideHealthPickup();
            HideEvolutionToast();
            HideUpgrade();
            HidePause();
            HideBoss();
            HideTouchStick();
            HideOnboardingHint();
            HideOffscreenThreat();
            if (_impactImage != null)
            {
                StopRoutine(ref _impactRoutine);
                _impactImage.gameObject.SetActive(false);
            }
            if (_vignetteImage != null)
            {
                StopRoutine(ref _vignetteRoutine);
                _vignetteImage.gameObject.SetActive(false);
                _vignetteImage.color = _vignetteBase;
            }
            ClearDirectionalDamage();
            if (_lowHealthPanel != null)
            {
                _lowHealthPanel.gameObject.SetActive(false);
            }
        }

        public void ShowGameOver(int kills, int level, float elapsed)
        {
            Build();
            PrepareForRunEnd();
            if (_waveText != null)
            {
                _waveText.text = DzLocale.T("RUN TERMINATED");
            }
            if (RunEnd != null)
            {
                RunEnd.ShowDefeat(kills, level, elapsed);
            }
        }

        public void ShowRunResult(
            bool won,
            int kills,
            int level,
            float elapsed,
            int scrap = 0,
            bool newBest = false,
            BestRunRecord bestRecord = null,
            string unlockTitle = "",
            string rank = "",
            string threatTitle = "",
            string extraUnlockLine = "")
        {
            Build();
            PrepareForRunEnd();
            if (_waveText != null)
            {
                _waveText.text = won ? DzLocale.T("SECTOR CLEARED") : DzLocale.T("RUN TERMINATED");
            }
            if (RunEnd != null)
            {
                RunEnd.ShowResult(
                    won,
                    kills,
                    level,
                    elapsed,
                    scrap,
                    newBest,
                    bestRecord,
                    unlockTitle,
                    rank,
                    threatTitle,
                    extraUnlockLine,
                    null);
            }
        }

        /// <summary>Run-end overload driven by MetaProgression.GrantRun (adds milestone/contract toasts).</summary>
        public void ShowRunResult(
            bool won,
            int kills,
            int level,
            float elapsed,
            RunGrantResult grant,
            string stageId = null,
            int threatLevel = 0,
            string threatTitle = null)
        {
            Build();
            PrepareForRunEnd();
            if (_waveText != null)
            {
                if (stageId == StageCatalog.EndlessId)
                {
                    _waveText.text = DzLocale.T("OVERTIME TERMINATED");
                }
                else
                {
                    _waveText.text = won ? DzLocale.T("SECTOR CLEARED") : DzLocale.T("RUN TERMINATED");
                }
            }
            if (RunEnd != null)
            {
                RunEnd.ShowGrant(won, kills, level, elapsed, grant, stageId, threatLevel, threatTitle);
            }
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private static int RoundInt(float value)
        {
            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }

        private Coroutine StartAnim(IEnumerator routine)
        {
            if (!Application.isPlaying)
            {
                return null;
            }
            return StartCoroutine(routine);
        }

        private void StopRoutine(ref Coroutine routine)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }
        }
    }
}
