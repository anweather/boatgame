// The clear evening (-clear-evening, ClearEvening.cs, #1814): the sky's colour and the clouds' light from the sun on the sea's line to the night, as the user's photographs of 28 December 2026 have
// them. The sky stays blue to near the line, pale low down, yellow at the sun's place alone; away from the sun a quiet grey-violet band climbs as the earth's shadow does. The clouds alone are
// rose and peach, grey-mauve where they are thick or in the shadow, and never a dark purple; the small high tufts the sun has left let the sky behind them through, so no dark specks stand low.
// Afterglow.hlsl lays it over the violet evening by the share the weather gives it (_Afterglow.w).
#ifndef BOAT_CLEAR_EVENING
#define BOAT_CLEAR_EVENING

static const float3 ClearLine = float3(0.7454, 0.6724, 0.5776);
static const float3 ClearLow = float3(0.5583, 0.5841, 0.6038);
static const float3 ClearMiddle = float3(0.2346, 0.2874, 0.3916);
static const float3 ClearHigh = float3(0.0723, 0.1022, 0.1981);
static const float3 ClearTop = float3(0.0482, 0.0685, 0.1500);
static const float3 ClearAwayLine = float3(0.2159, 0.1946, 0.2159);
static const float3 ClearAwayBelt = float3(0.5520, 0.5149, 0.5149);
static const float3 ClearAwayLow = float3(0.5395, 0.5711, 0.5583);
static const float3 ClearAwayMiddle = float3(0.2705, 0.3467, 0.4342);
static const float3 ClearAwayHigh = float3(0.1119, 0.1714, 0.2462);
static const float3 ClearSunsPlace = float3(0.9734, 0.4678, 0.1620);
static const float3 ClearRose = float3(0.8388, 0.4342, 0.4125);
static const float3 ClearRoseAway = float3(0.7682, 0.5029, 0.4793);
static const float3 ClearPeach = float3(0.8714, 0.3515, 0.2542);
static const float3 ClearPale = float3(0.9734, 0.6308, 0.5647);
static const float3 ClearMauve = float3(0.3419, 0.2232, 0.2542);
static const float3 ClearMauveAway = float3(0.4508, 0.2789, 0.2831);
static const float3 ClearDull = float3(0.1620, 0.1590, 0.2232);
static const float ClearFades = 0.1, ClearFadesFrom = 1.0, ClearGoes = 0.42, ClearGoesFrom = 3.5, ClearSkin = 0.9, ClearPlaceRise = 2.6, ClearPlaceWide = 40.0;
static const float ClearBand = 1.4, ClearBandClimbs = 1.1, ClearPlaceGoes = 0.6, ClearPlaceGoesFrom = 2.5;
static const float ClearSmallInShade = 0.95, ClearSmallFrom = 5000.0, ClearSmallTill = 5350.0;
static const float ClearLumpSize = 4800.0, ClearLumpStep = 220.0, ClearLumpRise = 0.45, ClearLumpSoft = 0.0001, ClearReliefShown = 1.5, ClearUnderKept = 0.1, ClearUnderTill = 0.6;

float ClearDims()
{
    return exp2(-ClearFades * max(_Afterglow.y - ClearFadesFrom, 0.0) - ClearGoes * max(_Afterglow.y - ClearGoesFrom, 0.0)) * _Afterglow.z;
}

float3 ClearSky(float3 air, float toward, float up)
{
    float low = smoothstep(1.0, 6.5, up), middle = smoothstep(4.0, 20.0, up), high = smoothstep(14.0, 44.0, up), top = smoothstep(40.0, 85.0, up);
    float3 sunward = lerp(lerp(lerp(ClearLine, ClearLow, low), ClearMiddle, middle), ClearHigh, high);
    float shadow = ClearBand + ClearBandClimbs * _Afterglow.y;
    float3 away = lerp(ClearAwayLine, ClearAwayBelt, smoothstep(shadow - 1.5, shadow + 3.0, up));
    away = lerp(lerp(lerp(away, ClearAwayLow, smoothstep(shadow, shadow + 5.0, up)), ClearAwayMiddle, middle), ClearAwayHigh, high);
    float3 sky = lerp(lerp(away, sunward, smoothstep(0.1, 0.75, toward)), ClearTop, top);
    float place = pow(toward, ClearPlaceWide) * exp(-up * up / (ClearPlaceRise * ClearPlaceRise));
    place *= exp2(-ClearPlaceGoes * max(_Afterglow.y - ClearPlaceGoesFrom, 0.0));
    return lerp(sky, ClearSunsPlace, place) * ClearDims();
}

float3 ClearOnHigh(float3 d, float toward, float reached)
{
    float3 lit = lerp(ClearPale, lerp(ClearRose, ClearPeach, 1.0 - smoothstep(0.08, 0.35, d.y)), smoothstep(0.15, 0.7, toward));
    return lerp(ClearDull, lit, reached) * ClearDims();
}

float3 ClearOnHighThick(float3 d, float toward, float reached, float thin, float glows)
{
    float low = 1.0 - smoothstep(0.08, 0.35, d.y), near = smoothstep(0.15, 0.7, toward);
    float3 lit = lerp(lerp(ClearRoseAway, ClearRose, near), ClearPeach, low * near), body = lerp(ClearMauveAway, ClearMauve, near);
    float3 seen = lerp(lerp(body, lit, thin), ClearPale, glows);
    return lerp(ClearDull, seen, reached) * ClearDims();
}

float ClearLumps(float3 q, float lod)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / ClearLumpSize, lod).r;
}

float ClearRelief(float3 p, float3 sun, float dist)
{
    float3 q = float3(p.x + _CloudWind.x + _CloudBy.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z);
    float3 way = float3(sun.x, ClearLumpRise, sun.z) * ClearLumpStep;
    float lod = max(log2(dist * ClearLumpSoft), 0.0);
    return ClearLumps(q, lod) - ClearLumps(q + way, lod);
}

float3 ClearOnCloud(float3 d, float3 sun, float3 p, float dist, float toward, float open, float highIn, float reached, float storm)
{
    float3 body = lerp(ClearMauveAway, ClearMauve, smoothstep(0.1, 0.8, toward)) * lerp(0.8, 1.1, highIn);
    float3 lit = lerp(ClearPale, ClearPeach, smoothstep(0.2, 0.9, toward));
    body = lerp(ClearDull, body, 0.35 + 0.65 * reached);
    float faces = saturate(open * 1.25) * lerp(ClearUnderKept, 1.0, smoothstep(0.0, ClearUnderTill, highIn)) + ClearReliefShown * ClearRelief(p, sun, dist);
    float3 seen = lerp(body, lit, saturate(faces) * reached) * (1.0 - 0.5 * storm) * ClearDims();
    float small = step(ClearSmallFrom, p.y) * step(p.y, ClearSmallTill) * (1.0 - storm) * (1.0 - reached) * smoothstep(0.4, 0.9, open);
    [branch] if (small > 0.0) seen = lerp(seen, ClearSky(0.0, toward, degrees(asin(saturate(d.y)))) * ClearSmallInShade, small);
    return seen;
}

#endif
