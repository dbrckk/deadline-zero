class_name DZPerformance
extends RefCounted

static var low_effects := false
static var auto_low_effects := false

static func effects_reduced() -> bool:
    return low_effects or auto_low_effects
