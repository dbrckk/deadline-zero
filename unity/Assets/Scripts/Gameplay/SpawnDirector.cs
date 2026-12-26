using System;
using System.Collections.Generic;
using DeadlineZero.Core;
using DeadlineZero.Data;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Run spawning / boss / surge / bounty / victory flow ported from godot/scripts/Main.gd
    /// (_physics_process gating, _spawn_enemy, _trigger_sector_surge, _spawn_elite_bounty,
    /// _begin_victory_beat). The run layer owns the clock: call <see cref="Tick"/> once per
    /// physics step with the survivor level. HUD, audio and VFX subscribe to the events.
    /// </summary>
    public sealed class SpawnDirector
    {
        public const float BossInterval = 75f;
        public const float BossRetryDelay = 15f;
        public const float BossRevealDuration = 1.15f;
        public const float BossRevealFocus = 0.58f;
        public const float BossRevealFovDelta = 5.5f;
        public const float BossBannerSeconds = 3.2f;
        public const float BossDefeatReliefDuration = 2.2f;
        public const float VictoryBeatSeconds = 1.05f;
        public const float EndlessBossInterval = 65f;
        public const float VictoryReliefExtra = 0.90f;
        public const float SectorSurgeFirstDelay = 28f;
        public const float SectorSurgeInterval = 46f;
        public const float SectorSurgeBannerSeconds = 2.4f;
        public const float EliteAffixToastCooldown = 8f;
        public const float DirectorRefreshInterval = 0.25f;
        public const float SpawnArenaHalfExtent = 34f;
        public const float SpawnRadiusMin = 9f;
        public const float SpawnRadiusMax = 13f;
        public const float SpawnSafeRadiusMin = 12f;
        public const float SpawnSafeRadiusMax = 18f;
        public const float BossTimeoutSpawnClock = 999f;
        public const float DefaultBossAt = 300f;

        private readonly RunDirector _runDirector = new RunDirector();
        private readonly System.Random _rng;
        private DirectorProfile _profile;
        private StageDef _stage;
        private float _directorRefreshClock;
        private float _eliteAffixToastClock;

        public SpawnDirector(Transform spawnTarget, int threatLevel = 0, int? seed = null)
        {
            Target = spawnTarget;
            ThreatLevel = Mathf.Max(threatLevel, 0);
            _rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            EnemySpatialIndex = new SpatialHash<Enemy>(4f);
            Bounty = new BountyController();
            Bounty.SpawnElite = delegate { return SpawnEnemy("elite", true); };
            Bounty.HasFieldCache = delegate { return HasFieldCache != null && HasFieldCache(); };
            Bounty.BountySpawned += delegate (Enemy enemy) { BountySpawned?.Invoke(enemy); };
            Bounty.BountyClaimed += delegate (Enemy enemy, Vector3 at) { BountyClaimed?.Invoke(enemy, at); };
            Bounty.RewardBurstRequested += delegate (Vector3 at) { BountyRewardBurst?.Invoke(at); };
            Bounty.FieldCacheRequested += delegate { BountyFieldCacheRequested?.Invoke(); };
            Bounty.ToastRequested += delegate (string title, string detail, string tag) { ToastRequested?.Invoke(title, detail, tag); };
            Bounty.CueRequested += delegate (string key, float volumeDb) { CueRequested?.Invoke(key, volumeDb); };
            _profile = _runDirector.Profile(0f, 1);
            MaxEnemies = _profile.MaxEnemies;
            StageId = DzStageFallbackId;
        }

        public const string DzStageFallbackId = "quarantine_yard";

        // --- Configuration ---
        public Transform Target { get; set; }
        public Transform EnemyRoot { get; set; }
        public int ThreatLevel { get; private set; }
        public string StageId { get; private set; }
        public bool GameOver { get; set; }
        public Func<bool> HasFieldCache { get; set; }
        public BountyController Bounty { get; private set; }
        public SpatialHash<Enemy> EnemySpatialIndex { get; private set; }
        /// <summary>When true, harrier_shot events spawn a pooled hostile bolt on the player.</summary>
        public bool SpawnHostileProjectiles { get; set; } = true;
        /// <summary>Optional hostile bolt spawner override (origin, targetPoint, player, damage).</summary>
        public Func<Vector3, Vector3, PlayerController, float, int> HostileProjectileSpawner;
        /// <summary>Optional custom enemy factory (kind, difficulty, position, affix, bounty).</summary>
        public Func<string, float, Vector3, string, bool, Enemy> CreateEnemy;

        // --- Run clock state ---
        public float Elapsed { get; private set; }
        public int Level { get; private set; } = 1;
        public DirectorProfile Profile { get { return _profile; } }
        public int MaxEnemies { get; private set; }
        public float SpawnClock { get; private set; }
        public float NextBossTime { get; private set; } = BossInterval;
        public float BossBannerTimer { get; private set; }
        public float BossDefeatReliefLeft { get; private set; }
        public float SectorSurgeClock { get; private set; } = SectorSurgeFirstDelay;
        public float SectorSurgeBannerLeft { get; private set; }
        public float EliteAffixToastClock { get { return _eliteAffixToastClock; } }
        public bool StageBossSpawned { get; private set; }
        public Enemy CurrentBoss { get; private set; }
        public bool VictoryPending { get; private set; }
        public float VictoryBeatLeft { get; private set; }
        public Vector3 VictoryFocusPosition { get; private set; }
        public bool VictoryFocusValid { get; private set; }
        public float BossRevealLeft { get; private set; }
        public Enemy BossRevealTarget { get; private set; }
        public bool RunWon { get; private set; }
        public bool RunEnded { get; private set; }
        public int EndlessCycle { get; private set; }
        public bool IsEndless
        {
            get { return _stage != null && _stage.Endless; }
        }

        public StageDef Stage { get { return _stage; } }

        public bool HasActiveBoss()
        {
            return CurrentBoss != null && !CurrentBoss.Dead;
        }

        public bool HasBountyTarget()
        {
            return Bounty != null && Bounty.Target != null;
        }

        // --- Events (HUD / audio / VFX) ---
        public event Action<Enemy> EnemySpawned;
        public event Action<Enemy, int, Vector3> EnemyDied;
        public event Action<Enemy, Vector3, bool, bool, bool> EnemyImpact;
        public event Action<Enemy, Vector3, float> EnemyHarrierShot;
        public event Action<Enemy, Vector3, float> EnemyAttackImpact;
        public event Action<Enemy> BossSpawned;
        /// <summary>Boss reveal callback: focus the camera/FOV on the new boss for BossRevealDuration.</summary>
        public event Action<Enemy> BossRevealed;
        public event Action<float, float> BossHealthChanged;
        public event Action<int, Vector3> BossPhaseChanged;
        public event Action<Enemy, Vector3> BossDefeated;
        public event Action<Enemy, Vector3, float, float, float> BossAftershock;
        public event Action<Enemy> BountySpawned;
        public event Action<Enemy, Vector3> BountyClaimed;
        public event Action<Vector3> BountyRewardBurst;
        public event Action BountyFieldCacheRequested;
        public event Action<string, string, string> ToastRequested;
        public event Action<string, float> CueRequested;
        public event Action<string[]> SectorSurgeTriggered;
        public event Action<Vector3> VictoryBeatStarted;
        public event Action RunWonEvent;

        // --- Stage / lifecycle ---

        public void ConfigureStage(StageDef stage, int threatLevel = 0)
        {
            _stage = stage != null ? stage.Clone() : null;
            ThreatLevel = Mathf.Max(threatLevel, 0);
            _runDirector.ConfigureStage(_stage);
            StageId = _stage != null && !string.IsNullOrEmpty(_stage.Id) ? _stage.Id : DzStageFallbackId;
            ResetRun();
        }

        public void ResetRun()
        {
            Elapsed = 0f;
            Level = 1;
            SpawnClock = 0f;
            NextBossTime = IsEndless ? BossAt : BossInterval;
            BossBannerTimer = 0f;
            BossDefeatReliefLeft = 0f;
            EndlessCycle = 0;
            SectorSurgeClock = SectorSurgeFirstDelay;
            SectorSurgeBannerLeft = 0f;
            StageBossSpawned = false;
            CurrentBoss = null;
            BossRevealTarget = null;
            BossRevealLeft = 0f;
            VictoryPending = false;
            VictoryBeatLeft = 0f;
            VictoryFocusPosition = Vector3.zero;
            VictoryFocusValid = false;
            RunWon = false;
            RunEnded = false;
            GameOver = false;
            _directorRefreshClock = 0f;
            _eliteAffixToastClock = 0f;
            _profile = _runDirector.Profile(Elapsed, Level);
            MaxEnemies = _profile.MaxEnemies;
            EnemySpatialIndex.Clear();
            if (Bounty != null)
            {
                Bounty.ResetRun();
            }
        }

        public float BossAt
        {
            get { return _stage != null ? _stage.BossAt : DefaultBossAt; }
        }

        // --- Per-step tick (Main.gd _physics_process) ---

        public void Tick(float delta, int level)
        {
            if (RunEnded || GameOver)
            {
                return;
            }
            Elapsed += delta;
            Level = Mathf.Max(level, 1);
            _directorRefreshClock -= delta;
            if (_directorRefreshClock <= 0f)
            {
                _directorRefreshClock = DirectorRefreshInterval;
                _profile = _runDirector.Profile(Elapsed, Level);
                MaxEnemies = _profile.MaxEnemies;
            }
            BossBannerTimer = Mathf.Max(0f, BossBannerTimer - delta);
            _eliteAffixToastClock = Mathf.Max(0f, _eliteAffixToastClock - delta);
            BossDefeatReliefLeft = Mathf.Max(0f, BossDefeatReliefLeft - delta);
            SectorSurgeBannerLeft = Mathf.Max(0f, SectorSurgeBannerLeft - delta);
            if (BossRevealLeft > 0f)
            {
                BossRevealLeft = Mathf.Max(0f, BossRevealLeft - delta);
                if (BossRevealTarget == null || BossRevealTarget.Dead)
                {
                    BossRevealLeft = 0f;
                    BossRevealTarget = null;
                }
            }
            if (!StageBossSpawned)
            {
                SectorSurgeClock -= delta;
                if (SectorSurgeClock <= 0f)
                {
                    SectorSurgeClock += SectorSurgeInterval;
                    TriggerSectorSurge();
                }
                Bounty.Tick(Elapsed, BossAt);
            }
            if (Elapsed >= NextBossTime && HasActiveBoss())
            {
                NextBossTime = Elapsed + BossRetryDelay;
            }
            if (!StageBossSpawned && Elapsed >= (IsEndless ? NextBossTime : BossAt))
            {
                StageBossSpawned = true;
                SpawnClock = BossTimeoutSpawnClock;
                BossBannerTimer = BossBannerSeconds;
                string bossKind = _stage != null && !string.IsNullOrEmpty(_stage.BossKind) ? _stage.BossKind : "boss";
                SpawnEnemy(bossKind);
            }
            if (VictoryPending)
            {
                VictoryBeatLeft = Mathf.Max(0f, VictoryBeatLeft - delta);
                if (VictoryBeatLeft <= 0f)
                {
                    FinishRun();
                }
                return;
            }
            if (StageBossSpawned && CurrentBoss != null && CurrentBoss.Dead)
            {
                if (IsEndless)
                {
                    VictoryFocusPosition = CurrentBoss.Position;
                    VictoryFocusValid = true;
                    BossDefeated?.Invoke(CurrentBoss, VictoryFocusPosition);
                    EndlessCycle++;
                    VictoryPending = false;
                    VictoryBeatLeft = 0f;
                    CurrentBoss = null;
                    StageBossSpawned = false;
                    BossRevealTarget = null;
                    BossRevealLeft = 0f;
                    BossBannerTimer = 0f;
                    NextBossTime = Elapsed + EndlessBossInterval;
                    ToastRequested?.Invoke(
                        DzLocale.Format("OVERTIME CYCLE %d", EndlessCycle),
                        DzLocale.T("THREAT REMAINS // SURVIVE THE NEXT WAVE"),
                        DzLocale.T("OVERTIME"));
                    return;
                }
                VictoryPending = true;
                VictoryBeatLeft = Mathf.Max(0f, VictoryBeatSeconds - delta);
                VictoryFocusPosition = CurrentBoss.Position;
                VictoryFocusValid = true;
                BossDefeated?.Invoke(CurrentBoss, VictoryFocusPosition);
                BeginVictoryBeat();
                if (VictoryBeatLeft <= 0f)
                {
                    FinishRun();
                }
                return;
            }
            if (!StageBossSpawned)
            {
                SpawnClock -= delta;
                if (SpawnClock <= 0f)
                {
                    int batch = _profile.BatchSize;
                    for (int i = 0; i < batch; i++)
                    {
                        SpawnEnemy();
                    }
                    SpawnClock = _profile.SpawnInterval;
                }
            }
            RefreshSpatialIndex();
        }

        public void RefreshSpatialIndex()
        {
            EnemySpatialIndex.Rebuild(Enemy.Live);
        }

        public List<Enemy> QueryEnemiesNear(Vector3 position, float radius)
        {
            return EnemySpatialIndex.Query(position, radius);
        }

        public void QueryEnemiesNearInto(Vector3 position, float radius, List<Enemy> result)
        {
            EnemySpatialIndex.QueryInto(position, radius, result);
        }

        // --- Spawning ---

        public Enemy SpawnEnemy(string forcedKind = "", bool bounty = false)
        {
            if (Target == null || GameOver)
            {
                return null;
            }
            string kind = forcedKind ?? "";
            bool isBoss = kind == "boss";
            if (!isBoss && !bounty && Enemy.LiveCount >= MaxEnemies)
            {
                return null;
            }
            float radius = NextRange(SpawnRadiusMin, SpawnRadiusMax);
            Vector3 position = SpawnPositionAroundTarget(radius);
            if (kind.Length == 0)
            {
                kind = _runDirector.ChooseEnemy(Elapsed, Level, _rng);
            }
            float difficulty = _profile.Difficulty;
            if (IsEndless && EndlessCycle > 0)
            {
                difficulty *= 1f + 0.12f * (float)EndlessCycle;
            }
            string affixId = "";
            if (kind == "elite" && !bounty)
            {
                affixId = EliteAffixCatalog.Pick(_rng.Next(), ThreatLevel);
            }
            Enemy enemy = CreateEnemy != null
                ? CreateEnemy(kind, difficulty, position, affixId, bounty)
                : DefaultCreateEnemy(kind, difficulty, position, affixId, bounty);
            if (enemy == null)
            {
                return null;
            }
            Enemy capturedEnemy = enemy;
            enemy.Died += delegate (int xpValue, Vector3 at) { EnemyDied?.Invoke(capturedEnemy, xpValue, at); };
            enemy.Impact += delegate (Vector3 at, bool critical, bool killed, bool boss) { EnemyImpact?.Invoke(capturedEnemy, at, critical, killed, boss); };
            enemy.HarrierShot += delegate (Enemy shooter, Vector3 targetPosition, float damage) { OnEnemyHarrierShot(shooter, targetPosition, damage); };
            enemy.AttackImpact += delegate (Vector3 at, float impactRadius) { EnemyAttackImpact?.Invoke(capturedEnemy, at, impactRadius); };
            enemy.CueRequested += delegate (string key, float volumeDb) { CueRequested?.Invoke(key, volumeDb); };

            if (kind == "elite" && !string.IsNullOrEmpty(affixId) && !bounty && _eliteAffixToastClock <= 0f)
            {
                EliteAffixDef affixData = EliteAffixCatalog.Affix(affixId);
                string title = affixData != null ? affixData.Title : affixId;
                ToastRequested?.Invoke(title, DzLocale.T("ELITE MODIFIER ACTIVE"), DzLocale.T("AFFIX"));
                _eliteAffixToastClock = EliteAffixToastCooldown;
            }
            if (kind == "boss")
            {
                CurrentBoss = enemy;
                BossRevealTarget = enemy;
                BossRevealLeft = BossRevealDuration;
                enemy.HealthChanged += delegate (float current, float maximum) { OnBossHealthChanged(current, maximum); };
                enemy.BossPhaseChanged += delegate (int phase, Vector3 at) { OnBossPhaseChanged(phase, at); };
                enemy.BossAftershockScheduled += delegate (Vector3 at, float shockRadius, float delay, float damageScale)
                {
                    BossAftershock?.Invoke(capturedEnemy, at, shockRadius, delay, damageScale);
                };
                BossSpawned?.Invoke(enemy);
                BossRevealed?.Invoke(enemy);
            }
            EnemySpawned?.Invoke(enemy);
            return enemy;
        }

        private Enemy DefaultCreateEnemy(string kind, float difficulty, Vector3 position, string affixId, bool bounty)
        {
            GameObject go = new GameObject("Enemy_" + kind);
            if (EnemyRoot != null)
            {
                go.transform.SetParent(EnemyRoot, false);
            }
            go.transform.position = position;
            Enemy enemy = go.AddComponent<Enemy>();
            enemy.SetSpatialIndex(EnemySpatialIndex);
            enemy.Configure(kind, difficulty, Target, StageId, ThreatLevel, affixId, bounty);
            return enemy;
        }

        private void OnEnemyHarrierShot(Enemy shooter, Vector3 targetPosition, float damage)
        {
            EnemyHarrierShot?.Invoke(shooter, targetPosition, damage);
            if (!SpawnHostileProjectiles || shooter == null)
            {
                return;
            }
            PlayerController targetPlayer = Target != null ? Target.GetComponentInParent<PlayerController>() : null;
            if (targetPlayer == null)
            {
                return;
            }
            Vector3 origin = shooter.Position + new Vector3(0f, 0.34f, 0f);
            if (HostileProjectileSpawner != null)
            {
                HostileProjectileSpawner(origin, targetPosition, targetPlayer, damage);
                return;
            }
            ProjectilePool.Ensure().SpawnHostile(origin, targetPosition, targetPlayer, damage);
        }

        private void OnBossHealthChanged(float current, float maximum)
        {
            BossHealthChanged?.Invoke(current, maximum);
            if (current <= 0f)
            {
                float delay = IsEndless ? EndlessBossInterval : BossRetryDelay;
                NextBossTime = Mathf.Max(NextBossTime, Elapsed + delay);
            }
        }

        private void OnBossPhaseChanged(int phase, Vector3 at)
        {
            BossPhaseChanged?.Invoke(phase, at);
            CueRequested?.Invoke("boss_phase_break", -5f);
            SpawnBossPhaseAdds(phase);
        }

        public Vector3 ClampSpawnPosition(Vector3 position)
        {
            return new Vector3(
                Mathf.Clamp(position.x, -SpawnArenaHalfExtent, SpawnArenaHalfExtent),
                position.y,
                Mathf.Clamp(position.z, -SpawnArenaHalfExtent, SpawnArenaHalfExtent));
        }

        public Vector3 SpawnPositionAroundTarget(float radius)
        {
            float safeRadius = Mathf.Clamp(radius, SpawnSafeRadiusMin, SpawnSafeRadiusMax);
            Vector3 targetPosition = Target != null ? Target.position : Vector3.zero;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                float angle = NextFloat() * Mathf.PI * 2f;
                Vector3 candidate = targetPosition + new Vector3(Mathf.Cos(angle) * safeRadius, 0f, Mathf.Sin(angle) * safeRadius);
                if (Mathf.Abs(candidate.x) <= SpawnArenaHalfExtent && Mathf.Abs(candidate.z) <= SpawnArenaHalfExtent)
                {
                    return candidate;
                }
            }
            Vector3 towardCenter = -targetPosition;
            towardCenter.y = 0f;
            if (towardCenter.sqrMagnitude < 0.001f)
            {
                towardCenter = Vector3.forward;
            }
            return ClampSpawnPosition(targetPosition + towardCenter.normalized * safeRadius);
        }

        // --- Sector surge (Main.gd _trigger_sector_surge) ---

        public string[] SectorSurgePack()
        {
            switch (StageId)
            {
                case "cinder_foundry":
                    return new[] { "charger", "charger", "brute" };
                case "reactor_core":
                    return new[] { "regenerator", "regenerator", "harrier" };
                case "drowned_relay":
                    return new[] { "elite", "harrier", "charger" };
                default:
                    return new[] { "runner", "charger", "harrier" };
            }
        }

        public bool TriggerSectorSurge()
        {
            if (GameOver || Target == null || StageBossSpawned)
            {
                return false;
            }
            string[] pack = SectorSurgePack();
            int beforeCount = Enemy.LiveCount;
            for (int i = 0; i < pack.Length; i++)
            {
                SpawnEnemy(pack[i]);
            }
            if (Enemy.LiveCount <= beforeCount)
            {
                return false;
            }
            SectorSurgeBannerLeft = SectorSurgeBannerSeconds;
            CueRequested?.Invoke("surge", 0f);
            SectorSurgeTriggered?.Invoke(pack);
            return true;
        }

        // --- Boss phase adds (Main.gd _spawn_boss_phase_adds) ---

        public string[] BossPhaseAddPack(int phase)
        {
            switch (StageId)
            {
                case "cinder_foundry":
                    return phase == 2 ? new[] { "charger" } : new[] { "charger", "charger" };
                case "reactor_core":
                    return phase == 2 ? new[] { "harrier" } : new[] { "harrier", "regenerator" };
                case "drowned_relay":
                    return phase == 2 ? new[] { "harrier" } : new[] { "elite", "harrier" };
                default:
                    return phase == 2 ? new[] { "runner" } : new[] { "runner", "runner" };
            }
        }

        public void SpawnBossPhaseAdds(int phase)
        {
            if (CurrentBoss == null || CurrentBoss.Dead)
            {
                return;
            }
            string[] adds = BossPhaseAddPack(phase);
            for (int i = 0; i < adds.Length; i++)
            {
                SpawnEnemy(adds[i]);
            }
        }

        // --- Victory beat / run end ---

        private void BeginVictoryBeat()
        {
            BossDefeatReliefLeft = Mathf.Max(BossDefeatReliefLeft, VictoryBeatSeconds + VictoryReliefExtra);
            BossBannerTimer = 0f;
            CueRequested?.Invoke("ui_sector_clear", -4f);
            Enemy.FreezeAllCombat();
            VictoryBeatStarted?.Invoke(VictoryFocusPosition);
        }

        private void FinishRun()
        {
            RunWon = true;
            RunEnded = true;
            RunWonEvent?.Invoke();
        }

        // --- Banner text helpers (Main.gd _wave_name / _wave_phase_text) ---

        public string WaveName()
        {
            if (IsEndless)
            {
                if (BossBannerTimer > 0f)
                {
                    return DzLocale.T("BOSS INBOUND // ELIMINATE THE THREAT");
                }
                return DzLocale.Format("OVERTIME // CYCLE %d", Mathf.Max(EndlessCycle, 1));
            }
            if (BossDefeatReliefLeft > 0f)
            {
                return DzLocale.T("THREAT NEUTRALIZED // PRESSURE DROPPING");
            }
            if (BossBannerTimer > 0f)
            {
                return DzLocale.T("BOSS INBOUND // ELIMINATE THE THREAT");
            }
            if (SectorSurgeBannerLeft > 0f && !StageBossSpawned)
            {
                string trait = _stage != null && !string.IsNullOrEmpty(_stage.Trait) ? _stage.Trait : DzLocale.T("HOSTILE PACK");
                return DzLocale.Format("SECTOR SURGE // %s", trait);
            }
            return _stage != null && !string.IsNullOrEmpty(_stage.Title) ? _stage.Title : DzLocale.T("QUARANTINE YARD");
        }

        public string WavePhaseText()
        {
            if (IsEndless)
            {
                if (StageBossSpawned)
                {
                    string endlessBoss = _stage != null && !string.IsNullOrEmpty(_stage.BossName) ? _stage.BossName : DzLocale.T("THREAT");
                    return DzLocale.Format("BOSS CONTACT // %s", endlessBoss);
                }
                float endlessIn = NextBossTime - Elapsed;
                if (endlessIn > 0f && endlessIn <= 30f)
                {
                    return DzLocale.T("BOSS INBOUND // PREPARE");
                }
                int total = Mathf.Max(0, Mathf.CeilToInt(endlessIn));
                return DzLocale.Format("NEXT BOSS // %02d:%02d", total / 60, total % 60);
            }
            if (BossDefeatReliefLeft > 0f)
            {
                return DzLocale.T("PRESSURE RELIEF");
            }
            if (StageBossSpawned)
            {
                string bossName = _stage != null && !string.IsNullOrEmpty(_stage.BossName) ? _stage.BossName : DzLocale.T("THREAT");
                return DzLocale.Format("BOSS CONTACT // %s", bossName);
            }
            if (SectorSurgeBannerLeft > 0f)
            {
                return DzLocale.T("SURGE INBOUND // PRIORITY PACK");
            }
            if (!StageBossSpawned)
            {
                float bossAt = _stage != null ? _stage.BossAt : DefaultBossAt;
                float bossIn = bossAt - Elapsed;
                if (bossIn > 0f && bossIn <= 30f)
                {
                    return DzLocale.T("BOSS INBOUND // PREPARE");
                }
                if (SectorSurgeClock > 0f && SectorSurgeClock <= 8f)
                {
                    return DzLocale.T("SURGE INBOUND // PREPARE");
                }
            }
            string phase = string.IsNullOrEmpty(_profile.Phase) ? "BREACH" : _profile.Phase;
            return DzLocale.Format("THREAT PHASE %02d // %s", RunDirector.PhaseIndex(phase), phase);
        }

        // --- RNG helpers ---

        private float NextFloat()
        {
            return (float)_rng.NextDouble();
        }

        private float NextRange(float min, float max)
        {
            return min + NextFloat() * (max - min);
        }
    }
}
