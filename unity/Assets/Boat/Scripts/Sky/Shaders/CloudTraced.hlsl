// One dot of the clouds' traced picture: where it looks, the clouds and the rain on its way, a low sun's rays there. CloudPass.shader draws the dots and Resources/Sky/CloudTrace.compute
// computes them (CloudsComputed.cs says which, #1647); both ask here, so the two pictures are one.
#ifndef BOAT_CLOUD_TRACED
#define BOAT_CLOUD_TRACED

float _CloudFrame;
float4 _CloudTexel;
float4 _CloudSparse;

static const float JitterStep = 0.618034, CloudsUnderTheHorizon = 0.02, LineCloudsUnder = 1.0, CloudsLeftLeast = 0.004, MistNear = 250.0, MistFar = 500.0, MistThick = 0.2, MistThin = 0.8;

float2 TracedSize() { return ceil(_CloudTexel.zw / _CloudSparse.z); }

float Scattered(float2 at)
{
    uint s = (uint)at.x + (uint)at.y * 65536u;
    s = s * 747796405u + 2891336453u;
    uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u;
    return ((w >> 22u) ^ w) * (1.0 / 4294967296.0);
}

static const float4 BrightestKept = float4(1000.0, 1000.0, 1000.0, 1.0);

float4 Sound(float4 c)
{
    return any((asuint(c) & 0x7f800000u) == 0x7f800000u) ? float4(0.0, 0.0, 0.0, 1.0) : clamp(c, 0.0, BrightestKept);
}

float3 TracedRay(float2 block, out float2 whole, out float jitter)
{
    whole = block * _CloudSparse.z + _CloudSparse.xy;
    jitter = frac(Scattered(whole) + floor(_CloudFrame / (_CloudSparse.z * _CloudSparse.z)) * JitterStep);
    SkyPixelSpread = 2.0 * _CloudViewTan.y * _CloudTexel.y;
    return ViewDirection((whole + 0.5) * _CloudTexel.xy);
}

float SeenThroughMist(float seenAt, float through)
{
    float mist = seenAt < MistFar ? smoothstep(MistThick, MistThin, through) * (1.0 - smoothstep(MistNear, MistFar, seenAt)) : 0.0;
    return min(seenAt / max(1.0 - mist, 1e-6), CloudSeenNowhere);
}

float4 CloudsTraced(float2 block, out float seen)
{
    Silver = _MoonSilver;
    float2 whole;
    float jitter;
    float3 d = TracedRay(block, whole, jitter);
    seen = CloudSeenNowhere * 0.001;
    bool below = UnderTheHorizon(d + float3(0.0, CloudsUnderTheHorizon, 0.0));
#ifdef SKY_MOUNTAIN
    if (below && !CloudsSeenBeneath()) return float4(0.0, 0.0, 0.0, 1.0);
#else
    if (below && !SeaOfCloudSeen()) return float4(0.0, 0.0, 0.0, 1.0);
    float underTheLine = -SeaDip() - d.y;
    [branch] if (underTheLine > 0.0 && !SeaOfCloudSeen())
    {
        if (underTheLine > SkyPixelSpread * (LineCloudsUnder * _CloudSparse.z + 1.0)) return float4(0.0, 0.0, 0.0, 1.0);
        d.y = SkyPixelSpread * 0.5 - SeaDip();
    }
#endif
    float3 sun = normalize(_SunDirection);
    DeckOnRay over;
    float3 air = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
    float4 clouds = Clouds(d, sun, whole + 0.5, jitter, air, over.deck, over.breaks);
    [branch] if (!below && (clouds.a > CloudsLeftLeast || !SeaOfCloudSeen()))
    {
        float4 rain = Rain(d, jitter, air);
#ifdef SKY_MOUNTAIN
        float4 belts = MountainRain(d, jitter, 1.0e9, air);
        rain = float4(belts.rgb + belts.a * rain.rgb, belts.a * rain.a);
#endif
        clouds = SeaOfCloudSeen() ? float4(clouds.rgb + clouds.a * rain.rgb, rain.a * clouds.a) : float4(rain.rgb + rain.a * clouds.rgb, rain.a * clouds.a);
        clouds = BeforeStormsAfar(clouds, d, sun, air, over.deck);
    }
    seen = SeenThroughMist(CloudSeenAt, clouds.a) * 0.001;
    return Sound(clouds);
}

float LowSunRaysTraced(float2 block)
{
    float2 whole;
    float jitter;
    float3 d = TracedRay(block, whole, jitter), sun = normalize(_SunDirection);
    if (!RaysSeen(d, sun)) return 1.0;
    DeckOnRay over;
    float3 air = UnderDeck(d, Atmosphere(d, sun), sun, true, over);
    return RaysShade(d, sun, jitter, air, over.shut);
}

#endif
