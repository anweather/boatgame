// The clear air the clouds' march strides through without asking for a cloud (#1647): over a place's highest cloud, between the low
// clouds' tops and the thin sheet at 5,000 m, and between the heaps where the clouds' map says none can stand in air as damp as it is
// there (CloudNeeds.cs, the ceilings' third and fourth channels). Every answer errs toward "there may be cloud", and the steps taken stay
// where they were, so a ray meets the same cloud at the same places and only the asking is saved.
#ifndef BOAT_CLEAR_AIR
#define BOAT_CLEAR_AIR

TEXTURE2D(_CloudNeeds); SAMPLER(sampler_CloudNeeds);
float4 _CloudNeedsLook;
float _CloudRoof;

static const float CeilingCells = 32.0, AnyHeight = 1.0e9, AnyRoom = 1.0e9;
static const float DampMargin = 0.03, TopMargin = 0.004, HeapLeast = 0.1, RimLeast = 0.02, DampAnywhere = 1.5;

struct ClearAir
{
    float room, from, to, damp;
    float2 at, cell;
    bool asked;
};

float2 CeilingCell(float2 xz)
{
    return clamp(floor((xz - _CloudRegionRect.xy) * _CloudRegionRect.z * CeilingCells), 0.0, CeilingCells - 1.0);
}

float4 CeilingsAt(float2 xz)
{
    float4 roof = SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, (xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
    bool known = _CloudRegionRect.w > 0.5, land = LandCloudNear(xz);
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
    air.damp = roof.a;
    air.cell = CeilingCell(p.xz);
    air.at = 0.0;
    air.asked = false;
    air.from = p.y > roof.r ? roof.r : max(roof.g, p.y > SheetTo ? SheetTo : 0.0);
    air.to = p.y < SheetFrom && p.y <= roof.r ? SheetFrom : AnyHeight;
    air.room = OverTheRoof(p.y, roof) && p.y > LandTops(p) ? AnyRoom : 0.0;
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

ClearAir BetweenHeaps(float3 p, ClearAir air)
{
    if (p.y >= SheetFrom && p.y <= SheetTo) return air;
#ifdef SKY_MOUNTAIN
    if (MountainHolds(p)) return air;
#endif
#ifdef SKY_STORM_ALOFT
    if (AloftHere) return air;
#endif
    float2 column = ColumnOf(p);
    air.at = column;
    air.asked = true;
    air.to = p.y < SheetFrom ? SheetFrom : AnyHeight;
    bool overCast = p.y > _CloudBase + CastDeep + CastSag;
    [branch] if (CastShareNow >= 1.0 && overCast)
    {
        air.from = max(_CloudBase + CastDeep + CastSag, p.y > SheetTo ? SheetTo : 0.0);
        air.room = CastShareEvery;
        return air;
    }
    [branch] if (_CloudNeedsLook.x <= 0.0 || air.damp > DampAnywhere || (CastShareNow > 0.0 && !overCast)) return air;
    float4 need = SAMPLE_TEXTURE2D_LOD(_CloudNeeds, sampler_CloudNeeds, (column + _CloudWind.xz + _CloudBy.xz) * _CloudNeedsLook.x, 0);
    float damp = min(air.damp + DampMargin, 1.0), range = _CloudTop - _CloudBase;
    float wide = _CloudBase + (HighestTop(need.zw, damp) + TopMargin) * range, near = _CloudBase + (HighestTop(need.xy, damp) + TopMargin) * range;
    air.room = p.y > wide ? _CloudNeedsLook.w : p.y > near ? _CloudNeedsLook.z : 0.0;
    air.from = max(p.y > wide ? wide : near, p.y > SheetTo ? SheetTo : 0.0);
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
    float2 off = abs(ColumnOf(p) - air.at);
    return p.y > air.from && p.y < air.to && (air.room >= AnyRoom || max(off.x, off.y) < air.room) && all(CeilingCell(p.xz) == air.cell) && !LandCloudNear(p.xz);
}

float RoofLeft(float3 o, float3 d)
{
    if (_CloudRoof <= 0.0) return AnyHeight;
    float land = max(max(_CloudLand4[0].w, _CloudLand4[1].w), max(_CloudLand4[2].w, _CloudLand4[3].w));
    float roof = Earth + max(_CloudRoof, land > 0.0 ? _CloudBase + 0.6 * (_CloudTop - _CloudBase) + 100.0 : 0.0), b = dot(o, d);
    float across = b * b - dot(o, o) + roof * roof;
    return across < 0.0 ? 0.0 : -b + sqrt(across);
}

float StepAt(float t, float scale)
{
#ifdef SKY_MOUNTAIN
    return NearStep(t, clamp(25.0 + t * 0.006, 25.0, 400.0)) * scale;
#else
    return clamp(25.0 + t * 0.006, 25.0, 400.0) * scale;
#endif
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
