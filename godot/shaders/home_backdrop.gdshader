shader_type canvas_item;

uniform vec3 accent : source_color = vec3(0.18, 0.82, 1.0);
uniform vec3 background : source_color = vec3(0.020, 0.031, 0.042);
uniform vec3 fog_color : source_color = vec3(0.08, 0.16, 0.20);

void fragment() {
    vec2 uv = UV;
    vec2 centered = uv - vec2(0.5);
    float radial = length(centered * vec2(1.0, 0.72));
    vec3 col = mix(background, fog_color * 0.55, smoothstep(0.65, 0.0, radial));
    float band = smoothstep(0.48, 0.50, abs(fract(uv.y * 18.0) - 0.5));
    col += accent * band * 0.025;
    float glow = smoothstep(0.58, 0.0, length(centered - vec2(0.0, -0.36)));
    col += accent * glow * 0.10;
    col *= 1.0 - smoothstep(0.34, 0.78, length(centered)) * 0.35;
    COLOR = vec4(col, 1.0);
}
