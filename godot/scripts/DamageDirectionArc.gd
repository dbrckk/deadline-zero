class_name DZDamageDirectionArc
extends Control

var _direction := Vector2.DOWN
var _strength := 0.0
var _reduced := false
var colorblind_safe := false

func _ready() -> void:
    mouse_filter = Control.MOUSE_FILTER_IGNORE
    set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    visible = false

func flash(direction: Vector2, reduced: bool = false) -> void:
    if direction.length_squared() < 0.0001:
        return
    _direction = direction.normalized()
    _reduced = reduced
    _strength = 1.0
    visible = true
    queue_redraw()

func set_colorblind_safe(enabled: bool) -> void:
    colorblind_safe = enabled
    queue_redraw()

func clear() -> void:
    _strength = 0.0
    visible = false
    queue_redraw()

func _process(delta: float) -> void:
    if _strength <= 0.0:
        return
    _strength = maxf(0.0, _strength - maxf(delta, 0.0) * (3.2 if _reduced else 2.0))
    if _strength <= 0.0:
        visible = false
    queue_redraw()

func _draw() -> void:
    if _strength <= 0.0 or size.x <= 0.0 or size.y <= 0.0:
        return
    var center := size * 0.5
    var half := center
    var abs_dir := Vector2(absf(_direction.x), absf(_direction.y))
    var margin := 34.0
    var dist_x := (half.x - margin) / abs_dir.x if abs_dir.x > 0.001 else INF
    var dist_y := (half.y - margin) / abs_dir.y if abs_dir.y > 0.001 else INF
    var edge_space := minf(dist_x, dist_y)
    var radius := clampf(minf(half.x, half.y) * 0.82, 120.0, maxf(120.0, edge_space - 8.0))
    if radius <= 24.0:
        return
    var angle := _direction.angle()
    var alpha := (0.55 if _reduced else 1.0) * _strength
    var width := 8.0 if _reduced else 16.0
    var span := 0.36 if _reduced else 0.42
    draw_arc(center, radius, angle - span, angle + span, 28, Color(0.02, 0.01, 0.01, 0.62 * alpha), width + 12.0, true)
    var arc_color := Color(1.0, 0.62, 0.08, alpha) if colorblind_safe else Color(1.0, 0.14, 0.06, alpha)
    var core_color := Color(0.72, 0.92, 1.0, alpha * 0.92) if colorblind_safe else Color(1.0, 0.80, 0.58, alpha * 0.92)
    draw_arc(center, radius, angle - span, angle + span, 28, arc_color, width, true)
    draw_arc(center, radius, angle - span * 0.72, angle + span * 0.72, 24, core_color, maxf(3.0, width * 0.30), true)
