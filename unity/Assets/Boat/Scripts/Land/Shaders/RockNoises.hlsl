// What the broken rock's colours are made from (BrokenRock.hlsl): noise in the rock's own metres, its grain by how fine a dot
// shows it, a heap's stones, cracks, and how high the sea keeps it wet. What a dot cannot show, or would be multiplied by
// nothing, is not worked out (brief 683): the same picture for fewer sums.
#ifndef BOAT_ROCK_NOISES
#define BOAT_ROCK_NOISES

float RockHash(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.x + p.y) * p.z);
}

float RockNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float3 a = frac(i * float3(0.1031, 0.1030, 0.0973)), b = frac((i + 1.0) * float3(0.1031, 0.1030, 0.0973));
    float4 across = float4(a.x, b.x, a.x, b.x), along = float4(a.y, a.y, b.y, b.y), both = across + along, level = 2.0 * across * along + 33.33 * both;
    float2 up = float2(a.z, b.z) * (float2(a.z, b.z) + 33.33);
    float4 low = level + up.x, high = level + up.y;
    low = frac((both + 2.0 * low) * (a.z + low));
    high = frac((both + 2.0 * high) * (b.z + high));
    float4 at = lerp(low, high, f.z);
    float2 y = lerp(at.xz, at.yw, f.x);
    return lerp(y.x, y.y, f.y) * 2.0 - 1.0;
}

float RockSeen(float across, float footprint)
{
    return saturate(across / max(footprint, 1e-4) * 0.6 - 0.6);
}

float RockGrain(float3 p, float footprint)
{
    float broad = 0.0, middle = 0.0, fine = 0.0;
    [branch] if (footprint < 0.9) broad = 0.5 * RockNoise(p / 0.9) * RockSeen(0.9, footprint);
    [branch] if (footprint < 0.31) middle = 0.3 * RockNoise(p / 0.31 + 7.0) * RockSeen(0.31, footprint);
    [branch] if (footprint < 0.09) fine = 0.2 * RockNoise(p / 0.09 + 3.0) * RockSeen(0.09, footprint);
    return broad + middle + fine;
}

float RockFine(float3 p, float footprint)
{
    #ifdef _ROCK_CALM
    float3 q = float3(0.36 * p.x + 0.48 * p.y - 0.8 * p.z, -0.8 * p.x + 0.6 * p.y, 0.48 * p.x + 0.64 * p.y + 0.6 * p.z);
    return 0.6 * RockNoise(q / 0.031 + 11.0) * RockSeen(0.031, 2.0 * footprint) + 0.4 * RockNoise(q.yzx / 0.013 + 5.0) * RockSeen(0.013, 2.0 * footprint);
    #else
    return 0.55 * RockNoise(p / 0.027 + 11.0) * RockSeen(0.027, footprint) + 0.45 * RockNoise(p / 0.009 + 5.0) * RockSeen(0.009, footprint);
    #endif
}

#ifdef _ROCK_CALM
static const float RockFineBump = 0.6;
#else
static const float RockFineBump = 1.1;
#endif

float2 RockStones(float2 q)
{
    float2 base = floor(q);
    float best = 9.0, second = 9.0, own = 0.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 g = base + float2(i, j);
            float2 at = g + 0.1 + 0.8 * float2(RockHash(g.xyy + 3.1), RockHash(g.yxx + 17.7));
            float d = length(q - at);
            if (d < best)
            {
                second = best;
                best = d;
                own = RockHash(g.xyx + 5.3);
            }
            else second = min(second, d);
        }
    return float2(second - best, own);
}

float RockCracks(float3 p, float footprint)
{
    float3 leant = p + 0.5 * float3(RockNoise(p / 2.9), RockNoise(p / 2.3 + 5.0), RockNoise(p / 2.9 + 9.0));
    float wide = 0.035 + footprint * 0.5;
    float a = abs(RockNoise(leant / float3(1.7, 3.4, 1.7))), b = abs(RockNoise(leant / float3(3.1, 0.9, 3.1) + 21.0));
    float open = max(1.0 - saturate(a / wide), 0.7 * (1.0 - saturate(b / wide))) * RockSeen(0.6, footprint);
    [branch] if (open > 0.0) open *= saturate(0.4 + 1.6 * RockNoise(p / 5.0 + 3.0));
    return open;
}

static const float WetNoHigher = 3.5;

float RockWetAt(float3 p, float patch, float lee, float lowered)
{
    [branch] if (p.y >= WetNoHigher) return 0.0;
    float band = 1.9 + 0.7 * patch + 0.5 * RockNoise(p / 1.1);
    [branch] if (lee > 0.0) band = lerp(band, 0.08 + 0.12 * patch + 0.2 * RockNoise(p / 0.4), lee);
    band -= lowered;
    return 1.0 - smoothstep(band - lerp(0.5, 0.12, lee), band + lerp(0.35, 0.22, lee), p.y);
}

#endif
