// The whitecaps of the torn foam too far off or too small for the square SeaFoam.compute keeps (FoamTorn.hlsl draws what they lay): near by a cap a cell with its tail
// (TornCaps), farther its lit front alone, looked for along the line a pixel covers (TornCapsAfar), and beyond that only how many there are (TornSpecks). A cell whose own
// number is over the most that wind and distance can ask for holds no cap, so it is asked for that number first and for the rest only where it may hold one.
#ifndef BOAT_FOAM_CAPS_INCLUDED
#define BOAT_FOAM_CAPS_INCLUDED

static const float TornCapArea = 2.5, TornCrowding = 12.0, TornCapLives = 6.0, TornCapsInside = 0.55, TornCapsFrom = 60.0, TornCapsWhole = 130.0;
static const float TornLowFrom = 25.0, TornLowWhole = 60.0, TornSpecksFrom = 1.2, TornSpecksWhole = 3.5, TornSpecksLow = 0.25, TornOffCrests = 0.3;
static const float TornAfarFrom = 60.0, TornAfarGone = 140.0, TornAfarMany = 9.0, TornAfarManyLow = 60.0, TornAfarTall = 0.4, TornAfarMost = 7.0;

float4 TornCapIn(float2 world, float2 dx, float2 dy, float cell, float2 turn, float share, float seed)
{
    float2 turned = float2(world.x * turn.x - world.y * turn.y, world.x * turn.y + world.y * turn.x);
    float2 home = floor(turned / cell), at = home + seed;
    float crowded = saturate(share * TornCrowding);
    float drawn = GustHash(at + 7.31), shortest = 0.11 * cell, most = share * lerp(5.2, 2.6, crowded) * cell * cell / 2.4;
    [branch] if (drawn >= most / (shortest * (0.2 + 0.12 * shortest))) return 0.0;
    float reach = cell * lerp(0.11, lerp(0.27, 0.6, crowded), GustHash(at + 3.17) * GustHash(at + 8.3)), thick = 0.2 + 0.12 * reach;
    [branch] if (drawn >= most / (reach * thick)) return 0.0;
    share *= lerp(5.2 * smoothstep(0.35, 0.8, GustNoise(home * cell / 47.0 + 3.3)), 2.6, crowded);
    [branch] if (drawn >= share * cell * cell / (reach * thick * 2.4)) return 0.0;
    float2 off = turned - (home + 0.5 + max(0.5 - reach / cell, 0.05) * (2.0 * float2(GustHash(at + 19.7), GustHash(at + 43.1)) - 1.0)) * cell;
    off = float2(off.x * turn.x + off.y * turn.y, -off.x * turn.y + off.y * turn.x);
    float2 way = normalize(_SeaWind.xy + float2(1e-4, 0.0) + 0.35 * (GustHash(at + 61.3) - 0.5) * float2(-_SeaWind.y, _SeaWind.x));
    float along = dot(off, way), across = off.x * way.y - off.y * way.x;
    [branch] if (abs(across) >= reach) return 0.0;
    float wide = max(abs(dot(dx, way)), abs(dot(dy, way)));
    float own = seed + home.x * 1.37 + home.y * 1.91, bowed = along + 0.16 * reach * sin(across * 2.2 / reach + 2.4 * own);
    float sides = saturate(1.0 - across * across / (reach * reach));
    thick *= (0.2 + 1.1 * FrothValue(float2(across / (0.4 + 0.25 * reach), own + 0.5))) * sqrt(sides);
    float seen = max(max(thick, 0.32), 0.75 * wide);
    float age = frac(_EffectTime / TornCapLives + GustHash(at + 77.7));
    float top = 0.55 * saturate(1.5 - (bowed > 0.0 ? 1.7 : 0.8) * abs(bowed) / seen) * smoothstep(0.0, 0.3, sides) * saturate(1.6 * thick / seen) *
        smoothstep(0.0, 0.08, age) * (1.0 - smoothstep(0.2, 0.4, age));
    float tail = saturate(1.0 - bowed / max(thick, 0.05)) * exp(min(bowed, 0.0) / (0.9 * reach)) * sides * smoothstep(0.0, 0.15, age) * (1.0 - smoothstep(0.3, 0.8, age));
    return float4(0.3 * tail, 0.4 * tail, 0.4 * tail, top);
}

float TornSpecksIn(float2 world, float level, float cover)
{
    float side = exp2(level), many = cover * side * side / TornCapArea;
    return floor(many + GustHash(floor(world / side) + level * 17.13)) * TornCapArea / (side * side);
}

float TornSpecks(float2 world, float2 dx, float2 dy, float cover)
{
    float major = max(length(dx), length(dy)), area = max(abs(dx.x * dy.y - dx.y * dy.x), 1e-4);
    float level = clamp(0.5 * log2(area) + 0.5, 1.0, 12.0), whole = floor(level);
    cover *= 0.3 + 1.7 * smoothstep(0.3, 0.8, GustNoise(world / 83.0)) + 0.4 * (GustNoise(world / 31.0) - 0.5);
    float specks = 0.8 * lerp(TornSpecksIn(world, whole, cover), TornSpecksIn(world, whole + 1.0, cover), smoothstep(0.0, 1.0, level - whole));
    return lerp(specks, cover, smoothstep(3.0, 12.0, major / sqrt(area)));
}

float4 TornCaps(float2 world, float2 dx, float2 dy, float cover)
{
    float4 small = TornCapIn(world, dx, dy, 5.3, float2(0.94, 0.342), 0.15 * cover, 5.0), middling = TornCapIn(world, dx, dy, 9.7, float2(0.5, 0.866), 0.4 * cover, 71.0);
    return max(max(small, middling), TornCapIn(world, dx, dy, 19.3, float2(-0.174, 0.985), 0.45 * cover, 131.0));
}

float TornCapAfarIn(float2 world, float2 deep, float2 level, float depth, float pixel, float cell, float share, float crowded, float seed)
{
    float reached = depth * (1.4 + min(TornAfarTall / pixel, 12.0));
    int steps = (int)clamp(ceil(2.0 * reached / (0.7 * cell)), 1.0, TornAfarMost);
    float2 crest = normalize(float2(-_SeaWind.y, _SeaWind.x) + float2(1e-4, 0.0));
    float turned = dot(crest, level), lies = clamp(dot(crest, deep) * turned / max(turned * turned, 0.05), -1.5, 1.5), seenLong = max(abs(turned), 0.6);
    float seen = 0.0, before = 1e9, most = share * lerp(2.4, 1.0, crowded);
    float longest = (lerp(0.6, 2.2, crowded) + lerp(2.8, 6.5, crowded)) * seenLong, farthest = longest + 0.5 * pixel;
    float deepest = depth * (max(TornAfarTall * (0.4 + 0.18 * longest) / pixel, 1.0) + 0.2);
    [loop] for (int i = 0; i < steps; i++)
    {
        float2 home = floor((world + deep * reached * 2.0 * ((i + 0.5) / steps - 0.5)) / cell), at = home + seed;
        float own = home.x * 7.0 + home.y;
        if (own == before) continue;
        before = own;
        float there = GustHash(at + 7.31);
        [branch] if (there >= most) continue;
        [branch] if (there >= share * lerp(2.4 * smoothstep(0.3, 0.75, GustNoise(home * cell / 71.0 + 3.3)), 1.0, crowded)) continue;
        float2 off = (home + 0.2 + 0.6 * float2(GustHash(at + 19.7), GustHash(at + 43.1))) * cell - world;
        float across = dot(off, level), away = dot(off, deep) - across * lies;
        [branch] if (abs(across) >= farthest || abs(away) >= deepest) continue;
        float age = frac(_EffectTime / TornCapLives + GustHash(at + 77.7));
        [branch] if (age >= 0.6 + 0.35 * crowded) continue;
        float reach = (lerp(0.6, 2.2, crowded) + lerp(2.8, 6.5, crowded) * GustHash(at + 3.17) * GustHash(at + 8.3)) * seenLong, high = TornAfarTall * (0.4 + 0.18 * reach);
        [branch] if (reach - abs(across) <= -0.5 * pixel) continue;
        float rows = high * sqrt(saturate(1.0 - across * across / (reach * reach))) / pixel;
        float bright = saturate((reach - abs(across)) / pixel + 0.5) * smoothstep(0.0, 0.1, age) * (1.0 - smoothstep(0.35 + 0.35 * crowded, 0.6 + 0.35 * crowded, age));
        [branch] if (max(rows, 1.0) + 0.2 <= abs(away) / depth || bright * 0.8 * saturate(rows) <= seen) continue;
        bright *= lerp(0.25, 0.8, GustHash(at + 91.3));
        [branch] if (bright * saturate(rows) <= seen) continue;
        [branch] if (pixel < 1.5) rows *= lerp(1.0, smoothstep(0.2, 0.8, FrothValue(float2(across * 1.4 + 5.0, own)) * 0.65 +
            FrothValue(float2(across * 5.1, own + 0.5)) * 0.35), saturate(1.5 - pixel));
        seen = max(seen, bright * saturate(max(rows, 1.0) + 0.2 - abs(away) / depth) * saturate(rows));
    }
    return seen;
}

float TornCapsAfar(float2 world, float2 dx, float2 dy, float cover, float low)
{
    float2 major = dot(dx, dx) > dot(dy, dy) ? dx : dy;
    float depth = max(length(major), 1e-3), pixel = max(abs(dx.x * dy.y - dx.y * dy.x) / depth, 1e-3);
    float2 deep = major / depth, level = float2(-deep.y, deep.x);
    float crowded = saturate(cover * 0.4 * TornCrowding);
    float share = saturate(lerp(TornAfarMany * (1.0 + 2.0 * crowded), TornAfarManyLow, low) * cover);
    #if defined(SEA_LOW)
    return TornCapAfarIn(world, deep, level, depth, pixel, 12.4, share, crowded, 211.0);
    #else
    float seen = max(TornCapAfarIn(world, deep, level, depth, pixel, 11.3, 0.6 * share, crowded, 17.0), TornCapAfarIn(world, deep, level, depth, pixel, 23.9, share, crowded, 211.0));
    [branch] if (crowded > 0.1) seen = max(seen, TornCapAfarIn(world, deep, level, depth, pixel, 14.7, share * crowded, crowded, 97.0));
    return seen;
    #endif
}

#endif
