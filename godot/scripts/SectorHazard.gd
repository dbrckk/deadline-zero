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
var telegraph: MeshInstance3D
var telegraph_material: ShaderMaterial
var eruption_flash_material: ShaderMaterial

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
    var display_accent := DZAccessibility.hazard_accent(accent)
    core_material = StandardMaterial3D.new()
    core_material.albedo_color = display_accent
    core_material.emission_enabled = true
    core_material.emission = display_accent
    core_material.emission_energy_multiplier = 1.15
    core_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    var authored_vent := DZAssetLibrary.sector_vent()
    if authored_vent != null:
        authored_vent.name = "AuthoredVent"
        add_child(authored_vent)
        vent_core = authored_vent.find_child("VentCore", true, false) as MeshInstance3D
        var grate_node := authored_vent.find_child("VentGrate", true, false) as MeshInstance3D
        if grate_node != null:
            grate_node.name = "AuthoredVentGrate"
        if vent_core != null:
            vent_core.material_override = core_material
            vent_core.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    else:
        vent_core = null

    telegraph = MeshInstance3D.new()
    telegraph.name = "HazardTelegraph"
    var quad := QuadMesh.new()
    quad.size = Vector2(4.4, 4.4)
    telegraph.mesh = quad
    telegraph.position.y = 0.046
    telegraph.rotation_degrees.x = -90.0
    telegraph.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    telegraph_material = ShaderMaterial.new()
    telegraph_material.shader = load("res://shaders/hazard_telegraph.gdshader")
    telegraph_material.set_shader_parameter("accent", display_accent)
    telegraph_material.set_shader_parameter("radius_ratio", BLAST_RADIUS / 4.4)
    telegraph.material_override = telegraph_material
    telegraph.visible = false
    add_child(telegraph)

    column_material = StandardMaterial3D.new()
    column_material.albedo_color = Color(display_accent.r, display_accent.g, display_accent.b, 0.42)
    column_material.emission_enabled = true
    column_material.emission = display_accent
    eruption_column = MeshInstance3D.new()
    eruption_column.name = "EruptionColumn"
    var cross := ArrayMesh.new()
    var st := SurfaceTool.new()
    st.begin(Mesh.PRIMITIVE_TRIANGLES)
    for plane in [0.0, 90.0]:
        var ang := deg_to_rad(plane)
        var xdir := Vector3(cos(ang), 0.0, sin(ang)) * 1.15
        var a := -xdir + Vector3(0, 0, 0)
        var b := xdir
        var c := xdir + Vector3(0, 2.4, 0)
        var d := -xdir + Vector3(0, 2.4, 0)
        st.set_uv(Vector2(0, 1)); st.add_vertex(a)
        st.set_uv(Vector2(1, 1)); st.add_vertex(b)
        st.set_uv(Vector2(1, 0)); st.add_vertex(c)
        st.set_uv(Vector2(0, 1)); st.add_vertex(a)
        st.set_uv(Vector2(1, 0)); st.add_vertex(c)
        st.set_uv(Vector2(0, 0)); st.add_vertex(d)
    eruption_column.mesh = st.commit()
    var eruption_mat := ShaderMaterial.new()
    eruption_mat.shader = load("res://shaders/hazard_eruption.gdshader")
    eruption_mat.set_shader_parameter("accent", Color(display_accent.r, display_accent.g, display_accent.b, 0.82))
    eruption_flash_material = eruption_mat
    eruption_column.material_override = eruption_mat
    eruption_column.position.y = 0.05
    eruption_column.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    eruption_column.visible = false
    add_child(eruption_column)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        if telegraph != null:
            telegraph.visible = false
        if eruption_column != null:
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
        telegraph.visible = true
        telegraph_material.set_shader_parameter("progress", progress)
        telegraph_material.set_shader_parameter("blast", 0.0)
        telegraph_material.set_shader_parameter("clock", age)
        eruption_column.visible = false
        core_material.emission_energy_multiplier = lerpf(1.25, 4.2, progress)
        if not warning_audio_played:
            warning_audio_played = true
            blast_audio_played = false
            _play_cue("hazard_warning")
    elif local < WARNING_SECONDS + BLAST_SECONDS:
        var progress := (local - WARNING_SECONDS) / BLAST_SECONDS
        telegraph.visible = true
        telegraph_material.set_shader_parameter("progress", 1.0)
        telegraph_material.set_shader_parameter("blast", 1.0 - progress * 0.75)
        telegraph_material.set_shader_parameter("clock", age)
        eruption_column.visible = true
        var column_scale := lerpf(0.72, 1.18, progress)
        eruption_column.scale = Vector3(column_scale, 1.0, column_scale)
        eruption_flash_material.set_shader_parameter("progress", progress)
        eruption_flash_material.set_shader_parameter("clock", age)
        core_material.emission_energy_multiplier = lerpf(4.8, 1.8, progress)
        if not blast_audio_played:
            blast_audio_played = true
            _play_cue("hazard_blast")
        if not damage_applied:
            damage_applied = true
            _apply_blast_damage()
    else:
        telegraph.visible = false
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
        if target is DZPlayer:
            target.call("take_damage", BASE_DAMAGE * difficulty, global_position)
        else:
            target.call("take_damage", BASE_DAMAGE * difficulty)
