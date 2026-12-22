class_name DZSaveProfile
extends RefCounted

const VERSION := 1
const PATH := "user://deadline-zero-profile.json"

static func defaults() -> Dictionary:
    return {
        "version": VERSION,
        "scrap": 0,
        "cleared_stages": [],
        "selected_stage": DZStageCatalog.first_id(),
        "unlocked_heroes": ["rook"],
        "selected_hero": "rook",
        "hero_levels": {"rook": 0},
        "unlocked_weapons": ["vanguard"],
        "selected_weapon": "vanguard",
        "weapon_levels": {"vanguard": 0},
        "best_runs": {},
        "workshop_levels": _default_workshop_levels(),
        "daily_contract": DZDailyContract.defaults(),
        "threat_unlocked": {},
        "selected_threat": 0,
        "milestones": [],
        "tutorial_seen": false,
        "last_seen_unix": 0
    }

static func load_profile(path := PATH) -> Dictionary:
    if not FileAccess.file_exists(path):
        return defaults()
    var file := FileAccess.open(path, FileAccess.READ)
    if file == null:
        return defaults()
    var parsed = JSON.parse_string(file.get_as_text())
    file.close()
    if typeof(parsed) != TYPE_DICTIONARY:
        return defaults()
    return sanitize(parsed)

static func save_profile(data: Dictionary, path := PATH) -> bool:
    var clean := sanitize(data)
    var temp := path + ".tmp"
    var file := FileAccess.open(temp, FileAccess.WRITE)
    if file == null:
        return false
    file.store_string(JSON.stringify(clean, "\t"))
    file.close()
    var err := DirAccess.rename_absolute(
        ProjectSettings.globalize_path(temp),
        ProjectSettings.globalize_path(path)
    )
    return err == OK

static func sanitize(raw: Dictionary) -> Dictionary:
    var out := defaults()
    out["version"] = VERSION
    out["scrap"] = maxi(0, int(raw.get("scrap", 0)))

    var raw_cleared = raw.get("cleared_stages", [])
    if not raw_cleared is Array:
        raw_cleared = []
    var cleared: Array = []
    for id in DZStageCatalog.ordered_ids():
        if raw_cleared.has(id) and DZStageCatalog.is_unlocked(String(id), cleared):
            cleared.append(String(id))
    out["cleared_stages"] = cleared

    var stage_id := String(raw.get("selected_stage", DZStageCatalog.first_id()))
    if not DZStageCatalog.is_unlocked(stage_id, cleared):
        stage_id = DZStageCatalog.first_id()
    out["selected_stage"] = stage_id

    var heroes := _unlocked(raw.get("unlocked_heroes", []), DZLoadoutCatalog.hero_ids(), ["rook"])
    out["unlocked_heroes"] = heroes
    out["selected_hero"] = _selected(raw.get("selected_hero", "rook"), heroes, "rook")
    out["hero_levels"] = _levels(raw.get("hero_levels", {}), heroes)

    var weapons := _unlocked(raw.get("unlocked_weapons", []), DZLoadoutCatalog.weapon_ids(), ["vanguard"])
    out["unlocked_weapons"] = weapons
    out["selected_weapon"] = _selected(raw.get("selected_weapon", "vanguard"), weapons, "vanguard")
    out["weapon_levels"] = _levels(raw.get("weapon_levels", {}), weapons)
    out["best_runs"] = _best_runs(raw.get("best_runs", {}))
    out["workshop_levels"] = _workshop_levels(raw.get("workshop_levels", {}))
    out["daily_contract"] = DZDailyContract.sanitize_state(raw.get("daily_contract", {}))
    out["threat_unlocked"] = DZThreatTierCatalog.sanitize_unlocked(raw.get("threat_unlocked", {}))
    out["selected_threat"] = clampi(int(raw.get("selected_threat", 0)), 0, DZThreatTierCatalog.max_index())
    out["milestones"] = DZMilestoneCatalog.sanitize(raw.get("milestones", []))
    out["tutorial_seen"] = bool(raw.get("tutorial_seen", false))

    out["last_seen_unix"] = maxi(0, int(raw.get("last_seen_unix", 0)))
    return out

static func touch_last_seen(now_unix: int, path := PATH) -> void:
    var profile := load_profile(path)
    profile["last_seen_unix"] = now_unix
    save_profile(profile, path)

static func _unlocked(raw_value, valid_ids: Array, required: Array) -> Array:
    var result: Array = []
    for id in valid_ids:
        if required.has(id) or (raw_value is Array and raw_value.has(id)):
            result.append(String(id))
    return result

static func _selected(raw_value, unlocked: Array, fallback: String) -> String:
    var id := String(raw_value)
    return id if unlocked.has(id) else fallback

static func _best_runs(raw_value) -> Dictionary:
    var result := {}
    if not raw_value is Dictionary:
        return result
    for id in DZStageCatalog.ordered_ids():
        if not raw_value.has(id) or not raw_value[id] is Dictionary:
            continue
        var entry: Dictionary = raw_value[id]
        result[String(id)] = {
            "won": bool(entry.get("won", false)),
            "kills": maxi(0, int(str(entry.get("kills", 0)))),
            "time_sec": clampf(str(entry.get("time_sec", 0.0)).to_float(), 0.0, 86400.0),
            "level": clampi(int(str(entry.get("level", 1))), 1, 999)
        }
    return result

static func _levels(raw_value, unlocked: Array) -> Dictionary:
    var result := {}
    for id in unlocked:
        var level := 0
        if raw_value is Dictionary:
            level = int(raw_value.get(id, 0))
        result[id] = clampi(level, 0, DZLoadoutCatalog.MAX_LEVEL)
    return result


static func _default_workshop_levels() -> Dictionary:
    var levels := {}
    for id in DZWorkshopCatalog.ids():
        levels[String(id)] = 0
    return levels

static func _workshop_levels(raw_value) -> Dictionary:
    var result := _default_workshop_levels()
    if not raw_value is Dictionary:
        return result
    for id in result:
        result[id] = clampi(int(raw_value.get(id, 0)), 0, DZWorkshopCatalog.MAX_RANK)
    return result
