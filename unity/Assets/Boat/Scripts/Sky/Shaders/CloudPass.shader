// The clouds traced at low resolution and kept from frame to frame (CloudFeature; the technique is the
// shipped one, docs/design/reports/Realistic sky and weather.md, phase 2):
//   0 Trace: march the clouds and the rain for each texel of a half-resolution view, starting each
//     march at a different offset every frame (a hash of the traced texel stepped on by the golden ratio
//     each frame, B389: fixed, not random, so it doesn't break D2, and with no pattern a turning view
//     could freeze onto the sky as rows of dashes);
//   1 Resolve: blend the new trace (where a pixel was not traced this frame, a third as much of the trace
//     smoothed up to it, B389, B404: as much, it swung with which pixel of four was traced) into what was kept, found where it was last frame by the camera's
//     turning and by its moving against the cloud seen there (the trace's distance to it, F37: flying,
//     the clouds near move across the view), clamped to the new frame's neighbourhood so moving clouds
//     don't smear (with -clouds-at-once, SKY_AT_ONCE: each dot counts how often it was worked out and takes the plain mean until it was often enough, CloudsAtOnce.cs).
//     The grain averages out; the skybox (Sky.shader) looks the result up by direction.
//     The rays at sunrise and sunset go to a second picture, blurred and kept over more frames.
//   9 Rays: after the trace, while a low sun's rays can show, their shade into the red of the trace's second target alone;
//  11 Open: before the trace, for each tile of 4 by 4 dots whether the solid things' depth leaves any sky in it; a dot in a
//     tile with no sky in it or round it is not marched, and what is kept there is marked (Behind) so that it is made
//     afresh when the land lets go of it (#1779);
//   4 Over: with the sea of cloud asked for (#1490) and the eye over the clouds' base, the kept clouds below
//     the horizon laid over the sea, at the depth where each look enters the clouds, so what stands nearer hides them;
//     with a mountain through the clouds (SKY_COAST, Sky.mountainStands) at the depth of the floor of cloud itself (OvercastFloor.hlsl FloorMet), so it laps round the rock as a sea does
// round a coast.
Shader "Hidden/Boat/Cloud Pass"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        HLSLINCLUDE
        #pragma target 3.5
        #pragma use_dxc metal
        #include "SkyCommon.hlsl"

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
        };

        Varyings Vert(uint id : SV_VertexID)
        {
            Varyings o;
            o.positionCS = GetFullScreenTriangleVertexPosition(id);
            o.uv = GetFullScreenTriangleTexCoord(id);
            return o;
        }

        #include "CloudTraced.hlsl"

        TEXTURE2D(_CloudOpen);
        float _CloudOpenAsked;
        static const int OpenTile = 4;
        static const float Behind = -1000.0;

        bool BehindLand(float2 block)
        {
            if (_CloudOpenAsked < 0.5) return false;
            int2 tile = int2(block) / OpenTile;
            float open = 0.0;
            [loop] for (int k = 0; k < 9; k++) open += LOAD_TEXTURE2D(_CloudOpen, max(tile + int2(k % 3, k / 3) - 1, 0)).r;
            return open < 0.5;
        }
        ENDHLSL

        Pass
        {
            Name "Trace"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Trace
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_NO_STRIPES
            #pragma multi_compile_fragment _ SKY_CLEAR_EVENING
            #pragma multi_compile_fragment _ SKY_FLASH
            #pragma multi_compile_fragment _ SKY_STORM
            #pragma multi_compile_fragment _ SKY_MOUNTAIN
            #pragma multi_compile_fragment _ SKY_STORM_ALOFT

            struct Traced
            {
                float4 clouds : SV_Target0;
                float2 rays : SV_Target1;
            };

            Traced Trace(Varyings i)
            {
                Traced o;
                float seen;
                float2 block = floor(i.uv * TracedSize());
                o.clouds = float4(0.0, 0.0, 0.0, 1.0);
                o.rays = float2(1.0, CloudSeenNowhere * 0.001);
                [branch] if (BehindLand(block)) return o;
                o.clouds = CloudsTraced(block, seen);
                o.rays = float2(1.0, seen);
                return o;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Resolve"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Resolve
            #pragma multi_compile_fragment _ SKY_RAYS
            #pragma multi_compile_fragment _ SKY_AT_ONCE

            TEXTURE2D(_CloudTraced); SAMPLER(sampler_CloudTraced);
            TEXTURE2D(_CloudHistory); SAMPLER(sampler_CloudHistory);
            TEXTURE2D(_CloudRaysTraced); SAMPLER(sampler_CloudRaysTraced);
            TEXTURE2D(_CloudRaysHistory); SAMPLER(sampler_CloudRaysHistory);
            float _CloudBlend;
            float _CloudRaysBlend;
            float _CloudHistoryValid;
            float3 _CloudMoved;
            float _CloudFreshSoft;
            static const float UntracedShareOfBlend = 0.33, HeldWhenSparse = 0.1, FliesWhole = 4.0, FliesUnfelt = 0.25;
#ifdef SKY_AT_ONCE
            static const float FreshReach = 1.4;
            static const int FreshAcross = 3;
#else
            static const float FreshReach = 0.7;
            static const int FreshAcross = 5;
#endif
            static const float FreshOwnDepth = 4.0;
            static const float FreshTraces = 0.5, AloneTill = 6.0;
            static const int GatherReach = 2;
            static const float RoomRoundTheTrace = 0.5, DriftWhole = 0.015625, DriftUnfelt = 0.05;

            float SeenOrNowhere(float seen)
            {
                return seen <= 0.0 && _CloudFreshSoft > 0.0 ? CloudSeenNowhere * 0.001 : seen;
            }

            float SeenAt(float2 uv)
            {
                return SeenOrNowhere(SAMPLE_TEXTURE2D_LOD(_CloudRaysTraced, sampler_CloudRaysTraced, uv, 0).g);
            }

            float SeenIn(float2 block)
            {
                return SeenOrNowhere(LOAD_TEXTURE2D(_CloudRaysTraced, int2(block)).g);
            }

            float2 Before(float2 uv, float2 block, out bool inside)
            {
                float seen = SeenIn(block) * 1000.0;
                float3 d = ViewDirection(uv);
                float3 was = seen < CloudSeenNowhere * 0.5 ? d * seen + _CloudMoved : d;
                return ViewUV(normalize(was), _PrevViewRight, _PrevViewUp, _PrevViewForward, _PrevViewTan, inside);
            }

            float4 Fresh(float2 at, float2 size)
            {
                float here = SeenAt(at / size);
                float2 home = floor(at) + 0.5;
                float4 sum = 0.0;
                float weight = 0.0;
                [loop] for (int k = 0; k < FreshAcross * FreshAcross; k++)
                {
                    float2 texel = home + float2(k % FreshAcross, k / FreshAcross) - float(FreshAcross / 2), off = texel - at, uv = texel / size;
                    float away = SeenAt(uv);
                    float w = exp(-FreshReach * dot(off, off) - FreshOwnDepth * abs(away - here) / max(min(away, here), 1e-3)) + 1e-4;
                    sum += w * SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, uv, 0);
                    weight += w;
                }
                return sum / weight;
            }

#ifdef SKY_AT_ONCE
            bool GathersBehindLand(float2 block)
            {
                if (_CloudOpenAsked < 0.5) return false;
                int2 least = max(int2(block) - GatherReach, 0) / OpenTile, most = (int2(block) + GatherReach) / OpenTile;
                float4 open = 0.0;
                [loop] for (int k = 0; k < 16; k++)
                {
                    int2 off = int2(k % 4, k / 4) - 1;
                    float seen = LOAD_TEXTURE2D(_CloudOpen, max(least + off, 0)).r;
                    bool2 toLeast = off <= 1, toMost = off >= most - least - 1 && off <= most - least + 1;
                    open = max(open, seen * float4(toLeast.x && toLeast.y, toMost.x && toLeast.y, toLeast.x && toMost.y, toMost.x && toMost.y));
                }
                return any(open < 0.5);
            }

            float4 KeptSharp(float2 before, float4 plain)
            {
                float2 size;
                _CloudHistory.GetDimensions(size.x, size.y);
                float2 at = before * size, middle = floor(at - 0.5) + 0.5, f = at - middle;
                float2 w0 = f * (-0.5 + f * (1.0 - 0.5 * f)), w1 = 1.0 + f * f * (-2.5 + 1.5 * f), w2 = f * (0.5 + f * (2.0 - 1.5 * f)), w3 = f * f * (-0.5 + 0.5 * f);
                float2 w12 = w1 + w2, near = (middle - 1.0) / size, far = (middle + 2.0) / size, mid = (middle + w2 / w12) / size;
                float2 places[5] = { float2(mid.x, near.y), float2(near.x, mid.y), mid, float2(far.x, mid.y), float2(mid.x, far.y) };
                float shares[5] = { w12.x * w0.y, w0.x * w12.y, w12.x * w12.y, w3.x * w12.y, w12.x * w3.y };
                float4 sum = 0.0;
                float whole = 0.0, least = 0.0;
                [loop] for (int k = 0; k < 5; k++)
                {
                    float4 tap = SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, places[k], 0);
                    sum += shares[k] * tap;
                    whole += shares[k];
                    least = min(least, tap.a);
                }
                return least < 0.0 ? plain : sum / whole;
            }

            float4 NeverAlone(float2 before, float4 c)
            {
                float4 least = 1.0e9, most = -1.0e9;
                [loop] for (int k = 0; k < 8; k++)
                {
                    int at = k < 4 ? k : k + 1;
                    float4 beside = SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before + float2(at % 3 - 1, at / 3 - 1) * _CloudTexel.xy, 0);
                    least = min(least, beside);
                    most = max(most, beside);
                }
                return least.a < 0.0 ? c : clamp(c, least, most);
            }

            #define KEPT_BESIDE float2
#else
            #define KEPT_BESIDE float
#endif
            struct Resolved
            {
                float4 clouds : SV_Target0;
                KEPT_BESIDE rays : SV_Target1;
            };

            float RaysNow(float2 at, float2 size)
            {
                if (!RaysInIt) return 1.0;
                float sum = 0.0, weight = 0.0;
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float w = (2.0 - abs(x)) * (2.0 - abs(y));
                    sum += w * SAMPLE_TEXTURE2D_LOD(_CloudRaysTraced, sampler_CloudRaysTraced, (at + float2(x, y)) / size, 0).r;
                    weight += w;
                }
                return sum / weight;
            }

            void BoundsAcross(float4 near[9], float2 within, inout float4 lo, inout float4 hi, float share)
            {
                float4 least = 0.0, most = 0.0;
                [unroll] for (int k = 0; k < 4; k++)
                {
                    int x = k % 2, y = k / 2, at = y * 3 + x;
                    float w = (x == 0 ? 1.0 - within.x : within.x) * (y == 0 ? 1.0 - within.y : within.y);
                    least += w * min(min(near[at], near[at + 1]), min(near[at + 3], near[at + 4]));
                    most += w * max(max(near[at], near[at + 1]), max(near[at + 3], near[at + 4]));
                }
                float4 room = (most - least) * RoomRoundTheTrace;
                lo = lerp(lo, least - room, share);
                hi = lerp(hi, most + room, share);
            }

            Resolved Resolve(Varyings i)
            {
                Resolved o;
                float2 size = TracedSize();
                float2 pixel = floor(i.uv * _CloudTexel.zw);
                float2 block = floor(pixel / _CloudSparse.z);
                o.clouds = float4(0.0, 0.0, 0.0, Behind);
                o.rays = 1.0;
#ifdef SKY_AT_ONCE
                o.rays.y = 0.0;
                [branch] if (GathersBehindLand(block)) return o;
#else
                [branch] if (BehindLand(block)) return o;
#endif
                bool traced = all(abs(pixel - block * _CloudSparse.z - _CloudSparse.xy) < 0.5);
                float2 smooth = (pixel - _CloudSparse.xy) / _CloudSparse.z + 0.5;
                float4 now = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5) / size, 0);
                float4 rough = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, smooth / size, 0);
                float rays = RaysNow(smooth, size);
                o.clouds = Sound(rough);
                o.rays = rays;
#ifdef SKY_AT_ONCE
                o.rays.y = FreshTraces;
#endif
                bool inside = false;
                float2 before = 0.0;
                [branch] if (_CloudHistoryValid > 0.5) before = Before(i.uv, block, inside);
                [branch] if (inside) inside = SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0).a >= 0.0;
                [branch] if (!inside)
                {
                    [branch] if (_CloudFreshSoft > 0.0) o.clouds = Sound(Fresh(smooth, size));
                    return o;
                }
                float4 lo = now, hi = now, near[9];
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float4 n = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5 + float2(x, y)) / size, 0);
                    near[(y + 1) * 3 + x + 1] = n;
                    lo = min(lo, n);
                    hi = max(hi, n);
                }
                rough = clamp(rough, lo, hi);
                float drift = saturate(length((before - i.uv) * _CloudTexel.zw) / DriftWhole - DriftUnfelt);
                float held = HeldWhenSparse;
                [branch] if (_CloudSparse.w > 0.0)
                {
                    float flies = saturate(length(_CloudMoved) / FliesWhole - FliesUnfelt);
                    drift = max(drift, flies);
                    held = lerp(HeldWhenSparse, 1.0, flies);
                }
#ifdef SKY_AT_ONCE
                BoundsAcross(near, (pixel - block * _CloudSparse.z + 0.5) / _CloudSparse.z, lo, hi, 1.0);
#else
                [branch] if (drift > 0.0) BoundsAcross(near, (pixel - block * _CloudSparse.z + 0.5) / _CloudSparse.z, lo, hi, drift);
#endif
                float4 was = SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0);
#ifdef SKY_AT_ONCE
                [branch] if (drift > 0.0) was = KeptSharp(before, was);
#endif
                float4 kept = clamp(was, lo, hi);
                [branch] if (_CloudSparse.w > 0.0) kept = lerp(was, kept, held);
#ifdef SKY_AT_ONCE
                float2 keptBeside = SAMPLE_TEXTURE2D_LOD(_CloudRaysHistory, sampler_CloudRaysHistory, before, 0).rg;
                float keptRays = keptBeside.r, traces = keptBeside.g;
                float counts = traced ? 1.0 : _CloudSparse.w != 0.0 ? abs(_CloudSparse.w) : UntracedShareOfBlend;
                float share = max(counts / (traces + counts), _CloudBlend * counts);
                o.clouds = Sound(lerp(kept, traced ? now : rough, share));
                [branch] if (traces < AloneTill) o.clouds = NeverAlone(before, o.clouds);
                o.rays = float2(!RaysInIt ? 1.0 : traced ? lerp(keptRays, rays, _CloudRaysBlend) : keptRays, min(traces + counts, 1.0 / _CloudBlend));
#else
                float keptRays = SAMPLE_TEXTURE2D_LOD(_CloudRaysHistory, sampler_CloudRaysHistory, before, 0).r;
                o.clouds = Sound(lerp(kept, traced ? now : rough, traced ? _CloudBlend : _CloudBlend * (_CloudSparse.w != 0.0 ? abs(_CloudSparse.w) : UntracedShareOfBlend)));
                o.rays = !RaysInIt ? 1.0 : traced ? lerp(keptRays, rays, _CloudRaysBlend) : keptRays;
#endif
                return o;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Shadow"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Shadow
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_STORM
            #pragma multi_compile_fragment _ SKY_MOUNTAIN

            #include "CloudShade.hlsl"

            float4 Shadow(Varyings i) : SV_Target
            {
                float3 sun = normalize(_SunDirection);
                if (sun.y < ShadowNone) return 1.0;
                float3 place = ShadedPlace(i.uv);
                float through = ThroughToward(place, sun, 0.0) * StormShadeAfar(place.xz, sun);
                if (_DuskSteady < 0.5) return through;
                float disc = all(abs(i.uv - 0.5) * _CloudShadowRect.w < 1.0) ? DiscFelt(sun) : 0.0;
                [branch] if (disc > 0.0) through = lerp(through, ThroughDisc(i.uv) * StormShadeAfar(place.xz, sun), disc);
                return lerp(1.0, through, smoothstep(ShadowNone, ShadowWhole, sun.y));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Line"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Line
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_CLEAR_EVENING
            #pragma multi_compile_fragment _ SKY_FLASH
            #pragma multi_compile_fragment _ SKY_STORM
            #include "SkyOver.hlsl"

            float4 _HazeGrey;
            float4 _HazeLine;

            float4 Line(Varyings i) : SV_Target
            {
                Silver = _MoonSilver;
                StormsAfarSeen = false;
                float way = floor(i.uv.x * _HazeLine.x) * (2.0 * PI / _HazeLine.x);
                float3 d = JustOverTheLine(way, _HazeLine.y);
                float3 sun = normalize(_SunDirection);
                SkyAir a = SkyAirAt(d, sun);
                float3 night = SilverSky(d, sun, a.air + (_Night.x > 0.001 ? NightGlowAt(d) : 0.0));
                float look = floor(i.positionCS.y);
                float4 c = CloudsAndRain(d, sun, float2(i.positionCS.x, look), (look + 0.5) / _HazeLine.z, a.air, a.deck, a.breaks);
                return float4(SkySeen(a, d, sun, night, c, 1.0, (half3)(_HazeGrey.rgb * FogLit(d, sun)), RainCurtainsOnTheLine(d)), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Over"
            Blend One SrcAlpha
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Over
            #pragma multi_compile_fragment _ SKY_SEA SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_MOUNTAIN
            #pragma multi_compile_fragment _ SKY_COAST

            static const float OverNothing = 0.999;
            TEXTURE2D(_CloudsOver); SAMPLER(sampler_CloudsOver);
#ifdef SKY_MOUNTAIN
            TEXTURE2D(_CloudsBeforeMet); SAMPLER(sampler_CloudsBeforeMet);
#endif

            float4 Over(Varyings i, out float depth : SV_Depth) : SV_Target
            {
                depth = i.positionCS.z;
#ifdef SKY_MOUNTAIN
                if (!CloudsSeenBeneath()) discard;
#else
                if (!SeaOfCloudSeen()) discard;
#endif
                float3 d = ViewDirection(i.uv);
                if (!UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0))) discard;
                float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
                float start, end;
                if (!CloudLayerAlong(o, d, start, end)) discard;
                float4 c = SAMPLE_TEXTURE2D_LOD(_CloudsOver, sampler_CloudsOver, i.uv, 0);
#ifdef SKY_COAST
                if (c.a >= OverNothing) discard;
                [branch] if (start <= 0.0 && _CloudFluff > 0.0 && FloorShare() > 0.5) start = min(FloorMet(d), _Air.z > 0.0 ? _Air.z : 7000.0);
#endif
#ifdef SKY_MOUNTAIN
                float landMet = SAMPLE_TEXTURE2D_LOD(_CloudsBeforeMet, sampler_CloudsBeforeMet, i.uv, 0).r;
                if (landMet > _Air.z * 0.001 * SolidDrawnWithin && landMet < LandBeyondAll) discard;
                start = min(end, _Air.z * SolidDrawnWithin);
#endif
                float4 entered = TransformWorldToHClip(_WorldSpaceCameraPos + d * max(start, 1.0));
                depth = entered.z / entered.w;
                float shown = saturate(_CloudSea);
                return float4(c.rgb * shown, lerp(1.0, c.a, shown));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Fields"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Fields

            float4 Fields(Varyings i) : SV_Target
            {
                float2 xz = i.uv * FieldsSpan;
                return float4(FootprintsRound(xz * GatherScale + GatherShift, 24000.0), Swells(xz), FootprintsRound(xz * SplitScale + SplitShift, 24000.0).r);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Wander"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Wander

            static const float WanderEased = 1500.0;

            float4 Wander(Varyings i) : SV_Target
            {
                float2 xz = i.uv * WanderSpan, sum = 0.0;
                float all = 0.0;
                [loop] for (int k = 0; k < 81; k++)
                {
                    float2 off = float2(k % 9, k / 9) - 4.0;
                    float w = exp(-dot(off, off) / 6.0);
                    float2 at = xz + off * WanderEased;
                    sum += w * float2(Noise2(at / 24000.0, 0.21), Noise2(at / 24000.0, 0.71));
                    all += w;
                }
                return float4(sum / all - 0.5, BroadWander(xz));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Warp"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Warp

            float4 Warp(Varyings i) : SV_Target
            {
                return WarpDrawn(i.uv);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Push"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Push

            float4 Push(Varyings i) : SV_Target
            {
                return PushDrawn(i.uv);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Rays"
            ColorMask 0 0
            ColorMask R 1
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Rays
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_HIGH_CLOUDS

            struct Rayed
            {
                float4 clouds : SV_Target0;
                float2 rays : SV_Target1;
            };

            Rayed Rays(Varyings i)
            {
                Rayed o;
                o.clouds = 0.0;
                o.rays = 1.0;
                float2 block = floor(i.uv * TracedSize());
                [branch] if (!BehindLand(block)) o.rays = LowSunRaysTraced(block);
                return o;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Disc"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Disc
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED

            #include "CloudShade.hlsl"

            float4 Disc(Varyings i) : SV_Target
            {
                return ThroughDiscPart((uint2)i.positionCS.xy);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Open"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Open

            TEXTURE2D_FLOAT(_CloudSolid);
            float4 _CloudSolidSize;

            float4 Open(Varyings i) : SV_Target
            {
                int2 from = int2(floor(floor(i.positionCS.xy) * _CloudSolidSize.zw)), most = int2(_CloudSolidSize.xy) - 1;
                int2 wide = int2(ceil(_CloudSolidSize.zw));
                float open = 0.0;
                [loop] for (int y = 0; y < wide.y; y++)
                [loop] for (int x = 0; x < wide.x; x++)
                    open = max(open, LOAD_TEXTURE2D(_CloudSolid, min(from + int2(x, y), most)).r == UNITY_RAW_FAR_CLIP_VALUE ? 1.0 : 0.0);
                return open;
            }
            ENDHLSL
        }

        Pass
        {
            Name "LandLit"
            Blend DstColor Zero
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment LandLit
            #include "LandLit.hlsl"

            TEXTURE2D(_CloudsOver); SAMPLER(sampler_CloudsOver);
            TEXTURE2D(_LandLitSeen); SAMPLER(sampler_LandLitSeen);

            float4 LandLit(Varyings i, out float depth : SV_Depth) : SV_Target
            {
                depth = UNITY_RAW_FAR_CLIP_VALUE;
                float3 d = ViewDirection(i.uv);
                if (d.y < 0.002) discard;
                float cloud = LandLitBelly(SAMPLE_TEXTURE2D_LOD(_CloudsOver, sampler_CloudsOver, i.uv, 0));
                if (cloud <= 0.01) discard;
                return float4(lerp(1.0, LandLitTint(d, SAMPLE_TEXTURE2D_LOD(_LandLitSeen, sampler_LandLitSeen, i.uv, 0).g * 1000.0), cloud), 1.0);
            }
            ENDHLSL
        }
    }
}
