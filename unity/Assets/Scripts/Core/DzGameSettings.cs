using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace DeadlineZero.Core
{
    /// <summary>Typed game settings mirroring DZGameSettings.DEFAULTS keys.</summary>
    public sealed class GameSettingsData
    {
        public float MasterVolume = 0.85f;
        public float SfxVolume = 0.90f;
        public float MusicVolume = 0.62f;
        public bool HapticsEnabled = true;
        public bool ReducedFlashes = false;
        public bool CameraShakeEnabled = true;
        public bool HitStopEnabled = true;
        public string Language = "en";
        public bool ColorblindSafe = false;
        public bool LargeText = false;
        public bool PerformanceMode = false;

        public GameSettingsData Clone()
        {
            return (GameSettingsData)MemberwiseClone();
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> data = new Dictionary<string, object>(StringComparer.Ordinal);
            data["master_volume"] = MasterVolume;
            data["sfx_volume"] = SfxVolume;
            data["music_volume"] = MusicVolume;
            data["haptics_enabled"] = HapticsEnabled;
            data["reduced_flashes"] = ReducedFlashes;
            data["camera_shake_enabled"] = CameraShakeEnabled;
            data["hit_stop_enabled"] = HitStopEnabled;
            data["language"] = Language;
            data["colorblind_safe"] = ColorblindSafe;
            data["large_text"] = LargeText;
            data["performance_mode"] = PerformanceMode;
            return data;
        }

        public static GameSettingsData FromDictionary(IDictionary<string, object> raw)
        {
            GameSettingsData settings = new GameSettingsData();
            if (raw == null)
            {
                return settings;
            }
            settings.MasterVolume = ClampVolume(DzJson.GetFloat(raw, "master_volume", 0.85f));
            settings.SfxVolume = ClampVolume(DzJson.GetFloat(raw, "sfx_volume", 0.90f));
            settings.MusicVolume = ClampVolume(DzJson.GetFloat(raw, "music_volume", 0.62f));
            settings.HapticsEnabled = DzJson.GetBool(raw, "haptics_enabled", true);
            settings.ReducedFlashes = DzJson.GetBool(raw, "reduced_flashes", false);
            settings.CameraShakeEnabled = DzJson.GetBool(raw, "camera_shake_enabled", true);
            settings.HitStopEnabled = DzJson.GetBool(raw, "hit_stop_enabled", true);
            settings.Language = NormalizeLanguage(DzJson.GetString(raw, "language", "en"));
            settings.ColorblindSafe = DzJson.GetBool(raw, "colorblind_safe", false);
            settings.LargeText = DzJson.GetBool(raw, "large_text", false);
            settings.PerformanceMode = DzJson.GetBool(raw, "performance_mode", false);
            return settings;
        }

        private static float ClampVolume(float value)
        {
            if (float.IsNaN(value)) return 0f;
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static string NormalizeLanguage(string value)
        {
            return value == "fr" ? "fr" : "en";
        }
    }

    /// <summary>
    /// Settings persistence ported from godot/scripts/GameSettings.gd (DZGameSettings).
    /// Saves ConfigFile-style INI by default (mirroring user://deadline-zero-settings.cfg) and
    /// supports JSON files / explicit SaveJson/LoadJson.
    /// </summary>
    public static class DzGameSettings
    {
        public static readonly IReadOnlyDictionary<string, object> DEFAULTS =
            new Dictionary<string, object>(StringComparer.Ordinal)
            {
                { "master_volume", 0.85f },
                { "sfx_volume", 0.90f },
                { "music_volume", 0.62f },
                { "haptics_enabled", true },
                { "reduced_flashes", false },
                { "camera_shake_enabled", true },
                { "hit_stop_enabled", true },
                { "language", "en" },
                { "colorblind_safe", false },
                { "large_text", false },
                { "performance_mode", false }
            };

        public static string DefaultPath
        {
            get { return Path.Combine(Application.persistentDataPath, "deadline-zero-settings.cfg"); }
        }

        public static Dictionary<string, object> Defaults()
        {
            return new Dictionary<string, object>(DEFAULT_KEYS_DEFAULTS, StringComparer.Ordinal);
        }

        private static Dictionary<string, object> DEFAULT_KEYS_DEFAULTS
        {
            get
            {
                Dictionary<string, object> copy = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (KeyValuePair<string, object> pair in DEFAULTS)
                {
                    copy[pair.Key] = pair.Value;
                }
                return copy;
            }
        }

        public static bool Save(string path, IDictionary<string, object> settings)
        {
            return Save(path, GameSettingsData.FromDictionary(settings));
        }

        public static bool Save(string path, GameSettingsData settings)
        {
            try
            {
                string resolved = string.IsNullOrEmpty(path) ? DefaultPath : path;
                GameSettingsData clean = settings != null ? settings.Clone() : new GameSettingsData();
                // Re-validate through the same rules used on load.
                clean = GameSettingsData.FromDictionary(clean.ToDictionary());
                string directory = Path.GetDirectoryName(resolved);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                string text = IsJsonPath(resolved)
                    ? DzJson.Stringify(clean.ToDictionary(), "\t")
                    : WriteConfig(clean);
                File.WriteAllText(resolved, text, new UTF8Encoding(false));
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool SaveJson(string path, IDictionary<string, object> settings)
        {
            try
            {
                string resolved = string.IsNullOrEmpty(path) ? DefaultPath : path;
                GameSettingsData clean = GameSettingsData.FromDictionary(settings);
                string directory = Path.GetDirectoryName(resolved);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                File.WriteAllText(resolved, DzJson.Stringify(clean.ToDictionary(), "\t"), new UTF8Encoding(false));
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static Dictionary<string, object> LoadSettings(string path = null)
        {
            return Load(path).ToDictionary();
        }

        public static GameSettingsData Load(string path = null)
        {
            string resolved = string.IsNullOrEmpty(path) ? DefaultPath : path;
            try
            {
                if (!File.Exists(resolved))
                {
                    return new GameSettingsData();
                }
                string text = File.ReadAllText(resolved, Encoding.UTF8);
                if (string.IsNullOrEmpty(text))
                {
                    return new GameSettingsData();
                }
                string trimmed = text.TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
                if (trimmed.StartsWith("{", StringComparison.Ordinal))
                {
                    object parsed = DzJson.Parse(trimmed);
                    Dictionary<string, object> raw = parsed as Dictionary<string, object>;
                    if (raw == null)
                    {
                        return new GameSettingsData();
                    }
                    return GameSettingsData.FromDictionary(raw);
                }
                return GameSettingsData.FromDictionary(ParseConfig(text));
            }
            catch (Exception)
            {
                return new GameSettingsData();
            }
        }

        public static GameSettingsData LoadJson(string path = null)
        {
            return Load(path);
        }

        private static bool IsJsonPath(string path)
        {
            return path != null && path.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
        }

        private static string WriteConfig(GameSettingsData settings)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("[audio]\n");
            builder.Append("master_volume=").Append(FormatFloat(settings.MasterVolume)).Append('\n');
            builder.Append("sfx_volume=").Append(FormatFloat(settings.SfxVolume)).Append('\n');
            builder.Append("music_volume=").Append(FormatFloat(settings.MusicVolume)).Append('\n');
            builder.Append('\n');
            builder.Append("[comfort]\n");
            builder.Append("haptics_enabled=").Append(BoolText(settings.HapticsEnabled)).Append('\n');
            builder.Append("reduced_flashes=").Append(BoolText(settings.ReducedFlashes)).Append('\n');
            builder.Append("camera_shake_enabled=").Append(BoolText(settings.CameraShakeEnabled)).Append('\n');
            builder.Append("hit_stop_enabled=").Append(BoolText(settings.HitStopEnabled)).Append('\n');
            builder.Append("language=\"").Append(settings.Language == "fr" ? "fr" : "en").Append("\"\n");
            builder.Append("colorblind_safe=").Append(BoolText(settings.ColorblindSafe)).Append('\n');
            builder.Append("large_text=").Append(BoolText(settings.LargeText)).Append('\n');
            builder.Append("performance_mode=").Append(BoolText(settings.PerformanceMode)).Append('\n');
            return builder.ToString();
        }

        private static Dictionary<string, object> ParseConfig(string text)
        {
            Dictionary<string, object> result = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            string section = "";
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim().TrimStart('\uFEFF');
                if (line.Length == 0 || line.StartsWith(";", StringComparison.Ordinal) || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }
                if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }
                int equalsIndex = line.IndexOf('=');
                if (equalsIndex <= 0)
                {
                    continue;
                }
                string key = line.Substring(0, equalsIndex).Trim();
                string value = line.Substring(equalsIndex + 1).Trim();
                if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
                {
                    value = value.Substring(1, value.Length - 2).Replace("\\\"", "\"").Replace("\\\\", "\\");
                }
                if (section.Length > 0 &&
                    !string.Equals(section, "audio", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(section, "comfort", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                result[key] = value;
            }
            return result;
        }

        private static string FormatFloat(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        private static string BoolText(bool value)
        {
            return value ? "true" : "false";
        }
    }
}
