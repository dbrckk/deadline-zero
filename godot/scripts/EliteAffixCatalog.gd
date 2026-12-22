class_name DZEliteAffixCatalog
extends RefCounted

const AFFIXES := {
    "volatile": {"title": "VOLATILE", "tint": Color(1.0, 0.34, 0.10), "speed": 1.10, "damage": 1.15},
    "armored": {"title": "ARMORED", "tint": Color(0.62, 0.78, 0.92), "speed": 0.90, "damage": 0.95},
    "frigid": {"title": "FRIGID", "tint": Color(0.42, 0.86, 1.0), "speed": 0.95, "damage": 1.0}
}

static func pick(seed_value: int, threat_level: int) -> String:
    if threat_level <= 0 and seed_value % 3 != 0:
        return ""
    var keys: Array = AFFIXES.keys()
    return String(keys[absi(seed_value) % keys.size()])

static func affix(key: String) -> Dictionary:
    return (AFFIXES.get(key, {}) as Dictionary).duplicate(true)
