using UnityEngine;

namespace DeadlineZero.Core
{
    /// <summary>Port of the four Godot buses configured by AudioMix.gd.</summary>
    public enum DzAudioBus
    {
        Master = 0,
        Music = 1,
        Sfx = 2,
        Ui = 3,
        Impacts = 4
    }

    /// <summary>
    /// Port of godot/scripts/AudioMix.gd (DZAudioMix).
    /// Unity cannot create AudioMixer assets or bus effects programmatically, so this class
    /// keeps the Godot bus graph/effect constants as authoritative data plus a static
    /// per-category volume state that can be applied to AudioSource.volume in dB.
    /// Routing to mirror in a hand-authored AudioMixer asset:
    ///   Music -> Master, SFX -> Master, UI -> Master, Impacts -> SFX (-> Master).
    /// </summary>
    public static class DzAudioMix
    {
        public const string MASTER_BUS = "Master";
        public const string MUSIC_BUS = "Music";
        public const string SFX_BUS = "SFX";
        public const string UI_BUS = "UI";
        public const string IMPACTS_BUS = "Impacts";

        // Compressor on Impacts: threshold -16 dB, ratio 3:1, attack 6000 us (6 ms), release 140 ms.
        public const float IMPACTS_COMPRESSOR_THRESHOLD_DB = -16.0f;
        public const float IMPACTS_COMPRESSOR_RATIO = 3.0f;
        public const float IMPACTS_COMPRESSOR_ATTACK_US = 6000.0f;
        public const float IMPACTS_COMPRESSOR_ATTACK_MS = 6.0f;
        public const float IMPACTS_COMPRESSOR_RELEASE_MS = 140.0f;

        // Reverb on Impacts (second effect after the compressor).
        public const float IMPACTS_REVERB_ROOM_SIZE = 0.30f;
        public const float IMPACTS_REVERB_DAMPING = 0.62f;
        public const float IMPACTS_REVERB_SPREAD = 0.55f;
        public const float IMPACTS_REVERB_WET = 0.09f;
        public const float IMPACTS_REVERB_DRY = 1.0f;

        // Limiter on SFX.
        public const float SFX_LIMITER_CEILING_DB = -1.0f;
        public const float SFX_LIMITER_THRESHOLD_DB = -3.0f;

        // EQ6 on UI: 0..5 bands (Hz) with their gains (dB).
        public static readonly float[] UI_EQ_BAND_FREQUENCIES_HZ = { 32f, 100f, 320f, 1000f, 3200f, 8000f };
        public static readonly float[] UI_EQ_BAND_GAINS_DB = { -1.5f, 0.0f, 0.0f, 0.0f, 0.8f, 0.4f };

        // Limiter on Master.
        public const float MASTER_LIMITER_CEILING_DB = -0.8f;
        public const float MASTER_LIMITER_THRESHOLD_DB = -1.5f;

        private const float MinLinearVolume = 0.0001f;

        private static float _masterVolume = 1.0f;
        private static float _musicVolume = 1.0f;
        private static float _sfxVolume = 1.0f;
        private static float _uiVolume = 1.0f;
        private static float _impactsVolume = 1.0f;

        public static float MasterVolume
        {
            get { return _masterVolume; }
            set { _masterVolume = Mathf.Clamp01(value); }
        }

        public static float MusicVolume
        {
            get { return _musicVolume; }
            set { _musicVolume = Mathf.Clamp01(value); }
        }

        public static float SfxVolume
        {
            get { return _sfxVolume; }
            set { _sfxVolume = Mathf.Clamp01(value); }
        }

        public static float UiVolume
        {
            get { return _uiVolume; }
            set { _uiVolume = Mathf.Clamp01(value); }
        }

        public static float ImpactsVolume
        {
            get { return _impactsVolume; }
            set { _impactsVolume = Mathf.Clamp01(value); }
        }

        public static string BusName(DzAudioBus bus)
        {
            switch (bus)
            {
                case DzAudioBus.Music:
                    return MUSIC_BUS;
                case DzAudioBus.Sfx:
                    return SFX_BUS;
                case DzAudioBus.Ui:
                    return UI_BUS;
                case DzAudioBus.Impacts:
                    return IMPACTS_BUS;
                default:
                    return MASTER_BUS;
            }
        }

        /// <summary>Godot set_bus_send target for the bus ("" for Master, which has no send).</summary>
        public static string SendTarget(DzAudioBus bus)
        {
            switch (bus)
            {
                case DzAudioBus.Music:
                case DzAudioBus.Sfx:
                case DzAudioBus.Ui:
                    return MASTER_BUS;
                case DzAudioBus.Impacts:
                    return SFX_BUS;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Linear category gain including the send chain (Impacts -> SFX -> Master,
        /// Music/UI/SFX -> Master). Matches the Godot bus routing.
        /// </summary>
        public static float EffectiveVolume(DzAudioBus bus)
        {
            switch (bus)
            {
                case DzAudioBus.Master:
                    return _masterVolume;
                case DzAudioBus.Music:
                    return _musicVolume * _masterVolume;
                case DzAudioBus.Sfx:
                    return _sfxVolume * _masterVolume;
                case DzAudioBus.Ui:
                    return _uiVolume * _masterVolume;
                case DzAudioBus.Impacts:
                    return _impactsVolume * _sfxVolume * _masterVolume;
                default:
                    return _masterVolume;
            }
        }

        public static float GetVolume(DzAudioBus bus)
        {
            switch (bus)
            {
                case DzAudioBus.Music:
                    return _musicVolume;
                case DzAudioBus.Sfx:
                    return _sfxVolume;
                case DzAudioBus.Ui:
                    return _uiVolume;
                case DzAudioBus.Impacts:
                    return _impactsVolume;
                default:
                    return _masterVolume;
            }
        }

        public static void SetVolume(DzAudioBus bus, float linearVolume)
        {
            float clamped = Mathf.Clamp01(linearVolume);
            switch (bus)
            {
                case DzAudioBus.Music:
                    _musicVolume = clamped;
                    break;
                case DzAudioBus.Sfx:
                    _sfxVolume = clamped;
                    break;
                case DzAudioBus.Ui:
                    _uiVolume = clamped;
                    break;
                case DzAudioBus.Impacts:
                    _impactsVolume = clamped;
                    break;
                default:
                    _masterVolume = clamped;
                    break;
            }
        }

        /// <summary>Apply the GameSettings.gd audio defaults/values (master, sfx, music linear 0..1).</summary>
        public static void ApplyUserVolumes(float master, float sfx, float music)
        {
            _masterVolume = Mathf.Clamp01(master);
            _sfxVolume = Mathf.Clamp01(sfx);
            _musicVolume = Mathf.Clamp01(music);
        }

        public static void ResetToDefaults()
        {
            _masterVolume = 1.0f;
            _musicVolume = 1.0f;
            _sfxVolume = 1.0f;
            _uiVolume = 1.0f;
            _impactsVolume = 1.0f;
        }

        public static float LinearToDb(float linear)
        {
            return 20.0f * Mathf.Log10(Mathf.Max(linear, MinLinearVolume));
        }

        public static float DbToLinear(float db)
        {
            return Mathf.Pow(10.0f, db / 20.0f);
        }

        /// <summary>
        /// Combined category volume in dB for a source whose Godot AudioStreamPlayer.volume_db
        /// was <paramref name="baseDb"/> (e.g. MUSIC_BASE_DB = -4.0, ambience -3.0, impacts -11.0, UI -8.5).
        /// </summary>
        public static float VolumeDb(DzAudioBus bus, float baseDb = 0.0f)
        {
            return baseDb + LinearToDb(EffectiveVolume(bus));
        }

        /// <summary>
        /// Apply category volume (and an optional per-source base gain in dB) to an AudioSource's
        /// linear volume. Unity AudioSource.volume is linear 0..1, so the result is clamped to 1.
        /// </summary>
        public static void ApplyTo(AudioSource source, DzAudioBus bus, float baseDb = 0.0f)
        {
            if (source == null)
            {
                return;
            }
            source.volume = Mathf.Clamp01(DbToLinear(VolumeDb(bus, baseDb)));
        }
    }
}
