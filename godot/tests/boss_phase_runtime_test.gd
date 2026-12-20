extends SceneTree

const ENEMY_SCRIPT := preload("res://scripts/Enemy.gd")

func _initialize() -> void:
    var root := Node3D.new()
    get_root().add_child(root)
    current_scene = root

    var target := Node3D.new()
    root.add_child(target)

    var boss := ENEMY_SCRIPT.new()
    boss.configure("boss", 1.0, target)
    boss.process_mode = Node.PROCESS_MODE_DISABLED
    boss.spawn_secondary_fx = false
    root.add_child(boss)
    await process_frame

    if not boss.has_method("_update_boss_phase"):
        push_error("Boss runtime phase API is missing")
        quit(1)
        return

    if boss.boss_aura_root == null or boss.boss_aura_inner_material == null or boss.boss_aura_outer_material == null:
        push_error("Boss premium threat aura did not initialize")
        quit(1)
        return
    if boss.boss_aura_inner == null or boss.boss_aura_outer == null:
        push_error("Boss threat aura ring layers are missing")
        quit(1)
        return
    if absf(boss.boss_aura_inner.rotation_degrees.x) > 0.01 or absf(boss.boss_aura_outer.rotation_degrees.x) > 0.01:
        push_error("Boss threat aura rings must remain aligned with the arena floor")
        quit(1)
        return
    var phase1_aura_color: Color = boss.boss_aura_inner_material.emission

    var phase_events: Array[int] = []
    boss.boss_phase_changed.connect(func(phase: int, _at: Vector3) -> void: phase_events.append(phase))

    var phase1_speed: float = boss.move_speed
    var phase1_damage: float = boss.contact_damage

    boss.health = boss.max_health * 0.60
    boss._update_boss_phase()
    if boss.boss_phase != 2:
        push_error("Boss did not enter phase II below 65% health")
        quit(1)
        return
    if boss.move_speed <= phase1_speed or boss.contact_damage <= phase1_damage:
        push_error("Boss phase II did not escalate movement and damage")
        quit(1)
        return
    if phase_events != [2]:
        push_error("Boss phase II transition event was not emitted exactly once")
        quit(1)
        return
    if boss._boss_aftershock_count() != 1:
        push_error("Boss phase II did not unlock one telegraphed aftershock")
        quit(1)
        return

    var phase2_speed: float = boss.move_speed
    var phase2_damage: float = boss.contact_damage
    boss.health = boss.max_health * 0.25
    boss._update_boss_phase()
    if boss.boss_phase != 3:
        push_error("Boss did not enter phase III below 30% health")
        quit(1)
        return
    if boss.move_speed <= phase2_speed or boss.contact_damage <= phase2_damage:
        push_error("Boss phase III did not escalate movement and damage")
        quit(1)
        return
    if phase_events != [2, 3]:
        push_error("Boss phase III transition event was not emitted exactly once")
        quit(1)
        return
    if boss._boss_aftershock_count() != 2:
        push_error("Boss phase III did not escalate to two telegraphed aftershocks")
        quit(1)
        return

    var phase3_aura_color: Color = boss.boss_aura_inner_material.emission
    if phase3_aura_color.is_equal_approx(phase1_aura_color):
        push_error("Boss phase escalation did not recolor threat aura")
        quit(1)
        return
    boss._update_boss_presence(0.16)
    if boss.boss_aura_root.rotation.y <= 0.0:
        push_error("Boss threat aura is not rotating")
        quit(1)
        return

    if boss._boss_slam_windup() >= 0.68 or boss._boss_slam_cooldown() >= 4.1:
        push_error("Boss phase III did not accelerate slam cadence")
        quit(1)
        return

    var default_phase1_speed := phase1_speed
    var default_phase1_damage := phase1_damage
    var variant_colors := {}
    var variant_required_nodes := {
        "quarantine_yard": [],
        "cinder_foundry": ["BossVariantForgeStackL", "BossVariantForgeVentL", "BossVariantForgeVentR"],
        "reactor_core": ["BossVariantZeroPylonL", "BossVariantZeroOrbL", "BossVariantZeroOrbR"],
        "drowned_relay": ["BossVariantTideFinL", "BossVariantTideFinR", "BossVariantTideOrbL", "BossVariantTideOrbR"]
    }
    for variant_id in variant_required_nodes.keys():
        var variant_boss := ENEMY_SCRIPT.new()
        variant_boss.configure("boss", 1.0, target, String(variant_id))
        variant_boss.process_mode = Node.PROCESS_MODE_DISABLED
        variant_boss.spawn_secondary_fx = false
        root.add_child(variant_boss)
        await process_frame
        if variant_boss.boss_aura_inner_material == null:
            push_error("Boss variant %s has no phase aura" % variant_id)
            quit(1)
            return
        var color_key := variant_boss.boss_aura_inner_material.emission.to_html()
        if variant_colors.has(color_key):
            push_error("Boss variants %s and %s share the same phase-I aura color" % [variant_colors[color_key], variant_id])
            quit(1)
            return
        variant_colors[color_key] = String(variant_id)
        if String(variant_id) == "cinder_foundry":
            if variant_boss.contact_damage <= default_phase1_damage or variant_boss._boss_slam_cooldown() >= 4.1:
                push_error("Forge Tyrant variant did not trade speed for heavier, faster slams")
                quit(1)
                return
        elif String(variant_id) == "reactor_core":
            if variant_boss.move_speed <= default_phase1_speed:
                push_error("Zero Core variant did not gain chase speed")
                quit(1)
                return
            variant_boss.health = variant_boss.max_health * 0.60
            variant_boss._update_boss_phase()
            if variant_boss._boss_aftershock_count() < 2:
                push_error("Zero Core variant did not add an extra phase-II aftershock")
                quit(1)
                return
        elif String(variant_id) == "drowned_relay":
            if variant_boss.move_speed <= default_phase1_speed:
                push_error("Abyssal Warden variant did not gain chase speed")
                quit(1)
                return
            variant_boss.health = variant_boss.max_health * 0.25
            variant_boss._update_boss_phase()
            if variant_boss._boss_aftershock_count() < 3:
                push_error("Abyssal Warden variant did not add a third phase-III aftershock")
                quit(1)
                return
        for node_name in variant_required_nodes[variant_id]:
            if variant_boss.get_node_or_null(String(node_name)) == null:
                push_error("Boss variant %s is missing %s" % [variant_id, node_name])
                quit(1)
                return
        if variant_id != "cinder_foundry" and variant_boss.get_node_or_null("BossVariantForgeVentL") != null:
            push_error("Non-forge boss unexpectedly carries forge vents")
            quit(1)
            return
        variant_boss.queue_free()

    print("Deadline Zero boss phase runtime: OK")
    quit(0)
