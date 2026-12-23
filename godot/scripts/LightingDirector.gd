class_name DZLightingDirector
extends Node

var key_light: DirectionalLight3D
var fill_light: OmniLight3D
var rim_lights: Array[OmniLight3D] = []
var practical_lights: Array[OmniLight3D] = []
var landmark_glows: Array[StandardMaterial3D] = []
var stage_theme: Dictionary = {}
var reduced_flashes := false
var boss_phase := 1
var _quality_reduced := false

func build(theme: Dictionary) -> void:
    stage_theme = theme
    key_light = DirectionalLight3D.new()
    key_light.name = "ColdKeyLight"
    key_light.rotation_degrees = theme["key_rot"]
    key_light.light_color = theme["key_color"]
    key_light.light_energy = float(theme["key_energy"])
    key_light.shadow_enabled = true
    key_light.shadow_bias = 0.04
    key_light.shadow_normal_bias = 1.1
    key_light.directional_shadow_mode = DirectionalLight3D.SHADOW_ORTHOGONAL
    key_light.directional_shadow_max_distance = 24.0
    add_child(key_light)

    fill_light = OmniLight3D.new()
    fill_light.name = "ContainmentFill"
    fill_light.position = Vector3(0.0, float(theme["fill_y"]), 0.0)
    fill_light.light_color = theme["fill_color"]
    fill_light.light_energy = float(theme["fill_energy"])
    fill_light.omni_range = float(theme["fill_range"])
    fill_light.omni_attenuation = 1.25
    fill_light.shadow_enabled = false
    add_child(fill_light)

    for side in [-1.0, 1.0]:
        var rim := OmniLight3D.new()
        rim.name = "EmergencyRimL" if side < 0.0 else "EmergencyRimR"
        rim.position = Vector3(side * 17.0, 3.4, -9.0)
        rim.light_color = theme["rim_l"] if side < 0.0 else theme["rim_r"]
        rim.light_energy = float(theme["rim_energy"])
        rim.omni_range = float(theme["rim_range"])
        rim.omni_attenuation = 1.15
        rim.shadow_enabled = false
        add_child(rim)
        rim_lights.append(rim)

    var practical_positions := [Vector3(-11.5, 2.6, -6.5), Vector3(11.5, 2.6, 6.5)]
    for i in range(practical_positions.size()):
        var lamp := OmniLight3D.new()
        lamp.name = "PracticalLight_%02d" % i
        lamp.position = practical_positions[i]
        lamp.light_color = theme["accent"] if i % 2 == 0 else theme["hazard"]
        lamp.light_energy = 0.85
        lamp.omni_range = 7.5
        lamp.omni_attenuation = 1.7
        lamp.shadow_enabled = false
        add_child(lamp)
        practical_lights.append(lamp)
    _apply_quality_state(true)

func _apply_quality_state(force: bool = false) -> void:
    var want_reduced := DZPerformance.effects_reduced()
    if not force and want_reduced == _quality_reduced:
        return
    _quality_reduced = want_reduced
    if key_light != null:
        key_light.shadow_enabled = not want_reduced
    for lamp in practical_lights:
        if lamp != null:
            lamp.visible = not want_reduced

func register_landmark_glows(materials: Array[StandardMaterial3D]) -> void:
    landmark_glows = materials

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled

func set_boss_phase(phase: int) -> void:
    boss_phase = clampi(phase, 1, 3)

func update(elapsed: float, pressure: float, boss_active: bool, relief: float) -> void:
    _apply_quality_state()
    var t := elapsed
    var p := clampf(pressure, 0.0, 1.0)
    if boss_active:
        p = 1.0
    elif relief > 0.0:
        p = 0.08
    var breath := 1.0 if reduced_flashes else 0.92 + 0.08 * (0.5 + 0.5 * sin(t * 2.6))
    for i in range(practical_lights.size()):
        var lamp := practical_lights[i]
        if lamp == null or not lamp.visible:
            continue
        var flicker := 1.0 if reduced_flashes else 0.90 + 0.10 * sin(t * 7.0 + i * 1.9) * sin(t * 3.1 + i * 0.7)
        lamp.light_energy = (0.78 + 0.22 * p) * flicker * breath
    for rim in rim_lights:
        if rim != null:
            rim.light_energy = float(stage_theme.get("rim_energy", 2.6)) * (0.94 + 0.06 * breath)
    if boss_active and boss_phase >= 2:
        var phase_pulse := 1.0 if reduced_flashes else 0.84 + 0.16 * sin(t * (5.0 + float(boss_phase) * 0.9))
        var surge := 0.22 if boss_phase == 2 else 0.42
        var hot := Color(1.0, 0.24, 0.06) if boss_phase == 2 else Color(1.0, 0.10, 0.14)
        for lamp in practical_lights:
            if lamp == null:
                continue
            lamp.light_energy = (0.86 + 0.22 * surge + 0.18 * p) * phase_pulse
            lamp.light_color = (stage_theme.get("hazard", Color(1.0, 0.38, 0.12)) as Color).lerp(hot, 0.45)
        for i in range(rim_lights.size()):
            var rim := rim_lights[i]
            if rim != null:
                var side_hot := Color(1.0, 0.22, 0.06) if i == 0 else hot
                rim.light_color = (stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)) as Color).lerp(side_hot, 0.5)
                rim.light_energy = float(stage_theme.get("rim_energy", 2.6)) * (1.0 + surge) * (0.94 + 0.06 * phase_pulse)
    else:
        for i in range(rim_lights.size()):
            var rim := rim_lights[i]
            if rim != null:
                rim.light_color = stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)) if i == 0 else stage_theme.get("rim_r", stage_theme.get("rim_l", Color(1.0, 0.32, 0.10)))
    for i in range(landmark_glows.size()):
        var mat := landmark_glows[i]
        if mat != null:
            mat.emission_energy_multiplier = 1.82 * (1.0 if reduced_flashes else 0.90 + 0.10 * (0.5 + 0.5 * sin(t * 2.3 + i * 1.7)))
    if fill_light != null:
        fill_light.light_energy = float(stage_theme.get("fill_energy", 1.1)) * (0.94 + 0.06 * p)
