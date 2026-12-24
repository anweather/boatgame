// One ray of the clouds' picture (CloudPass.shader's two traces, #1647): the clouds, the rain before them and the storms far off behind. The pass that
// marches the clouds and the rain several places at once defines CLOUDS_TOGETHER; the other marches them a step at a time. TracedAt is the whole of a ray, for a pass that draws or, with CLOUDS_COMPUTED, a compute job.
#ifndef BOAT_TRACED_CLOUDS
#define BOAT_TRACED_CLOUDS

#ifdef CLOUDS_TOGETHER
#include "CloudsTogether.hlsl"
#define MARCHED CloudsTogether
#define RAINED RainTogether
float _CloudStartsEven;
#else
#define MARCHED Clouds
#define RAINED Rain
#endif

struct Traced
{
    float4 clouds : SV_Target0;
    float2 rays : SV_Target1;
};

static const float CloudsUnderTheHorizon = 0.02, CloudsLeftLeast = 0.004;

float EvenlyScattered(float2 block)
{
    uint2 at = (uint2)block, four = at >> 1u;
    uint turned = (uint)(Scattered(four) * 65536.0), slot = ((at.x & 1u) + 2u * (at.y & 1u)) ^ (turned & 3u);
    slot = (turned & 4u) != 0u && slot != 0u ? 4u - slot : slot;
    return (slot + Scattered(block + 8192.0)) * 0.25;
}

Traced TracedAt(float2 uv)
{
    Traced o;
    Silver = _MoonSilver;
    float2 whole;
    float jitter;
    float3 d = TracedRay(uv, whole, jitter);
#ifdef CLOUDS_TOGETHER
    float turns = _CloudSparse.z * _CloudSparse.z, visit = floor(_CloudFrame / turns);
    jitter = _CloudStartsEven > 0.0 ? frac(EvenlyScattered(floor(uv * TracedSize())) + visit * JitterStep + (_CloudFrame - visit * turns) / turns) : jitter;
#endif
    o.clouds = float4(0.0, 0.0, 0.0, 1.0);
    o.rays = float2(1.0, CloudSeenNowhere * 0.001);
    bool below = UnderTheHorizon(d + float3(0.0, CloudsUnderTheHorizon, 0.0));
#ifdef SKY_MOUNTAIN
    if (below && !CloudsSeenBeneath()) return o;
#else
    if (below && !SeaOfCloudSeen()) return o;
#endif
    float3 sun = normalize(_SunDirection);
    DeckOnRay over;
    float3 air = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
    float4 clouds = MARCHED(d, sun, whole + 0.5, jitter, air, over.deck, over.breaks);
    [branch] if (!below && (clouds.a > CloudsLeftLeast || !SeaOfCloudSeen()))
    {
        float4 rain = RAINED(d, jitter, air);
#ifdef SKY_MOUNTAIN
        float4 belts = MountainRain(d, jitter, 1.0e9, air);
        rain = float4(belts.rgb + belts.a * rain.rgb, belts.a * rain.a);
#endif
        clouds = SeaOfCloudSeen() ? float4(clouds.rgb + clouds.a * rain.rgb, rain.a * clouds.a) : float4(rain.rgb + rain.a * clouds.rgb, rain.a * clouds.a);
        clouds = BeforeStormsAfar(clouds, d, sun, air, over.deck);
    }
    o.clouds = clouds;
    o.rays = float2(1.0, CloudSeenAt * 0.001);
    return o;
}

#ifndef CLOUDS_COMPUTED
Traced Trace(Varyings i)
{
    return TracedAt(i.uv);
}
#endif

#endif
