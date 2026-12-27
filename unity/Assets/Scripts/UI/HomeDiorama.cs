using System;
using System.Collections.Generic;
using DeadlineZero.Data;
using DeadlineZero.Visuals;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.UI
{
    /// <summary>
    /// 208x208 RenderTexture camp diorama ported from godot/scripts/Home.gd
    /// (_build_diorama_panel/_refresh_diorama/_process): dedicated camera, stage-tinted
    /// key/rim directional lights (2 max), plinth, contact shadow, accent ring and the
    /// selected survivor preview with slow idle rotation. Uses shared/cached materials.
    /// </summary>
    public sealed class HomeDiorama : MonoBehaviour
    {
        public const int SIZE = 208;
        public const int DioramaLayer = 30;
        public const float ACTOR_BASE_YAW = 1.12f;
        public const float ROTATION_SPEED = 0.72f;
        public const float ROTATION_AMPLITUDE = 0.28f;
        public const float RING_PULSE_SPEED = 2.1f;

        public RenderTexture RenderTexture { get; private set; }
        public Camera DioramaCamera { get; private set; }
        public Light KeyLight { get; private set; }
        public Light RimLight { get; private set; }
        public GameObject Actor { get; private set; }
        public Transform ActorRoot { get; private set; }
        public GameObject Plinth { get; private set; }
        public string ActorSignature { get; private set; }
        public int LightCount { get { return _lights.Count; } }
        public bool Initialized { get { return _initialized; } }

        /// <summary>Optional override: returns a prefab used for the selected hero (e.g. a built runtime actor).</summary>
        public static Func<string, GameObject> ActorLoader;
        /// <summary>Optional override: returns a plinth prefab.</summary>
        public static Func<GameObject> PlinthLoader;

        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, Mesh> BuiltinMeshCache = new Dictionary<string, Mesh>();
        private static Mesh _torusMesh;
        private bool _initialized;
        private float _clock;
        private string _signature = "";
        private Color _ringAccent = new Color(0.18f, 0.82f, 1f, 1f);
        private Material _ringMaterial;
        private readonly List<Light> _lights = new List<Light>();
        private bool _ambientOverridden;
        private AmbientMode _previousAmbientMode;
        private Color _previousAmbientLight;
        private float _previousAmbientIntensity;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnEnable()
        {
            EnsureInitialized();
            if (DioramaCamera != null)
            {
                DioramaCamera.enabled = true;
            }
        }

        private void OnDisable()
        {
            if (DioramaCamera != null)
            {
                DioramaCamera.enabled = false;
            }
        }

        public void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }
            _initialized = true;
            BuildRenderTexture();
            BuildWorld();
        }

        private void BuildRenderTexture()
        {
            RenderTexture = new RenderTexture(SIZE, SIZE, 16, RenderTextureFormat.ARGB32);
            RenderTexture.name = "DioramaRenderTexture";
            RenderTexture.antiAliasing = 1;
            RenderTexture.filterMode = FilterMode.Bilinear;
            RenderTexture.wrapMode = TextureWrapMode.Clamp;
            RenderTexture.hideFlags = HideFlags.HideAndDontSave;
            RenderTexture.Create();
        }

        private void BuildWorld()
        {
            gameObject.layer = DioramaLayer;

            GameObject cameraGo = new GameObject("DioramaCamera");
            cameraGo.transform.SetParent(transform, false);
            cameraGo.layer = DioramaLayer;
            cameraGo.transform.position = transform.position + new Vector3(0.16f, 1.58f, 3.28f);
            cameraGo.transform.LookAt(transform.position + new Vector3(0f, 0.90f, 0f), Vector3.up);
            DioramaCamera = cameraGo.AddComponent<Camera>();
            DioramaCamera.clearFlags = CameraClearFlags.SolidColor;
            DioramaCamera.backgroundColor = new Color(0.012f, 0.022f, 0.032f, 1f);
            DioramaCamera.fieldOfView = 35f;
            DioramaCamera.nearClipPlane = 0.05f;
            DioramaCamera.farClipPlane = 20f;
            DioramaCamera.depth = -10f;
            DioramaCamera.allowHDR = false;
            DioramaCamera.allowMSAA = false;
            DioramaCamera.orthographic = false;
            DioramaCamera.cullingMask = 1 << DioramaLayer;
            DioramaCamera.targetTexture = RenderTexture;
            TryAddUniversalCameraData(cameraGo);

            GameObject keyGo = new GameObject("DioramaKeyLight");
            keyGo.transform.SetParent(transform, false);
            keyGo.layer = DioramaLayer;
            keyGo.transform.rotation = Quaternion.Euler(-34f, -38f, 0f);
            KeyLight = keyGo.AddComponent<Light>();
            KeyLight.type = LightType.Directional;
            KeyLight.color = new Color(0.88f, 0.95f, 1f, 1f);
            KeyLight.intensity = 2.20f;
            KeyLight.shadows = LightShadows.None;
            KeyLight.cullingMask = 1 << DioramaLayer;
            _lights.Add(KeyLight);

            GameObject rimGo = new GameObject("DioramaRimLight");
            rimGo.transform.SetParent(transform, false);
            rimGo.layer = DioramaLayer;
            rimGo.transform.rotation = Quaternion.Euler(-18f, 142f, 0f);
            RimLight = rimGo.AddComponent<Light>();
            RimLight.type = LightType.Directional;
            RimLight.color = UiFactory.AccentCyan;
            RimLight.intensity = 2.85f;
            RimLight.shadows = LightShadows.None;
            RimLight.cullingMask = 1 << DioramaLayer;
            _lights.Add(RimLight);

            _previousAmbientMode = RenderSettings.ambientMode;
            _previousAmbientLight = RenderSettings.ambientLight;
            _previousAmbientIntensity = RenderSettings.ambientIntensity;
            _ambientOverridden = true;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f * 0.92f, 0.68f * 0.92f, 0.78f * 0.92f, 1f);
            RenderSettings.ambientIntensity = 1f;

            BuildPlinth();
            BuildContactShadow();
            BuildAccentRing();

            GameObject actorRootGo = new GameObject("DioramaActorRoot");
            actorRootGo.transform.SetParent(transform, false);
            actorRootGo.layer = DioramaLayer;
            ActorRoot = actorRootGo.transform;
        }

        private void TryAddUniversalCameraData(GameObject cameraGo)
        {
            try
            {
                Type type = Type.GetType(
                    "UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
                if (type != null && cameraGo.GetComponent(type) == null)
                {
                    cameraGo.AddComponent(type);
                }
            }
            catch (Exception)
            {
                // URP also adds the component on first render; reflection only avoids a hard package dependency here.
            }
        }

        private void BuildPlinth()
        {
            GameObject plinthPrefab = null;
            if (PlinthLoader != null)
            {
                plinthPrefab = PlinthLoader();
            }
            if (plinthPrefab != null)
            {
                Plinth = Instantiate(plinthPrefab);
            }
            if (Plinth == null)
            {
                Plinth = DzAssetLibrary.DioramaPlinth();
            }
            if (Plinth == null)
            {
                plinthPrefab = LoadModelPrefab(
                    "Art/Converted/generated/home/dz_diorama_plinth",
                    "Assets/Resources/Art/Converted/generated/home/dz_diorama_plinth.fbx");
                if (plinthPrefab != null)
                {
                    Plinth = Instantiate(plinthPrefab);
                }
            }
            if (Plinth != null)
            {
                Plinth.name = "DioramaPlatform";
                Plinth.transform.SetParent(transform, false);
                Plinth.transform.localPosition = new Vector3(0f, -0.03f, 0f);
                Plinth.transform.localRotation = Quaternion.identity;
                PrepareVisual(Plinth, true);
            }
            else
            {
                Mesh cylinder = GetBuiltinMesh("Cylinder.fbx");
                Material material = GetLitMaterial("diorama_plinth", new Color(0.06f, 0.075f, 0.085f, 1f), Color.black, 0f);
                Plinth = CreateMeshObject(
                    transform,
                    "DioramaPlatform",
                    cylinder,
                    material,
                    new Vector3(0f, -0.03f, 0f),
                    new Vector3(1.6f, 0.03f, 1.6f),
                    Vector3.zero);
                if (Plinth != null)
                {
                    PrepareSingleRenderer(Plinth, true);
                }
            }
        }

        private void BuildContactShadow()
        {
            Mesh cylinder = GetBuiltinMesh("Cylinder.fbx");
            Material material = GetUnlitMaterial("diorama_contact", new Color(0f, 0f, 0f, 0.46f));
            GameObject contact = CreateMeshObject(
                transform,
                "DioramaContactShadow",
                cylinder,
                material,
                new Vector3(0f, 0.016f, 0f),
                new Vector3(0.80f, 0.003f, 0.80f),
                Vector3.zero);
            if (contact != null)
            {
                PrepareSingleRenderer(contact, false);
            }
        }

        private void BuildAccentRing()
        {
            Material material = GetLitMaterial(
                "diorama_ring",
                new Color(0.68f, 0.94f, 1f, 1f),
                UiFactory.AccentCyan,
                1.25f);
            if (material != null && material.HasProperty("_Cull"))
            {
                material.SetFloat("_Cull", 0f);
            }
            _ringMaterial = material;
            GameObject ring = CreateMeshObject(
                transform,
                "DioramaAccentRing",
                GetTorusMesh(),
                material,
                new Vector3(0f, 0.024f, 0f),
                Vector3.one,
                Vector3.zero);
            if (ring != null)
            {
                PrepareSingleRenderer(ring, false);
            }
        }

        /// <summary>Refreshes stage tint + hero preview; rebuilds the actor only when loadout signature changes.</summary>
        public void Refresh(SaveProfileData profile, StageDef stage)
        {
            EnsureInitialized();
            if (profile == null)
            {
                return;
            }
            if (stage == null)
            {
                string stageId = string.IsNullOrEmpty(profile.SelectedStage)
                    ? StageCatalog.FirstId()
                    : profile.SelectedStage;
                stage = StageCatalog.Stage(stageId);
            }
            Color accent = stage.UiAccent;
            Color sun = stage.SunColor;
            if (RimLight != null)
            {
                RimLight.color = accent;
            }
            if (KeyLight != null)
            {
                KeyLight.color = Color.Lerp(sun, Color.white, 0.30f);
            }
            _ringAccent = accent;
            if (_ringMaterial != null)
            {
                SetBaseColor(_ringMaterial, Color.Lerp(accent, Color.white, 0.45f));
                if (_ringMaterial.HasProperty("_EmissionColor"))
                {
                    _ringMaterial.SetColor("_EmissionColor", accent * 1.25f);
                    _ringMaterial.EnableKeyword("_EMISSION");
                }
            }

            string heroId = string.IsNullOrEmpty(profile.SelectedHero) ? "rook" : profile.SelectedHero;
            string weaponId = string.IsNullOrEmpty(profile.SelectedWeapon) ? "vanguard" : profile.SelectedWeapon;
            int heroLevel = GetLevel(profile.HeroLevels, heroId);
            int weaponLevel = GetLevel(profile.WeaponLevels, weaponId);
            int plating = GetLevel(profile.WorkshopLevels, "plating");
            int ballistics = GetLevel(profile.WorkshopLevels, "ballistics");
            int salvage = GetLevel(profile.WorkshopLevels, "salvage");
            string signature = heroId + "|" + heroLevel + "|" + weaponId + "|" + weaponLevel + "|" +
                               plating + "|" + ballistics + "|" + salvage;
            if (signature == _signature && Actor != null)
            {
                return;
            }
            _signature = signature;
            ActorSignature = signature;
            RebuildActor(heroId, weaponId, heroLevel, weaponLevel);
        }

        private void RebuildActor(string heroId, string weaponId, int heroLevel, int weaponLevel)
        {
            if (Actor != null)
            {
                Actor.SetActive(false);
                if (Application.isPlaying)
                {
                    Destroy(Actor);
                }
                else
                {
                    DestroyImmediate(Actor);
                }
                Actor = null;
            }
            if (ActorRoot == null)
            {
                return;
            }

            GameObject prefab = null;
            if (ActorLoader != null)
            {
                prefab = ActorLoader(heroId);
            }
            if (prefab == null)
            {
                prefab = LoadModelPrefab(
                    "Art/Converted/generated/actors/dz_" + heroId + "_v2",
                    "Assets/Resources/Art/Converted/generated/actors/dz_" + heroId + "_v2.fbx");
            }

            Color heroAccent = UiFactory.AccentCyan;
            HeroDef hero = LoadoutCatalog.Hero(heroId);
            if (hero != null)
            {
                heroAccent = hero.Accent;
            }
            Color weaponTint = UiFactory.AccentCyan;
            WeaponDef weapon = LoadoutCatalog.Weapon(weaponId);
            if (weapon != null)
            {
                WeaponProfileDef weaponProfile = WeaponProfiles.Profile(weapon.Profile);
                if (weaponProfile != null)
                {
                    weaponTint = weaponProfile.Tint;
                }
            }
            Material heroMaterial = GetLitMaterial("diorama_hero_" + heroId, heroAccent, Color.black, 0f);
            Material weaponMaterial = GetLitMaterial("diorama_weapon_" + weaponId, weaponTint, Color.black, 0f);

            if (prefab != null)
            {
                Actor = Instantiate(prefab);
            }
            if (Actor == null)
            {
                Actor = DzAssetLibrary.SurvivorV2(heroId);
            }
            if (Actor != null)
            {
                Actor.name = "DioramaActor_" + heroId;
                Actor.transform.SetParent(ActorRoot, false);
                Actor.transform.localPosition = new Vector3(0f, 0.012f, 0f);
                Actor.transform.localRotation = Quaternion.Euler(0f, ACTOR_BASE_YAW, 0f);
                if (Actor.transform.Find("DzHeroGear") == null)
                {
                    DzAssetLibrary.MountHeroGear(Actor, heroId);
                }
                if (Actor.transform.Find("DzContactShadow") == null)
                {
                    DzContactShadow.Attach(Actor.transform, 0.42f, 0.5f);
                }
                PrepareVisual(Actor, false);
                TintIfUnassigned(Actor, heroMaterial);
                DzEnemyAnimator dioramaAnimator = Actor.GetComponent<DzEnemyAnimator>();
                if (dioramaAnimator == null)
                {
                    dioramaAnimator = Actor.AddComponent<DzEnemyAnimator>();
                }
                dioramaAnimator.Bind(Actor, DzAssetLibrary.SurvivorV2Clips(heroId));
                dioramaAnimator.Play("Idle_Gun");
                dioramaAnimator.SetSpeed(0.75f);
            }
            else
            {
                Actor = BuildFallbackActor(heroId, heroMaterial, weaponMaterial);
            }

            if (Actor != null)
            {
                Actor.transform.localPosition = new Vector3(0f, 0.012f, 0f);
                Actor.transform.localRotation = Quaternion.Euler(0f, ACTOR_BASE_YAW, 0f);
            }
            // Level/weapon values participate in the signature so a card upgrade refreshes the preview.
            _ = heroLevel + weaponLevel;
        }

        private GameObject BuildFallbackActor(string heroId, Material heroMaterial, Material weaponMaterial)
        {
            GameObject actor = new GameObject("DioramaActor_" + heroId);
            actor.layer = DioramaLayer;
            actor.transform.SetParent(ActorRoot, false);
            actor.transform.localPosition = new Vector3(0f, 0.012f, 0f);
            actor.transform.localRotation = Quaternion.Euler(0f, ACTOR_BASE_YAW, 0f);

            Mesh cube = GetBuiltinMesh("Cube.fbx");
            Mesh sphere = GetBuiltinMesh("Sphere.fbx");
            if (cube == null)
            {
                return actor;
            }
            GameObject preview = new GameObject("DioramaPreviewFallback");
            preview.layer = DioramaLayer;
            preview.transform.SetParent(actor.transform, false);

            // Stylized silhouette placeholder used only when no runtime actor prefab is available.
            AddPart(preview.transform, "LegLeft", cube, heroMaterial, new Vector3(-0.12f, 0.38f, 0f), new Vector3(0.16f, 0.74f, 0.18f));
            AddPart(preview.transform, "LegRight", cube, heroMaterial, new Vector3(0.12f, 0.38f, 0f), new Vector3(0.16f, 0.74f, 0.18f));
            AddPart(preview.transform, "Torso", cube, heroMaterial, new Vector3(0f, 1.04f, 0f), new Vector3(0.50f, 0.60f, 0.28f));
            AddPart(preview.transform, "ChestPlate", cube, heroMaterial, new Vector3(0f, 1.19f, 0.01f), new Vector3(0.56f, 0.22f, 0.33f));
            AddPart(preview.transform, "ShoulderLeft", cube, heroMaterial, new Vector3(-0.36f, 1.24f, 0f), new Vector3(0.22f, 0.20f, 0.30f));
            AddPart(preview.transform, "ShoulderRight", cube, heroMaterial, new Vector3(0.36f, 1.24f, 0f), new Vector3(0.22f, 0.20f, 0.30f));
            AddPart(preview.transform, "ArmLeft", cube, heroMaterial, new Vector3(-0.37f, 0.98f, 0.04f), new Vector3(0.14f, 0.48f, 0.16f));
            AddPart(preview.transform, "ArmRight", cube, heroMaterial, new Vector3(0.37f, 0.98f, 0.04f), new Vector3(0.14f, 0.48f, 0.16f));
            if (sphere != null)
            {
                AddPart(preview.transform, "Head", sphere, heroMaterial, new Vector3(0f, 1.53f, 0f), new Vector3(0.27f, 0.30f, 0.27f));
            }
            else
            {
                AddPart(preview.transform, "Head", cube, heroMaterial, new Vector3(0f, 1.53f, 0f), new Vector3(0.26f, 0.30f, 0.26f));
            }
            AddPart(preview.transform, "Visor", cube, heroMaterial, new Vector3(0f, 1.56f, 0.13f), new Vector3(0.18f, 0.055f, 0.03f));
            AddPart(preview.transform, "Weapon", cube, weaponMaterial, new Vector3(0.38f, 1.00f, 0.30f), new Vector3(0.10f, 0.14f, 0.78f));
            return actor;
        }

        private void AddPart(
            Transform parent,
            string name,
            Mesh mesh,
            Material material,
            Vector3 localPosition,
            Vector3 localScale)
        {
            GameObject part = CreateMeshObject(parent, name, mesh, material, localPosition, localScale, Vector3.zero);
            if (part != null)
            {
                PrepareSingleRenderer(part, false);
            }
        }

        private void Update()
        {
            if (Actor == null)
            {
                return;
            }
            _clock += Mathf.Max(Time.deltaTime, 0f);
            float yaw = ACTOR_BASE_YAW + Mathf.Sin(_clock * ROTATION_SPEED) * ROTATION_AMPLITUDE;
            Actor.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            if (_ringMaterial != null && _ringMaterial.HasProperty("_EmissionColor"))
            {
                float energy = 1.15f + 0.20f * (0.5f + 0.5f * Mathf.Sin(_clock * RING_PULSE_SPEED));
                _ringMaterial.SetColor("_EmissionColor", _ringAccent * energy);
            }
        }

        private static int GetLevel(Dictionary<string, int> levels, string key)
        {
            if (levels == null || key == null)
            {
                return 0;
            }
            int value;
            return levels.TryGetValue(key, out value) ? value : 0;
        }

        private static GameObject LoadModelPrefab(string resourcesPath, string editorPath)
        {
            GameObject prefab = null;
            if (!string.IsNullOrEmpty(resourcesPath))
            {
                prefab = Resources.Load<GameObject>(resourcesPath);
                if (prefab == null)
                {
                    prefab = Resources.Load<GameObject>("DeadlineZero/" + resourcesPath);
                }
            }
#if UNITY_EDITOR
            if (prefab == null && !string.IsNullOrEmpty(editorPath))
            {
                prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(editorPath);
            }
#endif
            return prefab;
        }

        private static Shader FindLitShader()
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
            return shader;
        }

        private static Material GetLitMaterial(string key, Color baseColor, Color emission, float emissionIntensity)
        {
            Material cached;
            if (MaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = FindLitShader();
            if (shader == null)
            {
                return null;
            }
            Material material = new Material(shader);
            material.name = "DZShared_" + key;
            material.hideFlags = HideFlags.HideAndDontSave;
            SetBaseColor(material, baseColor);
            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", 0.15f);
            }
            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", 0.45f);
            }
            if (material.HasProperty("_Glossiness"))
            {
                material.SetFloat("_Glossiness", 0.45f);
            }
            if (emissionIntensity > 0f && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(
                    emission.r * emissionIntensity,
                    emission.g * emissionIntensity,
                    emission.b * emissionIntensity,
                    1f));
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            MaterialCache[key] = material;
            return material;
        }

        private static Material GetUnlitMaterial(string key, Color color)
        {
            Material cached;
            if (MaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                return cached;
            }
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            if (shader == null)
            {
                return GetLitMaterial(key, color, Color.black, 0f);
            }
            Material material = new Material(shader);
            material.name = "DZShared_" + key;
            material.hideFlags = HideFlags.HideAndDontSave;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
            material.color = color;
            MaterialCache[key] = material;
            return material;
        }

        private static void SetBaseColor(Material material, Color color)
        {
            if (material == null)
            {
                return;
            }
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
        }

        private static void TintIfUnassigned(GameObject root, Material material)
        {
            if (root == null || material == null)
            {
                return;
            }
            MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                MeshRenderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }
                if (renderer.sharedMaterial == null)
                {
                    renderer.sharedMaterial = material;
                }
            }
        }

        private void PrepareVisual(GameObject root, bool hideShadows)
        {
            if (root == null)
            {
                return;
            }
            SetLayerRecursively(root, DioramaLayer);
            if (!hideShadows)
            {
                return;
            }
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].shadowCastingMode = ShadowCastingMode.Off;
                    renderers[i].receiveShadows = false;
                }
            }
        }

        private static void PrepareSingleRenderer(GameObject root, bool shadowsOff)
        {
            if (root == null)
            {
                return;
            }
            MeshRenderer renderer = root.GetComponent<MeshRenderer>();
            if (renderer != null && shadowsOff)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            if (root == null)
            {
                return;
            }
            root.layer = layer;
            Transform transform = root.transform;
            for (int i = 0; i < transform.childCount; i++)
            {
                SetLayerRecursively(transform.GetChild(i).gameObject, layer);
            }
        }

        private static GameObject CreateMeshObject(
            Transform parent,
            string name,
            Mesh mesh,
            Material material,
            Vector3 localPosition,
            Vector3 localScale,
            Vector3 localEuler)
        {
            if (mesh == null || material == null)
            {
                return null;
            }
            GameObject go = new GameObject(name);
            go.layer = DioramaLayer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            go.transform.localEulerAngles = localEuler;
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }

        private static Mesh GetBuiltinMesh(string resourceName)
        {
            Mesh cached;
            if (BuiltinMeshCache.TryGetValue(resourceName, out cached) && cached != null)
            {
                return cached;
            }
            try
            {
                cached = Resources.GetBuiltinResource<Mesh>(resourceName);
            }
            catch (Exception)
            {
                cached = null;
            }
            if (cached != null)
            {
                BuiltinMeshCache[resourceName] = cached;
            }
            return cached;
        }

        private static Mesh GetTorusMesh()
        {
            if (_torusMesh != null)
            {
                return _torusMesh;
            }
            const int rings = 36;
            const int ringSegments = 8;
            const float innerRadius = 0.735f;
            const float outerRadius = 0.775f;
            float major = (innerRadius + outerRadius) * 0.5f;
            float tube = (outerRadius - innerRadius) * 0.5f;
            Vector3[] vertices = new Vector3[rings * ringSegments];
            Vector3[] normals = new Vector3[rings * ringSegments];
            Vector2[] uvs = new Vector2[rings * ringSegments];
            int[] triangles = new int[rings * ringSegments * 6];
            for (int i = 0; i < rings; i++)
            {
                float u = (float)i / rings * Mathf.PI * 2f;
                float cosU = Mathf.Cos(u);
                float sinU = Mathf.Sin(u);
                for (int j = 0; j < ringSegments; j++)
                {
                    float v = (float)j / ringSegments * Mathf.PI * 2f;
                    float cosV = Mathf.Cos(v);
                    float sinV = Mathf.Sin(v);
                    float radius = major + tube * cosV;
                    int index = i * ringSegments + j;
                    vertices[index] = new Vector3(radius * cosU, tube * sinV, radius * sinU);
                    normals[index] = new Vector3(cosV * cosU, sinV, cosV * sinU).normalized;
                    uvs[index] = new Vector2((float)i / rings, (float)j / ringSegments);
                }
            }
            int t = 0;
            for (int i = 0; i < rings; i++)
            {
                int nextI = (i + 1) % rings;
                for (int j = 0; j < ringSegments; j++)
                {
                    int nextJ = (j + 1) % ringSegments;
                    int a = i * ringSegments + j;
                    int b = nextI * ringSegments + j;
                    int c = nextI * ringSegments + nextJ;
                    int d = i * ringSegments + nextJ;
                    triangles[t++] = a;
                    triangles[t++] = b;
                    triangles[t++] = c;
                    triangles[t++] = a;
                    triangles[t++] = c;
                    triangles[t++] = d;
                }
            }
            Mesh mesh = new Mesh();
            mesh.name = "DioramaAccentRingMesh";
            mesh.hideFlags = HideFlags.HideAndDontSave;
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            _torusMesh = mesh;
            return mesh;
        }

        private void OnDestroy()
        {
            if (DioramaCamera != null && DioramaCamera.targetTexture == RenderTexture)
            {
                DioramaCamera.targetTexture = null;
            }
            if (RenderTexture != null)
            {
                RenderTexture.Release();
                if (Application.isPlaying)
                {
                    Destroy(RenderTexture);
                }
                else
                {
                    DestroyImmediate(RenderTexture);
                }
                RenderTexture = null;
            }
            if (_ambientOverridden)
            {
                RenderSettings.ambientMode = _previousAmbientMode;
                RenderSettings.ambientLight = _previousAmbientLight;
                RenderSettings.ambientIntensity = _previousAmbientIntensity;
                _ambientOverridden = false;
            }
        }
    }
}
