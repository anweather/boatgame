// A gorge's running and standing water (#203, GorgeWater.cs): clear and brown over its gravel where it is shallow, green to black where it is deep,
// mirroring the strip of sky and the dark walls, rippled down its course on the world's clock; where it drops, glassy green tongues between soft
// torn foam that all goes down with the stream, and white where the falls strike; lit by the sky and the sun as they are now and hazed with
// distance. _HOME_FALL is home's (#1709), under an open sky in place of a gorge's walls.
Shader "Boat/Gorge Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #pragma multi_compile_local _ _HOME_FALL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2;
                #if defined(_HOME_FALL)
                float open : TEXCOORD3;
                #endif
            };

            float _FallsClock;
            float4 _FallsFoot, _SunDirection;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.uv = v.uv;
                o.more = v.more;
                #if defined(_HOME_FALL)
                o.open = v.color.r;
                #endif
                return o;
            }

            float Height(float2 q, float still, float rough)
            {
                float t = _FallsClock;
                float run = Noise(float2(q.x * 1.3, q.y * 0.55 - t * 0.9)) * 0.6 + Noise(float2(q.x * 3.4 + 7.0, q.y * 1.7 - t * 2.2)) * 0.3 + Noise(float2(q.x * 8.0, q.y * 5.0 - t * 4.0)) * 0.1;
                float lap = Noise(q * 0.8 + t * 0.21) * 0.5 + Noise(q * 2.1 - t * 0.33) * 0.3 + Noise(q * 5.0 + t * 0.7) * 0.2;
                return lerp(run, lap, still) * rough;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3), sun = normalize(_SunDirection.xyz);
                float drop = i.more.x, parted = i.more.w, still = i.more.z, deep = i.more.y + (0.13 + 0.3 * saturate(i.more.x)) * (Noise(i.uv * 3.1) - 0.5) + 0.07 * (Noise(i.uv * 9.7) - 0.5);
                float2 off = i.world.xz - _FallsFoot.xy;
                float from = length(off);
                #if defined(_HOME_FALL)
                from *= 1.55;
                #endif
                float churn = exp(-from * from / 11.0);
                float footprint = length(fwidth(i.uv)), fine = saturate(1.4 - footprint * 5.0);
                float rough = lerp(0.1, 0.035, still) + 0.22 * churn + 0.25 * drop + 0.05 * exp(-from / 5.0);
                #if defined(_HOME_FALL)
                rough += 0.2 * (1.0 - 0.5 * still) * (1.0 - churn);
                #endif
                float2 e = float2(0.05, 0.0), q = i.uv;
                float h = Height(q, still, rough);
                float2 slope = float2(Height(q + e.xy, still, rough) - h, Height(q + e.yx, still, rough) - h) / e.x * fine * lerp(1.0, 0.4, saturate(drop * 1.6));
                #if defined(_HOME_FALL)
                float far_ = length(off);
                slope += off / max(far_, 0.1) * (0.2 * cos(far_ * 5.0 - _FallsClock * 5.5) * exp(-far_ / 2.8) * still * fine);
                #endif
                float3 n = normalize(float3(-slope.x, 1.0, -slope.y));
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float lit = light.shadowAttenuation;
                half3 sky = SampleSH(half3(0, 1, 0));
                float quick = saturate(drop * 2.2) * (1.0 - still);
                float through = max(deep, 0.0) / max(-view.y, 0.25);
                half3 body = lerp(half3(0.05, 0.075, 0.045), half3(0.008, 0.022, 0.018), saturate(deep / 3.0)) * (sky + light.color * lit * 0.5);
                body = lerp(body, half3(0.034, 0.052, 0.042) * (sky + light.color * lit * 0.5), 0.8 * quick);
                float hides = 1.0 - exp(-through * lerp(0.5, 0.22, quick));
                #if defined(_HOME_FALL)
                hides = lerp(1.0 - exp(-max(deep, 0.0) * 0.85), hides, max(quick, saturate(deep - 0.8)));
                #endif
                float3 bounced = reflect(view, n);
                bounced.y = abs(bounced.y);
                float fresnel = (0.02 + 0.98 * pow(1.0 - saturate(dot(-view, n)), 5.0)) * lerp(1.0, 0.45, quick);
                float seesSky = lerp(smoothstep(0.35, 0.85, bounced.y), 0.4 + 0.25 * bounced.y, 0.8 * quick);
                #if defined(_HOME_FALL)
                seesSky = lerp(lerp(0.15 + 0.85 * smoothstep(0.1, 0.7, bounced.y), 0.55 + 0.45 * smoothstep(0.02, 0.4, bounced.y), i.open), seesSky, 0.5 * quick);
                fresnel = min(fresnel, 0.5);
                body = lerp(body, lerp(half3(0.045, 0.07, 0.045), half3(0.1, 0.19, 0.165), i.open) * (sky + light.color * lit * 0.5), 0.7 * (1.0 - quick) * saturate(1.4 - deep));
                #endif
                #if defined(_HOME_FALL)
                body = lerp(body, half3(0.012, 0.072, 0.066) * (sky + light.color * lit * 0.6), still * saturate(deep * 0.9));
                #endif
                half3 mirrored = lerp(half3(0.035, 0.04, 0.03) * (sky + 0.1), SampleSH(bounced) * 0.85, seesSky);
                #if defined(_HOME_FALL)
                mirrored *= lerp(0.7, 1.35, lit);
                #endif
                float gleam = pow(saturate(dot(bounced, sun)), 220.0) * lit * 3.0;

                float t = _FallsClock;
                float down = q.y - t * 1.9, sway = q.x + 0.9 * (Noise(float2(q.x * 0.8, q.y * 0.7 - t * 0.35)) - 0.5) + 0.16 * (Noise(float2(q.x * 5.0, down * 2.3)) - 0.5);
                float tongues = Noise(float2(sway * 1.9, q.y * 1.1 - t * 0.35)) * 0.45 + Noise(float2(sway * 4.4 + 7.0, down * 1.5)) * 0.35 + Noise(float2(sway * 9.0, down * 3.7)) * 0.2;
                float threads = Noise(float2(sway * 8.0 + 3.0, down * 1.5)) * 0.6 + Noise(float2(sway * 19.0, down * 3.6)) * 0.4;
                float lace = lerp(0.55, Noise(float2(sway * 30.0, down * 11.0)) * 0.6 + Noise(float2(sway * 61.0 + 5.0, down * 27.0)) * 0.4, saturate(1.4 - footprint * 30.0));
                float bubbles = Noise(q * 5.0 + float2(0.0, -t * 2.0)) * 0.6 + Noise(q * 11.0 + float2(t, -t * 3.0)) * 0.4;
                float over = smoothstep(0.53, 0.72, tongues + 0.34 * parted + 0.3 * (lerp(0.5, threads, saturate(1.5 - footprint * 6.0)) - 0.5) + 0.22 * smoothstep(0.3, 0.05, deep));
                float torn = over * lerp(0.45 + 0.55 * threads, 1.0, 0.5 * over) * (0.25 + 1.1 * lace) * saturate(drop * 2.2) * 0.85;
                float boil = Noise(off * 1.4 + t * 0.9) * 0.6 + Noise(off * 3.7 - t * 1.7) * 0.4;
                float white = saturate(torn + smoothstep(0.75, 0.25, 1.0 - churn - 0.35 * (boil - 0.5)) + 0.55 * exp(-from / 4.5) * smoothstep(0.5, 0.75, boil));
                float drift = smoothstep(0.52, 0.86, Noise(q * float2(1.1, 0.7) + float2(0.0, -t * 0.25)) * 0.7 + Noise(q * 4.0 - t * 0.2) * 0.3) * exp(-from / 11.0) * 0.6;
                float rim = smoothstep(0.1, 0.0, deep) * smoothstep(0.45, 0.7, Noise(q * 5.0 - float2(0.0, t * 0.8))) * lerp(0.35, 0.1, still);
                white = lerp(saturate(white + drift + rim) * lerp(0.6, 0.38 + 0.44 * bubbles, saturate(1.4 - footprint * 6.0)), saturate(white + 0.2 * rim), quick);
                white = saturate(white + 0.75 * smoothstep(0.45, 0.8, parted * (0.6 + 0.5 * threads) + 0.35 * lace * parted) * saturate(0.25 + drop * 2.0));
                #if defined(_HOME_FALL)
                float lines = Noise(float2(sway * 3.4 + 11.0, down * 0.6)) * 0.55 + Noise(float2(sway * 11.0, down * 2.2)) * 0.45;
                white = saturate(white + (1.0 - quick) * (1.0 - 0.6 * still) * smoothstep(0.62, 0.8, lines) * (0.15 + 0.85 * lace) * 0.4);
                #endif
                half3 foam = half3(0.86, 0.9, 0.9) * (sky * 0.95 + light.color * lit * 0.6);

                foam *= 0.82;
                float a = saturate(lerp(hides, 1.0, saturate(fresnel)));
                half3 c = lerp(body * hides, mirrored, saturate(fresnel)) / max(a, 1e-3) + light.color * gleam;
                c = lerp(c, foam, white);
                a = lerp(a, 1.0, white * 0.95) * smoothstep(-0.03, 0.05, deep);
                half3 cloud = (half3)PeakClouded(0.0, i.world), clear = (half3)PeakClouded(1.0, i.world) - cloud;
                return half4(AiredByAt(cloud + clear * clear * c, i.world), a);
            }
            ENDHLSL
        }
    }
}
