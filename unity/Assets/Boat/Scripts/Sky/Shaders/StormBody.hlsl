// A storm near enough to be marched (-cloud-fluff): the same solid body it is drawn as far off (StormAfar.hlsl), asked how thick it is at a place. So sailing up to one changes how finely it is
// drawn and never what stands there, and the weather map, a texel of which is a sixth of a tower, no longer gives it square shoulders and a cut front; the map's own tower and
// heaps leave the place to it
// (StormKept). Its skin is no wall: it thickens inward over some hundred metres, so that its rim thins out against the sky (BodyRim*). Under it a base that hangs lowest over the rain,
// torn, with scraps below it, and ahead of it a shelf in layers rolled out the way the storm goes. HeapsDensity.hlsl asks it.
#ifndef BOAT_STORM_BODY
#define BOAT_STORM_BODY

static const float BodyFinest = 420.0, BodyFinestHigh = 170.0, BodyFinestTill = 14000.0, BodyThick = 2.4, BodyLightThick = 0.2;
static const float BodyComesByFar = 9.0, BodyComesByAge = 7.0;
static const float BaseHangs = 520.0, BaseRags = 420.0, BaseRagsWide = 5000.0, BaseSoftHigh = 130.0;
static const float ShelfOut = 1.17, ShelfWide = 0.3, ShelfLow = 420.0, ShelfThick = 330.0, ShelfLayers = 210.0, ShelfRolls = 260.0, ShelfHeads = 420.0, ShelfFromWide = 2000.0, ShelfWholeWide = 3000.0;
static const float ShelfRollsWide = 4000.0;
static const float ScrapsHigh = 420.0, ScrapsWide = 2500.0, ScrapsThick = 0.3, ScrapsFrom = 0.5, UnderBaseThick = 0.12;
static const float StormyMost = 0.88, StormyLeast = 0.36, StormyLow = 250.0, StormyTill = 1900.0, StormFlashThick = 5.0;

static const float BodyRimWide = 340.0, BodyRimAway = 0.019, BodyRimWidest = 1000.0, BodyRimOut = 0.14, BodyHeart = 30.0, BaseFirm = 3.0, BaseHighest = 1050.0, RainedTill = 1.3;
static const float ScrapsTill = 16000.0, BodyLightLeast = 0.15, BodyLightWhole = 500.0, BodyLumpsHighest = 1170.0;
static float StormFolds = 1.0;
static bool InBody = false;
static const float BodySteepest = 4.0, BodyNowhere = 1.0e6, ShelfGoneBy = 1800.0, FootTill = 1.5, BaseTill = 1.8, TrunksWithin = 1.5, UnderAnvil = 1400.0;
static float3 BodyAskedAt = 0.0;
static float BodyClearFor = 0.0, StormsClearFor = 0.0;
static float2 StormsAskedAt = 0.0;
static const float FoldsDark = 0.72, ScrapsLit = 0.45;
static const float3 FoldsTint = float3(0.84, 0.96, 1.2);
static const float VeilThick = 0.05, VeilHigh = 0.86, VeilDeep = 650.0, VeilFrays = 1.6;

struct StormHere
{
    float kept, thick, local, storm;
};

float BodyBase(AfarStorm s, float2 off, float2 with_)
{
    float middle = 1.0 - smoothstep(0.25, 1.15, length(off) / s.radius);
    return _CloudBase + BaseHangs * (1.0 - middle) + BaseRags * (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_ / BaseRagsWide, 0.37), 0).r - 0.45);
}

float ShelfAt(AfarStorm s, float2 off, float y, float rolls)
{
    float out_ = length(off), ahead = dot(off, s.way) / max(out_, 1.0), part = (out_ / s.radius - ShelfOut) / ShelfWide;
    float middle = _CloudBase + ShelfLow - 160.0 * part + ShelfRolls * rolls;
    float layers = 0.5 + 0.5 * cos((y - middle) / ShelfLayers * 6.283);
    float skin = length(float2(part * ShelfWide * s.radius * 0.45, y - middle)) - ShelfThick * smoothstep(0.05, 0.6, ahead) * s.rains;
    return skin + 60.0 * layers * smoothstep(0.0, 1.0, part + 0.6) + 2000.0 * (1.0 - smoothstep(0.0, 0.3, ahead) * smoothstep(0.15, 0.6, s.rains)
        * smoothstep(ShelfFromWide, ShelfWholeWide, s.radius));
}

StormHere StormBodyAt(float3 p, float dist)
{
    StormHere here;
    [flatten] if (dist >= 0.0) StormFolds = 1.0;
    here.kept = 1.0;
    here.thick = 0.0;
    here.local = 1.0;
    here.storm = 0.0;
    float2 fromStorms = p.xz - StormsAskedAt;
    [branch] if (dot(fromStorms, fromStorms) < StormsClearFor * StormsClearFor) return here;
    float stormsClear = BodyNowhere;
    float3 fromAsked = p - BodyAskedAt;
    bool clear = dot(fromAsked, fromAsked) < BodyClearFor * BodyClearFor;
    float clearFor = 1e6;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = p.xz - _StormAfar[k].xy;
        float out_ = length(off) / _StormAfar[k].z;
        clearFor = min(clearFor, max(out_ - AfarClearsTo, 0.0) * _StormAfar[k].z);
        stormsClear = min(stormsClear, (out_ - AfarClearsTo) * _StormAfar[k].z);
        if (out_ >= AfarClearsTo) continue;
        here.kept = min(here.kept, StormKeptBy(k, out_));
        bool low = p.y < _CloudBase + 1500.0, byBase = p.y < _CloudBase + BaseHighest, foot = low && out_ < FootTill;
        float grown = _StormAfar[k].w;
        if (grown <= 0.0 || (clear && !low && dist < 0.0)) continue;
        AfarStorm s = AfarStormOf(k);
        if (s.marched <= 0.0) continue;
        s.pixel = dist < 0.0 ? 90.0 : max(dist * 0.004, 15.0);
        float3 q = float3(off.x, p.y, off.y);
        float body = BodyNowhere, lumpy = AfarLumpy(s, p.y), loose = 2.0 * BodyNowhere, base = 0.0;
        bool shelf = low && out_ > 0.2 && out_ < ShelfOut + ShelfGoneBy / s.radius && dot(off, s.way) > 0.0;
        float past = length(off - s.way * (saturate((p.y - _CloudBase) / s.tall) * AfarLeans)) - TrunksWithin * s.radius - AfarBareUpTo;
        bool beside = past > 0.0 && p.y < s.anvilHigh - s.lens.y - UnderAnvil;
        [branch] if ((!clear && !beside) || shelf) body = AfarBody(s, q);
        clearFor = min(clearFor, (beside ? past : body - AfarBareUpTo) / BodySteepest);
        bool veiled = dist >= 0.0 && s.iced > 0.0 && abs(p.y - s.top * VeilHigh) < VeilDeep;
        if (!foot && !shelf && !veiled && body >= AfarBareUpTo * lumpy) continue;
        float2 with_ = p.xz + _CloudWind.xz + _CloudBy.xz;
        [branch] if (byBase && ((dist < 0.0 ? out_ < RainedTill : foot && dist < ScrapsTill) || (out_ < BaseTill && body < AfarBareUpTo * lumpy))) base = BodyBase(s, off, with_);
        [branch] if (body < AfarBareUpTo * lumpy)
        {
            loose = body;
            [branch] if (dist >= 0.0 || body > -BodyLightWhole - BodyLumpsHighest * lumpy) loose -= lumpy * AfarLumps(s, q);
            [branch] if (loose < 500.0 && dist >= 0.0)
            {
                loose -= AfarHeadsFinestHigh * lumpy * AfarHeadsOf(q.yzx, AfarHeadsFinest, s.pixel);
                [branch] if (dist < BodyFinestTill) loose -= BodyFinestHigh * lumpy * (1.0 - dist / BodyFinestTill) * AfarHeadsOf(q, BodyFinest, s.pixel);
            }
            loose = byBase ? max(loose, (base - p.y) * BaseFirm) : loose;
        }
        float scraps = 0.0;
        [branch] if (veiled)
        {
            float under;
            float veil = AfarIceAt(q.xz - s.way * AfarLeans, s.way, s.radius, s.slice, s.pixel * 2.0, under);
            scraps = VeilThick * s.iced * veil * (1.0 - abs(p.y - s.top * VeilHigh) / VeilDeep) * (1.0 - smoothstep(VeilFrays, AfarClearsTo, out_));
        }
        [branch] if (shelf)
        {
            float rolls = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_.x, p.y * 2.0, with_.y) / ShelfRollsWide, 0).r - 0.5;
            loose = min(loose, ShelfAt(s, off, p.y, rolls * 2.0) - ShelfHeads * AfarHeadsOf(q + 700.0, 2300.0, s.pixel));
        }
        [branch] if (dist >= 0.0 && dist < ScrapsTill && foot && byBase && (shelf || out_ > 0.2) && p.y < base + 60.0 && p.y > base - ScrapsHigh)
            scraps = ScrapsThick * smoothstep(ScrapsFrom, ScrapsFrom + 0.3, SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_.x, p.y * 1.6, with_.y) / ScrapsWide, 0).r)
                * smoothstep(base + 60.0, base - 60.0, p.y) * smoothstep(base - ScrapsHigh, base - ScrapsHigh * 0.4, p.y) * (1.0 - smoothstep(1.0, 1.5, out_));
        float thick = 0.0, whole = 0.0;
        [branch] if (dist < 0.0)
        {
            thick = BodyLightThick * smoothstep(120.0, -BodyLightWhole, loose);
            [branch] if (byBase && out_ < RainedTill) thick = max(thick, UnderBaseThick * smoothstep(base + 100.0, base - 100.0, p.y) * (1.0 - smoothstep(0.9, RainedTill, out_)));
        }
        else
        {
            whole = saturate(BodyRimOut - loose / (min(BodyRimWide + dist * BodyRimAway, BodyRimWidest) * RagBody));
            whole *= whole;
            whole *= 1.0 + BodyHeart * whole * whole;
            thick = max(BodyThick * whole, scraps);
        }
        [branch] if (thick > 0.0) thick *= dist < 0.0 ? grown : exp(-BodyComesByFar * (1.0 - s.marched) - BodyComesByAge * (1.0 - grown));
        [branch] if (thick > here.thick)
        {
            here.thick = thick;
            [branch] if (dist >= 0.0 || _FlashColor.r > 0.0) here.storm = lerp(StormyMost, StormyLeast, smoothstep(StormyLow, min(StormyTill, 0.32 * (s.top - _CloudBase)), p.y - _CloudBase))
                * lerp(0.62, 1.0, smoothstep(ShelfFromWide, ShelfWholeWide, s.radius));
            [branch] if (dist >= 0.0)
            {
                StormFolds = scraps > BodyThick * whole ? ScrapsLit : lerp(FoldsDark, 1.0, smoothstep(-650.0, 500.0, (body - loose) / max(lumpy, 0.4)));
                here.local = saturate(0.12 + 0.6 * smoothstep(0.0, 0.8, (p.y - _CloudBase) / (s.top - _CloudBase)) + (body - loose) / (900.0 * max(lumpy, 0.3)) * 0.5);
            }
        }
    }
    [flatten] if (dist >= 0.0)
    {
        InBody = here.thick > 0.0 && StormFolds > ScrapsLit;
        StormsAskedAt = p.xz;
        StormsClearFor = max(stormsClear, 0.0);
    }
    [flatten] if (dist >= 0.0 && !clear)
    {
        BodyAskedAt = p;
        BodyClearFor = max(clearFor, 0.0);
    }
    return here;
}

#endif
