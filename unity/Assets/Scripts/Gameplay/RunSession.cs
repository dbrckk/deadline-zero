using System;
using System.Collections.Generic;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Run state ported from Main.gd (elapsed, kills, level/xp/xp_next, pending upgrades, reroll,
    /// kill-chain overdrive, boss timers, sector surge, victory beat 1.05 s, win/loss, pause,
    /// pressure phases) plus the static loadout handoff of RunSession.gd (DZRunSession).
    /// </summary>
    public class RunSession
    {
        public const int START_LEVEL = 1;
        public const int START_XP = 0;
        public const int START_XP_NEXT = 10;
        public const float XP_NEXT_MULTIPLIER = 1.24f;
        public const float XP_NEXT_FLAT = 4f;
        public const int START_UPGRADE_REROLLS = 1;

        public const float KILL_CHAIN_WINDOW = 1.8f;
        public const int OVERDRIVE_CHAIN_THRESHOLD = 5;
        public const float OVERDRIVE_FIELD_CACHE_WINDOW = 7.5f;

        public const float BOSS_INTERVAL = 75f;
        public const float BOSS_RETRY_DELAY = 15f;
        public const float BOSS_BANNER_SECONDS = 3.2f;
        public const float BOSS_DEFEAT_RELIEF_DURATION = 2.2f;
        public const float VICTORY_BEAT_SECONDS = 1.05f;

        public const float SECTOR_SURGE_FIRST_DELAY = 28f;
        public const float SECTOR_SURGE_INTERVAL = 46f;
        public const float SECTOR_SURGE_BANNER_SECONDS = 2.4f;

        public static readonly string[] PressurePhases = { "BREACH", "SURGE", "PRESSURE", "OVERRUN", "EXTINCTION" };
        public static readonly float[] PressureStartTimes = { 0f, 45f, 90f, 150f, 225f };
        public static readonly int[] PressureMaxEnemies = { 78, 88, 98, 110, 118 };

        // ---- Static loadout handoff (godot/scripts/RunSession.gd) ----
        public static bool Active { get; private set; }
        public static string StageId { get; private set; } = "";
        public static string HeroId { get; private set; } = "rook";
        public static string WeaponId { get; private set; } = "vanguard";
        public static int HeroLevel { get; private set; }
        public static int WeaponLevel { get; private set; }
        public static Dictionary<string, int> WorkshopLevels { get; private set; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public static int ThreatLevel { get; private set; }

        public static void Begin(SaveProfileData profile)
        {
            Active = true;
            SaveProfileData source = profile ?? new SaveProfileData();
            StageId = string.IsNullOrEmpty(source.SelectedStage) ? StageCatalog.FirstId() : source.SelectedStage;
            HeroId = string.IsNullOrEmpty(source.SelectedHero) ? "rook" : source.SelectedHero;
            WeaponId = string.IsNullOrEmpty(source.SelectedWeapon) ? "vanguard" : source.SelectedWeapon;
            int heroLevel;
            HeroLevel = source.HeroLevels != null && source.HeroLevels.TryGetValue(HeroId, out heroLevel) ? heroLevel : 0;
            int weaponLevel;
            WeaponLevel = source.WeaponLevels != null && source.WeaponLevels.TryGetValue(WeaponId, out weaponLevel) ? weaponLevel : 0;
            WorkshopLevels = source.WorkshopLevels != null
                ? new Dictionary<string, int>(source.WorkshopLevels, StringComparer.Ordinal)
                : new Dictionary<string, int>(StringComparer.Ordinal);
            ThreatLevel = ThreatTierCatalog.SelectedIndex(source, StageId);
        }

        public static void Begin(IDictionary<string, object> profile)
        {
            Begin(SaveProfileData.FromDictionary(profile));
        }

        public static void Clear()
        {
            Active = false;
            StageId = "";
            HeroId = "rook";
            WeaponId = "vanguard";
            HeroLevel = 0;
            WeaponLevel = 0;
            WorkshopLevels = new Dictionary<string, int>(StringComparer.Ordinal);
            ThreatLevel = 0;
        }

        // ---- Instance run state ----
        /// <summary>When true, Pause()/Resume() drives Time.timeScale (Godot get_tree().paused).</summary>
        public bool PauseDrivesTimeScale = true;

        public PlayerController Player { get; private set; }
        public UpgradeRuntime Upgrades { get; private set; }
        public StageDef Stage { get; private set; }

        /// <summary>Instance mirror of RunSession.StageId (static handoff keeps the Godot name).</summary>
        public string RunStageId { get; private set; } = "";

        /// <summary>Instance mirror of RunSession.ThreatLevel (static handoff keeps the Godot name).</summary>
        public int RunThreatLevel { get; private set; }

        public float Elapsed { get; private set; }
        public int Kills { get; private set; }
        public int Level { get; private set; } = START_LEVEL;
        public int Xp { get; private set; } = START_XP;
        public int XpNext { get; private set; } = START_XP_NEXT;

        public bool GameOver { get; private set; }
        public bool RunWon { get; private set; }
        public bool VictoryPending { get; private set; }
        public float VictoryBeatLeft { get; private set; }
        public Vector3 VictoryFocusPosition { get; private set; }
        public bool VictoryFocusValid { get; private set; }

        public bool StageBossSpawned { get; private set; }
        public float NextBossTime { get; private set; } = BOSS_INTERVAL;
        public float BossBannerTimer { get; private set; }
        public float BossDefeatReliefLeft { get; private set; }

        public float SectorSurgeClock { get; private set; } = SECTOR_SURGE_FIRST_DELAY;
        public float SectorSurgeBannerLeft { get; private set; }

        public List<UpgradePresentation> PendingUpgrades { get; private set; } = new List<UpgradePresentation>();
        public int UpgradeRerolls { get; private set; } = START_UPGRADE_REROLLS;

        public int KillChain { get; private set; }
        public float KillChainLeft { get; private set; }
        public bool OverdriveActive { get; private set; }
        public bool Paused { get; private set; }

        /// <summary>RunDirector.gd pressure phase name for the current elapsed time.</summary>
        public string Pressure
        {
            get { return PressurePhaseFor(Elapsed); }
        }

        public int PressurePhaseIndex
        {
            get { return PressureIndexFor(Elapsed); }
        }

        public int MaxEnemies
        {
            get { return PressureMaxEnemies[PressurePhaseIndex - 1]; }
        }

        public float DifficultyMultiplier
        {
            get { return Stage != null ? Stage.DifficultyMultiplier : 1f; }
        }

        public event Action<int, int> XpChanged;
        public event Action<int, int> LevelUp;
        public event Action<IReadOnlyList<UpgradePresentation>, int> UpgradesOffered;
        public event Action<string, bool> UpgradeChosen;
        public event Action<int> KillChainChanged;
        public event Action<int> ChainMilestone;
        public event Action<bool> OverdriveChanged;
        public event Action<int, Vector3> EnemyKilled;
        public event Action<bool> RunEnded;
        public event Action<bool> PauseChanged;
        public event Action BossSpawnDue;
        public event Action SectorSurgeDue;
        public event Action VictoryBeatStarted;

        public RunSession(StageDef stage = null)
            : this(null, null, stage)
        {
        }

        public RunSession(PlayerController player, UpgradeRuntime upgrades, StageDef stage = null)
        {
            int threatIndex = Active ? ThreatLevel : 0;
            string stageKey = Active && !string.IsNullOrEmpty(StageId) ? StageId : StageCatalog.FirstId();
            Stage = stage ?? StageCatalog.Stage(stageKey);
            RunStageId = !string.IsNullOrEmpty(stageKey) ? stageKey : (Stage != null ? Stage.Id : "");
            RunThreatLevel = threatIndex;
            ThreatTierDef tier = ThreatTierCatalog.Tier(threatIndex);
            if (Stage != null)
            {
                Stage.DifficultyMultiplier *= tier.DifficultyMult;
            }
            Bind(player, upgrades);
        }

        /// <summary>Attaches the player/upgrade runtime (GameRoot calls this when wiring the run).</summary>
        public void Bind(PlayerController player, UpgradeRuntime upgrades)
        {
            if (Player != null)
            {
                Player.Died -= OnPlayerDied;
            }
            Player = player;
            Upgrades = upgrades;
            if (Upgrades != null && Upgrades.Player == null)
            {
                Upgrades.Player = Player;
            }
            if (Player != null)
            {
                Player.Level = Level;
                Player.Died += OnPlayerDied;
            }
        }

        public static string PressurePhaseFor(float elapsed)
        {
            return PressurePhases[PressureIndexFor(elapsed) - 1];
        }

        /// <summary>1-based phase index matching RunDirector.phase_index.</summary>
        public static int PressureIndexFor(float elapsed)
        {
            int index = 1;
            for (int i = 0; i < PressureStartTimes.Length; i++)
            {
                if (elapsed >= PressureStartTimes[i])
                {
                    index = i + 1;
                }
                else
                {
                    break;
                }
            }
            return index;
        }

        public static float PressureStartFor(float elapsed)
        {
            return PressureStartTimes[PressureIndexFor(elapsed) - 1];
        }

        /// <summary>
        /// Advances run timers (Main._physics_process). GameRoot calls this every frame while
        /// unpaused; <paramref name="activeBossAlive"/> gates the 75 s boss retry timer.
        /// </summary>
        public void Advance(float delta, bool activeBossAlive = false)
        {
            if (GameOver || Paused)
            {
                return;
            }
            Elapsed += delta;
            BossBannerTimer = Mathf.Max(0f, BossBannerTimer - delta);
            BossDefeatReliefLeft = Mathf.Max(0f, BossDefeatReliefLeft - delta);
            SectorSurgeBannerLeft = Mathf.Max(0f, SectorSurgeBannerLeft - delta);
            TickKillChain(delta);

            if (!StageBossSpawned)
            {
                SectorSurgeClock -= delta;
                if (SectorSurgeClock <= 0f)
                {
                    SectorSurgeClock += SECTOR_SURGE_INTERVAL;
                    Action surge = SectorSurgeDue;
                    if (surge != null)
                    {
                        surge();
                    }
                }
            }

            if (Elapsed >= NextBossTime && activeBossAlive)
            {
                NextBossTime = Elapsed + BOSS_RETRY_DELAY;
            }
            if (!StageBossSpawned && Stage != null && Elapsed >= Stage.BossAt)
            {
                StageBossSpawned = true;
                BossBannerTimer = BOSS_BANNER_SECONDS;
                Action due = BossSpawnDue;
                if (due != null)
                {
                    due();
                }
            }
            if (VictoryPending)
            {
                VictoryBeatLeft = Mathf.Max(0f, VictoryBeatLeft - delta);
                if (VictoryBeatLeft <= 0f)
                {
                    FinishRun(true);
                }
                return;
            }
        }

        private void TickKillChain(float delta)
        {
            if (KillChainLeft <= 0f)
            {
                return;
            }
            KillChainLeft = Mathf.Max(0f, KillChainLeft - Mathf.Max(delta, 0f));
            if (KillChainLeft <= 0f)
            {
                KillChain = 0;
                Action<int> chain = KillChainChanged;
                if (chain != null)
                {
                    chain(0);
                }
                SyncOverdrive();
            }
        }

        /// <summary>Main._on_enemy_died kill bookkeeping (heal on kill, chain, overdrive, pickup hook).</summary>
        public void RegisterKill(int xpValue, Vector3 at)
        {
            if (GameOver)
            {
                return;
            }
            Kills += 1;
            if (Player != null && Player.HealOnKill > 0f)
            {
                Player.Heal(Player.HealOnKill);
            }
            KillChain = KillChainLeft > 0f ? KillChain + 1 : 1;
            KillChainLeft = KILL_CHAIN_WINDOW;
            Action<int> chain = KillChainChanged;
            if (chain != null)
            {
                chain(KillChain);
            }
            if (KillChain >= OVERDRIVE_CHAIN_THRESHOLD && KillChain % OVERDRIVE_CHAIN_THRESHOLD == 0)
            {
                Action<int> milestone = ChainMilestone;
                if (milestone != null)
                {
                    milestone(KillChain);
                }
            }
            SyncOverdrive();
            Action<int, Vector3> killed = EnemyKilled;
            if (killed != null)
            {
                killed(xpValue, at);
            }
        }

        /// <summary>Main._on_field_cache_collected: 7.5 s overdrive floor and chain floor of 5.</summary>
        public void ActivateFieldCacheOverdrive()
        {
            KillChain = Mathf.Max(KillChain, OVERDRIVE_CHAIN_THRESHOLD);
            KillChainLeft = Mathf.Max(KillChainLeft, OVERDRIVE_FIELD_CACHE_WINDOW);
            Action<int> chain = KillChainChanged;
            if (chain != null)
            {
                chain(KillChain);
            }
            SyncOverdrive();
        }

        private void SyncOverdrive()
        {
            bool active = KillChain >= OVERDRIVE_CHAIN_THRESHOLD && KillChainLeft > 0f && !GameOver;
            if (active == OverdriveActive)
            {
                return;
            }
            OverdriveActive = active;
            if (Player != null)
            {
                Player.SetOverdrive(active);
            }
            Action<bool> handler = OverdriveChanged;
            if (handler != null)
            {
                handler(active);
            }
        }

        /// <summary>Main._on_xp_collected: applies player XP gain multiplier, banks XP and checks level-up.</summary>
        public int CollectXp(int amount)
        {
            if (GameOver)
            {
                return 0;
            }
            int gained = amount;
            if (Player != null)
            {
                gained = RoundAway(amount * Player.XpGainMultiplier);
            }
            Xp += gained;
            Action<int, int> xpChanged = XpChanged;
            if (xpChanged != null)
            {
                xpChanged(Xp, XpNext);
            }
            TryOfferBankedLevelUp();
            return gained;
        }

        /// <summary>Main._try_offer_banked_level_up: 10 → level 2, xp_next = round(xp_next * 1.24 + 4).</summary>
        public bool TryOfferBankedLevelUp()
        {
            if (GameOver || PendingUpgrades.Count > 0 || Xp < XpNext)
            {
                return false;
            }
            Xp -= XpNext;
            Level += 1;
            XpNext = RoundAway((float)XpNext * XP_NEXT_MULTIPLIER + XP_NEXT_FLAT);
            if (Player != null)
            {
                Player.Level = Level;
            }
            Action<int, int> xpChanged = XpChanged;
            if (xpChanged != null)
            {
                xpChanged(Xp, XpNext);
            }
            Action<int, int> levelUp = LevelUp;
            if (levelUp != null)
            {
                levelUp(Level, XpNext);
            }
            OfferUpgrade();
            return true;
        }

        /// <summary>Main._offer_upgrade: clears pending, rolls 3, pauses the simulation.</summary>
        public bool OfferUpgrade()
        {
            PendingUpgrades.Clear();
            if (Player == null || Upgrades == null)
            {
                return false;
            }
            if (!PopulateUpgradeOffer(null))
            {
                return false;
            }
            SetPaused(true);
            RaiseUpgradesOffered();
            return true;
        }

        private bool PopulateUpgradeOffer(IList<string> previousIds)
        {
            PendingUpgrades.Clear();
            if (Player == null || Upgrades == null)
            {
                return false;
            }
            List<UpgradePresentation> choices = Upgrades.RollChoices(Level, UpgradeRuntime.OFFER_COUNT, previousIds);
            for (int i = 0; i < choices.Count; i++)
            {
                PendingUpgrades.Add(choices[i]);
            }
            return PendingUpgrades.Count > 0;
        }

        /// <summary>Main._on_upgrade_reroll_requested: spends the single run token, keeps pause.</summary>
        public bool RerollUpgrades()
        {
            if (GameOver || PendingUpgrades.Count == 0 || UpgradeRerolls <= 0 || Player == null || Upgrades == null)
            {
                return false;
            }
            List<string> previousIds = new List<string>();
            for (int i = 0; i < PendingUpgrades.Count; i++)
            {
                previousIds.Add(PendingUpgrades[i].Id);
            }
            UpgradeRerolls -= 1;
            if (!PopulateUpgradeOffer(previousIds))
            {
                PendingUpgrades.Clear();
                SetPaused(false);
                return false;
            }
            SetPaused(true);
            RaiseUpgradesOffered();
            return true;
        }

        /// <summary>Main._on_upgrade_chosen: applies the upgrade and chains banked level-ups.</summary>
        public string ChooseUpgrade(int index)
        {
            if (index < 0 || index >= PendingUpgrades.Count)
            {
                return null;
            }
            string chosenId = PendingUpgrades[index].Id;
            bool isEvolution = UpgradeCatalog.IsEvolution(chosenId);
            if (Upgrades != null && Player != null)
            {
                Upgrades.ApplyUpgrade(Player, chosenId);
            }
            else if (Player != null)
            {
                Player.ApplyUpgrade(chosenId);
            }
            PendingUpgrades.Clear();
            Action<string, bool> chosen = UpgradeChosen;
            if (chosen != null)
            {
                chosen(chosenId, isEvolution);
            }
            bool chained = TryOfferBankedLevelUp();
            if (!chained || PendingUpgrades.Count == 0)
            {
                SetPaused(false);
            }
            return chosenId;
        }

        private void RaiseUpgradesOffered()
        {
            Action<IReadOnlyList<UpgradePresentation>, int> handler = UpgradesOffered;
            if (handler != null)
            {
                handler(PendingUpgrades, UpgradeRerolls);
            }
        }

        /// <summary>Main._on_pause_requested: refused on game over or while choosing an upgrade.</summary>
        public bool Pause()
        {
            if (GameOver || PendingUpgrades.Count > 0)
            {
                return false;
            }
            SetPaused(true);
            return true;
        }

        /// <summary>Main._on_resume_requested.</summary>
        public bool Resume()
        {
            if (GameOver || PendingUpgrades.Count > 0)
            {
                return false;
            }
            SetPaused(false);
            return true;
        }

        public void ForceResume()
        {
            SetPaused(false);
        }

        private void SetPaused(bool value)
        {
            if (Paused == value)
            {
                return;
            }
            Paused = value;
            if (PauseDrivesTimeScale)
            {
                Time.timeScale = value ? 0f : 1f;
            }
            Action<bool> handler = PauseChanged;
            if (handler != null)
            {
                handler(value);
            }
        }

        /// <summary>Main._on_boss_health_changed: refresh the retry window once the boss dies.</summary>
        public void NotifyBossHealthChanged(float current, float maximum)
        {
            if (current <= 0f)
            {
                NextBossTime = Mathf.Max(NextBossTime, Elapsed + BOSS_RETRY_DELAY);
            }
        }

        /// <summary>Main victory branch: starts the 1.05 s victory beat when the sector boss dies.</summary>
        public bool NotifyBossDied(Vector3 bossPosition)
        {
            if (GameOver || !StageBossSpawned || VictoryPending)
            {
                return false;
            }
            VictoryPending = true;
            VictoryBeatLeft = VICTORY_BEAT_SECONDS;
            VictoryFocusPosition = bossPosition;
            VictoryFocusValid = true;
            Action handler = VictoryBeatStarted;
            if (handler != null)
            {
                handler();
            }
            return true;
        }

        /// <summary>Main._trigger_sector_surge only arms the banner when at least one enemy spawned.</summary>
        public void MarkSectorSurgeTriggered()
        {
            SectorSurgeBannerLeft = SECTOR_SURGE_BANNER_SECONDS;
        }

        public void NotifyPlayerDied()
        {
            FinishRun(false);
        }

        private void OnPlayerDied()
        {
            FinishRun(false);
        }

        public void FinishRun(bool won)
        {
            if (GameOver)
            {
                return;
            }
            GameOver = true;
            RunWon = won;
            VictoryPending = false;
            VictoryBeatLeft = 0f;
            VictoryFocusValid = false;
            SyncOverdrive();
            SetPaused(false);
            Action<bool> handler = RunEnded;
            if (handler != null)
            {
                handler(won);
            }
        }

        public void ResetRerolls()
        {
            UpgradeRerolls = START_UPGRADE_REROLLS;
        }

        private static int RoundAway(float value)
        {
            return (int)Math.Round((double)value, 0, MidpointRounding.AwayFromZero);
        }
    }
}
