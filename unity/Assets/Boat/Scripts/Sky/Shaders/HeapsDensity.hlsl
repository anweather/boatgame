// How thick the cloud is at a place, asked in full (HeapsDensity): heaps, decks, towers, storms, rain sheets and an island's own cloud. A fair
// sky's heap has a cheaper way of its own (PlainHeaps.hlsl); a change to a heap's shape goes in both.
#ifndef BOAT_HEAPS_DENSITY
#define BOAT_HEAPS_DENSITY

TEXTURE2D(_CloudWander);
TEXTURE2D(_CloudFields);
static const float WanderSpan = 24000.0, FieldsSpan = 120000.0;
static const float SheetFrom = 5000.0, SheetTo = 5350.0;
static bool FairHere = false;

#include "HeapForms.hlsl"

float HeapsOfMap(float3 p, float dist, float thin, float marched, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    HeapMaps m = (HeapMaps)0;
    float gather = saturate(_CloudFluff);
    m.gather = gather;
    m.seaForm = SeaShapesClouds ? saturate(_CloudSea) * (1.0 - gather) : 0.0;
    float layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    m.layer = layer;
    float2 lean = _CloudWindDir * layer * 2500.0;
    float3 q = float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
    float2 warp, wander;
    [branch] if (gather > 0.0)
    {
        float4 wandered = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
        warp = wandered.xy;
        wander = wandered.zw;
    }
    else warp = wander = WarpAt(q.xz);
    m.warp = warp;
    [branch] if (!FairHere) m.wide = RegionWide(p.xz - lean);
    m.rg = Region(p.xz - lean + warp * 9000.0);
    m.wide.gb *= marched;
    m.rg *= marched;
    m.over = m.rg.a * (gather > 0.0 ? 1.0 - HeapsSplit() : 1.0);
    float2 isles = p.xz - lean + warp * 500.0;
    float landKept = gather > 0.0 ? (1.0 - CastOver) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, m.wide.a)) : 1.0;
    m.land = LandAt(isles) * landKept;
    float2 bulge = 0.0;
    if (layer > TallBulgeFrom && max(max(m.wide.g * 4.0, NearStormTower(m.wide)), m.land) > 0.05)
    {
        float turn = layer * TallBulgeTurns + warp.x * 6.0;
        bulge = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / TallBulgeSize, 0).r - 0.5) * float2(cos(turn), sin(turn))
            * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, layer);
    }
    if (bulge.x != 0.0)
        m.land = LandAt(isles + bulge) * landKept;
    m.towers = m.land;
    if (max(m.wide.g, m.wide.b) > 0.001)
        m.towers = max(saturate(RegionAt(p.xz - lean + warp * StormWobble + bulge, 1.0).g * marched * TowersBroad), m.land);
    m.rg.r = max(m.rg.r, m.land * 1.2);
    float4 front = 0.0;
    [branch] if (!FairHere || (p.y >= SheetFrom && p.y <= SheetTo)) front = Region2(p.xz - lean + warp * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0);
    m.rainSheet = front.b * marched;
    float sheets = max(thin * saturate(1.0 - front.g * 1.6), Anvil(q, layer, p.xz - lean + warp * StormWobble, dist >= 0.0));
    m.alone = gather >= 1.0 && m.rainSheet <= 0.0 && m.over <= FairSheetFrom;
    bool alone = m.alone, cored = m.rg.b > 0.03;
    m.kind = 0.5;
    [branch] if (!alone) m.kind = KindAt(q.xz);
    float2 seaBend = 0.0;
    [branch] if (m.seaForm > 0.0)
    {
        float seaTwist = layer * SeaBendTurns + warp.x * 6.0;
        seaBend = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / SeaBendSize + 0.23, 0).r - 0.5) * float2(cos(seaTwist), sin(seaTwist)) * SeaBend * m.seaForm;
    }
    [branch] if (!alone || cored) m.cells = Footprints(q.xz + warp * 3000.0 + seaBend, 24000.0);
    m.heapCells = m.cells;
    float swelled = 0.0;
    [branch] if (gather > 0.0)
    {
        float twist = layer * GatherWobbleTurns + warp.y * 6.0;
        float2 wobble = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / GatherWobbleSize + 0.47, GatherWobbleLod).r - 0.5) * float2(cos(twist), sin(twist)) * GatherWobble;
        m.split = HeapsSplit();
        float4 field = SAMPLE_TEXTURE2D_LOD(_CloudFields, sampler_CloudFoot, (q.xz + wander * 3000.0 + wobble * CottonTowerWanders + seaBend) / FieldsSpan, 0);
        swelled = field.b;
        m.heapCells = lerp(m.cells, float2(lerp(field.r, field.a, m.split * SplitShare), field.g), gather);
    }
    [branch] if (!alone)
    {
        m.push = PushAt(q.xz);
        m.small = Footprints(q.xz * 4.0 + warp * 1500.0 + m.push * 2400.0, 24000.0).r;
    }
    [branch] if (!FairHere && (!alone || max(max(m.towers, m.wide.b), m.rg.b) > 0.0)) m.heads = Footprints(q.xz * 0.4 + 5000.0, 24000.0).r;
    [branch] if (max(m.seaForm, FluffTower * gather) > 0.0) m.mountain = gather > 0.0 ? swelled : SeaMountains(q.xz + warp * 3000.0, 64.0, 0.0);
    HeapForm f = HeapFormed(m);
    storm = f.storm;
    if (f.inward < 0.02 || layer >= f.top)
    {
        local = _CloudFluff > 0.0 && sheets > 0.0 ? TuftLit(p.y) : 1.0;
        return sheets * f.boost;
    }
    HeapBody b = HeapLifted(f, m);
    if (layer < b.bottom + b.lift)
    {
        local = 0.25;
        return max(ScudAt(q, (layer - b.bottom) / b.lift, b.scud, dist), sheets) * f.boost;
    }
    [branch] if (alone) m.push = PushAt(q.xz);
    HeapSwelled(b, f, m, local);
    if (b.envelope < 0.03) return sheets * f.boost;
    float deck = b.deck;
    float3 qd = q + float3(m.push.x * DeckPush + warp.x * DeckWander, 0.0, m.push.y * DeckPush + warp.y * DeckWander) * deck;
    float lumps = 0.0;
    if (deck < 1.0)
        lumps = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1500.0 + 0.31, 0).r * (1.0 - deck);
    float heavy = 1.0;
    if (deck > 0.0)
    {
        float whole = StormSize(f.dark) * saturate(f.core * 2.0);
        heavy = lerp(DeckHeavyAt(q.xz, m.push), 1.0, DeckHeartWhole * whole);
        float coarse = warp.x + 0.5;
        float broad = smoothstep(0.35, 0.65, coarse), mixed = 0.0;
        if (broad < 1.0)
            mixed = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1000.0 + 0.17, 0).r * (1.0 - broad);
        if (broad > 0.0)
            mixed += SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 2400.0 + 0.53, 0).r * broad;
        lumps += mixed * deck;
        b.carve *= lerp(1.0, lerp(DeckSmooth, DeckRough, saturate(coarse * 0.6 + heavy * 0.6)), deck * (1.0 - whole));
    }
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 4000.0, 0).r * b.big + lumps * (1.0 - b.big);
    float whole = smoothstep(0.0, CottonWhole, b.envelope);
    float v = HeapRough(b, n, dist < 0.0, whole);
    float detail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(25000.0, 50000.0, dist), wispy = 0.5;
    if (detail > 0.0 && v > -0.15)
    {
        float3 dq = qd + float3(0, _CloudWind.y, 0);
        float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, DetailLod(dist, 600.0)).r;
        float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
        if (fine > 0.0)
            dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37, DetailLod(dist, 150.0)).r * 0.35, fine);
        wispy = lerp(0.5, dn, detail);
        v -= HeapWorn(b, f, m, v, dn, local, detail, dist);
    }
    [branch] if (m.seaForm > 0.0 && detail > 0.0 && v > -SeaLumpEats * 0.5)
        v -= SeaLumps(qd + float3(0, _CloudWind.y, 0), v, local, dist) * (1.0 - deck) * (1.0 - b.tall) * lerp(1.0, SeaTowerLumpsKept, saturate(m.mountain) * m.seaForm);
    [branch] if (_CloudFluff > 0.0 && (detail > 0.0 || dist < 0.0) && v > -FluffEats * 0.5)
        v -= Fluff(qd + float3(0, _CloudWind.y, 0), v, lerp(0.6, 1.0, saturate(f.type + b.tall)) * (1.0 - deck), dist) * FluffKept(b, f.type, local, dist < 0.0, whole);
    return max(HeapThick(b, f, m, v, wispy, heavy, dist, dist < 0.0), sheets) * f.boost;
}

float HeapsDensity(float3 p, float dist, float thin, out float local, out float storm)
{
    StormHere body = (StormHere)0;
    body.kept = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0 && !FairHere) body = StormBodyAt(p, dist);
    local = body.local;
    storm = body.storm;
    float thick = body.thick;
    [branch] if (body.kept > 0.0)
    {
        float localOfMap, stormOfMap, map = HeapsOfMap(p, dist, thin, body.kept, localOfMap, stormOfMap);
        [flatten] if (map >= thick)
        {
            local = localOfMap;
            storm = stormOfMap;
        }
        thick = max(thick, map);
    }
    return thick;
}

#endif
