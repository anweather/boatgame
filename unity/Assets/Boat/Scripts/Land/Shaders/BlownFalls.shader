// The Evening Door's thin falls and their spray (#1660, LandPlan/BlownFalls.cs, whose sums these are number for number): a ribbon turned to the eye, narrow at a step's lip and
// wider the longer it has been in the air, torn into strands that run down it on the falls' clock, carried off by the wind and coming apart in it; and soft puffs, some where the
// water strikes, some drifting down the wind from a fall that is being blown away. One mesh, one draw, no texture.
Shader "Boat/Blown Falls"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #define AIR_LOOKS
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 corner : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float4 corner : TEXCOORD1; float2 thick : TEXCOORD2; };

            static const float Takes = 0.3, HoldsFor = 22.0, Narrow = 0.6, Widens = 0.42, Runs = 7.0;

            float _FallsClock;
            float4 _FallsWind;
            float _FallsWet;

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float3 Carried(float3 wind, float3 outward, float age)
            {
                wind.y = 0.0;
                wind -= outward * (0.9 * min(0.0, dot(wind, outward)));
                return wind * (age - (1.0 - exp(-Takes * age)) / Takes);
            }

            float Left(float wind, float age, float heavier)
            {
                float holds = HoldsFor + heavier;
                return 1.0 - saturate((wind * age - 0.3 * holds) / (0.7 * holds));
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 at = TransformObjectToWorld(v.positionOS.xyz), wind = _FallsWind.xyz * (1.0 - v.more.w);
                float age = v.more.x, blows = length(wind.xz), kind = v.corner.z, left = Left(blows, age, kind < 0.5 ? v.corner.w : 0.0);
                float runs = kind < 0.5 && v.more.z > 0.0 ? saturate((_FallsWet - frac(v.more.z)) * 5.0) : 1.0;
                at += Carried(wind, v.normalOS, age);
                o.corner = float4(v.corner.xy, kind, v.more.y);
                if (kind < 0.5)
                {
                    at.xz += v.normalOS.zx * float2(-1.0, 1.0) * (0.09 * age * sin(1.7 * _FallsClock - 0.21 * v.corner.y));
                    float3 across = normalize(cross(float3(0.0, 1.0, 0.0), _WorldSpaceCameraPos - at));
                    at += across * (v.corner.x * ((Narrow + Widens * age) * (1.0 - 0.78 * v.more.w) * (v.more.z >= 1.0 ? 0.55 : 1.0) * step(0.001, runs)));
                    o.thick = float2(left * runs, age);
                }
                else
                {
                    float turn = _FallsClock / v.more.z + v.more.y, life = frac(turn);
                    at += float3(wind.x, 0.0, wind.z) * (life * v.more.z * 0.75) * (kind > 1.5 ? 1.0 : 0.5) + float3(0.0, (kind > 1.5 ? -2.2 : 1.6) * life * v.more.z * 0.5, 0.0);
                    float size = v.corner.w * (0.5 + 1.1 * life);
                    at += (UNITY_MATRIX_V[0].xyz * v.corner.x + UNITY_MATRIX_V[1].xyz * v.corner.y) * size;
                    o.thick = float2(sin(3.1416 * life) * (kind > 1.5 ? 0.34 * saturate(blows * age / HoldsFor) : 0.5 * left), age);
                    o.corner.w = v.more.y + 0.137 * floor(turn);
                }
                o.world = at;
                o.positionCS = TransformWorldToHClip(WorldBent(at));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float thick;
                [branch] if (i.corner.z < 0.5)
                {
                    float across = i.corner.x * (Narrow + Widens * i.thick.y), run = i.corner.y - Runs * _FallsClock;
                    float strands = 0.6 * Noise(float2(3.1 * across, 0.09 * run)) + 0.4 * Noise(float2(7.3 * across + 5.0, 0.31 * run));
                    float veil = saturate(i.corner.w * 0.05);
                    strands = lerp(strands, 0.5 * Noise(float2(0.9 * across, 0.05 * run)) + 0.3 * Noise(float2(2.3 * across + 5.0, 0.08 * run)) + 0.2 * Noise(float2(5.1 * across, 0.17 * run)), veil);
                    float parted = lerp(0.12, 0.62, 1.0 - i.thick.x * exp2(-0.12 * i.thick.y));
                    float torn = smoothstep(parted, parted + lerp(0.3, 0.62, veil), strands);
                    thick = 0.72 * torn * (1.0 - i.corner.x * i.corner.x) * lerp(1.0, 0.75, saturate(0.3 * i.thick.y)) * saturate(3.0 * i.thick.x);
                }
                else
                {
                    float puff = saturate(1.0 - length(i.corner.xy));
                    thick = i.thick.x * puff * puff * (3.0 - 2.0 * puff) * saturate(0.25 + 1.4 * Noise(1.9 * i.corner.xy + 61.0 * frac(7.31 * i.corner.w)));
                }
                half3 lit = half3(0.88, 0.92, 0.94) * (SampleSH(half3(0, 1, 0)) * (1.0 + 0.6 * saturate(_FallsWet)) + _MainLightColor.rgb * 0.45);
                return half4(Aired(lit, i.world), saturate(thick));
            }
            ENDHLSL
        }
    }
}
