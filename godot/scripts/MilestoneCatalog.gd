class_name DZMilestoneCatalog
extends RefCounted

const MILESTONES := [
    {"id": "first_clear", "title": "FIRST CONTACT", "detail": "Clear any sector", "reward": 40},
    {"id": "two_sectors", "title": "CONTAINMENT LINE", "detail": "Clear two sectors", "reward": 70},
    {"id": "all_sectors", "title": "SECTOR SWEEP", "detail": "Clear all four sectors", "reward": 140},
    {"id": "hero_mastery", "title": "APEX SURVIVOR", "detail": "Reach hero level 5", "reward": 80},
    {"id": "weapon_mastery", "title": "FORGE MASTER", "detail": "Reach weapon level 5", "reward": 80},
    {"id": "rank_s", "title": "PERFECT SWEEP", "detail": "Earn an S rank clear", "reward": 100},
    {"id": "workshop_rank", "title": "FIELD ENGINEER", "detail": "Reach workshop rank 2", "reward": 60}
]

static func ids() -> Array:
    var out: Array = []
    for entry in MILESTONES:
        out.append(String((entry as Dictionary)["id"]))
    return out

static func entry(id: String) -> Dictionary:
    for raw in MILESTONES:
        var item := raw as Dictionary
        if String(item["id"]) == id:
            var out: Dictionary = item.duplicate(true)
            out["title"] = DZLocale.t(String(out.get("title", "")))
            out["detail"] = DZLocale.t(String(out.get("detail", "")))
            return out
    return {}

static func sanitize(raw) -> Array:
    var out: Array = []
    if not (raw is Array):
        return out
    var known := ids()
    for item in (raw as Array):
        var id := String(item)
        if known.has(id) and not out.has(id):
            out.append(id)
    return out

static func _any_mastered(raw) -> bool:
    if not (raw is Dictionary):
        return false
    for key in (raw as Dictionary):
        if int((raw as Dictionary)[key]) >= DZLoadoutCatalog.MAX_LEVEL:
            return true
    return false

static func eligible(profile: Dictionary, id: String) -> bool:
    var cleared: Array = profile.get("cleared_stages", [])
    match id:
        "first_clear":
            return cleared.size() >= 1
        "two_sectors":
            return cleared.size() >= 2
        "all_sectors":
            return cleared.size() >= DZStageCatalog.ordered_ids().size()
        "hero_mastery":
            return _any_mastered(profile.get("hero_levels", {}))
        "weapon_mastery":
            return _any_mastered(profile.get("weapon_levels", {}))
        "rank_s":
            var best_runs = profile.get("best_runs", {})
            if not (best_runs is Dictionary):
                return false
            for stage_key in (best_runs as Dictionary):
                var rec = (best_runs as Dictionary)[stage_key]
                if rec is Dictionary and bool((rec as Dictionary).get("won", false)):
                    if DZStageCatalog.clear_rank(String(stage_key), float((rec as Dictionary).get("time_sec", 0.0))) == "S":
                        return true
            return false
        "workshop_rank":
            var workshop = profile.get("workshop_levels", {})
            if not (workshop is Dictionary):
                return false
            for key in (workshop as Dictionary):
                if int((workshop as Dictionary)[key]) >= 2:
                    return true
            return false
    return false

static func claim_eligible(profile: Dictionary) -> Dictionary:
    var owned: Array = sanitize(profile.get("milestones", []))
    var fresh: Array = []
    var scrap := 0
    for raw in MILESTONES:
        var item := raw as Dictionary
        var id := String(item["id"])
        if owned.has(id) or not eligible(profile, id):
            continue
        owned.append(id)
        fresh.append(item.duplicate(true))
        scrap += int(item["reward"])
    profile["milestones"] = owned
    if scrap > 0:
        profile["scrap"] = int(profile.get("scrap", 0)) + scrap
    return {"unlocked": fresh, "scrap": scrap}
