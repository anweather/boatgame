// The light the water itself sends back between the eye and the city under the sea (brief 361): a sheet just past the near plane that adds, over what is drawn, the sky's light left at each depth,
// the sun's shafts where no rock is in their way, and the lamps' glow, marched in _DeepSteps steps to what the depth picture holds, through one small volume that says how much sky and how much of
// the lamps each place in the water has (_DeepAir, DeepMade.Water). Where a look ends at the sea's face it lays its own blue over the game's, deeper than a few metres: alpha is what is kept of the
// picture beneath. The second pass is a soft round glow at each lamp.
Shader "Boat/Deep Veil"
{
    SubShader
    {
        Tags { "Queue" = "Transparent+100" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"
        #include "DeepLit.hlsl"
        ENDHLSL

        Pass
        {
            Name "Veil"
            Tags { "LightMode" = "UniversalForward" }
            Blend One SrcAlpha
            ZTest Always

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE3D(_DeepAir); SAMPLER(sampler_DeepAir);
            float4 _DeepAirLo, _DeepAirSize, _DeepAirPocket;
            float _DeepSteps;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                return o;
            }

            float4 AirAt(float3 p)
            {
                float3 q = (DeepOwn(p) - _DeepAirLo.xyz) / _DeepAirSize.xyz;
                float outside = step(1.0, q.z) + step(q.x, 0.0) + step(1.0, q.x);
                return outside > 0.0 ? float4(0.0, 0.0, 0.0, 1.0) : SAMPLE_TEXTURE3D_LOD(_DeepAir, sampler_DeepAir, saturate(q), 0);
            }

            float SunHere(float3 p, float open)
            {
                float4 at = TransformWorldToShadowCoord(p);
                float kept = GetMainLightShadowFade(p);
                return lerp(MainLightRealtimeShadow(at), smoothstep(0.25, 0.75, open), kept);
            }

            float3 FaceFromBelow(float3 p, float3 w, float3 sky, float3 sun)
            {
                float2 leans = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, p.xz / 37.0, 1.0).xy + 0.6 * SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, p.zx / 61.0, 1.0).xy;
                float facing = dot(w, normalize(float3(-leans.x * 0.32, 1.0, -leans.y * 0.32)));
                float window = smoothstep(0.62, 0.72, facing), bright = 0.75 + 0.35 * leans.x;
                return lerp(sky * 0.22 * bright, sky * 1.35 * bright + sun * 0.25 * pow(saturate(facing), 24.0), window);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 toward = input.world - _WorldSpaceCameraPos, w = normalize(toward), eye = _WorldSpaceCameraPos;
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float ahead = max(-mul((float3x3)UNITY_MATRIX_V, w).z, 1e-3), solid = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams) / ahead;
                float far = min(solid, DeepSeenTo);
                float toSky = w.y > 0.0 ? max(_SeaLevel - eye.y, 0.0) / max(w.y, 1e-4) : 1e6;
                bool skyward = toSky < solid;
                far = min(far, toSky);
                float dry = _DeepAirPocket.w < 0.5 ? 0.0 : w.y < 0.0 ? min(far, (eye.y - _DeepAirPocket.y) / -w.y) : far, wet = far - dry;
                Light light = GetMainLight();
                float3 sunWay = UnderSunWay(light.direction), sky = SampleSH(half3(0.0, 1.0, 0.0)) * SkyEnters, sun = DeepSun(light) * SkyEnters;
                float3 scatters = ClearSent * ClearLost * DeepClearer * DeepVeilMuch;
                float up = saturate(dot(w, sunWay)), level = saturate(dot(w, normalize(sunWay * float3(1.0, 0.42, 1.0))));
                float glow = pow(level, 4.0) * DeepGlowLevel + pow(up, 9.0) * DeepGlowToward;
                float spread = w.y > 0.0 ? 1.0 + 0.7 * w.y : lerp(1.0, 0.42, smoothstep(0.0, 0.9, -w.y));
                static const float3 lampBack = float3(DeepVeilLampRed, DeepVeilLampGreen, DeepVeilLampBlue);
                float jitter = InterleavedGradientNoise(input.positionCS.xy, 0), was = 0.0;
                float3 sum = 0.0;
                int steps = (int)_DeepSteps;
                [loop] for (int i = 0; i < steps; i++)
                {
                    float t = (i + 1.0) / steps, now = wet * (0.35 * t + 0.65 * t * t), step_ = now - was, mid = was + step_ * jitter;
                    was = now;
                    float3 p = eye + w * (dry + mid);
                    float4 air = AirAt(p);
                    float open = air.a;
                    float3 left = DeepLeft(_SeaLevel - p.y);
                    float shafts = lerp(1.0, DeepShafts(p, sunWay), DeepVeilShafts) * SunHere(p, open);
                    float under = lerp(DeepVeilUnderRock, 1.0, smoothstep(DeepVeilOpenFrom, DeepVeilOpenWhole, open));
                    float3 back = sky * (SkySent * spread * (DeepVeilSkyLeast + (1.0 - DeepVeilSkyLeast) * open * open))
                        + sun * (DeepVeilSun * spread * open * open + (DeepVeilSun + glow) * under * shafts);
                    sum += (back * left * scatters + air.rgb * air.rgb * lampBack * (DeepVeilLamps * DeepFedAt(p))) * DeepThrough(mid) * step_;
                }
                float over = skyward ? smoothstep(3.0, 7.0, _SeaLevel - eye.y) : 0.0;
                float3 face = over > 0.0 ? FaceFromBelow(eye + w * toSky, w, sky, sun) * DeepThrough(wet) : 0.0;
                return half4((sum * (skyward ? over : 1.0) + face * over) * _DeepGain.rgb, skyward ? 1.0 - over : 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Halo"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend One One
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 colour : COLOR;
                float2 corner : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 light : TEXCOORD0;
                float2 corner : TEXCOORD1;
                float3 at : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 at = TransformObjectToWorld(input.positionOS.xyz), toEye = _WorldSpaceCameraPos - at;
                float away = max(length(toEye), 1e-3), wide = min(1.0, away * 0.5);
                at += toEye / away * min(0.35, away * 0.5);
                float3 aside = (UNITY_MATRIX_V[0].xyz * input.corner.x + UNITY_MATRIX_V[1].xyz * input.corner.y) * wide;
                o.positionCS = TransformWorldToHClip(WorldBent(at + aside));
                o.light = input.colour.rgb * DeepThrough(away) * (1.0 + saturate(away / 12.0)) * smoothstep(0.3, 1.4, away);
                o.corner = input.corner;
                o.at = at;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float r = length(input.corner), soft = saturate(1.0 - r);
                float bright = soft * soft * 0.1 / (0.03 + r * r * 2.0);
                return half4(input.light * (bright * DeepHaloMuch * DeepFedAt(input.at)) * _DeepGain.rgb, 0.0);
            }
            ENDHLSL
        }
    }
}
