using System.Collections.Generic;
using DeadlineZero.Core;
using UnityEngine;

namespace DeadlineZero.Audio
{
    /// <summary>
    /// Port of the combat/run audio graph in godot/scripts/Main.gd + Player.gd:
    /// 37 authored WAV clips, pooled 2D/3D voices (shots, impacts, UI, extras,
    /// boss stinger), looped run/pressure music layers, per-sector ambience,
    /// impacts compressor-side reverb, boss music ducking and game-over fades.
    ///
    /// All category gains route through DeadlineZero.Core.DzAudioMix so user
    /// master/SFX/music volumes apply consistently (Unity cannot author
    /// AudioMixer assets at runtime).
    /// </summary>
    public sealed class DzAudioDirector : MonoBehaviour
    {
        // ---- Musical / mix constants (exact values from Main.gd) ----
        public const float MUSIC_BASE_DB = AdaptiveMusic.MUSIC_BASE_DB;              // -4 dB
        public const float MUSIC_DUCK_DB = AdaptiveMusic.MUSIC_DUCK_DB;              // -10 dB
        public const float MUSIC_PRESSURE_BREACH_DB = AdaptiveMusic.PRESSURE_BREACH_DB; // -38 dB
        public const float MUSIC_PRESSURE_BOSS_DB = AdaptiveMusic.PRESSURE_BOSS_DB;  // -1 dB
        public const float MUSIC_PRESSURE_RELIEF_DB = AdaptiveMusic.PRESSURE_RELIEF_DB; // -24 dB
        public const float MUSIC_GAME_OVER_DB = AdaptiveMusic.MUSIC_GAME_OVER_DB;    // -18 dB

        public const float AMBIENCE_DB = -3.0f;
        public const float IMPACT_VOICE_DB = -11.0f;
        public const float EXTRA_VOICE_DB = -7.5f;
        public const float UI_VOICE_DB = -8.5f;
        public const float SHOT_VOICE_DB = -12.5f;
        public const float BOSS_STINGER_DB = -6.0f;

        public const float LOW_HEALTH_BEAT_DB = AdaptiveMusic.LOW_HEALTH_BEAT_DB;    // -13 dB
        public const float LOW_HEALTH_BEAT_INTERVAL = AdaptiveMusic.LOW_HEALTH_BEAT_INTERVAL; // 1.15 s

        public const float BOSS_MIX_LIFT_PER_PHASE_DB = AdaptiveMusic.BOSS_MIX_LIFT_PER_PHASE_DB; // 1.2 dB
        public const float BOSS_PITCH_LIFT_PER_PHASE = AdaptiveMusic.BOSS_PITCH_LIFT_PER_PHASE;   // 0.055

        public const float SHOT_PITCH_JITTER_MIN = 0.965f;
        public const float SHOT_PITCH_JITTER_MAX = 1.035f;
        public const float IMPACT_PITCH_JITTER_MIN = 0.95f;
        public const float IMPACT_PITCH_JITTER_MAX = 1.05f;

        // Boss stinger ducking (Main.gd _play_boss_stinger).
        public const float MUSIC_DUCK_DOWN_SECONDS = 0.08f;
        public const float MUSIC_DUCK_HOLD_SECONDS = 1.55f;
        public const float MUSIC_DUCK_UP_SECONDS = 0.70f;

        // Run end fades (Main.gd _fade_music_for_run_end).
        public const float MUSIC_GAME_OVER_FADE_SECONDS = 0.55f;
        public const float MUSIC_PRESSURE_END_FADE_SECONDS = 0.36f;

        public const float BOSS_DEFEAT_RELIEF_DURATION = 2.2f;
        public const float BOSS_ROAR_PITCH = 0.95f;
        public const float BOSS_ROAR_VOLUME_DB = -5.0f;

        // Voice pool sizes from Main.gd / Player.gd.
        public const int IMPACT_VOICE_COUNT = 4;
        public const int UI_VOICE_COUNT = 2;
        public const int EXTRA_VOICE_COUNT = 4;
        public const int SHOT_VOICE_COUNT = 3;
        public const int POSITIONAL_VOICE_COUNT = 6;

        // Godot AudioStreamPlayer3D distance settings (Player/Enemy/SectorHazard).
        public const float SHOT_MIN_DISTANCE = 5.0f;
        public const float SHOT_MAX_DISTANCE = 28.0f;
        public const float ENEMY_MIN_DISTANCE = 4.5f;
        public const float ENEMY_MAX_DISTANCE = 26.0f;
        public const float HAZARD_MIN_DISTANCE = 5.0f;
        public const float HAZARD_MAX_DISTANCE = 24.0f;

        // AudioReverbFilter mapping of AudioMix.gd Impacts reverb:
        // room_size 0.30 -> small room, damping 0.62 -> decayHFRatio,
        // spread 0.55 -> diffusion 55%, wet 0.09 -> -20.9 dB = -2090 mB, dry 1.0 -> 0 dB.
        public const float IMPACT_REVERB_DRY_LEVEL = 0.0f;
        public const float IMPACT_REVERB_ROOM = -2000.0f;
        public const float IMPACT_REVERB_DECAY_SECONDS = 0.60f;
        public const float IMPACT_REVERB_DECAY_HF_RATIO = 0.62f;
        public const float IMPACT_REVERB_REFLECTIONS_LEVEL = -1500.0f;
        public const float IMPACT_REVERB_LEVEL = -2090.0f;
        public const float IMPACT_REVERB_DIFFUSION = 55.0f;
        public const float IMPACT_REVERB_HF_REFERENCE = 5000.0f;
        public const float IMPACT_REVERB_LF_REFERENCE = 250.0f;

        public static DzAudioDirector Instance { get; private set; }

        public AdaptiveMusic Music { get; private set; }

        public AudioSource MusicSource { get { return _musicSource; } }
        public AudioSource PressureMusicSource { get { return _pressureSource; } }
        public AudioSource AmbienceSource { get { return _ambienceSource; } }
        public AudioSource BossStingerSource { get { return _bossSlot != null ? _bossSlot.Source : null; } }

        public int LoadedClipCount { get; private set; }
        public string CurrentSectorId { get; private set; }
        public float MusicVolumeDb { get { return _runMusicDb; } }
        public float PressureVolumeDb { get { return _pressureMusicDb; } }
        public float AmbienceVolumeDb { get { return AMBIENCE_DB; } }

        public static int AuthoredClipCount
        {
            get { return CombatAudio.AuthoredClipCount; }
        }

        private enum DuckStage
        {
            None,
            Down,
            Hold,
            Up
        }

        private sealed class VoiceSlot
        {
            public AudioSource Source;
            public DzAudioBus Bus;
            public float BaseDb;

            public VoiceSlot(AudioSource source, DzAudioBus bus, float baseDb)
            {
                Source = source;
                Bus = bus;
                BaseDb = baseDb;
            }
        }

        private sealed class VoicePool
        {
            private readonly VoiceSlot[] _slots;
            private int _next;

            public VoicePool(VoiceSlot[] slots)
            {
                _slots = slots;
            }

            public VoiceSlot[] Slots
            {
                get { return _slots; }
            }

            public VoiceSlot Next()
            {
                if (_slots == null || _slots.Length == 0)
                {
                    return null;
                }
                VoiceSlot slot = _slots[_next % _slots.Length];
                _next = (_next + 1) % _slots.Length;
                return slot;
            }
        }

        private readonly List<VoicePool> _allPools = new List<VoicePool>();
        private bool _initialized;

        private AudioSource _musicSource;
        private AudioSource _pressureSource;
        private AudioSource _ambienceSource;

        private VoicePool _bossPool;
        private VoiceSlot _bossSlot;
        private VoicePool _impactPool;
        private VoicePool _uiPool;
        private VoicePool _extraPool;
        private VoicePool _shotPool;
        private VoicePool _extra3DPool;
        private VoicePool _ui3DPool;
        private VoicePool _shot3DPool;

        private float _runMusicDb = MUSIC_BASE_DB;
        private float _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;

        private DuckStage _duckStage = DuckStage.None;
        private float _duckTimer;
        private float _duckStartDb = MUSIC_BASE_DB;

        private bool _endFadeActive;
        private float _endFadeElapsed;
        private float _runEndStartDb = MUSIC_BASE_DB;
        private float _pressureEndStartDb = MUSIC_PRESSURE_BREACH_DB;

        private bool _useReliefTimer;
        private float _reliefLeft;

        private bool _trackLowHealth;
        private float _playerHealth;
        private float _playerMaxHealth;
        private float _elapsed;
        private bool _gameOver;

        public static DzAudioDirector EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }
            GameObject host = new GameObject("DzAudioDirector");
            Object.DontDestroyOnLoad(host);
            DzAudioDirector director = host.AddComponent<DzAudioDirector>();
            if (director != null)
            {
                director.Initialize();
                if (Instance == null)
                {
                    Instance = director;
                }
            }
            return Instance != null ? Instance : director;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            Initialize();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Builds the voice graph once and preloads the 37 authored clips.</summary>
        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }
            _initialized = true;
            if (Instance == null)
            {
                Instance = this;
            }
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            _runMusicDb = MUSIC_BASE_DB;
            _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;

            _musicSource = CreateLoopSource("RunMusic", DzAudioBus.Music, MUSIC_BASE_DB);
            _pressureSource = CreateLoopSource("PressureMusic", DzAudioBus.Music, MUSIC_PRESSURE_BREACH_DB);
            _ambienceSource = CreateLoopSource("SectorAmbience", DzAudioBus.Sfx, AMBIENCE_DB);

            _bossPool = CreatePool("BossStinger", 1, DzAudioBus.Sfx, BOSS_STINGER_DB, false, false, false);
            _bossSlot = _bossPool.Slots[0];

            _impactPool = CreatePool("ImpactAudio", IMPACT_VOICE_COUNT, DzAudioBus.Impacts, IMPACT_VOICE_DB, false, true, false);
            _uiPool = CreatePool("UiAudio", UI_VOICE_COUNT, DzAudioBus.Ui, UI_VOICE_DB, true, false, false);
            _extraPool = CreatePool("ExtraAudio", EXTRA_VOICE_COUNT, DzAudioBus.Sfx, EXTRA_VOICE_DB, false, false, false);
            _shotPool = CreatePool("ShotAudio", SHOT_VOICE_COUNT, DzAudioBus.Sfx, SHOT_VOICE_DB, false, false, false);

            _extra3DPool = CreatePool("EnemyAudio", POSITIONAL_VOICE_COUNT, DzAudioBus.Sfx, -4.0f, false, false, true,
                ENEMY_MIN_DISTANCE, ENEMY_MAX_DISTANCE);
            _ui3DPool = CreatePool("HazardAudio", POSITIONAL_VOICE_COUNT, DzAudioBus.Sfx, -5.0f, false, false, true,
                HAZARD_MIN_DISTANCE, HAZARD_MAX_DISTANCE);
            _shot3DPool = CreatePool("ShotAudio3D", SHOT_VOICE_COUNT, DzAudioBus.Sfx, SHOT_VOICE_DB, false, false, true,
                SHOT_MIN_DISTANCE, SHOT_MAX_DISTANCE);

            LoadedClipCount = CombatAudio.PreloadAll();
            ReloadSettings();
        }

        // ---- Settings / category volumes ----

        /// <summary>Reloads master/SFX/music volumes from DzGameSettings and applies them.</summary>
        public void ReloadSettings()
        {
            Initialize();
            ApplySettings(DzGameSettings.Load());
        }

        public void ApplySettings(GameSettingsData settings)
        {
            GameSettingsData resolved = settings != null ? settings : new GameSettingsData();
            ApplyUserVolumes(resolved.MasterVolume, resolved.SfxVolume, resolved.MusicVolume);
        }

        public void ApplyUserVolumes(float master, float sfx, float music)
        {
            DzAudioMix.ApplyUserVolumes(master, sfx, music);
            RefreshVolumes();
        }

        public void SetBusVolume(DzAudioBus bus, float linearVolume)
        {
            DzAudioMix.SetVolume(bus, linearVolume);
            RefreshVolumes();
        }

        /// <summary>Re-applies DzAudioMix gains to every live source.</summary>
        public void RefreshVolumes()
        {
            ApplyMusicVolumes();
            if (_ambienceSource != null)
            {
                DzAudioMix.ApplyTo(_ambienceSource, DzAudioBus.Sfx, AMBIENCE_DB);
            }
            for (int poolIndex = 0; poolIndex < _allPools.Count; poolIndex++)
            {
                VoiceSlot[] slots = _allPools[poolIndex].Slots;
                if (slots == null)
                {
                    continue;
                }
                for (int slotIndex = 0; slotIndex < slots.Length; slotIndex++)
                {
                    VoiceSlot slot = slots[slotIndex];
                    if (slot != null && slot.Source != null)
                    {
                        DzAudioMix.ApplyTo(slot.Source, slot.Bus, slot.BaseDb);
                    }
                }
            }
        }

        private void ApplyMusicVolumes()
        {
            if (_musicSource != null)
            {
                DzAudioMix.ApplyTo(_musicSource, DzAudioBus.Music, _runMusicDb);
            }
            if (_pressureSource != null)
            {
                DzAudioMix.ApplyTo(_pressureSource, DzAudioBus.Music, _pressureMusicDb);
            }
        }

        // ---- Run / music / ambience ----

        /// <summary>Starts the synchronized run loop + pressure layer and sector ambience.</summary>
        public void StartRun(string sectorId)
        {
            Initialize();
            StartMusic();
            PlayAmbience(sectorId);
        }

        /// <summary>Starts music_run_loop at -4 dB and music_pressure_layer at -38 dB in sync.</summary>
        public void StartMusic()
        {
            Initialize();
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.Reset();
            _duckStage = DuckStage.None;
            _duckTimer = 0.0f;
            _endFadeActive = false;
            _endFadeElapsed = 0.0f;
            _useReliefTimer = false;
            _reliefLeft = 0.0f;
            _runMusicDb = MUSIC_BASE_DB;
            _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;

            ConfigureLoopSource(_musicSource, CombatAudio.RunMusicClip());
            ConfigureLoopSource(_pressureSource, CombatAudio.PressureMusicClip());
            if (_pressureSource != null)
            {
                _pressureSource.pitch = Music.PressurePitch;
            }

            bool hasRun = _musicSource != null && _musicSource.clip != null;
            bool hasPressure = _pressureSource != null && _pressureSource.clip != null;
            if (hasRun && hasPressure)
            {
                double startTime = AudioSettings.dspTime + 0.05;
                _musicSource.PlayScheduled(startTime);
                _pressureSource.PlayScheduled(startTime);
            }
            else
            {
                if (hasRun)
                {
                    _musicSource.Play();
                }
                if (hasPressure)
                {
                    _pressureSource.Play();
                }
            }
            ApplyMusicVolumes();
        }

        public void StopMusic()
        {
            if (_musicSource != null)
            {
                _musicSource.Stop();
            }
            if (_pressureSource != null)
            {
                _pressureSource.Stop();
            }
            _duckStage = DuckStage.None;
            _duckTimer = 0.0f;
            _endFadeActive = false;
            _endFadeElapsed = 0.0f;
            _useReliefTimer = false;
            _reliefLeft = 0.0f;
            _runMusicDb = MUSIC_BASE_DB;
            _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;
            if (Music != null)
            {
                Music.Reset();
            }
        }

        /// <summary>Looped per-sector ambience; unknown sectors fall back to quarantine_yard.</summary>
        public bool PlayAmbience(string sectorId)
        {
            Initialize();
            CurrentSectorId = sectorId;
            AudioClip clip = CombatAudio.AmbienceClip(sectorId);
            if (clip == null)
            {
                if (_ambienceSource != null)
                {
                    _ambienceSource.Stop();
                }
                return false;
            }
            if (_ambienceSource == null)
            {
                return false;
            }
            if (_ambienceSource.clip == clip && _ambienceSource.isPlaying)
            {
                return true;
            }
            _ambienceSource.Stop();
            _ambienceSource.clip = clip;
            _ambienceSource.loop = true;
            _ambienceSource.time = 0.0f;
            DzAudioMix.ApplyTo(_ambienceSource, DzAudioBus.Sfx, AMBIENCE_DB);
            _ambienceSource.Play();
            return true;
        }

        public void StopAmbience()
        {
            if (_ambienceSource != null)
            {
                _ambienceSource.Stop();
                _ambienceSource.clip = null;
            }
        }

        // ---- Pooled one-shots ----

        /// <summary>Weapon fire cue with 0.965..1.035 pitch jitter, -12.5 dB on SFX.</summary>
        public bool PlayShot(string profile, float pitch = 1.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.ShotClip(profile);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _shotPool != null ? _shotPool.Next() : null;
            float jitter = Random.Range(SHOT_PITCH_JITTER_MIN, SHOT_PITCH_JITTER_MAX);
            float resolvedPitch = (pitch > 0.0f ? pitch : 1.0f) * jitter;
            return PlayVoice(slot, clip, resolvedPitch, SHOT_VOICE_DB);
        }

        public bool PlayShotAt(string profile, Vector3 position, float pitch = 1.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.ShotClip(profile);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _shot3DPool != null ? _shot3DPool.Next() : null;
            if (slot == null || slot.Source == null)
            {
                return false;
            }
            slot.Source.transform.position = position;
            float jitter = Random.Range(SHOT_PITCH_JITTER_MIN, SHOT_PITCH_JITTER_MAX);
            float resolvedPitch = (pitch > 0.0f ? pitch : 1.0f) * jitter;
            return PlayVoice(slot, clip, resolvedPitch, SHOT_VOICE_DB);
        }

        /// <summary>Impact cue priority boss > kill > critical > hit, 0.95..1.05 jitter, -11 dB on Impacts.</summary>
        public bool PlayImpact(bool critical, bool killed, bool boss, float pitch = 1.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.ImpactClip(critical, killed, boss);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _impactPool != null ? _impactPool.Next() : null;
            float jitter = Random.Range(IMPACT_PITCH_JITTER_MIN, IMPACT_PITCH_JITTER_MAX);
            float resolvedPitch = (pitch > 0.0f ? pitch : 1.0f) * jitter;
            return PlayVoice(slot, clip, resolvedPitch, IMPACT_VOICE_DB);
        }

        /// <summary>UI cue on the UI bus, -8.5 dB (ignores AudioListener pause).</summary>
        public bool PlayUI(string key, float pitch = 1.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.UiClip(key);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _uiPool != null ? _uiPool.Next() : null;
            return PlayVoice(slot, clip, pitch, UI_VOICE_DB);
        }

        /// <summary>Positional hazard UI cue (SectorHazard.gd: -5 dB, 5 m / 24 m).</summary>
        public bool PlayUIAt(string key, Vector3 position, float pitch = 1.0f, float volumeDb = -5.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.UiClip(key);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _ui3DPool != null ? _ui3DPool.Next() : null;
            if (slot == null || slot.Source == null)
            {
                return false;
            }
            slot.Source.transform.position = position;
            return PlayVoice(slot, clip, pitch, volumeDb);
        }

        /// <summary>Extra cue on SFX, default -7.5 dB (Main.gd _play_extra_cue).</summary>
        public bool PlayExtra(string key, float pitch = 1.0f, float volumeDb = EXTRA_VOICE_DB)
        {
            Initialize();
            AudioClip clip = CombatAudio.ExtraClip(key);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _extraPool != null ? _extraPool.Next() : null;
            return PlayVoice(slot, clip, pitch, volumeDb);
        }

        /// <summary>Positional enemy cue (Enemy.gd _play_cue: -4 dB, 4.5 m / 26 m).</summary>
        public bool PlayExtraAt(string key, Vector3 position, float pitch = 1.0f, float volumeDb = -4.0f)
        {
            Initialize();
            AudioClip clip = CombatAudio.ExtraClip(key);
            if (clip == null)
            {
                return false;
            }
            VoiceSlot slot = _extra3DPool != null ? _extra3DPool.Next() : null;
            if (slot == null || slot.Source == null)
            {
                return false;
            }
            slot.Source.transform.position = position;
            return PlayVoice(slot, clip, pitch, volumeDb);
        }

        /// <summary>
        /// Boss stinger (SFX, -6 dB) + boss_roar extra (0.95 pitch, -5 dB) + run-music
        /// duck to -10 dB for 0.08 s attack, 1.55 s hold, 0.70 s quad ease-out.
        /// </summary>
        public bool PlayBossStinger()
        {
            Initialize();
            bool stingerPlayed = false;
            AudioClip stinger = CombatAudio.BossStingerClip();
            if (stinger != null && _bossSlot != null)
            {
                stingerPlayed = PlayVoice(_bossSlot, stinger, 1.0f, BOSS_STINGER_DB);
            }
            bool roarPlayed = PlayExtra("boss_roar", BOSS_ROAR_PITCH, BOSS_ROAR_VOLUME_DB);

            if (Music != null)
            {
                Music.BossActive = true;
                if (Music.BossPhaseLevel < 1)
                {
                    Music.BossPhaseLevel = 1;
                }
                Music.BossDefeatReliefActive = false;
            }
            _useReliefTimer = false;
            _reliefLeft = 0.0f;

            if (_musicSource != null && _musicSource.clip != null && _musicSource.isPlaying)
            {
                StartDuckSequence();
            }
            return stingerPlayed || roarPlayed;
        }

        public bool PlayBoss()
        {
            return PlayBossStinger();
        }

        // ---- Adaptive music state hooks ----

        public void SetDirectorPhase(string phase)
        {
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.DirectorPhase = string.IsNullOrEmpty(phase) ? AdaptiveMusic.PHASE_BREACH : phase;
        }

        public void SetBossActive(bool active)
        {
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.BossActive = active;
        }

        public void SetBossPhaseLevel(int phaseLevel)
        {
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.BossPhaseLevel = Mathf.Max(1, phaseLevel);
        }

        /// <summary>Mirrors Main.gd _on_boss_phase_changed: max(existing, phase).</summary>
        public void OnBossPhaseChanged(int phase)
        {
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.BossActive = true;
            Music.BossPhaseLevel = Mathf.Max(Music.BossPhaseLevel, Mathf.Max(1, phase));
        }

        /// <summary>Boss kill: relief target -24 dB, boss lift/pitch reset to phase 1.</summary>
        public void OnBossDefeated(float reliefSeconds = BOSS_DEFEAT_RELIEF_DURATION)
        {
            if (Music != null)
            {
                Music.BossActive = false;
                Music.BossPhaseLevel = 1;
            }
            StartBossDefeatRelief(reliefSeconds);
        }

        public void StartBossDefeatRelief(float seconds = BOSS_DEFEAT_RELIEF_DURATION)
        {
            _reliefLeft = Mathf.Max(_reliefLeft, Mathf.Max(0.0f, seconds));
            _useReliefTimer = true;
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.BossDefeatReliefActive = _reliefLeft > 0.0f;
        }

        public void SetBossDefeatRelief(bool active)
        {
            _useReliefTimer = false;
            _reliefLeft = 0.0f;
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            Music.BossDefeatReliefActive = active;
        }

        public void SetDirectorState(string phase, bool bossActive, int bossPhaseLevel, bool bossDefeatReliefActive)
        {
            SetDirectorPhase(phase);
            Music.BossActive = bossActive;
            Music.BossPhaseLevel = Mathf.Max(1, bossPhaseLevel);
            SetBossDefeatRelief(bossDefeatReliefActive);
        }

        /// <summary>
        /// Run end: plays level_up (win) or game_over (lose), stops boss stinger,
        /// fades run music to -18 dB over 0.55 s and pressure layer to -38 dB over 0.36 s.
        /// </summary>
        public void NotifyRunEnded(bool won)
        {
            Initialize();
            if (Music != null)
            {
                Music.BossActive = false;
                Music.BossDefeatReliefActive = false;
                Music.BossPhaseLevel = 1;
            }
            _useReliefTimer = false;
            _reliefLeft = 0.0f;
            PlayUI(won ? "level_up" : "game_over");
            FadeMusicForRunEnd();
        }

        public void FadeMusicForRunEnd()
        {
            Initialize();
            if (_bossSlot != null && _bossSlot.Source != null)
            {
                _bossSlot.Source.Stop();
            }
            _duckStage = DuckStage.None;
            _duckTimer = 0.0f;
            if (Music != null)
            {
                Music.RunEnded = true;
            }
            _runEndStartDb = _runMusicDb;
            _pressureEndStartDb = _pressureMusicDb;
            _endFadeElapsed = 0.0f;
            _endFadeActive = true;
        }

        // ---- Low-health heartbeat ----

        /// <summary>
        /// Port of Main.gd _update_low_health_audio. Returns true when the
        /// ui_hit_player heartbeat cue fired this tick.
        /// </summary>
        public bool UpdateLowHealthAudio(float delta, float health, float maxHealth, bool gameOver, float elapsed)
        {
            if (Music == null)
            {
                Music = new AdaptiveMusic();
            }
            if (!Music.TickLowHealth(delta, health, maxHealth, gameOver, elapsed))
            {
                return false;
            }
            float pitch = AdaptiveMusic.LowHealthBeatPitch(elapsed);
            return PlayExtra("ui_hit_player", pitch, LOW_HEALTH_BEAT_DB);
        }

        /// <summary>Stores vitals so Update() drives the 1.15 s low-health heartbeat automatically.</summary>
        public void SetPlayerState(float health, float maxHealth, float elapsed, bool gameOver)
        {
            _playerHealth = health;
            _playerMaxHealth = maxHealth;
            _elapsed = elapsed;
            _gameOver = gameOver;
            _trackLowHealth = true;
        }

        public void SetLowHealthTracking(bool enabled)
        {
            _trackLowHealth = enabled;
            if (!enabled && Music != null)
            {
                Music.TickLowHealth(0.0f, 1.0f, 1.0f, true, 0.0f);
            }
        }

        // ---- Lifecycle / update ----

        private void Update()
        {
            if (!_initialized)
            {
                return;
            }
            float delta = Time.deltaTime;
            float unscaledDelta = Time.unscaledDeltaTime;

            if (Music != null)
            {
                if (_useReliefTimer)
                {
                    if (_reliefLeft > 0.0f)
                    {
                        _reliefLeft = Mathf.Max(0.0f, _reliefLeft - Mathf.Max(delta, 0.0f));
                    }
                    Music.BossDefeatReliefActive = _reliefLeft > 0.0f;
                }

                Music.Tick(delta);
                if (!_endFadeActive && !Music.RunEnded)
                {
                    _pressureMusicDb = Music.PressureVolumeDb;
                }
                if (_pressureSource != null)
                {
                    _pressureSource.pitch = Music.PressurePitch;
                }
            }

            UpdateDucking(unscaledDelta);
            UpdateEndFade(unscaledDelta);

            if (_trackLowHealth && Music != null)
            {
                UpdateLowHealthAudio(delta, _playerHealth, _playerMaxHealth, _gameOver, _elapsed);
            }

            ApplyMusicVolumes();
        }

        private void StartDuckSequence()
        {
            if (_endFadeActive)
            {
                return;
            }
            _duckStage = DuckStage.Down;
            _duckTimer = 0.0f;
            _duckStartDb = _runMusicDb;
        }

        private void UpdateDucking(float unscaledDelta)
        {
            if (_duckStage == DuckStage.None)
            {
                return;
            }
            _duckTimer += Mathf.Max(unscaledDelta, 0.0f);
            switch (_duckStage)
            {
                case DuckStage.Down:
                {
                    float t = Mathf.Clamp01(_duckTimer / MUSIC_DUCK_DOWN_SECONDS);
                    _runMusicDb = Mathf.Lerp(_duckStartDb, MUSIC_DUCK_DB, t);
                    if (_duckTimer >= MUSIC_DUCK_DOWN_SECONDS)
                    {
                        _duckStage = DuckStage.Hold;
                        _duckTimer = 0.0f;
                        _runMusicDb = MUSIC_DUCK_DB;
                    }
                    break;
                }
                case DuckStage.Hold:
                {
                    if (_duckTimer >= MUSIC_DUCK_HOLD_SECONDS)
                    {
                        _duckStage = DuckStage.Up;
                        _duckTimer = 0.0f;
                        _duckStartDb = _runMusicDb;
                    }
                    break;
                }
                case DuckStage.Up:
                {
                    float t = Mathf.Clamp01(_duckTimer / MUSIC_DUCK_UP_SECONDS);
                    float eased = EaseOutQuad(t);
                    _runMusicDb = Mathf.Lerp(_duckStartDb, MUSIC_BASE_DB, eased);
                    if (_duckTimer >= MUSIC_DUCK_UP_SECONDS)
                    {
                        _duckStage = DuckStage.None;
                        _duckTimer = 0.0f;
                        _runMusicDb = MUSIC_BASE_DB;
                    }
                    break;
                }
            }
        }

        private void UpdateEndFade(float unscaledDelta)
        {
            if (!_endFadeActive)
            {
                return;
            }
            _endFadeElapsed += Mathf.Max(unscaledDelta, 0.0f);
            float runT = Mathf.Clamp01(_endFadeElapsed / MUSIC_GAME_OVER_FADE_SECONDS);
            float pressureT = Mathf.Clamp01(_endFadeElapsed / MUSIC_PRESSURE_END_FADE_SECONDS);
            _runMusicDb = Mathf.Lerp(_runEndStartDb, MUSIC_GAME_OVER_DB, EaseOutQuad(runT));
            _pressureMusicDb = Mathf.Lerp(_pressureEndStartDb, MUSIC_PRESSURE_BREACH_DB, EaseOutQuad(pressureT));
            if (_endFadeElapsed >= Mathf.Max(MUSIC_GAME_OVER_FADE_SECONDS, MUSIC_PRESSURE_END_FADE_SECONDS))
            {
                _runMusicDb = MUSIC_GAME_OVER_DB;
                _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;
                _endFadeActive = false;
            }
        }

        private static float EaseOutQuad(float t)
        {
            return 1.0f - (1.0f - t) * (1.0f - t);
        }

        public void StopAll()
        {
            if (_musicSource != null)
            {
                _musicSource.Stop();
            }
            if (_pressureSource != null)
            {
                _pressureSource.Stop();
            }
            if (_ambienceSource != null)
            {
                _ambienceSource.Stop();
            }
            for (int poolIndex = 0; poolIndex < _allPools.Count; poolIndex++)
            {
                VoiceSlot[] slots = _allPools[poolIndex].Slots;
                if (slots == null)
                {
                    continue;
                }
                for (int slotIndex = 0; slotIndex < slots.Length; slotIndex++)
                {
                    VoiceSlot slot = slots[slotIndex];
                    if (slot != null && slot.Source != null)
                    {
                        slot.Source.Stop();
                    }
                }
            }
            _duckStage = DuckStage.None;
            _duckTimer = 0.0f;
            _endFadeActive = false;
            _endFadeElapsed = 0.0f;
            _useReliefTimer = false;
            _reliefLeft = 0.0f;
            _trackLowHealth = false;
            _runMusicDb = MUSIC_BASE_DB;
            _pressureMusicDb = MUSIC_PRESSURE_BREACH_DB;
            if (Music != null)
            {
                Music.Reset();
            }
        }

        // ---- Source construction ----

        private AudioSource CreateLoopSource(string name, DzAudioBus bus, float baseDb)
        {
            AudioSource source = CreateSourceObject(name, bus, baseDb, true);
            return source;
        }

        private AudioSource CreateSourceObject(string name, DzAudioBus bus, float baseDb, bool loop)
        {
            GameObject host = new GameObject(name);
            host.transform.SetParent(transform, false);
            AudioSource source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0.0f;
            source.volume = 1.0f;
            DzAudioMix.ApplyTo(source, bus, baseDb);
            return source;
        }

        private VoicePool CreatePool(
            string namePrefix,
            int count,
            DzAudioBus bus,
            float baseDb,
            bool ignoreListenerPause,
            bool impactReverb,
            bool spatial3D,
            float minDistance = 4.5f,
            float maxDistance = 26.0f)
        {
            int size = Mathf.Max(1, count);
            VoiceSlot[] slots = new VoiceSlot[size];
            for (int i = 0; i < size; i++)
            {
                string name = i == 0 ? namePrefix : namePrefix + "_" + i;
                AudioSource source = CreateSourceObject(name, bus, baseDb, false);
                source.ignoreListenerPause = ignoreListenerPause;
                if (spatial3D)
                {
                    source.spatialBlend = 1.0f;
                    source.minDistance = minDistance;
                    source.maxDistance = maxDistance;
                    source.rolloffMode = AudioRolloffMode.Logarithmic;
                    source.dopplerLevel = 0.0f;
                }
                if (impactReverb)
                {
                    AddImpactReverb(source);
                }
                slots[i] = new VoiceSlot(source, bus, baseDb);
            }
            VoicePool pool = new VoicePool(slots);
            _allPools.Add(pool);
            return pool;
        }

        private static void AddImpactReverb(AudioSource source)
        {
            if (source == null)
            {
                return;
            }
            AudioReverbFilter reverb = source.gameObject.AddComponent<AudioReverbFilter>();
            reverb.reverbPreset = AudioReverbPreset.User;
            reverb.dryLevel = IMPACT_REVERB_DRY_LEVEL;
            reverb.room = IMPACT_REVERB_ROOM;
            reverb.roomHF = 0.0f;
            reverb.roomLF = 0.0f;
            reverb.decayTime = IMPACT_REVERB_DECAY_SECONDS;
            reverb.decayHFRatio = IMPACT_REVERB_DECAY_HF_RATIO;
            reverb.reflectionsLevel = IMPACT_REVERB_REFLECTIONS_LEVEL;
            reverb.reflectionsDelay = 0.01f;
            reverb.reverbLevel = IMPACT_REVERB_LEVEL;
            reverb.reverbDelay = 0.02f;
            reverb.diffusion = IMPACT_REVERB_DIFFUSION;
            reverb.density = 100.0f;
            reverb.hfReference = IMPACT_REVERB_HF_REFERENCE;
            reverb.lfReference = IMPACT_REVERB_LF_REFERENCE;
            reverb.enabled = true;
        }

        private void ConfigureLoopSource(AudioSource source, AudioClip clip)
        {
            if (source == null)
            {
                return;
            }
            source.Stop();
            source.clip = clip;
            source.loop = true;
            source.time = 0.0f;
        }

        private static bool PlayVoice(VoiceSlot slot, AudioClip clip, float pitch, float baseDb)
        {
            if (slot == null || slot.Source == null || clip == null)
            {
                return false;
            }
            slot.BaseDb = baseDb;
            AudioSource source = slot.Source;
            source.Stop();
            source.clip = clip;
            source.loop = false;
            source.pitch = Mathf.Clamp(pitch > 0.0f ? pitch : 1.0f, 0.05f, 3.0f);
            DzAudioMix.ApplyTo(source, slot.Bus, baseDb);
            source.Play();
            return true;
        }
    }
}
