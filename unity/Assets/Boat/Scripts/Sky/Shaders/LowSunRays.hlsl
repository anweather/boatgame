// A low sun's rays: how much darker the air and the high cloud are along a ray for the clouds between them and the sun (RaysShade). Drawn by the cloud pass's own pass, Rays, and only
// while SkyParts.cs says they can show: they ask the clouds' density over again, and inside the march's shader that made its compile many times longer.
#ifndef BOAT_LOW_SUN_RAYS
#define BOAT_LOW_SUN_RAYS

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

float SunPastClouds(float3 from, float3 sun)
{
    float2 xz;
    float depth = 0.0;
    [loop] for (int k = _CloudFluff > 0.0 ? 1 : 0; k < 4; k++)
    {
        bool sheet = k == 0;
        float3 which = float3(k == 1, k == 2, k == 3);
        float height = sheet ? MidCrossedAt : _CloudBase + dot(CrossedAt, which);
        float through = CrossedTowardSun(from, sun, height, sheet ? MidCrossedThick : dot(CrossedThick, which), xz);
        [branch] if (through > 0.0) depth += DensityAlone(float3(xz.x, height, xz.y), false, sheet) * through;
    }
    return exp(-depth * _CloudDensity);
}

static const float UnshadedScattering = 0.01;
static const float ShadowedBelow = 5400.0;
static const float DampHaze = 0.016;
static const float RaysDepth = 10.0;
static const float RaysDeepestAtHorizon = 1.5;
static const float RaysDarkest = 0.35;
float _RaysFaded;
static const float RaysAround = 0.05;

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

float AirSunlitShare(float3 d, float3 sun, float jitter, bool withCirrus, out float cirrusLit)
{
    cirrusLit = 1.0;
    float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
    float reach = min(Exit(o, d, Earth + 12000.0), 80000.0);
    float nu = dot(d, sun);
    float phaseR = 3.0 / (16.0 * PI) * (1.0 + nu * nu);
    const float g = 0.8;
    float phaseM = 3.0 / (8.0 * PI) * (1.0 - g * g) * (1.0 + nu * nu) / ((2.0 + g * g) * pow(max(1.0 + g * g - 2.0 * g * nu, 1e-4), 1.5));
    float from = 0.0;
    if (!InSunlight(o + d * reach, sun)) from = reach;
    else if (!InSunlight(o, sun))
    {
        float to = reach;
        for (int k = 0; k < 8; k++)
        {
            float mid = 0.5 * (from + to);
            if (InSunlight(o + d * mid, sun)) to = mid;
            else from = mid;
        }
        from = to;
    }
    float lit = 0.0, all = 0.0, scattered = 0.0;
    const int shadowed = 4;
    for (int j = 0; j < shadowed; j++)
    {
        float t = from * (j + jitter) / shadowed;
        float3 at = o + d * t;
        float r = length(at);
        float km = (r - Earth) * 0.001;
        float3 ray, ext;
        float mie;
        Air(km, ray, mie, ext);
        scattered += (ray.g + 0.004 * exp(-km / 3.0)) * AirMulti(AtmoGround + km, dot(at / r, sun)).g * exp(-ext.g * t * 0.001) * from / shadowed;
    }
    float top = lerp(reach, clamp(Exit(o, d, Earth + ShadowedBelow), from, reach), smoothstep(0.0, 0.03, sun.y));
    const int steps = 24, above = 4;
    [loop] for (int i = 0; i < steps + above + (withCirrus ? 1 : 0); i++)
    {
        bool shaded = i < steps, cirrus = i >= steps + above;
        float3 at = 0.0;
        float w = 0.0, past = 1.0;
        [branch] if (cirrus) at = CirrusPlace(d);
        else
        {
            float a = shaded ? from : top, b = shaded ? top : reach, n = shaded ? steps : above;
            float dt = (b - a) / n;
            float t = lerp(a, b, ((shaded ? i : i - steps) + jitter) / n);
            at = o + d * t;
            float r = length(at);
            float km = (r - Earth) * 0.001;
            float3 ray, ext;
            float mie;
            Air(km, ray, mie, ext);
            float haze = 0.004 * exp(-km / 3.0), muS = dot(at / r, sun), through = exp(-ext.g * t * 0.001) * dt;
            scattered += (ray.g + haze) * AirMulti(AtmoGround + km, muS).g * through;
            float damp = DampHaze * saturate(1.0 - abs(km - 4.4) / 1.6);
            w = (ray.g * phaseR + (haze + damp) * phaseM) * AirTransmittance(AtmoGround + km, muS).g * through;
            if (w <= 0.0) continue;
        }
        [branch] if (shaded || cirrus) past = SunPastClouds(at, sun);
        if (cirrus) cirrusLit = past;
        else
        {
            all += w;
            lit += w * past;
        }
    }
    scattered *= UnshadedScattering;
    return (lit + scattered) / max(all + scattered, 1e-9);
}

float Brightness(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

bool RaysSeen(float3 d, float3 sun)
{
    return RaysShown(sun) > 0.0 && d.y > 0.0;
}

float RaysShade(float3 d, float3 sun, float jitter, float3 air, float shut)
{
    float shown = RaysShown(sun) * (1.0 - shut);
    if (shown <= 0.0) return 1.0;
    float depth = RaysDepth * lerp(RaysDeepestAtHorizon, 1.0, smoothstep(0.0, 0.12, sun.y));
    float caught = 1.0 - _RaysFaded;
    float cover = CirrusCover(d, false), cirrusLit;
    float airShade = 1.0 - shown * caught * RaysDarkest * (1.0 - exp(-depth / RaysDarkest * (1.0 - AirSunlitShare(d, sun, jitter, cover > 0.0, cirrusLit))));
    if (cover <= 0.0) return airShade;
    float3 sunlight = CirrusSunlight(d, sun);
    float sky = Brightness(air);
    float before = sky * (1.0 - cover) + cover * Brightness(sunlight + _AmbientTop * 0.5);
    float lost = sky * (1.0 - airShade) + cover * shown * Brightness(sunlight) * (1.0 - cirrusLit);
    return saturate(1.0 - lost / max(before, 1e-6));
}

#endif
