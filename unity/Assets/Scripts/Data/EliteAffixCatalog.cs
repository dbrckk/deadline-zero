using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Elite affix catalog ported from godot/scripts/EliteAffixCatalog.gd (DZEliteAffixCatalog).</summary>
    public static class EliteAffixCatalog
    {
        public static readonly string[] AffixKeys =
        {
            "volatile",
            "armored",
            "frigid"
        };

        public static readonly Dictionary<string, EliteAffixDef> AFFIXES = BuildAffixes();

        public static Dictionary<string, EliteAffixDef> Affixes
        {
            get { return AFFIXES; }
        }

        private static Dictionary<string, EliteAffixDef> BuildAffixes()
        {
            Dictionary<string, EliteAffixDef> affixes = new Dictionary<string, EliteAffixDef>(StringComparer.Ordinal);
            affixes["volatile"] = new EliteAffixDef
            {
                Id = "volatile",
                Title = "VOLATILE",
                Tint = new Color(1f, 0.34f, 0.10f),
                Speed = 1.10f,
                Damage = 1.15f
            };
            affixes["armored"] = new EliteAffixDef
            {
                Id = "armored",
                Title = "ARMORED",
                Tint = new Color(0.62f, 0.78f, 0.92f),
                Speed = 0.90f,
                Damage = 0.95f
            };
            affixes["frigid"] = new EliteAffixDef
            {
                Id = "frigid",
                Title = "FRIGID",
                Tint = new Color(0.42f, 0.86f, 1f),
                Speed = 0.95f,
                Damage = 1.0f
            };
            return affixes;
        }

        public static string Pick(int seedValue, int threatLevel)
        {
            if (threatLevel <= 0 && seedValue % 3 != 0)
            {
                return "";
            }
            long absolute = Math.Abs((long)seedValue);
            int index = (int)(absolute % AffixKeys.Length);
            return AffixKeys[index];
        }

        public static EliteAffixDef Affix(string key)
        {
            EliteAffixDef def;
            if (key == null || !AFFIXES.TryGetValue(key, out def))
            {
                return null;
            }
            return def.Clone();
        }

        public static bool HasAffix(string key)
        {
            return key != null && AFFIXES.ContainsKey(key);
        }
    }
}
