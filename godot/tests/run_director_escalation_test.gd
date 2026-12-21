extends SceneTree

func _init() -> void:
    var director_script := load("res://scripts/RunDirector.gd")
    if director_script == null:
        push_error("RunDirector must exist")
        quit(1)
        return

    var director = director_script.new()
    var opening_roster: Array = director.opening_roster()
    if opening_roster.size() != 8:
        push_error("Opening roster must contain exactly 8 enemies")
        quit(1)
        return
    if opening_roster.count("runner") != 2 or opening_roster.count("shambler") != 6:
        push_error("Opening roster must establish 6 shambler / 2 runner combat contrast")
        quit(1)
        return

    var opening: Dictionary = director.profile(0.0, 1)
    var pressure: Dictionary = director.profile(90.0, 4)
    var late: Dictionary = director.profile(180.0, 7)

    if not _require_keys(opening):
        quit(1)
        return
    if float(opening["spawn_interval"]) <= float(pressure["spawn_interval"]):
        push_error("Pressure phase must spawn faster than opening")
        quit(1)
        return
    if int(opening["batch_size"]) >= int(late["batch_size"]):
        push_error("Late phase must spawn larger batches than opening")
        quit(1)
        return
    if float(opening["difficulty"]) >= float(late["difficulty"]):
        push_error("Late phase difficulty must exceed opening")
        quit(1)
        return
    if String(opening["phase"]) == String(late["phase"]):
        push_error("Run phase identity must escalate over time")
        quit(1)
        return

    # The director must reuse weighted probabilities within one spawn batch,
    # but recompute them as the pressure curve or player level changes.
    var draw_rng := RandomNumberGenerator.new()
    draw_rng.seed = 314159
    director.choose_enemy(0.0, 1, draw_rng)
    var opening_weight_total: float = director._draw_total
    director.choose_enemy(0.0, 1, draw_rng)
    if director._draw_total != opening_weight_total:
        push_error("Director cached draw probabilities changed within the same spawn batch")
        quit(1)
        return
    director.choose_enemy(180.0, 7, draw_rng)
    if director._draw_total <= opening_weight_total or director._draw_elapsed != 180.0 or director._draw_level != 7:
        push_error("Director did not invalidate cached weights when escalation changed")
        quit(1)
        return

    var seed_a: Array = director.enemy_sequence(135.0, 5, 24680, 12)
    var seed_b: Array = director.enemy_sequence(135.0, 5, 24680, 12)
    var seed_c: Array = director.enemy_sequence(135.0, 5, 24681, 12)
    if seed_a != seed_b:
        push_error("Enemy sequence must be deterministic for a fixed seed")
        quit(1)
        return
    if seed_a == seed_c:
        push_error("Different seeds must be able to produce different enemy sequences")
        quit(1)
        return
    if not ("brute" in seed_a or "elite" in seed_a or "charger" in seed_a or "harrier" in seed_a or "regenerator" in seed_a):
        push_error("Escalated sequence must contain a pressure archetype")
        quit(1)
        return

    var main_source := FileAccess.get_file_as_string("res://scripts/Main.gd")
    for required in [
        "var run_director := DZRunDirector.new()",
        "run_director.profile(elapsed, level)",
        "run_director.opening_roster()",
        "run_director.choose_enemy(elapsed, level, spawn_rng)",
        "director_profile[\"spawn_interval\"]",
        "director_profile[\"batch_size\"]",
        "director_profile[\"max_enemies\"]"
    ]:
        if main_source.find(required) < 0:
            push_error("Main runtime is not wired to RunDirector: %s" % required)
            quit(1)
            return
    if main_source.find("director_profile[\"difficulty\"]") < 0 and main_source.find("director_profile.get(\"difficulty\"") < 0:
        push_error("Main runtime is not wired to RunDirector difficulty")
        quit(1)
        return
    for legacy in ["1 + int(elapsed / 45.0)", "0.82 - elapsed * 0.0035", "if elapsed > 25.0 and roll > 0.72", "var difficulty := 1.0 + elapsed / 210.0"]:
        if main_source.find(legacy) >= 0:
            push_error("Legacy hard-coded pacing remains in Main.gd: %s" % legacy)
            quit(1)
            return

    var base_director = director_script.new()
    var biased_director = director_script.new()
    biased_director.configure_stage({"enemy_bias": {"charger": 1.35}})
    var bias_rng := RandomNumberGenerator.new()
    base_director.choose_enemy(180.0, 7, bias_rng)
    biased_director.choose_enemy(180.0, 7, bias_rng)
    if float(biased_director._draw_weights.get("charger", 0.0)) <= float(base_director._draw_weights.get("charger", 0.0)):
        push_error("Configured stage enemy bias did not amplify its target archetype")
        quit(1)
        return

    print("run_director_escalation_test: PASS")
    quit(0)

func _require_keys(profile: Dictionary) -> bool:
    for key in ["phase", "spawn_interval", "batch_size", "difficulty", "max_enemies"]:
        if not profile.has(key):
            push_error("Run director profile missing key: %s" % key)
            return false
    return true
