// The rain under a storm as one sails up to it (-cloud-fluff; read by RainWithin in SkyCommon.hlsl): a veil and not a box. It lands where the weather map says it rains and hangs forward from there, for the storm
// runs ahead of its own rain; darkest in the middle of the storm and thin at its sides, in strands some of which are gone before the sea, paler low down where it is spray. A low sun shines through its thin side.
#ifndef BOAT_STORM_RAIN
#define BOAT_STORM_RAIN

static const float RainLeads = 1100.0, RainStrandsWide = 5200.0, RainStrandsLong = 26000.0, RainThick = 0.00085, RainFootHigh = 1100.0, RainFootSoft = 500.0, RainSprayHigh = 260.0;
static const float RainMapFrom = 0.22, RainMapWhole = 0.72, RainStrandLeast = 0.22, RainSideLeast = 0.16;
static const float RainAirAway = 60000.0, RainSpray = 0.4, RainGlows = 0.2, RainGlowForward = 0.62, RainGlowMost = 2.5;
static const float3 RainSlate = float3(0.4, 0.44, 0.52);

struct StormRain
{
    float thick, middle, strand;
};

StormRain StormRainAt(float3 p, float4 above, float2 lands)
{
    StormRain r;
    r.middle = smoothstep(0.05, 0.6, RegionWide(lands).b);
    float falls = smoothstep(RainMapFrom, RainMapWhole, above.b);
    float2 with_ = lands + _CloudWind.xz + _CloudBy.xz;
    r.strand = smoothstep(0.32, 0.68, SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_.x / RainStrandsWide, p.y / RainStrandsLong, with_.y / RainStrandsWide), 0).r);
    float foot = RainFootHigh * saturate(1.15 - r.strand - r.middle * falls);
    r.thick = RainThick * falls * lerp(RainStrandLeast, 1.0, r.strand) * lerp(RainSideLeast, 1.0, r.middle) * smoothstep(foot - RainFootSoft, foot + RainFootSoft, p.y);
    return r;
}

float2 RainLandsAt(float3 p)
{
    return p.xz - _CloudWindDir * (RainLeads * saturate(p.y / _CloudBase));
}

float3 StormRainLight(StormRain r, float3 p, float t, float mu, float3 sun, float3 air)
{
    float low = 1.0 - smoothstep(0.08, 0.24, sun.y), thin = exp(-4.5 * r.middle * r.strand);
    float3 l = _AmbientBottom * RainSlate * lerp(1.25, 0.85, r.middle);
    l += SunAt(p.y, sun) * _CloudLight * (RainGlows * low * thin * min(0.12 + Phase(mu, RainGlowForward), RainGlowMost));
    float spray = RainSpray * exp(-max(p.y, 0.0) / RainSprayHigh);
    return lerp(l, air, saturate(1.0 - exp(-t / RainAirAway) * (1.0 - spray)));
}

#endif
