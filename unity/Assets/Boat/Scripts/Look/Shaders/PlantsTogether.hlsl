// Many kinds of plants in one call (PLANTS_TOGETHER, Land/PlantsTogetherShown.cs): what a draw of one kind is handed as its own numbers lies here in a row a command, and PlantAt, called
// first in the vertex step, takes the row and gives the plant's place in the one buffer of places.
#ifndef BOAT_PLANTS_TOGETHER
#define BOAT_PLANTS_TOGETHER

#if defined(PLANTS_TOGETHER)
#include "UnityIndirect.cginc"
#define PER_PLANT static

struct PlantKind
{
    float4 far;
    float4 crown;
    float4 lets;
    float barked;
    uint from;
    float2 spare;
};

StructuredBuffer<PlantKind> _PlantKinds;
#else
#define PER_PLANT
#endif

PER_PLANT float4 _StandInLine;
PER_PLANT float4 _LeafCrown, _LeafLets;
PER_PLANT float _Barked;

uint PlantAt(uint id)
{
    #if defined(PLANTS_TOGETHER)
    PlantKind kind = _PlantKinds[GetCommandID(0)];
    _StandInLine = kind.far;
    _LeafCrown = kind.crown;
    _LeafLets = kind.lets;
    _Barked = kind.barked;
    return kind.from + id;
    #else
    return id;
    #endif
}

#endif
