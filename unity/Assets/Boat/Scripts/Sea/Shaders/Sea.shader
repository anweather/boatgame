// The open sea (Sea.cs): a grid that follows the view, moved by the waves of SeaWaves.hlsl, the
// same waves the CPU floats boats on (D3, D12).
Shader "Boat/Sea"
{
    Properties
    {
        _Deep ("Deep (not used)", Color) = (0.015, 0.09, 0.14, 1)
        _WaterBright ("How bright the water's own colour is", Range(0, 3)) = 1.1
        _CrestBright ("How bright the light through the crests is", Range(0, 3)) = 1
        _ThroughBright ("How bright the sky's green light through steep waves is", Range(0, 3)) = 1
        _Sand ("The bed's colour (sand)", Color) = (0.8, 0.74, 0.56, 1)
        _Foam ("Foam", Color) = (0.93, 0.96, 0.96, 1)
        _FoamFold ("Foam starts where the Jacobian is under", Range(0, 1.2)) = 0.62
        _Ripple ("Ripple strength", Range(0, 4)) = 1
        _Streaks ("Foam streaks down the wind (off: they read as scratches so far)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-100" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Off
            Stencil
            {
                Ref 9
                ReadMask 8
                WriteMask 1
                Comp NotEqual
                Pass Replace
            }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ SEA_KEPT_OUT
            #pragma multi_compile_fragment _ SEA_FROM_HIGH
            #pragma multi_compile_fragment _ SEA_BLUE SEA_TORN SEA_GLOW SEA_SILVER SEA_ALL SEA_ALL_STARS SEA_ALL_STARS_LAMP SEA_ALL_LOW
            #pragma multi_compile _ SEA_MET
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SeaLooks.hlsl"
            #if defined(SEA_ALL)
            #define AIR_LOOKS
            #endif
            #include "SeaWaves.hlsl"
            #include "SeaRingWaves.hlsl"
            #include "SeaFlood.hlsl"
            #include "SeaWhale.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/GreatShadow.hlsl"
            #include "Underwater.hlsl"
            #include "../../Sky/Shaders/StarField.hlsl"
            #include "../../Sky/Shaders/SilverCurve.hlsl"
            #include "FoamStreaks.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../Light/Shaders/LowSun.hlsl"
            #include "SeaKeptOut.hlsl"
            #include "SeaWalls.hlsl"

            float4 _IceWall;

            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Sand, _Foam;
            float _WaterBright, _CrestBright, _ThroughBright;
            float _FoamFold, _Ripple, _Streaks;
            float _SeaUnder;
            static const float UnderRippled = 0.35, UnderWindowFrom = 0.55, UnderWindowFull = 0.8;
            static const half3 TealMirrorTint = half3(0.9, 0.95, 1.08), TealWindowTint = half3(0.45, 1.0, 1.1);
            CBUFFER_END

            float4 _FireAt[4];
            float4 _FogLook;
            float _FogDrifts;
            static const float FogWaterShown = 0.35, FogTakesBlue = 0.75, FogWaterNear = 6.0, FogWaterFar = 28.0;
            half4 _FireColor;

            TEXTURE2D(_SeaDetail);
            SAMPLER(sampler_SeaDetail);
            float4 _SeaWind;
            float4 _SeaDriftA, _SeaDriftB, _SeaDriftC;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            TEXTURE2D(_SeaSmall1);
            TEXTURE2D(_SeaSmall2);
            float4 _SeaSmallSize;
            float4 _SeaSmallShiftA, _SeaSmallShiftB;
            float4 _SeaSmallOctaves;
            TEXTURE2D(_SeaFoamTex);
            TEXTURE2D(_SeaLace);
            TEXTURE2D(_SeaNoise);
            float4 _SeaFoamFold;
            float _SeaSpeedBy7[7], _SeaFoldBy7[7];
            float4 _SeaFoamRect;
            float _SeaDetailKept[10];
            float _SeaMurk;
            float4 _SeaGust[5];
            float _SeaGusts;
            float4 _SeaSquall, _SeaSquallWay;
            float _SeaSquallCrests;
            float4 _SeaBreeze4[4], _SeaBreezeWay4[4];
            float4 _SeaFlashAt;
            float4 _SeaFarFlash;
            static const float SharpSkyBelow = 0.03, SharpSkyFade = 0.02, GlassMirrorMost = 0.85, NightMirrorMost = 0.97, NightMirrorPower = 0.6;
            static const float StarSkyWidth = 1.7, StarAside = 2.5, StarsKeptTo = 12.0, StarsGoneAt = 24.0, StarEase = 0.0025, StarSwellShortest = 50.0, StarFoldBy = 2.0, StarSwellShare = 0.5;
            static const float SwellShown = 0.3, SwellSunShare = 0.5, SwellFlattest = 0.0005, SwellSunUp = 4.0;
            static const float SunWayDisc = 0.0285 / 937.5, ShadowsBlur = 0.25, ShadowsWhole = 0.5;
            static const float FarFlashBelow = 0.10, FarFlashGone = 0.16, FarFlashCloudInner = 4000.0, FarFlashCloudOuter = 7000.0, FarFlashGlow = 0.1, FarFlashNoBrighter = 1.1;
            static const float ThroughSteepFrom = 0.08, ThroughSteepFull = 0.25, ThroughCrestFrom = 0.25, ThroughCrestFull = 0.75, ThroughGlancingFrom = 0.35;
            static const float ThroughGlancingFull = 0.12, ThroughBeyondUp = 0.2, ThroughPathThick = 5.0, ThroughPathThin = 1.5, ThroughGain = 1.4, ThroughGrey = 0.4;
            static const float ThroughFlash = 0.2, ThroughFarKept = 0.3, ThroughSeaFrom = 1.5, ThroughSeaSpan = 2.0;
            static const float3 ThroughGreenAbsorbs = float3(0.05, 0.0, 0.2);
            float4 _SeaStreakA, _SeaStreakB;
            float4 _SeaCalmBy[64];
            float4 _SeaCalm, _SeaCalmWay;

            TEXTURE2D(_CloudRegion);
            TEXTURE2D(_CloudRegion2);
            float4 _CloudRegionRect;
            float _CloudBase, _StormMurk;
            static const float LeePale = 0.85, LeePaleRough = 0.25, LeePaleLow = 0.3, LeePawDark = 0.5;
            static const float SunWayAbove = 700.0, SunWayFarthest = 60000.0, SunWayHighFrom = 0.3, SunWayHighTo = 0.4, SunWayMurkGone = 0.6;

            TEXTURE2D(_WakeTex);
            TEXTURE2D(_WakeBurst);
            float4 _WakeRect;
            float4 _WakeTexel;

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 surf : TEXCOORD2;
                float4 local : TEXCOORD3;
                float4 swell : TEXCOORD4;
                float4 farLook : TEXCOORD5;
                float4 blown : TEXCOORD6;
                float4 weather : TEXCOORD7;
                float4 calmed : TEXCOORD8;
                nointerpolation float4 water : TEXCOORD10;
                nointerpolation float4 skyUp : TEXCOORD11;
                #ifdef SEA_MET
                float4 stormLit : TEXCOORD12;
                float4 stormBlown : TEXCOORD13;
                float stormShut : TEXCOORD14;
                #endif
                nointerpolation float4 atTheEye : TEXCOORD9;
            };

            float3 Detail(float2 xz, float2 dx, float2 dy, float size, float2 turn, float2 drift)
            {
                float2 uv = float2(xz.x * turn.x - xz.y * turn.y, xz.x * turn.y + xz.y * turn.x) / size + drift;
                float2 across = float2(dx.x * turn.x - dx.y * turn.y, dx.x * turn.y + dx.y * turn.x) / size, up = float2(dy.x * turn.x - dy.y * turn.y, dy.x * turn.y + dy.y * turn.x) / size;
                float3 t = SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, uv, across, up).rgb;
                return float3(t.x * turn.x + t.y * turn.y, -t.x * turn.y + t.y * turn.x, t.z);
            }

            float3 Weather(float2 xz, float mip)
            {
                if (_CloudRegionRect.z <= 0.0) return float3(1.0, 0.0, 0.0);
                float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
                float4 a = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_LinearClamp, uv, mip);
                float4 b = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_LinearClamp, uv, mip);
                float light = lerp(1.0, 0.3, a.b) * lerp(1.0, 0.7, a.a) * lerp(1.0, 0.85, b.r) * lerp(1.0, 0.35, b.g) * lerp(1.0, 0.5, b.b) * lerp(1.0, 0.4, b.a);
                return float3(light, a.b, max(saturate((a.b - 0.35) * 2.5), b.b));
            }

            float3 Weather(float2 xz) { return Weather(xz, 0.0); }

            float SunWayLight(float2 xz, float here, float3 toSun)
            {
                float level = length(toSun.xz);
                float low = (1.0 - smoothstep(SunWayHighFrom, SunWayHighTo, toSun.y)) * (1.0 - saturate(_StormMurk / SunWayMurkGone));
                if (low <= 0.0 || level < 1e-3) return here;
                float reach = min((_CloudBase + SunWayAbove) / max(toSun.y / level, 0.02), SunWayFarthest);
                if (_DuskSteady < 0.5) return max(here, lerp(here, Weather(xz + toSun.xz / level * reach).x, low));
                return max(here, lerp(here, Weather(xz + toSun.xz / level * reach, clamp(log2(max(reach * SunWayDisc * level / max(toSun.y, 0.02), 1.0)), 0.0, 5.0)).x, low));
            }

            static const float GustsSeenWithin = 500.0, GustsGoneBy = 1200.0, GustsFarAcross = 260.0, GustsFarWarp = 240.0;

            static const float GustNoiseCells = 256.0;

            float GustHash(float2 c)
            {
                float3 q = frac(float3(c.xyx) * float3(0.1031, 0.1030, 0.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float GustNoise(float2 x)
            {
                float2 c = floor(x), f = x - c;
                f = f * f * (3.0 - 2.0 * f);
                return SAMPLE_TEXTURE2D_LOD(_SeaNoise, sampler_LinearRepeat, (c + f + 0.5) * (1.0 / GustNoiseCells), 0).r;
            }

            float Gust(float2 xz)
            {
                float n = 0.0;
                for (int i = 0; i < 5; i++) n += _SeaGust[i].w * sin(_SeaGust[i].x * xz.x + _SeaGust[i].y * xz.y + _SeaGust[i].z);
                return max(0.35, 1.0 + _SeaGusts * clamp(n * 2.4, -1.0, 1.4));
            }

            float GustsFar(float2 xz)
            {
                float2 warp = float2(GustNoise(xz / GustsFarAcross), GustNoise(xz / GustsFarAcross + 31.7)) - 0.5;
                return Gust(xz + warp * GustsFarWarp);
            }

            float Squall(float2 xz)
            {
                if (_SeaSquall.w <= 0.0) return 0.0;
                float2 d = xz - _SeaSquall.xy;
                float across = d.x * _SeaSquallWay.y - d.y * _SeaSquallWay.x;
                float up = -dot(d, _SeaSquallWay.xy) - _SeaSquall.z + 5.0 * sin(across * 0.071) + 2.5 * sin(across * 0.23 + 1.3);
                float inside = smoothstep(0.0, 9.0, up) * (1.0 - smoothstep(_SeaSquallWay.w - 14.0, _SeaSquallWay.w, up));
                float side = 1.0 - smoothstep(_SeaSquallWay.z * 0.55, _SeaSquallWay.z, abs(across));
                return inside * side * _SeaSquall.w;
            }

            static const float BreezeFrontStrays = 65.0, BreezeEdgeSeen = 150.0;

            float BreezeWater(float2 xz)
            {
                float most = 0.0;
                for (int i = 0; i < 4; i++)
                {
                    float4 at = _SeaBreeze4[i], way = _SeaBreezeWay4[i];
                    if (way.w <= 0.0) continue;
                    float2 d = xz - at.xy;
                    float2 local = float2((d.x * way.x + d.y * way.y) / way.z, -d.x * way.y + d.y * way.x);
                    float r = length(local) - at.z;
                    [branch] if (r > at.w + BreezeFrontStrays + BreezeEdgeSeen || r < min(-20.0, at.w - BreezeFrontStrays - BreezeEdgeSeen)) continue;
                    [branch] if (r > 15.0 && r < at.w - BreezeFrontStrays - BreezeEdgeSeen)
                    {
                        most = max(most, 0.22 * way.w);
                        continue;
                    }
                    float a = atan2(local.y, local.x);
                    float front = at.w + 45.0 * sin(a * 5.0 + at.x * 0.013) + 20.0 * sin(a * 13.0 + at.y * 0.011);
                    float behind = smoothstep(-20.0, 15.0, r) * (1.0 - smoothstep(front - 90.0, front, r));
                    float edge = exp(-(r - front) * (r - front) / 1800.0) * step(0.0, at.w - 1.0);
                    most = max(most, way.w * max(0.22 * behind, 0.5 * edge));
                }
                return most;
            }

            half3 LeeSeen(half3 color, float3 p, float3 v, float slick, float paw)
            {
                half3 low = GlossyEnvironmentReflection(float3(-v.x, abs(v.y) * LeePaleLow + 0.02, -v.z), p, LeePaleRough, 1.0, 0.0);
                float across = 1.0 - saturate(v.y);
                return lerp(color, low, LeePale * slick * across * across) * (1.0 - LeePawDark * paw);
            }

            float2 CalmSample(float since)
            {
                float i = clamp(since * _SeaCalm.y, 0.0, 62.999);
                int k = (int)i;
                return lerp(_SeaCalmBy[k].xy, _SeaCalmBy[k + 1].xy, i - k);
            }

            static const float CalmWanders = 1100.0, CalmWandersWide = 1300.0, CalmFrays = 380.0, CalmFraysWide = 420.0;

            float CalmAt(float2 xz, out float ratio)
            {
                ratio = 1.0;
                if (_SeaCalm.w < 0.5) return 0.0;
                float along = dot(xz - _WorldSpaceCameraPos.xz, _SeaCalmWay.xy);
                [branch] if (_SeaCalmWay.w > 0.0)
                    along += _SeaCalmWay.w * ((GustNoise(xz / CalmWandersWide + 3.7) - 0.5) * CalmWanders + (GustNoise(xz / CalmFraysWide + 17.3) - 0.5) * CalmFrays);
                float2 there = CalmSample(_SeaCalm.x - along * _SeaCalm.z);
                ratio = there.x / max(_SeaCalmWay.z, 0.1);
                return there.y;
            }

            float Oily(float2 xz, float level, float2 dx, float2 dy)
            {
                float a = SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, xz / 170.0 + float2(0.31, 0.77), dx / 170.0, dy / 170.0).b;
                float b = SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, float2(xz.y, -xz.x) / 430.0 + float2(0.12, 0.45), float2(dx.y, -dx.x) / 430.0, float2(dy.y, -dy.x) / 430.0).b;
                float slick = smoothstep(0.3, 0.7, a * 0.6 + b * 0.4);
                return saturate(level * 1.6 - 0.6 * (1.0 - slick));
            }

            float CalmRough(float glass)
            {
                return max((1.0 - glass) * (1.0 - glass), 0.01);
            }

            float Streaks(float2 xz, float4 way)
            {
                float2 uv = float2((xz.y * way.x - xz.x * way.y) / 1.7, (xz.x * way.x + xz.y * way.y - way.w) / 38.0);
                return smoothstep(0.7, 0.84, SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, uv).b) * way.z;
            }

            float3 DetailLevel(float seenFrom)
            {
                float level = clamp(log(max(seenFrom, 1.0) / 40.0) / log(5.3), 0.0, 2.99), whole = floor(level);
                return float3(pow(5.3, -whole), whole < 0.5 ? 1.0 : 0.0, smoothstep(0.0, 1.0, level - whole));
            }

            float2 DetailTurned(float2 v, float2 turn)
            {
                return float2(v.x * turn.x - v.y * turn.y, v.x * turn.y + v.y * turn.x);
            }

            float3 DetailFrom(float2 xz, float2 dx, float2 dy, float size, float2 turn, float2 drift, float3 level)
            {
                float2 at = DetailTurned(xz, turn), across = DetailTurned(dx, turn), up = DetailTurned(dy, turn);
                float near = level.x / size, further = near / 5.3;
                float3 t = lerp(SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, at * near + (level.y > 0.5 ? drift : float2(0.21, 0.63)), across * near, up * near).rgb,
                    SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, at * further + float2(0.37, 0.11), across * further, up * further).rgb, level.z);
                return float3(t.x * turn.x + t.y * turn.y, -t.x * turn.y + t.y * turn.x, t.z);
            }

            float Kept(float lod)
            {
                lod = clamp(lod, 0.0, 8.99);
                int i = (int)lod;
                return lerp(_SeaDetailKept[i], _SeaDetailKept[i + 1], lod - i);
            }

            float KeptFrom(float lod, float level)
            {
                float whole = floor(level), f = smoothstep(0.0, 1.0, level - whole);
                return (1.0 - f) * (1.0 - f) * Kept(lod - whole * 2.406) + f * f * Kept(lod - (whole + 1.0) * 2.406);
            }

            half3 FlashOnWater(float3 p)
            {
                if (_SeaFlashAt.z <= 0.0) return 0.0;
                float2 off = p.xz - _SeaFlashAt.xy;
                return half3(0.72, 0.82, 1.0) * (_SeaFlashAt.z * exp(-dot(off, off) / (_SeaFlashAt.w * _SeaFlashAt.w)));
            }

            static const float WashFringeSeen = 0.3;

            #include "SeaCorners.hlsl"
            #include "UnderClear.hlsl"
            #include "SeaShallows.hlsl"
            #include "SeaChalkMilk.hlsl"
            #include "SeaFloor.hlsl"
            #include "SeaNear.hlsl"
            #include "SeaFar.hlsl"
            #include "SeaFromHigh.hlsl"
            #include "SeaBlue.hlsl"
            #include "SeaStorm.hlsl"
            #include "SeaStream.hlsl"
            #include "SeaLine.hlsl"

            float Bubbles(float2 at, float2 dx, float2 dy, float bigger)
            {
                float3 size = float3(11.3, 3.7, 1.9) * bigger;
                float big = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, at / size.x, dx / size.x, dy / size.x).r;
                float mid = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, at.yx / size.y + 0.37, dx.yx / size.y, dy.yx / size.y).r;
                float tiny = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, at / size.z + 0.61, dx / size.z, dy / size.z).g;
                return min(big, mid + 0.25) * 0.7 + tiny * 0.2 + 0.1;
            }

            float Lumps(float2 at, float bigger)
            {
                float2 one = float2(at.x * 0.8 - at.y * 0.6, at.x * 0.6 + at.y * 0.8) / (4.7 * bigger);
                float2 two = float2(at.x * 0.28 + at.y * 0.96, at.y * 0.28 - at.x * 0.96) / (1.9 * bigger) + 17.3;
                return GustNoise(one) * 0.65 + GustNoise(two) * 0.35;
            }

            #include "UnderSurface.hlsl"
            #include "SeaWhirlpools.hlsl"
            #include "FoamTorn.hlsl"
            #include "SeaRingFoam.hlsl"
            #include "WakeFoam.hlsl"
            #include "SurfFoam.hlsl"
            #include "FoamByLowSun.hlsl"
            #include "SeaGlow.hlsl"
            #ifdef SEA_MET
            #include "SeaRunOff.hlsl"
            #endif
            #if defined(SEA_LAMP)
            #include "SeaLamp.hlsl"
            #endif

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 rest = TransformObjectToWorld(input.positionOS.xyz);
                float spacing = SeaSpacing(input.positionOS.xz);
                float3 offset, n;
                float jacobian;
                float4 bed;
                float3 p = SeaSurface(input.positionOS.xz, rest.xz, spacing, offset, n, jacobian, bed);
                float bedUnder = _SeaLevel - bed.x;
                float ringHigh = SeaRingWaves(p.xz, bedUnder, n);
                p.y += ringHigh;
                [branch] if (_SeaFlood.w > 0.0) p.y += SeaFloodOver(p.xz, bed.w, ringHigh, n);
                p.y += WhirlpoolDip(p.xz, n);
                if (SeaHasWhales()) p.y += SeaWhaleWaves(p.xz, n);
                n = WorldBentNormal(n, p);
                p = WorldBent(p);
                float seenFrom = length(p - _WorldSpaceCameraPos);
                o.positionWS = p;
                float dip = HorizonDip(EyeOver(_SeaLevel));
                p.y += SeaLineLifted(seenFrom, dip);
                o.positionCS = TransformWorldToHClip(p);
                o.normalWS = n;
                o.swell.xyz = SeaLongSlope(input.positionOS.xz, StarSwellShortest, o.swell.w);
                o.surf = float4(jacobian, offset.y, seenFrom, bedUnder);
                o.local = float4(input.positionOS.xz + offset.xz, input.positionOS.xz);
                float3 toSun = GetMainLight().direction;
                o.atTheEye = float4(Weather(_WorldSpaceCameraPos.xz).xy, BlueSunUp(toSun.y), BlueShutUnder(SampleSH(half3(0, 1, 0)), toSun.y));
                SeaBlown blown = SeaBlownAt(p.xz);
                SeaWeathered weathered = SeaWeatheredAt(p.xz, toSun);
                o.blown = float4(blown.gust, blown.lee);
                o.weather = float4(weathered.over, weathered.sunOver);
                o.calmed = float4(blown.breeze, SeaCloudedAt(p.xz, toSun), o.positionCS.w, SeaRough(p.xz));
                float lineHair = SeaLineHair(toSun.y);
                o.water = float4(log2(_SeaSmallSize.xyz), SeaLineAsks(dip, lineHair));
                o.skyUp = float4(SampleSH(half3(0, 1, 0)), lineHair);
                #ifdef SEA_MET
                StormSea met = StormAtCorner(p, toSun);
                o.stormLit = float4(met.sunLeft, met.skyLeft, met.level, met.front);
                o.stormBlown = float4(met.line_, met.rough, met.caps, met.through);
                o.stormShut = met.shut;
                #endif
                float2 restWorld = input.positionOS.xz + _SeaOrigin.xy;
                o.farLook = float4(FarWavesShare() > 0.0 ? float3(SeaRough(restWorld), SeaSeamOther(restWorld), SeaShare(1.0, restWorld, 1.0)) : float3(1.0, 0.0, 1.0), spacing);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS;
                #if defined(SEA_KEPT_OUT)
                if (KeptOutOfAHull(p)) discard;
                #endif
                bool under = _SeaUnder > 0.5;
                [branch] if (under && _UnderClear.x > 0.0)
                {
                    float3 fromEye = p - _WorldSpaceCameraPos;
                    half3 fromBelow = UnderSurfaceSeen(p, input.normalWS, input.local.xy, input.local.zw, input.surf.w);
                    under = UnderHere(p);
                    if (under == front && -mul((float3x3)UNITY_MATRIX_V, fromEye).z < _UnderLine.w) discard;
                    if (under) return half4(front ? UnderOpen(normalize(fromEye)) : fromBelow, 1.0);
                }
                if (under)
                {
                    float3 toEye = GetWorldSpaceNormalizeViewDir(p);
                    float2 ripple = 0.0;
                    if (_SeaSmallSize.w > 0.5)
                        ripple = (SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.x + _SeaSmallShiftA.xy).xy
                            + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.y + _SeaSmallShiftA.zw).xy) * UnderRippled * _Ripple;
                    float3 under = normalize(float3(-input.normalWS.x + ripple.x, -abs(input.normalWS.y), -input.normalWS.z + ripple.y));
                    float steep = saturate(dot(toEye, under));
                    float window = smoothstep(UnderWindowFrom, UnderWindowFull, steep);
                    Light sunlight = GetMainLight();
                    float3 sunSeen = UnderSunSeen();
                    float lit = saturate(dot(-under, sunSeen) * 0.5 + 0.5);
                    float sheen = pow(lit, 6.0);
                    half3 above = SampleSH(half3(0, 1, 0)) * 1.6 * (0.8 + 0.5 * sheen) + sunlight.color * (0.6 * pow(saturate(dot(-toEye, sunSeen)), 24.0) + 0.25 * sheen);
                    float teal = saturate(_UnderTeal);
                    half3 mirror = _UnderColor.rgb * lerp(0.9 + 1.2 * sheen, (0.5 + 1.6 * sheen) * TealMirrorTint, teal);
                    half3 from = lerp(mirror, above * lerp(half3(0.5, 0.85, 1.0), TealWindowTint, teal) * exp(-_UnderColor.a / 14.0), window);
                    return half4(lerp(UnderWater(-toEye, _EffectTime), from + _UnderColor.rgb * half3(1.6, 2.0, 1.8) * UnderRays(-toEye, _EffectTime) * 0.8, AirSeen(input.calmed.z)), 1.0);
                }
                float far = saturate(input.surf.z / 400.0), nearWater = NearWaterShare(input.surf.z);
                half3 skyUp = input.skyUp.rgb;
                SeaBlown blown = SeaBlownHere(input.blown, input.calmed.x, input.farLook.w, input.surf.z, p.xz);
                float squall = blown.breeze;
                [branch] if (_SeaSquall.w > 0.0) squall = max(squall, Squall(p.xz));
                float3 lee = blown.lee;
                float gust = SeaLeeGusted(blown.gust + 1.6 * squall, lee);
                float wind = _SeaWind.w * gust;
                float calmRatio;
                float calmLevel = CalmAt(p.xz, calmRatio);
                float2 near = SeaNear(input.local.xy), calmDx = ddx(near), calmDy = ddy(near);
                float glass = 0.0;
                [branch] if (calmLevel > 0.0) glass = Oily(near, calmLevel, calmDx, calmDy);
                float ruffle = max(saturate((calmRatio - 1.0) / 3.0), lee.z), slick = lee.y * (1.0 - lee.z);
                wind *= calmRatio;

                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                SeaWeathered weathered = SeaWeatheredHere(input.weather, input.farLook.w, p.xz, light.direction);
                float3 over = weathered.over;
                float2 mine = input.atTheEye.xy;
                float shade = clamp(over.x / max(mine.x, 0.05), 0.25, 3.0);
                float rain = over.z;
                #ifdef SEA_MET
                StormSea storm = StormSeaHere(input.stormLit, input.stormBlown, input.stormShut, input.farLook.w, p, light.direction, over.y, input.surf.z);
                #else
                StormSea storm = NoStorm();
                #endif
                shade *= storm.skyLeft * storm.skyLeft;
                ruffle = StormRaised(ruffle, storm.front);
                float local = clamp(StormRaised(_SeaWind.z + 2.6 * (over.y - mine.y), storm.level), 0.0, 5.999);
                float blow = local * lerp(1.0, gust, 0.8);
                int rung = (int)local;
                wind *= lerp(_SeaSpeedBy7[rung], _SeaSpeedBy7[rung + 1], local - rung) / max(_SeaWind.w, 0.1);
                float foldsAt = lerp(_SeaFoldBy7[rung], _SeaFoldBy7[rung + 1], local - rung);

                bool oldFoam = _FoamTorn.x < 1.0, whalesHere = SeaHasWhales() && _SeaWhales.x + _SeaWhales.y > 0.5;
                float3 a0 = 0.0, a1 = 0.0, b0 = 0.0, b1 = 0.0, c0 = 0.0;
                #if defined(SEA_FROM_HIGH)
                float highGone = HighSeen(input.surf.z * lerp(HighCarriesOn, 1.0, saturate(_MainLightPosition.y * SwellSunUp)));
                bool detailed = true;
                float highLowSun = HighLowSun(_MainLightPosition.y) * (1.0 - saturate(input.atTheEye.w)), ripplesFiner = lerp(1.0, HighFiner, highLowSun * _SeaFromHigh.y);
                #else
                bool detailed = oldFoam || whalesHere;
                static const float ripplesFiner = 1.0;
                #endif
                float3 level = 0.0;
                [branch] if (detailed || oldFoam || whalesHere || _SeaPoolCount > 0.5 || _SeaSquallCrests > 0.0) level = DetailLevel(input.surf.z * ripplesFiner);
                [branch] if (detailed)
                {
                    a0 = DetailFrom(near, calmDx, calmDy, 9.0, float2(1.0, 0.0), _SeaDriftA.xy, level);
                    a1 = DetailFrom(near, calmDx, calmDy, 9.0, float2(0.809, 0.588), _SeaDriftA.zw, level);
                    b0 = DetailFrom(near, calmDx, calmDy, 3.7, float2(0.857, 0.515), _SeaDriftB.xy, level);
                    b1 = DetailFrom(near, calmDx, calmDy, 3.7, float2(-0.342, 0.940), _SeaDriftB.zw, level);
                }
                [branch] if (oldFoam)
                {
                    c0 = Detail(near, calmDx, calmDy, 1.3, float2(0.391, 0.921), _SeaDriftC.xy);
                    c0.z = lerp(0.5, c0.z, 1.0 - saturate(input.surf.z / 70.0));
                }

                float whole = _Ripple * _Ripple * (0.003 + 0.00512 * wind) * (1.0 + 0.8 * rain) * CalmRough(glass);
                float2 slope = 0.0, softSlope = 0.0;
                float seen = 0.0, squeeze = 0.0;
                if (_SeaSmallSize.w > 0.5)
                {
                    float2 fx = ddx(input.local.xy), fy = ddy(input.local.xy);
                    float major = max(length(fx), length(fy)), minor = min(length(fx), length(fy));
                    float lod = log2(max(sqrt(major * max(minor, major / 8.0)) * 256.0, 1e-4));
                    float4 s0 = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.x + _SeaSmallShiftA.xy);
                    float4 s1 = SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.y + _SeaSmallShiftA.zw);
                    float4 s2 = SAMPLE_TEXTURE2D(_SeaSmall2, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.z + _SeaSmallShiftB.xy);
                    float3 left = saturate(1.0 - max(lod - input.water.xyz, 0.0) / _SeaSmallOctaves.xyz);
                    seen = dot(left, _SeaSmallOctaves.xyz) / _SeaSmallOctaves.w;
                    float steep = sqrt(0.85 * whole);
                    slope = (s0.xy + s1.xy + s2.xy) * (steep * storm.calmed) + storm.stipple;
                    [branch] if (_BeachLook.x > 0.0 && nearWater > 0.0)
                        softSlope = (s0.xy + SAMPLE_TEXTURE2D_LOD(_SeaSmall1, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.y + _SeaSmallShiftA.zw,
                            max(lod, log2(BendSmoothed * 256.0)) - log2(_SeaSmallSize.y)).xy) * steep;
                    squeeze = (s0.w + s1.w + s2.w) * steep;
                }
                float mss = max(whole * (1.0 - 0.85 * seen), lerp(0.0004, 0.00003, glass));
                float farShare = FarWavesShare(), farCrest = 0.0, farSlopes = 0.0;
                float2 farDx = ddx(input.local.zw), farDy = ddy(input.local.zw);
                #if defined(SEA_FROM_HIGH)
                float high = _SeaFromHigh.x;
                float2 highSwell = 0.0;
                float highBroken = min(high * (1.0 + HighBrokenBy * highLowSun), 1.0);
                farShare = max(farShare, highBroken * highLowSun);
                #endif
                [branch] if (farShare > 0.0)
                {
                    #if defined(SEA_FROM_HIGH)
                    [branch] if (highGone > 0.0) slope = HighChopped(input.local.zw + _SeaOrigin.xy, slope, a0.xy, a1.xy, b0.xy, b1.xy,
                        input.surf.z, highGone, HighChop * high * sqrt(saturate(_SeaHs) * CalmRough(glass)), highLowSun);
                    slope += HighWaves(input.local.zw, farDx, farDy, input.farLook, SeaLeeLowered(lee), highBroken, highGone,
                        lerp(1.0, HighWavesAloft, highLowSun * _SeaFromHigh.y), farCrest, farSlopes, highSwell) * farShare;
                    #else
                    slope += FarWaves(input.local.zw, farDx, farDy, input.farLook, SeaLeeLowered(lee), farCrest, farSlopes) * farShare;
                    #endif
                    mss = max(mss - farSlopes * farShare * farShare, mss * FarRoughKept);
                }
                float whaleHoles = 0.0;
                [branch] if (whalesHere)
                {
                    whaleHoles = saturate(a0.z * 0.55 + b1.z * 0.45);
                    float slick = SeaWhaleSlick(p.xz, saturate(b0.z * 0.6 + a1.z * 0.4));
                    slope *= 1.0 - slick;
                    softSlope *= 1.0 - slick;
                    mss = lerp(mss, min(mss, 0.0006), slick);
                }
                farCrest = (farCrest * farShare + input.surf.y) / max(_SeaHs * 0.5, 0.1);

                float wakeFoam;
                float2 wake = Wake(p.xz, wakeFoam);
                [branch] if (wakeFoam > 0.0)
                {
                    float smoothed = 1.0 - WakeSmoothed(wakeFoam);
                    slope *= smoothed;
                    softSlope *= smoothed;
                }
                float4 bedHere = SeaBedAt(p.xz);
                float roughHere = SeaRoughHere(input.calmed.w, input.farLook.w, p.xz);
                float2 great = 0.0;
                [branch] if (_SeaRingCount > 0.5) great = SeaRingFoam(p.xz, input.surf.w, calmDx, calmDy);
                [branch] if (_SeaFlood.w > 0.0) great = max(great, SeaFloodFoam(p.xz, bedHere.w, calmDx, calmDy));
                bool hidden = great.x > RingHides;
                float surfFrom = 0.0, surfHigh = 0.0, surfPresence = 0.0, surfBroken = 0.0, behindA = 1.0, behindB = 1.0, wobble = 0.0;
                float2 surfSlope = 0.0, shoreward = 0.0;
                if (_SeaSurf.w > 0.5)
                {
                    float shelter;
                    shoreward = SeaShoreWayAt(p.xz, shelter);
                    surfFrom = SurfHeight0(roughHere) * SurfLee(shoreward) * shelter * _SeaBedShown;
                    SurfEnvelope(bedHere, surfFrom, surfHigh, surfPresence, surfBroken);
                    [branch] if (surfPresence > 0.0)
                    {
                        wobble = SurfWobble(p.xz);
                        behindA = SurfBehind(bedHere.y, _SeaSurf.x, _SeaSurfPhase.x, wobble);
                        behindB = SurfBehind(bedHere.y, _SeaSurf.y, _SeaSurfPhase.y, wobble);
                        if (surfHigh > 0.0)
                        {
                            float2 travelSlope = -shoreward / sqrt(9.81 * clamp(_SeaLevel - bedHere.x, 0.4, 14.0));
                            float steepness = lerp(SurfShapeSlope(behindA, surfBroken) / _SeaSurf.x, SurfShapeSlope(behindB, surfBroken) / _SeaSurf.y, _SeaSurf.z);
                            surfSlope = clamp(surfHigh * steepness * travelSlope, -3.0, 3.0);
                        }
                    }
                }
                half3 n = normalize(input.normalWS - float3(slope.x + wake.x + surfSlope.x, 0, slope.y + wake.y + surfSlope.y));
                half3 soft = n;
                [branch] if (_BeachLook.x > 0.0 && nearWater > 0.0)
                    soft = normalize(input.normalWS - float3(softSlope.x + wake.x + surfSlope.x, 0, softSlope.y + wake.y + surfSlope.y));

                float3 v = GetWorldSpaceNormalizeViewDir(p);
                light.color = LowSunOnTheSea(light.color);
                float cloud = lerp(SeaCloudedHere(input.calmed.y, input.farLook.w, p.xz, light.direction), 1.0, saturate(over.y * 2.0));
                cloud = StormShaded(cloud * GreatShadow(p), storm);
                float sunOver = weathered.sunOver;
                half3 sun = light.color * (0.35 + 0.65 * light.shadowAttenuation) * clamp(sunOver / max(mine.x, 0.05), 0.25, 3.0) * cloud;

                float night = saturate(_Night.x);
                float depth = input.surf.w;
                float murk = max(_SeaMurk - 1.0, 0.0);
                half3 absorbed = half3(0.3, 0.07, 0.045) * _SeaMurk;
                absorbed.yz += half2(0.01, 0.04) * murk;
                half2 murkLit = half2(0.006, 0.005) * murk;
                half3 scattered = half3(0.0015, 0.003, 0.0055) + murkLit.xxy;
                [branch] if (_SeaGlow.z * (1.0 - _Night.x) > 0.0) SeaStained(input.local.zw + _SeaOrigin.xy, absorbed, scattered);
                #ifdef SEA_MET
                half milk = 0.0;
                [branch] if (_SeaChalkMilk.w > 0.0) milk = SeaChalkMilk(p.xz, absorbed, scattered);
                #endif
                half3 flash = FlashOnWater(p), color = 0.0;
                float blue = saturate(_SeaBlue) * (1.0 - FogTakesBlue * saturate(_FogDrifts * _FogLook.x)), blueOpen = blue * smoothstep(BlueShoal, BlueOpen, depth);
                #ifdef SEA_MET
                [branch] if (milk > 0.0)
                {
                    blue *= 1.0 - milk;
                    blueOpen *= 1.0 - milk;
                }
                #endif
                [branch] if (blueOpen < 1.0)
                {
                    half3 body = _WaterBright * scattered / (absorbed + scattered) * (1.0 - 0.35 * saturate(gust - 1.0)) * (1.0 - 0.3 * max(squall, ruffle));
                    color = body * (skyUp * sqrt(shade) * lerp(1.0, min(cloud, 1.6), 0.55) + sun * light.direction.y * 0.6 + flash * 0.5);
                }
                float into = blue > 0.0 ? BlueInto(-n.xz / max(n.y, 0.2), v, light.direction) : 0.0;
                BlueUp = blue > 0.0 ? input.atTheEye.z : 1.0;
                float sunward = 0.0;
                [branch] if (BlueUp < 1.0) sunward = BlueSunward(-v, light.direction);
                half3 blueLight = BlueByNight(skyUp * sqrt(shade), p - _WorldSpaceCameraPos) + sun * light.direction.y * 0.6 + flash * 0.5;
                [branch] if (blue > 0.0)
                {
                    BlueShut = StormRaised(input.atTheEye.w, storm.shut * (1.0 - night));
                    float stirred = saturate((_SeaHs * roughHere - 1.3) / 1.6);
                    half3 water = BlueWater(blueLight, into, stirred, max(_StormMurk, over.y * 1.5), sunward);
                    color = lerp(color, lerp(BlueOverSand, 1.0, blueOpen / blue) * water, max(blueOpen, blue * BlueShoalKept));
                }

                #ifdef SEA_MET
                float fanFootprint = length(fwidth(near));
                float muddied = 0.0;
                float2 fan = 0.0;
                [branch] if (_SeaFans[0].z > 0.0)
                {
                    fan = FanAt(p.xz, near, fanFootprint);
                    color = FanOver(color, fan, skyUp * sqrt(shade) + sun * light.direction.y * 0.6 + flash * 0.5, absorbed);
                    muddied = FanHides(fan, depth);
                }
                half3 muddy = color;
                #else
                const float muddied = 0.0;
                #endif
                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float along = FarWaterAlong;
                float stirred = 0.0;
                [branch] if (_BeachLook.x > 0.0 && depth < StirDeepest) stirred = SeaStirred(surfPresence, surfBroken, depth, local);
                [branch] if (nearWater > 0.0 && !hidden && muddied < 1.0)
                    color = lerp(color, SeenThrough(color, screen, input.positionCS.w, v, n, light, shade, absorbed, rain, squeeze, stirred, max(depth, 0.0), soft, along), SeaBedHandedOver(p.xz));
                #ifdef SEA_MET
                [branch] if (!hidden) color = SeaOverFloor(color, _SeaLevel - bedHere.x, input.surf.z, absorbed, blueLight);
                [branch] if (muddied > 0.0) color = lerp(color, muddy, muddied);
                float2 streamPixel = fwidth(p.xz);
                StreamSea stream = (StreamSea)0;
                [branch] if (_SeaStreamRun.w > 0.0) stream = StreamSeaAt(p.xz, streamPixel, input.surf.z);
                [branch] if (stream.share + stream.slow > 0.0) color = StreamWater(color, stream);
                #endif

                float faceSteep = length(input.normalWS.xz);
                #if !defined(SEA_LOW)
                float tip = saturate(input.surf.y / max(_SeaHs * roughHere * 0.55, 0.25) - 0.45);
                [branch] if (tip > 0.0)
                {
                    float toward = pow(saturate(dot(v, -light.direction) * 0.5 + 0.5), 4.0);
                    half3 crossed = exp(-absorbed * lerp(7.0, 1.2, tip)) * (scattered / (scattered + 0.004));
                    color += _CrestBright * crossed * sun * toward * tip * (1.0 - 0.6 * far) * 3.0;
                }
                float stormSea = saturate((_SeaHs * roughHere - ThroughSeaFrom) / ThroughSeaSpan);
                [branch] if (stormSea > 0.0)
                {
                    float facing = saturate(dot(input.normalWS.xz, v.xz) / max(faceSteep * length(v.xz), 1e-4));
                    float underCrest = smoothstep(ThroughCrestFrom, ThroughCrestFull, input.surf.y / max(_SeaHs * roughHere * 0.5, 0.25));
                    float steepFace = smoothstep(ThroughSteepFrom, ThroughSteepFull, faceSteep);
                    float glancing = 1.0 - smoothstep(ThroughGlancingFull, ThroughGlancingFrom, v.y);
                    float thin = underCrest * steepFace * facing * glancing * stormSea;
                    [branch] if (thin > 0.0)
                    {
                        float3 pastWave = normalize(float3(-v.x, max(-v.y, 0.0) + ThroughBeyondUp, -v.z));
                        half3 beyondLight = SampleSH(pastWave) * sqrt(shade) + flash * ThroughFlash;
                        half3 green = exp(-(absorbed + ThroughGreenAbsorbs * (1.0 + murk)) * lerp(ThroughPathThick, ThroughPathThin, underCrest));
                        half3 bottleGreen = lerp(dot(green, half3(0.3, 0.59, 0.11)).xxx, green, 1.0 - ThroughGrey);
                        color += _ThroughBright * bottleGreen * beyondLight * thin * lerp(1.0, ThroughFarKept, far) * ThroughGain;
                    }
                }
                float crestHigh = input.surf.y / max(_SeaHs * roughHere * 0.5, 0.25);
                [branch] if (blue > 0.0 && crestHigh > BlueThinFrom && faceSteep > BlueThinSteepFrom && BlueUp > 0.0)
                    color = lerp(color, BlueCrest(color, blueLight, crestHigh, faceSteep, into), blue);
                #endif

                float alpha = sqrt(mss);
                float sigma = sqrt(0.5 * mss);
                float nv = saturate(dot(n, v));
                float2 meanFacets = float2(5.0 * exp(-2.69 * sigma), 1.0 / (1.0 + 22.7 * sigma * sqrt(sigma)));
                half fresnel = 0.02 + 0.98 * pow(1.0 - nv, meanFacets.x) * meanFacets.y;
                float3 mirrored = reflect(-v, n);
                mirrored.y = abs(mirrored.y);
                mirrored.y += 2.5 * alpha * (1.0 - nv);
                mirrored = normalize(mirrored);
                [branch] if (blue > 0.0) mirrored = normalize(lerp(mirrored, BlueMirrored(mirrored, into, sunward), blue));
                float stormMet, stormLit;
                mirrored = StormMirrored(p, mirrored, stormMet, stormLit);
                float3 starRay = 0.0;
                [branch] if (_Night.x > 0.001)
                {
                    float2 starSwell = input.swell.xy * StarSwellShare * saturate(v.y * v.y / (StarFoldBy * input.swell.z * max(_WorldSpaceCameraPos.y - p.y, 0.5) + 1e-6));
                    starRay = reflect(-v, normalize(float3(-starSwell.x, 1.0, -starSwell.y)));
                    starRay.y = abs(starRay.y);
                }
                float3 starRayDx = ddx(starRay), starRayDy = ddy(starRay);
                half3 sky = GlossyEnvironmentReflection(mirrored, p, sqrt(alpha), 1.0, GetNormalizedScreenSpaceUV(input.positionCS));
                float sharp = saturate((SharpSkyBelow - alpha) / SharpSkyFade);
                half3 points = 0.0;
                [branch] if (sharp > 0.0 && nearWater > 0.0 && !hidden)
                {
                    float2 openAt;
                    half4 open = SkyOnScreen(p, mirrored, screen, openAt);
                    float glow;
                    float lit = FarFlashAlong(mirrored, glow);
                    half3 unlit = min(open.rgb, sky * FarFlashNoBrighter);
                    open.rgb = lerp(open.rgb, unlit * (1.0 + glow * half3(0.72, 0.82, 1.0)), lit);
                    [branch] if (night > 0.001)
                    {
                        float pixel = 2.0 / (abs(UNITY_MATRIX_P._m11) * _ScreenSize.y);
                        float aside = StarAside * StarCoarseLarger * max(StarSmallest, StarSkyWidth * pixel) / pixel;
                        if (open.a > 0.0) open.rgb = lerp(open.rgb, WithoutStars(openAt, open.rgb, aside), night);
                        points = StarsInWater(starRay, starRayDx, starRayDy, ScreenFlipped(p, screen), pixel) * (sharp * night * (1.0 - lit) * nearWater);
                    }
                    sky = lerp(sky, open.rgb, open.a * sharp * nearWater);
                }
                if (fresnel > 0.05 && alpha < 0.3 && nearWater > 0.0 && !hidden)
                {
                    float3 ray = reflect(-v, normalize(lerp(input.normalWS, n, 0.35)));
                    ray.y = max(ray.y, 0.02);
                    half4 thing = Mirrored(p, normalize(ray), input.positionCS.xy, screen);
                    thing.a *= nearWater;
                    sky = lerp(sky, thing.rgb, thing.a * saturate(1.0 - alpha / 0.3));
                    points *= 1.0 - thing.a;
                }
                float mirrorMost = lerp(GlassMirrorMost, NightMirrorMost, night);
                float mirrorSeen = pow(saturate(fresnel), lerp(1.0, NightMirrorPower, night * sharp));
                float mirrorShare = min(mirrorSeen, lerp(1.0, mirrorMost, sharp)) * (1.0 - 0.4 * max(squall, ruffle));
                [branch] if (blue > 0.0) mirrorShare = lerp(mirrorShare, BlueMirror(dot(n, v), meanFacets, into, saturate(dot(normalize(input.normalWS), v)),
                    sunward) * (1.0 - 0.4 * max(squall, ruffle)), blue);
                #ifdef SEA_MET
                [branch] if (_SeaFans[0].z > 0.0) mirrorShare *= FanDulls(fan);
                mirrorShare *= 1.0 - StreamMirrors * stream.share;
                #endif
                [branch] if (blue > 0.0) color *= lerp(1.0, BlueUnderDark(sky, skyUp), blueOpen);
                [branch] if (blue > 0.0) sky = lerp(sky, BlueByNight(BlueSky(sky, blueLight, light.direction.y, sunward), p - _WorldSpaceCameraPos), blue * (1.0 - stormMet));
                sky = StormInWater(sky, stormMet, stormLit, storm);
                [branch] if (_FogDrifts * _FogLook.x > 0.0) sky *= 1.0 - FogWaterShown * _FogDrifts * _FogLook.x * (1.0 - smoothstep(FogWaterNear, FogWaterFar, input.surf.z));
                #if defined(SEA_MET)
                float2 wallsPlace = 0.0;
                float between = 0.0;
                [branch] if (_SeaWallsBy.z > 0.0) between = SeaBetweenWalls(p.xz, wallsPlace);
                [branch] if (between > 0.0)
                {
                    half3 skyThere = skyUp * sqrt(shade);
                    half4 wall = SeaWallSeen(p.xz, wallsPlace, normalize(lerp(reflect(-v, normalize(input.normalWS)), mirrored, 0.6)), light.direction, light.color * cloud, skyThere);
                    sky = lerp(sky, wall.rgb, wall.a * between);
                    color = SeaWallsWater(color, between, depth, skyThere, light.color * cloud, light.shadowAttenuation);
                    mirrorShare = lerp(mirrorShare, mirrorSeen, between);
                }
                #endif
                color = lerp(color, sky, mirrorShare);
                [branch] if (blue * BlueShut * (1.0 - BlueUp) > 0.0) color = lerp(color, BlueSeen(color), blue * BlueShut * (1.0 - BlueUp));
                [branch] if (max(slick, lee.z) > 0.0) color = LeeSeen(color, p, v, slick, lee.z);
                float2 swellSlope = input.swell.xy;
                float swellSteep = max(input.swell.w, SwellFlattest);
                #if defined(SEA_FROM_HIGH)
                swellSlope = lerp(swellSlope, highSwell * HighSwellShown, high);
                #endif
                float swellDaylight = saturate(light.direction.y * SwellSunUp);
                float2 swellEye = v.xz / max(length(v.xz), 1e-4);
                float swellAway = dot(swellSlope, swellEye);
                #if defined(SEA_FROM_HIGH)
                [branch] if (swellDaylight > 0.0)
                #endif
                {
                    float swellToSun = -dot(swellSlope, light.direction.xz) / max(length(light.direction.xz), 1e-4);
                    color *= 1.0 + SwellShown * swellDaylight * clamp((SwellSunShare * swellToSun + (1.0 - SwellSunShare) * swellAway) / swellSteep, -1.0, 1.0);
                }
                #if defined(SEA_FROM_HIGH)
                float highGusts = HighGusts(input.local.zw + _SeaOrigin.xy, input.surf.z, 1.0 - swellDaylight);
                color *= 1.0 - HighGustDark * high * highGusts;
                float highOpen = (1.0 - BlueShut) * (1.0 - night);
                [branch] if (swellDaylight < 1.0)
                {
                    float highDusk = saturate(_Afterglow.x) * highOpen, highPath = 0.0;
                    [branch] if (highDusk > 0.0) highPath = highDusk * HighPath(swellEye, light.direction.xz);
                    color = HighByLowSun(color, sky, FarHaze(p - _WorldSpaceCameraPos), dot(n.xz, swellEye), highPath,
                        clamp(-swellAway / swellSteep, -1.0, 1.0), highGusts, v.y, BlueBehind * highOpen, highDusk, _SeaFromHigh.w * (1.0 - swellDaylight));
                }
                #endif
                color += points;
                float3 h = normalize(light.direction + v);
                float nh = saturate(dot(n, h)), nl = saturate(dot(n, light.direction)), lh = saturate(dot(light.direction, h));
                float d = nh * nh * (mss - 1.0) + 1.0;
                float facets = mss / (PI * d * d);
                float seenBoth = 0.5 / max(nl * (nv * (1.0 - alpha) + alpha) + nv * (nl * (1.0 - alpha) + alpha), 1e-3);
                float direct = saturate(sunOver * 2.0 - 0.5);
                float wideness = saturate((alpha - 0.12) / 0.2);
                float lowSun = 1.0 - saturate(light.direction.y / 0.1);
                half3 glint = lerp(sun, dot(sun, half3(0.3, 0.6, 0.1)) * half3(1.0, 1.0, 1.02), 0.7 * wideness * (1.0 - lowSun));
                half3 glinted = glint * min(lerp(4.0, 11.0, wideness) * facets * seenBoth * (0.02 + 0.98 * pow(1.0 - lh, 5.0)) * nl, 60.0) * direct;
                [branch] if (blue > 0.0) color = lerp(color + glinted, BlueGlint(color, glinted * BlueFacets(nh, mss, v.y), sun, dot(n, v), v, light.direction), blue);
                else color += glinted;
                [branch] if (_MoonSilver > 0.0) color = SilverTinted(color, saturate(_MoonSilver));

                #if defined(SEA_LAMP)
                color += LampInTheSea(p, n, v, max(mss, 0.004), absorbed);
                #endif
                for (int f = 0; f < 4; f++)
                {
                    if (_FireAt[f].w <= 0.0) continue;
                    float3 toFire = _FireAt[f].xyz - p;
                    float away = length(toFire);
                    if (away > 400.0) continue;
                    float3 l = toFire / away;
                    float3 hf = normalize(l + v);
                    float fmss = max(mss, 0.006);
                    float fnh = saturate(dot(n, hf)), fnl = saturate(dot(n, l)), flh = saturate(dot(l, hf));
                    float fd = fnh * fnh * (fmss - 1.0) + 1.0;
                    float spread = fmss / (PI * fd * fd);
                    float both = 0.5 / max(fnl * (nv * (1.0 - alpha) + alpha) + nv * (fnl * (1.0 - alpha) + alpha), 1e-3);
                    float shine = min(spread * both * (0.02 + 0.98 * pow(1.0 - flh, 5.0)) * fnl, 40.0);
                    float fogged = _FogLook.y * away;
                    color += _FireColor.rgb * (_FireAt[f].w * shine * 260.0 / (away * away + 120.0) * exp(-fogged * fogged));
                }

                float2 still = SeaNear(input.local.zw);
                float2 stillDx = ddx(input.local.zw), stillDy = ddy(input.local.zw);
                float breakDepth = max(_SeaHs * 0.9, 0.35);
                float shoreNear = saturate((bedHere.x - _SeaLevel + 1.2) / 0.6) * _SeaBedShown;
                float breaking = 0.0, crest = 0.0, breaker = 0.0, washWobble = 0.0, sheetDeep = 0.0, wetShown = 1.0, rising = 0.0, washFoam = 0.0, washEdge = 0.0;
                [branch] if (_SeaBedShown > 0.0 && (surfPresence > 0.0 || depth < breakDepth || shoreNear > 0.0))
                {
                    breaking = saturate((breakDepth - depth) / breakDepth) * saturate(depth * 4.0);
                    crest = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1) + 0.6);
                    float surfTear = 0.0;
                    [branch] if (surfBroken * surfPresence > 0.0 && input.surf.z > 20.0 && min(abs(behindA), abs(behindB)) < SurfFoamTorn * 2.0) surfTear = SurfFoamTear(p.xz, input.surf.z);
                    float laidA = behindA + surfTear, laidB = behindB + surfTear;
                    float trailA = laidA < 0.0 ? exp(-laidA * laidA / 0.004) : exp(-laidA / 0.2);
                    float trailB = laidB < 0.0 ? exp(-laidB * laidB / 0.004) : exp(-laidB / 0.2);
                    breaker = surfBroken * surfPresence * saturate(surfHigh / 0.05) * lerp(trailA, trailB, _SeaSurf.z);
                    washWobble = surfPresence > 0.0 ? wobble : SurfWobble(p.xz);
                    sheetDeep = SheetDeep(along, v.y, p.y + WorldDrop(length(p.xz - _WorldSpaceCameraPos.xz)) - bedHere.x);
                    float fringe = 0.5;
                    [branch] if (shoreNear > 0.0 && sheetDeep < WashFringeSeen) fringe = WashFringe(WashFoot(p.xz, shoreward, 0.85 * bedHere.w));
                    float edgeAt = shoreNear * (0.003 + 0.065 * fringe * fringe);
                    wetShown = lerp(1.0, smoothstep(edgeAt, edgeAt + 0.012, sheetDeep), shoreNear) * SeaEndsAtAStream(bedHere);
                    rising = WashRising(washWobble);
                    float frontLine = exp(-max(sheetDeep - edgeAt, 0.0) / lerp(0.01, 0.028, rising)) * lerp(0.4, 0.85, rising) * (0.45 + 0.55 * (1.0 - fringe));
                    washFoam = shoreNear * max(frontLine, saturate((0.12 - sheetDeep) / 0.12) * 0.4 * rising);
                    washEdge = shoreNear * exp(-max(sheetDeep - edgeAt, 0.0) / 0.012) * lerp(0.35, 0.95, rising);
                }
                float farOff = saturate((input.surf.z - 20.0) / 60.0);
                float surfLeast = max(max(breaking * crest * 0.4, breaker * 0.75), washFoam) * _SeaBedShown;
                float laceShare = _BeachLook.x > 0.0 && surfLeast > 0.01 ? shoreNear * (1.0 - smoothstep(LaceWhole, 1.0, input.surf.z / LaceReach)) : 0.0;
                bool foams = oldFoam || whalesHere || _SeaPoolCount > 0.5;
                float3 pull = float3(0.0, 0.0, 0.5), tug = pull;
                float foamStarts = fwidth(foams ? input.surf.z + 1.0 : 0.0);
                [branch] if (foams || foamStarts > 0.0)
                {
                    pull = Detail(still, stillDx, stillDy, 23.0, float2(0.94, 0.342), 0.0);
                    tug = Detail(still, stillDx, stillDy, 6.1, float2(0.5, 0.866), 0.0);
                }
                float2 laced = still + pull.xy * 1.6 + tug.xy * 0.35, lacedDx = ddx(laced), lacedDy = ddy(laced);
                float nearer = 1.0, holes = 0.5, gain = 1.4, broken = 0.65, foam = 0.0;
                [branch] if (foams)
                {
                    [branch] if (!detailed && farOff > 0.0) a0 = DetailFrom(near, calmDx, calmDy, 9.0, float2(1.0, 0.0), _SeaDriftA.xy, level);
                    float reach = clamp(log(max(input.surf.z, 1.0) / 22.0) / log(3.3), 0.0, 2.99);
                    nearer = pow(3.3, floor(reach));
                    holes = lerp(Bubbles(laced, lacedDx, lacedDy, nearer), Bubbles(laced, lacedDx, lacedDy, nearer * 3.3), smoothstep(0.0, 1.0, frac(reach)));
                    holes = saturate(holes + (pull.z - 0.5) * 0.9 + (tug.z - 0.5) * 0.4);
                    float untiled = lerp(Lumps(laced, nearer), Lumps(laced, nearer * 3.3), smoothstep(0.0, 1.0, frac(reach)));
                    float lumps = saturate(0.5 + (untiled - 0.5) * 3.2 + (a0.z - 0.5) * 0.4);
                    holes = lerp(holes, lumps, saturate((input.surf.z - 20.0) / 60.0));
                    gain = lerp(2.2, 1.4, saturate(input.surf.z / 220.0));
                    broken = 0.3 + 0.7 * saturate(1.3 - holes * 1.5);
                }
                float surf = max(max(breaking * crest * 0.4, breaker), washFoam) * _SeaBedShown;
                [branch] if (oldFoam)
                {
                    float lace = saturate(a0.z * b1.z * 2.6 + (b0.z - 0.5) * 0.6);
                    float fold = saturate((_FoamFold - input.surf.x) / 0.35);
                    foam = saturate(fold * (0.55 + 1.1 * lace) - (1.0 - fold) * 0.1);
                    float white = saturate((blow - 2.0) / 2.0);
                    float top = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1));
                    float patch = smoothstep(0.38, 0.62, SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, near / 67.0 + _SeaDriftA.xy * 0.13).b);
                    float torn = saturate(lace + (c0.z - 0.5) * 0.5 * (1.0 - saturate(input.surf.z / 45.0)));
                    foam = max(foam, white * saturate((top - 1.05 + 0.5 * white + (torn - 0.45) * 0.7) * 1.6) * (0.3 + 1.0 * torn) * lerp(1.0, 0.35 + 0.65 * patch, saturate(_SeaHs / 4.0 - 0.5)));
                    float blown = saturate((blow - 2.6) / 1.2);
                    float lines = Streaks(near, _SeaStreakA) + Streaks(near, _SeaStreakB);
                    foam = max(foam, blown * lines * saturate(a1.z * 2.4 - 0.7) * (0.1 + 0.9 * lace) * 0.7 * _Streaks * (1.0 - far * 0.7) * saturate(input.surf.z / 30.0));
                    if (_SeaFoamRect.w > 0.5)
                    {
                        float2 fuv = (input.local.zw - _SeaFoamRect.xy) * _SeaFoamRect.z;
                        float2 fe = min(fuv, 1.0 - fuv);
                        float within = saturate(min(fe.x, fe.y) * 12.0);
                        float2 keptAndFresh = SAMPLE_TEXTURE2D(_SeaFoamTex, sampler_LinearClamp, fuv).rg;
                        float kept = keptAndFresh.x;
                        kept = min(kept, lerp(1.5, 0.72, saturate((input.surf.z - 15.0) / 70.0)));
                        float stays = saturate((kept * 1.5 - holes * 0.85) * gain) * saturate(kept * 5.0) * (1.0 - 0.3 * holes);
                        float breakingNow = smoothstep(0.05, 0.8, keptAndFresh.y) * broken * 0.9;
                        float laceLeft = saturate((min(kept, 0.3) * 1.5 - Bubbles(laced, lacedDx, lacedDy, 1.0) * 0.85) * gain) * saturate(kept * 5.0) * (0.6 + 0.4 * broken);
                        stays = lerp(stays, max(breakingNow, laceLeft * 0.8), farOff);
                        float streak = FoamStreaks(still, _SeaStreakA, _SeaStreakB);
                        stays = max(stays, _SeaFoamFold.z * saturate(kept * 3.0) * streak * streak * saturate(1.0 - holes * 1.2) * 0.8
                            * saturate((input.surf.z - 4.0) / 12.0) * saturate(2.0 - input.surf.z / 60.0));
                        float folding = saturate((foldsAt + 0.1 - input.surf.x) / _SeaFoamFold.y) * 0.72;
                        float beyond = saturate((folding * 1.5 - holes * 0.85) * gain) * (1.0 - 0.3 * holes) * (1.0 - 0.5 * far);
                        beyond = lerp(beyond, folding * broken * 0.9, farOff);
                        foam = lerp(beyond, stays, within);
                    }
                    float farWhite = FarWhite(wind, a1.z, input.surf.z);
                    [branch] if (farShare > 0.0) farWhite =
                        lerp(farWhite, FarCaps(still, _SeaWind.xy, farDx, farDy, FarWhiteCover(wind, 1.0 - smoothstep(0.05, 0.4, v.y)), farCrest),
                        farShare);
                    foam = max(foam, saturate(farWhite * OnFarCrests(farCrest)));
                }
                foam *= 1.0 - glass;
                float glowNight = GlowNight(), glowTorn = 0.0;
                [branch] if (_FoamTorn.x > 0.0)
                {
                    float2 square = (input.local.zw - _SeaFoamRect.xy) * _SeaFoamRect.z, edge = min(square, 1.0 - square);
                    float inside = saturate(min(edge.x, edge.y) * 12.0) * step(0.5, _SeaFoamRect.w);
                    float4 laidThere = TornLaidAt(square, still, FrothPixel(stillDx, stillDy)) * inside * (1.0 - glass);
                    TornWind blows = TornBlows(local, input.surf.y / max(_SeaHs * 0.5, 0.1));
                    float low = 1.0 - smoothstep(0.06, 0.25, v.y), closer = lerp(1.0, 0.15, blows.caps),
                        afar = max(1.0 - inside, lerp(TornCapsInside, 1.0, blows.caps) * smoothstep(closer * lerp(TornCapsFrom, TornLowFrom, low), closer * lerp(TornCapsWhole, TornLowWhole, low),
                        input.surf.z)), deepest = max(length(stillDx), length(stillDy)),
                        specks = smoothstep(TornSpecksFrom, TornSpecksWhole, deepest * lerp(1.0, 1.0 / TornSpecksLow, low));
                    afar = StormRaised(afar, storm.caps);
                    float caps = 0.0;
                    [branch] if (afar > 0.0 && !hidden) caps = afar * _FoamTorn.y * blows.more * FarWhiteCover(wind, 1.0 - smoothstep(0.05, 0.4, v.y))
                        * max(saturate(OnFarCrests(farCrest)), TornOffCrests) * (1.0 - glass);
                    [branch] if (caps > 0.0 && specks < 1.0) laidThere = max(laidThere, TornCaps(still, stillDx, stillDy, caps) * (1.0 - specks));
                    foam *= 1.0 - _FoamTorn.x;
                    float onlyMany = smoothstep(TornAfarFrom, TornAfarGone, deepest);
                    [branch] if (caps > 0.0 && specks > 0.0 && onlyMany > 0.0) foam = max(foam, _FoamTorn.x * TornSpecks(still, stillDx, stillDy, caps / blows.more) * onlyMany);
                    [branch] if (caps > 0.0 && specks > 0.0 && onlyMany < 1.0)
                    {
                        float seenAfar = TornCapsAfar(still, stillDx, stillDy, caps, low) * specks * (1.0 - onlyMany);
                        laidThere = max(laidThere, seenAfar * float4(0.3, 0.5, 0.6, 1.0));
                    }
                    bool torn = !hidden && TornLies(laidThere, blows);
                    [branch] if (torn)
                    {
                        half3 tornLight = skyUp * lerp(1.7 * sqrt(shade), 1.0, night)
                            + sun * 0.5 * lerp(1.0, clamp(dot(n, light.direction) / max(light.direction.y, 0.15), 0.3, 1.5), 0.7) + flash;
                        tornLight = FoamLitLow(tornLight, skyUp, sun, dot(n, light.direction), light.direction.y);
                        [branch] if (_MoonSilver > 0.0) tornLight = SilverTinted(tornLight, saturate(_MoonSilver));
                        color = lerp(color, TornFoam(still, stillDx, stillDy, laidThere, blows, tornLight, color), _FoamTorn.x);
                    }
                    glowTorn = GlowTorn(laidThere.y, laidThere.w);
                }
                float frontA = behindA < 0.0 ? -0.5 : 0.35, frontB = behindB < 0.0 ? -0.5 : 0.35;
                [branch] if (surfHigh > 0.0) color *= 1.0 + 0.5 * surfHigh * (1.0 - surfBroken) * lerp(frontA * exp(-behindA * behindA / 0.03), frontB * exp(-behindB * behindB / 0.03), _SeaSurf.z);
                float shoreLace = 0.0;
                [branch] if (laceShare < 1.0) shoreLace = SurfFoam(still, stillDx, stillDy, shoreward, bedHere.w, washWobble, surf);
                float laceFine = -1.0;
                float2 carried = 0.0;
                [branch] if (laceShare > 0.0)
                {
                    carried = still - SeaShoreCarried(p.xz, washWobble);
                    float trailing = max(breaker * lerp(0.45, 1.0, breaker), washFoam);
                    trailing = max(trailing, shoreNear * lerp(0.28, 0.62, rising) * smoothstep(0.4, 0.02, sheetDeep));
                    float lacy = WashLace(carried, stillDx, stillDy, n.xz, saturate(trailing), laceFine);
                    shoreLace = lerp(shoreLace, max(lacy, washEdge), laceShare);
                }
                foam = max(foam, shoreLace);
                [branch] if (great.y > 0.0)
                {
                    color *= 1.0 + WakeStain * great.y;
                    foam = max(foam, great.x);
                }
                foam *= 1.0 - far * 0.5;
                float wakeThick = WakeThick(wakeFoam);
                [branch] if (wakeThick > 0.0)
                {
                    color *= 1.0 + WakeStain * wakeThick;
                    foam = max(foam, WakeWhite(wakeThick, still, stillDx, stillDy, n.xz));
                }
                [branch] if (SeaHasWhales() && _SeaWhales.x > 0.5) foam = max(foam, SeaWhaleWash(p.xz, a1.z, saturate(holes * 0.75 + whaleHoles * 0.25)));
                float throat;
                float pooled = WhirlpoolFoam(p.xz, nearer, pull.xy * 1.6 + tug.xy * 0.35, (pull.z - 0.5) * 0.9 + (tug.z - 0.5) * 0.4, throat);
                color *= 1.0 - 0.55 * throat;
                foam = max(foam, pooled);
                #ifdef SEA_MET
                float warned = _SeaSquallCrests * saturate(squall);
                [branch] if (warned > 0.0)
                {
                    color *= 1.0 - 0.45 * warned;
                    [branch] if (!detailed)
                    {
                        a0 = DetailFrom(near, calmDx, calmDy, 9.0, float2(1.0, 0.0), _SeaDriftA.xy, level);
                        b0 = DetailFrom(near, calmDx, calmDy, 3.7, float2(0.857, 0.515), _SeaDriftB.xy, level);
                        b1 = DetailFrom(near, calmDx, calmDy, 3.7, float2(-0.342, 0.940), _SeaDriftB.zw, level);
                    }
                    float whiter = smoothstep(0.5, 0.8, saturate(a0.z * b1.z * 2.6 + (b0.z - 0.5) * 0.6));
                    foam = max(foam, warned * whiter * (1.0 - far * 0.4));
                }
                foam = max(foam, stream.foam * (1.0 - stream.weed));
                [branch] if (stream.weed > 0.0) color = lerp(color, StreamWeedLit * (skyUp * sqrt(shade) + sun * 0.5 + flash), stream.weed);
                #endif
                [branch] if (foam > 0.0)
                {
                    half3 foamLight = skyUp * lerp(1.7 * sqrt(shade), 1.0, night) + sun * 0.5 + flash;
                    [branch] if (_FoamTorn.x > 0.0) foamLight = lerp(foamLight, FoamLitLow(foamLight, skyUp, sun, dot(n, light.direction), light.direction.y), _FoamTorn.x);
                    [branch] if (_MoonSilver > 0.0) foamLight = SilverTinted(foamLight, saturate(_MoonSilver));
                    [branch] if (laceFine >= 0.0 && great.x < foam) foamLight *= LaceThick(carried, laceFine);
                    #if defined(SEA_LAMP)
                    foamLight += LampOn(p, n);
                    #endif
                    color = lerp(color, _Foam.rgb * foamLight, foam);
                }

                [branch] if (glowNight > 0.0)
                {
                    float glowSurf = max(max(breaker * saturate(1.2 - 1.6 * max(lerp(behindA, behindB, _SeaSurf.z), 0.0)), washFoam * rising), 0.8 * breaking
                        * saturate((crest - 0.7) * 4.0)) * _SeaBedShown;
                    color += glowNight * GlowSeen(p.xz, still, input.local.zw, glowTorn, foam,
                        max(glowSurf * GlowComesIn(SurfPastBreaking(bedHere, surfFrom), still), GlowSquall * Squall(p.xz)));
                }

                [branch] if (_IceWall.y > 0.0)
                    color = lerp(color, dot(color, half3(0.3, 0.5, 0.2)) * half3(0.8, 0.96, 1.02), 0.6 * smoothstep(_IceWall.x - _IceWall.y, _IceWall.x - _IceWall.z, p.z));
                color = StormFoot(color, p, storm, skyUp, 1.0 - nv);
                float3 byTheLine = SeaByTheLine(p, v.y, input.water.w, input.skyUp.w);
                #if defined(SEA_FROM_HIGH)
                half3 drawn = HighAired(color, p, v.y, BlueShut, light.direction.y, byTheLine.x);
                #else
                half3 drawn = SeaAired(color, p, input.surf.z, byTheLine.x);
                #endif
                drawn = SeaMeetsTheSky(drawn, byTheLine, v.y, screen);
                return half4(WetEdge(screen, drawn, wetShown, nearWater), 1.0);
            }
            ENDHLSL
        }
    }
}
