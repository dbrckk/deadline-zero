// URP full-screen blit port of godot/shaders/post_grade.gdshader.
// Used by DzPostGradeFeature (ScriptableRendererFeature + ScriptableRenderPass).
// Preserves: aberration (<= 0.07), vignette, grain, bloom strength 0.15, saturation 1.14,
// colour grade, overdrive, damage flash, low health, weather modes, lightning, boss pressure,
// colorblind-safe tints and the reduced-flash pulse gate.
Shader "DeadlineZero/DZPostGrade"
{
    Properties
    {
        _Tint("Tint", Color) = (1, 1, 1, 1)
        _VignetteStrength("Vignette Strength", Range(0.0, 0.45)) = 0.28
        _GrainStrength("Grain Strength", Float) = 0.028
        _Aberration("Aberration", Range(0.0, 0.07)) = 0.0
        _DamageFlash("Damage Flash", Range(0.0, 1.0)) = 0.0
        _Pressure("Pressure", Range(0.0, 1.0)) = 0.0
        _LowHealth("Low Health", Range(0.0, 1.0)) = 0.0
        _LowHealthPulse("Low Health Pulse", Range(0.0, 1.0)) = 1.0
        _TimeOffset("Time Offset", Float) = 0.0
        _WeatherMode("Weather Mode", Float) = 0.0
        _WeatherIntensity("Weather Intensity", Float) = 0.30
        _WeatherSpeed("Weather Speed", Float) = 0.5
        _WeatherColor("Weather Color", Color) = (0.62, 0.78, 0.88, 1)
        _BossPressure("Boss Pressure", Float) = 0.0
        _ColorblindSafe("Colorblind Safe", Range(0.0, 1.0)) = 0.0
        _Overdrive("Overdrive", Range(0.0, 1.0)) = 0.0
        _BloomStrength("Bloom Strength", Float) = 0.16
        _FilmCurve("Film Curve", Range(0.0, 1.0)) = 0.65
        _BloomThreshold("Bloom Threshold", Range(0.0, 1.5)) = 0.58
        _WaveStrength("Wave Strength", Range(0.0, 1.0)) = 0.0
        _WaveRadius("Wave Radius", Range(0.0, 2.5)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Overlay"
        }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend Off

        Pass
        {
            Name "DzPostGrade"

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/GlobalSamplers.hlsl"

            TEXTURE2D_X(_BlitTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _WeatherColor;
                float _VignetteStrength;
                float _GrainStrength;
                float _Aberration;
                float _DamageFlash;
                float _Pressure;
                float _LowHealth;
                float _LowHealthPulse;
                float _TimeOffset;
                float _WeatherMode;
                float _WeatherIntensity;
                float _WeatherSpeed;
                float _BossPressure;
                float _ColorblindSafe;
                float _Overdrive;
                float _BloomStrength;
                float _FilmCurve;
                float _BloomThreshold;
                float _WaveStrength;
                float _WaveRadius;
            CBUFFER_END

            struct Attributes
            {
                uint vertexID : SV_VertexID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float hash13(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float w_hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float weather_cells(float2 uv, float t, float density, float rise, float size, float seed_gate)
            {
                float2 p = uv * float2(density, density * 1.35) + float2(0.0, t * rise);
                float2 cell = floor(p);
                float2 f = frac(p) - 0.5;
                float seed = w_hash(cell);
                float2 jitter = float2(w_hash(cell + 1.3), w_hash(cell + 4.7)) - 0.5;
                float shape = smoothstep(size, 0.0, length(f - jitter * 0.45));
                return shape * step(seed_gate, seed);
            }

            float weather_rain(float2 uv, float t)
            {
                float2 p = float2(uv.x * 58.0 + sin(uv.y * 9.0 + t * 0.7) * 0.035, uv.y * 1.25 + t * 2.3);
                float2 cell = floor(p);
                float2 f = frac(p);
                float seed = w_hash(cell);
                float column = smoothstep(0.10, 0.0, abs(f.x - 0.5));
                float streak = smoothstep(0.92, 0.45, f.y);
                return column * streak * step(0.86, seed);
            }

            half3 SampleScene(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                output.uv = GetFullScreenTriangleTexCoord(input.vertexID);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float t = _Time.y;
                float2 uv = input.uv;
                float2 centered = uv * 2.0 - 1.0;
                float edge = dot(centered, centered);

                // v11: expanding radial shockwave lens distortion (damage, boss phase, wave clear).
                if (_WaveStrength > 0.0001)
                {
                    float radius = sqrt(edge);
                    float ring = exp(-pow((radius - _WaveRadius) * 7.5, 2.0));
                    float2 waveDir = centered / max(radius, 0.0001);
                    uv += waveDir * ring * _WaveStrength * 0.035;
                    uv = clamp(uv, float2(0.001, 0.001), float2(0.999, 0.999));
                    centered = uv * 2.0 - 1.0;
                    edge = dot(centered, centered);
                }

                // Chromatic aberration (Godot: dir = centered * aberration * edge * 0.012).
                float2 dir = centered * _Aberration * edge * 0.012;
                float3 col;
                col.r = SampleScene(uv + dir).r;
                col.g = SampleScene(uv).g;
                col.b = SampleScene(uv - dir).b;
                col = pow(max(col, float3(0.0, 0.0, 0.0)), float3(0.99, 0.99, 0.99));

                // Bloom: Godot samples screen_tex mip 4; URP blit source has no mip chain, so a
                // 9-tap wide kernel reproduces the low-frequency bright pass (constant 0.52, 1.35).
                float3 bloomSample = SampleScene(uv);
                const float br = 0.012;
                bloomSample += SampleScene(uv + float2(br, 0.0));
                bloomSample += SampleScene(uv + float2(-br, 0.0));
                bloomSample += SampleScene(uv + float2(0.0, br));
                bloomSample += SampleScene(uv + float2(0.0, -br));
                bloomSample += SampleScene(uv + float2(br, br));
                bloomSample += SampleScene(uv + float2(-br, br));
                bloomSample += SampleScene(uv + float2(br, -br));
                bloomSample += SampleScene(uv + float2(-br, -br));
                bloomSample *= (1.0 / 9.0);
                float bloomLuma = dot(bloomSample, float3(0.2126, 0.7152, 0.0722));
                float bloomMask = saturate((bloomLuma - _BloomThreshold) * 2.6);
                float3 bloom = max(bloomSample - float3(_BloomThreshold, _BloomThreshold, _BloomThreshold), float3(0.0, 0.0, 0.0)) * bloomMask * 1.35;
                col += bloom * _BloomStrength * (1.0 - _Pressure * 0.15);

                col *= _Tint.rgb;
                float luma = dot(col, float3(0.2126, 0.7152, 0.0722));
                float3 shadows = float3(0.96, 0.99, 1.05);
                float3 highlights = float3(1.05, 1.0, 0.94);
                col *= lerp(shadows, highlights, smoothstep(0.08, 0.72, luma));
                col = (col - float3(0.45, 0.45, 0.45)) * 1.10 + float3(0.44, 0.44, 0.44);
                float vig = 1.0 - smoothstep(0.35, 1.55, edge) * _VignetteStrength;
                col *= vig;

                float overdrive_amount = saturate(_Overdrive);
                float od_pulse = lerp(1.0, 0.74 + 0.26 * sin(t * 3.6), _LowHealthPulse);
                col = lerp(float3(luma, luma, luma), col, clamp(1.14 - _Pressure * 0.12 + overdrive_amount * 0.06, 0.80, 1.18));
                col = lerp(col, float3(1.0, 0.70, 0.24), smoothstep(0.42, 1.5, edge) * overdrive_amount * od_pulse * 0.085);
                col += float3(0.55, 0.08, 0.04) * smoothstep(0.65, 1.6, edge) * _Pressure * 0.16;

                float3 damage_tint = lerp(float3(0.85, 0.08, 0.04), float3(1.0, 0.58, 0.08), _ColorblindSafe);
                col = lerp(col, damage_tint, clamp(_DamageFlash * smoothstep(0.15, 1.3, edge), 0.0, 0.55));

                float critical_pulse = lerp(1.0, 0.72 + 0.28 * sin(t * 4.6), _LowHealthPulse);
                float critical_mask = smoothstep(0.55, 1.55, edge) * _LowHealth * critical_pulse;
                float3 critical_tint = lerp(float3(0.78, 0.055, 0.025), float3(0.10, 0.55, 1.0), _ColorblindSafe);
                col = lerp(col, critical_tint, clamp(critical_mask * 0.34, 0.0, 0.42));

                float weather = 0.0;
                if (_WeatherMode > 2.5)
                {
                    weather = weather_rain(uv, t * _WeatherSpeed);
                }
                else if (_WeatherMode > 1.5)
                {
                    weather = weather_cells(uv, t * _WeatherSpeed, 18.0, -0.045, 0.20, 0.86) * 0.8
                            + weather_cells(uv, t * _WeatherSpeed * 1.4, 11.0, 0.025, 0.16, 0.91) * 0.55;
                }
                else if (_WeatherMode > 0.5)
                {
                    weather = weather_cells(uv, t * _WeatherSpeed, 15.0, -0.10, 0.13, 0.88)
                            + weather_cells(uv, t * _WeatherSpeed * 1.7, 9.0, -0.16, 0.10, 0.94) * 0.65;
                }
                else
                {
                    weather = weather_cells(uv, t * _WeatherSpeed, 9.0, -0.018, 0.26, 0.90) * 0.7;
                }
                float weather_mask = smoothstep(0.02, 0.25, 0.35 + 0.65 * edge);
                col += _WeatherColor.rgb * weather * _WeatherIntensity * weather_mask * 0.16;

                // Rare distant lightning only in the rain sector; disabled by reduced flashes.
                float lightning = 0.0;
                if (_WeatherMode > 2.5)
                {
                    float lt = t * 0.16 + 1.7;
                    float slot = floor(lt);
                    float phase = frac(lt);
                    float seed = w_hash(float2(slot, 3.7));
                    float strike = smoothstep(0.0, 0.015, phase) * (1.0 - smoothstep(0.035, 0.10, phase));
                    lightning = step(0.78, seed) * strike * _LowHealthPulse;
                }
                col += float3(0.52, 0.66, 0.92) * lightning * 0.075;

                float boss_edge = smoothstep(0.55, 1.55, edge);
                float boss_pulse = lerp(1.0, 0.62 + 0.38 * sin(t * (3.2 + _BossPressure * 1.3)), _LowHealthPulse);
                float3 boss_tint = lerp(float3(1.0, 0.32, 0.10), float3(1.0, 0.08, 0.16), clamp(_BossPressure - 1.0, 0.0, 1.0));
                float3 boss_tint_cb = lerp(float3(1.0, 0.64, 0.10), float3(0.28, 0.64, 1.0), clamp(_BossPressure - 1.0, 0.0, 1.0));
                boss_tint = lerp(boss_tint, boss_tint_cb, _ColorblindSafe);
                col = lerp(col, boss_tint, clamp(boss_edge * clamp(_BossPressure, 0.0, 2.0) * 0.075 * boss_pulse, 0.0, 0.18));

                float g = hash13(float3(input.positionCS.xy, floor((t + _TimeOffset) * 24.0))) - 0.5;
                col += g * _GrainStrength * (1.0 - luma * 0.55);

                // Filmic soft shoulder (ACES approximation, Narkowicz) blended by _FilmCurve.
                float3 aces = saturate((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14));
                float3 mapped = lerp(col, aces, saturate(_FilmCurve));
                return half4(clamp(mapped, float3(0.0, 0.0, 0.0), float3(1.0, 1.0, 1.0)), 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
