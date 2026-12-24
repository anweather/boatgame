// The water of an island of pools (brief 419): warm and milky with lime, so that it gives back the light in turquoise, pale where it is a hand deep
// over white stone and a deeper blue where one would swim, a little ambered in the old basins; clear and smooth over its rim, stirred by a breath of
// wind, mirroring the sky.
#ifndef BOAT_POOL_WATER
#define BOAT_POOL_WATER

float3 PoolBody(float deep, float old)
{
    float3 shallow = float3(0.60, 0.76, 0.70), milk = float3(0.095, 0.60, 0.62), under = float3(0.012, 0.27, 0.42);
    float3 c = lerp(shallow, milk, 1.0 - exp(-deep * 3.6));
    c = lerp(c, under, 0.85 * (1.0 - exp(-max(deep - 0.45, 0.0) * 1.7)));
    return lerp(c, c * float3(1.5, 0.95, 0.55), saturate(old - 0.3) * 0.7);
}

float PoolLap(float2 p, float clock)
{
    return PoolNoise(float3(p * 0.9 + clock * 0.13, clock * 0.2)) * 0.6 + PoolNoise(float3(p * 2.7 - clock * 0.21, clock * 0.35)) * 0.3 + PoolNoise(float3(p * 7.0, clock * 0.6)) * 0.1;
}

float3 PoolFace(float2 p, float clock, float footprint)
{
    float seen = PoolSeen(0.7, footprint), here = PoolLap(p, clock), e = 0.06;
    return normalize(float3((here - PoolLap(p + float2(e, 0), clock)) / e * 0.022 * seen, 1.0, (here - PoolLap(p + float2(0, e), clock)) / e * 0.022 * seen));
}

#endif
