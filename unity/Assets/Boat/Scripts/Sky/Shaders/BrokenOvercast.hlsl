// The broken overcast (#1518, under -cloud-fluff): where the overcast averaged over 30 km is thick (CastShare) the heaps give way to one torn
// sheet, its edges now a wall and now a wedge, its underside in dark rolls (CastRolls). With the eye above the clouds (-cloud-sea) the sheet
// gives way in turn to the floor of billows (OvercastFloor.hlsl). At a low sun every cloud's edge goes over into a wide thin rag (RagAt, Rag*, 686), marched in longer steps.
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
static const float CastRagMost = 2.2, CastNothing = 0.0005;
static const float CastAlone = 0.93;
static float CastHere = 0.0, CastWay = 0.0, CastOver = 0.0;
static const float CastStormFrom = 0.02, CastStormGone = 0.1, CastRoundFrom = 0.12, CastRoundFull = 0.24, GreyBent = 0.3, GreyRollDeep = 0.8;
static const float GreyEdgeStep = 900.0, GreyEdgeSoft = 0.5, GreyEdgeUnlit = 0.06, GreyThinAsThick = 7.0, GreyOpensKept = 0.15, GreyEdgeBurns = 0.45, GreyFraysFrom = -0.5, GreyFraysTo = 2.2;
static float3 CastSpot = 0.0;
static const float3 GreyDark = float3(0.42, 0.48, 0.58), GreyPale = float3(2.6, 2.8, 3.1);

static const float RagFrom = 0.36, RagWhole = 0.14, RagLeaves = -0.03, RagGone = -0.17, RagFirm = 1.5, RagFirmFrom = 1.0, RagFirmWhole = 5.0,
    RagSlope = 0.4, RagDeck = 0.22, RagHeap = 0.5, RagScud = 1.6, RagBodyWide = 5.0, RagToe = 3.0,
    RagLightLeast = 0.3, RagStride = 2.6, RagGreyFrom = 0.25, RagGreyWhole = 0.5;

float RagAt(float3 sun)
{
    [branch] if (sun.y >= RagFrom || _SunDisc <= 0.0) return 0.0;
    return _SunDisc * saturate(_CloudFluff) * smoothstep(RagFrom, RagWhole, sun.y) * smoothstep(RagGone, RagLeaves, sun.y);
}

static bool MapBare = false;

static const float4 CastReadFrom = float4(CastFrom, CastRoundFrom, CastStormFrom, CastFull), CastReadFull = float4(CastFull, CastRoundFull, CastStormGone, CastWhole);

float4 CastAsked(float2 xz, out float2 storms)
{
    float4 broad = RegionAt(xz, CastMip), round = RegionAt(xz, RoundMip);
    RoundIs(RoundOf(round));
    storms = float2(StormKept(xz), max(round.g, round.b));
    float4 asked = (float4(broad.a, round.a, storms.y, broad.a) - CastReadFrom) / (CastReadFull - CastReadFrom);
#ifdef SKY_STORM_ALOFT
    storms.x = 1.0;
    asked.z = 0.0;
#endif
    return asked;
}

float CastEased(float along)
{
    float within = saturate(along);
    return within * within * (3.0 - 2.0 * within);
}

float CastShareOf(float4 from, float4 more, float along, out float whole)
{
    float share = saturate(_CloudFluff) * CastEased(from.x + more.x * along) * CastEased(from.y + more.y * along);
    whole = 0.0;
    [branch] if (max(from.z, from.z + more.z) > 0.0) share *= 1.0 - CastEased(from.z + more.z * along);
    [branch] if (max(from.w, from.w + more.w) > 0.0) whole = CastEased(from.w + more.w * along);
    return share;
}

bool CastNone(float4 less, float4 more)
{
    return any(more.xy <= 0.0) || less.z >= 1.0;
}

bool CastAll(float4 less, float4 more)
{
    return _CloudFluff >= 1.0 && all(less.xy >= 1.0) && more.z <= 0.0;
}

float CastShare(float2 xz, out float whole)
{
    whole = 0.0;
    RoundIs(0.0);
    if (_CloudFluff <= 0.0) return 0.0;
    float2 storms;
    float4 asked = CastAsked(xz, storms);
    return CastShareOf(asked, 0.0, 0.0, whole) * storms.x;
}

float CastNoise(float2 xz, float slice)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(xz.x, slice, xz.y), 0).r;
}

float CastCover(float2 xz, float whole, out float way)
{
    way = CastNoise(xz / 12000.0, 0.21);
    float2 bent = xz + (float2(way, CastNoise(xz / 12000.0, 0.71)) - 0.3) * 2400.0;
    float tear = CastNoise(bent / 24000.0, 0.47) * 0.6 + CastNoise(bent / 10000.0, 0.63) * 0.4;
    return (CastTearAt + whole * 0.4 - tear) / CastTearSpan;
}

float CastRolls(float2 xz, float grey)
{
    float2 bent = xz + (float2(CastNoise(xz / 12000.0, 0.11), CastNoise(xz / 12000.0, 0.87)) - 0.3) * float2(2600.0, 1900.0) * lerp(1.0, GreyBent, grey);
    bent = float2(bent.x + bent.y, bent.y - bent.x);
    float broad = FootprintsRound(bent * 0.5 + 9000.0, 24000.0).r, fine = CastNoise(bent / 12000.0, 0.57);
    float grain = CastNoise(bent / 5000.0, 0.35) * 0.6 + CastNoise(bent / 2000.0, 0.93) * 0.4 - 0.25;
    return lerp(smoothstep(0.1, 0.75, broad * 0.65 + fine * 0.55 + grain * CastGrain), smoothstep(0.0, 1.0, broad * 0.75 + fine * 0.35 + grain * CastGrain), grey);
}

float CastEdgeLit(float3 spot, float whole, float3 sun)
{
    if (GreyRound <= 0.0) return 1.0;
    float way, toward = CastCover(spot.xy + normalize(sun.xz + 1e-5) * GreyEdgeStep, whole, way);
    return lerp(1.0, lerp(GreyEdgeUnlit, GreyEdgeBurns, smoothstep(0.0, GreyEdgeSoft, toward - spot.z)), GreyRound);
}

float3 CastShade(float2 xz, float od, float edgeLit)
{
    od = max(od, GreyThinAsThick * (1.0 - edgeLit));
    float pale = (1.0 - lerp(CastRollDeep, GreyRollDeep, GreyRound) * CastRolls(xz, GreyRound)) / (1.0 + CastThins * od);
    return lerp(lerp(CastDark, GreyDark, GreyRound), lerp(CastPale, GreyPale, GreyRound), pale);
}

#include "OvercastFloor.hlsl"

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
    cover += (dist > 0.0 ? 2.0 * smoothstep(CastClosesFrom, CastClosesTo, dist) : 0.0);
    cover -= CastOpens * lerp(1.0, GreyOpensKept, GreyRound) * (1.0 - smoothstep(-0.2, 0.9, cover));
    if (cover < -CastRagged)
    {
        local = ground * floorSeen > 0.0 ? local : 1.0;
        return ground * floorSeen;
    }
    way = lerp(smoothstep(0.15, 0.6, way), 1.0, GreyRound);
    CastWay = way;
    float sag = Noise2(q.xz / 8000.0, 0.83) * CastSag;
    float deep = CastDeep * smoothstep(-0.4, lerp(CastWall, CastWedge, way), cover);
    float stepLong = dist < 0.0 ? FluffLightStep : 25.0 + dist * 0.006;
    float bottom = CastLowest + sag, frays = saturate(1.0 - cover), eaten = CastRagged * CastRough * (1.0 - saturate(cover * 0.6));
    float greyed = lerp(1.0, smoothstep(GreyFraysFrom, GreyFraysTo, cover), GreyRound);
    [branch] if (up >= bottom + deep * (1.0 + 0.8 * CastRagMost * frays) || up <= CastLowest - 40.0) return ground * floorSeen;
    float rag = 0.0;
    [branch] if (eaten > 0.0 || frays > 0.0) rag = FluffRead(q + 390.0, stepLong, 2400.0, FluffShown(stepLong, 2400.0), false) - 0.3;
    float finer = dist >= 0.0 && dist < 15000.0 ? dist < 7000.0 ? 0.675 : 0.375 : 0.0, most = saturate(cover * 1.5 + 0.2 - (rag - finer) * eaten) * greyed;
    bool ragged = (eaten > 0.0 || frays > 0.0) && finer > 0.0 && most * most * CastDense > CastNothing;
    [branch] if (ragged) rag += (0.5 - FluffRead(q, stepLong, 750.0, FluffShown(stepLong, 750.0), true)) * 0.75;
    [branch] if (ragged && dist < 7000.0) rag += (0.5 - FluffRead(q + 150.0, stepLong, 160.0, FluffShown(stepLong, 160.0) * (1.0 - dist / 7000.0), true)) * 0.6;
    rag *= CastRough;
    float top = bottom + deep * (1.0 + 0.8 * rag * frays);
    bottom = min(bottom + frays * max(rag + 0.1, 0.0) * CastFrays, top - 0.35 * deep);
    float v = saturate((cover * 1.5 + 0.2 - rag * CastRagged * (1.0 - saturate(cover * 0.6))) * lerp(1.0, RagSlope, RagLow));
    v *= smoothstep(bottom - 40.0, bottom + 160.0, up) * (1.0 - smoothstep(top - 0.5 * deep, top, up));
    v *= greyed;
    float thin = v * v;
    [branch] if (RagLow > 0.0 && dist >= 0.0) thin *= lerp(1.0, v * v * v, RagLow);
    return lerp(thin * CastDense, ground, floorSeen);
}

#endif
