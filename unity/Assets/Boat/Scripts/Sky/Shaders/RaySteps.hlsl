// A low sun's rays through the air (SKY_RAYS), asked of the clouds' own march (SkyCommon.hlsl Clouds): the shader writes the density's sums out once, not once more
// for the rays, for the compiler's time grows with nearly the cube of what is written. LowSunRays.hlsl begins them and makes the shade of what they met.
#ifndef BOAT_RAY_STEPS
#define BOAT_RAY_STEPS

static const float CirrusHeight = 11500.0;
static const float3 CrossedAt = float3(300.0, 1000.0, 3000.0), CrossedThick = float3(600.0, 800.0, 2000.0);
static const float MidCrossedAt = 5175.0, MidCrossedThick = 350.0;

float CrossedTowardSun(float3 from, float3 sun, float height, float thick, out float2 xz)
{
    xz = 0.0;
    float r = length(from);
    float above = r - (Earth + height);
    float b = dot(from, sun);
    float c = above * (r + Earth + height);
    float disc = b * b - c;
    if (disc < 0.0) return 0.0;
    float s = above > 0.0 ? -b - sqrt(disc) : -b + sqrt(disc);
    if (s <= 0.0 || s > 400000.0) return 0.0;
    float3 at = from + sun * s;
    xz = _WorldSpaceCameraPos.xz + at.xz;
    return min(thick / max(abs(dot(normalize(at), sun)), 0.01), 20000.0);
}

static const float UnshadedScattering = 0.01;
static const float ShadowedBelow = 5400.0;
static const float DampHaze = 0.016;

bool InSunlight(float3 at, float3 sun)
{
    float b = dot(at, sun);
    return b >= 0.0 || dot(at, at) - b * b >= Earth * Earth;
}

float3 CirrusPlace(float3 d)
{
    float2 xz = d.xz * ((CirrusHeight - _WorldSpaceCameraPos.y) / max(d.y, 0.01));
    return float3(xz.x, sqrt(max((Earth + CirrusHeight) * (Earth + CirrusHeight) - dot(xz, xz), 0.0)), xz.y);
}

static const int RaysThroughClouds = 24, RaysOverClouds = 4, RayCrossings = 4;

struct SunRays
{
    int steps;
    float shown, cover, from, top, reach, phaseR, phaseM, share, depth, lit, all, scattered, cirrusLit;
};

bool RayStep(inout SunRays rays, float3 d, float3 sun, float jitter, int i, out float3 at)
{
    bool shaded = i < RaysThroughClouds;
    rays.depth = 0.0;
    at = CirrusPlace(d);
    if (i >= RaysThroughClouds + RaysOverClouds) return true;
    float a = shaded ? rays.from : rays.top, b = shaded ? rays.top : rays.reach, n = shaded ? RaysThroughClouds : RaysOverClouds;
    float dt = (b - a) / n;
    float t = lerp(a, b, ((shaded ? i : i - RaysThroughClouds) + jitter) / n);
    at = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0) + d * t;
    float r = length(at);
    float km = (r - Earth) * 0.001;
    float3 ray, ext;
    float mie;
    Air(km, ray, mie, ext);
    float haze = 0.004 * exp(-km / 3.0), muS = dot(at / r, sun), through = exp(-ext.g * t * 0.001) * dt;
    rays.scattered += (ray.g + haze) * AirMulti(AtmoGround + km, muS).g * through;
    float damp = DampHaze * saturate(1.0 - abs(km - 4.4) / 1.6);
    float w = max((ray.g * rays.phaseR + (haze + damp) * rays.phaseM) * AirTransmittance(AtmoGround + km, muS).g * through, 0.0);
    rays.share = w;
    rays.all += w;
    if (!shaded) rays.lit += w;
    return shaded && w > 0.0;
}

float3 RayCrosses(float3 from, float3 sun, int k, out float through, out bool sheet)
{
    sheet = k == 0;
    float3 which = float3(k == 1, k == 2, k == 3);
    float2 xz;
    float height = sheet ? MidCrossedAt : _CloudBase + dot(CrossedAt, which);
    through = CrossedTowardSun(from, sun, height, sheet ? MidCrossedThick : dot(CrossedThick, which), xz);
    return float3(xz.x, height, xz.y);
}

void RayMet(inout SunRays rays, int i)
{
    float past = exp(-rays.depth * _CloudDensity);
    if (i < RaysThroughClouds) rays.lit += rays.share * past;
    else rays.cirrusLit = past;
}

#endif
