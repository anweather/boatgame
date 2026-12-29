// A river's water (#1756, RiverWater.cs), clear over stones where it is shallow, green and dark in the pools, blue over a spring's white sand; rippled
// along its own flow, humped and broken white where it runs quick over stones, boiling under a fall; mirroring the sky and the dark banks at a low
// look. _RIVER_FALL is the sheet a fall leaves the lip in.
Shader "Boat/River Water"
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
            #pragma multi_compile_local _ _RIVER_FALL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 run : TEXCOORD0; float4 more : TEXCOORD1; float2 way : TEXCOORD2; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 run : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float4 place : TEXCOORD3; };

            float _RiverClock;
            float4 _SunDirection;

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
                o.run = v.run;
                o.more = v.more;
                o.place = float4(v.positionOS.xz, v.way);
                return o;
            }

            struct Flow { float share, first, second; };

            Flow FlowNow()
            {
                Flow f;
                float turn = _RiverClock * 0.42;
                f.first = frac(turn);
                f.second = frac(turn + 0.5);
                f.share = abs(f.first * 2.0 - 1.0);
                return f;
            }

            float Swell(float2 p, float2 still, float slack)
            {
                float run = Noise(p * float2(1.7, 0.75)) * 0.5 + Noise(p * float2(4.1, 1.9) + 7.0) * 0.32 + Noise(p * float2(9.0, 5.2) + 3.0) * 0.18;
                float lap = Noise(still * 0.9 + _RiverClock * 0.17) * 0.5 + Noise(still * 2.3 - _RiverClock * 0.29) * 0.3 + Noise(still * 5.6 + _RiverClock * 0.6) * 0.2;
                return lerp(run, lap, slack);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 off = i.world - _WorldSpaceCameraPos;
                float far = length(off);
                float3 view = off / max(far, 1e-3), sun = normalize(_SunDirection.xyz);
                float2 q = i.place.xy;
                float footprint = length(fwidth(q)), fine = saturate(1.35 - footprint * 7.0), middling = saturate(1.35 - footprint * 1.6);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float lit = light.shadowAttenuation, t = _RiverClock;
                half3 sky = SampleSH(half3(0, 1, 0)), day = sky + light.color * lit * 0.55;
                half3 foam = half3(0.8, 0.84, 0.84) * (sky * 0.9 + light.color * lit * 0.5);
                #if defined(_RIVER_FALL)
                float wide = i.more.x, down = i.more.y, edge = i.more.z, rag = i.more.w;
                float drops = down - t * (2.2 + 1.1 * down);
                float sway = wide + 0.05 * Noise(float2(wide * 3.0, drops * 0.7)) * down;
                float threads = Noise(float2(sway * 6.0 + 0.6 * rag, drops * 0.22)) * 0.42 + Noise(float2(sway * 15.0, drops * 0.5 + 5.0)) * 0.33 + Noise(float2(sway * 37.0, drops * 1.15)) * 0.25;
                float parts = saturate(down * 0.3);
                float white = saturate(lerp(0.12, 0.62, parts) + (threads - 0.5) * lerp(2.2, 1.5, parts) + 0.12 * (1.0 - edge));
                float torn = smoothstep(0.02, 0.45, edge + (threads - 0.5) * 1.1) * saturate(0.72 + 0.5 * parts + (threads - 0.42) * 1.6);
                float hides = saturate(torn) * lerp(0.62, 0.95, white);
                half3 glass = half3(0.07, 0.11, 0.1) * day + SampleSH(half3(0.0, 0.5, 0.0)) * 0.16;
                half3 c = lerp(glass, foam, white) * hides;
                float a = hides;
                #else
                float quick = i.run.z, slack = saturate(i.run.w * (1.0 - quick)), coarse = i.more.y, sandy = i.more.z, churn = i.more.w;
                float deep = i.more.x;
                Flow flow = FlowNow();
                float2 still = i.run.xy, ahead = normalize(i.place.zw + float2(1e-4, 0.0));
                float gone = lerp(0.55, 2.3, quick) * (1.0 - 0.75 * slack) * 2.38;
                float2 a0 = still - float2(0.0, gone * flow.first), b0 = still - float2(0.0, gone * flow.second) + 31.7;
                float stirred = saturate(churn * 1.2);
                float rough = lerp(lerp(0.085, 0.026, slack), 0.15, quick) + 0.12 * stirred;
                float2 e = float2(0.045 + footprint * 0.5, 0.0);
                float h = lerp(Swell(a0, q, slack), Swell(b0, q, slack), flow.share);
                float hx = lerp(Swell(a0 + e.xy, q + e.xy, slack), Swell(b0 + e.xy, q + e.xy, slack), flow.share);
                float hy = lerp(Swell(a0 + e.yx, q + e.yx, slack), Swell(b0 + e.yx, q + e.yx, slack), flow.share);
                float2 lean = float2(hx - h, hy - h) / e.x * rough * middling;
                float hump = Noise(still * float2(1.6, 1.25)), humpAhead = Noise((still + float2(0.0, 0.07)) * float2(1.6, 1.25));
                float humpBeside = Noise((still + float2(0.07, 0.0)) * float2(1.6, 1.25));
                lean += float2(humpBeside - hump, humpAhead - hump) / 0.07 * (0.17 * quick * (0.4 + 0.6 * coarse)) * middling;
                float2 across = float2(-ahead.y, ahead.x), leaned = lerp(across * lean.x + ahead * lean.y, lean, slack);
                float3 n = normalize(float3(-leaned.x, 1.0, -leaned.y));

                float down = max(-view.y, 0.18), through = max(deep, 0.0) * (1.0 + 0.55 * (1.0 / down - 1.0));
                half3 pool = lerp(half3(0.034, 0.05, 0.024), half3(0.012, 0.03, 0.022), saturate(deep * 0.75)), blue = lerp(half3(0.09, 0.21, 0.2), half3(0.008, 0.075, 0.12), saturate(deep * 0.3));
                half3 body = lerp(pool, blue, saturate(sandy * 1.2)) * day;
                float hides = 1.0 - exp(-through * lerp(1.05, 0.55, sandy));
                float bent = (h - 0.5) * 1.5 * middling * (1.0 - 0.6 * slack);
                float wet = (0.5 + 0.55 * bent) * smoothstep(0.0, 0.05, deep) * (1.0 - 0.6 * sandy);
                hides = max(hides, wet);

                float3 bounced = reflect(view, n);
                bounced.y = max(abs(bounced.y), 0.02);
                bounced = normalize(bounced);
                float fresnel = 0.035 + 0.965 * pow(1.0 - saturate(dot(-view, n)), 5.0);
                fresnel = min(fresnel, lerp(0.62, 0.42, quick)) * (1.0 - 0.35 * quick);
                float overBank = smoothstep(0.04, 0.42 - 0.24 * slack, bounced.y + 0.12 * (hump - 0.5));
                overBank = max(overBank, slack * (0.5 + 0.25 * Noise(q * float2(0.05, 0.21) + _RiverClock * 0.02)));
                half3 mirrored = lerp(half3(0.05, 0.062, 0.03) * day, SampleSH(bounced) * 1.1, overBank);
                float gleam = pow(saturate(dot(bounced, sun)), lerp(300.0, 120.0, quick)) * lit * lerp(2.4, 1.6, quick);

                float2 stretch = float2(2.7, 1.05);
                float tearA = Noise(a0 * stretch) * 0.5 + Noise(a0 * stretch * 2.7 + 5.0) * 0.3 + Noise(a0 * stretch * 6.9 + 9.0) * 0.2;
                float tearB = Noise(b0 * stretch) * 0.5 + Noise(b0 * stretch * 2.7 + 5.0) * 0.3 + Noise(b0 * stretch * 6.9 + 9.0) * 0.2;
                float torn = lerp(tearA, tearB, flow.share) + 0.14 * (1.0 - abs(flow.share * 2.0 - 1.0)) * 0.3;
                float lace = lerp(0.5, lerp(Noise(a0 * float2(21.0, 13.0)), Noise(b0 * float2(21.0, 13.0)), flow.share) * 0.6 +
                    lerp(Noise(a0 * float2(47.0, 31.0)), Noise(b0 * float2(47.0, 31.0)), flow.share) * 0.4, fine);
                float crest = smoothstep(0.4, 0.8, hump * 0.75 + 0.25 * Noise(still * float2(4.3, 2.6) + 3.0)), breaks = quick * quick * (0.3 + 0.7 * crest) + 0.62 * quick * crest;
                float shreds = lerp(0.5, lerp(Noise(a0 * float2(9.0, 5.0)), Noise(b0 * float2(9.0, 5.0)), flow.share), middling);
                float edge = torn + 0.42 + 0.34 * (shreds - 0.5) + 0.3 * (lace - 0.5);
                float white = smoothstep(1.03 - 0.56 * breaks, 1.13 - 0.54 * breaks, edge) * saturate(breaks * 1.7) * (0.5 + 0.62 * lace);
                float2 round_ = q * 1.9 + float2(t * 0.35, -t * 0.27);
                float boil = Noise(round_) * 0.5 + Noise(q * 4.3 - t * 0.8) * 0.3 + Noise(q * 10.0 + t * 1.3) * 0.2;
                white = max(white, smoothstep(0.86 - 0.75 * churn, 1.05 - 0.62 * churn, boil + 0.3) * saturate(churn * 1.6) * (0.55 + 0.55 * lace));
                float drift = smoothstep(0.66, 0.8, Noise(a0 * float2(3.1, 0.34)) * (1.0 - flow.share) + Noise(b0 * float2(3.1, 0.34)) * flow.share) * smoothstep(0.45, 0.75, lace) *
                    (1.0 - slack) * 0.07;
                white = saturate(white + drift * (1.0 - quick));
                white *= smoothstep(0.0, 0.035, deep);
                float holes = lerp(1.0, smoothstep(0.34, 0.56, lace + 0.3 * (shreds - 0.5) + 0.34 * (white - 0.45) + 0.12 * churn), fine);
                white *= lerp(0.22, 1.0, holes);
                foam *= lerp(1.0, 0.72 + 0.62 * lace + 0.5 * (h - 0.5), fine);

                float web = 0.45 * abs(h - 0.5) + abs(Noise(q * 3.1 + leaned * 2.0 + t * 0.31) - 0.5) + abs(Noise(q * 5.3 - t * 0.37 + 11.0) - 0.5);
                float danced = pow(saturate(1.0 - web * 1.8), 4.0) * exp(-deep * 1.1) * smoothstep(0.02, 0.12, deep) * lit * middling * (1.0 - 0.7 * quick) * 0.3;

                float f = saturate(fresnel) * smoothstep(0.0, 0.06, deep);
                float a = 1.0 - (1.0 - hides) * (1.0 - f);
                half3 c = body * hides * (1.0 - f) + mirrored * f + light.color * (gleam * smoothstep(0.0, 0.05, deep) + danced * half3(0.5, 0.47, 0.36) * (1.0 - f));
                c = lerp(c, foam, white * 0.92);
                a = lerp(a, 1.0, white * 0.92);
                float shows = smoothstep(-0.012, 0.03, deep);
                c *= shows;
                a *= shows;
                #endif
                half3 cloud = (half3)PeakClouded(0.0, i.world), clear = (half3)PeakClouded(1.0, i.world) - cloud;
                half3 seen = (half3)AiredByAt(cloud + clear * clear * c / max(a, 1e-3), i.world);
                return half4(seen, a);
            }
            ENDHLSL
        }
    }
}
