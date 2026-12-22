class_name DZFieldCache
extends Node3D

signal collected(cache: DZFieldCache)

var target: Node3D
var lifetime := 24.0
var age := 0.0
var combat_enabled := true
var visual_root: Node3D
var clock := 0.0

const COLLECT_RADIUS := 1.35

func _ready() -> void:
    add_to_group("field_caches")
    var authored := DZAssetLibrary.industrial_crate()
    if authored != null:
        visual_root = authored
        visual_root.scale = Vector3.ONE * 0.62
        add_child(visual_root)

func set_combat_enabled(enabled: bool) -> void:
    combat_enabled = enabled

func _process(delta: float) -> void:
    if not combat_enabled:
        return
    age += delta
    clock += delta
    if visual_root != null:
        visual_root.rotation.y += delta * 0.85
        visual_root.position.y = 0.04 + 0.07 * (0.5 + 0.5 * sin(clock * 2.2))
    if age >= lifetime:
        queue_free()
        return
    if target == null or not is_instance_valid(target):
        return
    if not is_instance_valid(target):
        return
    if target.has_method("heal") and float(target.get("health")) <= 0.0:
        return
    if target.global_position.distance_to(global_position) <= COLLECT_RADIUS:
        collected.emit(self)
        queue_free()
