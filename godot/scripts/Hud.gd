class_name DZHud
extends CanvasLayer

signal upgrade_chosen(index: int)
signal upgrade_reroll_requested
signal restart_requested
signal camp_requested
signal next_sector_requested
signal pause_requested
signal pulse_requested
signal dash_requested
signal resume_requested
signal master_volume_changed(value: float)
signal sfx_volume_changed(value: float)
signal music_volume_changed(value: float)
signal haptics_changed(enabled: bool)
signal reduced_flashes_changed(enabled: bool)
signal camera_shake_changed(enabled: bool)
signal hit_stop_changed(enabled: bool)

var hp_bar: ProgressBar
var health_bar: ProgressBar
var xp_bar: ProgressBar
var xp_pulse_tween: Tween
var status_label: Label
var health_value_label: Label
var wave_label: Label
var wave_phase_label: Label
var wave_panel: PanelContainer
var wave_transition_tween: Tween
var wave_phase_tween: Tween
var current_wave_text := ""
var current_wave_phase_text := ""
var kill_chain_label: Label
var kill_chain_tween: Tween
var pickup_toast_label: Label
var pickup_toast_tween: Tween
var health_pickup_tween: Tween
var hp_fill_style_ref: StyleBoxFlat
var upgrade_panel: PanelContainer
var upgrade_reroll_button: Button
var upgrade_buttons: Array[Button] = []
var upgrade_cards: Array[VBoxContainer] = []
var upgrade_card_panels: Array[PanelContainer] = []
var upgrade_family_labels: Array[Label] = []
var upgrade_title_labels: Array[Label] = []
var upgrade_detail_labels: Array[Label] = []
var upgrade_entry_tween: Tween
var boss_panel: PanelContainer
var boss_name_label: Label
var boss_hp_bar: ProgressBar
var boss_phase_label: Label
var boss_hp_fill_style: StyleBoxFlat
var boss_hp_max := 1.0
var boss_hp_ghost_bar: ProgressBar
var boss_hp_ghost_tween: Tween
var boss_phase_tween: Tween
var game_over_panel: PanelContainer
var game_over_scrim: ColorRect
var game_over_title: Label
var game_over_note: Label
var game_over_unlock: Label
var game_over_summary: Label
var next_sector_button: Button
var low_health_panel: PanelContainer
var low_health_label: Label
var threat_panel: PanelContainer
var threat_label: Label
var pause_panel: PanelContainer
var pause_button: Button
var pulse_button: Button
var pulse_cooldown_bar: ProgressBar
var dash_button: Button
var dash_cooldown_bar: ProgressBar
var pause_build_label: Label
var pause_abandon_button: Button
var pause_abandon_confirmed := false
var master_volume: HSlider
var sfx_volume: HSlider
var music_volume: HSlider
var haptics_toggle: CheckButton
var reduced_flashes_toggle: CheckButton
var camera_shake_toggle: CheckButton
var hit_stop_toggle: CheckButton
var reduced_flashes := false
var impact_flash: ColorRect
var impact_flash_tween: Tween
var damage_vignette: ColorRect
var damage_vignette_tween: Tween
var damage_direction_arc: DZDamageDirectionArc
var evolution_toast_panel: PanelContainer
var evolution_toast_title: Label
var evolution_toast_detail: Label
var evolution_toast_tween: Tween
var tutorial_hint_tween: Tween
var colorblind_safe := false
var touch_stick_root: Control
var touch_stick_knob: Control
var onboarding_panel: PanelContainer
var onboarding_label: Label
var vital_style_ref: StyleBoxFlat
var wave_style_ref: StyleBoxFlat
var pause_normal_ref: StyleBoxFlat
var pause_hover_ref: StyleBoxFlat
var xp_bg_style_ref: StyleBoxFlat

func set_pulse_state(ready_now: bool, cooldown_left: float) -> void:
    if pulse_button == null:
        return
    if ready_now:
        pulse_button.text = "◈ " + DZLocale.t("PULSE // READY")
        pulse_button.add_theme_color_override("font_color", Color(0.88, 0.99, 1.0))
        if pulse_cooldown_bar != null:
            pulse_cooldown_bar.value = 1.0
            pulse_cooldown_bar.modulate = Color(0.62, 0.97, 1.0, 1.0)
    else:
        pulse_button.text = "◈ PULSE // %.1fs" % maxf(cooldown_left, 0.0)
        pulse_button.add_theme_color_override("font_color", Color(0.62, 0.74, 0.80))
        if pulse_cooldown_bar != null:
            pulse_cooldown_bar.value = clampf(1.0 - cooldown_left / DZPulseSkill.COOLDOWN, 0.0, 1.0)
            pulse_cooldown_bar.modulate = Color(0.42, 0.62, 0.70, 0.95)

func set_dash_state(ready_now: bool, cooldown_left: float, cooldown_total: float = 2.2) -> void:
    if dash_button == null:
        return
    if ready_now:
        dash_button.text = "⟫ " + DZLocale.t("DASH")
        dash_button.add_theme_color_override("font_color", Color(0.86, 0.96, 1.0))
        if dash_cooldown_bar != null:
            dash_cooldown_bar.value = 1.0
            dash_cooldown_bar.modulate = Color(0.58, 0.86, 0.96, 1.0)
    else:
        dash_button.text = "⟫ %.1fs" % maxf(cooldown_left, 0.0)
        dash_button.add_theme_color_override("font_color", Color(0.56, 0.68, 0.74))
        if dash_cooldown_bar != null:
            dash_cooldown_bar.value = clampf(1.0 - cooldown_left / maxf(cooldown_total, 0.01), 0.0, 1.0)
            dash_cooldown_bar.modulate = Color(0.40, 0.58, 0.66, 0.95)

func _ready() -> void:
    process_mode = Node.PROCESS_MODE_ALWAYS
    _build()

func pulse_damage_screen() -> void:
    if damage_vignette == null:
        return
    if damage_vignette_tween != null and damage_vignette_tween.is_valid():
        damage_vignette_tween.kill()
    damage_vignette.visible = true
    damage_vignette.modulate.a = 0.32 if reduced_flashes else 1.0
    damage_vignette_tween = damage_vignette.create_tween()
    damage_vignette_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    damage_vignette_tween.tween_property(damage_vignette, "modulate:a", 0.0, 0.12 if reduced_flashes else 0.26).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    damage_vignette_tween.tween_callback(func() -> void:
        if damage_vignette != null:
            damage_vignette.visible = false
            damage_vignette.modulate.a = 1.0
    )

func pulse_directional_damage(direction: Vector2) -> void:
    if damage_direction_arc != null:
        damage_direction_arc.flash(direction, reduced_flashes)

func set_health(value: float, maximum: float) -> void:
    hp_bar.max_value = max(1.0, maximum)
    hp_bar.value = value
    if health_value_label != null:
        health_value_label.text = DZLocale.t("HP %d / %d") % [int(round(value)), int(round(maximum))]
    var ratio: float = clampf(value / max(1.0, maximum), 0.0, 1.0)
    low_health_panel.visible = value > 0.0 and ratio <= 0.30
    if low_health_panel.visible:
        low_health_label.text = "%s  •  %d%%" % [DZLocale.t("CRITICAL INTEGRITY"), int(round(ratio * 100.0))]

func set_progress(xp: int, next_xp: int, level: int, kills: int, elapsed: float, threats := 0) -> void:
    xp_bar.max_value = max(1, next_xp)
    xp_bar.value = xp
    status_label.text = DZLocale.t("LV %d   KILLS %d   THREATS %d   %02d:%02d") % [level, kills, threats, int(elapsed) / 60, int(elapsed) % 60]

func pulse_xp_collection(amount: int) -> void:
    if xp_bar == null:
        return
    if xp_pulse_tween != null and xp_pulse_tween.is_valid():
        xp_pulse_tween.kill()
    # Keep the gain readable but restrained: ordinary pickups glow green,
    # elite rewards read cyan, and boss-value orbs briefly grade the XP bar
    # warm amber. This mirrors the world-space reward tiers without adding UI.
    var strength := clampf(float(amount) / 35.0, 0.0, 1.0)
    var reward_tint := Color(0.65, 1.0, 0.78)
    if amount >= 30:
        reward_tint = Color(1.0, 0.76, 0.34)
    elif amount >= 8:
        reward_tint = Color(0.42, 0.84, 1.0)
    xp_bar.modulate = reward_tint
    xp_bar.scale = Vector2(1.0, 1.32 + strength * 0.24)
    xp_pulse_tween = xp_bar.create_tween()
    xp_pulse_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    xp_pulse_tween.set_parallel(true)
    xp_pulse_tween.tween_property(xp_bar, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    xp_pulse_tween.tween_property(xp_bar, "modulate", Color.WHITE, 0.18).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func set_wave(text: String) -> void:
    if wave_label == null:
        return
    if text == current_wave_text:
        return
    current_wave_text = text
    wave_label.text = text
    _pulse_wave_transition(text)

func _pulse_wave_transition(text: String) -> void:
    if wave_panel == null or wave_label == null:
        return
    if wave_transition_tween != null and wave_transition_tween.is_valid():
        wave_transition_tween.kill()
    var urgent := text.contains("BOSS") or text.contains("OVERRUN")
    var accent := Color(1.0, 0.34, 0.12) if urgent else Color(0.22, 0.76, 0.94)
    wave_panel.pivot_offset = wave_panel.size * 0.5
    wave_panel.scale = Vector2(0.94, 0.94)
    wave_label.modulate = accent.lightened(0.16)
    wave_transition_tween = wave_panel.create_tween()
    wave_transition_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    wave_transition_tween.set_parallel(true)
    wave_transition_tween.tween_property(wave_panel, "scale", Vector2.ONE, 0.24).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    wave_transition_tween.tween_property(wave_label, "modulate", Color(0.90, 0.95, 0.98), 0.36).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func show_boss(name: String, maximum: float) -> void:
    boss_hp_max = max(1.0, maximum)
    boss_name_label.text = name
    boss_hp_bar.max_value = boss_hp_max
    boss_hp_bar.value = boss_hp_max
    if boss_hp_ghost_bar != null:
        if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
            boss_hp_ghost_tween.kill()
        boss_hp_ghost_bar.max_value = boss_hp_max
        boss_hp_ghost_bar.value = boss_hp_max
    boss_phase_label.text = DZLocale.t("THREAT LOCK")
    boss_phase_label.modulate = Color(1.0, 0.62, 0.22)
    boss_phase_label.scale = Vector2.ONE
    boss_panel.visible = true

func set_boss_health(value: float, maximum: float) -> void:
    boss_hp_max = max(1.0, maximum)
    boss_hp_bar.max_value = boss_hp_max
    var clamped := clampf(value, 0.0, boss_hp_max)
    boss_hp_bar.value = clamped
    if boss_hp_ghost_bar != null:
        boss_hp_ghost_bar.max_value = boss_hp_max
        if boss_hp_ghost_bar.value < clamped:
            boss_hp_ghost_bar.value = clamped
        if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
            boss_hp_ghost_tween.kill()
        boss_hp_ghost_tween = boss_hp_ghost_bar.create_tween()
        boss_hp_ghost_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        boss_hp_ghost_tween.tween_interval(0.14)
        boss_hp_ghost_tween.tween_property(boss_hp_ghost_bar, "value", clamped, 0.42).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    var ratio := clamped / boss_hp_max
    boss_phase_label.text = DZLocale.t("PHASE III // EXECUTE") if ratio <= 0.30 else (DZLocale.t("PHASE II // ENRAGED") if ratio <= 0.65 else DZLocale.t("PHASE I // HUNT"))
    boss_phase_label.modulate = Color(1.0, 0.18, 0.18) if ratio <= 0.30 else (Color(1.0, 0.42, 0.18) if ratio <= 0.65 else Color(1.0, 0.68, 0.28))
    if boss_hp_fill_style != null:
        if ratio <= 0.30:
            boss_hp_fill_style.bg_color = Color(0.96, 0.16, 0.055, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.44, 0.16, 0.90)
        elif ratio <= 0.65:
            boss_hp_fill_style.bg_color = Color(0.98, 0.34, 0.075, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.62, 0.18, 0.88)
        else:
            boss_hp_fill_style.bg_color = Color(0.96, 0.58, 0.12, 0.98)
            boss_hp_fill_style.border_color = Color(1.0, 0.80, 0.30, 0.86)
    if clamped <= 0.0:
        boss_panel.visible = false

func pulse_boss_phase(phase: int) -> void:
    if boss_phase_label == null:
        return
    if boss_phase_tween != null and boss_phase_tween.is_valid():
        boss_phase_tween.kill()
    var phase_color := Color(1.0, 0.44, 0.18) if phase == 2 else Color(1.0, 0.12, 0.15)
    boss_phase_label.modulate = phase_color.lightened(0.18)
    boss_phase_label.scale = Vector2(1.10, 1.10)
    boss_phase_tween = boss_phase_label.create_tween()
    boss_phase_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    boss_phase_tween.set_parallel(true)
    boss_phase_tween.tween_property(boss_phase_label, "scale", Vector2.ONE, 0.34).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    boss_phase_tween.tween_property(boss_phase_label, "modulate", phase_color, 0.34).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_boss() -> void:
    if boss_hp_ghost_tween != null and boss_hp_ghost_tween.is_valid():
        boss_hp_ghost_tween.kill()
    boss_panel.visible = false

func set_offscreen_threat(direction: Vector2, threat_kind: String, distance: float) -> void:
    if direction.length_squared() < 0.001:
        hide_offscreen_threat()
        return
    var arrow := _direction_arrow(direction.normalized())
    threat_label.text = "%s  %s  %dm" % [arrow, threat_kind.to_upper(), int(round(distance))]
    threat_panel.visible = true

func hide_offscreen_threat() -> void:
    threat_panel.visible = false

func _direction_arrow(direction: Vector2) -> String:
    var angle := atan2(direction.y, direction.x)
    var octant := int(round(angle / (PI / 4.0)))
    match octant:
        0: return "→"
        1: return "↘"
        2: return "↓"
        3: return "↙"
        4, -4: return "←"
        -3: return "↖"
        -2: return "↑"
        -1: return "↗"
        _: return "→"

func show_touch_stick(origin: Vector2) -> void:
    if touch_stick_root == null or touch_stick_knob == null:
        return
    var viewport_size := get_viewport().get_visible_rect().size
    var half_size := touch_stick_root.size * 0.5
    var safe_center := Vector2(
        clampf(origin.x, half_size.x + 8.0, maxf(half_size.x + 8.0, viewport_size.x - half_size.x - 8.0)),
        clampf(origin.y, half_size.y + 8.0, maxf(half_size.y + 8.0, viewport_size.y - half_size.y - 8.0))
    )
    touch_stick_root.position = safe_center - half_size
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5
    touch_stick_root.visible = true

func update_touch_stick(origin: Vector2, input_vector: Vector2) -> void:
    if touch_stick_root == null or touch_stick_knob == null:
        return
    if not touch_stick_root.visible:
        show_touch_stick(origin)
    var travel_radius := (touch_stick_root.size.x - touch_stick_knob.size.x) * 0.5 - 4.0
    var displacement := input_vector.limit_length(1.0) * maxf(travel_radius, 0.0)
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5 + displacement

func hide_touch_stick() -> void:
    if touch_stick_root != null:
        touch_stick_root.visible = false

func show_onboarding_hint(text: String = "") -> void:
    if onboarding_panel != null:
        if not text.is_empty() and onboarding_label != null:
            onboarding_label.text = text
        onboarding_panel.visible = true

func show_tutorial_hint(text: String, duration: float = 4.5) -> void:
    if onboarding_panel == null or onboarding_label == null:
        return
    onboarding_label.text = text
    onboarding_panel.visible = true
    if tutorial_hint_tween != null and tutorial_hint_tween.is_valid():
        tutorial_hint_tween.kill()
    tutorial_hint_tween = create_tween()
    tutorial_hint_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    tutorial_hint_tween.tween_interval(duration)
    tutorial_hint_tween.tween_callback(hide_onboarding_hint)

func hide_onboarding_hint() -> void:
    if tutorial_hint_tween != null and tutorial_hint_tween.is_valid():
        tutorial_hint_tween.kill()
    if onboarding_panel != null:
        onboarding_panel.visible = false

func set_colorblind_safe(enabled: bool) -> void:
    colorblind_safe = enabled
    if damage_direction_arc != null:
        damage_direction_arc.set_colorblind_safe(enabled)
    if low_health_label != null:
        low_health_label.add_theme_color_override("font_color", Color(0.55, 0.86, 1.0) if enabled else Color(1.0, 0.48, 0.36))

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled
    if reduced_flashes_toggle != null:
        reduced_flashes_toggle.set_pressed_no_signal(enabled)

func show_upgrade(items: Array, rerolls_available: int = 0) -> void:
    hide_evolution_toast()
    if upgrade_entry_tween != null and upgrade_entry_tween.is_valid():
        upgrade_entry_tween.kill()
    for i in range(upgrade_buttons.size()):
        var item: Dictionary = items[i] if i < items.size() else {}
        var id := str(item.get("id", "damage"))
        upgrade_family_labels[i].text = str(item.get("family", "UPGRADE"))
        upgrade_title_labels[i].text = str(item.get("title", "UPGRADE"))
        upgrade_detail_labels[i].text = str(item.get("detail", ""))
        upgrade_buttons[i].text = _upgrade_glyph(id)
        _style_upgrade_card(i, id)

    if upgrade_reroll_button != null:
        var reroll_count := maxi(rerolls_available, 0)
        upgrade_reroll_button.text = "%s  //  %d %s" % [DZLocale.t("REROLL"), reroll_count, DZLocale.t("LEFT")] if reroll_count > 0 else "%s  //  %s" % [DZLocale.t("REROLL"), DZLocale.t("NONE LEFT")]
        upgrade_reroll_button.disabled = reroll_count <= 0

    upgrade_panel.visible = true
    upgrade_panel.pivot_offset = upgrade_panel.size * 0.5
    upgrade_panel.scale = Vector2(0.965, 0.965)
    upgrade_panel.modulate = Color(1.0, 1.0, 1.0, 0.0)

    for card in upgrade_card_panels:
        card.pivot_offset = card.size * 0.5
        card.scale = Vector2(0.94, 0.94)
        card.modulate = Color(1.0, 1.0, 1.0, 0.0)

    upgrade_entry_tween = upgrade_panel.create_tween()
    upgrade_entry_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    upgrade_entry_tween.set_parallel(true)
    upgrade_entry_tween.tween_property(upgrade_panel, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    upgrade_entry_tween.tween_property(upgrade_panel, "modulate:a", 1.0, 0.10).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    for i in range(upgrade_card_panels.size()):
        var card := upgrade_card_panels[i]
        var delay := 0.035 + float(i) * 0.040
        upgrade_entry_tween.tween_property(card, "scale", Vector2.ONE, 0.16).set_delay(delay).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
        upgrade_entry_tween.tween_property(card, "modulate:a", 1.0, 0.11).set_delay(delay).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_upgrade() -> void:
    if upgrade_entry_tween != null and upgrade_entry_tween.is_valid():
        upgrade_entry_tween.kill()
    upgrade_panel.visible = false
    upgrade_panel.scale = Vector2.ONE
    upgrade_panel.modulate = Color.WHITE

func show_evolution_toast(title: String, detail: String, prefix := "EVOLUTION ONLINE") -> void:
    if evolution_toast_panel == null:
        return
    if evolution_toast_tween != null and evolution_toast_tween.is_valid():
        evolution_toast_tween.kill()
    evolution_toast_title.text = "%s  //  %s" % [prefix, title]
    evolution_toast_detail.text = detail
    evolution_toast_panel.visible = true
    evolution_toast_panel.modulate = Color(1.0, 1.0, 1.0, 0.0)
    evolution_toast_panel.pivot_offset = evolution_toast_panel.size * 0.5
    evolution_toast_panel.scale = Vector2(0.94, 0.94)
    evolution_toast_tween = create_tween()
    evolution_toast_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    evolution_toast_tween.set_parallel(true)
    evolution_toast_tween.tween_property(evolution_toast_panel, "modulate:a", 1.0, 0.12).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.tween_property(evolution_toast_panel, "scale", Vector2.ONE, 0.18).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.set_parallel(false)
    evolution_toast_tween.tween_interval(1.15)
    evolution_toast_tween.tween_property(evolution_toast_panel, "modulate:a", 0.0, 0.32).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)
    evolution_toast_tween.tween_callback(func() -> void:
        if evolution_toast_panel != null:
            evolution_toast_panel.visible = false
    )

func hide_evolution_toast() -> void:
    if evolution_toast_tween != null and evolution_toast_tween.is_valid():
        evolution_toast_tween.kill()
    if evolution_toast_panel != null:
        evolution_toast_panel.visible = false
        evolution_toast_panel.modulate = Color.WHITE
        evolution_toast_panel.scale = Vector2.ONE

func show_pause_settings(build_summary: String = "") -> void:
    if pause_build_label != null and not build_summary.is_empty():
        pause_build_label.text = build_summary
    _reset_pause_abandon()
    pause_panel.visible = true

func hide_pause_settings() -> void:
    _reset_pause_abandon()
    pause_panel.visible = false

func _reset_pause_abandon() -> void:
    pause_abandon_confirmed = false
    if pause_abandon_button != null:
        pause_abandon_button.text = DZLocale.t("ABANDON RUN")

func _on_pause_abandon_pressed() -> void:
    if not pause_abandon_confirmed:
        pause_abandon_confirmed = true
        pause_abandon_button.text = DZLocale.t("TAP AGAIN TO ABANDON")
        return
    _reset_pause_abandon()
    camp_requested.emit()

func show_impact_flash(critical: bool, killed: bool, boss: bool) -> void:
    if impact_flash == null:
        return
    if impact_flash_tween != null and impact_flash_tween.is_valid():
        impact_flash_tween.kill()
    var alpha := 0.055
    var tint := Color(0.68, 0.90, 1.0, alpha)
    if critical:
        alpha = 0.10
        tint = Color(1.0, 0.74, 0.20, alpha)
    if killed:
        alpha = maxf(alpha, 0.13)
        tint = Color(1.0, 0.38, 0.16, alpha)
    if boss:
        alpha = maxf(alpha, 0.18)
        tint = Color(1.0, 0.12, 0.055, alpha)
    if reduced_flashes:
        tint.a *= 0.32
    impact_flash.color = tint
    impact_flash.visible = true
    impact_flash_tween = create_tween()
    impact_flash_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    var flash_duration := (0.07 if boss else 0.055) if reduced_flashes else (0.16 if boss else 0.11)
    impact_flash_tween.tween_property(impact_flash, "color:a", 0.0, flash_duration)
    impact_flash_tween.tween_callback(func() -> void:
        if impact_flash != null:
            impact_flash.visible = false
    )

func show_kill_chain(chain_count: int) -> void:
    if kill_chain_label == null or chain_count < 2:
        return
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    var overdrive := chain_count >= 5
    kill_chain_label.visible = true
    kill_chain_label.text = ("OVERDRIVE  x%d" if overdrive else "KILL CHAIN  x%d") % chain_count
    var color := Color(1.0, 0.78, 0.30)
    if chain_count >= 20:
        color = Color(1.0, 0.24, 0.12)
    elif chain_count >= 10:
        color = Color(1.0, 0.50, 0.16)
    elif overdrive:
        color = Color(1.0, 0.86, 0.32)
    kill_chain_label.add_theme_color_override("font_color", color)
    kill_chain_label.modulate.a = 1.0
    kill_chain_label.pivot_offset = kill_chain_label.size * 0.5
    var pop := 1.22 if chain_count % 5 == 0 else 1.08
    kill_chain_label.scale = Vector2(pop, pop)
    kill_chain_tween = kill_chain_label.create_tween()
    kill_chain_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    kill_chain_tween.tween_property(kill_chain_label, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)

func clear_kill_chain() -> void:
    if kill_chain_label == null or not kill_chain_label.visible:
        return
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    kill_chain_tween = kill_chain_label.create_tween()
    kill_chain_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
    kill_chain_tween.tween_property(kill_chain_label, "modulate:a", 0.0, 0.22)
    kill_chain_tween.tween_callback(func() -> void:
        if kill_chain_label != null:
            kill_chain_label.visible = false
    )

func hide_kill_chain() -> void:
    if kill_chain_tween != null and kill_chain_tween.is_valid():
        kill_chain_tween.kill()
    if kill_chain_label != null:
        kill_chain_label.visible = false
        kill_chain_label.modulate.a = 1.0

func show_health_pickup(healed: int) -> void:
    if pickup_toast_label != null:
        if pickup_toast_tween != null and pickup_toast_tween.is_valid():
            pickup_toast_tween.kill()
        pickup_toast_label.text = "MEDKIT  +%d PV" % healed if DZLocale.language == "fr" else "MEDKIT  +%d HP" % healed
        pickup_toast_label.visible = true
        pickup_toast_label.modulate.a = 1.0
        pickup_toast_label.pivot_offset = Vector2(0.0, pickup_toast_label.size.y * 0.5)
        pickup_toast_label.scale = Vector2(1.12, 1.12)
        pickup_toast_tween = pickup_toast_label.create_tween()
        pickup_toast_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        pickup_toast_tween.tween_property(pickup_toast_label, "scale", Vector2.ONE, 0.16).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
        pickup_toast_tween.tween_interval(0.68)
        pickup_toast_tween.tween_property(pickup_toast_label, "modulate:a", 0.0, 0.18)
        pickup_toast_tween.tween_callback(func() -> void:
            if pickup_toast_label != null:
                pickup_toast_label.visible = false
        )
    if hp_fill_style_ref != null:
        if health_pickup_tween != null and health_pickup_tween.is_valid():
            health_pickup_tween.kill()
        hp_fill_style_ref.bg_color = Color(0.30, 1.0, 0.60, 0.98)
        health_pickup_tween = create_tween()
        health_pickup_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        health_pickup_tween.tween_interval(0.28)
        health_pickup_tween.tween_property(hp_fill_style_ref, "bg_color", Color(0.16, 0.72, 0.88, 0.98), 0.48).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func hide_health_pickup() -> void:
    if pickup_toast_tween != null and pickup_toast_tween.is_valid():
        pickup_toast_tween.kill()
    if pickup_toast_label != null:
        pickup_toast_label.visible = false
        pickup_toast_label.modulate.a = 1.0
    if health_pickup_tween != null and health_pickup_tween.is_valid():
        health_pickup_tween.kill()
    if hp_fill_style_ref != null:
        hp_fill_style_ref.bg_color = Color(0.16, 0.72, 0.88, 0.98)

func show_game_over(kills: int, level: int, elapsed: float) -> void:
    hide_kill_chain()
    hide_health_pickup()
    hide_evolution_toast()
    wave_label.text = DZLocale.t("RUN TERMINATED")
    game_over_title.text = DZLocale.t("SIGNAL LOST")
    game_over_title.add_theme_color_override("font_color", Color(1.0, 0.31, 0.16))
    game_over_note.text = DZLocale.t("COMBAT LOG SEALED // REDEPLOY WHEN READY")
    upgrade_panel.visible = false
    boss_panel.visible = false
    pause_panel.visible = false
    impact_flash.visible = false
    damage_vignette.visible = false
    if damage_direction_arc != null:
        damage_direction_arc.clear()
    hide_onboarding_hint()
    var minutes := int(elapsed) / 60
    var seconds := int(elapsed) % 60
    game_over_summary.text = DZLocale.t("LEVEL %d   •   KILLS %d   •   %02d:%02d") % [level, kills, minutes, seconds]
    low_health_panel.visible = false
    threat_panel.visible = false
    if game_over_scrim != null:
        game_over_scrim.visible = true
    game_over_panel.visible = true

func show_run_result(won: bool, kills: int, level: int, elapsed: float, scrap: int = 0,
        new_best: bool = false, best_record: Dictionary = {}, unlock_title: String = "",
        rank: String = "", threat_title: String = "", extra_unlock_line: String = "") -> void:
    show_game_over(kills, level, elapsed)
    if game_over_unlock != null:
        game_over_unlock.visible = false
    game_over_note.add_theme_font_size_override("font_size", 12)
    game_over_note.modulate = Color(0.44, 0.55, 0.62)
    if won:
        wave_label.text = DZLocale.t("SECTOR CLEARED")
        game_over_title.text = DZLocale.t("SECTOR CLEARED")
        game_over_title.add_theme_color_override("font_color", Color(0.32, 0.95, 0.72))
        game_over_note.text = "BOSS NEUTRALISÉ // SECTEUR SÉCURISÉ" if DZLocale.language == "fr" else "BOSS NEUTRALIZED // SECTOR SECURED"
    if scrap > 0:
        if won:
            game_over_note.text = "+%d SCRAP" % scrap
        else:
            game_over_note.text = "+%d SCRAP // REDEPLOY WHEN READY" % scrap
    if new_best and not best_record.is_empty():
        game_over_note.add_theme_font_size_override("font_size", 15)
        game_over_note.modulate = Color(1.0, 0.86, 0.42, 1.0)
        var record_seconds := maxi(0, int(round(float(best_record.get("time_sec", 0.0)))))
        var qualifier := "CLEAR" if bool(best_record.get("won", false)) else "RUN"
        var record_text := "NEW BEST  //  %s %02d:%02d  ·  %d KILLS" % [
            qualifier, record_seconds / 60, record_seconds % 60,
            int(best_record.get("kills", 0))
        ]
        if scrap > 0:
            game_over_note.text = "%s  ·  +%d SCRAP" % [record_text, scrap]
        else:
            game_over_note.text = record_text
    if not unlock_title.is_empty() and game_over_unlock != null:
        if unlock_title.begins_with("CAMPAIGN COMPLETE"):
            game_over_unlock.text = unlock_title
            game_over_unlock.modulate = Color(0.46, 1.0, 0.78, 1.0)
        else:
            game_over_unlock.text = "NEXT SECTOR UNLOCKED  //  %s" % unlock_title
            game_over_unlock.modulate = Color(0.46, 0.92, 1.0, 1.0)
        game_over_unlock.visible = true
    if won and not rank.is_empty():
        game_over_summary.text += "   •   RANK %s" % rank
    if not threat_title.is_empty() and threat_title != "STANDARD":
        game_over_summary.text += "   •   THREAT %s" % threat_title
    if not extra_unlock_line.is_empty() and game_over_unlock != null:
        if game_over_unlock.visible:
            game_over_unlock.text += "\n" + extra_unlock_line
        else:
            game_over_unlock.text = extra_unlock_line
            game_over_unlock.modulate = Color(1.0, 0.72, 0.28, 1.0)
            game_over_unlock.visible = true
    if next_sector_button != null:
        next_sector_button.visible = won and not unlock_title.is_empty() and not unlock_title.begins_with("CAMPAIGN COMPLETE")

func set_wave_phase(phase_text: String) -> void:
    if wave_phase_label == null or phase_text == current_wave_phase_text:
        return
    var first := current_wave_phase_text.is_empty()
    current_wave_phase_text = phase_text
    wave_phase_label.text = phase_text
    if not first:
        if wave_phase_tween != null and wave_phase_tween.is_valid():
            wave_phase_tween.kill()
        wave_phase_label.modulate = Color(1.0, 1.0, 1.0, 0.45)
        wave_phase_tween = wave_phase_label.create_tween()
        wave_phase_tween.set_pause_mode(Tween.TWEEN_PAUSE_PROCESS)
        wave_phase_tween.tween_property(wave_phase_label, "modulate:a", 1.0, 0.32).set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_OUT)

func apply_stage_accent(accent: Color) -> void:
    if wave_phase_label != null:
        wave_phase_label.add_theme_color_override("font_color", accent.lerp(Color(1.0, 1.0, 1.0), 0.30))
    if vital_style_ref != null:
        vital_style_ref.border_color = Color(accent.r * 0.62, accent.g * 0.66, accent.b * 0.74, 0.70)
    if wave_style_ref != null:
        wave_style_ref.border_color = Color(accent.r, accent.g, accent.b, 0.52)
    if pause_normal_ref != null:
        pause_normal_ref.border_color = Color(accent.r, accent.g, accent.b, 0.48)
    if pause_hover_ref != null:
        pause_hover_ref.border_color = Color(accent.r, accent.g, accent.b, 0.85)
    if xp_bg_style_ref != null:
        xp_bg_style_ref.border_color = Color(accent.r, accent.g, accent.b, 0.62)

func _safe_top_px() -> float:
    var screen := DisplayServer.screen_get_size()
    if screen.y <= 0:
        return 0.0
    var safe := DisplayServer.get_display_safe_area()
    if safe.size.y <= 0:
        return 0.0
    return maxf(0.0, float(safe.position.y) / float(screen.y) * 1280.0)

func _safe_bottom_px() -> float:
    var screen := DisplayServer.screen_get_size()
    if screen.y <= 0:
        return 0.0
    var safe := DisplayServer.get_display_safe_area()
    if safe.size.y <= 0:
        return 0.0
    return maxf(0.0, float(screen.y - safe.position.y - safe.size.y) / float(screen.y) * 1280.0)

func _build() -> void:
    var safe_top := 16.0 + _safe_top_px()
    var safe_bottom := 22.0 + _safe_bottom_px()
    var root := Control.new()
    root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    add_child(root)

    impact_flash = ColorRect.new()
    impact_flash.name = "ImpactFlash"
    impact_flash.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    impact_flash.color = Color(1.0, 1.0, 1.0, 0.0)
    impact_flash.mouse_filter = Control.MOUSE_FILTER_IGNORE
    impact_flash.visible = false
    root.add_child(impact_flash)

    damage_vignette = ColorRect.new()
    damage_vignette.name = "DamageVignette"
    damage_vignette.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    damage_vignette.color = Color(0.58, 0.015, 0.0, 0.30)
    damage_vignette.mouse_filter = Control.MOUSE_FILTER_IGNORE
    damage_vignette.visible = false
    root.add_child(damage_vignette)

    damage_direction_arc = DZDamageDirectionArc.new()
    damage_direction_arc.name = "DamageDirectionArc"
    damage_direction_arc.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    root.add_child(damage_direction_arc)

    touch_stick_root = Control.new()
    touch_stick_root.name = "TouchStick"
    touch_stick_root.size = Vector2(112.0, 112.0)
    touch_stick_root.mouse_filter = Control.MOUSE_FILTER_IGNORE
    touch_stick_root.visible = false
    root.add_child(touch_stick_root)

    var stick_base := Panel.new()
    stick_base.name = "TouchStickBase"
    stick_base.position = Vector2.ZERO
    stick_base.size = touch_stick_root.size
    stick_base.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var stick_base_style := StyleBoxFlat.new()
    stick_base_style.bg_color = Color(0.015, 0.035, 0.045, 0.34)
    stick_base_style.border_color = Color(0.18, 0.78, 1.0, 0.52)
    stick_base_style.set_border_width_all(2)
    stick_base_style.corner_radius_top_left = 56
    stick_base_style.corner_radius_top_right = 56
    stick_base_style.corner_radius_bottom_left = 56
    stick_base_style.corner_radius_bottom_right = 56
    stick_base.add_theme_stylebox_override("panel", stick_base_style)
    touch_stick_root.add_child(stick_base)

    touch_stick_knob = Panel.new()
    touch_stick_knob.name = "TouchStickKnob"
    touch_stick_knob.size = Vector2(42.0, 42.0)
    touch_stick_knob.position = (touch_stick_root.size - touch_stick_knob.size) * 0.5
    touch_stick_knob.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var stick_knob_style := StyleBoxFlat.new()
    stick_knob_style.bg_color = Color(0.10, 0.62, 0.88, 0.74)
    stick_knob_style.border_color = Color(0.54, 0.92, 1.0, 0.88)
    stick_knob_style.set_border_width_all(2)
    stick_knob_style.corner_radius_top_left = 21
    stick_knob_style.corner_radius_top_right = 21
    stick_knob_style.corner_radius_bottom_left = 21
    stick_knob_style.corner_radius_bottom_right = 21
    touch_stick_knob.add_theme_stylebox_override("panel", stick_knob_style)
    touch_stick_root.add_child(touch_stick_knob)

    onboarding_panel = PanelContainer.new()
    onboarding_panel.name = "OnboardingHint"
    onboarding_panel.set_anchors_preset(Control.PRESET_CENTER_BOTTOM)
    onboarding_panel.position = Vector2(-332.0, -190.0)
    onboarding_panel.size = Vector2(664.0, 54.0)
    onboarding_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    onboarding_panel.visible = false
    root.add_child(onboarding_panel)

    var onboarding_style := StyleBoxFlat.new()
    onboarding_style.bg_color = Color(0.008, 0.022, 0.030, 0.92)
    onboarding_style.border_color = Color(0.12, 0.70, 0.90, 0.74)
    onboarding_style.set_border_width_all(1)
    onboarding_style.border_width_left = 4
    onboarding_style.corner_radius_top_left = 7
    onboarding_style.corner_radius_top_right = 7
    onboarding_style.corner_radius_bottom_left = 7
    onboarding_style.corner_radius_bottom_right = 7
    onboarding_style.content_margin_left = 16.0
    onboarding_style.content_margin_right = 16.0
    onboarding_panel.add_theme_stylebox_override("panel", onboarding_style)

    onboarding_label = Label.new()
    onboarding_label.name = "OnboardingLabel"
    onboarding_label.text = "GLISSER POUR BOUGER  •  TIR AUTO  •  BOUTONS DASH / PULSE" if DZLocale.language == "fr" else "DRAG TO MOVE  •  AUTO-FIRE  •  DASH / PULSE BUTTONS"
    onboarding_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    onboarding_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    onboarding_label.add_theme_font_size_override("font_size", 13)
    onboarding_label.add_theme_color_override("font_color", Color(0.78, 0.93, 0.98))
    onboarding_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    onboarding_panel.add_child(onboarding_label)

    var vital_panel := PanelContainer.new()
    vital_panel.name = "VitalPanel"
    vital_panel.position = Vector2(16.0, safe_top)
    vital_panel.size = Vector2(360, 86)
    vital_panel.custom_minimum_size = Vector2(340, 82)
    vital_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(vital_panel)

    var vital_style := StyleBoxFlat.new()
    vital_style.bg_color = Color(0.010, 0.020, 0.028, 0.94)
    vital_style.border_color = Color(0.12, 0.52, 0.72, 0.62)
    vital_style.set_border_width_all(1)
    vital_style.border_width_left = 3
    vital_style.corner_radius_top_left = 6
    vital_style.corner_radius_top_right = 6
    vital_style.corner_radius_bottom_left = 6
    vital_style.corner_radius_bottom_right = 6
    vital_style.content_margin_left = 12.0
    vital_style.content_margin_right = 11.0
    vital_style.content_margin_top = 4.0
    vital_style.content_margin_bottom = 4.0
    vital_style_ref = vital_style
    vital_panel.add_theme_stylebox_override("panel", vital_style)

    var vital_stack := VBoxContainer.new()
    vital_stack.name = "VitalStack"
    vital_stack.add_theme_constant_override("separation", 2)
    vital_panel.add_child(vital_stack)

    var header_row := HBoxContainer.new()
    header_row.name = "CombatHeader"
    vital_stack.add_child(header_row)

    var combat_link := Label.new()
    combat_link.name = "CombatLinkLabel"
    combat_link.text = DZLocale.t("SURVIVOR // COMBAT LINK")
    combat_link.add_theme_font_size_override("font_size", 13)
    combat_link.modulate = Color(0.68, 0.93, 1.0)
    header_row.add_child(combat_link)

    var header_spacer := Control.new()
    header_spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
    header_row.add_child(header_spacer)

    var signal_label := Label.new()
    signal_label.name = "SignalLabel"
    signal_label.text = DZLocale.t("ONLINE")
    signal_label.add_theme_font_size_override("font_size", 12)
    signal_label.modulate = Color(0.70, 1.0, 0.82)
    header_row.add_child(signal_label)

    var vital_accent := ColorRect.new()
    vital_accent.name = "VitalAccent"
    vital_accent.color = Color(0.10, 0.58, 0.80, 0.90)
    vital_accent.custom_minimum_size = Vector2(74, 2)
    vital_accent.mouse_filter = Control.MOUSE_FILTER_IGNORE
    vital_stack.add_child(vital_accent)

    hp_bar = ProgressBar.new()
    hp_bar.name = "HealthBar"
    hp_bar.custom_minimum_size = Vector2(320, 20)
    hp_bar.show_percentage = false
    var hp_bg := StyleBoxFlat.new()
    hp_bg.bg_color = Color(0.06, 0.075, 0.085, 0.94)
    hp_bg.corner_radius_top_left = 3
    hp_bg.corner_radius_top_right = 3
    hp_bg.corner_radius_bottom_left = 3
    hp_bg.corner_radius_bottom_right = 3
    var hp_fill := StyleBoxFlat.new()
    hp_fill.bg_color = Color(0.16, 0.72, 0.88, 0.98)
    hp_fill.corner_radius_top_left = 3
    hp_fill.corner_radius_top_right = 3
    hp_fill.corner_radius_bottom_left = 3
    hp_fill.corner_radius_bottom_right = 3
    hp_fill_style_ref = hp_fill
    hp_bar.add_theme_stylebox_override("background", hp_bg)
    hp_bar.add_theme_stylebox_override("fill", hp_fill)
    vital_stack.add_child(hp_bar)
    health_bar = hp_bar

    var hp_pill := Panel.new()
    hp_pill.name = "HealthValueBacking"
    hp_pill.set_anchors_preset(Control.PRESET_CENTER)
    hp_pill.offset_left = -68.0
    hp_pill.offset_right = 68.0
    hp_pill.offset_top = -9.0
    hp_pill.offset_bottom = 9.0
    hp_pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var hp_pill_style := StyleBoxFlat.new()
    hp_pill_style.bg_color = Color(0.0, 0.012, 0.020, 0.80)
    hp_pill_style.corner_radius_top_left = 4
    hp_pill_style.corner_radius_top_right = 4
    hp_pill_style.corner_radius_bottom_left = 4
    hp_pill_style.corner_radius_bottom_right = 4
    hp_pill.add_theme_stylebox_override("panel", hp_pill_style)
    hp_bar.add_child(hp_pill)

    health_value_label = Label.new()
    health_value_label.name = "HealthValueLabel"
    health_value_label.text = "HP 100 / 100"
    health_value_label.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    health_value_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    health_value_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    health_value_label.add_theme_font_size_override("font_size", 14)
    health_value_label.add_theme_color_override("font_color", Color(1.0, 1.0, 1.0))
    health_value_label.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.96))
    health_value_label.add_theme_constant_override("outline_size", 2)
    health_value_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.90))
    health_value_label.add_theme_constant_override("shadow_offset_x", 1)
    health_value_label.add_theme_constant_override("shadow_offset_y", 1)
    health_value_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    hp_bar.add_child(health_value_label)

    xp_bar = ProgressBar.new()
    xp_bar.name = "XpBar"
    xp_bar.custom_minimum_size = Vector2(320, 12)
    xp_bar.show_percentage = false
    var xp_bg := StyleBoxFlat.new()
    xp_bg.bg_color = Color(0.045, 0.055, 0.065, 0.90)
    xp_bg.border_color = Color(0.18, 0.82, 1.0, 0.50)
    xp_bg.border_width_left = 1
    xp_bg.border_width_top = 1
    xp_bg.border_width_right = 1
    xp_bg.border_width_bottom = 1
    xp_bg.corner_radius_top_left = 2
    xp_bg.corner_radius_top_right = 2
    xp_bg.corner_radius_bottom_left = 2
    xp_bg.corner_radius_bottom_right = 2
    xp_bg_style_ref = xp_bg
    var xp_fill := StyleBoxFlat.new()
    xp_fill.bg_color = Color(0.52, 0.36, 0.92, 0.96)
    xp_fill.corner_radius_top_left = 2
    xp_fill.corner_radius_top_right = 2
    xp_fill.corner_radius_bottom_left = 2
    xp_fill.corner_radius_bottom_right = 2
    xp_bar.add_theme_stylebox_override("background", xp_bg)
    xp_bar.add_theme_stylebox_override("fill", xp_fill)
    vital_stack.add_child(xp_bar)

    status_label = Label.new()
    status_label.name = "CombatStatus"
    status_label.text = "LV 1   KILLS 0"
    status_label.add_theme_font_size_override("font_size", 17)
    status_label.modulate = Color(0.94, 0.98, 1.0)
    vital_stack.add_child(status_label)

    wave_panel = PanelContainer.new()
    wave_panel.name = "WavePanel"
    wave_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    wave_panel.position = Vector2(-170.0, 108.0 + safe_top)
    wave_panel.size = Vector2(340, 58)
    wave_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(wave_panel)
    var wave_style := StyleBoxFlat.new()
    wave_style.bg_color = Color(0.010, 0.020, 0.028, 0.76)
    wave_style.border_color = Color(0.16, 0.56, 0.72, 0.46)
    wave_style.border_width_bottom = 2
    wave_style.corner_radius_bottom_left = 7
    wave_style.corner_radius_bottom_right = 7
    wave_style.content_margin_top = 3.0
    wave_style.content_margin_bottom = 4.0
    wave_style.content_margin_left = 8.0
    wave_style.content_margin_right = 8.0
    wave_style_ref = wave_style
    wave_panel.add_theme_stylebox_override("panel", wave_style)

    var wave_stack := VBoxContainer.new()
    wave_stack.name = "WaveStack"
    wave_stack.add_theme_constant_override("separation", 0)
    wave_panel.add_child(wave_stack)

    wave_label = Label.new()
    wave_label.name = "WaveLabel"
    wave_label.text = "QUARANTINE YARD"
    wave_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    wave_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    wave_label.add_theme_font_size_override("font_size", 21)
    wave_label.modulate = Color(0.90, 0.95, 0.98)
    wave_stack.add_child(wave_label)

    wave_phase_label = Label.new()
    wave_phase_label.name = "WavePhaseLabel"
    wave_phase_label.text = "THREAT PHASE 01 // BREACH"
    wave_phase_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    wave_phase_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    wave_phase_label.add_theme_font_size_override("font_size", 12)
    wave_phase_label.add_theme_color_override("font_color", Color(0.72, 0.94, 1.0))
    wave_phase_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    wave_stack.add_child(wave_phase_label)

    kill_chain_label = Label.new()
    kill_chain_label.name = "KillChainLabel"
    kill_chain_label.set_anchors_preset(Control.PRESET_CENTER_TOP)
    kill_chain_label.position = Vector2(-160.0, 174.0 + safe_top)
    kill_chain_label.size = Vector2(320.0, 30.0)
    kill_chain_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    kill_chain_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    kill_chain_label.add_theme_font_size_override("font_size", 20)
    kill_chain_label.add_theme_color_override("font_color", Color(1.0, 0.78, 0.30))
    kill_chain_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.88))
    kill_chain_label.add_theme_constant_override("shadow_offset_x", 2)
    kill_chain_label.add_theme_constant_override("shadow_offset_y", 2)
    kill_chain_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    kill_chain_label.visible = false
    root.add_child(kill_chain_label)

    pickup_toast_label = Label.new()
    pickup_toast_label.name = "PickupToast"
    pickup_toast_label.position = Vector2(18.0, safe_top + 92.0)
    pickup_toast_label.size = Vector2(168.0, 24.0)
    pickup_toast_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
    pickup_toast_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    pickup_toast_label.add_theme_font_size_override("font_size", 15)
    pickup_toast_label.add_theme_color_override("font_color", Color(0.46, 1.0, 0.72))
    pickup_toast_label.add_theme_color_override("font_shadow_color", Color(0.0, 0.0, 0.0, 0.88))
    pickup_toast_label.add_theme_constant_override("shadow_offset_x", 1)
    pickup_toast_label.add_theme_constant_override("shadow_offset_y", 1)
    pickup_toast_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
    pickup_toast_label.visible = false
    root.add_child(pickup_toast_label)

    evolution_toast_panel = PanelContainer.new()
    evolution_toast_panel.name = "EvolutionToast"
    evolution_toast_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    evolution_toast_panel.position = Vector2(-280.0, 236.0 + safe_top)
    evolution_toast_panel.size = Vector2(560.0, 64.0)
    evolution_toast_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    evolution_toast_panel.visible = false
    var evolution_style := StyleBoxFlat.new()
    evolution_style.bg_color = Color(0.035, 0.028, 0.014, 0.96)
    evolution_style.border_color = Color(1.0, 0.78, 0.28, 0.95)
    evolution_style.set_border_width_all(2)
    evolution_style.corner_radius_top_left = 8
    evolution_style.corner_radius_top_right = 8
    evolution_style.corner_radius_bottom_left = 8
    evolution_style.corner_radius_bottom_right = 8
    evolution_style.content_margin_left = 16.0
    evolution_style.content_margin_right = 16.0
    evolution_style.content_margin_top = 8.0
    evolution_style.content_margin_bottom = 8.0
    evolution_toast_panel.add_theme_stylebox_override("panel", evolution_style)
    root.add_child(evolution_toast_panel)
    var evolution_box := VBoxContainer.new()
    evolution_box.alignment = BoxContainer.ALIGNMENT_CENTER
    evolution_box.add_theme_constant_override("separation", 2)
    evolution_toast_panel.add_child(evolution_box)
    evolution_toast_title = Label.new()
    evolution_toast_title.name = "EvolutionToastTitle"
    evolution_toast_title.text = "EVOLUTION ONLINE"
    evolution_toast_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    evolution_toast_title.add_theme_font_size_override("font_size", 20)
    evolution_toast_title.add_theme_color_override("font_color", Color(1.0, 0.90, 0.52))
    evolution_toast_title.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.85))
    evolution_toast_title.add_theme_constant_override("outline_size", 2)
    evolution_box.add_child(evolution_toast_title)
    evolution_toast_detail = Label.new()
    evolution_toast_detail.name = "EvolutionToastDetail"
    evolution_toast_detail.text = ""
    evolution_toast_detail.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    evolution_toast_detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    evolution_toast_detail.add_theme_font_size_override("font_size", 13)
    evolution_toast_detail.add_theme_color_override("font_color", Color(0.95, 0.92, 0.80))
    evolution_toast_detail.add_theme_color_override("font_outline_color", Color(0.0, 0.0, 0.0, 0.80))
    evolution_toast_detail.add_theme_constant_override("outline_size", 1)
    evolution_box.add_child(evolution_toast_detail)

    pause_button = Button.new()
    pause_button.name = "PauseButton"
    pause_button.text = "Ⅱ"
    pause_button.set_anchors_preset(Control.PRESET_TOP_RIGHT)
    pause_button.position = Vector2(-62.0, safe_top)
    pause_button.size = Vector2(46, 46)
    pause_button.add_theme_font_size_override("font_size", 18)
    var pause_normal := StyleBoxFlat.new()
    pause_normal.bg_color = Color(0.010, 0.020, 0.028, 0.90)
    pause_normal.border_color = Color(0.16, 0.56, 0.72, 0.46)
    pause_normal.set_border_width_all(1)
    pause_normal.corner_radius_top_left = 6
    pause_normal.corner_radius_top_right = 6
    pause_normal.corner_radius_bottom_left = 6
    pause_normal.corner_radius_bottom_right = 6
    var pause_hover := pause_normal.duplicate()
    pause_hover.bg_color = Color(0.025, 0.075, 0.10, 0.96)
    pause_hover.border_color = Color(0.24, 0.78, 1.0, 0.78)
    pause_normal_ref = pause_normal
    pause_hover_ref = pause_hover as StyleBoxFlat
    pause_button.add_theme_stylebox_override("normal", pause_normal)
    pause_button.add_theme_stylebox_override("hover", pause_hover)
    pause_button.add_theme_stylebox_override("pressed", pause_hover)
    pause_button.add_theme_color_override("font_color", Color(0.78, 0.90, 0.96))
    pause_button.pressed.connect(func() -> void: pause_requested.emit())
    add_child(pause_button)

    var action_row := HBoxContainer.new()
    action_row.name = "ActionButtons"
    action_row.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
    action_row.offset_left = -274.0
    action_row.offset_top = -(82.0 + safe_bottom)
    action_row.offset_right = -16.0
    action_row.offset_bottom = -(24.0 + safe_bottom)
    action_row.add_theme_constant_override("separation", 8)
    action_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(action_row)

    dash_button = Button.new()
    dash_button.name = "DashButton"
    dash_button.text = "⟫ DASH"
    dash_button.tooltip_text = DZLocale.t("DASH")
    dash_button.custom_minimum_size = Vector2(92, 58)
    dash_button.focus_mode = Control.FOCUS_NONE
    dash_button.add_theme_font_size_override("font_size", 13)
    var dash_style := StyleBoxFlat.new()
    dash_style.bg_color = Color(0.012, 0.030, 0.040, 0.94)
    dash_style.border_color = Color(0.36, 0.62, 0.74, 0.78)
    dash_style.set_border_width_all(1)
    dash_style.border_width_bottom = 2
    dash_style.corner_radius_top_left = 7
    dash_style.corner_radius_top_right = 7
    dash_style.corner_radius_bottom_left = 7
    dash_style.corner_radius_bottom_right = 7
    dash_style.content_margin_left = 6.0
    dash_style.content_margin_right = 6.0
    dash_style.content_margin_top = 3.0
    dash_style.content_margin_bottom = 8.0
    var dash_hover := dash_style.duplicate() as StyleBoxFlat
    dash_hover.bg_color = Color(0.030, 0.080, 0.105, 0.98)
    dash_hover.border_color = Color(0.46, 0.84, 0.96, 0.96)
    dash_button.add_theme_stylebox_override("normal", dash_style)
    dash_button.add_theme_stylebox_override("hover", dash_hover)
    dash_button.add_theme_stylebox_override("pressed", dash_hover)
    dash_button.add_theme_color_override("font_color", Color(0.86, 0.96, 1.0))
    dash_button.add_theme_color_override("font_hover_color", Color(0.96, 1.0, 1.0))
    dash_button.add_theme_color_override("font_pressed_color", Color(0.72, 0.90, 0.98))
    dash_button.pressed.connect(func() -> void: dash_requested.emit())
    action_row.add_child(dash_button)

    dash_cooldown_bar = ProgressBar.new()
    dash_cooldown_bar.name = "DashCooldownBar"
    dash_cooldown_bar.min_value = 0.0
    dash_cooldown_bar.max_value = 1.0
    dash_cooldown_bar.value = 1.0
    dash_cooldown_bar.show_percentage = false
    dash_cooldown_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    dash_cooldown_bar.add_theme_stylebox_override("background", StyleBoxFlat.new())
    var dash_fill := StyleBoxFlat.new()
    dash_fill.bg_color = Color(0.58, 0.86, 0.96, 0.95)
    dash_fill.corner_radius_top_left = 2
    dash_fill.corner_radius_top_right = 2
    dash_fill.corner_radius_bottom_left = 2
    dash_fill.corner_radius_bottom_right = 2
    dash_cooldown_bar.add_theme_stylebox_override("fill", dash_fill)
    dash_cooldown_bar.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
    dash_cooldown_bar.offset_left = 8.0
    dash_cooldown_bar.offset_right = -8.0
    dash_cooldown_bar.offset_top = -11.0
    dash_cooldown_bar.offset_bottom = -7.0
    dash_button.add_child(dash_cooldown_bar)

    pulse_button = Button.new()
    pulse_button.name = "PulseButton"
    pulse_button.text = "◈ PULSE // READY"
    pulse_button.tooltip_text = DZLocale.t("PULSE")
    pulse_button.custom_minimum_size = Vector2(158, 58)
    pulse_button.focus_mode = Control.FOCUS_NONE
    pulse_button.add_theme_font_size_override("font_size", 13)
    var pulse_style := StyleBoxFlat.new()
    pulse_style.bg_color = Color(0.012, 0.040, 0.056, 0.96)
    pulse_style.border_color = Color(0.24, 0.86, 1.0, 0.86)
    pulse_style.set_border_width_all(1)
    pulse_style.border_width_bottom = 2
    pulse_style.corner_radius_top_left = 7
    pulse_style.corner_radius_top_right = 7
    pulse_style.corner_radius_bottom_left = 7
    pulse_style.corner_radius_bottom_right = 7
    pulse_style.content_margin_left = 8.0
    pulse_style.content_margin_right = 8.0
    pulse_style.content_margin_top = 3.0
    pulse_style.content_margin_bottom = 8.0
    var pulse_hover := pulse_style.duplicate() as StyleBoxFlat
    pulse_hover.bg_color = Color(0.030, 0.095, 0.130, 0.98)
    pulse_hover.border_color = Color(0.42, 0.96, 1.0, 0.96)
    pulse_button.add_theme_stylebox_override("normal", pulse_style)
    pulse_button.add_theme_stylebox_override("hover", pulse_hover)
    pulse_button.add_theme_stylebox_override("pressed", pulse_hover)
    pulse_button.add_theme_color_override("font_color", Color(0.88, 0.99, 1.0))
    pulse_button.add_theme_color_override("font_hover_color", Color(0.96, 1.0, 1.0))
    pulse_button.add_theme_color_override("font_pressed_color", Color(0.72, 0.92, 0.98))
    pulse_button.pressed.connect(func() -> void: pulse_requested.emit())
    action_row.add_child(pulse_button)

    pulse_cooldown_bar = ProgressBar.new()
    pulse_cooldown_bar.name = "PulseCooldownBar"
    pulse_cooldown_bar.min_value = 0.0
    pulse_cooldown_bar.max_value = 1.0
    pulse_cooldown_bar.value = 1.0
    pulse_cooldown_bar.show_percentage = false
    pulse_cooldown_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    pulse_cooldown_bar.add_theme_stylebox_override("background", StyleBoxFlat.new())
    var pulse_fill := StyleBoxFlat.new()
    pulse_fill.bg_color = Color(0.62, 0.97, 1.0, 0.95)
    pulse_fill.corner_radius_top_left = 2
    pulse_fill.corner_radius_top_right = 2
    pulse_fill.corner_radius_bottom_left = 2
    pulse_fill.corner_radius_bottom_right = 2
    pulse_cooldown_bar.add_theme_stylebox_override("fill", pulse_fill)
    pulse_cooldown_bar.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
    pulse_cooldown_bar.offset_left = 10.0
    pulse_cooldown_bar.offset_right = -10.0
    pulse_cooldown_bar.offset_top = -11.0
    pulse_cooldown_bar.offset_bottom = -7.0
    pulse_button.add_child(pulse_cooldown_bar)

    pause_panel = PanelContainer.new()
    pause_panel.name = "PausePanel"
    pause_panel.set_anchors_preset(Control.PRESET_CENTER)
    pause_panel.position = Vector2(-320.0, -310.0)
    pause_panel.size = Vector2(640.0, 620.0)
    pause_panel.visible = false
    add_child(pause_panel)

    var pause_box := VBoxContainer.new()
    pause_box.alignment = BoxContainer.ALIGNMENT_CENTER
    pause_box.add_theme_constant_override("separation", 14)
    pause_panel.add_child(pause_box)

    var pause_title := Label.new()
    pause_title.text = DZLocale.t("SYSTEM PAUSED")
    pause_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    pause_title.add_theme_font_size_override("font_size", 30)
    pause_title.modulate = Color(0.72, 0.92, 1.0)
    pause_box.add_child(pause_title)

    pause_build_label = Label.new()
    pause_build_label.name = "PauseBuildLabel"
    pause_build_label.text = "BUILD // NO UPGRADES YET"
    pause_build_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    pause_build_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
    pause_build_label.custom_minimum_size = Vector2(600, 42)
    pause_build_label.add_theme_font_size_override("font_size", 14)
    pause_build_label.add_theme_color_override("font_color", Color(0.58, 0.80, 0.90))
    pause_box.add_child(pause_build_label)

    var settings_columns := HBoxContainer.new()
    settings_columns.name = "SettingsColumns"
    settings_columns.alignment = BoxContainer.ALIGNMENT_CENTER
    settings_columns.add_theme_constant_override("separation", 16)
    pause_box.add_child(settings_columns)

    var audio_column := VBoxContainer.new()
    audio_column.name = "AudioColumn"
    audio_column.custom_minimum_size = Vector2(280, 0)
    audio_column.add_theme_constant_override("separation", 8)
    settings_columns.add_child(audio_column)

    var master_label := Label.new()
    master_label.text = DZLocale.t("MASTER VOLUME")
    master_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(master_label)
    master_volume = HSlider.new()
    master_volume.name = "MasterVolume"
    master_volume.min_value = 0.0
    master_volume.max_value = 1.0
    master_volume.step = 0.05
    master_volume.value = 0.85
    master_volume.custom_minimum_size = Vector2(260, 48)
    master_volume.value_changed.connect(func(value: float) -> void: master_volume_changed.emit(value))
    audio_column.add_child(master_volume)

    var sfx_label := Label.new()
    sfx_label.text = DZLocale.t("SFX VOLUME")
    sfx_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(sfx_label)
    sfx_volume = HSlider.new()
    sfx_volume.name = "SfxVolume"
    sfx_volume.min_value = 0.0
    sfx_volume.max_value = 1.0
    sfx_volume.step = 0.05
    sfx_volume.value = 0.90
    sfx_volume.custom_minimum_size = Vector2(260, 48)
    sfx_volume.value_changed.connect(func(value: float) -> void: sfx_volume_changed.emit(value))
    audio_column.add_child(sfx_volume)

    var music_label := Label.new()
    music_label.text = DZLocale.t("MUSIC VOLUME")
    music_label.add_theme_font_size_override("font_size", 16)
    audio_column.add_child(music_label)
    music_volume = HSlider.new()
    music_volume.name = "MusicVolume"
    music_volume.min_value = 0.0
    music_volume.max_value = 1.0
    music_volume.step = 0.05
    music_volume.value = 0.62
    music_volume.custom_minimum_size = Vector2(260, 48)
    music_volume.value_changed.connect(func(value: float) -> void: music_volume_changed.emit(value))
    audio_column.add_child(music_volume)

    var comfort_column := VBoxContainer.new()
    comfort_column.name = "ComfortColumn"
    comfort_column.custom_minimum_size = Vector2(280, 0)
    comfort_column.add_theme_constant_override("separation", 12)
    settings_columns.add_child(comfort_column)

    var comfort_label := Label.new()
    comfort_label.text = DZLocale.t("COMFORT")
    comfort_label.add_theme_font_size_override("font_size", 16)
    comfort_label.modulate = Color(0.68, 0.86, 0.94)
    comfort_column.add_child(comfort_label)

    haptics_toggle = CheckButton.new()
    haptics_toggle.name = "HapticsToggle"
    haptics_toggle.text = DZLocale.t("HAPTICS")
    haptics_toggle.button_pressed = true
    haptics_toggle.custom_minimum_size = Vector2(260, 48)
    haptics_toggle.add_theme_font_size_override("font_size", 16)
    haptics_toggle.toggled.connect(func(enabled: bool) -> void: haptics_changed.emit(enabled))
    comfort_column.add_child(haptics_toggle)

    reduced_flashes_toggle = CheckButton.new()
    reduced_flashes_toggle.name = "ReducedFlashesToggle"
    reduced_flashes_toggle.text = DZLocale.t("REDUCED FLASHES")
    reduced_flashes_toggle.button_pressed = false
    reduced_flashes_toggle.custom_minimum_size = Vector2(260, 48)
    reduced_flashes_toggle.add_theme_font_size_override("font_size", 16)
    reduced_flashes_toggle.toggled.connect(func(enabled: bool) -> void:
        reduced_flashes = enabled
        reduced_flashes_changed.emit(enabled)
    )
    comfort_column.add_child(reduced_flashes_toggle)

    camera_shake_toggle = CheckButton.new()
    camera_shake_toggle.name = "CameraShakeToggle"
    camera_shake_toggle.text = DZLocale.t("CAMERA SHAKE")
    camera_shake_toggle.button_pressed = true
    camera_shake_toggle.custom_minimum_size = Vector2(260, 48)
    camera_shake_toggle.add_theme_font_size_override("font_size", 16)
    camera_shake_toggle.toggled.connect(func(enabled: bool) -> void: camera_shake_changed.emit(enabled))
    comfort_column.add_child(camera_shake_toggle)

    hit_stop_toggle = CheckButton.new()
    hit_stop_toggle.name = "HitStopToggle"
    hit_stop_toggle.text = DZLocale.t("HIT STOP")
    hit_stop_toggle.button_pressed = true
    hit_stop_toggle.custom_minimum_size = Vector2(260, 48)
    hit_stop_toggle.add_theme_font_size_override("font_size", 16)
    hit_stop_toggle.toggled.connect(func(enabled: bool) -> void: hit_stop_changed.emit(enabled))
    comfort_column.add_child(hit_stop_toggle)

    var resume_button := Button.new()
    resume_button.name = "ResumeButton"
    resume_button.text = DZLocale.t("RESUME")
    resume_button.custom_minimum_size = Vector2(260, 58)
    resume_button.add_theme_font_size_override("font_size", 21)
    resume_button.pressed.connect(func() -> void: resume_requested.emit())
    pause_box.add_child(resume_button)

    pause_abandon_button = Button.new()
    pause_abandon_button.name = "AbandonRunButton"
    pause_abandon_button.text = DZLocale.t("ABANDON RUN")
    pause_abandon_button.custom_minimum_size = Vector2(220, 44)
    pause_abandon_button.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
    pause_abandon_button.add_theme_font_size_override("font_size", 14)
    var abandon_normal := StyleBoxFlat.new()
    abandon_normal.bg_color = Color(0.060, 0.022, 0.020, 0.98)
    abandon_normal.border_color = Color(1.0, 0.42, 0.28, 0.62)
    abandon_normal.set_border_width_all(1)
    abandon_normal.corner_radius_top_left = 8
    abandon_normal.corner_radius_top_right = 8
    abandon_normal.corner_radius_bottom_left = 8
    abandon_normal.corner_radius_bottom_right = 8
    var abandon_hover := abandon_normal.duplicate() as StyleBoxFlat
    abandon_hover.bg_color = Color(0.115, 0.040, 0.032, 1.0)
    abandon_hover.border_color = Color(1.0, 0.58, 0.40, 0.95)
    pause_abandon_button.add_theme_stylebox_override("normal", abandon_normal)
    pause_abandon_button.add_theme_stylebox_override("hover", abandon_hover)
    pause_abandon_button.add_theme_stylebox_override("pressed", abandon_hover)
    pause_abandon_button.add_theme_color_override("font_color", Color(1.0, 0.72, 0.58))
    pause_abandon_button.pressed.connect(_on_pause_abandon_pressed)
    pause_box.add_child(pause_abandon_button)
    var pause_style := StyleBoxFlat.new()
    pause_style.bg_color = Color(0.018, 0.028, 0.038, 0.98)
    pause_style.border_color = Color(0.20, 0.78, 1.0, 0.72)
    pause_style.set_border_width_all(2)
    pause_style.corner_radius_top_left = 12
    pause_style.corner_radius_top_right = 12
    pause_style.corner_radius_bottom_left = 12
    pause_style.corner_radius_bottom_right = 12
    pause_panel.add_theme_stylebox_override("panel", pause_style)

    low_health_panel = PanelContainer.new()
    low_health_panel.name = "LowHealthPanel"
    low_health_panel.set_anchors_preset(Control.PRESET_CENTER_BOTTOM)
    low_health_panel.position = Vector2(-210.0, -286.0)
    low_health_panel.size = Vector2(420, 52)
    low_health_panel.visible = false
    low_health_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(low_health_panel)
    low_health_label = Label.new()
    low_health_label.name = "LowHealthLabel"
    low_health_label.text = "CRITICAL INTEGRITY"
    low_health_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    low_health_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    low_health_label.add_theme_font_size_override("font_size", 19)
    low_health_label.modulate = Color(1.0, 0.58, 0.44)
    low_health_panel.add_child(low_health_label)
    var low_health_style := StyleBoxFlat.new()
    low_health_style.bg_color = Color(0.16, 0.015, 0.01, 0.96)
    low_health_style.border_color = Color(1.0, 0.18, 0.08, 0.98)
    low_health_style.set_border_width_all(2)
    low_health_style.corner_radius_top_left = 8
    low_health_style.corner_radius_top_right = 8
    low_health_style.corner_radius_bottom_left = 8
    low_health_style.corner_radius_bottom_right = 8
    low_health_panel.add_theme_stylebox_override("panel", low_health_style)

    threat_panel = PanelContainer.new()
    threat_panel.name = "ThreatPanel"
    threat_panel.set_anchors_preset(Control.PRESET_CENTER_RIGHT)
    threat_panel.position = Vector2(-210, -34)
    threat_panel.size = Vector2(180, 68)
    threat_panel.visible = false
    threat_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
    root.add_child(threat_panel)
    threat_label = Label.new()
    threat_label.name = "ThreatLabel"
    threat_label.text = "→  ELITE  18m"
    threat_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    threat_label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    threat_label.add_theme_font_size_override("font_size", 18)
    threat_label.modulate = Color(1.0, 0.56, 0.22)
    threat_panel.add_child(threat_label)
    var threat_style := StyleBoxFlat.new()
    threat_style.bg_color = Color(0.06, 0.025, 0.01, 0.88)
    threat_style.border_color = Color(1.0, 0.42, 0.08, 0.86)
    threat_style.set_border_width_all(2)
    threat_style.corner_radius_top_left = 8
    threat_style.corner_radius_top_right = 8
    threat_style.corner_radius_bottom_left = 8
    threat_style.corner_radius_bottom_right = 8
    threat_panel.add_theme_stylebox_override("panel", threat_style)

    game_over_scrim = ColorRect.new()
    game_over_scrim.name = "GameOverScrim"
    game_over_scrim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
    game_over_scrim.color = Color(0.002, 0.006, 0.010, 0.62)
    game_over_scrim.mouse_filter = Control.MOUSE_FILTER_IGNORE
    game_over_scrim.visible = false
    root.add_child(game_over_scrim)

    game_over_panel = PanelContainer.new()
    game_over_panel.name = "GameOverPanel"
    game_over_panel.set_anchors_preset(Control.PRESET_CENTER)
    game_over_panel.position = Vector2(-310, -215)
    game_over_panel.size = Vector2(620, 430)
    game_over_panel.visible = false
    root.add_child(game_over_panel)

    var game_over_box := VBoxContainer.new()
    game_over_box.alignment = BoxContainer.ALIGNMENT_CENTER
    game_over_box.add_theme_constant_override("separation", 12)
    game_over_panel.add_child(game_over_box)

    var game_over_kicker := Label.new()
    game_over_kicker.name = "GameOverKicker"
    game_over_kicker.text = DZLocale.t("QUARANTINE LINK // OFFLINE")
    game_over_kicker.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_kicker.add_theme_font_size_override("font_size", 13)
    game_over_kicker.modulate = Color(0.42, 0.78, 0.90)
    game_over_box.add_child(game_over_kicker)

    game_over_title = Label.new()
    game_over_title.name = "GameOverTitle"
    game_over_title.text = "SIGNAL LOST"
    game_over_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_title.add_theme_font_size_override("font_size", 38)
    game_over_title.add_theme_color_override("font_color", Color(1.0, 0.31, 0.16))
    game_over_title.add_theme_color_override("font_outline_color", Color(0.10, 0.015, 0.008, 0.95))
    game_over_title.add_theme_constant_override("outline_size", 3)
    game_over_box.add_child(game_over_title)

    var game_over_break := ColorRect.new()
    game_over_break.name = "GameOverBreak"
    game_over_break.custom_minimum_size = Vector2(420, 3)
    game_over_break.color = Color(1.0, 0.22, 0.075, 0.92)
    game_over_break.mouse_filter = Control.MOUSE_FILTER_IGNORE
    game_over_box.add_child(game_over_break)

    game_over_summary = Label.new()
    game_over_summary.name = "GameOverSummary"
    game_over_summary.text = "LEVEL 1   •   KILLS 0   •   00:00"
    game_over_summary.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_summary.add_theme_font_size_override("font_size", 18)
    game_over_summary.modulate = Color(0.82, 0.90, 0.94)
    game_over_box.add_child(game_over_summary)

    game_over_note = Label.new()
    game_over_note.name = "GameOverNote"
    game_over_note.text = "COMBAT LOG SEALED // REDEPLOY WHEN READY"
    game_over_note.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_note.add_theme_font_size_override("font_size", 12)
    game_over_note.modulate = Color(0.44, 0.55, 0.62)
    game_over_box.add_child(game_over_note)

    game_over_unlock = Label.new()
    game_over_unlock.name = "GameOverUnlock"
    game_over_unlock.text = ""
    game_over_unlock.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    game_over_unlock.add_theme_font_size_override("font_size", 15)
    game_over_unlock.modulate = Color(0.46, 0.92, 1.0, 1.0)
    game_over_unlock.visible = false
    game_over_box.add_child(game_over_unlock)

    var restart_button := Button.new()
    restart_button.name = "RestartButton"
    restart_button.text = DZLocale.t("REDEPLOY")
    restart_button.custom_minimum_size = Vector2(300, 60)
    restart_button.add_theme_font_size_override("font_size", 21)
    var restart_normal := StyleBoxFlat.new()
    restart_normal.bg_color = Color(0.020, 0.085, 0.115, 0.98)
    restart_normal.border_color = Color(0.10, 0.72, 0.92, 0.90)
    restart_normal.set_border_width_all(2)
    restart_normal.corner_radius_top_left = 6
    restart_normal.corner_radius_top_right = 6
    restart_normal.corner_radius_bottom_left = 6
    restart_normal.corner_radius_bottom_right = 6
    var restart_hover := restart_normal.duplicate()
    restart_hover.bg_color = Color(0.035, 0.16, 0.20, 1.0)
    restart_hover.border_color = Color(0.28, 0.92, 1.0, 1.0)
    restart_button.add_theme_stylebox_override("normal", restart_normal)
    restart_button.add_theme_stylebox_override("hover", restart_hover)
    restart_button.add_theme_stylebox_override("pressed", restart_hover)
    restart_button.add_theme_color_override("font_color", Color(0.82, 0.96, 1.0))
    restart_button.pressed.connect(func() -> void: restart_requested.emit())
    game_over_box.add_child(restart_button)

    var camp_button := Button.new()
    camp_button.name = "CampButton"
    camp_button.text = DZLocale.t("RETURN TO CAMP")
    camp_button.custom_minimum_size = Vector2(300, 56)
    camp_button.add_theme_font_size_override("font_size", 21)
    var camp_normal := restart_normal.duplicate() as StyleBoxFlat
    camp_normal.bg_color = Color(0.050, 0.038, 0.020, 0.98)
    camp_normal.border_color = Color(1.0, 0.64, 0.20, 0.86)
    var camp_hover := restart_hover.duplicate() as StyleBoxFlat
    camp_hover.bg_color = Color(0.10, 0.075, 0.035, 1.0)
    camp_hover.border_color = Color(1.0, 0.82, 0.38, 1.0)
    camp_button.add_theme_stylebox_override("normal", camp_normal)
    camp_button.add_theme_stylebox_override("hover", camp_hover)
    camp_button.add_theme_stylebox_override("pressed", camp_hover)
    camp_button.add_theme_color_override("font_color", Color(1.0, 0.90, 0.72))
    camp_button.pressed.connect(func() -> void: camp_requested.emit())
    game_over_box.add_child(camp_button)

    next_sector_button = Button.new()
    next_sector_button.name = "NextSectorButton"
    next_sector_button.text = DZLocale.t("DEPLOY NEXT")
    next_sector_button.custom_minimum_size = Vector2(300, 56)
    next_sector_button.add_theme_font_size_override("font_size", 21)
    var next_normal := StyleBoxFlat.new()
    next_normal.bg_color = Color(0.020, 0.075, 0.055, 0.98)
    next_normal.border_color = Color(0.26, 0.95, 0.68, 0.92)
    next_normal.set_border_width_all(2)
    next_normal.corner_radius_top_left = 6
    next_normal.corner_radius_top_right = 6
    next_normal.corner_radius_bottom_left = 6
    next_normal.corner_radius_bottom_right = 6
    var next_hover := next_normal.duplicate() as StyleBoxFlat
    next_hover.bg_color = Color(0.035, 0.14, 0.10, 1.0)
    next_hover.border_color = Color(0.46, 1.0, 0.78, 1.0)
    next_sector_button.add_theme_stylebox_override("normal", next_normal)
    next_sector_button.add_theme_stylebox_override("hover", next_hover)
    next_sector_button.add_theme_stylebox_override("pressed", next_hover)
    next_sector_button.add_theme_color_override("font_color", Color(0.82, 1.0, 0.92))
    next_sector_button.pressed.connect(func() -> void: next_sector_requested.emit())
    next_sector_button.visible = false
    game_over_box.add_child(next_sector_button)

    var game_over_style := StyleBoxFlat.new()
    game_over_style.bg_color = Color(0.024, 0.038, 0.050, 0.985)
    game_over_style.border_color = Color(1.0, 0.28, 0.10, 0.90)
    game_over_style.shadow_color = Color(0.0, 0.0, 0.0, 0.68)
    game_over_style.shadow_size = 12
    game_over_style.set_border_width_all(2)
    game_over_style.corner_radius_top_left = 12
    game_over_style.corner_radius_top_right = 12
    game_over_style.corner_radius_bottom_left = 12
    game_over_style.corner_radius_bottom_right = 12
    game_over_panel.add_theme_stylebox_override("panel", game_over_style)

    boss_panel = PanelContainer.new()
    boss_panel.name = "BossPanel"
    boss_panel.set_anchors_preset(Control.PRESET_CENTER_TOP)
    boss_panel.position = Vector2(-330.0, 160.0 + safe_top)
    boss_panel.size = Vector2(660, 78)
    boss_panel.visible = false
    root.add_child(boss_panel)
    var boss_box := VBoxContainer.new()
    boss_box.add_theme_constant_override("separation", 3)
    boss_panel.add_child(boss_box)
    var boss_header := HBoxContainer.new()
    boss_header.alignment = BoxContainer.ALIGNMENT_CENTER
    boss_box.add_child(boss_header)
    boss_name_label = Label.new()
    boss_name_label.text = "REVENANT PRIME"
    boss_name_label.add_theme_font_size_override("font_size", 18)
    boss_name_label.modulate = Color(1.0, 0.82, 0.42)
    boss_header.add_child(boss_name_label)
    var spacer := Control.new()
    spacer.custom_minimum_size = Vector2(32, 1)
    boss_header.add_child(spacer)
    boss_phase_label = Label.new()
    boss_phase_label.text = "PHASE I // HUNT"
    boss_phase_label.add_theme_font_size_override("font_size", 13)
    boss_phase_label.modulate = Color(1.0, 0.42, 0.26)
    boss_header.add_child(boss_phase_label)
    var boss_hp_stack := Control.new()
    boss_hp_stack.name = "BossHealthStack"
    boss_hp_stack.custom_minimum_size = Vector2(620, 20)
    boss_hp_stack.mouse_filter = Control.MOUSE_FILTER_IGNORE
    boss_box.add_child(boss_hp_stack)

    boss_hp_ghost_bar = ProgressBar.new()
    boss_hp_ghost_bar.name = "BossHealthGhostBar"
    boss_hp_ghost_bar.custom_minimum_size = Vector2(620, 20)
    boss_hp_ghost_bar.show_percentage = false
    boss_hp_ghost_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var boss_hp_ghost_background := StyleBoxFlat.new()
    boss_hp_ghost_background.bg_color = Color(0.012, 0.017, 0.022, 0.98)
    boss_hp_ghost_background.border_color = Color(0.24, 0.10, 0.06, 0.88)
    boss_hp_ghost_background.set_border_width_all(2)
    boss_hp_ghost_background.corner_radius_top_left = 4
    boss_hp_ghost_background.corner_radius_top_right = 4
    boss_hp_ghost_background.corner_radius_bottom_left = 4
    boss_hp_ghost_background.corner_radius_bottom_right = 4
    var boss_hp_ghost_style := StyleBoxFlat.new()
    boss_hp_ghost_style.bg_color = Color(0.60, 0.22, 0.06, 0.92)
    boss_hp_ghost_style.border_color = Color(1.0, 0.58, 0.18, 0.72)
    boss_hp_ghost_style.set_border_width_all(1)
    boss_hp_ghost_style.corner_radius_top_left = 3
    boss_hp_ghost_style.corner_radius_top_right = 3
    boss_hp_ghost_style.corner_radius_bottom_left = 3
    boss_hp_ghost_style.corner_radius_bottom_right = 3
    boss_hp_ghost_bar.add_theme_stylebox_override("background", boss_hp_ghost_background)
    boss_hp_ghost_bar.add_theme_stylebox_override("fill", boss_hp_ghost_style)
    boss_hp_stack.add_child(boss_hp_ghost_bar)
    boss_hp_ghost_bar.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

    boss_hp_bar = ProgressBar.new()
    boss_hp_bar.name = "BossHealthBar"
    boss_hp_bar.custom_minimum_size = Vector2(620, 20)
    boss_hp_bar.show_percentage = false
    boss_hp_bar.mouse_filter = Control.MOUSE_FILTER_IGNORE
    var boss_hp_background := StyleBoxFlat.new()
    # Fond transparent : la ghost bar (ajoutée avant) fournit le cadre sombre
    boss_hp_background.bg_color = Color(0.012, 0.017, 0.022, 0.0)
    boss_hp_background.set_border_width_all(0)
    boss_hp_fill_style = StyleBoxFlat.new()
    boss_hp_fill_style.bg_color = Color(0.96, 0.58, 0.12, 0.98)
    boss_hp_fill_style.border_color = Color(1.0, 0.80, 0.30, 0.86)
    boss_hp_fill_style.set_border_width_all(1)
    boss_hp_fill_style.corner_radius_top_left = 3
    boss_hp_fill_style.corner_radius_top_right = 3
    boss_hp_fill_style.corner_radius_bottom_left = 3
    boss_hp_fill_style.corner_radius_bottom_right = 3
    boss_hp_bar.add_theme_stylebox_override("background", boss_hp_background)
    boss_hp_bar.add_theme_stylebox_override("fill", boss_hp_fill_style)
    boss_hp_stack.add_child(boss_hp_bar)
    boss_hp_bar.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

    for notch_data in [["BossPhaseNotch_3", 0.30], ["BossPhaseNotch_2", 0.65]]:
        var notch := ColorRect.new()
        notch.name = String(notch_data[0])
        notch.color = Color(0.98, 0.86, 0.62, 0.80)
        notch.mouse_filter = Control.MOUSE_FILTER_IGNORE
        notch.anchor_left = float(notch_data[1])
        notch.anchor_right = float(notch_data[1])
        notch.anchor_top = 0.0
        notch.anchor_bottom = 1.0
        notch.offset_left = -1.0
        notch.offset_right = 1.0
        notch.offset_top = 1.0
        notch.offset_bottom = -1.0
        boss_hp_stack.add_child(notch)
    var boss_style := StyleBoxFlat.new()
    boss_style.bg_color = Color(0.025, 0.035, 0.045, 0.96)
    boss_style.border_color = Color(0.92, 0.28, 0.12, 0.72)
    boss_style.set_border_width_all(2)
    boss_style.corner_radius_top_left = 6
    boss_style.corner_radius_top_right = 6
    boss_style.corner_radius_bottom_left = 6
    boss_style.corner_radius_bottom_right = 6
    boss_panel.add_theme_stylebox_override("panel", boss_style)

    upgrade_panel = PanelContainer.new()
    upgrade_panel.name = "UpgradePanel"
    upgrade_panel.set_anchors_preset(Control.PRESET_CENTER)
    upgrade_panel.position = Vector2(-320.0, -425.0)
    upgrade_panel.size = Vector2(640.0, 850.0)
    upgrade_panel.visible = false
    root.add_child(upgrade_panel)

    var upgrade_panel_style := StyleBoxFlat.new()
    upgrade_panel_style.bg_color = Color(0.008, 0.016, 0.024, 0.955)
    upgrade_panel_style.border_color = Color(0.12, 0.52, 0.72, 0.62)
    upgrade_panel_style.set_border_width_all(2)
    upgrade_panel_style.corner_radius_top_left = 12
    upgrade_panel_style.corner_radius_top_right = 12
    upgrade_panel_style.corner_radius_bottom_left = 12
    upgrade_panel_style.corner_radius_bottom_right = 12
    upgrade_panel_style.shadow_color = Color(0.0, 0.0, 0.0, 0.72)
    upgrade_panel_style.shadow_size = 14
    upgrade_panel_style.content_margin_left = 24.0
    upgrade_panel_style.content_margin_right = 24.0
    upgrade_panel_style.content_margin_top = 18.0
    upgrade_panel_style.content_margin_bottom = 20.0
    upgrade_panel.add_theme_stylebox_override("panel", upgrade_panel_style)

    var box := VBoxContainer.new()
    box.add_theme_constant_override("separation", 12)
    upgrade_panel.add_child(box)

    var title := Label.new()
    title.text = DZLocale.t("SELECT COMBAT UPGRADE")
    title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    title.add_theme_font_size_override("font_size", 30)
    title.add_theme_color_override("font_color", Color(0.91, 0.96, 0.99))
    box.add_child(title)

    var subtitle := Label.new()
    subtitle.name = "UpgradeSubtitle"
    subtitle.text = DZLocale.t("CHOOSE ONE // ADAPT THE BUILD")
    subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    subtitle.add_theme_font_size_override("font_size", 12)
    subtitle.add_theme_color_override("font_color", Color(0.36, 0.72, 0.86))
    box.add_child(subtitle)

    upgrade_reroll_button = Button.new()
    upgrade_reroll_button.name = "UpgradeRerollButton"
    upgrade_reroll_button.custom_minimum_size = Vector2(360.0, 44.0)
    upgrade_reroll_button.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
    upgrade_reroll_button.text = "REROLL  //  1 LEFT"
    upgrade_reroll_button.focus_mode = Control.FOCUS_ALL
    upgrade_reroll_button.add_theme_font_size_override("font_size", 15)
    var reroll_normal := StyleBoxFlat.new()
    reroll_normal.bg_color = Color(0.030, 0.045, 0.055, 0.98)
    reroll_normal.border_color = Color(1.0, 0.68, 0.24, 0.62)
    reroll_normal.set_border_width_all(1)
    reroll_normal.border_width_top = 2
    reroll_normal.corner_radius_top_left = 6
    reroll_normal.corner_radius_top_right = 6
    reroll_normal.corner_radius_bottom_left = 6
    reroll_normal.corner_radius_bottom_right = 6
    reroll_normal.content_margin_top = 8.0
    reroll_normal.content_margin_bottom = 8.0
    var reroll_hover := reroll_normal.duplicate() as StyleBoxFlat
    reroll_hover.bg_color = Color(0.120, 0.090, 0.035, 0.98)
    reroll_hover.border_color = Color(1.0, 0.82, 0.40, 0.96)
    reroll_hover.set_border_width_all(2)
    var reroll_pressed := reroll_hover.duplicate() as StyleBoxFlat
    reroll_pressed.bg_color = Color(0.30, 0.20, 0.07, 1.0)
    var reroll_disabled := reroll_normal.duplicate() as StyleBoxFlat
    reroll_disabled.bg_color = Color(0.020, 0.026, 0.032, 0.90)
    reroll_disabled.border_color = Color(0.34, 0.40, 0.44, 0.38)
    upgrade_reroll_button.add_theme_stylebox_override("normal", reroll_normal)
    upgrade_reroll_button.add_theme_stylebox_override("hover", reroll_hover)
    upgrade_reroll_button.add_theme_stylebox_override("focus", reroll_hover)
    upgrade_reroll_button.add_theme_stylebox_override("pressed", reroll_pressed)
    upgrade_reroll_button.add_theme_stylebox_override("disabled", reroll_disabled)
    upgrade_reroll_button.add_theme_color_override("font_color", Color(1.0, 0.80, 0.42))
    upgrade_reroll_button.add_theme_color_override("font_hover_color", Color(1.0, 0.92, 0.68))
    upgrade_reroll_button.add_theme_color_override("font_pressed_color", Color.WHITE)
    upgrade_reroll_button.add_theme_color_override("font_disabled_color", Color(0.42, 0.48, 0.52))
    upgrade_reroll_button.pressed.connect(_on_upgrade_reroll_pressed)
    box.add_child(upgrade_reroll_button)

    var row := VBoxContainer.new()
    row.name = "UpgradeCardRow"
    row.alignment = BoxContainer.ALIGNMENT_CENTER
    row.add_theme_constant_override("separation", 10)
    box.add_child(row)

    for i in range(3):
        var card_panel := PanelContainer.new()
        card_panel.name = "UpgradeCard_%d" % i
        card_panel.custom_minimum_size = Vector2(600.0, 205.0)
        row.add_child(card_panel)
        upgrade_card_panels.append(card_panel)

        var card := VBoxContainer.new()
        card.custom_minimum_size = Vector2(584.0, 189.0)
        card.add_theme_constant_override("separation", 6)
        card_panel.add_child(card)
        upgrade_cards.append(card)

        var family := Label.new()
        family.text = "UPGRADE"
        family.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        family.add_theme_font_size_override("font_size", 12)
        card.add_child(family)
        upgrade_family_labels.append(family)

        var button := Button.new()
        button.name = "UpgradeGlyphButton_%d" % i
        button.custom_minimum_size = Vector2(560.0, 64.0)
        button.text = "◆"
        button.add_theme_font_size_override("font_size", 42)
        button.focus_mode = Control.FOCUS_ALL
        button.pressed.connect(_on_upgrade_pressed.bind(i))
        card.add_child(button)
        upgrade_buttons.append(button)

        var upgrade_title := Label.new()
        upgrade_title.text = "UPGRADE"
        upgrade_title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        upgrade_title.add_theme_font_size_override("font_size", 21)
        upgrade_title.add_theme_color_override("font_color", Color(0.95, 0.97, 1.0))
        card.add_child(upgrade_title)
        upgrade_title_labels.append(upgrade_title)

        var detail := Label.new()
        detail.text = ""
        detail.custom_minimum_size = Vector2(560.0, 34.0)
        detail.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
        detail.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
        detail.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
        detail.add_theme_font_size_override("font_size", 15)
        detail.add_theme_color_override("font_color", Color(0.72, 0.82, 0.89))
        card.add_child(detail)
        upgrade_detail_labels.append(detail)

func _upgrade_glyph(id: String) -> String:
    match id:
        "damage": return "▲"
        "rate": return "»»"
        "speed": return "➤"
        "health": return "+"
        "projectile": return "◆"
        "multishot": return "⋙"
        "berserker": return "✦"
        "overclock": return "⚡"
        "fortress": return "⬢"
        "scatter_protocol": return "⋰"
        "rail_protocol": return "━"
        "inferno_protocol": return "▲"
        "cryo_protocol": return "◇"
        "arc_protocol": return "⌁"
        "pierce": return "↠"
        "incendiary": return "♨"
        "cryo": return "❄"
        "chain": return "ϟ"
        "splash": return "✹"
        "crit": return "◎"
        "giant": return "♛"
        "vitality": return "+"
        "fleet": return "➤"
        "armor": return "⬢"
        "regen": return "⊕"
        "xp_gain": return "✦"
        "magnet": return "◉"
        "dash_servo": return "➤➤"
        "siphon": return "♥"
        "field_medic": return "✚"
        "shock_dash": return "ϟ"
        "storm_cyclone": return "✦"
        "absolute_zero": return "❄"
        "arc_breaker": return "ϟ"
        _: return "◆"

func _upgrade_color(id: String) -> Color:
    match id:
        "damage", "multishot": return Color(1.0, 0.66, 0.18)
        "rate", "speed": return Color(0.18, 0.86, 1.0)
        "health": return Color(0.32, 0.94, 0.52)
        "projectile": return Color(0.76, 0.82, 1.0)
        "berserker": return Color(1.0, 0.22, 0.12)
        "overclock": return Color(1.0, 0.82, 0.18)
        "fortress": return Color(0.38, 0.86, 0.72)
        "scatter_protocol": return Color(1.0, 0.56, 0.18)
        "rail_protocol": return Color(0.72, 0.58, 1.0)
        "inferno_protocol": return Color(1.0, 0.24, 0.035)
        "cryo_protocol": return Color(0.30, 0.90, 1.0)
        "arc_protocol": return Color(0.64, 0.42, 1.0)
        "pierce", "splash": return Color(1.0, 0.60, 0.16)
        "incendiary": return Color(1.0, 0.28, 0.10)
        "cryo": return Color(0.30, 0.90, 1.0)
        "chain": return Color(0.64, 0.42, 1.0)
        "crit", "giant": return Color(1.0, 0.82, 0.36)
        "vitality": return Color(0.32, 0.94, 0.52)
        "fleet": return Color(0.18, 0.86, 1.0)
        "armor": return Color(0.68, 0.78, 0.88)
        "regen": return Color(0.42, 0.96, 0.64)
        "xp_gain": return Color(0.45, 0.95, 0.78)
        "magnet": return Color(0.92, 0.86, 0.32)
        "dash_servo": return Color(0.26, 0.86, 1.0)
        "siphon": return Color(0.30, 0.92, 0.68)
        "field_medic": return Color(0.40, 0.96, 0.66)
        "shock_dash": return Color(0.62, 0.48, 1.0)
        "storm_cyclone": return Color(1.0, 0.78, 0.22)
        "absolute_zero": return Color(0.36, 0.94, 1.0)
        "arc_breaker": return Color(0.72, 0.52, 1.0)
        _: return Color(0.58, 0.42, 1.0)

func _style_upgrade_card(index: int, id: String) -> void:
    var accent := _upgrade_color(id)
    upgrade_family_labels[index].modulate = accent
    upgrade_title_labels[index].modulate = Color.WHITE

    var card_style := StyleBoxFlat.new()
    card_style.bg_color = Color(
        0.016 + accent.r * 0.018,
        0.024 + accent.g * 0.018,
        0.032 + accent.b * 0.018,
        0.985
    )
    card_style.border_color = Color(accent.r, accent.g, accent.b, 0.70)
    card_style.set_border_width_all(2)
    card_style.border_width_top = 4
    card_style.corner_radius_top_left = 10
    card_style.corner_radius_top_right = 10
    card_style.corner_radius_bottom_left = 10
    card_style.corner_radius_bottom_right = 10
    card_style.content_margin_left = 14.0
    card_style.content_margin_right = 14.0
    card_style.content_margin_top = 12.0
    card_style.content_margin_bottom = 12.0
    upgrade_card_panels[index].add_theme_stylebox_override("panel", card_style)

    var normal := StyleBoxFlat.new()
    normal.bg_color = Color(
        0.026 + accent.r * 0.026,
        0.036 + accent.g * 0.026,
        0.046 + accent.b * 0.026,
        0.98
    )
    normal.border_color = Color(accent.r, accent.g, accent.b, 0.46)
    normal.set_border_width_all(1)
    normal.border_width_top = 2
    normal.corner_radius_top_left = 8
    normal.corner_radius_top_right = 8
    normal.corner_radius_bottom_left = 8
    normal.corner_radius_bottom_right = 8

    var hover := normal.duplicate() as StyleBoxFlat
    hover.bg_color = Color(
        0.040 + accent.r * 0.18,
        0.048 + accent.g * 0.18,
        0.058 + accent.b * 0.18,
        0.99
    )
    hover.border_color = Color(accent.r, accent.g, accent.b, 0.96)
    hover.set_border_width_all(2)

    var pressed := hover.duplicate() as StyleBoxFlat
    pressed.bg_color = Color(accent.r * 0.22, accent.g * 0.22, accent.b * 0.22, 1.0)

    upgrade_buttons[index].add_theme_stylebox_override("normal", normal)
    upgrade_buttons[index].add_theme_stylebox_override("hover", hover)
    upgrade_buttons[index].add_theme_stylebox_override("focus", hover)
    upgrade_buttons[index].add_theme_stylebox_override("pressed", pressed)
    upgrade_buttons[index].add_theme_color_override("font_color", accent)
    upgrade_buttons[index].add_theme_color_override("font_hover_color", accent.lightened(0.14))
    upgrade_buttons[index].add_theme_color_override("font_pressed_color", Color.WHITE)

func _on_upgrade_pressed(index: int) -> void:
    upgrade_chosen.emit(index)

func _on_upgrade_reroll_pressed() -> void:
    upgrade_reroll_requested.emit()
