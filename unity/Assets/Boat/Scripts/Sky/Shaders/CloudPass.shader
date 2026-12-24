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
//     don't smear. The grain averages out; the skybox (Sky.shader) looks the result up by direction.
//     The rays at sunrise and sunset go to a second picture, blurred and kept over more frames.
//   9 Rays: after the trace, while a low sun's rays can show, their shade into the red of the trace's second target alone;
//   4 Over: with the sea of cloud asked for (#1490) and the eye over the clouds' base, the kept clouds below
//     the horizon laid over the sea, at the depth where each look enters the clouds, so what stands nearer hides them.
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

        float _CloudFrame;
        float4 _CloudTexel;
        float4 _CloudSparse;

        float2 TracedSize() { return ceil(_CloudTexel.zw / _CloudSparse.z); }

        static const float JitterStep = 0.618034;

        float Scattered(float2 at)
        {
            uint s = (uint)at.x + (uint)at.y * 65536u;
            s = s * 747796405u + 2891336453u;
            uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u;
            return ((w >> 22u) ^ w) * (1.0 / 4294967296.0);
        }

        float3 TracedRay(float2 uv, out float2 whole, out float jitter)
        {
            float2 block = floor(uv * TracedSize());
            whole = block * _CloudSparse.z + _CloudSparse.xy;
            jitter = frac(Scattered(block) + _CloudFrame * JitterStep);
            SkyPixelSpread = 2.0 * _CloudViewTan.y * _CloudTexel.y;
            return ViewDirection((whole + 0.5) * _CloudTexel.xy);
        }
        ENDHLSL

        Pass
        {
            Name "Trace"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Trace
            #pragma multi_compile_fragment _ SKY_FLUFF SKY_LOW_SUN SKY_SEA SKY_COMBED SKY_GLOW SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_FLASH
            #pragma multi_compile_fragment _ SKY_STORM

            struct Traced
            {
                float4 clouds : SV_Target0;
                float2 rays : SV_Target1;
            };

            static const float CloudsUnderTheHorizon = 0.02;

            Traced Trace(Varyings i)
            {
                Traced o;
                Silver = _MoonSilver;
                float2 whole;
                float jitter;
                float3 d = TracedRay(i.uv, whole, jitter);
                o.clouds = float4(0.0, 0.0, 0.0, 1.0);
                o.rays = float2(1.0, CloudSeenNowhere * 0.001);
                bool below = UnderTheHorizon(d + float3(0.0, CloudsUnderTheHorizon, 0.0));
                if (below && !SeaOfCloudSeen()) return o;
                float3 sun = normalize(_SunDirection);
                DeckOnRay over;
                float3 air = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
                float4 clouds = Clouds(d, sun, whole + 0.5, jitter, air, over.deck, over.breaks);
                [branch] if (!below)
                {
                    float4 rain = Rain(d, jitter, air);
                    clouds = float4(rain.rgb + rain.a * clouds.rgb, rain.a * clouds.a);
                    clouds = BeforeStormsAfar(clouds, d, sun, air, over.deck);
                }
                o.clouds = clouds;
                o.rays = float2(1.0, CloudSeenAt * 0.001);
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

            TEXTURE2D(_CloudTraced); SAMPLER(sampler_CloudTraced);
            TEXTURE2D(_CloudHistory); SAMPLER(sampler_CloudHistory);
            TEXTURE2D(_CloudRaysTraced); SAMPLER(sampler_CloudRaysTraced);
            TEXTURE2D(_CloudRaysHistory); SAMPLER(sampler_CloudRaysHistory);
            float _CloudBlend;
            float _CloudRaysBlend;
            float _CloudHistoryValid;
            float3 _CloudMoved;
            float _CloudFreshSoft;
            static const float UntracedShareOfBlend = 0.33, HeldWhenSparse = 0.1;
            static const float FreshReach = 0.7, FreshOwnDepth = 4.0;

            float SeenAt(float2 uv)
            {
                float seen = SAMPLE_TEXTURE2D_LOD(_CloudRaysTraced, sampler_CloudRaysTraced, uv, 0).g;
                return seen <= 0.0 && _CloudFreshSoft > 0.0 ? CloudSeenNowhere * 0.001 : seen;
            }

            float2 Before(float2 uv, float2 block, float2 size, out bool inside)
            {
                float seen = SeenAt((block + 0.5) / size) * 1000.0;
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
                [loop] for (int k = 0; k < 25; k++)
                {
                    float2 texel = home + float2(k % 5, k / 5) - 2.0, off = texel - at, uv = texel / size;
                    float away = SeenAt(uv);
                    float w = exp(-FreshReach * dot(off, off) - FreshOwnDepth * abs(away - here) / max(min(away, here), 1e-3)) + 1e-4;
                    sum += w * SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, uv, 0);
                    weight += w;
                }
                return sum / weight;
            }

            struct Resolved
            {
                float4 clouds : SV_Target0;
                float rays : SV_Target1;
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

            Resolved Resolve(Varyings i)
            {
                Resolved o;
                float2 size = TracedSize();
                float2 pixel = floor(i.uv * _CloudTexel.zw);
                float2 block = floor(pixel / _CloudSparse.z);
                bool traced = all(abs(pixel - block * _CloudSparse.z - _CloudSparse.xy) < 0.5);
                float2 smooth = (pixel - _CloudSparse.xy) / _CloudSparse.z + 0.5;
                float4 now = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5) / size, 0);
                float4 rough = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, smooth / size, 0);
                float rays = RaysNow(smooth, size);
                o.clouds = rough;
                o.rays = rays;
                bool inside = false;
                float2 before = 0.0;
                [branch] if (_CloudHistoryValid > 0.5) before = Before(i.uv, block, size, inside);
                [branch] if (!inside)
                {
                    [branch] if (_CloudFreshSoft > 0.0) o.clouds = Fresh(smooth, size);
                    return o;
                }
                float4 lo = now, hi = now;
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float4 n = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5 + float2(x, y)) / size, 0);
                    lo = min(lo, n);
                    hi = max(hi, n);
                }
                float4 was = SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0), kept = clamp(was, lo, hi);
                [branch] if (_CloudSparse.w > 0.0) kept = lerp(was, kept, HeldWhenSparse);
                float keptRays = SAMPLE_TEXTURE2D_LOD(_CloudRaysHistory, sampler_CloudRaysHistory, before, 0).r;
                o.clouds = lerp(kept, traced ? now : clamp(rough, lo, hi), traced ? _CloudBlend : _CloudBlend * (_CloudSparse.w > 0.0 ? _CloudSparse.w : UntracedShareOfBlend));
                o.rays = !RaysInIt ? 1.0 : traced ? lerp(keptRays, rays, _CloudRaysBlend) : keptRays;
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

            float4 _CloudShadowRect;
            float _CloudShadowLeast;
            static const float ShadowNone = 0.06, ShadowWhole = 0.16, DiscTall = 0.0285, DiscWide = 0.036, DiscFeltBelow = 0.5, DiscFeltNone = 0.9, GoldenTurn = 2.399963;
            static const int DiscParts = 256;

            float ThroughToward(float3 p, float3 sun, float within)
            {
                float depth = 0.0, height = _CloudBase + 80.0, step = 260.0;
                [loop] for (int j = 0; j < 7; j++)
                {
                    depth += DensityAlone(p + sun * ((height + step * within - p.y) / sun.y), true) * step / sun.y;
                    height += step;
                    step *= 1.55;
                }
                return max(exp(-depth * _CloudDensity * 0.45), _CloudShadowLeast);
            }

            float4 Shadow(Varyings i) : SV_Target
            {
                float3 sun = normalize(_SunDirection);
                if (sun.y < ShadowNone) return 1.0;
                float3 p = float3(_CloudShadowRect.x + i.uv.x / _CloudShadowRect.z, 2.0, _CloudShadowRect.y + i.uv.y / _CloudShadowRect.z);
                bool steady = _DuskSteady >= 0.5, atTheEye = all(abs(i.uv - 0.5) * _CloudShadowRect.w < 1.0);
                float disc = steady && atTheEye ? 1.0 - smoothstep(DiscFeltBelow, DiscFeltNone, sun.y) : 0.0;
                float3 aside = normalize(cross(float3(0.0, 1.0, 0.0), sun));
                int parts = disc > 0.0 ? DiscParts : 0;
                float through = 1.0, sum = 0.0;
                [loop] for (int k = 0; k <= parts; k++)
                {
                    float part = k - 1.0, out_ = sqrt(max(part + 0.5, 0.0) / DiscParts), turn = part * GoldenTurn;
                    float3 toward = k > 0 ? normalize(sun + aside * (out_ * cos(turn) * DiscWide) + float3(0.0, out_ * sin(turn) * DiscTall, 0.0)) : sun;
                    float here = ThroughToward(p, toward, k > 0 ? frac(part * 0.754877 + 0.5) : 0.0);
                    if (k > 0) sum += here;
                    else through = here;
                }
                through *= StormShadeAfar(p.xz, sun);
                sum *= StormShadeAfar(p.xz, sun);
                if (!steady) return through;
                through = lerp(through, sum / DiscParts, disc);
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
                SkyAir a = SkyAirAt(d, sun, 0.0);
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

            TEXTURE2D(_CloudsOver); SAMPLER(sampler_CloudsOver);

            float4 Over(Varyings i, out float depth : SV_Depth) : SV_Target
            {
                depth = i.positionCS.z;
                if (!SeaOfCloudSeen()) discard;
                float3 d = ViewDirection(i.uv);
                if (!UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0))) discard;
                float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
                float start, end;
                if (!CloudLayerAlong(o, d, start, end)) discard;
                float4 entered = TransformWorldToHClip(_WorldSpaceCameraPos + d * max(start, 1.0));
                depth = entered.z / entered.w;
                float4 c = SAMPLE_TEXTURE2D_LOD(_CloudsOver, sampler_CloudsOver, i.uv, 0);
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
                float2 whole;
                float jitter;
                float3 d = TracedRay(i.uv, whole, jitter), sun = normalize(_SunDirection);
                if (!RaysSeen(d, sun)) return o;
                DeckOnRay over;
                float3 air = UnderDeck(d, Atmosphere(d, sun), sun, true, over);
                o.rays = RaysShade(d, sun, jitter, air, over.shut);
                return o;
            }
            ENDHLSL
        }
    }
}
