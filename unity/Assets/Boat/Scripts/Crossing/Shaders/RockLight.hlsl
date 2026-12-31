// How much of the sun and of the sky's light a rock at sea and its white water get under the clouds over them (SeaRock.shader, SeaRockFoam.shader), by the sea's own sums
// (Sea.shader): the clouds' shade on the sun, over all from a low sun; and what the weather there takes from sun and sky beside what it takes at the eye.
#ifndef BOAT_ROCK_LIGHT_INCLUDED
#define BOAT_ROCK_LIGHT_INCLUDED

TEXTURE2D(_CloudRegion);
TEXTURE2D(_CloudRegion2);
float4 _CloudRegionRect;

static const float RockShadeBlurs = 0.25, RockShadeWhole = 0.5, RockSkyShaded = 0.55;

float RockWeather(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float4 a = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_LinearClamp, uv, 0), b = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_LinearClamp, uv, 0);
    return lerp(1.0, 0.3, a.b) * lerp(1.0, 0.7, a.a) * lerp(1.0, 0.85, b.r) * lerp(1.0, 0.35, b.g) * lerp(1.0, 0.5, b.b) * lerp(1.0, 0.4, b.a);
}

float2 RockLight(float2 xz, float sunUp)
{
    float weather = 1.0;
    [branch] if (_CloudRegionRect.z > 0.0) weather = clamp(RockWeather(xz) / max(RockWeather(_WorldSpaceCameraPos.xz), 0.05), 0.25, 3.0);
    float cloud = lerp(1.0, CloudShadow(xz), smoothstep(RockShadeBlurs, RockShadeWhole, sunUp));
    return float2(weather * cloud, sqrt(weather) * lerp(1.0, min(cloud, 1.6), RockSkyShaded));
}

#endif
