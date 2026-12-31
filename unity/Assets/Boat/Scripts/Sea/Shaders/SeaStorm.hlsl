// The sea before and under a storm (#1725, -storm-on-the-sea; StormOnTheSea.cs hands it the storms): the water in a storm's shade is slate and has lost the sky's light the cloud
// hides; what it mirrors of a storm is the storm, met from where the water lies and not from the eye; the cold wind that runs out ahead of the rain lays a dark rough line on it, by
// the weather's own edge (GustFront.Share, said here for a pixel), and behind the line the sea of that wind; rain between the eye and the water hides it, a pale foot where it
// strikes, and near by it is stippled and its small waves beaten down. Compiled in (SEA_MET, LooksCompiled) only while something of the kind is about: else every answer is a constant.
#ifndef BOAT_SEA_STORM
#define BOAT_SEA_STORM

struct StormSea
{
    float sunLeft, skyLeft, level, front, line_, rough, caps, shut, rain, through, calmed;
    float2 stipple;
    float crown;
};

StormSea NoStorm()
{
    StormSea s;
    s.sunLeft = s.skyLeft = s.through = s.calmed = 1.0;
    s.level = s.front = s.line_ = s.rough = s.caps = s.shut = s.rain = s.crown = 0.0;
    s.stipple = 0.0;
    return s;
}

#ifdef SEA_MET
#include "../../Sky/Shaders/StormShade.hlsl"

float4 _SeaBlow[4], _SeaBlowWay[4], _SeaBlowForce[4];
float4 _SeaBlowNumbers, _SeaStorm;

static const float RoofFrom = 0.45, RoofGone = 2.3, RoofTakes = 0.72, ShadeRags = 0.07, ShadeRagsWide = 1300.0, SunLeftLeast = 0.03;
static const float LineRags = 80.0, LineRagsWide = 130.0, LineWhole = 55.0, LineHolds = 260.0, LineEases = 700.0, LineAfter = 0.35;
static const float RainFrom = 0.3, RainWhole = 0.8, RainHides = 0.0011, RainSide = 0.25, RainNarrower = 0.89, RainFootPale = 0.34, RainFootWithin = 1500.0;
static const float RainFlattens = 0.45, RainStills = 0.6, DropsWithin = 45.0, DropsCell = 0.42, DropsSlope = 0.55, DropsAlong = 2.3;
static const half3 StormGreys = half3(0.2126, 0.7152, 0.0722), StormSlate = half3(0.88, 1.0, 1.12);
static const float GreysMirrored = 0.85, GreysWater = 0.55;
static const half3 FlashTint = half3(0.72, 0.82, 1.0);
static const float FlashNear = 2200.0, FlashSpreads = 0.3, FlashMirrored = 1.3;
static const float WavesSeen = 0.85, WavesSeenBright = 1.15;
static const float MirrorSoft = 0.45, MirrorDark = 0.75, MirrorDarkSmooth = 0.15, LineDark = 0.62, SheenMost = 0.8, SheenFrom = 3.0, SheenWhole = 60.0, MirrorLowest = 0.02, LineLeast = 0.003;

float StormSkyLeft(float2 xz)
{
    float left = 1.0;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
        left *= 1.0 - RoofTakes * _StormAfar[k].w * (1.0 - smoothstep(RoofFrom, RoofGone, length(xz - _StormAfar[k].xy) / _StormAfar[k].z));
    return left;
}

float StormSunLeft(float2 xz, float3 sun)
{
    float hidden = 0.0;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) hidden = max(hidden, StormHidesSun(k, xz, sun));
    return lerp(1.0, SunLeftLeast, hidden);
}

void StormBlows(float2 xz, inout StormSea s)
{
    float ragged = (GustNoise(xz / LineRagsWide) - 0.5) * LineRags;
    [loop] for (int k = 0; k < (int)_SeaStorm.y; k++)
    {
        float4 at = _SeaBlow[k], way = _SeaBlowWay[k];
        float2 off = xz - at.xy;
        float d = length(off);
        if (d > at.z + at.w + LineRags) continue;
        float edge = at.z + at.w * lerp(1.0, smoothstep(-0.2, 0.5, dot(off / max(d, 1.0), way.xy)), way.z), within = edge - d + ragged;
        float run = _SeaBlowForce[k].x * smoothstep(0.0, _SeaBlowNumbers.z, _SeaBlowForce[k].y - _SeaBlowNumbers.y * d / edge);
        s.level = max(s.level, run * way.w * smoothstep(0.0, _SeaBlowNumbers.x, within));
        float rough = run * smoothstep(0.0, LineWhole, within), first = 1.0 - smoothstep(LineHolds, LineEases, within);
        s.front = max(s.front, rough * lerp(LineAfter, 1.0, first));
        s.rough = max(s.rough, rough);
        s.caps = max(s.caps, rough * saturate((way.w - _SeaWind.z) * 0.5));
        s.line_ = max(s.line_, rough * first);
    }
}

float StormRainBetween(float2 from, float2 to)
{
    float2 way = to - from;
    float far = max(length(way), 1.0), hidden = 0.0;
    way /= far;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = _StormAfar[k].xy - from;
        float wide = _StormAfar[k].z * RainNarrower, along = dot(off, way), aside = dot(off, off) - along * along, half_ = sqrt(max(wide * wide - aside, 0.0));
        float inside = max(min(along + half_, far) - max(along - half_, 0.0), 0.0);
        hidden += inside * RainHides * _StormAfarLife[k].y * _StormAfar[k].w * lerp(RainSide, 1.0, saturate(1.0 - sqrt(max(aside, 0.0)) / wide));
    }
    return exp(-hidden * (1.0 - saturate(_StormMurk)));
}

void StormDrops(float2 xz, float seenFrom, inout StormSea s)
{
    float near = s.rain * (1.0 - smoothstep(0.35 * DropsWithin, DropsWithin, seenFrom));
    [branch] if (near <= 0.0) return;
    [unroll] for (int i = 0; i < 2; i++)
    {
        float2 at = xz / (DropsCell * (1.0 + 0.6 * i)) + i * 17.3, home = floor(at);
        float turn = _EffectTime * DropsAlong + GustHash(home) * 9.0, since = frac(turn);
        float2 cell = home + floor(turn) * 0.618, off = at - home - 0.25 - 0.5 * float2(GustHash(cell + 3.1), GustHash(cell + 8.7));
        float out_ = length(off), ring = (out_ - 0.4 * since) * 14.0, left = near * (1.0 - since);
        s.stipple += off / max(out_, 0.02) * (DropsSlope * left * ring * exp(-ring * ring));
        s.crown = max(s.crown, left * left * (1.0 - smoothstep(0.03, 0.09, out_)));
    }
}

StormSea StormAtCorner(float3 p, float3 sun)
{
    StormSea s = NoStorm();
    [branch] if (_SeaStorm.x > 0.0)
    {
        float2 ragged = (float2(GustNoise(p.xz / ShadeRagsWide), GustNoise(p.xz / ShadeRagsWide + 41.3)) - 0.5) * (ShadeRags * 2.0 * _StormAfar[0].z), eye = _WorldSpaceCameraPos.xz;
        float sunThere = StormSunLeft(p.xz + ragged, sun), skyThere = StormSkyLeft(p.xz);
        s.sunLeft = sunThere;
        s.skyLeft = clamp(skyThere / StormSkyLeft(eye), 0.1, 5.0);
        s.shut = saturate(max(1.0 - sunThere, (1.0 - skyThere) * 1.7 - 0.05));
        StormBlows(p.xz, s);
        s.through = StormRainBetween(eye, p.xz);
    }
    return s;
}

StormSea StormSeaHere(float4 lit, float4 blown, float shut, float spacing, float3 p, float3 sun, float rains, float seenFrom)
{
    StormSea s = NoStorm();
    [branch] if (_SeaStorm.x > 0.0)
    {
        float own = SeaDotsOwn(spacing, GustCornersTo, GustDotsFrom);
        [branch] if (own > 0.0)
        {
            StormSea at = StormAtCorner(p, sun);
            lit = lerp(lit, float4(at.sunLeft, at.skyLeft, at.level, at.front), own);
            blown = lerp(blown, float4(at.line_, at.rough, at.caps, at.through), own);
            shut = lerp(shut, at.shut, own);
        }
        s.sunLeft = lit.x;
        s.skyLeft = lit.y;
        s.level = lit.z;
        s.front = lit.w;
        s.line_ = blown.x;
        s.rough = blown.y;
        s.caps = blown.z;
        s.through = blown.w;
        s.shut = shut;
        s.rain = smoothstep(RainFrom, RainWhole, rains);
        s.calmed = 1.0 - RainStills * s.rain;
        StormDrops(p.xz, seenFrom, s);
    }
    return s;
}

float3 StormMirrored(float3 p, float3 way, out float met, out float lit)
{
    met = lit = 0.0;
    float3 seen = way;
    [branch] if (_SeaStorm.x > 0.0)
    {
        float level = max(length(way.xz), 1e-3), climbs = max(way.y, MirrorLowest) / level;
        float2 ahead = way.xz / level;
        [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
        {
            float2 off = _StormAfar[k].xy - p.xz;
            float wide = _StormAfar[k].z, along = dot(off, ahead), aside = abs(off.x * ahead.y - off.y * ahead.x), half_ = sqrt(max(wide * wide - aside * aside, 0.0));
            float leaves = along + half_, enters = max(along - half_, 0.0), top = _CloudBase + StormTall(k);
            float share = _StormAfar[k].w * (1.0 - smoothstep(wide * (1.0 - MirrorSoft), wide * (1.0 + MirrorSoft), aside)) * step(0.0, leaves)
                * (1.0 - smoothstep(top * 0.85, top * 1.1, enters * climbs));
            if (share <= met) continue;
            met = share;
            float at = max(enters, min(_CloudBase / climbs, leaves));
            float3 there = float3(p.xz + ahead * at, max(at * climbs, 40.0)).xzy - _WorldSpaceCameraPos;
            seen = normalize(lerp(way, normalize(there), share));
            float off_ = length(there + _WorldSpaceCameraPos - _SeaFarFlash.xyz);
            lit = share * _SeaFarFlash.w * (exp(-off_ / FlashNear) + FlashSpreads * exp(-off_ / (4.0 * FlashNear)));
        }
    }
    return seen;
}

float StormRaised(float was, float storms)
{
    return max(was, storms);
}

float StormShaded(float cloud, StormSea s)
{
    [branch] if (_SeaStorm.x <= 0.0) return cloud;
    return min(cloud, s.sunLeft / max(_CloudShadowHere, 0.1));
}

half3 StormInWater(half3 sky, float met, float lit, StormSea s)
{
    [branch] if (_SeaStorm.x <= 0.0) return sky;
    sky = lerp(sky, dot(sky, StormGreys) * StormSlate, GreysMirrored * met * BlueUp);
    return sky * (1.0 - lerp(MirrorDarkSmooth, MirrorDark, s.front) * met * (1.0 - saturate(_StormMurk))) + FlashTint * (FlashMirrored * lit);
}

half3 StormFoot(half3 color, float3 p, StormSea s, half3 light, float turned)
{
    [branch] if (_SeaStorm.x <= 0.0) return color;
    float away = length(p.xz - _WorldSpaceCameraPos.xz);
    float foot = s.rain * smoothstep(0.0, RainFootWithin, away) * (1.0 - saturate(_StormMurk));
    float sheen = SheenMost * pow(saturate(turned), 4.0) * s.shut * (1.0 - s.rough) * smoothstep(SheenFrom, SheenWhole, away) * (1.0 - saturate(_StormMurk));
    float waves = (_SeaStorm.x > 0.0 ? saturate(_StormMurk) : 0.0) * WavesSeen * turned * turned;
    half3 atTheLine = 0.0;
    [branch] if (max(max(sheen, waves), 1.0 - s.through) > LineLeast) atTheLine = FarHaze(p - _WorldSpaceCameraPos);
    else sheen = waves = 0.0;
    color = lerp(color, dot(color, StormGreys) * StormSlate, GreysWater * s.shut);
    color = lerp(color, light * s.skyLeft, RainFootPale * foot);
    color = lerp(color, atTheLine, sheen);
    color = lerp(color * (1.0 - LineDark * s.line_), light, 0.55 * s.crown);
    color = lerp(color, max(color, atTheLine * WavesSeenBright), waves);
    return lerp(atTheLine, color, (half)s.through);
}
#else
float3 StormMirrored(float3 p, float3 way, out float met, out float lit)
{
    met = lit = 0.0;
    return way;
}

float StormRaised(float was, float storms) { return was; }

float StormShaded(float cloud, StormSea s) { return cloud; }

half3 StormInWater(half3 sky, float met, float lit, StormSea s) { return sky; }

half3 StormFoot(half3 color, float3 p, StormSea s, half3 light, float turned) { return color; }
#endif

#endif
