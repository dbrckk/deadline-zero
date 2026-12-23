class_name DZPostGrade
extends CanvasLayer

var rect: ColorRect
var material: ShaderMaterial
var _clock := 0.0
var _damage_flash := 0.0
var _colorblind_safe := false
var _low_health := 0.0
var _overdrive := 0.0
var _overdrive_target := 0.0
var _weather_base := 0.30
var reduced_flashes := false

func _ready() -> void:
    layer = 0
    process_mode = Node.PROCESS_MODE_ALWAYS
    rect = ColorRect.new()
    rect.name = "PostGradeRect"
    rect.set_anchors_preset(Control.PRESET_FULL_RECT)
    rect.mouse_filter = Control.MOUSE_FILTER_IGNORE
    material = ShaderMaterial.new()
    material.shader = load("res://shaders/post_grade.gdshader")
    rect.material = material
    add_child(rect)

func configure(theme: Dictionary) -> void:
    if material == null:
        return
    material.set_shader_parameter("tint", theme.get("post_tint", Color(1, 1, 1)))
    material.set_shader_parameter("vignette_strength", clampf(float(theme.get("vignette", 0.20)), 0.0, 0.45))
    material.set_shader_parameter("grain_strength", float(theme.get("grain", 0.014)) * 0.75)
    material.set_shader_parameter("aberration", 0.0 if reduced_flashes else 0.07)
    material.set_shader_parameter("low_health", 0.0)
    material.set_shader_parameter("low_health_pulse", 0.0 if reduced_flashes else 1.0)
    material.set_shader_parameter("weather_mode", float(theme.get("weather_mode", 0.0)))
    _weather_base = float(theme.get("weather_intensity", 0.30))
    var weather_intensity := _weather_base * (0.5 if DZPerformance.effects_reduced() else 1.0)
    material.set_shader_parameter("weather_intensity", weather_intensity)
    material.set_shader_parameter("weather_speed", float(theme.get("weather_speed", 0.5)))
    material.set_shader_parameter("weather_color", theme.get("motes_color", Color(0.62, 0.78, 0.88, 0.22)))
    material.set_shader_parameter("boss_pressure", 0.0)
    material.set_shader_parameter("colorblind_safe", 1.0 if _colorblind_safe else 0.0)
    material.set_shader_parameter("overdrive", _overdrive)
    material.set_shader_parameter("bloom_strength", 0.0 if DZPerformance.effects_reduced() else 0.15)

func set_overdrive(active: bool) -> void:
    _overdrive_target = 1.0 if active else 0.0

func set_weather_scale(scale: float) -> void:
    if material != null:
        material.set_shader_parameter("weather_intensity", _weather_base * clampf(scale, 0.0, 1.0))

func set_reduced_flashes(enabled: bool) -> void:
    reduced_flashes = enabled
    if material != null:
        material.set_shader_parameter("aberration", 0.0 if enabled else 0.35)
        material.set_shader_parameter("low_health_pulse", 0.0 if enabled else 1.0)

func set_colorblind_safe(enabled: bool) -> void:
    _colorblind_safe = enabled
    if material != null:
        material.set_shader_parameter("colorblind_safe", 1.0 if _colorblind_safe else 0.0)

func set_boss_pressure(phase: int) -> void:
    if material == null:
        return
    material.set_shader_parameter("boss_pressure", clampf(float(maxi(phase, 0)), 0.0, 3.0))

func set_low_health(value: float) -> void:
    _low_health = clampf(value, 0.0, 1.0)
    if material != null:
        material.set_shader_parameter("low_health", _low_health)

func pulse_damage(amount: float) -> void:
    _damage_flash = maxf(_damage_flash, clampf(amount, 0.0, 1.0))

func set_pressure(value: float) -> void:
    if material != null:
        material.set_shader_parameter("pressure", clampf(value, 0.0, 1.0))

func _process(delta: float) -> void:
    _clock += delta
    _damage_flash = maxf(0.0, _damage_flash - delta * 2.8)
    _overdrive = move_toward(_overdrive, _overdrive_target, delta * 4.2)
    if material != null:
        material.set_shader_parameter("damage_flash", _damage_flash)
        material.set_shader_parameter("time_offset", fmod(_clock, 10.0))
        material.set_shader_parameter("overdrive", _overdrive)
