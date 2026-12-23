using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DeadlineZero.Core;

namespace DeadlineZero.Data
{
    /// <summary>Career milestones ported from godot/scripts/MilestoneCatalog.gd (DZMilestoneCatalog).</summary>
    public static class MilestoneCatalog
    {
        public static readonly MilestoneDef[] MILESTONES =
        {
            new MilestoneDef { Id = "first_clear", Title = "FIRST CONTACT", Detail = "Clear any sector", Reward = 40 },
            new MilestoneDef { Id = "two_sectors", Title = "CONTAINMENT LINE", Detail = "Clear two sectors", Reward = 70 },
            new MilestoneDef { Id = "all_sectors", Title = "SECTOR SWEEP", Detail = "Clear all four sectors", Reward = 140 },
            new MilestoneDef { Id = "hero_mastery", Title = "APEX SURVIVOR", Detail = "Reach hero level 5", Reward = 80 },
            new MilestoneDef { Id = "weapon_mastery", Title = "FORGE MASTER", Detail = "Reach weapon level 5", Reward = 80 },
            new MilestoneDef { Id = "rank_s", Title = "PERFECT SWEEP", Detail = "Earn an S rank clear", Reward = 100 },
            new MilestoneDef { Id = "workshop_rank", Title = "FIELD ENGINEER", Detail = "Reach workshop rank 2", Reward = 60 }
        };

        public static MilestoneDef[] Milestones
        {
            get { return MILESTONES; }
        }

        public static string[] Ids()
        {
            string[] ids = new string[MILESTONES.Length];
            for (int i = 0; i < MILESTONES.Length; i++)
            {
                ids[i] = MILESTONES[i].Id;
            }
            return ids;
        }

        public static MilestoneDef Entry(string id)
        {
            if (id == null)
            {
                return null;
            }
            for (int i = 0; i < MILESTONES.Length; i++)
            {
                MilestoneDef item = MILESTONES[i];
                if (item.Id == id)
                {
                    MilestoneDef output = item.Clone();
                    output.Title = DzLocale.T(output.Title);
                    output.Detail = DzLocale.T(output.Detail);
                    return output;
                }
            }
            return null;
        }

        public static List<string> Sanitize(object raw)
        {
            List<string> output = new List<string>();
            IEnumerable enumerable = raw as IEnumerable;
            if (enumerable == null || raw is string)
            {
                return output;
            }
            string[] known = Ids();
            foreach (object item in enumerable)
            {
                if (item == null)
                {
                    continue;
                }
                string id = item as string;
                if (id == null)
                {
                    id = Convert.ToString(item, CultureInfo.InvariantCulture);
                }
                if (Array.IndexOf(known, id) >= 0 && !output.Contains(id))
                {
                    output.Add(id);
                }
            }
            return output;
        }

        public static bool Eligible(SaveProfileData profile, string id)
        {
            if (profile == null)
            {
                return false;
            }
            List<string> cleared = profile.ClearedStages ?? new List<string>();
            switch (id)
            {
                case "first_clear":
                    return cleared.Count >= 1;
                case "two_sectors":
                    return cleared.Count >= 2;
                case "all_sectors":
                    return cleared.Count >= StageCatalog.OrderedIds().Length;
                case "hero_mastery":
                    return AnyMastered(profile.HeroLevels);
                case "weapon_mastery":
                    return AnyMastered(profile.WeaponLevels);
                case "rank_s":
                    if (profile.BestRuns == null)
                    {
                        return false;
                    }
                    foreach (KeyValuePair<string, BestRunRecord> pair in profile.BestRuns)
                    {
                        BestRunRecord record = pair.Value;
                        if (record != null && record.Won)
                        {
                            if (StageCatalog.ClearRank(pair.Key, record.TimeSec) == "S")
                            {
                                return true;
                            }
                        }
                    }
                    return false;
                case "workshop_rank":
                    if (profile.WorkshopLevels == null)
                    {
                        return false;
                    }
                    foreach (KeyValuePair<string, int> pair in profile.WorkshopLevels)
                    {
                        if (pair.Value >= 2)
                        {
                            return true;
                        }
                    }
                    return false;
            }
            return false;
        }

        public static MilestoneClaimResult ClaimEligible(SaveProfileData profile)
        {
            MilestoneClaimResult result = new MilestoneClaimResult();
            if (profile == null)
            {
                return result;
            }
            List<string> owned = Sanitize(profile.Milestones);
            List<MilestoneDef> fresh = new List<MilestoneDef>();
            int scrap = 0;
            for (int i = 0; i < MILESTONES.Length; i++)
            {
                MilestoneDef item = MILESTONES[i];
                string id = item.Id;
                if (owned.Contains(id) || !Eligible(profile, id))
                {
                    continue;
                }
                owned.Add(id);
                fresh.Add(item.Clone());
                scrap += item.Reward;
            }
            profile.Milestones = owned;
            if (scrap > 0)
            {
                profile.Scrap = profile.Scrap + scrap;
            }
            result.Unlocked = fresh;
            result.Scrap = scrap;
            return result;
        }

        private static bool AnyMastered(IDictionary<string, int> levels)
        {
            if (levels == null)
            {
                return false;
            }
            foreach (KeyValuePair<string, int> pair in levels)
            {
                if (pair.Value >= LoadoutCatalog.MAX_LEVEL)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
