// The combed cirrus (#1491, drawn anew in #1518; -cirrus-combed, CirrusCombed.cs, its threads CirrusWisps.cs): fine threads of falling ice lying
// level at CirrusHeight, combed one way, in one or two loose bands. How much of the sky they take is the weather's word (_CirrusCover over
// CirrusBare: nothing at all on a fair day): strands as a front draws near, then a veil. The blue is seen through all of it.
#ifndef BOAT_COMBED_CIRRUS
#define BOAT_COMBED_CIRRUS

static const float2 ThreadTile = float2(60000.0, 30000.0), ThreadOver = float2(45000.0, 22500.0), ThreadOverAt = float2(0.37, 0.61);
static const float2 BandSize = float2(120000.0, 30000.0), PatchSize = float2(30000.0, 12000.0), BandFrays = float2(60000.0, 22000.0), SwaySize = float2(120000.0, 120000.0);
static const float CirrusBare = 0.3, CirrusSpan = 0.55, StrandsFrom = 0.04, StrandsWhole = 0.3, VeilFrom = 0.5, VeilWhole = 0.95;
static const float BandSoft = 0.38, BandFew = 0.6, BandMany = 0.14, PatchShare = 0.4, Sway = 9000.0;
static const float StrandDepth = 0.36, OverDepth = 0.24, VeilDepth = 0.16, ThreadMost = 0.36, NoonKept = 0.5;
static const float LineGone = 0.03, LineWhole = 0.22;
static const float CombedWhite = 1.4, CombedNoon = 2.4, CombedLingers = 0.6, CombedWhiteFrom = 0.3, CombedWhiteWhole = 0.7;

TEXTURE2D(_CirrusWisps); SAMPLER(sampler_CirrusWisps);

float WispHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.x);
}

float ClumpNoise(float2 p, float2 period)
{
    float2 i = floor(p), f = p - i, s = f * f * (3.0 - 2.0 * f);
    float2 j = i + 1.0;
    i -= period * floor(i / period);
    j -= period * floor(j / period);
    float a = WispHash(float2(i.x, i.y) + 0.37), b = WispHash(float2(j.x, i.y) + 0.37);
    float c = WispHash(float2(i.x, j.y) + 0.37), e = WispHash(float2(j.x, j.y) + 0.37);
    return lerp(lerp(a, b, s.x), lerp(c, e, s.x), s.y);
}

float2 Threads(float2 p, float2 tile, float2 x, float2 y)
{
    return SAMPLE_TEXTURE2D_GRAD(_CirrusWisps, sampler_CirrusWisps, p / tile, x / tile, y / tile).rg;
}

float CombedCirrus(float3 d, bool fine)
{
    float thick = saturate((_CirrusCover - CirrusBare) / CirrusSpan), high = CirrusHeight - _WorldSpaceCameraPos.y;
    [branch] if (thick <= StrandsFrom || d.y < LineGone || high <= 0.0) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x);
    float2 flat = float2(dot(d.xz, along), dot(d.xz, side)), away = flat / max(length(flat), 1e-4);
    float2 p = float2(dot(_WorldSpaceCameraPos.xz, along), dot(_WorldSpaceCameraPos.xz, side)) + _CirrusGrid.xy + flat * (high / d.y);
    float veil = smoothstep(VeilFrom, VeilWhole, thick);
    p.y += (ClumpNoise(p / SwaySize + 0.5, CirrusGridPeriod / SwaySize) - 0.5) * 2.0 * Sway;
    float patches = ClumpNoise(p / PatchSize + 0.5, CirrusGridPeriod / PatchSize);
    float2 frayed = p + (patches - 0.5) * BandFrays;
    float band = ClumpNoise(frayed / BandSize + 0.5, CirrusGridPeriod / BandSize) * (1.0 - PatchShare) + patches * PatchShare;
    float edge = lerp(BandFew, BandMany, smoothstep(StrandsFrom, VeilWhole, thick));
    float here = lerp(smoothstep(edge - BandSoft * 0.5, edge + BandSoft, band), 1.0, veil * 0.6) * smoothstep(StrandsFrom, StrandsWhole, thick);
    [branch] if (here <= 0.0) return 0.0;
    float spread = high / d.y * SkyPixelSpread * (fine ? 1.0 : 4.0);
    float2 x = away * (spread / d.y), y = float2(-away.y, away.x) * spread;
    float2 one = Threads(p, ThreadTile, x, y), two = fine ? Threads(p + ThreadOverAt * ThreadOver, ThreadOver, x, y) : one;
    float depth = lerp(1.0, NoonKept, smoothstep(0.1, 0.5, _SunDirection.y)) * here * (one.r * StrandDepth + two.r * OverDepth) + veil * VeilDepth * (0.4 + one.g + two.g);
    return ThreadMost * (1.0 - exp(-depth / ThreadMost)) * smoothstep(LineGone, LineWhole, d.y);
}

float3 CirrusSunlight(float3 d, float3 sun);

float3 CombedLight(float3 d, float3 sun)
{
    float3 above = float3(sun.x, sun.y < 0.0 ? sun.y * CombedLingers : sun.y, sun.z);
    float3 sunlight = CirrusSunlight(d, above);
    float high = smoothstep(CombedWhiteFrom, CombedWhiteWhole, sun.y);
    return lerp(sunlight, dot(sunlight, Lum), high) * lerp(CombedWhite, CombedNoon, high) + _AmbientTop * 0.5;
}

#endif
