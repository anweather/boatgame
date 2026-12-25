// The low sun on the land (#1644, LowSunLight.cs): late in the day a hill's shadow takes the whole of a village under it from the hour
// that should be its warmest, and a wood's is a hundred metres long with nothing coming through our solid crowns; so the ground and the
// trees standing off from the eye are thinned in the shadow map (LowSunThin, in their own shadow passes): gaps too fine to see on one
// lattice seen from the sun, so what stands behind closes none, _LowSun.x of it at most, from y metres off, whole at z; the lattice
// begins again every 1024 gaps, or far from the world's middle the noise has too few steps left and shows as rows of dots. Rock, huts, posts,
// palms, boats and people cast as they did, whole and long. _LowSun.w is how much of a low sun a blade of grass catches, standing up in
// it (LowSunUpright), and the grains and ripples of level ground a share of that (LowSunGrazing), so a long shadow reads on it. The sea
// takes the sun as it was before the land's was raised (LowSunOnTheSea). All 0, the light is as it was.
#ifndef BOAT_LOW_SUN_INCLUDED
#define BOAT_LOW_SUN_INCLUDED

float4 _LowSun;
float _LowSunRaised;
static const float LowSunLeaf = 0.03, LowSunGround = 0.17, LowSunWraps = 1024.0;

half3 LowSunOnTheSea(half3 sunlight) { return sunlight / max(_LowSunRaised, 1.0); }

float LowSunUpright(float3 toSun) { return _LowSun.w * sqrt(saturate(1.0 - toSun.y * toSun.y)); }

float LowSunGrazing(float3 n, float3 toSun) { return LowSunGround * saturate(n.y) * LowSunUpright(toSun); }

float LowSunThinned(float3 at) { return _LowSun.x * smoothstep(_LowSun.y, _LowSun.z, distance(at.xz, _WorldSpaceCameraPos.xz)); }

void LowSunThin(float3 positionWS, float3 toSun, float thinned)
{
    if (thinned <= 0.0) return;
    float3 across = normalize(cross(float3(0.0, 1.0, 0.0), toSun)), up = cross(toSun, across);
    float2 cell = floor(float2(dot(positionWS, across), dot(positionWS, up)) / LowSunLeaf);
    cell -= LowSunWraps * floor(cell / LowSunWraps);
    clip(frac(52.9829189 * frac(dot(cell, float2(0.06711056, 0.00583715)))) - thinned);
}

#endif
