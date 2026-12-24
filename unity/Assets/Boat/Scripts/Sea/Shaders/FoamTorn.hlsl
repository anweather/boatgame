// The foam torn from the waves (FoamTorn.cs, -foam-torn, on since D65), as the sea's shader draws it from the square SeaFoam.compute's
// StepTorn keeps (r the foam lying there, g how fresh it is, b the bubbles stirred under it, a what breaks this moment): a crest white
// along its top in a ragged broken line, soft grey-white streaks dragged from it down the wave's back along the wind and fading along
// their length, old foam in ragged patches full of holes, and the water round it stained turquoise by the bubbles under it. Every pattern
// lies still in the water along the two ways nearest the wind's (_SeaStreakA, _SeaStreakB) and turns to soft cover, as much as it would
// have covered, where a pixel is wider than its pieces.
#ifndef BOAT_FOAM_TORN_INCLUDED
#define BOAT_FOAM_TORN_INCLUDED

#include "FoamNet.hlsl"

static const half3 TornWhite = half3(0.7, 0.73, 0.76), TornGrey = half3(0.3, 0.42, 0.53), TornStreak = half3(0.55, 0.68, 0.78), TornStain = half3(0.055, 0.27, 0.42);
static const float TornMean = 0.548, TornSpread = 0.218, TornLanesMean = 0.3, TornStormMore = 0.7, TornCapArea = 2.5, TornCrowding = 12.0, TornCapLives = 6.0;
static const float TornCapsInside = 0.55, TornCapsFrom = 60.0, TornCapsWhole = 130.0, TornLowFrom = 25.0, TornLowWhole = 60.0, TornSpecksFrom = 1.2, TornSpecksWhole = 3.5;
static const float TornSpecksLow = 0.25, TornOffCrests = 0.3, TornAfarFrom = 60.0, TornAfarGone = 140.0, TornAfarMany = 9.0, TornAfarManyLow = 60.0, TornAfarTall = 0.4;
static const float TornAfarMost = 7.0;
static const float TornWindFrom = 2.3, TornWindWhole = 3.2, TornGaleFrom = 3.2, TornGaleWhole = 5.6, TornCapsMore = 10.0, TornCapsMoreGale = 1.5;
static const float TornVeinSteep = 9.0, TornTilesFrom = 1.5, TornTilesGone = 4.0;
static const float TornAheadVeins = 1.0, TornAheadSheet = 0.66, TornAheadFilm = 0.3;
static const half3 TornGaleWhite = half3(0.66, 0.74, 0.8);

struct TornWind
{
    float caps, more, gale, top;
};

TornWind TornBlows(float strength, float top)
{
    TornWind o;
    o.caps = smoothstep(TornWindFrom, TornWindWhole, strength);
    o.gale = smoothstep(TornGaleFrom, TornGaleWhole, strength);
    o.more = 1.0 + o.caps * lerp(TornCapsMore, TornCapsMoreGale, o.gale);
    o.top = top;
    return o;
}

struct TornPattern
{
    float height, lost, level;
};

TornPattern TornRead(float2 at, float2 dx, float2 dy)
{
    float major = sqrt(max(dot(dx, dx), dot(dy, dy))), minor = sqrt(min(dot(dx, dx), dot(dy, dy)));
    float level = log2(max(max(minor, major / 8.0) * 256.0, 1.0));
    TornPattern o;
    o.level = level;
    o.lost = smoothstep(4.0, 7.0, level);
    o.height = (SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, at, dx, dy).b - TornMean) / TornSpread;
    return o;
}

float2 TornTurned(float2 v, float2 way, float2 size)
{
    return float2(dot(v, way) / size.x, (v.y * way.x - v.x * way.y) / size.y);
}

TornPattern TornAlong(float2 at, float2 dx, float2 dy, float2 size, float2 shift)
{
    TornPattern a, b;
    a.height = b.height = a.lost = b.lost = a.level = b.level = 0.0;
    float2 share = float2(_SeaStreakA.z, _SeaStreakB.z);
    [branch] if (share.x > 0.01) a = TornRead(TornTurned(at, _SeaStreakA.xy, size) + shift, TornTurned(dx, _SeaStreakA.xy, size), TornTurned(dy, _SeaStreakA.xy, size));
    [branch] if (share.y > 0.01) b = TornRead(TornTurned(at, _SeaStreakB.xy, size) + shift, TornTurned(dx, _SeaStreakB.xy, size), TornTurned(dy, _SeaStreakB.xy, size));
    TornPattern o;
    o.height = (a.height * share.x + b.height * share.y) * rsqrt(max(dot(share, share), 1e-4));
    o.lost = max(a.lost, b.lost);
    o.level = max(a.level, b.level);
    return o;
}

float TornCover(float height, float needs, float soft)
{
    return smoothstep(-1.0, 1.0, (height - needs) / soft);
}

float4 TornCapIn(float2 world, float2 dx, float2 dy, float cell, float2 turn, float share, float seed)
{
    float2 turned = float2(world.x * turn.x - world.y * turn.y, world.x * turn.y + world.y * turn.x);
    float2 home = floor(turned / cell), at = home + seed;
    float crowded = saturate(share * TornCrowding);
    share *= lerp(5.2 * smoothstep(0.35, 0.8, GustNoise(home * cell / 47.0 + 3.3)), 2.6, crowded);
    float reach = cell * lerp(0.11, lerp(0.27, 0.6, crowded), GustHash(at + 3.17) * GustHash(at + 8.3)), thick = 0.2 + 0.12 * reach;
    if (GustHash(at + 7.31) >= share * cell * cell / (reach * thick * 2.4)) return 0.0;
    float2 off = turned - (home + 0.5 + max(0.5 - reach / cell, 0.05) * (2.0 * float2(GustHash(at + 19.7), GustHash(at + 43.1)) - 1.0)) * cell;
    off = float2(off.x * turn.x + off.y * turn.y, -off.x * turn.y + off.y * turn.x);
    float2 way = normalize(_SeaWind.xy + float2(1e-4, 0.0) + 0.35 * (GustHash(at + 61.3) - 0.5) * float2(-_SeaWind.y, _SeaWind.x));
    float along = dot(off, way), across = off.x * way.y - off.y * way.x;
    float wide = max(abs(dot(dx, way)), abs(dot(dy, way)));
    float bowed = along + reach * 0.5 * (GustNoise(float2(across * 1.3 / reach, seed + home.x * 1.37 + home.y * 1.91)) - 0.5);
    float sides = saturate(1.0 - across * across / (reach * reach));
    float seen = max(thick, 0.75 * wide);
    float age = frac(_EffectTime / TornCapLives + GustHash(at + 77.7));
    float top = 0.5 * saturate(1.6 - abs(bowed) / seen) * smoothstep(0.0, 0.5, sides) * (thick / seen) * smoothstep(0.0, 0.08, age) * (1.0 - smoothstep(0.2, 0.4, age));
    float tail = saturate(1.0 - bowed / thick) * exp(min(bowed, 0.0) / (0.9 * reach)) * sides * smoothstep(0.0, 0.15, age) * (1.0 - smoothstep(0.3, 0.8, age));
    return float4(0.3 * tail, 0.55 * tail, 0.4 * tail, top);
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
    float seen = 0.0, before = 1e9;
    [loop] for (int i = 0; i < steps; i++)
    {
        float2 home = floor((world + deep * reached * 2.0 * ((i + 0.5) / steps - 0.5)) / cell), at = home + seed;
        float own = home.x * 7.0 + home.y;
        if (own == before) continue;
        before = own;
        if (GustHash(at + 7.31) >= share * lerp(2.4 * smoothstep(0.3, 0.75, GustNoise(home * cell / 71.0 + 3.3)), 1.0, crowded)) continue;
        float2 off = (home + 0.2 + 0.6 * float2(GustHash(at + 19.7), GustHash(at + 43.1))) * cell - world;
        float reach = (lerp(0.6, 2.2, crowded) + lerp(2.8, 6.5, crowded) * GustHash(at + 3.17) * GustHash(at + 8.3)) * seenLong, high = TornAfarTall * (0.4 + 0.18 * reach);
        float across = dot(off, level), away = dot(off, deep) - across * lies;
        float age = frac(_EffectTime / TornCapLives + GustHash(at + 77.7));
        float ragged = lerp(1.0, smoothstep(0.2, 0.8, GustNoise(float2(across * 1.4 + 5.0, own)) * 0.65 + GustNoise(float2(across * 5.1, own + 0.5)) * 0.35), saturate(1.5 - pixel));
        float edge = saturate(1.0 - across * across / (reach * reach)), rows = high * ragged * sqrt(edge) / pixel;
        float drawn = saturate((reach - abs(across)) / pixel + 0.5) * saturate(max(rows, 1.0) + 0.2 - abs(away) / depth) * saturate(rows)
            * lerp(0.25, 0.8, GustHash(at + 91.3)) * smoothstep(0.0, 0.1, age) * (1.0 - smoothstep(0.35 + 0.35 * crowded, 0.6 + 0.35 * crowded, age));
        seen = max(seen, drawn);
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
    float seen = max(TornCapAfarIn(world, deep, level, depth, pixel, 11.3, 0.6 * share, crowded, 17.0), TornCapAfarIn(world, deep, level, depth, pixel, 23.9, share, crowded, 211.0));
    [branch] if (crowded > 0.1) seen = max(seen, TornCapAfarIn(world, deep, level, depth, pixel, 14.7, share * crowded, crowded, 97.0));
    return seen;
}

TornPattern TornUntiled(TornPattern p)
{
    float faint = smoothstep(TornTilesFrom, TornTilesGone, p.level);
    p.height *= 1.0 - faint;
    p.lost = max(p.lost, faint);
    return p;
}

float TornVein(TornPattern p, float wide, float pixel)
{
    float drawn = max(wide, TornVeinSteep * pixel);
    return lerp((1.0 - smoothstep(0.25 * drawn, drawn, abs(p.height))) * wide / drawn, 0.5 * wide, p.lost);
}

float TornCombed(float2 at, float2 deep, float2 way)
{
    float2 turned = float2(dot(at, way), at.y * way.x - at.x * way.y), wide = float2(dot(deep, way), deep.y * way.x - deep.x * way.y);
    float seen = max(abs(wide.x) / 38.0, abs(wide.y) / 3.7);
    return (GustNoise(turned / float2(38.0, 3.7) + 5.3) - 0.5 + 0.6 * (GustNoise(turned / float2(16.0, 1.7) + 71.0) - 0.5) * saturate(1.5 - 4.0 * seen)) * 2.6 * saturate(1.6 - 2.0 * seen);
}

struct TornGale
{
    float veins, sheet;
};

TornGale TornInAGale(float2 still, float2 dx, float2 dy, TornWind wind, TornPattern thin, TornPattern hairs, TornPattern rags, TornPattern crumbs, FoamNet net)
{
    float2 swung = still + (float2(GustNoise(still / 71.0 + 9.1), GustNoise(still / 71.0 + 57.3)) - 0.5) * 14.0;
    TornPattern far = TornUntiled(TornAlong(swung, dx, dy, float2(131.0, 17.0), 0.37)), near = TornUntiled(TornAlong(swung, dx, dy, float2(61.0, 7.9), 0.61));
    thin = TornUntiled(thin);
    hairs = TornUntiled(hairs);
    rags = TornUntiled(rags);
    float broad = GustNoise(still / 57.0 + 3.7) - 0.5 + 0.6 * (GustNoise(still / 23.0 + 41.0) - 0.5);
    float2 deep = dot(dx, dx) > dot(dy, dy) ? dx : dy, way = _SeaStreakA.z > _SeaStreakB.z ? _SeaStreakA.xy : _SeaStreakB.xy;
    float combed = TornCombed(swung, deep, way), pixel = abs(dx.y * way.x - dx.x * way.y) + abs(dy.y * way.x - dy.x * way.y);
    float rough = 0.7 * combed + 0.45 * thin.height + 0.6 * hairs.height + 0.6 * rags.height;
    float lost = 0.3 * thin.lost + 0.35 * hairs.lost + 0.35 * rags.lost, high = clamp(wind.top, -1.2, 1.6);
    float wide = lerp(0.1, 0.34, wind.gale) * (1.0 + 0.8 * broad);
    TornGale o;
    float covered = TornCover(rough, lerp(0.25, -0.5, wind.gale) - 1.2 * broad, 0.6), meanCover = lerp(0.4, 0.7, wind.gale);
    o.veins = max(TornVein(far, wide, pixel / 17.0), TornVein(near, 0.8 * wide, pixel / 7.9)) * lerp(covered, meanCover, lost);
    o.veins *= smoothstep(0.0, 0.3, wind.gale) * lerp(0.55, 0.85, wind.gale);
    float close = 1.0 - smoothstep(0.02, 0.09, max(length(dx), length(dy)));
    float eaten = lerp(1.0, TornCover(0.5 * crumbs.height + 0.45 * rags.height + 0.3 * hairs.height, lerp(0.35, -0.35, wind.gale), 0.55), close);
    o.veins *= eaten;
    o.sheet = eaten * TornCover(rough + 0.4 * near.height, lerp(2.9, 0.35, wind.gale) - 0.7 * high - 1.5 * broad, 0.5 + 1.1 * lost) * 0.8 * smoothstep(0.1, 0.8, wind.gale);
    return o;
}

bool TornLies(float4 kept, TornWind wind)
{
    return max(max(max(kept.x, kept.y), max(kept.z, kept.w)), wind.gale) >= 0.004;
}

float3 TornFoam(float2 still, float2 dx, float2 dy, float4 kept, TornWind wind, half3 light, half3 color, FoamNet net)
{
    TornPattern bend = TornAlong(still, dx, dy, float2(61.0, 23.0), 0.17);
    float2 bent = still + bend.height * 0.9 * float2(-_SeaStreakA.y, _SeaStreakA.x);
    TornPattern broad = TornAlong(bent, dx, dy, float2(34.0, 5.3), 0.0);
    TornPattern thin = TornAlong(bent, dx, dy, float2(21.0, 1.9), 0.43);
    TornPattern hairs = TornAlong(bent, dx, dy, float2(11.0, 0.7), 0.83);
    TornPattern rags = TornAlong(bent, dx, dy, float2(3.1, 4.7), 0.71);
    TornPattern crumbs = TornAlong(still, dx, dy, float2(0.83, 1.1), 0.29);

    float finest = max(length(dx), length(dy)), eased = 1.0 + NetEases * net.close;

    float stain = saturate(kept.z * 1.1) * (0.75 + 0.25 * saturate(broad.height + 0.5));
    color = lerp(color, TornStain * light, 0.5 * stain);

    float lying = saturate(kept.x / 0.9);
    float patches = 0.62 * broad.height + 0.42 * thin.height + 0.5 * rags.height + 0.32 * crumbs.height;
    float patchLost = 0.25 * broad.lost + 0.2 * thin.lost + 0.3 * rags.lost + 0.25 * crumbs.lost;
    float old = TornCover(patches, lerp(1.8, 0.75 - TornStormMore * _SeaFoamFold.z, pow(lying, 0.4)), (0.8 + 1.3 * patchLost) * eased) * lerp(0.0, 0.5, smoothstep(0.01, 0.2, kept.x));

    float dragged = saturate(kept.y / 0.8);
    float lines = 0.5 * broad.height + 0.8 * thin.height + 0.6 * hairs.height + 0.1 * crumbs.height;
    float linesLost = 0.25 * broad.lost + 0.45 * thin.lost + 0.3 * hairs.lost;
    float streaks = TornCover(lines, lerp(2.0, 0.75 - TornStormMore * _SeaFoamFold.z, dragged), (0.75 + 1.3 * linesLost) * eased) * smoothstep(0.03, 0.4, kept.y) * 0.82;

    float storm = _SeaFoamFold.z, blown = 0.0;
    [branch] if (storm > 0.0)
    {
        float lane = FoamStreaks(still, _SeaStreakA, _SeaStreakB), afar = smoothstep(0.25, 1.5, finest);
        lane = lerp(lane * lane, TornLanesMean, afar);
        float threads = 0.55 * thin.height + 0.75 * hairs.height + 0.25 * crumbs.height;
        blown = storm * lane * TornCover(threads, lerp(1.1, -0.6, saturate(kept.x * 1.6)), 0.8 + 1.2 * linesLost) * smoothstep(0.01, 0.15, kept.x) * 0.75;
    }

    TornGale gale;
    gale.veins = gale.sheet = 0.0;
    [branch] if (wind.gale > 0.0)
    {
        gale = TornInAGale(still, dx, dy, wind, thin, hairs, rags, crumbs, net);
        kept.w = max(kept.w, smoothstep(lerp(1.7, 0.85, wind.gale), lerp(2.3, 1.7, wind.gale), wind.top + 0.35 * broad.height * (1.0 - broad.lost)) * smoothstep(0.0, 0.25, wind.gale));
    }

    float breaking = smoothstep(0.08, 0.75, kept.w);
    float ragged = 0.45 * thin.height + 0.7 * rags.height + 0.45 * crumbs.height;
    float raggedLost = 0.25 * thin.lost + 0.45 * rags.lost + 0.3 * crumbs.lost;
    float crest = TornCover(ragged, lerp(1.8, -1.0, breaking), (0.6 + 1.4 * raggedLost) * eased) * smoothstep(0.05, 0.3, kept.w);

    #if defined(SEA_FROM_HIGH)
    gale.veins *= lerp(1.0, HighVeins, _SeaFromHigh.x);
    #endif
    [branch] if (wind.gale > 0.0 && net.close < 1.0)
    {
        FoamNet ahead = FoamNetAhead(still, dx, dy);
        gale.veins = max(FoamBefore(ahead, gale.veins, gale.veins * TornAheadVeins), TornAheadFilm * gale.veins * (0.4 + 1.2 * ahead.uneven));
        gale.sheet = max(FoamBefore(ahead, gale.sheet, gale.sheet * TornAheadSheet), TornAheadFilm * gale.sheet * (0.4 + 1.2 * ahead.uneven));
        blown = FoamBefore(ahead, blown, blown * TornAheadVeins);
    }

    [branch] if (net.close > 0.0)
    {
        old = FoamBefore(net, old, old * 1.4);
        streaks = FoamBefore(net, streaks, streaks);
        blown = FoamBefore(net, blown, blown);
        gale.veins = FoamBefore(net, gale.veins, gale.veins);
        gale.sheet = FoamBefore(net, gale.sheet, gale.sheet);
        crest = FoamBefore(net, crest, crest * 0.95);
    }

    float soft = 1.0 - (1.0 - old) * (1.0 - streaks) * (1.0 - blown) * (1.0 - gale.veins) * (1.0 - gale.sheet);
    half3 grey = lerp(lerp(TornGrey, TornStreak, max(dragged, blown)), TornGaleWhite, max(gale.veins, gale.sheet));
    color = lerp(color, grey * light, soft);
    color = lerp(color, TornWhite * light * (1.0 - 0.45 * saturate(0.35 - 0.25 * rags.height - 0.25 * thin.height - 0.2 * crumbs.height)), crest);
    return color;
}

#endif
