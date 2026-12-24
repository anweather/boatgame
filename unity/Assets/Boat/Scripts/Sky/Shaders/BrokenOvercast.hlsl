// The broken overcast (#1518, under -cloud-fluff): where the overcast averaged over 30 km is thick (CastShare) the heaps give way to one torn
// sheet, its edges now a wall and now a wedge, its underside in dark rolls (CastRolls). With the eye above the clouds (-cloud-sea) the sheet
// gives way in turn to the floor of billows (OvercastFloor.hlsl).
#ifndef BOAT_BROKEN_OVERCAST
#define BOAT_BROKEN_OVERCAST

static const float CastFrom = 0.2, CastFull = 0.27, CastWhole = 0.5, CastMip = 5.0, CastLowest = 60.0, CastSag = 260.0, CastDeep = 1000.0, CastTearAt = 0.41;
static const float CastTearSpan = 0.3, CastOpens = 0.5, CastClosesFrom = 9000.0, CastClosesTo = 40000.0, CastRagged = 1.3, CastDense = 0.8, CastThins = 0.16;
static const float CastBurnFrom = 6000.0, CastBurnTo = 20000.0, CastBurnFar = 0.1, CastBurn = 1.5, CastRollDeep = 0.96, CastGrain = 0.25, CastMeltsFrom = 18000.0;
static const float CastMeltsTo = 80000.0, CastFrays = 900.0;
static const float3 CastStrip = float3(1.27, 1.16, 1.05), CastThrough = float3(1.2, 1.05, 0.88);
static const float3 CastDark = float3(0.07, 0.125, 0.27), CastPale = float3(1.5, 1.75, 2.15);
static const float CastClears = 3.0, CastGathers = 1.2;
static const float LandCapFrom = 0.12, LandCapGone = 0.3;
static const float CastWall = 1.2, CastWedge = 3.5, CastBurnLeast = 0.5, CastRough = 1.6;
static float CastHere = 0.0, CastWay = 0.0, CastOver = 0.0;
static const float CastRoundFrom = 0.12, CastRoundFull = 0.24, GreyBent = 0.3, GreyRollDeep = 0.8;
static const float GreyEdgeStep = 900.0, GreyEdgeSoft = 0.5, GreyEdgeUnlit = 0.06, GreyThinAsThick = 7.0, GreyOpensKept = 0.15, GreyEdgeBurns = 0.45, GreyFraysFrom = -0.5, GreyFraysTo = 2.2;
static float3 CastSpot = 0.0;
static const float3 GreyDark = float3(0.42, 0.48, 0.58), GreyPale = float3(2.6, 2.8, 3.1);

float CastShareOf(float2 xz, float4 broad, float4 round, out float whole)
{
    RoundIs(RoundOf(round));
    whole = smoothstep(CastFull, CastWhole, broad.a);
    return saturate(_CloudFluff) * smoothstep(CastFrom, CastFull, broad.a) * smoothstep(CastRoundFrom, CastRoundFull, round.a)
#ifndef SKY_STORM_ALOFT
        * StormKept(xz) * (1.0 - smoothstep(0.02, 0.1, max(round.b, round.g)))
#endif
        ;
}

float CastShare(float2 xz, out float whole)
{
    whole = 0.0;
    RoundIs(0.0);
    if (_CloudFluff <= 0.0) return 0.0;
    return CastShareOf(xz, RegionAt(xz, CastMip), RegionAt(xz, RoundMip), whole);
}

float CastNoise(float2 xz, float slice)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(xz.x, slice, xz.y), 0).r;
}

float2 CastBends(float2 xz)
{
    return float2(CastNoise(xz / 12000.0, 0.21), CastNoise(xz / 12000.0, 0.71));
}

float CastTorn(float2 xz, float2 bends, float whole)
{
    float2 bent = xz + (bends - 0.3) * 2400.0;
    float tear = CastNoise(bent / 24000.0, 0.47) * 0.6 + CastNoise(bent / 10000.0, 0.63) * 0.4;
    return (CastTearAt + whole * 0.4 - tear) / CastTearSpan;
}

float CastCover(float2 xz, float whole, out float way)
{
    float2 bends = CastBends(xz);
    way = bends.x;
    return CastTorn(xz, bends, whole);
}

float2 CastRollBends(float2 xz)
{
    return float2(CastNoise(xz / 12000.0, 0.11), CastNoise(xz / 12000.0, 0.87));
}

float CastRolled(float2 xz, float2 bends, float grey)
{
    float2 bent = xz + (bends - 0.3) * float2(2600.0, 1900.0) * lerp(1.0, GreyBent, grey);
    bent = float2(bent.x + bent.y, bent.y - bent.x);
    float broad = FootprintsRound(bent * 0.5 + 9000.0, 24000.0).r, fine = CastNoise(bent / 12000.0, 0.57);
    float grain = CastNoise(bent / 5000.0, 0.35) * 0.6 + CastNoise(bent / 2000.0, 0.93) * 0.4 - 0.25;
    return lerp(smoothstep(0.1, 0.75, broad * 0.65 + fine * 0.55 + grain * CastGrain), smoothstep(0.0, 1.0, broad * 0.75 + fine * 0.35 + grain * CastGrain), grey);
}

float CastRolls(float2 xz, float grey)
{
    return CastRolled(xz, CastRollBends(xz), grey);
}

float CastEdgeOf(float toward, float cover)
{
    return lerp(1.0, lerp(GreyEdgeUnlit, GreyEdgeBurns, smoothstep(0.0, GreyEdgeSoft, toward - cover)), GreyRound);
}

float CastEdgeLit(float3 spot, float whole, float3 sun)
{
    if (GreyRound <= 0.0) return 1.0;
    float way;
    return CastEdgeOf(CastCover(spot.xy + normalize(sun.xz + 1e-5) * GreyEdgeStep, whole, way), spot.z);
}

float3 CastShade(float rolls, float od, float edgeLit)
{
    od = max(od, GreyThinAsThick * (1.0 - edgeLit));
    float pale = (1.0 - lerp(CastRollDeep, GreyRollDeep, GreyRound) * rolls) / (1.0 + CastThins * od);
    return lerp(lerp(CastDark, GreyDark, GreyRound), lerp(CastPale, GreyPale, GreyRound), pale);
}

#include "OvercastFloor.hlsl"

float CastClosed(float cover, float dist)
{
    cover += dist > 0.0 ? 2.0 * smoothstep(CastClosesFrom, CastClosesTo, dist) : 0.0;
    return cover - CastOpens * lerp(1.0, GreyOpensKept, GreyRound) * (1.0 - smoothstep(-0.2, 0.9, cover));
}

float CastWayOf(float way)
{
    return lerp(smoothstep(0.15, 0.6, way), 1.0, GreyRound);
}

float CastThick(float cover, float way, float sag, float rag, float up)
{
    float deep = CastDeep * smoothstep(-0.4, lerp(CastWall, CastWedge, way), cover);
    rag *= CastRough;
    float bottom = CastLowest + sag * CastSag, frays = saturate(1.0 - cover);
    float top = bottom + deep * (1.0 + 0.8 * rag * frays);
    bottom = min(bottom + frays * max(rag + 0.1, 0.0) * CastFrays, top - 0.35 * deep);
    float v = saturate(cover * 1.5 + 0.2 - rag * CastRagged * (1.0 - saturate(cover * 0.6)));
    v *= smoothstep(bottom - 40.0, bottom + 160.0, up) * (1.0 - smoothstep(top - 0.5 * deep, top, up));
    v *= lerp(1.0, smoothstep(GreyFraysFrom, GreyFraysTo, cover), GreyRound);
    return v * v * CastDense;
}

float CastDensity(float3 p, float3 q, float dist, float whole, out float local)
{
    float up = p.y - _CloudBase;
    local = saturate(up / CastDeep);
    if (up > CastDeep + CastSag) return 0.0;
    float way, floorSeen = FloorShare();
    float ground = 0.0;
    [branch] if (floorSeen > 0.0)
    {
        ground = FloorDensity(q, up, abs(dist), whole, local);
        if (floorSeen >= 1.0) return ground;
        local = saturate(up / CastDeep);
    }
    float cover = CastCover(q.xz, whole, way);
    CastSpot = float3(q.xz, cover);
    cover = CastClosed(cover, dist);
    if (cover < -CastRagged)
    {
        local = ground * floorSeen > 0.0 ? local : 1.0;
        return ground * floorSeen;
    }
    way = CastWayOf(way);
    CastWay = way;
    float sag = Noise2(q.xz / 8000.0, 0.83);
    float stepLong = dist < 0.0 ? FluffLightStep : 25.0 + dist * 0.006;
    float rag = FluffRead(q + 390.0, stepLong, 2400.0, FluffShown(stepLong, 2400.0), false) - 0.3;
    if (dist >= 0.0 && dist < 15000.0) rag += (0.5 - FluffRead(q, stepLong, 750.0, FluffShown(stepLong, 750.0), true)) * 0.75;
    if (dist >= 0.0 && dist < 7000.0) rag += (0.5 - FluffRead(q + 150.0, stepLong, 160.0, FluffShown(stepLong, 160.0) * (1.0 - dist / 7000.0), true)) * 0.6;
    return lerp(CastThick(cover, way, sag, rag, up), ground, floorSeen);
}

#endif
