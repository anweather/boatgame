// The afterglow (-afterglow, Afterglow.cs, off by default): the clouds' light and the sky's colour from the sun on the sea's line to 5 degrees under it. The sunlight comes nearly level through the most air of all, so it is red; it reaches a cloud from beside or below, so the undersides near the sun's place burn crimson to coral and the bodies stay dark plum; the earth's shadow climbs, so low cloud goes dark first, high cloud last. _Afterglow: x its share (0 with the sun over 1 degree up), y how many degrees the sun is under, z the eye's dimming by a near fire. SkyCommon.hlsl reads it in Atmosphere, Cirrus and Clouds.
#ifndef BOAT_AFTERGLOW
#define BOAT_AFTERGLOW

float4 _Afterglow;

static const float3 GlowPlum = float3(0.020, 0.0028, 0.0115), GlowViolet = float3(0.0095, 0.0062, 0.022), GlowDull = float3(0.036, 0.018, 0.045);
static const float3 GlowStrip = float3(0.92, 0.09, 0.012), GlowOrange = float3(0.82, 0.36, 0.13), GlowGreyBlue = float3(0.215, 0.222, 0.31), GlowRose = float3(0.44, 0.20, 0.19);
static const float3 GlowLate = float3(1.1, 0.7, 0.75), GlowPale = float3(0.86, 0.52, 0.29), GlowMauve = float3(0.136, 0.087, 0.122), GlowIndigo = float3(0.014, 0.016, 0.058);
static const float3 GlowBeltLow = float3(0.095, 0.060, 0.090), GlowBeltHigh = float3(0.050, 0.055, 0.105);
static const float GlowFromBelow = -0.2, GlowFromBeside = 0.05, GlowSkin = 1.4, GlowSkinAbove = 3.2, GlowFloorHigh = 3200.0, GlowDeep = 0.12, GlowDeepShare = 0.05;
static const float GlowUnderTill = 0.4, GlowSidesKept = 0.10, GlowTallKept = 0.6, GlowTallAround = 0.35, GlowBurns = 0.7, GlowEdge = 1.6, GlowEdgeThin = 12.0, GlowTallFrom = 2800.0, GlowTallTo = 6000.0, GlowKeptUnderDeck = 0.9, GlowStripShare = 1.0, GlowStripRise = 0.03, GlowStormDark = 0.5, GlowClears = 0.75, GlowSheetShare = 0.45, GlowMeltsLater = 0.75, GlowMeltsFrom = 35000.0, GlowMeltsTo = 90000.0;
static const float GlowShadowSoft = 1.1, GlowShadowLow = 1.0, GlowShadowKm = 0.55, GlowTowardLater = 2.2;

float GlowLeaves()
{
    float left = 1.0 - _Afterglow.x;
    return pow(left, 6.0);
}

float3 GlowComesIn(float3 before, float3 glow)
{
    before /= 1.0 + 2.0 * _Afterglow.x * max(before.r, max(before.g, before.b));
    return exp(lerp(log(max(before, 1e-5)), log(max(glow, 1e-5)), _Afterglow.x));
}

float GlowToward(float3 d, float3 sun)
{
    return saturate(0.5 + 0.5 * dot(d.xz, sun.xz) / max(length(d.xz) * length(sun.xz), 1e-4));
}

float3 GlowWay(float3 sun, bool above)
{
    float3 low = normalize(float3(sun.x, above ? GlowFromBeside : GlowFromBelow, sun.z));
    return normalize(lerp(sun, low, _Afterglow.x));
}

float3 GlowTint(float x)
{
    x /= sqrt(sqrt(1.0 + x * x * x * x));
    return x * float3(1.0, 0.07 + 0.45 * x * x, 0.21 + 0.04 * x * x);
}

float GlowReaches(float height, float dist, float toward)
{
    float till = GlowShadowLow + GlowShadowKm * sqrt(max(height, 0.0) * 0.001) + GlowTowardLater * toward * smoothstep(8000.0, 60000.0, dist);
    return smoothstep(-GlowShadowSoft, GlowShadowSoft, till - _Afterglow.y) * smoothstep(5.0, 3.5, _Afterglow.y);
}

float3 GlowOnCloud(float3 d, float3 sun, float3 p, float dist, float od, float local, float storm, bool above)
{
    float toward = GlowToward(d, sun), seen = above ? saturate((p.y - _CloudBase) / GlowFloorHigh) : saturate(local);
    float tall = smoothstep(GlowTallFrom, GlowTallTo, p.y);
    float lobe = above ? lerp(0.20, 0.40, toward * toward) * lerp(1.0, 2.1 + GlowEdge * exp(-GlowEdgeThin * od), tall) : max(0.03 + pow(toward, 7.0) * (0.95 * exp(-max(d.y, 0.0) * 4.2) + GlowBurns * exp(-max(d.y, 0.0) * 22.0)), GlowTallAround * tall);
    float lit = exp(-(above ? GlowSkinAbove : GlowSkin) * od) + GlowDeepShare * exp(-GlowDeep * od);
    float faces = above ? smoothstep(0.15, 0.85, seen) : lerp(1.0, lerp(GlowSidesKept, GlowTallKept, tall), smoothstep(0.0, GlowUnderTill, seen));
    float x = (1.0 - GlowStormDark * storm) * lit * lobe * faces * GlowReaches(p.y, dist, toward);
    float3 body = above ? lerp(GlowViolet, GlowDull, seen * seen) : lerp(GlowPlum, GlowViolet, 0.6 * (1.0 - toward)) * lerp(0.8, 1.6, seen);
    return (lerp(body, GlowViolet, 0.13 * min(_Afterglow.y, 5.0)) * (exp2(-0.10 * _Afterglow.y) * (1.0 - GlowClears * smoothstep(0.02, 0.2, x))) + GlowTint(x)) * _Afterglow.z;
}

float3 GlowOnHigh(float3 d, float3 sun, float height)
{
    float toward = GlowToward(d, sun);
    float x = lerp(0.18, 0.62, toward * toward) * GlowReaches(height, 0.0, toward);
    return (GlowDull * exp2(-0.2 * _Afterglow.y) + GlowTint(x)) * _Afterglow.z;
}

float3 GlowSky(float3 air, float3 sun)
{
    float toward = GlowToward(air, sun), near = pow(toward, 1.5 + 0.6 * _Afterglow.y);
    float e = max(air.y, 0.0), high = smoothstep(1500.0, 5000.0, _WorldSpaceCameraPos.y);
    float sinks = 1.0 + 0.15 * _Afterglow.y;
    float3 low = lerp(GlowOrange, GlowPale, high) * lerp(1.0, GlowLate, saturate(0.2 * _Afterglow.y)), middle = lerp(GlowGreyBlue, GlowMauve, high);
    float3 lit = lerp(middle, low, exp(-pow(e * sinks / lerp(0.19, 0.13, high), 1.6)));
    lit += (GlowRose - middle) * (lerp(0.22, 0.35, high) * exp(-pow((e * sinks - lerp(0.24, 0.16, high)) / 0.1, 2.0)));
    lit = lerp(GlowIndigo, lit, exp(-pow(e / lerp(0.85, 0.42, high), 2.0)));
    float3 belt = lerp(GlowIndigo, lerp(GlowBeltHigh, GlowBeltLow, exp(-e / 0.1)), exp(-pow(e / 0.6, 2.0)));
    float3 sky = lerp(belt, lit, near) * exp2(-lerp(0.26, 0.18, high) * _Afterglow.y);
    return lerp(sky, GlowStrip * exp2(-0.15 * _Afterglow.y), GlowStripShare * pow(toward, 4.0) * exp(-pow(e / GlowStripRise, 1.5))) * _Afterglow.z;
}

#endif
