using System.Collections.Generic;
using DeadlineZero.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// Port of the world build methods in godot/scripts/Main.gd:
    /// _build_world, _build_floor_service_grates, _build_decontamination_reactors,
    /// _build_reinforced_utility_details, _build_sector_landmarks, _build_production_dressing,
    /// _build_authored_floor_decals, _build_authored_barrier_clusters,
    /// _build_authored_world_dressing, _build_light_pool_decals and _build_ambient_motes.
    /// Deterministic layout, 72x72 floor plane at origin, 34 m arena half extent, all
    /// authored props instantiated through DzAssetLibrary (shared materials).
    /// </summary>
    public sealed class ArenaBuilder : MonoBehaviour
    {
        public const float FloorSize = 72.0f;
        public const float Bounds = 34.0f;
        public const float ArenaHalfExtent = 34.0f;
        public const float FloorAccentEnergy = 0.20f;
        public const float LandmarkRingRadius = 25.0f;

        public string StageId { get; private set; }
        public SectorTheme Theme { get; private set; }
        public LightingDirector Lighting { get; private set; }
        public PostGradeController PostGrade { get; private set; }
        public WeatherController Weather { get; private set; }
        public GameObject Floor { get; private set; }
        public Material FloorMaterial { get; private set; }

        public int PropCount { get; private set; }
        public int LandmarkCount { get; private set; }
        public int ReactorCount { get; private set; }
        public int GrateCount { get; private set; }
        public int UtilityCount { get; private set; }
        public int DressingCount { get; private set; }
        public int BarrierCount { get; private set; }
        public int DecalCount { get; private set; }
        public int LightPoolCount { get; private set; }
        public int CrackCount { get; private set; }
        public int StageSignatureCount { get; private set; }

        private static Mesh _floorMesh;
        private static Mesh _unitXzQuad;

        /// <summary>Creates an arena root, adds this component and builds the stage.</summary>
        public static ArenaBuilder Build(string stageId, Transform parent = null)
        {
            string id = VisualTheme.HasTheme(stageId) ? stageId : VisualTheme.StageIds[0];
            GameObject root = new GameObject("Arena_" + id);
            if (parent != null)
            {
                root.transform.SetParent(parent, false);
            }
            ArenaBuilder builder = root.AddComponent<ArenaBuilder>();
            builder.BuildStage(id);
            return builder;
        }

        public void BuildStage(string stageId)
        {
            StageId = VisualTheme.HasTheme(stageId) ? stageId : VisualTheme.StageIds[0];
            Theme = VisualTheme.Theme(StageId);

            Lighting = GetComponent<LightingDirector>();
            if (Lighting == null)
            {
                Lighting = gameObject.AddComponent<LightingDirector>();
            }
            Lighting.Build(Theme);

            PostGrade = GetComponent<PostGradeController>();
            if (PostGrade == null)
            {
                PostGrade = gameObject.AddComponent<PostGradeController>();
            }
            PostGrade.Configure(Theme);

            BuildFloor();
            BuildFloorServiceGrates();
            BuildDecontaminationReactors();
            BuildReinforcedUtilityDetails();
            BuildSectorLandmarks();
            BuildProductionDressing();
            BuildAuthoredFloorDecals();
            BuildAuthoredBarrierClusters();
            BuildAuthoredWorldDressing();
            BuildStageSignatureDressing();
            BuildLightPoolDecals();
            BuildAmbientMotes();
        }

        // ------------------------------------------------------------------
        // Stage signature set-dressing (v15): deterministic per-sector clusters
        // outside the central 9 m lane, built from existing authored factories.
        // ------------------------------------------------------------------
        public const float SignatureLaneRadius = 9.0f;

        private static readonly Vector2[] SignatureAnchors =
        {
            new Vector2(-18.5f, -13.5f),
            new Vector2(18.5f, 13.5f),
            new Vector2(-19.0f, 14.5f),
            new Vector2(19.0f, -14.5f),
            new Vector2(0.0f, -18.5f),
            new Vector2(0.0f, 18.5f),
            new Vector2(-14.5f, -17.5f),
            new Vector2(14.5f, 17.5f)
        };

        public void BuildStageSignatureDressing()
        {
            switch (StageId)
            {
                case "cinder_foundry":
                    BuildCinderFoundrySignature();
                    break;
                case "reactor_core":
                    BuildReactorCoreSignature();
                    break;
                case "drowned_relay":
                    BuildDrownedRelaySignature();
                    break;
                default:
                    BuildQuarantineYardSignature();
                    break;
            }
        }

        private void BuildQuarantineYardSignature()
        {
            for (int i = 0; i < SignatureAnchors.Length; i++)
            {
                float yaw = ((i * 17) % 30) - 15f;
                PlaceSignature(DzAssetLibrary.IndustrialCrate(), "crate", i, Vector2.zero, yaw, Vector3.one * (0.95f + (i % 3) * 0.05f));
                PlaceSignature(DzAssetLibrary.TrafficCone(), "cone", i, new Vector2(1.35f, 0f), 0f, Vector3.one);
                if (i < 4)
                {
                    PlaceSignature(DzAssetLibrary.Barrier(), "barrier", i, new Vector2(0f, -1.25f), 0.05f * Mathf.Rad2Deg, Vector3.one * 0.24f);
                }
            }
        }

        private void BuildCinderFoundrySignature()
        {
            for (int i = 0; i < SignatureAnchors.Length; i++)
            {
                if (i % 2 == 0)
                {
                    PlaceSignature(DzAssetLibrary.IndustrialPipeRack(), "piperack", i, Vector2.zero, 0f, Vector3.one);
                    PlaceSignature(DzAssetLibrary.IndustrialCrate(), "crate", i, new Vector2(0f, -1.35f), 0f, Vector3.one * 0.9f);
                }
                else
                {
                    PlaceSignature(DzAssetLibrary.Barrel(), "barrel", i, new Vector2(-0.55f, 0f), 0f, Vector3.one * 0.9f);
                    PlaceSignature(DzAssetLibrary.Barrel(), "barrel", i, new Vector2(0.55f, 0f), 0f, Vector3.one * 0.9f);
                }
            }
        }

        private void BuildReactorCoreSignature()
        {
            for (int i = 0; i < SignatureAnchors.Length; i++)
            {
                if (i % 2 == 0)
                {
                    PlaceSignature(DzAssetLibrary.IndustrialServicePillar(), "pillar", i, Vector2.zero, 0f, Vector3.one);
                    PlaceSignature(DzAssetLibrary.IndustrialJunctionBox(), "junction", i, new Vector2(1.15f, 0f), 0f, Vector3.one);
                }
                else
                {
                    GameObject hatch = PlaceSignature(DzAssetLibrary.IndustrialFloorHatch(), "hatch", i, Vector2.zero, 45f, Vector3.one);
                    if (hatch != null)
                    {
                        hatch.transform.localPosition += new Vector3(0f, 0.012f, 0f);
                    }
                    PlaceSignature(DzAssetLibrary.IndustrialHazardBollard(), "bollard", i, new Vector2(-1.1f, 0f), 0f, Vector3.one);
                    PlaceSignature(DzAssetLibrary.IndustrialHazardBollard(), "bollard", i, new Vector2(1.1f, 0f), 0f, Vector3.one);
                }
            }
        }

        private void BuildDrownedRelaySignature()
        {
            for (int i = 0; i < SignatureAnchors.Length; i++)
            {
                if (i < 4)
                {
                    float yaw = ((i * 23) % 40) - 20f;
                    PlaceSignature(DzAssetLibrary.IndustrialCrate(), "crate", i, Vector2.zero, yaw, Vector3.one * 0.95f);
                    PlaceSignature(DzAssetLibrary.Pallet(), "pallet", i, new Vector2(1.05f, 0f), 0f, Vector3.one * 0.85f);
                }
                else
                {
                    PlaceSignature(DzAssetLibrary.IndustrialBulkhead(), "bulkhead", i, new Vector2(0f, 1.45f), 0f, Vector3.one * 0.95f);
                    PlaceSignature(DzAssetLibrary.TrashBag(), "trash", i, new Vector2(-0.55f, 0f), 0f, Vector3.one * 0.8f);
                    PlaceSignature(DzAssetLibrary.TrashBag(), "trash", i, new Vector2(0.55f, 0f), 0f, Vector3.one * 0.8f);
                }
            }
        }

        private GameObject PlaceSignature(GameObject prop, string kind, int anchorIndex, Vector2 tangentOffset, float yawDeg, Vector3 scale)
        {
            if (prop == null)
            {
                return null;
            }
            Vector2 anchor = SignatureAnchors[anchorIndex];
            Vector2 radial = anchor.sqrMagnitude > 0.0001f ? anchor.normalized : Vector2.up;
            Vector2 tangent = new Vector2(-radial.y, radial.x);
            Vector3 position = new Vector3(
                anchor.x + tangent.x * tangentOffset.x + radial.x * tangentOffset.y,
                0f,
                anchor.y + tangent.y * tangentOffset.x + radial.y * tangentOffset.y);
            float anchorYaw = Mathf.Atan2(anchor.x, anchor.y) * Mathf.Rad2Deg;
            string propName = "Signature_" + StageId + "_" + kind + "_" + StageSignatureCount.ToString("00");
            Place(prop, propName, position, (anchorYaw + yawDeg) * Mathf.Deg2Rad, scale);
            StageSignatureCount++;
            DressingCount++;
            return prop;
        }

        // ------------------------------------------------------------------
        // Floor
        // ------------------------------------------------------------------
        public void BuildFloor()
        {
            GameObject floor = new GameObject("QuarantineFloor");
            floor.transform.SetParent(transform, false);
            floor.transform.localPosition = Vector3.zero;
            MeshFilter filter = floor.AddComponent<MeshFilter>();
            filter.sharedMesh = FloorMesh();
            MeshRenderer renderer = floor.AddComponent<MeshRenderer>();
            FloorMaterial = CreateFloorMaterial(Theme);
            renderer.sharedMaterial = FloorMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            Floor = floor;
        }

        private static Mesh FloorMesh()
        {
            if (_floorMesh != null)
            {
                return _floorMesh;
            }
            float half = FloorSize * 0.5f;
            Mesh mesh = new Mesh();
            mesh.name = "DZ_ArenaFloor72";
            mesh.vertices = new[]
            {
                new Vector3(-half, 0f, -half),
                new Vector3(-half, 0f, half),
                new Vector3(half, 0f, half),
                new Vector3(half, 0f, -half)
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0f)
            };
            mesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            mesh.tangents = new[]
            {
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f)
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            _floorMesh = mesh;
            return _floorMesh;
        }

        private static Mesh UnitXzQuad()
        {
            if (_unitXzQuad != null)
            {
                return _unitXzQuad;
            }
            Mesh mesh = new Mesh();
            mesh.name = "DZ_UnitXZQuad";
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, 0f, -0.5f),
                new Vector3(-0.5f, 0f, 0.5f),
                new Vector3(0.5f, 0f, 0.5f),
                new Vector3(0.5f, 0f, -0.5f)
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0f)
            };
            mesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            mesh.tangents = new[]
            {
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f),
                new Vector4(1f, 0f, 0f, -1f)
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            _unitXzQuad = mesh;
            return _unitXzQuad;
        }

        private Material CreateFloorMaterial(SectorTheme theme)
        {
            Shader shader = DzAssetLibrary.GetShader(DzAssetLibrary.FloorShaderName);
            Material material;
            if (shader != null)
            {
                material = new Material(shader);
                material.name = "DZ_Floor_" + StageId;
                material.SetTexture("_AsphaltAlbedo", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenDiff("asphalt_04", "2k")));
                material.SetTexture("_AsphaltNormal", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenNormal("asphalt_04", "2k")));
                material.SetTexture("_AsphaltArm", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenArm("asphalt_04", "2k")));
                material.SetTexture("_ConcreteAlbedo", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenDiff("concrete_tiles_02", "2k")));
                material.SetTexture("_ConcreteNormal", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenNormal("concrete_tiles_02", "2k")));
                material.SetTexture("_ConcreteArm", DzAssetLibrary.LoadTexture(DzAssetLibrary.PolyhavenArm("concrete_tiles_02", "2k")));
                material.SetFloat("_AsphaltRepeat", 14.0f);
                material.SetFloat("_ConcreteRepeat", 8.0f);
                material.SetColor("_CenterTint", theme.FloorCenter);
                material.SetColor("_PerimeterTint", theme.FloorPerimeter);
                material.SetColor("_HazardColor", theme.Hazard);
                material.SetFloat("_PuddleAmount", theme.PuddleAmount);
                material.SetFloat("_Wetness", theme.Wetness);
                material.SetFloat("_AccentEnergy", FloorAccentEnergy);
            }
            else
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.name = "DZ_FloorFallback_" + StageId;
                material.SetColor("_BaseColor", theme.FloorCenter);
                material.SetFloat("_Smoothness", 1f - 0.55f);
            }
            return material;
        }

        // ------------------------------------------------------------------
        // Floor service grates
        // ------------------------------------------------------------------
        public void BuildFloorServiceGrates()
        {
            Vector3[] positions =
            {
                new Vector3(-10.8f, 0.012f, -8.1f),
                new Vector3(10.7f, 0.012f, -8.0f),
                new Vector3(-10.6f, 0.012f, 8.2f),
                new Vector3(10.9f, 0.012f, 8.0f)
            };
            float[] rotations = { 0.18f, -0.16f, -0.20f, 0.15f };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject grate = DzAssetLibrary.IndustrialFloorGrate();
                if (grate == null)
                {
                    continue;
                }
                Place(grate, "ServiceGrate_" + i.ToString("00"), positions[i], rotations[i], new Vector3(1.04f, 1.0f, 0.82f));
                GrateCount++;
            }
        }

        // ------------------------------------------------------------------
        // Decontamination reactors
        // ------------------------------------------------------------------
        public void BuildDecontaminationReactors()
        {
            Vector3[] positions =
            {
                new Vector3(-13.8f, 0f, 2.1f),
                new Vector3(13.8f, 0f, -2.1f),
                new Vector3(-9.2f, 0f, -12.5f),
                new Vector3(9.2f, 0f, 12.5f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject reactor = DzAssetLibrary.IndustrialFiltrationReactor();
                if (reactor == null)
                {
                    continue;
                }
                float yaw = Mathf.Atan2(positions[i].x, positions[i].z);
                Place(reactor, "DecontaminationReactor_" + i.ToString("00"), positions[i], yaw, Vector3.one);
                Renderer[] renderers = reactor.GetComponentsInChildren<Renderer>(true);
                for (int r = 0; r < renderers.Length; r++)
                {
                    renderers[r].shadowCastingMode = ShadowCastingMode.Off;
                }
                ReactorCount++;
                UtilityCount++;
            }
        }

        // ------------------------------------------------------------------
        // Reinforced utility details (16 authored fixtures)
        // ------------------------------------------------------------------
        public void BuildReinforcedUtilityDetails()
        {
            string[] kinds =
            {
                "cabinet", "cabinet", "light", "light", "vent", "vent", "junction", "junction",
                "bollard", "bollard", "bollard", "bollard", "hatch", "hatch", "hatch", "hatch"
            };
            Vector3[] positions =
            {
                new Vector3(-13.2f, 0.0f, -4.8f), new Vector3(13.1f, 0.0f, 5.0f),
                new Vector3(-13.2f, 1.79f, -4.8f), new Vector3(13.1f, 1.79f, 5.0f),
                new Vector3(-12.3f, 0.0f, 8.8f), new Vector3(12.4f, 0.0f, -8.6f),
                new Vector3(-11.9f, 0.0f, -8.7f), new Vector3(11.7f, 0.0f, 8.4f),
                new Vector3(-11.3f, 0.0f, -3.6f), new Vector3(11.2f, 0.0f, 3.6f),
                new Vector3(-7.5f, 0.0f, 10.6f), new Vector3(7.6f, 0.0f, -10.5f),
                new Vector3(-5.8f, 0.012f, -8.8f), new Vector3(5.7f, 0.012f, 8.7f),
                new Vector3(-5.8f, 0.012f, 8.6f), new Vector3(5.8f, 0.012f, -8.6f)
            };
            float[] yaws =
            {
                0.15f, -0.24f, 0.15f, -0.24f, -0.45f, 0.42f, 0.34f, -0.31f,
                0.12f, -0.18f, 0.22f, -0.28f, 0.18f, -0.14f, 0.41f, -0.38f
            };
            for (int i = 0; i < kinds.Length && i < positions.Length; i++)
            {
                string kind = kinds[i];
                GameObject detail = CreateUtilityProp(kind);
                if (detail == null)
                {
                    continue;
                }
                Place(detail, "AuthoredUtility_" + kind + "_" + i.ToString("00"), positions[i], yaws[i], Vector3.one);
                Renderer[] renderers = detail.GetComponentsInChildren<Renderer>(true);
                for (int r = 0; r < renderers.Length; r++)
                {
                    renderers[r].shadowCastingMode = (kind == "cabinet" && renderers[r].name == "CabinetBody")
                        ? ShadowCastingMode.On
                        : ShadowCastingMode.Off;
                }
                UtilityCount++;
            }
        }

        private static GameObject CreateUtilityProp(string kind)
        {
            switch (kind)
            {
                case "cabinet":
                    return DzAssetLibrary.IndustrialUtilityCabinet();
                case "vent":
                    return DzAssetLibrary.IndustrialWallVent();
                case "hatch":
                    return DzAssetLibrary.IndustrialFloorHatch();
                case "bollard":
                    return DzAssetLibrary.IndustrialHazardBollard();
                case "junction":
                    return DzAssetLibrary.IndustrialJunctionBox();
                case "light":
                    return DzAssetLibrary.IndustrialEmergencyLightBar();
                default:
                    return null;
            }
        }

        // ------------------------------------------------------------------
        // Sector landmarks (four flanking authored landmarks per stage)
        // ------------------------------------------------------------------
        public void BuildSectorLandmarks()
        {
            if (!VisualTheme.HasTheme(StageId))
            {
                return;
            }
            Vector3[] flankPositions =
            {
                new Vector3(-7.2f, 0f, -3.6f),
                new Vector3(7.2f, 0f, -3.6f),
                new Vector3(-6.1f, 0f, 4.0f),
                new Vector3(6.1f, 0f, 4.0f)
            };
            string baseName;
            switch (StageId)
            {
                case "cinder_foundry":
                    baseName = "CinderFurnaceStack";
                    break;
                case "reactor_core":
                    baseName = "ReactorCoolantSpire";
                    break;
                case "drowned_relay":
                    baseName = "TideRelayTower";
                    break;
                default:
                    baseName = "QuarantineCheckpoint";
                    break;
            }
            List<Renderer> glowRenderers = new List<Renderer>();
            for (int i = 0; i < flankPositions.Length; i++)
            {
                Vector3 pos = flankPositions[i];
                GameObject landmark = DzAssetLibrary.Landmark(StageId);
                if (landmark == null)
                {
                    continue;
                }
                float yaw = Mathf.Atan2(pos.x, pos.z);
                Place(landmark, baseName + "_" + i.ToString("00"), pos, yaw, Vector3.one);
                List<Renderer> glows = DzAssetLibrary.CollectGlowRenderers(landmark);
                for (int g = 0; g < glows.Count; g++)
                {
                    if (!glowRenderers.Contains(glows[g]))
                    {
                        glowRenderers.Add(glows[g]);
                    }
                }
                LandmarkCount++;
            }
            if (Lighting != null)
            {
                Lighting.RegisterLandmarkGlows(glowRenderers);
            }
        }

        // ------------------------------------------------------------------
        // Production arena dressing
        // ------------------------------------------------------------------
        public void BuildProductionDressing()
        {
            Vector3[] plateSpots =
            {
                new Vector3(-10.0f, 0.012f, -4.8f), new Vector3(-6.2f, 0.012f, -8.8f),
                new Vector3(6.4f, 0.012f, -8.5f), new Vector3(10.2f, 0.012f, -4.4f),
                new Vector3(-10.4f, 0.012f, 4.7f), new Vector3(-6.0f, 0.012f, 8.7f),
                new Vector3(6.2f, 0.012f, 8.9f), new Vector3(10.5f, 0.012f, 4.5f)
            };
            for (int i = 0; i < plateSpots.Length; i++)
            {
                GameObject plate = DzAssetLibrary.ArenaFloorPlate();
                if (plate == null)
                {
                    continue;
                }
                float yaw = Mathf.Deg2Rad * ((i * 23) % 35 - 17);
                Place(plate, "FloorPlate_" + i.ToString("00"), plateSpots[i], yaw, Vector3.one);
                DressingCount++;
            }

            Vector3[] trenchPos =
            {
                new Vector3(-10.8f, 0.010f, -8.1f),
                new Vector3(10.7f, 0.010f, -8.0f),
                new Vector3(-10.6f, 0.010f, 8.2f),
                new Vector3(10.9f, 0.010f, 8.0f)
            };
            float[] trenchRot = { 0.18f, -0.16f, -0.20f, 0.15f };
            for (int i = 0; i < trenchPos.Length; i++)
            {
                GameObject trench = DzAssetLibrary.ArenaCableTrench();
                if (trench == null)
                {
                    continue;
                }
                Place(trench, "CableTrench_" + i.ToString("00"), trenchPos[i], trenchRot[i], new Vector3(1.18f, 1.0f, 1.12f));
                DressingCount++;
            }

            Vector3[] pylonSpots =
            {
                new Vector3(-12.2f, 0f, -3.9f), new Vector3(12.3f, 0f, 4.0f),
                new Vector3(-4.0f, 0f, 12.1f), new Vector3(4.1f, 0f, -12.0f),
                new Vector3(-11.0f, 0f, 8.6f), new Vector3(11.1f, 0f, -8.5f)
            };
            for (int i = 0; i < pylonSpots.Length; i++)
            {
                GameObject pylon = DzAssetLibrary.ArenaServicePylon();
                if (pylon == null)
                {
                    continue;
                }
                float yaw = Mathf.Deg2Rad * ((i * 41 + 9) % 90 - 45);
                Place(pylon, "ServicePylon_" + i.ToString("00"), pylonSpots[i], yaw, Vector3.one);
                DressingCount++;
            }

            for (int i = 0; i < 2; i++)
            {
                GameObject gantry = DzAssetLibrary.ArenaOverheadGantry();
                if (gantry == null)
                {
                    continue;
                }
                Vector3 position = new Vector3(0f, 0f, i == 0 ? -13.6f : 13.6f);
                float yaw = i == 0 ? 0f : Mathf.PI;
                Place(gantry, "OverheadGantry_" + i.ToString("00"), position, yaw, Vector3.one);
                DressingCount++;
            }

            // Perimeter bulkhead ring: 12 modular wall sections facing inward.
            for (int i = 0; i < 12; i++)
            {
                float angle = Mathf.PI * 2f * i / 12f;
                GameObject wall = DzAssetLibrary.ArenaBulkheadWall();
                if (wall == null)
                {
                    continue;
                }
                Vector3 position = new Vector3(Mathf.Cos(angle) * LandmarkRingRadius, 0f, Mathf.Sin(angle) * LandmarkRingRadius);
                float yaw = -angle + Mathf.PI * 0.5f;
                Place(wall, "PerimeterBulkhead_" + i.ToString("00"), position, yaw, new Vector3(2.6f, 2.0f, 1.0f));
                DressingCount++;
            }
        }

        // ------------------------------------------------------------------
        // Authored floor decals
        // ------------------------------------------------------------------
        public void BuildAuthoredFloorDecals()
        {
            Dictionary<string, Material> materials = new Dictionary<string, Material>
            {
                { "crack", DzAssetLibrary.DecalMaterial("crack", 0.64f, 0.96f) },
                { "scorch", DzAssetLibrary.DecalMaterial("scorch", 0.52f, 0.92f) },
                { "blood", DzAssetLibrary.DecalMaterial("blood", 0.46f, 0.76f) }
            };
            string[] kinds =
            {
                "crack", "crack", "crack", "crack", "crack",
                "scorch", "scorch", "scorch", "scorch",
                "blood", "blood", "blood"
            };
            Vector3[] positions =
            {
                new Vector3(-4.6f, 0.028f, -2.8f), new Vector3(5.7f, 0.029f, 4.9f),
                new Vector3(-10.4f, 0.030f, 6.0f), new Vector3(11.2f, 0.031f, -5.8f),
                new Vector3(1.8f, 0.032f, 10.8f), new Vector3(-6.7f, 0.033f, 4.4f),
                new Vector3(7.2f, 0.034f, -3.8f), new Vector3(-12.0f, 0.035f, -9.0f),
                new Vector3(10.0f, 0.036f, 10.0f), new Vector3(-3.4f, 0.037f, 5.8f),
                new Vector3(4.6f, 0.038f, -8.0f), new Vector3(8.6f, 0.039f, 6.5f)
            };
            Vector2[] sizes =
            {
                new Vector2(2.45f, 2.05f), new Vector2(2.25f, 1.90f), new Vector2(2.70f, 2.20f),
                new Vector2(2.35f, 1.95f), new Vector2(2.10f, 1.75f), new Vector2(2.10f, 1.75f),
                new Vector2(1.85f, 1.55f), new Vector2(2.25f, 1.90f), new Vector2(2.00f, 1.70f),
                new Vector2(1.65f, 1.35f), new Vector2(1.45f, 1.20f), new Vector2(1.75f, 1.42f)
            };
            float[] yaws =
            {
                17f, -28f, 63f, 101f, -73f, 34f, -12f, 82f, -52f, 22f, -41f, 116f
            };
            for (int i = 0; i < kinds.Length; i++)
            {
                Material material;
                if (!materials.TryGetValue(kinds[i], out material) || material == null)
                {
                    continue;
                }
                GameObject decal = new GameObject("AuthoredFloorDecal_" + i.ToString("00") + "_" + kinds[i]);
                decal.transform.SetParent(transform, false);
                MeshFilter filter = decal.AddComponent<MeshFilter>();
                filter.sharedMesh = UnitXzQuad();
                MeshRenderer renderer = decal.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                decal.transform.localPosition = positions[i];
                decal.transform.localRotation = Quaternion.Euler(0f, yaws[i], 0f);
                decal.transform.localScale = new Vector3(sizes[i].x, 1f, sizes[i].y);
                DecalCount++;
            }
        }

        // ------------------------------------------------------------------
        // Authored barrier clusters
        // ------------------------------------------------------------------
        public void BuildAuthoredBarrierClusters()
        {
            Vector3[] centers =
            {
                new Vector3(-29.2f, 0f, -20.4f),
                new Vector3(28.9f, 0f, -20.0f),
                new Vector3(-28.6f, 0f, 20.6f),
                new Vector3(29.3f, 0f, 20.2f)
            };
            float[] rotations = { 0.18f, -0.28f, 0.72f, -0.66f };
            for (int clusterIndex = 0; clusterIndex < centers.Length; clusterIndex++)
            {
                Vector3 center = centers[clusterIndex];
                float baseRotation = rotations[clusterIndex];
                for (int itemIndex = 0; itemIndex < 4; itemIndex++)
                {
                    GameObject barrier = DzAssetLibrary.Barrier();
                    if (barrier == null)
                    {
                        continue;
                    }
                    float lateral = (itemIndex - 1.5f) * 1.28f;
                    Vector3 position = center + new Vector3(lateral, 0f, Mathf.Sin(itemIndex * 1.7f) * 0.28f);
                    float yaw = baseRotation + (itemIndex % 2 == 0 ? 0.08f : -0.08f);
                    float scale = 0.22f + (itemIndex % 3) * 0.018f;
                    Place(barrier, "AuthoredBarrier_" + clusterIndex + "_" + itemIndex, position, yaw, Vector3.one * scale);
                    BarrierCount++;
                }
            }
        }

        // ------------------------------------------------------------------
        // Authored world dressing + street cracks
        // ------------------------------------------------------------------
        public void BuildAuthoredWorldDressing()
        {
            Vector3[] placements =
            {
                new Vector3(-12.8f, 0f, -6.6f), new Vector3(-12.2f, 0f, 6.4f),
                new Vector3(12.9f, 0f, 6.8f), new Vector3(12.4f, 0f, -6.2f),
                new Vector3(-7.2f, 0f, -12.2f), new Vector3(7.4f, 0f, 12.4f),
                new Vector3(-6.8f, 0f, 12.8f), new Vector3(7.0f, 0f, -12.5f),
                new Vector3(-20.5f, 0f, -5.5f), new Vector3(-18.5f, 0f, 5.0f),
                new Vector3(20.5f, 0f, 5.5f), new Vector3(18.2f, 0f, -5.4f),
                new Vector3(-9.5f, 0f, -16.0f), new Vector3(9.2f, 0f, 16.0f),
                new Vector3(-6.5f, 0f, 15.0f), new Vector3(6.8f, 0f, -15.2f),
                new Vector3(-22.5f, 0f, 11.5f), new Vector3(22.0f, 0f, -11.2f),
                // Midfield service debris, keeping the ~8.8 m central lane clear.
                new Vector3(-8.9f, 0f, -3.0f), new Vector3(8.9f, 0f, 3.0f),
                new Vector3(-3.1f, 0f, 8.9f), new Vector3(3.0f, 0f, -8.9f),
                new Vector3(-7.1f, 0f, 5.8f), new Vector3(7.0f, 0f, -5.9f),
                new Vector3(-5.9f, 0f, -7.0f), new Vector3(5.8f, 0f, 7.1f)
            };
            for (int i = 0; i < placements.Length; i++)
            {
                GameObject prop;
                switch (i % 4)
                {
                    case 0:
                        prop = DzAssetLibrary.Barrel();
                        break;
                    case 1:
                        prop = DzAssetLibrary.Pallet();
                        break;
                    case 2:
                        prop = DzAssetLibrary.TrafficCone();
                        break;
                    default:
                        prop = DzAssetLibrary.TrashBag();
                        break;
                }
                if (prop == null)
                {
                    continue;
                }
                float yaw = ((i * 37) % 360) * Mathf.Deg2Rad;
                bool midfield = i >= 18;
                float scaleFactor = midfield
                    ? 0.58f + (i % 4) * 0.035f
                    : 0.74f + (i % 5) * 0.045f;
                Place(prop, "EnvironmentProp_" + i.ToString("00"), placements[i], yaw, Vector3.one * scaleFactor);
                DressingCount++;
                PropCount++;
            }

            BuildStreetCracks();
        }

        private void BuildStreetCracks()
        {
            Vector3[] crackPositions =
            {
                new Vector3(-12.0f, 0.012f, -5.8f), new Vector3(12.2f, 0.012f, 5.5f),
                new Vector3(-4.5f, 0.012f, 11.8f), new Vector3(4.8f, 0.012f, -11.6f),
                new Vector3(-17.0f, 0.012f, 2.0f), new Vector3(17.2f, 0.012f, -2.2f),
                new Vector3(-8.0f, 0.012f, 17.0f), new Vector3(8.0f, 0.012f, -17.0f)
            };
            Vector3[] segmentOffsets =
            {
                new Vector3(-0.28f, 0f, -0.03f),
                new Vector3(0.28f, 0f, 0.08f),
                new Vector3(0.48f, 0f, -0.18f),
                new Vector3(-0.08f, 0f, 0.25f)
            };
            float[] segmentLengths = { 0.78f, 0.60f, 0.42f, 0.36f };
            float[] segmentAngles = { 0.08f, 0.54f, -0.42f, 1.02f };

            Material crackMaterial = CreateSolidMaterial("DZ_Crack", new Color(0.008f, 0.012f, 0.014f), 0.04f, 1.0f, false, 0f);
            Material edgeMaterial = CreateSolidMaterial("DZ_CrackEdge", new Color(0.065f, 0.034f, 0.018f, 0.52f), 0.0f, 1.0f, true, 0.52f);

            for (int i = 0; i < crackPositions.Length; i++)
            {
                GameObject crackRoot = new GameObject("StreetDamage_" + i.ToString("00"));
                crackRoot.transform.SetParent(transform, false);
                crackRoot.transform.localPosition = crackPositions[i];
                float rootYaw = ((i * 53) % 360) * Mathf.Deg2Rad;
                crackRoot.transform.localRotation = Quaternion.Euler(0f, rootYaw * Mathf.Rad2Deg, 0f);

                for (int segmentIndex = 0; segmentIndex < segmentOffsets.Length; segmentIndex++)
                {
                    Vector3 offset = segmentOffsets[segmentIndex];
                    float angle = segmentAngles[segmentIndex];
                    float length = segmentLengths[segmentIndex];

                    GameObject segment = CreateBoxPrimitive("CrackSegment_" + segmentIndex, crackRoot.transform, crackMaterial);
                    segment.transform.localPosition = offset + new Vector3(0f, 0.006f, 0f);
                    segment.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                    segment.transform.localScale = new Vector3(length, 0.006f, 0.030f);

                    if (segmentIndex < 2)
                    {
                        GameObject edge = CreateBoxPrimitive("CrackEdge_" + segmentIndex, crackRoot.transform, edgeMaterial);
                        Vector3 localEdge = new Vector3(0f, 0.005f, segmentIndex == 0 ? 0.026f : -0.026f);
                        Vector3 rotatedEdge = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f) * localEdge;
                        edge.transform.localPosition = offset + new Vector3(0f, 0.006f, 0f) + rotatedEdge;
                        edge.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                        edge.transform.localScale = new Vector3(length * 0.72f, 0.004f, 0.010f);
                    }
                }
                CrackCount++;
            }
        }

        private static GameObject CreateBoxPrimitive(string name, Transform parent, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                UnityEngine.Object.Destroy(collider);
            }
            go.transform.SetParent(parent, false);
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            return go;
        }

        private static Material CreateSolidMaterial(string name, Color color, float metallic, float roughness, bool transparent, float alpha)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }
            Material mat = new Material(shader);
            mat.name = name;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(color.r, color.g, color.b, alpha));
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", new Color(color.r, color.g, color.b, alpha));
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 1f - roughness);
            if (transparent)
            {
                if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
                if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
                if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            return mat;
        }

        // ------------------------------------------------------------------
        // Light pool decals (5.8 x 3.4 additive quads)
        // ------------------------------------------------------------------
        public void BuildLightPoolDecals()
        {
            Shader shader = DzAssetLibrary.GetShader(DzAssetLibrary.LightPoolShaderName);
            if (shader == null)
            {
                return;
            }
            Color coolTint = new Color(0.04f, 0.46f, 0.78f, 0.22f);
            if (StageCatalog.HasStage(StageId))
            {
                StageDef stage = StageCatalog.Stage(StageId);
                if (stage != null)
                {
                    coolTint = stage.PoolCoolTint;
                }
            }
            Material coolMaterial = new Material(shader);
            coolMaterial.name = "DZ_LightPoolCool_" + StageId;
            coolMaterial.SetColor("_Tint", coolTint);
            Material warmMaterial = new Material(shader);
            warmMaterial.name = "DZ_LightPoolWarm_" + StageId;
            warmMaterial.SetColor("_Tint", new Color(1.0f, 0.18f, 0.035f, 0.20f));

            Vector3[] positions =
            {
                new Vector3(-7.4f, 0.020f, -3.6f), new Vector3(7.6f, 0.020f, 3.5f),
                new Vector3(-13.6f, 0.020f, -7.8f), new Vector3(13.8f, 0.020f, -7.5f),
                new Vector3(-13.4f, 0.020f, 8.0f), new Vector3(13.5f, 0.020f, 7.9f)
            };
            float[] yaws = { 14f, -18f, -10f, 12f, 16f, -14f };
            bool[] warm = { false, false, true, true, true, true };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject pool = new GameObject("ArenaLightPool_" + i.ToString("00"));
                pool.transform.SetParent(transform, false);
                MeshFilter filter = pool.AddComponent<MeshFilter>();
                filter.sharedMesh = UnitXzQuad();
                MeshRenderer renderer = pool.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = warm[i] ? warmMaterial : coolMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                pool.transform.localPosition = positions[i];
                pool.transform.localRotation = Quaternion.Euler(0f, yaws[i], 0f);
                pool.transform.localScale = new Vector3(5.8f, 1f, 3.4f);
                LightPoolCount++;
            }
        }

        // ------------------------------------------------------------------
        // Ambient motes (weather controller owns particle budgets)
        // ------------------------------------------------------------------
        public void BuildAmbientMotes()
        {
            Weather = GetComponent<WeatherController>();
            if (Weather == null)
            {
                Weather = gameObject.AddComponent<WeatherController>();
            }
            Weather.PostGrade = PostGrade;
            Weather.Configure(Theme);
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------
        private void Place(GameObject instance, string name, Vector3 position, float yawRadians, Vector3 scale)
        {
            instance.name = name;
            instance.transform.SetParent(transform, false);
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.Euler(0f, yawRadians * Mathf.Rad2Deg, 0f);
            instance.transform.localScale = scale;
        }
    }
}
