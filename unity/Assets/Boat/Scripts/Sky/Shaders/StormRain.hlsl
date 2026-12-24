// The rain under a storm as one sails up to it (-cloud-fluff; read by RainWithin in SkyCommon.hlsl): a veil and not a box. It lands where the weather map says it rains and hangs
// forward from there, for the storm
// runs ahead of its own rain; darkest in the middle of the storm and thin at its sides, in strands some of which are gone before the sea (a shower that breathes is narrower
// than a strand, so it is one), paler low down where it is spray. A low
// sun shines through its thin side. By night any rain is a shade darker than the night sky behind it and never black (RainByNight), for nothing but that sky lights it.
#ifndef BOAT_STORM_RAIN
#define BOAT_STORM_RAIN

static const float RainLeads = 1100.0, RainFrays = 1500.0, RainFraysWide = 11000.0, RainStrandsWide = 5200.0, RainStrandsLong = 26000.0, RainThick = 0.0017, RainFootHigh = 1100.0;
static const float RainFootSoft = 500.0, RainSprayHigh = 170.0;
static const float RainMapFrom = 0.22, RainMapWhole = 0.72, RainStrandLeast = 0.1, RainSideLeast = 0.05, RainMiddleWide = 0.12, RainSideGone = 0.98;
static const float RainAirAway = 90000.0, RainSpray = 0.3, RainGlows = 0.2, RainGlowForward = 0.62, RainGlowMost = 2.5;
static const float RainNightKept = 0.6;
static const float RainOneStrandTill = 1700.0, RainManyFrom = 1860.0, RainOneStrand = 0.85, RainOneThick = 1.6;
static float RainOne = 0.0;
static const float3 RainSlate = float3(0.4, 0.44, 0.52);

struct StormRain
{
    float thick, middle, strand;
};

float RainMiddle(float2 lands)
{
    float middle = -1.0;
    RainOne = 0.0;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float out_ = length(lands - _StormAfar[k].xy) / _StormAfar[k].z;
        if (out_ >= 1.3) continue;
        middle = 1.0 - smoothstep(RainMiddleWide, RainSideGone, out_);
        RainOne = 1.0 - smoothstep(RainOneStrandTill, RainManyFrom, _StormAfar[k].z);
    }
    [branch] if (middle < 0.0) middle = smoothstep(0.05, 0.6, RegionWide(lands).b);
    return middle;
}

StormRain StormRainAt(float3 p, float4 above, float2 lands)
{
    StormRain r;
    r.middle = RainMiddle(lands);
    float falls = smoothstep(RainMapFrom, RainMapWhole, above.b);
    float2 with_ = lands + _CloudWind.xz + _CloudBy.xz;
    r.strand = smoothstep(0.32, 0.68, SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_.x / RainStrandsWide, p.y / RainStrandsLong, with_.y / RainStrandsWide), 0).r);
    r.strand = max(r.strand, RainOneStrand * RainOne);
    float foot = RainFootHigh * saturate(1.15 - r.strand - r.middle * falls);
    float thick = RainThick * lerp(1.0, RainOneThick, RainOne) * falls;
    r.thick = thick * lerp(RainStrandLeast, 1.0, r.strand) * lerp(RainSideLeast, 1.0, r.middle) * smoothstep(foot - 2.0 * RainFootSoft, foot, p.y) + StormFootThick(p.y, r.middle) * falls;
    return r;
}

float2 RainLed(float3 p)
{
    return p.xz - _CloudWindDir * (RainLeads * saturate(p.y / _CloudBase));
}

float2 RainLandsAt(float3 p)
{
    float2 lands = RainLed(p);
    return lands + StrayOver(lands + _CloudWind.xz + _CloudBy.xz, RainFraysWide) * RainFrays;
}

float3 StormRainLight(StormRain r, float3 p, float t, float mu, float3 sun, float3 air)
{
    float low = 1.0 - smoothstep(0.08, 0.24, sun.y), thin = exp(-4.5 * r.middle * r.strand);
    float3 l = _AmbientBottom * RainSlate * lerp(1.25, 0.85, r.middle);
    l += SunAt(p.y, sun) * _CloudLight * (RainGlows * low * thin * min(0.12 + Phase(mu, RainGlowForward), RainGlowMost));
    [branch] if (_Afterglow.x > 0.0) l = lerp(l, AfarGlowBody * _Afterglow.z * lerp(1.1, 0.75, r.middle), _Afterglow.x);
    float spray = RainSpray * exp(-max(p.y, 0.0) / RainSprayHigh);
    l = lerp(l, StormFootLit(), StormFootPale(p.y));
    return lerp(l, air, saturate(1.0 - exp(-t / RainAirAway) * (1.0 - spray)));
}

float3 RainByNight(float3 own, float3 d, float3 sun, float3 air)
{
    float3 behind = SilverSky(d, sun, air + NightGlowAt(d));
    return lerp(own, max(own, behind * RainNightKept), saturate(_Night.x));
}

#endif
