using System;
using System.Collections;
using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Per-sector threat tiers ported from godot/scripts/ThreatTierCatalog.gd (DZThreatTierCatalog).</summary>
    public static class ThreatTierCatalog
    {
        public static readonly ThreatTierDef[] Tiers =
        {
            new ThreatTierDef
            {
                Id = "standard",
                Title = "STANDARD",
                Detail = "Baseline deployment",
                DifficultyMult = 1.0f,
                RewardMult = 1.0f,
                Accent = new Color(0.32f, 0.86f, 0.96f)
            },
            new ThreatTierDef
            {
                Id = "veteran",
                Title = "VETERAN",
                Detail = "Enemies +28% durability, scrap +35%",
                DifficultyMult = 1.28f,
                RewardMult = 1.35f,
                Accent = new Color(1f, 0.72f, 0.28f)
            },
            new ThreatTierDef
            {
                Id = "nightmare",
                Title = "NIGHTMARE",
                Detail = "Enemies +60% durability, scrap +80%",
                DifficultyMult = 1.60f,
                RewardMult = 1.80f,
                Accent = new Color(1f, 0.28f, 0.22f)
            }
        };

        public static ThreatTierDef[] TIERS
        {
            get { return Tiers; }
        }

        public static int MaxIndex()
        {
            return Tiers.Length - 1;
        }

        public static ThreatTierDef Tier(int index)
        {
            int clamped = Clamp(index, 0, MaxIndex());
            ThreatTierDef data = Tiers[clamped].Clone();
            data.Title = DzLocale.T(data.Title);
            data.Detail = DzLocale.T(data.Detail);
            return data;
        }

        public static Dictionary<string, int> SanitizeUnlocked(object raw)
        {
            Dictionary<string, int> output = new Dictionary<string, int>(StringComparer.Ordinal);
            if (raw == null)
            {
                return output;
            }
            string[] knownStages = StageCatalog.OrderedIds();
            IDictionary<string, object> objectMap = raw as IDictionary<string, object>;
            if (objectMap != null)
            {
                foreach (KeyValuePair<string, object> pair in objectMap)
                {
                    if (Array.IndexOf(knownStages, pair.Key) < 0)
                    {
                        continue;
                    }
                    output[pair.Key] = Clamp(ToInt(pair.Value), 0, MaxIndex());
                }
                return output;
            }
            IDictionary<string, int> intMap = raw as IDictionary<string, int>;
            if (intMap != null)
            {
                foreach (KeyValuePair<string, int> pair in intMap)
                {
                    if (Array.IndexOf(knownStages, pair.Key) < 0)
                    {
                        continue;
                    }
                    output[pair.Key] = Clamp(pair.Value, 0, MaxIndex());
                }
                return output;
            }
            IDictionary legacyMap = raw as IDictionary;
            if (legacyMap != null)
            {
                foreach (DictionaryEntry entry in legacyMap)
                {
                    string key = entry.Key as string;
                    if (key == null || Array.IndexOf(knownStages, key) < 0)
                    {
                        continue;
                    }
                    output[key] = Clamp(ToInt(entry.Value), 0, MaxIndex());
                }
            }
            return output;
        }

        public static int UnlockedIndex(SaveProfileData profile, string stageId)
        {
            if (profile == null || profile.ThreatUnlocked == null || stageId == null)
            {
                return 0;
            }
            int value;
            if (!profile.ThreatUnlocked.TryGetValue(stageId, out value))
            {
                return 0;
            }
            return Clamp(value, 0, MaxIndex());
        }

        public static int SelectedIndex(SaveProfileData profile, string stageId = "")
        {
            if (profile == null)
            {
                return 0;
            }
            string selectedStage = stageId;
            if (string.IsNullOrEmpty(selectedStage))
            {
                selectedStage = string.IsNullOrEmpty(profile.SelectedStage)
                    ? StageCatalog.FirstId()
                    : profile.SelectedStage;
            }
            int chosen = Clamp(profile.SelectedThreat, 0, MaxIndex());
            return Math.Min(chosen, UnlockedIndex(profile, selectedStage));
        }

        private static int ToInt(object value)
        {
            if (value == null) return 0;
            if (value is int) return (int)value;
            if (value is long) return (int)(long)value;
            if (value is float) return (int)(float)value;
            if (value is double) return (int)(double)value;
            if (value is bool) return ((bool)value) ? 1 : 0;
            int parsed;
            if (int.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), out parsed))
            {
                return parsed;
            }
            return 0;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
