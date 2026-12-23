class_name DZAccessibility
extends RefCounted

static var colorblind_safe := false

static func danger_primary() -> Color:
    return Color(1.0, 0.62, 0.08) if colorblind_safe else Color(1.0, 0.22, 0.025)

static func danger_hot() -> Color:
    return Color(0.78, 0.94, 1.0) if colorblind_safe else Color(1.0, 0.075, 0.006)

static func danger_albedo_alpha(target_alpha: float) -> Color:
    var base := danger_primary()
    return Color(base.r, base.g, base.b, target_alpha)

static func hazard_accent(fallback: Color) -> Color:
    return Color(1.0, 0.66, 0.10) if colorblind_safe else fallback

static func hostile_bolt_color() -> Color:
    # Hostile bolts use hot orange so they never read as friendly cyan player fire.
    return Color(1.0, 0.82, 0.24) if colorblind_safe else Color(1.0, 0.30, 0.08)
