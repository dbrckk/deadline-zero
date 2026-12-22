class_name DZStageCatalog
extends RefCounted

const ORDER := ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]

const STAGES := {
    "quarantine_yard": {
        "title": "QUARANTINE YARD",
        "boss_at": 330.0,
        "boss_kind": "boss",
        "boss_name": "REVENANT PRIME",
        "difficulty_multiplier": 1.0,
        "max_enemies": 54,
        "reward": 80,
        "ambient": Color(0.20, 0.30, 0.36),
        "fog": Color(0.08, 0.16, 0.20),
        "sun_color": Color(0.70, 0.84, 1.0),
        "trait": "BALANCED HORDE",
        "boss_signature": "CONTAINMENT BREAK",
        "boss_signature_detail": "Revenant Prime chains two crossed rings after every phase.",
        "ui_accent": Color(0.18, 0.82, 1.0),
        "enemy_bias": {},
        "background": Color(0.008, 0.014, 0.020),
        "fog_density": 0.010,
        "mote_color": Color(0.24, 0.66, 0.78, 0.16),
        "fill_color": Color(0.04, 0.52, 0.92),
        "rim_color": Color(1.0, 0.17, 0.045),
        "floor_center_tint": Color(0.005, 0.011, 0.015),
        "floor_perimeter_tint": Color(0.010, 0.0025, 0.0010),
        "pool_cool_tint": Color(0.04, 0.46, 0.78, 0.22)
    },
    "cinder_foundry": {
        "title": "CINDER FOUNDRY",
        "boss_at": 420.0,
        "boss_kind": "boss",
        "boss_name": "FORGE TYRANT",
        "difficulty_multiplier": 1.20,
        "max_enemies": 64,
        "reward": 120,
        "ambient": Color(0.29, 0.24, 0.18),
        "fog": Color(0.17, 0.10, 0.06),
        "sun_color": Color(1.0, 0.82, 0.62),
        "trait": "HEAVY RUSHER SURGE",
        "boss_signature": "FORGE LINE",
        "boss_signature_detail": "Forge Tyrant brands a cross of flame around its locked target.",
        "ui_accent": Color(1.0, 0.56, 0.16),
        "enemy_bias": {"charger": 1.35, "brute": 1.30, "regenerator": 0.72, "harrier": 0.85},
        "background": Color(0.024, 0.011, 0.007),
        "fog_density": 0.014,
        "mote_color": Color(1.0, 0.45, 0.16, 0.18),
        "fill_color": Color(0.95, 0.32, 0.08),
        "rim_color": Color(1.0, 0.22, 0.045),
        "floor_center_tint": Color(0.014, 0.007, 0.003),
        "floor_perimeter_tint": Color(0.014, 0.0035, 0.0010),
        "pool_cool_tint": Color(0.76, 0.25, 0.045, 0.22)
    },
    "reactor_core": {
        "title": "REACTOR CORE",
        "boss_at": 510.0,
        "boss_kind": "boss",
        "boss_name": "ZERO CORE",
        "difficulty_multiplier": 1.45,
        "max_enemies": 76,
        "reward": 180,
        "ambient": Color(0.16, 0.30, 0.24),
        "fog": Color(0.05, 0.15, 0.11),
        "sun_color": Color(0.72, 1.0, 0.84),
        "trait": "TOXIC REGENERATORS",
        "boss_signature": "TOXIC PURGE",
        "boss_signature_detail": "Zero Core closes three corrosive rings in waves.",
        "ui_accent": Color(0.30, 1.0, 0.62),
        "enemy_bias": {"regenerator": 1.40, "harrier": 1.30, "elite": 1.25, "charger": 0.80, "brute": 0.85},
        "background": Color(0.004, 0.020, 0.014),
        "fog_density": 0.016,
        "mote_color": Color(0.28, 1.0, 0.62, 0.16),
        "fill_color": Color(0.06, 0.88, 0.50),
        "rim_color": Color(0.62, 1.0, 0.38),
        "floor_center_tint": Color(0.003, 0.014, 0.008),
        "floor_perimeter_tint": Color(0.003, 0.013, 0.006),
        "pool_cool_tint": Color(0.05, 0.58, 0.30, 0.22)
    },
    "drowned_relay": {
        "title": "DROWNED RELAY",
        "boss_at": 600.0,
        "boss_kind": "boss",
        "boss_name": "ABYSSAL WARDEN",
        "difficulty_multiplier": 1.75,
        "max_enemies": 88,
        "reward": 240,
        "trait": "ELITE WARBANDS",
        "boss_signature": "ABYSSAL PULL",
        "boss_signature_detail": "Abyssal Warden strikes the survivor's last position, then the arena center.",
        "ui_accent": Color(0.52, 0.58, 1.0),
        "enemy_bias": {"elite": 1.45, "brute": 1.25, "harrier": 1.15, "charger": 0.85, "regenerator": 0.85},
        "ambient": Color(0.17, 0.20, 0.34),
        "fog": Color(0.06, 0.07, 0.16),
        "sun_color": Color(0.72, 0.78, 1.0),
        "background": Color(0.007, 0.009, 0.018),
        "fog_density": 0.017,
        "mote_color": Color(0.50, 0.56, 1.0, 0.17),
        "fill_color": Color(0.24, 0.30, 0.96),
        "rim_color": Color(0.78, 0.56, 1.0),
        "floor_center_tint": Color(0.006, 0.008, 0.016),
        "floor_perimeter_tint": Color(0.009, 0.006, 0.020),
        "pool_cool_tint": Color(0.22, 0.30, 0.88, 0.22)
    }
}

static func ordered_ids() -> Array:
    return ORDER.duplicate()

static func has_stage(stage_id: String) -> bool:
    return STAGES.has(stage_id)

static func stage(stage_id: String) -> Dictionary:
    var key := stage_id if STAGES.has(stage_id) else ORDER[0]
    var data: Dictionary = (STAGES[key] as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", key)))
    data["boss_name"] = DZLocale.t(String(data.get("boss_name", "")))
    data["trait"] = DZLocale.t(String(data.get("trait", "")))
    data["boss_signature"] = DZLocale.t(String(data.get("boss_signature", "")))
    data["boss_signature_detail"] = DZLocale.t(String(data.get("boss_signature_detail", "")))
    return data

static func first_id() -> String:
    return ORDER[0]

static func next_id(stage_id: String) -> String:
    var index := ORDER.find(stage_id)
    if index < 0 or index + 1 >= ORDER.size():
        return ""
    return ORDER[index + 1]

static func is_unlocked(stage_id: String, cleared: Array) -> bool:
    var index := ORDER.find(stage_id)
    if index < 0:
        return false
    return index == 0 or cleared.has(ORDER[index - 1])


static func clear_rank(stage_id: String, time_sec: float) -> String:
    if time_sec <= 0.0:
        return "B"
    var boss_at := float(stage(stage_id).get("boss_at", 300.0))
    if time_sec <= boss_at + 60.0:
        return "S"
    if time_sec <= boss_at + 180.0:
        return "A"
    return "B"

static func rank_color(rank: String) -> Color:
    match rank:
        "S": return Color(1.0, 0.82, 0.28)
        "A": return Color(0.36, 0.94, 0.72)
        _: return Color(0.62, 0.78, 0.88)
