class_name DZRunSession
extends RefCounted

static var active := false
static var stage_id := ""
static var hero_id := "rook"
static var weapon_id := "vanguard"
static var hero_level := 0
static var weapon_level := 0
static var workshop_levels: Dictionary = {}
static var threat_level := 0

static func begin(profile: Dictionary) -> void:
    active = true
    stage_id = String(profile.get("selected_stage", DZStageCatalog.first_id()))
    hero_id = String(profile.get("selected_hero", "rook"))
    weapon_id = String(profile.get("selected_weapon", "vanguard"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    hero_level = int(hero_levels.get(hero_id, 0))
    weapon_level = int(weapon_levels.get(weapon_id, 0))
    var raw_workshop = profile.get("workshop_levels", {})
    workshop_levels = raw_workshop.duplicate(true) if raw_workshop is Dictionary else {}
    threat_level = DZThreatTierCatalog.selected_index(profile, stage_id)

static func clear() -> void:
    active = false
    stage_id = ""
    hero_id = "rook"
    weapon_id = "vanguard"
    hero_level = 0
    weapon_level = 0
    workshop_levels = {}
    threat_level = 0
