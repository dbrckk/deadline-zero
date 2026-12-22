class_name DZGameSettings
extends RefCounted

const DEFAULTS := {
    "master_volume": 0.85,
    "sfx_volume": 0.90,
    "music_volume": 0.62,
    "haptics_enabled": true,
    "reduced_flashes": false,
    "camera_shake_enabled": true,
    "hit_stop_enabled": true,
    "language": "en",
    "colorblind_safe": false,
    "large_text": false,
    "performance_mode": false
}

static func save(path: String, settings: Dictionary) -> Error:
    var config := ConfigFile.new()
    config.set_value("audio", "master_volume", clampf(float(settings.get("master_volume", DEFAULTS["master_volume"])), 0.0, 1.0))
    config.set_value("audio", "sfx_volume", clampf(float(settings.get("sfx_volume", DEFAULTS["sfx_volume"])), 0.0, 1.0))
    config.set_value("audio", "music_volume", clampf(float(settings.get("music_volume", DEFAULTS["music_volume"])), 0.0, 1.0))
    config.set_value("comfort", "haptics_enabled", bool(settings.get("haptics_enabled", DEFAULTS["haptics_enabled"])))
    config.set_value("comfort", "reduced_flashes", bool(settings.get("reduced_flashes", DEFAULTS["reduced_flashes"])))
    config.set_value("comfort", "camera_shake_enabled", bool(settings.get("camera_shake_enabled", DEFAULTS["camera_shake_enabled"])))
    config.set_value("comfort", "hit_stop_enabled", bool(settings.get("hit_stop_enabled", DEFAULTS["hit_stop_enabled"])))
    config.set_value("comfort", "language", "fr" if String(settings.get("language", DEFAULTS["language"])) == "fr" else "en")
    config.set_value("comfort", "colorblind_safe", bool(settings.get("colorblind_safe", DEFAULTS["colorblind_safe"])))
    config.set_value("comfort", "large_text", bool(settings.get("large_text", DEFAULTS["large_text"])))
    config.set_value("comfort", "performance_mode", bool(settings.get("performance_mode", DEFAULTS["performance_mode"])))
    return config.save(path)

static func load_settings(path: String) -> Dictionary:
    var result := DEFAULTS.duplicate(true)
    var config := ConfigFile.new()
    if config.load(path) != OK:
        return result
    result["master_volume"] = clampf(float(config.get_value("audio", "master_volume", DEFAULTS["master_volume"])), 0.0, 1.0)
    result["sfx_volume"] = clampf(float(config.get_value("audio", "sfx_volume", DEFAULTS["sfx_volume"])), 0.0, 1.0)
    result["music_volume"] = clampf(float(config.get_value("audio", "music_volume", DEFAULTS["music_volume"])), 0.0, 1.0)
    result["haptics_enabled"] = bool(config.get_value("comfort", "haptics_enabled", DEFAULTS["haptics_enabled"]))
    result["reduced_flashes"] = bool(config.get_value("comfort", "reduced_flashes", DEFAULTS["reduced_flashes"]))
    result["camera_shake_enabled"] = bool(config.get_value("comfort", "camera_shake_enabled", DEFAULTS["camera_shake_enabled"]))
    result["hit_stop_enabled"] = bool(config.get_value("comfort", "hit_stop_enabled", DEFAULTS["hit_stop_enabled"]))
    result["language"] = "fr" if String(config.get_value("comfort", "language", DEFAULTS["language"])) == "fr" else "en"
    result["colorblind_safe"] = bool(config.get_value("comfort", "colorblind_safe", DEFAULTS["colorblind_safe"]))
    result["large_text"] = bool(config.get_value("comfort", "large_text", DEFAULTS["large_text"]))
    result["performance_mode"] = bool(config.get_value("comfort", "performance_mode", DEFAULTS["performance_mode"]))
    return result
