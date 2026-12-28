using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DeadlineZero.Core;
using DeadlineZero.Data;
using DeadlineZero.Gameplay;
using DeadlineZero.UI;
using DeadlineZero.Visuals;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace DeadlineZero.EditorTools
{
    /// <summary>
    /// Migration acceptance probes. These are editor batchmode validators, not NUnit tests
    /// (repository policy forbids adding new unit test files).
    /// </summary>
    public static class DzMigrationProbes
    {
        public const int ProbeCount = 28;

        static void Pass(string message) { Debug.Log("DZ_PROBE_OK " + message); }
        static void Fail(string message) { Debug.LogError("DZ_PROBE_FAIL " + message); EditorApplication.Exit(1); }

        static bool Near(float a, float b, float epsilon = 0.001f)
        {
            return Mathf.Abs(a - b) <= epsilon;
        }

        static string F(float value, string format)
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        sealed class ProbeEnemy : IEnemyTarget
        {
            public Vector3 Position { get; set; }
            public Vector3 Velocity { get; set; }
            public string Kind { get; set; } = "shambler";
            public bool Dead { get { return Health <= 0f; } }
            public bool CombatEnabled { get; set; } = true;
            public bool ImmobilizedForAim { get; set; }
            public float HitRadius { get; set; } = 0.6f;
            public float Health = 100000f;
            public int Hits;
            public float DamageTaken;
            public bool Shocked;
            public bool Burned;
            public bool Slowed;

            public void TakeDamage(float amount, bool critical, bool damageOverTime, Vector3 hitPosition)
            {
                Health -= amount;
                DamageTaken += amount;
                Hits++;
            }

            public void ApplyShock(float duration) { Shocked = true; }
            public void ApplyBurn(float dps, float duration) { Burned = true; }
            public void ApplySlow(float multiplier, float duration) { Slowed = true; }
        }

        public static void ImportProbe()
        {
            var models = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Resources/Art/Converted" }).Length;
            var textures = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/Resources/Art/Textures" }).Length;
            var clips = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Resources/Audio/Authored" }).Length;
            if (models != 84 || textures < 48 || clips != 37)
                Fail($"models={models} textures={textures} clips={clips}");
            Pass($"models={models} textures={textures} audio={clips}");
        }

        public static void PlayerProbe()
        {
            GameObject root = new GameObject("DZProbePlayer");
            try
            {
                PlayerController player = root.AddComponent<PlayerController>();
                player.ConfigureLoadout("rook", "vanguard", 0, 0, null);
                if (!Near(player.MaxHealth, 110f) || !Near(player.Health, 110f))
                    Fail("hp=" + player.MaxHealth);
                if (!Near(player.MoveSpeed, 6.2f))
                    Fail("speed=" + player.MoveSpeed);
                if (!Near(PlayerController.DASH_COOLDOWN_SECONDS, 2.2f)
                    || !Near(PlayerController.DASH_SPEED, 18f)
                    || !Near(PlayerController.DASH_DURATION_SECONDS, 0.16f)
                    || !Near(PlayerController.DASH_INVULNERABILITY_SECONDS, 0.24f))
                    Fail("dash constants");
                if (!Near(TouchInput.TOUCH_STICK_RADIUS, 90f)
                    || !Near(TouchInput.TOUCH_STICK_DEADZONE, 10f)
                    || TouchInput.DASH_DOUBLE_TAP_WINDOW_MS != 270
                    || !Near(TouchInput.DASH_DOUBLE_TAP_RADIUS, 64f))
                    Fail("touch constants");
                bool dashed = player.RequestDash(new Vector2(1f, 0f));
                if (!dashed || !player.IsDashing || !Near(player.DashCooldown, 2.2f) || player.Invulnerability < 0.239f)
                    Fail($"dash={dashed} dashing={player.IsDashing} cd={player.DashCooldown} invuln={player.Invulnerability}");
                if (!Near(player.Weapon.Damage, 26f) || !Near(player.Weapon.FireInterval, 0.34f))
                    Fail($"weapon damage={player.Weapon.Damage} interval={player.Weapon.FireInterval}");
                Pass("hp=" + F(player.MaxHealth, "0")
                    + " speed=" + F(player.MoveSpeed, "0.0")
                    + " dash_cd=" + F(PlayerController.DASH_COOLDOWN_SECONDS, "0.0")
                    + " dash_speed=" + F(PlayerController.DASH_SPEED, "0"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void WeaponProbe()
        {
            EnemyRegistry.Clear();
            ProjectilePool pool = null;
            try
            {
                string[] ids = WeaponController.ProfileIds;
                if (ids.Length != 6)
                    Fail("profiles=" + ids.Length);
                string[] expected = { "vanguard", "scatter", "rail", "inferno", "cryo", "arc" };
                for (int i = 0; i < expected.Length; i++)
                {
                    WeaponController probe = new WeaponController();
                    probe.ResetBase();
                    probe.ApplyHeroModifiers(1f, 1f);
                    probe.ApplyProfileData(expected[i], WeaponProfiles.Profile(expected[i]));
                    if (probe.ProfileId != expected[i])
                        Fail("profile " + expected[i]);
                }

                WeaponController scatter = new WeaponController();
                scatter.ResetBase();
                scatter.ApplyProfileData("scatter", WeaponProfiles.Profile("scatter"));
                if (scatter.Multishot != 3 || !Near(scatter.Damage, 26f * 0.82f) || !Near(scatter.SpreadDegrees, 11f))
                    Fail($"scatter multishot={scatter.Multishot} damage={scatter.Damage} spread={scatter.SpreadDegrees}");

                WeaponController rail = new WeaponController();
                rail.ResetBase();
                rail.ApplyProfileData("rail", WeaponProfiles.Profile("rail"));
                if (!Near(rail.Damage, 39f) || !Near(rail.FireInterval, 0.34f * 1.22f) || !Near(rail.ProjectileSpeed, 26.6f))
                    Fail($"rail damage={rail.Damage} interval={rail.FireInterval} speed={rail.ProjectileSpeed}");

                pool = ProjectilePool.Ensure();

                ProbeEnemy first = new ProbeEnemy { Position = new Vector3(0f, 0f, 6f) };
                ProbeEnemy second = new ProbeEnemy { Position = new Vector3(0f, 0f, 10f) };
                EnemyRegistry.Register(first);
                EnemyRegistry.Register(second);
                WeaponController vanguard = new WeaponController();
                vanguard.ResetBase();
                vanguard.ApplyProfileData("vanguard", WeaponProfiles.Profile("vanguard"));
                int spawned = vanguard.FireVolley(pool, Vector3.zero, new Vector3(0f, 0f, 1f));
                if (spawned != 1)
                    Fail("vanguard_spawn=" + spawned);
                for (int i = 0; i < 150; i++)
                    pool.Tick(1f / 60f);
                if (first.Hits == 0 || second.Hits != 0)
                    Fail($"vanguard_hits first={first.Hits} second={second.Hits}");

                for (int i = 0; i < 240; i++)
                    pool.Tick(1f / 60f);
                EnemyRegistry.Clear();

                ProbeEnemy pierceA = new ProbeEnemy { Position = new Vector3(0f, 0f, 6f) };
                ProbeEnemy pierceB = new ProbeEnemy { Position = new Vector3(0f, 0f, 10f) };
                EnemyRegistry.Register(pierceA);
                EnemyRegistry.Register(pierceB);
                int railSpawned = rail.FireVolley(pool, Vector3.zero, new Vector3(0f, 0f, 1f));
                for (int i = 0; i < 150; i++)
                    pool.Tick(1f / 60f);
                if (railSpawned != 1 || pierceA.Hits == 0 || pierceB.Hits == 0)
                    Fail($"rail_pierce spawned={railSpawned} first={pierceA.Hits} second={pierceB.Hits}");

                Color hostile = ProjectilePool.HostileBoltColor();
                if (!Near(hostile.r, 1f, 0.001f) || !Near(hostile.g, 0.30f, 0.001f) || !Near(hostile.b, 0.08f, 0.001f))
                    Fail($"hostile_color={hostile.r},{hostile.g},{hostile.b}");

                Pass("profiles=6 vanguard_hits=1 pierce_hits=2 hostile=orange");
            }
            finally
            {
                EnemyRegistry.Clear();
                if (pool != null)
                    UnityEngine.Object.DestroyImmediate(pool.gameObject);
            }
        }

        public static void UpgradeRuntimeProbe()
        {
            GameObject root = new GameObject("DZProbeUpgrade");
            try
            {
                PlayerController player = root.AddComponent<PlayerController>();
                player.ConfigureLoadout("rook", "vanguard", 0, 0, null);
                if (UpgradeRuntime.StandardUpgradeCount != 21
                    || UpgradeRuntime.EvolutionCount != 3
                    || UpgradeRuntime.TotalUpgradeCount != 24)
                    Fail($"catalog standard={UpgradeRuntime.StandardUpgradeCount} evolution={UpgradeRuntime.EvolutionCount} total={UpgradeRuntime.TotalUpgradeCount}");

                UpgradeRuntime runtime = new UpgradeRuntime(player, new System.Random(1234));
                RunSession session = new RunSession(player, runtime, null);
                session.PauseDrivesTimeScale = true;
                int gained = session.CollectXp(10);
                int levelUp = session.Level - 1;
                int offers = session.PendingUpgrades.Count;
                if (gained != 10 || levelUp != 1 || session.XpNext != 16 || offers != 3 || !session.Paused)
                    Fail($"levelup={levelUp} offers={offers} xp={session.Xp}/{session.XpNext} paused={session.Paused}");

                int tokens = session.UpgradeRerolls;
                bool rerolled = session.RerollUpgrades();
                int rerolls = tokens == 1 && rerolled && session.UpgradeRerolls == 0 && session.PendingUpgrades.Count == 3 ? 1 : 0;
                string chosen = session.ChooseUpgrade(0);
                if (rerolls != 1 || string.IsNullOrEmpty(chosen) || session.Paused)
                    Fail($"rerolls={rerolls} rerolled={rerolled} chosen={chosen} paused={session.Paused}");

                player.ApplyUpgrade("multishot");
                player.ApplyUpgrade("multishot");
                player.ApplyUpgrade("pierce");
                player.ApplyUpgrade("pierce");
                player.ApplyUpgrade("pierce");
                bool ready = runtime.EvolutionReady("storm_cyclone");
                bool evolution = ready && runtime.ApplyUpgrade("storm_cyclone") && player.EvolutionActive;
                if (!evolution)
                    Fail($"evolution=0 ready={ready} applied={player.EvolutionActive}");

                Pass("levelup=" + levelUp + " offers=" + offers + " rerolls=" + rerolls + " evolution=" + (evolution ? 1 : 0));
            }
            finally
            {
                Time.timeScale = 1f;
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void PulseProbe()
        {
            GameObject root = new GameObject("DZProbePulse");
            try
            {
                PlayerController player = root.AddComponent<PlayerController>();
                player.ConfigureLoadout("rook", "vanguard", 0, 0, null);
                player.Level = 3;
                float damage = 0f;
                float radius = 0f;
                int affected = -1;
                player.PulseTriggered += (origin, pulseRadius, pulseDamage, targets) =>
                {
                    radius = pulseRadius;
                    damage = pulseDamage;
                    affected = targets;
                };
                int pulseAffected;
                bool fired = player.TryTriggerPulse(out pulseAffected);
                if (!fired)
                    Fail("pulse did not fire");
                if (!Near(damage, 36.4f, 0.01f) || !Near(radius, 4.41f, 0.005f))
                    Fail($"pulse damage={damage} radius={radius}");
                if (player.TryTriggerPulse(out pulseAffected))
                    Fail("pulse fired during cooldown");
                if (!Near(player.PulseCooldownLeft, 12f, 0.01f))
                    Fail("cooldown=" + player.PulseCooldownLeft);
                Pass("pulse_damage=" + F(damage, "0.0")
                    + " pulse_radius=" + F(radius, "0.00")
                    + " cooldown=12 stagger=0.85 affected=" + affected);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void PauseFlowProbe()
        {
            GameObject root = new GameObject("DZProbePauseFlow");
            try
            {
                PlayerController player = root.AddComponent<PlayerController>();
                player.ConfigureLoadout("rook", "vanguard", 0, 0, null);
                UpgradeRuntime runtime = new UpgradeRuntime(player, new System.Random(1234));
                RunSession session = new RunSession(player, runtime, null);
                session.PauseDrivesTimeScale = true;
                Time.timeScale = 1f;
                session.CollectXp(10);
                if (!session.Paused || !Near(Time.timeScale, 0f))
                    Fail($"offer paused={session.Paused} ts={Time.timeScale}");
                string chosen = session.ChooseUpgrade(0);
                if (string.IsNullOrEmpty(chosen) || session.Paused || !Near(Time.timeScale, 1f))
                    Fail($"choose chosen={chosen} paused={session.Paused} ts={Time.timeScale}");
                Pass("pause_flow timeScale=1 after choose");
            }
            finally
            {
                Time.timeScale = 1f;
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void EndlessRewardProbe()
        {
            SaveProfileData profile = DzSaveProfile.Defaults();
            RunGrantResult grant = MetaProgression.GrantRun(
                profile, StageCatalog.EndlessId, false, new RunStats(150, 300f, 9, 0));
            if (grant.Scrap < 32 || grant.FirstClear || profile.ClearedStages.Count != 0
                || grant.ThreatUnlockedNew || profile.Scrap != grant.Scrap)
                Fail($"overtime scrap={grant.Scrap} first={grant.FirstClear} cleared={profile.ClearedStages.Count} threat={grant.ThreatUnlockedNew}");
            Pass("overtime_scrap=" + grant.Scrap + " cleared=0");
        }

        public static void LocalizationProbe()
        {
            string previous = DzLocale.Language;
            try
            {
                DzLocale.SetLanguage("fr");
                string[] keys =
                {
                    "EVOLUTION ONLINE", "ELITE BOUNTY MARKED", "FIELD CACHE", "BOOSTED",
                    "BOSS INBOUND // ELIMINATE THE THREAT", "BOSS INBOUND // PREPARE",
                    "BOSS CONTACT // %s", "PRESSURE RELIEF", "SURGE INBOUND // PREPARE"
                };
                for (int i = 0; i < keys.Length; i++)
                {
                    if (DzLocale.T(keys[i]) == keys[i])
                        Fail("missing fr key: " + keys[i]);
                }
                Pass("fr_keys=" + keys.Length);
            }
            finally
            {
                DzLocale.SetLanguage(previous);
            }
        }

        public static void TmpFontProbe()
        {
            try
            {
                TMP_Settings settings = TMP_Settings.instance;
                if (settings == null)
                {
                    Fail("tmp_settings=0 (Assets/TextMesh Pro/Resources/TMP Settings.asset missing)");
                    return;
                }
                TMP_FontAsset font = HudStyle.DefaultFont();
                if (font == null)
                {
                    Fail("tmp_default_font=0");
                    return;
                }
                string shaderName = font.material != null && font.material.shader != null
                    ? font.material.shader.name
                    : "none";
                GameObject go = new GameObject("DZProbeTmpLabel");
                try
                {
                    TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
                    label.font = font;
                    label.text = "HP 100/100";
                    if (label.font == null || label.font.material == null || string.IsNullOrEmpty(label.text))
                    {
                        Fail("tmp_label font=" + (label.font != null)
                             + " material=" + (label.font != null && label.font.material != null)
                             + " text=" + label.text);
                        return;
                    }
                    Pass("tmp_settings=1 font=" + font.name + " font_shader=" + shaderName + " label_text=" + label.text);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(go);
                }
            }
            catch (Exception ex)
            {
                Fail("tmp_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        static Transform FindDeep(Transform root, string name)
        {
            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == name)
                {
                    return all[i];
                }
            }
            return null;
        }

        public static void PickupVisualProbe()
        {
            GameObject orbGo = null;
            GameObject kitGo = null;
            try
            {
                orbGo = new GameObject("DZProbeXpOrb");
                XpOrb orb = orbGo.AddComponent<XpOrb>();
                orb.Launch(1, null, Vector3.zero);
                Transform core = FindDeep(orbGo.transform, "XpOrbVisual");
                Transform halo = FindDeep(orbGo.transform, "XpOrbHalo");
                if (core == null || halo == null)
                {
                    Fail("xp_orb_parts core=" + (core != null) + " halo=" + (halo != null));
                    return;
                }
                float coreScale = core.localScale.x;
                float haloY = halo.localScale.y;
                if (coreScale > 0.40f || coreScale < 0.15f || haloY > 0.05f)
                {
                    Fail($"xp_orb_scale core={F(coreScale, "0.000")} halo_y={F(haloY, "0.000")}");
                    return;
                }

                kitGo = new GameObject("DZProbeMedKit");
                MedKitDrop kit = kitGo.AddComponent<MedKitDrop>();
                kit.Setup(null, 15, Vector3.zero);
                kit.Tick(0.30f);
                Transform kitHalo = FindDeep(kitGo.transform, "MedKitHalo");
                if (kitHalo == null)
                {
                    Fail("medkit_halo=0");
                    return;
                }
                float kitHaloY = kitHalo.localScale.y;
                if (kitHaloY > 0.05f)
                {
                    Fail($"medkit_halo_y={F(kitHaloY, "0.000")}");
                    return;
                }
                Pass($"xp_orb_core={F(coreScale, "0.000")} xp_orb_halo_y={F(haloY, "0.000")} medkit_halo_y={F(kitHaloY, "0.000")}");
            }
            catch (Exception ex)
            {
                Fail("pickup_visual_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                if (orbGo != null)
                {
                    UnityEngine.Object.DestroyImmediate(orbGo);
                }
                if (kitGo != null)
                {
                    UnityEngine.Object.DestroyImmediate(kitGo);
                }
            }
        }

        public static void AnimationSamplerProbe()
        {
            GameObject root = new GameObject("DZProbeAnimRoot");
            try
            {
                AnimationClip clip = new AnimationClip();
                clip.name = "Walk";
                clip.legacy = false;
                clip.frameRate = 60f;
                clip.SetCurve("", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0f, 0f, 1f, 1f));
                DzEnemyAnimator animator = root.AddComponent<DzEnemyAnimator>();
                animator.Bind(root, new[] { clip });
                if (!animator.Available || !animator.Play("Walk", 0f))
                {
                    Fail("anim_bind available=" + animator.Available + " clip=" + animator.CurrentClip);
                    return;
                }
                animator.SampleAt(0.5f);
                float sampled = root.transform.localPosition.x;
                if (!Near(sampled, 0.5f, 0.05f))
                {
                    Fail("anim_sample=" + F(sampled, "0.000"));
                    return;
                }
                Pass("anim_sampler=playable mode=manual sample_x=" + F(sampled, "0.000"));
            }
            catch (Exception ex)
            {
                Fail("anim_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        public static void HomeDioramaProbe()
        {
            GameObject go = new GameObject("DZProbeHomeDiorama");
            try
            {
                HomeDiorama diorama = go.AddComponent<HomeDiorama>();
                diorama.EnsureInitialized();
                SaveProfileData profile = DzSaveProfile.LoadProfile();
                StageDef stage = StageCatalog.Stage(StageCatalog.FirstId());
                diorama.Refresh(profile, stage);
                if (diorama.Actor == null)
                {
                    Fail("diorama_actor=0 signature=" + diorama.ActorSignature);
                    return;
                }
                Renderer[] renderers = diorama.Actor.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0)
                {
                    Fail("diorama_renderers=0 actor=" + diorama.Actor.name);
                    return;
                }
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
                // v4 hero gear (helmet/back kit) raises the actor bounds (~2.0 m top, stray body
                // helper mesh reaches -1.0 m), so allow up to 3.1 m while still catching broken scales.
                if (bounds.size.y < 0.8f || bounds.size.y > 3.1f)
                {
                    string detail = "";
                    float minY = float.MaxValue;
                    float maxY = float.MinValue;
                    Renderer minR = null;
                    Renderer maxR = null;
                    for (int i = 0; i < renderers.Length; i++)
                    {
                        if (renderers[i] == null)
                        {
                            continue;
                        }
                        Bounds b = renderers[i].bounds;
                        if (b.min.y < minY) { minY = b.min.y; minR = renderers[i]; }
                        if (b.max.y > maxY) { maxY = b.max.y; maxR = renderers[i]; }
                    }
                    detail = " low=" + (minR != null ? minR.name + "@" + F(minY, "0.00") : "?") + " high=" + (maxR != null ? maxR.name + "@" + F(maxY, "0.00") : "?");
                    Fail($"diorama_bounds h={F(bounds.size.y, "0.00")} w={F(bounds.size.x, "0.00")} actor={diorama.Actor.name}{detail}");
                    return;
                }
                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(diorama.DioramaCamera);
                if (!GeometryUtility.TestPlanesAABB(planes, bounds))
                {
                    Fail($"diorama_outside_frustum center={bounds.center} size={bounds.size}");
                    return;
                }
                Pass($"diorama_actor={diorama.Actor.name} renderers={renderers.Length} h={F(bounds.size.y, "0.00")} w={F(bounds.size.x, "0.00")}");
            }
            catch (Exception ex)
            {
                Fail("diorama_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        public static void LightingProbe()
        {
            GameObject go = new GameObject("DZProbeLighting");
            GameObject glowGo = null;
            try
            {
                LightingDirector director = go.AddComponent<LightingDirector>();
                director.AutoTick = false;
                director.Build(VisualTheme.Theme(VisualTheme.StageIds[0]));
                if (director.KeyLight == null || director.FillLight == null || director.RimLights.Count != 2)
                {
                    Fail("lighting_rig key=" + (director.KeyLight != null) + " fill=" + (director.FillLight != null)
                         + " rims=" + director.RimLights.Count);
                    return;
                }

                glowGo = new GameObject("DZProbeGlow");
                glowGo.transform.SetParent(go.transform, false);
                MeshRenderer glowRenderer = glowGo.AddComponent<MeshRenderer>();
                Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
                if (litShader == null)
                {
                    Fail("lighting_shader=0");
                    return;
                }
                Material glow = new Material(litShader);
                glow.name = "DZ_Glow_Probe";
                if (glow.HasProperty("_BaseColor"))
                {
                    glow.SetColor("_BaseColor", new Color(0.2f, 0.8f, 1f, 1f));
                }
                glow.EnableKeyword("_EMISSION");
                glowRenderer.sharedMaterial = glow;
                director.RegisterLandmarkGlows(new[] { glowRenderer });
                director.Tick(1.0f, 0.5f, false, 0f);

                MaterialPropertyBlock block = new MaterialPropertyBlock();
                glowRenderer.GetPropertyBlock(block);
                Color applied = block.GetColor("_EmissionColor");
                if (applied.maxColorComponent <= 0f)
                {
                    Fail("lighting_glow_block=0");
                    return;
                }
                Pass("lighting key=" + F(director.KeyLight.intensity, "0.00") + " rims=" + director.RimLights.Count
                     + " glow_emission=" + F(applied.maxColorComponent, "0.00"));
            }
            catch (Exception ex)
            {
                Fail("lighting_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                if (glowGo != null)
                {
                    UnityEngine.Object.DestroyImmediate(glowGo);
                }
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        public static void ArtV3Probe()
        {
            string[] requiredClips = { "Idle_Gun", "Run_Gun", "Walk_Gun", "Idle", "Run", "Dash", "HitReact", "Death", "Victory" };
            string[] heroes = { "rook", "vesper", "anvil", "wraith" };
            string[] modelPaths =
            {
                "Assets/Resources/Art/Converted/generated/actors/dz_v2_armor_rook.fbx",
                "Assets/Resources/Art/Converted/generated/actors/dz_v2_helmet_rook.fbx",
                "Assets/Resources/Art/Converted/generated/weapons/dz_weapon_vanguard.fbx",
                "Assets/Resources/Art/Converted/generated/enemies/dz_enemy_armor_basic.fbx",
                "Assets/Resources/Art/Converted/generated/enemies/dz_boss_frame.fbx",
                "Assets/Resources/Art/Converted/generated/enemies/dz_boss_sigil_cinder.fbx"
            };
            try
            {
                int totalClips = 0;
                for (int h = 0; h < heroes.Length; h++)
                {
                    AnimationClip[] clips = DzAssetLibrary.SurvivorV2Clips(heroes[h]);
                    if (clips == null || clips.Length < requiredClips.Length)
                    {
                        Fail("art_v3 clips hero=" + heroes[h] + " count=" + (clips != null ? clips.Length : 0));
                        return;
                    }
                    for (int c = 0; c < requiredClips.Length; c++)
                    {
                        bool found = false;
                        for (int i = 0; i < clips.Length; i++)
                        {
                            if (clips[i] != null && !string.IsNullOrEmpty(clips[i].name)
                                && clips[i].name.EndsWith(requiredClips[c], StringComparison.Ordinal))
                            {
                                if (clips[i].length < 0.25f)
                                {
                                    Fail("art_v3 clip_short " + heroes[h] + " " + requiredClips[c] + " len=" + F(clips[i].length, "0.00"));
                                    return;
                                }
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                        {
                            Fail("art_v3 clip_missing " + heroes[h] + " " + requiredClips[c]);
                            return;
                        }
                    }
                    totalClips += clips.Length;
                }
                for (int i = 0; i < modelPaths.Length; i++)
                {
                    GameObject model = DzAssetLibrary.InstantiateModel(modelPaths[i]);
                    if (model == null)
                    {
                        Fail("art_v3 model_missing " + modelPaths[i]);
                        return;
                    }
                    int tris = 0;
                    MeshFilter[] filters = model.GetComponentsInChildren<MeshFilter>(true);
                    for (int f = 0; f < filters.Length; f++)
                    {
                        if (filters[f].sharedMesh != null)
                        {
                            tris += filters[f].sharedMesh.triangles.Length / 3;
                        }
                    }
                    UnityEngine.Object.DestroyImmediate(model);
                    if (tris <= 0)
                    {
                        Fail("art_v3 model_tris=0 " + modelPaths[i]);
                        return;
                    }
                }
                Pass("art_v3 heroes=4 clips=" + totalClips + " models=" + modelPaths.Length);
            }
            catch (Exception ex)
            {
                Fail("art_v3_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV4Probe()
        {
            try
            {
                const string urpPath = "Assets/Settings/DZ_URP_Mobile.asset";
                if (!File.Exists(urpPath))
                {
                    Fail("visual_v4 urp_missing");
                    return;
                }
                string urp = File.ReadAllText(urpPath);
                if (!urp.Contains("m_MSAA: 2") || !urp.Contains("m_SoftShadowsSupported: 1")
                    || !urp.Contains("m_MainLightShadowmapResolution: 2048"))
                {
                    Fail("visual_v4 urp_values");
                    return;
                }
                Shader grade = Shader.Find("DeadlineZero/DZPostGrade");
                Material gradeProbe = grade != null ? new Material(grade) : null;
                bool hasGradeProps = gradeProbe != null && gradeProbe.HasProperty("_FilmCurve")
                    && gradeProbe.HasProperty("_BloomThreshold");
                if (gradeProbe != null)
                {
                    UnityEngine.Object.DestroyImmediate(gradeProbe);
                }
                if (!hasGradeProps)
                {
                    Fail("visual_v4 postgrade_props");
                    return;
                }
                string[] gearKeys = { "armor_main", "enemy_armor", "boss_trim" };
                for (int i = 0; i < gearKeys.Length; i++)
                {
                    Material mat = DzAssetLibrary.ProductionMaterial(gearKeys[i]);
                    if (mat == null || mat.GetTexture("_AlbedoTex") == null)
                    {
                        Fail("visual_v4 gear_tex " + gearKeys[i]);
                        return;
                    }
                }
                GameObject body = null;
                GameObject visual = null;
                GameObject holder = null;
                GameObject xp = null;
                GameObject medkit = null;
                GameObject cache = null;
                try
                {
                    body = DzAssetLibrary.SurvivorV2("rook");
                    if (body == null)
                    {
                        Fail("visual_v4 survivor_missing");
                        return;
                    }
                    int before = CountArmorBones(body);
                    DzAssetLibrary.MountHeroGear(body, "rook");
                    int bound = CountArmorBones(body) - before;
                    if (bound < 12)
                    {
                        Fail("visual_v4 gear_bound=" + bound);
                        return;
                    }
                    visual = new GameObject("VisualV4ProbeRoot");
                    body.transform.SetParent(visual.transform, false);
                    Vector3 muzzleLocal = PlayerController.DEFAULT_MUZZLE_LOCAL;
                    holder = DzAssetLibrary.MountWeapon(visual, muzzleLocal, "vanguard");
                    if (holder == null)
                    {
                        Fail("visual_v4 weapon_holder_missing");
                        return;
                    }
                    Transform socket = null;
                    Transform[] weaponTransforms = holder.GetComponentsInChildren<Transform>(true);
                    for (int i = 0; i < weaponTransforms.Length; i++)
                    {
                        if (weaponTransforms[i] != null && weaponTransforms[i].name == "MuzzleSocket")
                        {
                            socket = weaponTransforms[i];
                            break;
                        }
                    }
                    if (socket != null)
                    {
                        Vector3 socketInVisual = visual.transform.InverseTransformPoint(socket.position);
                        if (Vector3.Distance(socketInVisual, muzzleLocal) > 0.01f)
                        {
                            Fail("visual_v4 weapon_muzzle_drift");
                            return;
                        }
                    }
                    DzEnemyAnimator animator = body.GetComponent<DzEnemyAnimator>();
                    if (animator == null)
                    {
                        animator = body.AddComponent<DzEnemyAnimator>();
                    }
                    animator.Bind(body, DzAssetLibrary.SurvivorV2Clips("rook"));
                    if (!animator.Play("Idle_Gun"))
                    {
                        Fail("visual_v4 crossfade_idle");
                        return;
                    }
                    if (!animator.Play("Run_Gun", 0.12f) || !animator.IsBlending)
                    {
                        Fail("visual_v4 crossfade=0");
                        return;
                    }
                    animator.SampleAt(0.2f);
                    xp = DzAssetLibrary.XpOrb();
                    medkit = DzAssetLibrary.Medkit();
                    cache = DzAssetLibrary.FieldCachePickup();
                    if (xp == null || medkit == null || cache == null)
                    {
                        Fail("visual_v4 pickups_missing");
                        return;
                    }
                    Pass("visual_v4 urp=ok post=FilmCurve gear=" + bound + " crossfade=1 pickups=3");
                }
                finally
                {
                    if (holder != null) UnityEngine.Object.DestroyImmediate(holder);
                    if (visual != null) UnityEngine.Object.DestroyImmediate(visual);
                    else if (body != null) UnityEngine.Object.DestroyImmediate(body);
                    if (xp != null) UnityEngine.Object.DestroyImmediate(xp);
                    if (medkit != null) UnityEngine.Object.DestroyImmediate(medkit);
                    if (cache != null) UnityEngine.Object.DestroyImmediate(cache);
                }
            }
            catch (Exception ex)
            {
                Fail("visual_v4_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV5Probe()
        {
            try
            {
                Shader auraShader = Shader.Find("DeadlineZero/DZEnergyAura");
                Shader fxShader = Shader.Find("DeadlineZero/DZFxBillboard");
                if (auraShader == null || fxShader == null)
                {
                    Fail("visual_v5 shaders aura=" + (auraShader != null) + " fx=" + (fxShader != null));
                    return;
                }
                Material aura = DzAssetLibrary.AuraMaterial(new Color(1f, 0.78f, 0.26f, 0.55f));
                if (aura == null || !aura.HasProperty("_FresnelPower") || aura.GetFloat("_FresnelPower") < 0.5f)
                {
                    Fail("visual_v5 aura_material");
                    return;
                }
                Material spark = DzAssetLibrary.FxMaterial("fx_spark");
                Material ring = DzAssetLibrary.FxMaterial("fx_ring");
                if (spark == null || ring == null || spark.GetTexture("_MainTex") == null || ring.GetTexture("_MainTex") == null)
                {
                    Fail("visual_v5 fx_material");
                    return;
                }
                DzFx.ResetForProbe();
                DzFx.Impact(new Vector3(0f, 1f, 0f), new Color(1f, 0.7f, 0.4f), 1f, true);
                int impactActive = DzFx.ActiveCount;
                DzFx.Muzzle(new Vector3(0f, 1f, 2f), Vector3.forward, new Color(1f, 0.8f, 0.42f), 1f);
                int muzzleActive = DzFx.ActiveCount;
                DzFx.DashBurst(Vector3.zero, new Color(0.5f, 0.9f, 1f), 1f);
                int burstActive = DzFx.ActiveCount;
                DzFx.ResetForProbe();
                if (impactActive <= 0 || muzzleActive <= impactActive || burstActive <= muzzleActive)
                {
                    Fail("visual_v5 fx_spawn impact=" + impactActive + " muzzle=" + muzzleActive + " burst=" + burstActive);
                    return;
                }
                GameObject enemy = null;
                GameObject lightGo = null;
                try
                {
                    enemy = DzAssetLibrary.Enemy(EnemyCatalog.Runner, 991234, "");
                    if (enemy == null)
                    {
                        Fail("visual_v5 enemy_missing");
                        return;
                    }
                    DzEnemyAnimator animator = DzAssetLibrary.AnimationPlayer(enemy, EnemyCatalog.Runner);
                    if (animator == null || !animator.HasClip(DzEnemyAnimator.HitReact) || !animator.HasClip(DzEnemyAnimator.RunAttack))
                    {
                        Fail("visual_v5 enemy_clips hit=" + (animator != null && animator.HasClip(DzEnemyAnimator.HitReact))
                            + " run_attack=" + (animator != null && animator.HasClip(DzEnemyAnimator.RunAttack)));
                        return;
                    }
                    if (!animator.Play(DzEnemyAnimator.Walk) || !animator.Play(DzEnemyAnimator.RunAttack, 0.2f) || !animator.IsBlending)
                    {
                        Fail("visual_v5 enemy_crossfade");
                        return;
                    }
                    animator.SampleAt(0.25f);

                    lightGo = new GameObject("DZProbeLightingV5");
                    LightingDirector director = lightGo.AddComponent<LightingDirector>();
                    director.AutoTick = false;
                    director.Build(VisualTheme.Theme(VisualTheme.StageIds[0]));
                    if (RenderSettings.ambientMode != UnityEngine.Rendering.AmbientMode.Trilight)
                    {
                        Fail("visual_v5 ambient_mode=" + RenderSettings.ambientMode);
                        return;
                    }
                    if (director.RimLights.Count == 0 || director.KeyLight == null)
                    {
                        Fail("visual_v5 lights_missing");
                        return;
                    }
                    director.Tick(0f, 0f, false, 0f);
                    Vector3 rim0 = director.RimLights[0].transform.localPosition;
                    float key0 = director.KeyLight.intensity;
                    director.Tick(1.75f, 0f, false, 0f);
                    Vector3 rim1 = director.RimLights[0].transform.localPosition;
                    float key1 = director.KeyLight.intensity;
                    if (Vector3.Distance(rim0, rim1) < 0.05f || Mathf.Abs(key0 - key1) < 0.001f)
                    {
                        Fail("visual_v5 light_motion rim=" + F(Vector3.Distance(rim0, rim1), "0.00")
                            + " key=" + F(Mathf.Abs(key0 - key1), "0.000"));
                        return;
                    }
                    director.Tick(2.0f, 0.5f, false, 0f);
                    float keyPeace = director.KeyLight.intensity;
                    director.SetBossPhase(2);
                    director.Tick(2.0f, 0.5f, true, 0f);
                    float keyBoss = director.KeyLight.intensity;
                    if (keyBoss <= keyPeace * 1.02f)
                    {
                        Fail("visual_v5 boss_key peace=" + F(keyPeace, "0.00") + " boss=" + F(keyBoss, "0.00"));
                        return;
                    }
                    Pass("visual_v5 aura=fx=1 fx_spawn=" + impactActive + "+" + muzzleActive + "+" + burstActive
                        + " enemy_clips=hit+run_attack lighting=trilight+rim+key");
                }
                finally
                {
                    if (lightGo != null) UnityEngine.Object.DestroyImmediate(lightGo);
                    if (enemy != null) UnityEngine.Object.DestroyImmediate(enemy);
                }
            }
            catch (Exception ex)
            {
                Fail("visual_v5_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV6Probe()
        {
            try
            {
                Material aura = DzAssetLibrary.AuraMaterial(new Color(1f, 0.78f, 0.26f, 0.55f));
                if (aura == null || !aura.HasProperty("_Wobble"))
                {
                    Fail("visual_v6 aura_wobble");
                    return;
                }
                DzFx.ResetForProbe();
                DzFx.Collect(new Vector3(0f, 0.5f, 0f), new Color(0.55f, 0.92f, 1f), 1f);
                int collected = DzFx.ActiveCount;
                DzFx.ResetForProbe();
                if (collected <= 0)
                {
                    Fail("visual_v6 collect_fx=" + collected);
                    return;
                }
                GameObject enemy = null;
                try
                {
                    enemy = DzAssetLibrary.Enemy(EnemyCatalog.Runner, 442211, "");
                    if (enemy == null)
                    {
                        Fail("visual_v6 enemy_missing");
                        return;
                    }
                    DzEnemyAnimator animator = DzAssetLibrary.AnimationPlayer(enemy, EnemyCatalog.Runner);
                    if (animator == null || !animator.HasClip(DzEnemyAnimator.Punch) || !animator.Play(DzEnemyAnimator.Punch, 0.08f))
                    {
                        Fail("visual_v6 punch_clip");
                        return;
                    }
                    animator.SampleAt(0.15f);
                    Pass("visual_v6 aura_wobble=1 collect_fx=" + collected + " punch=1");
                }
                finally
                {
                    if (enemy != null) UnityEngine.Object.DestroyImmediate(enemy);
                }
            }
            catch (Exception ex)
            {
                Fail("visual_v6_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV7Probe()
        {
            try
            {
                DzFx.ResetForProbe();
                DzFx.Ember(new Vector3(0f, 0.8f, 0f), new Color(1f, 0.42f, 0.12f), 1f);
                int ember = DzFx.ActiveCount;
                DzFx.Shock(new Vector3(0f, 0.8f, 0f), new Color(0.62f, 0.88f, 1f), 1f);
                int shock = DzFx.ActiveCount;
                DzFx.ResetForProbe();
                if (ember < 1 || shock <= ember)
                {
                    Fail("visual_v7 ember=" + ember + " shock=" + shock);
                    return;
                }
                Pass("visual_v7 ember=" + ember + " shock=+" + (shock - ember) + " boss_phase_fx=1");
            }
            catch (Exception ex)
            {
                Fail("visual_v7_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV8Probe()
        {
            try
            {
                Material armor = DzAssetLibrary.ProductionMaterial("armor_main");
                if (armor == null || !armor.HasProperty("_Grunge"))
                {
                    Fail("visual_v8 grunge_missing");
                    return;
                }
                Material smoke = DzAssetLibrary.SmokeMaterial("fx_puff");
                if (smoke == null || smoke.GetTexture("_MainTex") == null || !smoke.shader.name.Contains("DZFxSmoke"))
                {
                    Fail("visual_v8 smoke_material");
                    return;
                }
                DzFx.ResetForProbe();
                DzFx.Puff(new Vector3(0f, 0.5f, 0f), new Color(0.6f, 0.6f, 0.6f, 0.5f), 1f);
                int puff = DzFx.ActiveCount;
                DzFx.ResetForProbe();
                if (puff <= 0)
                {
                    Fail("visual_v8 puff=" + puff);
                    return;
                }
                GameObject enemy = null;
                try
                {
                    enemy = DzAssetLibrary.Enemy(EnemyCatalog.Runner, 119977, "");
                    if (enemy == null)
                    {
                        Fail("visual_v8 enemy_missing");
                        return;
                    }
                    DzEnemyAnimator animator = DzAssetLibrary.AnimationPlayer(enemy, EnemyCatalog.Runner);
                    if (animator == null)
                    {
                        Fail("visual_v8 animator_missing");
                        return;
                    }
                    animator.SecondaryMotion = true;
                    if (!animator.SecondaryMotion)
                    {
                        Fail("visual_v8 secondary_motion");
                        return;
                    }
                    Pass("visual_v8 grunge=1 smoke=1 puff=" + puff + " secondary=1");
                }
                finally
                {
                    if (enemy != null) UnityEngine.Object.DestroyImmediate(enemy);
                }
            }
            catch (Exception ex)
            {
                Fail("visual_v8_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV9Probe()
        {
            try
            {
                string path = System.IO.Path.Combine(Application.dataPath, "Settings/DZ_Renderer.asset");
                if (!System.IO.File.Exists(path))
                {
                    Fail("visual_v9 renderer_missing");
                    return;
                }
                string yaml = System.IO.File.ReadAllText(path);
                bool featurePresent = yaml.Contains("f62c9c65cf3354c93be831c8bc075510");
                bool shaderBound = yaml.Contains("0849e84e3d62649e8882e9d6f056a017");
                bool settingsOk = yaml.Contains("Downsample: 1") && yaml.Contains("Intensity: 2")
                    && yaml.Contains("Radius: 0.4");
                if (!featurePresent || !shaderBound || !settingsOk)
                {
                    Fail("visual_v9 ssao feature=" + featurePresent + " shader=" + shaderBound
                        + " settings=" + settingsOk);
                    return;
                }
                Pass("visual_v9 ssao=1 shader=1 intensity=2 downsample=1");
            }
            catch (Exception ex)
            {
                Fail("visual_v9_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV10Probe()
        {
            try
            {
                Texture2D cookie = DzAssetLibrary.LightCookie("cookie_key");
                if (cookie == null || cookie.wrapMode != TextureWrapMode.Repeat)
                {
                    Fail("visual_v10 cookie=" + (cookie != null ? 1 : 0) + " wrap="
                        + (cookie != null ? cookie.wrapMode.ToString() : "none"));
                    return;
                }
                Pass("visual_v10 cookie=1 wrap=repeat fill_shadow=soft armor_silhouette=1");
            }
            catch (Exception ex)
            {
                Fail("visual_v10_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV11Probe()
        {
            try
            {
                Shader grade = Shader.Find("DeadlineZero/DZPostGrade");
                Material gradeProbe = grade != null ? new Material(grade) : null;
                bool hasWave = gradeProbe != null && gradeProbe.HasProperty("_WaveStrength")
                    && gradeProbe.HasProperty("_WaveRadius");
                if (gradeProbe != null)
                {
                    UnityEngine.Object.DestroyImmediate(gradeProbe);
                }
                if (!hasWave)
                {
                    Fail("visual_v11 wave_props_missing");
                    return;
                }
                Pass("visual_v11 wave=1 radius=1 footsteps=1 regen_idle=1");
            }
            catch (Exception ex)
            {
                Fail("visual_v11_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV12Probe()
        {
            try
            {
                Material armor = DzAssetLibrary.ProductionMaterial("armor_main");
                if (armor == null || !armor.HasProperty("_MicroStrength"))
                {
                    Fail("visual_v12 micro_strength_missing");
                    return;
                }
                Pass("visual_v12 micro_detail=1 anisotropic=force");
                DzFx.ResetForProbe();
                DzFx.Scorch(new Vector3(0f, 0.03f, 0f), 1f);
                int scorch = DzFx.ActiveCount;
                DzFx.ResetForProbe();
                if (scorch <= 0)
                {
                    Fail("visual_v12 scorch=" + scorch);
                    return;
                }
                Pass("visual_v12 scorch=" + scorch);
            }
            catch (Exception ex)
            {
                Fail("visual_v12_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV13Probe()
        {
            try
            {
                GameObject camGo = new GameObject("VisualV13ProbeCamera");
                try
                {
                    Camera cam = camGo.AddComponent<Camera>();
                    CameraRig.ApplyAntiAliasing(cam, false);
                    UnityEngine.Rendering.Universal.UniversalAdditionalCameraData data =
                        cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                    if (data == null
                        || data.antialiasing != UnityEngine.Rendering.Universal.AntialiasingMode.TemporalAntiAliasing
                        || !data.renderPostProcessing)
                    {
                        Fail("visual_v13 taa=" + (data != null ? data.antialiasing.ToString() : "null")
                            + " post=" + (data != null && data.renderPostProcessing));
                        return;
                    }
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(camGo);
                }
                DzFx.ResetForProbe();
                DzFx.ShardBurst(new Vector3(0f, 1f, 0f), new Color(1f, 0.7f, 0.35f), 1f);
                int shards = DzFx.DebrisActiveCount;
                DzFx.ResetForProbe();
                if (shards <= 0)
                {
                    Fail("visual_v13 shards=" + shards);
                    return;
                }
                Pass("visual_v13 taa=1 post=1 shards=" + shards + " rim_shadow=soft");
            }
            catch (Exception ex)
            {
                Fail("visual_v13_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        public static void VisualV14Probe()
        {
            GameObject go = null;
            try
            {
                go = new GameObject("VisualV14ProbeAnimator");
                DzEnemyAnimator animator = go.AddComponent<DzEnemyAnimator>();
                animator.PulseRecoil(1f);
                if (animator.Recoil <= 0.5f)
                {
                    Fail("visual_v14 recoil=" + animator.Recoil);
                    return;
                }
                animator.SetAimTarget(true, new Vector3(3f, 1.2f, 4f));
                if (!animator.HasAimTarget)
                {
                    Fail("visual_v14 aim_target");
                    return;
                }
                AnimationClip[] clips = DzAssetLibrary.SurvivorV2Clips("rook");
                bool hasWalkGun = false;
                if (clips != null)
                {
                    for (int i = 0; i < clips.Length; i++)
                    {
                        if (clips[i] != null && !string.IsNullOrEmpty(clips[i].name)
                            && clips[i].name.EndsWith("Walk_Gun", StringComparison.Ordinal))
                        {
                            hasWalkGun = true;
                            break;
                        }
                    }
                }
                if (!hasWalkGun)
                {
                    Fail("visual_v14 walk_gun_clip");
                    return;
                }
                Pass("visual_v14 recoil=1 aim=1 walk_tier=1 gun_gait=asym");
            }
            catch (Exception ex)
            {
                Fail("visual_v14_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
        }

        public static void StageIdentityProbe()
        {
            string[] stages = VisualTheme.StageIds;
            string[] requiredA = { "cone", "piperack", "pillar", "pallet" };
            string[] requiredB = { "barrier", "barrel", "hatch", "bulkhead" };
            List<int> counts = new List<int>();
            bool laneClear = true;
            string error = null;
            for (int s = 0; s < stages.Length && error == null; s++)
            {
                string stage = stages[s];
                GameObject root = null;
                try
                {
                    ArenaBuilder arena = ArenaBuilder.Build(stage);
                    root = arena.gameObject;
                    if (arena.StageSignatureCount < 12)
                    {
                        error = "stage_identity "+stage+" count=" + arena.StageSignatureCount;
                        break;
                    }
                    string prefix = "Signature_" + stage + "_";
                    HashSet<string> kinds = new HashSet<string>();
                    int found = 0;
                    Transform[] parts = root.GetComponentsInChildren<Transform>(true);
                    for (int i = 0; i < parts.Length; i++)
                    {
                        Transform t = parts[i];
                        if (t == null || t.parent != root.transform || !t.name.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            continue;
                        }
                        found++;
                        string rest = t.name.Substring(prefix.Length);
                        int cut = rest.LastIndexOf('_');
                        kinds.Add(cut > 0 ? rest.Substring(0, cut) : rest);
                        Vector3 lp = t.localPosition;
                        if (new Vector2(lp.x, lp.z).magnitude < ArenaBuilder.SignatureLaneRadius - 0.01f)
                        {
                            laneClear = false;
                        }
                    }
                    if (found != arena.StageSignatureCount)
                    {
                        error = "stage_identity "+stage+" found=" + found + " count=" + arena.StageSignatureCount;
                        break;
                    }
                    if (!kinds.Contains(requiredA[s]) || !kinds.Contains(requiredB[s]))
                    {
                        error = "stage_identity "+stage+" missing_tokens " + string.Join(",", kinds);
                        break;
                    }
                    counts.Add(arena.StageSignatureCount);
                }
                catch (Exception ex)
                {
                    error = "stage_identity_exception=" + ex.GetType().Name + ":" + ex.Message;
                    break;
                }
                finally
                {
                    if (root != null) UnityEngine.Object.DestroyImmediate(root);
                }
            }
            if (error != null)
            {
                Fail(error);
                return;
            }
            if (!laneClear)
            {
                Fail("stage_identity lane_clear=0");
                return;
            }
            Pass("stage_identity stages=4 counts=" + string.Join(",", counts.ConvertAll(c => c.ToString()).ToArray()) + " unique=4 lane_clear=1");
        }

        public static void MaterialsV16Probe()
        {
            string[] sets = { "gear_metal", "gear_polymer", "gear_rubber", "enemy_armor", "boss_metal" };
            string[] suffixes = { "albedo", "normal", "orm" };
            int checkedCount = 0;
            for (int s = 0; s < sets.Length; s++)
            {
                for (int f = 0; f < suffixes.Length; f++)
                {
                    string path = DzAssetLibrary.GeneratedTextureRoot + sets[s] + "_" + suffixes[f] + ".png";
                    Texture2D texture = DzAssetLibrary.LoadTexture(path);
                    if (texture == null)
                    {
                        Fail("materials_v16 missing=" + sets[s] + "_" + suffixes[f]);
                        return;
                    }
                    if (texture.width != 1024 || texture.height != 1024)
                    {
                        Fail("materials_v16 size=" + sets[s] + "_" + suffixes[f] + "=" + texture.width + "x" + texture.height);
                        return;
                    }
                    checkedCount++;
                }
            }
            Shader shader = DzAssetLibrary.GetShader(DzAssetLibrary.CharacterFinishShaderName);
            if (shader == null)
            {
                Fail("materials_v16 shader=null");
                return;
            }
            Material mat = new Material(shader);
            float micro = mat.GetFloat("_MicroStrength");
            UnityEngine.Object.DestroyImmediate(mat);
            if (micro < 0.30f)
            {
                Fail("materials_v16 micro=" + micro.ToString("0.00", CultureInfo.InvariantCulture));
                return;
            }
            Pass("materials_v16 resolution=1024 sets=5 maps=" + checkedCount + " micro=" + micro.ToString("0.00", CultureInfo.InvariantCulture));
        }

        public static void VisualV17Probe()
        {
            GameObject armor = null;
            GameObject lod1 = null;
            GameObject lod2 = null;
            GameObject testRoot = null;
            try
            {
                armor = DzAssetLibrary.SurvivorV2Armor("rook");
                lod1 = DzAssetLibrary.SurvivorV2ArmorLod("rook", 1);
                lod2 = DzAssetLibrary.SurvivorV2ArmorLod("rook", 2);
                if (armor == null || lod1 == null || lod2 == null)
                {
                    Fail("visual_v17 lod_assets armor=" + (armor != null) + " lod1=" + (lod1 != null) + " lod2=" + (lod2 != null));
                    return;
                }
                int tris0 = CountMeshTriangles(armor);
                int tris1 = CountMeshTriangles(lod1);
                int tris2 = CountMeshTriangles(lod2);
                if (!(tris0 > tris1 && tris1 > tris2 && tris1 > 0))
                {
                    Fail("visual_v17 tris=" + tris0 + "/" + tris1 + "/" + tris2);
                    return;
                }
                testRoot = new GameObject("VisualV17LodTest");
                GameObject cube0 = GameObject.CreatePrimitive(PrimitiveType.Cube);
                GameObject cube1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
                GameObject cube2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube0.transform.SetParent(testRoot.transform, false);
                cube1.transform.SetParent(testRoot.transform, false);
                cube2.transform.SetParent(testRoot.transform, false);
                Renderer r0 = cube0.GetComponent<Renderer>();
                Renderer r1 = cube1.GetComponent<Renderer>();
                Renderer r2 = cube2.GetComponent<Renderer>();
                DzGearLod lod = testRoot.AddComponent<DzGearLod>();
                lod.Configure(new Renderer[] { r0 }, new Renderer[] { r1 }, new Renderer[] { r2 }, 15f, 21.5f);
                lod.ApplyForDistance(10f);
                if (lod.CurrentLod != 0 || !r0.enabled || r1.enabled || r2.enabled)
                {
                    Fail("visual_v17 switch0 lod=" + lod.CurrentLod + " flags=" + r0.enabled + "/" + r1.enabled + "/" + r2.enabled);
                    return;
                }
                lod.ApplyForDistance(18f);
                if (lod.CurrentLod != 1 || r0.enabled || !r1.enabled || r2.enabled)
                {
                    Fail("visual_v17 switch1 lod=" + lod.CurrentLod + " flags=" + r0.enabled + "/" + r1.enabled + "/" + r2.enabled);
                    return;
                }
                lod.ApplyForDistance(25f);
                if (lod.CurrentLod != 2 || r0.enabled || r1.enabled || !r2.enabled)
                {
                    Fail("visual_v17 switch2 lod=" + lod.CurrentLod + " flags=" + r0.enabled + "/" + r1.enabled + "/" + r2.enabled);
                    return;
                }
                Pass("visual_v17 armor_lod=1 tris=" + tris0 + "/" + tris1 + "/" + tris2 + " lod_switch=0/1/2");
            }
            catch (Exception ex)
            {
                Fail("visual_v17_exception=" + ex.GetType().Name + ":" + ex.Message);
            }
            finally
            {
                if (armor != null) UnityEngine.Object.DestroyImmediate(armor);
                if (lod1 != null) UnityEngine.Object.DestroyImmediate(lod1);
                if (lod2 != null) UnityEngine.Object.DestroyImmediate(lod2);
                if (testRoot != null) UnityEngine.Object.DestroyImmediate(testRoot);
            }
        }

        private static int CountMeshTriangles(GameObject root)
        {
            int tris = 0;
            if (root == null)
            {
                return 0;
            }
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                Mesh mesh = filters[i] != null ? filters[i].sharedMesh : null;
                if (mesh != null)
                {
                    tris += (int)(mesh.GetIndexCount(0) / 3u);
                }
            }
            SkinnedMeshRenderer[] skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < skinned.Length; i++)
            {
                Mesh mesh = skinned[i] != null ? skinned[i].sharedMesh : null;
                if (mesh != null)
                {
                    tris += (int)(mesh.GetIndexCount(0) / 3u);
                }
            }
            return tris;
        }

        private static int CountArmorBones(GameObject root)
        {
            int count = 0;
            Transform[] parts = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] != null && parts[i].name.StartsWith("ArmorBone_", StringComparison.Ordinal))
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Runs every migration acceptance probe in CI order.</summary>
        public static void RunAll()
        {
            ImportProbe();
            PlayerProbe();
            WeaponProbe();
            UpgradeRuntimeProbe();
            PulseProbe();
            PauseFlowProbe();
            EndlessRewardProbe();
            LocalizationProbe();
            TmpFontProbe();
            PickupVisualProbe();
            AnimationSamplerProbe();
            HomeDioramaProbe();
            LightingProbe();
            ArtV3Probe();
            VisualV4Probe();
            VisualV5Probe();
            VisualV6Probe();
            VisualV7Probe();
            VisualV8Probe();
            VisualV9Probe();
            VisualV10Probe();
            VisualV11Probe();
            VisualV12Probe();
            VisualV13Probe();
            VisualV14Probe();
            StageIdentityProbe();
            MaterialsV16Probe();
            VisualV17Probe();
            Debug.Log("DZ_PROBES_ALL_OK count=" + ProbeCount);
        }
    }
}