// The lines that foam is drawn out along in a gale, fixed in the water along the two ways near the wind's (Sea.cs): shared by SeaFoam.compute, where foam on a line lasts longer, and Sea.shader, which draws them.
#ifndef BOAT_FOAM_STREAKS_INCLUDED
#define BOAT_FOAM_STREAKS_INCLUDED

static const float FoamStreakWidth = 1.6;

float FoamStreakHash(float2 cell)
{
    uint2 u = (uint2)(int2)cell;
    uint h = u.x * 73856093u ^ u.y * 19349663u;
    h ^= h >> 13;
    h *= 1274126177u;
    h ^= h >> 16;
    return (h & 0xffffu) / 65535.0;
}

float FoamStreakLumps(float2 at)
{
    float2 cell = floor(at);
    float2 f = at - cell;
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(FoamStreakHash(cell), FoamStreakHash(cell + float2(1, 0)), f.x), lerp(FoamStreakHash(cell + float2(0, 1)), FoamStreakHash(cell + float2(1, 1)), f.x), f.y);
}

float FoamStreakLine(float2 world, float4 way)
{
    float along = dot(world, way.xy);
    float across = world.y * way.x - world.x * way.y;
    float bend = FoamStreakLumps(float2(across / 23.0, along / 160.0)) * 6.0;
    float stripe = FoamStreakLumps(float2((across + bend) / FoamStreakWidth, along / 45.0)) * 0.7 + FoamStreakLumps(float2((across + bend) / (FoamStreakWidth * 2.7), along / 110.0)) * 0.3;
    return smoothstep(0.6, 0.74, stripe) * saturate(way.z * 2.0);
}

float FoamStreaks(float2 world, float4 wayA, float4 wayB)
{
    return saturate(FoamStreakLine(world, wayA) + FoamStreakLine(world, wayB));
}

#endif
