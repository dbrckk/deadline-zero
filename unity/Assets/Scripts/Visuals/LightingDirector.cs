using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of godot/scripts/LightingDirector.gd (DZLightingDirector).
    /// One shadowed directional key (URP shadow map 1024, orthogonal), one fill omni,
    /// two emergency rim lights and two practical lamps (max). Applies the stage theme,
    /// boss phase escalation, landmark glow pulsing and reduced-quality toggles
    /// (shadow off + practicals off when DzPerformance.EffectsReduced()).
    /// </summary>
    public sealed class LightingDirector : MonoBehaviour
    {
        public const int ShadowResolution = 1024;
        public const float MaxShadowDistance = 24.0f;
        public const float ShadowBias = 0.04f;
        public const float ShadowNormalBias = 1.1f;
        public const int MaxPracticalLights = 2;
        public const float LandmarkGlowBaseEnergy = 1.82f;

        private struct LandmarkGlowEntry
        {
            public Renderer Renderer;
            public Material Material;
            public Color BaseColor;
        }

        public SectorTheme Theme { get; private set; }
        public Light KeyLight { get; private set; }
        public Light FillLight { get; private set; }
        public readonly List<Light> RimLights = new List<Light>();
        public readonly List<Light> PracticalLights = new List<Light>();
        public bool ReducedFlashes { get; private set; }
        public int BossPhase { get; private set; }
        public float Pressure;
        public bool BossActive;
        public float Relief;
        public bool AutoTick = true;
        public float ElapsedOverride = -1f;

        private readonly List<LandmarkGlowEntry> _landmarkGlows = new List<LandmarkGlowEntry>();
        private MaterialPropertyBlock _glowBlock;
        private static readonly Dictionary<string, Material> SkyCache = new Dictionary<string, Material>();
        private bool _qualityReduced;
        private float _clock;

        private void Awake()
        {
            BossPhase = 1;
            _glowBlock = new MaterialPropertyBlock();
        }

        /// <summary>Builds the full light rig for a stage theme (LightingDirector.build).</summary>
        public void Build(SectorTheme theme)
        {
            if (theme == null)
            {
                theme = VisualTheme.Theme(VisualTheme.StageIds[0]);
            }
            Theme = theme;
            _clock = 0f;
            BossPhase = 1;
            RimLights.Clear();
            PracticalLights.Clear();
            _landmarkGlows.Clear();

            ClearChildren();

            // --- Directional key -------------------------------------------------
            GameObject keyObject = new GameObject("ColdKeyLight");
            keyObject.transform.SetParent(transform, false);
            keyObject.transform.localRotation = Quaternion.Euler(theme.KeyRot);
            KeyLight = keyObject.AddComponent<Light>();
            EnsureUrpLightData(keyObject);
            KeyLight.type = LightType.Directional;
            KeyLight.color = theme.KeyColor;
            KeyLight.intensity = theme.KeyEnergy;
            KeyLight.shadows = LightShadows.Soft;
            KeyLight.shadowStrength = 1f;
            KeyLight.shadowBias = ShadowBias;
            KeyLight.shadowNormalBias = ShadowNormalBias;
            KeyLight.renderMode = LightRenderMode.ForcePixel;
            // v10: subtle grate gobo breaks the flat directional wash into industrial shafts.
            KeyLight.cookie = DzAssetLibrary.LightCookie("cookie_key");

            // --- Fill omni -------------------------------------------------------
            GameObject fillObject = new GameObject("ContainmentFill");
            fillObject.transform.SetParent(transform, false);
            fillObject.transform.localPosition = new Vector3(0f, theme.FillY, 0f);
            FillLight = fillObject.AddComponent<Light>();
            EnsureUrpLightData(fillObject);
            FillLight.type = LightType.Point;
            FillLight.color = theme.FillColor;
            FillLight.intensity = theme.FillEnergy;
            FillLight.range = theme.FillRange;
            // v10: fill light now casts a soft secondary shadow (second shadowed source in scene).
            FillLight.shadows = LightShadows.Soft;
            FillLight.shadowStrength = 0.5f;
            FillLight.shadowBias = ShadowBias;
            FillLight.shadowNormalBias = ShadowNormalBias;
            FillLight.renderMode = LightRenderMode.ForcePixel;

            // --- Emergency rim lights -------------------------------------------
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                GameObject rimObject = new GameObject(side < 0f ? "EmergencyRimL" : "EmergencyRimR");
                rimObject.transform.SetParent(transform, false);
                rimObject.transform.localPosition = new Vector3(side * 17.0f, 3.4f, -9.0f);
                Light rim = rimObject.AddComponent<Light>();
                EnsureUrpLightData(rimObject);
                rim.type = LightType.Point;
                rim.color = side < 0f ? theme.RimLeft : theme.RimRight;
                rim.intensity = theme.RimEnergy;
                rim.range = theme.RimRange;
                rim.shadows = i == 0 ? LightShadows.Soft : LightShadows.None;
                rim.shadowStrength = i == 0 ? 0.55f : 0f;
                rim.shadowBias = ShadowBias;
                rim.shadowNormalBias = ShadowNormalBias;
                rim.renderMode = LightRenderMode.ForcePixel;
                RimLights.Add(rim);
            }

            // --- Practical lamps (max 2) ----------------------------------------
            Vector3[] practicalPositions =
            {
                new Vector3(-11.5f, 2.6f, -6.5f),
                new Vector3(11.5f, 2.6f, 6.5f)
            };
            for (int i = 0; i < practicalPositions.Length && i < MaxPracticalLights; i++)
            {
                GameObject lampObject = new GameObject("PracticalLight_" + i.ToString("00"));
                lampObject.transform.SetParent(transform, false);
                lampObject.transform.localPosition = practicalPositions[i];
                Light lamp = lampObject.AddComponent<Light>();
                EnsureUrpLightData(lampObject);
                lamp.type = LightType.Point;
                lamp.color = i % 2 == 0 ? theme.Accent : theme.Hazard;
                lamp.intensity = 0.85f;
                lamp.range = 7.5f;
                lamp.shadows = LightShadows.None;
                lamp.renderMode = LightRenderMode.ForcePixel;
                PracticalLights.Add(lamp);
            }

            ApplyEnvironment(theme);
            ApplyQualityState(true);
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child.name == "ColdKeyLight" || child.name == "ContainmentFill" ||
                    child.name == "EmergencyRimL" || child.name == "EmergencyRimR" ||
                    child.name.StartsWith("PracticalLight_"))
                {
                    Destroy(child.gameObject);
                }
            }
            KeyLight = null;
            FillLight = null;
            RimLights.Clear();
            PracticalLights.Clear();
        }

        private static void EnsureUrpLightData(GameObject target)
        {
            if (target.GetComponent<UniversalAdditionalLightData>() == null)
            {
                target.AddComponent<UniversalAdditionalLightData>();
            }
        }

        /// <summary>Port of the WorldEnvironment block in Main._build_world.</summary>
        private void ApplyEnvironment(SectorTheme theme)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            Color ambient = theme.Ambient * theme.AmbientEnergy;
            RenderSettings.ambientSkyColor = Color.Lerp(ambient, theme.SunSky, 0.45f) * 1.75f;
            RenderSettings.ambientEquatorColor = ambient;
            RenderSettings.ambientGroundColor = Color.Lerp(ambient, theme.Background, 0.60f) * 0.55f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = theme.FogColor * 0.50f;
            RenderSettings.fogDensity = theme.FogDensity;
            RenderSettings.sun = KeyLight;

            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                Material sky;
                if (!SkyCache.TryGetValue(theme.StageId, out sky) || sky == null)
                {
                    sky = new Material(skyShader);
                    sky.name = "DZ_Sky_" + theme.StageId;
                    if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", theme.SunSky);
                    if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", theme.Background);
                    if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 0.55f);
                    if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", 1.0f);
                    SkyCache[theme.StageId] = sky;
                }
                RenderSettings.skybox = sky;
            }
        }

        public void SetBossPhase(int phase)
        {
            BossPhase = Mathf.Clamp(phase, 1, 3);
        }

        public void SetReducedFlashes(bool enabled)
        {
            ReducedFlashes = enabled;
        }

        public void SetQualityReduced(bool reduced)
        {
            _qualityReduced = reduced;
            ApplyQualityState(true);
        }

        public void ApplyQualityState(bool force = false)
        {
            bool wantReduced = DzPerformance.EffectsReduced();
            if (!force && wantReduced == _qualityReduced && KeyLight != null)
            {
                return;
            }
            _qualityReduced = wantReduced;
            if (KeyLight != null)
            {
                KeyLight.shadows = wantReduced ? LightShadows.None : LightShadows.Soft;
            }
            if (FillLight != null)
            {
                FillLight.shadows = wantReduced ? LightShadows.None : LightShadows.Soft;
            }
            for (int i = 0; i < RimLights.Count; i++)
            {
                if (RimLights[i] != null)
                {
                    RimLights[i].shadows = wantReduced || i != 0 ? LightShadows.None : LightShadows.Soft;
                }
            }
            for (int i = 0; i < PracticalLights.Count; i++)
            {
                if (PracticalLights[i] != null)
                {
                    PracticalLights[i].gameObject.SetActive(!wantReduced);
                }
            }
        }

        /// <summary>Registers landmark glow renderers for the pulsing emission loop.</summary>
        public void RegisterLandmarkGlows(IEnumerable<Renderer> renderers)
        {
            _landmarkGlows.Clear();
            if (renderers == null)
            {
                return;
            }
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                {
                    continue;
                }
                Material glow = FindGlowMaterial(renderer);
                if (glow == null)
                {
                    continue;
                }
                Color baseColor = glow.HasProperty("_BaseColor") ? glow.GetColor("_BaseColor") : Color.white;
                _landmarkGlows.Add(new LandmarkGlowEntry
                {
                    Renderer = renderer,
                    Material = glow,
                    BaseColor = baseColor
                });
            }
        }

        /// <summary>Material-based overload matching LightingDirector.register_landmark_glows.</summary>
        public void RegisterLandmarkGlows(IEnumerable<Material> materials)
        {
            _landmarkGlows.Clear();
            if (materials == null)
            {
                return;
            }
            foreach (Material material in materials)
            {
                if (material == null)
                {
                    continue;
                }
                Color baseColor = material.HasProperty("_BaseColor") ? material.GetColor("_BaseColor") : Color.white;
                _landmarkGlows.Add(new LandmarkGlowEntry
                {
                    Renderer = null,
                    Material = material,
                    BaseColor = baseColor
                });
            }
        }

        private static Material FindGlowMaterial(Renderer renderer)
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (DzAssetLibrary.IsGlowMaterial(materials[i]))
                {
                    return materials[i];
                }
            }
            return null;
        }

        private void Update()
        {
            if (AutoTick)
            {
                Tick(_clock, Pressure, BossActive, Relief);
            }
        }

        /// <summary>Port of LightingDirector.update(elapsed, pressure, boss_active, relief).</summary>
        public void Tick(float elapsed, float pressure, bool bossActive, float relief)
        {
            _clock = elapsed;
            ApplyQualityState();
            if (Theme == null)
            {
                return;
            }
            float t = elapsed;
            float p = Mathf.Clamp01(pressure);
            if (bossActive)
            {
                p = 1f;
            }
            else if (relief > 0f)
            {
                p = 0.08f;
            }
            float breath = ReducedFlashes ? 1f : 0.92f + 0.08f * (0.5f + 0.5f * Mathf.Sin(t * 2.6f));
            if (KeyLight != null)
            {
                float keyBreath = ReducedFlashes ? 1f : 0.95f + 0.05f * Mathf.Sin(t * 0.85f);
                float keyBoost = bossActive ? 1f + 0.10f * (BossPhase - 1) : 1f;
                KeyLight.intensity = Theme.KeyEnergy * keyBreath * keyBoost * (1f - 0.12f * p);
                if (bossActive && BossPhase >= 2)
                {
                    Color keyHot = BossPhase == 2 ? new Color(1.0f, 0.34f, 0.14f) : new Color(1.0f, 0.18f, 0.20f);
                    KeyLight.color = Color.Lerp(Theme.KeyColor, keyHot, 0.35f + 0.10f * (BossPhase - 2));
                }
                else
                {
                    KeyLight.color = Theme.KeyColor;
                }
            }
            for (int i = 0; i < PracticalLights.Count; i++)
            {
                Light lamp = PracticalLights[i];
                if (lamp == null || !lamp.gameObject.activeSelf)
                {
                    continue;
                }
                float flicker = ReducedFlashes
                    ? 1f
                    : 0.90f + 0.10f * Mathf.Sin(t * 7.0f + i * 1.9f) * Mathf.Sin(t * 3.1f + i * 0.7f);
                lamp.intensity = (0.78f + 0.22f * p) * flicker * breath;
            }
            for (int i = 0; i < RimLights.Count; i++)
            {
                Light rim = RimLights[i];
                if (rim != null)
                {
                    float side = i == 0 ? -1f : 1f;
                    float sway = ReducedFlashes ? 0f : 1f;
                    rim.transform.localPosition = new Vector3(
                        side * (17.0f + Mathf.Sin(t * 0.42f + i * 2.1f) * 2.4f * sway),
                        3.4f + Mathf.Sin(t * 0.67f + i * 1.3f) * 0.6f * sway,
                        -9.0f + Mathf.Cos(t * 0.35f + i * 1.7f) * 1.8f * sway);
                    rim.intensity = Theme.RimEnergy * (0.94f + 0.06f * breath);
                }
            }
            if (bossActive && BossPhase >= 2)
            {
                float phasePulse = ReducedFlashes ? 1f : 0.84f + 0.16f * Mathf.Sin(t * (5.0f + BossPhase * 0.9f));
                float surge = BossPhase == 2 ? 0.22f : 0.42f;
                Color hot = BossPhase == 2 ? new Color(1.0f, 0.24f, 0.06f) : new Color(1.0f, 0.10f, 0.14f);
                Color hazardBase = Theme.Hazard;
                for (int i = 0; i < PracticalLights.Count; i++)
                {
                    Light lamp = PracticalLights[i];
                    if (lamp == null)
                    {
                        continue;
                    }
                    lamp.intensity = (0.86f + 0.22f * surge + 0.18f * p) * phasePulse;
                    lamp.color = Color.Lerp(hazardBase, hot, 0.45f);
                }
                for (int i = 0; i < RimLights.Count; i++)
                {
                    Light rim = RimLights[i];
                    if (rim != null)
                    {
                        Color sideHot = i == 0 ? new Color(1.0f, 0.22f, 0.06f) : hot;
                        rim.color = Color.Lerp(Theme.RimLeft, sideHot, 0.5f);
                        rim.intensity = Theme.RimEnergy * (1.0f + surge) * (0.94f + 0.06f * phasePulse);
                    }
                }
            }
            else
            {
                for (int i = 0; i < RimLights.Count; i++)
                {
                    Light rim = RimLights[i];
                    if (rim != null)
                    {
                        rim.color = i == 0 ? Theme.RimLeft : Theme.RimRight;
                    }
                }
            }
            if (_glowBlock == null)
            {
                _glowBlock = new MaterialPropertyBlock();
            }
            for (int i = 0; i < _landmarkGlows.Count; i++)
            {
                LandmarkGlowEntry entry = _landmarkGlows[i];
                float pulse = ReducedFlashes ? 1f : 0.90f + 0.10f * (0.5f + 0.5f * Mathf.Sin(t * 2.3f + i * 1.7f));
                Color emission = entry.BaseColor * (LandmarkGlowBaseEnergy * pulse);
                if (entry.Renderer != null)
                {
                    _glowBlock.Clear();
                    _glowBlock.SetColor("_EmissionColor", emission);
                    entry.Renderer.SetPropertyBlock(_glowBlock);
                }
                else if (entry.Material != null)
                {
                    entry.Material.SetColor("_EmissionColor", emission);
                }
            }
            if (FillLight != null)
            {
                FillLight.intensity = Theme.FillEnergy * (0.94f + 0.06f * p);
            }
        }
    }
}
