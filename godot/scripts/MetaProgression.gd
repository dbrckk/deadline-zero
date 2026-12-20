class_name DZMetaProgression
extends RefCounted

const IDLE_CAP_SECONDS := 8 * 3600
const IDLE_SCRAP_PER_HOUR := 12

static func upgrade_cost(level: int) -> int:
    return 60 * (level + 1)

static func grant_run(profile: Dictionary, stage_id: String, won: bool, run_stats: Dictionary = {}) -> Dictionary:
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

    var new_record := false
    var best_runs: Dictionary = profile.get("best_runs", {})
    var kills := maxi(0, int(run_stats.get("kills", 0)))
    var time_sec := maxf(0.0, float(run_stats.get("time_sec", 0.0)))
    var level := maxi(1, int(run_stats.get("level", 1)))
    if won or kills > 0:
        var previous: Dictionary = best_runs.get(stage_id, {})
        var previous_won := bool(previous.get("won", false))
        var previous_kills := int(previous.get("kills", 0))
        var previous_time := float(previous.get("time_sec", 0.0))
        if previous.is_empty():
            new_record = true
        elif won and not previous_won:
            new_record = true
        elif won and previous_won:
            new_record = time_sec > 0.0 and (previous_time <= 0.0 or time_sec < previous_time)
        elif not won and not previous_won:
            new_record = kills > previous_kills or (kills == previous_kills and time_sec > previous_time)
        if new_record:
            best_runs[stage_id] = {
                "won": won,
                "kills": kills,
                "time_sec": time_sec,
                "level": level
            }
            profile["best_runs"] = best_runs

    return {
        "scrap": scrap,
        "first_clear": first_clear,
        "next_stage": next_stage,
        "new_record": new_record,
        "best_record": (best_runs.get(stage_id, {}) as Dictionary).duplicate(true)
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
