// URP port of godot/shaders/projectile_trail.gdshader.
// Unshaded additive trail: trail_color + energy, soft tapered alpha along UV.y and across UV.x.
// Ally cyan (0.25, 0.9, 1.0, 0.9), hostile orange, colorblind amber via _TrailColor.
Shader "DeadlineZero/DZProjectileTrail"
{
    Properties
    {
        _TrailColor("Trail Color", Color) = (0.25, 0.9, 1.0, 0.9)
        _Energy("Energy", Float) = 2.4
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
            Name "Trail"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _TrailColor;
                float _Energy;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 texcoord : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.texcoord;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float along = smoothstep(0.0, 0.22, uv.y) * (1.0 - smoothstep(0.50, 1.0, uv.y));
                float across = 1.0 - abs(uv.x * 2.0 - 1.0);
                float core = pow(saturate(across), 1.6);
                float alpha = saturate(along * core) * _TrailColor.a;
                float3 glow = _TrailColor.rgb * _Energy;
                return half4(glow, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
