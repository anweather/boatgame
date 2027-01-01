// The castle island's fresh waters (#1823): the pond, clear and a true mirror; the flooded fields over their mud; the streams that run and fall (_CastleRuns). What stands round it is
// found in the picture already drawn, the ray followed up through the depth picture; where that ends the sky's own light answers. A corner carries the bed's colour and in its share
// how clear it is.
Shader "Boat/Castle Water"
{
    Properties
    {
        _CastleRuns("Runs", Float) = 0
        _CastleDrinks("How much of each light a metre drinks, and how fast it hides what lies in it", Vector) = (0.55, 0.32, 0.42, 0.38)
        _CastleReach("How long its mirror's first step is, in metres", Float) = 0.15
        _CastleFades("How far aside of its middle running water ends, in metres", Float) = 10000
        _CastleThere("How much of it is there", Range(0.0, 1.0)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }
        ZWrite On
        Cull Off

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #pragma multi_compile_fragment _ LOW_HAZE
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #define _SHADOWS_SOFT 1
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "../../../Air/Shaders/CloudShadow.hlsl"
            #include "../../../Air/Shaders/GreatShadow.hlsl"
            #define AIR_LOOKS
            #include "../../../Air/Shaders/Air.hlsl"
            #include "../../../World/Shaders/EffectClock.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _CastleRuns, _CastleThere, _CastleReach, _CastleFades;
            float4 _CastleDrinks;
            CBUFFER_END
            static const float _CastleNight = 0.0;
            #include "CastleStuffs.hlsl"

            static const int MirrorSteps = 34, MirrorHalvings = 5;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 colour : COLOR;
                float2 laid : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 laid : TEXCOORD2;
                half4 colour : TEXCOORD3;
                float2 place : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.laid = input.laid;
                o.place = input.positionOS.xz;
                o.colour = half4(pow(abs(input.colour.rgb), 2.2), input.colour.a);
                return o;
            }

            float EyeDepth(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }

            float3 OnScreen(float3 at)
            {
                float4 clip = BentClip(at);
                float2 uv = clip.xy / clip.w * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y = 1.0 - uv.y;
                #endif
                return float3(uv, clip.w);
            }

            half4 Mirrored(float3 at, float3 way)
            {
                float reach = _CastleReach, along = 0.05, last = 0.0;
                [loop] for (int k = 0; k < MirrorSteps; k++)
                {
                    along += reach;
                    reach *= 1.13;
                    float3 seen = OnScreen(at + way * along);
                    if (seen.z <= 0.05 || any(seen.xy <= 0.0) || any(seen.xy >= 1.0)) break;
                    float behind = seen.z - EyeDepth(seen.xy);
                    if (behind > 0.0 && behind < 0.5 + 1.5 * (along - last))
                    {
                        float a = last, b = along;
                        [loop] for (int j = 0; j < MirrorHalvings; j++)
                        {
                            float mid = 0.5 * (a + b);
                            seen = OnScreen(at + way * mid);
                            if (seen.z > EyeDepth(seen.xy)) b = mid;
                            else a = mid;
                        }
                        seen = OnScreen(at + way * b);
                        float2 edge = min(seen.xy, 1.0 - seen.xy);
                        return half4(min(SampleSceneColor(seen.xy), 4.0), saturate(edge.x * 14.0) * saturate(edge.y * 10.0));
                    }
                    last = along;
                }
                return 0.0;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS, toEye = _WorldSpaceCameraPos - p;
                float far = length(toEye), clear = input.colour.a, t = _EffectTime;
                float3 view = toEye / max(far, 1e-3), n = float3(0.0, 1.0, 0.0), face = normalize(input.normalWS);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p)), sky = SampleSH(n), lit = sun * saturate(light.direction.y) + sky;
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS), tilt;
                float white = 0.0;
                if (_CastleRuns > 0.5)
                {
                    float steep = CastleStep(0.92, 0.62, face.y), pace = lerp(1.1, 2.6, steep), run = input.laid.y + t * pace;
                    float2 rope = float2(input.laid.x * 3.1 + 0.5 * CastleNoise(float2(input.laid.x * 2.0, input.laid.y * 0.6)), run * 0.9);
                    white = smoothstep(0.60, 0.86, CastleNoise(rope * float2(1.0, 0.8)) * 0.6 + CastleNoise(rope * float2(2.7, 2.1) + 11.0) * 0.45) * lerp(0.10, 1.0, steep);
                    white = max(white, smoothstep(0.66, 0.9, CastleNoise(float2(input.laid.x * 2.6, input.laid.y * 1.9 + 0.25)) * 1.1) * lerp(0.25, 0.7, steep));
                    tilt = CastleRipple(float2(input.laid.x * 3.0, run * 1.1), t) * lerp(0.18, 0.45, steep);
                    n = normalize(face + float3(tilt.x, 0.0, tilt.y));
                }
                else
                {
                    tilt = CastleRipple(input.place * 1.7, t * 0.4) * (0.012 + 0.022 * smoothstep(0.55, 0.8, CastleNoise(input.place * 0.05 + t * 0.03)));
                    n = normalize(float3(tilt.x, 1.0, tilt.y));
                }
                float3 way = reflect(-view, n);
                way.y = max(abs(way.y), 0.02);
                float ground = EyeDepth(uv), here = input.positionCS.w, deep = max(ground - here, 0.0) * max(view.y, 0.12) / max(dot(-view, -UNITY_MATRIX_V[2].xyz), 0.2);
                float2 bent = uv + tilt * saturate(deep) * 0.4 / max(here, 1.0);
                if (EyeDepth(bent) < here) bent = uv;
                half3 under = SampleSceneColor(bent), body = input.colour.rgb * lit;
                under = lerp(under * exp(-deep * _CastleDrinks.rgb), body, 1.0 - clear * exp(-deep * _CastleDrinks.w));
                half4 seen = Mirrored(p + float3(0.0, 0.02, 0.0), way);
                half3 above = lerp(SampleSH(way) * 1.05, seen.rgb, seen.a);
                float edge = lerp(0.12, 0.04, clear) + 0.90 * pow(1.0 - saturate(dot(view, n)), 3.6);
                half3 c = lerp(under, above, saturate(edge));
                c += sun * (pow(saturate(dot(way, light.direction)), 700.0) * 2.0);
                c = lerp(c, half3(0.62, 0.66, 0.66) * lit, white * 0.75);
                c = lerp(SampleSceneColor(uv), Aired(c, p), _CastleThere * saturate((_CastleFades - abs(input.laid.x)) * 0.2));
                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }
}
