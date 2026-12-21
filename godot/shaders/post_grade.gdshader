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

float hash13(vec3 p) {
    p = fract(p * 0.1031); p += dot(p, p.yzx + 33.33); return fract((p.x + p.y) * p.z);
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
    col = pow(max(col, vec3(0.0)), vec3(1.0 / 1.02));
    col *= tint;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    vec3 shadows = vec3(0.92, 0.98, 1.10);
    vec3 highlights = vec3(1.06, 1.0, 0.92);
    col *= mix(shadows, highlights, smoothstep(0.08, 0.72, luma));
    float vig = 1.0 - smoothstep(0.35, 1.55, edge) * vignette_strength;
    col *= vig;
    col = mix(vec3(luma), col, 1.0 - pressure * 0.12);
    col += vec3(0.55, 0.08, 0.04) * smoothstep(0.65, 1.6, edge) * pressure * 0.16;
    col = mix(col, vec3(0.85, 0.08, 0.04), clamp(damage_flash * smoothstep(0.15, 1.3, edge), 0.0, 0.55));
    float critical_pulse = mix(1.0, 0.72 + 0.28 * sin(TIME * 4.6), low_health_pulse);
    float critical_mask = smoothstep(0.55, 1.55, edge) * low_health * critical_pulse;
    col = mix(col, vec3(0.78, 0.055, 0.025), clamp(critical_mask * 0.34, 0.0, 0.42));
    float g = hash13(vec3(FRAGCOORD.xy, floor((TIME + time_offset) * 24.0))) - 0.5;
    col += g * grain_strength * (1.0 - luma * 0.55);
    COLOR = vec4(clamp(col, vec3(0.0), vec3(1.0)), 1.0);
}
