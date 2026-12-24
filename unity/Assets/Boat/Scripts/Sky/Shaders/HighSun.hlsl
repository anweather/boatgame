// The clouds beside a high sun (#430): within 30 degrees of it the sun's forward peak belongs to thin cloud alone and dies with the depth of cloud
// between the eye and the sun, so a thick heart is grey, a thin rim burns and a scrap glows whole; the sky's own glare lies softly over what is thin.
// Nothing farther from the sun, under a low sun, by night or seen from above the clouds is touched (HighSunBeside is 0 there).
#ifndef BOAT_HIGH_SUN
#define BOAT_HIGH_SUN

static const float BesideFrom = 0.8660254, BesideWhole = 0.9659258, HighSunFrom = 0.36, HighSunWhole = 0.6;
static const float ForwardMost = 2.8, SkinLit = 0.35, HeartLit = 0.32, HeartFalls = 0.28, HeartLeast = 0.07, GlareOver = 0.8, GlareFalls = 0.35, GlareMost = 0.6;

float HighSunBeside(float mu, float3 sun)
{
    return SeaOfCloudSeen() ? 0.0 : _SunDisc * smoothstep(BesideFrom, BesideWhole, mu) * smoothstep(HighSunFrom, HighSunWhole, sun.y);
}

float HighSunLit(float od)
{
    return SkinLit * exp(-od) + HeartLit * exp(-HeartFalls * od) + HeartLeast;
}

float HighSunThrough(float left, float phase)
{
    float through = max(left, 1e-4);
    return min(phase, ForwardMost) * through * -log(through);
}

float3 HighSunGlare(float3 behind, float od)
{
    return min(behind, GlareMost) * (GlareOver * exp(-GlareFalls * od));
}

#endif
