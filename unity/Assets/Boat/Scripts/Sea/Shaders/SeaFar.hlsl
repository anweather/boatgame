// The sea's far water (F07, D20): what water past the near water's reach is drawn with, from the world and never from the screen: a far flash's light under its cloud, the whitecaps too far off to see a crest break, how far the eye's ray is taken to go into water the near water's sums do not reach, and from high up the waves the mesh is too coarse to carry, drawn as a pattern from the same sums (F23, FarWaves.cs).
#ifndef BOAT_SEA_FAR_INCLUDED
#define BOAT_SEA_FAR_INCLUDED

static const float FarWhiteMost = 0.35, FarWaterAlong = 10000.0;

float4 _SeaFarWaves;
float4 _SeaFarA[16];
float4 _SeaFarB[16];
float4 _SeaFarCaps;
float4 _SeaFarPixels;
static const float FarRoughKept = 0.25;

float FarWavesShare()
{
    return _SeaFarWaves.w * smoothstep(_SeaFarWaves.y, _SeaFarWaves.z, _WorldSpaceCameraPos.y - _SeaLevel);
}

float2 FarWaves(float2 rest, float2 dx, float2 dy, float3 look, float low, out float crest, out float drawnSlopes)
{
    crest = 0.0;
    drawnSlopes = 0.0;
    float2 slope = 0.0;
    int count = (int)_SeaFarWaves.x;
    float spread = dot(dx, dx) + dot(dy, dy), area = dx.x * dy.y - dx.y * dy.x;
    float finest = sqrt(max(0.5 * (spread - sqrt(max(spread * spread - 4.0 * area * area, 0.0))), 1e-8));
    [branch] if (count == 0 || _SeaFarB[0].y < _SeaFarPixels.x * finest) return slope;
    float spacing = SeaSpacing(rest);
    float other = look.y, swells = look.z;
    float shortest = _SeaFarPixels.x * finest, carried = 4.0 * spacing;
    float2 dxk = float2(dx.x, dy.x), dyk = float2(dx.y, dy.y);
    for (int j = 0; j < count; j++)
    {
        float4 A = _SeaFarA[j], B = _SeaFarB[j];
        if (B.y < shortest) break;
        if (B.y >= carried) continue;
        float2 along = A.x * dxk + A.y * dyk;
        float drawn = saturate((B.y * rsqrt(max(dot(along, along), 1e-6)) - _SeaFarPixels.x) * _SeaFarPixels.y) - saturate((B.y / spacing - 2.0) * 0.5);
        if (drawn <= 0.0) continue;
        float a = A.w * drawn * (B.z > 0.5 ? swells : low);
        float t = frac(A.z * dot(A.xy, rest) * 0.15915494 - B.x * 0.15915494);
        float2 x = float2(t, frac(t + 0.25)) * 2.0 - 1.0;
        float2 y = 4.0 * x * (1.0 - abs(x));
        y = -(0.225 * (y * abs(y) - y) + y);
        float s = y.x, c = y.y;
        if (other > 0.0) SeaSeamTurn((int)B.w, other, c, s);
        float ak = a * A.z;
        slope += A.xy * (ak * c);
        crest += a * s;
        drawnSlopes += 0.5 * ak * ak;
    }
    float rough = look.x;
    crest *= rough;
    drawnSlopes *= rough * rough;
    return slope * rough;
}

float FarCapsIn(float2 world, float level, float share)
{
    float side = _SeaFarCaps.x * exp2(level);
    float2 at = floor(world / side) + level * 17.13;
    float cells = 2.0 * exp2(2.0 * level), mean = cells * share;
    float z = (GustHash(at + 5.1) + GustHash(at + 9.4) + GustHash(at + 1.7) - 1.5) * 2.0;
    return max(mean + z * sqrt(mean * (1.0 - share)), 0.0) / cells;
}

float FarCapsAfar(float2 world, float area, float share)
{
    float level = clamp(0.5 * log2(max(area, 1e-4)) - log2(_SeaFarCaps.x), 0.0, 12.0);
    float whole = floor(level);
    return lerp(FarCapsIn(world, whole, share), FarCapsIn(world, whole + 1.0, share), smoothstep(0.0, 1.0, level - whole));
}

float2 FarCapIn(float2 world, float cell, float radius, float share, float2 way, float2 turn, float seed)
{
    float2 turned = float2(world.x * turn.x - world.y * turn.y, world.x * turn.y + world.y * turn.x);
    float2 home = floor(turned / cell), at = home + seed;
    if (GustHash(at + 7.31) >= share) return float2(9.0, 0.0);
    float size = 0.5 + GustHash(at + 3.17);
    float room = 0.5 - 1.5 * radius * size / cell;
    float2 off = turned - (home + 0.5 + room * (2.0 * float2(GustHash(at + 19.7), GustHash(at + 43.1)) - 1.0)) * cell;
    off = float2(off.x * turn.x + off.y * turn.y, -off.x * turn.y + off.y * turn.x);
    float2 r = float2(dot(off, way) / 0.6, (off.x * way.y - off.y * way.x) / 1.5) / (radius * size);
    return float2(dot(r, r), 0.4 + 0.45 * GustHash(at + 61.3));
}

float FarCaps(float2 world, float2 wind, float2 dx, float2 dy, float cover, float crest)
{
    float cell = _SeaFarCaps.x, radius = _SeaFarCaps.y;
    float footprint = max(length(dx), length(dy));
    float share = min(cover * _SeaFarCaps.z, _SeaFarCaps.w), beyond = max(cover - share / _SeaFarCaps.z, 0.0);
    float afar = smoothstep(0.5 * radius, 2.0 * radius, footprint);
    float far = 0.0, cap = 0.0;
    [branch] if (afar > 0.0) far = FarCapsAfar(world, abs(dx.x * dy.y - dx.y * dy.x), share) / _SeaFarCaps.z;
    [branch] if (afar < 1.0)
    {
        float2 way = normalize(wind + float2(1e-4, 0.0));
        float2 c0 = FarCapIn(world, cell, radius, share, way, float2(1.0, 0.0), 0.0);
        float2 c1 = FarCapIn(world, cell * 0.87, radius, share, way, float2(0.766, 0.643), 113.0);
        float2 nearest = c1.x < c0.x ? c1 : c0;
        [branch] if (nearest.x < 1.7)
        {
            float edge = nearest.x + 0.9 * (GustNoise(world / (0.6 * radius)) - 0.5) + 0.45 * (GustNoise(world / (0.23 * radius) + 31.7) - 0.5);
            cap = saturate((1.0 - edge) * 1.6) * nearest.y;
        }
        cap *= lerp(0.35, 1.0, smoothstep(-0.5, 0.6, crest));
    }
    return lerp(cap, far, afar) + beyond;
}

float FarFlashAlong(float3 ray, out float glow)
{
    glow = 0.0;
    float kept = _SeaFarFlash.w;
    if (kept <= 0.001) return 0.0;
    float2 toFlash = _SeaFarFlash.xz - _WorldSpaceCameraPos.xz;
    float away = max(length(toFlash), 1.0);
    float across = acos(clamp(dot(normalize(ray.xz + 1e-6), toFlash / away), -1.0, 1.0));
    float aside = 1.0 - smoothstep(FarFlashCloudInner / away, FarFlashCloudOuter / away, across);
    glow = kept * FarFlashGlow * aside;
    return saturate(kept * 4.0) * (1.0 - smoothstep(FarFlashBelow, FarFlashGone, ray.y));
}

float FarWhiteCover(float wind, float glancing)
{
    return min(3.84e-6 * pow(max(wind, 0.0), 3.41) * (1.0 + 1.5 * glancing), FarWhiteMost);
}

static const float FarWhiteCrestFrom = 0.3, FarWhiteCrestFull = 1.1, FarWhiteOnCrests = 1.6;

float OnFarCrests(float crest)
{
    float fromHigh = smoothstep(_SeaFarWaves.y, _SeaFarWaves.z, _WorldSpaceCameraPos.y - _SeaLevel);
    return lerp(smoothstep(FarWhiteCrestFrom, FarWhiteCrestFull, crest) * FarWhiteOnCrests, 1.0, fromHigh);
}

float FarWhite(float wind, float lumps, float seenFrom)
{
    return FarWhiteCover(wind, 1.0) * (0.4 + 1.2 * lumps) * saturate((seenFrom - 350.0) / 700.0);
}

#endif
