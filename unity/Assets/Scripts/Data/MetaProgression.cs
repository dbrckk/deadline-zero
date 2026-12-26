using System;
using System.Collections.Generic;

namespace DeadlineZero.Data
{
    /// <summary>Meta progression ported from godot/scripts/MetaProgression.gd (DZMetaProgression).</summary>
    public static class MetaProgression
    {
        public const int IDLE_CAP_SECONDS = 8 * 3600;
        public const int IDLE_SCRAP_PER_HOUR = 12;
        public const int ENDLESS_SCRAP_CAP = 240;
        public const float ENDLESS_SECONDS_PER_SCRAP = 15f;
        public const int ENDLESS_KILLS_PER_SCRAP = 12;

        public static int UpgradeCost(int level)
        {
            return 60 * (level + 1);
        }

        public static RunGrantResult GrantRun(
            SaveProfileData profile,
            string stageId,
            bool won,
            RunStats runStats = null)
        {
            if (profile == null)
            {
                throw new ArgumentNullException("profile");
            }
            if (runStats == null)
            {
                runStats = new RunStats();
            }
            if (stageId == null)
            {
                stageId = "";
            }

            StageDef stage = StageCatalog.Stage(stageId);
            bool endless = stage != null && stage.Endless;
            int threatIndex = Clamp(runStats.Threat, 0, ThreatTierCatalog.MaxIndex());
            ThreatTierDef threatData = ThreatTierCatalog.Tier(threatIndex);
            int baseReward = stage.Reward;
            int scrap;
            if (endless)
            {
                // Overtime has no clear reward: pay survival + kills, capped, so endless
                // runs still feed the workshop without matching a sector clear.
                int timeScrap = (int)Math.Floor(Math.Max(0f, runStats.TimeSec) / ENDLESS_SECONDS_PER_SCRAP);
                int killScrap = Math.Max(0, runStats.Kills) / ENDLESS_KILLS_PER_SCRAP;
                scrap = Math.Min(ENDLESS_SCRAP_CAP, timeScrap + killScrap);
            }
            else
            {
                scrap = won ? baseReward : (int)Math.Floor((float)baseReward * 0.25f);
            }
            Dictionary<string, int> workshop = profile.WorkshopLevels;
            int salvageRank = 0;
            if (workshop != null && workshop.ContainsKey("salvage"))
            {
                salvageRank = Clamp(workshop["salvage"], 0, WorkshopCatalog.MAX_RANK);
            }
            scrap = (int)Math.Floor((float)scrap * (1.0f + WorkshopCatalog.SALVAGE_SCRAP_PER_RANK * (float)salvageRank));
            scrap = (int)Math.Floor((float)scrap * threatData.RewardMult);
            profile.Scrap = profile.Scrap + scrap;

            bool firstClear = false;
            if (profile.ClearedStages == null)
            {
                profile.ClearedStages = new List<string>();
            }
            List<string> cleared = profile.ClearedStages;
            if (!endless && won && !cleared.Contains(stageId))
            {
                cleared.Add(stageId);
                firstClear = true;
            }
            profile.ClearedStages = cleared;

            string nextStage = "";
            if (firstClear && !endless)
            {
                nextStage = StageCatalog.NextId(stageId);
                if (nextStage != "")
                {
                    profile.SelectedStage = nextStage;
                }
            }

            bool newRecord = false;
            if (profile.BestRuns == null)
            {
                profile.BestRuns = new Dictionary<string, BestRunRecord>(StringComparer.Ordinal);
            }
            Dictionary<string, BestRunRecord> bestRuns = profile.BestRuns;
            int kills = Math.Max(0, runStats.Kills);
            float timeSec = Math.Max(0f, runStats.TimeSec);
            int level = Math.Max(1, runStats.Level);
            if (won || kills > 0)
            {
                BestRunRecord previous;
                bool hasPrevious = bestRuns.TryGetValue(stageId, out previous) && previous != null;
                if (!hasPrevious)
                {
                    newRecord = true;
                }
                else if (won && !previous.Won)
                {
                    newRecord = true;
                }
                else if (won && previous.Won)
                {
                    newRecord = timeSec > 0f && (previous.TimeSec <= 0f || timeSec < previous.TimeSec);
                }
                else if (!won && !previous.Won)
                {
                    newRecord = kills > previous.Kills ||
                        (kills == previous.Kills && timeSec > previous.TimeSec);
                }
                if (newRecord)
                {
                    bestRuns[stageId] = new BestRunRecord
                    {
                        Won = won,
                        Kills = kills,
                        TimeSec = timeSec,
                        Level = level
                    };
                    profile.BestRuns = bestRuns;
                }
            }

            RunContractResult daily = DailyContract.RecordRun(
                profile,
                won,
                new RunStats(kills, timeSec, level, runStats.Threat));
            scrap += daily.Scrap;
            profile.Scrap = profile.Scrap + daily.Scrap;

            int previousThreatUnlocked = ThreatTierCatalog.UnlockedIndex(profile, stageId);
            int threatUnlocked = previousThreatUnlocked;
            if (!endless && won && threatIndex >= previousThreatUnlocked)
            {
                threatUnlocked = Math.Min(threatIndex + 1, ThreatTierCatalog.MaxIndex());
                if (threatUnlocked > previousThreatUnlocked)
                {
                    if (profile.ThreatUnlocked == null)
                    {
                        profile.ThreatUnlocked = new Dictionary<string, int>(StringComparer.Ordinal);
                    }
                    profile.ThreatUnlocked[stageId] = threatUnlocked;
                }
            }

            MilestoneClaimResult milestoneResult = MilestoneCatalog.ClaimEligible(profile);
            int milestoneScrap = milestoneResult.Scrap;
            scrap += milestoneScrap;

            BestRunRecord bestRecord = null;
            BestRunRecord storedBest;
            if (bestRuns.TryGetValue(stageId, out storedBest) && storedBest != null)
            {
                bestRecord = storedBest.Clone();
            }

            RunGrantResult result = new RunGrantResult();
            result.Scrap = scrap;
            result.FirstClear = firstClear;
            result.NextStage = nextStage;
            result.NewRecord = newRecord;
            result.BestRecord = bestRecord;
            result.DailyContract = daily.State != null ? daily.State.Clone() : new DailyContractState();
            result.DailyReward = daily.Scrap;
            result.ThreatRewardMult = threatData.RewardMult;
            result.ThreatUnlocked = threatUnlocked;
            result.ThreatUnlockedNew = threatUnlocked > previousThreatUnlocked;
            result.MilestonesUnlocked = new List<MilestoneDef>();
            if (milestoneResult.Unlocked != null)
            {
                for (int i = 0; i < milestoneResult.Unlocked.Count; i++)
                {
                    result.MilestonesUnlocked.Add(milestoneResult.Unlocked[i]);
                }
            }
            result.MilestoneReward = milestoneScrap;
            return result;
        }

        public static RunGrantResult GrantRunFromDictionary(
            SaveProfileData profile,
            string stageId,
            bool won,
            IDictionary<string, object> runStats)
        {
            return GrantRun(profile, stageId, won, RunStats.FromDictionary(runStats));
        }

        public static bool UnlockOrSelect(SaveProfileData profile, string kind, string id)
        {
            if (profile == null)
            {
                return false;
            }
            bool isHero = kind == "hero";
            if (isHero && !LoadoutCatalog.HasHero(id))
            {
                return false;
            }
            if (!isHero && !LoadoutCatalog.HasWeapon(id))
            {
                return false;
            }
            List<string> unlocked = isHero ? profile.UnlockedHeroes : profile.UnlockedWeapons;
            if (unlocked == null)
            {
                unlocked = new List<string>();
                if (isHero) profile.UnlockedHeroes = unlocked;
                else profile.UnlockedWeapons = unlocked;
            }
            if (!unlocked.Contains(id))
            {
                int cost = isHero ? LoadoutCatalog.Hero(id).UnlockCost : LoadoutCatalog.Weapon(id).UnlockCost;
                if (profile.Scrap < cost)
                {
                    return false;
                }
                profile.Scrap = profile.Scrap - cost;
                unlocked.Add(id);
                if (isHero) profile.UnlockedHeroes = unlocked;
                else profile.UnlockedWeapons = unlocked;
            }
            if (isHero)
            {
                profile.SelectedHero = id;
            }
            else
            {
                profile.SelectedWeapon = id;
            }
            return true;
        }

        public static bool BuyUpgrade(SaveProfileData profile, string kind, string id)
        {
            if (profile == null)
            {
                return false;
            }
            bool isHero = kind == "hero";
            List<string> unlocked = isHero ? profile.UnlockedHeroes : profile.UnlockedWeapons;
            if (unlocked == null || !unlocked.Contains(id))
            {
                return false;
            }
            Dictionary<string, int> levels = isHero ? profile.HeroLevels : profile.WeaponLevels;
            if (levels == null)
            {
                levels = new Dictionary<string, int>(StringComparer.Ordinal);
                if (isHero) profile.HeroLevels = levels;
                else profile.WeaponLevels = levels;
            }
            int level = levels.ContainsKey(id) ? levels[id] : 0;
            if (level >= LoadoutCatalog.MAX_LEVEL)
            {
                return false;
            }
            int cost = UpgradeCost(level);
            if (profile.Scrap < cost)
            {
                return false;
            }
            profile.Scrap = profile.Scrap - cost;
            levels[id] = level + 1;
            if (isHero) profile.HeroLevels = levels;
            else profile.WeaponLevels = levels;
            return true;
        }

        public static bool BuyWorkshopUpgrade(SaveProfileData profile, string id)
        {
            if (profile == null || !WorkshopCatalog.HasUpgrade(id))
            {
                return false;
            }
            Dictionary<string, int> levels = profile.WorkshopLevels;
            if (levels == null)
            {
                levels = new Dictionary<string, int>(StringComparer.Ordinal);
                profile.WorkshopLevels = levels;
            }
            int level = levels.ContainsKey(id) ? levels[id] : 0;
            if (level >= WorkshopCatalog.MAX_RANK)
            {
                return false;
            }
            int cost = WorkshopCatalog.Cost(level);
            if (profile.Scrap < cost)
            {
                return false;
            }
            profile.Scrap = profile.Scrap - cost;
            levels[id] = level + 1;
            profile.WorkshopLevels = levels;
            return true;
        }

        public static int GrantIdle(SaveProfileData profile, int nowUnix)
        {
            if (profile == null)
            {
                return 0;
            }
            int lastSeen = profile.LastSeenUnix;
            if (lastSeen <= 0)
            {
                profile.LastSeenUnix = nowUnix;
                return 0;
            }
            long difference = (long)nowUnix - (long)lastSeen;
            int elapsed = difference < 0L ? 0 : (difference > IDLE_CAP_SECONDS ? IDLE_CAP_SECONDS : (int)difference);
            profile.LastSeenUnix = nowUnix;
            if (elapsed <= 0)
            {
                return 0;
            }
            List<string> cleared = profile.ClearedStages ?? new List<string>();
            if (cleared.Count == 0)
            {
                return 0;
            }
            int rate = IDLE_SCRAP_PER_HOUR * cleared.Count;
            int earned = (int)Math.Floor((float)rate * (float)elapsed / 3600f);
            profile.Scrap = profile.Scrap + earned;
            return earned;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
