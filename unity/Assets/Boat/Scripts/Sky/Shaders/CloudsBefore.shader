// The clouds laid over land, houses, people and boats (CloudsBeforePass): drawn only while a mountain stands in the clouds' own heights (CloudsBeforeLand.cs), so without one not a
// line of it runs.
//   0 Trace: the clouds' march for the places of a half-size picture that hold something solid, one in four a frame as the sky's own, stopped at that solid thing; a neighbour takes
// the nearest thing of its four pixels
//     and the next the farthest, in a chequer, so both sides of every edge are marched;
//   1 Resolve: kept from frame to frame as the sky's clouds are, each kept cloud brought to how far this frame's look goes before the two are mixed;
//   2 Lay: over the whole picture before anything see-through is drawn, four kept places a pixel by how near their distance is to the pixel's own, each brought to it. Only where
// something solid was drawn (ZTest NotEqual at the
//     far end), sample by sample, so the sky beside an edge keeps the sky's own clouds and nothing glows.
// What stands beyond all the clouds of its look (the sea under a town in the sky) is left to CloudPass.shader's Over with the clouds already marched for it.
Shader "Hidden/Boat/Clouds Before"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        HLSLINCLUDE
        #pragma target 3.5
        #define SKY_MOUNTAIN
        #define CLOUDS_BEFORE_LAND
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

        #include "CloudsBefore.hlsl"

        struct Kept
        {
            float4 clouds : SV_Target0;
            float4 met : SV_Target1;
        };
        ENDHLSL

        Pass
        {
            Name "Trace"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Trace
            #pragma multi_compile_fragment _ SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_CLEAR_EVENING
            #pragma multi_compile_fragment _ SKY_FLASH

            static const float JitterStep = 0.618034;
            static const int RainBefore = 8;

            float Scattered(float2 at)
            {
                uint s = (uint)at.x + (uint)at.y * 65536u;
                s = s * 747796405u + 2891336453u;
                uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u;
                return ((w >> 22u) ^ w) * (1.0 / 4294967296.0);
            }

            Kept Trace(Varyings i)
            {
                Kept o;
                Silver = _MoonSilver;
                float2 block = floor(i.uv * ceil(_CloudTexel.zw / _CloudSparse.z)), whole = block * _CloudSparse.z + _CloudSparse.xy;
                float jitter = frac(Scattered(block + 4096.0) + _CloudFrame * JitterStep);
                SkyPixelSpread = 2.0 * _CloudViewTan.y * _CloudTexel.y;
                float2 uv = (whole + 0.5) * _CloudTexel.xy;
                float3 d = ViewDirection(uv);
                float km = StopAt(whole, uv, d);
                o.clouds = float4(0.0, 0.0, 0.0, 1.0);
                o.met = float4(km, 0.0, 0.0, CloudSeenNowhere * 0.001);
                [branch] if (km <= 0.0) return o;
                km = StopOf(km, d, km > _Air.z * 0.001 * SolidDrawnWithin ? GroundMetKm(d) : 0.0);
                o.met.x = km;
                [branch] if (km >= LandBeyondAll) return o;
                float3 sun = normalize(_SunDirection);
                DeckOnRay over;
                float3 air = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
                LandStop = km * 1000.0;
                float4 clouds = Clouds(d, sun, whole + 0.5, jitter, air, over.deck, over.breaks);
                float upto = d.y > 0.001 ? min(max(_CloudBase - _WorldSpaceCameraPos.y, 0.0) / d.y, LandStop) : LandStop;
                float4 rain = RainWithin(d, jitter, 0.0, upto, RainBefore, air), belts = MountainRain(d, jitter, LandStop, air);
                rain = float4(belts.rgb + belts.a * rain.rgb, belts.a * rain.a);
                bool under = _WorldSpaceCameraPos.y < _CloudBase;
                o.clouds = float4(under ? rain.rgb + rain.a * clouds.rgb : clouds.rgb + clouds.a * rain.rgb, rain.a * clouds.a);
                o.met = float4(km, rain.a < 0.995 ? 0.0 : max(CloudBegins, 0.0) * 0.001, rain.a < 0.995 ? km : CloudEnds * 0.001, CloudSeenAt * 0.001);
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

            TEXTURE2D(_CloudTraced); SAMPLER(sampler_CloudTraced);
            TEXTURE2D(_CloudHistory); SAMPLER(sampler_CloudHistory);
            TEXTURE2D(_CloudMetTraced); SAMPLER(sampler_CloudMetTraced);
            TEXTURE2D(_CloudMetHistory); SAMPLER(sampler_CloudMetHistory);
            float _CloudBlend, _CloudHistoryValid;
            float3 _CloudMoved;
            static const float UntracedShare = 0.33, FurtherThanBefore = 1.25;

            Kept Resolve(Varyings i)
            {
                Kept o;
                float2 size = ceil(_CloudTexel.zw / _CloudSparse.z), pixel = floor(i.uv * _CloudTexel.zw), block = floor(pixel / _CloudSparse.z), uv = (pixel + 0.5) * _CloudTexel.xy;
                bool traced = all(abs(pixel - block * _CloudSparse.z - _CloudSparse.xy) < 0.5);
                float3 d = ViewDirection(uv);
                float km = StopAt(pixel, uv, d);
                o.clouds = float4(0.0, 0.0, 0.0, 1.0);
                o.met = float4(km, 0.0, 0.0, CloudSeenNowhere * 0.001);
                [branch] if (km <= 0.0) return o;
                km = StopOf(km, d, 0.0);
                bool afar = km >= LandBeyondAll;
                float4 now = 0.0, met = 0.0, lo = 1.0e9, hi = -1.0e9;
                float weight = 0.0, beyond = 0.0;
                float2 at = (pixel - _CloudSparse.xy) / _CloudSparse.z;
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float2 there = clamp(block + float2(x, y), 0.0, size - 1.0), place = (there + 0.5) / size, off = there - at;
                    float4 m = SAMPLE_TEXTURE2D_LOD(_CloudMetTraced, sampler_CloudMetTraced, place, 0);
                    if (m.x <= 0.0) continue;
                    float own = afar ? m.x : km, w = exp(-1.4 * dot(off, off)) * StopsAgree(m.x, own) + 1.0e-5;
                    beyond += m.x >= LandBeyondAll ? w : 0.0;
                    weight += w;
                    if (m.x >= LandBeyondAll) continue;
                    float4 c = CloudUpTo(SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, place, 0), m, own);
                    now += w * c;
                    met += w * float4(own, m.yzw);
                    lo = min(lo, c);
                    hi = max(hi, c);
                }
                [branch] if (weight <= 0.0)
                {
                    o.met.x = 0.0;
                    return o;
                }
                [branch] if (beyond >= 0.5 * weight)
                {
                    o.met.x = LandBeyondAll;
                    return o;
                }
                now /= weight - beyond;
                met /= weight - beyond;
                o.clouds = now;
                o.met = met;
                [branch] if (_CloudHistoryValid < 0.5) return o;
                float seen = min(met.w, met.x) * 1000.0;
                bool inside;
                float2 before = ViewUV(normalize(d * seen + _CloudMoved), _PrevViewRight, _PrevViewUp, _PrevViewForward, _PrevViewTan, inside);
                [branch] if (!inside) return o;
                float4 metBefore = SAMPLE_TEXTURE2D_LOD(_CloudMetHistory, sampler_CloudMetHistory, (floor(before * _CloudTexel.zw) + 0.5) * _CloudTexel.xy, 0);
                bool same = metBefore.x > 0.0 && metBefore.x < LandBeyondAll && met.x < metBefore.x * FurtherThanBefore + 0.002;
                [branch] if (!same) return o;
                float4 was = CloudUpTo(SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0), metBefore, met.x);
                float share = lerp(1.0, traced ? _CloudBlend : _CloudBlend * UntracedShare, StopsAgree(metBefore.x, met.x));
                float4 room = 0.25 * (hi - lo) + 0.01;
                o.clouds = lerp(clamp(was, lo - room, hi + room), now, share);
                o.met = float4(met.x, lerp(min(metBefore.y, met.x), met.y, share), lerp(min(metBefore.z, met.x), met.z, share), met.w);
                return o;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Lay"
            Blend One SrcAlpha
            ZTest NotEqual
            HLSLPROGRAM
            #pragma vertex VertFar
            #pragma fragment Lay

            TEXTURE2D(_CloudsTex); SAMPLER(sampler_CloudsTex);
            TEXTURE2D(_CloudsBefore); SAMPLER(sampler_CloudsBefore);
            TEXTURE2D(_CloudsBeforeMet); SAMPLER(sampler_CloudsBeforeMet);

            Varyings VertFar(uint id : SV_VertexID)
            {
                Varyings o = Vert(id);
#if UNITY_REVERSED_Z
                o.positionCS.z = 0.0;
#else
                o.positionCS.z = o.positionCS.w;
#endif
                return o;
            }

            float SolidKmBeside(float2 uv, float3 d)
            {
                float raw = RawSolid(SolidPixel(uv)), km = SolidIs(raw) ? KmTo(raw, d) : 0.0;
                [branch] if (km > 0.0) return km;
                [unroll] for (int k = 0; k < 8; k++)
                {
                    int n = k < 4 ? k : k + 1;
                    float beside = RawSolid(SolidPixel(uv + (float2(n % 3, n / 3) - 1.0) * _CloudSolidSize.zw)), there = SolidIs(beside) ? KmTo(beside, d) : 0.0;
                    km = there > 0.0 && (km <= 0.0 || there < km) ? there : km;
                }
                return km;
            }

            float4 Lay(Varyings i) : SV_Target
            {
                float3 d = ViewDirection(i.uv);
                float km = SolidKmBeside(i.uv, d);
                float2 at = i.uv * _CloudTexel.zw - 0.5, from = floor(at), part = at - from;
                float4 sum = 0.0;
                float weight = 0.0;
                bool afar = km > _Air.z * 0.001 * SolidDrawnWithin;
                if (!afar && StopOf(km, d, 0.0) >= LandBeyondAll) return float4(0.0, 0.0, 0.0, 1.0);
                float4 mets[4];
                float2 places[4], stops = float2(LandBeyondAll, 0.0);
                [unroll] for (int m = 0; m < 4; m++)
                {
                    places[m] = clamp(from + float2(m & 1, m >> 1) + 0.5, 0.5, _CloudTexel.zw - 0.5) * _CloudTexel.xy;
                    mets[m] = SAMPLE_TEXTURE2D_LOD(_CloudsBeforeMet, sampler_CloudsBeforeMet, places[m], 0);
                    stops = mets[m].x > 0.0 && mets[m].x < LandBeyondAll ? float2(min(stops.x, mets[m].x), max(stops.y, mets[m].x)) : stops;
                }
                [branch] if (afar && stops.y - stops.x > FarStopsApart)
                {
                    float met = GroundMetKm(d);
                    afar = met <= 0.0;
                    km = afar ? km : met;
                }
                [unroll] for (int k = 0; k < 4; k++)
                {
                    float2 near = lerp(1.0 - part, part, float2(k & 1, k >> 1)), place = places[k];
                    float4 met = mets[k];
                    if (met.x <= 0.0 || met.x >= LandBeyondAll) continue;
                    float4 c = SAMPLE_TEXTURE2D_LOD(_CloudsBefore, sampler_CloudsBefore, place, 0);
                    float w = near.x * near.y + 1.0e-3;
                    [flatten] if (!afar)
                    {
                        w *= StopsAgree(met.x, km) + 1.0e-4;
                        c = CloudUpTo(c, met, km);
                    }
                    sum += w * c;
                    weight += w;
                }
                [branch] if (weight < 1.0e-3)
                {
                    [loop] for (int j = 0; j < 12; j++)
                    {
                        float turn = j * 2.399963, out_ = 1.5 + 0.35 * j;
                        float2 place = clamp(floor(at + 0.5 + out_ * float2(cos(turn), sin(turn))) + 0.5, 0.5, _CloudTexel.zw - 0.5) * _CloudTexel.xy;
                        float4 met = SAMPLE_TEXTURE2D_LOD(_CloudsBeforeMet, sampler_CloudsBeforeMet, place, 0);
                        if (met.x <= 0.0 || met.x >= LandBeyondAll) continue;
                        float w = (StopsAgree(met.x, km) + 1.0e-4) * (met.x > 0.5 * km ? 1.0 : 0.05);
                        sum += w * CloudUpTo(SAMPLE_TEXTURE2D_LOD(_CloudsBefore, sampler_CloudsBefore, place, 0), met, km);
                        weight += w;
                    }
                }
                [branch] if (weight < 1.0e-3)
                {
                    float4 all = SAMPLE_TEXTURE2D_LOD(_CloudsTex, sampler_CloudsTex, i.uv, 0);
                    if (all.a < 0.0) all = float4(0.0, 0.0, 0.0, 1.0);
                    float through = max(exp(-MountainThick(_WorldSpaceCameraPos, 0.0) * _CloudDensity * km * 1000.0), all.a);
                    sum = float4(all.rgb * (1.0 - through) / max(1.0 - all.a, 1.0e-3), through);
                    weight = 1.0;
                }
                return sum / weight;
            }
            ENDHLSL
        }
    }
}
