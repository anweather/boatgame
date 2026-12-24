// The skies seen most, opened (under -cloud-fluff): where the air is commonly damp the gathered heaps stand apart with blue between them in
// place of a lid (HeapsAir, HeapsSplit), from the damp averaged over 7.5 km round a place (DampRound, OpensHere, GreyRound; RoundIs sets the
// three), and the open sky, the heaps and their thin edges are brighter at a low sun (OpenHere, LowSunHere, BurningEdge). More damp is still
// more cloud. Not under an overcast, nor in damp air seen from above. ClearAir.hlsl asks HeapsAir too, so the march strides over the gaps.
#ifndef BOAT_OPEN_SKIES
#define BOAT_OPEN_SKIES

static float DampRound = 0.0, GreyRound = 0.0, OpensHere = 0.0, OpensLevel = 0.0, OpensCommon = 0.0, SplitHere = 0.0, SplitGathers = 1.0, SplitShared = 0.0, SplitLowered = 1.0, CastOpening = 0.5;
static const float CastOpens = 0.5, GreyOpensKept = 0.15;
static const float RoundMip = 3.0, OpensFrom = 0.3, OpensOwn = 0.4, OpensOwnMost = 0.03, OpensGreyFrom = 0.2, OpensGreyGone = 0.35, OpensAbove = 2500.0;
static const float OpensFairTill = 0.57, OpensDampFrom = 0.61, OpensLess = 0.29;
static const float OpensTill = 0.64, OpensCloses = 2.4, SplitFrom = 0.44, SplitWhole = 0.62, SplitShare = 0.5, SplitLower = 0.5, SplitScale = 0.6;
static const float FairVeilsReach = 20000.0, FairHighKept = 0.3, FairMidKept = 0.45, FairMidFrom = 0.45, FairMidTo = 0.75;
static const float SplitShift = 15000.0, OpenGlowFrom = 0.02, OpenGlowTo = 0.2, GreyFrom = 0.4, GreyFull = 0.52;
static const float OpenLow = 1.0, OpenGlow = 2.6, HeapsLow = 1.2, LowFrom = 0.3, LowWhole = 0.08, LowLeaves = -0.07, LowGone = -0.13;
static const float EdgeThin = 1.1, EdgeRound = 2.0, EdgeNear = 15000.0, EdgeFar = 45000.0;

float4 RegionAt(float2 xz, float mip);

float EyeAboveClouds() { return smoothstep(_CloudBase, _CloudBase + OpensAbove, _WorldSpaceCameraPos.y); }

float OpensUnder(float overcast, float damp, float above)
{
    return (1.0 - smoothstep(OpensGreyFrom, OpensGreyGone, overcast)) * (1.0 - above * smoothstep(OpensFairTill, OpensDampFrom, damp));
}

float HeapsAir(float air)
{
    float opened = clamp(OpensLevel + min((air - OpensCommon) * OpensOwn, OpensOwnMost), 0.0, air);
    return lerp(air, opened, OpensHere);
}

float HeapsSplit()
{
    return SplitHere;
}

float3 RoundOf(float4 round, float above)
{
    return float3(round.r, OpensUnder(round.a, round.r, above), smoothstep(GreyFrom, GreyFull, round.a));
}

float3 RoundOf(float4 round) { return RoundOf(round, EyeAboveClouds()); }

void RoundIs(float3 round)
{
    DampRound = round.x;
    OpensHere = round.y;
    GreyRound = round.z;
    CastOpening = CastOpens * lerp(1.0, GreyOpensKept, GreyRound);
    float past = max(DampRound - OpensFrom, 0.0), closing = max(DampRound - OpensTill, 0.0);
    OpensLevel = (min(DampRound, OpensFrom) + past * OpensLess + closing * closing * OpensCloses) * _CloudCoverage;
    OpensCommon = DampRound * _CloudCoverage;
    SplitHere = smoothstep(SplitFrom, SplitWhole, DampRound) * OpensHere;
    SplitGathers = 1.0 - SplitHere;
    SplitShared = SplitHere * SplitShare;
    SplitLowered = 1.0 - SplitLower * SplitHere;
}

float FairVeils(float3 d, float3 camera)
{
    if (_CloudFluff <= 0.0) return 0.0;
    float2 way = d.xz * min((4500.0 - camera.y) / max(d.y, 0.005), FairVeilsReach);
    return saturate(_CloudFluff) * RoundOf(RegionAt(camera.xz, RoundMip)).y * RoundOf(RegionAt(camera.xz + way, RoundMip)).y;
}

float LowSunHere(float3 sun)
{
    return _SunDisc * smoothstep(LowFrom, LowWhole, sun.y) * smoothstep(LowGone, LowLeaves, sun.y);
}

float OpenHere(float up)
{
    if (_CloudFluff <= 0.0 || SeaOfCloudSeen()) return 0.0;
    RoundIs(RoundOf(RegionAt(_WorldSpaceCameraPos.xz, RoundMip)));
    return HeapsSplit() * smoothstep(OpenGlowFrom, OpenGlowTo, up);
}

float3 BurningEdge(GlowOnRay g, float edge, float3 p, float dist, float od)
{
    float toward = g.toward * (1.0 - smoothstep(EdgeNear, EdgeFar, dist));
    return GlowTint(g.burns * pow(toward, EdgeRound) * exp(-EdgeThin * od) * GlowReached(p.y, dist, toward)) * (edge * HeapsSplit());
}

#endif
