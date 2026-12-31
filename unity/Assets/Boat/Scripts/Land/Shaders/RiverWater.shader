// A river's water (#1756, RiverWater.cs), clear over stones where it is shallow, green and dark in the pools, blue over a spring's white sand; rippled
// along its own flow, humped and broken white where it runs quick over stones, boiling under a fall; mirroring the sky and the dark banks at a low
// look. Over sand its edge runs in tongues round small bars. Its material (River water.mat) lays it last of the solid things, so the sea's surf runs over
// it and is seen through to it. _RIVER_FALL is the sheet a fall leaves the lip in; _RIVER_TORN the same fall torn into ropes, with its mist (TornFall.hlsl,
// -torn-falls).
Shader "Boat/River Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Offset -1, -8
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #pragma multi_compile_local _ _RIVER_FALL _RIVER_TORN _RIVER_GREAT _RIVER_POOL _RIVER_BROWN
            #ifdef _RIVER_GREAT
            #define _RIVER_TORN
            #endif
            #ifdef _RIVER_BROWN
            #define _RIVER_POOL
            #endif
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 run : TEXCOORD0; float4 more : TEXCOORD1; float4 way : TEXCOORD2;
                #ifdef _RIVER_POOL
                float4 pool : TEXCOORD3;
                #endif
            };
            struct Varyings { float4 positionCS : SV_POSITION; float4 run : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float4 place : TEXCOORD3; float2 froth : TEXCOORD4;
                #ifdef _RIVER_TORN
                half3 cloud : TEXCOORD5; half3 clear : TEXCOORD6; half4 sky : TEXCOORD7;
                #endif
                #ifdef _RIVER_GREAT
                half4 shone : TEXCOORD8;
                #endif
                #ifdef _RIVER_POOL
                float4 pool : TEXCOORD5;
                #endif
            };

            float _RiverClock, _GlintLess;
            TEXTURE2D_ARRAY(_LandingSand);
            SAMPLER(sampler_LandingSand);
            static const float FrayTo = 0.15, FrayDeep = 0.085;
            static const float BedAcross = 3.2, BedFrom = 0.5, BedWhole = 0.9;

            float4 _SunDirection;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float3 NoiseLeans(float2 p, float2 scale)
            {
                p *= scale;
                float2 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
                float a = Hash(i), b = Hash(i + float2(1, 0)), c = Hash(i + float2(0, 1)), d = Hash(i + 1.0);
                float x = b - a, y = c - a, xy = a - b - c + d;
                return float3(a + x * u.x + y * u.y + xy * u.x * u.y, du * float2(x + xy * u.y, y + xy * u.x) * scale);
            }

            float Heaves(float2 p, float churn, float deep)
            {
                float2 q = p * 0.9;
                return saturate(deep * 4.0) * churn * churn * (0.17 * Noise(q + _RiverClock * float2(1.1, -0.7)) + 0.12 * Noise(q * 2.1 - _RiverClock * 1.7) - 0.08);
            }

            float2 Hash2(float2 p) { float3 r = frac(p.xyx * float3(0.1031, 0.1030, 0.0973)); r += dot(r, r.yzx + 33.33); return frac((r.xx + r.yz) * r.zy); }

            float2 Bubble(float2 q)
            {
                float2 base = floor(q);
                float near = 8.0, second = 8.0;
                for (int k = 0; k < 9; k++)
                {
                    float2 c = base + float2(k % 3 - 1, k / 3 - 1);
                    float2 d = q - c - 0.5 - 0.7 * (Hash2(c + 3.7) - 0.5);
                    float far = dot(d, d);
                    second = min(second, max(far, near));
                    near = min(near, far);
                }
                return float2(sqrt(near), sqrt(second) - sqrt(near));
            }

            float Froth(float2 q, float thick)
            {
                float2 big = Bubble(q * 7.0), small = Bubble(q * 19.0 + 5.0);
                float film = smoothstep(0.34, 0.06, big.y) * 0.55 + smoothstep(0.4, 0.05, small.y) * 0.45;
                return saturate(film * (0.35 + 0.9 * thick) + smoothstep(0.45, 1.0, thick) * (0.55 + 0.45 * smoothstep(0.5, 0.1, small.x)));
            }

            #ifdef _RIVER_GREAT
            #include "TornGreat.hlsl"
            #endif
            #if defined(_RIVER_TORN) || defined(_RIVER_POOL)
            #include "TornFall.hlsl"
            #endif
            #ifdef _RIVER_POOL
            #include "TornPool.hlsl"
            #endif

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                #if !defined(_RIVER_FALL) && !defined(_RIVER_TORN)
                o.world.y += Heaves(v.positionOS.xz, v.more.w, v.more.x);
                #endif
                #ifdef _RIVER_TORN
                float age = 0.0;
                [branch] if (v.run.w < 1.5) o.world += float3(v.way.x, 0.0, v.way.y) * TornBulges(v.run, v.more, v.way);
                #ifdef _RIVER_GREAT
                else if (v.run.w < 3.5 && v.way.w > GreatPlumeFrom) o.world = GreatPlume(o.world, v.run, v.way, age);
                #endif
                else if (v.run.w < 3.5) o.world = TornPuff(o.world, v.run, v.way, age);
                #endif
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.run = v.run;
                o.more = v.more;
                #ifdef _RIVER_TORN
                if (v.run.w > 1.5 && v.run.w < 3.5) o.more.w = age;
                #endif
                o.place = float4(v.positionOS.xz, v.way.xy);
                o.froth = v.way.zw;
                #ifdef _RIVER_POOL
                o.pool = v.pool;
                #endif
                #ifdef _RIVER_TORN
                o.sky = half4(SampleSH(half3(0, 1, 0)), TornNear(o.world));
                #ifdef _RIVER_GREAT
                o.shone = GreatShone(o.world);
                #endif
                o.cloud = (half3)PeakClouded(0.0, o.world);
                o.clear = (half3)PeakClouded(1.0, o.world) - o.cloud;
                #endif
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

            static const float3 Finest = float3(1.0, 0.8, 0.8);

            float3 Running(float2 p)
            {
                float3 long_ = NoiseLeans(p, float2(1.7, 0.75)), short_ = NoiseLeans(p + float2(7.0 / 4.1, 7.0 / 1.9), float2(4.1, 1.9));
                return long_ * 0.5 + short_ * 0.32 + NoiseLeans(p + float2(3.0 / 9.0, 3.0 / 5.2), float2(9.0, 5.2)) * Finest * 0.18;
            }

            float3 Lapping(float2 still)
            {
                float t = _RiverClock;
                return NoiseLeans(still + t * (0.17 / 0.9), 0.9) * 0.5 + NoiseLeans(still - t * (0.29 / 2.3), 2.3) * 0.3 + NoiseLeans(still + t * (0.6 / 5.6), 5.6) * Finest * 0.2;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                #if defined(_RIVER_TORN)
                half4 fallen = TornWater(i);
                [branch] if (fallen.a < 0.004) return 0.0;
                return half4((half3)AiredByAt(i.cloud + i.clear * i.clear * fallen.rgb / fallen.a, i.world), fallen.a);
                #else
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
                float brook = saturate(_GlintLess * 4.0), broadly = Noise(q * 0.8), finely = Noise(q * 3.7), frayed = sandy * (1.0 - brook);
                float deep = i.more.x;
                [branch] if (frayed > 0.0 && deep > -0.012 && deep < FrayTo)
                {
                    float tongues = Noise(float2(i.run.x * 2.3, i.run.y * 0.7) + 2.5 * finely);
                    deep -= frayed * smoothstep(FrayTo, 0.0, deep) * FrayDeep * (0.6 * tongues + 0.25 * broadly + 0.15 * finely);
                }
                Flow flow = FlowNow();
                float2 still = i.run.xy, ahead = normalize(i.place.zw + float2(1e-4, 0.0));
                float gone = lerp(0.55, 2.3, quick) * (1.0 - 0.75 * slack) * 2.38;
                float2 a0 = still - float2(0.0, gone * flow.first), b0 = still - float2(0.0, gone * flow.second) + 31.7;
                float stirred = saturate(churn * 1.2);
                float rough = lerp(lerp(0.085, 0.026, slack), 0.15, quick) + 0.12 * stirred + 0.07 * frayed;
                float3 ran = 0.0, lapped = 0.0;
                [branch] if (slack < 0.995) ran = lerp(Running(a0), Running(b0), flow.share);
                [branch] if (slack > 0.005) lapped = Lapping(q);
                float3 swell = lerp(ran, lapped, slack), humped = NoiseLeans(still, float2(1.6, 1.25));
                float h = swell.x, hump = humped.x;
                float2 lean = swell.yz * rough * middling + humped.yz * (0.17 * quick * (0.4 + 0.6 * coarse)) * middling;
                float2 across = float2(-ahead.y, ahead.x), leaned = lerp(across * lean.x + ahead * lean.y, lean, slack);
                #ifdef _RIVER_POOL
                TornStruck struck = TornPool(i.pool, churn, footprint);
                leaned += across * struck.lean.x + ahead * struck.lean.y;
                churn = 0.0;
                #endif
                float3 n = normalize(float3(-leaned.x, 1.0, -leaned.y));

                float down = max(-view.y, 0.18), through = max(deep, 0.0) * (1.0 + 0.55 * (1.0 / down - 1.0));
                half3 pool = lerp(half3(0.034, 0.05, 0.024), half3(0.012, 0.03, 0.022), saturate(deep * 0.75)), blue = lerp(half3(0.09, 0.21, 0.2), half3(0.008, 0.075, 0.12), saturate(deep * 0.3));
                #ifdef _RIVER_BROWN
                pool = lerp(half3(0.105, 0.05, 0.014), half3(0.02, 0.01, 0.005), saturate(deep * 0.8));
                blue = lerp(half3(0.16, 0.09, 0.035), half3(0.03, 0.022, 0.014), saturate(deep * 0.5));
                #endif
                half3 body = lerp(pool, blue, saturate(sandy * 1.2)) * day;
                float above = smoothstep(10.0, 55.0, far), hides = 1.0 - exp(-through * lerp(1.05, 0.55, sandy) * (1.0 + 1.6 * above));
                #ifdef _RIVER_BROWN
                hides = 1.0 - (1.0 - hides) * exp(-through * 0.8);
                #endif
                hides = max(hides, 0.42 * above * smoothstep(0.0, 0.12, deep));
                float bent = (h - 0.5) * 1.5 * middling * (1.0 - 0.6 * slack);
                float wet = (0.5 + 0.55 * bent) * smoothstep(0.0, 0.05 - 0.035 * frayed, deep) * (1.0 - 0.6 * sandy - 0.18 * frayed);
                hides = max(hides, wet);

                float3 bounced = reflect(view, n);
                bounced.y = max(abs(bounced.y), 0.02);
                bounced = normalize(bounced);
                float fresnel = 0.035 + 0.965 * pow(1.0 - saturate(dot(-view, n)), 5.0);
                fresnel = min(fresnel, lerp(0.62, 0.42, quick)) * (1.0 - 0.35 * quick);
                float overBank = smoothstep(0.04, 0.42 - 0.24 * slack, bounced.y + 0.12 * (hump - 0.5));
                overBank = max(overBank, slack * (0.5 + 0.25 * Noise(q * float2(0.05, 0.21) + _RiverClock * 0.02)));
                overBank = max(overBank, frayed);
                half3 mirrored = lerp(half3(0.05, 0.062, 0.03) * day, SampleSH(bounced) * 1.1, overBank);
                #ifdef _RIVER_BROWN
                mirrored *= half3(0.74, 0.67, 0.59);
                #endif
                float gleam = pow(saturate(dot(bounced, sun)), lerp(300.0, 120.0, quick)) * lit * lerp(2.4, 1.6, quick) * (1.0 - _GlintLess);

                float lee = i.froth.x, carried = i.froth.y * saturate(1.0 - 0.75 * slack);
                float breaks = 0.0, torn = 0.5, white = 0.0;
                [branch] if (quick > 0.01)
                {
                    float crest = smoothstep(0.4, 0.8, hump * 0.75 + 0.25 * Noise(still * float2(4.3, 2.6) + 3.0));
                    breaks = quick * quick * (0.3 + 0.7 * crest) + 0.62 * quick * crest;
                }
                [branch] if (max(max(breaks, churn), max(lee, max(carried, 0.5 - slack))) > 0.012)
                {
                    float2 stretch = float2(2.7, 1.05);
                    float tearA = Noise(a0 * stretch) * 0.5 + Noise(a0 * stretch * 2.7 + 5.0) * 0.3 + Noise(a0 * stretch * 6.9 + 9.0) * 0.2;
                    float tearB = Noise(b0 * stretch) * 0.5 + Noise(b0 * stretch * 2.7 + 5.0) * 0.3 + Noise(b0 * stretch * 6.9 + 9.0) * 0.2;
                    torn = lerp(tearA, tearB, flow.share) + 0.14 * (1.0 - abs(flow.share * 2.0 - 1.0)) * 0.3;
                    float lace = 0.5;
                    [branch] if (fine > 0.002)
                        lace = lerp(0.5, lerp(Noise(a0 * float2(21.0, 13.0)), Noise(b0 * float2(21.0, 13.0)), flow.share) * 0.6 +
                            lerp(Noise(a0 * float2(47.0, 31.0)), Noise(b0 * float2(47.0, 31.0)), flow.share) * 0.4, fine);
                    float shreds = lerp(0.5, lerp(Noise(a0 * float2(9.0, 5.0)), Noise(b0 * float2(9.0, 5.0)), flow.share), middling);
                    float edge = torn + 0.42 + 0.34 * (shreds - 0.5) + 0.3 * (lace - 0.5);
                    white = smoothstep(1.03 - 0.56 * breaks, 1.13 - 0.54 * breaks, edge) * saturate(breaks * 1.7) * (0.5 + 0.62 * lace);
                    [branch] if (churn > 0.005)
                    {
                        float2 round_ = q * 1.9 + float2(t * 0.35, -t * 0.27);
                        float boil = Noise(round_) * 0.5 + Noise(q * 4.3 - t * 0.8) * 0.3 + Noise(q * 10.0 + t * 1.3) * 0.2;
                        white = max(white, smoothstep(0.86 - 0.75 * churn, 1.05 - 0.62 * churn, boil + 0.3) * saturate(churn * 1.6) * (0.55 + 0.55 * lace));
                    }
                    [branch] if (max(lee, carried) > 0.005)
                    {
                        float2 lane = float2(2.6, 0.27), weave = float2(0.35 * Noise(still * float2(0.3, 0.42) + 2.0), 0.0);
                        float2 wovenA = (a0 + weave) * lane, wovenB = (b0 + weave) * lane;
                        float threadA = Noise(wovenA + 13.0) * 0.62 + Noise(wovenA * float2(3.1, 2.2)) * 0.38;
                        float threadB = Noise(wovenB + 13.0) * 0.62 + Noise(wovenB * float2(3.1, 2.2)) * 0.38;
                        float thread = lerp(threadA, threadB, flow.share), blown = lee * lee * (0.7 + 0.6 * (shreds - 0.3));
                        float trailing = smoothstep(0.7 - 0.24 * max(sqrt(lee), 0.62 * carried), 0.8 - 0.2 * lee, thread) * saturate(max(lee * 1.6, carried * 0.8));
                        white = max(white, max(smoothstep(0.42, 0.86, blown), 0.62 * trailing) * (0.55 + 0.5 * lace));
                    }
                    float drift = smoothstep(0.66, 0.8, Noise(a0 * float2(3.1, 0.34)) * (1.0 - flow.share) + Noise(b0 * float2(3.1, 0.34)) * flow.share) * smoothstep(0.45, 0.75, lace) *
                        (1.0 - slack) * 0.07;
                    white = saturate(white + drift * (1.0 - quick));
                    white *= smoothstep(0.0, 0.035, deep);
                    float held = 1.0;
                    [branch] if (white * fine > 0.02) held = lerp(Froth(a0, white), Froth(b0, white), flow.share);
                    white *= lerp(lerp(0.8, 1.0, white), 0.12 + 1.02 * held, fine);
                    foam *= lerp(1.0, 0.72 + 0.62 * lace + 0.5 * (h - 0.5), fine);
                }

                #ifdef _RIVER_POOL
                foam *= lerp(1.0, struck.shade * lerp(half3(1.0, 1.0, 1.0), half3(0.93, 0.8, 0.55), struck.peat), saturate(struck.white * 4.0));
                white = max(white, struck.white * smoothstep(0.0, 0.035, deep));
                #endif
                float web = 0.45 * abs(h - 0.5) + abs(Noise(q * 3.1 + leaned * 2.0 + t * 0.31) - 0.5) + abs(Noise(q * 5.3 - t * 0.37 + 11.0) - 0.5);
                float danced = pow(saturate(1.0 - web * 1.8), 4.0) * exp(-deep * 1.1) * smoothstep(0.06, 0.34, deep) * lit * middling * (1.0 - 0.7 * quick) * 0.3;

                float f = saturate(fresnel) * smoothstep(0.0, 0.06 - 0.045 * frayed, deep);
                float a = 1.0 - (1.0 - hides) * (1.0 - f);
                half3 c = body * hides * (1.0 - f) + mirrored * f + light.color * (gleam * smoothstep(0.0, 0.05, deep) + danced * half3(0.5, 0.47, 0.36) * (1.0 - f));
                #ifdef _RIVER_POOL
                float milky = struck.milk * smoothstep(0.02, 0.3, deep) * (1.0 - white);
                c = lerp(c, foam * lerp(half3(0.4, 0.56, 0.52), half3(0.42, 0.36, 0.22), struck.peat), milky);
                a = lerp(a, 1.0, milky);
                #endif
                float rim = frayed * 0.12 * middling * smoothstep(0.0, 0.003, deep) * smoothstep(0.013, 0.004, deep) * smoothstep(0.3, 0.8, 0.5 * finely + 0.5 * torn);
                white = max(white, rim);
                c = lerp(c, foam, white * 0.92);
                a = lerp(a, 1.0, white * 0.92);
                float ribbed = 0.0;
                float2 bedAt = still / BedAcross, bedStepX = ddx(bedAt), bedStepY = ddy(bedAt);
                float ashore = smoothstep(BedFrom, BedWhole, i.world.y);
                [branch] if (ashore > 0.0 && sandy > 0.3 && deep < 0.9 && middling > 0.0)
                    ribbed = (SAMPLE_TEXTURE2D_ARRAY_GRAD(_LandingSand, sampler_LandingSand, bedAt, 0.0, bedStepX, bedStepY).z - 0.5) * smoothstep(0.3, 0.7, sandy) * middling * (1.0 - quick) * ashore;
                float trough = ribbed * smoothstep(0.02, 0.1, deep) * exp(-deep * 2.6) * (1.0 - white);
                a = saturate(a + 0.3 * max(-trough, 0.0));
                c += day * half3(0.12, 0.1, 0.07) * max(trough, 0.0);
                float shows = smoothstep(-0.012, 0.03 - 0.024 * frayed, deep);
                c *= shows;
                a *= shows;
                float over = -i.more.x, uneven = (0.09 - 0.05 * frayed) * (broadly - 0.5) + 0.03 * (finely - 0.5), up = over + uneven;
                float soaked = (0.76 * smoothstep(lerp(0.12, 0.23, sandy), 0.0, up) + 0.24 * smoothstep(0.05, 0.0, over + 0.02 * finely)) *
                    (1.0 - shows * lerp(0.3, 0.15, brook * sandy) * lerp(1.0, smoothstep(0.0, 0.08, deep), frayed));
                float left = 0.0;
                [branch] if (sandy > 0.35 && over > 0.06)
                {
                    float line_ = smoothstep(0.045, 0.0, abs(up - 0.245)) + 0.45 * smoothstep(0.025, 0.0, abs(up - 0.15));
                    float bits = smoothstep(0.5, 0.72, Noise(q * float2(19.0, 23.0)) * 0.6 + Noise(q * 7.0 + 3.0) * 0.5 - 0.1 * (1.0 - line_));
                    left = line_ * lerp(0.4, bits, middling) * smoothstep(0.35, 0.7, sandy);
                }
                float ends_ = smoothstep(0.36, 0.31, over) * (1.0 - saturate(i.froth.x));
                float skim = soaked * soaked * (0.12 + (0.75 + 0.2 * frayed) * pow(1.0 - saturate(-view.y), 4.0)) * lerp(0.5, 1.0, sandy);
                float darkens = saturate(0.56 * soaked + 0.3 * soaked * max(-ribbed, 0.0) * smoothstep(0.16, 0.0, over)) * ends_;
                half3 film = SampleSH(reflect(view, float3(0.0, 1.0, 0.0))) * skim * ends_ + half3(0.045, 0.034, 0.02) * day * left * 0.8 * ends_;
                float covers = saturate(max(darkens, left * 0.8 * ends_));
                c += film * (1.0 - a);
                a = a + (1.0 - a) * covers;
                float overSea = smoothstep(-0.13, 0.04, i.world.y - max(deep, 0.0) * sandy + 0.12 * (Noise(q * 0.7) - 0.5) + 0.05 * (torn - 0.5));
                c *= overSea;
                a *= overSea;
                #endif
                half3 cloud = (half3)PeakClouded(0.0, i.world), clear = (half3)PeakClouded(1.0, i.world) - cloud;
                half3 seen = (half3)AiredByAt(cloud + clear * clear * c / max(a, 1e-3), i.world);
                return half4(seen, a);
                #endif
            }
            ENDHLSL
        }
    }
}
