shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
uniform vec4 accent : source_color = vec4(1.0, 0.42, 0.08, 0.8);
uniform float progress = 0.0;
uniform float clock = 0.0;

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y);
}
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float w = 1.0 - smoothstep(0.25, 1.0, abs(p.x)) * 0.8;
    float n = vnoise(vec2(p.x * 5.0 + clock * 2.0, p.y * 4.0 - clock * 6.0));
    float wisp = smoothstep(0.32, 0.82, n + (0.5 - p.y) * 0.45) * w;
    float fade = (1.0 - progress) * 0.85 + 0.15;
    ALBEDO = accent.rgb * (1.0 + wisp * 1.5);
    EMISSION = accent.rgb * wisp * 2.2;
    ALPHA = clamp(wisp * fade * smoothstep(0.0, 0.25, 1.0 - abs(p.y)) * accent.a, 0.0, 0.9);
}
