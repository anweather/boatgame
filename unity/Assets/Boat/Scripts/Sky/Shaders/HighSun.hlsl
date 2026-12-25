// The clouds beside a high sun (#430): within 30 degrees of it the sun's forward peak belongs to thin cloud alone and dies with the depth of cloud
// between the eye and the sun, so a thick heart is grey, a thin rim burns and a scrap glows whole; the sky's own glare lies softly over what is thin.
// Nothing farther from the sun, under a low sun, by night or seen from above the clouds is touched (HighSunBeside is 0 there).
#ifndef BOAT_HIGH_SUN
#define BOAT_HIGH_SUN

static const float BesideFrom = 0.8660254, BesideWhole = 0.9659258, NearWhole = 0.9945219, HighSunFrom = 0.36, HighSunWhole = 0.6, HeldPhase = 1.95;
static const float ForwardMost = 2.8, SkinLit = 0.3, HeartLit = 0.25, HeartFalls = 0.28, HeartLeast = 0.15, GlareOver = 0.8, GlareFalls = 0.35, GlareMost = 0.6;

float HighSunNear(float3 sun)
{
    return SeaOfCloudSeen() ? 0.0 : _SunDisc * smoothstep(HighSunFrom, HighSunWhole, sun.y);
}

float HighSunBeside(float mu, float3 sun)
{
    return HighSunNear(sun) * smoothstep(BesideFrom, BesideWhole, mu);
}

float HighSunHeld(float phase, float3 sun)
{
    return lerp(1.0, min(1.0, HeldPhase / max(phase, 1e-4)), HighSunNear(sun));
}

float HighSunIntoHeart(float mu, float3 sun)
{
    return HighSunNear(sun) * smoothstep(BesideFrom, NearWhole, mu);
}

float HighSunLit(float sunlit, float held, float od, float into, float glare)
{
    float heart = SkinLit * exp(-od) + HeartLit * exp(-HeartFalls * od) + HeartLeast;
    return lerp(sunlit * held, heart, into) + glare * exp(-GlareFalls * od);
}

float HighSunThrough(float left, float phase)
{
    float through = max(left, 1e-4);
    return min(phase, ForwardMost) * through * -log(through);
}

float HighSunGlare(float3 behind)
{
    return min(dot(behind, Luminance709), GlareMost) * GlareOver;
}

#endif
