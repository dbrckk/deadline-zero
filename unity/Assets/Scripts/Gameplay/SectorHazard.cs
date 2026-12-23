using System;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/SectorHazard.gd (DZSectorHazard): 6.4 s cycle, 1.25 s warning
    /// telegraph, 0.32 s eruption, 1.70 m blast radius, 12 base damage x difficulty.
    /// </summary>
    public class SectorHazard : MonoBehaviour
    {
        public const float CYCLE_SECONDS = 6.4f;
        public const float WARNING_SECONDS = 1.25f;
        public const float BLAST_SECONDS = 0.32f;
        public const float BLAST_RADIUS = 1.70f;
        public const float BASE_DAMAGE = 12.0f;

        public const float TELEGRAPH_SIZE = 4.4f;
        public const float TELEGRAPH_HEIGHT = 0.046f;
        public const float COLUMN_SCALE_MIN = 0.72f;
        public const float COLUMN_SCALE_MAX = 1.18f;
        public const float COLUMN_HEIGHT = 2.2f;
        public const float COLUMN_RADIUS = 1.48f;
        public const float COLUMN_BASE_Y = 0.05f;
        public const float CORE_ENERGY_IDLE = 1.15f;
        public const float CORE_ENERGY_WARN_START = 1.25f;
        public const float CORE_ENERGY_WARN_END = 4.2f;
        public const float CORE_ENERGY_BLAST_START = 4.8f;
        public const float CORE_ENERGY_BLAST_END = 1.8f;

        public enum HazardPhase
        {
            Idle,
            Warning,
            Blast
        }

        private GameObject _telegraph;
        private GameObject _eruptionColumn;
        private Transform _eruptionTransform;
        private Material _coreMaterial;
        private Material _telegraphMaterial;
        private Material _columnMaterial;
        private bool _warningCuePlayed;
        private bool _blastCuePlayed;
        private float _telegraphProgress;
        private float _blastProgress;
        private float _columnScale = 1f;

        /// <summary>Visual accent before accessibility override (DZAccessibility.HazardAccent).</summary>
        public Color Accent = new Color(1f, 0.42f, 0.08f);
        public float PhaseOffset = 0.5f;
        public float Difficulty = 1f;
        public float Age { get; private set; }
        public bool CombatEnabled { get; private set; } = true;
        public bool DamageApplied { get; private set; }
        public PlayerController Target { get; private set; }

        public HazardPhase Phase { get; private set; } = HazardPhase.Idle;
        public float TelegraphProgress
        {
            get { return _telegraphProgress; }
        }
        public float BlastProgress
        {
            get { return _blastProgress; }
        }
        public float ColumnScale
        {
            get { return _columnScale; }
        }
        public bool TelegraphVisible { get; private set; }
        public bool EruptionVisible { get; private set; }
        public float CoreEnergy { get; private set; } = CORE_ENERGY_IDLE;
        public float LocalTime
        {
            get { return Fposmod(Age + PhaseOffset, CYCLE_SECONDS); }
        }

        /// <summary>Raised with "hazard_warning" / "hazard_blast" so the audio director can play cues.</summary>
        public event Action<string> CueRequested;

        /// <summary>Raised on the blast tick: position, radius, whether the player was inside.</summary>
        public event Action<Vector3, float, bool> BlastTriggered;

        public event Action<HazardPhase> PhaseChanged;

        public void Setup(PlayerController target, Color accent, float phaseOffset = 0.5f, float difficulty = 1f)
        {
            Target = target;
            Accent = accent;
            PhaseOffset = phaseOffset;
            Difficulty = difficulty;
            Age = 0f;
            DamageApplied = false;
            CombatEnabled = true;
            BuildVisual();
            ApplyDisplayState();
        }

        public void SetCombatEnabled(bool enabled)
        {
            CombatEnabled = enabled;
            if (!enabled)
            {
                _warningCuePlayed = false;
                _blastCuePlayed = false;
                SetPhase(HazardPhase.Idle);
                TelegraphVisible = false;
                EruptionVisible = false;
                CoreEnergy = CORE_ENERGY_IDLE;
                ApplyDisplayState();
            }
        }

        public void Tick(float delta)
        {
            if (!CombatEnabled)
            {
                return;
            }
            Age += Mathf.Max(delta, 0f);
            float local = LocalTime;
            if (local < WARNING_SECONDS)
            {
                DamageApplied = false;
                float progress = local / WARNING_SECONDS;
                SetPhase(HazardPhase.Warning);
                _telegraphProgress = progress;
                _blastProgress = 0f;
                TelegraphVisible = true;
                EruptionVisible = false;
                CoreEnergy = Mathf.Lerp(CORE_ENERGY_WARN_START, CORE_ENERGY_WARN_END, progress);
                if (!_warningCuePlayed)
                {
                    _warningCuePlayed = true;
                    _blastCuePlayed = false;
                    RaiseCue("hazard_warning");
                }
            }
            else if (local < WARNING_SECONDS + BLAST_SECONDS)
            {
                float progress = (local - WARNING_SECONDS) / BLAST_SECONDS;
                SetPhase(HazardPhase.Blast);
                _telegraphProgress = 1f;
                _blastProgress = progress;
                TelegraphVisible = true;
                EruptionVisible = true;
                _columnScale = Mathf.Lerp(COLUMN_SCALE_MIN, COLUMN_SCALE_MAX, progress);
                CoreEnergy = Mathf.Lerp(CORE_ENERGY_BLAST_START, CORE_ENERGY_BLAST_END, progress);
                if (!_blastCuePlayed)
                {
                    _blastCuePlayed = true;
                    RaiseCue("hazard_blast");
                }
                if (!DamageApplied)
                {
                    DamageApplied = true;
                    ApplyBlastDamage();
                }
            }
            else
            {
                SetPhase(HazardPhase.Idle);
                TelegraphVisible = false;
                EruptionVisible = false;
                _blastProgress = 0f;
                CoreEnergy = CORE_ENERGY_IDLE;
                _warningCuePlayed = false;
                _blastCuePlayed = false;
            }
            ApplyDisplayState();
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        private void ApplyBlastDamage()
        {
            bool hitPlayer = false;
            if (Target != null)
            {
                Vector3 deltaPos = Target.transform.position - transform.position;
                float distance = new Vector2(deltaPos.x, deltaPos.z).magnitude;
                if (distance <= BLAST_RADIUS)
                {
                    hitPlayer = true;
                    Target.TakeDamage(BASE_DAMAGE * Difficulty, transform.position);
                }
            }
            Action<Vector3, float, bool> handler = BlastTriggered;
            if (handler != null)
            {
                handler(transform.position, BLAST_RADIUS, hitPlayer);
            }
        }

        private void SetPhase(HazardPhase phase)
        {
            if (Phase == phase)
            {
                return;
            }
            Phase = phase;
            Action<HazardPhase> handler = PhaseChanged;
            if (handler != null)
            {
                handler(phase);
            }
        }

        private void RaiseCue(string key)
        {
            Action<string> handler = CueRequested;
            if (handler != null)
            {
                handler(key);
            }
        }

        private void BuildVisual()
        {
            if (_telegraph != null)
            {
                return;
            }
            Color displayAccent = DzAccessibility.HazardAccent(Accent);

            _coreMaterial = DzGameplayVisuals.Unlit(displayAccent, CORE_ENERGY_IDLE);
            DzGameplayVisuals.Part(
                "VentCore", transform, DzGameplayVisuals.Cylinder,
                new Vector3(0f, 0.03f, 0f), new Vector3(0.88f * 2f, 0.075f, 0.88f * 2f), _coreMaterial);
            DzGameplayVisuals.Part(
                "VentGrate", transform, DzGameplayVisuals.Cylinder,
                new Vector3(0f, 0.02f, 0f), new Vector3(0.78f * 2f, 0.06f, 0.78f * 2f), DzGameplayVisuals.Unlit(new Color(0.58f, 0.52f, 0.46f), 0f));

            _telegraphMaterial = DzGameplayVisuals.Unlit(new Color(displayAccent.r, displayAccent.g, displayAccent.b, 0.10f), 1.6f, true);
            _telegraph = DzGameplayVisuals.Part(
                "HazardTelegraph",
                transform,
                DzGameplayVisuals.Quad,
                new Vector3(0f, TELEGRAPH_HEIGHT, 0f),
                new Vector3(TELEGRAPH_SIZE, TELEGRAPH_SIZE, 1f),
                _telegraphMaterial,
                Quaternion.Euler(90f, 0f, 0f));
            _telegraph.SetActive(false);

            _columnMaterial = DzGameplayVisuals.Unlit(new Color(displayAccent.r, displayAccent.g, displayAccent.b, 0.42f), 3.0f, true);
            _eruptionColumn = DzGameplayVisuals.Part(
                "EruptionColumn",
                transform,
                DzGameplayVisuals.Cylinder,
                new Vector3(0f, COLUMN_BASE_Y + COLUMN_HEIGHT * 0.5f, 0f),
                new Vector3(COLUMN_RADIUS * 2f, COLUMN_HEIGHT * 0.5f, COLUMN_RADIUS * 2f),
                _columnMaterial);
            _eruptionTransform = _eruptionColumn.transform;
            _eruptionColumn.SetActive(false);
        }

        private void ApplyDisplayState()
        {
            if (_telegraph != null)
            {
                if (_telegraph.activeSelf != TelegraphVisible)
                {
                    _telegraph.SetActive(TelegraphVisible);
                }
                if (TelegraphVisible && _telegraphMaterial != null)
                {
                    Color color = _telegraphMaterial.color;
                    color.a = Mathf.Lerp(0.10f, 0.55f, Mathf.Clamp01(_telegraphProgress));
                    _telegraphMaterial.color = color;
                    if (_telegraphMaterial.HasProperty("_BaseColor"))
                    {
                        _telegraphMaterial.SetColor("_BaseColor", color);
                    }
                }
            }
            if (_eruptionColumn != null)
            {
                if (_eruptionColumn.activeSelf != EruptionVisible)
                {
                    _eruptionColumn.SetActive(EruptionVisible);
                }
                if (EruptionVisible && _eruptionTransform != null)
                {
                    _eruptionTransform.localScale = new Vector3(
                        COLUMN_RADIUS * 2f * _columnScale,
                        COLUMN_HEIGHT * 0.5f,
                        COLUMN_RADIUS * 2f * _columnScale);
                    if (_columnMaterial != null)
                    {
                        Color color = _columnMaterial.color;
                        color.a = Mathf.Lerp(0.82f, 0.20f, Mathf.Clamp01(_blastProgress));
                        _columnMaterial.color = color;
                        if (_columnMaterial.HasProperty("_BaseColor"))
                        {
                            _columnMaterial.SetColor("_BaseColor", color);
                        }
                    }
                }
            }
            if (_coreMaterial != null && _coreMaterial.HasProperty("_EmissionColor"))
            {
                Color displayAccent = DzAccessibility.HazardAccent(Accent);
                _coreMaterial.SetColor("_EmissionColor", displayAccent * CoreEnergy);
            }
        }

        private static float Fposmod(float value, float length)
        {
            float result = value % length;
            if (result < 0f)
            {
                result += length;
            }
            return result;
        }
    }
}
