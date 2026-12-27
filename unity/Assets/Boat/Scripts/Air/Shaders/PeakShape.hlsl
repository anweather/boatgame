// The shape of the cloud on an island's peak: how thick it is at a place in its own metres (along the wind z, across it x,
// over its foot y). Read by the cloud itself (Sky/Shaders/PeakCap.shader) and by all that stands in it (PeakCloud.hlsl); who
// includes it names the noise it is made of (PEAK_STUFF) and its sampler (PEAK_SAMPLER).
#ifndef BOAT_PEAK_SHAPE
#define BOAT_PEAK_SHAPE

float4 _PeakCap, _PeakCapAt, _PeakCapWay, _PeakCapReach;

static const float CapUnder = 0.6, CapHighest = 1.2, CapTailWide = 1.3, CapPours = 0.55, CapPouredBy = 0.4, CapTorn = 0.34, CapTornLee = 1.0, CapLeast = 0.03, CapWhole = 0.4;

float CapBroad(float2 xz, float size, float slice)
{
    return SAMPLE_TEXTURE3D_LOD(PEAK_STUFF, PEAK_SAMPLER, float3(xz.x / size, slice, xz.y / size), 1.0).r;
}

float3 CapFlowed(float3 q)
{
    return float3(q.x + _PeakCap.w * 977.0, q.y, q.z - _PeakCap.y);
}

float CapEnvelope(float3 q, out float local)
{
    local = 1.0;
    float wide = _PeakCapWay.z, tall = _PeakCapWay.w, tail = saturate(q.z / _PeakCapAt.w);
    if (q.z < -wide || q.z > _PeakCapAt.w) return 0.0;
    float before = min(q.z, 0.0) / wide, poured = q.y + tall * (CapPours * smoothstep(0.0, CapPouredBy, tail) + 0.45 * before * before);
    if (abs(q.x) > wide * (1.0 + CapTailWide * tail) || poured > tall * CapHighest || poured < -CapUnder * tall) return 0.0;
    float2 flowed = CapFlowed(q).xz;
    float bend = (CapBroad(flowed, 2600.0, 0.31) - 0.5);
    float across = (q.x - bend * wide * tail) / (wide * lerp(1.0, CapTailWide, tail));
    float round = saturate(1.0 - across * across - before * before);
    if (round <= 0.0) return 0.0;
    round = sqrt(round);
    float lumps = CapBroad(flowed, 520.0, 0.13), torn = CapBroad(flowed + q.y * 0.6, 300.0, 0.57);
    float top = tall * (0.25 + 0.75 * round) * (0.75 + 0.6 * lumps) * lerp(1.0, 0.45, smoothstep(0.0, 0.6, tail));
    float h = poured / top;
    if (h >= 1.0) return 0.0;
    local = saturate(h);
    float whole = round * (1.0 - local * local) * smoothstep(-CapUnder * tall, 0.1 * tall, poured);
    return saturate(whole * lerp(0.8, 1.15, _PeakCap.x) - (torn * 0.6 + lumps * 0.4) * lerp(CapTorn, CapTornLee, smoothstep(0.05, 0.75, tail)) + CapWhole * (1.0 - tail) * whole);
}

#endif
