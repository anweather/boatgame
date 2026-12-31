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
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 low = float4(RockHash(i), RockHash(i + float3(1, 0, 0)), RockHash(i + float3(0, 1, 0)), RockHash(i + float3(1, 1, 0)));
    float4 high = float4(RockHash(i + float3(0, 0, 1)), RockHash(i + float3(1, 0, 1)), RockHash(i + float3(0, 1, 1)), RockHash(i + float3(1, 1, 1)));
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
    return 0.5 * RockNoise(p / 0.9) * RockSeen(0.9, footprint) + 0.3 * RockNoise(p / 0.31 + 7.0) * RockSeen(0.31, footprint) + 0.2 * RockNoise(p / 0.09 + 3.0) * RockSeen(0.09, footprint);
}

float RockFine(float3 p, float footprint)
{
    #ifdef _ROCK_KNOT
    float3 q = float3(0.36 * p.x + 0.48 * p.y - 0.8 * p.z, -0.8 * p.x + 0.6 * p.y, 0.48 * p.x + 0.64 * p.y + 0.6 * p.z);
    return 0.6 * RockNoise(q / 0.031 + 11.0) * RockSeen(0.031, 2.0 * footprint) + 0.4 * RockNoise(q.yzx / 0.013 + 5.0) * RockSeen(0.013, 2.0 * footprint);
    #else
    return 0.55 * RockNoise(p / 0.027 + 11.0) * RockSeen(0.027, footprint) + 0.45 * RockNoise(p / 0.009 + 5.0) * RockSeen(0.009, footprint);
    #endif
}

#ifdef _ROCK_KNOT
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
    return max(1.0 - saturate(a / wide), 0.7 * (1.0 - saturate(b / wide))) * RockSeen(0.6, footprint) * saturate(0.4 + 1.6 * RockNoise(p / 5.0 + 3.0));
}

#include "RockMiddle.hlsl"

struct RockGreat
{
    float joint, own, under, lip;
};

static const float3 GreatBlock = float3(13.0, 5.6, 11.0);
static const float GreatFrom = 0.05;

RockGreat RockGreatAt(float3 p, float3 n, float2 bends, float footprint)
{
    RockGreat g;
    float3 q = float3(0.8 * p.x + 0.6 * p.z, p.y + 0.05 * p.x - 0.035 * p.z, 0.8 * p.z - 0.6 * p.x) + float3(1.5 * bends.y, 1.7 * bends.x + 0.5 * bends.y, -1.3 * bends.y);
    float3 at = q / GreatBlock, low, high, cell, facing = float3(0.8 * n.x + 0.6 * n.z, n.y, 0.8 * n.z - 0.6 * n.x), lying = sqrt(max(1.0 - facing * facing, 0.0));
    cell.y = MiddleCut(at.y, 41.0, low.y, high.y);
    float pair = floor(0.5 * cell.y);
    cell.x = MiddleCut(at.x + 0.31 * pair, pair + 43.0, low.x, high.x);
    cell.z = MiddleCut(at.z + 0.57 * pair, pair + 47.0, low.z, high.z);
    float3 off = min(low, high) * GreatBlock / max(lying, 0.15) + 30.0 * step(lying, 0.35);
    float wide = 0.06 + 0.2 * RockHash(cell + 3.0), soft = max(0.05, 0.8 * footprint), seen = RockSeen(5.6, footprint);
    float beds = 1.0 - smoothstep(wide, wide + soft, off.y), parted = 1.0 - smoothstep(0.7 * wide, 0.7 * wide + soft, min(off.x, off.z));
    g.joint = max(beds, 0.8 * parted * step(0.5, RockHash(cell.zyx + 11.0))) * saturate((wide + 0.5 * soft) / max(footprint, 0.05)) * seen;
    g.own = (RockHash(cell + 19.0) - 0.5) * seen;
    g.under = smoothstep(1.3, 0.0, high.y * GreatBlock.y) * step(0.45, RockHash(float3(cell.y, pair, 23.0))) * seen;
    g.lip = smoothstep(0.7, 0.0, low.y * GreatBlock.y) * seen;
    return g;
}

#ifdef _CLIFF_FEET
static float FeetBlockHere = 0.0;
#endif

struct BrokenStone
{
    half3 old, dark, pale, rust, turfDeep, turfPale;
    float lee;
};

#ifdef DARK_PLACES
static float RockGrows = 1.0;
#else
#define RockGrows 1.0
#endif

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
    float stony = 1.0;
    if (heap)
    {
        float2 big = RockStones(p.xz / 1.7 + 0.35 * patch), small = RockStones(p.xz / 0.6 + 9.0);
        float lying = saturate(n.y * 2.2 - 0.9), seenBig = RockSeen(1.7, footprint) * lying, seenSmall = RockSeen(0.6, footprint) * lying;
        stony = lerp(1.0, (0.74 + 0.3 * smoothstep(0.0, 0.4, big.x)) * (0.82 + 0.3 * big.y), seenBig)
            * lerp(1.0, (0.5 + 0.55 * smoothstep(0.0, 0.35, small.x)) * (0.75 + 0.45 * small.y), 0.8 * seenSmall);
        c = lerp(old, pale, 0.12 + 0.3 * big.y * seenBig) * (0.6 + 0.28 * tone + 0.25 * patch) * lerp(1.0, 0.68 + 0.36 * smoothstep(0.0, 0.5, big.x), seenBig);
        c *= lerp(1.0, (0.7 + 0.5 * small.y) * (0.7 + 0.36 * smoothstep(0.0, 0.35, small.x)), 0.7 * seenSmall);
        c = lerp(c, half3(0.085, 0.066, 0.043) * (1.0 + 0.5 * grain + 0.3 * patch), (1.0 - fresh) * 0.62 * saturate(0.75 + 0.5 * broad - 0.45 * big.x * seenBig) * smoothstep(3.0, 7.0, p.y));
    }

    float runs = RockNoise(float3(p.x / 2.3, p.y / 46.0, p.z / 2.3)) + 0.6 * RockNoise(float3(p.x / 0.8, p.y / 19.0, p.z / 0.8) + 8.0) * RockSeen(0.8, footprint);
    float dirty = saturate(0.3 + 1.05 * runs + 0.5 * broad) * saturate(1.15 - abs(n.y)) * (heap ? 0.0 : 1.0);
    c = lerp(c, dark, 0.8 * dirty * (1.0 - fresh));
    half3 clean = pale * (heap ? 0.74 + 0.15 * tone + 0.1 * patch : 0.9 + 0.3 * tone + 0.12 * patch);
    clean = lerp(clean, dot(clean, 0.333) * half3(1.03, 1.0, 0.95), 0.35);
    float dust = fresh * smoothstep(0.35, 0.75, n.y + 0.12 * grain) * (heap ? 0.35 : 0.8);
    clean = lerp(clean, dot(pale, 0.333) * half3(1.42, 1.37, 1.27), dust);
    c = lerp(c, clean * stony, fresh * (soft > 0.5 && !heap ? 0.7 : 0.94));
    float close = RockSeen(0.09, footprint), fine = 0.0;
    [branch] if (footprint < 0.027) fine = RockFine(p, footprint);
    float pits = smoothstep(0.1, 0.55, -fine);
    #ifdef _ROCK_KNOT
    c *= (1.0 + 0.42 * grain + 0.3 * fine) * (1.0 - 0.1 * pits);
    #else
    c *= (1.0 + 0.42 * grain + 0.55 * fine) * (1.0 - 0.45 * pits);
    #endif

    float above = p.y;
    float shaded = saturate(0.5 + 0.5 * dot(n, float3(0.36, 0.12, 0.92)));
    float damp = saturate(0.55 * shaded + 0.5 * (1.0 - lies) + 0.35 * smoothstep(30.0, 6.0, above));
    float dry = saturate(1.1 * lies * (0.55 + 0.5 * n.y) + 0.35 * (1.0 - shaded));
    float lichen = (0.45 + dry)
        * smoothstep(0.22, 0.74, RockNoise(p / 0.37 + 40.0) * 0.28 + 0.24 * RockNoise(p / 0.13 + 47.0) * RockSeen(0.13, footprint) + 0.7 * RockNoise(p / 4.3 + 11.0) + 0.5 * grain)
        * (1.0 - fresh) * smoothstep(5.0, 11.0, above);
    c = lerp(c, half3(0.34, 0.33, 0.25) * (0.9 + 0.3 * grain), RockGrows * 0.42 * lerp(0.4 * saturate(0.55 + 0.6 * broad), lichen, RockSeen(0.7, footprint)) * (heap ? 0.5 : 1.0) * (1.0 - fresh));
    float moss = saturate((0.6 + 0.9 * damp) * saturate((n.y - 0.02) * 1.6 + 0.75 * broad + 0.4 * patch + 0.4 * grain - 0.2)) * (1.0 - fresh) * smoothstep(5.0, 14.0, above);
    c = lerp(c, half3(0.105, 0.115, 0.045) * (1.0 + 0.5 * grain), RockGrows * (heap ? 0.45 : 0.62) * moss);
    float level = n.y + 0.22 * patch + 0.14 * grain + (heap ? 0.45 * broad - 0.08 : 0.06 * damp);
    float grass = smoothstep(0.52, 0.74, level) * smoothstep(heap ? 2.8 : 4.5, heap ? 5.5 : 9.0, above) * (1.0 - 0.95 * fresh) * RockGrows;
    #ifdef _ROCK_KNOT
    float near_ = RockSeen(0.27, footprint), tufted = 0.6 * RockNoise(p / 0.83 + 23.0) * RockSeen(0.83, footprint) + 0.4 * RockNoise(p / 0.27 + 31.0) * near_;
    float strewn = smoothstep(0.35, 1.1, level + 0.3 * tufted) * smoothstep(-0.35, 0.65, tufted + 0.7 * patch + 0.4 * broad);
    grass = lerp(grass, strewn * smoothstep(4.5, 9.0, above) * (1.0 - 0.95 * fresh) * RockGrows, near_);
    turf = lerp(turf, turf * (0.8 + 0.35 * tufted) + half3(0.012, 0.008, 0.0), near_);
    #endif
    #ifdef _CLIFF_FEET
    grass *= 1.0 - FeetBlockHere;
    #endif
    c = lerp(c, turf, grass);

    float colony = saturate(RockNoise(p / float3(31.0, 19.0, 31.0) + 60.0) * 2.6 - 0.95) * smoothstep(14.0, 24.0, above) * smoothstep(190.0, 120.0, above) * (heap ? 0.0 : 1.0) * RockGrows;
    float drips = smoothstep(0.15, 0.6, RockNoise(float3(p.x / 1.5, p.y / 13.0, p.z / 1.5) + 30.0) + 0.5 * RockNoise(float3(p.x / 0.4, p.y / 7.0, p.z / 0.4)) * RockSeen(0.4, footprint));
    float perched = smoothstep(0.55, 0.8, n.y) * saturate(0.4 + patch);
    c = lerp(c, half3(0.62, 0.6, 0.53), 0.6 * colony * lerp(1.0, 0.45, lies) * max(drips * saturate(up * 1.4), perched) * (1.0 - 0.6 * grass));

    float cracks = heap ? 0.0 : RockCracks(p, footprint) * (column ? 0.2 : 0.34 - 0.16 * fresh) * (1.0 - grass);
    c *= 1.0 - 0.6 * cracks;
    [branch] if (!heap && !column && footprint > GreatFrom)
    {
        RockGreat great = RockGreatAt(p, n, float2(broad, patch), footprint);
        float bare = saturate(footprint / GreatFrom - 1.0) * (1.0 - grass), ragged = saturate(0.45 + 1.7 * patch + 0.8 * broad);
        c *= 1.0 + bare * (0.4 * great.own + 0.2 * great.lip * up);
        c *= (1.0 - lerp(0.6, 0.36, saturate(2.0 * footprint - 0.3)) * bare * ragged * great.joint) * (1.0 - 0.42 * bare * ragged * up * great.under);
    }
    RockMiddle middle = (RockMiddle)0;
    [branch] if (!heap)
    {
        middle = RockMiddleAt(p, n, float2(broad, patch), footprint);
        float bare = 1.0 - grass;
        c = lerp(c, lerp(half3(0.075, 0.062, 0.042), turf, saturate(0.4 + patch)) * (1.0 + 0.4 * grain),
            RockGrows * 0.7 * middle.ledge * saturate(0.35 + 1.6 * grain + 0.8 * patch) * bare * (1.0 - fresh) * smoothstep(4.0, 9.0, above));
        c *= 1.0 + bare * (0.16 * (middle.own - 0.5) + (0.12 + 0.2 * fresh) * middle.lip + (0.1 + 0.25 * fresh) * middle.chip);
        c *= (1.0 - 0.5 * bare * middle.shade) * (1.0 - 0.6 * bare * middle.joint);
        float sheltered = saturate(1.0 - 1.9 * lies) * (1.0 - fresh) * smoothstep(3.0, 8.0, above);
        half3 lodged = lerp(half3(0.062, 0.05, 0.034), half3(0.045, 0.066, 0.022), smoothstep(-0.1, 0.35, patch + 0.5 * grain));
        c = lerp(c, lodged * (1.0 + 0.5 * grain), RockGrows * 0.6 * sheltered * bare * smoothstep(-0.55, 0.35, n.y + 0.3 * grain));
        middle.bump *= bare;
    }
    c *= lerp(0.62, 1.04, lies);

    float band = 1.9 + 0.7 * patch + 0.5 * RockNoise(p / 1.1);
    band = lerp(band, 0.08 + 0.12 * patch + 0.2 * RockNoise(p / 0.4), stone.lee);
    #ifdef _CLIFF_FEET
    band -= 1.0 * FeetBlockHere;
    #endif
    r.wet = 1.0 - smoothstep(band - lerp(0.5, 0.12, stone.lee), band + lerp(0.35, 0.22, stone.lee), above);
    c = lerp(c, half3(0.013, 0.013, 0.012) * (1.0 + 0.6 * grain), 0.95 * r.wet);
    float weed = 1.0 - smoothstep(0.1, 0.8, above + 0.4 * patch + 0.6 * stone.lee);
    c = lerp(c, half3(0.02, 0.026, 0.008), 0.8 * weed);
    r.colour = c;

    float e = max(0.05, footprint * 0.7);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * (heap ? 0.35 * lerp(1.0, 0.3, close) : 0.13 * lerp(1.0, 0.6, close)) + middle.bump;
    [branch] if (footprint < 0.027)
        r.bump += (float3(RockFine(p + float3(0.007, 0, 0), footprint), RockFine(p + float3(0, 0.007, 0), footprint), RockFine(p + float3(0, 0, 0.007), footprint)) - fine) * RockFineBump;
    return r;
}

#ifdef _ROCK_LAYERS
#include "RockLayers.hlsl"
#endif
#ifdef _ROCK_FALLEN
#include "RockFallen.hlsl"
#endif
#ifdef _ROCK_KNOT
#include "RockKnot.hlsl"
#endif

#ifdef _ROCK_COLUMNS
#include "RockColumns.hlsl"
#endif
#ifdef _ROCK_GORGE
#include "GorgeRock.hlsl"
#endif

#ifdef _ROCK_PEAK
void PeakFloor(float3 p, float3 n, float kind, float footprint, half3 stone, inout BrokenRock rock)
{
    float flat_ = smoothstep(0.8, 0.94, n.y) * step(kind, 0.1);
    [branch] if (flat_ <= 0.0) return;
    float2 q = p.xz + 0.09 * float2(RockNoise(p / 0.55 + 3.0), RockNoise(p / 0.55 + 11.0));
    float2 slab = RockStones(float2(q.x + 0.35 * q.y, q.y) / float2(1.7, 1.05)), chip = RockStones(q / 0.34 + 5.0);
    float seen = RockSeen(0.12, footprint), broken = smoothstep(0.62, 0.7, slab.y);
    float joint = max(1.0 - smoothstep(0.015, 0.06, slab.x), broken * 0.7 * (1.0 - smoothstep(0.02, 0.1, chip.x))) * seen;
    float tone = lerp(1.0, 0.86 + 0.28 * frac(slab.y * 7.3), RockSeen(1.4, footprint)) * lerp(1.0, 0.92 + 0.16 * chip.y, broken * RockSeen(0.34, footprint));
    float worn = 1.0 + 0.12 * RockNoise(p / 4.3) + 0.1 * RockGrain(p * 2.3, footprint);
    half3 grey = lerp(stone, dot(stone, half3(0.333, 0.333, 0.333)) * half3(1.04, 1.0, 0.94), 0.55);
    half3 dust = stone * half3(1.12, 1.02, 0.9);
    rock.colour = lerp(rock.colour, lerp(grey * (tone * worn), dust * 0.62, joint), 0.85 * flat_);
    rock.bump *= lerp(1.0, 0.16, flat_);
}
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
