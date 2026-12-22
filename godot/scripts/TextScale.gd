class_name DZTextScale
extends RefCounted

static func apply(root: Node, enabled: bool) -> void:
    if not enabled or root == null:
        return
    _walk(root)

static func _walk(node: Node) -> void:
    if node is Label or node is Button:
        var control := node as Control
        var current := control.get_theme_font_size("font_size")
        if current > 0 and current < 48:
            control.add_theme_font_size_override("font_size", int(round(float(current) * 1.14)))
    for child in node.get_children():
        _walk(child)
