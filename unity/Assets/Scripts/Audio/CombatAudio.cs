using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadlineZero.Audio
{
    /// <summary>
    /// Port of godot/scripts/CombatAudio.gd (DZCombatAudio).
    /// Keeps the exact authored cue maps and resolves the 37 WAV clips from
    /// Resources/Audio/Authored (or via a registered AudioClip lookup).
    /// Missing clips never throw: each missing clip is logged once.
    /// </summary>
    public static class CombatAudio
    {
        // Resources-relative root used by Resources.Load.
        public const string AUTHORED_AUDIO_ROOT = "Audio/Authored/";
        // Unity project asset root (used by the editor-only AssetDatabase fallback).
        public const string AUTHORED_AUDIO_ASSET_ROOT = "Assets/Resources/Audio/Authored/";
        public const string WAV_EXTENSION = ".wav";

        public const string RUN_MUSIC_PATH = AUTHORED_AUDIO_ROOT + "music_run_loop";
        public const string PRESSURE_MUSIC_PATH = AUTHORED_AUDIO_ROOT + "music_pressure_layer";
        public const string BOSS_STINGER_PATH = AUTHORED_AUDIO_ROOT + "boss_stinger";

        public static readonly IReadOnlyDictionary<string, string> UI_PATHS =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "level_up", AUTHORED_AUDIO_ROOT + "ui_level_up" },
                { "upgrade_confirm", AUTHORED_AUDIO_ROOT + "ui_upgrade_confirm" },
                { "pause_toggle", AUTHORED_AUDIO_ROOT + "ui_pause_toggle" },
                { "game_over", AUTHORED_AUDIO_ROOT + "ui_game_over" },
                { "dash", AUTHORED_AUDIO_ROOT + "ui_dash" },
                { "medkit", AUTHORED_AUDIO_ROOT + "ui_medkit" },
                { "chain", AUTHORED_AUDIO_ROOT + "ui_chain" },
                { "hazard_warning", AUTHORED_AUDIO_ROOT + "ui_hazard_warning" },
                { "hazard_blast", AUTHORED_AUDIO_ROOT + "ui_hazard_blast" },
                { "surge", AUTHORED_AUDIO_ROOT + "ui_surge" },
                { "xp_collect", AUTHORED_AUDIO_ROOT + "ui_xp_collect" }
            };

        public static readonly IReadOnlyDictionary<string, string> SHOT_PATHS =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "vanguard", AUTHORED_AUDIO_ROOT + "weapon_vanguard" },
                { "scatter", AUTHORED_AUDIO_ROOT + "weapon_scatter" },
                { "rail", AUTHORED_AUDIO_ROOT + "weapon_rail" },
                { "inferno", AUTHORED_AUDIO_ROOT + "weapon_inferno" },
                { "cryo", AUTHORED_AUDIO_ROOT + "weapon_cryo" },
                { "arc", AUTHORED_AUDIO_ROOT + "weapon_arc" }
            };

        public static readonly IReadOnlyDictionary<string, string> IMPACT_PATHS =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "hit", AUTHORED_AUDIO_ROOT + "impact_hit" },
                { "critical", AUTHORED_AUDIO_ROOT + "impact_critical" },
                { "kill", AUTHORED_AUDIO_ROOT + "impact_kill" },
                { "boss", AUTHORED_AUDIO_ROOT + "impact_boss" }
            };

        public static readonly IReadOnlyDictionary<string, string> AMBIENCE_PATHS =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "quarantine_yard", AUTHORED_AUDIO_ROOT + "ambience_quarantine_yard" },
                { "cinder_foundry", AUTHORED_AUDIO_ROOT + "ambience_cinder_foundry" },
                { "reactor_core", AUTHORED_AUDIO_ROOT + "ambience_reactor_core" },
                { "drowned_relay", AUTHORED_AUDIO_ROOT + "ambience_drowned_relay" }
            };

        public static readonly IReadOnlyDictionary<string, string> EXTRA_PATHS =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "boss_slam", AUTHORED_AUDIO_ROOT + "boss_slam" },
                { "enemy_charge", AUTHORED_AUDIO_ROOT + "enemy_charge" },
                { "ui_hit_player", AUTHORED_AUDIO_ROOT + "ui_hit_player" },
                { "enemy_growl", AUTHORED_AUDIO_ROOT + "enemy_growl" },
                { "boss_roar", AUTHORED_AUDIO_ROOT + "boss_roar" },
                { "ui_sector_clear", AUTHORED_AUDIO_ROOT + "ui_sector_clear" },
                { "ui_xp_collect", AUTHORED_AUDIO_ROOT + "ui_xp_collect" },
                { "impact_armor_heavy", AUTHORED_AUDIO_ROOT + "impact_armor_heavy" },
                { "ui_bounty_claimed", AUTHORED_AUDIO_ROOT + "ui_bounty_claimed" },
                { "boss_phase_break", AUTHORED_AUDIO_ROOT + "boss_phase_break" }
            };

        public delegate AudioClip ClipLookup(string clipName, string resourcePath);

        private static readonly List<string> _authoredClipNames = BuildAuthoredClipNames();
        private static readonly List<string> _authoredClipPaths = BuildAuthoredClipPaths();
        private static readonly Dictionary<string, AudioClip> _clipCache =
            new Dictionary<string, AudioClip>(StringComparer.Ordinal);
        private static readonly HashSet<string> _missingLogged =
            new HashSet<string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, AudioClip> _registeredByPath =
            new Dictionary<string, AudioClip>(StringComparer.Ordinal);
        private static readonly Dictionary<string, AudioClip> _registeredByClipName =
            new Dictionary<string, AudioClip>(StringComparer.Ordinal);
        private static Dictionary<string, AudioClip> _discoveredClips;
        private static bool _discoveredClipsBuilt;
        private static ClipLookup _clipLookup;
        private static int _lastPreloadLoadedCount;

        /// <summary>The 37 authored WAV clip names (without extension), sorted.</summary>
        public static IReadOnlyList<string> AuthoredClipNames
        {
            get { return _authoredClipNames; }
        }

        /// <summary>The 37 unique Resources-relative clip paths (without extension).</summary>
        public static IReadOnlyList<string> AuthoredClipPaths
        {
            get { return _authoredClipPaths; }
        }

        public static int AuthoredClipCount
        {
            get { return _authoredClipNames.Count; }
        }

        public static int LastPreloadLoadedCount
        {
            get { return _lastPreloadLoadedCount; }
        }

        private static List<string> BuildAuthoredClipNames()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            AddClipNames(names, RUN_MUSIC_PATH);
            AddClipNames(names, PRESSURE_MUSIC_PATH);
            AddClipNames(names, BOSS_STINGER_PATH);
            AddClipNames(names, UI_PATHS);
            AddClipNames(names, SHOT_PATHS);
            AddClipNames(names, IMPACT_PATHS);
            AddClipNames(names, AMBIENCE_PATHS);
            AddClipNames(names, EXTRA_PATHS);
            List<string> result = new List<string>(names);
            result.Sort(StringComparer.Ordinal);
            return result;
        }

        private static List<string> BuildAuthoredClipPaths()
        {
            List<string> result = new List<string>(_authoredClipNames.Count);
            for (int i = 0; i < _authoredClipNames.Count; i++)
            {
                result.Add(AUTHORED_AUDIO_ROOT + _authoredClipNames[i]);
            }
            return result;
        }

        private static void AddClipNames(HashSet<string> names, string path)
        {
            string name = ClipNameFromPath(path);
            if (!string.IsNullOrEmpty(name))
            {
                names.Add(name);
            }
        }

        private static void AddClipNames(HashSet<string> names, IReadOnlyDictionary<string, string> paths)
        {
            foreach (KeyValuePair<string, string> pair in paths)
            {
                AddClipNames(names, pair.Value);
            }
        }

        public static string ClipNameFromPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }
            string value = path;
            if (value.EndsWith(WAV_EXTENSION, StringComparison.OrdinalIgnoreCase))
            {
                value = value.Substring(0, value.Length - WAV_EXTENSION.Length);
            }
            if (value.StartsWith(AUTHORED_AUDIO_ROOT, StringComparison.Ordinal))
            {
                value = value.Substring(AUTHORED_AUDIO_ROOT.Length);
            }
            else if (value.StartsWith(AUTHORED_AUDIO_ASSET_ROOT, StringComparison.Ordinal))
            {
                value = value.Substring(AUTHORED_AUDIO_ASSET_ROOT.Length);
            }
            int slash = value.LastIndexOf('/');
            if (slash >= 0)
            {
                value = value.Substring(slash + 1);
            }
            return value;
        }

        public static string AssetPathForClip(string clipName)
        {
            return AUTHORED_AUDIO_ASSET_ROOT + ClipNameFromPath(clipName) + WAV_EXTENSION;
        }

        public static string ResourcePathForClip(string clipName)
        {
            string name = ClipNameFromPath(clipName);
            return string.IsNullOrEmpty(name) ? string.Empty : AUTHORED_AUDIO_ROOT + name;
        }

        // ---- Cue mapping (exact keys from CombatAudio.gd) ----

        public static string ResolveUiPath(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            string path;
            return UI_PATHS.TryGetValue(key, out path) ? path : null;
        }

        public static string ResolveShotPath(string profile)
        {
            string path;
            if (!string.IsNullOrEmpty(profile) && SHOT_PATHS.TryGetValue(profile, out path))
            {
                return path;
            }
            return SHOT_PATHS["vanguard"];
        }

        public static string ResolveImpactKey(bool critical, bool killed, bool boss)
        {
            if (boss)
            {
                return "boss";
            }
            if (killed)
            {
                return "kill";
            }
            if (critical)
            {
                return "critical";
            }
            return "hit";
        }

        public static string ResolveImpactPath(bool critical, bool killed, bool boss)
        {
            return IMPACT_PATHS[ResolveImpactKey(critical, killed, boss)];
        }

        public static string ResolveAmbiencePath(string sectorId)
        {
            string path;
            if (!string.IsNullOrEmpty(sectorId) && AMBIENCE_PATHS.TryGetValue(sectorId, out path))
            {
                return path;
            }
            return AMBIENCE_PATHS["quarantine_yard"];
        }

        public static string ResolveExtraPath(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            string path;
            return EXTRA_PATHS.TryGetValue(key, out path) ? path : null;
        }

        // ---- Clip accessors ----

        public static AudioClip UiClip(string key)
        {
            string path = ResolveUiPath(key);
            if (path == null)
            {
                LogMissingOnce("ui:" + (key ?? string.Empty));
                return null;
            }
            return GetClipByPath(path);
        }

        public static AudioClip ShotClip(string profile)
        {
            return GetClipByPath(ResolveShotPath(profile));
        }

        public static AudioClip ImpactClip(bool critical, bool killed, bool boss)
        {
            return GetClipByPath(ResolveImpactPath(critical, killed, boss));
        }

        public static AudioClip BossStingerClip()
        {
            return GetClipByPath(BOSS_STINGER_PATH);
        }

        public static AudioClip AmbienceClip(string sectorId)
        {
            return GetClipByPath(ResolveAmbiencePath(sectorId));
        }

        public static AudioClip ExtraClip(string key)
        {
            string path = ResolveExtraPath(key);
            if (path == null)
            {
                return null;
            }
            return GetClipByPath(path);
        }

        public static AudioClip RunMusicClip()
        {
            return GetClipByPath(RUN_MUSIC_PATH);
        }

        public static AudioClip PressureMusicClip()
        {
            return GetClipByPath(PRESSURE_MUSIC_PATH);
        }

        public static AudioClip GetClip(string clipName)
        {
            return GetClipByPath(ResourcePathForClip(clipName));
        }

        public static AudioClip GetClipByPath(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath))
            {
                return null;
            }
            string clipName = ClipNameFromPath(resourcePath);
            if (string.IsNullOrEmpty(clipName))
            {
                return null;
            }
            string path = AUTHORED_AUDIO_ROOT + clipName;
            AudioClip cached;
            if (_clipCache.TryGetValue(path, out cached))
            {
                return cached;
            }
            AudioClip clip = LoadClip(clipName, path);
            _clipCache[path] = clip;
            if (clip == null)
            {
                LogMissingOnce(path);
            }
            return clip;
        }

        /// <summary>
        /// Preloads all 37 authored clips. Returns how many clips resolved.
        /// Missing clips are warned once and never throw.
        /// </summary>
        public static int PreloadAll()
        {
            int loaded = 0;
            for (int i = 0; i < _authoredClipPaths.Count; i++)
            {
                if (GetClipByPath(_authoredClipPaths[i]) != null)
                {
                    loaded++;
                }
            }
            _lastPreloadLoadedCount = loaded;
            return loaded;
        }

        /// <summary>Registers a clip by its authored name (e.g. "ui_level_up") or resource path.</summary>
        public static void RegisterClip(string clipNameOrPath, AudioClip clip)
        {
            if (clip == null || string.IsNullOrEmpty(clipNameOrPath))
            {
                return;
            }
            string name = ClipNameFromPath(clipNameOrPath);
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            string path = AUTHORED_AUDIO_ROOT + name;
            _registeredByClipName[name] = clip;
            _registeredByPath[path] = clip;
            _clipCache[path] = clip;
            _missingLogged.Remove(path);
        }

        /// <summary>Registers a clip under clip.name (the AudioClip lookup entry point).</summary>
        public static void RegisterClip(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }
            RegisterClip(clip.name, clip);
        }

        /// <summary>Optional lookup hook used when Resources/Audio/Authored is unavailable.</summary>
        public static void SetClipLookup(ClipLookup lookup)
        {
            _clipLookup = lookup;
            ClearResolvedCache();
        }

        /// <summary>Clears resolved/missing state but keeps explicitly registered clips.</summary>
        public static void ClearResolvedCache()
        {
            _clipCache.Clear();
            _missingLogged.Clear();
            _discoveredClips = null;
            _discoveredClipsBuilt = false;
            foreach (KeyValuePair<string, AudioClip> pair in _registeredByPath)
            {
                _clipCache[pair.Key] = pair.Value;
            }
        }

        /// <summary>Clears everything, including registered clips/lookup (useful for probes).</summary>
        public static void ResetCache()
        {
            _clipCache.Clear();
            _missingLogged.Clear();
            _registeredByPath.Clear();
            _registeredByClipName.Clear();
            _discoveredClips = null;
            _discoveredClipsBuilt = false;
            _clipLookup = null;
            _lastPreloadLoadedCount = 0;
        }

        private static AudioClip LoadClip(string clipName, string resourcePath)
        {
            AudioClip registered;
            if (_registeredByPath.TryGetValue(resourcePath, out registered) && registered != null)
            {
                return registered;
            }
            if (_registeredByClipName.TryGetValue(clipName, out registered) && registered != null)
            {
                return registered;
            }

            if (_clipLookup != null)
            {
                try
                {
                    AudioClip lookedUp = _clipLookup(clipName, resourcePath);
                    if (lookedUp != null)
                    {
                        return lookedUp;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[DeadlineZero.Audio] Clip lookup failed for '" + clipName + "': " + exception.Message);
                }
            }

            // Primary path: a Resources folder at Assets/Resources/Audio/Authored.
            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip != null)
            {
                return clip;
            }
            clip = Resources.Load<AudioClip>(clipName);
            if (clip != null)
            {
                return clip;
            }

            // Secondary lookup: already loaded/registered AudioClips (scene references, asset bundles).
            EnsureDiscoveredClips();
            if (_discoveredClips != null && _discoveredClips.TryGetValue(clipName, out clip) && clip != null)
            {
                return clip;
            }

#if UNITY_EDITOR
            // Editor-only fallback so editor probes and Play mode can use
            // Assets/Resources/Audio/Authored even when no Resources copy exists.
            clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(AssetPathForClip(clipName));
            if (clip != null)
            {
                return clip;
            }
#endif
            return null;
        }

        private static void EnsureDiscoveredClips()
        {
            if (_discoveredClipsBuilt)
            {
                return;
            }
            _discoveredClipsBuilt = true;
            _discoveredClips = new Dictionary<string, AudioClip>(StringComparer.Ordinal);
            AudioClip[] loaded = Resources.FindObjectsOfTypeAll<AudioClip>();
            for (int i = 0; i < loaded.Length; i++)
            {
                AudioClip clip = loaded[i];
                if (clip == null || string.IsNullOrEmpty(clip.name))
                {
                    continue;
                }
                string name = ClipNameFromPath(clip.name);
                if (!_discoveredClips.ContainsKey(name))
                {
                    _discoveredClips[name] = clip;
                }
            }
        }

        private static void LogMissingOnce(string key)
        {
            if (!_missingLogged.Add(key))
            {
                return;
            }
            string hint = key.StartsWith(AUTHORED_AUDIO_ROOT, StringComparison.Ordinal)
                ? "Resources/" + key
                : key;
            Debug.LogWarning("[DeadlineZero.Audio] Missing authored audio clip '" + key + "' (expected " + hint + " or a registered AudioClip).");
        }

        // ---- Convenience helpers mirroring the Godot call sites ----

        public static bool PlayShot(string profile, float pitch = 1f)
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayShot(profile, pitch);
        }

        public static bool PlayImpact(bool critical, bool killed, bool boss)
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayImpact(critical, killed, boss);
        }

        public static bool PlayUI(string key, float pitch = 1f)
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayUI(key, pitch);
        }

        public static bool PlayExtra(string key, float pitch = 1f, float volumeDb = -7.5f)
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayExtra(key, pitch, volumeDb);
        }

        public static bool PlayBoss()
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayBossStinger();
        }

        public static bool Boss()
        {
            return PlayBoss();
        }

        public static bool PlayAmbience(string sectorId)
        {
            DzAudioDirector director = DzAudioDirector.Instance ?? DzAudioDirector.EnsureInstance();
            return director != null && director.PlayAmbience(sectorId);
        }

        public static bool Ambience(string sectorId)
        {
            return PlayAmbience(sectorId);
        }
    }
}
