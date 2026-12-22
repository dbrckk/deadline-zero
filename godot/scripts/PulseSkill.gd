class_name DZPulseSkill
extends RefCounted

const COOLDOWN := 12.0
const RADIUS := 4.2
const BASE_DAMAGE := 26.0
const STAGGER := 0.85

var cooldown_left := 0.0

func ready() -> bool:
    return cooldown_left <= 0.0

func trigger(player_position: Vector3) -> Dictionary:
    if not ready():
        return {"fired": false, "cooldown": cooldown_left}
    cooldown_left = COOLDOWN
    return {
        "fired": true,
        "radius": RADIUS,
        "damage": BASE_DAMAGE,
        "stagger": STAGGER,
        "position": player_position
    }

func tick(delta: float) -> void:
    cooldown_left = maxf(0.0, cooldown_left - delta)
