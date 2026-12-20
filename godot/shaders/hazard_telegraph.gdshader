shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
uniform vec4 accent : source_color = vec4(1.0, 0.42, 0.08, 1.0);
uniform float progress = 0.0;
uniform float blast = 0.0;
uniform float radius_ratio = 0.385;
uniform float clock = 0.0;

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float d = length(p);
    float outer_ring = smoothstep(0.022, 0.0, abs(d - radius_ratio));
    float inner_ring = smoothstep(0.010, 0.0, abs(d - radius_ratio * 0.72)) * 0.55;
    float fill = smoothstep(radius_ratio, radius_ratio * 0.86, d) * (0.06 + progress * 0.14);
    float ang = atan(p.y, p.x) / 6.2831853;
    float sweep = smoothstep(0.06, 0.0, abs(fract(ang + clock * 0.18) - 0.5) * 0.8);
    float chevron = smoothstep(0.05, 0.0, abs(fract(d * 9.0 - clock * 1.6) - 0.5) - 0.32) * 0.22;
    float ring_core = smoothstep(0.006, 0.0, abs(d - radius_ratio)) * 1.4;
    float spark = step(0.965, fract(sin(dot(floor(UV * 90.0), vec2(12.9898, 78.233)) + floor(clock * 12.0)) * 43758.5453)) * 0.5 * progress;
    float blast_disc = smoothstep(radius_ratio * 1.08, radius_ratio * 0.15, d) * blast;
    float alpha = outer_ring * (0.65 + 0.35 * progress) + inner_ring + fill + chevron + sweep * 0.22 + spark + blast_disc;
    ALBEDO = accent.rgb * (1.0 + blast * 1.8);
    EMISSION = accent.rgb * (ring_core * 2.2 + blast_disc * 2.6 + sweep * 0.8);
    ALPHA = clamp(alpha * (1.0 - blast * 0.75), 0.0, 0.92) * accent.a;
}
