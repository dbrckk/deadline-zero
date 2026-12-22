class_name DZLoadoutCatalog
extends RefCounted

const MAX_LEVEL := 5

const HEROES := {
    "rook": {
        "title": "ROOK", "max_health": 110.0, "move_speed": 6.2,
        "unlock_cost": 0, "accent": Color(0.18, 0.90, 1.0),
        "damage_mult": 1.0, "fire_interval_mult": 1.0,
        "trait": "FIELD STANDARD",
        "mastery": {"title": "FIELD COMMAND", "detail": "+10% fire rate, +20 max health",
            "bonus": {"fire_interval_mult": 0.90, "max_health_add": 20.0}}
    },
    "vesper": {
        "title": "VESPER", "max_health": 90.0, "move_speed": 6.6,
        "unlock_cost": 180, "accent": Color(1.0, 0.62, 0.18),
        "damage_mult": 1.0, "fire_interval_mult": 0.94,
        "trait": "FAST TRIGGER // +6% FIRE RATE",
        "mastery": {"title": "OVERCLOCKED TRIGGER", "detail": "+8% fire rate, +12% projectile speed",
            "bonus": {"fire_interval_mult": 0.92, "projectile_speed_mult": 1.12}}
    },
    "anvil": {
        "title": "ANVIL", "max_health": 135.0, "move_speed": 5.7,
        "unlock_cost": 260, "accent": Color(0.92, 0.42, 0.20),
        "damage_mult": 1.12, "fire_interval_mult": 1.0,
        "trait": "HEAVY ROUNDS // +12% DAMAGE",
        "mastery": {"title": "SIEGE PLATFORM", "detail": "+14% damage, +15 max health",
            "bonus": {"damage_mult": 1.14, "max_health_add": 15.0}}
    },
    "wraith": {
        "title": "WRAITH", "max_health": 78.0, "move_speed": 7.0,
        "unlock_cost": 340, "accent": Color(0.40, 1.0, 0.56),
        "damage_mult": 1.0, "fire_interval_mult": 0.90,
        "trait": "QUICK DRAW // +10% FIRE RATE",
        "mastery": {"title": "PHANTOM STEP", "detail": "Dash cooldown -25%, move speed +8%",
            "bonus": {"dash_cooldown_mult": 0.75, "move_speed_mult": 1.08}}
    }
}

const WEAPONS := {
    "vanguard": {
        "title": "VANGUARD", "profile": "vanguard", "affinity": "OFFENSE", "unlock_cost": 0,
        "mastery": {"title": "VANGUARD APEX", "detail": "Piercing shots +1", "bonus": {"pierce_add": 1}}
    },
    "scatter": {
        "title": "SCATTER", "profile": "scatter", "affinity": "BARRAGE", "unlock_cost": 100,
        "mastery": {"title": "SCATTER STORM", "detail": "One extra pellet", "bonus": {"multishot_add": 1}}
    },
    "rail": {
        "title": "RAIL", "profile": "rail", "affinity": "PRECISION", "unlock_cost": 160,
        "mastery": {"title": "RAIL LANCE", "detail": "Pierce +1, projectile speed +10%",
            "bonus": {"pierce_add": 1, "projectile_speed_mult": 1.10}}
    },
    "inferno": {
        "title": "INFERNO", "profile": "inferno", "affinity": "ELEMENTAL", "unlock_cost": 220,
        "mastery": {"title": "INFERNO CORE", "detail": "Burn +8%, blast radius +30 cm",
            "bonus": {"burn_add": 0.08, "splash_radius_add": 0.30}}
    },
    "cryo": {
        "title": "CRYO", "profile": "cryo", "affinity": "ELEMENTAL", "unlock_cost": 220,
        "mastery": {"title": "CRYO SHATTER", "detail": "Slow +8%, freeze +0.4 s",
            "bonus": {"slow_add": 0.08, "slow_duration_add": 0.4}}
    },
    "arc": {
        "title": "ARC", "profile": "arc", "affinity": "ELEMENTAL", "unlock_cost": 280,
        "mastery": {"title": "ARC TEMPEST", "detail": "Chain +1, damage +8%",
            "bonus": {"chain_add": 1, "damage_mult": 1.08}}
    }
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
    var data: Dictionary = (HEROES[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["trait"] = DZLocale.t(String(data.get("trait", "")))
    var mastery: Dictionary = data.get("mastery", {}) if data.get("mastery", {}) is Dictionary else {}
    if not mastery.is_empty():
        var m: Dictionary = mastery.duplicate(true)
        m["title"] = DZLocale.t(String(m.get("title", "")))
        m["detail"] = DZLocale.t(String(m.get("detail", "")))
        data["mastery"] = m
    return data

static func weapon(id: String) -> Dictionary:
    var key := id if WEAPONS.has(id) else "vanguard"
    var data: Dictionary = (WEAPONS[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["affinity"] = DZLocale.t(String(data.get("affinity", "")))
    var mastery: Dictionary = data.get("mastery", {}) if data.get("mastery", {}) is Dictionary else {}
    if not mastery.is_empty():
        var m: Dictionary = mastery.duplicate(true)
        m["title"] = DZLocale.t(String(m.get("title", "")))
        m["detail"] = DZLocale.t(String(m.get("detail", "")))
        data["mastery"] = m
    return data
