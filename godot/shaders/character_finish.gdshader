shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform sampler2D albedo_tex : source_color, hint_default_white;
uniform sampler2D normal_tex : hint_normal;
uniform sampler2D orm_tex : hint_default_white;
uniform vec4 tint : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float rim_strength = 0.22;
uniform float rim_tint = 0.35;
uniform float detail_scale = 4.0;
uniform float detail_strength = 0.18;
uniform vec3 sss_color : source_color = vec3(0.55, 0.20, 0.12);
uniform float sss_strength = 0.0;
uniform float wetness = 0.0;
uniform float fabric_anisotropy = 0.0;

void fragment() {
    vec4 albedo_sample = texture(albedo_tex, UV) * tint;
    vec3 n = texture(normal_tex, UV).rgb;
    vec3 detail = texture(normal_tex, UV * detail_scale).rgb;
    n = normalize(n + (detail - vec3(0.5)) * detail_strength);
    ALBEDO = albedo_sample.rgb;
    NORMAL_MAP = n;
    NORMAL_MAP_DEPTH = 1.0;
    vec3 orm = texture(orm_tex, UV).rgb;
    AO = orm.r;
    float rough = clamp(orm.g - wetness * 0.22, 0.06, 1.0);
    ROUGHNESS = clamp(rough - fabric_anisotropy * 0.08, 0.06, 1.0);
    METALLIC = clamp(orm.b, 0.0, 1.0);
    float fresnel = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
    EMISSION = sss_color * fresnel * sss_strength + vec3(rim_strength * 0.05) * fresnel;
    RIM = rim_strength;
    RIM_TINT = rim_tint;
}
