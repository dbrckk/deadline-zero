using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Data
{
    /// <summary>Stage definition ported from DZStageCatalog.STAGES values.</summary>
    public sealed class StageDef
    {
        public string Id;
        public string Title;
        public float BossAt;
        public string BossKind;
        public string BossName;
        public float DifficultyMultiplier;
        public int MaxEnemies;
        public int Reward;
        public Color Ambient;
        public Color Fog;
        public Color SunColor;
        public string Trait;
        public string BossSignature;
        public string BossSignatureDetail;
        public Color UiAccent;
        public Dictionary<string, float> EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal);
        public Color Background;
        public float FogDensity;
        public Color MoteColor;
        public Color FillColor;
        public Color RimColor;
        public Color FloorCenterTint;
        public Color FloorPerimeterTint;
        public Color PoolCoolTint;
        public bool Endless;

        public StageDef Clone()
        {
            StageDef copy = (StageDef)MemberwiseClone();
            copy.EnemyBias = new Dictionary<string, float>(StringComparer.Ordinal);
            if (EnemyBias != null)
            {
                foreach (KeyValuePair<string, float> pair in EnemyBias)
                {
                    copy.EnemyBias[pair.Key] = pair.Value;
                }
            }
            return copy;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["boss_at"] = BossAt;
            data["boss_kind"] = BossKind;
            data["boss_name"] = BossName;
            data["difficulty_multiplier"] = DifficultyMultiplier;
            data["max_enemies"] = MaxEnemies;
            data["reward"] = Reward;
            data["ambient"] = Ambient;
            data["fog"] = Fog;
            data["sun_color"] = SunColor;
            data["trait"] = Trait;
            data["boss_signature"] = BossSignature;
            data["boss_signature_detail"] = BossSignatureDetail;
            data["ui_accent"] = UiAccent;
            Dictionary<string, object> bias = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, float> pair in EnemyBias)
            {
                bias[pair.Key] = pair.Value;
            }
            data["enemy_bias"] = bias;
            data["background"] = Background;
            data["fog_density"] = FogDensity;
            data["mote_color"] = MoteColor;
            data["fill_color"] = FillColor;
            data["rim_color"] = RimColor;
            data["floor_center_tint"] = FloorCenterTint;
            data["floor_perimeter_tint"] = FloorPerimeterTint;
            data["pool_cool_tint"] = PoolCoolTint;
            data["endless"] = Endless;
            return data;
        }
    }

    /// <summary>Hero/weapon mastery block with bonus modifiers.</summary>
    public sealed class MasteryDef
    {
        public string Title;
        public string Detail;
        public Dictionary<string, float> Bonus = new Dictionary<string, float>(StringComparer.Ordinal);

        public float BonusValue(string key, float fallback = 0f)
        {
            float value;
            if (Bonus != null && Bonus.TryGetValue(key, out value))
            {
                return value;
            }
            return fallback;
        }

        public int BonusInt(string key, int fallback = 0)
        {
            float value;
            if (Bonus != null && Bonus.TryGetValue(key, out value))
            {
                return (int)value;
            }
            return fallback;
        }

        public MasteryDef Clone()
        {
            MasteryDef copy = new MasteryDef();
            copy.Title = Title;
            copy.Detail = Detail;
            copy.Bonus = new Dictionary<string, float>(StringComparer.Ordinal);
            if (Bonus != null)
            {
                foreach (KeyValuePair<string, float> pair in Bonus)
                {
                    copy.Bonus[pair.Key] = pair.Value;
                }
            }
            return copy;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> bonus = new Dictionary<string, object>(StringComparer.Ordinal);
            if (Bonus != null)
            {
                foreach (KeyValuePair<string, float> pair in Bonus)
                {
                    bonus[pair.Key] = pair.Value;
                }
            }
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["detail"] = Detail;
            data["bonus"] = bonus;
            return data;
        }
    }

    /// <summary>Hero definition ported from DZLoadoutCatalog.HEROES values.</summary>
    public sealed class HeroDef
    {
        public string Id;
        public string Title;
        public float MaxHealth;
        public float MoveSpeed;
        public int UnlockCost;
        public Color Accent;
        public float DamageMult;
        public float FireIntervalMult;
        public string Trait;
        public MasteryDef Mastery;

        public HeroDef Clone()
        {
            HeroDef copy = (HeroDef)MemberwiseClone();
            copy.Mastery = Mastery != null ? Mastery.Clone() : null;
            return copy;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["max_health"] = MaxHealth;
            data["move_speed"] = MoveSpeed;
            data["unlock_cost"] = UnlockCost;
            data["accent"] = Accent;
            data["damage_mult"] = DamageMult;
            data["fire_interval_mult"] = FireIntervalMult;
            data["trait"] = Trait;
            data["mastery"] = Mastery != null ? Mastery.ToDictionary() : null;
            return data;
        }
    }

    /// <summary>Weapon definition ported from DZLoadoutCatalog.WEAPONS values.</summary>
    public sealed class WeaponDef
    {
        public string Id;
        public string Title;
        public string Profile;
        public string Affinity;
        public int UnlockCost;
        public MasteryDef Mastery;

        public WeaponDef Clone()
        {
            WeaponDef copy = (WeaponDef)MemberwiseClone();
            copy.Mastery = Mastery != null ? Mastery.Clone() : null;
            return copy;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["profile"] = Profile;
            data["affinity"] = Affinity;
            data["unlock_cost"] = UnlockCost;
            data["mastery"] = Mastery != null ? Mastery.ToDictionary() : null;
            return data;
        }
    }

    /// <summary>Weapon handling profile ported from DZWeaponProfiles.PROFILES values.</summary>
    public sealed class WeaponProfileDef
    {
        public string Id;
        public Color MuzzleColor;
        public float MuzzleSize;
        public float RecoilKick;
        public float RecoilRecover;
        public float FlashDuration;
        public Color Tint;
        public float DamageMultiplier;
        public float ProjectileSpeedMultiplier;
        public float FireIntervalMultiplier;
        public float ProjectileScale;
        public float TrailLength;
        public float ImpactWeight;
        public float? FireIntervalCap;
        public float? FireIntervalFloor;
        public float? MultishotAdd;
        public float? MultishotCap;
        public float? MultishotSet;
        public float? SpreadMin;
        public float? SpreadMax;
        public float? SpreadSet;

        public WeaponProfileDef Clone()
        {
            return (WeaponProfileDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["muzzle_color"] = MuzzleColor;
            data["muzzle_size"] = MuzzleSize;
            data["recoil_kick"] = RecoilKick;
            data["recoil_recover"] = RecoilRecover;
            data["flash_duration"] = FlashDuration;
            data["tint"] = Tint;
            data["damage_multiplier"] = DamageMultiplier;
            data["projectile_speed_multiplier"] = ProjectileSpeedMultiplier;
            data["fire_interval_multiplier"] = FireIntervalMultiplier;
            if (FireIntervalCap.HasValue) data["fire_interval_cap"] = FireIntervalCap.Value;
            if (FireIntervalFloor.HasValue) data["fire_interval_floor"] = FireIntervalFloor.Value;
            if (MultishotAdd.HasValue) data["multishot_add"] = MultishotAdd.Value;
            if (MultishotCap.HasValue) data["multishot_cap"] = MultishotCap.Value;
            if (MultishotSet.HasValue) data["multishot_set"] = MultishotSet.Value;
            if (SpreadMin.HasValue) data["spread_min"] = SpreadMin.Value;
            if (SpreadMax.HasValue) data["spread_max"] = SpreadMax.Value;
            if (SpreadSet.HasValue) data["spread_set"] = SpreadSet.Value;
            data["projectile_scale"] = ProjectileScale;
            data["trail_length"] = TrailLength;
            data["impact_weight"] = ImpactWeight;
            return data;
        }
    }

    /// <summary>Combat upgrade entry ported from DZUpgradeCatalog.UPGRADES values.</summary>
    public sealed class UpgradeDef
    {
        public string Id;
        public string Title;
        public string Detail;
        public string Family;
        public string Rarity;
        public int MaxStacks;
        public Dictionary<string, float> Mods = new Dictionary<string, float>(StringComparer.Ordinal);
        public string Kind = "";
        public Dictionary<string, int> Requires = new Dictionary<string, int>(StringComparer.Ordinal);

        public bool IsEvolution
        {
            get { return Kind == "evolution"; }
        }

        public UpgradeDef Clone()
        {
            UpgradeDef copy = new UpgradeDef();
            copy.Id = Id;
            copy.Title = Title;
            copy.Detail = Detail;
            copy.Family = Family;
            copy.Rarity = Rarity;
            copy.MaxStacks = MaxStacks;
            copy.Kind = Kind;
            copy.Mods = new Dictionary<string, float>(StringComparer.Ordinal);
            if (Mods != null)
            {
                foreach (KeyValuePair<string, float> pair in Mods)
                {
                    copy.Mods[pair.Key] = pair.Value;
                }
            }
            copy.Requires = new Dictionary<string, int>(StringComparer.Ordinal);
            if (Requires != null)
            {
                foreach (KeyValuePair<string, int> pair in Requires)
                {
                    copy.Requires[pair.Key] = pair.Value;
                }
            }
            return copy;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> mods = new Dictionary<string, object>(StringComparer.Ordinal);
            if (Mods != null)
            {
                foreach (KeyValuePair<string, float> pair in Mods)
                {
                    mods[pair.Key] = pair.Value;
                }
            }
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["detail"] = Detail;
            data["family"] = Family;
            data["rarity"] = Rarity;
            data["max_stacks"] = MaxStacks;
            if (!string.IsNullOrEmpty(Kind))
            {
                data["kind"] = Kind;
            }
            if (Requires != null && Requires.Count > 0)
            {
                Dictionary<string, object> requires = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (KeyValuePair<string, int> pair in Requires)
                {
                    requires[pair.Key] = pair.Value;
                }
                data["requires"] = requires;
            }
            data["mods"] = mods;
            return data;
        }
    }

    /// <summary>Localized upgrade presentation block returned by UpgradeCatalog.Presentation.</summary>
    public sealed class UpgradePresentation
    {
        public string Id;
        public string Title;
        public string Detail;
        public string Family;
        public string Rarity;
        public int MaxStacks;
        public Dictionary<string, float> Mods = new Dictionary<string, float>(StringComparer.Ordinal);
        public string Kind = "";
        public Dictionary<string, int> Requires = new Dictionary<string, int>(StringComparer.Ordinal);
        public bool Boosted;
        public bool Evolution;

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["id"] = Id;
            data["title"] = Title;
            data["detail"] = Detail;
            data["family"] = Family;
            data["rarity"] = Rarity;
            data["max_stacks"] = MaxStacks;
            data["boosted"] = Boosted;
            data["evolution"] = Evolution;
            Dictionary<string, object> mods = new Dictionary<string, object>(StringComparer.Ordinal);
            if (Mods != null)
            {
                foreach (KeyValuePair<string, float> pair in Mods)
                {
                    mods[pair.Key] = pair.Value;
                }
            }
            data["mods"] = mods;
            if (!string.IsNullOrEmpty(Kind))
            {
                data["kind"] = Kind;
            }
            if (Requires != null && Requires.Count > 0)
            {
                Dictionary<string, object> requires = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (KeyValuePair<string, int> pair in Requires)
                {
                    requires[pair.Key] = pair.Value;
                }
                data["requires"] = requires;
            }
            return data;
        }
    }

    /// <summary>Daily contract definition ported from DZDailyContract.CONTRACTS entries.</summary>
    public sealed class DailyContractDef
    {
        public string Id;
        public string Title;
        public string Detail;
        public string Metric;
        public int Goal;
        public int Reward;

        public DailyContractDef Clone()
        {
            return (DailyContractDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["id"] = Id;
            data["title"] = Title;
            data["detail"] = Detail;
            data["metric"] = Metric;
            data["goal"] = Goal;
            data["reward"] = Reward;
            return data;
        }
    }

    /// <summary>Serialized daily contract state (save-profile key "daily_contract").</summary>
    public sealed class DailyContractState
    {
        public string Day = "";
        public string Id = "";
        public int Progress;
        public bool Claimed;

        public DailyContractState Clone()
        {
            return (DailyContractState)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["day"] = Day;
            data["id"] = Id;
            data["progress"] = Progress;
            data["claimed"] = Claimed;
            return data;
        }

        public static DailyContractState FromDictionary(IDictionary<string, object> raw)
        {
            DailyContractState state = new DailyContractState();
            if (raw == null)
            {
                return state;
            }
            state.Day = DzJson.GetString(raw, "day", "");
            state.Id = DzJson.GetString(raw, "id", "");
            state.Progress = DzJson.GetInt(raw, "progress", 0);
            state.Claimed = DzJson.GetBool(raw, "claimed", false);
            return state;
        }
    }

    /// <summary>Result of DailyContract.RecordRun.</summary>
    public sealed class RunContractResult
    {
        public int Scrap;
        public bool Completed;
        public DailyContractDef Contract;
        public DailyContractState State;

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["scrap"] = Scrap;
            data["completed"] = Completed;
            data["contract"] = Contract != null ? Contract.ToDictionary() : null;
            data["state"] = State != null ? State.ToDictionary() : null;
            return data;
        }
    }

    /// <summary>Threat tier definition ported from DZThreatTierCatalog.TIERS entries.</summary>
    public sealed class ThreatTierDef
    {
        public string Id;
        public string Title;
        public string Detail;
        public float DifficultyMult;
        public float RewardMult;
        public Color Accent;

        public ThreatTierDef Clone()
        {
            return (ThreatTierDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["id"] = Id;
            data["title"] = Title;
            data["detail"] = Detail;
            data["difficulty_mult"] = DifficultyMult;
            data["reward_mult"] = RewardMult;
            data["accent"] = Accent;
            return data;
        }
    }

    /// <summary>Elite affix definition ported from DZEliteAffixCatalog.AFFIXES values.</summary>
    public sealed class EliteAffixDef
    {
        public string Id;
        public string Title;
        public Color Tint;
        public float Speed;
        public float Damage;

        public EliteAffixDef Clone()
        {
            return (EliteAffixDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["tint"] = Tint;
            data["speed"] = Speed;
            data["damage"] = Damage;
            return data;
        }
    }

    /// <summary>Career milestone definition ported from DZMilestoneCatalog.MILESTONES entries.</summary>
    public sealed class MilestoneDef
    {
        public string Id;
        public string Title;
        public string Detail;
        public int Reward;

        public MilestoneDef Clone()
        {
            return (MilestoneDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["id"] = Id;
            data["title"] = Title;
            data["detail"] = Detail;
            data["reward"] = Reward;
            return data;
        }
    }

    /// <summary>Result of MilestoneCatalog.ClaimEligible.</summary>
    public sealed class MilestoneClaimResult
    {
        public List<MilestoneDef> Unlocked = new List<MilestoneDef>();
        public int Scrap;

        public Dictionary<string, object> ToDictionary()
        {
            List<object> unlocked = new List<object>();
            if (Unlocked != null)
            {
                for (int i = 0; i < Unlocked.Count; i++)
                {
                    unlocked.Add(Unlocked[i] != null ? Unlocked[i].ToDictionary() : null);
                }
            }
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["unlocked"] = unlocked;
            data["scrap"] = Scrap;
            return data;
        }
    }

    /// <summary>Workshop upgrade definition ported from DZWorkshopCatalog.UPGRADES values.</summary>
    public sealed class WorkshopUpgradeDef
    {
        public string Id;
        public string Title;
        public string Detail;
        public Color Accent;
        public bool HasAccent = true;

        public WorkshopUpgradeDef Clone()
        {
            return (WorkshopUpgradeDef)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["title"] = Title;
            data["detail"] = Detail;
            if (HasAccent)
            {
                data["accent"] = Accent;
            }
            return data;
        }
    }

    /// <summary>Per-stage best run record (save-profile key "best_runs").</summary>
    public sealed class BestRunRecord
    {
        public bool Won;
        public int Kills;
        public float TimeSec;
        public int Level = 1;

        public BestRunRecord Clone()
        {
            return (BestRunRecord)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["won"] = Won;
            data["kills"] = Kills;
            data["time_sec"] = TimeSec;
            data["level"] = Level;
            return data;
        }

        public static BestRunRecord FromDictionary(IDictionary<string, object> raw)
        {
            BestRunRecord record = new BestRunRecord();
            if (raw == null)
            {
                return record;
            }
            record.Won = DzJson.GetBool(raw, "won", false);
            record.Kills = DzJson.GetInt(raw, "kills", 0);
            record.TimeSec = DzJson.GetFloat(raw, "time_sec", 0f);
            record.Level = DzJson.GetInt(raw, "level", 1);
            return record;
        }
    }

    /// <summary>Run stats input for MetaProgression.GrantRun and DailyContract.RecordRun.</summary>
    public sealed class RunStats
    {
        public int Kills;
        public float TimeSec;
        public int Level = 1;
        public int Threat;

        public RunStats()
        {
        }

        public RunStats(int kills, float timeSec, int level, int threat)
        {
            Kills = kills;
            TimeSec = timeSec;
            Level = level;
            Threat = threat;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["kills"] = Kills;
            data["time_sec"] = TimeSec;
            data["level"] = Level;
            data["threat"] = Threat;
            return data;
        }

        public static RunStats FromDictionary(IDictionary<string, object> raw)
        {
            RunStats stats = new RunStats();
            if (raw == null)
            {
                return stats;
            }
            stats.Kills = DzJson.GetInt(raw, "kills", 0);
            stats.TimeSec = DzJson.GetFloat(raw, "time_sec", 0f);
            stats.Level = DzJson.GetInt(raw, "level", 1);
            stats.Threat = DzJson.GetInt(raw, "threat", 0);
            return stats;
        }
    }

    /// <summary>Result of MetaProgression.GrantRun (all Godot return-dictionary keys preserved).</summary>
    public sealed class RunGrantResult
    {
        public int Scrap;
        public bool FirstClear;
        public string NextStage;
        public bool NewRecord;
        public BestRunRecord BestRecord;
        public DailyContractState DailyContract;
        public int DailyReward;
        public float ThreatRewardMult;
        public int ThreatUnlocked;
        public bool ThreatUnlockedNew;
        public List<MilestoneDef> MilestonesUnlocked = new List<MilestoneDef>();
        public int MilestoneReward;

        public Dictionary<string, object> ToDictionary()
        {
            List<object> milestones = new List<object>();
            if (MilestonesUnlocked != null)
            {
                for (int i = 0; i < MilestonesUnlocked.Count; i++)
                {
                    milestones.Add(MilestonesUnlocked[i] != null ? MilestonesUnlocked[i].ToDictionary() : null);
                }
            }
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["scrap"] = Scrap;
            data["first_clear"] = FirstClear;
            data["next_stage"] = NextStage;
            data["new_record"] = NewRecord;
            data["best_record"] = BestRecord != null ? BestRecord.ToDictionary() : new Dictionary<string, object>();
            data["daily_contract"] = DailyContract != null ? DailyContract.ToDictionary() : new Dictionary<string, object>();
            data["daily_reward"] = DailyReward;
            data["threat_reward_mult"] = ThreatRewardMult;
            data["threat_unlocked"] = ThreatUnlocked;
            data["threat_unlocked_new"] = ThreatUnlockedNew;
            data["milestones_unlocked"] = milestones;
            data["milestone_reward"] = MilestoneReward;
            return data;
        }
    }

    /// <summary>Persistent account save profile matching godot/scripts/SaveProfile.gd (version 1).</summary>
    public sealed class SaveProfileData
    {
        public int Version = 1;
        public int Scrap;
        public List<string> ClearedStages = new List<string>();
        public string SelectedStage = "quarantine_yard";
        public List<string> UnlockedHeroes = new List<string> { "rook" };
        public string SelectedHero = "rook";
        public Dictionary<string, int> HeroLevels = new Dictionary<string, int>(StringComparer.Ordinal);
        public List<string> UnlockedWeapons = new List<string> { "vanguard" };
        public string SelectedWeapon = "vanguard";
        public Dictionary<string, int> WeaponLevels = new Dictionary<string, int>(StringComparer.Ordinal);
        public Dictionary<string, BestRunRecord> BestRuns = new Dictionary<string, BestRunRecord>(StringComparer.Ordinal);
        public Dictionary<string, int> WorkshopLevels = new Dictionary<string, int>(StringComparer.Ordinal);
        public DailyContractState DailyContract = new DailyContractState();
        public Dictionary<string, int> ThreatUnlocked = new Dictionary<string, int>(StringComparer.Ordinal);
        public int SelectedThreat;
        public List<string> Milestones = new List<string>();
        public bool TutorialSeen;
        public int LastSeenUnix;

        public Dictionary<string, object> ToDictionary()
        {
            List<object> cleared = new List<object>();
            if (ClearedStages != null)
            {
                for (int i = 0; i < ClearedStages.Count; i++)
                {
                    cleared.Add(ClearedStages[i]);
                }
            }
            List<object> heroes = new List<object>();
            if (UnlockedHeroes != null)
            {
                for (int i = 0; i < UnlockedHeroes.Count; i++)
                {
                    heroes.Add(UnlockedHeroes[i]);
                }
            }
            List<object> weapons = new List<object>();
            if (UnlockedWeapons != null)
            {
                for (int i = 0; i < UnlockedWeapons.Count; i++)
                {
                    weapons.Add(UnlockedWeapons[i]);
                }
            }
            Dictionary<string, object> heroLevels = new Dictionary<string, object>(StringComparer.Ordinal);
            if (HeroLevels != null)
            {
                foreach (KeyValuePair<string, int> pair in HeroLevels)
                {
                    heroLevels[pair.Key] = pair.Value;
                }
            }
            Dictionary<string, object> weaponLevels = new Dictionary<string, object>(StringComparer.Ordinal);
            if (WeaponLevels != null)
            {
                foreach (KeyValuePair<string, int> pair in WeaponLevels)
                {
                    weaponLevels[pair.Key] = pair.Value;
                }
            }
            Dictionary<string, object> bestRuns = new Dictionary<string, object>(StringComparer.Ordinal);
            if (BestRuns != null)
            {
                foreach (KeyValuePair<string, BestRunRecord> pair in BestRuns)
                {
                    if (pair.Value != null)
                    {
                        bestRuns[pair.Key] = pair.Value.ToDictionary();
                    }
                }
            }
            Dictionary<string, object> workshopLevels = new Dictionary<string, object>(StringComparer.Ordinal);
            if (WorkshopLevels != null)
            {
                foreach (KeyValuePair<string, int> pair in WorkshopLevels)
                {
                    workshopLevels[pair.Key] = pair.Value;
                }
            }
            Dictionary<string, object> threatUnlocked = new Dictionary<string, object>(StringComparer.Ordinal);
            if (ThreatUnlocked != null)
            {
                foreach (KeyValuePair<string, int> pair in ThreatUnlocked)
                {
                    threatUnlocked[pair.Key] = pair.Value;
                }
            }
            List<object> milestones = new List<object>();
            if (Milestones != null)
            {
                for (int i = 0; i < Milestones.Count; i++)
                {
                    milestones.Add(Milestones[i]);
                }
            }

            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["version"] = Version;
            data["scrap"] = Scrap;
            data["cleared_stages"] = cleared;
            data["selected_stage"] = SelectedStage;
            data["unlocked_heroes"] = heroes;
            data["selected_hero"] = SelectedHero;
            data["hero_levels"] = heroLevels;
            data["unlocked_weapons"] = weapons;
            data["selected_weapon"] = SelectedWeapon;
            data["weapon_levels"] = weaponLevels;
            data["best_runs"] = bestRuns;
            data["workshop_levels"] = workshopLevels;
            data["daily_contract"] = DailyContract != null ? DailyContract.ToDictionary() : new DailyContractState().ToDictionary();
            data["threat_unlocked"] = threatUnlocked;
            data["selected_threat"] = SelectedThreat;
            data["milestones"] = milestones;
            data["tutorial_seen"] = TutorialSeen;
            data["last_seen_unix"] = LastSeenUnix;
            return data;
        }

        public static SaveProfileData FromDictionary(IDictionary<string, object> raw)
        {
            SaveProfileData profile = new SaveProfileData();
            if (raw == null)
            {
                return profile;
            }
            profile.Version = DzJson.GetInt(raw, "version", 1);
            profile.Scrap = DzJson.GetInt(raw, "scrap", 0);
            profile.ClearedStages = DzJson.GetStringList(raw, "cleared_stages");
            profile.SelectedStage = DzJson.GetString(raw, "selected_stage", "quarantine_yard");
            profile.UnlockedHeroes = DzJson.GetStringList(raw, "unlocked_heroes");
            profile.SelectedHero = DzJson.GetString(raw, "selected_hero", "rook");
            profile.HeroLevels = ReadIntDictionary(DzJson.GetObject(raw, "hero_levels"));
            profile.UnlockedWeapons = DzJson.GetStringList(raw, "unlocked_weapons");
            profile.SelectedWeapon = DzJson.GetString(raw, "selected_weapon", "vanguard");
            profile.WeaponLevels = ReadIntDictionary(DzJson.GetObject(raw, "weapon_levels"));
            profile.BestRuns = ReadBestRuns(DzJson.GetObject(raw, "best_runs"));
            profile.WorkshopLevels = ReadIntDictionary(DzJson.GetObject(raw, "workshop_levels"));
            profile.DailyContract = DailyContractState.FromDictionary(DzJson.GetObject(raw, "daily_contract"));
            profile.ThreatUnlocked = ReadIntDictionary(DzJson.GetObject(raw, "threat_unlocked"));
            profile.SelectedThreat = DzJson.GetInt(raw, "selected_threat", 0);
            profile.Milestones = DzJson.GetStringList(raw, "milestones");
            profile.TutorialSeen = DzJson.GetBool(raw, "tutorial_seen", false);
            profile.LastSeenUnix = DzJson.GetInt(raw, "last_seen_unix", 0);
            return profile;
        }

        public SaveProfileData Clone()
        {
            return FromDictionary(ToDictionary());
        }

        private static Dictionary<string, int> ReadIntDictionary(Dictionary<string, object> raw)
        {
            Dictionary<string, int> result = new Dictionary<string, int>(StringComparer.Ordinal);
            if (raw == null)
            {
                return result;
            }
            foreach (KeyValuePair<string, object> pair in raw)
            {
                Dictionary<string, object> single = new Dictionary<string, object>(StringComparer.Ordinal);
                single["value"] = pair.Value;
                result[pair.Key] = DzJson.GetInt(single, "value", 0);
            }
            return result;
        }

        private static Dictionary<string, BestRunRecord> ReadBestRuns(Dictionary<string, object> raw)
        {
            Dictionary<string, BestRunRecord> result = new Dictionary<string, BestRunRecord>(StringComparer.Ordinal);
            if (raw == null)
            {
                return result;
            }
            foreach (KeyValuePair<string, object> pair in raw)
            {
                Dictionary<string, object> entry = pair.Value as Dictionary<string, object>;
                if (entry != null)
                {
                    result[pair.Key] = BestRunRecord.FromDictionary(entry);
                }
            }
            return result;
        }
    }
}
