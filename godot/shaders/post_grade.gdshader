shader_type canvas_item;
uniform sampler2D screen_tex : hint_screen_texture, filter_linear_mipmap, repeat_disable;
uniform vec3 tint : source_color = vec3(1.0);
uniform float vignette_strength = 0.28;
uniform float grain_strength = 0.028;
uniform float aberration = 0.0;
uniform float damage_flash = 0.0;
uniform float pressure = 0.0;
uniform float low_health = 0.0;
uniform float low_health_pulse = 1.0;
uniform float time_offset = 0.0;
uniform float weather_mode = 0.0;
uniform float weather_intensity = 0.30;
uniform float weather_speed = 0.5;
uniform vec3 weather_color = vec3(0.62, 0.78, 0.88);
uniform float boss_pressure = 0.0;
uniform float colorblind_safe = 0.0;
uniform float overdrive = 0.0;
uniform float bloom_strength = 0.16;

float hash13(vec3 p) {
    p = fract(p * 0.1031); p += dot(p, p.yzx + 33.33); return fract((p.x + p.y) * p.z);
}
float w_hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}
float weather_cells(vec2 uv, float t, float density, float rise, float size, float seed_gate) {
    vec2 p = uv * vec2(density, density * 1.35) + vec2(0.0, t * rise);
    vec2 cell = floor(p);
    vec2 f = fract(p) - 0.5;
    float seed = w_hash(cell);
    vec2 jitter = vec2(w_hash(cell + 1.3), w_hash(cell + 4.7)) - 0.5;
    float shape = smoothstep(size, 0.0, length(f - jitter * 0.45));
    return shape * step(seed_gate, seed);
}
float weather_rain(vec2 uv, float t) {
    vec2 p = vec2(uv.x * 58.0 + sin(uv.y * 9.0 + t * 0.7) * 0.035, uv.y * 1.25 + t * 2.3);
    vec2 cell = floor(p);
    vec2 f = fract(p);
    float seed = w_hash(cell);
    float column = smoothstep(0.10, 0.0, abs(f.x - 0.5));
    float streak = smoothstep(0.92, 0.45, f.y);
    return column * streak * step(0.86, seed);
}
void fragment() {
    vec2 uv = SCREEN_UV;
    vec2 centered = uv * 2.0 - 1.0;
    float edge = dot(centered, centered);
    vec2 dir = centered * aberration * edge * 0.012;
    vec3 col;
    col.r = texture(screen_tex, uv + dir).r;
    col.g = texture(screen_tex, uv).g;
    col.b = texture(screen_tex, uv - dir).b;
    col = pow(max(col, vec3(0.0)), vec3(0.99));
    vec3 bloom_sample = textureLod(screen_tex, uv, 4.0).rgb;
    vec3 bloom = max(bloom_sample - vec3(0.52), vec3(0.0)) * 1.35;
    col += bloom * bloom_strength * (1.0 - pressure * 0.15);
    col *= tint;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    vec3 shadows = vec3(0.96, 0.99, 1.05);
    vec3 highlights = vec3(1.05, 1.0, 0.94);
    col *= mix(shadows, highlights, smoothstep(0.08, 0.72, luma));
    col = (col - vec3(0.45)) * 1.10 + vec3(0.44);
    float vig = 1.0 - smoothstep(0.35, 1.55, edge) * vignette_strength;
    col *= vig;
    float overdrive_amount = clamp(overdrive, 0.0, 1.0);
    float od_pulse = mix(1.0, 0.74 + 0.26 * sin(TIME * 3.6), low_health_pulse);
    col = mix(vec3(luma), col, clamp(1.14 - pressure * 0.12 + overdrive_amount * 0.06, 0.80, 1.18));
    col = mix(col, vec3(1.0, 0.70, 0.24), smoothstep(0.42, 1.5, edge) * overdrive_amount * od_pulse * 0.085);
    col += vec3(0.55, 0.08, 0.04) * smoothstep(0.65, 1.6, edge) * pressure * 0.16;
    vec3 damage_tint = mix(vec3(0.85, 0.08, 0.04), vec3(1.0, 0.58, 0.08), colorblind_safe);
    col = mix(col, damage_tint, clamp(damage_flash * smoothstep(0.15, 1.3, edge), 0.0, 0.55));
    float critical_pulse = mix(1.0, 0.72 + 0.28 * sin(TIME * 4.6), low_health_pulse);
    float critical_mask = smoothstep(0.55, 1.55, edge) * low_health * critical_pulse;
    vec3 critical_tint = mix(vec3(0.78, 0.055, 0.025), vec3(0.10, 0.55, 1.0), colorblind_safe);
    col = mix(col, critical_tint, clamp(critical_mask * 0.34, 0.0, 0.42));
    float weather = 0.0;
    if (weather_mode > 2.5) {
        weather = weather_rain(uv, TIME * weather_speed);
    } else if (weather_mode > 1.5) {
        weather = weather_cells(uv, TIME * weather_speed, 18.0, -0.045, 0.20, 0.86) * 0.8
                + weather_cells(uv, TIME * weather_speed * 1.4, 11.0, 0.025, 0.16, 0.91) * 0.55;
    } else if (weather_mode > 0.5) {
        weather = weather_cells(uv, TIME * weather_speed, 15.0, -0.10, 0.13, 0.88)
                + weather_cells(uv, TIME * weather_speed * 1.7, 9.0, -0.16, 0.10, 0.94) * 0.65;
    } else {
        weather = weather_cells(uv, TIME * weather_speed, 9.0, -0.018, 0.26, 0.90) * 0.7;
    }
    float weather_mask = smoothstep(0.02, 0.25, 0.35 + 0.65 * edge);
    col += weather_color.rgb * weather * weather_intensity * weather_mask * 0.16;
    // Rare distant lightning only in the rain sector; disabled by reduced flashes.
    float lightning = 0.0;
    if (weather_mode > 2.5) {
        float lt = TIME * 0.16 + 1.7;
        float slot = floor(lt);
        float phase = fract(lt);
        float seed = w_hash(vec2(slot, 3.7));
        float strike = smoothstep(0.0, 0.015, phase) * (1.0 - smoothstep(0.035, 0.10, phase));
        lightning = step(0.78, seed) * strike * low_health_pulse;
    }
    col += vec3(0.52, 0.66, 0.92) * lightning * 0.075;
    float boss_edge = smoothstep(0.55, 1.55, edge);
    float boss_pulse = mix(1.0, 0.62 + 0.38 * sin(TIME * (3.2 + boss_pressure * 1.3)), low_health_pulse);
    vec3 boss_tint = mix(vec3(1.0, 0.32, 0.10), vec3(1.0, 0.08, 0.16), clamp(boss_pressure - 1.0, 0.0, 1.0));
    vec3 boss_tint_cb = mix(vec3(1.0, 0.64, 0.10), vec3(0.28, 0.64, 1.0), clamp(boss_pressure - 1.0, 0.0, 1.0));
    boss_tint = mix(boss_tint, boss_tint_cb, colorblind_safe);
    col = mix(col, boss_tint, clamp(boss_edge * clamp(boss_pressure, 0.0, 2.0) * 0.075 * boss_pulse, 0.0, 0.18));
    float g = hash13(vec3(FRAGCOORD.xy, floor((TIME + time_offset) * 24.0))) - 0.5;
    col += g * grain_strength * (1.0 - luma * 0.55);
    COLOR = vec4(clamp(col, vec3(0.0), vec3(1.0)), 1.0);
}
