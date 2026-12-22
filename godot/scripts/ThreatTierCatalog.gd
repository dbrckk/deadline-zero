class_name DZThreatTierCatalog
extends RefCounted

const TIERS := [
    {"id": "standard", "title": "STANDARD", "detail": "Baseline deployment", "difficulty_mult": 1.0, "reward_mult": 1.0, "accent": Color(0.32, 0.86, 0.96)},
    {"id": "veteran", "title": "VETERAN", "detail": "Enemies +28% durability, scrap +35%", "difficulty_mult": 1.28, "reward_mult": 1.35, "accent": Color(1.0, 0.72, 0.28)},
    {"id": "nightmare", "title": "NIGHTMARE", "detail": "Enemies +60% durability, scrap +80%", "difficulty_mult": 1.60, "reward_mult": 1.80, "accent": Color(1.0, 0.28, 0.22)}
]

static func max_index() -> int:
    return TIERS.size() - 1

static func tier(index: int) -> Dictionary:
    var data := (TIERS[clampi(index, 0, max_index())] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", "STANDARD")))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    return data

static func sanitize_unlocked(raw) -> Dictionary:
    var out: Dictionary = {}
    if not (raw is Dictionary):
        return out
    var known_stages: Array = DZStageCatalog.ordered_ids()
    for key in raw:
        var stage_id := String(key)
        if not known_stages.has(stage_id):
            continue
        out[stage_id] = clampi(int(raw[key]), 0, max_index())
    return out

static func unlocked_index(profile: Dictionary, stage_id: String) -> int:
    var raw = profile.get("threat_unlocked", {})
    if not (raw is Dictionary):
        return 0
    return clampi(int((raw as Dictionary).get(stage_id, 0)), 0, max_index())

static func selected_index(profile: Dictionary, stage_id: String = "") -> int:
    var selected_stage := stage_id
    if selected_stage.is_empty():
        selected_stage = String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var chosen := clampi(int(profile.get("selected_threat", 0)), 0, max_index())
    return mini(chosen, unlocked_index(profile, selected_stage))
