// The village fire's fuel (X38): with _Bed 1 a bed of coals on the ground under the flames, lumps glowing red to orange by their heat (FireHeat's ramp, _FireRamp) with dark ash between them, hottest in the middle and grey ash at its ragged rim; with _Bed 0 a charred log or stick, black and cracked, glowing in its cracks the nearer it is to the bed; the glow breathes slowly and goes out with _Burning 0, leaving the char lit by the sun, the sky and the fires' light (FireLight.hlsl).
Shader "Boat/Coals"
{
    Properties
    {
        _Bed ("Bed", Float) = 0
        _Burning ("Burning", Float) = 1
        _BedAt ("Bed at", Vector) = (0, 0, 0, 0.6)
        _Glows ("Glows", Float) = 3.5
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../World/Shaders/FireLight.hlsl"

            float _Bed;
            float _Burning;
            float4 _BedAt;
            float _Glows;
            TEXTURE2D(_FireRamp); SAMPLER(sampler_FireRamp);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float3 along : TEXCOORD2; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = BentClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normalOS);
                float3 scale = float3(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21), length(unity_ObjectToWorld._m02_m12_m22));
                o.along = v.positionOS.xyz * scale;
                return o;
            }

            float CoalHash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            float2 CoalHash2(float2 p)
            {
                return float2(CoalHash(p), CoalHash(p + 17.3));
            }

            float3 Cells(float2 p)
            {
                float2 n = floor(p), f = frac(p);
                float first = 8.0, second = 8.0, id = 0.0;
                [unroll] for (int j = -1; j <= 1; j++)
                [unroll] for (int i = -1; i <= 1; i++)
                {
                    float2 g = float2(i, j);
                    float2 o = CoalHash2(n + g);
                    float d = length(g + o - f);
                    if (d < first) { second = first; first = d; id = CoalHash(n + g + 5.1); }
                    else if (d < second) second = d;
                }
                return float3(first, second - first, id);
            }

            float CoalNoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(CoalHash(i), CoalHash(i + float2(1, 0)), f.x), lerp(CoalHash(i + float2(0, 1)), CoalHash(i + float2(1, 1)), f.x), f.y);
            }

            half3 Lit(float3 world, float3 n, half3 albedo)
            {
                Light sun = GetMainLight();
                half3 light = sun.color * saturate(dot(n, sun.direction)) + SampleSH(n);
                light += FireLightOn(world, n, 0.4, _EffectTime);
                return albedo * light;
            }

            half3 Ramp(float heat)
            {
                return SAMPLE_TEXTURE2D_LOD(_FireRamp, sampler_FireRamp, float2(saturate(heat), 0.5), 0).rgb;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normal);
                float t = _EffectTime;
                [branch] if (_Bed > 0.5)
                {
                    float2 q = i.world.xz - _BedAt.xz;
                    float r = length(q) / _BedAt.w;
                    float rim = r + (CoalNoise(q * 9.0) - 0.5) * 0.35;
                    clip(1.0 - rim);
                    float3 c = Cells(q * 11.0);
                    float lump = smoothstep(0.02, 0.12, c.y);
                    float fine = CoalNoise(q * 40.0 + c.z * 13.0);
                    float breath = 0.75 + 0.25 * sin(t * EffectTurns(0.7 + c.z) + c.z * 40.0);
                    float heat = saturate((1.05 - rim) * (0.55 + 0.5 * c.z) * breath * (0.6 + 0.4 * fine)) * lump * _Burning;
                    float ash = smoothstep(0.55, 0.95, rim) * (0.5 + 0.5 * fine);
                    half3 albedo = lerp(half3(0.03, 0.025, 0.022), half3(0.32, 0.3, 0.28), ash * (1.0 - heat));
                    half3 glow = Ramp(heat * 0.8) * smoothstep(0.05, 0.3, heat) * _Glows;
                    return half4(Lit(i.world, n, albedo) + glow, 1.0);
                }
                float h = saturate((i.world.y - _BedAt.y) / 0.9);
                float3 c = Cells(float2(i.along.y * 7.0, atan2(i.along.z, i.along.x) * 1.4));
                float crack = 1.0 - smoothstep(0.0, 0.07, c.y);
                float charred = smoothstep(1.3, 0.45, h + (CoalNoise(i.along.yx * 6.0) - 0.5) * 0.4);
                half3 bark = half3(0.2, 0.13, 0.08) * (0.7 + 0.3 * CoalNoise(i.along.xy * 30.0));
                half3 albedo = lerp(bark, half3(0.035, 0.03, 0.028) * (0.8 + 0.4 * c.z), charred);
                float breath = 0.7 + 0.3 * sin(t * EffectTurns(0.5 + c.z) + c.z * 30.0);
                float heat = saturate((1.0 - h * 1.1) * crack * charred * breath * (0.5 + 0.6 * c.z)) * _Burning;
                half3 glow = Ramp(heat * 0.75) * smoothstep(0.05, 0.3, heat) * _Glows;
                return half4(Lit(i.world, n, albedo) * (1.0 - crack * charred * 0.6) + glow, 1.0);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            float4 _BedAt;
            float _Bed;
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; };
            V DepthVert(A v) { V o; o.world = TransformObjectToWorld(v.positionOS.xyz); o.positionCS = BentClip(o.world); return o; }
            half DepthFrag(V i) : SV_Target
            {
                if (_Bed > 0.5) clip(1.0 - length(i.world.xz - _BedAt.xz) / _BedAt.w);
                return 0;
            }
            ENDHLSL
        }
    }
}
