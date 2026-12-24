// The rock of the two ways to the city in the cave seen by a torch (City/Game/Hollow/WaysLaid.cs): level beds with their seams, the hollows a current left,
// broken faces, dripstone, mud, water that lies on it and shines, and stone that hands have polished. Its patterns are three sheets made once
// (CavePatterns.cs), laid in the hall's own metres from three sides; what is where each corner says (WaysCorner). It is lit by the light laid in it, by the
// lamps in hands with the little their light comes back off the walls, and by the day where it reaches. It is only ever drawn in a dark place, so it has no
// other form: the open land's rock is BrokenCliff.shader.
Shader "Boat/Cave Rock"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/Air.hlsl"

        float3 CaveWay(float4 way) { return normalize(way.xyz * 2.0 - 1.0 + float3(0.0, 1e-5, 0.0)); }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #define DARK_PLACES
            #include "../../../World/Shaders/FireLight.hlsl"
            #define DARK_HAND_SHADOW FireLightShadow
            #include "../../../Air/Shaders/DarkPlaces.hlsl"
            #include "CaveStone.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 look : COLOR;
                float4 way : TEXCOORD0;
                float4 work : TEXCOORD1;
                DARK_CORNER
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 place : TEXCOORD2;
                half4 look : TEXCOORD3;
                half4 work : TEXCOORD4;
                half4 darkLight : TEXCOORD5;
                half4 darkFrom : TEXCOORD6;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = CaveWay(input.way);
                o.place = input.positionOS.xyz + (TransformObjectToWorld(float3(0.0, 0.0, 0.0)) - _CaveMiddle.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.look = input.look;
                o.work = input.work;
                DarkLaid(input.darkFirst, input.darkSecond, input.darkWay, input.darkThrown, _MainLightColor.rgb, o.darkLight, o.darkFrom);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS, toEye = _WorldSpaceCameraPos - p;
                float far = length(toEye);
                float3 view = toEye / max(far, 1e-3), n = normalize(input.normalWS);
                CaveStone stone = CaveStoneOf(input.place, n, input.look, input.work, far);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                DarkHere dark = DarkOf(input.darkLight, input.darkFrom, p, n, stone.bent, light.color, 0.0);
                half open = input.look.b;
                half3 day = light.color * (saturate(dot(stone.bent, light.direction)) * light.shadowAttenuation * smoothstep(0.02, 0.25, dark.sky)) + SampleSH(stone.bent) * dark.sky;
                half3 lit = (day + dark.lamps) * (0.45 + 0.55 * open);
                half3 shine = (SampleSH(reflect(-view, stone.film)) * dark.sky + dark.lamps * 0.5) * (0.03 + 0.35 * pow(1.0 - saturate(dot(view, stone.film)), 4.0));
                int many = min((int)_HandLamps, 8);
                [loop] for (int i = 0; i < many; i++)
                {
                    float3 to = _HandLampAt[i].xyz - p;
                    float far2 = dot(to, to), away = sqrt(far2);
                    half shade = 1.0;
                    half3 one = HandLampOne(i, p, stone.bent) * ((far2 + DarkHandWide2) / (far2 + CaveSoft)), strong = _HandLampOf[i].rgb;
                    [branch] if (_HandLampOf[i].w > 0.5 && far2 < 256.0) shade = DARK_HAND_SHADOW(_HandLampAt[i].xyz, p, GetNormalizedScreenSpaceUV(input.positionCS));
                    float edge = saturate(1.0 - away / _HandLampAt[i].w);
                    lit += one * shade + strong * (CaveBack * open * edge * exp(-away * 0.2) / (1.4 + 0.3 * far2));
                    float3 between = normalize(to / max(away, 1e-3) + view);
                    float sharp = lerp(18.0, 90.0, stone.wet), gloss = pow(saturate(dot(stone.film, between)), sharp) * (sharp + 8.0) / 42.0;
                    half thrown = 0.04 + 0.5 * pow(1.0 - saturate(dot(view, stone.film)), 4.0);
                    shine += strong * (shade * edge * gloss * saturate(dot(n, to) * 6.0) * thrown / (far2 + 0.12));
                }
                half3 colour = (stone.colour * lit + shine * stone.gloss) * (front ? 1.0 : 0.02);
                return half4(DarkAired(colour, Aired(colour, p), p, dark.sky), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(float4 at : POSITION, float4 way : TEXCOORD0) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(at.xyz);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, CaveWay(way), toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Vert(float4 at : POSITION) : SV_POSITION { return TransformWorldToHClip(WorldBent(TransformObjectToWorld(at.xyz))); }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(float4 at : POSITION, float4 way : TEXCOORD0)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(TransformObjectToWorld(at.xyz)));
                o.normalWS = CaveWay(way);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target { return half4(normalize(input.normalWS), 0.0); }
            ENDHLSL
        }
    }
}
