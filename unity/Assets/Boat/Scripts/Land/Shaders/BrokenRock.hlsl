// Broken rock painted (#1660), the Evening Door's basalt (BrokenRockAt, for whatever draws DoorRock's shells) and any island's cliffs in their own
// colours (BrokenRockOf, BrokenCliff.shader): old tawny stone with its beds' tones, dark runs of weather down from the lip, lichen and moss on what
// faces up and turf on the ledges, sea birds' white under the roofs, a black wet band at the water, fresh pale scars and stones among them, every
// column a tone of its own. Asks a place in the island's own metres, the way the face looks, its look as DoorRock.Look gives it (fresh, tone, soft
// bed, heap or column), how open it lies and how wide a pixel is there.
#ifndef BOAT_BROKEN_ROCK
#define BOAT_BROKEN_ROCK

struct BrokenRock
{
    half3 colour;
    float3 bump;
    half wet;
};

float RockHash(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.x + p.y) * p.z);
}

float RockNoise(float3 p)
{
    float3 i = floor(p), f = p - i;
    f = f * f * (3.0 - 2.0 * f);
    float3 here = frac(i * float3(0.1031, 0.1030, 0.0973)), next = frac((i + 1.0) * float3(0.1031, 0.1030, 0.0973));
    float4 east = float4(here.x, next.x, here.x, next.x), north = float4(here.y, here.y, next.y, next.y), both = east + north, level = 2.0 * east * north + 33.33 * both;
    float4 under = level + here.z * (here.z + 33.33), over = level + next.z * (next.z + 33.33);
    float4 low = frac((both + 2.0 * under) * (here.z + under)), high = frac((both + 2.0 * over) * (next.z + over));
    float4 at = lerp(low, high, f.z);
    float2 y = lerp(at.xz, at.yw, f.x);
    return lerp(y.x, y.y, f.y) * 2.0 - 1.0;
}

float RockSeen(float across, float footprint)
{
    return saturate(across / max(footprint, 1e-4) * 0.6 - 0.6);
}

float RockNoiseSeen(float3 p, float across, float footprint)
{
    float seen = RockSeen(across, footprint), much = 0.0;
    [branch] if (seen > 0.0) much = RockNoise(p) * seen;
    return much;
}

float RockGrain(float3 p, float footprint)
{
    return 0.5 * RockNoiseSeen(p / 0.9, 0.9, footprint) + 0.3 * RockNoiseSeen(p / 0.31 + 7.0, 0.31, footprint) + 0.2 * RockNoiseSeen(p / 0.09 + 3.0, 0.09, footprint);
}

float RockFine(float3 p, float footprint)
{
    return 0.55 * RockNoiseSeen(p / 0.027 + 11.0, 0.027, footprint) + 0.45 * RockNoiseSeen(p / 0.009 + 5.0, 0.009, footprint);
}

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

float RockJoints(float3 p, float footprint)
{
    float seen = RockSeen(3.5, footprint);
    if (seen <= 0.0) return 0.0;
    float3 leant = p + 2.2 * float3(RockNoise(p / 13.0), RockNoise(p / 17.0 + 5.0), RockNoise(p / 13.0 + 9.0));
    float wide = 0.02 + footprint * 0.09;
    float upright = 1.0 - saturate(abs(RockNoise(leant / float3(6.5, 21.0, 6.5) + 3.0)) / wide);
    float level = 1.0 - saturate(abs(RockNoise(leant / float3(26.0, 4.6, 26.0) + 13.0)) / wide);
    return max(upright, level) * seen * saturate(0.55 + 1.3 * RockNoise(p / 15.0 + 31.0));
}

float RockCracks(float3 p, float footprint)
{
    float seen = RockSeen(0.6, footprint);
    if (seen <= 0.0) return 0.0;
    float3 leant = p + 0.5 * float3(RockNoise(p / 2.9), RockNoise(p / 2.3 + 5.0), RockNoise(p / 2.9 + 9.0));
    float wide = 0.035 + footprint * 0.5;
    float a = abs(RockNoise(leant / float3(1.7, 3.4, 1.7))), b = abs(RockNoise(leant / float3(3.1, 0.9, 3.1) + 21.0));
    return max(1.0 - saturate(a / wide), 0.7 * (1.0 - saturate(b / wide))) * seen * saturate(0.4 + 1.6 * RockNoise(p / 5.0 + 3.0));
}

struct BrokenStone
{
    half3 old, dark, pale, rust, turfDeep, turfPale;
};

BrokenRock BrokenRockOf(BrokenStone stone, float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenRock r;
    float slivers = 0.55 * smoothstep(0.18, 0.6, footprint), fresh = look.x, tone = lerp(look.y, 0.5, slivers), soft = look.z;
    bool heap = look.w > 0.75, column = look.w > 0.25 && !heap;
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = RockGrain(p, footprint), up = 1.0 - saturate(abs(n.y));
    half3 old = stone.old, dark = stone.dark, pale = stone.pale, rust = stone.rust;
    half3 turf = lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + patch)) * (1.0 + 0.5 * grain);

    half3 c = lerp(old, rust, soft * saturate(0.5 + 0.4 * broad)) * (column ? 0.55 + 0.75 * tone : 0.9 + 0.18 * tone);
    float beds = RockNoise(float3(p.x / 120.0, (p.y + 0.06 * p.x) / 4.2, p.z / 120.0));
    c *= 1.0 + 0.3 * broad + 0.2 * patch + 0.2 * beds;
    if (heap)
    {
        float2 big = RockStones(p.xz / 1.7 + 0.35 * patch), small = RockStones(p.xz / 0.6 + 9.0);
        float lying = saturate(n.y * 2.2 - 0.9), seenBig = RockSeen(1.7, footprint) * lying, seenSmall = RockSeen(0.6, footprint) * lying;
        c = lerp(old, pale, 0.12 + 0.3 * big.y * seenBig) * (0.6 + 0.28 * tone + 0.25 * patch) * lerp(1.0, 0.68 + 0.36 * smoothstep(0.0, 0.5, big.x), seenBig);
        c *= lerp(1.0, (0.7 + 0.5 * small.y) * (0.7 + 0.36 * smoothstep(0.0, 0.35, small.x)), 0.7 * seenSmall);
        c = lerp(c, half3(0.085, 0.066, 0.043) * (1.0 + 0.5 * grain + 0.3 * patch), (1.0 - fresh) * 0.62 * saturate(0.75 + 0.5 * broad - 0.45 * big.x * seenBig) * smoothstep(3.0, 7.0, p.y));
    }

    float runs = RockNoise(float3(p.x / 2.3, p.y / 46.0, p.z / 2.3)) + 0.6 * RockNoiseSeen(float3(p.x / 0.8, p.y / 19.0, p.z / 0.8) + 8.0, 0.8, footprint);
    float dirty = saturate(0.3 + 1.05 * runs + 0.5 * broad) * saturate(1.15 - abs(n.y)) * (heap ? 0.0 : 1.0);
    c = lerp(c, dark, 0.8 * dirty * (1.0 - fresh));
    half3 clean = pale * (heap ? 0.74 + 0.15 * tone + 0.1 * patch : 0.9 + 0.3 * tone + 0.12 * patch);
    clean = lerp(clean, dot(clean, 0.333) * half3(1.03, 1.0, 0.95), 0.35);
    float dust = fresh * smoothstep(0.35, 0.75, n.y + 0.12 * grain) * (heap ? 0.35 : 0.8);
    clean = lerp(clean, dot(pale, 0.333) * half3(1.42, 1.37, 1.27), dust);
    c = lerp(c, clean, fresh * (soft > 0.5 && !heap ? 0.7 : 0.94));
    float close = RockSeen(0.09, footprint), fine = 0.0;
    [branch] if (footprint < 0.027) fine = RockFine(p, footprint);
    c *= 1.0 + 0.42 * grain + 0.3 * fine;

    float above = p.y;
    float shaded = saturate(0.5 + 0.5 * dot(n, float3(0.36, 0.12, 0.92)));
    float damp = saturate(0.55 * shaded + 0.5 * (1.0 - lies) + 0.35 * smoothstep(30.0, 6.0, above));
    float dry = saturate(1.1 * lies * (0.55 + 0.5 * n.y) + 0.35 * (1.0 - shaded));
    float lichen = (0.45 + dry)
        * smoothstep(0.22, 0.74, RockNoise(p / 0.37 + 40.0) * 0.28 + 0.24 * RockNoiseSeen(p / 0.13 + 47.0, 0.13, footprint) + 0.7 * RockNoise(p / 4.3 + 11.0) + 0.5 * grain)
        * (1.0 - fresh) * smoothstep(5.0, 11.0, above);
    c = lerp(c, half3(0.34, 0.33, 0.25) * (0.9 + 0.3 * grain), 0.42 * lerp(0.4 * saturate(0.55 + 0.6 * broad), lichen, RockSeen(0.7, footprint)) * (heap ? 0.5 : 1.0) * (1.0 - fresh));
    float moss = saturate((0.6 + 0.9 * damp) * saturate((n.y - 0.02) * 1.6 + 0.75 * broad + 0.4 * patch + 0.4 * grain - 0.2)) * (1.0 - fresh) * smoothstep(5.0, 14.0, above);
    c = lerp(c, half3(0.105, 0.115, 0.045) * (1.0 + 0.5 * grain), (heap ? 0.45 : 0.62) * moss);
    float grass = smoothstep(0.52, 0.74, n.y + 0.22 * patch + 0.14 * grain + (heap ? 0.02 + 0.3 * broad : 0.06 * damp)) * smoothstep(heap ? 2.8 : 4.5, heap ? 5.5 : 9.0, above) * (1.0 - 0.95 * fresh);
    c = lerp(c, turf, grass);

    float colony = saturate(RockNoise(p / float3(31.0, 19.0, 31.0) + 60.0) * 2.6 - 0.95) * smoothstep(14.0, 24.0, above) * smoothstep(190.0, 120.0, above) * (heap ? 0.0 : 1.0);
    float drips = smoothstep(0.15, 0.6, RockNoise(float3(p.x / 1.5, p.y / 13.0, p.z / 1.5) + 30.0) + 0.5 * RockNoiseSeen(float3(p.x / 0.4, p.y / 7.0, p.z / 0.4), 0.4, footprint));
    float perched = smoothstep(0.55, 0.8, n.y) * saturate(0.4 + patch);
    c = lerp(c, half3(0.62, 0.6, 0.53), 0.6 * colony * lerp(1.0, 0.45, lies) * max(drips * saturate(up * 1.4), perched) * (1.0 - 0.6 * grass));

    float cracks = heap ? 0.0 : RockCracks(p, footprint) * (column ? 0.2 : 0.34 - 0.16 * fresh) * (1.0 - grass);
    float joints = heap || column ? 0.0 : RockJoints(p, footprint) * (1.0 - grass);
    c *= (1.0 - 0.6 * cracks) * (1.0 - 0.2 * joints);
    c *= lerp(0.62, 1.04, lies);

    float band = 1.9 + 0.7 * patch + 0.5 * RockNoise(p / 1.1);
    r.wet = 1.0 - smoothstep(band - 0.5, band + 0.35, above);
    c = lerp(c, half3(0.013, 0.013, 0.012) * (1.0 + 0.6 * grain), 0.95 * r.wet);
    float weed = 1.0 - smoothstep(0.1, 0.8, above + 0.4 * patch);
    c = lerp(c, half3(0.02, 0.026, 0.008), 0.8 * weed);
    r.colour = c;

    float e = max(0.05, footprint * 0.7);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * ((heap ? 0.35 : 0.13) * lerp(1.0, 0.3, close));
    [branch] if (footprint < 0.027)
        r.bump += (float3(RockFine(p + float3(0.007, 0, 0), footprint), RockFine(p + float3(0, 0.007, 0), footprint), RockFine(p + float3(0, 0, 0.007), footprint)) - fine) * 0.5;
    return r;
}

#ifdef _ROCK_COLUMNS
#include "RockColumns.hlsl"
#endif
#ifdef _ROCK_GORGE
#include "GorgeRock.hlsl"
#endif

BrokenRock BrokenRockAt(float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenStone door;
    door.old = half3(0.215, 0.18, 0.14);
    door.dark = half3(0.07, 0.061, 0.052);
    door.pale = half3(0.4, 0.352, 0.285);
    door.rust = half3(0.235, 0.125, 0.075);
    door.turfDeep = half3(0.07, 0.105, 0.03);
    door.turfPale = half3(0.13, 0.135, 0.045);
#ifdef _ROCK_COLUMNS
    return StandingRockOf(door, p, p, n, look, lies, footprint);
#else
    return BrokenRockOf(door, p, n, look, lies, footprint);
#endif
}

#endif
