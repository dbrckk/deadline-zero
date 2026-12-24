extends Control

var profile: Dictionary = {}
var active_tab := "stages"
var status_message := ""
var card_list: VBoxContainer
var status_label: Label
var upgrade_button: Button
var threat_button: Button
var deploy_button: Button
var scrap_label: Label
var tab_buttons: Dictionary = {}
var briefing_panel: PanelContainer
var briefing_title: Label
var briefing_body: Label
var field_intel_panel: PanelContainer
var field_intel_title: Label
var field_intel_body: Label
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
var stats_label: Label
var settings_button: Button
var settings_overlay: Control
var settings_panel: PanelContainer
var camp_settings: Dictionary = {}
var camp_settings_path := "user://deadline-zero-settings.cfg"
var backdrop_material: ShaderMaterial
var camp_ambience: AudioStreamPlayer
var camp_ui_player: AudioStreamPlayer

const DIORAMA_SIZE := 208
const BRIEFING_MIN_HEIGHT := 282

const BACKGROUND := Color(0.020, 0.031, 0.042)
const ACCENT_CYAN := Color(0.18, 0.82, 1.0)
const ACCENT_AMBER := Color(1.0, 0.64, 0.20)
const ACCENT_DANGER := Color(1.0, 0.36, 0.24)
const TEXT_MUTED := Color(0.52, 0.64, 0.72)

func _ready() -> void:
    profile = DZSaveProfile.load_profile()
    DZLocale.set_language(String(camp_settings.get("language", "en")))
    profile["selected_threat"] = DZThreatTierCatalog.selected_index(profile)
    camp_settings = DZGameSettings.load_settings(camp_settings_path)
    DZLocale.set_language(String(camp_settings.get("language", "en")))
    var now := int(Time.get_unix_time_from_system())
    var idle_scrap := DZMetaProgression.grant_idle(profile, now)
    if idle_scrap > 0:
        status_message = DZLocale.t("OFFLINE SALVAGE +%d SCRAP") % idle_scrap
        if not DZSaveProfile.save_profile(profile):
            status_message = DZLocale.t("SAVE FAILED")
    _ensure_home_audio_buses()
    _build()
    _build_settings_overlay()
    _apply_camp_audio_settings()
    _start_camp_audio()
    var ready_milestones: Dictionary = DZMilestoneCatalog.claim_eligible(profile)
    if not (ready_milestones.get("unlocked", []) as Array).is_empty():
        var ready_titles: Array = []
        for entry in (ready_milestones.get("unlocked", []) as Array):
            if entry is Dictionary:
                ready_titles.append(String((entry as Dictionary).get("title", "")))
        status_message = DZLocale.t("MILESTONE UNLOCKED // %s  (+%d SCRAP)") % [" · ".join(ready_titles), int(ready_milestones.get("scrap", 0))]
        DZSaveProfile.save_profile(profile)
    _refresh()

func _ensure_home_audio_buses() -> void:
    DZAudioMix.ensure_buses()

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
    bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
    bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    backdrop_material = ShaderMaterial.new()
    backdrop_material.shader = load("res://shaders/home_backdrop.gdshader")
    bg.material = backdrop_material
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
    kicker.text = DZLocale.t("FIELD CAMP // STANDING BY")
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

    settings_button = Button.new()
    settings_button.name = "SettingsButton"
    settings_button.text = "⚙"
    settings_button.tooltip_text = DZLocale.t("SETTINGS")
    settings_button.size_flags_vertical = Control.SIZE_SHRINK_CENTER
    _style_button(settings_button, Color(0.34, 0.72, 0.86), 44.0, 22)
    settings_button.custom_minimum_size = Vector2(50, 44)
    settings_button.size_flags_horizontal = Control.SIZE_SHRINK_END
    settings_button.pressed.connect(_toggle_settings)
    header.add_child(settings_button)

    var tabs := HBoxContainer.new()
    tabs.add_theme_constant_override("separation", 10)
    column.add_child(tabs)

    var tab_group := ButtonGroup.new()
    for entry in [["stages", "STAGES"], ["heroes", "SURVIVORS"], ["weapons", "WEAPONS"], ["codex", "CODEX"], ["workshop", "WORKSHOP"], ["medals", "MEDALS"]]:
        var tab_id := String(entry[0])
        var tab := Button.new()
        tab.name = "Tab_%s" % tab_id
        tab.text = DZLocale.t(String(entry[1]))
        tab.toggle_mode = true
        tab.button_group = tab_group
        _style_button(tab, ACCENT_CYAN, 54.0, 15)
        tab.pressed.connect(_select_tab.bind(tab_id))
        tab_buttons[tab_id] = tab
        tabs.add_child(tab)

    stats_label = Label.new()
    stats_label.name = "CampStatsLabel"
    stats_label.add_theme_font_size_override("font_size", 15)
    stats_label.add_theme_color_override("font_color", Color(0.74, 0.85, 0.92))
    stats_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    column.add_child(stats_label)

    var content_slot := VBoxContainer.new()
    content_slot.size_flags_vertical = Control.SIZE_EXPAND_FILL
    content_slot.alignment = BoxContainer.ALIGNMENT_CENTER
    content_slot.add_theme_constant_override("separation", 14)
    column.add_child(content_slot)

    card_list = VBoxContainer.new()
    card_list.name = "CardList"
    card_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    card_list.size_flags_vertical = Control.SIZE_SHRINK_BEGIN
    card_list.add_theme_constant_override("separation", 10)
    content_slot.add_child(card_list)

    briefing_panel = PanelContainer.new()
    briefing_panel.name = "BriefingPanel"
    briefing_panel.custom_minimum_size = Vector2(0, BRIEFING_MIN_HEIGHT)
    briefing_panel.size_flags_vertical = Control.SIZE_SHRINK_BEGIN
    content_slot.add_child(briefing_panel)
    var briefing_row := HBoxContainer.new()
    briefing_row.add_theme_constant_override("separation", 12)
    briefing_panel.add_child(briefing_row)
    _build_diorama_panel(briefing_row)
    var briefing_box := VBoxContainer.new()
    briefing_box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    briefing_box.alignment = BoxContainer.ALIGNMENT_CENTER
    briefing_box.add_theme_constant_override("separation", 5)
    briefing_row.add_child(briefing_box)
    var briefing_kicker := Label.new()
    briefing_kicker.text = DZLocale.t("DEPLOYMENT BRIEFING")
    briefing_kicker.add_theme_font_size_override("font_size", 11)
    briefing_kicker.add_theme_color_override("font_color", Color(0.38, 0.72, 0.84))
    briefing_box.add_child(briefing_kicker)
    briefing_title = Label.new()
    briefing_title.add_theme_font_size_override("font_size", 21)
    briefing_title.add_theme_color_override("font_color", Color(0.94, 0.98, 1.0))
    briefing_box.add_child(briefing_title)
    briefing_body = Label.new()
    briefing_body.add_theme_font_size_override("font_size", 15)
    briefing_body.add_theme_color_override("font_color", Color(0.70, 0.81, 0.88))
    briefing_body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    briefing_box.add_child(briefing_body)
    threat_button = Button.new()
    threat_button.name = "ThreatTierButton"
    threat_button.text = "THREAT TIER  //  STANDARD"
    threat_button.custom_minimum_size = Vector2(0, 42)
    threat_button.size_flags_horizontal = Control.SIZE_SHRINK_BEGIN
    _style_button(threat_button, ACCENT_AMBER, 42.0, 12)
    threat_button.pressed.connect(_cycle_threat)
    briefing_box.add_child(threat_button)

    field_intel_panel = PanelContainer.new()
    field_intel_panel.name = "FieldIntelPanel"
    field_intel_panel.size_flags_vertical = Control.SIZE_EXPAND_FILL
    field_intel_panel.custom_minimum_size = Vector2(0, 132)
    var intel_style := StyleBoxFlat.new()
    intel_style.bg_color = Color(0.014, 0.030, 0.040, 0.86)
    intel_style.border_color = Color(0.12, 0.42, 0.56, 0.46)
    intel_style.set_border_width_all(1)
    intel_style.border_width_left = 4
    intel_style.corner_radius_top_left = 8
    intel_style.corner_radius_top_right = 8
    intel_style.corner_radius_bottom_left = 8
    intel_style.corner_radius_bottom_right = 8
    intel_style.content_margin_left = 16.0
    intel_style.content_margin_right = 16.0
    intel_style.content_margin_top = 10.0
    intel_style.content_margin_bottom = 10.0
    field_intel_panel.add_theme_stylebox_override("panel", intel_style)
    var intel_box := VBoxContainer.new()
    intel_box.alignment = BoxContainer.ALIGNMENT_CENTER
    intel_box.add_theme_constant_override("separation", 5)
    field_intel_panel.add_child(intel_box)
    field_intel_title = Label.new()
    field_intel_title.text = DZLocale.t("FIELD INTEL // SECTOR PROTOCOL")
    field_intel_title.add_theme_font_size_override("font_size", 13)
    field_intel_title.add_theme_color_override("font_color", Color(0.52, 0.88, 0.98))
    intel_box.add_child(field_intel_title)
    field_intel_body = Label.new()
    field_intel_body.text = ""
    field_intel_body.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    field_intel_body.add_theme_font_size_override("font_size", 15)
    field_intel_body.add_theme_color_override("font_color", Color(0.82, 0.90, 0.95))
    field_intel_body.add_theme_constant_override("line_spacing", 4)
    intel_box.add_child(field_intel_body)
    content_slot.add_child(field_intel_panel)

    status_label = Label.new()
    status_label.custom_minimum_size = Vector2(0, 32)
    status_label.add_theme_font_size_override("font_size", 13)
    status_label.add_theme_color_override("font_color", TEXT_MUTED)
    status_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    column.add_child(status_label)

    upgrade_button = Button.new()
    upgrade_button.name = "UpgradeButton"
    upgrade_button.text = DZLocale.t("UPGRADE")
    _style_button(upgrade_button, ACCENT_AMBER, 58.0, 19)
    upgrade_button.pressed.connect(_upgrade_selected)
    column.add_child(upgrade_button)

    deploy_button = Button.new()
    deploy_button.name = "DeployButton"
    deploy_button.text = DZLocale.t("DEPLOY")
    _style_primary_button(deploy_button, ACCENT_CYAN, 78.0, 26)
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
        "codex":
            _build_codex_cards()
        "workshop":
            _build_workshop_cards()
        "medals":
            _build_milestone_cards()

func _build_stage_cards() -> void:
    var ordered: Array = DZStageCatalog.ordered_ids()
    var cleared: Array = profile["cleared_stages"]
    var best_runs: Dictionary = profile.get("best_runs", {})
    for index in range(ordered.size()):
        var stage_key := String(ordered[index])
        var data := DZStageCatalog.stage(stage_key)
        var unlocked := DZStageCatalog.is_unlocked(stage_key, cleared)
        var selected := String(profile["selected_stage"]) == stage_key
        var title := "%02d  ·  %s%s" % [index + 1, String(data["title"]), DZLocale.t("  ·  SELECTED") if selected else ""]
        var detail := ""
        if not unlocked:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            detail = DZLocale.t("LOCKED  ·  CLEAR %s FIRST") % String(previous_data["title"])
        elif cleared.has(stage_key):
            var best_entry: Dictionary = best_runs.get(stage_key, {}) if best_runs.has(stage_key) else {}
            var best_time := float(best_entry.get("time_sec", 0.0)) if bool(best_entry.get("won", false)) else 0.0
            var rank := DZStageCatalog.clear_rank(stage_key, best_time)
            detail = DZLocale.t("CLEARED  ·  RANK %s  ·  BOSS ETA %s  ·  +%d SCRAP") % [
                rank, _time_text(float(data["boss_at"])), int(data["reward"])
            ]
        else:
            detail = DZLocale.t("UNLOCKED  ·  BOSS ETA %s  ·  +%d SCRAP") % [_time_text(float(data["boss_at"])), int(data["reward"])]
        if unlocked and best_runs.has(stage_key) and best_runs[stage_key] is Dictionary:
            var best: Dictionary = best_runs[stage_key]
            var best_seconds := maxi(0, int(round(float(best.get("time_sec", 0.0)))))
            var best_qualifier := "CLEAR" if bool(best.get("won", false)) else "RUN"
            detail += DZLocale.t("\nBEST %s  %02d:%02d  ·  %d KILLS") % [
                best_qualifier, best_seconds / 60, best_seconds % 60,
                int(best.get("kills", 0))
            ]
        var accent: Color = data.get("ui_accent", data["sun_color"])
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked, 96.0)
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
        var title := String(data["title"]) + (DZLocale.t("  ·  SELECTED") if selected else "")
        var detail := ""
        if unlocked:
            var hero_level := int(hero_levels.get(hero_key, 0))
            var trait_text := String(data.get("trait", "FIELD STANDARD"))
            var workshop_levels: Dictionary = profile.get("workshop_levels", {})
            var plating_rank := clampi(int(workshop_levels.get("plating", 0)), 0, DZWorkshopCatalog.MAX_RANK)
            var effective_hp := float(data["max_health"]) * (1.0 + 0.08 * float(hero_level))
            effective_hp += DZWorkshopCatalog.PLATING_HP_PER_RANK * float(plating_rank)
            var effective_speed := float(data["move_speed"])
            if hero_level >= DZLoadoutCatalog.MAX_LEVEL:
                trait_text += "  ·  MASTERED"
                var hero_bonus: Dictionary = (data.get("mastery", {}) as Dictionary).get("bonus", {})
                effective_hp *= float(hero_bonus.get("max_health_mult", 1.0))
                effective_hp += float(hero_bonus.get("max_health_add", 0.0))
                effective_speed *= float(hero_bonus.get("move_speed_mult", 1.0))
            detail = "LV %d  ·  HP %d  ·  SPD %.1f\n%s" % [
                hero_level, int(round(effective_hp)),
                effective_speed, trait_text
            ]
        else:
            detail = DZLocale.t("LOCKED  ·  UNLOCK %d SCRAP") % int(data["unlock_cost"])
        var accent: Color = data["accent"]
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked, 96.0)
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
        var title := String(data["title"]) + (DZLocale.t("  ·  SELECTED") if selected else "")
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
            detail = DZLocale.t("LOCKED  ·  UNLOCK %d SCRAP") % int(data["unlock_cost"])
        var weapon_data := DZWeaponProfiles.profile(String(data["profile"]))
        var accent: Color = weapon_data.get("tint", ACCENT_CYAN)
        var button := _make_card("%s\n%s" % [title, detail], accent, selected, not unlocked)
        button.name = "WeaponCard_%s" % weapon_key
        button.pressed.connect(_choose_loadout.bind("weapon", weapon_key))
        card_list.add_child(button)

func _build_workshop_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("FIELD WORKSHOP")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(0.52, 0.90, 1.0))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("PERMANENT ACCOUNT UPGRADES // PURCHASED WITH SCRAP")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.52, 0.74, 0.84))
    heading.add_child(subtitle)
    card_list.add_child(heading)

    var levels: Dictionary = profile.get("workshop_levels", {})
    for raw_id in DZWorkshopCatalog.ids():
        var id := String(raw_id)
        var data := DZWorkshopCatalog.entry(id)
        var level := clampi(int(levels.get(id, 0)), 0, DZWorkshopCatalog.MAX_RANK)
        var card_title := "%s  ·  RANK %d/%d" % [String(data["title"]), level, DZWorkshopCatalog.MAX_RANK]
        var cost_line := DZLocale.t("MAX RANK")
        if level < DZWorkshopCatalog.MAX_RANK:
            cost_line = DZLocale.t("UPGRADE  ·  %d SCRAP") % DZWorkshopCatalog.cost(level)
        var detail := "%s\nCURRENT EFFECT  %s  ·  %s" % [
            String(data["detail"]), DZWorkshopCatalog.effect_text(id, level), cost_line
        ]
        var accent: Color = data.get("accent", ACCENT_CYAN)
        var button := _make_card("%s\n%s" % [card_title, detail], accent, level > 0, false, 104.0)
        button.name = "WorkshopCard_%s" % id
        button.pressed.connect(_buy_workshop.bind(id))
        card_list.add_child(button)

func _build_codex_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("EVOLUTION CODEX")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(1.0, 0.82, 0.36))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("COMBINE TWO UPGRADE TYPES TO FORGE A LEGENDARY WEAPON PROTOCOL")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.52, 0.74, 0.84))
    heading.add_child(subtitle)
    card_list.add_child(heading)

    var accent := Color(1.0, 0.78, 0.22)
    for raw_id in DZUpgradeCatalog.UPGRADES:
        var id := String(raw_id)
        if not DZUpgradeCatalog.is_evolution(id):
            continue
        var data: Dictionary = DZUpgradeCatalog.UPGRADES[id]
        var requirements: Array = []
        var requires: Dictionary = data.get("requires", {})
        for raw_requirement in requires:
            var requirement_id := String(raw_requirement)
            var requirement: Dictionary = DZUpgradeCatalog.UPGRADES.get(requirement_id, {})
            requirements.append("%s  x%d" % [
                String(requirement.get("title", requirement_id)),
                int(requirement.get("max_stacks", requires[requirement_id]))
            ])
        var effect_text := String(data.get("detail", ""))
        effect_text = effect_text.replace("EVOLUTION // ", "")
        var marker := effect_text.find("maxed: ")
        if marker >= 0:
            effect_text = effect_text.substr(marker + 7)
        var detail := "REQUIRES  %s\nEFFECT  %s" % [
            "  +  ".join(requirements), effect_text
        ]
        card_list.add_child(_make_codex_card(String(data["title"]), detail, accent))

    var note := PanelContainer.new()
    var note_style := _style_box(
        Color(0.028, 0.040, 0.050, 0.96), Color(0.34, 0.72, 0.86, 0.30), 1, 10
    )
    note_style.border_width_left = 3
    note.add_theme_stylebox_override("panel", note_style)
    var note_label := Label.new()
    note_label.text = "FIELD NOTE\nReach LV 5 with any weapon, max both required upgrades, then take the glowing EVOLUTION card at the next level-up.\nReach LV 5 with a hero or weapon to unlock its permanent MASTERY bonus shown on cards and in the briefing."
    note_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    note_label.add_theme_font_size_override("font_size", 13)
    note_label.add_theme_color_override("font_color", Color(0.64, 0.82, 0.90))
    note.add_child(note_label)
    card_list.add_child(note)

    var hero_heading := Label.new()
    hero_heading.text = DZLocale.t("HERO MASTERY CODEX")
    hero_heading.add_theme_font_size_override("font_size", 16)
    hero_heading.add_theme_color_override("font_color", Color(0.42, 0.82, 0.94))
    card_list.add_child(hero_heading)
    var hero_rows: Array = []
    for hero_id in DZLoadoutCatalog.hero_ids():
        var hero_data := DZLoadoutCatalog.hero(String(hero_id))
        var hero_mastery: Dictionary = hero_data.get("mastery", {})
        hero_rows.append("%s  //  %s — %s" % [
            String(hero_data.get("title", hero_id)),
            String(hero_mastery.get("title", "MASTERY")),
            String(hero_mastery.get("detail", ""))
        ])
    var hero_panel := PanelContainer.new()
    hero_panel.add_theme_stylebox_override("panel", _style_box(
        Color(0.030, 0.050, 0.062, 0.92), Color(0.28, 0.62, 0.78, 0.48), 1, 8
    ))
    var hero_label := Label.new()
    hero_label.text = "\n".join(hero_rows)
    hero_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    hero_label.add_theme_font_size_override("font_size", 13)
    hero_label.add_theme_color_override("font_color", Color(0.72, 0.84, 0.92))
    hero_panel.add_child(hero_label)
    card_list.add_child(hero_panel)

    var mastery_heading := Label.new()
    mastery_heading.text = DZLocale.t("WEAPON MASTERY CODEX")
    mastery_heading.add_theme_font_size_override("font_size", 16)
    mastery_heading.add_theme_color_override("font_color", Color(0.42, 0.82, 0.94))
    card_list.add_child(mastery_heading)

    var mastery_rows: Array = []
    for raw_weapon in DZLoadoutCatalog.weapon_ids():
        var weapon_id := String(raw_weapon)
        var weapon_data := DZLoadoutCatalog.weapon(weapon_id)
        var mastery: Dictionary = weapon_data.get("mastery", {})
        mastery_rows.append("%s  //  %s — %s" % [
            String(weapon_data["title"]),
            String(mastery.get("title", "MASTERY")),
            String(mastery.get("detail", ""))
        ])
    var mastery_panel := PanelContainer.new()
    var mastery_style := _style_box(
        Color(0.022, 0.036, 0.046, 0.96), Color(0.34, 0.72, 0.86, 0.22), 1, 10
    )
    mastery_style.content_margin_left = 16.0
    mastery_style.content_margin_right = 16.0
    mastery_style.content_margin_top = 11.0
    mastery_style.content_margin_bottom = 11.0
    mastery_panel.add_theme_stylebox_override("panel", mastery_style)
    var mastery_label := Label.new()
    mastery_label.text = "\n".join(mastery_rows)
    mastery_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    mastery_label.add_theme_font_size_override("font_size", 13)
    mastery_label.add_theme_color_override("font_color", Color(0.72, 0.84, 0.92))
    mastery_panel.add_child(mastery_label)
    card_list.add_child(mastery_panel)

func _make_codex_card(title_text: String, detail_text: String, accent: Color) -> PanelContainer:
    var panel := PanelContainer.new()
    panel.custom_minimum_size = Vector2(0, 124)
    panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    var style := _style_box(
        Color(0.030 + accent.r * 0.025, 0.040 + accent.g * 0.018, 0.050, 0.98),
        Color(accent.r, accent.g, accent.b, 0.58),
        1,
        12
    )
    style.border_width_left = 4
    style.content_margin_left = 16.0
    style.content_margin_right = 16.0
    style.content_margin_top = 12.0
    style.content_margin_bottom = 12.0
    panel.add_theme_stylebox_override("panel", style)
    var box := VBoxContainer.new()
    box.alignment = BoxContainer.ALIGNMENT_CENTER
    box.add_theme_constant_override("separation", 5)
    var title := Label.new()
    title.text = "%s  //  EVOLUTION" % title_text
    title.add_theme_font_size_override("font_size", 18)
    title.add_theme_color_override("font_color", accent.lightened(0.14))
    box.add_child(title)
    var detail := Label.new()
    detail.text = detail_text
    detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    detail.add_theme_font_size_override("font_size", 14)
    detail.add_theme_color_override("font_color", Color(0.80, 0.88, 0.94))
    box.add_child(detail)
    panel.add_child(box)
    return panel

func _refresh_controls() -> void:
    scrap_label.text = "%s %d" % [DZLocale.t("SCRAP"), int(profile.get("scrap", 0))]
    stats_label.text = _camp_stats_text()
    briefing_panel.visible = not (active_tab in ["codex", "workshop", "medals"])
    if field_intel_panel != null:
        field_intel_panel.visible = active_tab == "stages"
    _refresh_briefing()
    status_label.text = status_message
    status_label.add_theme_color_override(
        "font_color",
        ACCENT_DANGER if status_message.contains("FAILED") else TEXT_MUTED
    )
    _refresh_diorama()
    _refresh_camp_ambience()
    _refresh_threat_controls()
    upgrade_button.visible = active_tab in ["heroes", "weapons"]
    if not upgrade_button.visible:
        return
    var is_hero := active_tab == "heroes"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels: Dictionary = profile["hero_levels"] if is_hero else profile["weapon_levels"]
    var level := int(levels.get(selected_id, 0))
    if level >= DZLoadoutCatalog.MAX_LEVEL:
        upgrade_button.text = DZLocale.t("MASTERED" if not is_hero else "MAX LEVEL")
        upgrade_button.disabled = true
    else:
        upgrade_button.text = DZLocale.t("UPGRADE  ·  %d SCRAP") % DZMetaProgression.upgrade_cost(level)
        upgrade_button.disabled = false

func _build_milestone_cards() -> void:
    var heading := VBoxContainer.new()
    heading.add_theme_constant_override("separation", 2)
    var title := Label.new()
    title.text = DZLocale.t("CAREER MILESTONES")
    title.add_theme_font_size_override("font_size", 22)
    title.add_theme_color_override("font_color", Color(1.0, 0.80, 0.42))
    heading.add_child(title)
    var subtitle := Label.new()
    subtitle.text = DZLocale.t("PERMANENT ACCOMPLISHMENTS // REWARDS GRANTED AUTOMATICALLY")
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.62, 0.74, 0.82))
    heading.add_child(subtitle)
    card_list.add_child(heading)
    var owned: Array = DZMilestoneCatalog.sanitize(profile.get("milestones", []))
    for raw in DZMilestoneCatalog.MILESTONES:
        var item := raw as Dictionary
        var id := String(item["id"])
        var unlocked := owned.has(id)
        var accent := Color(1.0, 0.78, 0.34) if unlocked else Color(0.38, 0.48, 0.56)
        var panel := PanelContainer.new()
        panel.name = "MilestoneCard_%s" % id
        panel.custom_minimum_size = Vector2(0, 72)
        panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
        panel.add_theme_stylebox_override("panel", _style_box(
            Color(0.045, 0.038, 0.024, 0.96) if unlocked else Color(0.024, 0.034, 0.044, 0.94),
            Color(accent.r, accent.g, accent.b, 0.68 if unlocked else 0.34), 1, 10
        ))
        var row := HBoxContainer.new()
        row.add_theme_constant_override("separation", 10)
        var status := Label.new()
        status.text = DZLocale.t("SECURED") if unlocked else DZLocale.t("LOCKED")
        status.custom_minimum_size = Vector2(86, 0)
        status.add_theme_font_size_override("font_size", 12)
        status.add_theme_color_override("font_color", accent)
        row.add_child(status)
        var text := Label.new()
        text.size_flags_horizontal = Control.SIZE_EXPAND_FILL
        text.text = "%s  //  %s" % [DZLocale.t(String(item["title"])), DZLocale.t(String(item["detail"]))]
        text.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
        text.add_theme_font_size_override("font_size", 14)
        text.add_theme_color_override("font_color", Color(0.92, 0.95, 0.98) if unlocked else Color(0.68, 0.78, 0.86))
        row.add_child(text)
        var reward := Label.new()
        reward.text = "+%d" % int(item["reward"])
        reward.custom_minimum_size = Vector2(48, 0)
        reward.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
        reward.add_theme_font_size_override("font_size", 13)
        reward.add_theme_color_override("font_color", accent)
        row.add_child(reward)
        panel.add_child(row)
        card_list.add_child(panel)

func _claim_milestones_and_save() -> bool:
    var result: Dictionary = DZMilestoneCatalog.claim_eligible(profile)
    if not (result.get("unlocked", []) as Array).is_empty():
        var titles: Array = []
        for entry in (result.get("unlocked", []) as Array):
            if entry is Dictionary:
                titles.append(String((entry as Dictionary).get("title", "")))
        status_message = DZLocale.t("MILESTONE UNLOCKED // %s  (+%d SCRAP)") % [" · ".join(titles), int(result.get("scrap", 0))]
    return DZSaveProfile.save_profile(profile)

func _refresh_threat_controls() -> void:
    if threat_button == null:
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var threat_index := DZThreatTierCatalog.selected_index(profile, stage_id)
    var tier := DZThreatTierCatalog.tier(threat_index)
    var unlocked := DZThreatTierCatalog.unlocked_index(profile, stage_id)
    var suffix := "" if unlocked > 0 else "  ·  CLEAR TO UNLOCK"
    threat_button.text = DZLocale.t("THREAT TIER  //  %s  ·  +%d%% SCRAP%s") % [
        String(tier["title"]), int(round((float(tier["reward_mult"]) - 1.0) * 100.0)), suffix
    ]
    threat_button.add_theme_color_override("font_color", tier["accent"])

func _cycle_threat() -> void:
    _play_camp_click()
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var unlocked := DZThreatTierCatalog.unlocked_index(profile, stage_id)
    if unlocked <= 0:
        status_message = DZLocale.t("CLEAR SECTOR TO UNLOCK VETERAN THREAT")
        _refresh()
        return
    var current := DZThreatTierCatalog.selected_index(profile, stage_id)
    var next_index := (current + 1) % (unlocked + 1)
    profile["selected_threat"] = next_index
    if _save_or_error():
        var tier := DZThreatTierCatalog.tier(next_index)
        status_message = DZLocale.t("THREAT TIER SET // %s  ·  +%d%% SCRAP") % [
            String(tier["title"]), int(round((float(tier["reward_mult"]) - 1.0) * 100.0))
        ]
    _refresh()

func _build_diorama_panel(parent: HBoxContainer) -> void:
    var frame := PanelContainer.new()
    frame.name = "SurvivorDioramaFrame"
    frame.custom_minimum_size = Vector2(DIORAMA_SIZE + 12, DIORAMA_SIZE + 12)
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
    container.custom_minimum_size = Vector2(DIORAMA_SIZE, DIORAMA_SIZE)
    container.mouse_filter = Control.MOUSE_FILTER_IGNORE
    frame_margin.add_child(container)

    diorama_viewport = SubViewport.new()
    diorama_viewport.name = "DioramaViewport"
    diorama_viewport.own_world_3d = true
    diorama_viewport.transparent_bg = false
    diorama_viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    diorama_viewport.size = Vector2i(DIORAMA_SIZE, DIORAMA_SIZE)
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

    var authored_plinth := DZAssetLibrary.diorama_plinth()
    if authored_plinth != null:
        authored_plinth.name = "DioramaPlatform"
        authored_plinth.position.y = -0.03
        for plinth_node in authored_plinth.find_children("*", "MeshInstance3D", true, false):
            var plinth_mesh := plinth_node as MeshInstance3D
            if plinth_mesh != null:
                plinth_mesh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
        diorama_world.add_child(authored_plinth)
    diorama_floor_material = null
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
    var workshop_levels: Dictionary = profile.get("workshop_levels", {})
    var signature := "%s|%d|%s|%d|%d|%d|%d" % [
        hero_id, hero_level, weapon_id, weapon_level,
        int(workshop_levels.get("plating", 0)),
        int(workshop_levels.get("ballistics", 0)),
        int(workshop_levels.get("salvage", 0))
    ]
    if signature == diorama_signature:
        return
    diorama_signature = signature
    if diorama_actor != null and is_instance_valid(diorama_actor):
        diorama_actor.queue_free()
        diorama_actor = null
    var actor := DZPlayer.new()
    actor.configure_loadout(hero_id, weapon_id, hero_level, weapon_level, workshop_levels)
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
    var selected_hero_id := String(profile.get("selected_hero", "rook"))
    var hero_levels: Dictionary = profile.get("hero_levels", {})
    var weapon_levels: Dictionary = profile.get("weapon_levels", {})
    var hero_mastery_suffix := "  //  MASTERED" if int(hero_levels.get(selected_hero_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL else ""
    var mastery_suffix := "  //  MASTERED" if int(weapon_levels.get(selected_weapon_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL else ""
    var mastery_line := ""
    if int(hero_levels.get(selected_hero_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL:
        var hero_mastery: Dictionary = hero.get("mastery", {})
        mastery_line = "\nHERO MASTERY  %s — %s" % [
            String(hero_mastery.get("title", "MASTERY")),
            String(hero_mastery.get("detail", ""))
        ]
    var daily_state := DZDailyContract.current(profile)
    var daily_line := "\nDAILY CONTRACT  %s" % DZDailyContract.describe(daily_state)
    briefing_body.text = DZLocale.t("BOSS  %s  //  ETA %s  //  +%d SCRAP\nSECTOR TRAIT  %s\nTHREAT CAP  %d  //  DIFFICULTY  x%.2f\nLOADOUT  %s%s  //  %s%s%s%s") % [
        String(stage["boss_name"]),
        _time_text(float(stage["boss_at"])),
        int(stage["reward"]),
        String(stage.get("trait", "BALANCED HORDE")),
        int(stage["max_enemies"]),
        float(stage["difficulty_multiplier"]),
        String(hero["title"]),
        hero_mastery_suffix,
        String(weapon["title"]),
        mastery_suffix,
        mastery_line,
        daily_line
    ]
    if field_intel_body != null:
        field_intel_body.text = "%s\n%s\n%s" % [
            DZLocale.t("SIGNATURE  %s") % DZLocale.t(String(stage.get("boss_signature", ""))) + " — " + DZLocale.t(String(stage.get("boss_signature_detail", ""))),
            DZLocale.t("OVERDRIVE  Chain 5 kills to trigger overdrive: faster fire, gold rounds, faster PULSE recharge."),
            DZLocale.t("CONTROLS  Drag to move  //  Auto-fire  //  DASH button or double-tap  //  PULSE staggers nearby packs."),
        ]

func _camp_stats_text() -> String:
    var cleared: Array = profile.get("cleared_stages", [])
    var best_runs: Dictionary = profile.get("best_runs", {})
    var total_kills := 0
    var best_clear := 0.0
    for stage_key in best_runs:
        if not best_runs[stage_key] is Dictionary:
            continue
        var rec: Dictionary = best_runs[stage_key]
        total_kills += maxi(0, int(rec.get("kills", 0)))
        if bool(rec.get("won", false)):
            var t := float(rec.get("time_sec", 0.0))
            if t > 0.0 and (best_clear <= 0.0 or t < best_clear):
                best_clear = t
    var best_text := "--:--" if best_clear <= 0.0 else "%02d:%02d" % [int(best_clear) / 60, int(best_clear) % 60]
    return DZLocale.t("SECTORS %d/%d  ·  BEST CLEAR %s  ·  TOTAL KILLS %d") % [
        cleared.size(), DZStageCatalog.ordered_ids().size(), best_text, total_kills
    ]

func _apply_camp_audio_settings() -> void:
    DZAudioMix.ensure_buses()
    _set_camp_bus("Master", float(camp_settings.get("master_volume", 0.85)))
    _set_camp_bus("SFX", float(camp_settings.get("sfx_volume", 0.90)))
    _set_camp_bus("Music", float(camp_settings.get("music_volume", 0.62)))

func _set_camp_bus(bus_name: String, value: float) -> void:
    var bus_index := AudioServer.get_bus_index(bus_name)
    if bus_index < 0:
        return
    var linear := clampf(value, 0.0, 1.0)
    AudioServer.set_bus_volume_db(bus_index, -80.0 if linear <= 0.0 else linear_to_db(linear))

func _toggle_settings() -> void:
    if settings_overlay == null:
        return
    settings_overlay.visible = not settings_overlay.visible
    _play_camp_click()

func _close_settings() -> void:
    if settings_overlay != null:
        settings_overlay.visible = false
    _play_camp_click()

func _toggle_language() -> void:
    var next_lang := "en" if String(camp_settings.get("language", "en")) == "fr" else "fr"
    camp_settings["language"] = next_lang
    DZGameSettings.save(camp_settings_path, camp_settings)
    DZLocale.set_language(next_lang)
    _play_camp_click()
    get_tree().reload_current_scene()

func _on_camp_setting_changed(value, key: String) -> void:
    camp_settings[key] = value
    DZGameSettings.save(camp_settings_path, camp_settings)
    if key == "large_text":
        get_tree().reload_current_scene()
        return
    _apply_camp_audio_settings()

func _build_settings_overlay() -> void:
    settings_overlay = Control.new()
    settings_overlay.name = "CampSettingsOverlay"
    settings_overlay.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    settings_overlay.mouse_filter = Control.MOUSE_FILTER_STOP
    settings_overlay.visible = false
    add_child(settings_overlay)

    var scrim := ColorRect.new()
    scrim.name = "CampSettingsScrim"
    scrim.color = Color(0.002, 0.006, 0.010, 0.72)
    scrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    settings_overlay.add_child(scrim)

    settings_panel = PanelContainer.new()
    settings_panel.name = "CampSettingsPanel"
    settings_panel.set_anchors_preset(Control.PRESET_CENTER)
    settings_panel.position = Vector2(-310, -270)
    settings_panel.size = Vector2(620, 540)
    settings_panel.add_theme_stylebox_override(
        "panel", _style_box(Color(0.018, 0.028, 0.038, 0.99), Color(0.20, 0.78, 1.0, 0.72), 2, 12)
    )
    settings_overlay.add_child(settings_panel)

    var box := VBoxContainer.new()
    box.add_theme_constant_override("separation", 10)
    settings_panel.add_child(box)
    var title := Label.new()
    title.text = DZLocale.t("FIELD SETTINGS")
    title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    title.add_theme_font_size_override("font_size", 26)
    title.add_theme_color_override("font_color", Color(0.72, 0.92, 1.0))
    box.add_child(title)

    for spec in [
        ["master_volume", "MASTER VOLUME"], ["sfx_volume", "SFX VOLUME"], ["music_volume", "MUSIC VOLUME"]
    ]:
        var key := String(spec[0])
        var label := Label.new()
        label.text = DZLocale.t(String(spec[1]))
        label.add_theme_font_size_override("font_size", 14)
        box.add_child(label)
        var slider := HSlider.new()
        slider.name = "Camp_%s" % key
        slider.min_value = 0.0
        slider.max_value = 1.0
        slider.step = 0.05
        slider.value = float(camp_settings.get(key, DZGameSettings.DEFAULTS[key]))
        slider.custom_minimum_size = Vector2(520, 44)
        slider.value_changed.connect(_on_camp_setting_changed.bind(key))
        box.add_child(slider)

    for spec in [
        ["haptics_enabled", "HAPTICS"], ["reduced_flashes", "REDUCED FLASHES"],
        ["camera_shake_enabled", "CAMERA SHAKE"], ["hit_stop_enabled", "HIT STOP"],
        ["colorblind_safe", "COLORBLIND MODE"],
        ["large_text", "LARGE TEXT"],
        ["performance_mode", "PERFORMANCE MODE"]
    ]:
        var key := String(spec[0])
        var toggle := CheckButton.new()
        toggle.name = "Camp_%s" % key
        toggle.text = DZLocale.t(String(spec[1]))
        toggle.button_pressed = bool(camp_settings.get(key, DZGameSettings.DEFAULTS[key]))
        toggle.custom_minimum_size = Vector2(520, 44)
        toggle.toggled.connect(_on_camp_setting_changed.bind(key))
        box.add_child(toggle)

    var language_button := Button.new()
    language_button.name = "CampSettingsLanguage"
    language_button.custom_minimum_size = Vector2(520, 48)
    language_button.text = "%s  //  %s" % [DZLocale.t("LANGUAGE"), "FRANÇAIS" if String(camp_settings.get("language", "en")) == "fr" else "ENGLISH"]
    _style_button(language_button, ACCENT_CYAN, 48.0, 15)
    language_button.pressed.connect(_toggle_language)
    box.add_child(language_button)

    var close_button := Button.new()
    close_button.name = "CampSettingsClose"
    close_button.text = DZLocale.t("CLOSE")
    close_button.custom_minimum_size = Vector2(520, 54)
    _style_button(close_button, ACCENT_CYAN, 54.0, 18)
    close_button.pressed.connect(_close_settings)
    box.add_child(close_button)

func _start_camp_audio() -> void:
    camp_ambience = AudioStreamPlayer.new()
    camp_ambience.name = "CampAmbience"
    camp_ambience.bus = "SFX"
    camp_ambience.volume_db = -14.0
    add_child(camp_ambience)
    camp_ui_player = AudioStreamPlayer.new()
    camp_ui_player.name = "CampUiPlayer"
    camp_ui_player.bus = "UI"
    camp_ui_player.volume_db = -11.0
    add_child(camp_ui_player)

func _refresh_camp_ambience() -> void:
    if profile.is_empty():
        return
    var stage_id := String(profile.get("selected_stage", DZStageCatalog.first_id()))
    var stage := DZStageCatalog.stage(stage_id)
    var accent: Color = stage.get("ui_accent", ACCENT_CYAN)
    if backdrop_material != null:
        backdrop_material.set_shader_parameter("accent", accent)
        backdrop_material.set_shader_parameter("background", stage.get("background", BACKGROUND))
        backdrop_material.set_shader_parameter("fog_color", stage.get("fog", Color(0.08, 0.16, 0.20)))
    if camp_ambience == null:
        return
    var stream := DZCombatAudio.ambience_stream(stage_id)
    if stream != null and camp_ambience.stream != stream:
        camp_ambience.stream = stream
        camp_ambience.play()

func _play_camp_click() -> void:
    if camp_ui_player == null:
        return
    var stream := DZCombatAudio.ui_stream("upgrade_confirm")
    if stream == null:
        return
    camp_ui_player.stream = stream
    camp_ui_player.pitch_scale = 1.06
    camp_ui_player.play()

func _select_tab(tab_id: String) -> void:
    if not ["stages", "heroes", "weapons", "codex", "workshop", "medals"].has(tab_id):
        return
    _play_camp_click()
    active_tab = tab_id
    _refresh()

func _select_stage(stage_to_select: String) -> void:
    _play_camp_click()
    var cleared: Array = profile["cleared_stages"]
    if not DZStageCatalog.is_unlocked(stage_to_select, cleared):
        var ordered: Array = DZStageCatalog.ordered_ids()
        var index := ordered.find(stage_to_select)
        var previous_title := ""
        if index > 0:
            var previous_data := DZStageCatalog.stage(String(ordered[index - 1]))
            previous_title = String(previous_data["title"])
        status_message = DZLocale.t("LOCKED  ·  CLEAR %s FIRST") % previous_title
        _refresh()
        return
    profile["selected_stage"] = stage_to_select
    profile["selected_threat"] = DZThreatTierCatalog.selected_index(profile, stage_to_select)
    if _save_or_error():
        status_message = ""
    _refresh()

func _choose_loadout(kind: String, item_id: String) -> void:
    _play_camp_click()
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
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif status_message.begins_with("MILESTONE"):
        pass
    else:
        status_message = ""
    _refresh()

func _upgrade_selected() -> void:
    _play_camp_click()
    var is_hero := active_tab == "heroes"
    var kind := "hero" if is_hero else "weapon"
    var selected_id := String(profile["selected_hero"]) if is_hero else String(profile["selected_weapon"])
    var levels_key := "hero_levels" if is_hero else "weapon_levels"
    var levels: Dictionary = profile[levels_key]
    if int(levels.get(selected_id, 0)) >= DZLoadoutCatalog.MAX_LEVEL:
        status_message = DZLocale.t("MAX LEVEL")
        _refresh()
        return
    if not DZMetaProgression.buy_upgrade(profile, kind, selected_id):
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif status_message.begins_with("MILESTONE"):
        pass
    else:
        status_message = ""
    _refresh()

func _buy_workshop(id: String) -> void:
    _play_camp_click()
    var levels: Dictionary = profile.get("workshop_levels", {})
    var level := int(levels.get(id, 0))
    if level >= DZWorkshopCatalog.MAX_RANK:
        status_message = DZLocale.t("MAX RANK")
        _refresh()
        return
    if not DZMetaProgression.buy_workshop_upgrade(profile, id):
        status_message = DZLocale.t("NOT ENOUGH SCRAP")
        _refresh()
        return
    if not _claim_milestones_and_save():
        status_message = DZLocale.t("SAVE FAILED")
    elif not status_message.begins_with("MILESTONE"):
        status_message = DZLocale.t("WORKSHOP UPGRADED // %s") % String(DZWorkshopCatalog.entry(id).get("title", id))
    _refresh()

func _deploy() -> void:
    profile["last_seen_unix"] = int(Time.get_unix_time_from_system())
    if not DZSaveProfile.save_profile(profile):
        status_message = DZLocale.t("SAVE FAILED")
        _refresh()
        return
    _play_camp_click()
    DZRunSession.begin(profile)
    get_tree().change_scene_to_file("res://scenes/Main.tscn")

func _save_or_error() -> bool:
    if DZSaveProfile.save_profile(profile):
        return true
    status_message = DZLocale.t("SAVE FAILED")
    return false

func _make_card(text: String, accent: Color, selected: bool, locked: bool, min_height := 84.0) -> Button:
    var button := Button.new()
    button.text = text
    button.alignment = HORIZONTAL_ALIGNMENT_LEFT
    button.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", 17)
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

func _style_primary_button(button: Button, accent: Color, min_height: float, font_size: int) -> void:
    button.custom_minimum_size = Vector2(0, min_height)
    button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    button.add_theme_font_size_override("font_size", font_size)
    var normal := _style_box(
        Color(accent.r * 0.42, accent.g * 0.68, accent.b * 0.78, 1.0),
        accent.lightened(0.26),
        2,
        14
    )
    normal.border_width_bottom = 3
    normal.shadow_color = Color(accent.r, accent.g, accent.b, 0.22)
    normal.shadow_size = 10
    normal.content_margin_top = 10.0
    normal.content_margin_bottom = 12.0
    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        accent.r * 0.55, accent.g * 0.82, accent.b * 0.92, 1.0
    )
    hover.border_color = Color(0.86, 0.98, 1.0, 1.0)
    var pressed := normal.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.32, accent.g * 0.54, accent.b * 0.64, 1.0)
    var disabled := _style_box(
        Color(0.022, 0.030, 0.038, 0.96), Color(0.20, 0.26, 0.30, 0.45), 1, 14
    )
    button.add_theme_stylebox_override("normal", normal)
    button.add_theme_stylebox_override("hover", hover)
    button.add_theme_stylebox_override("pressed", pressed)
    button.add_theme_stylebox_override("focus", hover)
    button.add_theme_stylebox_override("disabled", disabled)
    button.add_theme_color_override("font_color", Color(0.015, 0.055, 0.075))
    button.add_theme_color_override("font_hover_color", Color(0.005, 0.025, 0.040))
    button.add_theme_color_override("font_pressed_color", Color(0.005, 0.025, 0.040))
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
