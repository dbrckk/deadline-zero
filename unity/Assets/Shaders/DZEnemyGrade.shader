// URP port of the inline enemy grade shader in godot/scripts/AssetLibrary.gd (_get_enemy_grade_shader).
// Quaternius atlas grading: body_tint, palette gray mix / fill emission, highlight compression,
// wear grade, rim 0.20-0.50, local hit flash, dissolve in the opaque pass (discard, no transparency).
// Per-instance values are set through MaterialPropertyBlock:
//   _WearGrade, _DeathDissolve, _HitSkinFlash, _HitWorldPosition.
Shader "DeadlineZero/DZEnemyGrade"
{
    Properties
    {
        _AlbedoTex("Albedo (Quaternius Atlas)", 2D) = "white" {}
        _NormalTex("Normal", 2D) = "bump" {}
        _UseNormalMap("Use Normal Map", Float) = 0.0
        _NormalScale("Normal Scale", Float) = 1.0
        _BodyTint("Body Tint", Color) = (0.5, 0.6, 0.5, 1)
        _PaletteGrayMix("Palette Gray Mix", Float) = 0.0
        _PaletteFillEmission("Palette Fill Emission", Float) = 0.0
        _HighlightStart("Highlight Start", Float) = 0.34
        _HighlightEnd("Highlight End", Float) = 0.82
        _HighlightFloor("Highlight Floor", Float) = 0.46
        _AuthoredRoughness("Authored Roughness", Float) = 0.84
        _AuthoredMetallic("Authored Metallic", Float) = 0.02
        _RimStrength("Rim Strength", Range(0.0, 1.0)) = 0.11
        _RimPower("Rim Power", Float) = 3.4
        _WearGrade("Wear Grade", Range(0.0, 1.0)) = 0.5
        _DeathDissolve("Death Dissolve", Range(0.0, 1.0)) = 0.0
        _HitSkinFlash("Hit Skin Flash", Range(0.0, 1.0)) = 0.0
        _HitWorldPosition("Hit World Position", Vector) = (0, 0, 0, 0)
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

            CBUFFER_START(UnityPerMaterial)
                float4 _BodyTint;
                float4 _HitWorldPosition;
                float _UseNormalMap;
                float _NormalScale;
                float _PaletteGrayMix;
                float _PaletteFillEmission;
                float _HighlightStart;
                float _HighlightEnd;
                float _HighlightFloor;
                float _AuthoredRoughness;
                float _AuthoredMetallic;
                float _RimStrength;
                float _RimPower;
                float _WearGrade;
                float _DeathDissolve;
                float _HitSkinFlash;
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
                output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float2 uv = input.uv;

                // Clip dying actors in the opaque depth pass (no transparent sorting).
                float dissolve_edge = 0.0;
                if (_DeathDissolve > 0.001)
                {
                    float grain = frac(sin(dot(floor(uv * 192.0), float2(12.9898, 78.233))) * 43758.5453);
                    if (grain < _DeathDissolve)
                    {
                        discard;
                    }
                    dissolve_edge = 1.0 - smoothstep(0.0, 0.07, grain - _DeathDissolve);
                }

                float4 authored = SAMPLE_TEXTURE2D(_AlbedoTex, sampler_AlbedoTex, uv);
                float source_luma = dot(authored.rgb, float3(0.2126, 0.7152, 0.0722));
                float3 graded_source = lerp(authored.rgb, float3(source_luma, source_luma, source_luma), _PaletteGrayMix);
                float3 base = graded_source * _BodyTint.rgb;
                float luma = dot(base, float3(0.2126, 0.7152, 0.0722));
                float compression = lerp(1.0, _HighlightFloor, smoothstep(_HighlightStart, _HighlightEnd, luma));
                float3 weathering_tint = lerp(float3(0.89, 0.96, 1.06), float3(1.08, 0.96, 0.84), _WearGrade);
                float3 albedo = min(base * compression * weathering_tint * 1.10, float3(0.90, 0.90, 0.90));

                float final_rough = clamp(max(_AuthoredRoughness, 0.82) + (0.5 - _WearGrade) * 0.08, 0.78, 0.98);
                float metallic = max(_AuthoredMetallic, 0.02);

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float fresnel = 1.0 - max(dot(normalWS, viewDirWS), 0.0);
                float rim = pow(fresnel, _RimPower) * _RimStrength;

                // Localized contact hit flash on the skinned mesh (world-space entry point).
                float ballistic_flash = 0.0;
                if (_HitSkinFlash > 0.001)
                {
                    float local_contact = 1.0 - smoothstep(0.10, 0.95, distance(input.positionWS, _HitWorldPosition.xyz));
                    ballistic_flash = _HitSkinFlash * (0.12 + 0.88 * local_contact);
                }

                float3 emission = _BodyTint.rgb * rim * lerp(0.88, 1.10, _WearGrade)
                    + _BodyTint.rgb * _PaletteFillEmission
                    + float3(0.90, 0.22, 0.035) * dissolve_edge * 1.1
                    + float3(0.92, 0.23, 0.045) * ballistic_flash * 0.78;

                float3 normalTS = float3(0.0, 0.0, 1.0);
                if (_UseNormalMap > 0.5)
                {
                    normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, uv), _NormalScale);
                }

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
                surfaceData.albedo = albedo;
                surfaceData.metallic = metallic;
                surfaceData.specular = half3(0.0, 0.0, 0.0);
                surfaceData.smoothness = 1.0 - final_rough;
                surfaceData.normalTS = normalTS;
                surfaceData.emission = emission;
                surfaceData.occlusion = 1.0;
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

            TEXTURE2D(_AlbedoTex);  SAMPLER(sampler_AlbedoTex);
            float3 _LightDirection;

            CBUFFER_START(UnityPerMaterial)
                float4 _BodyTint;
                float4 _HitWorldPosition;
                float _UseNormalMap;
                float _NormalScale;
                float _PaletteGrayMix;
                float _PaletteFillEmission;
                float _HighlightStart;
                float _HighlightEnd;
                float _HighlightFloor;
                float _AuthoredRoughness;
                float _AuthoredMetallic;
                float _RimStrength;
                float _RimPower;
                float _WearGrade;
                float _DeathDissolve;
                float _HitSkinFlash;
            CBUFFER_END

            struct ShadowAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct ShadowVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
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
                output.uv = input.texcoord;
                return output;
            }

            half4 ShadowFrag(ShadowVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                if (_DeathDissolve > 0.001)
                {
                    float grain = frac(sin(dot(floor(input.uv * 192.0), float2(12.9898, 78.233))) * 43758.5453);
                    if (grain < _DeathDissolve)
                    {
                        discard;
                    }
                }
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
