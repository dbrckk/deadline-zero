class_name DZWorkshopCatalog
extends RefCounted

const MAX_RANK := 3
const BASE_COST := 120
const PLATING_HP_PER_RANK := 8.0
const BALLISTICS_DAMAGE_PER_RANK := 0.04
const SALVAGE_SCRAP_PER_RANK := 0.10

const UPGRADES := {
    "plating": {
        "title": "BULWARK PLATING",
        "detail": "+8 max health per rank",
        "accent": Color(0.36, 0.86, 1.0)
    },
    "ballistics": {
        "title": "MATCH-GRADE BALLISTICS",
        "detail": "+4% weapon damage per rank",
        "accent": Color(1.0, 0.66, 0.24)
    },
    "salvage": {
        "title": "SALVAGE PROTOCOL",
        "detail": "+10% scrap earned per rank",
        "accent": Color(0.46, 0.95, 0.62)
    }
}

static func ids() -> Array:
    return UPGRADES.keys()

static func has_upgrade(id: String) -> bool:
    return UPGRADES.has(id)

static func entry(id: String) -> Dictionary:
    var data: Dictionary = (UPGRADES.get(id, {}) as Dictionary).duplicate(true)
    data["title"] = DZLocale.t(String(data.get("title", id)))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    return data

static func cost(rank: int) -> int:
    return BASE_COST * (clampi(rank, 0, MAX_RANK) + 1)

static func effect_text(id: String, rank: int) -> String:
    var clamped := clampi(rank, 0, MAX_RANK)
    match id:
        "plating":
            return DZLocale.t("+%d MAX HP") % int(PLATING_HP_PER_RANK * float(clamped))
        "ballistics":
            return DZLocale.t("+%d%% WEAPON DAMAGE") % int(round(BALLISTICS_DAMAGE_PER_RANK * 100.0 * float(clamped)))
        "salvage":
            return "+%d%% RUN SCRAP" % int(round(SALVAGE_SCRAP_PER_RANK * 100.0 * float(clamped)))
        _:
            return ""
