// A fair sky's heap asked cheaply (under -cloud-fluff; PlainHere, WeatherMapBake.Plain): its place and height from the fields CloudFields.cs
// draws once, then the same soft stuff as HeapsDensity.hlsl gives, which draws everything else. PeakCap.shader shares HeapStuff.
#ifndef BOAT_PLAIN_HEAPS
#define BOAT_PLAIN_HEAPS

static const float LandCloudReaches = 4500.0, FarOffTheMap = 50000.0, LightLeast = 0.004, LightLeastSoft = 0.008, CastShareEvery = 1500.0;
static bool PlainHere = false, PlainOwnAir = false, PlainLumpy = true, CastKnown = false;
static float CastShareNow = 0.0, CastWholeNow = 0.0;
static float DampMost = 1.0;
static bool SheetAlone = false;
static const float LandAskedOffRay = 5600.0;

float4 LandCloudsReach()
{
    float4 grown = float4(_CloudLand4[0].w, _CloudLand4[1].w, _CloudLand4[2].w, _CloudLand4[3].w), wide = float4(_CloudLand4[0].z, _CloudLand4[1].z, _CloudLand4[2].z, _CloudLand4[3].z);
    return grown > 0.0 ? rsqrt(max(wide, 1e-12)) + LandCloudReaches : 0.0;
}

float4 LandCloudsOff(float2 xz)
{
    float4 x = xz.x - float4(_CloudLand4[0].x, _CloudLand4[1].x, _CloudLand4[2].x, _CloudLand4[3].x), z = xz.y - float4(_CloudLand4[0].y, _CloudLand4[1].y, _CloudLand4[2].y, _CloudLand4[3].y);
    return x * x + z * z;
}

bool LandCloudNear(float2 xz)
{
    bool near = false;
    [branch] if (LandCloudsOnRay)
    {
        [branch] if (LandReachSquared.x < 0.0)
        {
            float4 reach = LandCloudsReach();
            LandReachSquared = reach * reach;
        }
        near = any(LandCloudsOff(xz) < LandReachSquared);
    }
    return near;
}

bool LandCloudsAlong(float2 from, float2 way)
{
    float4 reach = LandCloudsReach(), x = float4(_CloudLand4[0].x, _CloudLand4[1].x, _CloudLand4[2].x, _CloudLand4[3].x) - from.x, z = float4(_CloudLand4[0].y, _CloudLand4[1].y, _CloudLand4[2].y, _CloudLand4[3].y) - from.y;
    float4 along = max(x * way.x + z * way.y, 0.0) / max(dot(way, way), 1e-8), aside = x - way.x * along, ahead = z - way.y * along, wide = reach + LandAskedOffRay;
    return any(reach > 0.0 && aside * aside + ahead * ahead < wide * wide);
}

float3 PlainPlace(float3 p, out float layer, out float2 lean)
{
    layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    lean = _CloudWindDir * layer * 2500.0;
    return float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
}

float4 PlainField(float layer, float3 q, float4 wander)
{
    float twist = layer * GatherWobbleTurns + wander.y * 6.0;
    float2 wobble = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / GatherWobbleSize + 0.47, GatherWobbleLod).r - 0.5) * float2(cos(twist), sin(twist)) * GatherWobble;
    return SAMPLE_TEXTURE2D_LOD(_CloudFields, sampler_CloudFoot, (q.xz + wander.zw * 3000.0 + wobble) / FieldsSpan, 0);
}

float PlainHeap(float4 field, float air, out float top, out float mountain)
{
    float split = HeapsSplit(), cells = lerp(field.r, field.a, split * SplitShare);
    float heap = saturate((cells - (1.0 - HeapsAir(air) * (0.8 + 0.4 * field.g) * GatherFat)) / 0.5);
    mountain = field.b;
    heap = 1.0 - pow(1.0 - heap, 1.0 + SeaMountainWide * saturate(mountain) * FluffTower);
    top = min(GatherTall * (1.0 - SplitLower * split) * (0.6 + 0.4 * field.g) * (0.015 + 0.985 * (1.0 - pow(1.0 - heap, CottonDome))) * (1.0 + max(mountain, -0.3) * FluffTower), 0.95);
    return heap * smoothstep(0.05, 0.24, heap);
}

float PlainEnvelope(float layer, float2 qxz, float inward, float top, float mountain, bool light, out float local)
{
    local = layer / top;
    float side = saturate(inward * 1.3);
    side = lerp(side, saturate((side - FluffTowerTaper * local * local) / (1.0 - FluffTowerTaper * 0.5)), saturate(mountain) * FluffTower);
    float base = 1.0;
    [branch] if (layer < CottonBaseVaries + CottonBaseSoft) base = saturate((layer - CottonBaseVaries * (light && !PlainLumpy ? 0.5 : PushAt(qxz).x + 0.5)) / CottonBaseSoft);
    return side * (1.0 - local * local * local) * base;
}

float HeapStuff(float envelope, float local, float3 q, float dist)
{
    float whole = smoothstep(0.0, CottonWhole, envelope);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.5 + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.5;
    float v = (envelope - CottonFrom) * CottonSteep + (n - 0.5) * CottonLumps * whole;
    float detail = 1.0 - smoothstep(25000.0, 50000.0, dist), wispy = 0.5;
    if (detail > 0.0 && v > -FluffEats * 0.5)
    {
        float3 dq = q + float3(0, _CloudWind.y, 0);
        [branch] if (v > -0.15 && v < 1.0 / CottonWispsWithin)
        {
            float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, max(log2((25.0 + dist * 0.006) * 32.0 / 600.0) - FluffErodeSharp, 0.0)).r;
            float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
            if (fine > 0.0)
                dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37,
                    max(log2((25.0 + dist * 0.006) * 32.0 / 150.0) - FluffErodeSharp, 0.0)).r * 0.35, fine);
            wispy = lerp(0.5, dn, detail);
        }
        v -= Fluff(dq, v, 1.0, dist) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * CottonBillows * whole;
    }
    float toe = pow(saturate(v * CottonEdge), CottonToe);
    return toe * (1.0 - saturate(CottonWisps * (1.0 - wispy) * saturate(1.0 - v * CottonWispsWithin))) * 2.0;
}

float HeapStuffLight(float envelope, float local, float3 q)
{
    float v = (envelope - CottonFrom) * CottonSteep;
    [branch] if (PlainLumpy)
    {
        float whole = smoothstep(0.0, CottonWhole, envelope);
        float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.5 + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.5;
        v += (n - 0.5) * CottonLumps * CottonLightLumps * whole;
        v -= Fluff(q + float3(0, _CloudWind.y, 0), v, 1.0, -1.0) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * CottonBillows * CottonLightLumps * whole;
    }
    return pow(saturate(v * CottonEdge), CottonToe) * CottonLightDense * 2.0;
}

float PlainHeaps(float3 p, float dist, float sheets, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    CastHere = 0.0;
    float layer;
    float2 lean;
    float3 q = PlainPlace(p, layer, lean);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    local = 1.0;
    float4 wander = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
    float top, mountain;
    float4 field = PlainField(layer, q, wander);
    float inward = PlainHeap(field, DampMost, top, mountain);
    [branch] if (sheets <= 0.0 && (inward < 0.02 || layer >= top)) return 0.0;
    [branch] if (!FairFound) PlainAir = Region(p.xz - lean + wander.xy * 9000.0).ra * float2(1.0, 1.0 - HeapsSplit());
    storm = PlainAir.y * 0.5;
    float boost = 1.0 + 1.5 * storm;
    [branch] if (sheets > 0.0) sheets *= saturate(1.0 - Region2(p.xz - lean + wander.xy * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0).g * 1.6) * boost;
    inward = PlainHeap(field, saturate(max(PlainAir.x * _CloudCoverage, PlainAir.y * 1.4)), top, mountain);
    if (inward < 0.02 || layer >= top)
    {
        local = sheets > 0.0 ? TuftLit(p.y) : 1.0;
        return sheets;
    }
    float envelope = PlainEnvelope(layer, q.xz, inward, top, mountain, false, local);
    if (envelope < 0.03) return sheets;
    return max(HeapStuff(envelope, local, q, dist) * boost, sheets);
}

float PlainLight(float3 p, float2 damp)
{
    float layer;
    float2 lean;
    float3 q = PlainPlace(p, layer, lean);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    float4 wander = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
    float2 own = (p.xz - lean + wander.xy * 9000.0 - _CloudRegionRect.xy) * _CloudRegionRect.z;
    [branch] if (PlainOwnAir && !FairFound) damp = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, own, 0).ra * float2(1.0, 1.0 - HeapsSplit());
    float top, mountain, local;
    float inward = PlainHeap(PlainField(layer, q, wander), saturate(max(damp.x * _CloudCoverage, damp.y * 1.4)), top, mountain);
    if (inward < 0.02 || layer >= top) return 0.0;
    float envelope = PlainEnvelope(layer, q.xz, inward, top, mountain, true, local);
    if (envelope < 0.03) return 0.0;
    return HeapStuffLight(envelope, local, q) * (1.0 + 0.75 * damp.y);
}

#endif
