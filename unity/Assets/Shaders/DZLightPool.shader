// URP port of the inline light-pool shader in godot/scripts/Main.gd (_build_light_pool_decals).
// Additive radial pool decal (zoom 5.8 x 3.4 quads): falloff = pow(1 - smoothstep(0.08, 1, d), 2.2).
Shader "DeadlineZero/DZLightPool"
{
    Properties
    {
        _Tint("Tint", Color) = (0.08, 0.45, 0.70, 0.22)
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
            Name "LightPool"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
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
                float2 p = input.uv * 2.0 - 1.0;
                float d = length(p);
                float falloff = pow(1.0 - smoothstep(0.08, 1.0, d), 2.2);
                float3 albedo = _Tint.rgb;
                float3 emission = _Tint.rgb * falloff * 1.35;
                float alpha = falloff * _Tint.a;
                return half4(albedo + emission, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
