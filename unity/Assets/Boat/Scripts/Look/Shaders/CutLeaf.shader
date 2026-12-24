// Leaves with a drawn edge (#1709, -cut-leaves, World/CutLeaves.cs): a few flat pieces, each a spray of many leaves cut from one sheet (_CutSheet,
// Kit/SprayPaint.cs) and lit as one crown by the normals its shape gives it, with the light that comes through a leaf, the lamps' and the fires'. The
// outline is a half in the sheet's fourth channel, sharpened to a pixel's width and handed to the picture's samples (AlphaToMask); where a picture takes
// no samples it is a plain cut at the half. A spray seen edge on thins away, but for a taro leaf, which stands alone. The wind moves a bough with all
// that hangs on it (one slow wave through the crown), then each spray by its own looseness, then shivers the leaves within it. CUT_STOOD draws many
// plants from a buffer of their places as ForestTree.shader does; without it the pieces lie in the kit's own meshes. CUT_PALM is a palm's fronds, stood
// the same way: swept round its crown to leeward, moving one after another round it, their combs shining under the sun. Off, nothing is drawn with it
// and nothing else asks for it.
Shader "Boat/Cut Leaf"
{
    Properties
    {
        [NoScaleOffset] _CutSheet ("The sheet of sprays", 2D) = "black" {}
        _CutAloneFrom ("The first of its pictures that stands alone", Float) = 6
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #if defined(CUT_PALM)
        #define CUT_STOOD
        #endif
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../Look/Shaders/Sway.hlsl"
        #include "../../Look/Shaders/StandIn.hlsl"

        TEXTURE2D(_CutSheet);
        SAMPLER(sampler_CutSheet);
        float _CutAloneFrom;
        static const float CutSteps = 15.0, CutShivers = 0.035, CutHangs = 1.1, CutBoughs = 2.0;

        struct CutCorner
        {
            float3 at;
            float3 n;
            float2 uv;
            float open;
            float loose;
            half3 tint;
            float2 band;
        };

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            #if defined(CUT_STOOD)
            half4 color : COLOR;
            float4 cut : TEXCOORD2;
            float4 sway : TEXCOORD3;
            #else
            float2 cut : TEXCOORD0;
            #endif
        };

        #if defined(CUT_STOOD)
        StructuredBuffer<float4x4> _Trees;
        #endif
        #if defined(CUT_PALM)
        float4 _PalmCrown;
        #endif

        float CutTone(float3 p)
        {
            return 0.5 + 0.25 * sin(p.x * 1.9 + 1.3 * sin(p.z * 1.1)) + 0.25 * sin(p.z * 2.3 + p.y * 1.7);
        }

        CutCorner CutPlaced(Attributes input, uint id)
        {
            CutCorner c;
            float2 packed = input.cut.xy, whole = floor(packed);
            c.uv = packed - whole;
            c.open = whole.x / CutSteps;
            c.loose = whole.y / CutSteps;
            float2 way = SwayWay();
            #if defined(CUT_STOOD)
            float4x4 place = _Trees[id];
            float3 foot = float3(place._m03, place._m13, place._m23);
            #if defined(CUT_PALM)
            float3 lee = normalize(mul(float3(way.x, 0.0, way.y), (float3x3)place));
            float2 shiver = SwayShiver(float2(input.sway.z * 3.0 + input.sway.y * 4.0, input.sway.z * 5.0));
            float3 blown = SwayMoved(input.positionOS.xyz, input.sway, float4(_PalmCrown.xyz, SwayWayMark + input.cut.z), lee, float3(0.0, 1.0, 0.0), GrassGust(foot.xz), SwayTreePhase(foot.xz));
            blown.y += (shiver.x + shiver.y) * input.sway.y * input.sway.w * 0.35;
            c.at = mul(place, float4(blown, 1.0)).xyz;
            c.n = normalize(mul((float3x3)place, input.normalOS));
            c.band = StandInBand(place);
            c.tint = input.color.rgb * lerp(0.86, 1.14, frac(sin(dot(foot.xz, float2(12.9898, 78.233))) * 43758.5453));
            return c;
            #endif
            c.at = mul(place, float4(input.positionOS.xyz, 1.0)).xyz;
            c.n = normalize(mul((float3x3)place, input.normalOS));
            c.band = StandInBand(place);
            c.tint = input.color.rgb * lerp(0.86, 1.14, frac(sin(dot(foot.xz, float2(12.9898, 78.233))) * 43758.5453))
                * lerp(half3(0.9, 1.0, 1.08), half3(1.14, 1.0, 0.84), frac(sin(dot(foot.xz, float2(39.3467, 11.135))) * 24634.6345));
            float4 sway = float4(input.sway.x * length(float3(place._m01, place._m11, place._m21)), c.loose, input.sway.z, CutHangs);
            float turn = SwayTreePhase(foot.xz), high = saturate((c.at.y - foot.y) / 6.0);
            #else
            c.at = TransformObjectToWorld(input.positionOS.xyz);
            c.n = TransformObjectToWorldNormal(input.normalOS);
            c.band = float2(0.0, 1.0);
            c.tint = lerp(0.88, 1.12, CutTone(c.at * 0.8));
            float4 sway = float4(0.0, c.loose, dot(c.at, float3(1.1, 0.7, 0.9)), CutHangs);
            float turn = 0.0, high = 0.5;
            #endif
            c.at += SwayBough(c.at, turn, way) * (CutBoughs * high);
            c.at = SwayMoved(c.at, sway, float4(0.0, 0.0, 0.0, 0.0), float3(way.x, 0.0, way.y), float3(0.0, 1.0, 0.0), GrassGust(c.at.xz), turn);
            return c;
        }

        float2 CutShivered(float2 uv, float loose)
        {
            return uv + SwayShiver(uv.yx * float2(70.0, 90.0)) * (CutShivers * loose);
        }

        bool CutAlone(float2 uv)
        {
            return floor(uv.x * 4.0) + 4.0 * floor(uv.y * 2.0) >= _CutAloneFrom;
        }

        half CutEdge(half a, float2 uv, float3 at, float3 view)
        {
            float3 flat = cross(ddx(at), ddy(at));
            float facing = abs(dot(flat, view)) * rsqrt(max(dot(flat, flat), 1e-20));
            return CutAlone(uv) ? a : a - 0.5 * (1.0 - smoothstep(0.2, 0.52, facing));
        }

        half CutCover(half a)
        {
            return saturate((a - 0.5) / max(fwidth(a), 0.0001) + 0.5);
        }

        void CutHard(float2 uv)
        {
            clip(SAMPLE_TEXTURE2D(_CutSheet, sampler_CutSheet, uv).a - 0.5);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            AlphaToMask On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ CUT_STOOD CUT_PALM
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ LEAF_LIT
            #include "../../World/Shaders/FireLight.hlsl"
            #include "../../World/Shaders/LeafLight.hlsl"

            static const float CutWrap = 0.28, CutThrough = 0.3, CutToward = 0.3, CutSoft = 0.3, CutLets = 0.6, CutLeastSky = 0.32;
            static const float CutLeastDusk = 0.75, CutDuskFrom = 0.3, CutLeastSun = 0.1, CutLitThrough = 0.5, CutSkyThrough = 0.6;
            #if defined(CUT_PALM)
            static const float CutComb = 0.13;
            #endif

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 cut : TEXCOORD2;
                half3 tint : TEXCOORD3;
                nointerpolation float2 band : TEXCOORD4;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                CutCorner c = CutPlaced(input, id);
                Varyings o;
                o.positionWS = c.at;
                o.positionCS = BentClip(c.at);
                o.normalWS = c.n;
                o.cut = float4(c.uv, c.open, c.loose);
                o.tint = c.tint;
                o.band = c.band;
                return o;
            }

            half3 CutLamps(float3 p, float3 n, float4 positionCS)
            {
                half3 sum = half3(0.0, 0.0, 0.0);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = p;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light lamp = GetAdditionalLight(lightIndex, p);
                    sum += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction) * 0.65 + 0.35));
                LIGHT_LOOP_END
                #endif
                return sum;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                float3 p = input.positionWS;
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float2 uv = CutShivered(input.cut.xy, input.cut.w);
                half4 leaf = SAMPLE_TEXTURE2D(_CutSheet, sampler_CutSheet, uv);
                half a = CutEdge(leaf.a, uv, p, view), cover = CutCover(a);
                if (_AlphaToMaskAvailable < 0.5) cover = a >= 0.5 ? 1.0 : 0.0;
                clip(cover - 0.004);
                float3 n = normalize(input.normalWS);
                half open = input.cut.z;
                half3 albedo = leaf.rgb * input.tint;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p));
                float toSun = dot(n, light.direction), toward = saturate(-dot(view, light.direction));
                half face = saturate((toSun + CutWrap) / (1.0 + CutWrap));
                half through = saturate(0.35 - 0.65 * toSun) * CutThrough;
                half3 behind = half3(0.0, 0.0, 0.0);
                float low = saturate(1.0 - light.direction.y / CutDuskFrom), share = lerp(lerp(CutLeastSky, CutLeastDusk, low), 1.0, open);
                [branch] if (LeafLit())
                {
                    share = LeafSkyShare(share);
                    through *= CutLitThrough;
                    float3 toEye = LeafToEye(n, view);
                    if (LeafSeen(view, light.direction)) behind = LeafThrough(albedo, sun, SampleSH(-toEye), toEye, view, light.direction, CutLets, open);
                }
                else through += toward * toward * toward * CutToward;
                half most = max(max(albedo.r, albedo.g), max(albedo.b, 0.02));
                half3 glows = albedo * albedo / most;
                half3 sky = SampleSH(n) * share;
                half3 lit = albedo * (sun * (face * lerp(CutLeastSun, 1.0, open)) + sky
                    + CutLamps(p, n, input.positionCS) + FireLightOn(p, n, 0.5, _EffectTime))
                    + glows * sun * (through * lerp(0.35, 1.0, open))
                    + behind + glows * SampleSH(-n) * (CutSkyThrough * open * low);
                #if defined(CUT_PALM)
                float3 between = normalize(light.direction + view);
                half comb = saturate(dot(leaf.rgb, half3(1.6, 2.2, 0.5)) * 2.0);
                lit += sun * (CutComb * comb * open * pow(saturate(dot(n, between)), 14.0)) + SampleSH(reflect(-view, n)) * (0.025 * comb * open);
                #endif
                lit /= 1.0 + CutSoft * max(max(lit.r, lit.g), lit.b);
                half3 rgb = Aired(lit, p);
                return half4(rgb, cover);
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
            #pragma multi_compile_local _ CUT_STOOD CUT_PALM
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            static const float CutGaps = 0.5;

            float CutGap(float3 at, float3 toLight)
            {
                float2 p = (at.xz - toLight.xz * (at.y / max(toLight.y, 0.2))) * 2.3;
                float2 q = p + 0.45 * float2(sin(p.y * 1.7), sin(p.x * 1.3 + 0.8));
                return sin(q.x * 3.1) * sin(q.y * 2.7) + 0.5 * sin(q.x * 0.53 + q.y * 0.7) + 0.35 * sin(q.x * 6.1 + 2.0 * sin(q.y * 4.3)) + CutGaps;
            }

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                nointerpolation float2 band : TEXCOORD1;
                float4 at : TEXCOORD2;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                CutCorner c = CutPlaced(input, id);
                Varyings o;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - c.at);
                #else
                float3 toLight = _LightDirection;
                #endif
                float4 positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(c.at, c.n, toLight)));
                o.positionCS = positionCS;
                o.uv = c.uv;
                o.band = c.band;
                o.at = float4(c.at, CutAlone(c.uv) ? 0.0 : 1.0);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                CutHard(input.uv);
                if (input.at.w > 0.5) clip(CutGap(input.at.xyz, _LightDirection));
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ CUT_STOOD CUT_PALM

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                nointerpolation float2 band : TEXCOORD1;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                CutCorner c = CutPlaced(input, id);
                Varyings o;
                o.positionCS = BentClip(c.at);
                o.uv = c.uv;
                o.band = c.band;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                CutHard(input.uv);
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
            #pragma multi_compile_local _ CUT_STOOD CUT_PALM

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                nointerpolation float2 band : TEXCOORD2;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                CutCorner c = CutPlaced(input, id);
                Varyings o;
                o.positionCS = BentClip(c.at);
                o.normalWS = c.n;
                o.uv = c.uv;
                o.band = c.band;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                CutHard(input.uv);
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
