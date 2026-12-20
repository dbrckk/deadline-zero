extends Node3D

const HAPTICS := preload("res://scripts/Haptics.gd")

var player: DZPlayer
var camera: Camera3D
var hud: DZHud
var spawn_clock := 0.0
var next_boss_time := 75.0
var boss_banner_timer := 0.0
var boss_defeat_relief_left := 0.0
var victory_pending := false
var victory_beat_left := 0.0
var victory_focus_position := Vector3.ZERO
var victory_focus_valid := false
var sector_surge_clock := SECTOR_SURGE_FIRST_DELAY
var sector_surge_banner_left := 0.0
var max_enemies := 110
var elapsed := 0.0
var kills := 0
var level := 1
var xp := 0
var xp_next := 10
var game_over := false
var stage_id := ""
var stage: Dictionary = {}
var stage_boss_spawned := false
var run_won := false
var pending_upgrades: Array = []
var touch_id := -1
var touch_origin := Vector2.ZERO
var last_touch_direction := Vector2.ZERO
var last_dash_tap_time := -10000
var last_dash_tap_position := Vector2.ZERO
var camera_kick := 0.0
var camera_kick_phase := 0.0
var kill_chain := 0
var kill_chain_left := 0.0
var camera_look_ahead := Vector3.ZERO
var camera_focus_position := Vector3(0.0, 0.65, 0.0)
var impact_fov_pulse := 0.0
var hit_freeze_left := 0.0
var boss_reveal_target: DZEnemy
var boss_reveal_left := 0.0
var current_boss: DZEnemy
var impact_audio: AudioStreamPlayer
var impact_audio_voices: Array[AudioStreamPlayer] = []
var impact_voice_index := 0
var boss_audio: AudioStreamPlayer
var ui_audio_voices: Array[AudioStreamPlayer] = []
var extra_audio_voices: Array[AudioStreamPlayer] = []
var extra_audio_index := 0
var ambience_audio: AudioStreamPlayer
var ui_audio_index := 0
var ui_audio_streams := {}
var music_audio: AudioStreamPlayer
var music_pressure_audio: AudioStreamPlayer
var music_duck_tween: Tween
var music_end_tween: Tween
var impact_streams := {}
var enemy_spatial_index := DZSpatialHash.new(4.0)
var last_player_health := -1.0
var run_director := DZRunDirector.new()
var spawn_rng := RandomNumberGenerator.new()
var director_profile: Dictionary = {}
var hud_refresh_clock := 0.0
var threat_indicator_refresh_clock := 0.0
var director_refresh_clock := 0.0
var haptics_enabled := true
var reduced_flashes := false
var camera_shake_enabled := true
var hit_stop_enabled := true
var onboarding_hint_active := true
var onboarding_hint_left := 4.8
var debug_perf_probe_clock := 5.0
var debug_frame_last_ticks_us := 0
var debug_frame_write_index := 0
var debug_frame_samples_us: Array[int] = []
# Live threat lighting reuses the arena's existing industrial GLB PBR lenses,
# emergency pools and lamps: no extra lights, meshes or per-frame allocations.
var alert_lens_material: StandardMaterial3D
var alert_warm_pool_material: ShaderMaterial
var alert_beacon_material: StandardMaterial3D
var emergency_rim_lights: Array[OmniLight3D] = []
var alert_refresh_clock := 0.0
var sector_landmark_materials: Array[StandardMaterial3D] = []
var visual_theme: Dictionary = {}
var lighting: DZLightingDirector
var post_grade: DZPostGrade
const SECTOR_LANDMARK_BASE_ENERGY := 2.15

const SETTINGS_PATH := "user://deadline-zero-settings.cfg"
const TOUCH_STICK_RADIUS := 90.0
const TOUCH_STICK_DEADZONE := 10.0
const DASH_DOUBLE_TAP_WINDOW_MS := 270
const DASH_DOUBLE_TAP_RADIUS := 64.0
const BOSS_REVEAL_DURATION := 1.15
const BOSS_REVEAL_FOCUS := 0.58
const BOSS_INTERVAL := 75.0
const BOSS_RETRY_DELAY := 15.0
const BOSS_REVEAL_FOV_DELTA := 5.5
const CAMERA_BASE_HEIGHT := 19.0
const CAMERA_BASE_TRAIL := 14.0
const CAMERA_BASE_FOV := 60.0
const CAMERA_LOOK_AHEAD_MAX := 0.9
const CAMERA_LOOK_AHEAD_RESPONSE := 7.5
const CAMERA_FOCUS_RESPONSE := 9.0
const CAMERA_REVEAL_HEIGHT := 21.0
const CAMERA_REVEAL_TRAIL := 15.5
const KILL_CHAIN_WINDOW := 1.8
const SECTOR_SURGE_FIRST_DELAY := 28.0
const SECTOR_SURGE_INTERVAL := 46.0
const SECTOR_SURGE_BANNER_SECONDS := 2.4
const HUD_REFRESH_INTERVAL := 0.10
const MUSIC_BASE_DB := -20.0
const MUSIC_DUCK_DB := -27.0
const MUSIC_PRESSURE_BREACH_DB := -48.0
const MUSIC_PRESSURE_BOSS_DB := -11.0
const MUSIC_PRESSURE_RELIEF_DB := -34.0
const BOSS_DEFEAT_RELIEF_DURATION := 2.2
const VICTORY_BEAT_SECONDS := 1.05
const MUSIC_GAME_OVER_DB := -32.0
const SPAWN_ARENA_HALF_EXTENT := 34.0
const THREAT_INDICATOR_REFRESH_INTERVAL := 0.10
const DIRECTOR_REFRESH_INTERVAL := 0.25
const ALERT_LIGHT_REFRESH_INTERVAL := 0.12
const DEBUG_PERF_PROBE_INTERVAL := 5.0
const DEBUG_FRAME_SAMPLE_CAP := 240
const DEBUG_FRAME_HITCH_THRESHOLD_US := 33333

func _ready() -> void:
    randomize()
    spawn_rng.randomize()
    if DZRunSession.active:
        stage_id = DZRunSession.stage_id
    else:
        stage_id = DZStageCatalog.first_id()
    stage = DZStageCatalog.stage(stage_id)
    run_director.configure_stage(stage)
    director_profile = run_director.profile(elapsed, level)
    max_enemies = int(director_profile["max_enemies"])
    _ensure_audio_buses()
    _build_world()

    player = DZPlayer.new()
    if DZRunSession.active:
        player.configure_loadout(
            DZRunSession.hero_id,
            DZRunSession.weapon_id,
            DZRunSession.hero_level,
            DZRunSession.weapon_level
        )
    add_child(player)
    _build_sector_hazards()
    if player.shot_audio != null:
        player.shot_audio.bus = "SFX"
    player.global_position = Vector3.ZERO
    player.health_changed.connect(_on_health_changed)
    player.died.connect(_on_player_died)

    camera = Camera3D.new()
    camera.current = true
    camera.fov = CAMERA_BASE_FOV
    add_child(camera)
    camera.global_position = Vector3(0.0, CAMERA_BASE_HEIGHT, CAMERA_BASE_TRAIL)
    camera.look_at(Vector3(0.0, 0.6, 0.0), Vector3.UP)
    camera_focus_position = Vector3(0.0, 0.65, 0.0)

    hud = DZHud.new()
    add_child(hud)
    hud.apply_stage_accent(Color(stage.get("ui_accent", Color(0.18, 0.82, 1.0))))
    hud.upgrade_chosen.connect(_on_upgrade_chosen)
    hud.restart_requested.connect(_on_restart_requested)
    hud.next_sector_requested.connect(_on_next_sector_requested)
    hud.camp_requested.connect(_on_camp_requested)
    hud.pause_requested.connect(_on_pause_requested)
    hud.resume_requested.connect(_on_resume_requested)
    hud.master_volume_changed.connect(_on_master_volume_changed)
    hud.sfx_volume_changed.connect(_on_sfx_volume_changed)
    hud.music_volume_changed.connect(_on_music_volume_changed)
    hud.haptics_changed.connect(_on_haptics_changed)
    hud.reduced_flashes_changed.connect(_on_reduced_flashes_changed)
    hud.camera_shake_changed.connect(_on_camera_shake_changed)
    hud.hit_stop_changed.connect(_on_hit_stop_changed)
    _load_audio_settings()
    _update_world_alert_lighting()
    last_player_health = player.health
    hud.set_health(player.health, player.max_health)
    hud.set_progress(xp, xp_next, level, kills, elapsed, get_tree().get_node_count_in_group("enemies"))
    hud.set_wave_phase(_wave_phase_text())
    hud.show_onboarding_hint()
    _build_combat_audio()

    for opening_kind in run_director.opening_roster():
        _spawn_enemy(String(opening_kind))

func _process(delta: float) -> void:
    if OS.is_debug_build():
        # Measure monotonic wall-clock frame intervals, not Engine.time_scale's
        # deliberately slowed hit-stop delta. Ignore app background/resume gaps.
        var ticks_us := Time.get_ticks_usec()
        if debug_frame_last_ticks_us > 0:
            _record_debug_frame_interval_us(ticks_us - debug_frame_last_ticks_us)
        debug_frame_last_ticks_us = ticks_us
        debug_perf_probe_clock = maxf(0.0, debug_perf_probe_clock - maxf(delta, 0.0))
        if debug_perf_probe_clock <= 0.0:
            debug_perf_probe_clock = DEBUG_PERF_PROBE_INTERVAL
            _emit_debug_perf_probe()

    alert_refresh_clock -= maxf(delta, 0.0)
    if alert_refresh_clock <= 0.0 and not game_over:
        alert_refresh_clock = ALERT_LIGHT_REFRESH_INTERVAL
        _update_world_alert_lighting()

    if hit_freeze_left > 0.0:
        var real_delta := DZCombatFeel.unscaled_delta(delta, Engine.time_scale)
        hit_freeze_left = maxf(0.0, hit_freeze_left - real_delta)
        Engine.time_scale = 0.12 if hit_freeze_left > 0.0 else 1.0
    else:
        Engine.time_scale = 1.0

    if kill_chain_left > 0.0:
        kill_chain_left = maxf(0.0, kill_chain_left - maxf(delta, 0.0))
        if kill_chain_left <= 0.0:
            kill_chain = 0
            if hud != null:
                hud.clear_kill_chain()
    camera_kick = move_toward(camera_kick, 0.0, delta * 0.95)
    camera_kick_phase += delta * 38.0
    impact_fov_pulse = move_toward(impact_fov_pulse, 0.0, delta * 4.8)

    if onboarding_hint_active and not game_over:
        onboarding_hint_left = maxf(0.0, onboarding_hint_left - maxf(delta, 0.0))
        if onboarding_hint_left <= 0.0 or (player != null and player.velocity.length_squared() > 0.16):
            _dismiss_onboarding_hint()

    if player and is_instance_valid(player):
        # Inertial look-ahead prevents camera hunting as the survivor rapidly
        # changes strafe directions in a dense melee.
        camera_look_ahead = _camera_smooth_vector(camera_look_ahead,
            _camera_motion_look_ahead(player.velocity), delta, CAMERA_LOOK_AHEAD_RESPONSE)
        var movement_look_ahead := camera_look_ahead
        var focus_point := player.global_position + Vector3(0.0, 0.65, 0.0) + movement_look_ahead * 0.72
        var desired := player.global_position + Vector3(0.0, CAMERA_BASE_HEIGHT, CAMERA_BASE_TRAIL) + movement_look_ahead * 0.42
        var target_fov := CAMERA_BASE_FOV

        if victory_pending and victory_focus_valid and victory_beat_left > 0.0:
            boss_reveal_left = 0.0
            boss_reveal_target = null
            var victory_progress: float = 1.0 - clampf(victory_beat_left / VICTORY_BEAT_SECONDS, 0.0, 1.0)
            var victory_envelope: float = sin(victory_progress * PI)
            var victory_midpoint: Vector3 = player.global_position.lerp(victory_focus_position, 0.56)
            focus_point = focus_point.lerp(victory_midpoint + Vector3(0.0, 0.66, 0.0), victory_envelope * 0.82)
            desired = desired.lerp(victory_midpoint + Vector3(0.0, 17.4, 12.4), victory_envelope * 0.50)
            target_fov = CAMERA_BASE_FOV + 3.4 * victory_envelope
        elif boss_reveal_left > 0.0 and boss_reveal_target != null and is_instance_valid(boss_reveal_target) and not boss_reveal_target.dead:
            boss_reveal_left = max(0.0, boss_reveal_left - delta)
            var normalized: float = clampf(boss_reveal_left / BOSS_REVEAL_DURATION, 0.0, 1.0)
            var envelope: float = sin((1.0 - normalized) * PI)
            var midpoint: Vector3 = player.global_position.lerp(boss_reveal_target.global_position, BOSS_REVEAL_FOCUS)
            focus_point = focus_point.lerp(midpoint + Vector3(0.0, 0.78, 0.0), envelope)
            desired = desired.lerp(midpoint + Vector3(0.0, CAMERA_REVEAL_HEIGHT, CAMERA_REVEAL_TRAIL), envelope * 0.72)
            target_fov = CAMERA_BASE_FOV + BOSS_REVEAL_FOV_DELTA * envelope
        else:
            boss_reveal_left = 0.0
            boss_reveal_target = null

        target_fov += impact_fov_pulse

        var kick_offset := Vector3(sin(camera_kick_phase), 0.0, cos(camera_kick_phase * 1.27)) * camera_kick
        camera.global_position = camera.global_position.lerp(desired + kick_offset, 1.0 - exp(-delta * 4.5))
        camera.fov = lerpf(camera.fov, target_fov, 1.0 - exp(-delta * 5.5))
        # Smooth the *look-at point* independently of camera translation. An
        # instantaneous look_at was rotating the view abruptly on player turns
        # and boss reveal, even though its position and FOV were interpolated.
        camera_focus_position = _camera_smooth_vector(camera_focus_position,
            focus_point, delta, CAMERA_FOCUS_RESPONSE)
        camera.look_at(camera_focus_position, Vector3.UP)
        threat_indicator_refresh_clock -= delta
        if threat_indicator_refresh_clock <= 0.0:
            threat_indicator_refresh_clock = THREAT_INDICATOR_REFRESH_INTERVAL
            _update_offscreen_threat_indicator()

func _update_world_alert_lighting() -> void:
    # Cinematic scene response follows real director time and boss pressure.
    # The light bar is a real Blender mesh with one shared textured PBR lens,
    # and existing additive ground pools remain shadowless.
    var pressure := clampf(maxf(elapsed - 25.0, 0.0) / 240.0, 0.0, 0.76)
    if _has_active_boss():
        pressure = 1.0
    elif boss_defeat_relief_left > 0.0:
        pressure = 0.08

    # Slow, restrained breathing signal, not a flash/strobe. Accessibility:
    # reduced_flashes keeps the threat color but removes its modulation.
    var pulse := 1.0 if reduced_flashes else 0.88 + 0.12 * (0.5 + 0.5 * sin(elapsed * 3.1))
    if alert_lens_material != null:
        alert_lens_material.albedo_color = Color(0.12, 0.40, 0.52).lerp(
            Color(0.68, 0.11, 0.035), pressure
        )
        alert_lens_material.emission = Color(0.055, 0.48, 0.76).lerp(
            Color(0.94, 0.12, 0.022), pressure
        )
        alert_lens_material.emission_energy_multiplier = lerpf(1.8, 2.55, pressure) * pulse
    if alert_warm_pool_material != null:
        alert_warm_pool_material.set_shader_parameter("tint", Color(
            1.0, 0.18, 0.035, (0.18 + 0.08 * pressure) * pulse
        ))
    if alert_beacon_material != null:
        alert_beacon_material.emission_energy_multiplier = lerpf(3.2, 4.0, pressure) * pulse
    if lighting != null:
        lighting.update(elapsed, pressure, _has_active_boss(), boss_defeat_relief_left)
    if post_grade != null:
        post_grade.set_pressure(pressure)
    for index in range(sector_landmark_materials.size()):
        var landmark_material := sector_landmark_materials[index]
        if landmark_material != null:
            var landmark_pulse := 1.0 if reduced_flashes else 0.90 + 0.10 * (0.5 + 0.5 * sin(elapsed * 2.3 + float(index) * 1.7))
            landmark_material.emission_energy_multiplier = SECTOR_LANDMARK_BASE_ENERGY * landmark_pulse

func _camera_smooth_vector(previous: Vector3, desired: Vector3, delta: float, response: float) -> Vector3:
    return previous.lerp(desired, 1.0 - exp(-maxf(delta, 0.0) * response))

func _camera_motion_look_ahead(velocity: Vector3) -> Vector3:
    var planar := Vector3(velocity.x, 0.0, velocity.z)
    var speed := planar.length()
    if speed <= 0.05:
        return Vector3.ZERO
    return planar / speed * minf(speed * 0.24, CAMERA_LOOK_AHEAD_MAX)

func _record_debug_frame_interval_us(interval_us: int) -> void:
    # Fixed 240-sample ring buffer: no unbounded allocations or per-frame
    # sorting. Unrealistic gaps are typically lifecycle transitions.
    if interval_us <= 0 or interval_us > 250000:
        return
    if debug_frame_samples_us.size() < DEBUG_FRAME_SAMPLE_CAP:
        debug_frame_samples_us.append(interval_us)
    else:
        debug_frame_samples_us[debug_frame_write_index] = interval_us
    debug_frame_write_index = (debug_frame_write_index + 1) % DEBUG_FRAME_SAMPLE_CAP

func _debug_frame_pacing() -> Dictionary:
    if debug_frame_samples_us.is_empty():
        return {"p95_ms": 0.0, "max_ms": 0.0, "hitch_pct": 0.0, "samples": 0}
    # Sorting only at the 5-second telemetry snapshot, never every frame.
    var sorted_samples := debug_frame_samples_us.duplicate()
    sorted_samples.sort()
    var count := sorted_samples.size()
    var p95_index := clampi(int(ceil(float(count) * 0.95)) - 1, 0, count - 1)
    var hitches := 0
    for interval_us in sorted_samples:
        if interval_us > DEBUG_FRAME_HITCH_THRESHOLD_US:
            hitches += 1
    return {
        "p95_ms": float(sorted_samples[p95_index]) / 1000.0,
        "max_ms": float(sorted_samples[count - 1]) / 1000.0,
        "hitch_pct": float(hitches) * 100.0 / float(count),
        "samples": count
    }

func _performance_snapshot() -> Dictionary:
    var pacing := _debug_frame_pacing()
    return {
        "fps": float(Engine.get_frames_per_second()),
        "frame_p95_ms": float(pacing["p95_ms"]),
        "frame_max_ms": float(pacing["max_ms"]),
        "frame_hitch_pct": float(pacing["hitch_pct"]),
        "frame_samples": int(pacing["samples"]),
        "memory_bytes": int(Performance.get_monitor(Performance.MEMORY_STATIC)),
        "enemies": get_tree().get_node_count_in_group("enemies"),
        "projectiles": get_tree().get_node_count_in_group("projectiles"),
        "hostile_projectiles": get_tree().get_node_count_in_group("hostile_projectiles"),
        "xp_orbs": get_tree().get_node_count_in_group("xp_orbs"),
        "elapsed": elapsed
    }

func _emit_debug_perf_probe() -> void:
    var snapshot := _performance_snapshot()
    print(
        "DZ_PERF fps=%.1f p95_ms=%.1f max_ms=%.1f hitch_pct=%.1f samples=%d mem_mb=%.1f enemies=%d projectiles=%d hostile=%d xp=%d elapsed=%.1f"
        % [
            float(snapshot["fps"]),
            float(snapshot["frame_p95_ms"]),
            float(snapshot["frame_max_ms"]),
            float(snapshot["frame_hitch_pct"]),
            int(snapshot["frame_samples"]),
            float(snapshot["memory_bytes"]) / (1024.0 * 1024.0),
            int(snapshot["enemies"]),
            int(snapshot["projectiles"]),
            int(snapshot["hostile_projectiles"]),
            int(snapshot["xp_orbs"]),
            float(snapshot["elapsed"])
        ]
    )

func _physics_process(delta: float) -> void:
    if game_over:
        return
    elapsed += delta
    director_refresh_clock -= delta
    if director_refresh_clock <= 0.0:
        director_refresh_clock = DIRECTOR_REFRESH_INTERVAL
        director_profile = run_director.profile(elapsed, level)
        max_enemies = int(director_profile["max_enemies"])
    boss_banner_timer = max(0.0, boss_banner_timer - delta)
    boss_defeat_relief_left = maxf(0.0, boss_defeat_relief_left - delta)
    sector_surge_banner_left = maxf(0.0, sector_surge_banner_left - delta)
    if not stage_boss_spawned:
        sector_surge_clock -= delta
        if sector_surge_clock <= 0.0:
            sector_surge_clock += SECTOR_SURGE_INTERVAL
            _trigger_sector_surge()
    _update_music_pressure(delta)
    if elapsed >= next_boss_time and _has_active_boss():
        next_boss_time = elapsed + BOSS_RETRY_DELAY
    if not stage_boss_spawned and elapsed >= float(stage["boss_at"]):
        stage_boss_spawned = true
        spawn_clock = 999.0
        boss_banner_timer = 3.2
        _spawn_enemy(String(stage["boss_kind"]))
    if victory_pending:
        victory_beat_left = maxf(0.0, victory_beat_left - delta)
        if victory_beat_left <= 0.0:
            _finish_run(true)
        return
    if stage_boss_spawned and current_boss != null and is_instance_valid(current_boss) and current_boss.dead:
        victory_pending = true
        victory_beat_left = maxf(0.0, VICTORY_BEAT_SECONDS - delta)
        victory_focus_position = current_boss.global_position
        victory_focus_valid = true
        _begin_victory_beat()
        if victory_beat_left <= 0.0:
            _finish_run(true)
        return

    if not stage_boss_spawned:
        spawn_clock -= delta
        if spawn_clock <= 0.0:
            var batch := int(director_profile["batch_size"])
            for i in range(batch):
                _spawn_enemy()
            spawn_clock = float(director_profile["spawn_interval"])
    var enemies := get_tree().get_nodes_in_group("enemies")
    enemy_spatial_index.rebuild(enemies)
    hud_refresh_clock -= delta
    if hud_refresh_clock <= 0.0:
        hud_refresh_clock = HUD_REFRESH_INTERVAL
        hud.set_progress(xp, xp_next, level, kills, elapsed, enemies.size())
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _try_player_dash(input_hint: Vector2 = Vector2.ZERO) -> bool:
    if player == null or not player.request_dash(input_hint):
        return false
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.06)
    _play_ui_audio("dash")
    return true

func _dismiss_onboarding_hint() -> void:
    if not onboarding_hint_active:
        return
    onboarding_hint_active = false
    onboarding_hint_left = 0.0
    if hud != null:
        hud.hide_onboarding_hint()

func _unhandled_input(event: InputEvent) -> void:
    if player == null or game_over or not pending_upgrades.is_empty() or get_tree().paused:
        return
    if event is InputEventKey:
        var key_event := event as InputEventKey
        if key_event.pressed and not key_event.echo and key_event.keycode == KEY_SPACE:
            if _try_player_dash():
                get_viewport().set_input_as_handled()
            return
    if event is InputEventScreenTouch:
        var touch := event as InputEventScreenTouch
        var visible_rect := get_viewport().get_visible_rect()
        if touch.pressed and touch.position.x < visible_rect.size.x * 0.60 and touch.position.y > visible_rect.size.y * 0.20 and touch_id < 0:
            var now_msec := Time.get_ticks_msec()
            if now_msec - last_dash_tap_time <= DASH_DOUBLE_TAP_WINDOW_MS and touch.position.distance_to(last_dash_tap_position) <= DASH_DOUBLE_TAP_RADIUS:
                _try_player_dash(last_touch_direction)
                last_dash_tap_time = -10000
            else:
                last_dash_tap_time = now_msec
                last_dash_tap_position = touch.position
            touch_id = touch.index
            touch_origin = touch.position
            if hud != null:
                hud.show_touch_stick(touch_origin)
        elif not touch.pressed and touch.index == touch_id:
            touch_id = -1
            player.set_touch_move(Vector2.ZERO)
            if hud != null:
                hud.hide_touch_stick()
    elif event is InputEventScreenDrag:
        var drag := event as InputEventScreenDrag
        if drag.index == touch_id:
            var vector := _touch_input_vector(drag.position)
            player.set_touch_move(vector)
            if vector.length_squared() > 0.04:
                _dismiss_onboarding_hint()
                last_touch_direction = vector
                last_dash_tap_time = -10000
            if hud != null:
                hud.update_touch_stick(touch_origin, vector)

func _touch_input_vector(current_position: Vector2) -> Vector2:
    var delta := current_position - touch_origin
    var distance := delta.length()
    if distance <= TOUCH_STICK_DEADZONE:
        return Vector2.ZERO
    var strength := clampf(
        (distance - TOUCH_STICK_DEADZONE) / maxf(TOUCH_STICK_RADIUS - TOUCH_STICK_DEADZONE, 0.001),
        0.0,
        1.0
    )
    return delta.normalized() * strength

func _music_pressure_target_db() -> float:
    if boss_defeat_relief_left > 0.0:
        return MUSIC_PRESSURE_RELIEF_DB
    if _has_active_boss():
        return MUSIC_PRESSURE_BOSS_DB
    match String(director_profile.get("phase", "BREACH")):
        "SURGE":
            return -31.0
        "PRESSURE":
            return -24.0
        "OVERRUN":
            return -18.0
        "EXTINCTION":
            return -13.0
        _:
            return MUSIC_PRESSURE_BREACH_DB

func _update_music_pressure(delta: float) -> void:
    if music_pressure_audio == null or music_pressure_audio.stream == null:
        return
    music_pressure_audio.volume_db = move_toward(
        music_pressure_audio.volume_db,
        _music_pressure_target_db(),
        maxf(delta, 0.0) * 8.0
    )

func _has_active_boss() -> bool:
    return current_boss != null and is_instance_valid(current_boss) and not current_boss.dead

func query_enemies_near(position: Vector3, radius: float) -> Array:
    return enemy_spatial_index.query(position, radius)

func query_enemies_near_into(position: Vector3, radius: float, result: Array) -> void:
    # Enemy steering runs for every live zombie on every physics frame.
    # Fill its actor-owned scratch Array directly instead of allocating one
    # short-lived neighbor Array per actor per tick.
    enemy_spatial_index.query_into(position, radius, result)

func _clamp_spawn_position(position: Vector3) -> Vector3:
    return Vector3(
        clampf(position.x, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT),
        position.y,
        clampf(position.z, -SPAWN_ARENA_HALF_EXTENT, SPAWN_ARENA_HALF_EXTENT)
    )

func _spawn_position_around_player(radius: float) -> Vector3:
    var safe_radius := clampf(radius, 12.0, 18.0)
    for _attempt in range(8):
        var angle := spawn_rng.randf() * TAU
        var candidate := player.global_position + Vector3(cos(angle) * safe_radius, 0.0, sin(angle) * safe_radius)
        if absf(candidate.x) <= SPAWN_ARENA_HALF_EXTENT and absf(candidate.z) <= SPAWN_ARENA_HALF_EXTENT:
            return candidate

    var toward_center := -player.global_position
    toward_center.y = 0.0
    if toward_center.length_squared() < 0.001:
        toward_center = Vector3.FORWARD
    return _clamp_spawn_position(player.global_position + toward_center.normalized() * safe_radius)

func _spawn_enemy(forced_kind: String = "") -> void:
    if player == null or game_over:
        return
    # Avoid allocating a full live-horde Array on every spawn in a batch.
    if forced_kind != "boss" and get_tree().get_node_count_in_group("enemies") >= max_enemies:
        return
    var radius := spawn_rng.randf_range(9.0, 13.0)
    var pos := _spawn_position_around_player(radius)
    var kind := forced_kind if not forced_kind.is_empty() else run_director.choose_enemy(elapsed, level, spawn_rng)
    var difficulty := float(director_profile["difficulty"])
    var enemy := DZEnemy.new()
    enemy.configure(kind, difficulty, player, stage_id)
    enemy.died.connect(_on_enemy_died)
    enemy.impact.connect(_on_enemy_impact)
    add_child(enemy)
    enemy.global_position = pos
    if kind == "boss":
        current_boss = enemy
        _play_boss_stinger()
        boss_reveal_target = enemy
        boss_reveal_left = BOSS_REVEAL_DURATION
        enemy.health_changed.connect(_on_boss_health_changed)
        enemy.boss_phase_changed.connect(_on_boss_phase_changed)
        hud.show_boss(String(stage.get("boss_name", "REVENANT PRIME")), enemy.max_health)

func _on_boss_health_changed(current: float, maximum: float) -> void:
    if hud:
        hud.set_boss_health(current, maximum)
    if current <= 0.0:
        next_boss_time = maxf(next_boss_time, elapsed + BOSS_RETRY_DELAY)

func _on_boss_phase_changed(phase: int, at: Vector3) -> void:
    if hud != null:
        hud.pulse_boss_phase(phase)
    var fx := ImpactFx.new()
    fx.name = "BossPhaseBurst_%d" % phase
    var phase_color := Color(1.0, 0.24, 0.035) if phase == 2 else Color(1.0, 0.055, 0.12)
    if stage_id == "reactor_core":
        phase_color = Color(0.16, 0.90, 0.52) if phase == 2 else Color(0.84, 0.28, 0.98)
    elif stage_id == "drowned_relay":
        phase_color = Color(0.38, 0.56, 1.0) if phase == 2 else Color(0.80, 0.88, 1.0)
    fx.color = phase_color
    fx.scale_boost = 1.55 if phase == 2 else 1.95
    add_child(fx)
    fx.global_position = at
    if camera_shake_enabled:
        impact_fov_pulse = maxf(impact_fov_pulse, 0.82 if phase == 2 else 1.15)
        camera_kick = maxf(camera_kick, 0.095 if phase == 2 else 0.125)
    _spawn_boss_phase_adds(phase)

func _begin_victory_beat() -> void:
    _play_extra_cue("ui_sector_clear", 0.96, -4.0)
    boss_banner_timer = 0.0
    boss_defeat_relief_left = maxf(boss_defeat_relief_left, VICTORY_BEAT_SECONDS + 0.90)
    _freeze_combat()
    if hud != null:
        hud.set_progress(xp, xp_next, level, kills, elapsed, get_tree().get_node_count_in_group("enemies"))
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _trigger_sector_surge() -> void:
    if game_over or player == null or stage_boss_spawned:
        return
    var pack: Array = []
    match stage_id:
        "cinder_foundry":
            pack = ["charger", "charger", "brute"]
        "reactor_core":
            pack = ["regenerator", "regenerator", "harrier"]
        "drowned_relay":
            pack = ["elite", "harrier", "charger"]
        _:
            pack = ["runner", "charger", "harrier"]
    var before_count := get_tree().get_node_count_in_group("enemies")
    for kind in pack:
        _spawn_enemy(String(kind))
    if get_tree().get_node_count_in_group("enemies") <= before_count:
        return
    sector_surge_banner_left = SECTOR_SURGE_BANNER_SECONDS
    _play_ui_audio("surge")
    if camera_shake_enabled:
        camera_kick = maxf(camera_kick, 0.055)
    if hud != null:
        hud.set_wave(_wave_name())
        hud.set_wave_phase(_wave_phase_text())

func _spawn_boss_phase_adds(phase: int) -> void:
    if current_boss == null or not is_instance_valid(current_boss) or current_boss.dead:
        return
    var adds: Array = []
    match stage_id:
        "cinder_foundry":
            adds = ["charger"] if phase == 2 else ["charger", "charger"]
        "reactor_core":
            adds = ["harrier"] if phase == 2 else ["harrier", "regenerator"]
        "drowned_relay":
            adds = ["harrier"] if phase == 2 else ["elite", "harrier"]
        _:
            adds = ["runner"] if phase == 2 else ["runner", "runner"]
    for kind in adds:
        _spawn_enemy(String(kind))

func _on_enemy_impact(at: Vector3, critical: bool, killed: bool, boss: bool) -> void:
    if hit_stop_enabled:
        hit_freeze_left = max(hit_freeze_left, DZCombatFeel.hit_freeze_seconds(critical, killed, boss))
    if camera_shake_enabled:
        camera_kick = max(camera_kick, DZCombatFeel.camera_kick(critical, killed, boss))
        impact_fov_pulse = maxf(impact_fov_pulse, DZCombatFeel.impact_fov_pulse(critical, killed, boss))
    if hud:
        hud.show_impact_flash(critical, killed, boss)
    if killed:
        _spawn_kill_confirmation_fx(at, boss)
        if boss:
            boss_defeat_relief_left = BOSS_DEFEAT_RELIEF_DURATION
            boss_banner_timer = 0.0
    _play_impact_audio(critical, killed, boss)

func _spawn_kill_confirmation_fx(at: Vector3, boss: bool) -> void:
    var fx := ImpactFx.new()
    fx.name = "BossKillBurst" if boss else "KillBurst"
    fx.color = Color(1.0, 0.18, 0.035) if boss else Color(1.0, 0.50, 0.10)
    fx.scale_boost = 2.15 if boss else 1.42
    add_child(fx)
    fx.global_position = at

func _on_enemy_died(xp_value: int, at: Vector3) -> void:
    kills += 1
    if player != null and is_instance_valid(player) and player.heal_on_kill > 0.0:
        player.heal(player.heal_on_kill)
    kill_chain = (kill_chain + 1) if kill_chain_left > 0.0 else 1
    kill_chain_left = KILL_CHAIN_WINDOW
    if hud != null and kill_chain >= 2:
        hud.show_kill_chain(kill_chain)
    if kill_chain >= 5 and kill_chain % 5 == 0:
        _play_ui_audio("chain")
        if camera_shake_enabled:
            camera_kick = maxf(camera_kick, 0.080 + minf(float(kill_chain), 25.0) * 0.002)
    # A quiet world-space stain gives kills lasting weight without stacking
    # additional combat particles or lights. Bosses leave larger scorch marks.
    DZCombatGroundMark.spawn_mark(self, at, xp_value >= 30)
    var orb := DZXpOrb.new()
    orb.amount = xp_value
    orb.target = player
    orb.collected.connect(_on_xp_collected)
    add_child(orb)
    orb.global_position = at + Vector3(0.0, 0.18, 0.0)
    _maybe_spawn_medkit(xp_value, at)

func _maybe_spawn_medkit(xp_value: int, at: Vector3) -> void:
    if game_over or player == null or not is_instance_valid(player):
        return
    if player.health <= 0.0 or player.health >= player.max_health * 0.78:
        return
    if xp_value < 5 or xp_value >= 30:
        return
    if not get_tree().get_nodes_in_group("pickups").is_empty():
        return
    var kit := DZMedKitDrop.new()
    kit.target = player
    kit.heal_amount = int(round(22.0 * player.medkit_heal_multiplier))
    kit.collected.connect(_on_medkit_collected)
    add_child(kit)
    kit.global_position = Vector3(at.x, 0.02, at.z)

func _on_medkit_collected(healed: int) -> void:
    if healed <= 0:
        return
    if hud != null:
        hud.show_health_pickup(healed)
    _play_ui_audio("medkit")

func _on_xp_collected(amount: int) -> void:
    if amount > 0:
        _play_extra_cue("ui_xp_collect", randf_range(0.97, 1.05), -10.0)
    var gained := amount
    if player != null and is_instance_valid(player):
        gained = int(round(float(amount) * player.xp_gain_multiplier))
    xp += gained
    if hud != null:
        hud.pulse_xp_collection(gained)
    _play_ui_audio("xp_collect", clampf(0.98 + float(mini(gained, 10)) * 0.018, 0.98, 1.16))
    _try_offer_banked_level_up()

func _try_offer_banked_level_up() -> bool:
    if game_over or not pending_upgrades.is_empty() or xp < xp_next:
        return false
    xp -= xp_next
    level += 1
    director_refresh_clock = 0.0
    _play_ui_audio("level_up")
    xp_next = int(round(float(xp_next) * 1.24 + 4.0))
    _offer_upgrade()
    return true

func _offer_upgrade() -> void:
    _clear_hit_freeze()
    pending_upgrades.clear()
    touch_id = -1
    if player != null and is_instance_valid(player):
        player.set_touch_move(Vector2.ZERO)
        player._clear_player_marker_pressure()
    if hud != null:
        hud.hide_touch_stick()
        hud.hide_upgrade()
    if player == null:
        return
    var chosen_ids: Array = DZUpgradeCatalog.roll_choices(
        level, spawn_rng, player.upgrade_stacks, player.weapon_affinity, 3
    )
    for id in chosen_ids:
        var item := DZUpgradeCatalog.presentation(String(id), player.weapon_affinity)
        if bool(item.get("boosted", false)):
            item["family"] = String(item["family"]) + " • BOOSTED"
        pending_upgrades.append(item)
    if pending_upgrades.is_empty():
        return
    _dismiss_onboarding_hint()
    hud.show_upgrade(pending_upgrades)
    get_tree().paused = true

func _on_upgrade_chosen(index: int) -> void:
    if index < 0 or index >= pending_upgrades.size():
        return
    player.apply_upgrade(pending_upgrades[index]["id"])
    _play_ui_audio("upgrade_confirm")
    pending_upgrades.clear()
    hud.hide_upgrade()
    if _try_offer_banked_level_up() and not pending_upgrades.is_empty():
        return
    get_tree().paused = false

func _on_health_changed(current: float, maximum: float) -> void:
    if last_player_health >= 0.0 and current < last_player_health:
        var damage_taken := last_player_health - current
        if camera_shake_enabled:
            camera_kick = max(camera_kick, DZCombatFeel.damage_received_camera_kick(damage_taken, maximum))
        if hud:
            hud.pulse_damage_screen()
        if post_grade != null:
            post_grade.pulse_damage(clampf(damage_taken / maxf(maximum * 0.20, 1.0), 0.30, 1.0))
        _play_extra_cue("ui_hit_player", 1.0, -4.0)
    if hud:
        hud.set_health(current, maximum)
    last_player_health = current

func _ensure_audio_buses() -> void:
    if AudioServer.get_bus_index("SFX") < 0:
        AudioServer.add_bus()
        AudioServer.set_bus_name(AudioServer.bus_count - 1, "SFX")
    if AudioServer.get_bus_index("Music") < 0:
        AudioServer.add_bus()
        AudioServer.set_bus_name(AudioServer.bus_count - 1, "Music")

func _set_bus_linear_volume(bus_name: String, value: float) -> void:
    var bus_index := AudioServer.get_bus_index(bus_name)
    if bus_index < 0:
        return
    var linear := clampf(value, 0.0, 1.0)
    AudioServer.set_bus_volume_db(bus_index, -80.0 if linear <= 0.0 else linear_to_db(linear))

func _load_audio_settings(path := SETTINGS_PATH) -> void:
    var settings := DZGameSettings.load_settings(path)
    var master := float(settings.get("master_volume", 0.85))
    var sfx := float(settings.get("sfx_volume", 0.90))
    var music := float(settings.get("music_volume", 0.62))
    haptics_enabled = bool(settings.get("haptics_enabled", true))
    reduced_flashes = bool(settings.get("reduced_flashes", false))
    camera_shake_enabled = bool(settings.get("camera_shake_enabled", true))
    hit_stop_enabled = bool(settings.get("hit_stop_enabled", true))
    if hud != null:
        hud.master_volume.set_value_no_signal(master)
        hud.sfx_volume.set_value_no_signal(sfx)
        hud.music_volume.set_value_no_signal(music)
        hud.haptics_toggle.set_pressed_no_signal(haptics_enabled)
        hud.set_reduced_flashes(reduced_flashes)
        hud.camera_shake_toggle.set_pressed_no_signal(camera_shake_enabled)
        hud.hit_stop_toggle.set_pressed_no_signal(hit_stop_enabled)
    if player != null:
        player.set_reduced_flashes(reduced_flashes)
    _set_bus_linear_volume("Master", master)
    _set_bus_linear_volume("SFX", sfx)
    _set_bus_linear_volume("Music", music)

func _save_audio_settings(path := SETTINGS_PATH) -> void:
    var master := hud.master_volume.value if hud != null else 0.85
    var sfx := hud.sfx_volume.value if hud != null else 0.90
    var music := hud.music_volume.value if hud != null else 0.62
    DZGameSettings.save(path, {
        "master_volume": master,
        "sfx_volume": sfx,
        "music_volume": music,
        "haptics_enabled": haptics_enabled,
        "reduced_flashes": reduced_flashes,
        "camera_shake_enabled": camera_shake_enabled,
        "hit_stop_enabled": hit_stop_enabled
    })

func _on_master_volume_changed(value: float) -> void:
    _set_bus_linear_volume("Master", value)
    _save_audio_settings()

func _on_sfx_volume_changed(value: float) -> void:
    _set_bus_linear_volume("SFX", value)
    _save_audio_settings()

func _on_music_volume_changed(value: float) -> void:
    _set_bus_linear_volume("Music", value)
    _save_audio_settings()

func _on_haptics_changed(enabled: bool) -> void:
    haptics_enabled = enabled
    _save_audio_settings()

func _on_reduced_flashes_changed(enabled: bool) -> void:
    reduced_flashes = enabled
    if hud != null:
        hud.set_reduced_flashes(enabled)
    if player != null:
        player.set_reduced_flashes(enabled)
    if lighting != null:
        lighting.set_reduced_flashes(enabled)
    if post_grade != null:
        post_grade.set_reduced_flashes(enabled)
    _update_world_alert_lighting()
    _save_audio_settings()

func _on_camera_shake_changed(enabled: bool) -> void:
    camera_shake_enabled = enabled
    if not enabled:
        camera_kick = 0.0
        impact_fov_pulse = 0.0
    _save_audio_settings()

func _on_hit_stop_changed(enabled: bool) -> void:
    hit_stop_enabled = enabled
    if not enabled:
        _clear_hit_freeze()
    _save_audio_settings()

func _clear_hit_freeze() -> void:
    hit_freeze_left = 0.0
    Engine.time_scale = 1.0

func _on_pause_requested() -> void:
    if game_over or not pending_upgrades.is_empty():
        return
    _clear_hit_freeze()
    if player != null and is_instance_valid(player):
        player._clear_player_marker_pressure()
        player.set_touch_move(Vector2.ZERO)
    touch_id = -1
    if hud != null:
        hud.hide_touch_stick()
        _dismiss_onboarding_hint()
    hud.show_pause_settings()
    _play_ui_audio("pause_toggle", 0.92)
    get_tree().paused = true

func _on_resume_requested() -> void:
    hud.hide_pause_settings()
    if not game_over and pending_upgrades.is_empty():
        get_tree().paused = false
        _play_ui_audio("pause_toggle", 1.08)

func _on_player_died() -> void:
    _finish_run(false)

func _finish_run(won: bool) -> void:
    if game_over:
        return
    _clear_hit_freeze()
    camera_kick = 0.0
    impact_fov_pulse = 0.0
    boss_reveal_left = 0.0
    boss_reveal_target = null
    victory_pending = false
    victory_beat_left = 0.0
    victory_focus_valid = false
    game_over = true
    run_won = won
    _play_ui_audio("level_up" if won else "game_over")
    touch_id = -1
    if hud != null:
        hud.hide_touch_stick()
    _fade_music_for_run_end()
    _freeze_combat()
    var scrap := 0
    var new_record := false
    var best_record := {}
    var unlocked_title := ""
    if DZRunSession.active:
        var stored := DZSaveProfile.load_profile()
        var payout := DZMetaProgression.grant_run(stored, stage_id, won, {
            "kills": kills,
            "time_sec": elapsed,
            "level": level
        })
        scrap = int(payout["scrap"])
        new_record = bool(payout.get("new_record", false))
        best_record = payout.get("best_record", {})
        if won and bool(payout.get("first_clear", false)):
            var next_stage := String(payout.get("next_stage", ""))
            if next_stage != "":
                unlocked_title = String(DZStageCatalog.stage(next_stage).get("title", next_stage))
            else:
                unlocked_title = "CAMPAIGN COMPLETE // ALL SECTORS SECURED"
        stored["last_seen_unix"] = int(Time.get_unix_time_from_system())
        if not DZSaveProfile.save_profile(stored):
            push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")
    var clear_rank := ""
    if won and DZRunSession.active:
        var rank_record: Dictionary = best_record if not best_record.is_empty() else {"time_sec": elapsed}
        clear_rank = DZStageCatalog.clear_rank(stage_id, float(rank_record.get("time_sec", elapsed)))
    if hud != null:
        hud.show_run_result(won, kills, level, elapsed, scrap, new_record, best_record, unlocked_title, clear_rank)

func _fade_music_for_run_end() -> void:
    if boss_audio != null:
        boss_audio.stop()
    if music_duck_tween != null and music_duck_tween.is_valid():
        music_duck_tween.kill()
    if music_end_tween != null and music_end_tween.is_valid():
        music_end_tween.kill()

    music_end_tween = create_tween()
    music_end_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    music_end_tween.set_parallel(true)
    if music_audio != null and music_audio.playing:
        music_end_tween.tween_property(music_audio, "volume_db", MUSIC_GAME_OVER_DB, 0.55).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    if music_pressure_audio != null and music_pressure_audio.playing:
        music_end_tween.tween_property(music_pressure_audio, "volume_db", MUSIC_PRESSURE_BREACH_DB, 0.36).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _freeze_combat() -> void:
    if player != null and is_instance_valid(player):
        player.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("enemies"):
        var enemy := node as DZEnemy
        if enemy != null:
            enemy.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("projectiles"):
        var projectile := node as DZProjectile
        if projectile != null:
            projectile.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("hostile_projectiles"):
        var hostile := node as DZEnemyProjectile
        if hostile != null:
            hostile.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("xp_orbs"):
        var orb := node as DZXpOrb
        if orb != null:
            orb.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("pickups"):
        var kit := node as DZMedKitDrop
        if kit != null:
            kit.set_combat_enabled(false)
    for node in get_tree().get_nodes_in_group("sector_hazards"):
        var hazard := node as DZSectorHazard
        if hazard != null:
            hazard.set_combat_enabled(false)

func _on_restart_requested() -> void:
    _clear_hit_freeze()
    get_tree().paused = false
    get_tree().reload_current_scene()

func _on_camp_requested() -> void:
    _clear_hit_freeze()
    get_tree().paused = false
    DZRunSession.clear()
    get_tree().change_scene_to_file("res://scenes/Home.tscn")

func _on_next_sector_requested() -> void:
    var next_id := DZStageCatalog.next_id(stage_id)
    if next_id.is_empty():
        return
    var stored := DZSaveProfile.load_profile()
    if not (stored["cleared_stages"] as Array).has(stage_id):
        return
    stored["selected_stage"] = next_id
    if not DZSaveProfile.save_profile(stored):
        push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")
        return
    _clear_hit_freeze()
    get_tree().paused = false
    DZRunSession.begin(stored)
    get_tree().reload_current_scene()

func _wave_name() -> String:
    if boss_defeat_relief_left > 0.0:
        return "THREAT NEUTRALIZED // PRESSURE DROPPING"
    if boss_banner_timer > 0.0:
        return "BOSS INBOUND // ELIMINATE THE THREAT"
    if sector_surge_banner_left > 0.0 and not stage_boss_spawned:
        return "SECTOR SURGE // %s" % String(stage.get("trait", "HOSTILE PACK"))
    return String(stage.get("title", "QUARANTINE YARD"))

func _wave_phase_text() -> String:
    if boss_defeat_relief_left > 0.0:
        return "PRESSURE RELIEF"
    if stage_boss_spawned:
        return "BOSS CONTACT // %s" % String(stage.get("boss_name", "THREAT"))
    if sector_surge_banner_left > 0.0:
        return "SURGE INBOUND // PRIORITY PACK"
    if not stage_boss_spawned:
        var boss_at := float(stage.get("boss_at", 300.0))
        var boss_in := boss_at - elapsed
        if boss_in > 0.0 and boss_in <= 30.0:
            return "BOSS INBOUND // PREPARE"
        if sector_surge_clock > 0.0 and sector_surge_clock <= 8.0:
            return "SURGE INBOUND // PREPARE"
    var phase := String(director_profile.get("phase", "BREACH"))
    return "THREAT PHASE %02d // %s" % [DZRunDirector.phase_index(phase), phase]

func _build_world() -> void:
    visual_theme = DZVisualTheme.theme(stage_id)
    var environment := WorldEnvironment.new()
    environment.name = "QuarantineEnvironment"
    var env := Environment.new()
    env.background_mode = Environment.BG_SKY
    var sky := Sky.new()
    var sky_mat := ProceduralSkyMaterial.new()
    sky_mat.sky_top_color = visual_theme["sun_sky"]
    sky_mat.sky_horizon_color = visual_theme["sun_horizon"]
    sky_mat.ground_bottom_color = visual_theme["background"]
    sky_mat.ground_horizon_color = visual_theme["sun_horizon"]
    sky_mat.sun_angle_max = 18.0
    sky_mat.sky_curve = 0.12
    sky.sky_material = sky_mat
    env.sky = sky
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = visual_theme["ambient"]
    env.ambient_light_energy = float(visual_theme["ambient_energy"])
    env.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    env.adjustment_enabled = true
    env.adjustment_brightness = 1.0
    env.adjustment_contrast = 1.08
    env.adjustment_saturation = 1.06
    env.fog_enabled = true
    env.fog_light_color = visual_theme["fog_color"]
    env.fog_light_energy = 0.46
    env.fog_density = float(visual_theme["fog_density"])
    env.glow_enabled = true
    env.glow_intensity = 0.64
    env.glow_strength = 0.90
    env.glow_bloom = 0.06
    env.glow_hdr_threshold = 1.0
    env.glow_blend_mode = Environment.GLOW_BLEND_MODE_ADDITIVE
    environment.environment = env
    add_child(environment)

    lighting = DZLightingDirector.new()
    lighting.name = "LightingDirector"
    add_child(lighting)
    lighting.build(visual_theme)
    for light_node in lighting.get_children():
        lighting.remove_child(light_node)
        add_child(light_node)
    emergency_rim_lights = lighting.rim_lights

    post_grade = DZPostGrade.new()
    post_grade.name = "PostGrade"
    add_child(post_grade)
    post_grade.configure(visual_theme)

    var floor := MeshInstance3D.new()
    floor.name = "QuarantineFloor"
    var plane := PlaneMesh.new()
    plane.size = Vector2(72.0, 72.0)
    floor.mesh = plane
    floor.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    floor.material_override = _build_quarantine_floor_material()
    add_child(floor)

    _build_floor_service_grates()
    _build_decontamination_reactors()
    _build_reinforced_utility_details()
    _build_sector_landmarks()
    _build_production_dressing()
    _build_authored_floor_decals()
    _build_authored_barrier_clusters()
    _build_authored_world_dressing()
    _build_light_pool_decals()
    _build_ambient_motes()

func _build_ambient_motes() -> void:
    var mote_color: Color = visual_theme.get("motes_color", stage.get("mote_color", Color(0.24, 0.66, 0.78, 0.16)))
    var motes_kind := String(visual_theme.get("motes_kind", "dust"))
    var particles := GPUParticles3D.new()
    particles.name = "AmbientMotes"
    particles.amount = 32
    particles.lifetime = 6.0
    particles.preprocess = 6.0
    particles.randomness = 0.34
    particles.local_coords = false
    particles.position = Vector3(0.0, 0.35, 0.0)
    particles.visibility_aabb = AABB(Vector3(-20.0, -0.5, -20.0), Vector3(40.0, 5.0, 40.0))
    particles.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF

    var process := ParticleProcessMaterial.new()
    process.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_BOX
    process.emission_box_extents = Vector3(18.0, 0.75, 18.0)
    if motes_kind == "rain":
        process.direction = Vector3(-0.22, -1.0, 0.12)
        process.spread = 8.0
        process.initial_velocity_min = 4.0
        process.initial_velocity_max = 7.0
        process.gravity = Vector3(0.0, -5.0, 0.0)
    elif motes_kind == "embers":
        process.direction = Vector3(0.12, 1.0, 0.06)
        process.spread = 26.0
        process.initial_velocity_min = 0.25
        process.initial_velocity_max = 0.75
        process.gravity = Vector3(0.0, 0.18, 0.0)
    else:
        process.direction = Vector3(0.0, 1.0, 0.0)
        process.spread = 82.0
        process.initial_velocity_min = 0.06
        process.initial_velocity_max = 0.24
        process.gravity = Vector3(0.0, 0.035, 0.0)
    process.scale_min = 0.55
    process.scale_max = 1.45
    process.angle_min = -180.0
    process.angle_max = 180.0
    process.color = mote_color
    particles.process_material = process

    var mote_mesh := QuadMesh.new()
    mote_mesh.size = Vector2(0.028, 0.090)
    var mote_material := StandardMaterial3D.new()
    mote_material.albedo_color = mote_color
    mote_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    mote_material.emission_enabled = true
    mote_material.emission = Color(mote_color.r, mote_color.g, mote_color.b)
    mote_material.emission_energy_multiplier = 0.55
    mote_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    mote_material.billboard_mode = BaseMaterial3D.BILLBOARD_ENABLED
    mote_mesh.material = mote_material
    particles.draw_pass_1 = mote_mesh
    add_child(particles)

func _build_quarantine_floor_material() -> ShaderMaterial:
    var theme: Dictionary = visual_theme if not visual_theme.is_empty() else DZVisualTheme.theme(stage_id)
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/floor_arena.gdshader")
    material.set_shader_parameter("asphalt_repeat", 14.0)
    material.set_shader_parameter("concrete_repeat", 8.0)
    material.set_shader_parameter("asphalt_albedo", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_diff_2k.jpg") as Texture2D)
    material.set_shader_parameter("asphalt_normal", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_nor_gl_2k.jpg") as Texture2D)
    material.set_shader_parameter("asphalt_arm", load("res://assets/third_party/polyhaven/asphalt_04/asphalt_04_arm_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_albedo", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_diff_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_normal", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_nor_gl_2k.jpg") as Texture2D)
    material.set_shader_parameter("concrete_arm", load("res://assets/third_party/polyhaven/concrete_tiles_02/concrete_tiles_02_arm_2k.jpg") as Texture2D)
    material.set_shader_parameter("center_tint", theme.get("floor_center", stage.get("floor_center_tint", Color(0.118, 0.086, 0.067))))
    material.set_shader_parameter("perimeter_tint", theme.get("floor_perimeter", stage.get("floor_perimeter_tint", Color(0.141, 0.063, 0.039))))
    material.set_shader_parameter("hazard_color", theme.get("hazard", Color(0.9, 0.38, 0.08)))
    material.set_shader_parameter("puddle_amount", float(theme.get("puddle_amount", 0.12)))
    material.set_shader_parameter("wetness", float(theme.get("wetness", 0.20)))
    material.set_shader_parameter("accent_energy", 0.20)
    return material

func _build_light_pool_decals() -> void:
    var shader := Shader.new()
    shader.code = """
shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled;

uniform vec4 tint : source_color = vec4(0.08, 0.45, 0.70, 0.22);

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float d = length(p);
    float falloff = pow(1.0 - smoothstep(0.08, 1.0, d), 2.2);
    ALBEDO = tint.rgb;
    EMISSION = tint.rgb * falloff * 1.35;
    ALPHA = falloff * tint.a;
}
"""

    var cool_material := ShaderMaterial.new()
    cool_material.shader = shader
    cool_material.set_shader_parameter("tint", stage.get("pool_cool_tint", Color(0.04, 0.46, 0.78, 0.22)))

    var warm_material := ShaderMaterial.new()
    warm_material.shader = shader
    warm_material.set_shader_parameter("tint", Color(1.0, 0.18, 0.035, 0.20))
    alert_warm_pool_material = warm_material

    var mesh := QuadMesh.new()
    mesh.size = Vector2(5.8, 3.4)

    var placements := [
        {"position": Vector3(-7.4, 0.020, -3.6), "rotation": 14.0, "warm": false},
        {"position": Vector3( 7.6, 0.020,  3.5), "rotation": -18.0, "warm": false},
        {"position": Vector3(-13.6, 0.020, -7.8), "rotation": -10.0, "warm": true},
        {"position": Vector3( 13.8, 0.020, -7.5), "rotation": 12.0, "warm": true},
        {"position": Vector3(-13.4, 0.020,  8.0), "rotation": 16.0, "warm": true},
        {"position": Vector3( 13.5, 0.020,  7.9), "rotation": -14.0, "warm": true},
    ]

    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var pool := MeshInstance3D.new()
        pool.name = "ArenaLightPool_%02d" % index
        pool.mesh = mesh
        pool.position = placement["position"]
        pool.rotation_degrees = Vector3(-90.0, float(placement["rotation"]), 0.0)
        pool.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        pool.material_override = warm_material if bool(placement["warm"]) else cool_material
        add_child(pool)

func _build_floor_panels() -> void:
    # Broad panels stay dark so the arena floor supports combat silhouettes instead of competing
    # with them. Small edge accents carry the quarantine identity without overexposing whole slabs.
    var plate_material := StandardMaterial3D.new()
    plate_material.albedo_color = Color(0.032, 0.045, 0.052)
    plate_material.metallic = 0.30
    plate_material.roughness = 0.90

    var accent_material := StandardMaterial3D.new()
    accent_material.albedo_color = Color(0.035, 0.24, 0.30)
    accent_material.emission_enabled = true
    accent_material.emission = Color(0.012, 0.11, 0.16)
    accent_material.emission_energy_multiplier = 0.24
    accent_material.roughness = 0.72
    accent_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var placements := [
        Vector3(-10.0, 0.010, -4.8), Vector3(-6.2, 0.010, -8.8),
        Vector3(  6.4, 0.010, -8.5), Vector3(10.2, 0.010, -4.4),
        Vector3(-10.4, 0.010,  4.7), Vector3(-6.0, 0.010,  8.7),
        Vector3(  6.2, 0.010,  8.9), Vector3(10.5, 0.010,  4.5),
    ]
    for index in range(placements.size()):
        var plate := MeshInstance3D.new()
        plate.name = "FloorPlate_%02d" % index
        var mesh := BoxMesh.new()
        var plate_width := 3.0 if index % 2 == 0 else 2.5
        mesh.size = Vector3(plate_width, 0.014, 1.28)
        plate.mesh = mesh
        plate.position = placements[index]
        plate.rotation.y = deg_to_rad(float((index * 23) % 35 - 17))
        plate.material_override = plate_material
        add_child(plate)

        if index % 3 == 0:
            var accent := MeshInstance3D.new()
            accent.name = "FloorPlateAccent_%02d" % index
            var accent_mesh := BoxMesh.new()
            accent_mesh.size = Vector3(plate_width * 0.58, 0.010, 0.045)
            accent.mesh = accent_mesh
            accent.position = Vector3(0.0, 0.014, -0.50)
            accent.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
            accent.material_override = accent_material
            plate.add_child(accent)

func _build_floor_service_grates() -> void:
    var placements := [
        {"position": Vector3(-10.8, 0.012, -8.1), "rotation": 0.18},
        {"position": Vector3(10.7, 0.012, -8.0), "rotation": -0.16},
        {"position": Vector3(-10.6, 0.012, 8.2), "rotation": -0.20},
        {"position": Vector3(10.9, 0.012, 8.0), "rotation": 0.15},
    ]
    for index in range(placements.size()):
        var grate := DZAssetLibrary.industrial_floor_grate()
        if grate == null:
            continue
        var placement: Dictionary = placements[index]
        grate.name = "ServiceGrate_%02d" % index
        grate.position = placement["position"]
        grate.rotation.y = float(placement["rotation"])
        grate.scale = Vector3(1.04, 1.0, 0.82)
        add_child(grate)

func _build_midfield_inspection_panels() -> void:
    # Small recessed access panels fill the otherwise empty midfield with believable service
    # detail while remaining flat, non-colliding, and lower contrast than actors/projectiles.
    var recess_material := StandardMaterial3D.new()
    recess_material.albedo_color = Color(0.020, 0.028, 0.033)
    recess_material.metallic = 0.20
    recess_material.roughness = 0.90

    var frame_material := StandardMaterial3D.new()
    frame_material.albedo_color = Color(0.085, 0.105, 0.115)
    frame_material.metallic = 0.56
    frame_material.roughness = 0.46

    var service_material := StandardMaterial3D.new()
    service_material.albedo_color = Color(0.42, 0.16, 0.025)
    service_material.emission_enabled = true
    service_material.emission = Color(0.30, 0.055, 0.006)
    service_material.emission_energy_multiplier = 0.24
    service_material.roughness = 0.68

    var placements := [
        {"position": Vector3(-6.6, 0.010, -2.4), "rotation": -0.18},
        {"position": Vector3( 6.7, 0.010,  2.2), "rotation":  0.16},
        {"position": Vector3(-2.5, 0.010,  6.6), "rotation":  1.42},
        {"position": Vector3( 2.4, 0.010, -6.7), "rotation": -1.39},
        {"position": Vector3(-6.0, 0.010,  5.8), "rotation":  0.72},
        {"position": Vector3( 6.1, 0.010, -5.9), "rotation": -0.74},
    ]

    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var root := Node3D.new()
        root.name = "InspectionPanel_%02d" % index
        root.position = placement["position"]
        root.rotation.y = float(placement["rotation"])
        add_child(root)

        var recess := MeshInstance3D.new()
        recess.name = "Recess"
        var recess_mesh := BoxMesh.new()
        recess_mesh.size = Vector3(1.42, 0.010, 0.72)
        recess.mesh = recess_mesh
        recess.position.y = -0.004
        recess.material_override = recess_material
        root.add_child(recess)

        for side in [-1.0, 1.0]:
            var rail := MeshInstance3D.new()
            rail.name = "FrameRailL" if side < 0.0 else "FrameRailR"
            var rail_mesh := BoxMesh.new()
            rail_mesh.size = Vector3(0.055, 0.018, 0.78)
            rail.mesh = rail_mesh
            rail.position = Vector3(side * 0.70, 0.004, 0.0)
            rail.material_override = frame_material
            root.add_child(rail)

        for stripe_index in range(2):
            var stripe := MeshInstance3D.new()
            stripe.name = "ServiceStripe_%d" % stripe_index
            var stripe_mesh := BoxMesh.new()
            stripe_mesh.size = Vector3(0.28, 0.014, 0.042)
            stripe.mesh = stripe_mesh
            stripe.position = Vector3(-0.42 + float(stripe_index) * 0.84, 0.009, 0.0)
            stripe.material_override = service_material
            root.add_child(stripe)

func _build_service_pylons() -> void:
    # Low service pylons add vertical depth and local shadow anchors without introducing
    # collision or narrowing the central combat lane.
    var body_material := StandardMaterial3D.new()
    body_material.albedo_color = Color(0.045, 0.065, 0.075)
    body_material.metallic = 0.62
    body_material.roughness = 0.48

    var cap_material := StandardMaterial3D.new()
    cap_material.albedo_color = Color(0.10, 0.15, 0.17)
    cap_material.metallic = 0.72
    cap_material.roughness = 0.38

    var signal_material := StandardMaterial3D.new()
    signal_material.albedo_color = Color(0.05, 0.46, 0.62)
    signal_material.emission_enabled = true
    signal_material.emission = Color(0.015, 0.22, 0.34)
    signal_material.emission_energy_multiplier = 0.62
    signal_material.roughness = 0.52

    var placements := [
        Vector3(-12.2, 0.0, -3.9), Vector3(12.3, 0.0, 4.0),
        Vector3(-4.0, 0.0, 12.1), Vector3(4.1, 0.0, -12.0),
        Vector3(-11.0, 0.0, 8.6), Vector3(11.1, 0.0, -8.5),
    ]
    for index in range(placements.size()):
        var pylon := Node3D.new()
        pylon.name = "ServicePylon_%02d" % index
        pylon.position = placements[index]
        pylon.rotation.y = deg_to_rad(float((index * 41 + 9) % 90 - 45))
        add_child(pylon)

        var base := MeshInstance3D.new()
        base.name = "Base"
        var base_mesh := CylinderMesh.new()
        base_mesh.top_radius = 0.42
        base_mesh.bottom_radius = 0.50
        base_mesh.height = 0.16
        base.mesh = base_mesh
        base.position.y = 0.08
        base.material_override = body_material
        pylon.add_child(base)

        var body := MeshInstance3D.new()
        body.name = "Body"
        var body_mesh := BoxMesh.new()
        body_mesh.size = Vector3(0.52, 0.58, 0.40)
        body.mesh = body_mesh
        body.position.y = 0.43
        body.material_override = body_material
        pylon.add_child(body)

        var cap := MeshInstance3D.new()
        cap.name = "Cap"
        var cap_mesh := BoxMesh.new()
        cap_mesh.size = Vector3(0.62, 0.09, 0.48)
        cap.mesh = cap_mesh
        cap.position.y = 0.765
        cap.material_override = cap_material
        pylon.add_child(cap)

        var signal_mesh_instance := MeshInstance3D.new()
        signal_mesh_instance.name = "Signal"
        var signal_mesh := BoxMesh.new()
        signal_mesh.size = Vector3(0.34, 0.055, 0.025)
        signal_mesh_instance.mesh = signal_mesh
        signal_mesh_instance.position = Vector3(0.0, 0.62, -0.215)
        signal_mesh_instance.material_override = signal_material
        pylon.add_child(signal_mesh_instance)

func _build_reinforced_utility_details() -> void:
    # Deploy the six previously unused, project-owned Blender GLB assets.
    # Keep all vertical machinery outside the central 8 m fighting corridor.
    # Each original bevel, panel, slat and bolt stays real 3D geometry with
    # the shared industrial PBR palette; no new runtime mesh construction.
    var factories := {
        "cabinet": Callable(DZAssetLibrary, "industrial_utility_cabinet"),
        "vent": Callable(DZAssetLibrary, "industrial_wall_vent"),
        "hatch": Callable(DZAssetLibrary, "industrial_floor_hatch"),
        "bollard": Callable(DZAssetLibrary, "industrial_hazard_bollard"),
        "junction": Callable(DZAssetLibrary, "industrial_junction_box"),
        "light": Callable(DZAssetLibrary, "industrial_emergency_light_bar")
    }
    var placements := [
        {"type": "cabinet", "at": Vector3(-13.2, 0.0, -4.8), "yaw": 0.15},
        {"type": "cabinet", "at": Vector3(13.1, 0.0, 5.0), "yaw": -0.24},
        {"type": "light", "at": Vector3(-13.2, 1.79, -4.8), "yaw": 0.15},
        {"type": "light", "at": Vector3(13.1, 1.79, 5.0), "yaw": -0.24},
        {"type": "vent", "at": Vector3(-12.3, 0.0, 8.8), "yaw": -0.45},
        {"type": "vent", "at": Vector3(12.4, 0.0, -8.6), "yaw": 0.42},
        {"type": "junction", "at": Vector3(-11.9, 0.0, -8.7), "yaw": 0.34},
        {"type": "junction", "at": Vector3(11.7, 0.0, 8.4), "yaw": -0.31},
        {"type": "bollard", "at": Vector3(-11.3, 0.0, -3.6), "yaw": 0.12},
        {"type": "bollard", "at": Vector3(11.2, 0.0, 3.6), "yaw": -0.18},
        {"type": "bollard", "at": Vector3(-7.5, 0.0, 10.6), "yaw": 0.22},
        {"type": "bollard", "at": Vector3(7.6, 0.0, -10.5), "yaw": -0.28},
        {"type": "hatch", "at": Vector3(-5.8, 0.012, -8.8), "yaw": 0.18},
        {"type": "hatch", "at": Vector3(5.7, 0.012, 8.7), "yaw": -0.14},
        {"type": "hatch", "at": Vector3(-5.8, 0.012, 8.6), "yaw": 0.41},
        {"type": "hatch", "at": Vector3(5.8, 0.012, -8.6), "yaw": -0.38}
    ]
    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var kind := String(placement["type"])
        var maker: Callable = factories[kind]
        var detail := maker.call() as Node3D
        if detail == null:
            continue
        detail.name = "AuthoredUtility_%s_%02d" % [kind, index]
        if kind == "light" and alert_lens_material == null:
            var lens := detail.find_child("LightBarLens", true, false) as MeshInstance3D
            if lens != null:
                alert_lens_material = lens.get_surface_override_material(0) as StandardMaterial3D
        detail.add_to_group("environment_utility_props")
        detail.position = placement["at"]
        detail.rotation.y = float(placement["yaw"])
        # 16 fixtures total, only two cabinet bodies enter the shadow map.
        # Small GLB bolts/slats never add dozens of shadow draw passes.
        for node in detail.find_children("*", "MeshInstance3D", true, false):
            var mesh := node as MeshInstance3D
            if mesh != null:
                mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if (
                    kind == "cabinet" and mesh.name == "CabinetBody"
                ) else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(detail)

func _build_sector_hazards() -> void:
    if stage_id != "cinder_foundry" and stage_id != "reactor_core" and stage_id != "drowned_relay":
        return
    var is_cinder := stage_id == "cinder_foundry"
    var is_drowned := stage_id == "drowned_relay"
    var positions := [
        Vector3(-5.8, 0.0, -2.4), Vector3(5.8, 0.0, 2.4),
        Vector3(-2.4, 0.0, 5.4), Vector3(3.0, 0.0, -5.2)
    ]
    if stage_id == "reactor_core":
        positions = [
            Vector3(-5.2, 0.0, 2.8), Vector3(5.2, 0.0, -2.8),
            Vector3(2.6, 0.0, 5.5), Vector3(-3.0, 0.0, -5.2)
        ]
    elif is_drowned:
        positions = [
            Vector3(-5.5, 0.0, -2.2), Vector3(5.5, 0.0, 2.2),
            Vector3(-2.0, 0.0, 5.3), Vector3(3.2, 0.0, -5.4)
        ]
    for index in range(positions.size()):
        var hazard := DZSectorHazard.new()
        hazard.name = "SlagVent_%02d" % index if is_cinder else ("CoolantVent_%02d" % index if not is_drowned else "BrineVent_%02d" % index)
        hazard.target = player
        hazard.accent = Color(1.0, 0.42, 0.08) if is_cinder else (Color(0.32, 1.0, 0.64) if not is_drowned else Color(0.48, 0.62, 1.0))
        hazard.phase_offset = 1.6 * float(index)
        hazard.difficulty = float(stage.get("difficulty_multiplier", 1.0))
        hazard.position = positions[index]
        add_child(hazard)

func _build_sector_landmarks() -> void:
    if not (stage_id in ["quarantine_yard", "cinder_foundry", "reactor_core", "drowned_relay"]):
        return
    var flank_positions := [
        Vector3(-7.2, 0.0, -3.6), Vector3(7.2, 0.0, -3.6),
        Vector3(-6.1, 0.0, 4.0), Vector3(6.1, 0.0, 4.0)
    ]
    var base_names := {
        "cinder_foundry": "CinderFurnaceStack",
        "reactor_core": "ReactorCoolantSpire",
        "drowned_relay": "TideRelayTower",
        "quarantine_yard": "QuarantineCheckpoint"
    }
    for index in range(flank_positions.size()):
        var pos: Vector3 = flank_positions[index]
        var landmark := DZAssetLibrary.landmark(stage_id)
        if landmark == null:
            continue
        landmark.name = "%s_%02d" % [String(base_names[stage_id]), index]
        landmark.add_to_group("sector_landmarks")
        landmark.position = pos
        landmark.rotation.y = atan2(pos.x, pos.z)
        add_child(landmark)
        var glows: Array = landmark.get_meta("dz_glow_materials", [])
        for glow_mat in glows:
            if glow_mat is StandardMaterial3D and glow_mat not in sector_landmark_materials:
                sector_landmark_materials.append(glow_mat)
    if lighting != null:
        lighting.register_landmark_glows(sector_landmark_materials)

func _build_production_dressing() -> void:
    # All visible arena dressing comes from authored Blender GLBs (no primitives).
    var plate_spots := [
        Vector3(-10.0, 0.012, -4.8), Vector3(-6.2, 0.012, -8.8),
        Vector3(6.4, 0.012, -8.5), Vector3(10.2, 0.012, -4.4),
        Vector3(-10.4, 0.012, 4.7), Vector3(-6.0, 0.012, 8.7),
        Vector3(6.2, 0.012, 8.9), Vector3(10.5, 0.012, 4.5)
    ]
    for index in range(plate_spots.size()):
        var plate := DZAssetLibrary.arena_floor_plate()
        if plate == null:
            continue
        plate.name = "FloorPlate_%02d" % index
        plate.position = plate_spots[index]
        plate.rotation.y = deg_to_rad(float((index * 23) % 35 - 17))
        add_child(plate)
    var trench_spots := [
        {"pos": Vector3(-10.8, 0.010, -8.1), "rot": 0.18},
        {"pos": Vector3(10.7, 0.010, -8.0), "rot": -0.16},
        {"pos": Vector3(-10.6, 0.010, 8.2), "rot": -0.20},
        {"pos": Vector3(10.9, 0.010, 8.0), "rot": 0.15}
    ]
    for index in range(trench_spots.size()):
        var trench := DZAssetLibrary.arena_cable_trench()
        if trench == null:
            continue
        trench.name = "CableTrench_%02d" % index
        trench.position = trench_spots[index]["pos"]
        trench.rotation.y = float(trench_spots[index]["rot"])
        trench.scale = Vector3(1.18, 1.0, 1.12)
        add_child(trench)
    var pylon_spots := [
        Vector3(-12.2, 0.0, -3.9), Vector3(12.3, 0.0, 4.0),
        Vector3(-4.0, 0.0, 12.1), Vector3(4.1, 0.0, -12.0),
        Vector3(-11.0, 0.0, 8.6), Vector3(11.1, 0.0, -8.5)
    ]
    for index in range(pylon_spots.size()):
        var pylon := DZAssetLibrary.arena_service_pylon()
        if pylon == null:
            continue
        pylon.name = "ServicePylon_%02d" % index
        pylon.position = pylon_spots[index]
        pylon.rotation.y = deg_to_rad(float((index * 41 + 9) % 90 - 45))
        add_child(pylon)
    for index in range(2):
        var gantry := DZAssetLibrary.arena_overhead_gantry()
        if gantry == null:
            continue
        gantry.name = "OverheadGantry_%02d" % index
        gantry.position = Vector3(0.0, 0.0, -13.6 if index == 0 else 13.6)
        gantry.rotation.y = 0.0 if index == 0 else PI
        add_child(gantry)
    # Perimeter bulkhead ring: 12 authored modular wall sections facing inward.
    for index in range(12):
        var angle := TAU * float(index) / 12.0
        var wall := DZAssetLibrary.arena_bulkhead_wall()
        if wall == null:
            continue
        wall.name = "PerimeterBulkhead_%02d" % index
        var radius := 25.0
        wall.position = Vector3(cos(angle) * radius, 0.0, sin(angle) * radius)
        wall.rotation.y = -angle + PI * 0.5
        wall.scale = Vector3(2.6, 2.0, 1.0)
        add_child(wall)

func _add_sector_mesh(parent: Node3D, name_value: String, mesh: Mesh, y: float,
        material: Material, rotation_degrees_value: Vector3 = Vector3.ZERO) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = name_value
    part.mesh = mesh
    part.position = Vector3(0.0, y, 0.0)
    part.rotation_degrees = rotation_degrees_value
    part.material_override = material
    part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    parent.add_child(part)
    return part

func _sector_cylinder(top_radius: float, bottom_radius: float, height: float, segments: int = 14) -> CylinderMesh:
    var mesh := CylinderMesh.new()
    mesh.top_radius = top_radius
    mesh.bottom_radius = bottom_radius
    mesh.height = height
    mesh.radial_segments = segments
    mesh.rings = 1
    return mesh

func _build_cinder_furnace(parent: Node3D, metal: Material, trim: Material, glow: Material) -> void:
    _add_sector_mesh(parent, "FurnaceBase", _sector_cylinder(0.84, 0.98, 0.38), 0.19, metal)
    _add_sector_mesh(parent, "FurnaceBody", _sector_cylinder(0.50, 0.68, 3.20, 18), 1.98, metal)
    _add_sector_mesh(parent, "FurnaceCollarLow", _sector_cylinder(0.70, 0.70, 0.20), 0.58, trim)
    _add_sector_mesh(parent, "FurnaceCollarHigh", _sector_cylinder(0.58, 0.58, 0.15), 2.24, trim)
    _add_sector_mesh(parent, "FurnaceEmberLow", _sector_cylinder(0.65, 0.67, 0.15, 18), 1.02, glow)
    _add_sector_mesh(parent, "FurnaceEmberHigh", _sector_cylinder(0.54, 0.56, 0.12, 18), 2.96, glow)
    _add_sector_mesh(parent, "FurnaceChimney", _sector_cylinder(0.36, 0.46, 0.82), 3.99, metal)
    _add_sector_mesh(parent, "FurnaceLip", _sector_cylinder(0.45, 0.39, 0.14), 4.44, trim)
    _add_sector_mesh(parent, "FurnaceMaw", _sector_cylinder(0.31, 0.31, 0.07), 4.515, glow)

func _build_reactor_spire(parent: Node3D, metal: Material, trim: Material, glow: Material) -> void:
    _add_sector_mesh(parent, "SpireBase", _sector_cylinder(0.62, 0.82, 0.32), 0.16, metal)
    _add_sector_mesh(parent, "SpireColumn", _sector_cylinder(0.17, 0.30, 2.90, 16), 1.74, metal)
    _add_sector_mesh(parent, "SpireCollarLow", _sector_cylinder(0.36, 0.36, 0.14), 0.46, trim)
    for ring_index in range(3):
        var ring := TorusMesh.new()
        ring.inner_radius = 0.36 - float(ring_index) * 0.055
        ring.outer_radius = 0.45 - float(ring_index) * 0.065
        ring.rings = 24
        ring.ring_segments = 6
        _add_sector_mesh(parent, "ContainmentRing_%d" % ring_index, ring, 1.00 + float(ring_index) * 0.66, glow)
    _add_sector_mesh(parent, "SpireCollarHigh", _sector_cylinder(0.28, 0.32, 0.14), 3.08, trim)
    var globe := SphereMesh.new()
    globe.radius = 0.26
    globe.height = 0.52
    globe.radial_segments = 14
    globe.rings = 7
    _add_sector_mesh(parent, "CoreGlobe", globe, 3.40, glow)
    _add_sector_mesh(parent, "SpireCrown", _sector_cylinder(0.20, 0.26, 0.12), 3.76, trim)

func _build_quarantine_checkpoint(parent: Node3D, metal: Material, trim: Material, glow: Material, hazard: Material) -> void:
    _add_sector_mesh(parent, "CheckpointBase", _sector_cylinder(0.80, 0.98, 0.34), 0.17, metal)
    _add_sector_mesh(parent, "CheckpointHazardBand", _sector_cylinder(0.73, 0.76, 0.10, 18), 0.42, hazard)
    var bunker := BoxMesh.new()
    bunker.size = Vector3(1.08, 0.68, 0.80)
    _add_sector_mesh(parent, "CheckpointBunker", bunker, 0.84, metal)
    var roof := BoxMesh.new()
    roof.size = Vector3(1.20, 0.10, 0.90)
    _add_sector_mesh(parent, "CheckpointRoof", roof, 1.22, trim)
    _add_sector_mesh(parent, "CheckpointMast", _sector_cylinder(0.09, 0.14, 2.55, 12), 2.52, metal)
    _add_sector_mesh(parent, "CheckpointMastCollar", _sector_cylinder(0.22, 0.30, 0.12), 1.50, trim)
    var crossbar := BoxMesh.new()
    crossbar.size = Vector3(1.04, 0.11, 0.16)
    _add_sector_mesh(parent, "CheckpointLampBar", crossbar, 3.42, trim)
    for side in [-1.0, 1.0]:
        var label := "L" if side < 0.0 else "R"
        var housing := BoxMesh.new()
        housing.size = Vector3(0.28, 0.26, 0.38)
        var housing_node := _add_sector_mesh(parent, "CheckpointLampHousing" + label, housing, 3.36, metal)
        housing_node.position.x = side * 0.46
        var lens := BoxMesh.new()
        lens.size = Vector3(0.22, 0.18, 0.045)
        var lens_node := _add_sector_mesh(parent, "CheckpointLampLens" + label, lens, 3.36, glow)
        lens_node.position = Vector3(side * 0.46, 3.36, 0.21)
        var beacon := SphereMesh.new()
        beacon.radius = 0.11
        beacon.height = 0.22
        beacon.radial_segments = 12
        beacon.rings = 6
        var beacon_node := _add_sector_mesh(parent, "CheckpointRoofBeacon" + label, beacon, 3.62, glow)
        beacon_node.position.x = side * 0.46
    _add_sector_mesh(parent, "CheckpointAntenna", _sector_cylinder(0.028, 0.055, 0.60, 10), 4.10, metal)
    var tip := SphereMesh.new()
    tip.radius = 0.11
    tip.height = 0.22
    tip.radial_segments = 12
    tip.rings = 6
    _add_sector_mesh(parent, "CheckpointSignalTip", tip, 4.46, glow)

func _build_tide_relay_tower(parent: Node3D, metal: Material, trim: Material, glow: Material) -> void:
    _add_sector_mesh(parent, "RelayBase", _sector_cylinder(0.76, 0.94, 0.36), 0.18, metal)
    _add_sector_mesh(parent, "RelayCabinet", _sector_cylinder(0.42, 0.56, 0.96, 16), 0.84, metal)
    _add_sector_mesh(parent, "RelayCollarLow", _sector_cylinder(0.58, 0.58, 0.14), 0.46, trim)
    _add_sector_mesh(parent, "RelayBand", _sector_cylinder(0.53, 0.55, 0.10, 18), 1.18, glow)
    _add_sector_mesh(parent, "RelayCollarHigh", _sector_cylinder(0.22, 0.30, 0.12), 1.50, trim)
    _add_sector_mesh(parent, "RelayMast", _sector_cylinder(0.10, 0.15, 2.55, 12), 2.78, metal)
    var crossbar := BoxMesh.new()
    crossbar.size = Vector3(1.06, 0.11, 0.14)
    _add_sector_mesh(parent, "RelayCrossbar", crossbar, 2.30, trim)
    for side in [-1.0, 1.0]:
        var label := "L" if side < 0.0 else "R"
        var pod := BoxMesh.new()
        pod.size = Vector3(0.15, 0.38, 0.15)
        var pod_node := _add_sector_mesh(parent, "RelayPod" + label, pod, 2.24, metal)
        pod_node.position.x = side * 0.50
        var beacon := SphereMesh.new()
        beacon.radius = 0.10
        beacon.height = 0.20
        beacon.radial_segments = 12
        beacon.rings = 6
        var beacon_node := _add_sector_mesh(parent, "RelayBeacon" + label, beacon, 2.52, glow)
        beacon_node.position.x = side * 0.50
    var dish := TorusMesh.new()
    dish.inner_radius = 0.36
    dish.outer_radius = 0.48
    dish.rings = 24
    dish.ring_segments = 6
    _add_sector_mesh(parent, "RelayDish", dish, 3.22, glow, Vector3(62.0, 0.0, 14.0))
    var hub := SphereMesh.new()
    hub.radius = 0.16
    hub.height = 0.32
    hub.radial_segments = 12
    hub.rings = 6
    _add_sector_mesh(parent, "RelayDishHub", hub, 3.20, trim)
    _add_sector_mesh(parent, "RelayNeedle", _sector_cylinder(0.035, 0.07, 0.62), 4.16, metal)
    var tip := SphereMesh.new()
    tip.radius = 0.15
    tip.height = 0.30
    tip.radial_segments = 14
    tip.rings = 7
    _add_sector_mesh(parent, "RelayBeaconTip", tip, 4.54, glow)

func _build_decontamination_reactors() -> void:
    # Genuine authored glTF 2.0 geometry, not a camera-facing image or
    # collection of per-frame Godot primitives. Seven static baked mesh
    # surfaces combine more than 5,700 industrial triangles per machine:
    # machined rotor, bent coolant conduits, radiator fins, bolts, grilles
    # and illuminated alarm lenses. Every finish reuses the existing PBR kit.
    #
    # These four fixtures are outside the central combat corridor, face into
    # the arena and have no gameplay collision. Large meshes deliberately do
    # not enter the directional shadow atlas on 30/60 FPS Android targets.
    var positions := [
        Vector3(-13.8, 0.0, 2.1),
        Vector3(13.8, 0.0, -2.1),
        Vector3(-9.2, 0.0, -12.5),
        Vector3(9.2, 0.0, 12.5)
    ]
    for index in range(positions.size()):
        var reactor := DZAssetLibrary.industrial_filtration_reactor()
        if reactor == null:
            continue
        reactor.name = "DecontaminationReactor_%02d" % index
        reactor.add_to_group("environment_utility_props")
        reactor.position = positions[index]
        reactor.rotation.y = atan2(reactor.position.x, reactor.position.z)
        for node in reactor.find_children("*", "MeshInstance3D", true, false):
            var part := node as MeshInstance3D
            if part != null:
                part.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        add_child(reactor)

func _build_authored_floor_decals() -> void:
    # Project-owned texture decals break up the procedural floor with authored marks.
    # They are lightweight textured quads because the mobile renderer does not rely on
    # Forward+-only decal projection. All instances share one mesh and three materials.
    var decal_mesh := QuadMesh.new()
    decal_mesh.size = Vector2.ONE

    var materials := {
        "crack": _floor_decal_material(
            "res://assets/decals/quarantine_yard/crack_a.png", 0.64, 0.96
        ),
        "scorch": _floor_decal_material(
            "res://assets/decals/quarantine_yard/scorch_a.png", 0.52, 0.92
        ),
        "blood": _floor_decal_material(
            "res://assets/decals/quarantine_yard/blood_a.png", 0.46, 0.76
        ),
    }

    var placements := [
        {"kind": "crack", "position": Vector3(-4.6, 0.028, -2.8), "size": Vector2(2.45, 2.05), "yaw": 17.0},
        {"kind": "crack", "position": Vector3(5.7, 0.029, 4.9), "size": Vector2(2.25, 1.90), "yaw": -28.0},
        {"kind": "crack", "position": Vector3(-10.4, 0.030, 6.0), "size": Vector2(2.70, 2.20), "yaw": 63.0},
        {"kind": "crack", "position": Vector3(11.2, 0.031, -5.8), "size": Vector2(2.35, 1.95), "yaw": 101.0},
        {"kind": "crack", "position": Vector3(1.8, 0.032, 10.8), "size": Vector2(2.10, 1.75), "yaw": -73.0},
        {"kind": "scorch", "position": Vector3(-6.7, 0.033, 4.4), "size": Vector2(2.10, 1.75), "yaw": 34.0},
        {"kind": "scorch", "position": Vector3(7.2, 0.034, -3.8), "size": Vector2(1.85, 1.55), "yaw": -12.0},
        {"kind": "scorch", "position": Vector3(-12.0, 0.035, -9.0), "size": Vector2(2.25, 1.90), "yaw": 82.0},
        {"kind": "scorch", "position": Vector3(10.0, 0.036, 10.0), "size": Vector2(2.00, 1.70), "yaw": -52.0},
        {"kind": "blood", "position": Vector3(-3.4, 0.037, 5.8), "size": Vector2(1.65, 1.35), "yaw": 22.0},
        {"kind": "blood", "position": Vector3(4.6, 0.038, -8.0), "size": Vector2(1.45, 1.20), "yaw": -41.0},
        {"kind": "blood", "position": Vector3(8.6, 0.039, 6.5), "size": Vector2(1.75, 1.42), "yaw": 116.0},
    ]

    for index in range(placements.size()):
        var placement: Dictionary = placements[index]
        var kind := String(placement["kind"])
        var decal := MeshInstance3D.new()
        decal.name = "AuthoredFloorDecal_%02d_%s" % [index, kind]
        decal.add_to_group("authored_floor_decals")
        decal.mesh = decal_mesh
        decal.position = placement["position"]
        decal.rotation_degrees = Vector3(-90.0, float(placement["yaw"]), 0.0)
        var size: Vector2 = placement["size"]
        decal.scale = Vector3(size.x, size.y, 1.0)
        decal.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        decal.material_override = materials[kind]
        add_child(decal)

func _floor_decal_material(path: String, opacity: float, roughness: float) -> StandardMaterial3D:
    var texture := load(path) as Texture2D
    var material := StandardMaterial3D.new()
    material.albedo_texture = texture
    material.albedo_color = Color(1.0, 1.0, 1.0, opacity)
    material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    material.roughness = roughness
    material.metallic = 0.0
    return material

func _build_floor_wear() -> void:
    # Deterministic, collision-free wear breaks the broad uniform floor without competing
    # with enemy silhouettes. Marks stay low-contrast and outside the immediate player halo.
    var scuff_material := StandardMaterial3D.new()
    scuff_material.albedo_color = Color(0.030, 0.040, 0.046, 0.82)
    scuff_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    scuff_material.roughness = 0.98

    var stain_material := StandardMaterial3D.new()
    stain_material.albedo_color = Color(0.075, 0.050, 0.036, 0.54)
    stain_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    stain_material.roughness = 1.0

    var scuffs := [
        Vector3(-8.2, 0.016, -1.8), Vector3(-5.7, 0.016, 5.4),
        Vector3(7.8, 0.016, 1.9), Vector3(5.5, 0.016, -5.6),
        Vector3(-11.8, 0.016, 7.4), Vector3(11.5, 0.016, -7.6),
        Vector3(-2.4, 0.016, 10.6), Vector3(2.7, 0.016, -10.8),
        Vector3(-13.2, 0.016, -2.8), Vector3(13.0, 0.016, 3.1),
        Vector3(-7.8, 0.016, -10.8), Vector3(8.0, 0.016, 10.5),
    ]
    for index in range(scuffs.size()):
        var scuff := MeshInstance3D.new()
        scuff.name = "FloorWear_%02d" % index
        var mesh := BoxMesh.new()
        var long_mark := index % 3 != 0
        mesh.size = Vector3(1.35 if long_mark else 0.72, 0.006, 0.055 if long_mark else 0.16)
        scuff.mesh = mesh
        scuff.position = scuffs[index]
        scuff.rotation.y = deg_to_rad(float((index * 47 + 13) % 170))
        scuff.material_override = scuff_material if index % 4 else stain_material
        add_child(scuff)

    # Small paired marks suggest dragged equipment and old impact paths rather than decorative
    # stripes. Their asymmetry is intentional so the arena does not read as a tiled test grid.
    for cluster_index in range(6):
        var angle := float(cluster_index) * 1.047 + 0.31
        var center := Vector3(cos(angle) * 7.1, 0.017, sin(angle) * 7.1)
        for mark_index in range(2):
            var chip := MeshInstance3D.new()
            chip.name = "FloorChip_%02d_%d" % [cluster_index, mark_index]
            var chip_mesh := BoxMesh.new()
            chip_mesh.size = Vector3(0.24 + float(mark_index) * 0.10, 0.006, 0.07)
            chip.mesh = chip_mesh
            chip.position = center + Vector3(float(mark_index) * 0.32 - 0.16, 0.0, float(mark_index) * 0.13)
            chip.rotation.y = -angle + float(mark_index) * 0.28
            chip.material_override = scuff_material
            add_child(chip)

func _build_perimeter_bulkheads() -> void:
    var placements := [
        {"position": Vector3(-17.4, 0.0, -9.5), "rotation": PI * 0.5},
        {"position": Vector3(-17.4, 0.0, 0.0), "rotation": PI * 0.5},
        {"position": Vector3(-17.4, 0.0, 9.5), "rotation": PI * 0.5},
        {"position": Vector3(17.4, 0.0, -9.5), "rotation": -PI * 0.5},
        {"position": Vector3(17.4, 0.0, 0.0), "rotation": -PI * 0.5},
        {"position": Vector3(17.4, 0.0, 9.5), "rotation": -PI * 0.5},
        {"position": Vector3(-10.5, 0.0, -13.7), "rotation": 0.0},
        {"position": Vector3(10.5, 0.0, -13.7), "rotation": 0.0},
        {"position": Vector3(-10.5, 0.0, 13.7), "rotation": PI},
        {"position": Vector3(10.5, 0.0, 13.7), "rotation": PI},
    ]
    for index in range(placements.size()):
        var bulkhead := DZAssetLibrary.industrial_bulkhead()
        if bulkhead == null:
            continue
        var placement: Dictionary = placements[index]
        bulkhead.name = "PerimeterBulkhead_%02d" % index
        bulkhead.position = placement["position"]
        bulkhead.rotation.y = float(placement["rotation"])
        bulkhead.scale = Vector3(1.0, 0.46, 1.0)
        add_child(bulkhead)

func _build_authored_barrier_clusters() -> void:
    # Keep authored cover visible at the arena edge without letting the large source meshes
    # dominate the phone framing. The clusters now read as perimeter fortification, not walls.
    var clusters := [
        {"center": Vector3(-29.2, 0.0, -20.4), "rotation": 0.18},
        {"center": Vector3(28.9, 0.0, -20.0), "rotation": -0.28},
        {"center": Vector3(-28.6, 0.0, 20.6), "rotation": 0.72},
        {"center": Vector3(29.3, 0.0, 20.2), "rotation": -0.66}
    ]
    for cluster_index in range(clusters.size()):
        var cluster: Dictionary = clusters[cluster_index]
        var center: Vector3 = cluster["center"]
        var base_rotation: float = cluster["rotation"]
        for item_index in range(4):
            var barrier := DZAssetLibrary.barrier()
            if barrier == null:
                continue
            barrier.name = "AuthoredBarrier_%d_%d" % [cluster_index, item_index]
            var lateral := (float(item_index) - 1.5) * 1.28
            barrier.position = center + Vector3(lateral, 0.0, sin(float(item_index) * 1.7) * 0.28)
            barrier.rotation.y = base_rotation + (0.08 if item_index % 2 == 0 else -0.08)
            barrier.scale = Vector3.ONE * (0.22 + float(item_index % 3) * 0.018)
            add_child(barrier)

func _build_authored_world_dressing() -> void:
    var factories := [
        Callable(DZAssetLibrary, "barrel"),
        Callable(DZAssetLibrary, "pallet"),
        Callable(DZAssetLibrary, "traffic_cone"),
        Callable(DZAssetLibrary, "trash_bag"),
    ]
    var placements := [
        Vector3(-12.8, 0.0, -6.6), Vector3(-12.2, 0.0, 6.4),
        Vector3(12.9, 0.0, 6.8), Vector3(12.4, 0.0, -6.2),
        Vector3(-7.2, 0.0, -12.2), Vector3(7.4, 0.0, 12.4),
        Vector3(-6.8, 0.0, 12.8), Vector3(7.0, 0.0, -12.5),
        Vector3(-20.5, 0.0, -5.5), Vector3(-18.5, 0.0, 5.0),
        Vector3(20.5, 0.0, 5.5), Vector3(18.2, 0.0, -5.4),
        Vector3(-9.5, 0.0, -16.0), Vector3(9.2, 0.0, 16.0),
        Vector3(-6.5, 0.0, 15.0), Vector3(6.8, 0.0, -15.2),
        Vector3(-22.5, 0.0, 11.5), Vector3(22.0, 0.0, -11.2),
        # Midfield service debris adds real authored volume inside the camera's normal combat
        # framing while preserving an unobstructed ~8.8 m central fighting lane.
        Vector3(-8.9, 0.0, -3.0), Vector3(8.9, 0.0, 3.0),
        Vector3(-3.1, 0.0, 8.9), Vector3(3.0, 0.0, -8.9),
        Vector3(-7.1, 0.0, 5.8), Vector3(7.0, 0.0, -5.9),
        Vector3(-5.9, 0.0, -7.0), Vector3(5.8, 0.0, 7.1),
    ]

    for index in range(placements.size()):
        var factory: Callable = factories[index % factories.size()]
        var prop := factory.call() as Node3D
        if prop == null:
            continue
        prop.name = "EnvironmentProp_%02d" % index
        prop.add_to_group("environment_props")
        prop.position = placements[index]
        prop.rotation.y = float((index * 37) % 360) * PI / 180.0
        var midfield := index >= 18
        var scale_factor := (0.58 + float(index % 4) * 0.035) if midfield else (0.74 + float(index % 5) * 0.045)
        prop.scale = Vector3.ONE * scale_factor
        add_child(prop)

    # The Quaternius asset named street-straight-crack1 is an entire 8x8 m street tile,
    # not a crack decal. Repeating it as ground damage created the bright white road strips that
    # dominated the combat frame. Build actual low-profile crack geometry instead.
    var crack_material := StandardMaterial3D.new()
    crack_material.albedo_color = Color(0.008, 0.012, 0.014)
    crack_material.metallic = 0.04
    crack_material.roughness = 1.0

    var crack_edge_material := StandardMaterial3D.new()
    crack_edge_material.albedo_color = Color(0.065, 0.034, 0.018, 0.52)
    crack_edge_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    crack_edge_material.roughness = 1.0

    var crack_positions := [
        Vector3(-12.0, 0.012, -5.8), Vector3(12.2, 0.012, 5.5),
        Vector3(-4.5, 0.012, 11.8), Vector3(4.8, 0.012, -11.6),
        Vector3(-17.0, 0.012, 2.0), Vector3(17.2, 0.012, -2.2),
        Vector3(-8.0, 0.012, 17.0), Vector3(8.0, 0.012, -17.0),
    ]
    for index in range(crack_positions.size()):
        var crack_root := Node3D.new()
        crack_root.name = "StreetDamage_%02d" % index
        crack_root.add_to_group("environment_ground_detail")
        crack_root.position = crack_positions[index]
        crack_root.rotation.y = float((index * 53) % 360) * PI / 180.0
        add_child(crack_root)

        var segments := [
            {"offset": Vector3(-0.28, 0.0, -0.03), "length": 0.78, "angle": 0.08},
            {"offset": Vector3(0.28, 0.0, 0.08), "length": 0.60, "angle": 0.54},
            {"offset": Vector3(0.48, 0.0, -0.18), "length": 0.42, "angle": -0.42},
            {"offset": Vector3(-0.08, 0.0, 0.25), "length": 0.36, "angle": 1.02},
        ]
        for segment_index in range(segments.size()):
            var segment_data: Dictionary = segments[segment_index]
            var segment := MeshInstance3D.new()
            segment.name = "CrackSegment_%d" % segment_index
            var segment_mesh := BoxMesh.new()
            segment_mesh.size = Vector3(float(segment_data["length"]), 0.006, 0.030)
            segment.mesh = segment_mesh
            segment.position = segment_data["offset"] + Vector3(0.0, 0.006, 0.0)
            segment.rotation.y = float(segment_data["angle"])
            segment.material_override = crack_material
            crack_root.add_child(segment)

            if segment_index < 2:
                var edge := MeshInstance3D.new()
                edge.name = "CrackEdge_%d" % segment_index
                var edge_mesh := BoxMesh.new()
                edge_mesh.size = Vector3(float(segment_data["length"]) * 0.72, 0.004, 0.010)
                edge.mesh = edge_mesh
                edge.position = Vector3(0.0, 0.005, 0.026 if segment_index == 0 else -0.026)
                edge.material_override = crack_edge_material
                segment.add_child(edge)

func _build_floor_seams() -> void:
    var seam_material := StandardMaterial3D.new()
    seam_material.albedo_color = Color(0.018, 0.028, 0.034)
    seam_material.roughness = 0.96

    # Large slab seams create believable scale and break the single-plane look while staying
    # safely below gameplay silhouettes.
    for axis in range(2):
        for offset in [-12.0, -4.0, 4.0, 12.0]:
            var seam := MeshInstance3D.new()
            seam.name = "FloorSeam_%d_%d" % [axis, int(offset)]
            var mesh := BoxMesh.new()
            mesh.size = Vector3(34.0, 0.008, 0.055) if axis == 0 else Vector3(0.055, 0.008, 34.0)
            seam.mesh = mesh
            seam.position = Vector3(0.0, 0.006, offset) if axis == 0 else Vector3(offset, 0.006, 0.0)
            seam.material_override = seam_material
            add_child(seam)

func _build_containment_lanes() -> void:
    var lane_material := StandardMaterial3D.new()
    lane_material.albedo_color = Color(0.78, 0.29, 0.035)
    lane_material.emission_enabled = true
    lane_material.emission = Color(0.46, 0.075, 0.008)
    lane_material.emission_energy_multiplier = 0.54
    lane_material.roughness = 0.64

    for axis in range(2):
        for offset in [-9.6, 9.6]:
            for segment in range(-5, 6):
                var stripe := MeshInstance3D.new()
                stripe.name = "ContainmentLane_%d_%d_%d" % [axis, int(offset), segment]
                var stripe_mesh := BoxMesh.new()
                stripe_mesh.size = Vector3(2.45, 0.014, 0.075) if axis == 0 else Vector3(0.075, 0.014, 2.45)
                stripe.mesh = stripe_mesh
                stripe.position = Vector3(float(segment) * 3.55, 0.012, offset) if axis == 0 else Vector3(offset, 0.012, float(segment) * 3.55)
                stripe.material_override = lane_material
                add_child(stripe)

    var boundary_material := StandardMaterial3D.new()
    boundary_material.albedo_color = Color(0.50, 0.12, 0.018)
    boundary_material.emission_enabled = true
    boundary_material.emission = Color(0.18, 0.025, 0.003)
    boundary_material.emission_energy_multiplier = 0.22
    boundary_material.roughness = 0.72
    boundary_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var horizontal_boundary_mesh := BoxMesh.new()
    horizontal_boundary_mesh.size = Vector3(3.25, 0.010, 0.070)
    var vertical_boundary_mesh := BoxMesh.new()
    vertical_boundary_mesh.size = Vector3(0.070, 0.010, 3.25)

    for axis in range(2):
        for side in [-1.0, 1.0]:
            for segment in range(-5, 6):
                var boundary := MeshInstance3D.new()
                boundary.name = "ArenaBoundary_%d_%d_%d" % [axis, int(side), segment]
                boundary.mesh = horizontal_boundary_mesh if axis == 0 else vertical_boundary_mesh
                boundary.position = Vector3(float(segment) * 5.35, 0.016, side * DZPlayer.ARENA_HALF_EXTENT) if axis == 0 else Vector3(side * DZPlayer.ARENA_HALF_EXTENT, 0.016, float(segment) * 5.35)
                boundary.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
                boundary.material_override = boundary_material
                add_child(boundary)

    var ring_material := StandardMaterial3D.new()
    ring_material.albedo_color = Color(0.025, 0.17, 0.23)
    ring_material.emission_enabled = true
    ring_material.emission = Color(0.008, 0.075, 0.12)
    ring_material.emission_energy_multiplier = 0.20
    ring_material.metallic = 0.16
    ring_material.roughness = 0.52

    for ring_index in range(2):
        var ring_root := Node3D.new()
        ring_root.name = "ContainmentRing_%d" % ring_index
        add_child(ring_root)
        var radius := 3.35 + float(ring_index) * 1.48
        var segment_count := 8
        var segment_length := 1.10 if ring_index == 0 else 1.34
        for segment_index in range(segment_count):
            # Broken arcs read as worn industrial guidance rather than a perfect target reticle.
            # Stagger every second arc so the two rings never form a continuous bullseye.
            if (segment_index + ring_index) % 4 == 1:
                continue
            var angle := TAU * float(segment_index) / float(segment_count) + float(ring_index) * 0.17
            var arc := MeshInstance3D.new()
            arc.name = "Arc_%02d" % segment_index
            var arc_mesh := BoxMesh.new()
            arc_mesh.size = Vector3(segment_length, 0.012, 0.050)
            arc.mesh = arc_mesh
            arc.position = Vector3(cos(angle) * radius, 0.030 + float(ring_index) * 0.003, sin(angle) * radius)
            arc.rotation.y = -angle + PI * 0.5
            arc.material_override = ring_material
            ring_root.add_child(arc)

    var marker_material := StandardMaterial3D.new()
    marker_material.albedo_color = Color(0.035, 0.24, 0.31)
    marker_material.emission_enabled = true
    marker_material.emission = Color(0.01, 0.10, 0.15)
    marker_material.emission_energy_multiplier = 0.18
    marker_material.roughness = 0.62

    for index in range(8):
        var angle := TAU * float(index) / 8.0
        var tick := MeshInstance3D.new()
        tick.name = "ContainmentTick_%02d" % index
        var tick_mesh := BoxMesh.new()
        tick_mesh.size = Vector3(0.58, 0.014, 0.075)
        tick.mesh = tick_mesh
        tick.position = Vector3(cos(angle) * 5.65, 0.018, sin(angle) * 5.65)
        tick.rotation.y = -angle
        tick.material_override = marker_material
        add_child(tick)

func _build_perimeter_street_lights() -> void:
    # Keep the licensed authored fixture in the production scene, but outside normal phone
    # framing: its tall dual-arm silhouette reads as bright geometry from the gameplay camera.
    # Compact procedural masts carry the visible perimeter-light identity instead.
    var authored_placements := [
        {"position": Vector3(-28.0, 0.0, -21.0), "rotation": 0.42},
        {"position": Vector3(28.0, 0.0, -21.0), "rotation": -0.42},
        {"position": Vector3(-28.0, 0.0, 21.0), "rotation": PI - 0.42},
        {"position": Vector3(28.0, 0.0, 21.0), "rotation": PI + 0.42},
    ]

    for index in range(authored_placements.size()):
        var placement: Dictionary = authored_placements[index]
        var fixture := DZAssetLibrary.street_lights()
        if fixture == null:
            continue
        fixture.name = "AuthoredStreetLight_%02d" % index
        fixture.add_to_group("environment_vertical_prop")
        fixture.position = placement["position"]
        fixture.rotation.y = float(placement["rotation"])
        fixture.scale = Vector3.ONE * 0.36
        add_child(fixture)

        var accent_color: Color = stage.get("ui_accent", Color(0.18, 0.82, 1.0))
        var pool := OmniLight3D.new()
        pool.name = "StreetLightPool"
        pool.position = Vector3(0.0, 6.05, 2.28)
        pool.light_color = accent_color.darkened(0.16)
        pool.light_energy = 0.48
        pool.omni_range = 6.0
        pool.shadow_enabled = false
        fixture.add_child(pool)

    var pole_material := StandardMaterial3D.new()
    pole_material.albedo_color = Color(0.018, 0.030, 0.036)
    pole_material.metallic = 0.74
    pole_material.roughness = 0.40

    var collar_material := StandardMaterial3D.new()
    collar_material.albedo_color = Color(0.52, 0.12, 0.015)
    collar_material.emission_enabled = true
    collar_material.emission = Color(0.20, 0.025, 0.003)
    collar_material.emission_energy_multiplier = 0.28
    collar_material.roughness = 0.58

    var accent_color: Color = stage.get("ui_accent", Color(0.18, 0.82, 1.0))
    var lamp_material := StandardMaterial3D.new()
    lamp_material.albedo_color = accent_color.lerp(Color(1.0, 1.0, 1.0), 0.28)
    lamp_material.emission_enabled = true
    lamp_material.emission = accent_color
    lamp_material.emission_energy_multiplier = 2.25
    lamp_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED

    var mast_placements := [
        {"position": Vector3(-17.8, 0.0, -12.1), "rotation": 0.58},
        {"position": Vector3(17.8, 0.0, -12.1), "rotation": -0.58},
        {"position": Vector3(-17.8, 0.0, 12.1), "rotation": PI - 0.58},
        {"position": Vector3(17.8, 0.0, 12.1), "rotation": PI + 0.58},
    ]

    for index in range(mast_placements.size()):
        var placement: Dictionary = mast_placements[index]
        var mast := Node3D.new()
        mast.name = "QuarantineMast_%02d" % index
        mast.position = placement["position"]
        mast.rotation.y = float(placement["rotation"])
        add_child(mast)

        var base := MeshInstance3D.new()
        base.name = "Base"
        var base_mesh := CylinderMesh.new()
        base_mesh.top_radius = 0.30
        base_mesh.bottom_radius = 0.36
        base_mesh.height = 0.16
        base.mesh = base_mesh
        base.position.y = 0.08
        base.material_override = pole_material
        mast.add_child(base)

        var pole := MeshInstance3D.new()
        pole.name = "Pole"
        var pole_mesh := CylinderMesh.new()
        pole_mesh.top_radius = 0.075
        pole_mesh.bottom_radius = 0.095
        pole_mesh.height = 3.25
        pole.mesh = pole_mesh
        pole.position.y = 1.70
        pole.material_override = pole_material
        mast.add_child(pole)

        var collar := MeshInstance3D.new()
        collar.name = "HazardCollar"
        var collar_mesh := CylinderMesh.new()
        collar_mesh.top_radius = 0.115
        collar_mesh.bottom_radius = 0.115
        collar_mesh.height = 0.11
        collar.mesh = collar_mesh
        collar.position.y = 0.62
        collar.material_override = collar_material
        mast.add_child(collar)

        var arm := MeshInstance3D.new()
        arm.name = "Arm"
        var arm_mesh := BoxMesh.new()
        arm_mesh.size = Vector3(0.62, 0.085, 0.10)
        arm.mesh = arm_mesh
        arm.position = Vector3(0.0, 3.28, -0.25)
        arm.material_override = pole_material
        mast.add_child(arm)

        var lamp := MeshInstance3D.new()
        lamp.name = "Lamp"
        var lamp_mesh := BoxMesh.new()
        lamp_mesh.size = Vector3(0.34, 0.10, 0.16)
        lamp.mesh = lamp_mesh
        lamp.position = Vector3(0.0, 3.24, -0.55)
        lamp.material_override = lamp_material
        mast.add_child(lamp)

func _build_perimeter_beacons() -> void:
    var beacon_material := StandardMaterial3D.new()
    beacon_material.albedo_color = Color(1.0, 0.10, 0.025)
    beacon_material.emission_enabled = true
    beacon_material.emission = Color(1.0, 0.045, 0.01)
    beacon_material.emission_energy_multiplier = 4.0
    alert_beacon_material = beacon_material

    for index in range(12):
        var angle := TAU * float(index) / 12.0
        var radius := 27.0
        var beacon := MeshInstance3D.new()
        beacon.name = "PerimeterBeacon_%02d" % index
        var mesh := CylinderMesh.new()
        mesh.top_radius = 0.07
        mesh.bottom_radius = 0.13
        mesh.height = 0.72
        beacon.mesh = mesh
        beacon.position = Vector3(cos(angle) * radius, 0.36, sin(angle) * radius)
        beacon.material_override = beacon_material
        add_child(beacon)

func _build_combat_audio() -> void:
    DZAudioMix.ensure_buses()
    impact_audio_voices.clear()
    for voice_index in range(4):
        var voice := AudioStreamPlayer.new()
        voice.name = "ImpactAudio" if voice_index == 0 else "ImpactAudio_%d" % voice_index
        voice.bus = "Impacts"
        voice.volume_db = -11.0
        add_child(voice)
        impact_audio_voices.append(voice)
    impact_audio = impact_audio_voices[0]

    ui_audio_voices.clear()
    for voice_index in range(2):
        var ui_voice := AudioStreamPlayer.new()
        ui_voice.name = "UiAudio" if voice_index == 0 else "UiAudio_%d" % voice_index
        ui_voice.bus = "UI"
        ui_voice.volume_db = -8.5
        ui_voice.process_mode = Node.PROCESS_MODE_ALWAYS
        add_child(ui_voice)
        ui_audio_voices.append(ui_voice)

    boss_audio = AudioStreamPlayer.new()
    boss_audio.name = "BossStinger"
    boss_audio.bus = "SFX"
    boss_audio.volume_db = -6.0
    boss_audio.stream = DZCombatAudio.boss_stinger()
    add_child(boss_audio)

    music_audio = AudioStreamPlayer.new()
    music_audio.name = "RunMusic"
    music_audio.bus = "Music"
    music_audio.volume_db = MUSIC_BASE_DB
    music_audio.stream = DZCombatAudio.run_music_stream()
    add_child(music_audio)
    if music_audio.stream != null:
        music_audio.play()

    music_pressure_audio = AudioStreamPlayer.new()
    music_pressure_audio.name = "PressureMusic"
    music_pressure_audio.bus = "Music"
    music_pressure_audio.volume_db = MUSIC_PRESSURE_BREACH_DB
    music_pressure_audio.stream = DZCombatAudio.pressure_music_stream()
    add_child(music_pressure_audio)
    if music_pressure_audio.stream != null:
        music_pressure_audio.play()

    ambience_audio = AudioStreamPlayer.new()
    ambience_audio.name = "SectorAmbience"
    ambience_audio.bus = "SFX"
    ambience_audio.volume_db = -12.0
    ambience_audio.stream = DZCombatAudio.ambience_stream(stage_id)
    add_child(ambience_audio)
    if ambience_audio.stream != null:
        ambience_audio.play()

    extra_audio_voices.clear()
    for voice_index in range(4):
        var extra_voice := AudioStreamPlayer.new()
        extra_voice.name = "ExtraAudio" if voice_index == 0 else "ExtraAudio_%d" % voice_index
        extra_voice.bus = "SFX"
        extra_voice.volume_db = -7.5
        add_child(extra_voice)
        extra_audio_voices.append(extra_voice)

func _play_extra_cue(key: String, pitch_scale := 1.0, volume_db := -7.5) -> void:
    if extra_audio_voices.is_empty():
        return
    var stream := DZCombatAudio.extra_stream(key)
    if stream == null:
        return
    var voice := extra_audio_voices[extra_audio_index % extra_audio_voices.size()]
    extra_audio_index = (extra_audio_index + 1) % extra_audio_voices.size()
    voice.stream = stream
    voice.pitch_scale = pitch_scale
    voice.volume_db = volume_db
    voice.play()

func _play_ui_audio(key: String, pitch_scale := 1.0) -> void:
    if ui_audio_voices.is_empty():
        return
    if not ui_audio_streams.has(key):
        ui_audio_streams[key] = DZCombatAudio.ui_stream(key)
    var stream := ui_audio_streams.get(key) as AudioStream
    if stream == null:
        return
    var voice := ui_audio_voices[ui_audio_index % ui_audio_voices.size()]
    ui_audio_index = (ui_audio_index + 1) % ui_audio_voices.size()
    voice.stream = stream
    voice.pitch_scale = pitch_scale
    voice.play()

func _play_impact_audio(critical: bool, killed: bool, boss: bool) -> void:
    if haptics_enabled:
        HAPTICS.pulse(HAPTICS.event_for_impact(critical, killed, boss))
    if impact_audio_voices.is_empty():
        return
    var key := "boss" if boss else ("kill" if killed else ("critical" if critical else "hit"))
    if not impact_streams.has(key):
        impact_streams[key] = DZCombatAudio.impact_stream(critical, killed, boss)
    var voice := impact_audio_voices[impact_voice_index % impact_audio_voices.size()]
    impact_voice_index = (impact_voice_index + 1) % impact_audio_voices.size()
    voice.stream = impact_streams[key]
    voice.pitch_scale = randf_range(0.95, 1.05)
    voice.play()

func _play_boss_stinger() -> void:
    if boss_audio != null and boss_audio.stream != null:
        boss_audio.play()
    _play_extra_cue("boss_roar", 0.95, -5.0)
    if music_audio != null and music_audio.playing:
        if music_duck_tween != null and music_duck_tween.is_valid():
            music_duck_tween.kill()
        music_duck_tween = create_tween()
        music_duck_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        music_duck_tween.tween_property(music_audio, "volume_db", MUSIC_DUCK_DB, 0.08)
        music_duck_tween.tween_interval(1.55)
        music_duck_tween.tween_property(music_audio, "volume_db", MUSIC_BASE_DB, 0.70).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func _select_offscreen_threat(candidates: Array, origin: Vector3, view_camera: Camera3D, viewport_size: Vector2) -> DZEnemy:
    # Only off-screen elite/boss threats need a marker. A visible boss must not
    # suppress the direction cue for a different elite outside the camera.
    if view_camera == null or not is_instance_valid(view_camera) or viewport_size.x <= 0.0 or viewport_size.y <= 0.0:
        return null
    var margin := Vector2(84.0, 72.0)
    var best: DZEnemy
    var best_priority := -1
    var best_distance_sq := INF
    for node in candidates:
        if node == null or not is_instance_valid(node):
            continue
        var enemy := node as DZEnemy
        if enemy == null or enemy.dead or (enemy.kind != "elite" and enemy.kind != "boss"):
            continue
        var at := enemy.global_position
        var projected := view_camera.unproject_position(at + Vector3(0.0, 0.9, 0.0))
        var visible := not view_camera.is_position_behind(at) and (
            projected.x >= margin.x and projected.y >= margin.y
            and projected.x <= viewport_size.x - margin.x and projected.y <= viewport_size.y - margin.y
        )
        if visible:
            continue
        var priority := 2 if enemy.kind == "boss" else 1
        var distance_sq := origin.distance_squared_to(at)
        if priority > best_priority or (priority == best_priority and distance_sq < best_distance_sq):
            best = enemy
            best_priority = priority
            best_distance_sq = distance_sq
    return best

func _update_offscreen_threat_indicator() -> void:
    if hud == null or camera == null or player == null or game_over:
        if hud:
            hud.hide_offscreen_threat()
        return

    var viewport_size := get_viewport().get_visible_rect().size
    var best := _select_offscreen_threat(
        get_tree().get_nodes_in_group("enemies"), player.global_position, camera, viewport_size
    )
    if best == null:
        hud.hide_offscreen_threat()
        return

    var best_distance := player.global_position.distance_to(best.global_position)
    var screen_pos := camera.unproject_position(best.global_position + Vector3(0.0, 0.9, 0.0))
    var center := viewport_size * 0.5
    var direction := screen_pos - center
    if camera.is_position_behind(best.global_position):
        direction = -direction
    if direction.length_squared() < 0.001:
        direction = Vector2.RIGHT

    hud.set_offscreen_threat(direction.normalized(), best.kind, best_distance)

func _notification(what: int) -> void:
    if what in [NOTIFICATION_APPLICATION_PAUSED, NOTIFICATION_WM_CLOSE_REQUEST] and DZRunSession.active:
        DZSaveProfile.touch_last_seen(int(Time.get_unix_time_from_system()))
