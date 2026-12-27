// The heaped clouds' small forms: the numbers of the fluffy heaps (-cloud-fluff: Fluff*, Gather*, Cotton*) and of the clouds seen from above
// (-cloud-sea: Sea*), the billows that eat into a heap (Fluff, SeaLumps) and the wide swells it stands in (Swells, SeaMountains).
// Read by SkyCommon.hlsl, which includes it after the storms' own shapes.
#ifndef BOAT_HEAP_SHAPES
#define BOAT_HEAP_SHAPES

static const float SeaBend = 450.0, SeaBendSize = 1800.0, SeaBendTurns = 7.0, SeaDome = 0.8, SeaEdgeSoft = 0.4, SeaBillowed = 1.0, SeaErodeKept = 0.5;
static const float SeaLumpBig = 700.0, SeaLumpSmall = 220.0, SeaLumpBigShare = 0.65, SeaLumpBulge = 0.45, SeaLumpEats = 1.0, SeaLumpInside = 1.5, SeaLumpSmallTill = 12000.0, SeaLumpBigTill = 30000.0;
static const float3 SeaShadeLowSun = float3(1.0, 0.95, 1.4);
static const float SeaThinThrough = 0.65, SeaBounce = 0.12, SeaNoonLumps = 0.9;
static const float SeaMountain = 2.0, SeaMountainSize = 24000.0, SeaMountainFrom = 0.45, SeaMountainFull = 0.8, SeaRidgeSize = 8000.0, SeaRidge = 0.5, SeaHazeKept = 0.45;
static const float SeaMountainWide = 1.2, SeaShadeFloor = 0.16, SeaTowerSoft = 0.6, SeaTowerLumpsKept = 0.5, SeaHollowDark = 0.35, SeaSkyCool = 1.5, SeaBounceFalls = 0.25;
static const float SeaOverReachesUp = 0.004;
static const float SeaLumpTiny = 70.0, SeaLumpTinyTill = 4000.0, SeaLumpTinyShare = 0.5, SeaFringeKept = 0.6, SeaTinyEats = 1.2, SeaNoonLumpsDeeper = 1.6;
static const float SeaNoonErodeKept = 0.4, SeaBurn = 8.0, SeaBurnFocus = 8.0, SeaBurnFalls = 0.5, SeaBurnFrom = 4000.0, SeaBurnTo = 15000.0;
static const float3 SeaBurnTint = float3(1.0, 0.9, 0.7), SeaNoonHollow = float3(0.8, 0.88, 1.05), SeaNoonCrown = float3(1.12, 1.12, 1.1);
static const float SeaReachKept = 0.6, SeaFarShadowKept = 0.15, SeaFarFrom = 6000.0, SeaFarTo = 30000.0, SeaGlowFocus = 6.0, SeaForwardGlow = 3.0, SeaGlowFalls = 0.3;
static const float SeaSoftLit = 0.3, SeaSoftFalls = 0.2, SeaNearSoft = 1.0, SeaNearFrom = 1500.0, SeaNearTo = 5000.0;
static const float3 FluffShadeTint = float3(0.9, 0.98, 1.12);
static const float GatherScale = 0.2, GatherShift = 7000.0, GatherTall = 0.5, GatherHeaped = 0.7, GatherDense = 1.0, GatherBaseDark = 0.6, GatherFat = 1.8;
static const float GatherTopLift = 0.8, FluffCrown = 1.6, FluffTopWhite = 1.0, FluffShadeFloor = 0.15, FluffStrideJitter = 0.4;
static const float SwellSize = 40000.0, SwellShift = 8000.0, SwellFrom = 0.5, SwellFull = 0.95, SwellRidgeShift = 9000.0, FairSheetFrom = 0.35, FairSheetGone = 0.55, FairRainGone = 0.25;
static const float GatherWobbleLod = 3.0, GatherWobble = 1600.0, GatherWobbleSize = 4000.0, GatherWobbleTurns = 9.0;
static const float FluffLightEdge = 1.5, FluffSteps = 5.0, FluffMipMost = 1.0, FluffLightStep = 150.0, FluffTiny = 120.0, FluffTinyTill = 6000.0, FluffEatsFar = 0.7;
static const float FluffEatsNear = 5000.0, FluffEatsFarFrom = 22000.0, FluffErodeSharp = 1.0, FluffStride = 2.0;
static const float CottonFrom = 0.24, CottonSteep = 1.3, CottonLumps = 0.85, CottonBillows = 0.75, CottonLightDense = 1.2, CottonEdge = 1.0, CottonToe = 3.0;
static const float CottonWisps = 1.4, CottonWispsWithin = 1.5, CottonDome = 1.7, CottonRoof = 3.0, CottonTowerWanders = 1.0, CottonLightLumps = 0.4, CottonBurnKept = 0.25;
static const float CottonBaseSoft = 0.06, CottonBaseVaries = 0.035, CottonWhole = 0.55;
static const float FluffLowShade = 1.6, FluffGradeTop = 0.75;
static const float3 FluffBaseTint = float3(0.66, 0.72, 0.86), FluffBaseLowTint = float3(0.55, 0.5, 0.75);
static const float3 FluffNestNearWeights = float3(0.25, 0.4, 0.35);
static const float FluffMass = 2400.0, FluffMassShare = 0.62, FluffInside = 4.0, FluffEdge = 5.0, FluffFloor = 0.75;
static const float CottonNothing = 0.07, CottonLightNothing = 0.015;
static const float FluffSharp = 0.5, FluffBulge = 0.4, FluffShade = 0.3, FluffHollow = 0.8, FluffBig = 1500.0, FluffSmall = 300.0, FluffEats = 1.3;
static const float FluffSmallTill = 15000.0, FluffBigTill = 80000.0, FluffTower = 0.5, FluffErodeSolid = 3.0, FluffNestNear = 3000.0, FluffNestFar = 9000.0;
static const float FluffMassFar = 0.8, FluffFringe = 0.32, FluffFringeReach = 0.2, FluffTowerTaper = 0.75, FluffNoonDeepest = 4.0, FluffFarErodeKept = 0.3;
static const float FluffFarErodeFrom = 8000.0, FluffFarErodeTo = 25000.0;

float FluffShown(float stepLong, float size)
{
    return saturate(2.0 - stepLong * FluffSteps / size);
}

float FluffRead(float3 at, float stepLong, float size, float shown, bool detail)
{
    if (shown <= 0.0) return 0.5;
    float lod = min(max(log2(stepLong * (detail ? 32.0 : 64.0) / size) - FluffSharp, 0.0), FluffMipMost);
    float n = detail ? SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, at / size, lod).r : SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at / size, lod).r;
    return lerp(0.5, n, shown);
}

float Fluff(float3 fq, float v, float heaped, float dist, float felt, float nothing)
{
    float reach = dist < 0.0 ? 1.0 : 1.0 - smoothstep(FluffBigTill * 0.6, FluffBigTill, dist);
    float eats = dist < 0.0 ? FluffEats : lerp(FluffEats, FluffEatsFar, smoothstep(FluffEatsNear, FluffEatsFarFrom, dist));
    eats *= _CloudFluff * heaped * reach * (1.0 - saturate(v * FluffInside));
    [branch] if (eats <= 0.0 || v + (1.0 - FluffBulge) * eats * felt <= nothing) return 0.0;
    float stepLong = dist < 0.0 ? FluffLightStep : 25.0 + dist * 0.006;
    float mass = FluffRead(fq + 580.0, stepLong, FluffMass, FluffShown(stepLong, FluffMass), false);
    float massShare = dist < 0.0 ? FluffMassShare : lerp(FluffMassShare, FluffMassFar, smoothstep(FluffNestNear, FluffNestFar * 3.0, dist));
    float most = FluffBulge - mass * massShare - (1.0 - massShare);
    [branch] if (v - most * eats * felt <= nothing) return most * eats;
    float big = FluffRead(fq + 568.0, stepLong, FluffBig, FluffShown(stepLong, FluffBig), false);
    float near = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffSmallTill * 0.5, FluffSmallTill, dist);
    float small = near > 0.0 ? FluffRead(fq + 39.0, stepLong, FluffSmall, FluffShown(stepLong, FluffSmall) * near, true) : 0.5;
    float close = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffTinyTill * 0.5, FluffTinyTill, dist);
    float tiny = close > 0.0 ? FluffRead(fq + 77.0, stepLong, FluffTiny, FluffShown(stepLong, FluffTiny) * close, true) : 0.5;
    float nearDetail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffNestNear, FluffNestFar, dist);
    float3 weights = lerp(float3(0.78, 0.17, 0.05), FluffNestNearWeights, nearDetail);
    float billows = mass * massShare + (big * weights.x + small * weights.y + tiny * weights.z) * (1.0 - massShare);
    return (FluffBulge - billows) * eats;
}

float NoiseBroad(float2 xz, float slice, float texels, float lod)
{
    float2 uv = Smooth(xz, texels);
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(uv.x, slice, uv.y), lod).r;
}

float SeaMountains(float2 xz, float texels, float lod)
{
    float m = smoothstep(SeaMountainFrom, SeaMountainFull, NoiseBroad(xz / SeaMountainSize, 0.13, texels, lod));
    return m * SeaMountain + (NoiseBroad(xz / SeaRidgeSize, 0.41, texels, lod) - 0.5) * SeaRidge;
}

float2 BroadWander(float2 xz)
{
    return float2(Footprints(xz + 2000.0, 24000.0).g, Footprints(xz.yx + 9000.0, 24000.0).g) - 0.5;
}

float Swells(float2 xz)
{
    return smoothstep(SwellFrom, SwellFull, Footprints(xz + SwellShift, SwellSize).g) * SeaMountain + (Footprints(xz + SwellRidgeShift, 24000.0).g - 0.5) * SeaRidge;
}

float SeaLumps(float3 at, float v, float local, float dist)
{
    float stepLong = 25.0 + dist * 0.006;
    float big = FluffRead(at + 211.0, stepLong, SeaLumpBig, FluffShown(stepLong, SeaLumpBig) * (1.0 - smoothstep(SeaLumpBigTill * 0.5, SeaLumpBigTill, dist)), false);
    float near = 1.0 - smoothstep(SeaLumpSmallTill * 0.5, SeaLumpSmallTill, dist);
    float small = near > 0.0 ? FluffRead(at + 97.0, stepLong, SeaLumpSmall, FluffShown(stepLong, SeaLumpSmall) * near, true) : 0.5;
    float close = 1.0 - smoothstep(SeaLumpTinyTill * 0.5, SeaLumpTinyTill, dist);
    float tiny = close > 0.0 ? FluffRead(at + 53.0, stepLong, SeaLumpTiny, FluffShown(stepLong, SeaLumpTiny) * close, true) : 0.5;
    small = lerp(small, small * (1.0 - SeaLumpTinyShare) + tiny * SeaLumpTinyShare, close);
    float noonSea = smoothstep(0.35, 0.6, _SunDirection.y);
    float lumps = big * SeaLumpBigShare + lerp(0.5, small, lerp(SeaNoonLumps, 1.0, 1.0 - smoothstep(0.2, 0.6, _SunDirection.y))) * (1.0 - SeaLumpBigShare);
    return ((SeaLumpBulge - lumps) * lerp(1.0, SeaNoonLumpsDeeper, noonSea) + (0.5 - tiny) * SeaTinyEats * close) * SeaLumpEats * saturate(_CloudSea)
        * smoothstep(0.1, 0.5, local) * (1.0 - saturate(v * SeaLumpInside));
}

#endif
