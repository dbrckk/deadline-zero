// URP port of godot/shaders/floor_arena.gdshader (ArenaBuilder / Main._build_quarantine_floor_material).
// 72x72 floor at origin: 8x8 panel tiles with seams, warp, grime, patches, puddles, rain rings,
// procedural containment seal, NORMAL_MAP_DEPTH mix(0.55, 0.12, puddle), albedo clamp 0.008..0.48.
Shader "DeadlineZero/DZFloorArena"
{
    Properties
    {
        _AsphaltAlbedo("Asphalt Albedo", 2D) = "white" {}
        _AsphaltNormal("Asphalt Normal", 2D) = "bump" {}
        _AsphaltArm("Asphalt ARM", 2D) = "white" {}
        _ConcreteAlbedo("Concrete Albedo", 2D) = "white" {}
        _ConcreteNormal("Concrete Normal", 2D) = "bump" {}
        _ConcreteArm("Concrete ARM", 2D) = "white" {}
        _AsphaltRepeat("Asphalt Repeat", Float) = 14.0
        _ConcreteRepeat("Concrete Repeat", Float) = 8.0
        _CenterTint("Center Tint", Color) = (0.118, 0.086, 0.067, 1)
        _PerimeterTint("Perimeter Tint", Color) = (0.141, 0.063, 0.039, 1)
        _HazardColor("Hazard Color", Color) = (1.0, 0.42, 0.08, 1)
        _PuddleAmount("Puddle Amount", Float) = 0.06
        _Wetness("Wetness", Float) = 0.12
        _AccentEnergy("Accent Energy", Float) = 0.20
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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"

            TEXTURE2D(_AsphaltAlbedo);   SAMPLER(sampler_AsphaltAlbedo);
            TEXTURE2D(_AsphaltNormal);   SAMPLER(sampler_AsphaltNormal);
            TEXTURE2D(_AsphaltArm);      SAMPLER(sampler_AsphaltArm);
            TEXTURE2D(_ConcreteAlbedo);  SAMPLER(sampler_ConcreteAlbedo);
            TEXTURE2D(_ConcreteNormal);  SAMPLER(sampler_ConcreteNormal);
            TEXTURE2D(_ConcreteArm);     SAMPLER(sampler_ConcreteArm);

            CBUFFER_START(UnityPerMaterial)
                float4 _CenterTint;
                float4 _PerimeterTint;
                float4 _HazardColor;
                float _AsphaltRepeat;
                float _ConcreteRepeat;
                float _PuddleAmount;
                float _Wetness;
                float _AccentEnergy;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 texcoord : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float4 tangentWS : TEXCOORD3;
                float fogFactor : TEXCOORD4;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float value_noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                return value_noise(p) * 0.55 + value_noise(p * 2.03 + 11.7) * 0.28 + value_noise(p * 4.1 + 3.1) * 0.17;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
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
                float2 uv = input.uv;
                float t = _Time.y;

                float2 warp = float2(fbm(uv * 4.0 + 2.0), fbm(uv * 4.0 + 9.0)) - 0.5;
                float2 panel_uv = (uv + warp * 0.012) * 8.0;
                float2 panel_cell = floor(panel_uv);
                float2 local_uv = frac(panel_uv);
                float panel_edge_distance = min(min(local_uv.x, 1.0 - local_uv.x), min(local_uv.y, 1.0 - local_uv.y));
                float panel_edge = 1.0 - smoothstep(0.0, 0.018, panel_edge_distance);
                float panel_variation = hash21(panel_cell);
                float micro_variation = hash21(floor(uv * 260.0));
                float macro_a = hash21(floor(uv * 9.0) + float2(17.0, 9.0));
                float macro_b = hash21(floor(uv * 19.0) + float2(7.0, 19.0));
                float macro_variation = macro_a * 0.68 + macro_b * 0.32;
                float radial = distance(uv, float2(0.5, 0.5));
                float center_lift = 1.0 - smoothstep(0.10, 0.72, radial);
                float perimeter_heat = smoothstep(0.34, 0.72, radial);
                float patch_mask = smoothstep(0.32, 0.62, fbm(uv * 5.5 + 4.0));
                float grime = smoothstep(0.52, 0.88, fbm(uv * 9.0 + 21.0)) * 0.5 + smoothstep(0.68, 0.95, macro_variation) * 0.35;

                float2 auv = uv * _AsphaltRepeat;
                float2 cuv = uv * _ConcreteRepeat;
                float3 asphalt = SAMPLE_TEXTURE2D(_AsphaltAlbedo, sampler_AsphaltAlbedo, auv).rgb;
                float3 asphalt_arm_tex = SAMPLE_TEXTURE2D(_AsphaltArm, sampler_AsphaltArm, auv).rgb;
                float3 concrete = SAMPLE_TEXTURE2D(_ConcreteAlbedo, sampler_ConcreteAlbedo, cuv).rgb;
                float3 concrete_arm_tex = SAMPLE_TEXTURE2D(_ConcreteArm, sampler_ConcreteArm, cuv).rgb;
                float3 authored_surface = lerp(asphalt, concrete * float3(1.05, 1.0, 0.94), patch_mask);
                float3 arm = lerp(asphalt_arm_tex, concrete_arm_tex, patch_mask);

                float luma = dot(authored_surface, float3(0.2126, 0.7152, 0.0722));
                float stain = fbm(uv * 3.2 + 17.0);
                float3 tone = authored_surface * 0.40 + float3(luma, luma, luma) * 0.16;
                tone *= 0.93 + panel_variation * 0.07;
                tone *= 0.95 + micro_variation * 0.05;
                tone *= 1.0 - panel_edge * 0.20;
                tone *= 1.0 - grime * 0.34;
                tone *= 0.86 + stain * 0.30;
                tone = lerp(tone, _CenterTint.rgb, 0.32 * center_lift);
                tone += _PerimeterTint.rgb * perimeter_heat * 0.24;

                float hazard_band = smoothstep(0.46, 0.50, abs(frac(radial * 2.0 + fbm(uv * 12.0) * 0.02) - 0.5));
                tone += _HazardColor.rgb * 0.025 * hazard_band * (1.0 - smoothstep(0.2, 0.55, radial));

                // Central containment seal: rings + 6 spokes + gate arcs (procedural, no mesh/draw call).
                float seal_angle = atan2(uv.y - 0.5, uv.x - 0.5);
                float seal_r0 = (radial - 0.030) * 420.0;
                float seal_r1 = (radial - 0.042) * 360.0;
                float seal_ring = exp(-(seal_r0 * seal_r0));
                seal_ring += 0.65 * exp(-(seal_r1 * seal_r1));
                float spoke_mask = smoothstep(0.84, 0.97, abs(cos(seal_angle * 3.0)));
                spoke_mask *= smoothstep(0.016, 0.022, radial) * (1.0 - smoothstep(0.036, 0.042, radial));
                float gate_distance = abs(frac(seal_angle / 6.2831853 * 6.0 + 0.5) - 0.5);
                float gate_mask = (1.0 - smoothstep(0.04, 0.10, gate_distance));
                gate_mask *= smoothstep(0.050, 0.055, radial) * (1.0 - smoothstep(0.064, 0.070, radial));
                float seal_mask = saturate(seal_ring + spoke_mask * 0.85 + gate_mask * 0.55);
                float seal_breath = 0.88 + 0.12 * sin(t * 1.9);
                tone += _HazardColor.rgb * seal_mask * 0.040 * seal_breath;

                float puddle_noise = fbm(uv * 6.0 + float2(31.0, 8.0));
                float puddle = smoothstep(0.62, 0.72, puddle_noise) * _PuddleAmount / 0.34;
                puddle = clamp(puddle, 0.0, 0.78);
                float roughness = lerp(clamp(arm.g, 0.72, 0.97), 0.08, puddle);
                roughness = lerp(roughness, roughness * 0.80, _Wetness);
                tone = lerp(tone, float3(0.012, 0.015, 0.020) + tone * 0.25, puddle * 0.35);

                // Raindrop rings bloom inside standing water and fade as they expand.
                float2 ripple_uv = uv * 46.0;
                float2 ripple_cell = floor(ripple_uv);
                float2 ripple_local = frac(ripple_uv) - 0.5;
                float ripple_seed = hash21(ripple_cell);
                float2 ripple_center = (float2(hash21(ripple_cell + 3.1), hash21(ripple_cell + 7.7)) - 0.5) * 0.34;
                float ripple_phase = frac(t * (0.30 + ripple_seed * 0.28) + ripple_seed * 9.0);
                float ripple_radius = ripple_phase * 0.44;
                float ripple_ring = smoothstep(0.055, 0.0, abs(length(ripple_local - ripple_center) - ripple_radius));
                float ripple = ripple_ring * (1.0 - ripple_phase) * puddle * smoothstep(0.52, 0.72, ripple_seed);
                tone += float3(0.32, 0.48, 0.62) * ripple * 0.16;

                float3 albedo = clamp(tone, float3(0.008, 0.008, 0.008), float3(0.48, 0.48, 0.48));
                float metallic = lerp(clamp(arm.b * 0.35 + panel_variation * 0.04, 0.0, 0.25), 0.02, puddle);
                float final_roughness = clamp(roughness - ripple * 0.18, 0.04, 0.98);
                float occlusion = clamp(lerp(1.0, arm.r, 0.35), 0.72, 1.0);

                // NORMAL_MAP_DEPTH = mix(0.55, 0.12, puddle) ported as the blended tangent normal strength.
                float normal_depth = lerp(0.55, 0.12, puddle);
                float3 n_asphalt = UnpackNormalScale(SAMPLE_TEXTURE2D(_AsphaltNormal, sampler_AsphaltNormal, auv), 1.0);
                float3 n_concrete = UnpackNormalScale(SAMPLE_TEXTURE2D(_ConcreteNormal, sampler_ConcreteNormal, cuv), 1.0);
                float3 normalTS = normalize(lerp(n_asphalt, n_concrete, patch_mask));
                normalTS.xy *= normal_depth;
                normalTS = normalize(normalTS);

                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), 4.0);
                float3 emission = _HazardColor.rgb * _AccentEnergy * hazard_band * 0.10
                    + _HazardColor.rgb * _AccentEnergy * seal_mask * 0.24 * seal_breath
                    + _PerimeterTint.rgb * fresnel * _Wetness * 0.10
                    + float3(0.30, 0.46, 0.66) * ripple * _Wetness * 0.18;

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
                surfaceData.smoothness = 1.0 - final_roughness;
                surfaceData.normalTS = normalTS;
                surfaceData.emission = emission;
                surfaceData.occlusion = occlusion;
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
                float4 _CenterTint;
                float4 _PerimeterTint;
                float4 _HazardColor;
                float _AsphaltRepeat;
                float _ConcreteRepeat;
                float _PuddleAmount;
                float _Wetness;
                float _AccentEnergy;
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
