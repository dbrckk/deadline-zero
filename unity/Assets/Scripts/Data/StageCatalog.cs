using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Stage catalog ported from godot/scripts/StageCatalog.gd (DZStageCatalog).</summary>
    public static class StageCatalog
    {
        public static readonly string[] Order =
        {
            "quarantine_yard",
            "cinder_foundry",
            "reactor_core",
            "drowned_relay"
        };

        public const string EndlessId = "overtime";

        public static readonly string[] SelectableIds =
        {
            "quarantine_yard",
            "cinder_foundry",
            "reactor_core",
            "drowned_relay",
            "overtime"
        };

        public static readonly Dictionary<string, StageDef> Stages = BuildStages();

        private static Dictionary<string, StageDef> BuildStages()
        {
            Dictionary<string, StageDef> stages = new Dictionary<string, StageDef>(StringComparer.Ordinal);

            stages["quarantine_yard"] = new StageDef
            {
                Id = "quarantine_yard",
                Title = "QUARANTINE YARD",
                BossAt = 330f,
                BossKind = "boss",
                BossName = "REVENANT PRIME",
                DifficultyMultiplier = 1f,
                MaxEnemies = 54,
                Reward = 80,
                Ambient = new Color(0.20f, 0.30f, 0.36f),
                Fog = new Color(0.08f, 0.16f, 0.20f),
                SunColor = new Color(0.70f, 0.84f, 1f),
                Trait = "BALANCED HORDE",
                BossSignature = "CONTAINMENT BREAK",
                BossSignatureDetail = "Revenant Prime chains two crossed rings after every phase.",
                UiAccent = new Color(0.18f, 0.82f, 1f),
                EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal),
                Background = new Color(0.008f, 0.014f, 0.020f),
                FogDensity = 0.010f,
                MoteColor = new Color(0.24f, 0.66f, 0.78f, 0.16f),
                FillColor = new Color(0.04f, 0.52f, 0.92f),
                RimColor = new Color(1f, 0.17f, 0.045f),
                FloorCenterTint = new Color(0.005f, 0.011f, 0.015f),
                FloorPerimeterTint = new Color(0.010f, 0.0025f, 0.0010f),
                PoolCoolTint = new Color(0.04f, 0.46f, 0.78f, 0.22f)
            };

            stages["cinder_foundry"] = new StageDef
            {
                Id = "cinder_foundry",
                Title = "CINDER FOUNDRY",
                BossAt = 420f,
                BossKind = "boss",
                BossName = "FORGE TYRANT",
                DifficultyMultiplier = 1.20f,
                MaxEnemies = 64,
                Reward = 120,
                Ambient = new Color(0.29f, 0.24f, 0.18f),
                Fog = new Color(0.17f, 0.10f, 0.06f),
                SunColor = new Color(1f, 0.82f, 0.62f),
                Trait = "HEAVY RUSHER SURGE",
                BossSignature = "FORGE LINE",
                BossSignatureDetail = "Forge Tyrant brands a cross of flame around its locked target.",
                UiAccent = new Color(1f, 0.56f, 0.16f),
                EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal)
                {
                    { "charger", 1.35f },
                    { "brute", 1.30f },
                    { "regenerator", 0.72f },
                    { "harrier", 0.85f }
                },
                Background = new Color(0.024f, 0.011f, 0.007f),
                FogDensity = 0.014f,
                MoteColor = new Color(1f, 0.45f, 0.16f, 0.18f),
                FillColor = new Color(0.95f, 0.32f, 0.08f),
                RimColor = new Color(1f, 0.22f, 0.045f),
                FloorCenterTint = new Color(0.014f, 0.007f, 0.003f),
                FloorPerimeterTint = new Color(0.014f, 0.0035f, 0.0010f),
                PoolCoolTint = new Color(0.76f, 0.25f, 0.045f, 0.22f)
            };

            stages["reactor_core"] = new StageDef
            {
                Id = "reactor_core",
                Title = "REACTOR CORE",
                BossAt = 510f,
                BossKind = "boss",
                BossName = "ZERO CORE",
                DifficultyMultiplier = 1.45f,
                MaxEnemies = 76,
                Reward = 180,
                Ambient = new Color(0.16f, 0.30f, 0.24f),
                Fog = new Color(0.05f, 0.15f, 0.11f),
                SunColor = new Color(0.72f, 1f, 0.84f),
                Trait = "TOXIC REGENERATORS",
                BossSignature = "TOXIC PURGE",
                BossSignatureDetail = "Zero Core closes three corrosive rings in waves.",
                UiAccent = new Color(0.30f, 1f, 0.62f),
                EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal)
                {
                    { "regenerator", 1.40f },
                    { "harrier", 1.30f },
                    { "elite", 1.25f },
                    { "charger", 0.80f },
                    { "brute", 0.85f }
                },
                Background = new Color(0.004f, 0.020f, 0.014f),
                FogDensity = 0.016f,
                MoteColor = new Color(0.28f, 1f, 0.62f, 0.16f),
                FillColor = new Color(0.06f, 0.88f, 0.50f),
                RimColor = new Color(0.62f, 1f, 0.38f),
                FloorCenterTint = new Color(0.003f, 0.014f, 0.008f),
                FloorPerimeterTint = new Color(0.003f, 0.013f, 0.006f),
                PoolCoolTint = new Color(0.05f, 0.58f, 0.30f, 0.22f)
            };

            stages["drowned_relay"] = new StageDef
            {
                Id = "drowned_relay",
                Title = "DROWNED RELAY",
                BossAt = 600f,
                BossKind = "boss",
                BossName = "ABYSSAL WARDEN",
                DifficultyMultiplier = 1.75f,
                MaxEnemies = 88,
                Reward = 240,
                Trait = "ELITE WARBANDS",
                BossSignature = "ABYSSAL PULL",
                BossSignatureDetail = "Abyssal Warden strikes the survivor's last position, then the arena center.",
                UiAccent = new Color(0.52f, 0.58f, 1f),
                EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal)
                {
                    { "elite", 1.45f },
                    { "brute", 1.25f },
                    { "harrier", 1.15f },
                    { "charger", 0.85f },
                    { "regenerator", 0.85f }
                },
                Ambient = new Color(0.17f, 0.20f, 0.34f),
                Fog = new Color(0.06f, 0.07f, 0.16f),
                SunColor = new Color(0.72f, 0.78f, 1f),
                Background = new Color(0.007f, 0.009f, 0.018f),
                FogDensity = 0.017f,
                MoteColor = new Color(0.50f, 0.56f, 1f, 0.17f),
                FillColor = new Color(0.24f, 0.30f, 0.96f),
                RimColor = new Color(0.78f, 0.56f, 1f),
                FloorCenterTint = new Color(0.006f, 0.008f, 0.016f),
                FloorPerimeterTint = new Color(0.009f, 0.006f, 0.020f),
                PoolCoolTint = new Color(0.22f, 0.30f, 0.88f, 0.22f)
            };

            StageDef overtime = stages["quarantine_yard"].Clone();
            overtime.Id = EndlessId;
            overtime.Title = "OVERTIME";
            overtime.BossAt = 300f;
            overtime.DifficultyMultiplier = 1.15f;
            overtime.MaxEnemies = 96;
            overtime.Reward = 0;
            overtime.Trait = "ENDLESS SIEGE";
            overtime.Endless = true;
            stages[EndlessId] = overtime;

            return stages;
        }

        public static string[] OrderedIds()
        {
            return (string[])Order.Clone();
        }

        public static bool HasStage(string stageId)
        {
            return stageId != null && Stages.ContainsKey(stageId);
        }

        public static StageDef Stage(string stageId)
        {
            string key = HasStage(stageId) ? stageId : Order[0];
            StageDef data = Stages[key].Clone();
            data.Title = DzLocale.T(data.Title);
            data.BossName = DzLocale.T(data.BossName);
            data.Trait = DzLocale.T(data.Trait);
            data.BossSignature = DzLocale.T(data.BossSignature);
            data.BossSignatureDetail = DzLocale.T(data.BossSignatureDetail);
            return data;
        }

        public static string FirstId()
        {
            return Order[0];
        }

        public static string NextId(string stageId)
        {
            int index = Array.IndexOf(Order, stageId);
            if (index < 0 || index + 1 >= Order.Length)
            {
                return "";
            }
            return Order[index + 1];
        }

        public static bool IsUnlocked(string stageId, IEnumerable<string> cleared)
        {
            if (stageId == EndlessId)
            {
                return true;
            }
            int index = Array.IndexOf(Order, stageId);
            if (index < 0)
            {
                return false;
            }
            if (index == 0)
            {
                return true;
            }
            if (cleared == null)
            {
                return false;
            }
            string previous = Order[index - 1];
            foreach (string clearedId in cleared)
            {
                if (clearedId == previous)
                {
                    return true;
                }
            }
            return false;
        }

        public static string ClearRank(string stageId, float timeSec)
        {
            if (timeSec <= 0f)
            {
                return "B";
            }
            float bossAt = Stage(stageId).BossAt;
            if (timeSec <= bossAt + 60f)
            {
                return "S";
            }
            if (timeSec <= bossAt + 180f)
            {
                return "A";
            }
            return "B";
        }

        public static Color RankColor(string rank)
        {
            switch (rank)
            {
                case "S":
                    return new Color(1f, 0.82f, 0.28f);
                case "A":
                    return new Color(0.36f, 0.94f, 0.72f);
                default:
                    return new Color(0.62f, 0.78f, 0.88f);
            }
        }
    }
}
