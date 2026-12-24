// The sea's gusts at a place (Sea.cs: _SeaGust's waves and _SeaGusts, how gusty), as a share of the wind: for the grass (GrassWind.hlsl) and the trees' sway (Sway.hlsl).
#ifndef BOAT_SEA_GUST
#define BOAT_SEA_GUST

#include "SeaLee.hlsl"

float4 _SeaWind;
float4 _SeaGust[5];
float _SeaGusts;

float GrassGust(float2 xz)
{
    float n = 0.0;
    for (int i = 0; i < 5; i++) n += _SeaGust[i].w * sin(_SeaGust[i].x * xz.x + _SeaGust[i].y * xz.y + _SeaGust[i].z);
    return SeaLeeGust(max(0.35, 1.0 + _SeaGusts * clamp(n * 2.4, -1.0, 1.4)), xz);
}

#endif
