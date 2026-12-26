// The floor of a town in rock (_ROCK_PAVED, the city in the cave's own material, City/Game/Hollow/HollowLaid.cs) paved by the material library (Paving.hlsl), handed on
// as broken rock is; _ROCK_PAVED_DEEP asks for the depth of its joints.
#ifndef BOAT_PAVED_ROCK
#define BOAT_PAVED_ROCK

#ifdef _ROCK_PAVED_DEEP
#define PAVING_DEEP
#endif
#include "../../Materials/Shaders/Paving.hlsl"

BrokenRock PavedRockOf(BrokenStone stone, float3 p, float lies, float footprint, float edge, float2 slope, float2 run, out float laid)
{
    PavingDot paved = PavingOf(stone.pale, p, lies, footprint, edge, slope, run, laid);
    BrokenRock r;
    r.colour = paved.colour;
    r.bump = paved.bump;
    r.wet = 0.0;
    return r;
}

#endif
