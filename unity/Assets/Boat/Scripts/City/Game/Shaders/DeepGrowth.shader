// What grows and lies in the city under the sea (brief 361): corals, sponges, weed, jars, lamps, each shape made once (DeepShapes.cs) and laid many at a draw, standing by its own place, its
// colour, its lean and the light laid on it. A corner says how much of the thing's own colour it has (red), how far it goes pale at the tips (green) and how far it gives to the water (blue).
// _DeepForm: 1 a brain's grooves, 2 to 5 and 7 the bumps of the others, 6 a fan's lace. _DeepKind: 1 kelp, leaning the way its street runs; 2 a lamp, that glows; 3 a fish.
// Lit and seen by DeepLit.hlsl.
Shader "Boat/Deep Growth"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../World/Shaders/EffectClock.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"

        float _DeepKind, _DeepForm;

        UNITY_INSTANCING_BUFFER_START(DeepOnes)
            UNITY_DEFINE_INSTANCED_PROP(float4, _DeepColour)
            UNITY_DEFINE_INSTANCED_PROP(float4, _DeepLight)
            UNITY_DEFINE_INSTANCED_PROP(float4, _DeepLean)
        UNITY_INSTANCING_BUFFER_END(DeepOnes)

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 tint : COLOR;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        float3 SwaysHere(float3 p, float t)
        {
            return float3(sin(t * EffectTurns(0.9) + p.x * 0.6 + p.y * 0.8) * 0.34, sin(t * EffectTurns(1.3) + p.x) * 0.06, cos(t * EffectTurns(0.75) + p.z * 0.6 + p.y * 0.7) * 0.34);
        }

        float3 DeepStood(Attributes input, float t)
        {
            float4 lean = UNITY_ACCESS_INSTANCED_PROP(DeepOnes, _DeepLean);
            float3 q = input.positionOS.xyz, foot = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
            float gives = input.tint.b, size = length(TransformObjectToWorldDir(float3(0.0, 1.0, 0.0), false));
            [branch] if (_DeepKind > 0.5 && _DeepKind < 1.5)
            {
                float beat = t * EffectTurns(0.8) + lean.w;
                float3 p = TransformObjectToWorld(q);
                p += lean.xyz * (size * 0.62 * gives * gives) + float3(sin(beat + gives * 2.6), 0.0, cos(beat + gives * 2.2)) * (0.075 * size * gives);
                p.y -= size * 0.2 * gives * gives * length(lean.xyz);
                return p;
            }
            [branch] if (_DeepKind > 2.5)
            {
                q.x += sin(t * EffectTurns(9.0) + lean.w - q.z * 5.0) * 0.09 * gives;
                return TransformObjectToWorld(q);
            }
            q += gives * 0.12 * float3(sin(t * EffectTurns(1.1) + foot.x + q.y * 3.0) * 0.6, 0.0, cos(t * EffectTurns(0.9) + (foot.z + foot.x) * 0.35 + q.y * 2.0) * 1.3);
            return TransformObjectToWorld(q) + max(length(lean.xyz) - 1.02, 0.0) * SwaysHere(foot, t);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "DeepLit.hlsl"
            #include "DeepGrain.hlsl"

            static const float LampGlows = 2.6;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 own : TEXCOORD2;
                half4 colour : TEXCOORD3;
                half4 light : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);
                o.positionWS = DeepStood(input, _EffectTime);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.own = input.positionOS.xyz;
                float3 colour = UNITY_ACCESS_INSTANCED_PROP(DeepOnes, _DeepColour).rgb;
                o.colour = half4(lerp(colour * input.tint.r, float3(0.95, 0.9, 0.78), input.tint.g * 0.7), input.tint.b);
                o.light = UNITY_ACCESS_INSTANCED_PROP(DeepOnes, _DeepLight);
                o.light.a *= 0.55 + 0.45 * input.tint.r;
                return o;
            }

            float Grooves(float3 q, float seen, out float3 slope)
            {
                float3 p = q * 15.0, b = float3(1.7, 1.5, 1.7);
                float3 a = float3(p.x * b.x + 2.2 * sin(p.y * 0.7), p.y * b.y + 2.0 * sin(p.z * 0.9 + 1.0), p.z * b.z + 2.1 * sin(p.x * 0.8 + 2.0)), c = cos(a);
                float v = sin(a.x) + sin(a.y) + sin(a.z), m = abs(v), t = saturate(m / 0.8);
                float3 d = float3(c.x * b.x + c.z * 1.68 * cos(p.x * 0.8 + 2.0), c.x * 1.54 * cos(p.y * 0.7) + c.y * b.y, c.y * 1.8 * cos(p.z * 0.9 + 1.0) + c.z * b.z);
                slope = d * (sign(v) * 1.8 * t * (1.0 - t) * seen);
                return lerp(0.75, t * t * (3.0 - 2.0 * t), seen);
            }

            float Lace(float3 own, float gives, float footprint)
            {
                float r = length(own.xy), turn = atan2(own.x, max(own.y + 0.06, 1e-4));
                float2 at = float2(turn * 0.8, r * 0.42 + 0.03 * sin(turn * 9.0)) * 15.0;
                float hole = DeepCups(float3(at, 2.0)).w, far = saturate(footprint * 9.0 - 0.25);
                clip(gives > 0.02 ? min(0.5 + 0.8 * DeepNoise(float3(turn * 1.7, r * 0.4, 1.0)).w - r, lerp(0.46, 1.02, far) - hole) : 1.0);
                return 1.12 - 0.5 * hole + 0.25 * smoothstep(0.55, 0.95, r);
            }

            float3 Bumps(float3 own, float form, float footprint, inout float3 albedo)
            {
                float3 by = form < 2.5 ? 30.0 : form < 3.5 ? 18.0 : form < 4.5 ? float3(9.0, 22.0, 9.0) : form < 5.5 ? float3(26.0, 8.0, 26.0) : 11.0;
                float seen = DeepFades(footprint, max(by.x, by.y)), high = form < 2.5 ? 0.3 : form < 3.5 ? 0.4 : form < 4.5 ? 0.12 : form < 5.5 ? 0.3 : 0.05;
                bool plain = form > 3.5 && form < 4.5 || form > 6.5;
                float4 b = plain ? DeepNoise(own * by) : DeepCups(own * by);
                albedo *= lerp(1.0, form > 6.5 ? 0.9 + 0.2 * b.w : 0.62 + 0.68 * b.w, seen);
                return b.xyz * (high * seen);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 p = input.positionWS, n = normalize(input.normalWS), albedo = SRGBToLinear(max(input.colour.rgb, 0.0));
                n *= dot(n, _WorldSpaceCameraPos - p) < 0.0 ? -1.0 : 1.0;
                [branch] if (_DeepKind > 1.5 && _DeepKind < 2.5)
                    return half4(DeepSeen(albedo * (LampGlows * (0.35 + 0.65 * DeepFedAt(p))), p), 1.0);
                bool kelp = _DeepKind > 0.5 && _DeepKind < 1.5;
                bool lace = _DeepForm > 5.5 && _DeepForm < 6.5, leafy = _DeepForm > 3.5 && _DeepForm < 4.5;
                float footprint = max(length(ddx(input.own)), length(ddy(input.own))), gives = kelp ? 0.92 : lace ? 0.5 : leafy ? 0.34 : 0.12;
                float3 slope = 0.0;
                [branch] if (_DeepForm > 0.5 && _DeepForm < 1.5) albedo *= 0.5 + 0.66 * Grooves(input.own, 1.0 - smoothstep(0.012, 0.045, footprint), slope);
                else if (lace) albedo *= Lace(input.own, input.colour.a, footprint);
                else if (_DeepForm > 1.5) slope = Bumps(input.own, _DeepForm, footprint, albedo);
                DeepSurface s;
                s.albedo = albedo;
                float3 turned = TransformObjectToWorldNormal(slope, false);
                s.n = DeepLeant(n, turned * (length(slope) / max(length(turned), 1e-4)));
                s.p = p;
                s.lamps = input.light.rgb;
                s.sky = input.light.a;
                s.gives = gives;
                s.shine = 0.06;
                s.sunHere = GetMainLight(TransformWorldToShadowCoord(p)).shadowAttenuation;
                s.pixel = (fwidth(p.x) + fwidth(p.z));
                return half4(DeepSeen(DeepLitThing(s), p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection, _LightPosition;

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 p = DeepStood(input, _EffectTime);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, TransformObjectToWorldNormal(input.normalOS), toLight)));
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile_instancing

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                o.positionCS = TransformWorldToHClip(WorldBent(DeepStood(input, _EffectTime)));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
