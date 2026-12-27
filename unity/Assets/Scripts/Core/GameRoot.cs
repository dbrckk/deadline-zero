using System;
using System.Collections.Generic;
using DeadlineZero.Audio;
using DeadlineZero.Core;
using DeadlineZero.Data;
using DeadlineZero.Gameplay;
using DeadlineZero.UI;
using DeadlineZero.Visuals;
using UnityEngine;

namespace DeadlineZero
{
    /// <summary>
    /// Unity boot/game coordinator replacing the Godot Home/Main scene split with one
    /// persistent root and two states (Field Camp / Run). All gameplay systems are
    /// constructed by code, mirroring the Godot scenes.
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance { get; private set; }

        private SaveProfileData _profile;
        private GameSettingsData _settings;

        private GameObject _homeObject;
        private HomeScreenController _home;

        private GameObject _runRoot;
        private ArenaBuilder _arena;
        private Camera _camera;
        private CameraRig _cameraRig;
        private PlayerController _player;
        private TouchInput _touch;
        private UpgradeRuntime _upgrades;
        private RunSession _session;
        private SpawnDirector _spawn;
        private PickupManager _pickups;
        private HudController _hud;

        private bool _runActive;
        private bool _resultShown;
        private bool _pendingRun;
        private SaveProfileData _pendingProfile;
        private bool _bossShown;
        private int _lastKills = -1;
        private float _waveSyncClock;
        private float _settingsSaveClock;
        private bool _dirtySettings;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;

            _profile = DzSaveProfile.LoadProfile();
            _settings = DzGameSettings.Load();
            ApplySettings(_settings, false);
            DzAudioDirector.EnsureInstance();
            if (Debug.isDebugBuild)
            {
                gameObject.AddComponent<DzPerfProbe>();
            }
        }

        private void Start()
        {
            ShowHome();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
            HomeScreenController.DeployHandler = null;
            Time.timeScale = 1f;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                return;
            }
            if (_runActive && _session != null && !_session.GameOver && !_session.Paused
                && _session.PendingUpgrades.Count == 0)
            {
                _session.Pause();
            }
            FlushSettings();
        }

        private void OnApplicationQuit()
        {
            FlushSettings();
        }

        private void FlushSettings()
        {
            if (_settings == null || !_dirtySettings)
            {
                return;
            }
            _dirtySettings = false;
            DzGameSettings.Save(DzGameSettings.DefaultPath, _settings);
        }

        private void Update()
        {
            if (_pendingRun)
            {
                _pendingRun = false;
                SaveProfileData profile = _pendingProfile;
                _pendingProfile = null;
                if (profile != null)
                {
                    BeginRun(profile);
                }
                return;
            }

            if (_dirtySettings)
            {
                _settingsSaveClock -= Time.unscaledDeltaTime;
                if (_settingsSaveClock <= 0f)
                {
                    _dirtySettings = false;
                    DzGameSettings.Save(DzGameSettings.DefaultPath, _settings);
                }
            }

            if (!_runActive || _session == null)
            {
                return;
            }

            float delta = Time.deltaTime;
            if (delta <= 0f || _session.GameOver || _session.Paused)
            {
                return;
            }

            _session.Advance(delta, _spawn != null && _spawn.HasActiveBoss());
            if (_spawn != null)
            {
                _spawn.Tick(delta, _session.Level);
                if (_cameraRig != null)
                {
                    _cameraRig.PlayerVelocity = _player != null ? _player.Velocity : Vector3.zero;
                }
            }

            SyncHud();
            SyncAudio();
        }

        // ------------------------------------------------------------------
        // Field Camp
        // ------------------------------------------------------------------

        public void ShowHome()
        {
            CleanupRun();
            RunSession.Clear();
            Enemy.ResetStaticState();
            EnemyRegistry.Clear();

            if (_homeObject != null)
            {
                Destroy(_homeObject);
                _homeObject = null;
                _home = null;
            }

            HomeScreenController.DeployHandler = OnHomeDeploy;
            _homeObject = new GameObject("Home");
            _homeObject.transform.SetParent(transform, false);
            _home = _homeObject.AddComponent<HomeScreenController>();
            _profile = _home.Profile;
            if (_home.Settings != null)
            {
                _settings = _home.Settings;
            }
        }

        private bool OnHomeDeploy(SaveProfileData profile)
        {
            _pendingProfile = profile;
            _pendingRun = true;
            return true;
        }

        // ------------------------------------------------------------------
        // Run lifecycle
        // ------------------------------------------------------------------

        private void BeginRun(SaveProfileData profile)
        {
            CleanupRun();
            if (profile == null)
            {
                profile = DzSaveProfile.LoadProfile();
            }
            _profile = profile;
            _settings = DzGameSettings.Load();
            ApplySettings(_settings, false);

            Time.timeScale = 1f;
            RunSession.Begin(profile);
            Enemy.ResetStaticState();
            EnemyRegistry.Clear();
            ProjectilePool.Ensure();

            StageDef stage = StageCatalog.Stage(RunSession.StageId);
            if (stage == null)
            {
                stage = StageCatalog.Stage(StageCatalog.FirstId());
            }

            _runRoot = new GameObject("Run_" + stage.Id);
            _runRoot.transform.SetParent(transform, false);

            CreateCamera(stage);
            _arena = ArenaBuilder.Build(stage.Id, _runRoot.transform);

            GameObject playerObject = new GameObject("Player");
            playerObject.transform.SetParent(_runRoot.transform, false);
            playerObject.transform.position = Vector3.zero;
            _player = playerObject.AddComponent<PlayerController>();
            _player.ConfigureLoadout(
                RunSession.HeroId,
                RunSession.WeaponId,
                RunSession.HeroLevel,
                RunSession.WeaponLevel,
                RunSession.WorkshopLevels);
            _player.SetReducedFlashes(_settings.ReducedFlashes);
            _player.Pool = ProjectilePool.Ensure();

            _touch = playerObject.AddComponent<TouchInput>();
            _touch.DashRequested += OnTouchDashRequested;
            _player.AttachTouchInput(_touch);

            if (_cameraRig != null)
            {
                _cameraRig.SetPlayer(playerObject.transform, Vector3.zero);
                _cameraRig.SetCameraShakeEnabled(_settings.CameraShakeEnabled);
            }

            int runSeed = NextRunSeed();
            _upgrades = new UpgradeRuntime(_player, new System.Random(runSeed));
            _session = new RunSession(_player, _upgrades, stage);
            _session.PauseDrivesTimeScale = true;

            GameObject enemyRoot = new GameObject("Enemies");
            enemyRoot.transform.SetParent(_runRoot.transform, false);

            _spawn = new SpawnDirector(playerObject.transform, RunSession.ThreatLevel);
            _spawn.EnemyRoot = enemyRoot.transform;
            _spawn.ConfigureStage(_session.Stage, RunSession.ThreatLevel);
            _spawn.HasFieldCache = delegate { return _pickups != null && _pickups.HasActiveFieldCache; };

            _pickups = _runRoot.AddComponent<PickupManager>();
            _pickups.Initialize(_player, _session, new System.Random(unchecked(runSeed ^ 0x2f6e2b1)));

            _hud = HudController.Create(_runRoot.transform);
            WireHud();
            WireSession();
            WireSpawn();
            WirePlayer();
            WirePickups();

            _bossShown = false;
            _resultShown = false;
            _lastKills = -1;
            _waveSyncClock = 0f;
            _runActive = true;

            _hud.ApplyStageAccent(stage.UiAccent);
            _hud.SetColorblindSafe(_settings.ColorblindSafe);
            _hud.SetReducedFlashes(_settings.ReducedFlashes);
            _hud.SetLargeText(_settings.LargeText);
            _hud.SetHealth(_player.Health, _player.MaxHealth);
            _hud.SetProgress(_session.Xp, _session.XpNext, _session.Level, _session.Kills,
                _session.Elapsed, _session.RunThreatLevel);
            _hud.SetWave(_spawn.WaveName());
            _hud.SetWavePhase(_spawn.WavePhaseText());
            _hud.SetPulseState(_player.Pulse.Ready, _player.Pulse.CooldownLeft);
            _hud.SetDashState(
                _player.DashReady,
                _player.DashCooldown,
                PlayerController.DASH_COOLDOWN_SECONDS * _player.DashCooldownMultiplier);

            if (!profile.TutorialSeen)
            {
                profile.TutorialSeen = true;
                DzSaveProfile.SaveProfile(profile);
                _hud.ShowOnboardingHint();
            }

            DzAudioDirector audio = DzAudioDirector.EnsureInstance();
            if (audio != null)
            {
                audio.ApplySettings(_settings);
                audio.StartRun(stage.Id);
            }
        }

        /// <summary>Fresh per-run seed so upgrade drafts and pickups vary between runs.</summary>
        private static int NextRunSeed()
        {
            int time = unchecked((int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            int ticks = unchecked((int)DateTime.UtcNow.Ticks);
            return (1337 + RunSession.ThreatLevel) ^ (time * 397) ^ ticks;
        }

        private void CreateCamera(StageDef stage)
        {
            GameObject camObject = new GameObject("Main Camera");
            camObject.transform.SetParent(_runRoot.transform, false);
            camObject.tag = "MainCamera";
            _camera = camObject.AddComponent<Camera>();
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = stage != null ? stage.Background : new Color(0.01f, 0.02f, 0.03f, 1f);
            _camera.nearClipPlane = 0.1f;
            _camera.farClipPlane = 100f;
            _camera.fieldOfView = CameraRig.BaseFov;
            _camera.allowMSAA = true;
            _camera.allowHDR = true;
            camObject.AddComponent<AudioListener>();
            _cameraRig = camObject.AddComponent<CameraRig>();
            _cameraRig.Initialize(_camera);
            CameraRig.ApplyAntiAliasing(_camera, DzPerformance.EffectsReduced());
        }

        private void WireHud()
        {
            if (_hud == null)
            {
                return;
            }
            _hud.PulseRequested += OnHudPulse;
            _hud.DashRequested += OnHudDash;
            _hud.PauseRequested += OnHudPause;
            _hud.ResumeRequested += OnHudResume;
            _hud.RestartRequested += RestartRun;
            _hud.CampRequested += ReturnToCamp;
            _hud.NextSectorRequested += NextSector;
            _hud.UpgradeChosen += OnHudUpgradeChosen;
            _hud.UpgradeRerollRequested += OnHudUpgradeReroll;
            _hud.SettingsChanged += OnSettingsChanged;
            _hud.ReducedFlashesChanged += OnReducedFlashesChanged;
            _hud.CameraShakeChanged += OnCameraShakeChanged;
            _hud.ColorblindChanged += OnColorblindChanged;
            _hud.LargeTextChanged += OnLargeTextChanged;
            _hud.PerformanceModeChanged += OnPerformanceModeChanged;
        }

        private void WireSession()
        {
            _session.UpgradesOffered += OnUpgradesOffered;
            _session.PauseChanged += OnSessionPauseChanged;
            _session.RunEnded += OnRunEnded;
            _session.VictoryBeatStarted += OnVictoryBeatStarted;
            _session.XpChanged += delegate { SyncHud(); };
            _session.LevelUp += delegate { SyncHud(); };
            _session.KillChainChanged += OnKillChainChanged;
            _session.OverdriveChanged += OnOverdriveChanged;
        }

        private void WireSpawn()
        {
            _spawn.EnemyDied += OnEnemyDied;
            _spawn.EnemyImpact += OnEnemyImpact;
            _spawn.EnemyAttackImpact += OnEnemyAttackImpact;
            _spawn.CueRequested += OnCueRequested;
            _spawn.BossSpawned += OnBossSpawned;
            _spawn.BossHealthChanged += OnBossHealthChanged;
            _spawn.BossPhaseChanged += OnBossPhaseChanged;
            _spawn.BossDefeated += OnBossDefeated;
            _spawn.ToastRequested += OnToastRequested;
            _spawn.BountySpawned += OnBountySpawned;
            _spawn.BountyClaimed += OnBountyClaimed;
            _spawn.SectorSurgeTriggered += OnSectorSurge;
        }

        private void WirePlayer()
        {
            _player.Damaged += OnPlayerDamaged;
            _player.Died += OnPlayerDied;
            _player.PulseTriggered += OnPlayerPulseTriggered;
            _player.DashStarted += OnPlayerDashStarted;
            _player.ShotFired += OnPlayerShotFired;
        }

        private void WirePickups()
        {
            _pickups.XpCollected += OnPickupXpCollected;
            _pickups.MedKitCollected += OnPickupMedKit;
            _pickups.FieldCacheCollected += OnPickupFieldCache;
        }

        // ------------------------------------------------------------------
        // Events
        // ------------------------------------------------------------------

        private void OnHudPulse()
        {
            if (_player != null && _session != null && !_session.GameOver && !_session.Paused)
            {
                _player.TryTriggerPulse();
            }
        }

        private void OnHudDash()
        {
            if (_player != null && _session != null && !_session.GameOver && !_session.Paused)
            {
                _player.RequestDash();
            }
        }

        private void OnHudPause()
        {
            if (_session != null && _session.PendingUpgrades.Count == 0)
            {
                _session.Pause();
            }
        }

        private void OnHudResume()
        {
            if (_session != null)
            {
                _session.Resume();
            }
        }

        private void OnHudUpgradeChosen(int index)
        {
            if (_session == null)
            {
                return;
            }
            string id = _session.ChooseUpgrade(index);
            if (!string.IsNullOrEmpty(id))
            {
                bool evolution = UpgradeCatalog.IsEvolution(id);
                UpgradeDef evolved = evolution ? UpgradeCatalog.Entry(id) : null;
                if (evolved != null && _hud != null)
                {
                    _hud.ShowEvolutionToast(evolved.Title, evolved.Detail, DzLocale.T("EVOLUTION ONLINE"));
                }
            }
            if (_hud != null && (_session.PendingUpgrades.Count == 0 || _session.GameOver))
            {
                _hud.HideUpgrade();
            }
            SyncHud();
        }

        private void OnHudUpgradeReroll()
        {
            if (_session != null)
            {
                _session.RerollUpgrades();
            }
        }

        private void OnUpgradesOffered(IReadOnlyList<UpgradePresentation> items, int rerolls)
        {
            if (_hud != null)
            {
                List<UpgradePresentation> list = new List<UpgradePresentation>();
                if (items != null)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        list.Add(items[i]);
                    }
                }
                _hud.ShowUpgrade(list, rerolls);
            }
            if (_player != null)
            {
                SpawnImpact(
                    _player.transform.position + new Vector3(0f, 0.62f, 0f),
                    new Color(0.52f, 0.92f, 1f, 1f),
                    1.60f,
                    0.28f);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("level_up");
            }
        }

        private void OnSessionPauseChanged(bool paused)
        {
            if (_hud == null)
            {
                return;
            }
            if (paused)
            {
                if (_session != null && _session.PendingUpgrades.Count == 0)
                {
                    _hud.ShowPause();
                }
            }
            else
            {
                _hud.HidePause();
            }
        }

        private void OnVictoryBeatStarted()
        {
            if (_session != null && _cameraRig != null)
            {
                _cameraRig.BeginVictoryBeat(_session.VictoryFocusPosition);
            }
        }

        private void OnKillChainChanged(int chain)
        {
            if (_hud == null)
            {
                return;
            }
            if (chain > 1)
            {
                _hud.ShowKillChain(chain);
            }
            else
            {
                _hud.ClearKillChain();
            }
        }

        private void OnOverdriveChanged(bool active)
        {
            if (_arena != null && _arena.PostGrade != null)
            {
                _arena.PostGrade.SetOverdrive(active);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.SetDirectorState(
                    _session != null ? RunSession.PressurePhaseFor(_session.Elapsed) : "BREACH",
                    _spawn != null && _spawn.HasActiveBoss(),
                    _spawn != null && _spawn.CurrentBoss != null ? _spawn.CurrentBoss.BossPhase : 1,
                    false);
            }
        }

        private void OnEnemyDied(Enemy enemy, int xpValue, Vector3 at)
        {
            if (_session != null)
            {
                _session.RegisterKill(xpValue, at);
            }
            SyncHud();
        }

        private void OnEnemyImpact(Enemy enemy, Vector3 at, bool critical, bool killed, bool boss)
        {
            if (_hud != null)
            {
                _hud.ShowImpactFlash(critical, killed, boss);
            }
            if (_cameraRig != null)
            {
                _cameraRig.KickFromImpact(critical, killed, boss);
            }
            if (killed)
            {
                SpawnImpact(
                    at,
                    boss ? new Color(1f, 0.18f, 0.035f, 1f) : new Color(1f, 0.50f, 0.10f, 1f),
                    boss ? 2.15f : 1.42f);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayImpact(critical, killed, boss);
            }
        }

        private void OnEnemyAttackImpact(Enemy enemy, Vector3 at, float impactRadius)
        {
            if (_cameraRig != null)
            {
                _cameraRig.AddKick(0.08f);
            }
        }

        private void OnCueRequested(string key, float volumeDb)
        {
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayExtra(key, 1f, volumeDb);
            }
        }

        private void OnBossSpawned(Enemy boss)
        {
            _bossShown = true;
            if (_hud != null && boss != null)
            {
                _hud.ShowBoss(_session != null && _session.Stage != null ? _session.Stage.BossName : "BOSS", boss.MaxHealth);
            }
            if (_cameraRig != null && boss != null)
            {
                _cameraRig.BeginBossReveal(boss.transform);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.SetBossActive(true);
                DzAudioDirector.Instance.PlayBossStinger();
            }
        }

        private void OnBossHealthChanged(float current, float maximum)
        {
            if (_hud != null)
            {
                _hud.SetBossHealth(current, maximum);
            }
            if (_session != null)
            {
                _session.NotifyBossHealthChanged(current, maximum);
            }
        }

        private void OnBossPhaseChanged(int phase, Vector3 at)
        {
            if (_hud != null)
            {
                _hud.PulseBossPhase(phase);
            }
            SpawnImpact(
                at - new Vector3(0f, 0.45f, 0f),
                phase == 2 ? new Color(1f, 0.44f, 0.12f, 1f) : new Color(1f, 0.20f, 0.16f, 1f),
                phase == 2 ? 2.05f : 2.35f);
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.OnBossPhaseChanged(phase);
            }
        }

        private void OnBossDefeated(Enemy boss, Vector3 at)
        {
            _bossShown = false;
            if (_hud != null)
            {
                _hud.HideBoss();
            }
            bool endless = _session != null && _session.Stage != null && _session.Stage.Endless;
            if (_session != null && !endless)
            {
                _session.NotifyBossDied(at);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.SetBossActive(false);
                DzAudioDirector.Instance.OnBossDefeated();
            }
        }

        private void OnToastRequested(string title, string detail, string prefix)
        {
            if (_hud != null)
            {
                _hud.ShowEvolutionToast(title, detail, prefix);
            }
        }

        private void OnBountySpawned(Enemy bounty)
        {
            if (_hud != null)
            {
                _hud.ShowEvolutionToast(
                    DzLocale.T("ELITE BOUNTY MARKED"),
                    DzLocale.T("Destroy the marked elite to claim the field cache."),
                    DzLocale.T("BOUNTY"));
            }
        }

        private void OnBountyClaimed(Enemy bounty, Vector3 at)
        {
            if (_hud != null)
            {
                _hud.ShowHealthPickup(0);
                _hud.HideHealthPickup();
            }
            SpawnImpact(at + new Vector3(0f, 0.55f, 0f), new Color(1f, 0.72f, 0.22f, 1f), 1.7f);
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayExtra("ui_bounty_claimed", 1f, -5f);
            }
        }

        private void OnSectorSurge(string[] pack)
        {
            if (_hud != null && _spawn != null)
            {
                _hud.SetWave(_spawn.WaveName());
                _hud.SetWavePhase(_spawn.WavePhaseText());
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayExtra("hazard_warning", 1f, -6f);
            }
        }

        private void OnPlayerDamaged(float amount, Vector3 source)
        {
            if (_hud != null)
            {
                _hud.PulseDamageScreen();
                Vector3 local = source - (_player != null ? _player.transform.position : Vector3.zero);
                _hud.PulseDirectionalDamage(new Vector2(local.x, local.z));
            }
            if (_cameraRig != null)
            {
                _cameraRig.AddKick(0.14f);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayExtra("ui_hit_player", 1f, -6f);
            }
        }

        private void OnPlayerDied()
        {
            if (_session != null)
            {
                _session.NotifyPlayerDied();
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("game_over");
            }
        }

        private void OnPlayerPulseTriggered(Vector3 origin, float radius, float damage, int affected)
        {
            SpawnImpact(origin + new Vector3(0f, 0.55f, 0f), new Color(0.25f, 0.86f, 1f, 1f), 2.2f);
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("surge");
                DzAudioDirector.Instance.PlayExtra("ui_bounty_claimed", 0.78f, -7f);
            }
            if (_hud != null)
            {
                _hud.ShowEvolutionToast(
                    DzLocale.T("PULSE"),
                    DzLocale.Format("THREAT STAGGERED  //  %d", affected),
                    DzLocale.T("CONTAINMENT TOOL"));
            }
        }

        private void OnPlayerDashStarted(Vector3 dir)
        {
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("dash");
            }
        }

        private void OnPlayerShotFired()
        {
            if (DzAudioDirector.Instance != null && _player != null && _player.Weapon != null)
            {
                DzAudioDirector.Instance.PlayShot(_player.Weapon.ProfileId);
            }
        }

        private void OnTouchDashRequested(Vector2 dir)
        {
            if (_player != null)
            {
                _player.RequestDash(dir);
            }
        }

        private void OnPickupXpCollected(int amount)
        {
            if (_session != null)
            {
                _session.CollectXp(amount);
            }
            if (_hud != null)
            {
                _hud.PulseXpCollection(amount);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("xp_collect");
            }
        }

        private void OnPickupMedKit(int healed)
        {
            if (_hud != null)
            {
                _hud.ShowHealthPickup(healed);
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("medkit");
            }
        }

        private void OnPickupFieldCache(int amount, Vector3 at)
        {
            if (_session != null)
            {
                _session.ActivateFieldCacheOverdrive();
            }
            if (_hud != null)
            {
                _hud.ShowEvolutionToast(
                    DzLocale.T("FIELD CACHE"),
                    DzLocale.Format("+%d SCRAP · OVERDRIVE ONLINE", amount),
                    DzLocale.T("CACHE"));
            }
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.PlayUI("chain");
            }
        }

        private void OnRunEnded(bool won)
        {
            if (_resultShown)
            {
                return;
            }
            _resultShown = true;
            _runActive = false;

            if (_spawn != null)
            {
                _spawn.GameOver = true;
            }
            if (_player != null)
            {
                _player.SetCombatEnabled(false);
            }
            if (_cameraRig != null)
            {
                _cameraRig.CancelBossReveal();
            }
            Enemy.FreezeAllCombat();

            RunStats stats = new RunStats(
                _session.Kills,
                _session.Elapsed,
                _session.Level,
                _session.RunThreatLevel);
            RunGrantResult grant = MetaProgression.GrantRun(
                _profile,
                _session.RunStageId,
                won,
                stats);
            if (!DzSaveProfile.SaveProfile(_profile))
            {
                Debug.LogError("DEADLINE_ZERO_PROFILE_SAVE_FAILED");
            }

            if (_hud != null)
            {
                string threatTitle = ThreatTierCatalog.Tier(_session.RunThreatLevel) != null
                    ? ThreatTierCatalog.Tier(_session.RunThreatLevel).Title
                    : null;
                _hud.ShowRunResult(
                    won,
                    _session.Kills,
                    _session.Level,
                    _session.Elapsed,
                    grant,
                    _session.RunStageId,
                    _session.RunThreatLevel,
                    threatTitle);
            }

            DzAudioDirector audio = DzAudioDirector.Instance;
            if (audio != null)
            {
                audio.NotifyRunEnded(won);
            }
        }

        private void RestartRun()
        {
            SaveProfileData profile = _profile ?? DzSaveProfile.LoadProfile();
            if (profile != null && _session != null && !string.IsNullOrEmpty(_session.RunStageId))
            {
                profile.SelectedStage = _session.RunStageId;
            }
            BeginRun(profile);
        }

        private void NextSector()
        {
            SaveProfileData profile = _profile ?? DzSaveProfile.LoadProfile();
            if (profile == null)
            {
                return;
            }
            BeginRun(profile);
        }

        private void ReturnToCamp()
        {
            _runActive = false;
            RunSession.Clear();
            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.StopAll();
            }
            ShowHome();
        }

        // ------------------------------------------------------------------
        // Settings
        // ------------------------------------------------------------------

        private void OnSettingsChanged(GameSettingsData settings)
        {
            if (settings == null)
            {
                return;
            }
            _settings = settings;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            ApplySettings(_settings, true);
        }

        private void OnReducedFlashesChanged(bool enabled)
        {
            if (_settings != null) _settings.ReducedFlashes = enabled;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            ApplySettings(_settings, true);
        }

        private void OnCameraShakeChanged(bool enabled)
        {
            if (_settings != null) _settings.CameraShakeEnabled = enabled;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            if (_cameraRig != null) _cameraRig.SetCameraShakeEnabled(enabled);
        }

        private void OnColorblindChanged(bool enabled)
        {
            if (_settings != null) _settings.ColorblindSafe = enabled;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            ApplySettings(_settings, true);
        }

        private void OnLargeTextChanged(bool enabled)
        {
            if (_settings != null) _settings.LargeText = enabled;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            if (_hud != null) _hud.SetLargeText(enabled);
        }

        private void OnPerformanceModeChanged(bool enabled)
        {
            if (_settings != null) _settings.PerformanceMode = enabled;
            _dirtySettings = true;
            _settingsSaveClock = 0.15f;
            ApplySettings(_settings, true);
        }

        private void ApplySettings(GameSettingsData settings, bool runtime)
        {
            GameSettingsData s = settings ?? new GameSettingsData();
            DzAccessibility.ColorblindSafe = s.ColorblindSafe;
            DzPerformance.LowEffects = s.PerformanceMode;
            DzHaptics.HapticsEnabled = s.HapticsEnabled;
            DzLocale.SetLanguage(s.Language);
            DzAudioMix.ApplyUserVolumes(s.MasterVolume, s.SfxVolume, s.MusicVolume);

            if (DzAudioDirector.Instance != null)
            {
                DzAudioDirector.Instance.ApplySettings(s);
            }
            if (_hud != null)
            {
                _hud.SetColorblindSafe(s.ColorblindSafe);
                _hud.SetReducedFlashes(s.ReducedFlashes);
                _hud.SetLargeText(s.LargeText);
            }
            if (_player != null)
            {
                _player.SetReducedFlashes(s.ReducedFlashes);
            }
            if (_cameraRig != null)
            {
                _cameraRig.SetCameraShakeEnabled(s.CameraShakeEnabled);
            }
            if (_arena != null)
            {
                if (_arena.PostGrade != null)
                {
                    _arena.PostGrade.SetReducedFlashes(s.ReducedFlashes);
                    _arena.PostGrade.SetColorblindSafe(s.ColorblindSafe);
                    _arena.PostGrade.SetPerformanceReduced(DzPerformance.EffectsReduced());
                }
                if (_arena.Lighting != null)
                {
                    _arena.Lighting.SetReducedFlashes(s.ReducedFlashes);
                    _arena.Lighting.SetQualityReduced(DzPerformance.EffectsReduced());
                }
                if (_arena.Weather != null)
                {
                    _arena.Weather.SetReduced(DzPerformance.EffectsReduced());
                }
            }
        }

        // ------------------------------------------------------------------
        // Sync/helpers
        // ------------------------------------------------------------------

        private void SpawnImpact(Vector3 at, Color color, float scaleBoost, float life = 0.20f)
        {
            Transform parent = _runRoot != null ? _runRoot.transform : transform;
            DzImpactFx.Spawn(parent, at, color, scaleBoost, life);
        }

        private void SyncHud()
        {
            if (_hud == null || _player == null || _session == null)
            {
                return;
            }
            _hud.SetHealth(_player.Health, _player.MaxHealth);
            _hud.SetProgress(
                _session.Xp,
                _session.XpNext,
                _session.Level,
                _session.Kills,
                _session.Elapsed,
                _session.RunThreatLevel);
            if (_player.Pulse != null)
            {
                _hud.SetPulseState(_player.Pulse.Ready, _player.Pulse.CooldownLeft);
            }
            _hud.SetDashState(
                _player.DashReady,
                _player.DashCooldown,
                PlayerController.DASH_COOLDOWN_SECONDS * _player.DashCooldownMultiplier);
            _waveSyncClock -= Time.unscaledDeltaTime;
            if (_spawn != null && _waveSyncClock <= 0f)
            {
                _waveSyncClock = 0.2f;
                _hud.SetWave(_spawn.WaveName());
                _hud.SetWavePhase(_spawn.WavePhaseText());
            }
            if (_session.Kills != _lastKills)
            {
                _lastKills = _session.Kills;
            }
            if (_bossShown && _spawn != null && _spawn.CurrentBoss == null)
            {
                _bossShown = false;
                _hud.HideBoss();
            }
        }

        private void SyncAudio()
        {
            DzAudioDirector audio = DzAudioDirector.Instance;
            if (audio == null || _session == null || _player == null)
            {
                return;
            }
            int bossPhase = _spawn != null && _spawn.CurrentBoss != null ? _spawn.CurrentBoss.BossPhase : 1;
            audio.SetDirectorState(
                RunSession.PressurePhaseFor(_session.Elapsed),
                _spawn != null && _spawn.HasActiveBoss(),
                bossPhase,
                _session.BossDefeatReliefLeft > 0f);
            audio.SetPlayerState(_player.Health, _player.MaxHealth, _session.Elapsed, _session.GameOver);
        }

        private void CleanupRun()
        {
            _runActive = false;
            _resultShown = false;
            _runRoot = null;
            _arena = null;
            _camera = null;
            _cameraRig = null;
            _player = null;
            _touch = null;
            _upgrades = null;
            _session = null;
            _spawn = null;
            _pickups = null;
            _hud = null;
            _bossShown = false;
            Time.timeScale = 1f;
            GameRootRunCleanup.DestroyChildren(transform, "Home", "Run_");
        }
    }

    internal static class GameRootRunCleanup
    {
        public static void DestroyChildren(Transform parent, string homeName, string runPrefix)
        {
            if (parent == null)
            {
                return;
            }
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                if (child == null)
                {
                    continue;
                }
                string name = child.name;
                if (name == homeName || name.StartsWith(runPrefix, StringComparison.Ordinal))
                {
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            }
        }
    }
}
