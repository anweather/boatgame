// A place for the patterns to be asked with, far from the world's middle: a 32-bit number has steps of 4 mm at 40 km and 8 mm at 120, so a
// noise or a picture asked with a place in the world breaks into rows and teeth out there. The place is given from a corner that steps by
// NearStep, so its number stays under 8 km: the same as the world's place round home (docs/research/far-from-the-middle). The corner is one
// for a whole draw, never by the pixel, or a seam would run through it, and is taken off before the place is added up (SeaNear, NearPlace): a
// place of the world handed over by the corner of a triangle is rounded already, and taking the corner off it then mends nothing.
#ifndef BOAT_NEAR_CORNER_INCLUDED
#define BOAT_NEAR_CORNER_INCLUDED

static const float NearStep = 16384.0;

float2 NearCorner(float2 origin) { return NearStep * floor(origin / NearStep + 0.5); }

float3 NearPlace(float4x4 toWorld, float3 positionOS, float2 of)
{
    float2 corner = NearCorner(of);
    return mul((float3x3)toWorld, positionOS) + float3(toWorld._m03 - corner.x, toWorld._m13, toWorld._m23 - corner.y);
}

#endif
