// The steep bare ground of an island whose broken cliffs are pale beds (-city-rock, 662), painted as those cliffs are: what a gallery or a stair keeps
// whole under it is the same rock, by the same function and the same page of numbers (RockMasses.hlsl), so its beds run on from the one into the other.
// Read under LAND_FACED alone (Raising/FaceShown.cs); no other ground has a word of it.
#ifndef BOAT_ROCK_FACED
#define BOAT_ROCK_FACED

#define _ROCK_LAYERS 1
#define _ROCK_MASSES 1
#include "BrokenRock.hlsl"

float4 _FacedOld, _FacedDark, _FacedFresh, _FacedSoft, _FacedTurf, _FacedLaid, _FacedBedded, _FacedParted, _FacedLined, _FacedWatered, _FacedLow, _FacedHigh, _FacedWay;

static const float FacedFrom = 0.82, FacedWhole = 0.66, FacedLies = 0.85, FacedTone = 0.0;

float FacedShare(float upright)
{
    return smoothstep(FacedFrom, FacedWhole, upright);
}

BrokenRock FacedRock(float3 p, float3 n, float footprint)
{
    BrokenStone s;
    s.old = _FacedOld.rgb;
    s.dark = _FacedDark.rgb;
    s.pale = _FacedFresh.rgb;
    s.rust = _FacedSoft.rgb;
    s.turfDeep = _FacedTurf.rgb * 0.75;
    s.turfPale = _FacedTurf.rgb * 1.3;
    s.lee = 1.0 - _FacedTurf.w;
    RockPage page;
    page.laid = _FacedLaid;
    page.bedded = _FacedBedded;
    page.parted = _FacedParted;
    page.lined = _FacedLined;
    page.watered = _FacedWatered;
    page.low = _FacedLow;
    page.high = _FacedHigh;
    page.way = _FacedWay;
    page.worn = 0.0;
    return MassedRockOf(s, page, p, n, float4(0.0, FacedTone, 0.0, 0.0), FacedLies, footprint);
}

#endif
