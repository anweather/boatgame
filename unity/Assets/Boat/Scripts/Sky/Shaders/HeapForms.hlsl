// A heap of cloud worked out from what the maps and the noises say at a place, without reading any of them: its form (how high, how thick, a heap or a sheet or a storm), its body lifted off
// its base and swelled, how rough and worn its skin is and how thick it is there. HeapsDensity.hlsl asks for one place, HeapsTogether.hlsl for several at once (#1647).
#ifndef BOAT_HEAP_FORMS
#define BOAT_HEAP_FORMS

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

#endif
