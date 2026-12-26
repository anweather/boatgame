// How thick the cloud is at a place, asked in full (HeapsDensity): heaps, decks, towers, storms, rain sheets and an island's own cloud. A fair
// sky's heap has a cheaper way of its own (PlainHeaps.hlsl); a change to a heap's shape goes in both.
#ifndef BOAT_HEAPS_DENSITY
#define BOAT_HEAPS_DENSITY

TEXTURE2D(_CloudWander);
TEXTURE2D(_CloudFields);
static const float WanderSpan = 24000.0, FieldsSpan = 120000.0;
static const float SheetFrom = 5000.0, SheetTo = 5350.0, MapStormThinsFrom = 38000.0, MapStormThinsTo = 50000.0;
static bool FairHere = false, FairFound = false;
static float2 PlainAir = 0.0;
static float4 HeapWander = 0.0, HeapField = 0.0;
static bool LandNear = true;
static bool WildThickens = true;
static const float WildUnknown = 1.0e8;
static float WildHigh = 1.0e9, WildLies = 0.0, WildDamp = 1.0;

float4 PlainField(float layer, float3 q, float4 wander);
float PlainHeap(float4 field, float air, out float top, out float mountain);

float HeapsOfMap(float3 p, float dist, float thin, float marched, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    float gather = saturate(_CloudFluff);
    marched *= 1.0 - gather * smoothstep(MapStormThinsFrom, MapStormThinsTo, dist);
    float seaForm = SeaShapesClouds ? saturate(_CloudSea) * (1.0 - gather) : 0.0;
    float layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    float2 lean = _CloudWindDir * layer * 2500.0;
    float3 q = float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
    float2 warp, wander, isles = p.xz - lean;
    float4 field = 0.0;
    float land = 0.0;
    bool bare = false;
    [branch] if (gather > 0.0)
    {
        warp = HeapWander.xy;
        wander = HeapWander.zw;
        field = HeapField;
        isles += warp * 500.0;
        [branch] if (LandNear) land = LandAt(isles);
        bare = MapBare && land <= 0.0 && gather >= 1.0;
        [branch] if (gather >= 1.0 && (layer > WildHigh || bare) && thin <= 0.0)
        {
            float heapTop, swells, heapHere = PlainHeap(field, WildHigh < WildUnknown ? WildDamp : 1.0, heapTop, swells);
            [branch] if (layer >= heapTop + (bare ? 0.0 : WildLies) || ((bare || !WildThickens) && heapHere < 0.02))
            {
                local = 1.0;
                return 0.0;
            }
        }
    }
    else
    {
        warp = wander = WarpAt(q.xz);
        isles += warp * 500.0;
        [branch] if (LandNear) land = LandAt(isles);
    }
    float4 wide = 0.0;
    [branch] if (!FairHere && (!MapBare || land > 0.0)) wide = RegionWide(p.xz - lean);
    float4 rg = Region(p.xz - lean + warp * 9000.0);
    wide.gb *= marched;
    rg *= marched;
    float over = rg.a * (gather > 0.0 ? 1.0 - HeapsSplit() : 1.0);
    FairFound = bare && max(rg.g, rg.b) <= 0.0 && over <= FairSheetFrom && (dist >= 0.0 || thin <= 0.0);
    [branch] if (FairFound)
    {
        PlainAir = float2(rg.r, over);
        return 0.0;
    }
    float landKept = gather > 0.0 ? (1.0 - CastOver) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, wide.a)) : 1.0;
    land *= landKept;
    float2 bulge = 0.0;
    if (layer > TallBulgeFrom && max(max(wide.g * 4.0, NearStormTower(wide)), land) > 0.05)
    {
        float turn = layer * TallBulgeTurns + warp.x * 6.0;
        bulge = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / TallBulgeSize, 0).r - 0.5) * float2(cos(turn), sin(turn))
            * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, layer);
    }
    [branch] if (bulge.x != 0.0 && LandNear)
        land = LandAt(isles + bulge) * landKept;
    float towers = land;
    if (max(wide.g, wide.b) > 0.001)
        towers = max(saturate(RegionAt(p.xz - lean + warp * StormWobble + bulge, 1.0).g * marched * TowersBroad), land);
    rg.r = max(rg.r, land * 1.2);
    float4 front = 0.0;
    [branch] if ((!FairHere && !MapBare) || (p.y >= SheetFrom && p.y <= SheetTo)) front = Region2(p.xz - lean + warp * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0);
    float rainSheet = front.b * marched;
    float sheetBase = 0.2 * (1.0 - smoothstep(0.12, 0.75, rainSheet));
    storm = max(max(rg.b * lerp(0.35, 1.0, saturate(max(towers, rg.a - 0.5))), over * 0.5), rainSheet * sqrt(rainSheet) * 0.8);
    float anvil = 0.0;
    [branch] if (!MapBare) anvil = Anvil(q, layer, p.xz - lean + warp * StormWobble, dist >= 0.0);
    float sheets = max(thin * saturate(1.0 - front.g * 1.6), anvil);
    float boost = 1.0 + 1.5 * storm;
    FairFound = gather >= 1.0 && anvil <= 0.0 && max(max(wide.g, wide.b), max(rg.g, rg.b)) <= 0.0 && max(land, rainSheet) <= 0.0 && over <= FairSheetFrom
        && (dist >= 0.0 || thin <= 0.0);
    [branch] if (FairFound)
    {
        PlainAir = float2(rg.r, over);
        return 0.0;
    }

    float air = saturate(max(rg.r * _CloudCoverage, over * 1.4));
    bool alone = gather >= 1.0 && rainSheet <= 0.0 && over <= FairSheetFrom, cored = rg.b > 0.03;
    float kind = 0.5;
    [branch] if (!alone) kind = KindAt(q.xz);
    float type = saturate(0.75 + (kind - 0.5) * 0.5 - smoothstep(0.5, 0.8, air) * 0.9 - rainSheet * 2.0);
    float2 seaBend = 0.0;
    [branch] if (seaForm > 0.0)
    {
        float seaTwist = layer * SeaBendTurns + warp.x * 6.0;
        seaBend = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / SeaBendSize + 0.23, 0).r - 0.5) * float2(cos(seaTwist), sin(seaTwist)) * SeaBend * seaForm;
    }
    float2 cells = 0.0;
    [branch] if (!alone || cored) cells = Footprints(q.xz + warp * 3000.0 + seaBend, 24000.0);
    float2 heapCells = cells;
    float split = 0.0, swelled = 0.0;
    [branch] if (gather > 0.0)
    {
        split = HeapsSplit();
        [branch] if (seaForm > 0.0) field = PlainField(layer, q + float3(seaBend.x, 0.0, seaBend.y), float4(warp, wander));
        swelled = field.b;
        heapCells = lerp(cells, float2(lerp(field.r, field.a, split * SplitShare), field.g), gather);
    }
    float foot = saturate((heapCells.r - (1.0 - lerp(air, HeapsAir(air) * GatherFat, gather) * (0.8 + 0.4 * heapCells.g))) / 0.5);
    float sheetAir = gather > 0.0 ? HeapsAir(air) : air;
    float2 push = 0.0;
    float small = 0.0;
    [branch] if (!alone)
    {
        push = PushAt(q.xz);
        small = Footprints(q.xz * 4.0 + warp * 1500.0 + push * 2400.0, 24000.0).r;
    }
    float sheet = saturate((small * 0.85 + cells.r * 0.15 - (1.0 - sheetAir * (1.2 + 0.3 * cells.g))) / 0.35);
    float heap = foot;
    type = lerp(type, 1.0, gather * (1.0 - smoothstep(FairSheetFrom, FairSheetGone, over)) * (1.0 - saturate(rainSheet / FairRainGone)));
    type = saturate(type + GatherHeaped * gather * smoothstep(0.3, 0.6, type));
    foot = lerp(sheet, foot, type);
    float heads = 0.0;
    [branch] if (!FairHere && (!alone || max(max(towers, wide.b), rg.b) > 0.0)) heads = Footprints(q.xz * 0.4 + 5000.0, 24000.0).r;
    float mass = saturate(towers * 2.0) * (0.6 + 0.4 * heads);
    float core = saturate((rg.b - 0.03) / 0.75) * smoothstep(0.2, 0.6, rg.a);
    storm = max(storm, StormBaseShade * core);
    float mountain = 0.0;
    float towering = max(seaForm, FluffTower * gather);
    [branch] if (towering > 0.0)
    {
        mountain = swelled;
        [branch] if (gather <= 0.0) mountain = SeaMountains(q.xz + warp * 3000.0, 64.0, 0.0);
        float widen = 1.0 + SeaMountainWide * saturate(mountain) * towering;
        heap = 1.0 - pow(saturate(1.0 - heap), widen);
        foot = 1.0 - pow(saturate(1.0 - foot), widen);
    }
    float low = lerp((0.03 + 0.06 * cells.g) * (0.55 + 0.45 * small), lerp(0.16, GatherTall * (1.0 - SplitLower * split) * (0.6 + 0.4 * heapCells.g), gather), type)
        * lerp(1.0, 0.015 + 0.985 * lerp(pow(heap, 1.35), 1.0 - pow(saturate(1.0 - heap), CottonDome), gather), type);
    [branch] if (towering > 0.0) low = min(low * (1.0 + max(mountain, -0.3) * towering * type), 0.95);
    float tower = smoothstep(0.0, 0.8, towers) * 0.6 * (0.5 + 0.5 * heads);
    float dark = max(rg.b, wide.b);
    float stormy = smoothstep(0.0, 0.2, max(core, saturate((wide.b - 0.03) / 0.75)));
    float stormTower = stormy * lerp(StormFoot, StormSummit(dark) * (0.94 + 0.06 * heads), smoothstep(0.0, StormFull, towers));
    float top = max(low, max(tower * (1.0 - stormy), max(smoothstep(0.0, 1.0, core) * StormDeck, stormTower)));
    float sheetTop = sheetBase + smoothstep(0.0, 0.6, rainSheet) * (0.22 + 0.08 * cells.g) * (1.0 - 0.6 * sheetBase / 0.2);
    float sheetRim = saturate((rainSheet - (1.0 - cells.r * 0.7 - small * 0.3) * 0.35 * (1.0 - rainSheet)) * 2.4);
    float sheetBottom = max(0.0, sheetBase + (small - 0.5) * 0.03 * saturate(rainSheet * 3.0));
    float solid = foot * lerp(1.0, smoothstep(0.05, 0.24, foot), type);
    float deckRim = saturate(core * 2.0 - DeckRagged * (1.0 - cells.r)) * (1.0 - smoothstep(StormDeck, StormDeck * 1.6, layer));
    float towerRim = stormy * saturate(towers / (StormSkin * lerp(0.45, 1.0, StormSize(dark)))) * 0.45;
    float inward = max(solid * (1.0 - stormy * smoothstep(low, low + 0.04, layer)), max(mass * (1.0 - stormy), max(deckRim, towerRim)));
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
    if (inward < 0.02 || layer >= top)
    {
        local = _CloudFluff > 0.0 && sheets > 0.0 ? TuftLit(p.y) : 1.0;
        return sheets * boost;
    }
    float deck = saturate(1.0 - type * 1.6) * (1.0 - saturate((top - 0.25) * 3.0));
    float lift = 0.0, scud = 0.0;
    if (deck > 0.0)
    {
        scud = deck * smoothstep(ScudFrom, ScudFull, (warp.y + 0.5) * 0.6 + (push.y + 0.5) * 0.4);
        lift = min(DeckLift * scud, (top - bottom) * DeckLiftShare);
    }
    if (layer < bottom + lift)
    {
        local = 0.25;
        return max(ScudAt(q, (layer - bottom) / lift, scud, dist), sheets) * boost;
    }
    [branch] if (alone) push = PushAt(q.xz);
    float thick = top - bottom;
    bottom += lift;
    local = (layer - bottom) / (top - bottom);
    float cotton = gather * (1.0 - deck) * (1.0 - stormy) * (1.0 - saturate(towers * 4.0));
    float tall = saturate((top - 0.25) * 3.0) * (1.0 - cotton);
    float roof = lerp(pow(saturate(1.0 - local), lerp(0.3, 0.8, type)), saturate((top - layer) / 0.18), tall);
    float side = saturate(inward * lerp(2.2, 1.3, type));
    float heaped = max(tall, stormy * saturate(deckRim * 2.0));
    float curl = BaseCurl * heaped * (1.0 - saturate(side * 3.0));
    if (tall > 0.0)
        side = lerp(side, saturate((side - TallTaper * local * local) / TallSoftSide), tall);
    [branch] if (seaForm > 0.0)
        side = lerp(side, saturate((side - SeaDome * local * local) / (1.0 - SeaDome * 0.5)), seaForm * (1.0 - tall));
    [branch] if (gather > 0.0 && mountain > 0.0)
    {
        float rising = saturate(mountain) * FluffTower * gather * type;
        side = lerp(side, saturate((side - FluffTowerTaper * local * local) / (1.0 - FluffTowerTaper * 0.5)), rising);
    }
    [branch] if (cotton > 0.0) roof = lerp(roof, 1.0 - pow(saturate(local), CottonRoof), cotton);
    float baseVaries = gather * type * (1.0 - stormy);
    float envelope = side * roof * saturate((layer - bottom - max(curl, CottonBaseVaries * (push.x + 0.5) * baseVaries)) / max(lerp(0.012, BaseSoft, heaped), CottonBaseSoft * baseVaries));
    float towerCarved = towerRim > 0.0 ? stormy : 0.0;
    float carve = lerp(lerp(lerp(0.5, 0.8, type), 0.7, tall), lerp(StormCarveLight, 0.7, StormSize(dark)), towerCarved);
    if (envelope < 0.03) return sheets * boost;
    float big = lerp(lerp(lerp(0.25, 0.5, type), 0.8, tall), lerp(0.8, StormLumps, StormSize(dark)), towerCarved);
    float3 qd = q + float3(push.x * DeckPush + warp.x * DeckWander, 0.0, push.y * DeckPush + warp.y * DeckWander) * deck;
    float lumps = 0.0;
    if (deck < 1.0)
        lumps = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1500.0 + 0.31, 0).r * (1.0 - deck);
    float heavy = 1.0;
    if (deck > 0.0)
    {
        float whole = StormSize(dark) * saturate(core * 2.0);
        heavy = lerp(DeckHeavyAt(q.xz, push), 1.0, DeckHeartWhole * whole);
        float coarse = warp.x + 0.5;
        float broad = smoothstep(0.35, 0.65, coarse), mixed = 0.0;
        if (broad < 1.0)
            mixed = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1000.0 + 0.17, 0).r * (1.0 - broad);
        if (broad > 0.0)
            mixed += SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 2400.0 + 0.53, 0).r * broad;
        lumps += mixed * deck;
        carve *= lerp(1.0, lerp(DeckSmooth, DeckRough, saturate(coarse * 0.6 + heavy * 0.6)), deck * (1.0 - whole));
    }
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 4000.0, 0).r * big + lumps * (1.0 - big);
    float v = envelope - carve * (1.0 - n) * (1.0 - StormHeartWhole * towerCarved * envelope) - 0.03;
    float whole = smoothstep(0.0, CottonWhole, envelope);
    [branch] if (cotton > 0.0) v = lerp(v, (envelope - CottonFrom) * CottonSteep + (n - 0.5) * CottonLumps * (dist < 0.0 ? CottonLightLumps : 1.0) * whole, cotton);
    float detail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(25000.0, 50000.0, dist), wispy = 0.5;
    if (detail > 0.0 && v > -0.15)
    {
        float3 dq = qd + float3(0, _CloudWind.y, 0);
        float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, _CloudFluff > 0.0 ? max(log2((25.0 + dist * 0.006) * 32.0 / 600.0) - FluffErodeSharp, 0.0) : 0.0).r;
        float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
        if (fine > 0.0)
            dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37, _CloudFluff > 0.0
                ? max(log2((25.0 + dist * 0.006) * 32.0 / 150.0) - FluffErodeSharp, 0.0) : 0.0).r * 0.35, fine);
        wispy = lerp(0.5, dn, detail);
        float erode = lerp(1.0 - dn, dn, saturate(local * 3.0 + tall + SeaBillowed * seaForm));
        v -= erode * lerp(lerp(0.3, 0.15, type), 0.15, tall) * detail * (1.0 - (1.0 - SeaErodeKept * lerp(1.0, SeaNoonErodeKept, smoothstep(0.35, 0.6, _SunDirection.y)))
            * seaForm) * lerp(1.0, FluffFarErodeKept, gather * smoothstep(FluffFarErodeFrom, FluffFarErodeTo, dist)) * (1.0 - saturate(v * FluffErodeSolid) * gather)
            * (1.0 - cotton);
    }
    [branch] if (seaForm > 0.0 && detail > 0.0 && v > -SeaLumpEats * 0.5)
        v -= SeaLumps(qd + float3(0, _CloudWind.y, 0), v, local, dist) * (1.0 - deck) * (1.0 - tall) * lerp(1.0, SeaTowerLumpsKept, saturate(mountain) * seaForm);
    [branch] if (_CloudFluff > 0.0 && (detail > 0.0 || dist < 0.0) && v > -FluffEats * 0.5)
    {
        float felt = lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * lerp(1.0, CottonBillows * (dist < 0.0 ? CottonLightLumps : 1.0) * whole, cotton);
        float nothing = dist < 0.0 ? 0.0 : cotton < 1.0 ? -FluffFringeReach : CottonNothing;
        v -= Fluff(qd + float3(0, _CloudWind.y, 0), v, lerp(0.6, 1.0, saturate(type + tall)) * (1.0 - deck), dist, felt, nothing) * felt;
    }
    float body = lerp(1.0, lerp(DeckThin, DeckDense, heavy), deck) * thick / (top - bottom);
    float edge = lerp(4.0, dist < 0.0 ? FluffLightEdge : FluffEdge, saturate(_CloudFluff) * (1.0 - deck));
    [branch] if (seaForm > 0.0 && dist >= 0.0) edge = lerp(edge, edge * SeaEdgeSoft * lerp(1.0, SeaTowerSoft, saturate(mountain))
        * lerp(SeaNearSoft, 1.0, smoothstep(SeaNearFrom, SeaNearTo, dist)), seaForm * (1.0 - deck));
    float shaped = saturate(v * edge);
    [branch] if (cotton > 0.0 && dist < 0.0) shaped = lerp(shaped, pow(saturate(v * CottonEdge), CottonToe) * CottonLightDense, cotton);
    [branch] if (cotton > 0.0 && dist >= 0.0)
    {
        float toe = pow(saturate(v * CottonEdge), CottonToe);
        float wisps = CottonWisps * (1.0 - wispy) * saturate(1.0 - v * CottonWispsWithin);
        shaped = lerp(shaped, toe * (1.0 - saturate(wisps)), cotton);
    }
    float fringed = max(saturate(_CloudFluff), seaForm * SeaFringeKept * (1.0 - smoothstep(0.35, 0.6, _SunDirection.y)));
    [branch] if (fringed > 0.0 && dist >= 0.0) shaped = max(shaped, FluffFringe * fringed * (1.0 - deck) * (1.0 - cotton) * smoothstep(-FluffFringeReach, 0.0, v) * (1.0 - storm));
    return max(shaped * 2.0 * lerp(0.6, 1.0, saturate(type + tall + rainSheet)) * body * lerp(1.0, GatherDense, gather * type * (1.0 - deck)), sheets) * boost;
}

float HeapsDensity(float3 p, float dist, float thin, out float local, out float storm)
{
    StormHere body = (StormHere)0;
    body.kept = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0 && !FairHere) body = StormBodyAt(p, dist);
    local = body.local;
    storm = body.storm;
    float thick = body.thick;
    FairFound = false;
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
