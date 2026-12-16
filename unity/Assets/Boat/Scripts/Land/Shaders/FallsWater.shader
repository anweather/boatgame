// The forest island's falling and running water (B151, WaterfallStep): _Kind 0 the falling sheet, thin and broken into ropes that run down it on the world's clock with the world seen between them, a veil of spray between, lit through when the sun is behind it and thicker on the eye from far off; 1 the pool, dark water that mirrors the sky at a low angle, churned white where the fall strikes it, lace of foam carried out from there over a rippled, glinting surface; 2 the stream, the same water running down its bed, streaked white where it runs steep (with _StreamParts, experiment #1152, -stream-parts: its streaks bent round the stones in its bed from StreamParting's map, white heaped on their upstream faces, a V of foam off their sides, slack dark water behind); lit by the sky and the sun as they are now, and hazed with distance.
Shader "Boat/Falls Water"
{
    Properties
    {
        [HideInInspector] _Kind ("", Float) = 0
        [HideInInspector] _StreamParts ("", Float) = 0
        [HideInInspector] _StreamPartsLength ("", Float) = 1
    }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float3 normal : TEXCOORD3; };

            float _Kind, _FallsClock, _StreamParts, _StreamPartsLength;
            TEXTURE2D(_StreamPartsMap); SAMPLER(sampler_StreamPartsMap);
            float4 _FallsFoot, _SunDirection;

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float Lace(float2 p)
            {
                float2 base = floor(p);
                float best = 9.0, second = 9.0;
                [unroll] for (int j = -1; j <= 1; j++)
                    [unroll] for (int k = -1; k <= 1; k++)
                    {
                        float2 g = base + float2(k, j);
                        float d = length(p - g - float2(Hash(g), Hash(g + 7.3)));
                        if (d < best) { second = best; best = d; }
                        else if (d < second) second = d;
                    }
                return 1.0 - smoothstep(0.0, 0.08, second - best);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.normal = TransformObjectToWorldNormal(v.normalOS);
                o.color = v.color;
                o.uv = v.uv;
                o.more = v.more;
                return o;
            }

            half3 Lit(half3 albedo, float3 n)
            {
                float3 sun = normalize(_SunDirection.xyz);
                half3 sky = SampleSH(half3(0, 1, 0));
                return albedo * (sky * 1.1 + _MainLightColor.rgb * (0.35 + 0.4 * saturate(abs(dot(n, sun)))));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float clock = _FallsClock;
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3);
                float3 sun = normalize(_SunDirection.xyz);
                if (_Kind < 0.5)
                {
                    float run = i.uv.y - clock * 7.0;
                    float x = i.uv.x, s = i.more.x;
                    float rope = Noise(float2(x * 0.9, run * 0.025)) * 0.45 + Noise(float2(x * 2.6 + 3.1, run * 0.06)) * 0.35 + Noise(float2(x * 7.0 + 7.7, run * 0.22)) * 0.2;
                    float fine = Noise(float2(x * 11.0, run * 0.7));
                    float seen = saturate(1.6 - length(fwidth(i.uv)) * 3.0);
                    float gap = lerp(0.3, 0.5, s * s);
                    float body = smoothstep(gap, gap + 0.22, rope + (fine - 0.5) * 0.12);
                    float veil = lerp(0.14, 0.24, s);
                    float thick = lerp(0.7, saturate(veil + body * 0.8), seen);
                    float white = saturate(0.3 + 0.5 * (fine - 0.35) * body + 0.4 * s * body);
                    float through = pow(saturate(dot(view, sun)), 6.0) * saturate(sun.y * 4.0 + 0.2);
                    half3 albedo = lerp(half3(0.42, 0.47, 0.47), half3(0.9, 0.93, 0.94), lerp(0.75, white, seen));
                    half3 c = Lit(albedo, normalize(i.normal)) + _MainLightColor.rgb * through * (0.25 + 0.5 * (1.0 - body));
                    float a = i.color.a * thick;
                    return half4(AiredBy(c, far), a);
                }
                float facing = saturate(-view.y);
                float glance = pow(1.0 - facing, 4.0);
                half3 sky = SampleSH(half3(0, 1, 0)) * 1.15;
                half3 deep = half3(0.012, 0.022, 0.02) * (sky + _MainLightColor.rgb * 0.3);
                float foam;
                float3 n = float3(0, 1, 0);
                float slack = 0.0;
                if (_Kind < 1.5)
                {
                    float2 off = i.world.xz - _FallsFoot.xy;
                    float r = length(off);
                    float2 outward = off / max(r, 1e-3);
                    float t1 = frac(clock / 6.0), t2 = frac(clock / 6.0 + 0.5);
                    float w1 = 1.0 - abs(t1 * 2.0 - 1.0);
                    float2 q = off - outward * t1 * 5.4, q2 = off - outward * t2 * 5.4 + 17.0;
                    float lace = lerp(Lace(q2 * 1.4) * 0.6 + Lace(q2 * 3.1 + 5.0) * 0.4, Lace(q * 1.4) * 0.6 + Lace(q * 3.1 + 5.0) * 0.4, w1);
                    lace = lerp(0.3, lace, saturate(1.5 - length(fwidth(off)) * 5.0)) * smoothstep(0.3, 0.7, Noise(off * 0.9 + 3.0));
                    float spin = frac(clock / 50.0) * 50.0;
                    float boil = Noise(off * 2.3 + spin * 1.7) * Noise(off * 5.1 - spin * 2.3);
                    float churn = exp(-r / _FallsFoot.z);
                    float patches = smoothstep(0.45, 0.75, Noise(off * 0.6 + spin * 0.05));
                    foam = saturate(churn * 1.3 + boil * churn * 1.5 + lace * (exp(-r / 3.0) * 0.9 + patches * 0.35 * exp(-r / 7.0)) - 0.12);
                    float2 e = float2(0.08, 0.0);
                    float h0 = Noise(off * 1.9 + spin * 0.7), hx = Noise((off + e.xy) * 1.9 + spin * 0.7), hz = Noise((off + e.yx) * 1.9 + spin * 0.7);
                    float rough = (0.15 + 0.6 * exp(-r / 3.5)) * saturate(1.5 - length(fwidth(off)) * 4.0);
                    n = normalize(float3((h0 - hx) / e.x * rough * 0.25, 1.0, (h0 - hz) / e.x * rough * 0.25));
                }
                else
                {
                    float run = i.uv.y - clock * 1.6;
                    float4 part = 0.0;
                    [branch] if (_StreamParts > 0.5) part = SAMPLE_TEXTURE2D_LOD(_StreamPartsMap, sampler_StreamPartsMap, float2(i.uv.x / 3.8 + 0.5, i.uv.y / max(_StreamPartsLength, 1.0)), 0);
                    float across = i.uv.x + part.x;
                    float streaks = Noise(float2(across * 2.5, run * 0.5)) * Noise(float2(across * 5.0 + 7.0, run * 1.3));
                    foam = saturate(streaks * (0.35 + 2.4 * i.more.x) - 0.1 + 0.45 * i.more.x * i.more.x);
                    float churn = Noise(float2(across * 9.0, run * 3.0 - clock * 2.0));
                    slack = saturate(part.w);
                    foam = max(foam * (1.0 - 0.8 * slack), saturate(part.y * (0.65 + 0.6 * churn)));
                    foam = max(foam, saturate(part.z * (0.3 + 0.9 * churn)));
                }
                float3 bounced = reflect(view, n);
                float fresnel = 0.03 + 0.97 * pow(1.0 - saturate(dot(-view, n)), 5.0);
                half3 water = lerp(deep, SampleSH(bounced) * 0.7, saturate(fresnel * 0.8));
                water += _MainLightColor.rgb * pow(saturate(dot(bounced, sun)), 180.0) * 1.5;
                water *= 1.0 - 0.45 * slack;
                half3 c = lerp(water, Lit(half3(0.9, 0.93, 0.94), float3(0, 1, 0)), foam);
                float a = i.color.a * lerp(0.9 + 0.08 * glance, 0.97, foam);
                return half4(AiredBy(c, far), a);
            }
            ENDHLSL
        }
    }
}
