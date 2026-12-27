// The foam a hull leaves on the water as it is laid (Wake.shader's Body pass and the sea bench's stand-in for it): torn already, in strands drawn out along her way and patches between
// them, thin at her sides. It takes the metres across from her keel, the metres along her way standing in the water, and half her width, and gives a share, 0 to 1, of the whitest she can
// lay; it is asked only under a hull.
#ifndef BOAT_WAKE_LAID_INCLUDED
#define BOAT_WAKE_LAID_INCLUDED

static const float LaidLeast = 0.05, LaidThinFrom = 0.28, LaidWhole = 0.8, LaidSideFrom = 0.45;

float LaidHash(float2 cell)
{
    float3 p = frac(float3(cell.xyx) * 0.1031);
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

float LaidNoise(float2 at)
{
    float2 c = floor(at), f = frac(at);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(LaidHash(c), LaidHash(c + float2(1, 0)), f.x), lerp(LaidHash(c + float2(0, 1)), LaidHash(c + float2(1, 1)), f.x), f.y);
}

float WakeLaid(float across, float along, float halfWide)
{
    float sway = LaidNoise(float2(along * 0.31, 5.5)) - 0.5;
    float strands = LaidNoise(float2((across + 0.5 * sway) * 3.9 + 40.0, along * 0.33)), patches = LaidNoise(float2(across * 1.1 + 80.0, along * 0.71 + 9.0));
    float crumbs = LaidNoise(float2(across * 6.1 + 120.0, along * 1.7));
    float side = 1.0 - smoothstep(LaidSideFrom, 1.0, abs(across) / halfWide + 0.5 * (patches - 0.5));
    return lerp(LaidLeast, 1.0, smoothstep(LaidThinFrom, LaidWhole, 0.44 * strands + 0.28 * patches + 0.28 * crumbs)) * side;
}

#endif
