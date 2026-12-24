using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Core
{
    /// <summary>
    /// Save profile schema, sanitize, and atomic load/save ported from godot/scripts/SaveProfile.gd (DZSaveProfile).
    /// Stored at Application.persistentDataPath/deadline-zero-profile.json (version 1).
    /// </summary>
    public static class DzSaveProfile
    {
        public const int VERSION = 1;

        public static string DefaultPath
        {
            get { return Path.Combine(Application.persistentDataPath, "deadline-zero-profile.json"); }
        }

        public static string PATH
        {
            get { return DefaultPath; }
        }

        public static SaveProfileData Defaults()
        {
            SaveProfileData profile = new SaveProfileData();
            profile.Version = VERSION;
            profile.Scrap = 0;
            profile.ClearedStages = new List<string>();
            profile.SelectedStage = StageCatalog.FirstId();
            profile.UnlockedHeroes = new List<string> { "rook" };
            profile.SelectedHero = "rook";
            profile.HeroLevels = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                { "rook", 0 }
            };
            profile.UnlockedWeapons = new List<string> { "vanguard" };
            profile.SelectedWeapon = "vanguard";
            profile.WeaponLevels = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                { "vanguard", 0 }
            };
            profile.BestRuns = new Dictionary<string, BestRunRecord>(StringComparer.Ordinal);
            profile.WorkshopLevels = DefaultWorkshopLevels();
            profile.DailyContract = DailyContract.Defaults();
            profile.ThreatUnlocked = new Dictionary<string, int>(StringComparer.Ordinal);
            profile.SelectedThreat = 0;
            profile.Milestones = new List<string>();
            profile.TutorialSeen = false;
            profile.LastSeenUnix = 0;
            return profile;
        }

        public static SaveProfileData LoadProfile(string path = null)
        {
            string resolved = ResolvePath(path);
            try
            {
                if (!File.Exists(resolved))
                {
                    return Defaults();
                }
                string text = File.ReadAllText(resolved, Encoding.UTF8);
                object parsed = DzJson.Parse(text);
                Dictionary<string, object> data = parsed as Dictionary<string, object>;
                if (data == null)
                {
                    return Defaults();
                }
                return Sanitize(SaveProfileData.FromDictionary(data));
            }
            catch (Exception)
            {
                return Defaults();
            }
        }

        public static bool SaveProfile(SaveProfileData data, string path = null)
        {
            string resolved = ResolvePath(path);
            try
            {
                SaveProfileData clean = Sanitize(data ?? Defaults());
                string json = DzJson.Stringify(clean.ToDictionary(), "\t");
                string temp = resolved + ".tmp";
                string directory = Path.GetDirectoryName(resolved);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(temp, json, new UTF8Encoding(false));
                return AtomicReplace(temp, resolved);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Alias matching the Godot API name (save_profile).</summary>
        public static bool Save(SaveProfileData data, string path = null)
        {
            return SaveProfile(data, path);
        }

        public static SaveProfileData Sanitize(IDictionary<string, object> raw)
        {
            if (raw == null)
            {
                return Defaults();
            }
            return Sanitize(SaveProfileData.FromDictionary(raw));
        }

        public static SaveProfileData Sanitize(SaveProfileData raw)
        {
            if (raw == null)
            {
                raw = new SaveProfileData();
            }
            SaveProfileData output = Defaults();
            output.Version = VERSION;
            output.Scrap = Math.Max(0, raw.Scrap);

            List<string> rawCleared = raw.ClearedStages;
            List<string> cleared = new List<string>();
            string[] ordered = StageCatalog.OrderedIds();
            for (int i = 0; i < ordered.Length; i++)
            {
                string id = ordered[i];
                if (rawCleared != null && rawCleared.Contains(id) && StageCatalog.IsUnlocked(id, cleared))
                {
                    cleared.Add(id);
                }
            }
            output.ClearedStages = cleared;

            string stageId = raw.SelectedStage ?? StageCatalog.FirstId();
            if (!StageCatalog.IsUnlocked(stageId, cleared))
            {
                stageId = StageCatalog.FirstId();
            }
            output.SelectedStage = stageId;

            string[] requiredHeroes = { "rook" };
            List<string> heroes = SanitizeUnlocked(raw.UnlockedHeroes, LoadoutCatalog.HeroIds(), requiredHeroes);
            output.UnlockedHeroes = heroes;
            output.SelectedHero = SanitizeSelected(raw.SelectedHero, heroes, "rook");
            output.HeroLevels = SanitizeLevels(raw.HeroLevels, heroes);

            string[] requiredWeapons = { "vanguard" };
            List<string> weapons = SanitizeUnlocked(raw.UnlockedWeapons, LoadoutCatalog.WeaponIds(), requiredWeapons);
            output.UnlockedWeapons = weapons;
            output.SelectedWeapon = SanitizeSelected(raw.SelectedWeapon, weapons, "vanguard");
            output.WeaponLevels = SanitizeLevels(raw.WeaponLevels, weapons);
            output.BestRuns = SanitizeBestRuns(raw.BestRuns);
            output.WorkshopLevels = SanitizeWorkshopLevels(raw.WorkshopLevels);
            output.DailyContract = DailyContract.SanitizeState(raw.DailyContract);
            output.ThreatUnlocked = ThreatTierCatalog.SanitizeUnlocked(raw.ThreatUnlocked);
            output.SelectedThreat = Math.Max(0, Math.Min(ThreatTierCatalog.MaxIndex(), raw.SelectedThreat));
            output.Milestones = MilestoneCatalog.Sanitize(raw.Milestones);
            output.TutorialSeen = raw.TutorialSeen;
            output.LastSeenUnix = Math.Max(0, raw.LastSeenUnix);
            return output;
        }

        public static void TouchLastSeen(int nowUnix, string path = null)
        {
            SaveProfileData profile = LoadProfile(path);
            profile.LastSeenUnix = nowUnix;
            SaveProfile(profile, path);
        }

        private static string ResolvePath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return DefaultPath;
            }
            return path;
        }

        private static bool AtomicReplace(string temp, string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    try
                    {
                        File.Replace(temp, path, null);
                        return true;
                    }
                    catch (Exception)
                    {
                        File.Delete(path);
                    }
                }
                File.Move(temp, path);
                return true;
            }
            catch (Exception)
            {
                try
                {
                    if (File.Exists(temp))
                    {
                        File.Delete(temp);
                    }
                }
                catch (Exception)
                {
                }
                return false;
            }
        }

        private static List<string> SanitizeUnlocked(
            List<string> rawValue,
            string[] validIds,
            string[] required)
        {
            List<string> result = new List<string>();
            for (int i = 0; i < validIds.Length; i++)
            {
                string id = validIds[i];
                bool isRequired = Array.IndexOf(required, id) >= 0;
                bool isKnown = rawValue != null && rawValue.Contains(id);
                if (isRequired || isKnown)
                {
                    result.Add(id);
                }
            }
            return result;
        }

        private static string SanitizeSelected(string rawValue, List<string> unlocked, string fallback)
        {
            string id = rawValue ?? "";
            return unlocked.Contains(id) ? id : fallback;
        }

        private static Dictionary<string, int> SanitizeLevels(
            Dictionary<string, int> rawValue,
            List<string> unlocked)
        {
            Dictionary<string, int> result = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < unlocked.Count; i++)
            {
                string id = unlocked[i];
                int level = 0;
                if (rawValue != null && rawValue.ContainsKey(id))
                {
                    level = rawValue[id];
                }
                result[id] = Math.Max(0, Math.Min(LoadoutCatalog.MAX_LEVEL, level));
            }
            return result;
        }

        private static Dictionary<string, BestRunRecord> SanitizeBestRuns(
            Dictionary<string, BestRunRecord> rawValue)
        {
            Dictionary<string, BestRunRecord> result = new Dictionary<string, BestRunRecord>(StringComparer.Ordinal);
            if (rawValue == null)
            {
                return result;
            }
            string[] ordered = StageCatalog.SelectableIds;
            for (int i = 0; i < ordered.Length; i++)
            {
                string id = ordered[i];
                BestRunRecord entry;
                if (!rawValue.TryGetValue(id, out entry) || entry == null)
                {
                    continue;
                }
                float timeSec = entry.TimeSec;
                if (timeSec < 0f) timeSec = 0f;
                if (timeSec > 86400f) timeSec = 86400f;
                int level = entry.Level;
                if (level < 1) level = 1;
                if (level > 999) level = 999;
                result[id] = new BestRunRecord
                {
                    Won = entry.Won,
                    Kills = Math.Max(0, entry.Kills),
                    TimeSec = timeSec,
                    Level = level
                };
            }
            return result;
        }

        private static Dictionary<string, int> DefaultWorkshopLevels()
        {
            Dictionary<string, int> levels = new Dictionary<string, int>(StringComparer.Ordinal);
            string[] ids = WorkshopCatalog.Ids();
            for (int i = 0; i < ids.Length; i++)
            {
                levels[ids[i]] = 0;
            }
            return levels;
        }

        private static Dictionary<string, int> SanitizeWorkshopLevels(Dictionary<string, int> rawValue)
        {
            Dictionary<string, int> result = DefaultWorkshopLevels();
            if (rawValue == null)
            {
                return result;
            }
            string[] ids = WorkshopCatalog.Ids();
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                int level = 0;
                if (rawValue.ContainsKey(id))
                {
                    level = rawValue[id];
                }
                result[id] = Math.Max(0, Math.Min(WorkshopCatalog.MAX_RANK, level));
            }
            return result;
        }
    }
}
