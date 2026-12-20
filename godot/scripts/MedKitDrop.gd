class_name DZMedKitDrop
extends Node3D

signal collected(heal_amount: int)

var target: Node3D
var heal_amount := 22
var lifetime := 18.0
var age := 0.0
var combat_enabled := true
var visual_root: Node3D
var halo_visual: MeshInstance3D

const COLLECT_RADIUS := 0.85
const MAGNET_RADIUS := 2.8
const APPROACH_SPEED := 4.2
const SPAWN_GRACE := 0.35

static var _shared_body_mesh: BoxMesh
static var _shared_lid_mesh: BoxMesh
static var _shared_band_mesh: BoxMesh
static var _shared_cross_long_mesh: BoxMesh
static var _shared_cross_short_mesh: BoxMesh
static var _shared_halo_mesh: TorusMesh
static var _shared_body_material: StandardMaterial3D
static var _shared_trim_material: StandardMaterial3D
static var _shared_cross_material: StandardMaterial3D
static var _shared_halo_material: StandardMaterial3D

static func _box_mesh(cache_key: String, size: Vector3) -> BoxMesh:
    match cache_key:
        "body":
            if _shared_body_mesh == null:
                _shared_body_mesh = BoxMesh.new()
                _shared_body_mesh.size = size
            return _shared_body_mesh
        "lid":
            if _shared_lid_mesh == null:
                _shared_lid_mesh = BoxMesh.new()
                _shared_lid_mesh.size = size
            return _shared_lid_mesh
        "band":
            if _shared_band_mesh == null:
                _shared_band_mesh = BoxMesh.new()
                _shared_band_mesh.size = size
            return _shared_band_mesh
        "cross_long":
            if _shared_cross_long_mesh == null:
                _shared_cross_long_mesh = BoxMesh.new()
                _shared_cross_long_mesh.size = size
            return _shared_cross_long_mesh
        _:
            if _shared_cross_short_mesh == null:
                _shared_cross_short_mesh = BoxMesh.new()
                _shared_cross_short_mesh.size = size
            return _shared_cross_short_mesh

static func _body_material() -> StandardMaterial3D:
    if _shared_body_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.065, 0.135, 0.115)
        material.metallic = 0.56
        material.roughness = 0.38
        _shared_body_material = material
    return _shared_body_material

static func _trim_material() -> StandardMaterial3D:
    if _shared_trim_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.66, 0.92, 0.79)
        material.metallic = 0.22
        material.roughness = 0.34
        material.emission_enabled = true
        material.emission = Color(0.12, 0.55, 0.34)
        material.emission_energy_multiplier = 0.48
        _shared_trim_material = material
    return _shared_trim_material

static func _cross_material() -> StandardMaterial3D:
    if _shared_cross_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.46, 1.0, 0.70)
        material.emission_enabled = true
        material.emission = Color(0.16, 1.0, 0.54)
        material.emission_energy_multiplier = 2.35
        material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
        _shared_cross_material = material
    return _shared_cross_material

static func _halo_material() -> StandardMaterial3D:
    if _shared_halo_material == null:
        var material := StandardMaterial3D.new()
        material.albedo_color = Color(0.18, 0.92, 0.58, 0.72)
        material.emission_enabled = true
        material.emission = Color(0.10, 1.0, 0.52)
        material.emission_energy_multiplier = 1.65
        material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
        material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
        material.cull_mode = BaseMaterial3D.CULL_DISABLED
        _shared_halo_material = material
    return _shared_halo_material

static func _halo_mesh() -> TorusMesh:
    if _shared_halo_mesh == null:
        _shared_halo_mesh = TorusMesh.new()
        _shared_halo_mesh.inner_radius = 0.34
        _shared_halo_mesh.outer_radius = 0.41
        _shared_halo_mesh.rings = 20
        _shared_halo_mesh.ring_segments = 6
    return _shared_halo_mesh

func _ready() -> void:
    add_to_group("pickups")
    _build_visual()

func _build_visual() -> void:
    visual_root = Node3D.new()
    visual_root.name = "MedKitVisual"
    add_child(visual_root)

    var body := MeshInstance3D.new()
    body.name = "MedKitBody"
    body.mesh = _box_mesh("body", Vector3(0.42, 0.26, 0.34))
    body.position.y = 0.16
    body.material_override = _body_material()
    body.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    visual_root.add_child(body)

    var band := MeshInstance3D.new()
    band.name = "MedKitBand"
    band.mesh = _box_mesh("band", Vector3(0.45, 0.075, 0.12))
    band.position.y = 0.16
    band.material_override = _trim_material()
    band.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    visual_root.add_child(band)

    var lid := MeshInstance3D.new()
    lid.name = "MedKitLid"
    lid.mesh = _box_mesh("lid", Vector3(0.34, 0.035, 0.26))
    lid.position.y = 0.305
    lid.material_override = _trim_material()
    lid.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    visual_root.add_child(lid)

    var cross_long := MeshInstance3D.new()
    cross_long.name = "MedKitCrossLong"
    cross_long.mesh = _box_mesh("cross_long", Vector3(0.22, 0.032, 0.07))
    cross_long.position = Vector3(0.0, 0.342, 0.0)
    cross_long.material_override = _cross_material()
    cross_long.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    visual_root.add_child(cross_long)

    var cross_short := MeshInstance3D.new()
    cross_short.name = "MedKitCrossShort"
    cross_short.mesh = _box_mesh("cross_short", Vector3(0.07, 0.032, 0.22))
    cross_short.position = Vector3(0.0, 0.346, 0.0)
    cross_short.material_override = _cross_material()
    cross_short.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    visual_root.add_child(cross_short)

    halo_visual = MeshInstance3D.new()
    halo_visual.name = "MedKitHalo"
    halo_visual.mesh = _halo_mesh()
    halo_visual.position.y = 0.028
    halo_visual.material_override = _halo_material()
    halo_visual.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(halo_visual)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += maxf(delta, 0.0)
    var appear := clampf(age / 0.22, 0.0, 1.0)
    if visual_root != null:
        visual_root.scale = Vector3.ONE * (0.55 + 0.45 * appear)
        visual_root.rotation.y = age * 1.55
        visual_root.position.y = sin(age * 3.2) * 0.055
    if halo_visual != null:
        var pulse := 0.93 + (0.5 + 0.5 * sin(age * 5.2)) * 0.12
        halo_visual.scale = Vector3.ONE * pulse * (0.55 + 0.45 * appear)
    if age >= lifetime:
        queue_free()
        return
    if target == null or not is_instance_valid(target) or age < SPAWN_GRACE:
        return
    if target.get("health") != null and float(target.get("health")) <= 0.0:
        return
    var flat_target := target.global_position
    flat_target.y = global_position.y
    var distance := global_position.distance_to(flat_target)
    if distance < MAGNET_RADIUS and distance > 0.05:
        var pull := clampf(delta * APPROACH_SPEED, 0.0, 1.0)
        global_position = global_position.lerp(flat_target, pull)
        distance = global_position.distance_to(flat_target)
    if distance <= COLLECT_RADIUS and target.has_method("heal"):
        var healed := int(round(float(target.call("heal", float(heal_amount)))))
        if healed > 0:
            collected.emit(healed)
            queue_free()
