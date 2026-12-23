// A low sun's rays (SKY_RAYS): what the march is to ask for them (RaysBegun, RaySteps.hlsl) and how much darker the air and the high cloud are for what it met (RaysShade).
#ifndef BOAT_LOW_SUN_RAYS
#define BOAT_LOW_SUN_RAYS

static const float RaysDepth = 10.0;
static const float RaysDeepestAtHorizon = 1.5;
static const float RaysDarkest = 0.35;
static const float RaysAround = 0.05;
float _RaysFaded;

float Brightness(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

bool RaysSeen(float3 d, float3 sun)
{
    return RaysInIt && RaysShown(sun) > 0.0 && d.y > 0.0;
}

SunRays RaysBegun(float3 d, float3 sun, float jitter, float shut)
{
    SunRays rays = (SunRays)0;
    if (!RaysSeen(d, sun) || shut >= 1.0) return rays;
    rays.shown = RaysShown(sun) * (1.0 - shut);
    rays.cover = CirrusCover(d, false);
    rays.steps = RaysThroughClouds + RaysOverClouds + (rays.cover > 0.0 ? 1 : 0);
    float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
    rays.reach = min(Exit(o, d, Earth + 12000.0), 80000.0);
    float nu = dot(d, sun);
    rays.phaseR = 3.0 / (16.0 * PI) * (1.0 + nu * nu);
    const float g = 0.8;
    rays.phaseM = 3.0 / (8.0 * PI) * (1.0 - g * g) * (1.0 + nu * nu) / ((2.0 + g * g) * pow(max(1.0 + g * g - 2.0 * g * nu, 1e-4), 1.5));
    rays.from = 0.0;
    if (!InSunlight(o + d * rays.reach, sun)) rays.from = rays.reach;
    else if (!InSunlight(o, sun))
    {
        float to = rays.reach;
        for (int k = 0; k < 8; k++)
        {
            float mid = 0.5 * (rays.from + to);
            if (InSunlight(o + d * mid, sun)) to = mid;
            else rays.from = mid;
        }
        rays.from = to;
    }
    const int shadowed = 4;
    for (int j = 0; j < shadowed; j++)
    {
        float t = rays.from * (j + jitter) / shadowed;
        float3 at = o + d * t;
        float r = length(at);
        float km = (r - Earth) * 0.001;
        float3 ray, ext;
        float mie;
        Air(km, ray, mie, ext);
        rays.scattered += (ray.g + 0.004 * exp(-km / 3.0)) * AirMulti(AtmoGround + km, dot(at / r, sun)).g * exp(-ext.g * t * 0.001) * rays.from / shadowed;
    }
    rays.top = lerp(rays.reach, clamp(Exit(o, d, Earth + ShadowedBelow), rays.from, rays.reach), smoothstep(0.0, 0.03, sun.y));
    return rays;
}

float RaysShade(SunRays rays, float3 d, float3 sun, float3 air)
{
    if (rays.steps == 0) return 1.0;
    float scattered = rays.scattered * UnshadedScattering, sunlit = (rays.lit + scattered) / max(rays.all + scattered, 1e-9);
    float depth = RaysDepth * lerp(RaysDeepestAtHorizon, 1.0, smoothstep(0.0, 0.12, sun.y));
    float caught = 1.0 - _RaysFaded;
    float airShade = 1.0 - rays.shown * caught * RaysDarkest * (1.0 - exp(-depth / RaysDarkest * (1.0 - sunlit)));
    if (rays.cover <= 0.0) return airShade;
    float3 sunlight = CirrusSunlight(d, sun);
    float sky = Brightness(air);
    float before = sky * (1.0 - rays.cover) + rays.cover * Brightness(sunlight + _AmbientTop * 0.5);
    float lost = sky * (1.0 - airShade) + rays.cover * rays.shown * Brightness(sunlight) * (1.0 - rays.cirrusLit);
    return saturate(1.0 - lost / max(before, 1e-6));
}

#endif
