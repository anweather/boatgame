// How thick the cloud is at a place, asked in full (HeapsDensity): heaps, decks, towers, storms, rain sheets and an island's own cloud. A fair
// sky's heap has a cheaper way of its own (PlainHeaps.hlsl); a change to a heap's shape goes in both.
#ifndef BOAT_HEAPS_DENSITY
#define BOAT_HEAPS_DENSITY

TEXTURE2D(_CloudWander);
TEXTURE2D(_CloudFields);
static const float WanderSpan = 24000.0, FieldsSpan = 120000.0;
static const float SheetFrom = 5000.0, SheetTo = 5350.0;
static const float OvercastRoundFrom = 0.12, OvercastRoundWhole = 0.3;
static bool FairHere = false;

struct HeapMaps
{
    float2 warp, cells, heapCells, push;
    float4 wide, rg;
    float gather, seaForm, layer, over, land, towers, rainSheet, kind, split, small, heads, mountain;
    bool alone;
};

struct HeapForm
{
    float storm, boost, air, type, foot, heap, dark, core, stormy, towers, mass, inward, top, bottom, deckRim, towerRim;
};

struct HeapBody
{
    float deck, scud, lift, thick, bottom, top, envelope, cotton, tall, carve, big, towerCarved;
};

float AirOf(HeapMaps m)
{
    return saturate(max(m.rg.r * _CloudCoverage, m.over * 1.4));
}

HeapForm HeapFormed(HeapMaps m)
{
    HeapForm f;
    float gather = m.gather, layer = m.layer;
    float sheetBase = 0.2 * (1.0 - smoothstep(0.12, 0.75, m.rainSheet));
    f.towers = m.towers;
    f.storm = max(max(m.rg.b * lerp(0.35, 1.0, saturate(max(m.towers, m.rg.a - 0.5))), m.over * 0.5), m.rainSheet * sqrt(m.rainSheet) * 0.8);
    f.boost = 1.0 + 1.5 * f.storm;
    f.air = AirOf(m);
    float type = saturate(0.75 + (m.kind - 0.5) * 0.5 - smoothstep(0.5, 0.8, f.air) * 0.9 - m.rainSheet * 2.0);
    float foot = saturate((m.heapCells.r - (1.0 - lerp(f.air, HeapsAir(f.air) * GatherFat, gather) * (0.8 + 0.4 * m.heapCells.g))) / 0.5);
    float sheetAir = gather > 0.0 ? HeapsAir(f.air) : f.air;
    float sheet = saturate((m.small * 0.85 + m.cells.r * 0.15 - (1.0 - sheetAir * (1.2 + 0.3 * m.cells.g))) / 0.35);
    float heap = foot;
    type = lerp(type, 1.0, gather * (1.0 - smoothstep(FairSheetFrom, FairSheetGone, m.over)) * (1.0 - saturate(m.rainSheet / FairRainGone)));
    type = saturate(type + GatherHeaped * gather * smoothstep(0.3, 0.6, type));
    foot = lerp(sheet, foot, type);
    f.mass = saturate(m.towers * 2.0) * (0.6 + 0.4 * m.heads);
    float core = saturate((m.rg.b - 0.03) / 0.75) * smoothstep(0.2, 0.6, m.rg.a);
    f.storm = max(f.storm, StormBaseShade * core);
    float towering = max(m.seaForm, FluffTower * gather);
    [branch] if (towering > 0.0)
    {
        float widen = 1.0 + SeaMountainWide * saturate(m.mountain) * towering;
        heap = 1.0 - pow(saturate(1.0 - heap), widen);
        foot = 1.0 - pow(saturate(1.0 - foot), widen);
    }
    float low = lerp((0.03 + 0.06 * m.cells.g) * (0.55 + 0.45 * m.small), lerp(0.16, GatherTall * (1.0 - SplitLower * m.split) * (0.6 + 0.4 * m.heapCells.g), gather), type)
        * lerp(1.0, 0.015 + 0.985 * lerp(pow(heap, 1.35), 1.0 - pow(saturate(1.0 - heap), CottonDome), gather), type);
    [branch] if (towering > 0.0) low = min(low * (1.0 + max(m.mountain, -0.3) * towering * type), 0.95);
    float tower = smoothstep(0.0, 0.8, m.towers) * 0.6 * (0.5 + 0.5 * m.heads);
    float dark = max(m.rg.b, m.wide.b);
    float stormy = smoothstep(0.0, 0.2, max(core, saturate((m.wide.b - 0.03) / 0.75)));
    float stormTower = stormy * lerp(StormFoot, StormSummit(dark) * (0.94 + 0.06 * m.heads), smoothstep(0.0, StormFull, m.towers));
    float top = max(low, max(tower * (1.0 - stormy), max(smoothstep(0.0, 1.0, core) * StormDeck, stormTower)));
    float sheetTop = sheetBase + smoothstep(0.0, 0.6, m.rainSheet) * (0.22 + 0.08 * m.cells.g) * (1.0 - 0.6 * sheetBase / 0.2);
    float sheetRim = saturate((m.rainSheet - (1.0 - m.cells.r * 0.7 - m.small * 0.3) * 0.35 * (1.0 - m.rainSheet)) * 2.4);
    float sheetBottom = max(0.0, sheetBase + (m.small - 0.5) * 0.03 * saturate(m.rainSheet * 3.0));
    float solid = foot * lerp(1.0, smoothstep(0.05, 0.24, foot), type);
    f.deckRim = saturate(core * 2.0 - DeckRagged * (1.0 - m.cells.r)) * (1.0 - smoothstep(StormDeck, StormDeck * 1.6, layer));
    f.towerRim = stormy * saturate(m.towers / (StormSkin * lerp(0.45, 1.0, StormSize(dark)))) * 0.45;
    float inward = max(solid * (1.0 - stormy * smoothstep(low, low + 0.04, layer)), max(f.mass * (1.0 - stormy), max(f.deckRim, f.towerRim)));
    float bottom = 0.0;
    if (sheetRim >= 0.02 && sheetTop > top && layer < sheetTop)
    {
        if (sheetBottom <= top)
        {
            top = sheetTop;
            inward = max(inward, sheetRim);
        }
        else if (layer > sheetBottom)
        {
            top = sheetTop;
            inward = sheetRim;
            bottom = sheetBottom;
        }
    }
    f.type = type;
    f.foot = foot;
    f.heap = heap;
    f.dark = dark;
    f.core = core;
    f.stormy = stormy;
    f.inward = inward;
    f.top = top;
    f.bottom = bottom;
    return f;
}

HeapBody HeapLifted(HeapForm f, HeapMaps m)
{
    HeapBody b = (HeapBody)0;
    b.top = f.top;
    b.bottom = f.bottom;
    b.thick = f.top - f.bottom;
    b.deck = saturate(1.0 - f.type * 1.6) * (1.0 - saturate((f.top - 0.25) * 3.0));
    if (b.deck > 0.0)
    {
        b.scud = b.deck * smoothstep(ScudFrom, ScudFull, (m.warp.y + 0.5) * 0.6 + (m.push.y + 0.5) * 0.4);
        b.lift = min(DeckLift * b.scud, (f.top - f.bottom) * DeckLiftShare);
    }
    return b;
}

void HeapSwelled(inout HeapBody b, HeapForm f, HeapMaps m, out float local)
{
    float gather = m.gather, layer = m.layer, type = f.type;
    b.bottom += b.lift;
    float top = b.top, bottom = b.bottom;
    local = (layer - bottom) / (top - bottom);
    b.cotton = gather * (1.0 - b.deck) * (1.0 - f.stormy) * (1.0 - saturate(f.towers * 4.0));
    float cotton = b.cotton, tall = saturate((top - 0.25) * 3.0) * (1.0 - cotton);
    b.tall = tall;
    float roof = lerp(pow(saturate(1.0 - local), lerp(0.3, 0.8, type)), saturate((top - layer) / 0.18), tall);
    float side = saturate(f.inward * lerp(2.2, 1.3, type));
    float heaped = max(tall, f.stormy * saturate(f.deckRim * 2.0));
    float curl = BaseCurl * heaped * (1.0 - saturate(side * 3.0));
    if (tall > 0.0)
        side = lerp(side, saturate((side - TallTaper * local * local) / TallSoftSide), tall);
    [branch] if (m.seaForm > 0.0)
        side = lerp(side, saturate((side - SeaDome * local * local) / (1.0 - SeaDome * 0.5)), m.seaForm * (1.0 - tall));
    [branch] if (gather > 0.0 && m.mountain > 0.0)
    {
        float rising = saturate(m.mountain) * FluffTower * gather * type;
        side = lerp(side, saturate((side - FluffTowerTaper * local * local) / (1.0 - FluffTowerTaper * 0.5)), rising);
    }
    [branch] if (cotton > 0.0) roof = lerp(roof, 1.0 - pow(saturate(local), CottonRoof), cotton);
    float baseVaries = gather * type * (1.0 - f.stormy);
    b.envelope = side * roof * saturate((layer - bottom - max(curl, CottonBaseVaries * (m.push.x + 0.5) * baseVaries)) / max(lerp(0.012, BaseSoft, heaped), CottonBaseSoft * baseVaries));
    b.towerCarved = f.towerRim > 0.0 ? f.stormy : 0.0;
    b.carve = lerp(lerp(lerp(0.5, 0.8, type), 0.7, tall), lerp(StormCarveLight, 0.7, StormSize(f.dark)), b.towerCarved);
    b.big = lerp(lerp(lerp(0.25, 0.5, type), 0.8, tall), lerp(0.8, StormLumps, StormSize(f.dark)), b.towerCarved);
}

float HeapRough(HeapBody b, float n, bool light, float whole)
{
    float v = b.envelope - b.carve * (1.0 - n) * (1.0 - StormHeartWhole * b.towerCarved * b.envelope) - 0.03;
    [branch] if (b.cotton > 0.0) v = lerp(v, (b.envelope - CottonFrom) * CottonSteep + (n - 0.5) * CottonLumps * (light ? CottonLightLumps : 1.0) * whole, b.cotton);
    return v;
}

float HeapWorn(HeapBody b, HeapForm f, HeapMaps m, float v, float dn, float local, float detail, float dist)
{
    float erode = lerp(1.0 - dn, dn, saturate(local * 3.0 + b.tall + SeaBillowed * m.seaForm));
    return erode * lerp(lerp(0.3, 0.15, f.type), 0.15, b.tall) * detail * (1.0 - (1.0 - SeaErodeKept * lerp(1.0, SeaNoonErodeKept, smoothstep(0.35, 0.6, _SunDirection.y)))
        * m.seaForm) * lerp(1.0, FluffFarErodeKept, m.gather * smoothstep(FluffFarErodeFrom, FluffFarErodeTo, dist)) * (1.0 - saturate(v * FluffErodeSolid) * m.gather)
        * (1.0 - b.cotton);
}

float HeapThick(HeapBody b, HeapForm f, HeapMaps m, float v, float wispy, float heavy, float dist, bool light)
{
    float gather = m.gather, deck = b.deck, cotton = b.cotton;
    float body = lerp(1.0, lerp(DeckThin, DeckDense, heavy), deck) * b.thick / (b.top - b.bottom);
    float edge = lerp(4.0, light ? FluffLightEdge : FluffEdge, saturate(_CloudFluff) * (1.0 - deck));
    [branch] if (m.seaForm > 0.0 && !light) edge = lerp(edge, edge * SeaEdgeSoft * lerp(1.0, SeaTowerSoft, saturate(m.mountain))
        * lerp(SeaNearSoft, 1.0, smoothstep(SeaNearFrom, SeaNearTo, dist)), m.seaForm * (1.0 - deck));
    float shaped = saturate(v * edge);
    [branch] if (cotton > 0.0 && light) shaped = lerp(shaped, pow(saturate(v * CottonEdge), CottonToe) * CottonLightDense, cotton);
    [branch] if (cotton > 0.0 && !light)
    {
        float toe = pow(saturate(v * CottonEdge), CottonToe);
        float wisps = CottonWisps * (1.0 - wispy) * saturate(1.0 - v * CottonWispsWithin);
        shaped = lerp(shaped, toe * (1.0 - saturate(wisps)), cotton);
    }
    float fringed = max(saturate(_CloudFluff), m.seaForm * SeaFringeKept * (1.0 - smoothstep(0.35, 0.6, _SunDirection.y)));
    [branch] if (fringed > 0.0 && !light) shaped = max(shaped, FluffFringe * fringed * (1.0 - deck) * (1.0 - cotton) * smoothstep(-FluffFringeReach, 0.0, v) * (1.0 - f.storm));
    return shaped * 2.0 * lerp(0.6, 1.0, saturate(f.type + b.tall + m.rainSheet)) * body * lerp(1.0, GatherDense, gather * f.type * (1.0 - deck));
}

float DetailLod(float dist, float size)
{
    return _CloudFluff > 0.0 ? max(log2((25.0 + dist * 0.006) * 32.0 / size) - FluffErodeSharp, 0.0) : 0.0;
}

float FluffKept(HeapBody b, float type, float local, bool light, float whole)
{
    return lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * lerp(1.0, CottonBillows * (light ? CottonLightLumps : 1.0) * whole, b.cotton);
}

float HeapsOfMap(float3 p, float dist, float thin, float marched, float stormy, out float local, out float storm)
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
    m.wide.gb *= stormy;
    m.rg *= float2(lerp(marched, stormy, smoothstep(OvercastRoundFrom, OvercastRoundWhole, m.wide.a)), stormy).xyyx;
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
        m.towers = max(saturate(RegionAt(p.xz - lean + warp * StormWobble + bulge, 1.0).g * stormy * TowersBroad), m.land);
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
    body.own = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0 && !FairHere) body = StormBodyAt(p, dist);
    local = body.local;
    storm = body.storm;
    float thick = body.thick;
    [branch] if (body.kept > 0.0)
    {
        float localOfMap, stormOfMap, map = HeapsOfMap(p, dist, thin, body.kept, body.own, localOfMap, stormOfMap);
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
