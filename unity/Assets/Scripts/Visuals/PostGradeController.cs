using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Runtime hand-off between PostGradeController and the full-screen URP renderer feature
    /// (which may live in the editor assembly). The feature renders this material when set.
    /// </summary>
    public static class DzPostGradeState
    {
        public static Material ActiveMaterial;
    }

    /// <summary>
    /// Port of godot/scripts/PostGrade.gd (DZPostGrade) to URP 17.
    /// Global Volume (Bloom threshold 1.05 / intensity 0.68, ColorAdjustments contrast 1.12
    /// saturation 1.12, Vignette 0.17-0.25, ChromaticAberration <= 0.07) plus the DZPostGrade
    /// full-screen material parameters (tint, grain, aberration, weather, pressure, overdrive,
    /// low health, damage flash, boss pressure, colorblind safe, fake bloom 0.15, reduced FX).
    /// </summary>
    public sealed class PostGradeController : MonoBehaviour
    {
        // Godot Environment glow constants (Main._build_world).
        public const float BloomThreshold = 1.05f;
        public const float BloomIntensity = 0.68f;
        public const float BloomStrength = 0.90f;
        public const float BloomBloom = 0.03f;

        // Godot adjustment values.
        public const float Contrast = 1.12f;
        public const float Saturation = 1.12f;

        public const float VignetteMin = 0.17f;
        public const float VignetteMax = 0.25f;
        public const float MaxAberration = 0.07f;
        public const float ShaderBloomStrength = 0.15f;
        public const float WeatherReducedScale = 0.5f;
        public const float FilmCurve = 0.65f;
        public const float ShaderBloomThreshold = 0.58f;

        public SectorTheme Theme { get; private set; }
        public Volume Volume { get; private set; }
        public VolumeProfile Profile { get; private set; }
        public Material GradeMaterial { get { return _gradeMaterial; } }
        public Bloom BloomOverride { get; private set; }
        public ColorAdjustments ColorAdjustmentsOverride { get; private set; }
        public Vignette VignetteOverride { get; private set; }
        public ChromaticAberration ChromaticAberrationOverride { get; private set; }
        public bool ReducedFlashes { get; private set; }
        public float Pressure { get; private set; }
        public float OverdriveValue { get { return _overdrive; } }
        public float DamageFlash { get { return _damageFlash; } }
        public bool ColorblindSafe { get { return _colorblindSafe; } }
        public float Clock { get { return _clock; } }

        private Material _gradeMaterial;
        private VolumeProfile _profile;
        private float _clock;
        private float _damageFlash;
        private bool _colorblindSafe;
        private float _lowHealth;
        private float _overdrive;
        private float _overdriveTarget;
        private float _weatherBase = 0.30f;
        private float _weatherScale = 1f;
        private float _bossPressure;
        private float _waveStrength;
        private float _waveRadius;
        private int _lastBossPhase;
        private bool _configured;

        private static readonly int TintId = Shader.PropertyToID("_Tint");
        private static readonly int VignetteStrengthId = Shader.PropertyToID("_VignetteStrength");
        private static readonly int GrainStrengthId = Shader.PropertyToID("_GrainStrength");
        private static readonly int AberrationId = Shader.PropertyToID("_Aberration");
        private static readonly int DamageFlashId = Shader.PropertyToID("_DamageFlash");
        private static readonly int PressureId = Shader.PropertyToID("_Pressure");
        private static readonly int LowHealthId = Shader.PropertyToID("_LowHealth");
        private static readonly int LowHealthPulseId = Shader.PropertyToID("_LowHealthPulse");
        private static readonly int TimeOffsetId = Shader.PropertyToID("_TimeOffset");
        private static readonly int WeatherModeId = Shader.PropertyToID("_WeatherMode");
        private static readonly int WeatherIntensityId = Shader.PropertyToID("_WeatherIntensity");
        private static readonly int WeatherSpeedId = Shader.PropertyToID("_WeatherSpeed");
        private static readonly int WeatherColorId = Shader.PropertyToID("_WeatherColor");
        private static readonly int BossPressureId = Shader.PropertyToID("_BossPressure");
        private static readonly int ColorblindSafeId = Shader.PropertyToID("_ColorblindSafe");
        private static readonly int OverdriveId = Shader.PropertyToID("_Overdrive");
        private static readonly int BloomStrengthId = Shader.PropertyToID("_BloomStrength");
        private static readonly int FilmCurveId = Shader.PropertyToID("_FilmCurve");
        private static readonly int ShaderBloomThresholdId = Shader.PropertyToID("_BloomThreshold");
        private static readonly int WaveStrengthId = Shader.PropertyToID("_WaveStrength");
        private static readonly int WaveRadiusId = Shader.PropertyToID("_WaveRadius");

        private void Awake()
        {
            EnsureSetup();
        }

        private void OnDestroy()
        {
            if (DzPostGradeState.ActiveMaterial == _gradeMaterial)
            {
                DzPostGradeState.ActiveMaterial = null;
            }
        }

        private void EnsureSetup()
        {
            if (_profile == null)
            {
                _profile = ScriptableObject.CreateInstance<VolumeProfile>();
                _profile.name = "DZ_PostGradeProfile";
                BloomOverride = _profile.Add<Bloom>(true);
                ColorAdjustmentsOverride = _profile.Add<ColorAdjustments>(true);
                VignetteOverride = _profile.Add<Vignette>(true);
                ChromaticAberrationOverride = _profile.Add<ChromaticAberration>(true);

                if (BloomOverride != null)
                {
                    BloomOverride.threshold.Override(BloomThreshold);
                    BloomOverride.intensity.Override(BloomIntensity);
                    // URP Bloom has no separate strength/bloom knob; map Godot glow_strength 0.90 to scatter.
                    BloomOverride.scatter.Override(BloomStrength);
                    BloomOverride.highQualityFiltering.Override(false);
                }
                if (ColorAdjustmentsOverride != null)
                {
                    ColorAdjustmentsOverride.postExposure.Override(0f);
                    ColorAdjustmentsOverride.contrast.Override(Contrast);
                    ColorAdjustmentsOverride.saturation.Override(Saturation);
                    ColorAdjustmentsOverride.colorFilter.Override(Color.white);
                }
                if (VignetteOverride != null)
                {
                    VignetteOverride.intensity.Override(0.23f);
                    VignetteOverride.smoothness.Override(0.42f);
                    VignetteOverride.color.Override(Color.black);
                }
                if (ChromaticAberrationOverride != null)
                {
                    ChromaticAberrationOverride.intensity.Override(MaxAberration);
                }
            }
            if (Volume == null)
            {
                Volume = gameObject.AddComponent<Volume>();
                Volume.isGlobal = true;
                Volume.priority = 10f;
                Volume.weight = 1f;
                Volume.sharedProfile = _profile;
            }
            if (_gradeMaterial == null)
            {
                _gradeMaterial = DzPostGradeState.ActiveMaterial;
                if (_gradeMaterial == null)
                {
                    Shader shader = DzAssetLibrary.GetShader(DzAssetLibrary.PostGradeShaderName);
                    if (shader != null)
                    {
                        _gradeMaterial = new Material(shader);
                        _gradeMaterial.name = "DZ_PostGrade_Runtime";
                        DzPostGradeState.ActiveMaterial = _gradeMaterial;
                    }
                }
            }
        }

        /// <summary>Port of PostGrade.configure(theme).</summary>
        public void Configure(SectorTheme theme)
        {
            EnsureSetup();
            if (theme == null)
            {
                theme = VisualTheme.Theme(VisualTheme.StageIds[0]);
            }
            Theme = theme;
            _configured = true;
            bool reducedEffects = DzPerformance.EffectsReduced();

            if (VignetteOverride != null)
            {
                VignetteOverride.intensity.Override(Mathf.Clamp(theme.Vignette, VignetteMin, VignetteMax));
            }
            if (ChromaticAberrationOverride != null)
            {
                ChromaticAberrationOverride.intensity.Override(ReducedFlashes ? 0f : MaxAberration);
            }
            if (BloomOverride != null)
            {
                BloomOverride.threshold.Override(BloomThreshold);
                BloomOverride.intensity.Override(BloomIntensity);
                BloomOverride.scatter.Override(BloomStrength);
            }
            if (ColorAdjustmentsOverride != null)
            {
                ColorAdjustmentsOverride.contrast.Override(Contrast);
                ColorAdjustmentsOverride.saturation.Override(Saturation);
            }

            _lowHealth = 0f;
            _bossPressure = 0f;
            _overdrive = 0f;
            _overdriveTarget = 0f;
            _weatherBase = theme.WeatherIntensity;
            _weatherScale = 1f;
            _waveStrength = 0f;
            _waveRadius = 0f;
            _lastBossPhase = 0;

            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetColor(TintId, theme.PostTint);
                _gradeMaterial.SetFloat(VignetteStrengthId, Mathf.Clamp(theme.Vignette, 0f, 0.45f));
                _gradeMaterial.SetFloat(GrainStrengthId, theme.Grain * 0.75f);
                _gradeMaterial.SetFloat(AberrationId, ReducedFlashes ? 0f : MaxAberration);
                _gradeMaterial.SetFloat(LowHealthId, 0f);
                _gradeMaterial.SetFloat(LowHealthPulseId, ReducedFlashes ? 0f : 1f);
                _gradeMaterial.SetFloat(WeatherModeId, theme.WeatherMode);
                _gradeMaterial.SetFloat(WeatherIntensityId, _weatherBase * (reducedEffects ? WeatherReducedScale : 1f));
                _gradeMaterial.SetFloat(WeatherSpeedId, theme.WeatherSpeed);
                _gradeMaterial.SetColor(WeatherColorId, theme.MotesColor);
                _gradeMaterial.SetFloat(BossPressureId, 0f);
                _gradeMaterial.SetFloat(ColorblindSafeId, _colorblindSafe ? 1f : 0f);
                _gradeMaterial.SetFloat(OverdriveId, _overdrive);
                _gradeMaterial.SetFloat(BloomStrengthId, reducedEffects ? 0f : ShaderBloomStrength);
                _gradeMaterial.SetFloat(PressureId, 0f);
                _gradeMaterial.SetFloat(DamageFlashId, 0f);
                _gradeMaterial.SetFloat(TimeOffsetId, 0f);
                _gradeMaterial.SetFloat(FilmCurveId, FilmCurve);
                _gradeMaterial.SetFloat(ShaderBloomThresholdId, ShaderBloomThreshold);
                _gradeMaterial.SetFloat(WaveStrengthId, 0f);
                _gradeMaterial.SetFloat(WaveRadiusId, 0f);
            }
        }

        public void SetOverdrive(bool active)
        {
            _overdriveTarget = active ? 1f : 0f;
        }

        public void SetWeatherScale(float scale)
        {
            _weatherScale = Mathf.Clamp01(scale);
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(WeatherIntensityId, _weatherBase * _weatherScale);
            }
        }

        public void SetReducedFlashes(bool enabled)
        {
            ReducedFlashes = enabled;
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(AberrationId, enabled ? 0f : MaxAberration);
                _gradeMaterial.SetFloat(LowHealthPulseId, enabled ? 0f : 1f);
            }
            if (ChromaticAberrationOverride != null)
            {
                ChromaticAberrationOverride.intensity.Override(enabled ? 0f : MaxAberration);
            }
        }

        public void SetColorblindSafe(bool enabled)
        {
            _colorblindSafe = enabled;
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(ColorblindSafeId, enabled ? 1f : 0f);
            }
        }

        public void SetBossPressure(int phase)
        {
            float clamped = Mathf.Clamp(Mathf.Max(phase, 0), 0f, 3f);
            if (clamped > _lastBossPhase && clamped >= 2f)
            {
                PulseWave(0.65f);
            }
            _lastBossPhase = Mathf.RoundToInt(clamped);
            _bossPressure = clamped;
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(BossPressureId, _bossPressure);
            }
        }

        /// <summary>Triggers an expanding full-screen shockwave distortion ring centered on screen.</summary>
        public void PulseWave(float strength = 0.8f)
        {
            if (ReducedFlashes)
            {
                return;
            }
            _waveStrength = Mathf.Max(_waveStrength, Mathf.Clamp01(strength));
            _waveRadius = 0f;
        }

        public void SetLowHealth(float value)
        {
            _lowHealth = Mathf.Clamp(value, 0f, 1f);
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(LowHealthId, _lowHealth);
            }
        }

        public void PulseDamage(float amount)
        {
            float clamped = Mathf.Clamp(amount, 0f, 1f);
            _damageFlash = Mathf.Max(_damageFlash, clamped);
            if (clamped >= 0.2f)
            {
                PulseWave(0.75f);
            }
        }

        public void SetPressure(float value)
        {
            Pressure = Mathf.Clamp(value, 0f, 1f);
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(PressureId, Pressure);
            }
        }

        public void SetPerformanceReduced(bool reduced)
        {
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(BloomStrengthId, reduced ? 0f : ShaderBloomStrength);
                _gradeMaterial.SetFloat(WeatherIntensityId, _weatherBase * _weatherScale * (reduced ? WeatherReducedScale : 1f));
            }
        }

        private void Update()
        {
            if (!_configured)
            {
                return;
            }
            float delta = Time.unscaledDeltaTime;
            _clock += delta;
            _damageFlash = Mathf.Max(0f, _damageFlash - delta * 2.8f);
            _overdrive = Mathf.MoveTowards(_overdrive, _overdriveTarget, delta * 4.2f);
            if (_waveStrength > 0f || _waveRadius > 0f)
            {
                _waveRadius += delta * 3.2f;
                _waveStrength = Mathf.Max(0f, _waveStrength - delta * 1.85f);
                if (_waveStrength <= 0.001f || _waveRadius >= 2.4f)
                {
                    _waveStrength = 0f;
                    _waveRadius = 0f;
                }
                if (_gradeMaterial != null)
                {
                    _gradeMaterial.SetFloat(WaveStrengthId, _waveStrength);
                    _gradeMaterial.SetFloat(WaveRadiusId, _waveRadius);
                }
            }
            if (_gradeMaterial != null)
            {
                _gradeMaterial.SetFloat(DamageFlashId, _damageFlash);
                _gradeMaterial.SetFloat(TimeOffsetId, _clock % 10f);
                _gradeMaterial.SetFloat(OverdriveId, _overdrive);
            }
        }
    }
}
