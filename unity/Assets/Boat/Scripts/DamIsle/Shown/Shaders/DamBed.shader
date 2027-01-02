// The bed the dam's lake leaves when it is let down (702, DamGround): silt that dries and cracks from the shore downward, stones and cobbles where the ground is steep, water weed laid flat, the
// pale ring the waves have washed, the old roads' stones, puddles and dark wet mud close over the water's edge. A corner's colour is its cover (road, silt, washed, how deep it lay); its place
// in the sheet how far within the ragged edge it lies.
Shader "Boat/Dam Bed"
{
    Properties
    {
        _DamLevel("How high the lake stands", Float) = 30
    }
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

        CBUFFER_START(UnityPerMaterial)
        float _DamLevel;
        CBUFFER_END
        static const float _CastleNight = 0.0;
        #include "../../../CastleIsle/Shown/Shaders/CastleStuffs.hlsl"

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

            float4 DamCracks(float2 g)
            {
                float2 i = floor(g), f = g - i, near = 0.0;
                float one = 9.0, two = 9.0, which = 0.0;
                for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 o = float2(float(x), float(y)), q = o + 0.5 + 0.86 * (float2(CastleGrain(i + o), CastleGrain(i + o + 71.0)) - 0.5) - f;
                        float d = dot(q, q);
                        if (d < one) { two = one; one = d; near = q; which = CastleGrain(i + o + 13.0); }
                        else if (d < two) two = d;
                    }
                return float4(near, sqrt(two) - sqrt(one), which);
            }

            float3 Painted(float3 at, float high, inout float3 n, float4 k, float far, out float wet)
            {
                float2 p = at.xz;
                float close = saturate(1.0 - far / 45.0), fromAfar = saturate(1.0 - far / 130.0), mid = CastleCloudy(p / 5.0), fine = CastleCloudy(p * 1.7 + 4.0),
                    tiny = lerp(0.5, CastleNoise(p * 19.0) * 0.6 + CastleNoise(p * 47.0) * 0.4, close);
                float over = high - _DamLevel, silt = saturate(k.g * 1.15 - 0.25 + (mid - 0.5) * 0.5);
                wet = CastleStep(0.9, 0.0, over + (fine - 0.5) * 0.7);
                float dried = CastleStep(0.15, 1.3, over + (mid - 0.5) * 0.9);
                float3 stone = lerp(float3(0.115, 0.108, 0.092), float3(0.262, 0.245, 0.205), CastleCloudy(p / 3.1 + 9.0)) * (0.72 + 0.5 * tiny);
                float4 g3 = DamCracks(p * 2.3 + 30.0), g4 = DamCracks(p * 5.9 + 11.0);
                float cobbles = CastleStep(0.40, 0.60, CastleCloudy(p / 4.3 + 61.0));
                float3 rubble = lerp(float3(0.12, 0.112, 0.095), float3(0.30, 0.28, 0.235), lerp(g3.w, g4.w, 0.4)) * lerp(0.35, 1.0, CastleStep(0.02, 0.22, min(g3.z,
                    g4.z + 0.1))) * (0.75 + 0.5 * tiny);
                stone = lerp(stone, rubble, cobbles * fromAfar);
                float2 bent = p + 0.35 * float2(CastleNoise(p * 1.1), CastleNoise(p * 1.1 + 40.0));
                float4 wide = DamCracks(bent * 1.35), small = DamCracks(bent * 4.6 + 3.0);
                float gape = lerp(0.03, 0.12, CastleNoise(p * 0.37 + 8.0)) * dried, crack = CastleStep(gape * 0.25, gape + 0.015, wide.z), hair = CastleStep(gape * 0.2,
                    gape * 0.8 + 0.02, small.z);
                float curl = CastleStep(0.02, 0.45, wide.z);
                float3 mud = lerp(float3(0.150, 0.132, 0.100), float3(0.245, 0.222, 0.172), saturate(0.30 * wide.w + 0.55 * mid + 0.25 * dried))
                    * (0.80 + 0.28 * fine) * lerp(1.0, 0.8 + 0.4 * tiny, close);
                mud *= lerp(1.0, lerp(0.16, 1.0, crack) * lerp(1.0, lerp(0.45, 1.0, hair), 0.7 * close) * lerp(1.10, 0.95, curl), dried * fromAfar);
                float2 rib = float2(p.x * 0.9 + p.y * 0.4, p.y * 0.9 - p.x * 0.4);
                mud *= 1.0 + 0.10 * (1.0 - dried) * sin(rib.x * 17.0 + 3.0 * CastleNoise(rib * 1.4)) * close;
                float3 weed = lerp(float3(0.040, 0.055, 0.020), float3(0.105, 0.112, 0.040), tiny) * (0.6 + 0.7 * CastleNoise(float2(rib.x * 3.0, rib.y * 14.0)));
                float laid = CastleStep(0.54, 0.70, CastleCloudy(p / 2.7 + 88.0) + 0.10 * (tiny - 0.5)) * CastleStep(0.05, 0.4, k.a);
                float3 c = lerp(stone, mud, CastleStep(0.30, 0.60, silt + (tiny - 0.5) * 0.25));
                c = lerp(c, lerp(weed, float3(0.165, 0.150, 0.085) * (0.6 + 0.6 * tiny), dried * 0.6), laid * 0.75);
                c = lerp(c, float3(0.33, 0.31, 0.26) * (0.72 + 0.5 * tiny) * (0.8 + 0.3 * mid), k.b * CastleStep(0.30, 0.62, fine) * 0.75);
                float3 road = lerp(float3(0.13, 0.12, 0.10), float3(0.29, 0.27, 0.225), g3.w) * lerp(0.3, 1.0, CastleStep(0.02, 0.18, g3.z)) * (0.8 + 0.4 * tiny);
                c = lerp(c, lerp(road, mud, 0.35 * CastleStep(0.4, 0.7, mid)), CastleStep(0.35, 0.65, k.r + (tiny - 0.5) * 0.3));
                float2 slope = silt * dried * close * (wide.xy * CastleStep(0.28, 0.02, wide.z) * 1.3 + small.xy * CastleStep(0.16, 0.0,
                    small.z) * 0.6) + (1.0 - silt) * close * cobbles * g3.xy * -1.1;
                n = normalize(n + float3(slope.x, 0.0, slope.y));
                float puddle = CastleStep(0.60, 0.70, CastleCloudy(p / 3.7 + 23.0)) * silt * (1.0 - CastleStep(0.4, 2.2, over));
                wet = max(wet, puddle);
                c *= lerp(1.0, 0.46, wet);
                n = normalize(lerp(n, float3(0.0, 1.0, 0.0), puddle * 0.9));
                return c;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                Ragged(i.place, i.more.z);
                float3 p = i.positionWS, n = normalize(i.normalWS);
                float far = length(_WorldSpaceCameraPos - p);
                float wet;
                float3 c = Painted(i.place, p.y, n, i.cover, far, wet), view = (_WorldSpaceCameraPos - p) / max(far, 1e-3);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 lit = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p) * saturate(dot(n, light.direction))) + SampleSH(n);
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
                float3 back = reflect(-view, n);
                half3 shone = SampleSH(float3(back.x, abs(back.y), back.z)) * (wet * (0.04 + 0.5 * pow(1.0 - saturate(dot(view, n)), 4.0)));
                return half4(Aired(c * lit + shone, p), 1.0);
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
