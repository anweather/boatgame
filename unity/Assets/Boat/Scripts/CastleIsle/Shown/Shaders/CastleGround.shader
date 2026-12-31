// The trodden, swept and dug ground of the castle island (#1823, CastleTreads), as its page paints it (tools/castle-page/page/shaders.js): pale earth, tended moss, turf, leaves under
// trees, sand, the streams' pebbles and the fallen petals, in the game's light. A corner's colour is its cover (trodden, leaves, sand, moss); its place in the sheet is petals,
// stream's bed and how far within the edge it lies, where it ends in ragged turf.
Shader "Boat/Castle Ground"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+1" "RenderPipeline" = "UniversalPipeline" }
        Cull Back

        HLSLINCLUDE
        #pragma target 4.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/CloudShadow.hlsl"
        #include "../../../Air/Shaders/GreatShadow.hlsl"
        #define AIR_LOOKS
        #include "../../../Air/Shaders/Air.hlsl"

        static const float _CastleNight = 0.0;
        #include "CastleStuffs.hlsl"

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 cover : COLOR;
            float3 more : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float3 place : TEXCOORD2;
            float3 more : TEXCOORD3;
            half4 cover : TEXCOORD4;
        };

        Varyings Vert(Attributes i)
        {
            Varyings o;
            float3 p = TransformObjectToWorld(i.positionOS.xyz), toEye = _WorldSpaceCameraPos - p;
            o.positionWS = p;
            o.positionCS = BentClip(p + toEye * min(0.0025, 0.25 / max(length(toEye), 1.0)));
            o.normalWS = TransformObjectToWorldNormal(i.normalOS);
            o.place = i.positionOS.xyz;
            o.more = i.more;
            o.cover = i.cover;
            return o;
        }

        void Ragged(float3 place, float within)
        {
            clip(within + (CastleNoise(place.xz * 1.3) - 0.5) * 0.35 + (CastleNoise(place.xz * 7.0) - 0.5) * 0.3 - 0.45);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #define _SHADOWS_SOFT 1
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP

            float CastlePetals(float2 p, float much) {
              float2 g = p * 25.0, i = floor(g), f = g - i - 0.5;
              float turned = CastleGrain(i + 5.0) * 6.283, c = cos(turned), s = sin(turned);
              f += (float2(CastleGrain(i + 31.0), CastleGrain(i + 57.0)) - 0.5) * 0.5;
              f = float2(f.x * c - f.y * s, f.x * s + f.y * c);
              return step(CastleGrain(i), much) * CastleStep(0.30, 0.22, length(f * float2(1.5, 1.0)));
            }
            float4 CastlePebbled(float2 g, float loose1) {
              float2 i = floor(g), f = g - i, near = float2(0.0, 0.0);
              float one = 9.0, two = 9.0, which = 0.0;
              for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++) {
                  float2 o = float2(float(x), float(y)), q = o + 0.5 + loose1 * (float2(CastleGrain(i + o), CastleGrain(i + o + 71.0)) - 0.5) - f;
                  float d = length(q);
                  if (d < one) { two = one; one = d; near = q; which = CastleGrain(i + o + 13.0); }
                  else if (d < two) two = d;
                }
              return float4(near, two - one, which);
            }

            float3 Painted(float3 at, float3 n, float4 k, float3 more, float far)
            {
                float2 p = at.xz;
                float close = clamp(1.0 - far / 45.0, 0.0, 1.0), big = CastleCloudy(p / 41.0), mid = CastleCloudy(p / 6.0), fine = lerp(0.5, CastleCloudy(p * 1.9),
                    clamp(1.0 - far / 260.0, 0.0, 1.0)), tiny = lerp(0.5, CastleNoise(p * 17.0) * 0.6 + CastleNoise(p * 43.0) * 0.4, close);
                float steep = 1.0 - n.y;
                float clump = CastleCloudy(p / 1.7 + 3.0), blade = lerp(0.5, CastleNoise(float2(p.x * 9.0 + p.y * 3.0, p.y * 27.0 - p.x * 5.0)), close);
                float3 grass = lerp(float3(0.045, 0.070, 0.020), float3(0.120, 0.135, 0.046), clamp(big * 0.8 + (mid - 0.5) * 0.9, 0.0, 1.0)) * (0.66 + 0.36 * fine + 0.40 * (blade - 0.4));
                grass = lerp(grass, float3(0.175, 0.150, 0.075) * (0.7 + 0.5 * blade), CastleStep(0.52, 0.74, CastleCloudy(p / 3.1 + 40.0)) * 0.55);
                grass *= lerp(0.62, 1.12, CastleStep(0.30, 0.60, clump));
                float3 litter = lerp(float3(0.060, 0.042, 0.026), float3(0.135, 0.098, 0.060), fine) * (0.6 + 0.8 * tiny);
                litter = lerp(litter, float3(0.036, 0.060, 0.018) * (0.7 + 0.8 * blade), CastleStep(0.42, 0.62, mid * 0.6 + clump * 0.4) * 0.8);
                float3 c = lerp(grass, litter, clamp(k.g * 1.25 - 0.1 + (mid - 0.5) * 0.35, 0.0, 1.0));
                float2 onRock = p + at.y * float2(0.23, 0.41);
                float nearRock = clamp(1.3 - far / 240.0, 0.0, 1.0), stain = CastleCloudy(float2(onRock.x * 0.31 + onRock.y * 0.1, onRock.y * 0.13 - onRock.x * 0.05) + 3.0),
                    speck = lerp(0.5, CastleNoise(onRock * 58.0), close);
                float3 rock = lerp(float3(0.120, 0.112, 0.102), float3(0.262, 0.240, 0.208), CastleCloudy(onRock / 7.0)) * (0.78 + 0.44 * CastleCloudy(onRock * 0.9 + 9.0));
                rock = lerp(rock, float3(0.235, 0.165, 0.105), CastleStep(0.55, 0.80, CastleCloudy(onRock / 4.3 + 60.0)) * 0.45);
                rock = lerp(rock, float3(0.058, 0.057, 0.052), CastleStep(0.48, 0.70, stain) * 0.62);
                rock *= lerp(1.0, 0.74 + 0.52 * speck, close);
                float2 bent = onRock + 0.9 * float2(CastleNoise(onRock * 0.16), CastleNoise(onRock * 0.16 + 50.0)) + 0.12 * float2(CastleNoise(onRock * 1.7), CastleNoise(onRock * 1.7 + 50.0));
                float one = abs(frac(dot(bent, float2(0.93, 0.36)) / 5.3) - 0.5) * 5.3, two = abs(frac(dot(bent, float2(-0.31, 0.95)) / 2.9 + 0.3) - 0.5) * 2.9;
                one += 1.4 * CastleStep(0.50, 0.60, CastleNoise(bent * 0.17 + 5.0));
                two += 1.4 * CastleStep(0.44, 0.54, CastleNoise(bent * 0.21 + 77.0));
                float thick1 = 0.035 + far * 0.0011, crack = CastleStep(thick1 * 0.3, thick1 + 0.05, min(one, two));
                rock *= lerp(1.0, lerp(0.42 + 0.4 * CastleStep(0.35, 0.65, CastleNoise(onRock * 0.6 + 21.0)), 1.0, crack), nearRock);
                float3 moss1 = lerp(float3(0.060, 0.074, 0.026), float3(0.150, 0.142, 0.062), fine);
                rock = lerp(rock, moss1 * (0.6 + 0.8 * tiny), CastleStep(0.50, 0.66, CastleCloudy(p / 2.3 + 9.0) + 0.16 * (1.0 - crack)) * CastleStep(0.72, 0.93, n.y) * 0.8);
                float bare = CastleStep(0.24, 0.36, steep + (mid - 0.5) * 0.24 + (clump - 0.5) * 0.10 + 0.05 * CastleStep(70.0, 100.0, at.y));
                c = lerp(c, rock, bare);
                float3 sand = lerp(float3(0.58, 0.53, 0.43), float3(0.74, 0.70, 0.60), fine) * (0.88 + 0.22 * tiny);
                c = lerp(c, sand, k.b);
                float wet = CastleStep(0.0 + 0.55, 0.0 + 0.05, at.y + (CastleNoise(p * 0.35) - 0.5) * 0.25);
                c *= lerp(1.0, 0.56, wet);
                float3 way = lerp(float3(0.27, 0.215, 0.150), float3(0.37, 0.305, 0.215), fine) * (0.80 + 0.28 * tiny);
                float2 bit = p * 34.0, ib = floor(bit), fb = bit - ib - 0.5 - (float2(CastleGrain(ib + 3.0), CastleGrain(ib + 8.0)) - 0.5) * 0.5;
                float stone1 = CastleStep(0.34, 0.22, length(fb)) * clamp(1.0 - far / 9.0, 0.0, 1.0);
                way *= lerp(1.0, 0.72 + 0.75 * CastleGrain(ib), stone1 * 0.8);
                way *= lerp(0.84, 1.0, CastleStep(0.55, 0.95, k.r));
                float edge = k.r + (mid - 0.5) * 0.25 + (tiny - 0.5) * 0.35 * close;
                c = lerp(c, way, CastleStep(0.35, 0.62, edge));
                float3 moss = lerp(float3(0.062, 0.094, 0.026), float3(0.128, 0.155, 0.052), fine) * (0.8 + 0.4 * tiny);
                c = lerp(c, moss, CastleStep(0.3, 0.7, k.a + (mid - 0.5) * 0.2) * (1.0 - CastleStep(0.35, 0.62, edge)));
                float brook = more.y;
                if (brook > 0.02) {
                  float4 g2 = CastlePebbled(p * 4.3, 0.8), g3 = CastlePebbled(p * 1.7 + 30.0, 0.8);
                  float big2 = step(0.62, g3.w), edge2 = lerp(g2.z, g3.z, big2), which = lerp(g2.w, frac(g3.w * 9.0), big2);
                  float3 stone2 = lerp(float3(0.085, 0.080, 0.070), float3(0.235, 0.215, 0.180), which) * lerp(0.25, 1.0, CastleStep(0.0, 0.22, edge2)) * (0.8 + 0.4 * tiny);
                  c = lerp(c, lerp(stone2, float3(0.13, 0.115, 0.085), 0.25 * fine), CastleStep(0.25, 0.6, brook + (tiny - 0.5) * 0.3) * (1.0 - CastleStep(0.35, 0.62, edge)));
                }
                float fallen = more.x * CastleStep(0.30, 0.72, CastleCloudy(p * 0.55 + 4.0)) * lerp(0.75, 0.42, CastleStep(0.3, 0.8, k.r)), bits = lerp(fallen * 0.5,
                    max(CastlePetals(p, fallen * 0.75), CastlePetals(p.yx * 1.13 + 9.0, fallen * 0.6)), clamp(1.4 - far / 16.0, 0.0, 1.0));
                c = lerp(c, float3(0.78, 0.52, 0.55) * (0.8 + 0.3 * tiny), clamp(bits, 0.0, 1.0) * 0.9);
                return c;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                Ragged(i.place, i.more.z);
                float3 p = i.positionWS, n = normalize(i.normalWS);
                float far = length(_WorldSpaceCameraPos - p), close = saturate(1.0 - far / 45.0);
                float3 c = Painted(i.place, n, i.cover, i.more, far);
                float2 q = i.place.xz * 5.0;
                n = normalize(n + float3(CastleNoise(q) - CastleNoise(q + float2(0.4, 0.0)), 0.0, CastleNoise(q) - CastleNoise(q + float2(0.0, 0.4))) * (0.5 * close));
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 lit = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p) * saturate(dot(n, light.direction))) + SampleSH(n) * clamp(1.0 - i.cover.g * 0.20, 0.4, 1.0);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = p;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light lamp = GetAdditionalLight(lightIndex, p);
                    lit += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction) * 0.75 + 0.25));
                LIGHT_LOOP_END
                #endif
                return half4(Aired(c * lit, p), 1.0);
            }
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

            half4 Frag(Varyings i) : SV_Target
            {
                Ragged(i.place, i.more.z);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                Ragged(i.place, i.more.z);
                return half4(normalize(i.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
