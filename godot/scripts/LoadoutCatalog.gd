class_name DZLoadoutCatalog
extends RefCounted

const MAX_LEVEL := 5

const HEROES := {
    "rook": {
        "title": "ROOK", "max_health": 110.0, "move_speed": 6.2,
        "unlock_cost": 0, "accent": Color(0.18, 0.90, 1.0),
        "damage_mult": 1.0, "fire_interval_mult": 1.0,
        "trait": "FIELD STANDARD"
    },
    "vesper": {
        "title": "VESPER", "max_health": 90.0, "move_speed": 6.6,
        "unlock_cost": 180, "accent": Color(1.0, 0.62, 0.18),
        "damage_mult": 1.0, "fire_interval_mult": 0.94,
        "trait": "FAST TRIGGER // +6% FIRE RATE"
    },
    "anvil": {
        "title": "ANVIL", "max_health": 135.0, "move_speed": 5.7,
        "unlock_cost": 260, "accent": Color(0.92, 0.42, 0.20),
        "damage_mult": 1.12, "fire_interval_mult": 1.0,
        "trait": "HEAVY ROUNDS // +12% DAMAGE"
    },
    "wraith": {
        "title": "WRAITH", "max_health": 78.0, "move_speed": 7.0,
        "unlock_cost": 340, "accent": Color(0.40, 1.0, 0.56),
        "damage_mult": 1.0, "fire_interval_mult": 0.90,
        "trait": "QUICK DRAW // +10% FIRE RATE"
    }
}

const WEAPONS := {
    "vanguard": {"title": "VANGUARD", "profile": "vanguard", "affinity": "OFFENSE", "unlock_cost": 0},
    "scatter": {"title": "SCATTER", "profile": "scatter", "affinity": "BARRAGE", "unlock_cost": 100},
    "rail": {"title": "RAIL", "profile": "rail", "affinity": "PRECISION", "unlock_cost": 160},
    "inferno": {"title": "INFERNO", "profile": "inferno", "affinity": "ELEMENTAL", "unlock_cost": 220},
    "cryo": {"title": "CRYO", "profile": "cryo", "affinity": "ELEMENTAL", "unlock_cost": 220},
    "arc": {"title": "ARC", "profile": "arc", "affinity": "ELEMENTAL", "unlock_cost": 280}
}

static func hero_ids() -> Array:
    return HEROES.keys()

static func weapon_ids() -> Array:
    return WEAPONS.keys()

static func has_hero(id: String) -> bool:
    return HEROES.has(id)

static func has_weapon(id: String) -> bool:
    return WEAPONS.has(id)

static func hero(id: String) -> Dictionary:
    var key := id if HEROES.has(id) else "rook"
    return (HEROES[key] as Dictionary).duplicate(true)

static func weapon(id: String) -> Dictionary:
    var key := id if WEAPONS.has(id) else "vanguard"
    return (WEAPONS[key] as Dictionary).duplicate(true)
