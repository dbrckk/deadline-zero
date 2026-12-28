using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of godot/scripts/AssetLibrary.gd (DZAssetLibrary) to Unity 6 / URP.
    /// Maps every Godot res:// asset path to the converted FBX/PNG/JPG tree under
    /// Assets/Resources/Art/Converted and Assets/Resources/Art/Textures, caches loaded models and shares
    /// all generated materials. Per-instance values (enemy wear, hit flash, death
    /// dissolve) go through MaterialPropertyBlock; no per-instance Material is created.
    /// </summary>
    public static class DzAssetLibrary
    {
        // ------------------------------------------------------------------
        // Enemy resource keys used by the enemy port / DzEnemyAnimator
        // ------------------------------------------------------------------
        public const string ZombieBasicModel = "zombie_basic";
        public const string ZombieChubbyModel = "zombie_chubby";
        public const string EnemyModelRoot = "Art/Converted/third_party/quaternius/zombie_apocalypse/";
        public const string GeneratedEnemyRoot = "Art/Converted/generated/enemies/";

        // ------------------------------------------------------------------
        // Asset roots (Godot res://assets/** -> Unity Assets/Art/**)
        // ------------------------------------------------------------------
        public const string ConvertedRoot = "Assets/Resources/Art/Converted/";
        public const string GeneratedRoot = ConvertedRoot + "generated/";
        public const string ThirdPartyRoot = ConvertedRoot + "third_party/";
        public const string TextureRoot = "Assets/Resources/Art/Textures/";
        public const string GeneratedTextureRoot = TextureRoot + "generated/textures/";
        public const string PolyhavenRoot = TextureRoot + "third_party/polyhaven/";
        public const string QuaterniusTextureRoot = TextureRoot + "third_party/quaternius/zombie_apocalypse/";
        public const string DecalRoot = TextureRoot + "decals/quarantine_yard/";

        // ------------------------------------------------------------------
        // Shader names (Assets/Shaders/DZ*.shader)
        // ------------------------------------------------------------------
        public const string FloorShaderName = "DeadlineZero/DZFloorArena";
        public const string PostGradeShaderName = "DeadlineZero/DZPostGrade";
        public const string CharacterFinishShaderName = "DeadlineZero/DZCharacterFinish";
        public const string EnemyGradeShaderName = "DeadlineZero/DZEnemyGrade";
        public const string ProjectileTrailShaderName = "DeadlineZero/DZProjectileTrail";
        public const string HazardTelegraphShaderName = "DeadlineZero/DZHazardTelegraph";
        public const string LightPoolShaderName = "DeadlineZero/DZLightPool";

        // ------------------------------------------------------------------
        // Converted model paths (mirrors AssetLibrary.gd constants)
        // ------------------------------------------------------------------
        public const string PlayerModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/player_matt.fbx";
        public const string ZombieBasicModelPath = ThirdPartyRoot + "quaternius/zombie_apocalypse/zombie_basic.fbx";
        public const string ZombieChubbyModelPath = ThirdPartyRoot + "quaternius/zombie_apocalypse/zombie_chubby.fbx";
        public const string RifleModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/rifle.fbx";
        public const string BarrierModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/plastic_barrier.fbx";
        public const string BarrelModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/barrel.fbx";
        public const string PalletModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/pallet.fbx";
        public const string StreetLightsModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/streetlights.fbx";
        public const string TrafficConeModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/trafficcone-1.fbx";
        public const string TrashBagModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/trashbag-1.fbx";
        public const string StreetCrackModel = ThirdPartyRoot + "quaternius/zombie_apocalypse/street-straight-crack1.fbx";

        public static readonly IReadOnlyDictionary<string, string> SurvivorV2Models = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rook", GeneratedRoot + "actors/dz_rook_v2.fbx" },
            { "vesper", GeneratedRoot + "actors/dz_vesper_v2.fbx" },
            { "anvil", GeneratedRoot + "actors/dz_anvil_v2.fbx" },
            { "wraith", GeneratedRoot + "actors/dz_wraith_v2.fbx" }
        };

        public static readonly IReadOnlyDictionary<string, string> SurvivorV2HelmetModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rook", GeneratedRoot + "actors/dz_v2_helmet_rook.fbx" },
            { "vesper", GeneratedRoot + "actors/dz_v2_helmet_vesper.fbx" },
            { "anvil", GeneratedRoot + "actors/dz_v2_helmet_anvil.fbx" },
            { "wraith", GeneratedRoot + "actors/dz_v2_helmet_wraith.fbx" }
        };

        public static readonly IReadOnlyDictionary<string, string> SurvivorV2ArmorModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rook", GeneratedRoot + "actors/dz_v2_armor_rook.fbx" },
            { "vesper", GeneratedRoot + "actors/dz_v2_armor_vesper.fbx" },
            { "anvil", GeneratedRoot + "actors/dz_v2_armor_anvil.fbx" },
            { "wraith", GeneratedRoot + "actors/dz_v2_armor_wraith.fbx" }
        };

        public static readonly IReadOnlyDictionary<string, string> HeroKitModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rook", GeneratedRoot + "heroes/dz_hero_kit_rook.fbx" },
            { "vesper", GeneratedRoot + "heroes/dz_hero_kit_vesper.fbx" },
            { "anvil", GeneratedRoot + "heroes/dz_hero_kit_anvil.fbx" },
            { "wraith", GeneratedRoot + "heroes/dz_hero_kit_wraith.fbx" }
        };

        public static readonly IReadOnlyDictionary<string, string> WeaponModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "vanguard", GeneratedRoot + "weapons/dz_weapon_vanguard.fbx" },
            { "scatter", GeneratedRoot + "weapons/dz_weapon_scatter.fbx" },
            { "rail", GeneratedRoot + "weapons/dz_weapon_rail.fbx" },
            { "inferno", GeneratedRoot + "weapons/dz_weapon_inferno.fbx" },
            { "cryo", GeneratedRoot + "weapons/dz_weapon_cryo.fbx" },
            { "arc", GeneratedRoot + "weapons/dz_weapon_arc.fbx" }
        };

        public static readonly IReadOnlyDictionary<string, string> SurvivorArmorModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "rook", GeneratedRoot + "actors/dz_survivor_armor_rook.fbx" },
            { "vesper", GeneratedRoot + "actors/dz_survivor_armor_vesper.fbx" },
            { "anvil", GeneratedRoot + "actors/dz_survivor_armor_anvil.fbx" },
            { "wraith", GeneratedRoot + "actors/dz_survivor_armor_wraith.fbx" }
        };

        public const string EnemyArmorBasicModel = GeneratedRoot + "enemies/dz_enemy_armor_basic.fbx";
        public const string EnemyArmorChubbyModel = GeneratedRoot + "enemies/dz_enemy_armor_chubby.fbx";

        public static readonly IReadOnlyDictionary<string, string> EnemySignatureModels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "enemy_runner_blades", GeneratedRoot + "enemies/dz_enemy_runner_blades.fbx" },
            { "enemy_brute_shoulders", GeneratedRoot + "enemies/dz_enemy_brute_shoulders.fbx" },
            { "enemy_charger_ram", GeneratedRoot + "enemies/dz_enemy_charger_ram.fbx" },
            { "enemy_harrier_wings", GeneratedRoot + "enemies/dz_enemy_harrier_wings.fbx" },
            { "enemy_regenerator_sacs", GeneratedRoot + "enemies/dz_enemy_regenerator_sacs.fbx" },
            { "enemy_elite_crown", GeneratedRoot + "enemies/dz_enemy_elite_crown.fbx" },
            { "boss_frame", GeneratedRoot + "enemies/dz_boss_frame.fbx" },
            { "boss_sigil_quarantine", GeneratedRoot + "enemies/dz_boss_sigil_quarantine.fbx" },
            { "boss_sigil_cinder", GeneratedRoot + "enemies/dz_boss_sigil_cinder.fbx" },
            { "boss_sigil_reactor", GeneratedRoot + "enemies/dz_boss_sigil_reactor.fbx" },
            { "boss_sigil_drowned", GeneratedRoot + "enemies/dz_boss_sigil_drowned.fbx" }
        };

        public const string LandmarkCinderFurnaceModel = GeneratedRoot + "landmarks/dz_cinder_furnace.fbx";
        public const string LandmarkReactorSpireModel = GeneratedRoot + "landmarks/dz_reactor_spire.fbx";
        public const string LandmarkQuarantineCheckpointModel = GeneratedRoot + "landmarks/dz_quarantine_checkpoint.fbx";
        public const string LandmarkTideRelayTowerModel = GeneratedRoot + "landmarks/dz_tide_relay_tower.fbx";
        public const string ArenaFloorPlateModel = GeneratedRoot + "arena/dz_floor_plate_cluster.fbx";
        public const string ArenaServicePylonModel = GeneratedRoot + "arena/dz_service_pylon.fbx";
        public const string ArenaOverheadGantryModel = GeneratedRoot + "arena/dz_overhead_gantry.fbx";
        public const string ArenaCableTrenchModel = GeneratedRoot + "arena/dz_cable_trench.fbx";
        public const string ArenaBulkheadWallModel = GeneratedRoot + "arena/dz_bulkhead_wall.fbx";
        public const string HomeDioramaPlinthModel = GeneratedRoot + "home/dz_diorama_plinth.fbx";
        public const string HazardSectorVentModel = GeneratedRoot + "hazards/dz_sector_vent.fbx";
        public const string PickupMedkitModel = GeneratedRoot + "pickups/dz_medkit.fbx";
        public const string PickupXpOrbModel = GeneratedRoot + "pickups/dz_xp_orb.fbx";
        public const string PickupFieldCacheModel = GeneratedRoot + "pickups/dz_field_cache.fbx";

        public const string IndustrialFloorGrateModel = GeneratedRoot + "industrial/dz_floor_grate.fbx";
        public const string IndustrialBulkheadModel = GeneratedRoot + "industrial/dz_bulkhead_panel.fbx";
        public const string IndustrialCrateModel = GeneratedRoot + "industrial/dz_cargo_crate.fbx";
        public const string IndustrialPipeRackModel = GeneratedRoot + "industrial/dz_pipe_rack.fbx";
        public const string IndustrialServicePillarModel = GeneratedRoot + "industrial/dz_service_pillar.fbx";
        public const string IndustrialUtilityCabinetModel = GeneratedRoot + "industrial/dz_utility_cabinet.fbx";
        public const string IndustrialWallVentModel = GeneratedRoot + "industrial/dz_wall_vent.fbx";
        public const string IndustrialFloorHatchModel = GeneratedRoot + "industrial/dz_floor_hatch.fbx";
        public const string IndustrialHazardBollardModel = GeneratedRoot + "industrial/dz_hazard_bollard.fbx";
        public const string IndustrialJunctionBoxModel = GeneratedRoot + "industrial/dz_junction_box.fbx";
        public const string IndustrialEmergencyLightBarModel = GeneratedRoot + "industrial/dz_emergency_light_bar.fbx";
        public const string IndustrialFiltrationReactorModel = GeneratedRoot + "industrial/dz_filtration_reactor.fbx";

        // ------------------------------------------------------------------
        // Caches (shared materials and models; never per-instance materials)
        // ------------------------------------------------------------------
        private static readonly Dictionary<string, Material> FinishMaterials = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> SignatureMaterials = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> FallbackMaterials = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> ShadowMaterials = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static Material _unlitTransparent;
        private static Texture2D _contactShadowTexture;

        private static readonly Dictionary<string, GameObject> ModelCache = new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Texture2D> TextureCache = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> EnemyMaterialCache = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Material> CharacterMaterialCache = new Dictionary<string, Material>(StringComparer.Ordinal);
        private static readonly Dictionary<string, Shader> ShaderCache = new Dictionary<string, Shader>(StringComparer.Ordinal);

        private const string GlowMaterialPrefix = "DZ_Glow_";
        private const string LampLensMaterialKey = "misc|lamp_lens";

        /// <summary>Optional test hook; when set, receives candidate resource paths.</summary>
        public static Func<string, GameObject> ResourceLoader;
        /// <summary>Optional test hook; when set, receives candidate animation clip paths.</summary>
        public static Func<string, AnimationClip[]> ClipLoader;

        public static bool IsBruteModelKind(string kind)
        {
            return kind == "brute" || kind == "elite" || kind == "boss";
        }

        // ------------------------------------------------------------------
        // Enemy visuals
        // ------------------------------------------------------------------
        public static GameObject Enemy(string kind, int wearSeed = 3, string variant = "")
        {
            string model = IsBruteModelKind(kind) ? ZombieChubbyModel : ZombieBasicModel;
            GameObject root = InstantiateResource(EnemyModelRoot + model, "Converted/third_party/quaternius/zombie_apocalypse/" + model, model);
            if (root == null)
            {
                return null;
            }
            Color tint = EnemyTint(kind, variant);
            GradeEnemyMeshTree(root, tint, kind, variant, QuaterniusAtlas(model));
            SetEnemyWear(root, wearSeed);
            return root;
        }

        public static AnimationClip[] EnemyAnimationClips(string kind)
        {
            string model = IsBruteModelKind(kind) ? ZombieChubbyModel : ZombieBasicModel;
            string[] candidates =
            {
                EnemyModelRoot + model,
                "Converted/third_party/quaternius/zombie_apocalypse/" + model,
                model
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (ClipLoader != null)
                {
                    AnimationClip[] loadedByHook = ClipLoader(candidates[i]);
                    if (loadedByHook != null && loadedByHook.Length > 0)
                    {
                        return loadedByHook;
                    }
                }
                AnimationClip[] clips = Resources.LoadAll<AnimationClip>(candidates[i]);
                if (clips != null && clips.Length > 0)
                {
                    return clips;
                }
                AnimationClip[] editorClips = LoadClipSubAssets(candidates[i]);
                if (editorClips != null && editorClips.Length > 0)
                {
                    return editorClips;
                }
            }
            return new AnimationClip[0];
        }

        private static AnimationClip[] LoadClipSubAssets(string resourceKey)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(resourceKey))
            {
                return null;
            }
            string assetPath = resourceKey.StartsWith("Assets/", StringComparison.Ordinal)
                ? resourceKey
                : "Assets/" + resourceKey;
            if (!assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            {
                assetPath += ".fbx";
            }
            UnityEngine.Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (assets == null || assets.Length == 0)
            {
                return null;
            }
            List<AnimationClip> clips = new List<AnimationClip>();
            for (int i = 0; i < assets.Length; i++)
            {
                AnimationClip clip = assets[i] as AnimationClip;
                if (clip != null && !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                {
                    clips.Add(clip);
                }
            }
            return clips.ToArray();
#else
            return null;
#endif
        }

        /// <summary>Shared-armor kit port: basic for light archetypes, chubby for heavy ones.</summary>
        public static GameObject EnemyArmor(string kind)
        {
            string name = IsBruteModelKind(kind) ? "dz_enemy_armor_chubby" : "dz_enemy_armor_basic";
            GameObject root = InstantiateResource(GeneratedEnemyRoot + name, "Converted/generated/enemies/" + name, "generated/enemies/" + name, name);
            if (root != null)
            {
                ApplyProductionMaterials(root);
            }
            return root;
        }

        public static GameObject EnemySignature(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            string name = "dz_" + key;
            GameObject root = InstantiateResource(GeneratedEnemyRoot + name, "Converted/generated/enemies/" + name, "generated/enemies/" + name, name);
            if (root != null)
            {
                ApplyProductionMaterials(root);
            }
            return root;
        }

        public static DzEnemyAnimator AnimationPlayer(GameObject visualRoot, string kind = null)
        {
            if (visualRoot == null)
            {
                return null;
            }
            DzEnemyAnimator animator = visualRoot.GetComponent<DzEnemyAnimator>();
            if (animator == null)
            {
                animator = visualRoot.AddComponent<DzEnemyAnimator>();
            }
            AnimationClip[] clips = string.IsNullOrEmpty(kind) ? null : EnemyAnimationClips(kind);
            animator.Bind(visualRoot, clips);
            return animator;
        }

        /// <summary>
        /// Port of AssetLibrary.bind_bone_extras: reparents rigid armor meshes onto the rig
        /// bones so they inherit the imported animation. Handles the enemy kits through the
        /// shared enemy animator bone table and survivor/v2 kits through the same rest-pose
        /// transform preservation (SetParent worldPositionStays). Returns bound piece count.
        /// The FBX export drops the GLB "dz_bone" extras, so the deterministic piece-name ->
        /// bone table from the Blender builders is used.
        /// </summary>
        public static int BindBoneExtras(GameObject armorRoot, GameObject visualRoot)
        {
            if (armorRoot == null || visualRoot == null)
            {
                return 0;
            }
            int bound = 0;
            bool hasEnemyKit = false;
            Transform[] transforms = armorRoot.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < transforms.Length; i++)
            {
                if (transforms[i] != null && !string.IsNullOrEmpty(DzEnemyAnimator.ArmorBoneFor(transforms[i].name)))
                {
                    hasEnemyKit = true;
                    break;
                }
            }
            if (hasEnemyKit)
            {
                DzEnemyAnimator animator = visualRoot.GetComponent<DzEnemyAnimator>();
                if (animator == null)
                {
                    animator = visualRoot.AddComponent<DzEnemyAnimator>();
                    animator.Bind(visualRoot, null);
                }
                animator.CacheBones(visualRoot.transform);
                bound += animator.BindBoneAttachments(armorRoot);
            }
            bound += BindGeneralBoneExtras(armorRoot, visualRoot.transform);
            return bound;
        }

        // ------------------------------------------------------------------
        // Materials (shared caches only)
        // ------------------------------------------------------------------
        public static Material ProductionMaterial(string finish)
        {
            string key = finish ?? "";
            Material cached;
            if (FinishMaterials.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = null;
            switch (key)
            {
                case "steel_heat":
                    mat = MakePbrSet("DZ_Prod_steel_heat", "rusty_metal_04", "1k", new Color(0.46f, 0.40f, 0.34f), 0.75f, 0.62f, 0.78f);
                    break;
                case "rust_heat":
                    mat = MakePbrSet("DZ_Prod_rust_heat", "rusty_metal_04", "1k", new Color(0.66f, 0.34f, 0.18f), 0.90f, 0.68f, 0.42f);
                    break;
                case "steel_reactor":
                    mat = MakePbrSet("DZ_Prod_steel_reactor", "concrete_tiles_02", "2k", new Color(0.24f, 0.44f, 0.36f), 0.55f, 0.52f, 0.72f);
                    break;
                case "steel_quarantine":
                    mat = MakePbrSet("DZ_Prod_steel_quarantine", "asphalt_04", "2k", new Color(0.32f, 0.44f, 0.58f), 0.50f, 0.50f, 0.72f);
                    break;
                case "steel_tide":
                    mat = MakePbrSet("DZ_Prod_steel_tide", "asphalt_04", "2k", new Color(0.24f, 0.34f, 0.64f), 0.50f, 0.50f, 0.72f);
                    break;
                case "steel_arena":
                    mat = MakePbrSet("DZ_Prod_steel_arena", "concrete_tiles_02", "2k", new Color(0.30f, 0.39f, 0.48f), 0.50f, 0.52f, 0.70f);
                    break;
                case "concrete_dark":
                    mat = MakePbrSet("DZ_Prod_concrete_dark", "concrete_tiles_02", "2k", new Color(0.42f, 0.44f, 0.46f), 0.85f, 0.88f, 0.08f);
                    break;
                case "vent_collar":
                    mat = MakePbrSet("DZ_Prod_vent_collar", "concrete_tiles_02", "2k", new Color(0.30f, 0.30f, 0.29f), 0.85f, 0.88f, 0.10f);
                    break;
                case "vent_grate":
                    mat = MakePbrSet("DZ_Prod_vent_grate", "metal_grate_rusty", "1k", new Color(0.22f, 0.24f, 0.26f), 0.75f, 0.66f, 0.66f);
                    break;
                case "hazard_paint":
                    mat = MakePbrSet("DZ_Prod_hazard_paint", "rusty_metal_04", "1k", new Color(0.92f, 0.42f, 0.10f), 0.50f, 0.58f, 0.24f);
                    break;
                case "dark":
                    mat = CreateLit("DZ_Prod_dark", new Color(0.035f, 0.045f, 0.052f), 1f - 0.82f, 0.30f);
                    break;
                case "trim_dark":
                    mat = CreateLit("DZ_Prod_trim_dark", new Color(0.055f, 0.065f, 0.075f), 1f - 0.42f, 0.72f);
                    break;
                case "case":
                    mat = MakePbrSet("DZ_Prod_case", "factory_wall", "1k", new Color(0.16f, 0.30f, 0.26f), 0.45f, 0.55f, 0.42f);
                    break;
                case "trim":
                    mat = MakePbrSet("DZ_Prod_trim", "asphalt_04", "2k", new Color(0.38f, 0.46f, 0.54f), 0.40f, 0.42f, 0.68f);
                    break;
                case "halo":
                    mat = MakePbrSet("DZ_Prod_halo", "asphalt_04", "2k", new Color(0.42f, 0.50f, 0.60f), 0.40f, 0.38f, 0.78f);
                    break;
                case "glow_ember":
                    mat = ProductionGlow(key, new Color(1.0f, 0.30f, 0.05f));
                    break;
                case "glow_mint":
                    mat = ProductionGlow(key, new Color(0.32f, 1.0f, 0.64f));
                    break;
                case "glow_cyan":
                    mat = ProductionGlow(key, new Color(0.30f, 0.78f, 1.0f));
                    break;
                case "glow_brine":
                    mat = ProductionGlow(key, new Color(0.50f, 0.72f, 1.0f));
                    break;
                case "glow_amber":
                    mat = ProductionGlow(key, new Color(1.0f, 0.56f, 0.12f));
                    break;
                case "glow_vent":
                    mat = ProductionGlow(key, new Color(1.0f, 0.36f, 0.08f));
                    break;
                case "glow_cross":
                    mat = ProductionGlow(key, new Color(0.20f, 1.0f, 0.58f));
                    break;
                case "signal_arena":
                    mat = ProductionGlow(key, new Color(0.08f, 0.42f, 0.56f));
                    break;
                case "kit_metal":
                    mat = MakePbrSet("DZ_Prod_kit_metal", "asphalt_04", "2k", new Color(0.46f, 0.56f, 0.70f), 0.40f, 0.38f, 0.78f);
                    break;
                case "gunmetal":
                    mat = GearFinishMaterial("DZ_Prod_gunmetal", "gear_metal", new Color(0.42f, 0.48f, 0.56f), 0.30f, 0f, 0.10f, 0f, 4.0f);
                    break;
                case "armor_main":
                    mat = GearFinishMaterial("DZ_Prod_armor_main", "gear_metal", new Color(0.48f, 0.58f, 0.72f), 0.30f, 0f, 0.08f, 0f, 3.2f);
                    break;
                case "rubber":
                    mat = GearFinishMaterial("DZ_Prod_rubber", "gear_rubber", new Color(0.040f, 0.047f, 0.055f), 0.18f, 0f, 0.04f, 0f, 5.0f);
                    break;
                case "polymer":
                    mat = GearFinishMaterial("DZ_Prod_polymer", "gear_polymer", new Color(0.075f, 0.085f, 0.095f), 0.22f, 0f, 0.06f, 0f, 4.5f);
                    break;
                case "boss_metal":
                    mat = GearFinishMaterial("DZ_Prod_boss_metal", "boss_metal", new Color(0.44f, 0.32f, 0.40f), 0.34f, 0f, 0.10f, 0f, 2.4f);
                    break;
                case "enemy_armor":
                    mat = GearFinishMaterial("DZ_Prod_enemy_armor", "enemy_armor", new Color(0.42f, 0.55f, 0.44f), 0.22f, 0f, 0.12f, 0f, 3.4f);
                    break;
                case "boss_trim":
                    mat = GearFinishMaterial("DZ_Prod_boss_trim", "boss_metal", new Color(0.62f, 0.40f, 0.22f), 0.36f, 0f, 0.08f, 0f, 2.8f);
                    break;
                case "signature_metal":
                    mat = GearFinishMaterial("DZ_Prod_signature_metal", "gear_metal", new Color(0.38f, 0.42f, 0.46f), 0.28f, 0f, 0.10f, 0f, 3.6f);
                    break;
                case "signature_sac":
                    mat = CreateLit("DZ_Prod_signature_sac", new Color(0.10f, 0.20f, 0.13f), 1f - 0.42f, 0.05f);
                    SetEmission(mat, new Color(0.20f, 0.56f, 0.26f), 0.55f);
                    break;
                case "kit_glow":
                case "accent_glow":
                case "boss_glow":
                case "signature_glow":
                    mat = ProductionGlow(key, new Color(0.55f, 0.75f, 0.95f));
                    break;
                case "hazard_amber":
                    mat = MakePbrSet("DZ_Prod_hazard_amber", "rusty_metal_04", "1k", new Color(0.98f, 0.48f, 0.12f), 0.50f, 0.56f, 0.24f);
                    break;
                default:
                    mat = CreateLit("DZ_Prod_" + key, new Color(0.10f, 0.12f, 0.14f), 1f - 0.55f, 0.55f);
                    break;
            }
            if (mat != null)
            {
                FinishMaterials[key] = mat;
            }
            return mat;
        }

        public static Material SignatureMaterial(Color color, float energy = 2.2f)
        {
            string key = ColorKey(color) + "|" + energy.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);
            Material cached;
            if (SignatureMaterials.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material material = CreateLitMaterial(color, 0.24f, 0.66f, color * energy, energy);
            SignatureMaterials[key] = material;
            return material;
        }

        public static Material FallbackMaterial(Color color)
        {
            string key = ColorKey(color);
            Material cached;
            if (FallbackMaterials.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material material = CreateLitMaterial(color, 0.0f, 0.22f, Color.black, 0f);
            FallbackMaterials[key] = material;
            return material;
        }

        /// <summary>Shared transparent unlit material (Sprites/Default) for overlays/telegraphs.</summary>
        public static Material UnlitTransparent()
        {
            if (_unlitTransparent != null)
            {
                return _unlitTransparent;
            }
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Transparent");
            }
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            _unlitTransparent = new Material(shader);
            _unlitTransparent.name = "DZ_UnlitTransparent";
            _unlitTransparent.SetColor("_Color", Color.white);
            return _unlitTransparent;
        }

        public static Material ContactShadowMaterial()
        {
            const string key = "contact_shadow";
            Material cached;
            if (ShadowMaterials.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material material = new Material(UnlitTransparent());
            material.name = "DZ_ContactShadow";
            material.SetTexture("_MainTex", ContactShadowTexture());
            material.SetColor("_Color", Color.white);
            ShadowMaterials[key] = material;
            return material;
        }

        /// <summary>Radial feathered contact shadow texture (Godot contact shadow shader falloff).</summary>
        public static Texture2D ContactShadowTexture()
        {
            if (_contactShadowTexture != null)
            {
                return _contactShadowTexture;
            }
            const int size = 64;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = "DZ_ContactShadowFalloff";
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    float radius = Mathf.Sqrt(u * u + v * v);
                    float feather = 1f - Mathf.SmoothStep(0.18f, 1f, radius);
                    float alpha = feather * feather;
                    pixels[y * size + x] = new Color(0.006f, 0.008f, 0.010f, alpha);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            _contactShadowTexture = texture;
            return _contactShadowTexture;
        }

        // ------------------------------------------------------------------
        // Loading and caching
        // ------------------------------------------------------------------
        public static GameObject LoadModel(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return null;
            }
            GameObject cached;
            if (ModelCache.TryGetValue(assetPath, out cached) && cached != null)
            {
                return cached;
            }
            GameObject loaded = null;
#if UNITY_EDITOR
            loaded = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
#endif
            if (loaded == null)
            {
                loaded = Resources.Load<GameObject>(ToResourcesPath(assetPath));
            }
            if (loaded != null)
            {
                ModelCache[assetPath] = loaded;
            }
            return loaded;
        }

        public static Texture2D LoadTexture(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return null;
            }
            Texture2D cached;
            if (TextureCache.TryGetValue(assetPath, out cached) && cached != null)
            {
                return cached;
            }
            Texture2D loaded = null;
#if UNITY_EDITOR
            loaded = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
#endif
            if (loaded == null)
            {
                loaded = Resources.Load<Texture2D>(ToResourcesPath(assetPath));
            }
            if (loaded != null)
            {
                TextureCache[assetPath] = loaded;
            }
            return loaded;
        }

        /// <summary>Instantiates a cached model prefab. Returns null when the asset is missing.</summary>
        public static GameObject InstantiateModel(string assetPath, Transform parent = null)
        {
            GameObject prefab = LoadModel(assetPath);
            if (prefab == null)
            {
                return null;
            }
            GameObject instance = UnityEngine.Object.Instantiate(prefab, parent);
            instance.name = Path.GetFileNameWithoutExtension(assetPath);
            return instance;
        }

        public static Shader GetShader(string shaderName)
        {
            Shader cached;
            if (ShaderCache.TryGetValue(shaderName, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = Shader.Find(shaderName);
            if (shader != null)
            {
                ShaderCache[shaderName] = shader;
            }
            return shader;
        }

        public static void ClearCaches()
        {
            ModelCache.Clear();
            TextureCache.Clear();
            MaterialCache.Clear();
            EnemyMaterialCache.Clear();
            CharacterMaterialCache.Clear();
            ShaderCache.Clear();
            FinishMaterials.Clear();
            SignatureMaterials.Clear();
            FallbackMaterials.Clear();
            ShadowMaterials.Clear();
        }

        public static GameObject InstantiateResource(string path, params string[] alternatePaths)
        {
            GameObject template = LoadResource(path, alternatePaths);
            if (template == null)
            {
                return null;
            }
            GameObject clone = UnityEngine.Object.Instantiate(template);
            clone.name = template.name;
            return clone;
        }

        public static GameObject LoadResource(string path, params string[] alternatePaths)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (ResourceLoader != null)
                {
                    GameObject loadedByHook = ResourceLoader(path);
                    if (loadedByHook != null)
                    {
                        return loadedByHook;
                    }
                }
                GameObject loaded = Resources.Load<GameObject>(path);
                if (loaded != null)
                {
                    return loaded;
                }
                loaded = LoadFromEditorAssetPath(path);
                if (loaded != null)
                {
                    return loaded;
                }
            }
            if (alternatePaths != null)
            {
                for (int i = 0; i < alternatePaths.Length; i++)
                {
                    string candidate = alternatePaths[i];
                    if (string.IsNullOrEmpty(candidate))
                    {
                        continue;
                    }
                    if (ResourceLoader != null)
                    {
                        GameObject loadedByHook = ResourceLoader(candidate);
                        if (loadedByHook != null)
                        {
                            return loadedByHook;
                        }
                    }
                    GameObject loaded = Resources.Load<GameObject>(candidate);
                    if (loaded != null)
                    {
                        return loaded;
                    }
                    loaded = LoadFromEditorAssetPath(candidate);
                    if (loaded != null)
                    {
                        return loaded;
                    }
                }
            }
            return null;
        }

        private static GameObject LoadFromEditorAssetPath(string resourceKey)
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(resourceKey))
            {
                return null;
            }
            string assetPath = resourceKey.StartsWith("Assets/", StringComparison.Ordinal)
                ? resourceKey
                : "Assets/" + resourceKey;
            if (!assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) &&
                !assetPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
            {
                assetPath += ".fbx";
            }
            return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
#else
            return null;
#endif
        }

        // ------------------------------------------------------------------
        // Path helpers
        // ------------------------------------------------------------------
        /// <summary>Converts a Godot res://assets/** path into the converted Unity asset path.</summary>
        public static string UnityPathForGodotPath(string godotResPath)
        {
            if (string.IsNullOrEmpty(godotResPath))
            {
                return "";
            }
            string path = godotResPath.StartsWith("res://", StringComparison.Ordinal)
                ? godotResPath.Substring("res://".Length)
                : godotResPath;
            if (!path.StartsWith("assets/", StringComparison.Ordinal))
            {
                return path.StartsWith("Assets/", StringComparison.Ordinal) ? path : "Assets/" + path;
            }
            string rel = path.Substring("assets/".Length);
            string ext = Path.GetExtension(rel).ToLowerInvariant();
            bool isModel = ext == ".glb" || ext == ".gltf" || ext == ".fbx";
            if (isModel)
            {
                rel = Path.ChangeExtension(rel, ".fbx");
                return ConvertedRoot + rel.Replace('\\', '/');
            }
            return TextureRoot + rel.Replace('\\', '/');
        }

        private static string ToResourcesPath(string assetPath)
        {
            string p = assetPath.Replace('\\', '/');
            int dot = p.LastIndexOf('.');
            int slash = p.LastIndexOf('/');
            if (dot > slash)
            {
                p = p.Substring(0, dot);
            }
            if (p.StartsWith("Assets/", StringComparison.Ordinal))
            {
                p = p.Substring("Assets/".Length);
            }
            int res = p.IndexOf("Resources/", StringComparison.Ordinal);
            if (res >= 0)
            {
                p = p.Substring(res + "Resources/".Length);
            }
            return p;
        }

        public static string PolyhavenDiff(string setId, string resTag)
        {
            return PolyhavenRoot + setId + "/" + setId + "_diff_" + resTag + ".jpg";
        }

        public static string PolyhavenNormal(string setId, string resTag)
        {
            return PolyhavenRoot + setId + "/" + setId + "_nor_gl_" + resTag + ".jpg";
        }

        public static string PolyhavenArm(string setId, string resTag)
        {
            return PolyhavenRoot + setId + "/" + setId + "_arm_" + resTag + ".jpg";
        }

        private static string QuaterniusAtlas(string modelName)
        {
            return QuaterniusTextureRoot + modelName + "_Zombie_Atlas.png";
        }

        // ------------------------------------------------------------------
        // Material primitives
        // ------------------------------------------------------------------
        private static Material CreateLitMaterial(Color baseColor, float metallic, float smoothness, Color emission, float emissionEnergy)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }
            Material material = new Material(shader);
            material.SetColor("_BaseColor", baseColor);
            material.SetColor("_Color", baseColor);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            if (emissionEnergy > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            return material;
        }

        private static Shader UrpLitShader()
        {
            Shader shader = GetShader("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = GetShader("Universal Render Pipeline/Unlit");
            }
            return shader;
        }

        private static Material CreateLit(string name, Color baseColor, float smoothness, float metallic)
        {
            Shader shader = UrpLitShader();
            if (shader == null)
            {
                return null;
            }
            Material mat = new Material(shader);
            mat.name = name;
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", baseColor);
            }
            if (mat.HasProperty("_Color"))
            {
                mat.SetColor("_Color", baseColor);
            }
            if (mat.HasProperty("_Smoothness"))
            {
                mat.SetFloat("_Smoothness", Mathf.Clamp01(smoothness));
            }
            if (mat.HasProperty("_Glossiness"))
            {
                mat.SetFloat("_Glossiness", Mathf.Clamp01(smoothness));
            }
            if (mat.HasProperty("_Metallic"))
            {
                mat.SetFloat("_Metallic", Mathf.Clamp01(metallic));
            }
            return mat;
        }

        private static void SetEmission(Material mat, Color color, float intensity)
        {
            if (mat == null)
            {
                return;
            }
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", color * intensity);
            }
            mat.EnableKeyword("_EMISSION");
        }

        private static void ApplyBaseMap(Material mat, Texture2D texture, Vector2? tiling = null)
        {
            if (mat == null || texture == null || !mat.HasProperty("_BaseMap"))
            {
                return;
            }
            mat.SetTexture("_BaseMap", texture);
            if (tiling.HasValue)
            {
                mat.SetTextureScale("_BaseMap", tiling.Value);
            }
        }

        private static void ApplyNormalMap(Material mat, Texture2D texture, float scale)
        {
            if (mat == null || texture == null || !mat.HasProperty("_BumpMap"))
            {
                return;
            }
            mat.SetTexture("_BumpMap", texture);
            mat.SetFloat("_BumpScale", scale);
            mat.EnableKeyword("_NORMALMAP");
        }

        private static void MakeTransparent(Material mat)
        {
            if (mat == null)
            {
                return;
            }
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
            }
            if (mat.HasProperty("_Blend"))
            {
                mat.SetFloat("_Blend", 0f);
            }
            if (mat.HasProperty("_SrcBlend"))
            {
                mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            }
            if (mat.HasProperty("_DstBlend"))
            {
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            }
            if (mat.HasProperty("_SrcBlendAlpha"))
            {
                mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            }
            if (mat.HasProperty("_DstBlendAlpha"))
            {
                mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            }
            if (mat.HasProperty("_ZWrite"))
            {
                mat.SetFloat("_ZWrite", 0f);
            }
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        private static void SetShadows(GameObject root, bool cast)
        {
            if (root == null)
            {
                return;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
        }

        // ------------------------------------------------------------------
        // Generic graded PBR materials (Quaternius / props)
        // ------------------------------------------------------------------
        public static void GradeMeshTree(GameObject root, Color tint, float roughness, float metallic,
            string cacheFamily = "", string atlasPath = null)
        {
            if (root == null)
            {
                return;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                if (renderer == null || renderer is ParticleSystemRenderer)
                {
                    continue;
                }
                Material[] source = renderer.sharedMaterials;
                if (source == null || source.Length == 0)
                {
                    continue;
                }
                Material[] gradedArray = new Material[source.Length];
                for (int s = 0; s < source.Length; s++)
                {
                    Material src = source[s];
                    string sourceName = src != null ? src.name : "";
                    string key = "grade|" + cacheFamily + "|" + renderer.name + "|" + sourceName + "|" + s + "|" +
                                 ColorUtility.ToHtmlStringRGBA(tint) + "|" + roughness.ToString("F3") + "|" +
                                 metallic.ToString("F3") + "|" + (atlasPath ?? "");
                    Material graded = null;
                    if (!string.IsNullOrEmpty(cacheFamily))
                    {
                        MaterialCache.TryGetValue(key, out graded);
                    }
                    if (graded == null)
                    {
                        graded = BuildGradedLit(src, tint, roughness, metallic, atlasPath, cacheFamily, renderer.name, s);
                        if (!string.IsNullOrEmpty(cacheFamily) && graded != null)
                        {
                            MaterialCache[key] = graded;
                        }
                    }
                    gradedArray[s] = graded;
                }
                renderer.sharedMaterials = gradedArray;
            }
        }

        private static Material BuildGradedLit(Material source, Color tint, float roughness, float metallic,
            string atlasPath, string family, string rendererName, int surface)
        {
            Color sourceColor = Color.white;
            Texture sourceTexture = null;
            if (source != null)
            {
                if (source.HasProperty("_BaseColor"))
                {
                    sourceColor = source.GetColor("_BaseColor");
                }
                else if (source.HasProperty("_Color"))
                {
                    sourceColor = source.GetColor("_Color");
                }
                if (source.HasProperty("_BaseMap"))
                {
                    sourceTexture = source.GetTexture("_BaseMap");
                }
                else if (source.HasProperty("_MainTex"))
                {
                    sourceTexture = source.GetTexture("_MainTex");
                }
                if (sourceTexture == null)
                {
                    sourceTexture = source.mainTexture;
                }
            }
            Color baseColor = new Color(sourceColor.r * tint.r, sourceColor.g * tint.g, sourceColor.b * tint.b, 1f);
            string name = "DZ_Grade_" + (string.IsNullOrEmpty(family) ? "raw" : family) + "_" + rendererName + "_" + surface;
            Material mat = CreateLit(name, baseColor, 1f - Mathf.Clamp01(roughness), metallic);
            Texture2D texture = null;
            if (!string.IsNullOrEmpty(atlasPath))
            {
                texture = LoadTexture(atlasPath);
            }
            if (texture == null && sourceTexture != null)
            {
                texture = sourceTexture as Texture2D;
            }
            if (texture != null)
            {
                ApplyBaseMap(mat, texture, null);
            }
            return mat;
        }

        // ------------------------------------------------------------------
        // Enemy grade (DZEnemyGrade shader + shared per-archetype materials)
        // ------------------------------------------------------------------
        private static void GradeEnemyMeshTree(GameObject root, Color tint, string kind, string variant, string atlasPath)
        {
            if (root == null)
            {
                return;
            }
            Shader shader = GetShader(EnemyGradeShaderName);
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                if (renderer == null || renderer is ParticleSystemRenderer)
                {
                    continue;
                }
                Material[] source = renderer.sharedMaterials;
                if (source == null || source.Length == 0)
                {
                    continue;
                }
                Material[] gradedArray = new Material[source.Length];
                for (int s = 0; s < source.Length; s++)
                {
                    Material src = source[s];
                    string sourceName = src != null ? src.name : "surface";
                    string key = kind + "|" + variant + "|" + renderer.name + "|" + s + "|" + sourceName + "|" + atlasPath;
                    Material graded;
                    if (!EnemyMaterialCache.TryGetValue(key, out graded) || graded == null)
                    {
                        graded = BuildEnemyMaterial(shader, tint, kind, variant, atlasPath, sourceName);
                        EnemyMaterialCache[key] = graded;
                    }
                    gradedArray[s] = graded;
                }
                renderer.sharedMaterials = gradedArray;
            }
        }

        private static Material BuildEnemyMaterial(Shader shader, Color tint, string kind, string variant,
            string atlasPath, string sourceName)
        {
            bool reactorPalette = variant == "reactor_core" && kind != "boss";
            bool drownedPalette = variant == "drowned_relay" && kind != "boss";
            string name = "DZ_Enemy_" + kind + "_" + variant + "_" + sourceName;
            if (shader == null)
            {
                return CreateLit(name, tint, 1f - 0.84f, 0.02f);
            }
            Material mat = new Material(shader);
            mat.name = name;
            Texture2D atlas = LoadTexture(atlasPath);
            if (atlas != null)
            {
                mat.SetTexture("_AlbedoTex", atlas);
            }
            mat.SetColor("_BodyTint", tint);
            mat.SetFloat("_PaletteGrayMix", reactorPalette ? 0.68f : (drownedPalette ? 0.60f : 0.0f));
            mat.SetFloat("_PaletteFillEmission", reactorPalette ? 0.09f : (drownedPalette ? 0.08f : 0.0f));
            mat.SetFloat("_HighlightStart", 0.30f);
            mat.SetFloat("_HighlightEnd", 0.72f);
            mat.SetFloat("_HighlightFloor", 0.42f);
            mat.SetFloat("_AuthoredRoughness", 0.84f);
            mat.SetFloat("_AuthoredMetallic", 0.02f);
            float rimStrength = 0.20f;
            float rimPower = 3.25f;
            switch (kind)
            {
                case "runner":
                case "harrier":
                    rimStrength = 0.26f;
                    rimPower = 3.10f;
                    break;
                case "charger":
                case "brute":
                    rimStrength = 0.28f;
                    rimPower = 3.05f;
                    break;
                case "regenerator":
                case "elite":
                    rimStrength = 0.34f;
                    rimPower = 2.95f;
                    break;
                case "boss":
                    rimStrength = 0.46f;
                    rimPower = 2.65f;
                    break;
            }
            if (reactorPalette || drownedPalette)
            {
                rimStrength = Mathf.Max(rimStrength, reactorPalette ? 0.50f : 0.48f);
                rimPower = reactorPalette ? 2.75f : 2.80f;
            }
            mat.SetFloat("_RimStrength", rimStrength);
            mat.SetFloat("_RimPower", rimPower);
            mat.SetFloat("_UseNormalMap", 0f);
            mat.SetFloat("_NormalScale", 1f);
            mat.SetFloat("_WearGrade", 0.5f);
            mat.SetFloat("_DeathDissolve", 0f);
            mat.SetFloat("_HitSkinFlash", 0f);
            mat.SetVector("_HitWorldPosition", Vector4.zero);
            return mat;
        }

        /// <summary>Per-instance wear grade via MaterialPropertyBlock (Godot instance uniform wear_grade).</summary>
        public static void SetEnemyWear(GameObject root, int wearSeed)
        {
            float wearGrade = Mathf.Repeat(wearSeed, 7) / 6f;
            SetBlockFloat(root, "_WearGrade", wearGrade);
        }

        public static void SetEnemyHitFlash(GameObject root, float flash, Vector3 worldPosition)
        {
            if (root == null)
            {
                return;
            }
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                renderer.GetPropertyBlock(block);
                block.SetFloat("_HitSkinFlash", Mathf.Max(0f, flash));
                block.SetVector("_HitWorldPosition", worldPosition);
                renderer.SetPropertyBlock(block);
            }
        }

        public static void SetEnemyDeathDissolve(GameObject root, float dissolve)
        {
            SetBlockFloat(root, "_DeathDissolve", Mathf.Clamp01(dissolve));
        }

        public static void SetBlockFloat(GameObject root, string propertyName, float value)
        {
            if (root == null)
            {
                return;
            }
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                renderer.GetPropertyBlock(block);
                block.SetFloat(propertyName, value);
                renderer.SetPropertyBlock(block);
            }
        }

        // ------------------------------------------------------------------
        // Character finish materials (DZCharacterFinish shared materials)
        // ------------------------------------------------------------------
        private static Material CharacterFinishMaterial(string name, string albedoPath, string normalPath, string ormPath,
            Color tint, float rim, float sss, float wetness, float anisotropy,
            bool triplanar = false, float triScale = 3.0f)
        {
            Shader shader = GetShader(CharacterFinishShaderName);
            Material mat;
            if (shader != null)
            {
                mat = new Material(shader);
                mat.SetTexture("_AlbedoTex", LoadTexture(albedoPath));
                mat.SetTexture("_NormalTex", LoadTexture(normalPath));
                mat.SetTexture("_OrmTex", LoadTexture(ormPath));
                mat.SetColor("_Tint", tint);
                mat.SetFloat("_RimStrength", rim);
                mat.SetFloat("_RimTint", 0.35f);
                mat.SetFloat("_DetailScale", 4.0f);
                mat.SetFloat("_DetailStrength", 0.18f);
                mat.SetFloat("_MicroStrength", 0.32f);
                mat.SetColor("_SssColor", new Color(0.55f, 0.20f, 0.12f, 1f));
                mat.SetFloat("_SssStrength", sss);
                mat.SetFloat("_Wetness", wetness);
                mat.SetFloat("_FabricAnisotropy", anisotropy);
                mat.SetFloat("_Triplanar", triplanar ? 1f : 0f);
                mat.SetFloat("_TriScale", triScale);
            }
            else
            {
                mat = CreateLit(name, tint, 1f - 0.55f, 0f);
                ApplyBaseMap(mat, LoadTexture(albedoPath), null);
            }
            mat.name = name;
            return mat;
        }

        public static Material HeroSkinMaterial(string heroId = "rook")
        {
            string id = string.IsNullOrEmpty(heroId) ? "rook" : heroId;
            string albedoPath = GeneratedTextureRoot + "hero_skin_albedo_" + id + ".png";
            if (LoadTexture(albedoPath) == null)
            {
                albedoPath = GeneratedTextureRoot + "hero_skin_albedo.png";
            }
            string key = "char|skin|" + albedoPath;
            Material cached;
            if (CharacterMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = CharacterFinishMaterial(
                "DZ_Char_Skin_" + id,
                albedoPath,
                GeneratedTextureRoot + "hero_skin_normal.png",
                GeneratedTextureRoot + "hero_skin_orm.png",
                new Color(0.95f, 0.92f, 0.90f, 1f),
                0.18f, 0.10f, 0.0f, 0.0f);
            CharacterMaterialCache[key] = mat;
            return mat;
        }

        public static Material HeroArmorMaterial()
        {
            const string key = "char|armor";
            Material cached;
            if (CharacterMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = CharacterFinishMaterial(
                "DZ_Char_Armor",
                GeneratedTextureRoot + "hero_armor_albedo.png",
                GeneratedTextureRoot + "hero_armor_normal.png",
                GeneratedTextureRoot + "hero_armor_orm.png",
                new Color(1f, 1f, 1f, 1f),
                0.30f, 0.0f, 0.08f, 0.0f);
            CharacterMaterialCache[key] = mat;
            return mat;
        }

        public static Material HeroFabricMaterial()
        {
            const string key = "char|fabric";
            Material cached;
            if (CharacterMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = CharacterFinishMaterial(
                "DZ_Char_Fabric",
                GeneratedTextureRoot + "hero_fabric_albedo.png",
                GeneratedTextureRoot + "hero_fabric_normal.png",
                GeneratedTextureRoot + "hero_fabric_orm.png",
                new Color(1f, 1f, 1f, 1f),
                0.26f, 0.0f, 0.12f, 1.0f);
            CharacterMaterialCache[key] = mat;
            return mat;
        }

        /// <summary>Triplanar DZCharacterFinish set for UV-less v3 gear GLBs (gear_metal, enemy_armor, ...).</summary>
        private static Material GearFinishMaterial(string name, string textureSet, Color tint,
            float rim, float sss, float wetness, float anisotropy, float triScale = 3.0f)
        {
            string basePath = GeneratedTextureRoot + textureSet;
            return CharacterFinishMaterial(
                name,
                basePath + "_albedo.png",
                basePath + "_normal.png",
                basePath + "_orm.png",
                tint, rim, sss, wetness, anisotropy, true, triScale);
        }

        private static readonly Dictionary<string, Material> FxMaterialCache = new Dictionary<string, Material>();

        /// <summary>Additive energy aura material (DeadlineZero/DZEnergyAura), cached per color/settings.</summary>
        public static Material AuraMaterial(Color color, float intensity = 1.8f, float noiseScale = 3.0f,
            float scrollSpeed = 0.7f, float fresnelPower = 2.4f, float pulseSpeed = 2.0f)
        {
            string key = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "aura|{0:0.000}:{1:0.000}:{2:0.000}:{3:0.000}|{4:0.00}|{5:0.00}|{6:0.00}|{7:0.00}|{8:0.00}",
                color.r, color.g, color.b, color.a, intensity, noiseScale, scrollSpeed, fresnelPower, pulseSpeed);
            Material cached;
            if (FxMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = GetShader("DeadlineZero/DZEnergyAura");
            Material mat;
            if (shader != null)
            {
                mat = new Material(shader);
                mat.SetColor("_Color", color);
                mat.SetColor("_CoreColor", Color.Lerp(color, Color.white, 0.65f));
                mat.SetFloat("_Intensity", intensity);
                mat.SetFloat("_NoiseScale", noiseScale);
                mat.SetFloat("_ScrollSpeed", scrollSpeed);
                mat.SetFloat("_FresnelPower", fresnelPower);
                mat.SetFloat("_PulseSpeed", pulseSpeed);
            }
            else
            {
                mat = UnlitTransparent();
            }
            mat.name = "DZ_Aura";
            FxMaterialCache[key] = mat;
            return mat;
        }

        /// <summary>Additive billboard material for a generated FX sprite (fx_spark, fx_ring, fx_flare, fx_streak).</summary>
        public static Material FxMaterial(string textureName)
        {
            if (string.IsNullOrEmpty(textureName))
            {
                return UnlitTransparent();
            }
            string key = "fx|" + textureName;
            Material cached;
            if (FxMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = GetShader("DeadlineZero/DZFxBillboard");
            Material mat;
            if (shader != null)
            {
                mat = new Material(shader);
                mat.SetTexture("_MainTex", LoadTexture(GeneratedTextureRoot + textureName + ".png"));
                mat.SetColor("_Color", Color.white);
                mat.SetFloat("_Intensity", 2.2f);
            }
            else
            {
                mat = UnlitTransparent();
            }
            mat.name = "DZ_Fx_" + textureName;
            FxMaterialCache[key] = mat;
            return mat;
        }

        /// <summary>Alpha-blended smoke/dust billboard material (DeadlineZero/DZFxSmoke).</summary>
        public static Material SmokeMaterial(string textureName)
        {
            if (string.IsNullOrEmpty(textureName))
            {
                return UnlitTransparent();
            }
            string key = "smoke|" + textureName;
            Material cached;
            if (FxMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = GetShader("DeadlineZero/DZFxSmoke");
            Material mat;
            if (shader != null)
            {
                mat = new Material(shader);
                mat.SetTexture("_MainTex", LoadTexture(GeneratedTextureRoot + textureName + ".png"));
                mat.SetColor("_Color", Color.white);
            }
            else
            {
                mat = UnlitTransparent();
            }
            mat.name = "DZ_Smoke_" + textureName;
            FxMaterialCache[key] = mat;
            return mat;
        }

        /// <summary>Light cookie texture (repeat-wrapped for directional projection).</summary>
        public static Texture2D LightCookie(string textureName)
        {
            if (string.IsNullOrEmpty(textureName))
            {
                return null;
            }
            Texture2D tex = LoadTexture(GeneratedTextureRoot + textureName + ".png");
            if (tex != null)
            {
                tex.wrapMode = TextureWrapMode.Repeat;
                tex.filterMode = FilterMode.Bilinear;
            }
            return tex;
        }

        // ------------------------------------------------------------------
        // Production kit materials
        // ------------------------------------------------------------------
        private static Material MakePbrSet(string name, string setId, string resTag, Color tint,
            float normalScale, float rough, float metallic)
        {
            Material mat = CreateLit(name, tint, 1f - rough, metallic);
            ApplyBaseMap(mat, LoadTexture(PolyhavenDiff(setId, resTag)), new Vector2(0.72f, 0.72f));
            ApplyNormalMap(mat, LoadTexture(PolyhavenNormal(setId, resTag)), normalScale);
            return mat;
        }

        private static Material ProductionGlow(string finish, Color color)
        {
            Material mat = CreateLit(GlowMaterialPrefix + finish, color, 0.70f, 0.0f);
            SetEmission(mat, color, 1.85f);
            return mat;
        }

        public static string FinishKey(string materialName)
        {
            string n = (materialName ?? "").Trim().ToLowerInvariant();
            int suffix = n.LastIndexOf('.');
            if (suffix > 0 && suffix + 1 < n.Length && char.IsDigit(n[suffix + 1]))
            {
                n = n.Substring(0, suffix);
            }
            if (n.StartsWith("dz_", StringComparison.Ordinal))
            {
                n = n.Substring(3);
            }
            else if (n.StartsWith("m_", StringComparison.Ordinal))
            {
                n = n.Substring(2);
            }
            return n.Replace(' ', '_');
        }

        private static bool IsGlowKey(string key)
        {
            return key.StartsWith("glow_", StringComparison.Ordinal) ||
                   key.StartsWith("signal_", StringComparison.Ordinal) ||
                   key == "core";
        }

        public static bool IsGlowMaterial(Material mat)
        {
            return mat != null && mat.name.StartsWith(GlowMaterialPrefix, StringComparison.Ordinal);
        }

        /// <summary>Applies the shared production PBR palette; returns every glow material found.</summary>
        public static List<Material> ApplyProductionMaterials(GameObject root)
        {
            List<Material> glows = new List<Material>();
            if (root == null)
            {
                return glows;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                if (renderer == null || renderer is ParticleSystemRenderer)
                {
                    continue;
                }
                string lower = renderer.name.ToLowerInvariant();
                bool isGround = lower.Contains("floor") || lower.Contains("plate") || lower.Contains("trench") || lower.Contains("grate");
                if (isGround ||
                    lower.Contains("glow") || lower.Contains("beacon") || lower.Contains("needle") || lower.Contains("coreglobe"))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
                Material[] source = renderer.sharedMaterials;
                if (source == null || source.Length == 0)
                {
                    continue;
                }
                Material[] result = new Material[source.Length];
                for (int s = 0; s < source.Length; s++)
                {
                    Material src = source[s];
                    string key = FinishKey(src != null ? src.name : "");
                    Material mat = ProductionMaterial(key);
                    result[s] = mat;
                    if (IsGlowKey(key) && mat != null && !glows.Contains(mat))
                    {
                        glows.Add(mat);
                    }
                }
                renderer.sharedMaterials = result;
            }
            return glows;
        }

        /// <summary>Renderers on the landmark that use a production glow material (for pulse animation).</summary>
        public static List<Renderer> CollectGlowRenderers(GameObject root)
        {
            List<Renderer> result = new List<Renderer>();
            if (root == null)
            {
                return result;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                Material[] materials = renderer.sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    if (IsGlowMaterial(materials[m]))
                    {
                        result.Add(renderer);
                        break;
                    }
                }
            }
            return result;
        }

        // ------------------------------------------------------------------
        // Industrial kit materials (_grade_generated_industrial_kit)
        // ------------------------------------------------------------------
        private static string IndustrialFinishForMeshName(string meshName)
        {
            string identity = (meshName ?? "").ToLowerInvariant();
            if (identity.Contains("lightbarlens"))
            {
                return "alarm";
            }
            if (identity.Contains("recess") || identity.Contains("inset"))
            {
                return "recess";
            }
            if (identity.Contains("hazard") || identity.Contains("warning") ||
                identity.Contains("bollardband") || identity.Contains("bollardcap"))
            {
                return "hazard";
            }
            if (identity.Contains("signal") || identity.Contains("status") ||
                identity.Contains("lens") || identity.Contains("capbolt"))
            {
                return "signal";
            }
            if (identity.Contains("pipe_"))
            {
                return "rust";
            }
            if (identity.Contains("slat"))
            {
                return "slat";
            }
            return "steel";
        }

        public static Material IndustrialKitMaterial(string finish)
        {
            string key = "kit|" + finish;
            Material cached;
            if (MaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat;
            switch (finish)
            {
                case "recess":
                    mat = CreateLit("DZ_Kit_recess", new Color(0.012f, 0.019f, 0.024f), 1f - 0.90f, 0.24f);
                    break;
                case "slat":
                    mat = MakePbrSet("DZ_Kit_slat", "metal_grate_rusty", "1k", new Color(0.17f, 0.19f, 0.21f), 0.47f, 0.68f, 0.60f);
                    break;
                case "hazard":
                    mat = CreateLit("DZ_Kit_hazard", new Color(0.56f, 0.115f, 0.025f), 1f - 0.63f, 0.28f);
                    break;
                case "alarm":
                    mat = CreateLit("DZ_Kit_alarm", new Color(0.12f, 0.40f, 0.52f), 1f - 0.32f, 0.08f);
                    SetEmission(mat, new Color(0.055f, 0.48f, 0.76f), 1.8f);
                    break;
                case "signal":
                    mat = CreateLit("DZ_Kit_signal", new Color(0.035f, 0.27f, 0.36f), 1f - 0.50f, 0.22f);
                    SetEmission(mat, new Color(0.015f, 0.16f, 0.23f), 0.75f);
                    break;
                case "rust":
                    mat = MakePbrSet("DZ_Kit_rust", "rusty_metal_04", "1k", new Color(0.45f, 0.21f, 0.13f), 0.47f, 0.78f, 0.37f);
                    break;
                default:
                    mat = MakePbrSet("DZ_Kit_steel", "factory_wall", "1k", new Color(0.13f, 0.18f, 0.20f), 0.33f, 0.58f, 0.66f);
                    break;
            }
            if (mat != null)
            {
                MaterialCache[key] = mat;
            }
            return mat;
        }

        public static void ApplyIndustrialKit(GameObject root, bool groundDetail = false)
        {
            if (root == null)
            {
                return;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                if (renderer == null || renderer is ParticleSystemRenderer)
                {
                    continue;
                }
                Material material = IndustrialKitMaterial(IndustrialFinishForMeshName(renderer.name));
                Material[] source = renderer.sharedMaterials;
                int count = source != null ? source.Length : 1;
                Material[] result = new Material[count];
                for (int s = 0; s < count; s++)
                {
                    result[s] = material;
                }
                renderer.sharedMaterials = result;
                if (groundDetail)
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        // ------------------------------------------------------------------
        // Quaternius / project asset factories
        // ------------------------------------------------------------------
        public static GameObject Player()
        {
            GameObject root = InstantiateModel(PlayerModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.74f, 0.82f, 0.86f), 0.78f, 0.02f, "player", QuaterniusAtlas("player_matt"));
            return root;
        }

        public static GameObject EnemyV2(string kind, string variant = "")
        {
            string suffix = (kind == "brute" || kind == "elite" || kind == "boss") ? "_chubby" : "_basic";
            string v2Path = GeneratedRoot + "enemies/dz_enemy_v2_" + kind + ".fbx";
            if (!string.IsNullOrEmpty(variant) && kind == "boss")
            {
                v2Path = GeneratedRoot + "enemies/dz_boss_v2_" + variant + ".fbx";
            }
            return LoadV2OrFallback(v2Path, suffix == "_chubby" ? ZombieChubbyModelPath : ZombieBasicModelPath);
        }

        public static GameObject Rifle()
        {
            GameObject root = InstantiateModel(RifleModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.34f, 0.40f, 0.44f), 0.60f, 0.34f, "rifle", QuaterniusAtlas("rifle"));
            return root;
        }

        public static GameObject Barrier()
        {
            GameObject root = InstantiateModel(BarrierModel);
            if (root == null)
            {
                return null;
            }
            // Retain the Quaternius atlas rather than flattening the mesh.
            GradeMeshTree(root, new Color(0.58f, 0.70f, 0.78f), 0.84f, 0.34f, "barrier", QuaterniusAtlas("plastic_barrier"));
            root.name = "Barrier";
            return root;
        }

        public static GameObject Barrel()
        {
            GameObject root = InstantiateModel(BarrelModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.64f, 0.69f, 0.72f), 0.83f, 0.28f, "barrel", QuaterniusAtlas("barrel"));
            return root;
        }

        public static GameObject Pallet()
        {
            GameObject root = InstantiateModel(PalletModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.70f, 0.64f, 0.54f), 0.91f, 0.02f, "pallet", QuaterniusAtlas("pallet"));
            return root;
        }

        public static GameObject StreetLights()
        {
            GameObject root = InstantiateModel(StreetLightsModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.54f, 0.67f, 0.75f), 0.78f, 0.46f, "street_lights", QuaterniusAtlas("streetlights"));
            Material lamp = LampLensMaterial();
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                Material[] mats = renderer.sharedMaterials;
                for (int s = 1; s < mats.Length; s++)
                {
                    // The authored lamp lens is a separate untextured surface.
                    mats[s] = lamp;
                }
                renderer.sharedMaterials = mats;
                renderer.shadowCastingMode = ShadowCastingMode.On;
            }
            return root;
        }

        private static Material LampLensMaterial()
        {
            Material cached;
            if (MaterialCache.TryGetValue(LampLensMaterialKey, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = CreateLit("DZ_LampLens", new Color(0.14f, 0.48f, 0.60f), 1f - 0.34f, 0.04f);
            SetEmission(mat, new Color(0.08f, 0.40f, 0.62f), 1.15f);
            MaterialCache[LampLensMaterialKey] = mat;
            return mat;
        }

        public static GameObject TrafficCone()
        {
            GameObject root = InstantiateModel(TrafficConeModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.91f, 0.78f, 0.68f), 0.86f, 0.01f, "traffic_cone", QuaterniusAtlas("trafficcone-1"));
            return root;
        }

        public static GameObject TrashBag()
        {
            GameObject root = InstantiateModel(TrashBagModel);
            if (root == null)
            {
                return null;
            }
            GradeMeshTree(root, new Color(0.55f, 0.63f, 0.68f), 0.94f, 0.01f, "trash_bag", QuaterniusAtlas("trashbag-1"));
            return root;
        }

        public static GameObject StreetCrack()
        {
            return InstantiateModel(StreetCrackModel);
        }

        public static GameObject Industrial(GameObject root, bool groundDetail = false)
        {
            ApplyIndustrialKit(root, groundDetail);
            return root;
        }

        public static GameObject IndustrialFloorGrate()
        {
            return Industrial(InstantiateModel(IndustrialFloorGrateModel), true);
        }

        public static GameObject IndustrialBulkhead()
        {
            return Industrial(InstantiateModel(IndustrialBulkheadModel), false);
        }

        public static GameObject IndustrialCrate()
        {
            return Industrial(InstantiateModel(IndustrialCrateModel), false);
        }

        public static GameObject IndustrialPipeRack()
        {
            return Industrial(InstantiateModel(IndustrialPipeRackModel), false);
        }

        public static GameObject IndustrialServicePillar()
        {
            return Industrial(InstantiateModel(IndustrialServicePillarModel), false);
        }

        public static GameObject IndustrialUtilityCabinet()
        {
            return Industrial(InstantiateModel(IndustrialUtilityCabinetModel), false);
        }

        public static GameObject IndustrialWallVent()
        {
            return Industrial(InstantiateModel(IndustrialWallVentModel), false);
        }

        public static GameObject IndustrialFloorHatch()
        {
            return Industrial(InstantiateModel(IndustrialFloorHatchModel), true);
        }

        public static GameObject IndustrialHazardBollard()
        {
            return Industrial(InstantiateModel(IndustrialHazardBollardModel), false);
        }

        public static GameObject IndustrialJunctionBox()
        {
            return Industrial(InstantiateModel(IndustrialJunctionBoxModel), false);
        }

        public static GameObject IndustrialEmergencyLightBar()
        {
            return Industrial(InstantiateModel(IndustrialEmergencyLightBarModel), false);
        }

        public static GameObject IndustrialFiltrationReactor()
        {
            return Industrial(InstantiateModel(IndustrialFiltrationReactorModel), false);
        }

        // ------------------------------------------------------------------
        // Production authored kit
        // ------------------------------------------------------------------
        private static GameObject ProductionAsset(string path)
        {
            GameObject root = InstantiateModel(path);
            if (root == null)
            {
                return null;
            }
            ApplyProductionMaterials(root);
            return root;
        }

        private static GameObject LoadV2OrFallback(string v2Path, string fallbackPath)
        {
            if (!string.IsNullOrEmpty(v2Path))
            {
                GameObject v2 = InstantiateModel(v2Path);
                if (v2 != null)
                {
                    return v2;
                }
            }
            return InstantiateModel(fallbackPath);
        }

        public static GameObject Landmark(string variant)
        {
            string path;
            switch (variant)
            {
                case "cinder_foundry":
                    path = LandmarkCinderFurnaceModel;
                    break;
                case "reactor_core":
                    path = LandmarkReactorSpireModel;
                    break;
                case "drowned_relay":
                    path = LandmarkTideRelayTowerModel;
                    break;
                case "quarantine_yard":
                    path = LandmarkQuarantineCheckpointModel;
                    break;
                default:
                    path = "";
                    break;
            }
            GameObject root = ProductionAsset(path);
            if (root != null)
            {
                SetShadows(root, false);
            }
            return root;
        }

        public static GameObject ArenaFloorPlate()
        {
            return ProductionAsset(ArenaFloorPlateModel);
        }

        public static GameObject ArenaServicePylon()
        {
            return ProductionAsset(ArenaServicePylonModel);
        }

        public static GameObject ArenaOverheadGantry()
        {
            return ProductionAsset(ArenaOverheadGantryModel);
        }

        public static GameObject ArenaCableTrench()
        {
            return ProductionAsset(ArenaCableTrenchModel);
        }

        public static GameObject ArenaBulkheadWall()
        {
            return ProductionAsset(ArenaBulkheadWallModel);
        }

        public static GameObject DioramaPlinth()
        {
            return ProductionAsset(HomeDioramaPlinthModel);
        }

        public static GameObject SectorVent()
        {
            return ProductionAsset(HazardSectorVentModel);
        }

        public static GameObject Medkit()
        {
            return ProductionAsset(PickupMedkitModel);
        }

        public static GameObject XpOrb()
        {
            return ProductionAsset(PickupXpOrbModel);
        }

        public static GameObject FieldCachePickup()
        {
            return ProductionAsset(PickupFieldCacheModel);
        }

        /// <summary>
        /// Mounts the authored v3 hero gear (armor, helmet, back kit) onto an instantiated
        /// survivor body. Pieces are rebound to the body rig bones through BindBoneExtras and
        /// end up parented under the bones; the returned "DzHeroGear" container marks the mount.
        /// </summary>
        public static GameObject MountHeroGear(GameObject body, string heroId)
        {
            if (body == null || string.IsNullOrEmpty(heroId))
            {
                return null;
            }
            GameObject container = new GameObject("DzHeroGear");
            container.transform.SetParent(body.transform, false);
            GameObject armor = SurvivorV2Armor(heroId);
            if (armor != null)
            {
                Renderer[] armorRenderers = armor.GetComponentsInChildren<Renderer>(true);
                armor.transform.SetParent(container.transform, false);
                armor.transform.localPosition = Vector3.zero;
                armor.transform.localRotation = Quaternion.identity;
                BindBoneExtras(armor, body);
                Renderer[] lod1Renderers = null;
                Renderer[] lod2Renderers = null;
                GameObject armorLod1 = SurvivorV2ArmorLod(heroId, 1);
                if (armorLod1 != null)
                {
                    lod1Renderers = armorLod1.GetComponentsInChildren<Renderer>(true);
                    armorLod1.transform.SetParent(container.transform, false);
                    armorLod1.transform.localPosition = Vector3.zero;
                    armorLod1.transform.localRotation = Quaternion.identity;
                    BindBoneExtras(armorLod1, body);
                }
                GameObject armorLod2 = SurvivorV2ArmorLod(heroId, 2);
                if (armorLod2 != null)
                {
                    lod2Renderers = armorLod2.GetComponentsInChildren<Renderer>(true);
                    armorLod2.transform.SetParent(container.transform, false);
                    armorLod2.transform.localPosition = Vector3.zero;
                    armorLod2.transform.localRotation = Quaternion.identity;
                    BindBoneExtras(armorLod2, body);
                }
                DzGearLod gearLod = container.AddComponent<DzGearLod>();
                gearLod.Configure(armorRenderers, lod1Renderers, lod2Renderers);
            }
            GameObject helmet = SurvivorHelmetV2(heroId);
            if (helmet != null)
            {
                helmet.transform.SetParent(container.transform, false);
                helmet.transform.localPosition = Vector3.zero;
                helmet.transform.localRotation = Quaternion.identity;
                BindBoneExtras(helmet, body);
            }
            GameObject kit = HeroKit(heroId);
            if (kit != null)
            {
                kit.transform.SetParent(container.transform, false);
                kit.transform.localPosition = Vector3.zero;
                kit.transform.localRotation = Quaternion.identity;
                BindBoneExtras(kit, body);
            }
            return container;
        }

        /// <summary>
        /// Mounts the current weapon model under a "WeaponHolder" child of visualRoot so the
        /// weapon's MuzzleSocket lands on muzzleLocal (visual-root local space), keeping the
        /// visual barrel aligned with PlayerController.MuzzleWorldPosition().
        /// </summary>
        public static GameObject MountWeapon(GameObject visualRoot, Vector3 muzzleLocal, string profile)
        {
            if (visualRoot == null)
            {
                return null;
            }
            GameObject weapon = Weapon(profile);
            if (weapon == null)
            {
                return null;
            }
            GameObject holder = new GameObject("WeaponHolder");
            holder.transform.SetParent(visualRoot.transform, false);
            holder.transform.localRotation = Quaternion.identity;
            holder.transform.localScale = Vector3.one;
            weapon.transform.SetParent(holder.transform, false);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
            Vector3 socketLocal = Vector3.zero;
            bool hasSocket = false;
            Transform[] children = weapon.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i] != null && children[i].name == "MuzzleSocket")
                {
                    socketLocal = holder.transform.InverseTransformPoint(children[i].position);
                    hasSocket = true;
                    break;
                }
            }
            if (hasSocket)
            {
                holder.transform.localPosition = muzzleLocal - socketLocal;
            }
            else
            {
                holder.transform.localPosition = muzzleLocal + new Vector3(0f, 0f, 0.742f);
            }
            return holder;
        }

        public static GameObject HeroKit(string heroId)
        {
            string path;
            if (string.IsNullOrEmpty(heroId) || !HeroKitModels.TryGetValue(heroId, out path))
            {
                path = HeroKitModels["rook"];
            }
            GameObject root = ProductionAsset(path);
            if (root != null)
            {
                SetShadows(root, false);
            }
            return root;
        }

        public static GameObject Weapon(string profile)
        {
            string path;
            if (string.IsNullOrEmpty(profile) || !WeaponModels.TryGetValue(profile, out path))
            {
                path = WeaponModels["vanguard"];
            }
            GameObject root = ProductionAsset(path);
            if (root != null)
            {
                SetShadows(root, false);
            }
            return root;
        }

        public static GameObject SurvivorArmor(string heroId)
        {
            string path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorArmorModels.TryGetValue(heroId, out path))
            {
                path = SurvivorArmorModels["rook"];
            }
            GameObject root = ProductionAsset(path);
            if (root != null)
            {
                SetShadows(root, false);
            }
            return root;
        }

        public static GameObject SurvivorHelmetV2(string heroId)
        {
            string path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorV2HelmetModels.TryGetValue(heroId, out path))
            {
                return null;
            }
            return ProductionAsset(path);
        }

        public static GameObject SurvivorV2Armor(string heroId)
        {
            string path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorV2ArmorModels.TryGetValue(heroId, out path))
            {
                return null;
            }
            return ProductionAsset(path);
        }

        /// <summary>Loads a generated armor LOD tier (1 or 2) for the v17 distance LOD switcher.</summary>
        public static GameObject SurvivorV2ArmorLod(string heroId, int level)
        {
            if (level != 1 && level != 2)
            {
                return null;
            }
            string path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorV2ArmorModels.TryGetValue(heroId, out path))
            {
                path = SurvivorV2ArmorModels["rook"];
            }
            path = path.Replace(".fbx", "_lod" + level + ".fbx");
            return ProductionAsset(path);
        }

        public static GameObject SurvivorV2(string heroId)
        {
            string v2Path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorV2Models.TryGetValue(heroId, out v2Path))
            {
                v2Path = "";
            }
            GameObject node = LoadV2OrFallback(v2Path, PlayerModel);
            if (node == null || string.IsNullOrEmpty(v2Path) || LoadModel(v2Path) == null)
            {
                if (node != null)
                {
                    GradeMeshTree(node, new Color(0.74f, 0.82f, 0.86f), 0.78f, 0.02f, "player", QuaterniusAtlas("player_matt"));
                }
                return node;
            }
            Material skin = HeroSkinMaterial(heroId);
            Material fabric = HeroFabricMaterial();
            Renderer[] renderers = node.GetComponentsInChildren<Renderer>(true);
            for (int ri = 0; ri < renderers.Length; ri++)
            {
                Renderer renderer = renderers[ri];
                if (renderer == null)
                {
                    continue;
                }
                Material[] mats = renderer.sharedMaterials;
                for (int s = 0; s < mats.Length; s++)
                {
                    Material src = mats[s];
                    string srcName = src != null ? src.name.ToLowerInvariant() : "";
                    if (fabric != null && srcName.Contains("fabric"))
                    {
                        mats[s] = fabric;
                    }
                    else if (skin != null && srcName.Contains("skin"))
                    {
                        mats[s] = skin;
                    }
                }
                renderer.sharedMaterials = mats;
            }
            return node;
        }

        /// <summary>Loads the nine authored/retargeted v2 hero clips for the Animator/manual sampler.</summary>
        public static AnimationClip[] SurvivorV2Clips(string heroId)
        {
            string path;
            if (string.IsNullOrEmpty(heroId) || !SurvivorV2Models.TryGetValue(heroId, out path))
            {
                return new AnimationClip[0];
            }
            if (ClipLoader != null)
            {
                AnimationClip[] hook = ClipLoader(path);
                if (hook != null && hook.Length > 0)
                {
                    return hook;
                }
            }
            AnimationClip[] clips = Resources.LoadAll<AnimationClip>(ToResourcesPath(path));
            if (clips != null && clips.Length > 0)
            {
                return clips;
            }
            AnimationClip[] editorClips = LoadClipSubAssets(path);
            if (editorClips != null && editorClips.Length > 0)
            {
                return editorClips;
            }
            return new AnimationClip[0];
        }

        // ------------------------------------------------------------------
        // Bone extras: general (survivor v2 / survivor armor) rest-pose bind
        // ------------------------------------------------------------------
        private static int BindGeneralBoneExtras(GameObject armorRoot, Transform visualRoot)
        {
            if (armorRoot == null || visualRoot == null)
            {
                return 0;
            }
            Dictionary<string, Transform> bones = BuildBoneLookup(visualRoot);
            Renderer[] renderers = armorRoot.GetComponentsInChildren<Renderer>(true);
            HashSet<Transform> bound = new HashSet<Transform>();
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                Transform pieceRoot = FindPieceRoot(renderer.transform, armorRoot.transform);
                if (pieceRoot == null || bound.Contains(pieceRoot))
                {
                    continue;
                }
                string boneName = ResolveBoneName(pieceRoot.name);
                if (string.IsNullOrEmpty(boneName))
                {
                    continue;
                }
                Transform bone = FindBone(bones, boneName);
                if (bone == null)
                {
                    continue;
                }
                if (pieceRoot.IsChildOf(bone) || bone.IsChildOf(pieceRoot))
                {
                    continue;
                }
                // World-position-stays preserves the authored rest-pose offset relative to the bone.
                pieceRoot.SetParent(bone, true);
                pieceRoot.name = "ArmorBone_" + boneName.Replace(".", "_") + "_" + pieceRoot.name;
                bound.Add(pieceRoot);
            }
            return bound.Count;
        }

        private static Dictionary<string, Transform> BuildBoneLookup(Transform visual)
        {
            Dictionary<string, Transform> lookup = new Dictionary<string, Transform>(StringComparer.Ordinal);
            Transform[] all = visual.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                string exact = t.name;
                if (!lookup.ContainsKey(exact))
                {
                    lookup[exact] = t;
                }
                string norm = NormalizeName(exact);
                if (norm.Length > 0 && !lookup.ContainsKey(norm))
                {
                    lookup[norm] = t;
                }
            }
            return lookup;
        }

        private static Transform FindBone(Dictionary<string, Transform> lookup, string boneName)
        {
            Transform bone;
            if (lookup.TryGetValue(boneName, out bone))
            {
                return bone;
            }
            return lookup.TryGetValue(NormalizeName(boneName), out bone) ? bone : null;
        }

        private static Transform FindPieceRoot(Transform rendererTransform, Transform armorRoot)
        {
            Transform candidate = null;
            Transform current = rendererTransform;
            while (current != null && current != armorRoot)
            {
                if (!string.IsNullOrEmpty(ResolveBoneName(current.name)))
                {
                    candidate = current;
                }
                current = current.parent;
            }
            return candidate;
        }

        private static string NormalizeName(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return "";
            }
            string n = raw.ToLowerInvariant().Replace("(clone)", "");
            n = n.Replace("mixamorig", "");
            n = n.Replace(" ", "").Replace("_", "").Replace("-", "").Replace(".", "").Replace(":", "");
            return n;
        }

        private static string ResolveBoneName(string rawName)
        {
            string n = NormalizeName(rawName);
            if (n.Length == 0)
            {
                return "";
            }
            if (n.Contains("v2"))
            {
                if (n.Contains("helmet")) return "Head";
                if (n.Contains("chest")) return "Torso";
                if (n.Contains("belt")) return "Hips";
                if (n.Contains("pauldronl")) return "UpperArm.L";
                if (n.Contains("pauldronr")) return "UpperArm.R";
                if (n.Contains("bracerl")) return "LowerArm.L";
                if (n.Contains("bracerr")) return "LowerArm.R";
                if (n.Contains("thighl")) return "UpperLeg.L";
                if (n.Contains("thighr")) return "UpperLeg.R";
                if (n.Contains("greavel")) return "LowerLeg.L";
                if (n.Contains("greaver")) return "LowerLeg.R";
                if (n.Contains("bootl")) return "Foot.L";
                if (n.Contains("bootr")) return "Foot.R";
                if (n.Contains("kit")) return "Torso";
                return "";
            }
            if (n.Contains("enemy"))
            {
                if (n.Contains("helmet")) return "Head";
                if (n.Contains("chest")) return "Torso";
                if (n.Contains("belt")) return "Hips";
                if (n.Contains("shoulderl")) return "UpperArm.L";
                if (n.Contains("shoulderr")) return "UpperArm.R";
                if (n.Contains("bracerl")) return "LowerArm.L";
                if (n.Contains("bracerr")) return "LowerArm.R";
                if (n.Contains("thighl")) return "UpperLeg.L";
                if (n.Contains("thighr")) return "UpperLeg.R";
                if (n.Contains("greavel")) return "LowerLeg.L";
                if (n.Contains("greaver")) return "LowerLeg.R";
                if (n.Contains("bootl")) return "Foot.L";
                if (n.Contains("bootr")) return "Foot.R";
                return "";
            }
            if (n.Contains("helmet") || n.Contains("scarf") || n.Contains("hood")) return "Head";
            if (n.Contains("chestplate") || n.Contains("backplate")) return "Torso";
            if (n.Contains("belt") || n.Contains("pouch")) return "Hips";
            if (n.Contains("shoulderl")) return "UpperArm.L";
            if (n.Contains("shoulderr")) return "UpperArm.R";
            if (n.Contains("forearml")) return "LowerArm.L";
            if (n.Contains("forearmr")) return "LowerArm.R";
            if (n.Contains("thighl")) return "UpperLeg.L";
            if (n.Contains("thighr")) return "UpperLeg.R";
            if (n.Contains("greavel")) return "LowerLeg.L";
            if (n.Contains("greaver")) return "LowerLeg.R";
            if (n.Contains("bootl")) return "Foot.L";
            if (n.Contains("bootr")) return "Foot.R";
            if (n.Contains("kit")) return "Torso";
            return "";
        }

        // ------------------------------------------------------------------
        // Floor decals (Main.gd _floor_decal_material)
        // ------------------------------------------------------------------
        public static Material DecalMaterial(string kind, float opacity, float roughness)
        {
            string key = "decal|" + kind + "|" + opacity.ToString("F2") + "|" + roughness.ToString("F2");
            Material cached;
            if (MaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Material mat = CreateLit("DZ_Decal_" + kind, new Color(1f, 1f, 1f, opacity), 1f - roughness, 0f);
            ApplyBaseMap(mat, LoadTexture(DecalRoot + kind + "_a.png"), null);
            MakeTransparent(mat);
            MaterialCache[key] = mat;
            return mat;
        }

        // ------------------------------------------------------------------
        // Enemy tint table and helpers
        // ------------------------------------------------------------------
        private static void ApplyTint(GameObject root, Color gradeColor)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", gradeColor);
                block.SetColor("_Color", gradeColor);
                renderer.SetPropertyBlock(block);
            }
        }

        private static Color EnemyTint(string kind, string variant)
        {
            Color tint = new Color(0.46f, 0.58f, 0.48f);
            switch (kind)
            {
                case "runner": tint = new Color(0.46f, 0.72f, 0.48f); break;
                case "charger": tint = new Color(0.68f, 0.42f, 0.28f); break;
                case "harrier": tint = new Color(0.36f, 0.62f, 0.74f); break;
                case "regenerator": tint = new Color(0.40f, 0.72f, 0.48f); break;
                case "brute": tint = new Color(0.62f, 0.34f, 0.30f); break;
                case "elite": tint = new Color(0.54f, 0.42f, 0.70f); break;
                case "boss":
                    tint = new Color(0.68f, 0.42f, 0.26f);
                    if (variant == "quarantine_yard") tint = new Color(0.58f, 0.44f, 0.86f);
                    else if (variant == "cinder_foundry") tint = new Color(0.86f, 0.34f, 0.20f);
                    else if (variant == "reactor_core") tint = new Color(0.34f, 0.74f, 0.50f);
                    else if (variant == "drowned_relay") tint = new Color(0.44f, 0.56f, 0.94f);
                    break;
            }
            if (variant == "reactor_core" && kind != "boss")
            {
                switch (kind)
                {
                    case "runner": tint = new Color(1f, 0.64f, 0.22f); break;
                    case "charger": tint = new Color(0.96f, 0.30f, 0.14f); break;
                    case "harrier": tint = new Color(0.96f, 0.42f, 0.78f); break;
                    case "regenerator": tint = new Color(0.64f, 0.42f, 1f); break;
                    case "brute": tint = new Color(0.92f, 0.34f, 0.16f); break;
                    case "elite": tint = new Color(1f, 0.76f, 0.28f); break;
                    default: tint = new Color(0.92f, 0.34f, 0.82f); break;
                }
            }
            else if (variant == "drowned_relay" && kind != "boss")
            {
                switch (kind)
                {
                    case "runner": tint = new Color(0.50f, 0.88f, 1f); break;
                    case "charger": tint = new Color(0.34f, 0.62f, 1f); break;
                    case "harrier": tint = new Color(0.78f, 0.54f, 1f); break;
                    case "regenerator": tint = new Color(0.48f, 0.96f, 0.86f); break;
                    case "brute": tint = new Color(0.72f, 0.42f, 0.96f); break;
                    case "elite": tint = new Color(0.96f, 0.82f, 0.52f); break;
                    default: tint = new Color(0.58f, 0.74f, 1f); break;
                }
            }
            return tint;
        }

        private static string ColorKey(Color color)
        {
            return ((int)(color.r * 255f)).ToString() + "_" +
                   ((int)(color.g * 255f)).ToString() + "_" +
                   ((int)(color.b * 255f)).ToString() + "_" +
                   ((int)(color.a * 255f)).ToString();
        }
    }
}
