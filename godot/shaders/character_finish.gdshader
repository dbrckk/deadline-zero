shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;

uniform sampler2D albedo_tex : source_color, hint_default_white;
uniform sampler2D normal_tex : hint_normal;
uniform sampler2D orm_tex : hint_default_white;
uniform vec4 tint : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float rim_strength = 0.22;
uniform float rim_tint = 0.35;

void fragment() {
    vec4 albedo_sample = texture(albedo_tex, UV) * tint;
    ALBEDO = albedo_sample.rgb;
    NORMAL_MAP = texture(normal_tex, UV).rgb;
    NORMAL_MAP_DEPTH = 1.0;
    vec3 orm = texture(orm_tex, UV).rgb;
    AO = orm.r;
    ROUGHNESS = clamp(orm.g, 0.08, 1.0);
    METALLIC = clamp(orm.b, 0.0, 1.0);
    RIM = rim_strength;
    RIM_TINT = rim_tint;
}
