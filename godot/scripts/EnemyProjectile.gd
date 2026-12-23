class_name DZEnemyProjectile
extends Node3D

var velocity := Vector3.ZERO
var damage := 0.0
var target: Node3D
var lifetime := 4.0
var hit_radius := 0.72
var combat_enabled := true
var resolved := false

static var _core_mesh: SphereMesh
static var _halo_mesh: SphereMesh
static var _trail_mesh: BoxMesh
static var _core_material: StandardMaterial3D
static var _halo_material: StandardMaterial3D
static var _trail_material: ShaderMaterial
static var _material_mode := -1

func configure(target_position: Vector3, chase_target: Node3D, amount: float, speed := 8.6) -> void:
    target = chase_target
    damage = amount
    var direction := target_position - global_position
    direction.y = 0.0
    if direction.length_squared() < 0.001:
        direction = Vector3.FORWARD
    velocity = direction.normalized() * speed

func _ready() -> void:
    add_to_group("hostile_projectiles")
    _build_visual()

func _physics_process(delta: float) -> void:
    if not combat_enabled or resolved:
        return
    lifetime -= delta
    if lifetime <= 0.0:
        queue_free()
        return
    global_position += velocity * delta
    if target == null or not is_instance_valid(target):
        return
    var offset := target.global_position - global_position
    offset.y = 0.0
    if offset.length() <= hit_radius:
        _hit_target()

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled
    if not enabled:
        velocity = Vector3.ZERO

func _hit_target() -> void:
    if resolved:
        return
    resolved = true
    if target != null and is_instance_valid(target) and target.has_method("take_damage"):
        if target is DZPlayer:
            target.take_damage(damage, global_position)
        else:
            target.take_damage(damage)
    queue_free()

static func _shared_core_mesh() -> SphereMesh:
    if _core_mesh != null:
        return _core_mesh
    _core_mesh = SphereMesh.new()
    _core_mesh.radius = 0.13
    _core_mesh.height = 0.26
    _core_mesh.radial_segments = 10
    _core_mesh.rings = 5
    return _core_mesh

static func _shared_halo_mesh() -> SphereMesh:
    if _halo_mesh != null:
        return _halo_mesh
    _halo_mesh = SphereMesh.new()
    _halo_mesh.radius = 0.24
    _halo_mesh.height = 0.48
    _halo_mesh.radial_segments = 10
    _halo_mesh.rings = 5
    return _halo_mesh

static func _shared_trail_mesh() -> BoxMesh:
    if _trail_mesh != null:
        return _trail_mesh
    _trail_mesh = BoxMesh.new()
    _trail_mesh.size = Vector3(0.07, 0.07, 0.78)
    return _trail_mesh

static func _sync_material_mode() -> void:
    var mode := 1 if DZAccessibility.colorblind_safe else 0
    if _material_mode == mode:
        return
    _material_mode = mode
    _core_material = null
    _halo_material = null
    _trail_material = null

static func _shared_core_material() -> StandardMaterial3D:
    _sync_material_mode()
    if _core_material != null:
        return _core_material
    var bolt := DZAccessibility.hostile_bolt_color()
    _core_material = StandardMaterial3D.new()
    _core_material.albedo_color = bolt.lightened(0.08)
    _core_material.emission_enabled = true
    _core_material.emission = bolt.darkened(0.12)
    _core_material.emission_energy_multiplier = 4.6
    _core_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    return _core_material

static func _shared_halo_material() -> StandardMaterial3D:
    _sync_material_mode()
    if _halo_material != null:
        return _halo_material
    var bolt := DZAccessibility.hostile_bolt_color()
    _halo_material = StandardMaterial3D.new()
    _halo_material.albedo_color = Color(bolt.r, bolt.g, bolt.b, 0.18)
    _halo_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    _halo_material.emission_enabled = true
    _halo_material.emission = bolt.darkened(0.18)
    _halo_material.emission_energy_multiplier = 2.0
    _halo_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    return _halo_material

static func _shared_trail_material() -> ShaderMaterial:
    _sync_material_mode()
    if _trail_material != null:
        return _trail_material
    var bolt := DZAccessibility.hostile_bolt_color()
    var material := ShaderMaterial.new()
    material.shader = load("res://shaders/projectile_trail.gdshader")
    material.set_shader_parameter("trail_color", Color(bolt.r, bolt.g, bolt.b, 0.86))
    material.set_shader_parameter("energy", 2.9)
    _trail_material = material
    return _trail_material

func _build_visual() -> void:
    var core := MeshInstance3D.new()
    core.name = "HarrierBoltCore"
    core.mesh = _shared_core_mesh()
    core.material_override = _shared_core_material()
    core.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(core)

    var halo := MeshInstance3D.new()
    halo.name = "HarrierBoltHalo"
    halo.mesh = _shared_halo_mesh()
    halo.material_override = _shared_halo_material()
    halo.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(halo)

    var trail := MeshInstance3D.new()
    trail.name = "HarrierBoltTrail"
    trail.mesh = _shared_trail_mesh()
    trail.position = Vector3(0.0, 0.0, 0.42)
    trail.material_override = _shared_trail_material()
    trail.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    add_child(trail)

    if velocity.length_squared() > 0.01:
        look_at(global_position + velocity.normalized(), Vector3.UP)
