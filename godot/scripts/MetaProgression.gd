class_name DZMetaProgression
extends RefCounted

const IDLE_CAP_SECONDS := 8 * 3600
const IDLE_SCRAP_PER_HOUR := 12

static func upgrade_cost(level: int) -> int:
    return 60 * (level + 1)

static func grant_run(profile: Dictionary, stage_id: String, won: bool) -> Dictionary:
    var stage := DZStageCatalog.stage(stage_id)
    var base_reward := int(stage["reward"])
    var scrap := base_reward if won else int(floor(float(base_reward) * 0.25))
    profile["scrap"] = int(profile.get("scrap", 0)) + scrap

    var first_clear := false
    var cleared: Array = profile["cleared_stages"]
    if won and not cleared.has(stage_id):
        cleared.append(stage_id)
        first_clear = true
    profile["cleared_stages"] = cleared

    var next_stage := ""
    if first_clear:
        next_stage = DZStageCatalog.next_id(stage_id)
        if next_stage != "":
            profile["selected_stage"] = next_stage

    return {
        "scrap": scrap,
        "first_clear": first_clear,
        "next_stage": next_stage
    }

static func unlock_or_select(profile: Dictionary, kind: String, id: String) -> bool:
    var is_hero := kind == "hero"
    if is_hero and not DZLoadoutCatalog.has_hero(id):
        return false
    if not is_hero and not DZLoadoutCatalog.has_weapon(id):
        return false
    var list_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var selected_key := "selected_hero" if is_hero else "selected_weapon"
    var data := DZLoadoutCatalog.hero(id) if is_hero else DZLoadoutCatalog.weapon(id)
    var unlocked: Array = profile[list_key]
    if not unlocked.has(id):
        var cost := int(data["unlock_cost"])
        if int(profile["scrap"]) < cost:
            return false
        profile["scrap"] = int(profile["scrap"]) - cost
        unlocked.append(id)
        profile[list_key] = unlocked
    profile[selected_key] = id
    return true

static func buy_upgrade(profile: Dictionary, kind: String, id: String) -> bool:
    var is_hero := kind == "hero"
    var unlocked_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var levels_key := "hero_levels" if is_hero else "weapon_levels"
    if not (profile[unlocked_key] as Array).has(id):
        return false
    var levels: Dictionary = profile[levels_key]
    var level := int(levels.get(id, 0))
    if level >= DZLoadoutCatalog.MAX_LEVEL:
        return false
    var cost := upgrade_cost(level)
    if int(profile["scrap"]) < cost:
        return false
    profile["scrap"] = int(profile["scrap"]) - cost
    levels[id] = level + 1
    profile[levels_key] = levels
    return true

static func grant_idle(profile: Dictionary, now_unix: int) -> int:
    var last_seen := int(profile.get("last_seen_unix", 0))
    if last_seen <= 0:
        profile["last_seen_unix"] = now_unix
        return 0
    var elapsed := clampi(now_unix - last_seen, 0, IDLE_CAP_SECONDS)
    profile["last_seen_unix"] = now_unix
    if elapsed <= 0:
        return 0
    var cleared: Array = profile.get("cleared_stages", [])
    if cleared.is_empty():
        return 0
    var rate := IDLE_SCRAP_PER_HOUR * cleared.size()
    var earned := int(floor(float(rate) * float(elapsed) / 3600.0))
    profile["scrap"] = int(profile.get("scrap", 0)) + earned
    return earned
