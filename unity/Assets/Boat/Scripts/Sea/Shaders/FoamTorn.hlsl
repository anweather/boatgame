// The foam torn from the waves (FoamTorn.cs, -foam-torn, on since D65), as the sea's shader draws it from the square SeaFoam.compute's
// StepTorn keeps (r the foam lying there, g how fresh it is, b the bubbles stirred under it, a what breaks this moment): a torn white crest
// that spills over its front, then patches of fine bubbles, then strands along the wind till they are gone, all cut from the froth's noise
// (FoamFroth.hlsl), and the water round it stained turquoise by the bubbles under it. In a gale thin threads and a torn sheet are added
// (TornInAGale), from patterns that lie still in the water along the two ways nearest the wind's (_SeaStreakA, _SeaStreakB) and turn to
// soft cover, as much as it would have covered, where a pixel is wider than its pieces.
#ifndef BOAT_FOAM_TORN_INCLUDED
#define BOAT_FOAM_TORN_INCLUDED

#include "FoamFroth.hlsl"
#include "FoamCaps.hlsl"

static const half3 TornWhite = half3(0.7, 0.73, 0.76), TornStreak = half3(0.55, 0.68, 0.78), TornStain = half3(0.055, 0.27, 0.42);
static const float TornMean = 0.548, TornSpread = 0.218, TornLanesMean = 0.3, TornStormMore = 0.7;
static const float TornWindFrom = 2.3, TornWindWhole = 3.2, TornGaleFrom = 3.2, TornGaleWhole = 5.6, TornCapsMore = 10.0, TornCapsMoreGale = 1.5;
static const float TornVeinSteep = 9.0, TornTilesFrom = 1.5, TornTilesGone = 4.0;
static const float TornFrothFine = 0.5, TornMovedFrom = 0.08;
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
    return (FrothValue(turned / float2(38.0, 3.7) + 5.3) - 0.5 + 0.6 * (FrothValue(turned / float2(16.0, 1.7) + 71.0) - 0.5) * saturate(1.5 - 4.0 * seen)) * 2.6 * saturate(1.6 - 2.0 * seen);
}

struct TornGale
{
    float veins, sheet;
};

TornGale TornInAGale(float2 still, float2 dx, float2 dy, TornWind wind, TornPattern thin, TornPattern hairs, TornPattern rags, TornPattern crumbs)
{
    float2 swung = still + (float2(FrothValue(still / 71.0 + 9.1), FrothValue(still / 71.0 + 57.3)) - 0.5) * 14.0;
    TornPattern far = TornUntiled(TornAlong(swung, dx, dy, float2(131.0, 17.0), 0.37)), near = TornUntiled(TornAlong(swung, dx, dy, float2(61.0, 7.9), 0.61));
    thin = TornUntiled(thin);
    hairs = TornUntiled(hairs);
    rags = TornUntiled(rags);
    float broad = FrothValue(still / 57.0 + 3.7) - 0.5 + 0.6 * (FrothValue(still / 23.0 + 41.0) - 0.5);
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

static const float TornLyingFrom = 0.01, TornDraggedFrom = 0.03, TornCrestFrom = 0.05, TornStainFrom = 0.02, TornLyingSeen = 0.025, TornDraggedSeen = 0.06;

bool TornWhitens(float4 kept, TornWind wind)
{
    return kept.x > TornLyingSeen || kept.y > TornDraggedSeen || kept.w > TornCrestFrom || wind.gale > 0.0;
}

bool TornLies(float4 kept, TornWind wind)
{
    return kept.z > TornStainFrom || TornWhitens(kept, wind);
}

float4 TornLaidAt(float2 square, float2 still, float pixel)
{
    float4 kept = SAMPLE_TEXTURE2D_LOD(_SeaFoamTex, sampler_LinearClamp, square, 0);
    [branch] if (pixel < TornFrothFine && max(kept.z, kept.w) > TornMovedFrom) kept = SAMPLE_TEXTURE2D_LOD(_SeaFoamTex, sampler_LinearClamp, square + FrothMoved(still, pixel) * _SeaFoamRect.z, 0);
    return kept;
}

float3 TornFoam(float2 still, float2 dx, float2 dy, float4 kept, TornWind wind, half3 light, half3 color)
{
    float stain = saturate((kept.z - TornStainFrom) * 1.1);
    color = lerp(color, TornStain * light, 0.5 * stain);
    [branch] if (!TornWhitens(kept, wind)) return color;

    float pixel = FrothPixel(dx, dy), lying = saturate(max(kept.x / 1.35, kept.y / 1.3)), stringy = smoothstep(0.55, 0.12, kept.y);
    Froth froth = FrothRead(still, pixel, stringy > 0.0 && lying > TornLyingFrom);
    TornGale gale;
    gale.veins = gale.sheet = 0.0;
    float blown = 0.0;
    [branch] if (wind.gale > 0.0)
    {
        TornPattern bend = TornAlong(still, dx, dy, float2(61.0, 23.0), 0.17);
        float2 bent = still + bend.height * 0.9 * float2(-_SeaStreakA.y, _SeaStreakA.x);
        TornPattern broad = TornAlong(bent, dx, dy, float2(34.0, 5.3), 0.0), thin = TornAlong(bent, dx, dy, float2(21.0, 1.9), 0.43), hairs = TornAlong(bent, dx, dy, float2(11.0, 0.7), 0.83);
        TornPattern rags = TornAlong(bent, dx, dy, float2(3.1, 4.7), 0.71), crumbs = TornAlong(still, dx, dy, float2(0.83, 1.1), 0.29);
        [branch] if (_SeaFoamFold.z > 0.0)
        {
            #if defined(SEA_LOW)
            float lane = TornLanesMean;
            #else
            float lane = FoamStreaks(still, _SeaStreakA, _SeaStreakB), afar = smoothstep(0.25, 1.5, max(length(dx), length(dy)));
            lane = lerp(lane * lane, TornLanesMean, afar);
            #endif
            float threads = 0.55 * thin.height + 0.75 * hairs.height + 0.25 * crumbs.height, linesLost = 0.25 * broad.lost + 0.45 * thin.lost + 0.3 * hairs.lost;
            blown = _SeaFoamFold.z * lane * TornCover(threads, lerp(1.1, -0.6, saturate(kept.x * 1.6)), 0.8 + 1.2 * linesLost) * smoothstep(TornLyingFrom, 0.15, kept.x) * 0.75;
        }
        gale = TornInAGale(still, dx, dy, wind, thin, hairs, rags, crumbs);
        #if defined(SEA_FROM_HIGH)
        gale.veins *= lerp(1.0, HighVeins, _SeaFromHigh.x);
        #endif
        kept.w = max(kept.w, smoothstep(lerp(1.7, 0.85, wind.gale), lerp(2.3, 1.7, wind.gale), wind.top + 0.35 * broad.height * (1.0 - broad.lost)) * smoothstep(0.0, 0.25, wind.gale));
        float bubbled = lerp(lerp(0.0, 0.5, wind.gale) + 0.8 * smoothstep(lerp(0.4, 0.15, wind.gale), lerp(0.8, 0.55, wind.gale), froth.patches), lerp(0.4, 0.95, wind.gale), froth.lost);
        gale.veins *= bubbled;
        gale.sheet *= bubbled;
        blown *= bubbled;
    }

    float thick = 0.76 * pow(lying, 0.5), body = FrothCover(lerp(froth.patches, froth.strands, stringy), thick, froth.lost) * lerp(0.3, 0.75, lying) * smoothstep(TornLyingFrom, 0.12, lying);
    float breaking = smoothstep(0.06, 0.7, kept.w), crest = lerp(FrothCover(froth.patches, 0.9 * breaking, froth.lost), saturate(1.5 * kept.w), froth.lost) * smoothstep(TornCrestFrom, 0.25, kept.w);
    float soft = 1.0 - (1.0 - body) * (1.0 - blown) * (1.0 - gale.veins) * (1.0 - gale.sheet);
    half3 grey = lerp(lerp(TornStreak, TornWhite, lying), TornGaleWhite, max(blown, max(gale.veins, gale.sheet)));
    color = lerp(color, grey * light, soft);
    color = lerp(color, TornWhite * light * lerp(0.66, 1.0, smoothstep(0.2, 0.8, froth.patches)), crest);
    return color;
}

#endif
