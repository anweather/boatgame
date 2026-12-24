// The people of the city under the sea (brief 361): many of one build in a draw, each stood by their act's rows of bones (DeepFolk.hlsl), painted by their family's pattern and what they feel
// (DeepSkin.hlsl, the page's own), and lit and seen as everything there is (DeepLit.hlsl), the lamps and the sky about them asked of the water's small volume (DeepAirAt.hlsl).
Shader "Boat/Deep Folk"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"
        #include "DeepFolk.hlsl"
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
            #pragma multi_compile_local _ _DEEP_BEATS
            #include "DeepLit.hlsl"
            #include "DeepAirAt.hlsl"
            #include "DeepSkin.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 at : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 rest : TEXCOORD2;
                float3 restNormal : TEXCOORD3;
                float3 ray : TEXCOORD4;
                float3 painted : TEXCOORD5;
                float2 uv : TEXCOORD6;
                nointerpolation float2 what : TEXCOORD7;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(FolkCorner input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, o);
                FolkStood s = FolkStands(input);
                o.at = s.at;
                o.positionCS = TransformWorldToHClip(WorldBent(s.at));
                o.normal = s.normal;
                o.rest = s.rest;
                o.restNormal = s.restNormal;
                o.ray = s.ray;
                o.painted = s.painted;
                o.uv = input.uv.xy;
                o.what = float2(s.part, s.hue);
                return o;
            }

            void Knows(int part, int hue)
            {
                [branch] if (part <= 2)
                {
                    float4 base = FolkLook(0), mark = FolkLook(1), edge = FolkLook(2), light = FolkLook(3), more = FolkLook(4), feels = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkFeels);
                    famBase = base.rgb;
                    famMark = mark.rgb;
                    famEdge = edge.rgb;
                    famLight = light.rgb;
                    famHow = float4(base.a, mark.a, edge.a, light.a);
                    famGloved = more.x;
                    famSeed = more.y;
                    feel[0] = saturate(1.0 - dot(feels, 1.0));
                    feel[1] = feels.x;
                    feel[2] = feels.y;
                    feel[3] = feels.z;
                    feel[4] = feels.w;
                    eyeRest = FolkLook(5).xyz;
                    irisHue = FolkLook(6).rgb;
                }
                float4 turns = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkTurns);
                skinClock = turns.w;
                lid = turns.z;
                gaze = turns.xy * float2(0.4, -0.4);
                #if defined(_DEEP_BEATS)
                beats = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkBeats).xyz;
                #endif
                for (int i = 0; i < 8; i++) hues[i] = i == hue || i < 2 || i == 3 ? FolkLook(8 + i).rgb : 0.0;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                int part = (int)(input.what.x + 0.5), hue = (int)(input.what.y + 0.5);
                Knows(part, hue);
                float3 p = input.at, n;
                float shine, sheen;
                skinWide = 14.0 * max(length(ddx(input.rest)), length(ddy(input.rest)));
                dusk = 0.35 + 0.65 * (1.0 - exp(min(_WorldSpaceCameraPos.y - _SeaLevel, 0.0) / 25.0));
                float4 here = DeepAirAt(p), beside = DeepAirAt(p + normalize(input.normal) * 1.3);
                DeepSurface s;
                s.albedo = DeepPainted(part, hue, p, input.normal, input.rest, input.restNormal, input.ray, input.painted, input.uv, n, shine, sheen);
                s.n = n;
                s.p = p;
                s.lamps = min((here.rgb * (0.62 + 0.38 * n.y) + max(beside.rgb - here.rgb, 0.0) * 1.5) * 1.3, 0.62);
                s.sky = 0.5 * (here.a + beside.a);
                s.gives = 0.12;
                s.shine = 0.05 + 0.1 * sheen;
                s.sunHere = GetMainLight(TransformWorldToShadowCoord(p)).shadowAttenuation;
                s.pixel = (fwidth(p.x) + fwidth(p.z));
                float3 own = s.albedo * shine * (0.25 * SampleSH(half3(0.0, 1.0, 0.0)) * DeepLeft(_SeaLevel - p.y) + 0.2);
                return half4(DeepSeen(DeepLitThing(s) + own, p), 1.0);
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

            float4 Vert(FolkCorner input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                FolkStood s = FolkStands(input);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - s.at);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(s.at, s.normal, toLight)));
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

            Varyings Vert(FolkCorner input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                FolkStood s = FolkStands(input);
                o.positionCS = TransformWorldToHClip(WorldBent(s.at));
                o.normalWS = s.normal;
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
