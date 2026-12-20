class_name DZSectorHazard
extends Node3D

var target: Node3D
var accent := Color(1.0, 0.42, 0.08)
var phase_offset := 0.5
var difficulty := 1.0
var age := 0.0
var combat_enabled := true
var damage_applied := false

var warning_ring: MeshInstance3D
var warning_ticks: Node3D
var danger_disc: MeshInstance3D
var eruption_column: MeshInstance3D
var vent_core: MeshInstance3D
var audio: AudioStreamPlayer3D
var warning_audio_played := false
var blast_audio_played := false
var ring_material: StandardMaterial3D
var tick_material: StandardMaterial3D
var disc_material: StandardMaterial3D
var column_material: StandardMaterial3D
var core_material: StandardMaterial3D

const CYCLE_SECONDS := 6.4
const WARNING_SECONDS := 1.25
const BLAST_SECONDS := 0.32
const BLAST_RADIUS := 1.70
const BASE_DAMAGE := 12.0

static var _base_material: StandardMaterial3D
static var _grate_mesh: CylinderMesh
static var _ring_mesh: TorusMesh
static var _tick_mesh: BoxMesh
static var _disc_mesh: CylinderMesh
static var _column_mesh: CylinderMesh

static func _grate_material() -> StandardMaterial3D:
    if _base_material == null:
        _base_material = StandardMaterial3D.new()
        _base_material.albedo_texture = load("res://assets/third_party/polyhaven/metal_grate_rusty/metal_grate_rusty_diff_1k.jpg") as Texture2D
        _base_material.normal_enabled = true
        _base_material.normal_texture = load("res://assets/third_party/polyhaven/metal_grate_rusty/metal_grate_rusty_nor_gl_1k.jpg") as Texture2D
        _base_material.normal_scale = 0.75
        _base_material.albedo_color = Color(0.58, 0.52, 0.46)
        _base_material.metallic = 0.62
        _base_material.roughness = 0.54
        _base_material.uv1_triplanar = true
        _base_material.uv1_scale = Vector3(0.9, 0.9, 0.9)
    return _base_material

static func _get_grate_mesh() -> CylinderMesh:
    if _grate_mesh == null:
        _grate_mesh = CylinderMesh.new()
        _grate_mesh.top_radius = 0.78
        _grate_mesh.bottom_radius = 0.88
        _grate_mesh.height = 0.075
        _grate_mesh.radial_segments = 18
        _grate_mesh.rings = 1
    return _grate_mesh

static func _get_ring_mesh() -> TorusMesh:
    if _ring_mesh == null:
        _ring_mesh = TorusMesh.new()
        _ring_mesh.inner_radius = 1.50
        _ring_mesh.outer_radius = 1.68
        _ring_mesh.rings = 32
        _ring_mesh.ring_segments = 6
    return _ring_mesh

static func _get_tick_mesh() -> BoxMesh:
    if _tick_mesh == null:
        _tick_mesh = BoxMesh.new()
        _tick_mesh.size = Vector3(0.13, 0.022, 0.34)
    return _tick_mesh

static func _get_disc_mesh() -> CylinderMesh:
    if _disc_mesh == null:
        _disc_mesh = CylinderMesh.new()
        _disc_mesh.top_radius = 1.58
        _disc_mesh.bottom_radius = 1.58
        _disc_mesh.height = 0.012
        _disc_mesh.radial_segments = 24
        _disc_mesh.rings = 1
    return _disc_mesh

static func _get_column_mesh() -> CylinderMesh:
    if _column_mesh == null:
        _column_mesh = CylinderMesh.new()
        _column_mesh.top_radius = 0.55
        _column_mesh.bottom_radius = 1.48
        _column_mesh.height = 2.20
        _column_mesh.radial_segments = 18
        _column_mesh.rings = 2
    return _column_mesh

func _ready() -> void:
    add_to_group("sector_hazards")
    audio = AudioStreamPlayer3D.new()
    audio.name = "HazardAudio"
    audio.bus = "SFX"
    audio.unit_size = 5.0
    audio.max_distance = 24.0
    audio.volume_db = -5.0
    add_child(audio)
    _build_visual()

func _play_cue(key: String) -> void:
    if audio == null:
        return
    var stream := DZCombatAudio.ui_stream(key)
    if stream == null:
        return
    audio.stream = stream
    audio.play()

func _build_visual() -> void:
    var grate := MeshInstance3D.new()
    grate.name = "VentGrate"
    grate.mesh = _get_grate_mesh()
    grate.position.y = 0.038
    grate.material_override = _grate_material()
    grate.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(grate)

    core_material = StandardMaterial3D.new()
    core_material.albedo_color = accent
    core_material.emission_enabled = true
    core_material.emission = accent
    core_material.emission_energy_multiplier = 1.15
    core_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    vent_core = MeshInstance3D.new()
    vent_core.name = "VentCore"
    var core_mesh := CylinderMesh.new()
    core_mesh.top_radius = 0.42
    core_mesh.bottom_radius = 0.48
    core_mesh.height = 0.085
    core_mesh.radial_segments = 14
    core_mesh.rings = 1
    vent_core.mesh = core_mesh
    vent_core.position.y = 0.085
    vent_core.material_override = core_material
    vent_core.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(vent_core)

    ring_material = StandardMaterial3D.new()
    ring_material.albedo_color = Color(accent.r, accent.g, accent.b, 0.56)
    ring_material.emission_enabled = true
    ring_material.emission = accent
    ring_material.emission_energy_multiplier = 2.1
    ring_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    ring_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    ring_material.cull_mode = BaseMaterial3D.CULL_DISABLED
    warning_ring = MeshInstance3D.new()
    warning_ring.name = "WarningRing"
    warning_ring.mesh = _get_ring_mesh()
    warning_ring.position.y = 0.052
    warning_ring.material_override = ring_material
    warning_ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    warning_ring.visible = false
    add_child(warning_ring)

    var tick_tint: Color = accent.lerp(Color(1.0, 1.0, 1.0), 0.42)
    tick_material = StandardMaterial3D.new()
    tick_material.albedo_color = tick_tint
    tick_material.emission_enabled = true
    tick_material.emission = tick_tint
    tick_material.emission_energy_multiplier = 2.2
    tick_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    warning_ticks = Node3D.new()
    warning_ticks.name = "WarningTicks"
    warning_ticks.visible = false
    add_child(warning_ticks)
    for index in range(8):
        var angle := TAU * float(index) / 8.0
        var tick := MeshInstance3D.new()
        tick.name = "Tick%d" % index
        tick.mesh = _get_tick_mesh()
        tick.position = Vector3(cos(angle) * 1.82, 0.064, sin(angle) * 1.82)
        tick.rotation.y = -angle
        tick.material_override = tick_material
        tick.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        warning_ticks.add_child(tick)

    disc_material = StandardMaterial3D.new()
    disc_material.albedo_color = Color(accent.r, accent.g, accent.b, 0.12)
    disc_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    disc_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    disc_material.cull_mode = BaseMaterial3D.CULL_DISABLED
    danger_disc = MeshInstance3D.new()
    danger_disc.name = "DangerDisc"
    danger_disc.mesh = _get_disc_mesh()
    danger_disc.position.y = 0.032
    danger_disc.material_override = disc_material
    danger_disc.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    danger_disc.visible = false
    add_child(danger_disc)

    column_material = StandardMaterial3D.new()
    column_material.albedo_color = Color(accent.r, accent.g, accent.b, 0.42)
    column_material.emission_enabled = true
    column_material.emission = accent
    column_material.emission_energy_multiplier = 1.35
    column_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    column_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    column_material.cull_mode = BaseMaterial3D.CULL_DISABLED
    eruption_column = MeshInstance3D.new()
    eruption_column.name = "EruptionColumn"
    eruption_column.mesh = _get_column_mesh()
    eruption_column.position.y = 1.10
    eruption_column.material_override = column_material
    eruption_column.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    eruption_column.visible = false
    add_child(eruption_column)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        warning_ring.visible = false
        warning_ticks.visible = false
        danger_disc.visible = false
        eruption_column.visible = false
        core_material.emission_energy_multiplier = 1.15
        if audio != null:
            audio.stop()

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += maxf(delta, 0.0)
    var local := fposmod(age + phase_offset, CYCLE_SECONDS)
    if local < WARNING_SECONDS:
        damage_applied = false
        var progress := local / WARNING_SECONDS
        warning_ring.visible = true
        var ring_scale := lerpf(0.80, 1.0, progress)
        warning_ring.scale = Vector3(ring_scale, 1.0, ring_scale)
        ring_material.albedo_color.a = lerpf(0.34, 0.78, progress)
        ring_material.emission_energy_multiplier = lerpf(1.55, 2.7, progress)
        warning_ticks.visible = true
        warning_ticks.rotation.y = age * 1.35
        var tick_scale := lerpf(0.78, 1.0, progress)
        warning_ticks.scale = Vector3(tick_scale, 1.0, tick_scale)
        tick_material.emission_energy_multiplier = lerpf(1.6, 3.0, progress)
        danger_disc.visible = true
        disc_material.albedo_color.a = lerpf(0.06, 0.20, progress)
        eruption_column.visible = false
        core_material.emission_energy_multiplier = lerpf(1.25, 4.2, progress)
        if not warning_audio_played:
            warning_audio_played = true
            blast_audio_played = false
            _play_cue("hazard_warning")
    elif local < WARNING_SECONDS + BLAST_SECONDS:
        var progress := (local - WARNING_SECONDS) / BLAST_SECONDS
        warning_ring.visible = false
        warning_ticks.visible = false
        danger_disc.visible = true
        disc_material.albedo_color.a = lerpf(0.40, 0.0, progress)
        eruption_column.visible = true
        var column_scale := lerpf(0.72, 1.18, progress)
        eruption_column.scale = Vector3(column_scale, 1.0, column_scale)
        column_material.albedo_color.a = lerpf(0.52, 0.0, progress)
        core_material.emission_energy_multiplier = lerpf(4.8, 1.8, progress)
        if not blast_audio_played:
            blast_audio_played = true
            _play_cue("hazard_blast")
        if not damage_applied:
            damage_applied = true
            _apply_blast_damage()
    else:
        warning_ring.visible = false
        warning_ticks.visible = false
        danger_disc.visible = false
        eruption_column.visible = false
        core_material.emission_energy_multiplier = 1.15
        warning_audio_played = false
        blast_audio_played = false

func _apply_blast_damage() -> void:
    if target == null or not is_instance_valid(target) or not target.has_method("take_damage"):
        return
    var delta_pos := target.global_position - global_position
    var distance := Vector2(delta_pos.x, delta_pos.z).length()
    if distance <= BLAST_RADIUS:
        target.call("take_damage", BASE_DAMAGE * difficulty)
