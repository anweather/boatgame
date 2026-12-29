// The high thin cloud as one wide soft sheet (-cirrus-sheet, CirrusSheet.cs, #1814), its tile CirrusSmoke.cs: the smoke, the ripples, the folds and the torn streaks. The tile is laid twice,
// each time turned by whole numbers of the grid's period (SheetBroad, SheetFine) so that it never jumps where the drift wraps, and the fine one is pushed about by the broad one, so no repeat
// is seen. How much of the sky it takes, and how thick it lies, is the weather's word (_CirrusCover, as CombedCirrus.hlsl reads it). Light through ice is thrown forward: nearly white round the
// sun, a cool white away from it, and grey where the sheet is so thick that little comes through.
#ifndef BOAT_CIRRUS_SHEET
#define BOAT_CIRRUS_SHEET

static const float2 SheetBroad = float2(6.0, 1.0), SheetFine = float2(9.0, -14.0), SheetWide = float2(90000.0, 60000.0);
static const float SheetPushed = 0.045, SheetFineShare = 0.36, SheetSpread = 0.7, SheetFew = 0.52, SheetMany = 1.03, SheetSoft = 1.2, SheetVeil = 0.16;
static const float SheetThin = 0.95, SheetThick = 1.9, SheetFolds = 0.7, SheetRipples = 0.2, SheetStreaks = 0.1, SheetSlant = 0.3, SheetSmoky = 0.45;
static const float SheetForward = 0.8, SheetForwardShare = 0.075, SheetWideLobe = 0.35, SheetWideShare = 0.18;
static const float SheetAround = 0.52, SheetThrough = 0.95, SheetBounced = 0.1, SheetSky = 0.8, SheetDims = 0.3, SheetDuskThick = 0.6;

TEXTURE2D(_CirrusSmoke); SAMPLER(sampler_CirrusSmoke);

float2 SheetTurned(float2 p, float2 turns)
{
    return float2(p.x * turns.x + p.y * turns.y, p.y * turns.x - p.x * turns.y) / CirrusGridPeriod;
}

float4 SheetRead(float2 uv, float2 turns, float2 x, float2 y)
{
    return SAMPLE_TEXTURE2D_GRAD(_CirrusSmoke, sampler_CirrusSmoke, uv, SheetTurned(x, turns), SheetTurned(y, turns));
}

float SheetDepth(float3 d, bool fine)
{
    float thick = saturate((_CirrusCover - CirrusBare) / CirrusSpan), high = CirrusHeight - _WorldSpaceCameraPos.y;
    [branch] if (thick <= StrandsFrom || d.y < LineGone || high <= 0.0) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x);
    float2 flat = float2(dot(d.xz, along), dot(d.xz, side)), away = flat / max(length(flat), 1e-4);
    float2 p = float2(dot(_WorldSpaceCameraPos.xz, along), dot(_WorldSpaceCameraPos.xz, side)) + _CirrusGrid.xy + flat * (high / d.y);
    float spread = high / d.y * SkyPixelSpread * (fine ? 1.0 : 4.0);
    float2 x = away * (spread / d.y), y = float2(-away.y, away.x) * spread;
    float4 broad = SheetRead(SheetTurned(p, SheetBroad), SheetBroad, x, y), near = broad;
    [branch] if (fine) near = SheetRead(SheetTurned(p, SheetFine) + (broad.xz - 0.5) * SheetPushed, SheetFine, x, y);
    float patches = ClumpNoise(p / SheetWide + 0.5, CirrusGridPeriod / SheetWide) - 0.5;
    float share = lerp(SheetFew, SheetMany, thick) + patches * SheetSpread * (1.0 - 0.5 * thick);
    float body = saturate((lerp(broad.r, near.r, SheetFineShare) - 1.0 + share) / SheetSoft);
    float lies = body * body * (3.0 - 2.0 * body) * lerp(SheetThin, SheetThick, thick);
    float depth = lies * (1.0 + SheetSmoky * (near.r * 2.0 - 1.0)) * (1.0 + SheetFolds * (broad.b * 2.0 - 1.0)) * (1.0 + SheetRipples * (near.g * 2.0 - 1.0))
        + SheetStreaks * near.a * saturate(body * 3.0) + SheetVeil * thick * broad.b;
    return depth * (1.0 + SheetSlant * (1.0 - d.y)) * smoothstep(StrandsFrom, StrandsWhole, thick) * smoothstep(LineGone, LineWhole, d.y);
}

float SheetCover(float3 d, bool fine)
{
    return 1.0 - exp(-SheetDepth(d, fine));
}

float3 SheetSeen(float3 d, float3 sun, float3 sky)
{
    float depth = SheetDepth(d, true);
    [branch] if (depth <= 0.0) return sky;
    float left = exp(-depth), cover = 1.0 - left, mu = dot(d, sun), high = smoothstep(CombedWhiteFrom, CombedWhiteWhole, sun.y);
    float3 above = float3(sun.x, sun.y < 0.0 ? sun.y * CombedLingers : sun.y, sun.z), light = SunAt(CirrusHeight, above);
    light = lerp(light, dot(light, Lum), high);
    float thrown = SheetAround + SheetForwardShare * Phase(mu, SheetForward) + SheetWideShare * Phase(mu, SheetWideLobe);
    float3 lit = light * (thrown * depth * exp(-SheetThrough * depth) + SheetBounced * cover * exp(-SheetDims * depth)) + _AmbientTop * (SheetSky * cover);
    [branch] if (_Afterglow.x > 0.0) lit = lerp(lit, GlowOnHigh(d, sun, CirrusHeight) * (cover * lerp(1.0, SheetDuskThick, 1.0 - exp(-0.5 * depth))), _Afterglow.x);
    return sky * left + lit;
}

#endif
