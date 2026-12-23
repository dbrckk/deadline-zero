class_name DZEnemy
extends CharacterBody3D

signal died(xp_value: int, at: Vector3)
signal impact(at: Vector3, critical: bool, killed: bool, boss: bool)
signal health_changed(current: float, maximum: float)
signal boss_phase_changed(phase: int, at: Vector3)

var target: Node3D
var kind := "shambler"
var variant := ""
var elite_affix := ""
var max_health := 60.0
var health := 60.0
var move_speed := 2.1
var contact_damage := 8.0
var xp_value := 2
var dead := false
var attack_cooldown := 0.0
var authored_visual: Node3D
var authored_anim: AnimationPlayer
# Imported GLTF mesh references cached once per zombie, never searched every
# tween frame during rapid gun hits or the opaque death dissolve.
var authored_skin_meshes: Array[MeshInstance3D] = []
# One reusable neighbor buffer per living zombie; queried every physics tick.
var separation_candidates: Array = []
var current_anim := ""
var attack_windup := 0.0
var attack_target_position := Vector3.ZERO
var elite_burst_clock := 2.4
var boss_slam_clock := 3.6
var boss_phase := 1
var boss_presence_clock := 0.0
var enemy_armor_root: Node3D
var bounty_target := false
const BOSS_ARENA_HALF_EXTENT := 34.0
var enemy_armor_pieces: Array[MeshInstance3D] = []
var boss_aura_root: Node3D
var boss_aura_inner: MeshInstance3D
var boss_aura_outer: MeshInstance3D
var boss_aura_inner_material: StandardMaterial3D
var boss_aura_outer_material: StandardMaterial3D
var telegraph_visual: Node3D
var telegraph_material: StandardMaterial3D
var slow_multiplier := 1.0
var slow_left := 0.0
var burn_dps := 0.0
var burn_left := 0.0
var burn_tick_accumulator := 0.0
var shock_left := 0.0
var special_clock := 1.8
var recovery_left := 0.0
var regeneration_clock := 1.0
var regeneration_windup := 0.0
var regeneration_visual: Node3D
var regeneration_material: StandardMaterial3D
var pending_special := ""
var spawn_secondary_fx := true
var combat_enabled := true
var charge_active := false
var charge_direction := Vector3.ZERO
var charge_left := 0.0
var charge_hit := false
var hit_flash_visual: MeshInstance3D
var hit_flash_material: StandardMaterial3D
var hit_reaction_tween: Tween
var spawn_reveal_tween: Tween
var visual_rest_scale := Vector3.ONE
var visual_rest_position := Vector3.ZERO
static var _shared_contact_shadow_material: ShaderMaterial
static var _contact_shadow_mesh_cache := {}
static var _signature_material_cache := {}
static var _signature_mesh_cache := {}
static var _shared_brute_armor_material: StandardMaterial3D
static var _telegraph_ring_mesh_cache := {}
static var _telegraph_tick_mesh_cache := {}
static var _shared_aim_lane_material: ShaderMaterial
static var _hit_flash_mesh_cache := {}
static var _shared_regeneration_pulse_mesh: CylinderMesh

const MAX_DAMAGE_NUMBERS := 18
const BRUTE_SLAM_WINDUP := 0.74
const BRUTE_SLAM_COOLDOWN := 4.2
const BRUTE_SLAM_RADIUS := 1.52
const BRUTE_SLAM_RECOVERY := 0.95
const ARENA_HALF_EXTENT := 34.0
# Conservative horizontal shootable footprint of the biggest imported 3D actor.
# The broad-phase queries this upper bound; smaller actors retain tight hit areas.
const MAX_PROJECTILE_HIT_RADIUS := 0.82

func configure(enemy_kind: String, difficulty: float, chase_target: Node3D, variant_id := "", threat_level := 0, affix_id := "") -> void:
    kind = enemy_kind
    variant = variant_id
    elite_affix = affix_id if kind == "elite" else ""
    target = chase_target
    match kind:
        "boss":
            max_health = 1450.0 * difficulty
            move_speed = 1.38
            contact_damage = 24.0
            xp_value = 35
        "runner":
            max_health = 42.0 * difficulty
            move_speed = 3.7
            contact_damage = 6.0
            xp_value = 2
        "brute":
            max_health = 150.0 * difficulty
            move_speed = 1.45
            contact_damage = 15.0
            xp_value = 5
        "elite":
            max_health = 300.0 * difficulty
            move_speed = 2.0
            contact_damage = 18.0
            xp_value = 8
        "charger":
            max_health = 105.0 * difficulty
            move_speed = 2.35
            contact_damage = 13.0
            xp_value = 4
        "harrier":
            max_health = 74.0 * difficulty
            move_speed = 2.75
            contact_damage = 9.0
            xp_value = 4
        "regenerator":
            max_health = 128.0 * difficulty
            move_speed = 1.72
            contact_damage = 10.0
            xp_value = 5
        _:
            max_health = 68.0 * difficulty
            move_speed = 2.15
            contact_damage = 8.0
            xp_value = 2
    _apply_boss_variant_modifiers()
    _apply_elite_affix()
    contact_damage *= 1.0 + 0.14 * float(maxi(threat_level, 0))
    health = max_health
    health_changed.emit(health, max_health)

func _apply_elite_affix() -> void:
    if kind != "elite" or elite_affix.is_empty():
        return
    var data := DZEliteAffixCatalog.affix(elite_affix)
    if data.is_empty():
        return
    move_speed *= float(data.get("speed", 1.0))
    contact_damage *= float(data.get("damage", 1.0))

func _apply_boss_variant_modifiers() -> void:
    if kind != "boss":
        return
    match variant:
        "cinder_foundry":
            move_speed *= 0.94
            contact_damage *= 1.16
        "reactor_core":
            move_speed *= 1.10
            contact_damage *= 0.94
        "drowned_relay":
            move_speed *= 1.08
            contact_damage *= 0.94

func _ready() -> void:
    add_to_group("enemies")
    _build_visual()
    _cache_authored_skin_meshes()
    # Capture each imported archetype's immutable silhouette transform before
    # spawn reveals and hit reactions begin moving its visual root.
    if authored_visual != null:
        visual_rest_scale = authored_visual.scale
        visual_rest_position = authored_visual.position
    else:
        var fallback_visual := get_node_or_null("Visual") as Node3D
        if fallback_visual != null:
            visual_rest_scale = fallback_visual.scale
            visual_rest_position = fallback_visual.position
    _build_contact_shadow()
    _build_hit_flash()
    _apply_mobile_shadow_budget()
    _play_spawn_reveal()
    if kind in ["boss", "elite", "brute"]:
        _play_cue("enemy_growl", -9.5)

func _cache_authored_skin_meshes() -> void:
    authored_skin_meshes.clear()
    if authored_visual == null:
        return
    if authored_visual is MeshInstance3D:
        authored_skin_meshes.append(authored_visual as MeshInstance3D)
    for node in authored_visual.find_children("*", "MeshInstance3D", true, false):
        authored_skin_meshes.append(node as MeshInstance3D)

func _set_hit_skin_flash(value: float) -> void:
    var intensity := clampf(value, 0.0, 1.30)
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("hit_skin_flash", intensity)

func _set_hit_skin_contact(at: Vector3) -> void:
    # Set one instance uniform per imported textured GLTF mesh; no resource
    # duplication, extra lights or geometry during dense multi-shot combat.
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("hit_world_position", at)

func _apply_mobile_shadow_budget() -> void:
    # The arena has one real directional shadow map; a swarm of 100+ animated
    # characters should not render all of its geometry into that map.
    # Every enemy retains its already-authored planar contact shadow, while the
    # boss and elite bodies keep their imported dynamic shadow settings.
    # Emissive silhouettes and transient hit geometry never cast shadows.
    var keep_body_shadows := kind == "boss" or kind == "elite"
    for node in find_children("*", "MeshInstance3D", true, false):
        var mesh := node as MeshInstance3D
        if mesh == null:
            continue
        var is_body := authored_visual != null and (
            mesh == authored_visual or authored_visual.is_ancestor_of(mesh)
        )
        if not (keep_body_shadows and is_body):
            mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF

func _physics_process(delta: float) -> void:
    if not combat_enabled:
        velocity = Vector3.ZERO
        return
    _process_status_effects(delta)
    var shock_was_active := shock_left > 0.0
    shock_left = maxf(0.0, shock_left - maxf(delta, 0.0))
    if dead or target == null or not is_instance_valid(target):
        return
    # Freeze the entire final shocked frame, even if the timer crosses zero
    # within this physics step. The next frame resumes from the correct pose.
    if shock_was_active:
        velocity = Vector3.ZERO
        if authored_anim != null:
            authored_anim.speed_scale = 0.0
        return
    _update_enemy_armor_lod()
    if kind == "boss":
        _update_boss_phase()
        _update_boss_presence(delta)
    attack_cooldown = max(0.0, attack_cooldown - delta)
    elite_burst_clock = max(0.0, elite_burst_clock - delta)
    boss_slam_clock = max(0.0, boss_slam_clock - delta)
    special_clock = max(0.0, special_clock - delta)
    regeneration_clock = max(0.0, regeneration_clock - delta)
    recovery_left = maxf(0.0, recovery_left - maxf(delta, 0.0))
    slow_left = max(0.0, slow_left - delta)
    if slow_left <= 0.0:
        slow_multiplier = 1.0
    if charge_active:
        _process_charge(delta)
        return
    if regeneration_windup > 0.0:
        _process_regeneration(delta)
        return
    if recovery_left > 0.0:
        velocity = Vector3.ZERO
        return
    var delta_pos := target.global_position - global_position
    delta_pos.y = 0.0
    var distance := delta_pos.length()

    if kind == "regenerator" and regeneration_clock <= 0.0 and health < max_health:
        _begin_regeneration()
        regeneration_clock = 1.0
        return

    if attack_windup > 0.0:
        velocity = Vector3.ZERO
        attack_windup = max(0.0, attack_windup - delta)
        if attack_windup <= 0.0:
            _resolve_telegraphed_attack()
        return

    if kind == "charger" and special_clock <= 0.0 and distance > 2.2 and distance < 7.2:
        pending_special = "charge"
        _begin_telegraphed_attack(0.52, target.global_position)
        special_clock = 3.4
        return

    if kind == "harrier" and special_clock <= 0.0 and distance >= 3.5 and distance <= 8.5:
        pending_special = "harrier_shot"
        _begin_telegraphed_attack(0.42, target.global_position)
        special_clock = 2.6
        return

    if kind == "elite" and elite_burst_clock <= 0.0 and distance < 5.2:
        _begin_telegraphed_attack(0.46, target.global_position)
        elite_burst_clock = 3.0
        return
    if kind == "brute" and special_clock <= 0.0 and distance < 3.2:
        pending_special = "brute_slam"
        _begin_telegraphed_attack(BRUTE_SLAM_WINDUP, target.global_position)
        special_clock = BRUTE_SLAM_COOLDOWN
        _play_cue("enemy_growl", -6.0)
        return
    if kind == "boss" and boss_slam_clock <= 0.0 and distance < 4.6:
        _begin_telegraphed_attack(_boss_slam_windup(), target.global_position)
        _play_cue("boss_slam", -2.0)
        boss_slam_clock = _boss_slam_cooldown()
        return

    if distance > 0.05:
        var movement_direction: Vector3 = delta_pos.normalized()
        var movement_speed_scale := 1.0
        if kind == "harrier":
            if distance < 4.4:
                movement_direction = -movement_direction
            elif distance <= 6.6:
                movement_direction = Vector3(-movement_direction.z, 0.0, movement_direction.x)

        # Local separation keeps the swarm readable and prevents every body from collapsing
        # onto the same target point. Main.gd serves this from its spatial hash in production.
        var separation_radius := 2.05 if kind in ["boss", "brute", "charger"] else 1.62
        var separation := separation_vector(_nearby_enemies_for_separation(separation_radius), separation_radius)
        if separation.length_squared() > 0.001:
            var separation_weight := 0.88 if kind == "boss" else (1.62 if kind == "harrier" else 1.56)
            movement_direction = (movement_direction + separation * separation_weight).normalized()

        # Maintain a visible melee envelope around the survivor instead of letting bodies
        # occupy the same screen-space footprint. Enemies can still attack from this envelope.
        if kind != "harrier":
            var standoff := _melee_standoff_distance()
            var outward := global_position - target.global_position
            outward.y = 0.0
            if outward.length_squared() > 0.001:
                var radial := outward.normalized()
                var tangent := Vector3(-radial.z, 0.0, radial.x)
                if int(get_instance_id()) % 2 == 0:
                    tangent = -tangent

                if distance < standoff:
                    var penetration := clampf((standoff - distance) / maxf(standoff, 0.01), 0.0, 1.0)
                    movement_direction = (
                        radial * (1.42 + penetration * 1.05)
                        + tangent * 0.58
                        + separation * 0.72
                    ).normalized()
                    movement_speed_scale = lerpf(0.44, 0.90, penetration)
                elif distance < standoff + 0.62:
                    var settle := 1.0 - clampf((distance - standoff) / 0.62, 0.0, 1.0)
                    movement_direction = (movement_direction + tangent * settle * 0.24 + separation * settle * 0.32).normalized()
                    movement_speed_scale = lerpf(0.70, 1.0, 1.0 - settle)

        velocity = movement_direction * move_speed * slow_multiplier * movement_speed_scale
        move_and_slide()
        _constrain_to_arena()
        _update_locomotion_facing(delta)
    _update_authored_animation(distance)
    if distance < _contact_attack_range() and attack_cooldown <= 0.0 and target.has_method("take_damage"):
        _strike_target(contact_damage, global_position)
        attack_cooldown = 0.72

func _strike_target(amount: float, source_position: Vector3) -> void:
    if target == null or not is_instance_valid(target) or not target.has_method("take_damage"):
        return
    var damage := amount
    if target is DZPlayer:
        target.take_damage(damage, source_position)
    else:
        target.take_damage(damage)

func _update_locomotion_facing(delta: float) -> void:
    # Avoid instantaneous 90/180-degree yaw snaps when swarm avoidance
    # changes velocity. Keep exact lock-on rotation in attack windups and
    # charges: those mechanics must remain readable and dodgeable.
    if dead or attack_windup > 0.0 or charge_active or velocity.length_squared() <= 0.01:
        return
    var desired_yaw := atan2(-velocity.x, -velocity.z)
    var turn_rate := 9.0
    if kind in ["runner", "harrier"]:
        turn_rate = 13.0
    elif kind in ["brute", "elite"]:
        turn_rate = 6.8
    elif kind == "boss":
        turn_rate = 5.4
    # Framerate-independent easing prevents abrupt foot sliding under 30 FPS
    # without adding tweens, animation instances or physics body objects.
    var blend := 1.0 - exp(-maxf(delta, 0.0) * turn_rate)
    rotation.y = lerp_angle(rotation.y, desired_yaw, blend)

func _constrain_to_arena() -> void:
    var clamped_x := clampf(global_position.x, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    var clamped_z := clampf(global_position.z, -ARENA_HALF_EXTENT, ARENA_HALF_EXTENT)
    if not is_equal_approx(clamped_x, global_position.x):
        velocity.x = 0.0
    if not is_equal_approx(clamped_z, global_position.z):
        velocity.z = 0.0
    global_position.x = clamped_x
    global_position.z = clamped_z

func _melee_standoff_distance() -> float:
    match kind:
        "boss":
            return 1.82
        "brute":
            return 1.42
        "charger":
            return 1.28
        "elite":
            return 1.22
        "regenerator":
            return 1.16
        _:
            return 1.08

func projectile_hit_radius() -> float:
    # Match the authored 3D body's horizontal silhouette, independently of
    # melee reach. Tight runners still demand aim; boss armor is not a pinhead.
    match kind:
        "boss":
            return MAX_PROJECTILE_HIT_RADIUS
        "brute":
            return 0.56
        "charger":
            return 0.51
        "elite":
            return 0.48
        "regenerator":
            return 0.43
        "runner", "harrier":
            return 0.32
        _:
            return 0.34

func _contact_attack_range() -> float:
    return _melee_standoff_distance() + (0.24 if kind in ["boss", "brute"] else 0.20)

func _nearby_enemies_for_separation(radius: float) -> Array:
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene != null and scene.has_method("query_enemies_near_into"):
        scene.query_enemies_near_into(global_position, radius, separation_candidates)
        return separation_candidates
    # Preserve isolated Godot test scenes that expose the older query API.
    if scene != null and scene.has_method("query_enemies_near"):
        return scene.query_enemies_near(global_position, radius)
    return get_tree().get_nodes_in_group("enemies") if get_tree() != null else []

func separation_vector(neighbors: Array, radius: float) -> Vector3:
    if radius <= 0.0:
        return Vector3.ZERO
    var separation := Vector3.ZERO
    var contributions := 0
    for node in neighbors:
        var other := node as DZEnemy
        if other == null or other == self or other.dead:
            continue
        var away := global_position - other.global_position
        away.y = 0.0
        var distance_sq := away.length_squared()
        if distance_sq >= radius * radius:
            continue

        # Resolve near-perfect overlap deterministically instead of leaving a permanent stack.
        if distance_sq < 0.0004:
            var phase := float(int(get_instance_id() + other.get_instance_id()) % 16) / 16.0 * TAU
            away = Vector3(cos(phase), 0.0, sin(phase))
            distance_sq = 0.0004

        var distance := sqrt(distance_sq)
        var pressure := clampf((radius - distance) / radius, 0.0, 1.0)
        separation += away / distance * pressure * pressure
        contributions += 1

    if contributions == 0 or separation.length_squared() < 0.0001:
        return Vector3.ZERO
    return separation.normalized()

func _update_boss_phase() -> void:
    if kind != "boss" or max_health <= 0.0:
        return
    var ratio := clampf(health / max_health, 0.0, 1.0)
    var next_phase := 3 if ratio <= 0.30 else (2 if ratio <= 0.65 else 1)
    if next_phase != boss_phase:
        boss_phase = next_phase
        _play_cue("boss_roar", -3.0)
        _refresh_boss_presence_style()
        boss_phase_changed.emit(boss_phase, global_position + Vector3(0.0, 0.78, 0.0))
        # Phase break: a readable 0.72 s recovery + telegraphed ring the player
        # can dash out of; the existing aftershock warning/damage helpers are reused.
        recovery_left = maxf(recovery_left, 0.72)
        attack_cooldown = maxf(attack_cooldown, 1.05)
        if get_tree() != null and get_tree().current_scene != null:
            _show_boss_aftershock(global_position, 3.35, 0.72, 0.52)
    else:
        boss_phase = next_phase
    match boss_phase:
        2:
            move_speed = 1.55
            contact_damage = 27.0
        3:
            move_speed = 1.76
            contact_damage = 31.0
        _:
            move_speed = 1.38
            contact_damage = 24.0
    _apply_boss_variant_modifiers()

func _boss_slam_windup() -> float:
    var windup := 0.68
    match boss_phase:
        2: windup = 0.56
        3: windup = 0.44
    if variant == "cinder_foundry":
        windup *= 0.88
    elif variant == "reactor_core":
        windup *= 1.06
    elif variant == "drowned_relay":
        windup *= 1.10
    return windup

func _boss_slam_cooldown() -> float:
    var cooldown := 4.1
    match boss_phase:
        2: cooldown = 3.4
        3: cooldown = 2.8
    if variant == "cinder_foundry":
        cooldown *= 0.86
    elif variant == "reactor_core":
        cooldown *= 1.08
    elif variant == "drowned_relay":
        cooldown *= 1.12
    return cooldown

func _boss_aftershock_count() -> int:
    var count := 2 if boss_phase >= 3 else (1 if boss_phase >= 2 else 0)
    if variant == "reactor_core" and count > 0:
        count += 1
    if variant == "drowned_relay" and boss_phase >= 3:
        count += 1
    return count

func _schedule_boss_aftershocks(at: Vector3) -> void:
    var count := _boss_aftershock_count()
    var radius_scale := 1.0
    var damage_multiplier := 1.0
    if variant == "cinder_foundry":
        radius_scale = 1.16
        damage_multiplier = 1.08
    elif variant == "reactor_core":
        radius_scale = 0.82
        damage_multiplier = 0.82
    elif variant == "drowned_relay":
        radius_scale = 0.92
        damage_multiplier = 1.25
    if variant == "cinder_foundry":
        # Forge line: four crossing fire rings around the locked target point.
        var offsets := [Vector3(2.1, 0.0, 0.0), Vector3(-2.1, 0.0, 0.0),
            Vector3(0.0, 0.0, 2.1), Vector3(0.0, 0.0, -2.1)]
        for i in range(offsets.size()):
            var point: Vector3 = at + (offsets[i] as Vector3)
            _show_boss_aftershock(point, 1.9, 0.46 + 0.06 * float(i), 0.34 * damage_multiplier)
        return
    if variant == "reactor_core":
        # Toxic purge: three closing rings on the boss.
        for i in range(3):
            _show_boss_aftershock(at, (1.25 + 0.70 * float(i)) * radius_scale,
                0.36 + 0.27 * float(i), (0.30 - 0.04 * float(i)) * damage_multiplier)
        return
    if variant == "drowned_relay":
        if target != null and is_instance_valid(target):
            var last_pos := target.global_position
            last_pos.y = 0.0
            last_pos.x = clampf(last_pos.x, -BOSS_ARENA_HALF_EXTENT, BOSS_ARENA_HALF_EXTENT)
            last_pos.z = clampf(last_pos.z, -BOSS_ARENA_HALF_EXTENT, BOSS_ARENA_HALF_EXTENT)
            _show_boss_aftershock(last_pos, 2.35 * radius_scale, 0.55, 0.34 * damage_multiplier)
        for index in range(count):
            var delay := (0.30 + float(index) * 0.28) if boss_phase >= 3 else 0.36
            var radius := (2.50 + float(index) * 0.66) * radius_scale
            _show_boss_aftershock(at, radius, delay, (0.38 if index == 0 else 0.30) * damage_multiplier)
        return
    for index in range(count):
        var delay := (0.30 + float(index) * 0.28) if boss_phase >= 3 else 0.36
        var radius := (2.50 + float(index) * 0.66) * radius_scale
        var damage_scale := (0.42 if index == 0 else 0.32) * damage_multiplier
        _show_boss_aftershock(at, radius, delay, damage_scale)
    if variant == "quarantine_yard" and boss_phase >= 3:
        _show_boss_aftershock(at + Vector3(1.9, 0.0, 0.0), 2.4, 0.46, 0.28)

func _show_boss_aftershock(at: Vector3, radius: float, delay: float, damage_scale: float) -> void:
    var scene := get_tree().current_scene if get_tree() != null else null
    if scene == null:
        return
    var warning := MeshInstance3D.new()
    warning.name = "BossAftershockWarning"
    warning.mesh = _telegraph_ring_mesh(radius, true)
    warning.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    scene.add_child(warning)
    warning.global_position = at + Vector3(0.0, 0.040, 0.0)

    var material := StandardMaterial3D.new()
    material.albedo_color = Color(1.0, 0.10, 0.025, 0.30)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.emission_enabled = true
    material.emission = Color(1.0, 0.055, 0.008)
    material.emission_energy_multiplier = 2.0
    material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    warning.material_override = material
    warning.scale = Vector3(0.58, 1.0, 0.58)

    var tween := warning.create_tween()
    tween.set_parallel(true)
    tween.tween_property(warning, "scale", Vector3.ONE, delay).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(material, "emission_energy_multiplier", 5.2, delay).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.tween_property(material, "albedo_color", Color(1.0, 0.045, 0.006, 0.82), delay).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.chain().tween_callback(_resolve_boss_aftershock.bind(at, radius, contact_damage * damage_scale, warning))

func _resolve_boss_aftershock(at: Vector3, radius: float, damage: float, warning: MeshInstance3D) -> void:
    if warning != null and is_instance_valid(warning):
        warning.queue_free()
    if target != null and is_instance_valid(target) and target.has_method("take_damage"):
        var flat_delta := target.global_position - at
        flat_delta.y = 0.0
        if flat_delta.length() <= radius:
            _strike_target(damage, at)
    _spawn_attack_impact(at, radius * 0.72)

func _process_charge(delta: float) -> void:
    charge_left = max(0.0, charge_left - delta)
    velocity = charge_direction * 9.4
    move_and_slide()
    _constrain_to_arena()
    if velocity.length_squared() > 0.01:
        look_at(global_position + velocity, Vector3.UP)
    _update_authored_animation(8.0)
    if not charge_hit and target != null and is_instance_valid(target):
        var target_offset := target.global_position - global_position
        target_offset.y = 0.0
        if target_offset.length() <= 1.0 and target.has_method("take_damage"):
            _strike_target(contact_damage * 1.30, global_position)
            charge_hit = true
            _spawn_attack_impact(global_position + Vector3(0.0, 0.05, 0.0), 1.05)
    if charge_left <= 0.0:
        charge_active = false
        velocity = Vector3.ZERO
        attack_cooldown = 0.80

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if enabled:
        return
    if authored_anim != null:
        authored_anim.speed_scale = 1.0
    velocity = Vector3.ZERO
    attack_windup = 0.0
    pending_special = ""
    recovery_left = 0.0
    charge_active = false
    charge_left = 0.0
    charge_hit = false
    regeneration_windup = 0.0
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    regeneration_visual = null
    regeneration_material = null
    if telegraph_visual != null and is_instance_valid(telegraph_visual):
        telegraph_visual.queue_free()
    telegraph_visual = null

func _begin_telegraphed_attack(duration: float, target_position: Vector3) -> void:
    attack_windup = duration
    attack_target_position = target_position
    attack_target_position.y = global_position.y
    # Aim the imported body at the *locked* attack point before playing its
    # windup. Harrier strafing and swarm separation can otherwise leave the
    # windup clip pointing sideways relative to the danger corridor. Never
    # track the survivor after the tell begins: dodging must still matter.
    var aim_delta := attack_target_position - global_position
    if aim_delta.length_squared() > 0.0025:
        look_at(attack_target_position, Vector3.UP)
    velocity = Vector3.ZERO
    var telegraph_radius: float = 1.75 if kind == "boss" else (BRUTE_SLAM_RADIUS if pending_special == "brute_slam" else 1.05)
    _show_telegraph(telegraph_radius, duration)
    if authored_anim != null and authored_anim.has_animation("Idle_Attack"):
        _play_authored("Idle_Attack")

func _resolve_telegraphed_attack() -> void:
    if target == null or not is_instance_valid(target):
        return
    if pending_special == "charge":
        var direction := attack_target_position - global_position
        direction.y = 0.0
        if direction.length_squared() < 0.001:
            direction = global_transform.basis.z * -1.0
        charge_direction = direction.normalized()
        charge_left = clampf(direction.length() / 9.4, 0.28, 0.72)
        charge_active = true
        charge_hit = false
        _play_cue("enemy_charge", -4.0)
        pending_special = ""
        return
    if pending_special == "harrier_shot":
        var shot := DZEnemyProjectile.new()
        get_tree().current_scene.add_child(shot)
        shot.global_position = global_position + Vector3(0.0, 0.34, 0.0)
        shot.configure(attack_target_position, target, contact_damage * 0.88)
        pending_special = ""
        attack_cooldown = 0.95
        return
    if pending_special == "brute_slam":
        var slam_point: Vector3 = global_position.lerp(attack_target_position, 0.58)
        slam_point.y = 0.05
        if target.global_position.distance_to(slam_point) <= BRUTE_SLAM_RADIUS and target.has_method("take_damage"):
            _strike_target(contact_damage, slam_point)
        _spawn_attack_impact(slam_point, BRUTE_SLAM_RADIUS * 0.72)
        recovery_left = BRUTE_SLAM_RECOVERY
        attack_cooldown = 1.05
        pending_special = ""
        return
    var radius: float = 1.95 if kind == "boss" else 1.18
    var damage: float = contact_damage * (1.35 if kind == "boss" else 0.82)
    var impact_point: Vector3 = global_position.lerp(attack_target_position, 0.58)
    impact_point.y = 0.05
    if target.global_position.distance_to(impact_point) <= radius and target.has_method("take_damage"):
        _strike_target(damage, impact_point)
    _spawn_attack_impact(impact_point, radius)
    if kind == "boss" and boss_phase >= 2:
        _schedule_boss_aftershocks(impact_point)
    attack_cooldown = 0.88 if kind == "boss" else 0.64

func _show_telegraph(radius: float, duration: float) -> void:
    if telegraph_visual != null and is_instance_valid(telegraph_visual):
        telegraph_visual.queue_free()
    telegraph_visual = MeshInstance3D.new()
    telegraph_visual.name = "AttackTelegraphRing"
    telegraph_visual.mesh = _telegraph_ring_mesh(radius, kind == "boss")
    telegraph_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    get_tree().current_scene.add_child(telegraph_visual)
    telegraph_visual.global_position = global_position.lerp(attack_target_position, 0.58) + Vector3(0.0, 0.035, 0.0)
    telegraph_material = StandardMaterial3D.new()
    telegraph_material.albedo_color = DZAccessibility.danger_albedo_alpha(0.42)
    telegraph_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    telegraph_material.emission_enabled = true
    telegraph_material.emission = DZAccessibility.danger_hot()
    telegraph_material.emission_energy_multiplier = 1.7
    telegraph_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    telegraph_visual.material_override = telegraph_material

    if pending_special == "charge" or pending_special == "harrier_shot":
        _add_directional_telegraph_lane()

    # Threat class changes the ring language without filling the danger area:
    # normal = 4 ticks, elite = 6 ticks, boss = 8 ticks plus a second inner ring.
    var tick_count := 8 if kind == "boss" else (6 if kind == "elite" else 4)
    for tick_index in range(tick_count):
        var angle := TAU * float(tick_index) / float(tick_count)
        var tick := MeshInstance3D.new()
        tick.name = "TelegraphTick_%d" % tick_index
        tick.mesh = _telegraph_tick_mesh(radius)
        tick.position = Vector3(cos(angle) * radius * 0.72, 0.0, sin(angle) * radius * 0.72)
        tick.rotation.y = -angle
        tick.material_override = telegraph_material
        tick.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        telegraph_visual.add_child(tick)

    if kind == "boss":
        var inner_ring := MeshInstance3D.new()
        inner_ring.name = "TelegraphInnerRing"
        inner_ring.mesh = _telegraph_ring_mesh(radius * 0.48, true)
        inner_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        inner_ring.material_override = telegraph_material
        telegraph_visual.add_child(inner_ring)

    var tween := telegraph_visual.create_tween()
    tween.set_parallel(true)
    telegraph_visual.scale = Vector3(0.42, 1.0, 0.42)
    tween.tween_property(telegraph_visual, "scale", Vector3.ONE, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if kind == "boss":
        tween.tween_property(telegraph_visual, "rotation:y", PI * 0.25, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    elif kind == "elite":
        tween.tween_property(telegraph_visual, "rotation:y", PI / 6.0, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(telegraph_material, "emission_energy_multiplier", 5.8 if kind == "boss" else 4.6, duration).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    var hot_final := DZAccessibility.danger_hot()
    tween.tween_property(telegraph_material, "albedo_color",
        Color(hot_final.r, hot_final.g, hot_final.b, 0.92 if kind == "boss" else 0.78),
        duration).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)
    tween.chain().tween_callback(telegraph_visual.queue_free)

func _add_directional_telegraph_lane() -> void:
    if telegraph_visual == null or telegraph_material == null:
        return
    var delta := attack_target_position - global_position
    delta.y = 0.0
    var distance := delta.length()
    if distance < 0.25:
        return

    var lane := MeshInstance3D.new()
    lane.name = "ChargeLane" if pending_special == "charge" else "HarrierAimLane"
    var lane_mesh := BoxMesh.new()
    var width := 0.30 if pending_special == "charge" else 0.11
    lane_mesh.size = Vector3(width, 0.014, distance)
    lane.mesh = lane_mesh
    lane.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    # The danger corridor uses a physically flat, feathered emissive texture,
    # not the telegraph ring's opaque alarm material. One shader is shared by
    # all harriers and chargers; no additional mesh/light/particle budget.
    lane.material_override = _aim_lane_material()
    # The expanding attack ring scales from 0.42 to 1.0 during the windup.
    # Keep the hit-corridor child in absolute world space: inheriting that
    # scale moved and shortened the warning despite the target being locked.
    # It still belongs to the ring node for automatic timed cleanup.
    lane.top_level = true
    telegraph_visual.add_child(lane)

    var midpoint := global_position.lerp(attack_target_position, 0.5) + Vector3(0.0, 0.006, 0.0)
    lane.global_position = midpoint
    lane.global_rotation.y = atan2(delta.x, delta.z)

static func _aim_lane_material() -> ShaderMaterial:
    if _shared_aim_lane_material != null:
        return _shared_aim_lane_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;

void fragment() {
    // Top-face BoxMesh UVs are stable, and both path length and width are
    // expressed as 0..1. The lane stays a warning, never a solid red road.
    float edge_distance = abs(UV.x * 2.0 - 1.0);
    float feather = 1.0 - smoothstep(0.25, 0.99, edge_distance);
    float core = 1.0 - smoothstep(0.04, 0.36, edge_distance);
    float end_fade = smoothstep(0.0, 0.085, UV.y)
                   * (1.0 - smoothstep(0.88, 1.0, UV.y));
    float sweep = exp(-75.0 * pow(fract(UV.y - TIME * 0.85) - 0.5, 2.0));
    float intensity = (0.18 * feather + 0.54 * core + sweep * 0.19 * feather) * end_fade;
    ALBEDO = vec3(0.70, 0.09, 0.025);
    EMISSION = vec3(1.0, 0.18, 0.035) * (1.45 + sweep * 1.1);
    ALPHA = clamp(intensity, 0.0, 0.74);
}
"""
    _shared_aim_lane_material = ShaderMaterial.new()
    _shared_aim_lane_material.shader = shader
    return _shared_aim_lane_material

static func _telegraph_ring_mesh(radius: float, boss: bool) -> TorusMesh:
    var key := "%.3f|%s" % [radius, "boss" if boss else "normal"]
    if _telegraph_ring_mesh_cache.has(key):
        return _telegraph_ring_mesh_cache[key] as TorusMesh
    var mesh := TorusMesh.new()
    mesh.inner_radius = radius * (0.82 if boss else 0.86)
    mesh.outer_radius = radius
    mesh.rings = 40 if boss else 32
    mesh.ring_segments = 8
    _telegraph_ring_mesh_cache[key] = mesh
    return mesh

static func _telegraph_tick_mesh(radius: float) -> BoxMesh:
    var key := "%.3f" % radius
    if _telegraph_tick_mesh_cache.has(key):
        return _telegraph_tick_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = Vector3(radius * 0.24, 0.012, maxf(0.035, radius * 0.045))
    _telegraph_tick_mesh_cache[key] = mesh
    return mesh

func _spawn_attack_impact(at: Vector3, radius: float) -> void:
    if not spawn_secondary_fx:
        return
    var fx := ImpactFx.new()
    fx.color = Color(1.0, 0.22, 0.05) if kind == "boss" else Color(0.72, 0.28, 1.0)
    fx.scale_boost = radius * 1.35
    get_tree().current_scene.add_child(fx)
    fx.global_position = at + Vector3(0.0, 0.10, 0.0)

static func _regeneration_pulse_mesh() -> CylinderMesh:
    if _shared_regeneration_pulse_mesh != null:
        return _shared_regeneration_pulse_mesh
    _shared_regeneration_pulse_mesh = CylinderMesh.new()
    _shared_regeneration_pulse_mesh.top_radius = 0.88
    _shared_regeneration_pulse_mesh.bottom_radius = 0.88
    _shared_regeneration_pulse_mesh.height = 0.022
    _shared_regeneration_pulse_mesh.radial_segments = 16
    return _shared_regeneration_pulse_mesh

func _begin_regeneration() -> void:
    if dead or not combat_enabled or health <= 0.0 or health >= max_health:
        return
    regeneration_windup = 0.42
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    var pulse := MeshInstance3D.new()
    pulse.name = "RegenerationPulse"
    pulse.mesh = _regeneration_pulse_mesh()
    pulse.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    pulse.position = Vector3(0.0, 0.035, 0.0)
    regeneration_material = StandardMaterial3D.new()
    regeneration_material.albedo_color = Color(0.12, 1.0, 0.42, 0.18)
    regeneration_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    regeneration_material.emission_enabled = true
    regeneration_material.emission = Color(0.08, 1.0, 0.34)
    regeneration_material.emission_energy_multiplier = 1.8
    pulse.material_override = regeneration_material
    regeneration_visual = pulse
    add_child(pulse)
    pulse.scale = Vector3(0.48, 1.0, 0.48)
    var tween := pulse.create_tween()
    tween.set_parallel(true)
    tween.tween_property(pulse, "scale", Vector3(1.18, 1.0, 1.18), regeneration_windup).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(regeneration_material, "emission_energy_multiplier", 4.0, regeneration_windup).set_trans(Tween.TRANS_EXPO).set_ease(Tween.EASE_IN)

func _process_regeneration(delta: float) -> void:
    if regeneration_windup <= 0.0:
        return
    regeneration_windup = max(0.0, regeneration_windup - delta)
    velocity = Vector3.ZERO
    if regeneration_windup > 0.0:
        return
    _regenerate()
    if regeneration_visual != null and is_instance_valid(regeneration_visual):
        regeneration_visual.queue_free()
    regeneration_visual = null
    regeneration_material = null

func _regenerate() -> void:
    if dead or health <= 0.0 or health >= max_health:
        return
    var healed: float = minf(max_health * 0.035, max_health - health)
    health += healed
    health_changed.emit(health, max_health)

func apply_slow(multiplier: float, duration: float) -> void:
    slow_multiplier = min(slow_multiplier, clampf(multiplier, 0.30, 1.0))
    slow_left = max(slow_left, max(0.0, duration))

func apply_burn(dps: float, duration: float) -> void:
    if dead or dps <= 0.0 or duration <= 0.0:
        return
    burn_dps = maxf(burn_dps, dps)
    burn_left = maxf(burn_left, duration)

func apply_shock(duration: float) -> void:
    if dead or duration <= 0.0:
        return
    var resistance := 0.45 if kind == "boss" else (0.65 if kind == "elite" else 1.0)
    shock_left = maxf(shock_left, duration * resistance)
    velocity = Vector3.ZERO

func _process_status_effects(delta: float) -> void:
    if dead or burn_left <= 0.0 or burn_dps <= 0.0:
        return
    var active_delta := minf(maxf(delta, 0.0), burn_left)
    burn_left = maxf(0.0, burn_left - maxf(delta, 0.0))
    burn_tick_accumulator += active_delta

    const BURN_TICK := 0.25
    while burn_tick_accumulator >= BURN_TICK and not dead:
        burn_tick_accumulator -= BURN_TICK
        take_damage(burn_dps * BURN_TICK, false, true)

    if burn_left <= 0.0:
        if burn_tick_accumulator > 0.0 and not dead:
            take_damage(burn_dps * burn_tick_accumulator, false, true)
        burn_tick_accumulator = 0.0
        burn_dps = 0.0

func take_damage(amount: float, critical := false, damage_over_time := false, hit_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    if dead:
        return
    health -= amount
    health_changed.emit(max(0.0, health), max_health)
    var killed := health <= 0.0
    # Inferno deals real health damage every quarter-second, but intermediate
    # ticks must not retrigger gunshot hit-stop, HUD flash, recoil, or audio.
    # Its dedicated 3D flames already communicate the ongoing status.
    # Preserve the full impact / kill confirmation on the lethal tick.
    if not damage_over_time or killed:
        impact.emit(global_position + Vector3(0.0, 0.72, 0.0), critical, killed, kind == "boss")
        _spawn_damage_number(amount, critical, killed)
        _play_hit_reaction(critical, killed, hit_position)
    if killed:
        dead = true
        velocity = Vector3.ZERO
        # Preserve the visible rigged 0.62 s death/dissolve, but detach the
        # corpse immediately from live-combat indexing, spawn caps and 60 Hz
        # movement/status updates. Its AnimationPlayer and Tween keep running.
        remove_from_group("enemies")
        set_physics_process(false)
        died.emit(xp_value, global_position)
        if authored_anim != null and authored_anim.has_animation("Death"):
            authored_anim.speed_scale = 1.0
            authored_anim.play("Death", 0.06)
            _begin_death_dissolve()
            var timer := get_tree().create_timer(0.62)
            timer.timeout.connect(queue_free)
        else:
            queue_free()

func _begin_death_dissolve() -> void:
    if authored_visual == null:
        return
    # Preserve the real rigged death animation for its first 0.16 s, then
    # dissolve in the existing opaque GLTF shader over the last 0.44 s.
    # One tween per death only; shared atlas and shader materials stay intact.
    var dissolve_tween := create_tween()
    dissolve_tween.set_parallel(true)
    dissolve_tween.tween_method(_set_death_dissolve, 0.0, 0.97, 0.44).set_delay(0.16)
    # Fade only this zombie's soft ground contact on the same timeline as
    # its real rigged GLTF silhouette. Never fade the shared horde material.
    dissolve_tween.tween_method(_set_death_shadow_opacity, 1.0, 0.0, 0.44).set_delay(0.16)

func _set_death_shadow_opacity(opacity: float) -> void:
    var shadow := get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if shadow != null:
        shadow.set_instance_shader_parameter("death_shadow_opacity", clampf(opacity, 0.0, 1.0))

func _set_death_dissolve(progress: float) -> void:
    var clamped := clampf(progress, 0.0, 0.97)
    # A death tween runs on ~26 frames, so never traverse an entire GLTF
    # hierarchy every time a zombie disappears during peak-wave combat.
    for mesh in authored_skin_meshes:
        if is_instance_valid(mesh):
            mesh.set_instance_shader_parameter("death_dissolve", clamped)

func hit_reaction_profile() -> Dictionary:
    if kind == "boss":
        return {"id": "boss_hit", "punch": 1.035, "flash": 5.0, "duration": 0.13, "recoil": 0.025}
    if kind == "elite":
        return {"id": "elite_hit", "punch": 1.075, "flash": 6.2, "duration": 0.12, "recoil": 0.055}
    return {"id": "normal_hit", "punch": 1.10, "flash": 7.0, "duration": 0.10, "recoil": 0.085}

func _play_hit_reaction(critical: bool, killed: bool, hit_position: Vector3 = Vector3(0.0, -9999.0, 0.0)) -> void:
    var visual := get_node_or_null("Visual") as Node3D
    if visual == null:
        return
    var profile := hit_reaction_profile()
    # Rapid multishot hits may interrupt the previous recoil at its peak.
    # Restart from the authored pose rather than compounding current scale
    # and displacement. Cancel spawn reveal as well so both tweens never
    # fight over the same imported GLTF visual transform.
    if hit_reaction_tween != null and hit_reaction_tween.is_valid():
        hit_reaction_tween.kill()
    if spawn_reveal_tween != null and spawn_reveal_tween.is_valid():
        spawn_reveal_tween.kill()
    visual.scale = visual_rest_scale
    visual.position = visual_rest_position
    var base_scale := visual_rest_scale
    var punch := float(profile["punch"]) * (1.035 if critical else 1.0)
    var duration := float(profile["duration"])
    var recoil := float(profile["recoil"])
    var base_position := visual_rest_position
    var recoil_direction := Vector3.ZERO
    if target != null and is_instance_valid(target):
        recoil_direction = global_position - target.global_position
        recoil_direction.y = 0.0
        if recoil_direction.length_squared() > 0.001:
            recoil_direction = recoil_direction.normalized() * recoil
    if hit_flash_visual != null:
        hit_flash_visual.visible = true
        hit_flash_material.emission_energy_multiplier = float(profile["flash"]) * (1.18 if critical else 1.0)
        hit_flash_material.albedo_color.a = 0.30 if critical else 0.20
    # Pulse the actual imported skinned body, not only the approximate
    # cylinder impact shell. One GPU instance float leaves horde PBR atlas
    # materials shared and avoids spawning additional render geometry.
    var skin_flash := 1.10 if critical else (0.82 if killed else 0.52)
    var skin_impact: Vector3 = hit_position if hit_position.y > -1000.0 else global_position + Vector3(0.0, 0.72, 0.0)
    _set_hit_skin_contact(skin_impact)
    _set_hit_skin_flash(skin_flash)
    hit_reaction_tween = create_tween()
    hit_reaction_tween.set_parallel(true)
    hit_reaction_tween.tween_method(_set_hit_skin_flash, skin_flash, 0.0, duration)
    hit_reaction_tween.tween_property(visual, "scale", base_scale * punch, duration * 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.tween_property(visual, "position", base_position + recoil_direction, duration * 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if hit_flash_visual != null:
        hit_reaction_tween.tween_property(hit_flash_material, "emission_energy_multiplier", 0.0, duration)
        hit_reaction_tween.tween_property(hit_flash_material, "albedo_color:a", 0.0, duration)
    hit_reaction_tween.set_parallel(false)
    hit_reaction_tween.tween_property(visual, "scale", base_scale * (1.04 if killed else 1.0), duration * 0.66).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.parallel().tween_property(visual, "position", base_position, duration * 0.66).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    hit_reaction_tween.tween_callback(func() -> void:
        if hit_flash_visual != null:
            hit_flash_visual.visible = false
    )

func _build_contact_shadow() -> void:
    var shadow := MeshInstance3D.new()
    shadow.name = "EnemyContactShadow"
    var radius := 0.42
    match kind:
        "runner":
            radius = 0.36
        "charger":
            radius = 0.50
        "harrier":
            radius = 0.40
        "regenerator":
            radius = 0.47
        "brute":
            radius = 0.58
        "elite":
            radius = 0.54
        "boss":
            radius = 0.90
    shadow.mesh = _contact_shadow_mesh(radius)
    shadow.rotation_degrees.x = -90.0
    shadow.position.y = 0.012
    shadow.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    shadow.material_override = _enemy_contact_shadow_material()
    add_child(shadow)
    shadow.set_instance_shader_parameter("death_shadow_opacity", 1.0)

func _play_spawn_reveal() -> void:
    var visual := get_node_or_null("Visual") as Node3D
    var shadow := get_node_or_null("EnemyContactShadow") as MeshInstance3D
    if visual == null or shadow == null:
        return
    if spawn_reveal_tween != null and spawn_reveal_tween.is_valid():
        spawn_reveal_tween.kill()

    var final_visual_position := visual.position
    var final_shadow_scale := shadow.scale
    visual.position = final_visual_position + Vector3(0.0, -0.12 if kind == "boss" else -0.075, 0.0)
    shadow.scale = final_shadow_scale * (0.46 if kind == "boss" else 0.62)

    var duration := 0.30 if kind == "boss" else 0.18
    spawn_reveal_tween = create_tween()
    spawn_reveal_tween.set_parallel(true)
    spawn_reveal_tween.tween_property(visual, "position", final_visual_position, duration).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    spawn_reveal_tween.tween_property(shadow, "scale", final_shadow_scale, duration).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

static func _contact_shadow_mesh(radius: float) -> QuadMesh:
    # One 2-triangle plane per enemy instead of a 16-segment opaque disk.
    # UV-driven radial falloff preserves depth grounding without hard edges.
    var key := "%.3f" % radius
    if _contact_shadow_mesh_cache.has(key):
        return _contact_shadow_mesh_cache[key] as QuadMesh
    var mesh := QuadMesh.new()
    mesh.size = Vector2.ONE * radius * 2.0
    _contact_shadow_mesh_cache[key] = mesh
    return mesh

static func _enemy_contact_shadow_material() -> ShaderMaterial:
    if _shared_contact_shadow_material != null:
        return _shared_contact_shadow_material
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never;

uniform vec4 shadow_tint : source_color = vec4(0.006, 0.008, 0.010, 1.0);
uniform float shadow_opacity : hint_range(0.0, 0.6) = 0.35;
instance uniform float death_shadow_opacity = 1.0;

void fragment() {
    vec2 disk_uv = (UV - vec2(0.5)) * 2.0;
    float radius = length(disk_uv);
    float feather = 1.0 - smoothstep(0.18, 1.0, radius);
    ALBEDO = shadow_tint.rgb;
    ALPHA = feather * feather * shadow_opacity * death_shadow_opacity;
}
"""
    _shared_contact_shadow_material = ShaderMaterial.new()
    _shared_contact_shadow_material.shader = shader
    _shared_contact_shadow_material.set_shader_parameter("shadow_opacity", 0.38)
    return _shared_contact_shadow_material

static func _hit_flash_mesh(scale_factor: float) -> CylinderMesh:
    var key := "%.3f" % scale_factor
    if _hit_flash_mesh_cache.has(key):
        return _hit_flash_mesh_cache[key] as CylinderMesh
    var mesh := CylinderMesh.new()
    mesh.top_radius = 0.46 * scale_factor
    mesh.bottom_radius = 0.52 * scale_factor
    mesh.height = 1.28 * scale_factor
    mesh.radial_segments = 12
    _hit_flash_mesh_cache[key] = mesh
    return mesh

func _build_hit_flash() -> void:
    hit_flash_visual = MeshInstance3D.new()
    hit_flash_visual.name = "HitFlash"
    var scale_factor := 1.0
    if kind == "boss": scale_factor = 1.84
    elif kind in ["elite", "brute", "charger"]: scale_factor = 1.18
    hit_flash_visual.mesh = _hit_flash_mesh(scale_factor)
    hit_flash_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    hit_flash_visual.position.y = 0.66 * scale_factor
    hit_flash_material = StandardMaterial3D.new()
    hit_flash_material.albedo_color = Color(1.0, 0.86, 0.58, 0.0)
    hit_flash_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    hit_flash_material.emission_enabled = true
    hit_flash_material.emission = Color(1.0, 0.58, 0.16)
    hit_flash_material.emission_energy_multiplier = 0.0
    hit_flash_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    hit_flash_visual.material_override = hit_flash_material
    hit_flash_visual.visible = false
    add_child(hit_flash_visual)

func _spawn_damage_number(amount: float, critical: bool, killed: bool) -> void:
    if get_tree() == null or get_tree().current_scene == null:
        return
    # A damage event needs only the count: avoid allocating the full Label3D group array.
    var active_numbers := get_tree().get_node_count_in_group("damage_numbers")
    if active_numbers >= MAX_DAMAGE_NUMBERS and not critical and not killed:
        return
    var number := Label3D.new()
    number.name = "DamageNumber_%d" % Time.get_ticks_usec()
    number.add_to_group("damage_numbers")
    number.text = "%d" % int(round(amount))
    number.font_size = 52 if critical else (44 if killed else 34)
    number.outline_size = 9 if critical or killed else 7
    number.modulate = Color(1.0, 0.72, 0.12) if critical else (Color(1.0, 0.42, 0.16) if killed else Color(0.92, 0.97, 1.0))
    number.outline_modulate = Color(0.02, 0.03, 0.05, 0.96)
    number.billboard = BaseMaterial3D.BILLBOARD_ENABLED
    number.no_depth_test = true
    number.pixel_size = 0.0074 if critical else (0.0069 if killed else 0.0062)
    get_tree().current_scene.add_child(number)
    number.global_position = global_position + Vector3(0.0, 1.28, 0.0)

    var rise := 0.96 if critical else (0.78 if killed else 0.66)
    var tween := number.create_tween()
    tween.set_parallel(true)
    tween.tween_property(number, "global_position", number.global_position + Vector3(0.0, rise, 0.0), 0.58).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    tween.tween_property(number, "modulate:a", 0.0, 0.58).set_delay(0.18)
    tween.chain().tween_callback(number.queue_free)

func _build_visual() -> void:
    # Seven subtle per-body PBR grades break up cloned horde silhouettes while
    # every imported atlas material stays shared across the entire swarm.
    authored_visual = DZAssetLibrary.enemy(kind, int(get_instance_id()), variant)
    if authored_visual != null:
        authored_visual.name = "Visual"
        var scale_factor := 1.0
        match kind:
            "runner": scale_factor = 0.86
            "brute": scale_factor = 1.22
            "elite": scale_factor = 1.15
            "charger": scale_factor = 1.18
            "harrier": scale_factor = 0.94
            "regenerator": scale_factor = 1.10
            "boss": scale_factor = 1.82 + (0.12 if variant == "cinder_foundry" else (0.04 if variant == "reactor_core" else (0.08 if variant == "drowned_relay" else 0.0)))
        authored_visual.scale = Vector3.ONE * scale_factor
        add_child(authored_visual)
        authored_anim = DZAssetLibrary.animation_player(authored_visual)
        _play_authored("Run_Arms" if kind == "runner" else "Walk")
        _add_archetype_signature()
        _mount_enemy_armor()
        return

    var root := Node3D.new()
    root.name = "Visual"
    add_child(root)

    var body := MeshInstance3D.new()
    var capsule := CapsuleMesh.new()
    capsule.radius = 0.34
    capsule.height = 1.25
    body.mesh = capsule
    body.position.y = 0.66

    var mat := StandardMaterial3D.new()
    match kind:
        "runner":
            mat.albedo_color = Color(0.55, 0.85, 0.24)
            root.scale = Vector3(0.88, 0.92, 0.88)
        "brute":
            mat.albedo_color = Color(0.58, 0.16, 0.12)
            root.scale = Vector3(1.28, 1.22, 1.28)
        "elite":
            mat.albedo_color = Color(0.58, 0.20, 0.78)
            mat.metallic = 0.15
            root.scale = Vector3(1.18, 1.24, 1.18)
        _:
            mat.albedo_color = Color(0.26, 0.58, 0.32)
    mat.roughness = 0.78
    body.material_override = mat
    root.add_child(body)

    var head := MeshInstance3D.new()
    var head_mesh := SphereMesh.new()
    head_mesh.radius = 0.27
    head_mesh.height = 0.54
    head.mesh = head_mesh
    head.position = Vector3(0.0, 1.48, 0.0)
    head.material_override = mat
    root.add_child(head)

    var eye := MeshInstance3D.new()
    var eye_mesh := BoxMesh.new()
    eye_mesh.size = Vector3(0.34, 0.06, 0.05)
    eye.mesh = eye_mesh
    eye.position = Vector3(0.0, 1.5, -0.25)
    var eye_mat := StandardMaterial3D.new()
    eye_mat.albedo_color = Color(1.0, 0.16, 0.08)
    eye_mat.emission_enabled = true
    eye_mat.emission = Color(1.0, 0.06, 0.02)
    eye_mat.emission_energy_multiplier = 3.0
    eye.material_override = eye_mat
    root.add_child(eye)


func _play_cue(key: String, volume_db := -4.0) -> void:
    var stream := DZCombatAudio.extra_stream(key)
    if stream == null:
        return
    var voice := AudioStreamPlayer3D.new()
    voice.stream = stream
    voice.bus = "SFX"
    voice.volume_db = volume_db
    voice.max_distance = 26.0
    voice.unit_size = 4.5
    voice.position = Vector3(0.0, 1.2, 0.0)
    add_child(voice)
    voice.finished.connect(voice.queue_free)
    voice.play()

func _mount_enemy_armor() -> void:
    if authored_visual == null:
        return
    var armor := DZAssetLibrary.enemy_armor(kind)
    if armor == null:
        return
    armor.name = "EnemyArmor"
    enemy_armor_root = armor
    authored_visual.add_child(armor)
    var accent := Color(0.82, 0.18, 0.10)
    match kind:
        "runner":
            accent = Color(0.58, 1.0, 0.18)
        "brute":
            accent = Color(1.0, 0.28, 0.10)
        "charger":
            accent = Color(1.0, 0.32, 0.08)
        "harrier":
            accent = Color(0.12, 0.82, 1.0)
        "elite":
            accent = Color(0.72, 0.30, 1.0)
        "regenerator":
            accent = Color(0.18, 1.0, 0.48)
        "boss":
            accent = _boss_accent_color()
    if kind == "elite" and not elite_affix.is_empty():
        var affix_data := DZEliteAffixCatalog.affix(elite_affix)
        if not affix_data.is_empty():
            accent = affix_data.get("tint", accent)
    if bounty_target:
        accent = Color(1.0, 0.80, 0.22)
    var armor_material := DZAssetLibrary.production_material("signature_metal")
    for raw in armor.find_children("*", "MeshInstance3D", true, false):
        var mesh := raw as MeshInstance3D
        if mesh == null or mesh.mesh == null:
            continue
        for surf in range(mesh.mesh.get_surface_count()):
            var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
            var source_name := String(src.resource_name).to_lower() if src != null else ""
            if source_name.contains("glow"):
                mesh.set_surface_override_material(surf, _signature_material(accent, 1.65))
            elif source_name.contains("enemy_armor"):
                mesh.set_surface_override_material(surf, armor_material)
    enemy_armor_pieces.clear()
    for raw in armor.find_children("*", "MeshInstance3D", true, false):
        var piece := raw as MeshInstance3D
        if piece != null:
            enemy_armor_pieces.append(piece)
    DZAssetLibrary.bind_bone_extras(armor, authored_visual)

func _update_enemy_armor_lod() -> void:
    if enemy_armor_pieces.is_empty() or target == null or not is_instance_valid(target):
        return
    var lod_sq := 144.0 if DZPerformance.effects_reduced() else 400.0
    var visible_now := kind == "boss" or target.global_position.distance_squared_to(global_position) < lod_sq
    for piece in enemy_armor_pieces:
        if is_instance_valid(piece) and piece.visible != visible_now:
            piece.visible = visible_now

func _add_archetype_signature() -> void:
    if authored_visual == null:
        return
    var accent := Color(0.82, 0.18, 0.10)
    var signature_key := ""
    match kind:
        "runner":
            accent = Color(0.58, 1.0, 0.18)
            signature_key = "enemy_runner_blades"
        "brute":
            accent = Color(1.0, 0.28, 0.10)
            signature_key = "enemy_brute_shoulders"
        "charger":
            accent = Color(1.0, 0.32, 0.08)
            signature_key = "enemy_charger_ram"
        "harrier":
            accent = Color(0.12, 0.82, 1.0)
            signature_key = "enemy_harrier_wings"
        "elite":
            accent = Color(0.72, 0.30, 1.0)
            signature_key = "enemy_elite_crown"
        "regenerator":
            accent = Color(0.18, 1.0, 0.48)
            signature_key = "enemy_regenerator_sacs"
        "boss":
            accent = _boss_accent_color()
            signature_key = "boss_frame"
        _:
            accent = Color(0.82, 0.18, 0.10)
    if kind == "elite" and not elite_affix.is_empty():
        var affix_data := DZEliteAffixCatalog.affix(elite_affix)
        if not affix_data.is_empty():
            accent = affix_data.get("tint", accent)
    if bounty_target:
        accent = Color(1.0, 0.80, 0.22)
    if signature_key.is_empty():
        _add_eye_beacon(accent, Vector3(0.0, 1.62, -0.28), 0.055)
        return
    _attach_signature_glb(signature_key, accent, 2.1 if kind == "boss" else 1.85)
    if kind == "boss":
        var sigil_key := "boss_sigil_quarantine"
        match variant:
            "cinder_foundry": sigil_key = "boss_sigil_cinder"
            "reactor_core": sigil_key = "boss_sigil_reactor"
            "drowned_relay": sigil_key = "boss_sigil_drowned"
            _: sigil_key = "boss_sigil_quarantine"
        _attach_signature_glb(sigil_key, accent, 2.3)
        _build_boss_presence()

func _attach_signature_glb(key: String, accent: Color, energy: float) -> void:
    var root := DZAssetLibrary.enemy_signature(key)
    if root == null:
        return
    var meshes: Array[MeshInstance3D] = []
    for node in root.find_children("*", "MeshInstance3D", true, false):
        var mesh_node := node as MeshInstance3D
        if mesh_node != null:
            meshes.append(mesh_node)
    var metal_finish := "boss_metal" if key.begins_with("boss") else "signature_metal"
    for node in root.find_children("*", "", true, false):
        node.owner = null
    for mesh in meshes:
        if mesh.get_parent() != null:
            mesh.get_parent().remove_child(mesh)
        var is_glow := false
        if mesh.mesh != null:
            for surf in range(mesh.mesh.get_surface_count()):
                var src := mesh.mesh.surface_get_material(surf) as BaseMaterial3D
                if src != null and String(src.resource_name).to_lower().contains("glow"):
                    is_glow = true
        mesh.material_override = _signature_material(accent, energy) if is_glow else DZAssetLibrary.production_material(metal_finish)
        mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(mesh)
    for child in get_children():
        if child is MeshInstance3D and String(child.name) == "SignatureBeacon":
            if get_node_or_null("SignatureBeacon") != child:
                child.name = "SigilBeacon"
    root.queue_free()

static func _signature_box_mesh(key: String, size: Vector3) -> BoxMesh:
    if _signature_mesh_cache.has(key):
        return _signature_mesh_cache[key] as BoxMesh
    var mesh := BoxMesh.new()
    mesh.size = size
    _signature_mesh_cache[key] = mesh
    return mesh

static func _signature_sphere_mesh(key: String, radius: float, height: float) -> SphereMesh:
    if _signature_mesh_cache.has(key):
        return _signature_mesh_cache[key] as SphereMesh
    var mesh := SphereMesh.new()
    mesh.radius = radius
    mesh.height = height
    mesh.radial_segments = 10
    mesh.rings = 5
    _signature_mesh_cache[key] = mesh
    return mesh


func _signature_material(color: Color, energy := 2.2) -> StandardMaterial3D:
    var key := "%s|%.3f" % [color.to_html(true), energy]
    if _signature_material_cache.has(key):
        return _signature_material_cache[key] as StandardMaterial3D
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.metallic = 0.24
    mat.roughness = 0.34
    mat.emission_enabled = true
    mat.emission = color
    mat.emission_energy_multiplier = energy
    _signature_material_cache[key] = mat
    return mat

func _add_eye_beacon(color: Color, at: Vector3, size: float) -> void:
    var beacon := MeshInstance3D.new()
    beacon.mesh = _signature_sphere_mesh("beacon_%.3f" % size, size, size * 2.0)
    beacon.name = "SignatureBeacon"
    beacon.position = at
    beacon.material_override = _signature_material(color, 3.2)
    add_child(beacon)

func _add_runner_blades(color: Color) -> void:
    var mat := _signature_material(color, 1.85)
    for side in [-1.0, 1.0]:
        var blade := MeshInstance3D.new()
        # Extend the signature in the ground plane so it reads from the gameplay camera,
        # rather than relying on vertical geometry that collapses in top-down projection.
        blade.mesh = _signature_box_mesh("runner_blade", Vector3(0.060, 0.22, 0.42))
        blade.name = "RunnerBladeL" if side < 0.0 else "RunnerBladeR"
        blade.position = Vector3(side * 0.43, 0.82, 0.02)
        blade.rotation_degrees = Vector3(0.0, side * 18.0, side * -20.0)
        blade.material_override = mat
        add_child(blade)
    _add_eye_beacon(color, Vector3(0.0, 1.54, -0.30), 0.060)

static func _brute_armor_material() -> StandardMaterial3D:
    if _shared_brute_armor_material != null:
        return _shared_brute_armor_material
    _shared_brute_armor_material = StandardMaterial3D.new()
    _shared_brute_armor_material.albedo_color = Color(0.055, 0.072, 0.080)
    _shared_brute_armor_material.metallic = 0.54
    _shared_brute_armor_material.roughness = 0.56
    return _shared_brute_armor_material

func _add_brute_shoulders(color: Color) -> void:
    var armor := _brute_armor_material()
    var accent := _signature_material(color, 1.55)
    for side in [-1.0, 1.0]:
        var plate := MeshInstance3D.new()
        plate.mesh = _signature_box_mesh("brute_plate", Vector3(0.28, 0.12, 0.34))
        plate.name = "BrutePlateL" if side < 0.0 else "BrutePlateR"
        plate.position = Vector3(side * 0.47, 1.12, 0.03)
        plate.rotation_degrees = Vector3(-4.0, side * 7.0, side * -12.0)
        plate.material_override = armor
        add_child(plate)

        var edge := MeshInstance3D.new()
        edge.mesh = _signature_box_mesh("brute_edge", Vector3(0.045, 0.045, 0.26))
        edge.name = "BruteEdgeL" if side < 0.0 else "BruteEdgeR"
        edge.position = Vector3(side * 0.57, 1.14, -0.02)
        edge.rotation_degrees = plate.rotation_degrees
        edge.material_override = accent
        add_child(edge)
    _add_eye_beacon(color, Vector3(0.0, 1.72, -0.34), 0.060)

func _add_elite_crown(color: Color) -> void:
    var mat := _signature_material(color, 1.95)
    for side in [-1.0, 1.0]:
        var fin := MeshInstance3D.new()
        fin.mesh = _signature_box_mesh("elite_fin", Vector3(0.055, 0.38, 0.10))
        fin.name = "EliteFinL" if side < 0.0 else "EliteFinR"
        fin.position = Vector3(side * 0.31, 1.62, 0.06)
        fin.rotation_degrees.z = side * -28.0
        fin.material_override = mat
        add_child(fin)
    _add_eye_beacon(color, Vector3(0.0, 1.70, -0.34), 0.075)

func _boss_accent_color() -> Color:
    match variant:
        "cinder_foundry":
            return Color(1.0, 0.32, 0.08)
        "reactor_core":
            return Color(0.20, 0.96, 0.54)
        "drowned_relay":
            return Color(0.46, 0.64, 1.0)
        _:
            return Color(0.74, 0.40, 1.0)

func _boss_core_color() -> Color:
    match variant:
        "cinder_foundry":
            return Color(1.0, 0.22, 0.025)
        "reactor_core":
            return Color(0.18, 0.95, 0.52)
        "drowned_relay":
            return Color(0.72, 0.88, 1.0)
        _:
            return Color(0.90, 0.76, 1.0)

func _add_boss_frame(color: Color) -> void:
    var mat := _signature_material(color, 1.55)
    for side in [-1.0, 1.0]:
        var wing := MeshInstance3D.new()
        wing.mesh = _signature_box_mesh("boss_wing_premium", Vector3(0.20, 0.34, 0.72))
        wing.name = "BossWingL" if side < 0.0 else "BossWingR"
        wing.position = Vector3(side * 0.84, 1.22, 0.04)
        wing.rotation_degrees = Vector3(0.0, side * 20.0, side * -17.0)
        if variant == "cinder_foundry":
            wing.scale = Vector3(1.28, 0.90, 1.02)
        elif variant == "reactor_core":
            wing.scale = Vector3(0.62, 1.25, 1.22)
        wing.material_override = mat
        add_child(wing)

        var horn := MeshInstance3D.new()
        horn.mesh = _signature_box_mesh("boss_horn_premium", Vector3(0.14, 0.72, 0.25))
        horn.name = "BossHornL" if side < 0.0 else "BossHornR"
        horn.position = Vector3(side * 0.60, 1.92, 0.05)
        horn.rotation_degrees.z = side * -34.0
        if variant == "cinder_foundry":
            horn.position.y = 1.82
            horn.scale = Vector3(1.35, 0.62, 1.28)
        elif variant == "reactor_core":
            horn.position.y = 2.02
            horn.scale = Vector3(0.74, 1.35, 0.74)
        horn.material_override = mat
        add_child(horn)

    var core := MeshInstance3D.new()
    core.mesh = _signature_sphere_mesh("boss_core_premium", 0.18, 0.36)
    core.name = "BossCore"
    core.position = Vector3(0.0, 1.40, -0.52)
    core.material_override = _signature_material(_boss_core_color(), 2.6)
    add_child(core)
    _add_eye_beacon(color, Vector3(0.0, 1.96, -0.50), 0.125)
    _build_boss_presence()

func _add_boss_variant_signature() -> void:
    if variant == "cinder_foundry":
        var armor := _brute_armor_material()
        var ember := _signature_material(Color(1.0, 0.26, 0.03), 2.0)
        for side in [-1.0, 1.0]:
            var stack := MeshInstance3D.new()
            stack.name = "BossVariantForgeStackL" if side < 0.0 else "BossVariantForgeStackR"
            stack.mesh = _signature_box_mesh("forge_stack", Vector3(0.38, 0.26, 0.38))
            stack.position = Vector3(side * 2.15, 1.92, 0.04)
            stack.material_override = armor
            add_child(stack)
            var vent := MeshInstance3D.new()
            vent.name = "BossVariantForgeVentL" if side < 0.0 else "BossVariantForgeVentR"
            vent.mesh = _signature_sphere_mesh("forge_vent_large", 0.23, 0.46)
            vent.position = Vector3(side * 2.15, 2.25, 0.04)
            vent.material_override = ember
            add_child(vent)
    elif variant == "reactor_core":
        var armor := _brute_armor_material()
        var zero := _signature_material(Color(0.10, 0.88, 0.42), 2.0)
        for side in [-1.0, 1.0]:
            var pylon := MeshInstance3D.new()
            pylon.name = "BossVariantZeroPylonL" if side < 0.0 else "BossVariantZeroPylonR"
            pylon.mesh = _signature_box_mesh("zero_pylon", Vector3(0.10, 0.98, 0.10))
            pylon.position = Vector3(side * 2.15, 1.55, 0.04)
            pylon.material_override = armor
            add_child(pylon)
            var orb := MeshInstance3D.new()
            orb.name = "BossVariantZeroOrbL" if side < 0.0 else "BossVariantZeroOrbR"
            orb.mesh = _signature_sphere_mesh("zero_orb_large", 0.22, 0.44)
            orb.position = Vector3(side * 2.15, 2.30, 0.04)
            orb.material_override = zero
            add_child(orb)
    elif variant == "drowned_relay":
        var armor := _brute_armor_material()
        var tide := _signature_material(Color(0.30, 0.58, 1.0), 2.0)
        for side in [-1.0, 1.0]:
            var fin := MeshInstance3D.new()
            fin.name = "BossVariantTideFinL" if side < 0.0 else "BossVariantTideFinR"
            fin.mesh = _signature_box_mesh("tide_fin", Vector3(0.16, 0.92, 0.44))
            fin.position = Vector3(side * 2.02, 1.62, 0.04)
            fin.rotation_degrees.z = side * -14.0
            fin.material_override = armor
            add_child(fin)
            var orb := MeshInstance3D.new()
            orb.name = "BossVariantTideOrbL" if side < 0.0 else "BossVariantTideOrbR"
            orb.mesh = _signature_sphere_mesh("tide_orb", 0.21, 0.42)
            orb.position = Vector3(side * 2.15, 2.30, 0.04)
            orb.material_override = tide
            add_child(orb)

func _build_boss_presence() -> void:
    boss_aura_root = Node3D.new()
    boss_aura_root.name = "BossThreatAura"
    boss_aura_root.position.y = 0.032
    add_child(boss_aura_root)

    boss_aura_inner_material = StandardMaterial3D.new()
    boss_aura_inner_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    boss_aura_inner_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    boss_aura_inner_material.emission_enabled = true

    boss_aura_outer_material = StandardMaterial3D.new()
    boss_aura_outer_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    boss_aura_outer_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    boss_aura_outer_material.emission_enabled = true

    boss_aura_inner = MeshInstance3D.new()
    boss_aura_inner.name = "BossAuraInner"
    boss_aura_inner.mesh = _telegraph_ring_mesh(1.20, true)
    boss_aura_inner.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    boss_aura_inner.material_override = boss_aura_inner_material
    boss_aura_root.add_child(boss_aura_inner)

    boss_aura_outer = MeshInstance3D.new()
    boss_aura_outer.name = "BossAuraOuter"
    boss_aura_outer.mesh = _telegraph_ring_mesh(1.68, true)
    boss_aura_outer.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    boss_aura_outer.material_override = boss_aura_outer_material
    boss_aura_root.add_child(boss_aura_outer)

    var tick_mesh := _signature_box_mesh("boss_aura_tick", Vector3(0.080, 0.018, 0.36))
    for index in range(4):
        var tick := MeshInstance3D.new()
        tick.name = "BossAuraTick_%d" % index
        tick.mesh = tick_mesh
        var angle := float(index) * PI * 0.5
        tick.position = Vector3(sin(angle) * 1.68, 0.006, cos(angle) * 1.68)
        tick.rotation.y = angle
        tick.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        tick.material_override = boss_aura_inner_material
        boss_aura_root.add_child(tick)

    _refresh_boss_presence_style()

func _boss_phase_color(phase: int) -> Color:
    match variant:
        "cinder_foundry":
            if phase == 2:
                return Color(1.0, 0.16, 0.02)
            if phase >= 3:
                return Color(1.0, 0.66, 0.12)
            return Color(1.0, 0.40, 0.04)
        "reactor_core":
            if phase == 2:
                return Color(0.08, 0.82, 0.92)
            if phase >= 3:
                return Color(0.86, 0.26, 1.0)
            return Color(0.22, 1.0, 0.58)
        "drowned_relay":
            if phase == 2:
                return Color(0.64, 0.42, 1.0)
            if phase >= 3:
                return Color(0.86, 0.92, 1.0)
            return Color(0.42, 0.56, 1.0)
        _:
            if phase == 2:
                return Color(1.0, 0.28, 0.72)
            if phase >= 3:
                return Color(0.96, 0.96, 1.0)
            return Color(0.72, 0.36, 1.0)

func _refresh_boss_presence_style() -> void:
    if boss_aura_inner_material == null or boss_aura_outer_material == null:
        return
    var phase_color := _boss_phase_color(boss_phase)

    var inner_color := phase_color
    inner_color.a = 0.78
    boss_aura_inner_material.albedo_color = inner_color
    boss_aura_inner_material.emission = phase_color
    boss_aura_inner_material.emission_energy_multiplier = 2.8 + float(boss_phase) * 0.55

    var outer_color := phase_color.lightened(0.12)
    outer_color.a = 0.32
    boss_aura_outer_material.albedo_color = outer_color
    boss_aura_outer_material.emission = phase_color
    boss_aura_outer_material.emission_energy_multiplier = 1.25 + float(boss_phase) * 0.38

func _update_boss_presence(delta: float) -> void:
    if boss_aura_root == null:
        return
    boss_presence_clock += maxf(delta, 0.0)
    boss_aura_root.rotation.y += delta * (0.42 + float(boss_phase) * 0.10)
    var pulse := 0.5 + 0.5 * sin(boss_presence_clock * (2.8 + float(boss_phase) * 0.35))
    if boss_aura_inner != null:
        var inner_scale := 0.96 + pulse * 0.075
        boss_aura_inner.scale = Vector3.ONE * inner_scale
    if boss_aura_outer != null:
        var outer_scale := 1.035 - pulse * 0.035
        boss_aura_outer.scale = Vector3.ONE * outer_scale
    if boss_aura_inner_material != null:
        boss_aura_inner_material.emission_energy_multiplier = 2.8 + float(boss_phase) * 0.55 + pulse * 0.55
    if boss_aura_outer_material != null:
        boss_aura_outer_material.emission_energy_multiplier = 1.25 + float(boss_phase) * 0.38 + pulse * 0.22

func _melee_attack_animation_range() -> float:
    return _contact_attack_range() + 0.08

func _update_authored_animation(distance: float) -> void:
    if authored_anim == null or dead:
        return
    if kind != "harrier" and distance <= _melee_attack_animation_range() and authored_anim.has_animation("Idle_Attack"):
        _play_authored("Idle_Attack")
        return
    if kind in ["runner", "elite", "boss"] and authored_anim.has_animation("Run_Arms"):
        _play_authored("Run_Arms")
    else:
        _play_authored("Walk")

    # Slow / standoff movement must slow the imported legs too. Keep the boss'
    # heavyweight gait deliberately slower without changing its navigation.
    var planar_speed := Vector2(velocity.x, velocity.z).length()
    var pace := clampf(planar_speed / maxf(move_speed, 0.01), 0.40, 1.16)
    if kind == "boss":
        pace *= 0.82
    elif kind == "brute":
        pace *= 0.90
    authored_anim.speed_scale = move_toward(authored_anim.speed_scale, pace, 0.22)

func _play_authored(name: String) -> void:
    if authored_anim == null or not authored_anim.has_animation(name):
        return
    if name != "Run_Arms" and name != "Walk":
        authored_anim.speed_scale = 1.0
    if current_anim == name:
        return
    current_anim = name
    authored_anim.play(name, 0.10)

func _flash(critical := false, killed := false) -> void:
    _play_hit_reaction(critical, killed)
