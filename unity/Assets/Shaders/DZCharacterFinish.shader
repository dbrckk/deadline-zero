// URP port of godot/shaders/character_finish.gdshader.
// Hero skin / armor / fabric finish: PBR albedo + tangent normal with detail normal blend,
// ORM AO/roughness/metallic, rim 0.18-0.30 (RIM/RIM_TINT equivalent), simple SSS fresnel,
// wetness roughness reduction and fabric anisotropy. Shared material driven (no per-instance copies).
Shader "DeadlineZero/DZCharacterFinish"
{
    Properties
    {
        _AlbedoTex("Albedo", 2D) = "white" {}
        _NormalTex("Normal", 2D) = "bump" {}
        _OrmTex("ORM (AO, Roughness, Metallic)", 2D) = "white" {}
        _Tint("Tint", Color) = (1, 1, 1, 1)
        _RimStrength("Rim Strength", Range(0.0, 1.0)) = 0.22
        _RimTint("Rim Tint", Range(0.0, 1.0)) = 0.35
        _DetailScale("Detail Scale", Float) = 4.0
        _DetailStrength("Detail Strength", Float) = 0.18
        _MicroStrength("Triplanar Micro Strength", Range(0.0, 1.0)) = 0.28
        _SssColor("SSS Color", Color) = (0.55, 0.20, 0.12, 1)
        _SssStrength("SSS Strength", Range(0.0, 1.0)) = 0.0
        _Wetness("Wetness", Range(0.0, 1.0)) = 0.0
        _FabricAnisotropy("Fabric Anisotropy", Range(0.0, 1.0)) = 0.0
        _Triplanar("Triplanar", Range(0.0, 1.0)) = 0.0
        _TriScale("Triplanar Scale", Float) = 3.0
        _Grunge("Grunge", Range(0.0, 1.0)) = 0.35
        _GrungeScale("Grunge Scale", Float) = 18.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"

            TEXTURE2D(_AlbedoTex);  SAMPLER(sampler_AlbedoTex);
            TEXTURE2D(_NormalTex);  SAMPLER(sampler_NormalTex);
            TEXTURE2D(_OrmTex);     SAMPLER(sampler_OrmTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _SssColor;
                float _RimStrength;
                float _RimTint;
                float _DetailScale;
                float _DetailStrength;
                float _MicroStrength;
                float _SssStrength;
                float _Wetness;
                float _FabricAnisotropy;
                float _Triplanar;
                float _TriScale;
                float _Grunge;
                float _GrungeScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float4 tangentWS : TEXCOORD3;
                float fogFactor : TEXCOORD4;
                float3 positionOS : TEXCOORD5;
                float3 normalOS : TEXCOORD6;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = normalInputs.normalWS;
                output.tangentWS = float4(normalInputs.tangentWS, input.tangentOS.w * GetOddNegativeScale());
                output.uv = input.texcoord;
                output.positionOS = input.positionOS.xyz;
                output.normalOS = input.normalOS;
                output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);
                return output;
            }

            float DzHash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float DzNoise3(float3 x)
            {
                float3 i = floor(x);
                float3 f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = DzHash31(i + float3(0.0, 0.0, 0.0));
                float n100 = DzHash31(i + float3(1.0, 0.0, 0.0));
                float n010 = DzHash31(i + float3(0.0, 1.0, 0.0));
                float n110 = DzHash31(i + float3(1.0, 1.0, 0.0));
                float n001 = DzHash31(i + float3(0.0, 0.0, 1.0));
                float n101 = DzHash31(i + float3(1.0, 0.0, 1.0));
                float n011 = DzHash31(i + float3(0.0, 1.0, 1.0));
                float n111 = DzHash31(i + float3(1.0, 1.0, 1.0));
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
                float2 uv = input.uv;
                float4 albedoUV = SAMPLE_TEXTURE2D(_AlbedoTex, sampler_AlbedoTex, uv) * _Tint;
                float3 nUV = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, uv), 1.0);
                float3 detailUV = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, uv * _DetailScale), 1.0);
                nUV = normalize(nUV + (detailUV - float3(0.0, 0.0, 1.0)) * _DetailStrength);
                float3 ormUV = SAMPLE_TEXTURE2D(_OrmTex, sampler_OrmTex, uv).rgb;

                // Object-space triplanar sampling for v3 GLBs exported without UVs.
                float3 triP = input.positionOS * max(_TriScale, 0.01);
                float3 triW = pow(abs(input.normalOS), 4.0);
                triW /= max(triW.x + triW.y + triW.z, 1e-4);
                float4 albX = SAMPLE_TEXTURE2D(_AlbedoTex, sampler_AlbedoTex, triP.zy);
                float4 albY = SAMPLE_TEXTURE2D(_AlbedoTex, sampler_AlbedoTex, triP.xz);
                float4 albZ = SAMPLE_TEXTURE2D(_AlbedoTex, sampler_AlbedoTex, triP.xy);
                float4 albedoTri = (albX * triW.x + albY * triW.y + albZ * triW.z) * _Tint;
                float3 ormX = SAMPLE_TEXTURE2D(_OrmTex, sampler_OrmTex, triP.zy).rgb;
                float3 ormY = SAMPLE_TEXTURE2D(_OrmTex, sampler_OrmTex, triP.xz).rgb;
                float3 ormZ = SAMPLE_TEXTURE2D(_OrmTex, sampler_OrmTex, triP.xy).rgb;
                float3 ormTri = ormX * triW.x + ormY * triW.y + ormZ * triW.z;
                float3 nTriX = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, triP.zy), 1.0);
                float3 nTriY = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, triP.xz), 1.0);
                float3 nTriZ = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, triP.xy), 1.0);
                float3 nTri = normalize(nTriX * triW.x + nTriY * triW.y + nTriZ * triW.z);
                // v12: second-scale triplanar micro-normal so procedural kits keep close-up detail.
                float3 microP = triP * max(_DetailScale, 1.0);
                float3 mX = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, microP.zy), 1.0);
                float3 mY = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, microP.xz), 1.0);
                float3 mZ = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, microP.xy), 1.0);
                float3 nTriMicro = normalize(mX * triW.x + mY * triW.y + mZ * triW.z);
                nTri = normalize(nTri + (nTriMicro - float3(0.0, 0.0, 1.0)) * _MicroStrength);
                float triSelect = step(0.5, _Triplanar);

                float4 albedo_sample = lerp(albedoUV, albedoTri, triSelect);
                float3 n = normalize(lerp(nUV, nTri, triSelect));
                float3 orm = lerp(ormUV, ormTri, triSelect);
                float ao = orm.r;
                float rough = clamp(orm.g - _Wetness * 0.22, 0.06, 1.0);
                float final_rough = clamp(rough - _FabricAnisotropy * 0.08, 0.06, 1.0);
                float metallic = clamp(orm.b, 0.0, 1.0);

                // Procedural macro grunge / wear breakup (object space, no extra textures).
                float gA = DzNoise3(input.positionOS * _GrungeScale);
                float gB = DzNoise3(input.positionOS * _GrungeScale * 2.7 + float3(11.3, 4.7, 2.1));
                float grunge = saturate(gA * 0.65 + gB * 0.35);
                albedo_sample.rgb *= lerp(1.0, 0.80 + 0.36 * grunge, _Grunge);
                final_rough = clamp(final_rough + (grunge - 0.5) * 0.24 * _Grunge, 0.06, 1.0);

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), 3.0);

                // Godot: EMISSION = sss_color * fresnel * sss_strength + vec3(rim_strength * 0.05) * fresnel
                // RIM = rim_strength; RIM_TINT = rim_tint are emulated as a view-dependent rim term.
                float3 rimColor = lerp(albedo_sample.rgb, float3(1.0, 1.0, 1.0), _RimTint);
                float3 emission = _SssColor.rgb * fresnel * _SssStrength
                    + float3(_RimStrength * 0.05, _RimStrength * 0.05, _RimStrength * 0.05) * fresnel
                    + rimColor * _RimStrength * fresnel;

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = normalWS;
                inputData.viewDirectionWS = viewDirWS;
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = input.fogFactor;
                inputData.bakedGI = SampleSH(normalWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask = half4(1.0, 1.0, 1.0, 1.0);

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = albedo_sample.rgb;
                surfaceData.metallic = metallic;
                surfaceData.specular = half3(0.0, 0.0, 0.0);
                surfaceData.smoothness = 1.0 - final_rough;
                surfaceData.normalTS = n;
                surfaceData.emission = emission;
                surfaceData.occlusion = ao;
                surfaceData.alpha = 1.0;

                half4 color = UniversalFragmentPBR(inputData, surfaceData);
                color.rgb = MixFog(color.rgb, input.fogFactor);
                return half4(color.rgb, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _SssColor;
                float _RimStrength;
                float _RimTint;
                float _DetailScale;
                float _DetailStrength;
                float _MicroStrength;
                float _SssStrength;
                float _Wetness;
                float _FabricAnisotropy;
                float _Triplanar;
                float _TriScale;
                float _Grunge;
                float _GrungeScale;
            CBUFFER_END

            struct ShadowAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct ShadowVaryings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            ShadowVaryings ShadowVert(ShadowAttributes input)
            {
                ShadowVaryings output = (ShadowVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
            #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
            #endif
                output.positionCS = positionCS;
                return output;
            }

            half4 ShadowFrag(ShadowVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
