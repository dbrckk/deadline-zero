class_name DZPlayer
extends CharacterBody3D

signal health_changed(current: float, maximum: float)
signal damaged(amount: float, source_position: Vector3)
signal died
signal second_wind_triggered(at: Vector3)

var move_speed := 6.2
var max_health := 100.0
var health := 100.0
var weapon_damage := 26.0
var fire_interval := 0.34
var projectile_speed := 19.0
var multishot := 1
var spread_degrees := 7.0
var weapon_profile := "vanguard"
var weapon_mastery_unlocked := false
var weapon_mastery_title := ""
var weapon_accent_base_emission := 1.85
var hero_id := "rook"
var hero_accent := Color(0.18, 0.90, 1.0)
var hero_mastery_unlocked := false
var hero_mastery_title := ""
var evolution_active := false
var evolution_title := ""
var weapon_tint := Color(0.18, 0.90, 1.0)
var touch_move := Vector2.ZERO
var fire_clock := 0.0
var invulnerability := 0.0
var revive_charges := 0
var last_damage_source := Vector3(0.0, -9999.0, 0.0)
var authored_visual: Node3D
var authored_anim: AnimationPlayer
var anim_tree: AnimationTree
var action_anim_lock := 0.0
var anim_playback: AnimationNodeStateMachinePlayback
var current_anim := ""
var shot_audio: AudioStreamPlayer3D
var shot_audio_voices: Array[AudioStreamPlayer3D] = []
var shot_voice_index := 0
var shot_streams := {}
var damage_pulse: MeshInstance3D
var damage_pulse_material: StandardMaterial3D
var muzzle_flash: MeshInstance3D
var overdrive_aura: GPUParticles3D
var muzzle_flash_material: StandardMaterial3D
var muzzle_flash_tween: Tween
var rifle_visual: Node3D
var weapon_kit: Node3D
var muzzle_local := Vector3(0.33, 0.98, -0.90)
var rifle_rest_position := Vector3.ZERO
var rifle_rest_rotation := Vector3.ZERO
var rifle_recoil_tween: Tween
var weapon_accent_material: StandardMaterial3D
var hero_edge_material: StandardMaterial3D
var armor_main_material: StandardMaterial3D
var weapon_accent_tween: Tween
var player_marker_ring: MeshInstance3D
var player_marker_material: StandardMaterial3D
var player_marker_pressure := false
var dash_ready_ring: MeshInstance3D
var dash_burst: MeshInstance3D
var dash_burst_material: StandardMaterial3D
var dash_streaks: Node3D
var dash_streak_mesh: BoxMesh
var dash_streak_material: StandardMaterial3D
var dash_cooldown := 0.0
var dash_time_left := 0.0
var dash_direction := Vector3.ZERO
var last_move_input := Vector2.ZERO
var target_lock_marker: MeshInstance3D
var target_lock_enemy: DZEnemy
var hit_reaction_left := 0.0
var reduced_flashes := false
var combat_enabled := true
var applied_protocols := {}
var upgrade_stacks: Dictionary = {}
var weapon_affinity := ""
var bonus_pierce := 0
var burn_ratio := 0.0
var slow_ratio := 0.0
var slow_duration_bonus := 0.0
var bonus_chain_targets := 0
var splash_radius_bonus := 0.0
var splash_ratio_bonus := 0.0
var giant_slayer_multiplier := 1.0
var critical_chance := 0.08
var damage_taken_multiplier := 1.0
var health_regen_per_second := 0.0
var regen_accumulator := 0.0
var xp_gain_multiplier := 1.0
var xp_magnet_multiplier := 1.0
var dash_cooldown_multiplier := 1.0
var heal_on_kill := 0.0
var medkit_heal_multiplier := 1.0
var dash_shock_damage := 0.0
var dash_shock_stun := 0.0
var overdrive_active := false
var current_target: DZEnemy
var nearest_threat: DZEnemy
var target_refresh_clock := 0.0

const TARGET_REFRESH_INTERVAL := 0.08
const TARGET_SWITCH_RATIO := 0.78
const TARGET_ACQUIRE_RADIUS := 18.0
const ARENA_HALF_EXTENT := 30.0
const MOVE_ACCELERATION := 46.0
const MOVE_DECELERATION := 62.0
const MOVE_TURN_ACCELERATION := 78.0
const MOVE_LEAN_ROLL_DEGREES := 4.2
const MOVE_LEAN_PITCH_DEGREES := 2.4
const COMBAT_TURN_RESPONSE := 17.0
const LOCOMOTION_TURN_RESPONSE := 10.0
const AIM_LEAD_MAX_SECONDS := 0.42
const OVERDRIVE_FIRE_INTERVAL_MULT := 0.84
const OVERDRIVE_DAMAGE_MULT := 1.12
const DASH_COOLDOWN_SECONDS := 2.2
const DASH_DURATION_SECONDS := 0.16
const DASH_SPEED := 18.0
const DASH_INVULNERABILITY_SECONDS := 0.24
const AIM_LEAD_MAX_DISTANCE := 1.8

func _ready() -> void:
    add_to_group("player")
    _build_visual()
    _build_audio()
    health_changed.emit(health, max_health)

func _physics_process(delta: float) -> void:
    if not combat_enabled or health <= 0.0:
        velocity = Vector3.ZERO
        touch_move = Vector2.ZERO
        return

    invulnerability = max(0.0, invulnerability - delta)
    _tick_regeneration(delta)
    action_anim_lock = maxf(0.0, action_anim_lock - delta)
    dash_cooldown = maxf(0.0, dash_cooldown - delta)
    if dash_cooldown <= 0.0 and dash_ready_ring != null and not dash_ready_ring.visible:
        dash_ready_ring.visible = true
    hit_reaction_left = maxf(0.0, hit_reaction_left - maxf(delta, 0.0))
    fire_clock -= delta
    target_refresh_clock = maxf(0.0, target_refresh_clock - maxf(delta, 0.0))

    var input := Vector2.ZERO
    if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
        input.x -= 1.0
    if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
        input.x += 1.0
    if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
        input.y -= 1.0
    if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
        input.y += 1.0
    if touch_move.length_squared() > input.length_squared():
        input = touch_move
    if input.length() > 1.0:
        input = input.normalized()
    last_move_input = input

    var dash_ended := false
    if dash_time_left > 0.0:
        dash_time_left = maxf(0.0, dash_time_left - delta)
        velocity = dash_direction * DASH_SPEED
        dash_ended = dash_time_left <= 0.0
    else:
        velocity = _smoothed_movement_velocity(input, delta)
    move_and_slide()
    if dash_ended:
        velocity = dash_direction * move_speed * 1.05
        _trigger_dash_impact_shock()
    _constrain_to_arena()
    _update_movement_lean(delta)
    if hit_reaction_left <= 0.0:
        _update_authored_animation()

    var target := _combat_target()
    if not is_instance_valid(target):
        target = null
    _update_player_marker_pressure(_pressure_target(target))
    _update_target_lock_marker(target, delta)
    _update_combat_facing(target, delta)
    if target != null:
        if fire_clock <= 0.0:
            _fire_at(target)
            fire_clock = _shot_interval()

func _update_combat_facing(target: DZEnemy, delta: float) -> void:
    # Rotate the actual survivor rig and barrel together. Target changes no
    # longer snap the full character silhouette, while shots continue to use
    # the current world-space muzzle for physically consistent lead.
    var direction := Vector3.ZERO
    var response := COMBAT_TURN_RESPONSE
    if target != null and is_instance_valid(target) and not target.dead:
        direction = target.global_position - global_position
    elif velocity.length_squared() > 0.16:
        # When the horde is out of range, orient toward traversal rather than
        # sliding sideways across the arena with a frozen combat heading.
        direction = Vector3(velocity.x, 0.0, velocity.z)
        response = LOCOMOTION_TURN_RESPONSE
    direction.y = 0.0
    if direction.length_squared() <= 0.0001:
        return
    var desired_yaw := atan2(-direction.x, -direction.z)
    var alpha := 1.0 - exp(-maxf(delta, 0.0) * response)
    rotation.y = lerp_angle(rotation.y, desired_yaw, alpha)

func _smoothed_movement_velocity(input: Vector2, delta: float) -> Vector3:
    var desired := Vector2(input.x, input.y) * move_speed
    var current := Vector2(velocity.x, velocity.z)
    var rate := MOVE_ACCELERATION
    if input.length_squared() <= 0.0001:
        rate = MOVE_DECELERATION
    elif current.length_squared() > 0.0001 and current.dot(desired) < 0.0:
        rate = MOVE_TURN_ACCELERATION
    var next := current.move_toward(desired, rate * maxf(delta, 0.0))
    return Vector3(next.x, 0.0, next.y)

func _movement_lean_target() -> Vector2:
    if move_speed <= 0.001 or velocity.length_squared() <= 0.0025:
        return Vector2.ZERO
    var local_velocity := global_transform.basis.inverse() * Vector3(velocity.x, 0.0, velocity.z)
    var strafe := clampf(local_velocity.x / move_speed, -1.0, 1.0)
    var forward := clampf(-local_velocity.z / move_speed, -1.0, 1.0)
    return Vector2(
        deg_to_rad(forward * MOVE_LEAN_PITCH_DEGREES),
        deg_to_rad(-strafe * MOVE_LEAN_ROLL_DEGREES)
    )

func _update_movement_lean(delta: float) -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual == null:
        return
    var lean := _movement_lean_target()
    var blend := 1.0 - exp(-maxf(delta, 0.0) * 12.0)
    visual.rotation.x = lerp_angle(visual.rotation.x, lean.x, blend)
    visual.rotation.z = lerp_angle(visual.rotation.z, lean.y, blend)

func _reset_movement_lean() -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual != null:
        visual.rotation.x = 0.0
        visual.rotation.z = 0.0

func _pressure_target(fallback: DZEnemy) -> DZEnemy:
    if nearest_threat != null:
        if is_instance_valid(nearest_threat) and not nearest_threat.dead:
            return nearest_threat
        nearest_threat = null
    if fallback != null and is_instance_valid(fallback) and not fallback.dead:
        return fallback
    return null

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if enabled:
        if dash_ready_ring != null:
            dash_ready_ring.visible = dash_cooldown <= 0.0
        return
    velocity = Vector3.ZERO
    touch_move = Vector2.ZERO
    dash_time_left = 0.0
    if dash_ready_ring != null:
        dash_ready_ring.visible = false
    if dash_burst != null:
        dash_burst.visible = false
    if dash_streaks != null:
        dash_streaks.visible = false
    set_overdrive(false)
    fire_clock = max(fire_clock, fire_interval)
    current_target = null
    nearest_threat = null
    target_refresh_clock = 0.0
    if authored_anim != null:
        authored_anim.speed_scale = 1.0
    _reset_movement_lean()
    _clear_player_marker_pressure()
    _update_target_lock_marker(null, 0.0)

func _clear_player_marker_pressure() -> void:
    if not player_marker_pressure:
        var idle_locator := get_node_or_null("PlayerPressureLocator") as Node3D
        if idle_locator != null:
            idle_locator.visible = false
        _refresh_player_marker_style()
        return
    player_marker_pressure = false
    _refresh_player_marker_style()

func _refresh_player_marker_style() -> void:
    if player_marker_material == null or player_marker_ring == null:
        return
    if player_marker_pressure:
        player_marker_material.albedo_color = Color(1.0, 0.52, 0.08, 0.92)
        player_marker_material.emission = Color(0.90, 0.20, 0.015)
        player_marker_material.emission_energy_multiplier = 2.65
        player_marker_ring.scale = Vector3(1.10, 1.0, 1.10)
    elif overdrive_active:
        player_marker_material.albedo_color = Color(1.0, 0.82, 0.26, 0.90)
        player_marker_material.emission = Color(0.95, 0.55, 0.08)
        player_marker_material.emission_energy_multiplier = 2.55
        player_marker_ring.scale = Vector3(1.07, 1.0, 1.07)
    else:
        var marker_tint := hero_accent.lerp(Color(1.0, 0.82, 0.32), 0.55) if evolution_active else hero_accent
        player_marker_material.albedo_color = Color(marker_tint.r, marker_tint.g, marker_tint.b, 0.78)
        player_marker_material.emission = Color(marker_tint.r * 0.35, marker_tint.g * 0.35, marker_tint.b * 0.35)
        player_marker_material.emission_energy_multiplier = 2.35 if evolution_active else 2.15
        player_marker_ring.scale = Vector3(1.04, 1.0, 1.04) if evolution_active else Vector3.ONE
    var locator := get_node_or_null("PlayerPressureLocator") as Node3D
    if locator != null:
        locator.visible = player_marker_pressure

func _refresh_evolution_style() -> void:
    var evolved := Color(1.0, 0.82, 0.32)
    weapon_accent_base_emission = 2.75 if evolution_active else (2.35 if weapon_mastery_unlocked else 1.85)
    if weapon_accent_material != null:
        weapon_accent_material.emission_energy_multiplier = weapon_accent_base_emission
    if hero_edge_material != null:
        hero_edge_material.emission_energy_multiplier = 1.95 if evolution_active else 1.35
        if evolution_active:
            hero_edge_material.emission = hero_accent.lerp(evolved, 0.55)
    _refresh_player_marker_style()

func _constrain_to_arena() -> void:
    var clamped_x := clampf(global_position.x, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    var clamped_z := clampf(global_position.z, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    if not is_equal_approx(clamped_x, global_position.x):
        velocity.x = 0.0
    if not is_equal_approx(clamped_z, global_position.z):
        velocity.z = 0.0
    global_position.x = clamped_x
    global_position.z = clamped_z

func _trigger_dash_impact_shock() -> void:
    if dash_shock_damage <= 0.0 and dash_shock_stun <= 0.0:
        return
    for node in get_tree().get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead:
            continue
        var delta_pos := enemy.global_position - global_position
        delta_pos.y = 0.0
        if delta_pos.length_squared() > 2.4 * 2.4:
            continue
        if dash_shock_damage > 0.0:
            enemy.take_damage(dash_shock_damage, false, false, enemy.global_position + Vector3(0.0, 0.70, 0.0))
        if dash_shock_stun > 0.0 and not enemy.dead:
            enemy.apply_shock(dash_shock_stun)

func set_touch_move(value: Vector2) -> void:
    touch_move = value.limit_length(1.0)

func request_dash(input_dir: Vector2 = Vector2.ZERO) -> bool:
    if not combat_enabled or health <= 0.0 or dash_time_left > 0.0 or dash_cooldown > 0.0:
        return false
    var dash_input := input_dir
    if dash_input.length_squared() <= 0.02:
        dash_input = touch_move if touch_move.length_squared() > 0.02 else last_move_input
    var direction := Vector3.ZERO
    if dash_input.length_squared() > 0.02:
        direction = Vector3(dash_input.x, 0.0, dash_input.y).normalized()
    else:
        direction = -global_transform.basis.z
        direction.y = 0.0
        if direction.length_squared() < 0.01:
            direction = Vector3(0.0, 0.0, -1.0)
        direction = direction.normalized()
    dash_direction = direction
    dash_time_left = DASH_DURATION_SECONDS
    dash_cooldown = DASH_COOLDOWN_SECONDS * dash_cooldown_multiplier
    invulnerability = maxf(invulnerability, DASH_INVULNERABILITY_SECONDS)
    _trigger_dash_feedback()
    if authored_anim != null and authored_anim.has_animation("Dash"):
        action_anim_lock = 0.26
        _play_authored("Dash")
    return true

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled

func take_damage(amount: float, source_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    if invulnerability > 0.0 or health <= 0.0:
        return
    var applied := amount * damage_taken_multiplier
    health = maxf(0.0, health - applied)
    invulnerability = 0.18
    last_damage_source = source_position
    health_changed.emit(health, max_health)
    damaged.emit(applied, source_position)
    _trigger_damage_feedback()
    if health <= 0.0 and revive_charges > 0:
        revive_charges -= 1
        health = maxf(1.0, max_health * 0.38)
        invulnerability = 1.25
        hit_reaction_left = 0.0
        health_changed.emit(health, max_health)
        if authored_anim != null and authored_anim.has_animation("Idle_Gun"):
            _play_authored("Idle_Gun")
        second_wind_triggered.emit(global_position)
        return
    if health <= 0.0:
        hit_reaction_left = 0.0
        if authored_anim != null and authored_anim.has_animation("Death"):
            _play_authored("Death")
        died.emit()
    elif authored_anim != null and authored_anim.has_animation("HitReact"):
        hit_reaction_left = 0.12
        _play_authored("HitReact")

func heal(amount: float) -> float:
    if health <= 0.0 or amount <= 0.0:
        return 0.0
    var before := health
    health = minf(max_health, health + amount)
    if health > before:
        health_changed.emit(health, max_health)
    return health - before

func heal_full() -> void:
    health = max_health
    health_changed.emit(health, max_health)

func xp_magnet_radius() -> float:
    return 5.0 * xp_magnet_multiplier

func _tick_regeneration(delta: float) -> void:
    if health_regen_per_second <= 0.0 or health <= 0.0 or health >= max_health:
        return
    regen_accumulator += maxf(delta, 0.0)
    if regen_accumulator < 0.25:
        return
    regen_accumulator -= 0.25
    health = minf(max_health, health + health_regen_per_second * 0.25)
    health_changed.emit(health, max_health)

func can_apply_upgrade(id: String) -> bool:
    if DZUpgradeCatalog.has_upgrade(id):
        if id == "multishot" and weapon_profile == "rail":
            return false
        if DZUpgradeCatalog.is_evolution(id) and not DZUpgradeCatalog.requirements_met(id, upgrade_stacks):
            return false
        return int(upgrade_stacks.get(id, 0)) < int(DZUpgradeCatalog.entry(id)["max_stacks"])
    if id == "multishot" and weapon_profile == "rail":
        return false
    if not id.ends_with("_protocol"):
        return true
    return applied_protocols.is_empty()

func _apply_weapon_profile_data(profile_id: String, data: Dictionary) -> void:
    weapon_profile = profile_id
    if data.has("tint"):
        weapon_tint = data["tint"]
        if weapon_accent_material != null:
            weapon_accent_material.albedo_color = weapon_tint
            weapon_accent_material.emission = weapon_tint

    weapon_damage *= float(data.get("damage_multiplier", 1.0))
    projectile_speed *= float(data.get("projectile_speed_multiplier", 1.0))

    var interval_multiplier := float(data.get("fire_interval_multiplier", 1.0))
    fire_interval *= interval_multiplier
    if data.has("fire_interval_floor"):
        fire_interval = max(float(data["fire_interval_floor"]), fire_interval)
    if data.has("fire_interval_cap"):
        fire_interval = min(float(data["fire_interval_cap"]), fire_interval)

    if data.has("multishot_set"):
        multishot = int(data["multishot_set"])
    elif data.has("multishot_add"):
        multishot = min(
            multishot + int(data["multishot_add"]),
            int(data.get("multishot_cap", 5))
        )

    if data.has("spread_set"):
        spread_degrees = float(data["spread_set"])
    if data.has("spread_min"):
        spread_degrees = max(spread_degrees, float(data["spread_min"]))
    if data.has("spread_max"):
        spread_degrees = min(spread_degrees, float(data["spread_max"]))

func apply_upgrade(id: String) -> void:
    if not can_apply_upgrade(id):
        return
    if DZUpgradeCatalog.has_upgrade(id):
        _apply_catalog_upgrade(id)
        upgrade_stacks[id] = int(upgrade_stacks.get(id, 0)) + 1
        if DZUpgradeCatalog.is_evolution(id):
            evolution_active = true
            evolution_title = String(DZUpgradeCatalog.entry(id).get("title", id))
        _refresh_evolution_style()
        return
    if id.ends_with("_protocol"):
        if applied_protocols.has(id):
            return
        applied_protocols[id] = true
    match id:
        "damage":
            weapon_damage *= 1.25
        "rate":
            fire_interval = max(0.10, fire_interval * 0.82)
        "speed":
            move_speed *= 1.14
        "health":
            max_health += 30.0
            health = min(max_health, health + 30.0)
            health_changed.emit(health, max_health)
        "projectile":
            projectile_speed *= 1.20
        "multishot":
            multishot = min(multishot + 1, 5)
        "berserker":
            weapon_damage *= 1.45
            max_health = max(40.0, max_health * 0.85)
            health = min(health, max_health)
            health_changed.emit(health, max_health)
        "overclock":
            fire_interval = max(0.09, fire_interval * 0.72)
            weapon_damage *= 0.90
        "fortress":
            max_health += 55.0
            health = min(max_health, health + 55.0)
            move_speed *= 0.94
            health_changed.emit(health, max_health)
        "scatter_protocol":
            _apply_weapon_profile_data("scatter", DZWeaponProfiles.profile("scatter"))
        "rail_protocol":
            _apply_weapon_profile_data("rail", DZWeaponProfiles.profile("rail"))
        "inferno_protocol":
            _apply_weapon_profile_data("inferno", DZWeaponProfiles.profile("inferno"))
        "cryo_protocol":
            _apply_weapon_profile_data("cryo", DZWeaponProfiles.profile("cryo"))
        "arc_protocol":
            _apply_weapon_profile_data("arc", DZWeaponProfiles.profile("arc"))

func _apply_catalog_upgrade(id: String) -> void:
    var mods := DZUpgradeCatalog.effective_mods(id, weapon_affinity)
    var health_changed_now := false
    for key in mods:
        var value := float(mods[key])
        match key:
            "damage_mult":
                weapon_damage *= value
            "fire_interval_mult":
                fire_interval = maxf(0.07, fire_interval * value)
            "multishot_add":
                multishot = mini(5, multishot + int(value))
            "pierce_add":
                bonus_pierce += int(value)
            "projectile_speed_mult":
                projectile_speed *= value
            "burn_add":
                burn_ratio += value
            "slow_add":
                slow_ratio = minf(0.6, slow_ratio + value)
            "slow_duration_add":
                slow_duration_bonus += value
            "chain_add":
                bonus_chain_targets += int(value)
            "splash_radius_add":
                splash_radius_bonus += value
            "splash_ratio_add":
                splash_ratio_bonus += value
            "crit_add":
                critical_chance = minf(0.75, critical_chance + value)
            "giant_add":
                giant_slayer_multiplier += value
            "max_health_add":
                max_health += value
                health = minf(max_health, health + value)
                health_changed_now = true
            "move_mult":
                move_speed *= value
            "damage_taken_mult":
                damage_taken_multiplier = maxf(0.55, damage_taken_multiplier * value)
            "regen_per_second_add":
                health_regen_per_second += value
            "xp_gain_mult":
                xp_gain_multiplier *= value
            "xp_magnet_mult":
                xp_magnet_multiplier *= value
            "dash_cooldown_mult":
                dash_cooldown_multiplier = maxf(0.45, dash_cooldown_multiplier * value)
            "heal_on_kill_add":
                heal_on_kill += value
            "medkit_heal_mult":
                medkit_heal_multiplier *= value
            "dash_shock_damage_add":
                dash_shock_damage += value
            "dash_shock_stun_add":
                dash_shock_stun += value
            "revive_charges_add":
                revive_charges += int(value)
    if health_changed_now:
        health_changed.emit(health, max_health)

func configure_loadout(hero_choice: String, weapon_choice: String, hero_level: int, weapon_level: int,
        workshop: Dictionary = {}) -> void:
    var hero := DZLoadoutCatalog.hero(hero_choice)
    var weapon := DZLoadoutCatalog.weapon(weapon_choice)
    hero_id = hero_choice if DZLoadoutCatalog.has_hero(hero_choice) else "rook"
    hero_accent = Color(hero.get("accent", Color(0.18, 0.90, 1.0)))
    overdrive_active = false
    evolution_active = false
    evolution_title = ""
    upgrade_stacks.clear()
    applied_protocols.clear()
    revive_charges = 0
    max_health = float(hero["max_health"]) * (1.0 + 0.08 * float(hero_level))
    var plating_rank := clampi(int(workshop.get("plating", 0)), 0, DZWorkshopCatalog.MAX_RANK)
    max_health += DZWorkshopCatalog.PLATING_HP_PER_RANK * float(plating_rank)
    health = max_health
    move_speed = float(hero["move_speed"])
    weapon_damage = 26.0
    projectile_speed = 19.0
    fire_interval = 0.34
    weapon_damage *= float(hero.get("damage_mult", 1.0))
    fire_interval *= float(hero.get("fire_interval_mult", 1.0))
    multishot = 1
    spread_degrees = 7.0
    weapon_profile = "vanguard"
    bonus_pierce = 0
    bonus_chain_targets = 0
    burn_ratio = 0.0
    slow_ratio = 0.0
    slow_duration_bonus = 0.0
    splash_radius_bonus = 0.0
    giant_slayer_multiplier = 1.0
    dash_cooldown_multiplier = 1.0
    heal_on_kill = 0.0
    medkit_heal_multiplier = 1.0
    dash_shock_damage = 0.0
    dash_shock_stun = 0.0
    hero_mastery_unlocked = false
    hero_mastery_title = ""
    weapon_mastery_unlocked = false
    weapon_mastery_title = ""
    _apply_weapon_profile_data(String(weapon["profile"]), DZWeaponProfiles.profile(String(weapon["profile"])))
    weapon_affinity = String(weapon["affinity"])
    weapon_damage *= 1.0 + 0.08 * float(weapon_level)
    if weapon_level >= DZLoadoutCatalog.MAX_LEVEL:
        weapon_mastery_unlocked = true
        var mastery: Dictionary = weapon.get("mastery", {})
        weapon_mastery_title = String(mastery.get("title", ""))
        var bonus: Dictionary = mastery.get("bonus", {})
        weapon_damage *= float(bonus.get("damage_mult", 1.0))
        projectile_speed *= float(bonus.get("projectile_speed_mult", 1.0))
        multishot = mini(5, multishot + int(bonus.get("multishot_add", 0)))
        bonus_pierce += int(bonus.get("pierce_add", 0))
        bonus_chain_targets += int(bonus.get("chain_add", 0))
        burn_ratio += float(bonus.get("burn_add", 0.0))
        slow_ratio = minf(0.60, slow_ratio + float(bonus.get("slow_add", 0.0)))
        slow_duration_bonus += float(bonus.get("slow_duration_add", 0.0))
        splash_radius_bonus += float(bonus.get("splash_radius_add", 0.0))
    var ballistics_rank := clampi(int(workshop.get("ballistics", 0)), 0, DZWorkshopCatalog.MAX_RANK)
    weapon_damage *= 1.0 + DZWorkshopCatalog.BALLISTICS_DAMAGE_PER_RANK * float(ballistics_rank)
    if hero_level >= DZLoadoutCatalog.MAX_LEVEL and hero.has("mastery"):
        hero_mastery_unlocked = true
        var hero_mastery: Dictionary = hero.get("mastery", {})
        hero_mastery_title = String(hero_mastery.get("title", ""))
        var hero_bonus: Dictionary = hero_mastery.get("bonus", {})
        max_health *= float(hero_bonus.get("max_health_mult", 1.0))
        max_health += float(hero_bonus.get("max_health_add", 0.0))
        health = max_health
        move_speed *= float(hero_bonus.get("move_speed_mult", 1.0))
        fire_interval *= float(hero_bonus.get("fire_interval_mult", 1.0))
        weapon_damage *= float(hero_bonus.get("damage_mult", 1.0))
        projectile_speed *= float(hero_bonus.get("projectile_speed_mult", 1.0))
        dash_cooldown_multiplier *= float(hero_bonus.get("dash_cooldown_mult", 1.0))
        hero_accent = hero_accent.lerp(Color(1.0, 0.84, 0.36), 0.28)
    health_changed.emit(health, max_health)

func _combat_target() -> DZEnemy:
    var max_target_d2 := TARGET_ACQUIRE_RADIUS * TARGET_ACQUIRE_RADIUS
    if current_target != null and (
        not is_instance_valid(current_target)
        or current_target.dead
        or global_position.distance_squared_to(current_target.global_position) > max_target_d2
    ):
        current_target = null
        target_refresh_clock = 0.0
    if nearest_threat != null and (
        not is_instance_valid(nearest_threat)
        or nearest_threat.dead
        or global_position.distance_squared_to(nearest_threat.global_position) > max_target_d2
    ):
        nearest_threat = null
        target_refresh_clock = 0.0

    if target_refresh_clock > 0.0:
        return current_target

    target_refresh_clock = TARGET_REFRESH_INTERVAL
    var nearest := _nearest_enemy()
    nearest_threat = nearest
    if nearest == null:
        current_target = null
        return null
    if current_target == null:
        current_target = nearest
        return current_target
    if nearest == current_target:
        return current_target

    var current_d2 := global_position.distance_squared_to(current_target.global_position)
    var nearest_d2 := global_position.distance_squared_to(nearest.global_position)
    var switch_threshold := current_d2 * TARGET_SWITCH_RATIO * TARGET_SWITCH_RATIO
    if nearest_d2 < switch_threshold:
        current_target = nearest
    return current_target

func _nearest_enemy() -> DZEnemy:
    var best: DZEnemy
    var best_d2 := TARGET_ACQUIRE_RADIUS * TARGET_ACQUIRE_RADIUS
    # Main already rebuilds the enemy spatial index once per physics frame for
    # the swarm and projectiles. Consume it rather than scanning the full
    # 100+ zombie group every 80 ms. Keep a group fallback for standalone
    # scenes/tests without the production query service.
    var candidates: Array
    var scene := get_tree().current_scene
    if scene != null and scene.has_method("query_enemies_near"):
        candidates = scene.query_enemies_near(global_position, TARGET_ACQUIRE_RADIUS)
    else:
        candidates = get_tree().get_nodes_in_group("enemies")
    for node in candidates:
        if node == null or not is_instance_valid(node):
            continue
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead:
            continue
        var d2 := global_position.distance_squared_to(enemy.global_position)
        if d2 <= best_d2:
            best_d2 = d2
            best = enemy
    return best

func _shot_interval() -> float:
    return fire_interval * (OVERDRIVE_FIRE_INTERVAL_MULT if overdrive_active else 1.0)

func _shot_damage() -> float:
    return weapon_damage * (OVERDRIVE_DAMAGE_MULT if overdrive_active else 1.0)

func set_overdrive(enabled: bool) -> void:
    if enabled == overdrive_active:
        return
    overdrive_active = enabled
    if enabled:
        fire_clock = minf(fire_clock, _shot_interval())
    if overdrive_aura != null:
        overdrive_aura.emitting = enabled
    _refresh_player_marker_style()

func _fire_at(enemy: DZEnemy) -> void:
    var base_dir := _predicted_shot_direction(enemy)
    if base_dir.length_squared() < 0.01:
        return
    _play_shot_audio()
    _trigger_muzzle_flash()
    _trigger_rifle_recoil()
    var shot_tint := weapon_tint
    if overdrive_active:
        shot_tint = weapon_tint.lerp(Color(1.0, 0.78, 0.26), 0.62)
    elif evolution_active:
        shot_tint = weapon_tint.lerp(Color(1.0, 0.82, 0.32), 0.35)
    for i in range(multishot):
        var offset := float(i) - float(multishot - 1) * 0.5
        var dir := base_dir.rotated(Vector3.UP, deg_to_rad(offset * spread_degrees))
        var projectile := DZProjectile.new()
        # Use the actual visible muzzle rather than a point inside the torso.
        # Every pellet starts on the same barrel, independent of spread angle.
        projectile.setup(_projectile_muzzle_origin(dir),
            dir, projectile_speed, _shot_damage(), shot_tint, weapon_profile)
        projectile.pierce_remaining += bonus_pierce
        projectile.chain_targets += bonus_chain_targets
        projectile.critical_chance = critical_chance
        projectile.burn_ratio += burn_ratio
        projectile.giant_slayer_multiplier = giant_slayer_multiplier
        if slow_ratio > 0.0:
            projectile.slow_multiplier = minf(projectile.slow_multiplier, 1.0 - slow_ratio)
            projectile.slow_duration = maxf(projectile.slow_duration, 1.6 + slow_duration_bonus)
        if splash_ratio_bonus > 0.0:
            projectile.splash_radius = maxf(projectile.splash_radius, 1.8 + splash_radius_bonus)
            projectile.splash_damage_ratio += splash_ratio_bonus

        var projectile_parent: Node = get_tree().current_scene
        if projectile_parent == null:
            projectile_parent = get_parent()
        if projectile_parent == null:
            projectile.queue_free()
            return
        projectile_parent.add_child(projectile)

func _predicted_shot_direction(enemy: DZEnemy) -> Vector3:
    # Lead strafing/running enemies from the actual barrel position, not the
    # survivor's center. Two cheap flight-time estimates avoid a physics query
    # per shot and preserve the exact close-range, stationary aim direction.
    var offset := enemy.global_position - _projectile_muzzle_origin(Vector3.ZERO)
    offset.y = 0.0
    if offset.length_squared() <= 0.0001:
        return Vector3.ZERO

    var target_velocity := enemy.velocity
    target_velocity.y = 0.0
    # Windups, regeneration and shock root the enemy even if the most recent
    # physics velocity still describes its previous moving frame.
    if enemy.attack_windup > 0.0 or enemy.regeneration_windup > 0.0 or enemy.shock_left > 0.0 or not enemy.combat_enabled:
        target_velocity = Vector3.ZERO

    var shot_speed := maxf(projectile_speed, 0.01)
    var travel_time := minf(offset.length() / shot_speed, AIM_LEAD_MAX_SECONDS)
    travel_time = minf((offset + target_velocity * travel_time).length() / shot_speed, AIM_LEAD_MAX_SECONDS)
    # A charging or sharply turning enemy must not pull the muzzle too far
    # away from its visible body on a small mobile screen.
    var lead := (target_velocity * travel_time).limit_length(AIM_LEAD_MAX_DISTANCE)
    return (offset + lead).normalized()

func _projectile_muzzle_origin(direction: Vector3) -> Vector3:
    # Shared barrel origin for all weapon protocols; the small forward offset
    # places the projectile just outside the transient 3D flash silhouette.
    var muzzle_position := global_transform * muzzle_local
    if muzzle_flash != null and is_instance_valid(muzzle_flash):
        muzzle_position = muzzle_flash.global_position
    return muzzle_position + direction * 0.12

func _build_visual() -> void:
    authored_visual = DZAssetLibrary.survivor_v2(hero_id)
    if authored_visual == null:
        authored_visual = DZAssetLibrary.player()
    # Only use the v2 MPFB mesh when its animation player actually exposes
    # the authored clips; otherwise keep the Quaternius fallback so the
    # survivor never freezes in a T-pose.
    var v2_anim := DZAssetLibrary.animation_player(authored_visual)
    if v2_anim == null or not v2_anim.has_animation("Idle_Gun"):
        var fallback := DZAssetLibrary.player()
        if fallback != null:
            authored_visual.queue_free()
            authored_visual = fallback
    if authored_visual != null:
        authored_visual.name = "Visual"
        authored_visual.scale = Vector3.ONE * 1.02
        add_child(authored_visual)
        authored_anim = DZAssetLibrary.animation_player(authored_visual)
        _setup_animation_tree(authored_anim)
        _play_authored("Idle_Gun")

        for hidden_name in ["Knife", "WoodenBat_Saw"]:
            var hidden := authored_visual.find_child(hidden_name, true, false)
            if hidden is GeometryInstance3D:
                (hidden as GeometryInstance3D).visible = false

        rifle_visual = DZAssetLibrary.weapon(weapon_profile)
        if rifle_visual != null:
            rifle_visual.name = "Rifle"
            rifle_rest_position = Vector3(0.35, 1.0, -0.42)
            rifle_visual.position = rifle_rest_position
            rifle_visual.rotation_degrees = Vector3(-8.0, 0.0, -4.0)
            rifle_rest_rotation = rifle_visual.rotation_degrees
            rifle_visual.scale = Vector3.ONE * 1.08
            add_child(rifle_visual)

        _build_tactical_rig()
        _mount_survivor_armor()
        _build_weapon_kit()
        _build_player_contact_shadow()
        _build_player_marker()
        _build_dash_feedback()
        _build_target_lock_marker()
        _build_muzzle_flash()
        _build_overdrive_aura()
        _build_damage_feedback()
        return

    var visual := Node3D.new()
    visual.name = "Visual"
    add_child(visual)

    var body := MeshInstance3D.new()
    var capsule := CapsuleMesh.new()
    capsule.radius = 0.34
    capsule.height = 1.28
    body.mesh = capsule
    body.position.y = 0.70
    var body_mat := StandardMaterial3D.new()
    body_mat.albedo_color = Color(0.10, 0.20, 0.25)
    body_mat.metallic = 0.72
    body_mat.roughness = 0.30
    body.material_override = body_mat
    visual.add_child(body)

    var visor := MeshInstance3D.new()
    var visor_mesh := BoxMesh.new()
    visor_mesh.size = Vector3(0.44, 0.16, 0.08)
    visor.mesh = visor_mesh
    visor.position = Vector3(0.0, 1.34, -0.30)
    var visor_mat := StandardMaterial3D.new()
    visor_mat.albedo_color = Color(0.05, 0.85, 1.0)
    visor_mat.emission_enabled = true
    visor_mat.emission = Color(0.05, 0.75, 1.0)
    visor_mat.emission_energy_multiplier = 4.0
    visor.material_override = visor_mat
    visual.add_child(visor)

    var gun := MeshInstance3D.new()
    var gun_mesh := BoxMesh.new()
    gun_mesh.size = Vector3(0.15, 0.14, 0.95)
    gun.mesh = gun_mesh
    gun.position = Vector3(0.42, 0.88, -0.38)
    gun.rotation.x = deg_to_rad(-8.0)
    gun.material_override = body_mat
    visual.add_child(gun)
    _build_tactical_rig()
    _mount_survivor_armor()
    _build_player_contact_shadow()
    _build_player_marker()
    _build_dash_feedback()
    _build_target_lock_marker()
    _build_muzzle_flash()
    _build_overdrive_aura()
    _build_damage_feedback()

func _build_tactical_rig() -> void:
    var rig := Node3D.new()
    rig.name = "TacticalRig"
    add_child(rig)

    var armor_material := StandardMaterial3D.new()
    armor_material.albedo_color = Color(0.045, 0.080, 0.105).lerp(hero_accent, 0.22)
    armor_material.metallic = 0.72
    armor_material.roughness = 0.34

    var armor_edge_material := StandardMaterial3D.new()
    armor_edge_material.albedo_color = Color(0.12, 0.20, 0.24).lerp(hero_accent, 0.50)
    armor_edge_material.metallic = 0.82
    armor_edge_material.roughness = 0.26
    armor_edge_material.emission_enabled = true
    armor_edge_material.emission = hero_accent
    armor_edge_material.emission_energy_multiplier = 0.95
    hero_edge_material = armor_edge_material

    armor_main_material = StandardMaterial3D.new()
    DZAssetLibrary._apply_pbr_set(armor_main_material, "asphalt_04", "2k", Color(0.64, 0.74, 0.88).lerp(hero_accent, 0.16), 0.38, 0.34, 0.82)

    weapon_accent_material = StandardMaterial3D.new()
    weapon_accent_material.albedo_color = weapon_tint
    weapon_accent_material.emission_enabled = true
    weapon_accent_material.emission = weapon_tint
    weapon_accent_base_emission = 2.35 if weapon_mastery_unlocked else 1.85
    weapon_accent_material.emission_energy_multiplier = weapon_accent_base_emission
    weapon_accent_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    _build_hero_kit(rig, armor_material, armor_edge_material)

func _build_hero_kit(rig: Node3D, _armor_material: StandardMaterial3D, edge_material: StandardMaterial3D) -> void:
    if rig == null:
        return
    var kit_root := Node3D.new()
    kit_root.name = "HeroKit"
    rig.add_child(kit_root)
    var authored := DZAssetLibrary.hero_kit(hero_id)
    if authored == null:
        return
    authored.name = "HeroKitAsset"
    kit_root.add_child(authored)
    for node in authored.find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            if src != null and String(src.resource_name).to_lower().contains("glow"):
                mesh.set_surface_override_material(surf, edge_material)

func _add_hero_kit_box(parent: Node3D, name_value: String, size: Vector3, position_value: Vector3,
        rotation_degrees_value: Vector3, material: Material) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = name_value
    var mesh := BoxMesh.new()
    mesh.size = size
    part.mesh = mesh
    part.position = position_value
    part.rotation_degrees = rotation_degrees_value
    part.material_override = material
    part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(part)
    return part

func _add_hero_kit_cylinder(parent: Node3D, name_value: String, top_radius: float, bottom_radius: float,
        height: float, position_value: Vector3, rotation_degrees_value: Vector3, material: Material) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = name_value
    var mesh := CylinderMesh.new()
    mesh.top_radius = top_radius
    mesh.bottom_radius = bottom_radius
    mesh.height = height
    mesh.radial_segments = 10
    mesh.rings = 1
    part.mesh = mesh
    part.position = position_value
    part.rotation_degrees = rotation_degrees_value
    part.material_override = material
    part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(part)
    return part

func _mount_survivor_armor() -> void:
    if authored_visual == null or hero_edge_material == null:
        return
    var using_v2 := ResourceLoader.exists(String(DZAssetLibrary.SURVIVOR_V2.get(hero_id, "")))
    var armor: Node3D
    var v2_helmet: Node3D
    if using_v2:
        armor = DZAssetLibrary.survivor_v2_armor(hero_id)
        v2_helmet = DZAssetLibrary.survivor_helmet_v2(hero_id)
    else:
        armor = DZAssetLibrary.survivor_armor(hero_id)
    var roots: Array = []
    if armor != null:
        armor.name = "SurvivorArmor"
        authored_visual.add_child(armor)
        DZAssetLibrary.bind_bone_extras(armor, authored_visual)
        roots.append(armor)
    if v2_helmet != null:
        v2_helmet.name = "SurvivorV2Helmet"
        authored_visual.add_child(v2_helmet)
        DZAssetLibrary.bind_bone_extras(v2_helmet, authored_visual)
        roots.append(v2_helmet)
    for root_armor in roots:
        for node in root_armor.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh == null or mesh.mesh == null:
                continue
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
            for surf in range(mesh.mesh.get_surface_count()):
                var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
                var source_name := String(src.resource_name).to_lower() if src != null else ""
                if source_name.contains("glow"):
                    mesh.set_surface_override_material(surf, hero_edge_material)
                elif source_name.contains("armor_main"):
                    var armor_mat: Material = DZAssetLibrary.hero_armor_material()
                    if armor_mat == null:
                        armor_mat = armor_main_material
                    if armor_mat != null:
                        mesh.set_surface_override_material(surf, armor_mat)
                elif source_name.contains("rubber"):
                    var fabric := DZAssetLibrary.hero_fabric_material()
                    if fabric != null:
                        mesh.set_surface_override_material(surf, fabric)

func _build_weapon_kit() -> void:
    if rifle_visual == null or weapon_accent_material == null:
        return
    weapon_kit = Node3D.new()
    weapon_kit.name = "WeaponKit"
    rifle_visual.add_child(weapon_kit)
    for node in rifle_visual.find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            if src != null and String(src.resource_name).to_lower().contains("glow"):
                mesh.set_surface_override_material(surf, weapon_accent_material)
    var muzzle_socket := rifle_visual.find_child("MuzzleSocket", true, false) as Node3D
    if muzzle_socket != null:
        muzzle_local = rifle_visual.transform * muzzle_socket.position
    else:
        muzzle_local = rifle_visual.transform * Vector3(0.0, 0.10, -0.85)

func _kit_box(parent: Node3D, node_name: String, size: Vector3, at: Vector3, rot: Vector3, material: Material) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := BoxMesh.new()
    mesh.size = size
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _kit_cylinder(parent: Node3D, node_name: String, radius: float, height: float, at: Vector3, rot: Vector3, material: Material, sides := 10) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := CylinderMesh.new()
    mesh.top_radius = radius
    mesh.bottom_radius = radius
    mesh.height = height
    mesh.radial_segments = sides
    mesh.rings = 1
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _kit_ring(parent: Node3D, node_name: String, radius: float, tube: float, at: Vector3, rot: Vector3, material: Material) -> MeshInstance3D:
    var piece := MeshInstance3D.new()
    piece.name = node_name
    var mesh := TorusMesh.new()
    mesh.inner_radius = radius - tube
    mesh.outer_radius = radius + tube
    mesh.rings = 20
    mesh.ring_segments = 6
    piece.mesh = mesh
    piece.position = at
    piece.rotation_degrees = rot
    piece.material_override = material
    piece.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(piece)
    return piece

func _build_vanguard_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_box(parent, "KitVanguardRail", Vector3(0.034, 0.038, 0.40), Vector3(0.33, 1.075, -0.46), Vector3(-8, 0, 0), gunmetal)
    _kit_box(parent, "KitVanguardSight", Vector3(0.050, 0.055, 0.11), Vector3(0.33, 1.13, -0.38), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardBrake", Vector3(0.13, 0.10, 0.12), Vector3(0.33, 0.95, -0.80), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardCell", Vector3(0.055, 0.085, 0.19), Vector3(0.41, 0.89, -0.28), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitVanguardStripe", Vector3(0.018, 0.028, 0.15), Vector3(0.442, 0.89, -0.28), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitVanguardSightDot", Vector3(0.024, 0.024, 0.045), Vector3(0.33, 1.16, -0.43), Vector3.ZERO, weapon_accent_material)

func _build_scatter_kit(parent: Node3D, gunmetal: Material) -> void:
    for side in [-1.0, 1.0]:
        _kit_cylinder(
            parent,
            "KitScatterBarrelL" if side < 0.0 else "KitScatterBarrelR",
            0.055, 0.82, Vector3(0.33 + side * 0.080, 0.965, -0.70), Vector3(90, 0, 0), gunmetal, 12
        )
    _kit_box(parent, "KitScatterRib", Vector3(0.27, 0.058, 0.12), Vector3(0.33, 1.07, -0.52), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitScatterBrace", Vector3(0.34, 0.095, 0.10), Vector3(0.33, 0.965, -1.04), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitScatterBraceLight", Vector3(0.29, 0.026, 0.032), Vector3(0.33, 1.02, -1.04), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitScatterShellPack", Vector3(0.11, 0.14, 0.26), Vector3(0.46, 0.88, -0.22), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitScatterShellLight", Vector3(0.024, 0.035, 0.19), Vector3(0.523, 0.92, -0.22), Vector3.ZERO, weapon_accent_material)

func _build_rail_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_box(parent, "KitRailBarrel", Vector3(0.075, 0.065, 1.35), Vector3(0.33, 1.07, -0.90), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitRailStripe", Vector3(0.026, 0.024, 1.25), Vector3(0.33, 1.108, -0.90), Vector3.ZERO, weapon_accent_material)
    _kit_ring(parent, "KitRailCoilRear", 0.086, 0.018, Vector3(0.33, 1.07, -0.56), Vector3(90, 0, 0), gunmetal)
    _kit_ring(parent, "KitRailCoilMid", 0.086, 0.018, Vector3(0.33, 1.07, -0.96), Vector3(90, 0, 0), weapon_accent_material)
    _kit_ring(parent, "KitRailCoilFront", 0.086, 0.018, Vector3(0.33, 1.07, -1.38), Vector3(90, 0, 0), weapon_accent_material)
    _kit_box(parent, "KitRailCapacitor", Vector3(0.10, 0.13, 0.30), Vector3(0.445, 0.93, -0.28), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitRailCapacitorCore", Vector3(0.050, 0.060, 0.10), Vector3(0.502, 0.975, -0.28), Vector3.ZERO, weapon_accent_material)

func _build_inferno_kit(parent: Node3D, gunmetal: Material) -> void:
    _kit_cylinder(parent, "KitInfernoTank", 0.075, 0.46, Vector3(0.46, 0.93, -0.34), Vector3(90, 0, 0), gunmetal, 12)
    _kit_cylinder(parent, "KitInfernoBandA", 0.083, 0.045, Vector3(0.46, 0.93, -0.48), Vector3(90, 0, 0), weapon_accent_material, 12)
    _kit_cylinder(parent, "KitInfernoBandB", 0.083, 0.045, Vector3(0.46, 0.93, -0.20), Vector3(90, 0, 0), weapon_accent_material, 12)
    _kit_box(parent, "KitInfernoNozzle", Vector3(0.16, 0.12, 0.68), Vector3(0.33, 0.93, -0.80), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitInfernoVentL", Vector3(0.026, 0.045, 0.28), Vector3(0.235, 0.98, -0.84), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitInfernoVentR", Vector3(0.026, 0.045, 0.28), Vector3(0.425, 0.98, -0.84), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitInfernoPilot", Vector3(0.055, 0.07, 0.13), Vector3(0.33, 1.12, -0.34), Vector3.ZERO, weapon_accent_material)

func _build_cryo_kit(parent: Node3D, gunmetal: Material) -> void:
    for side in [-1.0, 1.0]:
        _kit_cylinder(
            parent,
            "KitCryoCoolantL" if side < 0.0 else "KitCryoCoolantR",
            0.070, 0.28, Vector3(0.33 + side * 0.10, 1.03, -0.28), Vector3.ZERO, gunmetal, 12
        )
        _kit_cylinder(
            parent,
            "KitCryoCapL" if side < 0.0 else "KitCryoCapR",
            0.052, 0.050, Vector3(0.33 + side * 0.10, 1.19, -0.28), Vector3.ZERO, weapon_accent_material, 12
        )
    _kit_box(parent, "KitCryoHousing", Vector3(0.11, 0.07, 0.68), Vector3(0.33, 1.04, -0.72), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitCryoStripe", Vector3(0.042, 0.035, 0.60), Vector3(0.33, 1.085, -0.72), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitCryoVent", Vector3(0.21, 0.095, 0.10), Vector3(0.33, 0.95, -1.02), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitCryoVentLight", Vector3(0.17, 0.030, 0.04), Vector3(0.33, 1.01, -1.02), Vector3.ZERO, weapon_accent_material)

func _build_arc_kit(parent: Node3D, gunmetal: Material) -> void:
    for coil in [["KitArcCoilRear", -0.46], ["KitArcCoilMid", -0.70], ["KitArcCoilFront", -0.94]]:
        _kit_ring(parent, String(coil[0]), 0.084, 0.018, Vector3(0.33, 1.02, float(coil[1])), Vector3(90, 0, 0), weapon_accent_material)
    _kit_box(parent, "KitArcSpine", Vector3(0.045, 0.042, 0.78), Vector3(0.33, 1.07, -0.70), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcForkL", Vector3(0.032, 0.042, 0.20), Vector3(0.265, 1.02, -1.06), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcForkR", Vector3(0.032, 0.042, 0.20), Vector3(0.395, 1.02, -1.06), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcCapacitor", Vector3(0.095, 0.125, 0.24), Vector3(0.44, 0.92, -0.20), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcCapacitorLight", Vector3(0.058, 0.045, 0.12), Vector3(0.44, 1.00, -0.20), Vector3.ZERO, weapon_accent_material)
    _kit_box(parent, "KitArcAntenna", Vector3(0.022, 0.24, 0.022), Vector3(0.225, 1.16, -0.26), Vector3.ZERO, gunmetal)
    _kit_box(parent, "KitArcAntennaTip", Vector3(0.036, 0.036, 0.036), Vector3(0.225, 1.29, -0.26), Vector3.ZERO, weapon_accent_material)

func _weapon_feedback_profile() -> Dictionary:
    # Reuse immutable profile data rather than allocating a dictionary on
    # every 3D gunshot; the profile id is selected on upgrade.
    return DZWeaponProfiles.PROFILES.get(weapon_profile, DZWeaponProfiles.PROFILES["vanguard"])

func _trigger_rifle_recoil() -> void:
    _trigger_weapon_accent_pulse()
    if rifle_visual == null or not is_instance_valid(rifle_visual):
        return
    if rifle_recoil_tween != null and rifle_recoil_tween.is_valid():
        rifle_recoil_tween.kill()
    var feedback := _weapon_feedback_profile()
    var kick := float(feedback.get("recoil_kick", 0.085))
    var settle := float(feedback.get("recoil_recover", 0.075))
    rifle_visual.position = rifle_rest_position
    rifle_visual.rotation_degrees = rifle_rest_rotation
    rifle_recoil_tween = create_tween()
    rifle_recoil_tween.set_parallel(true)
    rifle_recoil_tween.tween_property(rifle_visual, "position",
        rifle_rest_position + Vector3(0.0, 0.015, kick), 0.035).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.tween_property(rifle_visual, "rotation_degrees",
        rifle_rest_rotation + Vector3(-kick * 28.0, 0.0, 0.0), 0.035).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.set_parallel(false)
    rifle_recoil_tween.tween_property(rifle_visual, "position", rifle_rest_position,
        settle).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    rifle_recoil_tween.parallel().tween_property(rifle_visual, "rotation_degrees",
        rifle_rest_rotation, settle).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _trigger_weapon_accent_pulse() -> void:
    if weapon_accent_material == null:
        return
    if weapon_accent_tween != null and weapon_accent_tween.is_valid():
        weapon_accent_tween.kill()
    weapon_accent_material.emission_energy_multiplier = 4.6
    weapon_accent_tween = create_tween()
    weapon_accent_tween.tween_property(weapon_accent_material, "emission_energy_multiplier", weapon_accent_base_emission, 0.085).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _build_dash_feedback() -> void:
    var ready_material := StandardMaterial3D.new()
    ready_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.36)
    ready_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    ready_material.emission_enabled = true
    ready_material.emission = hero_accent
    ready_material.emission_energy_multiplier = 0.90
    ready_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_ready_ring = MeshInstance3D.new()
    dash_ready_ring.name = "PlayerDashReadyRing"
    var ready_mesh := TorusMesh.new()
    ready_mesh.inner_radius = 0.665
    ready_mesh.outer_radius = 0.705
    ready_mesh.rings = 40
    ready_mesh.ring_segments = 8
    dash_ready_ring.mesh = ready_mesh
    dash_ready_ring.position.y = 0.050
    dash_ready_ring.material_override = ready_material
    dash_ready_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(dash_ready_ring)

    dash_burst_material = StandardMaterial3D.new()
    dash_burst_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.58)
    dash_burst_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    dash_burst_material.emission_enabled = true
    dash_burst_material.emission = hero_accent
    dash_burst_material.emission_energy_multiplier = 1.9
    dash_burst_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_burst = MeshInstance3D.new()
    dash_burst.name = "PlayerDashBurst"
    var burst_mesh := TorusMesh.new()
    burst_mesh.inner_radius = 0.50
    burst_mesh.outer_radius = 0.58
    burst_mesh.rings = 32
    burst_mesh.ring_segments = 8
    dash_burst.mesh = burst_mesh
    dash_burst.position.y = 0.058
    dash_burst.material_override = dash_burst_material
    dash_burst.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    dash_burst.visible = false
    add_child(dash_burst)

    dash_streak_material = StandardMaterial3D.new()
    var streak_tint: Color = hero_accent.lerp(Color(1.0, 1.0, 1.0), 0.40)
    dash_streak_material.albedo_color = Color(streak_tint.r, streak_tint.g, streak_tint.b, 0.72)
    dash_streak_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    dash_streak_material.emission_enabled = true
    dash_streak_material.emission = streak_tint
    dash_streak_material.emission_energy_multiplier = 1.85
    dash_streak_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    dash_streak_mesh = BoxMesh.new()
    dash_streak_mesh.size = Vector3(0.065, 0.016, 1.15)
    dash_streaks = Node3D.new()
    dash_streaks.name = "PlayerDashStreaks"
    dash_streaks.position = Vector3(0.0, 0.065, 0.0)
    dash_streaks.visible = false
    add_child(dash_streaks)
    for index in range(3):
        var streak := MeshInstance3D.new()
        streak.name = "DashStreak%d" % index
        streak.mesh = dash_streak_mesh
        streak.material_override = dash_streak_material
        streak.position = Vector3((float(index) - 1.0) * 0.38, 0.0, 0.68 + float(index % 2) * 0.24)
        streak.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        dash_streaks.add_child(streak)

func _trigger_dash_feedback() -> void:
    if dash_ready_ring != null:
        dash_ready_ring.visible = false
    if dash_streaks != null:
        var local_dir := global_transform.basis.inverse() * dash_direction
        dash_streaks.rotation.y = atan2(-local_dir.x, -local_dir.z)
        dash_streaks.scale = Vector3(1.0, 1.0, 0.68)
        dash_streaks.visible = true
        if dash_streak_material != null:
            dash_streak_material.albedo_color.a = 0.72
            dash_streak_material.emission_energy_multiplier = 2.2
        var streak_tween := create_tween()
        streak_tween.set_parallel(true)
        streak_tween.set_trans(Tween.TRANS_QUAD)
        streak_tween.set_ease(Tween.EASE_OUT)
        streak_tween.tween_property(dash_streaks, "scale", Vector3(1.20, 1.0, 1.34), 0.20)
        if dash_streak_material != null:
            streak_tween.tween_property(dash_streak_material, "albedo_color:a", 0.0, 0.30)
        streak_tween.chain().tween_callback(func() -> void:
            if dash_streaks != null and is_instance_valid(dash_streaks):
                dash_streaks.visible = false
        )
    if dash_burst == null or dash_burst_material == null:
        return
    dash_burst.visible = true
    dash_burst.scale = Vector3(0.72, 1.0, 0.72)
    dash_burst_material.albedo_color.a = 0.58
    dash_burst_material.emission_energy_multiplier = 1.9
    var tween := create_tween()
    tween.set_parallel(true)
    tween.set_trans(Tween.TRANS_QUAD)
    tween.set_ease(Tween.EASE_OUT)
    tween.tween_property(dash_burst, "scale", Vector3(1.8, 1.0, 1.8), 0.22)
    tween.tween_property(dash_burst_material, "albedo_color:a", 0.0, 0.22)
    tween.tween_property(dash_burst_material, "emission_energy_multiplier", 0.5, 0.22)
    tween.chain().tween_callback(func() -> void:
        if dash_burst != null and is_instance_valid(dash_burst):
            dash_burst.visible = false
    )

func _build_player_contact_shadow() -> void:
    # The survivor needs the same soft grounded 3D silhouette as the enemy
    # horde, rather than hovering above the floor between shadow-map samples.
    # Reuse the existing two-triangle radial plane and one shared shader:
    # no new material, shadow caster, projected light or particles.
    var shadow := MeshInstance3D.new()
    shadow.name = "PlayerContactShadow"
    shadow.mesh = DZEnemy._contact_shadow_mesh(0.54)
    shadow.rotation_degrees.x = -90.0
    shadow.position.y = 0.013
    shadow.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    shadow.material_override = DZEnemy._enemy_contact_shadow_material()
    add_child(shadow)

func _build_player_marker() -> void:
    player_marker_material = StandardMaterial3D.new()
    player_marker_material.albedo_color = Color(hero_accent.r, hero_accent.g, hero_accent.b, 0.78)
    player_marker_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    player_marker_material.emission_enabled = true
    player_marker_material.emission = Color(hero_accent.r * 0.35, hero_accent.g * 0.35, hero_accent.b * 0.35)
    player_marker_material.emission_energy_multiplier = 1.9
    player_marker_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var ring := MeshInstance3D.new()
    ring.name = "PlayerMarkerRing"
    var ring_mesh := TorusMesh.new()
    ring_mesh.inner_radius = 0.53
    ring_mesh.outer_radius = 0.60
    ring_mesh.rings = 40
    ring_mesh.ring_segments = 8
    ring.mesh = ring_mesh
    ring.position.y = 0.045
    ring.material_override = player_marker_material
    add_child(ring)
    player_marker_ring = ring

    var aim_tick := MeshInstance3D.new()
    aim_tick.name = "PlayerAimTick"
    var tick_mesh := BoxMesh.new()
    tick_mesh.size = Vector3(0.10, 0.018, 0.34)
    aim_tick.mesh = tick_mesh
    aim_tick.position = Vector3(0.0, 0.055, -0.73)
    aim_tick.material_override = player_marker_material
    add_child(aim_tick)

    var locator := Node3D.new()
    locator.name = "PlayerPressureLocator"
    locator.position = Vector3(0.0, 1.88, 0.0)
    locator.visible = false
    add_child(locator)
    for side in [-1.0, 1.0]:
        var chevron := MeshInstance3D.new()
        chevron.name = "PlayerPressureChevron_%s" % ("L" if side < 0.0 else "R")
        var chevron_mesh := BoxMesh.new()
        chevron_mesh.size = Vector3(0.24, 0.045, 0.055)
        chevron.mesh = chevron_mesh
        chevron.position = Vector3(side * 0.11, 0.0, 0.0)
        chevron.rotation.z = deg_to_rad(side * 32.0)
        chevron.material_override = player_marker_material
        locator.add_child(chevron)

func _build_target_lock_marker() -> void:
    # Four independent, carefully spaced corner arcs create a calm world-space
    # aim confirmation. One indexed-looking surface, one small shader-free
    # material, no light, no particles and no directional shadow contribution.
    var vertices := PackedVector3Array()
    const ARC_STEPS := 8
    var ring_radius := 0.54
    var ring_width := 0.035
    for quadrant in range(4):
        var center_angle := float(quadrant) * PI * 0.5 + PI * 0.25
        for step in range(ARC_STEPS):
            var start_angle := center_angle - deg_to_rad(24.0) + deg_to_rad(48.0) * float(step) / float(ARC_STEPS)
            var end_angle := center_angle - deg_to_rad(24.0) + deg_to_rad(48.0) * float(step + 1) / float(ARC_STEPS)
            var inner_start := Vector3(cos(start_angle), sin(start_angle), 0.0) * (ring_radius - ring_width)
            var outer_start := Vector3(cos(start_angle), sin(start_angle), 0.0) * ring_radius
            var inner_end := Vector3(cos(end_angle), sin(end_angle), 0.0) * (ring_radius - ring_width)
            var outer_end := Vector3(cos(end_angle), sin(end_angle), 0.0) * ring_radius
            vertices.append_array(PackedVector3Array([
                inner_start, outer_start, outer_end,
                inner_start, outer_end, inner_end,
            ]))
    var arrays := []
    arrays.resize(Mesh.ARRAY_MAX)
    arrays[Mesh.ARRAY_VERTEX] = vertices
    var reticle_mesh := ArrayMesh.new()
    reticle_mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)

    var material := StandardMaterial3D.new()
    material.albedo_color = Color(0.12, 0.72, 0.94, 0.52)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    material.cull_mode = BaseMaterial3D.CULL_DISABLED
    material.emission_enabled = true
    material.emission = Color(0.06, 0.34, 0.46)
    material.emission_energy_multiplier = 0.82

    target_lock_marker = MeshInstance3D.new()
    target_lock_marker.name = "TargetLockReticle"
    target_lock_marker.mesh = reticle_mesh
    target_lock_marker.material_override = material
    target_lock_marker.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    target_lock_marker.top_level = true
    target_lock_marker.rotation_degrees.x = -90.0
    target_lock_marker.visible = false
    add_child(target_lock_marker)

func _update_target_lock_marker(target: DZEnemy, delta: float) -> void:
    if target_lock_marker == null:
        return
    if target == null or not is_instance_valid(target) or target.dead:
        target_lock_marker.visible = false
        target_lock_enemy = null
        return
    var at := target.global_position
    at.y = 0.070
    # Switching to a new enemy must be instantaneous. Smoothing is only used
    # for motion of the same target, avoiding an inaccurate aim cue.
    if target_lock_enemy != target or not target_lock_marker.visible:
        target_lock_marker.global_position = at
    else:
        var follow_alpha := 1.0 - exp(-maxf(delta, 0.0) * 24.0)
        target_lock_marker.global_position = target_lock_marker.global_position.lerp(at, follow_alpha)
    target_lock_enemy = target
    target_lock_marker.visible = true
    var radius_scale := 1.85 if target.kind == "boss" else (1.32 if target.kind in ["elite", "brute"] else 1.0)
    target_lock_marker.scale = Vector3.ONE * radius_scale

func _update_player_marker_pressure(target: DZEnemy) -> void:
    if player_marker_ring == null or player_marker_material == null:
        return
    var pressured := target != null and global_position.distance_squared_to(target.global_position) <= 8.41
    if pressured == player_marker_pressure:
        return
    player_marker_pressure = pressured
    _refresh_player_marker_style()

func _build_muzzle_flash() -> void:
    muzzle_flash = MeshInstance3D.new()
    muzzle_flash.name = "MuzzleFlash"
    var flash_mesh := SphereMesh.new()
    flash_mesh.radius = 0.105
    flash_mesh.height = 0.21
    muzzle_flash.mesh = flash_mesh
    muzzle_flash.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    muzzle_flash.position = muzzle_local
    muzzle_flash.scale = Vector3(1.0, 0.70, 1.55)
    muzzle_flash.visible = false

    muzzle_flash_material = StandardMaterial3D.new()
    muzzle_flash_material.albedo_color = Color(1.0, 0.74, 0.18)
    muzzle_flash_material.emission_enabled = true
    muzzle_flash_material.emission = Color(1.0, 0.42, 0.035)
    muzzle_flash_material.emission_energy_multiplier = 5.6
    muzzle_flash_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    muzzle_flash.material_override = muzzle_flash_material
    # One low-poly tapered mesh, instanced three times, turns the original
    # glowing orb into a directional weapon flash visible from the combat
    # camera. All three spikes share the core material and accessibility pulse.
    var spike_mesh := CylinderMesh.new()
    spike_mesh.top_radius = 0.004
    spike_mesh.bottom_radius = 0.070
    spike_mesh.height = 0.44
    spike_mesh.radial_segments = 6
    spike_mesh.rings = 1
    for wing_index in [-1, 0, 1]:
        var spike := MeshInstance3D.new()
        spike.name = "MuzzleFlashSpear" if wing_index == 0 else (
            "MuzzleFlashWingL" if wing_index < 0 else "MuzzleFlashWingR"
        )
        spike.mesh = spike_mesh
        spike.position = Vector3(float(wing_index) * 0.075, 0.0, -0.24)
        spike.rotation_degrees = Vector3(-90.0, float(wing_index) * 24.0, 0.0)
        if wing_index != 0:
            spike.scale = Vector3(0.72, 0.72, 0.72)
        spike.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        spike.material_override = muzzle_flash_material
        muzzle_flash.add_child(spike)
    add_child(muzzle_flash)

func _build_overdrive_aura() -> void:
    if overdrive_aura != null:
        return
    overdrive_aura = GPUParticles3D.new()
    overdrive_aura.name = "OverdriveAura"
    overdrive_aura.amount = 14
    overdrive_aura.lifetime = 0.55
    overdrive_aura.randomness = 0.6
    overdrive_aura.local_coords = false
    overdrive_aura.position = Vector3(0.0, 0.22, 0.0)
    overdrive_aura.visibility_aabb = AABB(Vector3(-1.0, -0.5, -1.0), Vector3(2.0, 2.2, 2.0))
    overdrive_aura.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    overdrive_aura.emitting = overdrive_active
    var process := ParticleProcessMaterial.new()
    process.direction = Vector3(0.0, 1.0, 0.0)
    process.spread = 24.0
    process.initial_velocity_min = 0.65
    process.initial_velocity_max = 1.55
    process.gravity = Vector3(0.0, 0.55, 0.0)
    process.scale_min = 0.45
    process.scale_max = 1.0
    process.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_SPHERE
    process.emission_sphere_radius = 0.34
    process.color = Color(1.0, 0.72, 0.24, 0.72)
    overdrive_aura.process_material = process
    var mesh := QuadMesh.new()
    mesh.size = Vector2(0.055, 0.13)
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color(1.0, 0.70, 0.22, 0.78)
    mat.emission_enabled = true
    mat.emission = Color(1.0, 0.58, 0.16)
    mat.emission_energy_multiplier = 2.6
    mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    mat.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    mesh.material = mat
    overdrive_aura.draw_pass_1 = mesh
    add_child(overdrive_aura)

func _trigger_muzzle_flash() -> void:
    if muzzle_flash == null or not is_instance_valid(muzzle_flash):
        return
    if muzzle_flash_tween != null and muzzle_flash_tween.is_valid():
        muzzle_flash_tween.kill()
    var feedback := _weapon_feedback_profile()
    # Protocol identity must be visible at the barrel, not only on HUD icons
    # and projectiles. Keep the accessibility flash ceiling independent of
    # the profile's authored burst size.
    var flash_size := float(feedback.get("muzzle_size", 1.0))
    if reduced_flashes:
        flash_size = minf(flash_size, 1.0)
    muzzle_flash.visible = true
    muzzle_flash.scale = (Vector3(0.42, 0.30, 0.58) if reduced_flashes else Vector3(0.58, 0.42, 0.82)) * flash_size
    if muzzle_flash_material != null:
        var flash_color: Color = feedback.get("muzzle_color", Color(1.0, 0.74, 0.18))
        muzzle_flash_material.albedo_color = flash_color
        muzzle_flash_material.emission = flash_color
        muzzle_flash_material.emission_energy_multiplier = 2.2 if reduced_flashes else 6.2
    var flash_duration := 0.032 if reduced_flashes else float(feedback.get("flash_duration", 0.055))
    var target_scale := (Vector3(0.72, 0.48, 1.02) if reduced_flashes else Vector3(1.22, 0.76, 1.72)) * flash_size
    muzzle_flash_tween = create_tween()
    muzzle_flash_tween.set_parallel(true)
    muzzle_flash_tween.tween_property(muzzle_flash, "scale", target_scale, flash_duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if muzzle_flash_material != null:
        muzzle_flash_tween.tween_property(muzzle_flash_material, "emission_energy_multiplier", 0.7 if reduced_flashes else 1.0, flash_duration)
    muzzle_flash_tween.chain().tween_callback(func() -> void:
        if muzzle_flash != null and is_instance_valid(muzzle_flash):
            muzzle_flash.visible = false
    )

func _build_damage_feedback() -> void:
    damage_pulse = MeshInstance3D.new()
    damage_pulse.name = "DamagePulse"
    var pulse_mesh := TorusMesh.new()
    pulse_mesh.inner_radius = 0.68
    pulse_mesh.outer_radius = 0.82
    pulse_mesh.rings = 40
    pulse_mesh.ring_segments = 8
    damage_pulse.mesh = pulse_mesh
    damage_pulse.position.y = 0.055
    damage_pulse.visible = false

    damage_pulse_material = StandardMaterial3D.new()
    damage_pulse_material.albedo_color = Color(1.0, 0.08, 0.035, 0.52)
    damage_pulse_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    damage_pulse_material.emission_enabled = true
    damage_pulse_material.emission = Color(1.0, 0.035, 0.01)
    damage_pulse_material.emission_energy_multiplier = 4.2
    damage_pulse_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    damage_pulse.material_override = damage_pulse_material
    add_child(damage_pulse)

func _trigger_damage_feedback() -> void:
    if damage_pulse != null and is_instance_valid(damage_pulse):
        damage_pulse.visible = true
        damage_pulse.scale = Vector3(0.76, 1.0, 0.76)
        if damage_pulse_material != null:
            damage_pulse_material.albedo_color.a = 0.52
            damage_pulse_material.emission_energy_multiplier = 4.2
        var pulse_tween: Tween = create_tween()
        pulse_tween.set_parallel(true)
        pulse_tween.set_trans(Tween.TRANS_QUAD)
        pulse_tween.set_ease(Tween.EASE_OUT)
        pulse_tween.tween_property(damage_pulse, "scale", Vector3(1.56, 1.0, 1.56), 0.16)
        if damage_pulse_material != null:
            pulse_tween.tween_property(damage_pulse_material, "albedo_color:a", 0.0, 0.16)
            pulse_tween.tween_property(damage_pulse_material, "emission_energy_multiplier", 0.8, 0.16)
        pulse_tween.chain().tween_callback(func() -> void:
            if damage_pulse != null and is_instance_valid(damage_pulse):
                damage_pulse.visible = false
        )

    var visual := get_node_or_null("Visual") as Node3D
    if visual != null:
        var base_scale: Vector3 = visual.scale
        var recoil_tween: Tween = create_tween()
        recoil_tween.tween_property(visual, "scale", base_scale * Vector3(1.08, 0.94, 1.08), 0.035)
        recoil_tween.tween_property(visual, "scale", base_scale, 0.085)

func _update_authored_animation() -> void:
    if authored_anim == null or action_anim_lock > 0.0:
        return
    var planar_speed := Vector2(velocity.x, velocity.z).length()
    if planar_speed <= 0.28:
        _play_authored("Idle_Gun")
        authored_anim.speed_scale = 1.0
        return

    # Match the authored run cycle to the actual acceleration, slowdown and
    # upgraded movement speed. Retiming is isolated from recoil/hit/death clips.
    _play_authored("Run_Gun")
    var fraction := clampf(planar_speed / maxf(move_speed, 0.01), 0.0, 1.0)
    var desired_rate := lerpf(0.70, 1.12, fraction)
    authored_anim.speed_scale = move_toward(authored_anim.speed_scale, desired_rate, 0.18)

func _setup_animation_tree(anim_player: AnimationPlayer) -> void:
    if anim_player == null:
        return
    var sm := AnimationNodeStateMachine.new()
    var present := 0
    for clip in ["Idle_Gun", "Run_Gun", "HitReact", "Death", "Dash", "Victory"]:
        if not anim_player.has_animation(clip):
            continue
        var node := AnimationNodeAnimation.new()
        node.animation = clip
        sm.add_node(clip, node)
        present += 1
    if present < 2:
        return
    for pair in [["Idle_Gun", "Run_Gun"], ["Run_Gun", "Idle_Gun"],
                 ["Idle_Gun", "HitReact"], ["Run_Gun", "HitReact"],
                 ["HitReact", "Idle_Gun"], ["Idle_Gun", "Death"], ["Run_Gun", "Death"],
                 ["Idle_Gun", "Dash"], ["Run_Gun", "Dash"], ["Dash", "Run_Gun"], ["Dash", "Idle_Gun"],
                 ["Idle_Gun", "Victory"], ["Run_Gun", "Victory"], ["Victory", "Idle_Gun"]]:
        if anim_player.has_animation(pair[0]) and anim_player.has_animation(pair[1]):
            var tr := AnimationNodeStateMachineTransition.new()
            tr.xfade_time = 0.14
            tr.switch_mode = AnimationNodeStateMachineTransition.SWITCH_MODE_IMMEDIATE
            sm.add_transition(pair[0], pair[1], tr)
    anim_tree = AnimationTree.new()
    anim_tree.name = "AnimTree"
    add_child(anim_tree)
    anim_tree.anim_player = anim_tree.get_path_to(anim_player)
    anim_tree.tree_root = sm
    anim_tree.active = true
    anim_playback = anim_tree.get("parameters/playback") as AnimationNodeStateMachinePlayback

func _play_authored(name: String) -> void:
    if authored_anim == null or not authored_anim.has_animation(name):
        return
    if name not in ["Run_Gun", "Dash"]:
        authored_anim.speed_scale = 1.0
    if current_anim == name:
        return
    current_anim = name
    if anim_playback != null and ["Idle_Gun", "Run_Gun", "HitReact", "Death", "Dash", "Victory"].has(name):
        anim_playback.travel(name)
        return
    authored_anim.play(name, 0.12)

func play_victory_animation() -> void:
    if authored_anim != null and authored_anim.has_animation("Victory"):
        action_anim_lock = 2.4
        _play_authored("Victory")

func _build_audio() -> void:
    DZAudioMix.ensure_buses()
    shot_audio_voices.clear()
    for voice_index in range(3):
        var voice := AudioStreamPlayer3D.new()
        voice.name = "ShotAudio" if voice_index == 0 else "ShotAudio_%d" % voice_index
        voice.max_distance = 28.0
        voice.unit_size = 5.0
        voice.volume_db = -12.5
        voice.bus = "SFX"
        add_child(voice)
        shot_audio_voices.append(voice)
    shot_audio = shot_audio_voices[0]

func _play_shot_audio() -> void:
    if shot_audio_voices.is_empty():
        return
    if not shot_streams.has(weapon_profile):
        shot_streams[weapon_profile] = DZCombatAudio.shot_stream(weapon_profile)
    var voice := shot_audio_voices[shot_voice_index % shot_audio_voices.size()]
    shot_voice_index = (shot_voice_index + 1) % shot_audio_voices.size()
    voice.stream = shot_streams[weapon_profile]
    voice.pitch_scale = randf_range(0.965, 1.035)
    voice.play()
