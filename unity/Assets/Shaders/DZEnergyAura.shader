// Deadline: Zero v5 — additive energy aura for overdrive / shields / holo shells.
// Object-space procedural noise + fresnel rim, pulsing brightness. No textures required.
Shader "DeadlineZero/DZEnergyAura"
{
    Properties
    {
        _Color("Color", Color) = (1, 0.78, 0.26, 0.55)
        _CoreColor("Core Color", Color) = (1, 0.92, 0.62, 1)
        _Intensity("Intensity", Float) = 1.8
        _NoiseScale("Noise Scale", Float) = 2.6
        _ScrollSpeed("Scroll Speed", Float) = 0.8
        _FresnelPower("Fresnel Power", Range(0.5, 6.0)) = 2.4
        _PulseSpeed("Pulse Speed", Float) = 2.0
        _Wobble("Wobble", Float) = 0.012
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "Aura"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Back
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _CoreColor;
                float _Intensity;
                float _NoiseScale;
                float _ScrollSpeed;
                float _FresnelPower;
                float _PulseSpeed;
                float _Wobble;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                float3 wobbled = input.positionOS.xyz + input.normalOS *
                    (sin(_Time.y * 3.1 + input.positionOS.x * 5.0 + input.positionOS.z * 4.0) * _Wobble);
                VertexPositionInputs positionInputs = GetVertexPositionInputs(wobbled);
                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            float Hash31(float3 p)
            {
                p = frac(p * 0.3183099 + float3(0.71, 0.113, 0.419));
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise3(float3 x)
            {
                float3 i = floor(x);
                float3 f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = Hash31(i + float3(0.0, 0.0, 0.0));
                float n100 = Hash31(i + float3(1.0, 0.0, 0.0));
                float n010 = Hash31(i + float3(0.0, 1.0, 0.0));
                float n110 = Hash31(i + float3(1.0, 1.0, 0.0));
                float n001 = Hash31(i + float3(0.0, 0.0, 1.0));
                float n101 = Hash31(i + float3(1.0, 0.0, 1.0));
                float n011 = Hash31(i + float3(0.0, 1.0, 1.0));
                float n111 = Hash31(i + float3(1.0, 1.0, 1.0));
                float nx00 = lerp(n000, n100, f.x);
                float nx10 = lerp(n010, n110, f.x);
                float nx01 = lerp(n001, n101, f.x);
                float nx11 = lerp(n011, n111, f.x);
                float nxy0 = lerp(nx00, nx10, f.y);
                float nxy1 = lerp(nx01, nx11, f.y);
                return lerp(nxy0, nxy1, f.z);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 n = normalize(input.normalWS);
                float3 v = normalize(_WorldSpaceCameraPos - input.positionWS);
                float fres = pow(saturate(1.0 - abs(dot(n, v))), _FresnelPower);

                float t = _Time.y;
                float3 samplePos = input.positionOS * _NoiseScale;
                float n1 = Noise3(samplePos + float3(0.0, -t * _ScrollSpeed, t * _ScrollSpeed * 0.35));
                float n2 = Noise3(samplePos * 2.1 + float3(t * _ScrollSpeed * 0.22, -t * _ScrollSpeed * 0.6, 0.0));
                float nz = saturate(n1 * 0.65 + n2 * 0.35);

                float pulse = 0.82 + 0.18 * sin(t * _PulseSpeed + input.positionOS.y * 4.0);
                float energy = saturate(fres * (0.55 + 0.65 * nz) + nz * 0.34 + 0.10) * pulse * _Intensity;
                float3 rgb = lerp(_Color.rgb, _CoreColor.rgb, saturate(fres * 0.75 + nz * 0.25)) * energy;
                float alpha = saturate((fres * 0.72 + nz * 0.48 + 0.10) * _Color.a);
                return half4(rgb, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
