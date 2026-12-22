class_name DZUpgradeCatalog
extends RefCounted

const RARITY_WEIGHT := {"common": 100.0, "rare": 42.0, "epic": 14.0}

const UPGRADES := {
    "damage": {
        "title": "HEAVY ROUNDS", "detail": "Damage +18%", "family": "OFFENSE",
        "rarity": "common", "max_stacks": 5, "mods": {"damage_mult": 1.18}
    },
    "rate": {
        "title": "RAPID FIRE", "detail": "Fire rate +12%", "family": "CADENCE",
        "rarity": "common", "max_stacks": 5, "mods": {"fire_interval_mult": 0.88}
    },
    "multishot": {
        "title": "SPLIT BARREL", "detail": "+1 projectile", "family": "BARRAGE",
        "rarity": "rare", "max_stacks": 2, "mods": {"multishot_add": 1}
    },
    "pierce": {
        "title": "AP ROUNDS", "detail": "+1 pierced enemy", "family": "BARRAGE",
        "rarity": "rare", "max_stacks": 3, "mods": {"pierce_add": 1}
    },
    "incendiary": {
        "title": "INCENDIARY", "detail": "Hits burn for 12% damage/s", "family": "ELEMENTAL",
        "rarity": "rare", "max_stacks": 2, "mods": {"burn_add": 0.12}
    },
    "cryo": {
        "title": "CRYO COATING", "detail": "Hits slow enemies", "family": "ELEMENTAL",
        "rarity": "rare", "max_stacks": 2, "mods": {"slow_add": 0.15, "slow_duration_add": 0.4}
    },
    "chain": {
        "title": "ARC CONDUIT", "detail": "+1 chained target", "family": "ELEMENTAL",
        "rarity": "epic", "max_stacks": 2, "mods": {"chain_add": 1}
    },
    "splash": {
        "title": "FRAG ROUNDS", "detail": "Hits deal 20% splash damage", "family": "BARRAGE",
        "rarity": "epic", "max_stacks": 2, "mods": {"splash_radius_add": 0.75, "splash_ratio_add": 0.20}
    },
    "crit": {
        "title": "WEAK POINT", "detail": "+6% critical chance", "family": "PRECISION",
        "rarity": "common", "max_stacks": 4, "mods": {"crit_add": 0.06}
    },
    "giant": {
        "title": "GIANT SLAYER", "detail": "+20% damage to elites and bosses", "family": "OFFENSE",
        "rarity": "rare", "max_stacks": 2, "mods": {"giant_add": 0.20}
    },
    "vitality": {
        "title": "PLATE CARRIER", "detail": "+25 max HP and heal 25", "family": "SURVIVAL",
        "rarity": "common", "max_stacks": 4, "mods": {"max_health_add": 25.0}
    },
    "fleet": {
        "title": "LIGHT BOOTS", "detail": "+8% move speed", "family": "MOBILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"move_mult": 1.08}
    },
    "armor": {
        "title": "HARDENED PLATING", "detail": "Take 8% less damage", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"damage_taken_mult": 0.92}
    },
    "regen": {
        "title": "NANO REPAIR", "detail": "Regenerate 1.5 HP/s", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"regen_per_second_add": 1.5}
    },
    "xp_gain": {
        "title": "DATA FILTER", "detail": "XP gain +15%", "family": "UTILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"xp_gain_mult": 1.15}
    },
    "magnet": {
        "title": "SALVAGE MAGNET", "detail": "Pickup range +25%", "family": "UTILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"xp_magnet_mult": 1.25}
    },
    "dash_servo": {
        "title": "SERVO SPRINT", "detail": "Dash cooldown -15%", "family": "MOBILITY",
        "rarity": "common", "max_stacks": 3, "mods": {"dash_cooldown_mult": 0.85}
    },
    "siphon": {
        "title": "SALVAGE SIPHON", "detail": "Heal 1 HP per kill", "family": "SURVIVAL",
        "rarity": "rare", "max_stacks": 3, "mods": {"heal_on_kill_add": 1.0}
    },
    "field_medic": {
        "title": "TRAUMA KIT", "detail": "Medkits heal +30%", "family": "UTILITY",
        "rarity": "rare", "max_stacks": 2, "mods": {"medkit_heal_mult": 1.30}
    },
    "shock_dash": {
        "title": "SHOCKWAVE DRIVE", "detail": "Dash ends in a stunning blast", "family": "MOBILITY",
        "rarity": "epic", "max_stacks": 2, "mods": {"dash_shock_damage_add": 16.0, "dash_shock_stun_add": 0.55}
    },
    "second_wind": {
        "title": "SECOND WIND", "detail": "Survive one lethal hit: restore 38% HP and stun enemies nearby",
        "family": "SURVIVAL", "rarity": "epic", "max_stacks": 1,
        "mods": {"revive_charges_add": 1}
    },
    "storm_cyclone": {
        "title": "CYCLONE BREACH", "detail": "EVOLUTION // AP Rounds + Split Barrel maxed: +2 pierce, +30% damage, +15% projectile speed",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"multishot": 2, "pierce": 3},
        "mods": {"damage_mult": 1.30, "pierce_add": 2, "projectile_speed_mult": 1.15}
    },
    "absolute_zero": {
        "title": "ABSOLUTE ZERO", "detail": "EVOLUTION // Incendiary + Cryo maxed: burning frost bursts, stronger slow and splash",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"incendiary": 2, "cryo": 2},
        "mods": {"burn_add": 0.20, "slow_add": 0.10, "slow_duration_add": 0.6, "splash_ratio_add": 0.15, "splash_radius_add": 0.4}
    },
    "arc_breaker": {
        "title": "ARC BREAKER", "detail": "EVOLUTION // Shockwave Drive + Servo Sprint maxed: dash blast hits harder and recharges faster",
        "family": "EVOLUTION", "rarity": "epic", "max_stacks": 1, "kind": "evolution",
        "requires": {"shock_dash": 2, "dash_servo": 3},
        "mods": {"dash_shock_damage_add": 24.0, "dash_shock_stun_add": 0.4, "dash_cooldown_mult": 0.80}
    }
}

static func has_upgrade(id: String) -> bool:
    return UPGRADES.has(id)

static func entry(id: String) -> Dictionary:
    if not UPGRADES.has(id):
        return {}
    return (UPGRADES[id] as Dictionary).duplicate(true)

static func effective_mods(id: String, affinity: String) -> Dictionary:
    if not UPGRADES.has(id):
        return {}
    var mods: Dictionary = (UPGRADES[id]["mods"] as Dictionary).duplicate(true)
    if affinity == "" or String(UPGRADES[id]["family"]) != affinity:
        return mods
    for key in mods:
        if key in ["pierce_add", "multishot_add", "chain_add"]:
            continue
        var value := float(mods[key])
        if key == "fire_interval_mult":
            mods[key] = 1.0 - (1.0 - value) * 1.25
        elif key.ends_with("_mult"):
            mods[key] = 1.0 + (value - 1.0) * 1.25
        else:
            mods[key] = value * 1.25
    return mods

static func presentation(id: String, affinity: String) -> Dictionary:
    var data := entry(id)
    if data.is_empty():
        return {}
    data["id"] = id
    data["boosted"] = String(data["family"]) == affinity and affinity != ""
    data["evolution"] = is_evolution(id)
    data["title"] = DZLocale.t(String(data.get("title", id)))
    data["detail"] = DZLocale.t(String(data.get("detail", "")))
    data["family"] = DZLocale.t(String(data.get("family", "")))
    return data

static func is_evolution(id: String) -> bool:
    return String((UPGRADES.get(id, {}) as Dictionary).get("kind", "")) == "evolution"

static func requirements_met(id: String, stacks: Dictionary) -> bool:
    var data: Dictionary = UPGRADES.get(id, {})
    var requires: Dictionary = data.get("requires", {})
    for req in requires:
        if int(stacks.get(req, 0)) < int(requires[req]):
            return false
    return true

static func roll_choices(level: int, rng: RandomNumberGenerator, stacks: Dictionary, affinity: String, count := 3) -> Array:
    var ids: Array = []
    var weights: Array[float] = []
    for id in UPGRADES:
        var data: Dictionary = UPGRADES[id]
        if int(stacks.get(id, 0)) >= int(data["max_stacks"]):
            continue
        if is_evolution(id):
            if not requirements_met(id, stacks):
                continue
            ids.append(id)
            weights.append(10000.0)
            continue
        var rarity := String(data["rarity"])
        var weight := float(RARITY_WEIGHT[rarity])
        if level >= 6:
            weight *= 1.3 if rarity == "rare" else (1.6 if rarity == "epic" else 1.0)
        if affinity != "" and String(data["family"]) == affinity:
            weight *= 1.25
        ids.append(id)
        weights.append(weight)
    var chosen: Array = []
    while chosen.size() < count and not ids.is_empty():
        var total := 0.0
        for weight in weights:
            total += weight
        var roll := rng.randf() * total
        var cursor := 0.0
        for i in range(ids.size()):
            cursor += weights[i]
            if roll <= cursor:
                chosen.append(ids[i])
                ids.remove_at(i)
                weights.remove_at(i)
                break
    return chosen
