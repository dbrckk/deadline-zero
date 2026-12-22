shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

uniform vec4 trail_color : source_color = vec4(0.25, 0.9, 1.0, 0.9);
uniform float energy = 2.4;

void fragment() {
    float along = smoothstep(0.0, 0.22, UV.y) * (1.0 - smoothstep(0.50, 1.0, UV.y));
    float across = 1.0 - abs(UV.x * 2.0 - 1.0);
    float core = pow(clamp(across, 0.0, 1.0), 1.6);
    float alpha = clamp(along * core, 0.0, 1.0) * trail_color.a;
    vec3 glow = trail_color.rgb * energy;
    ALBEDO = glow;
    EMISSION = glow;
    ALPHA = alpha;
}
