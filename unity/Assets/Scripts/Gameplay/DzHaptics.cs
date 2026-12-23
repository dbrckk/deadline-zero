using System;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of godot/scripts/Haptics.gd (static helper) with a Unity Android vibrator backend.
    /// Settings-aware: gated on HapticsEnabled, persisted under the same "haptics_enabled"
    /// key as GameSettings.gd (comfort/haptics_enabled). DzSettings should sync this property
    /// when the settings screen loads/saves.
    /// </summary>
    public static class DzHaptics
    {
        private const string HapticsPrefsKey = "haptics_enabled";
        private const int DefaultAmplitudeInt = 255;

        private static bool _hapticsEnabled = true;
        private static bool _settingsLoaded;
        private static AndroidJavaObject _vibrator;
        private static bool _vibratorResolved;
        private static int _sdkInt = -1;

        /// <summary>Comfort setting: when false all haptic pulses are suppressed.</summary>
        public static bool HapticsEnabled
        {
            get
            {
                EnsureSettingsLoaded();
                return _hapticsEnabled;
            }
            set
            {
                _settingsLoaded = true;
                _hapticsEnabled = value;
                PlayerPrefs.SetInt(HapticsPrefsKey, value ? 1 : 0);
            }
        }

        public static int PatternFor(string kind)
        {
            switch (kind)
            {
                case "hit":
                    return 18;
                case "critical":
                    return 38;
                case "boss":
                    return 72;
                default:
                    return 0;
            }
        }

        public static string EventForImpact(bool critical, bool killed, bool boss)
        {
            if (boss)
            {
                return "boss";
            }
            if (critical || killed)
            {
                return "critical";
            }
            return "hit";
        }

        public static float AmplitudeFor(string kind)
        {
            switch (kind)
            {
                case "hit":
                    return 0.32f;
                case "critical":
                    return 0.58f;
                case "boss":
                    return 0.82f;
                default:
                    return 0.0f;
            }
        }

        public static void Pulse(string kind)
        {
            if (!HapticsEnabled)
            {
                return;
            }
            int duration = PatternFor(kind);
            if (duration <= 0)
            {
                return;
            }
            Vibrate(duration, AmplitudeFor(kind));
        }

        private static void EnsureSettingsLoaded()
        {
            if (_settingsLoaded)
            {
                return;
            }
            _settingsLoaded = true;
            _hapticsEnabled = PlayerPrefs.GetInt(HapticsPrefsKey, 1) != 0;
        }

        private static void Vibrate(int milliseconds, float amplitude)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                try
                {
                    if (VibrateAndroid(milliseconds, amplitude))
                    {
                        return;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("DzHaptics: Android vibrator unavailable: " + exception.Message);
                }
            }
            // Fallback: Unity's handheld vibration (no-op on desktop/editor).
            Handheld.Vibrate();
        }

        private static bool VibrateAndroid(int milliseconds, float amplitude)
        {
            AndroidJavaObject vibrator = GetVibrator();
            if (vibrator == null)
            {
                return false;
            }

            if (_sdkInt >= 26)
            {
                int amplitudeInt = Mathf.Clamp(
                    Mathf.RoundToInt(Mathf.Clamp01(amplitude) * 255f),
                    1,
                    DefaultAmplitudeInt);
                using (AndroidJavaClass vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
                {
                    AndroidJavaObject effect = vibrationEffect.CallStatic<AndroidJavaObject>(
                        "createOneShot", (long)milliseconds, amplitudeInt);
                    if (effect == null)
                    {
                        return false;
                    }
                    try
                    {
                        vibrator.Call("vibrate", effect);
                    }
                    finally
                    {
                        effect.Dispose();
                    }
                }
                return true;
            }

            // Legacy vibrate(long milliseconds) ignores amplitude.
            vibrator.Call("vibrate", (long)milliseconds);
            return true;
        }

        private static AndroidJavaObject GetVibrator()
        {
            if (_vibratorResolved)
            {
                return _vibrator;
            }
            _vibratorResolved = true;
            try
            {
                using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    _sdkInt = version.GetStatic<int>("SDK_INT");
                }
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity != null)
                    {
                        _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("DzHaptics: failed to resolve Android vibrator: " + exception.Message);
                _vibrator = null;
            }
            return _vibrator;
        }
    }
}
