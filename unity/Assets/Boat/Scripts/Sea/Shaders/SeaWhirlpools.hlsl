// The whirlpools drawn on the sea (B162, WhirlpoolWaters.Drawn): for each of the nearest its middle, its turning, the foam's reach, its strength, the foam's turn and its dip; the surface dipped round the middle as the boats feel it (Whirlpool.Dip), and the foam drawn in along the water's spiral out to its reach, a churned ring round the throat and the throat dark, the warning a player learns to read before the pull. Included by Sea.shader after Bubbles.
#ifndef BOAT_SEA_WHIRLPOOLS
#define BOAT_SEA_WHIRLPOOLS

#define SEA_MOST_POOLS 4
#define POOL_CORE 28.0
#define POOL_PITCH 0.32
#define POOL_TWO_PI 6.28318531

float4 _SeaPools[SEA_MOST_POOLS];
float4 _SeaPoolsMore[SEA_MOST_POOLS];
float _SeaPoolCount;

float WhirlpoolDip(float2 xz, inout float3 normal)
{
    int count = min((int)_SeaPoolCount, SEA_MOST_POOLS);
    float dip = 0.0;
    float2 slope = 0.0;
    [loop] for (int i = 0; i < count; i++)
    {
        float2 off = xz - _SeaPools[i].xy;
        float q = dot(off, off) / (POOL_CORE * POOL_CORE);
        if (q > 25.0) continue;
        float here = -_SeaPoolsMore[i].z * exp(-q);
        dip += here;
        slope += here * -2.0 * off / (POOL_CORE * POOL_CORE);
    }
    if (count > 0) normal = normalize(normal - float3(slope.x, 0.0, slope.y));
    return dip;
}

float PoolLine(float along, float fw, float thick)
{
    float d = abs(frac(along / POOL_TWO_PI + 0.5) - 0.5) * POOL_TWO_PI;
    float line_ = 1.0 - smoothstep(0.0, thick + fw, d);
    return lerp(line_, 0.5 * thick / 3.14159265, saturate(fw - 0.6));
}

float WhirlpoolFoam(float2 xz, float nearer, float2 warp, float tear, out float throat)
{
    throat = 0.0;
    float spiralMost = 0.0, churnMost = 0.0;
    float2 turnedMost = xz;
    int count = min((int)_SeaPoolCount, SEA_MOST_POOLS);
    float2 dx = ddx(xz), dy = ddy(xz);
    [loop] for (int i = 0; i < count; i++)
    {
        float4 pool = _SeaPools[i], more = _SeaPoolsMore[i];
        float2 off = xz - pool.xy;
        float r = length(off);
        float reach = pool.w;
        if (r > reach * 1.1 || reach <= 0.0) continue;
        float turning = pool.z, strength = more.x, spin = more.y;
        float rs = max(r, 0.5);
        float theta = atan2(off.y, off.x);
        float psi = turning * theta - spin + log(rs) / POOL_PITCH;
        float2 grad = turning * float2(-off.y, off.x) / (rs * rs) + off / (rs * rs * POOL_PITCH);
        float g = abs(dot(grad, dx)) + abs(dot(grad, dy));
        float arms = PoolLine(4.0 * psi, 4.0 * g, 0.55);
        float streaks = PoolLine(13.0 * psi + 1.3, 13.0 * g, 0.4);
        float rim = 1.0 - smoothstep(0.55 * reach, reach, r);
        float inner = smoothstep(0.45 * POOL_CORE, 1.2 * POOL_CORE, r);
        float spiral = max(arms * 0.85, streaks * 0.45) * rim * inner * (0.45 + 0.55 * strength);
        float offTheRing = (r - 1.15 * POOL_CORE) / (0.45 * POOL_CORE), churn = exp(-offTheRing * offTheRing) * strength;
        if (max(spiral, churn) > max(spiralMost, churnMost))
        {
            float c = cos(spin * turning), s = sin(spin * turning);
            turnedMost = pool.xy + float2(off.x * c + off.y * s, off.y * c - off.x * s);
        }
        spiralMost = max(spiralMost, spiral);
        churnMost = max(churnMost, churn);
        throat = max(throat, strength * exp(-r * r / (POOL_CORE * POOL_CORE * 0.8)));
    }
    if (count <= 0) return 0.0;
    float holes = saturate(Bubbles(turnedMost + warp, dx, dy, nearer) + tear);
    float patches = smoothstep(0.2, 0.6, Lumps(turnedMost * 0.35, nearer));
    float laced = saturate((max(spiralMost * (0.55 + 0.45 * patches), churnMost) * 1.4 - holes * 0.5) * 1.8) * (1.0 - 0.25 * holes);
    return lerp(laced, max(spiralMost * patches, churnMost) * 0.8, smoothstep(0.0, 1.0, (nearer - 1.0) / 9.0));
}

#endif
