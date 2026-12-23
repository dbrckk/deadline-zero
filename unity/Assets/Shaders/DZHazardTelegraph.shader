// URP port of godot/shaders/hazard_telegraph.gdshader.
// Unshaded additive ground telegraph: outer/inner rings, progress fill, rotating sweep,
// chevrons, core ring, progress-gated sparks and blast disc. Driven by _Accent / _Progress /
// _Blast / _RadiusRatio (0.385) / _Clock.
Shader "DeadlineZero/DZHazardTelegraph"
{
    Properties
    {
        _Accent("Accent", Color) = (1.0, 0.42, 0.08, 1.0)
        _Progress("Progress", Range(0.0, 1.0)) = 0.0
        _Blast("Blast", Range(0.0, 1.0)) = 0.0
        _RadiusRatio("Radius Ratio", Float) = 0.385
        _Clock("Clock", Float) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "ForceNoShadowCasting" = "True"
        }
        Blend SrcAlpha One
        ZWrite Off
        ZTest LEqual
        Cull Off

        Pass
        {
            Name "Telegraph"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Accent;
                float _Progress;
                float _Blast;
                float _RadiusRatio;
                float _Clock;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.texcoord;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float progress = saturate(_Progress);
                float blast = saturate(_Blast);
                float radius_ratio = _RadiusRatio;
                float clock = _Clock;

                float2 p = uv * 2.0 - 1.0;
                float d = length(p);
                float outer_ring = smoothstep(0.022, 0.0, abs(d - radius_ratio));
                float inner_ring = smoothstep(0.010, 0.0, abs(d - radius_ratio * 0.72)) * 0.55;
                float fill = smoothstep(radius_ratio, radius_ratio * 0.86, d) * (0.06 + progress * 0.14);
                float ang = atan2(p.y, p.x) / 6.2831853;
                float sweep = smoothstep(0.06, 0.0, abs(frac(ang + clock * 0.18) - 0.5) * 0.8);
                float chevron = smoothstep(0.05, 0.0, abs(frac(d * 9.0 - clock * 1.6) - 0.5) - 0.32) * 0.22;
                float ring_core = smoothstep(0.006, 0.0, abs(d - radius_ratio)) * 1.4;
                float spark = step(0.965, frac(sin(dot(floor(uv * 90.0), float2(12.9898, 78.233)) + floor(clock * 12.0)) * 43758.5453)) * 0.5 * progress;
                float blast_disc = smoothstep(radius_ratio * 1.08, radius_ratio * 0.15, d) * blast;
                float alpha = outer_ring * (0.65 + 0.35 * progress) + inner_ring + fill + chevron + sweep * 0.22 + spark + blast_disc;

                float3 albedo = _Accent.rgb * (1.0 + blast * 1.8);
                float3 emission = _Accent.rgb * (ring_core * 2.2 + blast_disc * 2.6 + sweep * 0.8);
                float3 rgb = albedo + emission;
                float outAlpha = saturate(alpha * (1.0 - blast * 0.75)) * _Accent.a;
                return half4(rgb, outAlpha);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
