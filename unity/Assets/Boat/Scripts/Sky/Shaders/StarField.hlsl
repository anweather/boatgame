// The stars' places (D15, Sky.cs): a star in some cells of two sheets laid on a cube round the turning sky, and the pole star and its three pointers (NightStars' plan, H03), each fixed by the seed; the sky draws them, the glass sea finds them again along its mirrored ray.
#ifndef BOAT_STAR_FIELD_INCLUDED
#define BOAT_STAR_FIELD_INCLUDED

float4 _Night;
float3 _NightGlow;

float3 NightGlowAt(float3 d)
{
    return _NightGlow * (1.0 - 0.5 * saturate(d.y)) * _Night.x;
}
float3 _StarTurnX, _StarTurnY, _StarTurnZ;
float4 _PoleStar, _StarPointer0, _StarPointer1, _StarPointer2;

static const float StarCellsCoarse = 11.0, StarShareCoarse = 0.5, StarCellsFine = 42.0, StarShareFine = 0.55;
static const float StarSmallest = 0.0016, StarCoarseLarger = 1.3, StarFigureWidth = 1.3, StarSeenWide = 0.0027;

float3 StarHash(float2 cell, float face)
{
    float3 p = float3(cell, face * 17.0 + _Night.z);
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.xxy + p.yxx) * p.zyx);
}

float3 ToStars(float3 d)
{
    return float3(dot(_StarTurnX, d), dot(_StarTurnY, d), dot(_StarTurnZ, d));
}

float3 FromStars(float3 s)
{
    return s.x * _StarTurnX + s.y * _StarTurnY + s.z * _StarTurnZ;
}

void StarFace(float3 s, out float2 uv, out float face)
{
    float3 a = abs(s);
    if (a.x >= a.y && a.x >= a.z) { uv = s.yz / a.x; face = s.x > 0.0 ? 0.0 : 1.0; }
    else if (a.y >= a.z) { uv = s.xz / a.y; face = s.y > 0.0 ? 2.0 : 3.0; }
    else { uv = s.xy / a.z; face = s.z > 0.0 ? 4.0 : 5.0; }
}

float3 StarOffFace(float2 uv, float face)
{
    float side = fmod(face, 2.0) < 0.5 ? 1.0 : -1.0;
    if (face < 1.5) return normalize(float3(side, uv.x, uv.y));
    if (face < 3.5) return normalize(float3(uv.x, side, uv.y));
    return normalize(float3(uv.x, uv.y, side));
}

bool StarInCell(float2 uv, float face, float cells, float share, out float2 off, out float3 h)
{
    float2 g = (uv * 0.5 + 0.5) * cells;
    h = StarHash(floor(g), face);
    off = (frac(g) - (0.2 + 0.6 * h.xy)) * 2.0 / cells;
    return h.z <= share;
}

float3 FigureStar(float3 s, float4 star, float size)
{
    float c = dot(s, star.xyz);
    if (c <= 0.0) return 0.0;
    float off = (1.0 - c * c) / (c * c);
    float wide = size * StarFigureWidth;
    return float3(0.9, 0.95, 1.0) * star.w * exp(-off / (wide * wide));
}

float3 FigureStars(float3 s, float size)
{
    return FigureStar(s, _PoleStar, size) + FigureStar(s, _StarPointer0, size) + FigureStar(s, _StarPointer1, size) + FigureStar(s, _StarPointer2, size);
}

#ifdef STARS_MANY
#include "ManyStars.hlsl"
#endif

#endif
