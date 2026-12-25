// The forest island seen from far off (B148, ForestBeacon): its coarse shape with the canopy on it, coloured by what it is (the dark forest, grey rock, black sand), lit by the sun and the sky, shaded by the clouds, sunk by the curve of the world and thinned by the air (Air.hlsl); past the camera's reach it is drawn nearer and smaller, so it looks the same from tens of kilometres. Across an island's hand-over (F40, FarShapes' handing-over material) it is drawn after the sea, blended, pulled toward the eye by _Pull of its distance so it lies over the island itself, its part under the sea left out, and faded by _FarLeft, over a great city laid there as over the rest of the island (F44). A great city's skyline beside it (FarShapes.Beside, F46) is drawn with it, from both sides (_Cull off: its crossed walls are single quads), and faded in by _FarLeft too, unpulled. A far shape taking another's place (#1672, FarGrown) carries the old one's height and colour (TEXCOORD0) and slope (TEXCOORD1), and is drawn between the two by _StillWas, how much of the old one is left, 0 for every other. A boat's block (BoatStandIns, F48) is drawn in it from 600 m in its LODGroup, cross-faded by the LoD dither (LOD_FADE_CROSSFADE), and past its LODGroup's last line by FarShapes as a far thing.
Shader "Boat/Far Island"
{
    Properties
    {
        [HideInInspector] _SrcBlend ("", Float) = 1
        [HideInInspector] _DstBlend ("", Float) = 0
        [HideInInspector] _ZWrite ("", Float) = 1
        [HideInInspector] _Pull ("", Float) = 0
        [HideInInspector] _FarLeft ("", Float) = 1
        [HideInInspector] _StillWas ("", Float) = 0
        [HideInInspector] _Cull ("", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../World/Shaders/LowSun.hlsl"
        #include "../../World/Shaders/LeafLight.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"

        float _SeaLevel;
        float _Pull, _FarLeft, _StillWas;

        float3 GrownFrom(float3 positionOS, float4 was)
        {
            return float3(positionOS.x, lerp(positionOS.y, was.x, _StillWas), positionOS.z);
        }

        float4 PulledClip(float3 trueWS)
        {
            float3 bent = EarthBent(trueWS);
            return TransformWorldToHClip(_WorldSpaceCameraPos + (bent - _WorldSpaceCameraPos) * (1.0 - _Pull));
        }

        void ClipBehindTheSea(float3 trueWS)
        {
            float2 flat = trueWS.xz - _WorldSpaceCameraPos.xz;
            float away = length(flat);
            float eye = EyeOver(_SeaLevel);
            float bentY = trueWS.y - WorldDrop(away);
            float below = (_WorldSpaceCameraPos.y - bentY) / max(away, 1.0);
            float met = SeaMetBy(below, eye);
            clip(met > 0.0 && met < away ? -1.0 : 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 was : TEXCOORD0;
                float3 wasNormal : TEXCOORD1;
                float3 leaf : TEXCOORD2;
                float3 shares : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                half4 color : COLOR;
                float3 trueWS : TEXCOORD1;
                half3 sunToo : TEXCOORD2;
                half3 skyToo : TEXCOORD3;
            };

            static const float CrownSunEven = 0.254, CrownSunUp = 0.152, CrownSunToward = 0.325, CrownNormalUp = 0.86, CrownSky = 0.92, CrownLets = 0.7, CrownOpen = 0.55, GrassLets = 0.5;

            void LitAsNear(float3 trueWS, float3 n, half3 ground, half3 leaf, float3 shares, out half3 sunToo, out half3 skyToo)
            {
                Light light = GetMainLight();
                float3 view = normalize(_WorldSpaceCameraPos - trueWS);
                float crownSun = saturate(CrownSunEven + CrownSunUp * light.direction.y + CrownSunToward * dot(view, light.direction));
                float3 crownNormal = normalize(view + float3(0.0, CrownNormalUp, 0.0));
                half3 bare = ground * (1.0 - shares.x);
                sunToo = light.color * (leaf * (crownSun * shares.x) + bare * LowSunGrazing(n, light.direction));
                skyToo = SampleSH(crownNormal) * leaf * (CrownSky * shares.x) - SampleSH(n) * bare * shares.z;
                if (LeafLit() && LeafSeen(view, light.direction))
                {
                    half3 dark = half3(0.0, 0.0, 0.0);
                    sunToo += LeafThrough(leaf, light.color, dark, view, view, light.direction, CrownLets * CrownOpen, 1.0) * shares.x
                        + LeafThrough(ground, light.color, dark, view, view, light.direction, GrassLets * shares.y, 1.0) * (1.0 - shares.x);
                }
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(GrownFrom(input.positionOS.xyz, input.was));
                o.trueWS = w;
                o.positionCS = PulledClip(w);
                o.normalWS = TransformObjectToWorldNormal(lerp(input.normalOS, input.wasNormal, _StillWas));
                o.color = half4(lerp(input.color.rgb, input.was.yzw, _StillWas), input.color.a);
                o.sunToo = half3(0.0, 0.0, 0.0);
                o.skyToo = half3(0.0, 0.0, 0.0);
                if (input.shares.x + input.shares.y + input.shares.z > 0.0)
                {
                    LitAsNear(w, normalize(o.normalWS), o.color.rgb, input.leaf, input.shares, o.sunToo, o.skyToo);
                    o.color.rgb *= 1.0 - input.shares.x;
                }
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                if (_Pull > 0.0) clip(input.trueWS.y - _SeaLevel);
                float3 n = normalize(input.normalWS);
                Light light = GetMainLight();
                float sunHere = CloudShadow(input.trueWS.xz);
                half3 lit = light.color * (saturate(dot(n, light.direction)) * sunHere) + SampleSH(n);
                return half4(AiredToward(DulledFar(input.color.rgb * lit + input.sunToo * sunHere + input.skyToo, input.trueWS, 1.0 - input.color.a), input.trueWS), _FarLeft);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            Cull [_Cull]
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct DepthVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
            };
            DepthVaryings Vert(float4 positionOS : POSITION, float4 was : TEXCOORD0)
            {
                DepthVaryings o;
                o.trueWS = TransformObjectToWorld(GrownFrom(positionOS.xyz, was));
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                return o;
            }
            half4 Frag(DepthVaryings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL, float4 was : TEXCOORD0, float3 wasNormal : TEXCOORD1)
            {
                Varyings o;
                o.trueWS = TransformObjectToWorld(GrownFrom(positionOS.xyz, was));
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.normalWS = TransformObjectToWorldNormal(lerp(normalOS, wasNormal, _StillWas));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Cap"
}
