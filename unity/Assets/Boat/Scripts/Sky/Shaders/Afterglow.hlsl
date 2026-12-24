// The afterglow (-afterglow, Afterglow.cs, on since D65): the clouds' light and the sky's colour from the sun on the sea's line to 5
// degrees under it. The sunlight comes nearly level through the most air of all, so it is red; it reaches a cloud from beside or below,
// so the undersides near the sun's place burn crimson to coral and the bodies stay dark plum; the earth's shadow climbs, so low cloud
// goes dark first, high cloud last. _Afterglow: x its share (0 with the sun over 1 degree up), y how many degrees the sun is under, z the
// eye's dimming by a near fire. SkyCommon.hlsl reads it in Atmosphere, Cirrus and Clouds.
#ifndef BOAT_AFTERGLOW
#define BOAT_AFTERGLOW

static const float3 GlowPlum = float3(0.020, 0.0028, 0.0115), GlowViolet = float3(0.0095, 0.0062, 0.022), GlowDull = float3(0.036, 0.018, 0.045);
static const float3 GlowSheetTint = float3(0.62, 0.30, 0.45), GlowMeltTint = float3(0.8, 0.40, 0.66), GlowHollow = float3(0.0075, 0.0052, 0.0195);
static const float3 GlowFloor = float3(0.030, 0.0060, 0.020), GlowBreath = float3(0.026, 0.0078, 0.022);
static const float3 GlowIndigo = float3(0.0144, 0.0152, 0.0467), GlowIndigoSet = float3(0.0382, 0.0409, 0.1070), GlowMauve = float3(0.1095, 0.0762, 0.1441);
static const float3 GlowMauveLit = float3(0.2423, 0.1329, 0.1981), GlowRose = float3(0.2961, 0.1620, 0.2122), GlowPeach = float3(0.5210, 0.2623, 0.2623);
static const float3 GlowBlush = float3(0.6240, 0.3467, 0.3278);
static const float3 GlowStrip = float3(0.8714, 0.0844, 0.0423), GlowSide = float3(0.3140, 0.1746, 0.2307), GlowSlate = float3(0.0578, 0.0369, 0.0782);
static const float3 GlowBand = float3(0.2664, 0.1274, 0.1878), GlowCoral = float3(0.7454, 0.2623, 0.2159), GlowPink = float3(0.3916, 0.1170, 0.1500);
static const float GlowFromBelow = -0.2, GlowFromBeside = 0.05, GlowTurnsFrom = 0.25, GlowSkin = 1.4, GlowSkinAbove = 3.2, GlowFloorHigh = 3200.0, GlowDeep = 0.12, GlowDeepShare = 0.05;
static const float GlowBreathLeast = 0.2, GlowNarrowAbove = 1.6, GlowSoftLit = 0.62, GlowSoftSkin = 0.45, GlowSoftNear = 0.8, GlowGoneFrom = 40000.0, GlowGoneBy = 62000.0;
static const float GlowUnderTill = 0.4, GlowSidesKept = 0.10, GlowTallKept = 0.6, GlowTallAround = 0.35, GlowBurns = 0.7, GlowEdge = 1.6, GlowEdgeThin = 12.0;
static const float GlowTallNear = 7000.0, GlowTallFar = 15000.0, GlowTallFrom = 3400.0, GlowTallTo = 6000.0, GlowKeptUnderDeck = 1.0, GlowStripShare = 1.0;
static const float GlowStripRise = 1.6, GlowStormDark = 0.5, GlowClears = 0.75, GlowSheetShare = 0.45, GlowMeltsLater = 0.75, GlowMeltsFrom = 25000.0;
static const float GlowMeltsTo = 58000.0, GlowEdgeBurns = 1.1;
static const float GlowShadowSoft = 1.8, GlowShadowLow = 1.0, GlowShadowKm = 0.55, GlowTowardLater = 2.2, GlowHighTill = 3.2, GlowHighToward = 1.6, GlowHighSoft = 1.3;

float GlowLeaves()
{
    float left = 1.0 - _Afterglow.x;
    return pow(left, 6.0);
}

float2 GlowShares() { return _Afterglow.x * _Afterglow.x * float2(1.0, -1.0); }

float3 GlowComesIn(float3 before, float3 glow, float2 share)
{
    before *= pow(1.0 + 2.0 * max(before.r, max(before.g, before.b)), share.y);
    return exp(lerp(log(max(before, 1e-5)), log(max(glow, 1e-5)), share.x));
}

float3 GlowComesIn(float3 before, float3 glow) { return GlowComesIn(before, glow, GlowShares()); }

float GlowToward(float3 d, float3 sun)
{
    return saturate(0.5 + 0.5 * dot(d.xz, sun.xz) / max(length(d.xz) * length(sun.xz), 1e-4));
}

float3 GlowWay(float3 sun, bool above)
{
    float3 low = normalize(float3(sun.x, above ? GlowFromBeside : GlowFromBelow, sun.z));
    return normalize(lerp(sun, low, smoothstep(GlowTurnsFrom, 1.0, _Afterglow.x)));
}

float3 GlowTint(float x)
{
    x /= sqrt(sqrt(1.0 + x * x * x * x));
    return x * float3(1.0, 0.045 + 0.425 * x * x, 0.21 + 0.04 * x * x);
}

float GlowLasts() { return smoothstep(5.0, 3.5, _Afterglow.y); }

float GlowReached(float height, float dist, float toward)
{
    float till = GlowShadowLow + GlowShadowKm * sqrt(max(height, 0.0) * 0.001) + GlowTowardLater * toward * smoothstep(8000.0, 60000.0, dist);
    return smoothstep(-GlowShadowSoft, GlowShadowSoft, till - _Afterglow.y);
}

float GlowReaches(float height, float dist, float toward) { return GlowReached(height, dist, toward) * GlowLasts(); }

float GlowHighIn(float height)
{
    return (height - _CloudBase) / GlowFloorHigh;
}

struct GlowOnRay
{
    float toward, lobe, breath, veiled, dimmed, lasts, burns;
    float3 body;
};

GlowOnRay GlowOnRayOf(float3 d, float3 sun)
{
    GlowOnRay g;
    g.toward = GlowToward(d, sun);
    g.lobe = 0.03 + pow(g.toward, 7.0) * (0.95 * exp(-max(d.y, 0.0) * 4.2) + GlowBurns * exp(-max(d.y, 0.0) * 22.0));
    g.breath = (1.0 - g.toward) * smoothstep(6.5, 4.0, _Afterglow.y);
    g.veiled = 0.13 * min(_Afterglow.y, 5.0);
    g.dimmed = exp2(-0.10 * _Afterglow.y);
    g.lasts = GlowLasts();
    g.burns = GlowEdgeBurns * g.lasts;
    g.body = lerp(GlowPlum, GlowViolet, 0.6 * (1.0 - g.toward));
    return g;
}

float3 GlowOnCloud(GlowOnRay g, float3 p, float dist, float od, float highIn, float storm, bool above)
{
    float toward = g.toward, seen = saturate(highIn);
    float tall = smoothstep(GlowTallFrom, GlowTallTo, p.y) * (1.0 - smoothstep(GlowTallNear, GlowTallFar, dist));
    float lobe = above ? lerp(0.27, 0.56, toward * toward) * lerp(1.0, 1.55 + GlowEdge * exp(-GlowEdgeThin * od) * tall, tall) : max(g.lobe, GlowTallAround * tall);
    float lit = exp(-(above ? GlowSkinAbove : GlowSkin) * od) + GlowDeepShare * exp(-GlowDeep * od);
    [branch] if (!above) lit = lerp(lit, GlowSoftLit * exp(-GlowSoftSkin * od), GlowSoftNear * (1.0 - smoothstep(6000.0, 20000.0, dist)));
    float faces = above ? smoothstep(0.22, 0.85, seen) : lerp(1.0, lerp(GlowSidesKept, GlowTallKept, tall), smoothstep(0.0, GlowUnderTill, seen));
    float x = (1.0 - GlowStormDark * storm) * lit * lobe * faces * GlowReached(p.y, dist, toward) * g.lasts;
    float3 body = above ? lerp(GlowHollow, lerp(GlowFloor, GlowDull, tall), seen * seen) : g.body * lerp(0.8, 1.6, seen);
    [branch] if (!above) body += GlowBreath * (g.breath * (GlowBreathLeast + lit * lit));
    return (lerp(body, above ? GlowHollow : GlowViolet, g.veiled) * (g.dimmed * (1.0 - GlowClears * smoothstep(0.02, 0.2, x))) + GlowTint(x)) * _Afterglow.z;
}

float3 GlowOnHighOf(float toward, float height)
{
    float till = GlowHighTill * saturate(height / 9000.0) + GlowHighToward * toward;
    float3 lit = lerp(GlowPink, GlowCoral, smoothstep(0.1, 0.8, toward)) * smoothstep(-GlowHighSoft, GlowHighSoft, till - _Afterglow.y)
        * lerp(GlowSheetTint, 1.0, saturate((height - 4500.0) / 3000.0));
    return (GlowDull * exp2(-0.2 * _Afterglow.y) + lit) * _Afterglow.z;
}

float3 GlowOnHigh(float3 d, float3 sun, float height) { return GlowOnHighOf(GlowToward(d, sun), height); }

float GlowSkyShare()
{
    float left = 1.0 - _Afterglow.x;
    return 1.0 - left * left * left;
}

float GlowHaze(float haze, float far)
{
    haze *= 1.0 - GlowMeltsLater * _Afterglow.x * (1.0 - smoothstep(GlowMeltsFrom, GlowMeltsTo, far));
    return lerp(haze, 1.0, _Afterglow.x * smoothstep(GlowGoneFrom, GlowGoneBy, far));
}

float3 GlowMelts(float3 behind, float haze)
{
    return behind * lerp(1.0, GlowMeltTint, _Afterglow.x * (1.0 - haze));
}

float3 GlowSky(float3 air, float3 sun)
{
    float toward = GlowToward(air, sun), under = _Afterglow.y, up = asin(saturate(air.y)) * 57.29578 * lerp(1.0, GlowNarrowAbove, smoothstep(1500.0, 5000.0, _WorldSpaceCameraPos.y));
    float3 high = lerp(GlowIndigoSet, GlowIndigo, smoothstep(-0.4, 2.2, under)), middle = lerp(GlowMauve, GlowMauveLit, 0.45 * toward * toward * exp2(-0.5 * under));
    float3 top = lerp(middle, high, smoothstep(16.0, 46.0, up));
    float near = smoothstep(0.35, 1.0, toward), low = up * (1.0 + 0.10 * under);
    float3 sunward = lerp(GlowBlush, GlowPeach, smoothstep(3.0, 9.0, low));
    sunward = lerp(lerp(GlowSide, sunward, near), GlowRose, smoothstep(7.0, 16.0, low));
    sunward = lerp(sunward, top, smoothstep(11.0, 28.0, low));
    float shadow = 2.0 + 1.6 * under;
    float3 away = lerp(GlowSlate, GlowBand, smoothstep(shadow - 2.0, shadow + 4.0, up));
    away = lerp(away, top, smoothstep(shadow + 4.0, shadow + 24.0, up));
    float3 sky = lerp(away, sunward, smoothstep(0.12, 0.62, toward)) * exp2(-0.04 * under - 0.6 * max(under - 3.0, 0.0));
    return lerp(sky, GlowStrip * exp2(-0.15 * under), GlowStripShare * pow(toward, 4.0) * exp(-pow(up / GlowStripRise, 2.0))) * _Afterglow.z;
}

#endif
