extends Control

var profile: Dictionary = {}
var active_tab := "stages"
var status_message := ""
var card_list: VBoxContainer
var status_label: Label
var upgrade_button: Button
var deploy_button: Button
var scrap_label: Label
var tab_buttons: Dictionary = {}
var briefing_panel: PanelContainer
var briefing_title: Label
var briefing_body: Label
var diorama_viewport: SubViewport
var diorama_world: Node3D
var diorama_actor_root: Node3D
var diorama_actor: DZPlayer
var diorama_key_light: DirectionalLight3D
var diorama_rim_light: DirectionalLight3D
var diorama_ring_material: StandardMaterial3D
var diorama_floor_material: StandardMaterial3D
var diorama_signature := ""
var diorama_clock := 0.0

const BACKGROUND := Color(0.020, 0.031, 0.042)
const ACCENT_CYAN := Color(0.18, 0.82, 1.0)
const ACCENT_AMBER := Color(1.0, 0.64, 0.20)
const ACCENT_DANGER := Color(1.0, 0.36, 0.24)
const TEXT_MUTED := Color(0.52, 0.64, 0.72)

func _ready() -> void:
    profile = DZSaveProfile.load_profile()
    var now := int(Time.get_unix_time_from_system())
    var idle_scrap := DZMetaProgression.grant_idle(profile, now)
    if idle_scrap > 0:
        status_message = "OFFLINE SALVAGE +%d SCRAP" % idle_scrap
        if not DZSaveProfile.save_profile(profile):
            status_message = "SAVE FAILED"
    _ensure_home_audio_buses()
    _build()
    _refresh()

func _ensure_home_audio_buses() -> void:
    for bus_name in ["SFX", "Music"]:
        if AudioServer.get_bus_index(bus_name) < 0:
            AudioServer.add_bus()
            AudioServer.set_bus_name(AudioServer.bus_count - 1, bus_name)

func _process(delta: float) -> void:
    if diorama_actor == null or not is_instance_valid(diorama_actor):
        return
    diorama_clock += maxf(delta, 0.0)
    diorama_actor.rotation.y = 1.12 + sin(diorama_clock * 0.72) * 0.28
    if diorama_ring_material != null:
        diorama_ring_material.emission_energy_multiplier = 1.15 + 0.20 * (0.5 + 0.5 * sin(diorama_clock * 2.1))

func _notification(what: int) -> void:
    if what in [NOTIFICATION_APPLICATION_PAUSED, NOTIFICATION_WM_CLOSE_REQUEST] and not profile.is_empty():
        profile["last_seen_unix"] = int(Time.get_unix_time_from_system())
        if not DZSaveProfile.save_profile(profile):
            push_error("DEADLINE_ZERO_PROFILE_SAVE_FAILED")

func _build() -> void:
    var bg := ColorRect.new()
    bg.name = "CampBackground"
    bg.color = BACKGROUND
    bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
    bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    add_child(bg)

    var top_rule := ColorRect.new()
    top_rule.color = Color(0.12, 0.72, 0.92, 0.78)
    top_rule.mouse_filter = Control.MOUSE_FILTER_IGNORE
    top_rule.set_anchors_preset(Control.PRESET_TOP_WIDE)
    top_rule.offset_bottom = 3.0
    add_child(top_rule)

    var margin := MarginContainer.new()
    margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    margin.add_theme_constant_override("margin_left", 20)
    margin.add_theme_constant_override("margin_right", 20)
    margin.add_theme_constant_override("margin_top", 24)
    margin.add_theme_constant_override("margin_bottom", 24)
    add_child(margin)

    var column := VBoxContainer.new()
    column.add_theme_constant_override("separation", 14)
    margin.add_child(column)

    var header := HBoxContainer.new()
    header.add_theme_constant_override("separation", 12)
    column.add_child(header)

    var titles := VBoxContainer.new()
    titles.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    titles.add_theme_constant_override("separation", 2)
    header.add_child(titles)

    var kicker := Label.new()
    kicker.text = "FIELD CAMP // OFFLINE"
    kicker.add_theme_font_size_override("font_size", 12)
    kicker.add_theme_color_override("font_color", Color(0.34, 0.72, 0.86))
    titles.add_child(kicker)

    var title := Label.new()
    title.text = "DEADLINE: ZERO"
    title.add_theme_font_size_override("font_size", 30)
    title.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    titles.add_child(title)

    var scrap_panel := PanelContainer.new()
    scrap_panel.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    scrap_panel.add_theme_stylebox_override(
        "panel",
        _style_box(Color(0.10, 0.065, 0.018, 0.96), Color(1.0, 0.64, 0.20, 0.75), 1, 10)
    )
    scrap_label = Label.new()
    scrap_label.text = "SCRAP 0"
    scrap_label.add_theme_font_size_override("font_size", 18)
    scrap_label.add_theme_color_override("font_color", Color(1.0, 0.86, 0.54))
    scrap_panel.add_child(scrap_label)
    header.add_child(scrap_panel)

    var tabs := HBoxContainer.new()
    tabs.add_theme_constant_override("separation", 10)
    column.add_child(tabs)

    var tab_group := ButtonGroup.new()
    for entry in [["stages", "STAGES"], ["heroes", "SURVIVORS"], ["weapons", "WEAPONS"]]:
        var tab_id := String(entry[0])
        var tab := Button.new()
        tab.name = "Tab_%s" % tab_id
        tab.text = String(entry[1])
        tab.toggle_mode = true
        tab.button_group = tab_group
        _style_button(tab, ACCENT_CYAN, 54.0, 15)
        tab.pressed.connect(_select_tab.bind(tab_id))
        tab_buttons[tab_id] = tab
        tabs.add_child(tab)

    var content_slot := VBoxContainer.new()
    content_slot.size_flags_vertical = Control.SIZE_EXPAND_FILL
    content_slot.alignment = BoxContainer.ALIGNMENT_CENTER
    content_slot.add_theme_constant_override("separation", 14)
    column.add_child(content_slot)

    card_list = VBoxContainer.new()
    card_list.name = "CardList"
    card_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    card_list.add_theme_constant_override("separation", 10)
    content_slot.add_child(card_list)

    briefing_panel = PanelContainer.new()
    briefing_panel.name = "BriefingPanel"
    briefing_panel.custom_minimum_size = Vector2(0, 190)
    content_slot.add_child(briefing_panel)
    var briefing_row := HBoxContainer.new()
    briefing_row.add_theme_constant_override("separation", 12)
    briefing_panel.add_child(briefing_row)
    _build_diorama_panel(briefing_row)
    var briefing_box := VBoxContainer.new()
    briefing_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    briefing_box.add_theme_constant_override("separation", 5)
    briefing_row.add_child(briefing_box)
    var briefing_kicker := Label.new()
    briefing_kicker.text = "DEPLOYMENT BRIEFING"
    briefing_kicker.add_theme_font_size_override("font_size", 11)
    briefing_kicker.add_theme_color_override("font_color", Color(0.38, 0.72, 0.84))
    briefing_box.add_child(briefing_kicker)
    briefing_title = Label.new()
    briefing_title.add_theme_font_size_override("font_size", 21)
    briefing_title.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    briefing_box.add_child(briefing_title)
    briefing_body = Label.new()
    briefing_body.add_theme_font_size_override("font_size", 14)
    briefing_body.add_theme_color_override("font_color", Color(0.70, 0.81, 0.88))
    briefing_body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    briefing_box.add_child(briefing_body)

    status_label = Label.new()
    status_label.custom_minimum_size = Vector2(0, 32)
    status_label.add_theme_font_size_override("font_size", 13)
    status_label.add_theme_color_override("font_color", TEXT_MUTED)
    status_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    column.add_child(status_label)

    upgrade_button = Button.new()
    upgrade_button.name = "UpgradeButton"
    upgrade_button.text = "UPGRADE"
    _style_button(upgrade_button, ACCENT_AMBER, 58.0, 19)
    upgrade_button.pressed.connect(_upgrade_selected)
    column.add_child(upgrade_button)

    deploy_button = Button.new()
    deploy_button.name = "DeployButton"
    deploy_button.text = "DEPLOY"
    _style_button(deploy_button, ACCENT_CYAN, 78.0, 26)
    deploy_button.pressed.connect(_deploy)
    column.add_child(deploy_button)

func _refresh() -> void:
    for tab_id in tab_buttons:
        var tab := tab_buttons[tab_id] as Button
        tab.button_pressed = (tab_id == active_tab)
    _refresh_cards()
    _refresh_controls()

func _refresh_cards() -> void:
    for child in card_list.get_children():
        card_list.remove_child(child)
        child.queue_free()

    match active_tab:
        "stages":
            _build_stage_cards()
        "heroes":
            _build_hero_cards()
        "weapons":
            _build_weapon_cards()

func _build_stage_cards() -> void:
    var ordered: Array = DZStageCatalog.ordered_ids()
    var cleared: Array = profile["cleared_stages"]
    var best_runs: Dictionary = profile.get("best_runs", {})
    for index in range(ordered.size()):
        var stage_key := String(ordered[index])
        var data := DZStageCatalog.stage(stage_key)
        var unlocked := DZStageCatalog.is_unlocked(stage_key, cleared)
        var selected := String(profile["selected_stage"]) == stage_key
        var title := String(data["title"]) + ("  ·  SELECTED" if selected else "")
        var detail := ""
        if not unlocked:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            detail = "LOCKED  ·  CLEAR %s FIRST" % String(previous_data["title"])
        elif cleared.has(stage_key):
            detail = "CLEARED  ·  BOSS %s  ·  +%d SCRAP" % [_time_text(float(data["boss_at"])), int(data["reward"])]
        else:
            detail = "UNLOCKED  ·  BOSS %s  ·  +%d SCRAP" % [_time_text(float(data["boss_at"])), int(data["reward"])]
        if unlocked and best_runs.has(stage_key) and best_runs[stage_key] is Dictionary:
            var best: Dictionary = best_runs[stage_key]
            var best_seconds := maxi(0, int(round(float(best.get("time_sec", 0.0)))))
            var best_qualifier := "CLEAR" if bool(best.get("won", false)) else "RUN"
            detail += "\nBEST %s  %02d:%02d  ·  %d KILLS" % [
                best_qualifier, best_seconds / 60, best_seconds % 60,
                int(best.get("kills", 0))
            ]
        var accent: Color = data.get("ui_accent", data["sun_color"])
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked)
        button.name = "StageCard_%s" % stage_key
        button.pressed.connect(_select_stage.bind(stage_key))
        card_list.add_child(button)

func _build_hero_cards() -> void:
    var unlocked_heroes: Array = profile["unlocked_heroes"]
    var hero_levels: Dictionary = profile["hero_levels"]
    for raw_id in DZLoadoutCatalog.hero_ids():
        var hero_key := String(raw_id)
        var data := DZLoadoutCatalog.hero(hero_key)
        var unlocked := unlocked_heroes.has(hero_key)
        var selected := String(profile["selected_hero"]) == hero_key
        var title := String(data["title"]) + ("  ·  SELECTED" if selected else "")
        var detail := ""
        if unlocked:
            detail = "LV %d  ·  HP %d  ·  SPD %.1f\n%s" % [
                int(hero_levels.get(hero_key, 0)), int(data["max_health"]),
                float(data["move_speed"]), String(data.get("trait", "FIELD STANDARD"))
            ]
        else:
            detail = "LOCKED  ·  UNLOCK %d SCRAP" % int(data["unlock_cost"])
        var accent: Color = data["accent"]
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked)
        button.name = "HeroCard_%s" % hero_key
        button.pressed.connect(_choose_loadout.bind("hero", hero_key))
        card_list.add_child(button)

func _build_weapon_cards() -> void:
    var unlocked_weapons: Array = profile["unlocked_weapons"]
    var weapon_levels: Dictionary = profile["weapon_levels"]
    for raw_id in DZLoadoutCatalog.weapon_ids():
        var weapon_key := String(raw_id)
        var data := DZLoadoutCatalog.weapon(weapon_key)
        var unlocked := unlocked_weapons.has(weapon_key)
        var selected := String(profile["selected_weapon"]) == weapon_key
        var title := String(data["title"]) + ("  ·  SELECTED" if selected else "")
        var detail := ""
        if unlocked:
            var weapon_level := int(weapon_levels.get(weapon_key, 0))
            if weapon_level >= DZLoadoutCatalog.MAX_LEVEL:
                var mastery: Dictionary = data.get("mastery", {})
                detail = "%s  ·  LV %d  ·  MASTERED\n%s // %s" % [
                    String(data["affinity"]), weapon_level,
                    String(mastery.get("title", "MASTERED")),
                    String(mastery.get("detail", ""))
                ]
            else:
                detail = "%s  ·  LV %d" % [String(data["affinity"]), weapon_level]
        else:
            detail = "LOCKED  ·  UNLOCK %d SCRAP" % int(data["unlock_cost"])
        var weapon_data := DZWeaponProfiles.profile(String(data["profile"]))
        var accent: Color = weapon_data.get("tint", ACCENT_CYAN)
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked)
        button.name = "WeaponCard_%s" % weapon_key
        button.pressed.connect(_choose_loadout.bind("weapon", weapon_key))
        card_list.add_child(button)

func _refresh_controls() -> void:
    scrap_label.text = "SCRAP %d" % int(profile.get("scrap", 0))
    _refresh_briefing()
    status_label.text = status_message
    status_label.add_theme_color_override(
        "font_color",
        ACCENT_DANGER if status_message.contains("FAILED") else TEXT_MUTED
    )
    _refresh_diorama()
    upgrade_button.visible = active_tab in ["heroes", "weapons"]
    if not upgrade_button.visible:
        return
    var is_hero := active_tab == "heroes"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels: Dictionary = profile["hero_levels"] if is_hero else profile["weapon_levels"]
    var level := int(levels.get(selected_id, 0))
    if level >= DZLoadoutCatalog.MAX_LEVEL:
        upgrade_button.text = "MASTERED" if not is_hero else "MAX LEVEL"
        upgrade_button.disabled = true
    else:
        upgrade_button.text = "UPGRADE  ·  %d SCRAP" % DZMetaProgression.upgrade_cost(level)
        upgrade_button.disabled = false

func _build_diorama_panel(parent: HBoxContainer) -> void:
    var frame := PanelContainer.new()
    frame.name = "SurvivorDioramaFrame"
    frame.custom_minimum_size = Vector2(160, 160)
    frame.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    frame.add_theme_stylebox_override(
        "panel", _style_box(Color(0.010, 0.022, 0.032, 0.98), Color(0.18, 0.82, 1.0, 0.55), 1, 6)
    )
    parent.add_child(frame)
    var frame_margin := MarginContainer.new()
    frame_margin.add_theme_constant_override("margin_left", 4)
    frame_margin.add_theme_constant_override("margin_right", 4)
    frame_margin.add_theme_constant_override("margin_top", 4)
    frame_margin.add_theme_constant_override("margin_bottom", 4)
    frame.add_child(frame_margin)

    var container := SubViewportContainer.new()
    container.name = "DioramaViewportContainer"
    container.stretch = true
    container.stretch_shrink = 1
    container.custom_minimum_size = Vector2(152, 152)
    container.mouse_filter = Control.MOUSE_FILTER_IGNORE
    frame_margin.add_child(container)

    diorama_viewport = SubViewport.new()
    diorama_viewport.name = "DioramaViewport"
    diorama_viewport.own_world_3d = true
    diorama_viewport.transparent_bg = false
    diorama_viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    diorama_viewport.size = Vector2i(152, 152)
    container.add_child(diorama_viewport)

    diorama_world = Node3D.new()
    diorama_world.name = "DioramaWorld"
    diorama_viewport.add_child(diorama_world)

    var environment := Environment.new()
    environment.background_mode = Environment.BG_COLOR
    environment.background_color = Color(0.012, 0.022, 0.032)
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.ambient_light_color = Color(0.58, 0.68, 0.78)
    environment.ambient_light_energy = 0.92
    environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
    var world_environment := WorldEnvironment.new()
    world_environment.name = "DioramaEnvironment"
    world_environment.environment = environment
    diorama_world.add_child(world_environment)

    var camera := Camera3D.new()
    camera.name = "DioramaCamera"
    camera.current = true
    camera.fov = 35.0
    camera.look_at_from_position(Vector3(0.16, 1.58, 3.28), Vector3(0.0, 0.90, 0.0), Vector3.UP)
    diorama_world.add_child(camera)

    diorama_key_light = DirectionalLight3D.new()
    diorama_key_light.name = "DioramaKeyLight"
    diorama_key_light.rotation_degrees = Vector3(-34.0, -38.0, 0.0)
    diorama_key_light.light_energy = 2.20
    diorama_key_light.light_color = Color(0.88, 0.95, 1.0)
    diorama_key_light.shadow_enabled = false
    diorama_world.add_child(diorama_key_light)

    diorama_rim_light = DirectionalLight3D.new()
    diorama_rim_light.name = "DioramaRimLight"
    diorama_rim_light.rotation_degrees = Vector3(-18.0, 142.0, 0.0)
    diorama_rim_light.light_energy = 2.85
    diorama_rim_light.light_color = ACCENT_CYAN
    diorama_rim_light.shadow_enabled = false
    diorama_world.add_child(diorama_rim_light)

    diorama_floor_material = StandardMaterial3D.new()
    diorama_floor_material.albedo_color = Color(0.20, 0.26, 0.32)
    diorama_floor_material.metallic = 0.48
    diorama_floor_material.roughness = 0.58
    var platform := MeshInstance3D.new()
    platform.name = "DioramaPlatform"
    var platform_mesh := CylinderMesh.new()
    platform_mesh.top_radius = 0.80
    platform_mesh.bottom_radius = 0.90
    platform_mesh.height = 0.08
    platform_mesh.radial_segments = 32
    platform_mesh.rings = 1
    platform.mesh = platform_mesh
    platform.position.y = -0.035
    platform.material_override = diorama_floor_material
    platform.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(platform)
    var upper_plate := MeshInstance3D.new()
    upper_plate.name = "DioramaUpperPlate"
    var upper_mesh := CylinderMesh.new()
    upper_mesh.top_radius = 0.68
    upper_mesh.bottom_radius = 0.72
    upper_mesh.height = 0.035
    upper_mesh.radial_segments = 32
    upper_mesh.rings = 1
    upper_plate.mesh = upper_mesh
    upper_plate.position.y = -0.004
    var upper_material := StandardMaterial3D.new()
    upper_material.albedo_color = Color(0.30, 0.38, 0.46)
    upper_material.metallic = 0.50
    upper_material.roughness = 0.44
    upper_plate.material_override = upper_material
    upper_plate.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(upper_plate)
    var contact := MeshInstance3D.new()
    contact.name = "DioramaContactShadow"
    var contact_mesh := CylinderMesh.new()
    contact_mesh.top_radius = 0.36
    contact_mesh.bottom_radius = 0.40
    contact_mesh.height = 0.006
    contact_mesh.radial_segments = 24
    contact_mesh.rings = 1
    contact.mesh = contact_mesh
    contact.position.y = 0.016
    var contact_material := StandardMaterial3D.new()
    contact_material.albedo_color = Color(0.0, 0.0, 0.0, 0.46)
    contact_material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
    contact_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    contact.material_override = contact_material
    contact.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(contact)

    diorama_ring_material = StandardMaterial3D.new()
    diorama_ring_material.albedo_color = Color(0.68, 0.94, 1.0)
    diorama_ring_material.emission_enabled = true
    diorama_ring_material.emission = ACCENT_CYAN
    diorama_ring_material.emission_energy_multiplier = 1.25
    diorama_ring_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
    var ring := MeshInstance3D.new()
    ring.name = "DioramaAccentRing"
    var ring_mesh := TorusMesh.new()
    ring_mesh.inner_radius = 0.735
    ring_mesh.outer_radius = 0.775
    ring_mesh.rings = 36
    ring_mesh.ring_segments = 8
    ring.mesh = ring_mesh
    ring.position.y = 0.024
    ring.material_override = diorama_ring_material
    ring.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    diorama_world.add_child(ring)

    diorama_actor_root = Node3D.new()
    diorama_actor_root.name = "DioramaActorRoot"
    diorama_world.add_child(diorama_actor_root)

func _refresh_diorama() -> void:
    if diorama_world == null or profile.is_empty():
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var accent: Color = stage.get("ui_accent", ACCENT_CYAN)
    var sun: Color = stage.get("sun_color", Color(0.78, 0.90, 1.0))
    if diorama_rim_light != null:
        diorama_rim_light.light_color = accent
    if diorama_key_light != null:
        diorama_key_light.light_color = sun.lerp(Color(1.0, 1.0, 1.0), 0.30)
    if diorama_ring_material != null:
        diorama_ring_material.albedo_color = accent.lerp(Color(1.0, 1.0, 1.0), 0.45)
        diorama_ring_material.emission = accent
    var hero_id := String(profile.get("selected_hero", "rook"))
    var weapon_id := String(profile.get("selected_weapon", "vanguard"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    var hero_level := int(hero_levels.get(hero_id, 0))
    var weapon_level := int(weapon_levels.get(weapon_id, 0))
    var signature := "%s|%d|%s|%d" % [hero_id, hero_level, weapon_id, weapon_level]
    if signature == diorama_signature:
        return
    diorama_signature = signature
    if diorama_actor != null and is_instance_valid(diorama_actor):
        diorama_actor.queue_free()
        diorama_actor = null
    var actor := DZPlayer.new()
    actor.configure_loadout(hero_id, weapon_id, hero_level, weapon_level)
    diorama_actor_root.add_child(actor)
    actor.remove_from_group("player")
    actor.set_physics_process(false)
    actor.set_process(false)
    actor.set_combat_enabled(false)
    actor.position = Vector3(0.0, 0.012, 0.0)
    actor.rotation.y = 1.12
    actor._play_authored("Idle_Gun")
    diorama_actor = actor

func _refresh_briefing() -> void:
    if briefing_panel == null:
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var hero := DZLoadoutCatalog.hero(String(profile.get("selected_hero", "rook")))
    var weapon := DZLoadoutCatalog.weapon(String(profile.get("selected_weapon", "vanguard")))
    var accent: Color = stage.get("ui_accent", stage["sun_color"])
    briefing_panel.add_theme_stylebox_override(
        "panel",
        _style_box(
            Color(0.020 + accent.r * 0.045, 0.028 + accent.g * 0.045, 0.036 + accent.b * 0.045, 0.96),
            Color(accent.r, accent.g, accent.b, 0.45),
            1,
            12
        )
    )
    briefing_title.text = String(stage["title"])
    var selected_weapon_id := String(profile.get("selected_weapon", "vanguard"))
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    var mastery_suffix := "  //  MASTERED" if int(weapon_levels.get(selected_weapon_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL else ""
    briefing_body.text = "BOSS  %s  //  %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s  //  %s%s" % [
        String(stage["boss_name"]),
        _time_text(float(stage["boss_at"])),
        int(stage["reward"]),
        String(stage.get("trait", "BALANCED HORDE")),
        int(stage["max_enemies"]),
        float(stage["difficulty_multiplier"]),
        String(hero["title"]),
        String(weapon["title"]),
        mastery_suffix
    ]

func _select_tab(tab_id: String) -> void:
    if not ["stages", "heroes", "weapons"].has(tab_id):
        return
    active_tab = tab_id
    _refresh()

func _select_stage(stage_to_select: String) -> void:
    var cleared: Array = profile["cleared_stages"]
    if not DZStageCatalog.is_unlocked(stage_to_select, cleared):
        var ordered: Array = DZStageCatalog.ordered_ids()
        var index := ordered.find(stage_to_select)
        var previous_title := ""
        if index > 0:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            previous_title = String(previous_data["title"])
        status_message = "LOCKED  ·  CLEAR %s FIRST" % previous_title
        _refresh()
        return
    profile["selected_stage"] = stage_to_select
    if _save_or_error():
        status_message = ""
    _refresh()

func _choose_loadout(kind: String, item_id: String) -> void:
    var is_hero := kind == "hero"
    var unlocked_key := "unlocked_heroes" if is_hero else "unlocked_weapons"
    var selected_key := "selected_hero" if is_hero else "selected_weapon"
    var unlocked_list: Array = profile[unlocked_key]
    if unlocked_list.has(item_id):
        profile[selected_key] = item_id
        if _save_or_error():
            status_message = ""
        _refresh()
        return
    if not DZMetaProgression.unlock_or_select(profile, kind, item_id):
        status_message = "NOT ENOUGH SCRAP"
        _refresh()
        return
    if not DZSaveProfile.save_profile(profile):
        status_message = "SAVE FAILED"
    else:
        status_message = ""
    _refresh()

func _upgrade_selected() -> void:
    var is_hero := active_tab == "heroes"
    var kind := "hero" if is_hero else "weapon"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels_key := "hero_levels" if is_hero else "weapon_levels"
    var levels: Dictionary = profile[levels_key]
    if int(levels.get(selected_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL:
        status_message = "MAX LEVEL"
        _refresh()
        return
    if not DZMetaProgression.buy_upgrade(profile, kind, selected_id):
        status_message = "NOT ENOUGH SCRAP"
        _refresh()
        return
    if not DZSaveProfile.save_profile(profile):
        status_message = "SAVE FAILED"
    else:
        status_message = ""
    _refresh()

func _deploy() -> void:
    profile["last_seen_unix"] = int(Time.get_unix_time_from_system())
    if not DZSaveProfile.save_profile(profile):
        status_message = "SAVE FAILED"
        _refresh()
        return
    DZRunSession.begin(profile)
    get_tree().change_scene_to_file("res://scenes/Main.tscn")

func _save_or_error() -> bool:
    if DZSaveProfile.save_profile(profile):
        return true
    status_message = "SAVE FAILED"
    return false

func _make_card(text: String, accent: Color, selected: bool, locked: bool) -> Button:
    var button := Button.new()
    button.text = text
    button.alignment = HORIZONTAL_ALIGNMENT_LEFT
    button.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    button.custom_minimum_size = Vector2(0, 94)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", 18)
    _style_card(button, accent, selected, locked)
    return button

func _style_card(button: Button, accent: Color, selected: bool, locked: bool) -> void:
    var base_bg := Color(0.035, 0.058, 0.074, 0.98)
    if selected:
        base_bg = Color(
            0.020 + accent.r * 0.13,
            0.030 + accent.g * 0.13,
            0.038 + accent.b * 0.13,
            0.99
        )
    var normal := _style_box(
        base_bg,
        Color(accent.r, accent.g, accent.b, 0.88 if selected else (0.26 if locked else 0.45)),
        2 if selected else 1,
        12
    )
    normal.border_width_left = 4
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = base_bg.lightened(0.08)
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.92 if not locked else 0.42)
    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.24, accent.g * 0.24, accent.b * 0.24, 1.0)
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_color_override(
        "font_color", Color(0.62, 0.70, 0.76) if locked else Color(0.90, 0.96, 1.0)
    )
    button.add_theme_color_override(
        "font_hover_color", Color(0.78, 0.84, 0.88) if locked else Color.WHITE
    )

func _style_button(button: Button, accent: Color, min_height: float, font_size: int) -> void:
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", font_size)
    var normal := _style_box(
        Color(0.035, 0.058, 0.074, 0.98),
        Color(accent.r, accent.g, accent.b, 0.55),
        1,
        12
    )
    normal.border_width_bottom = 2
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        0.030 + accent.r * 0.16, 0.050 + accent.g * 0.16, 0.062 + accent.b * 0.16, 1.0
    )
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.95)
    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.30, accent.g * 0.30, accent.b * 0.30, 1.0)
    var disabled := _style_box(
        Color(0.022, 0.030, 0.038, 0.96), Color(0.20, 0.26, 0.30, 0.45), 1, 12
    )
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_stylebox_override("disabled", disabled)
    button.add_theme_color_override("font_color", Color(0.88, 0.95, 0.99))
    button.add_theme_color_override("font_hover_color", Color.WHITE)
    button.add_theme_color_override("font_pressed_color", Color.WHITE)
    button.add_theme_color_override("font_disabled_color", Color(0.42, 0.48, 0.52))

func _style_box(bg: Color, border: Color, border_width: int, radius: int) -> StyleBoxFlat:
    var style := StyleBoxFlat.new()
    style.bg_color = bg
    style.border_color = border
    style.set_border_width_all(border_width)
    style.corner_radius_top_left = radius
    style.corner_radius_top_right = radius
    style.corner_radius_bottom_left = radius
    style.corner_radius_bottom_right = radius
    style.content_margin_left = 14.0
    style.content_margin_right = 14.0
    style.content_margin_top = 8.0
    style.content_margin_bottom = 8.0
    return style

func _time_text(seconds: float) -> String:
    var total := int(seconds)
    return "%02d:%02d" % [int(total / 60), total % 60]
