shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform sampler2D asphalt_albedo : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D asphalt_normal : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D asphalt_arm : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D concrete_albedo : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D concrete_normal : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D concrete_arm : filter_linear_mipmap_anisotropic, repeat_enable;
uniform float asphalt_repeat = 14.0;
uniform float concrete_repeat = 8.0;
uniform vec3 center_tint : source_color = vec3(0.118, 0.086, 0.067);
uniform vec3 perimeter_tint : source_color = vec3(0.141, 0.063, 0.039);
uniform vec3 hazard_color : source_color = vec3(1.0, 0.42, 0.08);
uniform float puddle_amount = 0.06;
uniform float wetness = 0.12;
uniform float accent_energy = 0.20;

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}
float value_noise(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash21(i), b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0)), d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}
float fbm(vec2 p) {
    return value_noise(p) * 0.55 + value_noise(p * 2.03 + 11.7) * 0.28 + value_noise(p * 4.1 + 3.1) * 0.17;
}

void fragment() {
    vec2 uv = UV;
    vec2 warp = vec2(fbm(uv * 4.0 + 2.0), fbm(uv * 4.0 + 9.0)) - 0.5;
    vec2 panel_uv = (uv + warp * 0.012) * 8.0;
    vec2 panel_cell = floor(panel_uv);
    vec2 local_uv = fract(panel_uv);
    float panel_edge_distance = min(min(local_uv.x, 1.0 - local_uv.x), min(local_uv.y, 1.0 - local_uv.y));
    float panel_edge = 1.0 - smoothstep(0.0, 0.018, panel_edge_distance);
    float panel_variation = hash21(panel_cell);
    float micro_variation = hash21(floor(uv * 260.0));
    float macro_a = hash21(floor(uv * 9.0) + vec2(17.0, 9.0));
    float macro_b = hash21(floor(uv * 19.0) + vec2(7.0, 19.0));
    float macro_variation = macro_a * 0.68 + macro_b * 0.32;
    float radial = distance(uv, vec2(0.5));
    float center_lift = 1.0 - smoothstep(0.10, 0.72, radial);
    float perimeter_heat = smoothstep(0.34, 0.72, radial);
    float patch_mask = smoothstep(0.32, 0.62, fbm(uv * 5.5 + 4.0));
    float grime = smoothstep(0.52, 0.88, fbm(uv * 9.0 + 21.0)) * 0.5 + smoothstep(0.68, 0.95, macro_variation) * 0.35;

    vec2 auv = uv * asphalt_repeat;
    vec2 cuv = uv * concrete_repeat;
    vec3 asphalt = texture(asphalt_albedo, auv).rgb;
    vec3 asphalt_arm_tex = texture(asphalt_arm, auv).rgb;
    vec3 concrete = texture(concrete_albedo, cuv).rgb;
    vec3 concrete_arm_tex = texture(concrete_arm, cuv).rgb;
    vec3 authored_surface = mix(asphalt, concrete * vec3(1.05, 1.0, 0.94), patch_mask);
    vec3 arm = mix(asphalt_arm_tex, concrete_arm_tex, patch_mask);

    float luma = dot(authored_surface, vec3(0.2126, 0.7152, 0.0722));
    float stain = fbm(uv * 3.2 + 17.0);
    vec3 tone = authored_surface * 0.40 + vec3(luma) * 0.16;
    tone *= 0.93 + panel_variation * 0.07;
    tone *= 0.95 + micro_variation * 0.05;
    tone *= 1.0 - panel_edge * 0.20;
    tone *= 1.0 - grime * 0.34;
    tone *= 0.86 + stain * 0.30;
    tone = mix(tone, center_tint, 0.32 * center_lift);
    tone += perimeter_tint * perimeter_heat * 0.24;
    float hazard_band = smoothstep(0.46, 0.50, abs(fract(radial * 2.0 + fbm(uv * 12.0) * 0.02) - 0.5));
    tone += hazard_color * 0.025 * hazard_band * (1.0 - smoothstep(0.2, 0.55, radial));
    // Sceau de confinement central : anneaux + 6 rayons + arcs de portes.
    // Purement procedural dans le shader existant : aucun mesh, decalque ou draw call ajoute.
    float seal_angle = atan(uv.y - 0.5, uv.x - 0.5);
    float seal_ring = exp(-pow((radial - 0.030) * 420.0, 2.0));
    seal_ring += 0.65 * exp(-pow((radial - 0.042) * 360.0, 2.0));
    float spoke_mask = smoothstep(0.84, 0.97, abs(cos(seal_angle * 3.0)));
    spoke_mask *= smoothstep(0.016, 0.022, radial) * (1.0 - smoothstep(0.036, 0.042, radial));
    float gate_distance = abs(fract(seal_angle / 6.2831853 * 6.0 + 0.5) - 0.5);
    float gate_mask = (1.0 - smoothstep(0.04, 0.10, gate_distance));
    gate_mask *= smoothstep(0.050, 0.055, radial) * (1.0 - smoothstep(0.064, 0.070, radial));
    float seal_mask = clamp(seal_ring + spoke_mask * 0.85 + gate_mask * 0.55, 0.0, 1.0);
    float seal_breath = 0.88 + 0.12 * sin(TIME * 1.9);
    tone += hazard_color * seal_mask * 0.040 * seal_breath;

    float puddle_noise = fbm(uv * 6.0 + vec2(31.0, 8.0));
    float puddle = smoothstep(0.62, 0.72, puddle_noise) * puddle_amount / 0.34;
    puddle = clamp(puddle, 0.0, 0.78);
    float roughness = mix(clamp(arm.g, 0.72, 0.97), 0.08, puddle);
    roughness = mix(roughness, roughness * 0.80, wetness);
    tone = mix(tone, vec3(0.012, 0.015, 0.020) + tone * 0.25, puddle * 0.35);

    // Raindrop rings bloom inside standing water and fade as they expand.
    vec2 ripple_uv = uv * 46.0;
    vec2 ripple_cell = floor(ripple_uv);
    vec2 ripple_local = fract(ripple_uv) - 0.5;
    float ripple_seed = hash21(ripple_cell);
    vec2 ripple_center = (vec2(hash21(ripple_cell + 3.1), hash21(ripple_cell + 7.7)) - 0.5) * 0.34;
    float ripple_phase = fract(TIME * (0.30 + ripple_seed * 0.28) + ripple_seed * 9.0);
    float ripple_radius = ripple_phase * 0.44;
    float ripple_ring = smoothstep(0.055, 0.0, abs(length(ripple_local - ripple_center) - ripple_radius));
    float ripple = ripple_ring * (1.0 - ripple_phase) * puddle * smoothstep(0.52, 0.72, ripple_seed);
    tone += vec3(0.32, 0.48, 0.62) * ripple * 0.16;

    ALBEDO = clamp(tone, vec3(0.008), vec3(0.48));
    METALLIC = mix(clamp(arm.b * 0.35 + panel_variation * 0.04, 0.0, 0.25), 0.02, puddle);
    ROUGHNESS = clamp(roughness - ripple * 0.18, 0.04, 0.98);
    AO = clamp(mix(1.0, arm.r, 0.35), 0.72, 1.0);
    vec3 n_asphalt = texture(asphalt_normal, auv).rgb;
    vec3 n_concrete = texture(concrete_normal, cuv).rgb;
    NORMAL_MAP = mix(n_asphalt, n_concrete, patch_mask);
    NORMAL_MAP_DEPTH = mix(0.55, 0.12, puddle);
    float fresnel = pow(1.0 - clamp(dot(normalize(NORMAL), normalize(VIEW)), 0.0, 1.0), 4.0);
    EMISSION = hazard_color * accent_energy * hazard_band * 0.10
        + hazard_color * accent_energy * seal_mask * 0.24 * seal_breath
        + perimeter_tint * fresnel * wetness * 0.10
        + vec3(0.30, 0.46, 0.66) * ripple * wetness * 0.18;
}
