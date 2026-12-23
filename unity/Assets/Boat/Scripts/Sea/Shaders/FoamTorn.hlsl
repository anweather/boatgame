// The foam torn from the waves (FoamTorn.cs, -foam-torn, off by default), as the sea's shader draws it from the square SeaFoam.compute's StepTorn keeps (r the foam lying there, g how fresh it is, b the bubbles stirred under it, a what breaks this moment): a crest white along its top in a ragged broken line, soft grey-white streaks dragged from it down the wave's back along the wind and fading along their length, old foam in ragged patches full of holes, and the water round it stained turquoise by the bubbles under it. Every pattern lies still in the water along the two ways nearest the wind's (_SeaStreakA, _SeaStreakB) and turns to soft cover, as much as it would have covered, where a pixel is wider than its pieces.
#ifndef BOAT_FOAM_TORN_INCLUDED
#define BOAT_FOAM_TORN_INCLUDED

float4 _FoamTorn;

static const half3 TornWhite = half3(0.97, 0.99, 1.0), TornGrey = half3(0.3, 0.42, 0.53), TornStreak = half3(0.55, 0.68, 0.78), TornStain = half3(0.055, 0.27, 0.42);
static const float TornMean = 0.548, TornSpread = 0.218, TornCapArea = 2.5, TornCapLives = 6.0, TornCapsInside = 0.55, TornCapsFrom = 60.0, TornCapsWhole = 130.0;

struct TornPattern
{
    float height;
    float lost;
};

TornPattern TornRead(float2 at, float2 dx, float2 dy)
{
    float major = sqrt(max(dot(dx, dx), dot(dy, dy))), minor = sqrt(min(dot(dx, dx), dot(dy, dy)));
    float level = log2(max(max(minor, major / 8.0) * 256.0, 1.0));
    TornPattern o;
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
    a.height = b.height = a.lost = b.lost = 0.0;
    float2 share = float2(_SeaStreakA.z, _SeaStreakB.z);
    [branch] if (share.x > 0.01) a = TornRead(TornTurned(at, _SeaStreakA.xy, size) + shift, TornTurned(dx, _SeaStreakA.xy, size), TornTurned(dy, _SeaStreakA.xy, size));
    [branch] if (share.y > 0.01) b = TornRead(TornTurned(at, _SeaStreakB.xy, size) + shift, TornTurned(dx, _SeaStreakB.xy, size), TornTurned(dy, _SeaStreakB.xy, size));
    TornPattern o;
    o.height = (a.height * share.x + b.height * share.y) * rsqrt(max(dot(share, share), 1e-4));
    o.lost = max(a.lost, b.lost);
    return o;
}

float TornCover(float height, float needs, float soft)
{
    return smoothstep(-1.0, 1.0, (height - needs) / soft);
}

float TornCapIn(float2 world, float2 dx, float2 dy, float cell, float2 turn, float share, float seed)
{
    float2 turned = float2(world.x * turn.x - world.y * turn.y, world.x * turn.y + world.y * turn.x);
    float2 home = floor(turned / cell), at = home + seed;
    share *= 5.2 * smoothstep(0.35, 0.8, GustNoise(home * cell / 47.0 + 3.3));
    float reach = cell * lerp(0.08, 0.26, GustHash(at + 3.17) * GustHash(at + 8.3)), thick = 0.12 + 0.1 * reach;
    if (GustHash(at + 7.31) >= share * cell * cell / (reach * thick * 2.4)) return 0.0;
    float2 off = turned - (home + 0.5 + (0.5 - reach / cell) * (2.0 * float2(GustHash(at + 19.7), GustHash(at + 43.1)) - 1.0)) * cell;
    off = float2(off.x * turn.x + off.y * turn.y, -off.x * turn.y + off.y * turn.x);
    float2 way = normalize(_SeaWind.xy + float2(1e-4, 0.0) + 0.35 * (GustHash(at + 61.3) - 0.5) * float2(-_SeaWind.y, _SeaWind.x));
    float along = dot(off, way), across = off.x * way.y - off.y * way.x;
    float wide = max(abs(dot(dx, way)), abs(dot(dy, way))), wideAcross = max(abs(dx.x * way.y - dx.y * way.x), abs(dy.x * way.y - dy.y * way.x));
    float2 own = float2(seed + home.x * 1.37, home.y * 1.91);
    float bend = GustNoise(float2(across * 1.3 / reach, own.x)) - 0.5, jag = GustNoise(float2(across * 2.9, own.y)) - 0.5;
    float bowed = along + reach * 0.45 * bend + 0.3 * jag;
    float pieces = smoothstep(0.25, 0.75, GustNoise(float2(across * 1.6 + 9.1, own.x + own.y))) * 2.0;
    float body = thick * saturate(1.3 * (1.0 - across * across / (reach * reach))) * lerp(1.0, pieces, saturate(1.6 - wideAcross));
    float seen = max(body, 0.6 * wide);
    float age = frac(_EffectTime / TornCapLives + GustHash(at + 77.7));
    float alive = smoothstep(0.0, 0.08, age) * (1.0 - smoothstep(0.3, 0.75, age));
    float top = saturate(1.5 - abs(bowed) / max(seen, 1e-3)) * saturate(body / max(seen, 1e-3)) * step(abs(across), reach * 1.08);
    float sides = saturate(1.0 - across * across / (reach * reach)), comb = GustNoise(float2(across * 2.2 + 3.7, own.y + along * 0.12));
    float tail = saturate(-bowed / 0.8) * exp(min(bowed, 0.0) / (0.9 * reach)) * sides * sides * lerp(0.4, smoothstep(0.3, 0.9, comb), saturate(1.6 - wideAcross)) * 0.42;
    return max(top, tail) * alive;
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
    float specks = lerp(TornSpecksIn(world, whole, cover), TornSpecksIn(world, whole + 1.0, cover), smoothstep(0.0, 1.0, level - whole));
    return lerp(specks, cover, smoothstep(3.0, 12.0, major / sqrt(area)));
}

float TornCaps(float2 world, float2 dx, float2 dy, float cover)
{
    float footprint = max(length(dx), length(dy)), afar = smoothstep(2.0, 6.0, footprint);
    float caps = 0.0;
    [branch] if (afar < 1.0)
        caps = max(TornCapIn(world, dx, dy, 5.3, float2(0.94, 0.342), 0.15 * cover, 5.0), max(TornCapIn(world, dx, dy, 9.7, float2(0.5, 0.866), 0.4 * cover, 71.0), TornCapIn(world, dx, dy, 19.3, float2(-0.174, 0.985), 0.45 * cover, 131.0)));
    [branch] if (afar > 0.0) caps = lerp(caps, TornSpecks(world, dx, dy, cover), afar);
    return caps;
}

float3 TornFoam(float2 still, float4 kept, half3 light, half3 color, out float cover)
{
    cover = 0.0;
    float2 dx = ddx(still), dy = ddy(still);
    [branch] if (max(max(kept.x, kept.y), max(kept.z, kept.w)) < 0.004) return color;

    TornPattern bend = TornAlong(still, dx, dy, float2(61.0, 23.0), 0.17);
    float2 bent = still + bend.height * 0.9 * float2(-_SeaStreakA.y, _SeaStreakA.x);
    TornPattern broad = TornAlong(bent, dx, dy, float2(34.0, 5.3), 0.0);
    TornPattern thin = TornAlong(bent, dx, dy, float2(21.0, 1.9), 0.43);
    TornPattern hairs = TornAlong(bent, dx, dy, float2(11.0, 0.7), 0.83);
    TornPattern rags = TornAlong(bent, dx, dy, float2(3.1, 4.7), 0.71);
    TornPattern crumbs = TornAlong(still, dx, dy, float2(0.83, 1.1), 0.29);

    float froth = 0.0, finest = max(length(dx), length(dy));
    [branch] if (finest < 0.06)
    {
        float cells = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, still / 1.7, dx / 1.7, dy / 1.7).g, holes = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, still.yx / 5.9, dx.yx / 5.9, dy.yx / 5.9).g;
        TornPattern fine = TornAlong(still, dx, dy, float2(0.31, 0.23), 0.57);
        froth = ((0.44 - cells) * 1.1 + (0.44 - holes) * 1.5 + 0.35 * fine.height) * (1.0 - smoothstep(0.02, 0.06, finest));
    }

    float stain = saturate(kept.z * 1.1) * (0.75 + 0.25 * saturate(broad.height + 0.5));
    color = lerp(color, TornStain * light, 0.5 * stain);

    float lying = saturate(kept.x / 0.9);
    float patches = 0.62 * broad.height + 0.42 * thin.height + 0.5 * rags.height + 0.32 * crumbs.height + 0.9 * froth;
    float patchLost = 0.25 * broad.lost + 0.2 * thin.lost + 0.3 * rags.lost + 0.25 * crumbs.lost;
    float old = TornCover(patches, lerp(1.8, 0.0, sqrt(lying)), 0.75 + 1.3 * patchLost) * smoothstep(0.02, 0.35, kept.x) * 0.55;

    float dragged = saturate(kept.y / 0.8);
    float lines = 0.4 * broad.height + 0.8 * thin.height + 0.7 * hairs.height + 0.1 * crumbs.height + 0.28 * froth;
    float linesLost = 0.25 * broad.lost + 0.45 * thin.lost + 0.3 * hairs.lost;
    float streaks = TornCover(lines, lerp(1.7, 0.15, sqrt(dragged)), 0.8 + 1.3 * linesLost) * smoothstep(0.03, 0.4, kept.y) * 0.82;

    float breaking = smoothstep(0.08, 0.75, kept.w);
    float ragged = 0.45 * thin.height + 0.7 * rags.height + 0.45 * crumbs.height + 1.1 * froth;
    float raggedLost = 0.25 * thin.lost + 0.45 * rags.lost + 0.3 * crumbs.lost;
    float crest = TornCover(ragged, lerp(1.8, -1.0, breaking), 0.4 + 1.6 * raggedLost) * smoothstep(0.05, 0.3, kept.w);

    float soft = 1.0 - (1.0 - old) * (1.0 - streaks);
    half3 grey = lerp(TornGrey, TornStreak, dragged);
    color = lerp(color, grey * light, soft);
    color = lerp(color, TornWhite * light * (1.0 - 0.22 * saturate(0.4 - 0.7 * froth - 0.2 * rags.height)), crest);
    cover = 1.0 - (1.0 - soft) * (1.0 - crest);
    return color;
}

#endif
