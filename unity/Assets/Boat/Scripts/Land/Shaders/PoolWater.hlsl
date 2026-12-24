// The water of an island of pools (brief 419): warm and milky with lime, so that it gives back the light in turquoise, pale where it is a hand deep
// over white stone and a deeper blue where one would swim, a little ambered in the old basins, milky in clouds, with nets of light on the floor where it is shallow (PoolAt);
// in torn sheets over its rim and down its wall (PoolVeil: how much of it runs here, how white), stirred by a breath of
// wind, mirroring the sky.
#ifndef BOAT_POOL_WATER
#define BOAT_POOL_WATER

static const float VeilFrom = 0.42;
static const float3 VeilTint = float3(0.93, 0.97, 0.97), VeilDeep = float3(0.52, 0.8, 0.85);

float3 PoolBody(float deep, float old)
{
    float3 shallow = float3(0.60, 0.76, 0.70), milk = float3(0.095, 0.60, 0.62), under = float3(0.008, 0.21, 0.42);
    float3 c = lerp(shallow, milk, 1.0 - exp(-deep * 3.6));
    c = lerp(c, under, 0.85 * (1.0 - exp(-max(deep - 0.45, 0.0) * 1.7)));
    return lerp(c, c * float3(1.5, 0.95, 0.55), saturate(old - 0.3) * 0.7);
}

float PoolNet(float2 p, float deep, float clock, float footprint)
{
    float seen = PoolSeen(0.35, footprint) * exp(-deep * 1.5);
    [branch] if (seen < 0.01) return 0.0;
    float2 q = p * 1.5 + 0.35 * float2(PoolNoise(float3(p * 0.7, clock * 0.23)), PoolNoise(float3(p * 0.7 + 9.0, clock * 0.23)));
    float a = 1.0 - abs(PoolNoise(float3(q, clock * 0.31))), b = 1.0 - abs(PoolNoise(float3(q * 1.7 + 4.0, clock * 0.37)));
    return seen * smoothstep(0.78, 0.99, 0.5 * (a + b));
}

float3 PoolAt(float2 p, float deep, float old, float clock, float footprint)
{
    float milk = 0.5 + 0.5 * PoolNoise(float3(p * 0.23 + clock * 0.01, 7.0)) + 0.3 * PoolNoise(float3(p * 0.8 - clock * 0.02, 11.0));
    float3 c = PoolBody(deep * lerp(1.15, 0.75, saturate(milk)), old);
    return lerp(c, float3(0.5, 0.79, 0.77), 0.3 * smoothstep(0.55, 1.1, milk)) * (1.0 + 0.55 * PoolNet(p, deep, clock, footprint));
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

float2 PoolVeil(float across, float fallen, float clock, float footprint)
{
    float down = fallen - clock * 1.7 / (1.0 + 0.2 * fallen), sway = across + 0.07 * PoolNoise(float3(across * 0.9, down * 0.4, 3.0));
    float broad = PoolNoise(float3(sway * 0.9, fallen * 0.05, 1.0)), strands = PoolNoise(float3(sway * 4.6, down * 0.11, 5.0));
    float fine = PoolSeen(0.07, footprint) * PoolNoise(float3(sway * 15.0, down * 0.34, 9.0)), near = PoolSeen(0.25, footprint);
    float runs = 0.36 + 0.4 * broad + near * (0.55 * strands + 0.38 * fine) + 0.3 * smoothstep(0.7, 0.1, fallen);
    float beads = near * PoolNoise(float3(sway * 7.0, down * 2.1, 2.0));
    return float2(runs - 0.05 * min(fallen, 4.0), saturate(0.55 + 0.35 * strands * near + 0.45 * fine + 0.2 * beads));
}

#endif
