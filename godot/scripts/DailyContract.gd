class_name DZDailyContract
extends RefCounted

const CONTRACTS := [
    {"id": "sector_sweep", "title": "SECTOR SWEEP", "detail": "Clear any sector", "metric": "clears", "goal": 1, "reward": 60},
    {"id": "horde_control", "title": "HORDE CONTROL", "detail": "Eliminate 60 enemies in one run", "metric": "kills", "goal": 60, "reward": 50},
    {"id": "field_promotion", "title": "FIELD PROMOTION", "detail": "Reach level 8 in one run", "metric": "level", "goal": 8, "reward": 55},
    {"id": "containment_proof", "title": "CONTAINMENT PROOF", "detail": "Defeat a sector boss", "metric": "boss_win", "goal": 1, "reward": 80}
]

static func day_key(now_unix: int = 0) -> String:
    var stamp := now_unix if now_unix > 0 else int(Time.get_unix_time_from_system())
    return Time.get_date_string_from_unix_time(stamp)

static func for_day(day: String) -> Dictionary:
    var index := absi(hash(day)) % CONTRACTS.size()
    return (CONTRACTS[index] as Dictionary).duplicate(true)

static func defaults(now_unix: int = 0) -> Dictionary:
    var day := day_key(now_unix)
    var contract := for_day(day)
    return {"day": day, "id": String(contract["id"]), "progress": 0, "claimed": false}

static func refresh(profile: Dictionary, now_unix: int = 0) -> Dictionary:
    var today := day_key(now_unix)
    var current = profile.get("daily_contract", {})
    if not (current is Dictionary) or String(current.get("day", "")) != today:
        current = defaults(now_unix)
        profile["daily_contract"] = current
    return current

static func current(profile: Dictionary, now_unix: int = 0) -> Dictionary:
    return refresh(profile, now_unix)

static func sanitize_state(raw, now_unix: int = 0) -> Dictionary:
    var out := defaults(now_unix)
    if not (raw is Dictionary):
        return out
    var today := day_key(now_unix)
    var data := for_day(today)
    if String(raw.get("day", "")) != today or String(raw.get("id", "")) != String(data["id"]):
        return out
    out["day"] = today
    out["id"] = String(data["id"])
    out["progress"] = clampi(int(raw.get("progress", 0)), 0, int(data["goal"]))
    out["claimed"] = bool(raw.get("claimed", false))
    return out

static func record_run(profile: Dictionary, won: bool, run_stats: Dictionary, now_unix: int = 0) -> Dictionary:
    var state := refresh(profile, now_unix)
    var data := for_day(String(state.get("day", day_key(now_unix))))
    if String(state.get("id", "")) != String(data.get("id", "")) or bool(state.get("claimed", false)):
        return {"scrap": 0, "completed": false, "contract": data, "state": state}
    var value := 0
    match String(data["metric"]):
        "clears":
            value = 1 if won else 0
        "kills":
            value = maxi(0, int(run_stats.get("kills", 0)))
        "level":
            value = maxi(1, int(run_stats.get("level", 1)))
        "boss_win":
            value = 1 if won else 0
    state["progress"] = clampi(maxi(int(state.get("progress", 0)), value), 0, int(data["goal"]))
    var completed := int(state["progress"]) >= int(data["goal"])
    var scrap := 0
    if completed and not bool(state.get("claimed", false)):
        state["claimed"] = true
        scrap = int(data["reward"])
    profile["daily_contract"] = state
    return {"scrap": scrap, "completed": completed, "contract": data, "state": state}

static func describe(state: Dictionary) -> String:
    var data := for_day(String(state.get("day", day_key())))
    var status := DZLocale.t("CLAIMED") if bool(state.get("claimed", false)) else DZLocale.t("ACTIVE")
    return "%s  //  %s  [%d/%d]  //  +%d SCRAP  //  %s" % [
        DZLocale.t(String(data["title"])), DZLocale.t(String(data["detail"])),
        int(state.get("progress", 0)), int(data["goal"]),
        int(data["reward"]), status
    ]
