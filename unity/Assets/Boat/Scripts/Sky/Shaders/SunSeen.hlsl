// The sun as the skybox draws it (#466): a light with no drawn edge, standing behind the air, the high sheets, the deck and the clouds,
// so each takes its share of it. A white-hot middle falls off into its own warm glow; a thin cloud loses the middle first and glows
// round it, brightest nearest, and a thick one hides both. High in the day it is the plain small disc it was. No other pass draws it:
// a disc in the air's own colour was painted by the haze on the face of the cloud in front.
#ifndef BOAT_SUN_SEEN
#define BOAT_SUN_SEEN

static const float SunSeenFrom = 0.985, SunHighFrom = 0.3, SunHighWhole = 0.65, SunHighBright = 20.0;
static const float SunHeart = 14.0, SunHeartFalls = 1.7, SunHeartOnTheLine = 0.15, SunHeartClears = 0.12, SunWarmTo = 0.25;
static const float SunHalo = 1.5, SunHaloWide = 2.0, SunHaloFalls = 1.25, SunHaloOver = 1.0, SunHaloGolden = 0.5;
static const float SunInCloud = 0.9, SunInCloudFrom = 0.08;
static const float3 SunHeartLow = float3(1.0, 0.84, 0.55), SunHeartUp = float3(1.0, 0.95, 0.86);
static const float3 SunHaloLow = float3(1.0, 0.5, 0.17), SunHaloUp = float3(1.0, 0.82, 0.58);

float2 OffTheSun(float3 d, float3 sun)
{
    float3 right = normalize(cross(float3(0.0, 1.0, 0.0), sun) + float3(1e-5, 0.0, 0.0));
    float squash = lerp(LowSunSquashedMost, 1.0, saturate(sun.y / LowSunRoundFrom));
    return float2(dot(d, right) / squash, dot(d, cross(sun, right))) / LowSunRadius;
}

float GlowsInCloud(float open)
{
    return SunInCloud * (1.0 - open) * open * (1.0 + SunInCloudFrom) / (open + SunInCloudFrom);
}

float3 LowSunSeen(float3 behind, float3 d, float3 sun, float near, float cut, inout float4 clouds)
{
    float up = OverTheSeasLine(sun);
    float2 off = OffTheSun(d, sun);
    float offSquared = dot(off, off), warm = 1.0 - smoothstep(0.0, SunWarmTo, sun.y), clears = smoothstep(0.0, SunHeartClears, up);
    float shown = smoothstep(-LowSunRadius, LowSunRadius, up) * smoothstep(SunSeenFrom, 1.0, near);
    float halo = shown * SunHalo * pow(1.0 + offSquared / (SunHaloWide * SunHaloWide), -SunHaloFalls), share = halo / (1.0 + halo);
    float3 heart = lerp(SunHeartUp, SunHeartLow, warm);
    float3 glow = lerp(lerp(SunHaloUp, SunHaloLow, warm), heart, exp(-offSquared * SunHaloGolden));
    float level = max(1.0, max(behind.r, max(behind.g, behind.b))) + SunHaloOver * clears * share;
    clouds.rgb += glow * (halo * GlowsInCloud(clouds.a));
    float bright = SunHeart * lerp(SunHeartOnTheLine, 1.0, clears) * exp(-sqrt(offSquared) * SunHeartFalls) * cut;
    return lerp(behind, glow * level, share) + heart * bright;
}

float3 HighSunSeen(float3 d, float near, float cut)
{
    float3 through = AirTransmittance(AtmoGround + max(_WorldSpaceCameraPos.y * 0.001, 0.001), d.y);
    return _SunColor * through * (SunHighBright * smoothstep(0.99955, 0.9998, near) * cut);
}

float3 WithTheSun(float3 behind, float3 d, float3 sun, inout float4 clouds)
{
    float near = dot(d, sun), high = smoothstep(SunHighFrom, SunHighWhole, sun.y), cut = SeaCutsTheSun(d);
    float3 seen = behind;
    [branch] if (high < 1.0)
    {
        float4 lit = clouds;
        seen = lerp(LowSunSeen(behind, d, sun, near, cut, lit), behind, high);
        clouds = lerp(lit, clouds, high);
    }
    [branch] if (high > 0.0) seen += HighSunSeen(d, near, cut) * high;
    [branch] if (_GreenFlash.x > 0.0) seen = GreenFlashed(d, sun, seen, AirUnheld);
    return seen;
}

#endif
