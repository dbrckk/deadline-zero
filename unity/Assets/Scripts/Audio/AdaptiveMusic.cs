using UnityEngine;

namespace DeadlineZero.Audio
{
    /// <summary>
    /// Port of the adaptive pressure-music and low-health audio logic in
    /// godot/scripts/Main.gd (DZRunDirector phases + _update_music_pressure /
    /// _update_low_health_audio).
    ///
    /// Pressure layer targets:
    ///   relief -> -24 dB, boss -> -1 dB,
    ///   SURGE -> -22 dB, PRESSURE -> -15 dB, OVERRUN -> -9 dB,
    ///   EXTINCTION -> -4 dB, default/BREACH -> -38 dB.
    /// Volume/pitch ease with move_toward (8 dB/s and 0.8 pitch/s), with a
    /// 1.2 dB mix lift and 0.055 pitch lift per boss phase above phase 1.
    /// </summary>
    public sealed class AdaptiveMusic
    {
        public const string PHASE_BREACH = "BREACH";
        public const string PHASE_SURGE = "SURGE";
        public const string PHASE_PRESSURE = "PRESSURE";
        public const string PHASE_OVERRUN = "OVERRUN";
        public const string PHASE_EXTINCTION = "EXTINCTION";

        public const float MUSIC_BASE_DB = -4.0f;
        public const float MUSIC_DUCK_DB = -10.0f;
        public const float PRESSURE_BREACH_DB = -38.0f;
        public const float PRESSURE_SURGE_DB = -22.0f;
        public const float PRESSURE_PRESSURE_DB = -15.0f;
        public const float PRESSURE_OVERRUN_DB = -9.0f;
        public const float PRESSURE_EXTINCTION_DB = -4.0f;
        public const float PRESSURE_BOSS_DB = -1.0f;
        public const float PRESSURE_RELIEF_DB = -24.0f;
        public const float MUSIC_GAME_OVER_DB = -18.0f;

        public const float PRESSURE_RESPONSE_DB_PER_SECOND = 8.0f;
        public const float PRESSURE_PITCH_RESPONSE_PER_SECOND = 0.8f;
        public const float BOSS_MIX_LIFT_PER_PHASE_DB = 1.2f;
        public const float BOSS_PITCH_LIFT_PER_PHASE = 0.055f;

        public const float LOW_HEALTH_BEAT_INTERVAL = 1.15f;
        public const float LOW_HEALTH_THRESHOLD_RATIO = 0.30f;
        public const float LOW_HEALTH_BEAT_DB = -13.0f;
        public const float LOW_HEALTH_BEAT_PITCH_BASE = 0.62f;
        public const float LOW_HEALTH_BEAT_PITCH_AMPLITUDE = 0.04f;
        public const float LOW_HEALTH_BEAT_PITCH_FREQUENCY = 2.4f;

        private float _lowHealthClock;

        /// <summary>Director run phase (BREACH/SURGE/PRESSURE/OVERRUN/EXTINCTION).</summary>
        public string DirectorPhase { get; set; }

        public bool BossActive { get; set; }
        public bool BossDefeatReliefActive { get; set; }
        public int BossPhaseLevel { get; set; }
        public bool RunEnded { get; set; }

        /// <summary>Current pressure-layer volume in dB (Godot music_pressure_audio.volume_db).</summary>
        public float PressureVolumeDb { get; private set; }

        /// <summary>Current pressure-layer pitch (Godot music_pressure_audio.pitch_scale).</summary>
        public float PressurePitch { get; private set; }

        public float LowHealthClock
        {
            get { return _lowHealthClock; }
        }

        public float PressureTargetDb
        {
            get
            {
                return TargetDbFor(DirectorPhase, BossActive, BossDefeatReliefActive);
            }
        }

        public float BossMixLiftDb
        {
            get
            {
                return BossActive
                    ? BOSS_MIX_LIFT_PER_PHASE_DB * Mathf.Max(BossPhaseLevel - 1, 0)
                    : 0.0f;
            }
        }

        public float EffectivePressureTargetDb
        {
            get { return PressureTargetDb + BossMixLiftDb; }
        }

        public float PressurePitchTarget
        {
            get { return 1.0f + BOSS_PITCH_LIFT_PER_PHASE * Mathf.Max(BossPhaseLevel - 1, 0); }
        }

        public AdaptiveMusic()
        {
            Reset();
        }

        /// <summary>Resets run-scoped adaptive state (start of a run / fresh director).</summary>
        public void Reset()
        {
            DirectorPhase = PHASE_BREACH;
            BossActive = false;
            BossDefeatReliefActive = false;
            BossPhaseLevel = 1;
            RunEnded = false;
            PressureVolumeDb = PRESSURE_BREACH_DB;
            PressurePitch = 1.0f;
            _lowHealthClock = 0.0f;
        }

        public static float TargetDbForPhase(string phase)
        {
            string normalized = string.IsNullOrEmpty(phase) ? string.Empty : phase.Trim().ToUpperInvariant();
            switch (normalized)
            {
                case PHASE_SURGE:
                    return PRESSURE_SURGE_DB;
                case PHASE_PRESSURE:
                    return PRESSURE_PRESSURE_DB;
                case PHASE_OVERRUN:
                    return PRESSURE_OVERRUN_DB;
                case PHASE_EXTINCTION:
                    return PRESSURE_EXTINCTION_DB;
                default:
                    return PRESSURE_BREACH_DB;
            }
        }

        /// <summary>
        /// Matches Main.gd _music_pressure_target_db(): relief outranks boss,
        /// which outranks the run director phase.
        /// </summary>
        public static float TargetDbFor(string phase, bool bossActive, bool bossDefeatReliefActive)
        {
            if (bossDefeatReliefActive)
            {
                return PRESSURE_RELIEF_DB;
            }
            if (bossActive)
            {
                return PRESSURE_BOSS_DB;
            }
            return TargetDbForPhase(phase);
        }

        /// <summary>Godot move_toward pressure volume/pitch update (physics step).</summary>
        public void Tick(float delta)
        {
            if (RunEnded)
            {
                return;
            }
            float dt = Mathf.Max(delta, 0.0f);
            PressureVolumeDb = Mathf.MoveTowards(
                PressureVolumeDb,
                PressureTargetDb + BossMixLiftDb,
                dt * PRESSURE_RESPONSE_DB_PER_SECOND);
            PressurePitch = Mathf.MoveTowards(
                PressurePitch,
                PressurePitchTarget,
                dt * PRESSURE_PITCH_RESPONSE_PER_SECOND);
        }

        /// <summary>
        /// Port of Main.gd _update_low_health_audio: returns true when the
        /// heartbeat cue should fire this tick. Caller plays "ui_hit_player"
        /// with LowHealthBeatPitch(elapsed) and LOW_HEALTH_BEAT_DB.
        /// </summary>
        public bool TickLowHealth(float delta, float health, float maxHealth, bool gameOver, float elapsed)
        {
            if (gameOver || health <= 0.0f || maxHealth <= 0.0f)
            {
                _lowHealthClock = 0.0f;
                return false;
            }
            if (health / Mathf.Max(maxHealth, 1.0f) >= LOW_HEALTH_THRESHOLD_RATIO)
            {
                _lowHealthClock = 0.0f;
                return false;
            }
            _lowHealthClock -= Mathf.Max(delta, 0.0f);
            if (_lowHealthClock <= 0.0f)
            {
                _lowHealthClock = LOW_HEALTH_BEAT_INTERVAL;
                return true;
            }
            return false;
        }

        public static float LowHealthBeatPitch(float elapsed)
        {
            return LOW_HEALTH_BEAT_PITCH_BASE
                + LOW_HEALTH_BEAT_PITCH_AMPLITUDE * Mathf.Sin(elapsed * LOW_HEALTH_BEAT_PITCH_FREQUENCY);
        }
    }
}
