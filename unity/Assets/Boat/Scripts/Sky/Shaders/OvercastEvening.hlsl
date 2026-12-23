// The end of a grey day (-cloud-fluff): under an overcast with the sun low the deck is one whole deck, slate and a little violet, its rolls just told, faintly rose from below toward where the sun goes down, and under its far edge the one long bar of light along the line is left as it is. Where the marched sheet was thin or torn the last sun burned through it as orange blots in a deck gone nearly black. SkyOver.hlsl asks it of every pixel over the line; an overcast by day, a fair evening and the night are not touched.
#ifndef BOAT_OVERCAST_EVENING
#define BOAT_OVERCAST_EVENING

static const float EveningFrom = 0.36, EveningWhole = 0.14, EveningGone = -0.16, EveningLeaves = -0.07, EveningGreyFrom = 0.25, EveningGreyWhole = 0.5, EveningThereFrom = 0.12, EveningThereWhole = 0.36;
static const float EveningBarTill = 0.012, EveningDeckFrom = 0.055, EveningDeckFar = 22000.0, EveningLit = 0.17, EveningGaps = 0.05, EveningOverhead = 0.75;
static const float EveningRoseFrom = 0.13, EveningRoseWhole = 0.02, EveningRoseLeaves = -0.03, EveningRoseGone = -0.1, EveningRoseLit = 0.4, EveningRoseFalls = 4.5;
static const float3 EveningSlate = float3(0.9, 0.93, 1.14), EveningRose = float3(1.0, 0.4, 0.42);

float4 OvercastAtEvening(float4 clouds, float3 d, float3 sun)
{
    float low = smoothstep(EveningFrom, EveningWhole, sun.y) * smoothstep(EveningGone, EveningLeaves, sun.y) * smoothstep(EveningGreyFrom, EveningGreyWhole, _SkyHere.z);
    if (_CloudFluff <= 0.0 || _SunDisc < 0.5 || low <= 0.0 || d.y <= EveningBarTill || SeaOfCloudSeen()) return clouds;
    float level = max(length(d.xz), 1e-3), away = min((_CloudBase - _WorldSpaceCameraPos.y) * level / d.y, EveningDeckFar);
    float there = smoothstep(EveningThereFrom, EveningThereWhole, RegionAt(_WorldSpaceCameraPos.xz + d.xz / level * away, RoundMip).a);
    float whole = saturate(_CloudFluff) * low * there * smoothstep(EveningBarTill, EveningDeckFrom, d.y);
    float bright = dot(_HorizonColor, Luminance709), lit = bright * EveningLit, form = dot(clouds.rgb, Luminance709);
    float setting = smoothstep(EveningRoseFrom, EveningRoseWhole, sun.y) * smoothstep(EveningRoseGone, EveningRoseLeaves, sun.y), toward = GlowToward(d, sun);
    float3 deck = EveningSlate * lit * lerp(1.1, EveningOverhead, saturate(d.y * 1.4)) + EveningRose * (bright * EveningRoseLit * setting * toward * toward * toward * exp(-EveningRoseFalls * d.y));
    deck *= 0.74 + 0.52 * form / (form + lit * 0.6);
    float gaps = clouds.a * EveningGaps;
    return lerp(clouds, float4(deck * (1.0 - gaps), gaps), whole);
}

#endif
