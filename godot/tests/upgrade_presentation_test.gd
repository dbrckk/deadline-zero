extends SceneTree

func _fail(message: String) -> void:
    push_error(message)
    quit(1)

func _init() -> void:
    var catalog_text := FileAccess.get_file_as_string("res://scripts/UpgradeCatalog.gd")
    var hud_text := FileAccess.get_file_as_string("res://scripts/Hud.gd")

    var ids := [
        "damage", "rate", "multishot", "pierce", "incendiary", "cryo",
        "chain", "splash", "crit", "giant", "vitality", "fleet",
        "armor", "regen", "xp_gain", "magnet",
        "dash_servo", "siphon", "field_medic", "shock_dash",
        "storm_cyclone", "absolute_zero", "arc_breaker"
    ]
    for id in ids:
        if not catalog_text.contains("\"" + id + "\":"):
            _fail("Upgrade catalog is missing id: %s" % id)
            return
        if not hud_text.contains("\"" + id + "\""):
            _fail("HUD presentation is missing id: %s" % id)
            return

    for family in ["OFFENSE", "SURVIVAL", "BARRAGE", "CADENCE", "ELEMENTAL", "PRECISION", "MOBILITY", "UTILITY", "EVOLUTION"]:
        if not catalog_text.contains("\"family\": \"" + family + "\""):
            _fail("Upgrade catalog is missing family: %s" % family)
            return

    var required_hud := [
        "func _upgrade_glyph",
        "func _upgrade_color",
        "func _style_upgrade_card",
        "StyleBoxFlat.new()",
        "upgrade_family_labels",
        "upgrade_detail_labels",
        "upgrade_card_panels",
        "UpgradeSubtitle",
        "shadow_size = 14",
        "card_style.border_width_top = 4",
        "upgrade_entry_tween",
        "Tween.TWEEN_PAUSE_PROCESS",
        "float(i) * 0.040"
    ]
    for token in required_hud:
        if not hud_text.contains(token):
            _fail("HUD upgrade presentation is missing token: %s" % token)
            return

    print("godot upgrade presentation test passed")
    quit(0)
