// The sun as it sinks and what it gives the air round it (SkyCommon.hlsl, whose numbers it uses): its flattened disc with its rim and bloom, the green flash, the line where the sea cuts it, and how the sky's own colour is held under white, deepened and tinted by it.
#ifndef BOAT_SUN_SINKING
#define BOAT_SUN_SINKING

static const float SunLowFrom = 0.1, SunLowEdge = 0.99962, SunLowBright = 6.0;
static const float3 LowSunWarmth = float3(1.0, 0.62, 0.36);
static const float LowSunRadius = 0.0272, LowSunSquashedMost = 1.33, LowSunRoundFrom = 0.1045;
static const float LowSunCore = 1.3, LowSunBloom = 0.45, LowSunBloomFalls = 3.0, LowSunUnderDims = 0.3;
static const float3 LowSunHot = float3(1.0, 0.86, 0.56), LowSunRim = float3(1.0, 0.42, 0.12);

float3 SinkingSun(float3 d, float3 sun, float3 glare, float3 glareUnheld)
{
    float3 right = normalize(cross(float3(0.0, 1.0, 0.0), sun) + float3(1e-5, 0.0, 0.0));
    float3 upward = cross(sun, right);
    float squash = lerp(LowSunSquashedMost, 1.0, saturate(sun.y / LowSunRoundFrom));
    float2 off = float2(dot(d, right) / squash, dot(d, upward)) / LowSunRadius;
    float r = length(off);
    float body = 1.0 - smoothstep(0.72, 1.1, r);
    float bloom = exp(-max(r - 0.85, 0.0) * LowSunBloomFalls) * (1.0 - body);
    float under = saturate(-off.y);
    float3 tint = lerp(LowSunHot, LowSunRim, saturate(smoothstep(0.2, 1.05, r) + under * 0.35));
    float bright = max(dot(glareUnheld, float3(0.2126, 0.7152, 0.0722)), 1e-5);
    float3 disc = tint * bright * LowSunCore * (1.0 - LowSunUnderDims * under);
    return lerp(glare, disc, body) + tint * bright * LowSunBloom * bloom;
}

float4 _GreenFlash;
static const float3 FlashGreen = float3(0.3, 0.85, 0.45);
static const float3 Lum = float3(0.2126, 0.7152, 0.0722);
static const float GreenRimLowest = 5.0, GreenRimInner = 0.6, GreenRimOuter = 1.04, DiscEdge = 0.9, GreenRimMost = 0.85, FlashHighest = 0.08, FlashBand = 0.12;
static const float FlashNarrowest = 0.12, FlashBright = 2.5, FlashHaloWide = 2.0, FlashHaloShare = 0.35, FlashKept = 0.6, SpotLift = 1.5, SliverGreenFrom = 0.3;

float3 GreenTinted(float3 col, float most, float amount)
{
    float3 green = FlashGreen * (min(dot(col, Lum), most) / dot(FlashGreen, Lum));
    return lerp(col, green, saturate(amount));
}

float3 GreenFlashed(float3 d, float3 sun, float3 col, float3 unheld)
{
    float clear = _GreenFlash.x;
    float3 flat = float3(sun.x, 0.0, sun.z);
    if (clear <= 0.0 || dot(d, flat) <= 0.0) return col;
    float dip = HorizonDip(EyeOver(_SeaLevel));
    float above = asin(clamp(d.y, -1.0, 1.0)) + dip;
    if (above < 0.0) return col;
    float topOver = asin(clamp(sun.y, -1.0, 1.0)) + dip + DiscEdge * LowSunRadius;
    float3 right = normalize(cross(float3(0.0, 1.0, 0.0), sun) + float3(1e-5, 0.0, 0.0));
    float3 upward = cross(sun, right);
    float squash = lerp(LowSunSquashedMost, 1.0, saturate(sun.y / LowSunRoundFrom));
    float2 off = float2(dot(d, right) / squash, dot(d, upward)) / LowSunRadius;
    float r = length(off);
    float bright = max(dot(unheld, Lum), 1e-5) * LowSunCore * _GreenFlash.z * FlashBright;
    float rim = smoothstep(GreenRimInner, DiscEdge, r) * (1.0 - smoothstep(DiscEdge, GreenRimOuter, r)) * smoothstep(0.1, 0.95, off.y / max(r, 1e-4));
    float low = 1.0 - saturate(topOver / (GreenRimLowest * LowSunRadius));
    float3 seen = GreenTinted(col, bright, rim * low * low * clear * GreenRimMost);
    float sliver = max(topOver, 0.0) / (DiscEdge * LowSunRadius);
    float flash = topOver > 0.0 ? 1.0 - smoothstep(0.08, SliverGreenFrom, sliver) : 1.0 - saturate(-topOver / max(_GreenFlash.y, 1e-5));
    float band = lerp(FlashBand / max(sliver, FlashBand), 1.0, flash * flash);
    float disc = 1.0 - smoothstep(0.72, 1.1, r);
    float top = disc * smoothstep(1.0 - band, 1.0 - band * 0.3, above / max(topOver, 1e-5)) * step(0.0, topOver);
    seen = GreenTinted(seen, bright * FlashKept, top * smoothstep(0.0, 0.3, flash) * clear);
    float2 lens = float2(off.x / (FlashNarrowest + 0.05), above / LowSunRadius / FlashHighest);
    float lensSq = dot(lens, lens);
    float spot = (exp(-2.0 * lensSq) + FlashHaloShare * exp(-2.0 * lensSq / (FlashHaloWide * FlashHaloWide))) * step(topOver, 0.0);
    float3 lit = FlashGreen * (min(dot(seen, Lum) * SpotLift, bright * FlashKept) / dot(FlashGreen, Lum));
    return lerp(seen, lit, saturate(spot * flash * clear));
}

float SeaCutsTheSun(float3 d)
{
    return smoothstep(0.0, 0.0006, d.y + HorizonDip(EyeOver(_SeaLevel)));
}

static const float AirShoulderFrom = 0.8;

float3 UnderWhite(float3 c)
{
    float most = max(c.r, max(c.g, c.b));
    if (most <= AirShoulderFrom) return c;
    float span = 1.0 - AirShoulderFrom;
    float held = AirShoulderFrom + span * (1.0 - exp(-(most - AirShoulderFrom) / span));
    return c * (held / most);
}

float4 _SkyDeep;

float3 SkyDeepened(float3 c)
{
    if (_SkyDeep.x <= 0.0 && _SkyDeep.y <= 0.0) return c;
    float t = saturate(dot(c, Lum) / max(_SkyDeep.z, 1e-6));
    float3 share = max(c / max(max(c.r, max(c.g, c.b)), 1e-6), 1e-4);
    return c * pow(t, _SkyDeep.x) * pow(share, _SkyDeep.y * (1.0 - t));
}

float3 SkyTinted(float3 d, float3 sun)
{
    float toward = saturate(dot(d, sun));
    return lerp(_SunColor.rgb, dot(_SunColor.rgb, Lum), _SunsetBlue.x * (1.0 - toward * toward));
}

#endif
