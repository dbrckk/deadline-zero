using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of Main.gd _build_ambient_motes + PostGrade weather modes.
    /// Weather modes follow VisualTheme: 0 dust, 1 embers, 2 spores, 3 rain.
    /// Particle budgets: 32 max, 12 when reduced quality is active.
    /// </summary>
    public sealed class WeatherController : MonoBehaviour
    {
        public const int MaxMotes = 32;
        public const int ReducedMotes = 12;
        public const float MoteLifetime = 6.0f;
        public const float MotePreprocess = 6.0f;
        public const float MoteRandomness = 0.34f;
        public const float MoteBoxX = 18.0f;
        public const float MoteBoxY = 0.75f;
        public const float MoteBoxZ = 18.0f;
        public const float MoteHeight = 0.35f;

        public const int ModeDust = 0;
        public const int ModeEmbers = 1;
        public const int ModeSpores = 2;
        public const int ModeRain = 3;

        public SectorTheme Theme { get; private set; }
        public int Mode { get; private set; }
        public int Budget { get; private set; }
        public ParticleSystem Particles { get; private set; }
        public PostGradeController PostGrade;
        public bool AutoBudget = true;
        public float WeatherIntensityScale = 1f;

        private static Material _moteMaterial;
        private bool _reducedApplied;

        public static int MoteBudget(bool reduced)
        {
            return reduced ? ReducedMotes : MaxMotes;
        }

        /// <summary>Builds/configures the ambient particle system for a theme.</summary>
        public void Configure(SectorTheme theme)
        {
            if (theme == null)
            {
                theme = VisualTheme.Theme(VisualTheme.StageIds[0]);
            }
            Theme = theme;
            Mode = Mathf.Clamp(theme.WeatherMode, 0, 3);
            EnsureParticles();
            ApplyMode(theme);
            _reducedApplied = DzPerformance.EffectsReduced();
            ApplyBudget(MoteBudget(_reducedApplied));
            SyncPostGrade();
        }

        public void SetMode(int mode)
        {
            Mode = Mathf.Clamp(mode, 0, 3);
            if (Particles != null && Theme != null)
            {
                ApplyMode(Theme);
            }
        }

        public void SetReduced(bool reduced)
        {
            _reducedApplied = reduced;
            ApplyBudget(MoteBudget(reduced));
        }

        public void SetWeatherScale(float scale)
        {
            WeatherIntensityScale = Mathf.Clamp01(scale);
            SyncPostGrade();
        }

        public void RefreshBudget()
        {
            bool reduced = DzPerformance.EffectsReduced();
            if (reduced != _reducedApplied)
            {
                _reducedApplied = reduced;
                ApplyBudget(MoteBudget(reduced));
            }
        }

        private void SyncPostGrade()
        {
            if (PostGrade != null)
            {
                PostGrade.SetWeatherScale(WeatherIntensityScale);
            }
        }

        private void Update()
        {
            if (AutoBudget)
            {
                RefreshBudget();
            }
        }

        private void EnsureParticles()
        {
            if (Particles != null)
            {
                return;
            }
            GameObject moteObject = new GameObject("AmbientMotes");
            moteObject.transform.SetParent(transform, false);
            moteObject.transform.localPosition = new Vector3(0f, MoteHeight, 0f);
            moteObject.transform.localRotation = Quaternion.identity;
            Particles = moteObject.AddComponent<ParticleSystem>();
            Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystemRenderer psr = moteObject.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = MoteMaterial();
            psr.shadowCastingMode = ShadowCastingMode.Off;
            psr.receiveShadows = false;

            ParticleSystem.MainModule main = Particles.main;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.duration = 5.0f;
            main.startDelay = 0f;
            main.startLifetime = MoteLifetime;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = MaxMotes;

            ParticleSystem.EmissionModule emission = Particles.emission;
            emission.enabled = true;
            emission.rateOverTime = MaxMotes / MoteLifetime;

            ParticleSystem.ShapeModule shape = Particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(MoteBoxX * 2f, MoteBoxY * 2f, MoteBoxZ * 2f);
            shape.position = Vector3.zero;
            shape.randomDirectionAmount = 0f;

            Particles.Play(true);
        }

        private void ApplyMode(SectorTheme theme)
        {
            if (Particles == null)
            {
                return;
            }
            Vector3 direction;
            float spread;
            float speedMin;
            float speedMax;
            float gravity;
            bool stretch;
            switch (Mode)
            {
                case ModeRain:
                    direction = new Vector3(-0.22f, -1.0f, 0.12f);
                    spread = 8.0f;
                    speedMin = 4.0f;
                    speedMax = 7.0f;
                    gravity = -5.0f;
                    stretch = true;
                    break;
                case ModeEmbers:
                    direction = new Vector3(0.12f, 1.0f, 0.06f);
                    spread = 26.0f;
                    speedMin = 0.25f;
                    speedMax = 0.75f;
                    gravity = 0.18f;
                    stretch = true;
                    break;
                default:
                    // dust and spores share the gentle upward drift branch.
                    direction = new Vector3(0.0f, 1.0f, 0.0f);
                    spread = 82.0f;
                    speedMin = 0.06f;
                    speedMax = 0.24f;
                    gravity = 0.035f;
                    stretch = false;
                    break;
            }

            ParticleSystem.MainModule main = Particles.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startLifetime = MoteLifetime;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.085f);
            main.startColor = theme.MotesColor;
            main.gravityModifier = Mathf.Abs(Physics.gravity.y) > 0.001f ? gravity / Physics.gravity.y : 0f;
            main.maxParticles = Budget > 0 ? Budget : MoteBudget(DzPerformance.EffectsReduced());

            ParticleSystem.ShapeModule shape = Particles.shape;
            shape.rotation = RotationForDirection(direction).eulerAngles;
            shape.randomDirectionAmount = 0f;

            ParticleSystemRenderer psr = Particles.GetComponent<ParticleSystemRenderer>();
            if (stretch)
            {
                psr.renderMode = ParticleSystemRenderMode.Stretch;
                psr.velocityScale = Mode == ModeRain ? 0.025f : 0.08f;
                psr.lengthScale = Mode == ModeRain ? 1.2f : 0.8f;
                psr.cameraVelocityScale = 0f;
            }
            else
            {
                psr.renderMode = ParticleSystemRenderMode.Billboard;
            }
        }

        private void ApplyBudget(int budget)
        {
            Budget = Mathf.Clamp(budget, 0, MaxMotes);
            if (Particles == null)
            {
                return;
            }
            ParticleSystem.MainModule main = Particles.main;
            main.maxParticles = Budget;
            ParticleSystem.EmissionModule emission = Particles.emission;
            emission.rateOverTime = Budget / MoteLifetime;
        }

        private static Quaternion RotationForDirection(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                return Quaternion.identity;
            }
            Vector3 normalized = direction.normalized;
            if (Mathf.Abs(normalized.y) > 0.999f)
            {
                return normalized.y > 0f ? Quaternion.Euler(-90f, 0f, 0f) : Quaternion.Euler(90f, 0f, 0f);
            }
            return Quaternion.LookRotation(normalized, Vector3.up);
        }

        private static Material MoteMaterial()
        {
            if (_moteMaterial != null)
            {
                return _moteMaterial;
            }
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            if (shader == null)
            {
                return null;
            }
            _moteMaterial = new Material(shader);
            _moteMaterial.name = "DZ_AmbientMote";
            if (_moteMaterial.HasProperty("_BaseColor"))
            {
                _moteMaterial.SetColor("_BaseColor", Color.white);
            }
            if (_moteMaterial.HasProperty("_Color"))
            {
                _moteMaterial.SetColor("_Color", Color.white);
            }
            if (_moteMaterial.HasProperty("_Surface"))
            {
                _moteMaterial.SetFloat("_Surface", 1f);
            }
            if (_moteMaterial.HasProperty("_Blend"))
            {
                _moteMaterial.SetFloat("_Blend", 0f);
            }
            if (_moteMaterial.HasProperty("_SrcBlend"))
            {
                _moteMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            }
            if (_moteMaterial.HasProperty("_DstBlend"))
            {
                _moteMaterial.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            }
            if (_moteMaterial.HasProperty("_ZWrite"))
            {
                _moteMaterial.SetFloat("_ZWrite", 0f);
            }
            _moteMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            _moteMaterial.renderQueue = (int)RenderQueue.Transparent;
            return _moteMaterial;
        }
    }
}
