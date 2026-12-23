using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Permanent workshop upgrades ported from godot/scripts/WorkshopCatalog.gd (DZWorkshopCatalog).</summary>
    public static class WorkshopCatalog
    {
        public const int MAX_RANK = 3;
        public const int BASE_COST = 120;
        public const float PLATING_HP_PER_RANK = 8.0f;
        public const float BALLISTICS_DAMAGE_PER_RANK = 0.04f;
        public const float SALVAGE_SCRAP_PER_RANK = 0.10f;

        public static readonly string[] UpgradeOrder =
        {
            "plating",
            "ballistics",
            "salvage"
        };

        public static readonly Dictionary<string, WorkshopUpgradeDef> UPGRADES = BuildUpgrades();

        public static Dictionary<string, WorkshopUpgradeDef> Upgrades
        {
            get { return UPGRADES; }
        }

        private static Dictionary<string, WorkshopUpgradeDef> BuildUpgrades()
        {
            Dictionary<string, WorkshopUpgradeDef> upgrades = new Dictionary<string, WorkshopUpgradeDef>(StringComparer.Ordinal);
            upgrades["plating"] = new WorkshopUpgradeDef
            {
                Id = "plating",
                Title = "BULWARK PLATING",
                Detail = "+8 max health per rank",
                Accent = new Color(0.36f, 0.86f, 1f)
            };
            upgrades["ballistics"] = new WorkshopUpgradeDef
            {
                Id = "ballistics",
                Title = "MATCH-GRADE BALLISTICS",
                Detail = "+4% weapon damage per rank",
                Accent = new Color(1f, 0.66f, 0.24f)
            };
            upgrades["salvage"] = new WorkshopUpgradeDef
            {
                Id = "salvage",
                Title = "SALVAGE PROTOCOL",
                Detail = "+10% scrap earned per rank",
                Accent = new Color(0.46f, 0.95f, 0.62f)
            };
            return upgrades;
        }

        public static string[] Ids()
        {
            return (string[])UpgradeOrder.Clone();
        }

        public static bool HasUpgrade(string id)
        {
            return id != null && UPGRADES.ContainsKey(id);
        }

        public static WorkshopUpgradeDef Entry(string id)
        {
            WorkshopUpgradeDef data;
            if (id != null && UPGRADES.TryGetValue(id, out data))
            {
                WorkshopUpgradeDef copy = data.Clone();
                copy.Title = DzLocale.T(copy.Title);
                copy.Detail = DzLocale.T(copy.Detail);
                return copy;
            }
            WorkshopUpgradeDef empty = new WorkshopUpgradeDef();
            empty.Id = id ?? "";
            empty.Title = DzLocale.T(empty.Id);
            empty.Detail = DzLocale.T("");
            empty.Accent = new Color(0f, 0f, 0f, 0f);
            empty.HasAccent = false;
            return empty;
        }

        public static int Cost(int rank)
        {
            return BASE_COST * (Clamp(rank, 0, MAX_RANK) + 1);
        }

        public static string EffectText(string id, int rank)
        {
            int clamped = Clamp(rank, 0, MAX_RANK);
            switch (id)
            {
                case "plating":
                    return DzLocale.Format("+%d MAX HP", (int)(PLATING_HP_PER_RANK * (float)clamped));
                case "ballistics":
                    return DzLocale.Format(
                        "+%d%% WEAPON DAMAGE",
                        RoundAwayFromZero(BALLISTICS_DAMAGE_PER_RANK * 100f * (float)clamped));
                case "salvage":
                    return DzLocale.FormatRaw(
                        "+%d%% RUN SCRAP",
                        RoundAwayFromZero(SALVAGE_SCRAP_PER_RANK * 100f * (float)clamped));
                default:
                    return "";
            }
        }

        private static int RoundAwayFromZero(float value)
        {
            return (int)Math.Round((double)value, 0, MidpointRounding.AwayFromZero);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
