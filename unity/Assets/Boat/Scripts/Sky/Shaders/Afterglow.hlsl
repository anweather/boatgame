// The afterglow (-afterglow, Afterglow.cs, on since D65): the clouds' light and the sky's colour from the sun on the sea's line to 5
// degrees under it. The sunlight comes nearly level through the most air of all, so it is red; it reaches a cloud from beside or below,
// so the undersides near the sun's place burn crimson to coral and the bodies stay dark plum; the earth's shadow climbs, so low cloud
// goes dark first, high cloud last. _Afterglow: x its share (0 with the sun over 1 degree up), y how many degrees the sun is under, z the
// eye's dimming by a near fire. SkyCommon.hlsl reads it in Atmosphere, Cirrus and Clouds.
#ifndef BOAT_AFTERGLOW
#define BOAT_AFTERGLOW

static const float3 GlowPlum = float3(0.020, 0.0028, 0.0115), GlowViolet = float3(0.0095, 0.0062, 0.022), GlowDull = float3(0.036, 0.018, 0.045);
static const float3 GlowSheetTint = float3(0.62, 0.30, 0.45), GlowMeltTint = float3(0.8, 0.40, 0.66);
static const float3 GlowBreath = float3(0.026, 0.0078, 0.022);
static const float3 GlowIndigo = float3(0.0144, 0.0152, 0.0467), GlowIndigoSet = float3(0.0382, 0.0409, 0.1070), GlowMauve = float3(0.1095, 0.0762, 0.1441);
static const float3 GlowMauveLit = float3(0.2423, 0.1329, 0.1981), GlowRose = float3(0.2961, 0.1620, 0.2122), GlowPeach = float3(0.5210, 0.2623, 0.2623);
static const float3 GlowBlush = float3(0.6240, 0.3467, 0.3278);
static const float3 GlowStrip = float3(0.8714, 0.0844, 0.0423), GlowSide = float3(0.3140, 0.1746, 0.2307), GlowSlate = float3(0.0578, 0.0369, 0.0782);
static const float3 GlowBand = float3(0.2664, 0.1274, 0.1878), GlowCoral = float3(0.7454, 0.2623, 0.2159), GlowPink = float3(0.3916, 0.1170, 0.1500);
static const float GlowFromBelow = -0.2, GlowFromBeside = 0.05, GlowTurnsFrom = 0.25, GlowSkin = 1.4, GlowFloorHigh = 3200.0, GlowDeep = 0.12, GlowDeepShare = 0.05;
static const float GlowBreathLeast = 0.2, GlowNarrowAbove = 1.6, GlowSoftLit = 0.62, GlowSoftSkin = 0.45, GlowSoftNear = 0.8, GlowGoneFrom = 40000.0, GlowGoneBy = 62000.0;
static const float GlowUnderTill = 0.4, GlowSidesKept = 0.10, GlowTallKept = 0.6, GlowTallAround = 0.35, GlowBurns = 0.7;
static const float GlowTallNear = 7000.0, GlowTallFar = 15000.0, GlowTallFrom = 3400.0, GlowTallTo = 6000.0, GlowKeptUnderDeck = 1.0, GlowStripShare = 1.0;
static const float GlowStripRise = 1.6, GlowStormDark = 0.5, GlowClears = 0.75, GlowSheetShare = 0.45, GlowMeltsLater = 0.75, GlowMeltsFrom = 25000.0;
static const float GlowMeltsTo = 58000.0;
static const float GlowShadowSoft = 1.8, GlowShadowLow = 1.0, GlowShadowKm = 0.55, GlowTowardLater = 2.2, GlowHighTill = 3.2, GlowHighToward = 1.6, GlowHighSoft = 1.3;

static const float GlowWestRise = 0.12, GlowEastRise = 0.2, GlowLineRise = 0.05, GlowHollowOpen = 0.55, GlowCrestFrom = 0.35, GlowCrestTo = 0.85;
static const float GlowTopShare = 2.2, GlowWestShare = 1.6, GlowEyeOpens = 1.7, GlowEastShare = 0.35, GlowWhite = 0.75;
static const float3 GlowLast = float3(1.0, 0.36, 0.27), GlowDeepBlue = float3(0.5, 0.95, 3.3), GlowShadowAloft = float3(0.072, 0.078, 0.150), GlowNightBlue = float3(0.014, 0.022, 0.050);
static const float GlowAloftFrom = 1500.0, GlowAloftWhole = 2200.0, GlowAloftSoft = 4.0;

#ifdef SKY_CLEAR_EVENING
#include "ClearEvening.hlsl"
#endif

float GlowLeaves()
{
    float left = 1.0 - _Afterglow.x;
    return pow(left, 6.0);
}

float3 GlowComesIn(float3 before, float3 glow)
{
    float share = _Afterglow.x * _Afterglow.x;
    before *= pow(1.0 + 2.0 * max(before.r, max(before.g, before.b)), -share);
#ifdef SKY_CLEAR_EVENING
    share = lerp(share, _Afterglow.x, _Afterglow.w);
#endif
    return exp(lerp(log(max(before, 1e-5)), log(max(glow, 1e-5)), share));
}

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

float GlowReaches(float height, float dist, float toward)
{
    float till = GlowShadowLow + GlowShadowKm * sqrt(max(height, 0.0) * 0.001) + GlowTowardLater * toward * smoothstep(8000.0, 60000.0, dist);
    return smoothstep(-GlowShadowSoft, GlowShadowSoft, till - _Afterglow.y) * smoothstep(5.0, 3.5, _Afterglow.y);
}

float GlowHighIn(float height)
{
    return (height - _CloudBase) / GlowFloorHigh;
}

float3 GlowOnCloud(float3 d, float3 sun, float3 p, float dist, float od, float highIn, float storm)
{
    float toward = GlowToward(d, sun), seen = saturate(highIn);
    float tall = smoothstep(GlowTallFrom, GlowTallTo, p.y) * (1.0 - smoothstep(GlowTallNear, GlowTallFar, dist));
    float lobe = max(0.03 + pow(toward, 7.0) * (0.95 * exp(-max(d.y, 0.0) * 4.2) + GlowBurns * exp(-max(d.y, 0.0) * 22.0)), GlowTallAround * tall);
    float lit = exp(-GlowSkin * od) + GlowDeepShare * exp(-GlowDeep * od);
    lit = lerp(lit, GlowSoftLit * exp(-GlowSoftSkin * od), GlowSoftNear * (1.0 - smoothstep(6000.0, 20000.0, dist)));
    float faces = lerp(1.0, lerp(GlowSidesKept, GlowTallKept, tall), smoothstep(0.0, GlowUnderTill, seen));
    float x = (1.0 - GlowStormDark * storm) * lit * lobe * faces * GlowReaches(p.y, dist, toward);
    float3 body = lerp(GlowPlum, GlowViolet, 0.6 * (1.0 - toward)) * lerp(0.8, 1.6, seen);
    body += GlowBreath * ((1.0 - toward) * (GlowBreathLeast + lit * lit) * smoothstep(6.5, 4.0, _Afterglow.y));
    float3 violet = (lerp(body, GlowViolet, 0.13 * min(_Afterglow.y, 5.0)) * (exp2(-0.10 * _Afterglow.y) * (1.0 - GlowClears * smoothstep(0.02, 0.2, x))) + GlowTint(x)) * _Afterglow.z;
#ifdef SKY_CLEAR_EVENING
    violet = lerp(violet, ClearOnCloud(d, sun, p, dist, toward, exp(-ClearSkin * od), seen, GlowReaches(p.y, dist, toward), storm), _Afterglow.w);
#endif
    return violet;
}

float3 GlowOnHigh(float3 d, float3 sun, float height)
{
    float toward = GlowToward(d, sun), till = GlowHighTill * saturate(height / 9000.0) + GlowHighToward * toward;
    float3 lit = lerp(GlowPink, GlowCoral, smoothstep(0.1, 0.8, toward)) * smoothstep(-GlowHighSoft, GlowHighSoft, till - _Afterglow.y)
        * lerp(GlowSheetTint, 1.0, saturate((height - 4500.0) / 3000.0));
    float3 violet = (GlowDull * exp2(-0.2 * _Afterglow.y) + lit) * _Afterglow.z;
#ifdef SKY_CLEAR_EVENING
    violet = lerp(violet, ClearOnHigh(d, toward, smoothstep(-GlowHighSoft, GlowHighSoft, till - _Afterglow.y)), _Afterglow.w);
#endif
    return violet;
}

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

float VioletShare()
{
#ifdef SKY_CLEAR_EVENING
    return 1.0 - _Afterglow.w;
#else
    return 1.0;
#endif
}

float3 GlowMelts(float3 behind, float haze)
{
    return behind * lerp(1.0, GlowMeltTint, _Afterglow.x * VioletShare() * (1.0 - haze));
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
    float aloft = smoothstep(GlowAloftFrom, GlowAloftWhole, _WorldSpaceCameraPos.y);
    float3 away = lerp(lerp(GlowSlate, GlowShadowAloft, aloft), GlowBand, smoothstep(shadow - 2.0 - GlowAloftSoft * aloft, shadow + 4.0 + GlowAloftSoft * aloft, up));
    away = lerp(away, top, smoothstep(shadow + 4.0, shadow + 24.0, up));
    float3 sky = lerp(away, sunward, smoothstep(0.12, 0.62, toward)) * exp2(-0.04 * under - 0.6 * max(under - 3.0, 0.0));
    sky = lerp(sky, GlowStrip * exp2(-0.15 * under), GlowStripShare * pow(toward, 4.0) * exp(-pow(up / GlowStripRise, 2.0))) * _Afterglow.z;
#ifdef SKY_CLEAR_EVENING
    sky = lerp(sky, ClearSky(air, toward, up), _Afterglow.w);
#endif
    return sky;
}

struct GlowRound
{
    float3 west, top, east, edge;
};

float3 GlowLean(float3 sun, float across, float rise)
{
    return normalize(float3(sun.x, 0.0, sun.z) / max(length(sun.xz), 1e-3) * across + float3(0.0, rise, 0.0));
}

GlowRound GlowAllRound(float3 d, float3 sun)
{
    float3 west = GlowLean(sun, 1.0, GlowWestRise), east = GlowLean(sun, -1.0, GlowEastRise), edge = normalize(float3(d.x, GlowLineRise * length(d.xz), d.z));
    GlowRound g = (GlowRound)0;
    [loop] for (int k = 0; k < 4; k++)
    {
        float3 seen = GlowSky(k == 0 ? west : k == 1 ? float3(0.0, 1.0, 0.0) : k == 2 ? east : edge, sun);
        g.west = k == 0 ? seen : g.west;
        g.top = k == 1 ? seen : g.top;
        g.east = k == 2 ? seen : g.east;
        g.edge = k == 3 ? seen : g.edge;
    }
    return g;
}

float3 GlowFromAbove(GlowRound g, float3 d, float3 sun, float3 p, float dist, float lit, float high, float storm)
{
    float open = lerp(GlowHollowOpen, 1.0, high), crest = smoothstep(GlowCrestFrom, GlowCrestTo, high);
    float3 sky = lerp(GlowDeepBlue * dot(g.top, float3(0.2126, 0.7152, 0.0722)), g.top, high) * (open * GlowTopShare) 
        + g.west * (lit * open * GlowWestShare) + g.east * ((1.0 - lit) * open * GlowEastShare);
    float last = lit * crest * GlowReaches(p.y, dist, GlowToward(d, sun)) * (1.0 - GlowStormDark * storm);
    return GlowNightBlue * (open * open * smoothstep(3.0, 6.5, _Afterglow.y)) + sky * (GlowWhite * lerp(1.0, GlowEyeOpens, smoothstep(2.5, 5.0, _Afterglow.y))) + GlowLast * (last * _Afterglow.z);
}

#endif
