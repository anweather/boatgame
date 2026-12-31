// The clear air the clouds' march strides through without asking for a cloud (#1647): over a place's highest cloud, between the low
// clouds' tops and the thin sheet at 5,000 m, and between the heaps where the clouds' map says none can stand in air as damp as it is
// there (CloudNeeds.cs, the ceilings' third and fourth channels). Every answer errs toward "there may be cloud", and the steps taken stay
// where they were, so a ray meets the same cloud at the same places and only the asking is saved. How far along the ray a piece of clear air reaches is worked out
// once where it is met (ClearTill, 602): a square of the map between two heights, a little short of its sides and shorter by the world's bend; not where a
// storm's body, a mountain or an island's own cloud may stand in it, which are asked for at every step (StillClear).
#ifndef BOAT_CLEAR_AIR
#define BOAT_CLEAR_AIR

TEXTURE2D(_CloudNeeds); SAMPLER(sampler_CloudNeeds);
TEXTURE2D(_CloudWilds);
float4 _CloudNeedsLook;
float _CloudRoof;

static const float NothingKnown = -1.0, ThinHeapLifts = 0.19, TowerThickens = 0.00028, IceFrom = 0.51, IceTill = 0.96, WildCells = 64.0, CeilingCells = 32.0, AnyHeight = 1.0e9, AnyRoom = 1.0e9;
static const float DampMargin = 0.03, TopMargin = 0.004, HeapLeast = 0.1, RimLeast = 0.02, DampAnywhere = 1.5;

struct ClearAir
{
    float room, from, to, damp;
    float2 at, cell;
    bool asked, fine;
};

float2 CeilingCell(float2 xz)
{
    return clamp(floor((xz - _CloudRegionRect.xy) * _CloudRegionRect.z * CeilingCells), 0.0, CeilingCells - 1.0);
}

float2 WildCell(float2 column)
{
    return clamp(floor((column - _CloudRegionRect.xy) * _CloudRegionRect.z * WildCells), 0.0, WildCells - 1.0);
}

static bool BodiesMarched = false;

bool BodyNear(float2 xz)
{
    bool near = false;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) near = near || (StormMarchedShare(k) > 0.0 && length(xz - _StormAfar[k].xy) < _StormAfar[k].z * AfarClearsTo);
    return near;
}

bool AnyBodyMarched()
{
    bool any_ = false;
    [branch] if (_CloudFluff > 0.0) [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) any_ = any_ || StormMarchedShare(k) > 0.0;
    return any_;
}

float4 CeilingsAt(float2 xz)
{
    float4 roof = SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, (xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
    bool known = _CloudRegionRect.w > 0.5, land = LandCloudNear(xz);
    LandClose = land;
    PlainHere = known && roof.g > 0.5 && !land;
    DampMost = known ? min(roof.a + DampMargin, 1.0) : 1.0;
    FairHere = _CloudFluff <= 0.0 && known && !land && roof.a < DampAnywhere;
    return float4(known ? roof.rb : float2(AnyHeight, AnyHeight), 0.0, land || !known || (_CloudFluff > 0.0 && !PlainHere) ? AnyHeight : roof.a);
}

bool OverTheRoof(float y, float4 roof)
{
    return y > roof.r || (y > roof.g && (y < SheetFrom || y > SheetTo));
}

float2 ColumnOf(float3 p)
{
    return p.xz - _CloudWindDir * ((p.y - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0);
}

ClearAir OverHead(float3 p)
{
    float4 roof = CeilingsAt(p.xz);
    ClearAir air;
    WildHigh = AnyHeight;
    air.damp = roof.a;
    air.cell = CeilingCell(p.xz);
    air.at = 0.0;
    air.asked = false;
    air.fine = false;
    air.from = p.y > roof.r ? roof.r : max(roof.g, p.y > SheetTo ? SheetTo : 0.0);
    air.to = p.y < SheetFrom && p.y <= roof.r ? SheetFrom : AnyHeight;
    bool over = OverTheRoof(p.y, roof);
    [branch] if (over && LandClose) over = p.y > LandTops(p);
    air.room = over ? AnyRoom : 0.0;
#ifdef SKY_MOUNTAIN
    if (MountainHolds(p)) air.room = 0.0;
#endif
#ifdef SKY_STORM_ALOFT
    AloftHere = StormAloftNear(p);
    air.room = AloftHere ? 0.0 : air.room;
#endif
    return air;
}

float HighestTop(float2 need, float damp)
{
#ifdef LOOK_FLUFF
    float heap = saturate((HeapsAir(damp) - need.x) * (1.2 * GatherFat / 0.5));
    [branch] if (heap <= 0.0) return -1.0;
    heap = 1.0 - pow(1.0 - heap, 1.0 + SeaMountainWide * FluffTower);
    return heap < HeapLeast ? -1.0 : need.y * (0.015 + 0.985 * (1.0 - pow(1.0 - heap, CottonDome)));
#else
    float heap = saturate((damp - need.x) * (1.2 / 0.5)), sheet = saturate((damp - need.y) * (1.5 / 0.35));
    float least = saturate(0.5 - 0.9 * smoothstep(0.5, 0.8, damp));
    float foot = max(heap, lerp(sheet, heap, least));
    if (foot * lerp(1.0, smoothstep(0.05, 0.24, foot), least) < RimLeast) return -1.0;
    float flat = max(1.0 - (0.015 + 0.985 * pow(heap, 1.35)), 1.0e-3);
    float type = clamp((0.07 - 0.09 * flat) / (0.14 * flat), least, 1.0);
    return (0.09 + 0.07 * type) * (1.0 - type * flat);
#endif
}

float Thickened(float top, float4 wild)
{
#ifdef LOOK_FLUFF
    return max(WildThickens ? max(top, ThinHeapLifts) + wild.y : top, wild.x);
#else
    return top;
#endif
}

ClearAir AskedOfTheHeaps(float3 p, ClearAir air, bool slab)
{
    float2 column = air.at;
    float4 wild = 0.0;
    bool stands = false;
#ifdef LOOK_FLUFF
    [branch] if (!PlainHere)
    {
        wild = SAMPLE_TEXTURE2D_LOD(_CloudWilds, sampler_CloudCeilings, (column - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
        air.cell = WildCell(column);
        air.fine = true;
        air.damp = wild.x >= 1.0 ? wild.z : AnyHeight;
        wild.x -= 1.0;
    }
    [branch] if (LandClose) stands = LandTops(p) > 0.0;
    [branch] if (BodiesMarched && !stands) stands = BodyNear(p.xz);
#endif
    [branch] if (!stands && air.damp <= DampAnywhere)
    {
        float4 need = SAMPLE_TEXTURE2D_LOD(_CloudNeeds, sampler_CloudNeeds, (column + _CloudWind.xz + _CloudBy.xz) * _CloudNeedsLook.x, 0);
        float damp = min(air.damp + DampMargin, 1.0), range = _CloudTop - _CloudBase;
#ifdef LOOK_FLUFF
        WildThickens = wild.y > 0.0 || wild.x > TowerThickens;
#endif
        float highest = Thickened(HighestTop(need.zw, damp), wild), over = _CloudBase + (highest + TopMargin) * range;
        air.room = _CloudNeedsLook.w;
        [branch] if (p.y <= over)
        {
            highest = Thickened(HighestTop(need.xy, damp), wild);
            over = _CloudBase + (highest + TopMargin) * range;
            air.room = p.y > over ? _CloudNeedsLook.z : 0.0;
        }
        air.from = max(over, p.y > SheetTo ? SheetTo : 0.0);
#ifdef LOOK_FLUFF
        float iceLow = _CloudBase + IceFrom * range, iceHigh = _CloudBase + IceTill * range;
        bool iced = wild.w > 0.0, underIce = iced && p.y < iceLow, overIce = iced && p.y > iceHigh, inIce = iced && !underIce && !overIce;
        air.to = underIce ? min(air.to, iceLow) : air.to;
        air.from = overIce ? max(air.from, iceHigh) : air.from;
        air.room = inIce ? 0.0 : air.room;
        wild.x = inIce ? NothingKnown : wild.x;
        HeapsClear = slab && air.room > 0.0 && CastNowhere;
        if (slab) air.room = 0.0;
        WildHigh = wild.x < 0.0 ? AnyHeight : wild.x + TopMargin;
        WildLies = wild.y;
        WildDamp = damp;
        air.room = max(air.room, 0.0);
#endif
    }
    return air;
}

ClearAir BetweenHeaps(float3 p, ClearAir air)
{
    HeapsClear = false;
    bool slab = p.y >= SheetFrom && p.y <= SheetTo;
#ifndef LOOK_FLUFF
    if (slab) return air;
#endif
#ifdef SKY_MOUNTAIN
    if (MountainHolds(p)) return air;
#endif
#ifdef SKY_STORM_ALOFT
    if (AloftHere) return air;
#endif
    air.at = ColumnOf(p);
    air.asked = true;
    air.to = p.y < SheetFrom ? SheetFrom : AnyHeight;
    bool overCast = p.y > _CloudBase + CastDeep + CastSag, whole = CastEverywhere && overCast && !slab;
    air.from = whole ? max(_CloudBase + CastDeep + CastSag, p.y > SheetTo ? SheetTo : 0.0) : air.from;
    air.room = whole ? CastShareEvery : air.room;
    [branch] if (!whole && _CloudNeedsLook.x > 0.0 && (CastNowhere || overCast)) air = AskedOfTheHeaps(p, air, slab);
    return air;
}

bool StillClear(float3 p, ClearAir air)
{
#ifdef SKY_MOUNTAIN
    if (MountainHolds(p)) return false;
#endif
#ifdef SKY_STORM_ALOFT
    [branch] if (StormAloftNear(p)) return false;
#endif
    float2 column = ColumnOf(p), off = abs(column - air.at);
    bool clear = p.y > air.from && p.y < air.to && (air.room >= AnyRoom || max(off.x, off.y) < air.room);
    [branch] if (!clear) return false;
#ifdef LOOK_FLUFF
    clear = all((air.fine ? WildCell(column) : CeilingCell(p.xz)) == air.cell);
    [branch] if (BodiesMarched && clear && air.asked) clear = !BodyNear(p.xz);
    [branch] if (clear && LandCloudNear(p.xz)) clear = air.asked && LandTops(p) <= 0.0;
    return clear;
#else
    return all(CeilingCell(p.xz) == air.cell) && !LandCloudNear(p.xz);
#endif
}

static const float ClearNotReckoned = -1.0, ClearShort = 1.0;

float ClearTill(float3 p, float3 o, float3 d, float t, ClearAir air, float2 landAlong)
{
#if defined(SKY_MOUNTAIN) || defined(SKY_STORM_ALOFT)
    return ClearNotReckoned;
#else
    if ((BodiesMarched && air.asked) || (t >= landAlong.x && t <= landAlong.y)) return ClearNotReckoned;
    float high = p.y + Earth, rises = (o.y * d.y + t) / high, side = 1.0 / (_CloudRegionRect.z * (air.fine ? WildCells : CeilingCells));
    float2 leans = _CloudWindDir * (2500.0 / (_CloudTop - _CloudBase)), column = d.xz - leans * rises, at = air.fine ? ColumnOf(p) : p.xz, way = air.fine ? column : d.xz;
    float2 begins = _CloudRegionRect.xy + air.cell * side, left = way > 0.0 ? begins + side - at : at - begins;
    float3 far = float3(left, rises > 0.0 ? air.to - p.y : p.y - air.from), pace = max(abs(float3(way, rises)), 1.0e-6), sooner = far / pace;
    float across = max(max(abs(column.x), abs(column.y)), 1.0e-6), ahead = min(min(sooner.x, sooner.y), min(sooner.z, air.room / across));
    float bends = 0.5 * ahead * ahead / high, strays = bends * max(abs(leans.x), abs(leans.y)) + ClearShort;
    sooner = (far - float3(strays, strays, bends + ClearShort)) / pace;
    ahead = min(min(sooner.x, sooner.y), min(sooner.z, (air.room - strays) / across));
    return min(t + ahead, landAlong.x > t ? landAlong.x : AnyHeight);
#endif
}

float RoofLeft(float3 o, float3 d)
{
    if (_CloudRoof <= 0.0) return AnyHeight;
    float land = max(max(_CloudLand4[0].w, _CloudLand4[1].w), max(_CloudLand4[2].w, _CloudLand4[3].w));
    float roof = Earth + max(_CloudRoof, land > 0.0 ? _CloudBase + 0.6 * (_CloudTop - _CloudBase) + 100.0 : 0.0), b = dot(o, d);
    float across = b * b - dot(o, o) + roof * roof;
    return across < 0.0 ? 0.0 : -b + sqrt(across);
}

static const float StepNear = 25.0, StepGrows = 0.006, HurryFrom = 3.0, HurryWhole = 7.0;

float StepAt(float t, float scale)
{
#ifdef SKY_MOUNTAIN
    return MountainStep(t, clamp(StepNear + t * StepGrows, StepNear, 400.0)) * scale;
#else
    return clamp(StepNear + t * StepGrows, StepNear, 400.0) * scale;
#endif
}

float HurriedScale(float t, float till, float turnsLeft, float unhurried)
{
    float least = StepNear / StepGrows, farther = max(till + least, 1.0) / (t + least);
    [branch] if (farther - 1.0 <= HurryFrom * StepGrows * turnsLeft * unhurried) return 0.0;
    float needs = (pow(farther, 1.0 / turnsLeft) - 1.0) / StepGrows;
    return needs * smoothstep(HurryFrom, HurryWhole, needs / unhurried);
}

float StrideAt(float ds, bool inFarBand, int empty, float jitter, int i)
{
    return !inFarBand && empty >= EmptyBeforeStriding
        ? max(ds, min(ds * (_CloudFluff > 0.0 ? FluffStride * (1.0 - FluffStrideJitter * 0.5 + FluffStrideJitter * frac(jitter + i * 0.618034)) : EmptyStride),
        EmptyStrideMost)) : ds;
}

float3 AlongRay(float3 o, float3 d, float3 camera, float t)
{
    return float3(camera.x + d.x * t, length(o + d * t) - Earth, camera.z + d.z * t);
}

#endif
