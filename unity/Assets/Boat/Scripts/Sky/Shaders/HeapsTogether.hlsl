// How thick the cloud is at several places of a ray at once (#1647, for CloudsTogether.hlsl): the reads that need only the place go out for all of them together, then those that need the first
// ones' answers, then the noise of the lumps, so a card waits three or four times for four places and not ten times for each. The sums are HeapsDensity.hlsl's, PlainHeaps.hlsl's and
// BrokenOvercast.hlsl's own; a near storm's body is StormBody.hlsl's with every read asked for, so a change there goes in both. Four places on the ray (OnRay), six toward the light, for one spot of the four at a time
// (TowardSun). Only with the clouds' heaps gathered (_CloudFluff) and the eye under the clouds.
// Only the reads are written out for each place (ReadsTogether.hlsl); the sums stand once each, in a loop that reads nothing, so nothing waits in it.
#ifndef BOAT_HEAPS_TOGETHER
#define BOAT_HEAPS_TOGETHER

#include "ReadsTogether.hlsl"

static const int Sunward = 6;

static const float LumpsSeenFrom = 0.03, NearLumps = 9000.0, LongStepsReach = 1.0;
static const float2x4 LightGone = { 60.0, 174.0, 391.0, 802.0, 1584.0, 3070.0, 3070.0, 3070.0 };
static const float2x4 FarInside = { 350.0, 750.0, 1300.0, 1300.0, 1300.0, 1300.0, 1300.0, 1300.0 };
static const float2x4 FarReach = { 120.0, 320.0, 750.0, 750.0, 750.0, 750.0, 750.0, 750.0 };

struct Stretch
{
    Places p, q;
    Flats column;
    float4 layer, t, wobbled, kept;
    float4x4 wander;
    float cast, whole, plain;
};

struct HeapMapsFour
{
    Flats push;
    float4x4 wide;
    float4 kind, heads, land, rainSheet;
};

struct OnRay
{
    float4 dens, local, storm, beside, folds, castHere, castCover;
    Flats castBends;
    float4x4 rg, field;
    HeapMapsFour maps;
};

float4 RegionFlat(float2 xz, float mip)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, RegionPlace(xz, mip), mip);
}

void StretchRead(inout Stretch s)
{
    s.q = PlainFour(s.p, s.layer, s.column);
    s.wander = WanderFour(s.q);
    s.wobbled = WobbleFour(s.q);
    float2 middle = 0.5 * float2(s.p.x.y + s.p.x.z, s.p.z.y + s.p.z.z), first = float2(s.p.x.x, s.p.z.x), last = float2(s.p.x.w, s.p.z.w);
    float4 broad = RegionFlat(middle, CastMip), round = RegionFlat(middle, RoundMip), ends = (float4(first, last) - _CloudRegionRect.xyxy) * _CloudRegionRect.z;
    float plain = min(SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, ends.xy, 0).g, SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, ends.zw, 0).g);
    s.cast = CastShareOf(middle, broad, round, s.whole);
    s.kept = 1.0;
    bool land = false;
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned);
        float2 xz = Of(s.p, at).xz;
        [branch] if (_StormAfarWay.w > 0.0) Change(s.kept, StormKept(xz), at);
        [flatten] if (at.x + at.w > 0.5) land = land || LandCloudNear(xz);
    }
    s.plain = _CloudRegionRect.w > 0.5 && plain > 0.5 && !land ? 1.0 : 0.0;
}

void WeatherAlong(Stretch s, inout OnRay o)
{
    float4 from = RegionFlat(float2(s.column.x.x, s.column.y.x) + s.wander[0].xy * 9000.0, 0.0), to = RegionFlat(float2(s.column.x.w, s.column.y.w) + s.wander[3].xy * 9000.0, 0.0);
    float4 share = saturate((s.t - s.t.x) / max(s.t.w - s.t.x, 1.0));
    o.rg = float4x4(lerp(from, to, share.x), lerp(from, to, share.y), lerp(from, to, share.z), lerp(from, to, share.w));
}

bool OutOfTheLayer(float layer)
{
    return layer < 0.0 || layer > 1.0;
}

struct LumpsFour
{
    float4 mass, big, small, tiny, worn, torn;
};

void PlainOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float split = HeapsSplit(), pushed = PushAt(float2(s.q.x.y, s.q.z.y)).x + 0.5, most = 0.0;
    float4 envelope = 0.0;
    o.field = FieldFour(s.layer, s.q, SECOND_OF(s.wander), THIRD_OF(s.wander), FOURTH_OF(s.wander), s.wobbled);
    WeatherAlong(s, o);
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned), rg = Of(o.rg, at);
        float layer = Of(s.layer, at), over = rg.a * (1.0 - split), top, mountain;
        float inward = PlainHeap(Of(o.field, at), saturate(max(rg.r * _CloudCoverage, over * 1.4)), top, mountain);
        bool within = !OutOfTheLayer(layer) && inward >= 0.02 && layer < top;
        float local = within ? layer / top : 1.0, thick = within ? PlainSide(inward, mountain, local) * PlainBase(layer, pushed) : 0.0;
        thick = thick < LumpsSeenFrom ? 0.0 : thick;
        Change(o.beside, within ? 1.0 : 0.0, at);
        Change(o.local, local, at);
        Change(o.storm, over * 0.5, at);
        Put(envelope, thick, at);
        most = max(most, thick);
    }
    [branch] if (lumps && most > 0.0)
    {
        float4 stepLong = 25.0 + s.t * 0.006, stepDoubled = log2(stepLong), broad = ShapeFour(s.q, 4000.0, 0.0, 0.0), middle = ShapeFour(s.q, 1500.0, 0.31, 0.0);
        Places dq = PlacesOf(s.q.x, s.q.y + _CloudWind.y, s.q.z);
        LumpsFour f;
        Flats fades = (Flats)0;
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            Put(fades, 1.0 - smoothstep(float2(FluffSmallTill, FluffTinyTill) * 0.5, float2(FluffSmallTill, FluffTinyTill), Of(s.t, at)), at);
        }
        f.tiny = 0.5;
        f.worn = DetailFour(dq, 600.0, 0.0, WornLodFour(stepDoubled, 600.0));
        f.mass = LumpFour(dq, 580.0, stepDoubled, FluffMass, ShownFour(stepLong, FluffMass), false);
        f.big = LumpFour(dq, 568.0, stepDoubled, FluffBig, ShownFour(stepLong, FluffBig), false);
        f.small = LumpFour(dq, 39.0, stepDoubled, FluffSmall, ShownFour(stepLong, FluffSmall) * fades.x, true);
        f.torn = f.worn;
        [branch] if (s.t.x < NearLumps)
        {
            f.torn = DetailFour(dq, 150.0, 0.37, WornLodFour(stepDoubled, 150.0));
            f.tiny = LumpFour(dq, 77.0, stepDoubled, FluffTiny, ShownFour(stepLong, FluffTiny) * fades.y, true);
        }
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            FluffLumps l;
            l.mass = Of(f.mass, at);
            l.big = Of(f.big, at);
            l.small = Of(f.small, at);
            l.tiny = Of(f.tiny, at);
            float thick = Of(envelope, at), whole = smoothstep(0.0, CottonWhole, thick), t = Of(s.t, at), worn = Of(f.worn, at);
            float v = (thick - CottonFrom) * CottonSteep + ((Of(broad, at) + Of(middle, at)) * 0.5 - 0.5) * CottonLumps * whole;
            float detail = 1.0 - smoothstep(25000.0, 50000.0, t), fine = 1.0 - smoothstep(3000.0, NearLumps, t);
            float wispy = lerp(0.5, lerp(worn, worn * 0.65 + Of(f.torn, at) * 0.35, fine), detail);
            if (detail > 0.0) v -= FluffEaten(l, v, 1.0, t) * lerp(1.0, FluffCrown, saturate(Of(o.local, at) * 2.0 - 0.6)) * CottonBillows * whole;
            Change(o.dens, thick > 0.0 ? PlainThick(v, wispy) * (1.0 + 1.5 * Of(o.storm, at)) : 0.0, at);
        }
    }
}

void SheetsOnRay(Stretch s, inout OnRay o)
{
    float4 amount = saturate((ShapeFour(s.q.x / TuftPatch, 0.91, s.q.z / TuftPatch, 0.0) - TuftPatchFrom) * 4.0);
    float2 middle = float2(s.column.x.y, s.column.y.y) + s.wander[1].xy * 7000.0;
    float covered = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, (middle - _CloudRegionRect.xy) * _CloudRegionRect.z, 0).g, any = 0.0;
    float4 thick = 0.0, v = 0.0;
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned);
        float up = (Of(s.p.y, at) - TuftBottom) / TuftThick, much = Of(amount, at);
        [branch] if (up >= 0.0 && up <= 1.0 && much >= 0.01)
        {
            float thickHere, here = TuftWholeAt(Of(s.q, at), up, much, thickHere);
            here = here > 0.02 ? here : 0.0;
            Put(v, here, at);
            Put(thick, thickHere, at);
            any = max(any, here);
        }
    }
    [branch] if (any > 0.0)
    {
        float4 across = s.t * s.t * SkyPixelSpread / max(abs(s.p.y - _WorldSpaceCameraPos.y), 1.0), lod = max(0.0, log2(max(across / MidLayerTexel, 1e-6)));
        float4 torn = ShapeFour(s.q, 1200.0, 0.19, max(lod - 1.0, 0.0)), frayed = DetailFour(s.q, 500.0, 0.43, max(lod - 0.5, 0.0));
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            float whole = Of(v, at), beside = Of(o.beside, at);
            float sheet = whole > 0.0 ? TuftTornOf(whole, Of(thick, at), Of(torn, at), Of(frayed, at)) * saturate(1.0 - covered * 1.6) * (1.0 + 1.5 * Of(o.storm, at)) : 0.0;
            Change(o.local, sheet > 0.0 && beside < 0.5 ? TuftLit(Of(s.p.y, at)) : Of(o.local, at), at);
            Change(o.beside, sheet > 0.001 ? 1.0 : beside, at);
            Change(o.dens, max(Of(o.dens, at), sheet), at);
        }
    }
}

struct HeapsFour
{
    float4 deck, scud, lift, thick, bottom, top, envelope, cotton, tall, carve, big, towerCarved, storm, boost, type, dark, core;
};

void Kept(inout HeapsFour four, HeapBody b, HeapForm f, float4 at)
{
    Put(four.deck, b.deck, at);
    Put(four.scud, b.scud, at);
    Put(four.lift, b.lift, at);
    Put(four.thick, b.thick, at);
    Put(four.bottom, b.bottom, at);
    Put(four.top, b.top, at);
    Put(four.envelope, b.envelope, at);
    Put(four.cotton, b.cotton, at);
    Put(four.tall, b.tall, at);
    Put(four.carve, b.carve, at);
    Put(four.big, b.big, at);
    Put(four.towerCarved, b.towerCarved, at);
    Put(four.storm, f.storm, at);
    Put(four.boost, f.boost, at);
    Put(four.type, f.type, at);
    Put(four.dark, f.dark, at);
    Put(four.core, f.core, at);
}

HeapBody BodyOf(HeapsFour four, float4 at)
{
    HeapBody b;
    b.deck = Of(four.deck, at);
    b.scud = Of(four.scud, at);
    b.lift = Of(four.lift, at);
    b.thick = Of(four.thick, at);
    b.bottom = Of(four.bottom, at);
    b.top = Of(four.top, at);
    b.envelope = Of(four.envelope, at);
    b.cotton = Of(four.cotton, at);
    b.tall = Of(four.tall, at);
    b.carve = Of(four.carve, at);
    b.big = Of(four.big, at);
    b.towerCarved = Of(four.towerCarved, at);
    return b;
}

HeapForm FormOf(HeapsFour four, float4 at)
{
    HeapForm f = (HeapForm)0;
    f.storm = Of(four.storm, at);
    f.boost = Of(four.boost, at);
    f.type = Of(four.type, at);
    f.dark = Of(four.dark, at);
    f.core = Of(four.core, at);
    return f;
}

float2 TallBulged(float bulged, float layer, float2 warp, float4 wide, float land)
{
    float turn = layer * TallBulgeTurns + warp.x * 6.0;
    return (max(max(wide.g * 4.0, NearStormTower(wide)), land) > 0.05 ? 1.0 : 0.0) * bulged * float2(cos(turn), sin(turn)) * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, layer);
}

void HeavyOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float gather = saturate(_CloudFluff), split = HeapsSplit(), anvils = 0.0, scuds = 0.0, most = 0.0;
    float4 anvil = 0.0, turnX = FIRST_OF(s.wander), turnY = SECOND_OF(s.wander);
    Flats wideAt = (Flats)0, pushAt = (Flats)0, kindAt = (Flats)0, heavyAt = (Flats)0, headsAt = (Flats)0, cellsAt = (Flats)0, strayAt = (Flats)0, stormyAt = (Flats)0, iceAt = (Flats)0, smallAt = (Flats)0;
    HeapsFour heaps = (HeapsFour)0;
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned);
        float2 q = Of(s.q, at).xz;
        Put(wideAt, RegionPlace(Of(s.column, at), 2.0), at);
        Put(pushAt, SlicePlace(q, 3000.0), at);
        Put(kindAt, SlicePlace(q, 20000.0), at);
        Put(heavyAt, SlicePlace(q, 15000.0), at);
        Put(strayAt, SlicePlace(q, 6000.0), at);
        Put(headsAt, FootPlace(q * 0.4 + 5000.0, 24000.0), at);
        Put(cellsAt, FootPlace(q + Of(s.wander, at).xy * 3000.0, 24000.0), at);
    }
    float4x4 pushed = FLAT_ROWS(_CloudPush, sampler_CloudFoot, pushAt.x, pushAt.y, 0), strays = FLAT_ROWS(_CloudWarp, sampler_CloudFoot, strayAt.x, strayAt.y, 0);
    float4x4 cells = FLAT_ROWS(_CloudFoot, sampler_CloudFoot, cellsAt.x, cellsAt.y, 0);
    float4 heavy = FLAT_FOUR(_CloudPush, sampler_CloudFoot, heavyAt.x, heavyAt.y, 0, w), bulged = ShapeFour(s.q, TallBulgeSize, 0.0, 0.0) - 0.5;
    o.maps.wide = FLAT_ROWS(_CloudRegion, sampler_CloudRegion, wideAt.x, wideAt.y, 2.0);
    o.maps.push = FlatsOf(FIRST_OF(pushed) - 0.5, SECOND_OF(pushed) - 0.5);
    o.maps.kind = FLAT_FOUR(_CloudPush, sampler_CloudFoot, kindAt.x, kindAt.y, 0, z);
    o.maps.heads = FLAT_FOUR(_CloudFoot, sampler_CloudFoot, headsAt.x, headsAt.y, 0, r);
    o.field = FieldFour(s.layer, s.q, turnY, THIRD_OF(s.wander), FOURTH_OF(s.wander), s.wobbled);
    WeatherAlong(s, o);
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned), wide = Of(o.maps.wide, at);
        wide.gb *= Of(s.kept, at);
        float2 warp = Of(s.wander, at).xy, column = Of(s.column, at), isles = column + warp * 500.0, leans = column + warp * StormWobble;
        float layer = Of(s.layer, at), landKept = (1.0 - s.cast) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, wide.a)), land = LandAt(isles) * landKept;
        float2 swung = layer > TallBulgeFrom ? TallBulged(Of(bulged, at), layer, warp, wide, land) : 0.0;
        Put(stormyAt, RegionPlace(leans + swung, 1.0), at);
        Put(iceAt, RegionPlace(leans - _CloudWindDir * AnvilDownwind, 2.0), at);
        Put(smallAt, FootPlace(Of(s.q, at).xz * 4.0 + warp * 1500.0 + Of(o.maps.push, at) * 2400.0, 24000.0), at);
        Put(o.maps.land, LandAt(isles + swung) * landKept, at);
    }
    float4x4 ice = FLAT_ROWS(_CloudRegion, sampler_CloudRegion, iceAt.x, iceAt.y, 2.0);
    float4 stormy = FLAT_FOUR(_CloudRegion, sampler_CloudRegion, stormyAt.x, stormyAt.y, 1.0, g), small = FLAT_FOUR(_CloudFoot, sampler_CloudFoot, smallAt.x, smallAt.y, 0, r);
    float4 front = SheetsFour(s.column.x + turnX * 7000.0 + (THIRD_OF(strays) - 0.5) * 3000.0, s.column.y + turnY * 7000.0 + (FOURTH_OF(strays) - 0.5) * 3000.0);
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned), field = Of(o.field, at);
        float kept = Of(s.kept, at);
        HeapMaps m = (HeapMaps)0;
        m.gather = gather;
        m.split = split;
        m.layer = Of(s.layer, at);
        m.warp = Of(s.wander, at).xy;
        m.push = Of(o.maps.push, at);
        m.wide = Of(o.maps.wide, at);
        m.wide.gb *= kept;
        m.kind = Of(o.maps.kind, at);
        m.heads = Of(o.maps.heads, at);
        m.cells = Of(cells, at).xy;
        m.small = Of(small, at);
        m.rg = Of(o.rg, at) * kept;
        m.over = m.rg.a * (1.0 - split);
        m.land = Of(o.maps.land, at);
        m.towers = max(max(m.wide.g, m.wide.b) > 0.001 ? saturate(Of(stormy, at) * kept * TowersBroad) : 0.0, m.land);
        m.rg.r = max(m.rg.r, m.land * 1.2);
        m.rainSheet = Of(front, at) * kept;
        m.heapCells = lerp(m.cells, float2(lerp(field.r, field.a, split * SplitShare), field.g), gather);
        m.mountain = field.b;
        float4 iced = Of(ice, at);
        float summit = StormSummit(iced.b), over = m.layer < 0.5 ? 0.0 : NearStormTower(iced)
            * saturate((m.layer - summit + 0.1) / 0.04) * saturate((summit + 0.03 - m.layer) / 0.07);
        over = over < 0.05 ? 0.0 : over * kept;
        anvils = max(anvils, over);
        HeapForm f = HeapFormed(m);
        HeapBody b = HeapLifted(f, m);
        bool outside = OutOfTheLayer(m.layer), within = !outside && f.inward >= 0.02 && m.layer < f.top;
        float local = within ? 0.25 : 1.0;
        b.scud = within && m.layer < b.bottom + b.lift ? b.scud : 0.0;
        scuds = max(scuds, b.scud);
        [branch] if (within && b.scud <= 0.0) HeapSwelled(b, f, m, local);
        b.envelope = b.envelope < LumpsSeenFrom ? 0.0 : b.envelope;
        most = max(most, b.envelope);
        Kept(heaps, b, f, at);
        Put(anvil, over, at);
        Put(o.maps.rainSheet, m.rainSheet, at);
        Change(o.beside, within || over > 0.0 ? 1.0 : 0.0, at);
        Change(o.local, local, at);
        Change(o.storm, outside ? 0.0 : f.storm, at);
    }
    [branch] if (lumps && most > 0.0)
    {
        float4 stepLong = 25.0 + s.t * 0.006, stepDoubled = log2(stepLong), pushX = (o.maps.push.x * DeckPush + turnX * DeckWander) * heaps.deck, pushZ = (o.maps.push.y * DeckPush + turnY * DeckWander) * heaps.deck;
        Places qd = PlacesOf(s.q.x + pushX, s.q.y, s.q.z + pushZ), dq = PlacesOf(qd.x, qd.y + _CloudWind.y, qd.z);
        float4 broad = ShapeFour(qd, 4000.0, 0.0, 0.0), lumped = ShapeFour(qd, 1500.0, 0.31, 0.0);
        float4 fades = 0.0, coarser = 0.0;
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            Put(fades, 1.0 - smoothstep(NearLumps * 0.6, NearLumps, Of(s.t, at)), at);
            Put(coarser, smoothstep(0.35, 0.65, Of(turnX, at) + 0.5), at);
        }
        float4 mixed = lerp(ShapeFour(qd, 1000.0, 0.17, 0.0), ShapeFour(qd, 2400.0, 0.53, 0.0), coarser);
        LumpsFour l;
        l.small = 0.5;
        l.worn = DetailFour(dq, 600.0, 0.0, WornLodFour(stepDoubled, 600.0));
        l.mass = LumpFour(dq, 580.0, stepDoubled, FluffMass, ShownFour(stepLong, FluffMass), false);
        l.big = LumpFour(dq, 568.0, stepDoubled, FluffBig, ShownFour(stepLong, FluffBig), false);
        l.torn = l.worn;
        [branch] if (s.t.x < NearLumps)
        {
            l.torn = DetailFour(dq, 150.0, 0.37, WornLodFour(stepDoubled, 150.0));
            l.small = LumpFour(dq, 39.0, stepDoubled, FluffSmall, ShownFour(stepLong, FluffSmall) * fades, true);
        }
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            HeapBody body = BodyOf(heaps, at);
            HeapForm f = FormOf(heaps, at);
            HeapMaps m = (HeapMaps)0;
            m.gather = gather;
            m.mountain = Of(o.field, at).b;
            m.rainSheet = Of(o.maps.rainSheet, at);
            FluffLumps eats;
            eats.mass = Of(l.mass, at);
            eats.big = Of(l.big, at);
            eats.small = Of(l.small, at);
            eats.tiny = 0.5;
            float t = Of(s.t, at), local = Of(o.local, at), worn = Of(l.worn, at), deck = body.deck, wholeStorm = StormSize(f.dark) * saturate(f.core * 2.0), coarse = Of(turnX, at) + 0.5;
            float thick = deck > 0.0 ? lerp(saturate((Of(heavy, at) * 0.65 + (Of(o.maps.push.x, at) + 0.5) * 0.35 - DeckHeavyFrom) * DeckHeavySharp), 1.0, DeckHeartWhole * wholeStorm) : 1.0;
            body.carve *= lerp(1.0, lerp(DeckSmooth, DeckRough, saturate(coarse * 0.6 + thick * 0.6)), deck * (1.0 - wholeStorm));
            float n = Of(broad, at) * body.big + lerp(Of(lumped, at), Of(mixed, at), deck) * (1.0 - body.big), whole = smoothstep(0.0, CottonWhole, body.envelope);
            float v = HeapRough(body, n, false, whole), detail = 1.0 - smoothstep(25000.0, 50000.0, t), fine = 1.0 - smoothstep(3000.0, NearLumps, t);
            float dn = lerp(worn, worn * 0.65 + Of(l.torn, at) * 0.35, fine);
            if (v > -0.15) v -= HeapWorn(body, f, m, v, dn, local, detail, t);
            v -= FluffEaten(eats, v, lerp(0.6, 1.0, saturate(f.type + body.tall)) * (1.0 - deck), t) * FluffKept(body, f.type, local, false, whole);
            Change(o.dens, body.envelope > 0.0 ? HeapThick(body, f, m, v, lerp(0.5, dn, detail), thick, t, false) * f.boost : 0.0, at);
        }
    }
    [branch] if (lumps && max(scuds, anvils) > 0.0)
    {
        float4 ragged = ShapeFour(s.q.x / 1500.0 + 0.23, s.q.y / 600.0 + 0.23, s.q.z / 1500.0 + 0.23, 0.0) * 0.6 + DetailFour(s.q, 600.0, 0.61, 0.0) * 0.4;
        float4 iced = ShapeFour(s.q.x / 8000.0 + 0.4, s.q.y / 4000.0 + 0.4, s.q.z / 8000.0 + 0.4, 0.0) * (1.0 - AnvilFeather)
            + (ShapeFour(s.q, 1500.0, 0.7, 0.0) * 0.6 + DetailFour(s.q, 600.0, 0.2, 0.0) * 0.4) * AnvilFeather;
        STEPS_IN_TURN
        {
            float4 at = ByStep(turned);
            float scudded = Of(heaps.scud, at), lift = Of(heaps.lift, at), over = Of(anvil, at), high = lift > 0.0 ? (Of(s.layer, at) - Of(heaps.bottom, at)) / lift : 0.0;
            float scud = scudded < 0.02 ? 0.0 : saturate((Of(ragged, at) * saturate(high / 0.3) * saturate((1.0 - high) / 0.3) - (1.0 - scudded * ScudCover)) * 5.0) * ScudDense
                * (1.0 - smoothstep(ScudFarthest * 0.5, ScudFarthest, Of(s.t, at)));
            over = over > 0.0 ? saturate((over - AnvilCarve * (1.0 - Of(iced, at)) - 0.03) * AnvilEdge) : 0.0;
            Change(o.dens, max(Of(o.dens, at), max(scud, over) * Of(heaps.boost, at)), at);
        }
    }
}

bool StormInReach(int n, float3 from, float3 to)
{
    float2 at = _StormAfar[n].xy, along = to.xz - from.xz, off = from.xz - at;
    float share = saturate(-dot(off, along) / max(dot(along, along), 1.0));
    return StormMarchedShare(n) > 0.0 && _StormAfar[n].w > 0.0 && length(off + along * share) < AfarClearsTo * _StormAfar[n].z;
}

void StormOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float4 body = 0.0;
    o.dens = s.kept > 0.0 ? o.dens : 0.0;
    [loop] for (int n = 0; n < (int)_StormAfarWay.w; n++)
    {
        [branch] if (StormInReach(n, float3(s.p.x.x, s.p.y.x, s.p.z.x), float3(s.p.x.w, s.p.y.w, s.p.z.w)))
        {
            AfarStorm a = AfarStormOf(n);
            float grown = _StormAfar[n].w, shown = exp(-BodyComesByFar * (1.0 - StormMarchedShare(n)) - BodyComesByAge * (1.0 - grown));
            float4 finest = LongStepsReach, finer = LongStepsReach, scrap = LongStepsReach, broad = 0.0, streaks = 0.0, fine = 0.0, pixel = max(s.t * 0.004, 15.0);
            float4 x = s.p.x - _StormAfar[n].x, z = s.p.z - _StormAfar[n].y;
            [branch] if (lumps)
            {
                float4 liesX = x - a.way.x * AfarLeans, liesZ = z - a.way.y * AfarLeans, along = liesX * a.way.x + liesZ * a.way.y, aside = liesZ * a.way.x - liesX * a.way.y;
                finest = HeadsFour(s.p.y, z, x, AfarHeadsFinest, pixel);
                finer = HeadsFour(x, s.p.y, z, BodyFinest, pixel);
                broad = LooseFour(along / 26000.0, aside / 21000.0, a.slice + 0.1, 21000.0, pixel * 2.0);
                streaks = LooseFour(along / 15000.0, aside / 7500.0, a.slice + 0.6, 7500.0, pixel * 2.0);
                fine = LooseFour(along / 5200.0, aside / 2000.0, a.slice + 0.2, 2000.0, pixel * 2.0);
                scrap = ShapeFour((s.p.x + _CloudWind.x + _CloudBy.x) / ScrapsWide, s.p.y * 1.6 / ScrapsWide, (s.p.z + _CloudWind.z + _CloudBy.z) / ScrapsWide, 0.0);
            }
            StormReads reads = StormReadFour(s.p, _StormAfar[n].xy, a.slice, pixel);
            STEPS_IN_TURN
            {
                float4 at = ByStep(turned);
                float3 p = Of(s.p, at);
                float2 off = p.xz - _StormAfar[n].xy;
                float dist = Of(s.t, at), out_ = length(off) / a.radius;
                float solid = AfarBody(a, float3(off.x, p.y, off.y)), lumpy = AfarLumpy(a, p.y), skin = AfarSkinOf(solid, lumpy, Of(reads.heads, at)), base = BodyBaseOf(a, off, Of(reads.rag, at)), under;
                bool low = p.y < _CloudBase + 1500.0;
                base = out_ < 1.8 ? base : 0.0;
                skin -= skin < 500.0 ? AfarHeadsFinestHigh * lumpy * Of(finest, at) + BodyFinestHigh * lumpy * saturate(1.0 - dist / BodyFinestTill) * Of(finer, at) : 0.0;
                float loose = solid < AfarBareUpTo * lumpy ? (low ? max(skin, base - p.y) : skin) : 1e6;
                float scraps = a.iced > 0.0 ? VeilThick * a.iced * (lumps ? AfarIceOf(off - a.way * AfarLeans, a.way, a.radius, Of(broad, at), Of(streaks, at), Of(fine, at), under) : 0.0) * saturate(1.0 - abs(p.y - a.top * VeilHigh) / VeilDeep) : 0.0;
                if (low && out_ > 0.2 && out_ < 1.8)
                {
                    loose = min(loose, ShelfAt(a, off, p.y, Of(reads.rolled, at) * 2.0) - ShelfHeads * Of(reads.shelves, at));
                    scraps = dist < 16000.0 ? ScrapsThick * smoothstep(ScrapsFrom, ScrapsFrom + 0.3, Of(scrap, at)) * smoothstep(base + 60.0, base - 60.0, p.y)
                        * smoothstep(base - ScrapsHigh, base - ScrapsHigh * 0.4, p.y) * (1.0 - smoothstep(1.0, 1.5, out_)) : scraps;
                }
                float soft = BodySoft + dist * BodySoftAway, whole = smoothstep(soft * 0.4, -soft, loose), thick = out_ < AfarClearsTo ? shown * max(BodyThick * whole, scraps) : 0.0;
                [branch] if (thick > Of(body, at))
                {
                    Change(body, thick, at);
                    float grain = (solid - loose) / max(lumpy, 0.4), rise = p.y - _CloudBase;
                    [branch] if (thick > Of(o.dens, at))
                    {
                        Change(o.folds, scraps > BodyThick * whole ? ScrapsLit : lerp(FoldsDark, 1.0, smoothstep(-650.0, 500.0, grain)), at);
                        Change(o.storm, lerp(StormyMost, StormyLeast, smoothstep(StormyLow, min(StormyTill, 0.32 * (a.top - _CloudBase)), rise))
                            * lerp(0.62, 1.0, smoothstep(ShelfFromWide, ShelfWholeWide, a.radius)), at);
                        Change(o.local, saturate(0.12 + 0.6 * smoothstep(0.0, 0.8, rise / (a.top - _CloudBase)) + (solid - loose) / (900.0 * max(lumpy, 0.3)) * 0.5), at);
                    }
                }
            }
        }
    }
    o.dens = max(o.dens, body);
    o.beside = body > 0.001 ? 1.0 : s.kept > 0.0 ? o.beside : 0.0;
}

void CastOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float whole = s.whole - CastGathers * (1.0 - s.cast), any = 0.0;
    float4 rag = 0.0, cover = -10.0, up = s.p.y - _CloudBase;
    float4 sag = ShapeFour(EasedFour(s.q.x / 8000.0, 64.0), 0.83, EasedFour(s.q.z / 8000.0, 64.0), 0.0);
    o.castBends = CastBendsFour(s.q);
    o.castCover = CastTornFour(s.q, o.castBends, whole);
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned);
        float closed = CastClosed(Of(o.castCover, at), Of(s.t, at)), high = Of(up, at);
        [flatten] if (high > 0.0 && high <= CastDeep + CastSag && closed >= -CastRagged)
        {
            Change(cover, closed, at);
            any = 1.0;
        }
    }
    [branch] if (lumps && any > 0.0)
    {
        float4 stepLong = 25.0 + s.t * 0.006, stepDoubled = log2(stepLong);
        rag = LumpFour(s.q, 390.0, stepDoubled, 2400.0, ShownFour(stepLong, 2400.0), false) - 0.3
            + (s.t < 15000.0 ? (0.5 - LumpFour(s.q, 0.0, stepDoubled, 750.0, ShownFour(stepLong, 750.0), true)) * 0.75 : 0.0)
            + (s.t < 7000.0 ? (0.5 - LumpFour(s.q, 150.0, stepDoubled, 160.0, ShownFour(stepLong, 160.0) * (1.0 - s.t / 7000.0), true)) * 0.6 : 0.0);
    }
    STEPS_IN_TURN
    {
        float4 at = ByStep(turned);
        float covered = Of(cover, at), rises = Of(up, at), local = Of(o.local, at);
        bool within = covered > -5.0;
        float sheet = within && lumps ? CastThick(covered, CastWayOf(Of(o.castBends.x, at)), Of(sag, at), Of(rag, at), rises) : 0.0;
        float heaps = max(Of(o.dens, at) - CastClears * smoothstep(0.4, 1.0, s.cast), 0.0), high = within ? saturate(rises / CastDeep) : 1.0, here = sheet > 0.0 ? sheet / (sheet + heaps) : 0.0;
        Change(o.castHere, here, at);
        Change(o.local, heaps + sheet > 0.0 ? lerp(local, high, here) : min(local, high), at);
        Change(o.beside, max(Of(o.beside, at), within ? 1.0 : 0.0), at);
        Change(o.dens, heaps + sheet, at);
    }
}

void DensityOnRay(Stretch s, out OnRay o, bool lumps)
{
    o = (OnRay)0;
    o.local = 1.0;
    o.folds = 1.0;
    [branch] if (s.cast < 1.0)
    {
        [branch] if (s.plain > 0.5) PlainOnRay(s, o, lumps);
        else
        {
            [branch] if (max(max(s.kept.x, s.kept.y), max(s.kept.z, s.kept.w)) > 0.0) HeavyOnRay(s, o, lumps);
            [branch] if (_StormAfarWay.w > 0.0) StormOnRay(s, o, lumps);
        }
        [branch] if (max(s.p.y.x, s.p.y.w) >= SheetFrom && min(s.p.y.x, s.p.y.w) <= SheetTo) SheetsOnRay(s, o);
    }
    [branch] if (s.cast > 0.0) CastOnRay(s, o, lumps);
}

struct SpotMaps
{
    float4 wander, wide, kinds;
    float2 push;
};

struct TowardSun
{
    float2x4 x, y, z, dens;
    SpotMaps maps;
};

SpotMaps SpotMapsOf(Stretch s, OnRay o, float4 at)
{
    SpotMaps m;
    m.wander = Of(s.wander, at);
    m.wide = Of(o.maps.wide, at);
    m.wide.gb *= Of(s.kept, at);
    m.kinds = float4(Of(o.maps.kind, at), Of(o.maps.heads, at), Of(o.maps.land, at), Of(o.maps.rainSheet, at));
    m.push = Of(o.maps.push, at);
    return m;
}

Places RowOf(TowardSun a, int row) { return PlacesOf(a.x[row], a.y[row], a.z[row]); }

float3 PlaceOf(TowardSun a, float2x4 at) { return float3(Of(a.x, at), Of(a.y, at), Of(a.z, at)); }

void PlacesToward(inout TowardSun a, LightOnRay r, float3 way, float inside, float far, float3 spot, bool farHeap)
{
    EACH_ROW
    {
        float4 along = farHeap ? FarInside[row] * inside : 0.0, aside = farHeap ? FarReach[row] * far : 0.0, toward = farHeap ? 0.0 : LightGone[row];
        a.x[row] = spot.x + r.d.x * along + way.x * aside + r.from.x * toward;
        a.y[row] = spot.y + r.d.y * along + way.y * aside + r.from.y * toward;
        a.z[row] = spot.z + r.d.z * along + way.z * aside + r.from.z * toward;
    }
}

struct FieldSix
{
    float2x4 r, g, b, a;
};

float4 Of(FieldSix f, float2x4 at) { return float4(Of(f.r, at), Of(f.g, at), Of(f.b, at), Of(f.a, at)); }

void PlainTowardSun(inout TowardSun a)
{
    float split = HeapsSplit();
    float2x4 damp, over, n, mass, big;
    FieldSix field;
    EACH_ROW
    {
        float4 layer;
        Flats column;
        Places q = PlainFour(RowOf(a, row), layer, column), fq = PlacesOf(q.x, q.y + _CloudWind.y, q.z);
        float4x4 wander = WanderFour(q);
        float4 wobbled = WobbleFour(q);
        n[row] = (ShapeFour(q, 4000.0, 0.0, 0.0) + ShapeFour(q, 1500.0, 0.31, 0.0)) * 0.5;
        mass[row] = LumpFour(fq, 580.0, log2(FluffLightStep), FluffMass, ShownFour(FluffLightStep, FluffMass), false);
        big[row] = LumpFour(fq, 568.0, log2(FluffLightStep), FluffBig, ShownFour(FluffLightStep, FluffBig), false);
        float4x4 fields = FieldFour(layer, q, SECOND_OF(wander), THIRD_OF(wander), FOURTH_OF(wander), wobbled);
        float4x4 air = RegionFour(column.x + FIRST_OF(wander) * 9000.0, column.y + SECOND_OF(wander) * 9000.0, 0.0);
        field.r[row] = FIRST_OF(fields);
        field.g[row] = SECOND_OF(fields);
        field.b[row] = THIRD_OF(fields);
        field.a[row] = FOURTH_OF(fields);
        damp[row] = FIRST_OF(air);
        over[row] = FOURTH_OF(air);
    }
    LIGHTS_IN_TURN
    {
        float2x4 at = ByEight(lit_);
        float layer = (Of(a.y, at) - _CloudBase) / (_CloudTop - _CloudBase), overcast = Of(over, at) * (1.0 - split), top, mountain;
        float inward = PlainHeap(Of(field, at), saturate(max(Of(damp, at) * _CloudCoverage, overcast * 1.4)), top, mountain);
        float local = layer / top, envelope = !OutOfTheLayer(layer) && inward >= 0.02 && layer < top ? PlainSide(inward, mountain, local) * PlainBase(layer, 0.5) : 0.0;
        [branch] if (envelope >= LumpsSeenFrom)
        {
            bool last = lit_ == Sunward - 1;
            FluffLumps f;
            f.mass = last ? FluffBulge : Of(mass, at);
            f.big = last ? FluffBulge : Of(big, at);
            f.small = f.tiny = 0.5;
            float whole = smoothstep(0.0, CottonWhole, envelope) * CottonLightLumps, v = (envelope - CottonFrom) * CottonSteep + ((last ? 0.5 : Of(n, at)) - 0.5) * CottonLumps * whole;
            v -= FluffEaten(f, v, 1.0, -1.0) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * CottonBillows * whole;
            Put(a.dens, PlainThickLight(v) * (1.0 + 0.75 * Of(over, at) * (1.0 - split)), at);
        }
    }
}

void HeavyTowardSun(Stretch s, inout TowardSun a)
{
    float split = HeapsSplit(), gather = saturate(_CloudFluff);
    float2x4 bulged, damp, rains, over, cellsX, cellsY, small, broad, lumped, stormy;
    FlatsEight rgAt = (FlatsEight)0, cellsAt = (FlatsEight)0, smallAt = (FlatsEight)0, bulge = (FlatsEight)0, stormyAt = (FlatsEight)0;
    FieldSix field;
    LIGHTS_IN_TURN
    {
        float2x4 at = ByEight(lit_);
        float layer;
        float2 lean, warp = a.maps.wander.xy;
        float3 p = PlaceOf(a, at), q = PlainPlace(p, layer, lean);
        Put(rgAt, RegionPlace(p.xz - lean + warp * 9000.0, 0.0), at);
        Put(cellsAt, FootPlace(q.xz + warp * 3000.0, 24000.0), at);
        Put(smallAt, FootPlace(q.xz * 4.0 + warp * 1500.0 + a.maps.push * 2400.0, 24000.0), at);
    }
    EACH_ROW
    {
        float4 layer;
        Flats column;
        Places q = PlainFour(RowOf(a, row), layer, column);
        float4x4 rg = FLAT_ROWS(_CloudRegion, sampler_CloudRegion, rgAt.x[row], rgAt.y[row], 0), cells = FLAT_ROWS(_CloudFoot, sampler_CloudFoot, cellsAt.x[row], cellsAt.y[row], 0);
        float4x4 fields = FieldFour(layer, q, a.maps.wander.y, a.maps.wander.z, a.maps.wander.w, WobbleFour(q));
        bulged[row] = ShapeFour(q, TallBulgeSize, 0.0, 0.0) - 0.5;
        field.r[row] = FIRST_OF(fields);
        field.g[row] = SECOND_OF(fields);
        field.b[row] = THIRD_OF(fields);
        field.a[row] = FOURTH_OF(fields);
        damp[row] = FIRST_OF(rg);
        rains[row] = THIRD_OF(rg);
        over[row] = FOURTH_OF(rg);
        cellsX[row] = FIRST_OF(cells);
        cellsY[row] = SECOND_OF(cells);
        small[row] = FLAT_FOUR(_CloudFoot, sampler_CloudFoot, smallAt.x[row], smallAt.y[row], 0, r);
        broad[row] = ShapeFour(q, 4000.0, 0.0, 0.0);
        lumped[row] = ShapeFour(q, 1500.0, 0.31, 0.0);
    }
    LIGHTS_IN_TURN
    {
        float2x4 at = ByEight(lit_);
        float layer;
        float2 lean;
        float3 p = PlaceOf(a, at);
        PlainPlace(p, layer, lean);
        float2 swung = TallBulged(Of(bulged, at), layer, a.maps.wander.xy, a.maps.wide, a.maps.kinds.z);
        Put(bulge, swung, at);
        Put(stormyAt, RegionPlace(p.xz - lean + a.maps.wander.xy * StormWobble + swung, 1.0), at);
    }
    EACH_ROW stormy[row] = FLAT_FOUR(_CloudRegion, sampler_CloudRegion, stormyAt.x[row], stormyAt.y[row], 1.0, g);
    LIGHTS_IN_TURN
    {
        float2x4 at = ByEight(lit_);
        float2 lean;
        float3 p = PlaceOf(a, at);
        float4 fields = Of(field, at);
        float kept = StormKept(p.xz);
        HeapMaps m = (HeapMaps)0;
        PlainPlace(p, m.layer, lean);
        m.gather = gather;
        m.split = split;
        m.warp = a.maps.wander.xy;
        m.push = a.maps.push;
        m.wide = a.maps.wide;
        m.kind = a.maps.kinds.x;
        m.heads = a.maps.kinds.y;
        m.rainSheet = a.maps.kinds.w;
        m.rg = float4(Of(damp, at), 0.0, Of(rains, at), Of(over, at)) * kept;
        m.over = m.rg.a * (1.0 - split);
        m.land = LandAt(p.xz - lean + m.warp * 500.0 + float2(Of(bulge.x, at), Of(bulge.y, at))) * (1.0 - s.cast) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, m.wide.a));
        m.towers = max(max(m.wide.g, m.wide.b) > 0.001 ? saturate(Of(stormy, at) * kept * TowersBroad) : 0.0, m.land);
        m.rg.r = max(m.rg.r, m.land * 1.2);
        m.cells = float2(Of(cellsX, at), Of(cellsY, at));
        m.small = Of(small, at);
        m.heapCells = lerp(m.cells, float2(lerp(fields.r, fields.a, split * SplitShare), fields.g), gather);
        m.mountain = fields.b;
        HeapForm f = HeapFormed(m);
        HeapBody b = HeapLifted(f, m);
        [branch] if (kept > 0.0 && !OutOfTheLayer(m.layer) && f.inward >= 0.02 && m.layer < f.top && m.layer >= b.bottom + b.lift)
        {
            float local;
            HeapSwelled(b, f, m, local);
            float n = Of(broad, at) * b.big + Of(lumped, at) * (1.0 - b.big), v = HeapRough(b, n, true, smoothstep(0.0, CottonWhole, b.envelope));
            [flatten] if (b.envelope >= LumpsSeenFrom) Put(a.dens, HeapThick(b, f, m, v, 0.5, 1.0, -1.0, true) * f.boost, at);
        }
    }
}

void StormTowardSun(inout TowardSun a)
{
    float3 first = float3(a.x[0].x, a.y[0].x, a.z[0].x), last = float3(a.x[1].y, a.y[1].y, a.z[1].y);
    [loop] for (int n = 0; n < (int)_StormAfarWay.w; n++)
    {
        [branch] if (StormInReach(n, first, last))
        {
            AfarStorm s = AfarStormOf(n);
            float2x4 headsX, headsY, rag, rolled, shelves;
            EACH_ROW
            {
                StormReads reads = StormReadFour(RowOf(a, row), _StormAfar[n].xy, s.slice, 90.0);
                headsX[row] = reads.heads.x;
                headsY[row] = reads.heads.y;
                rag[row] = reads.rag;
                rolled[row] = reads.rolled;
                shelves[row] = reads.shelves;
            }
            LIGHTS_IN_TURN
            {
                float2x4 at = ByEight(lit_);
                float3 p = PlaceOf(a, at);
                float2 off = p.xz - _StormAfar[n].xy;
                float out_ = length(off) / s.radius;
                [branch] if (out_ < AfarClearsTo)
                {
                    float solid = AfarBody(s, float3(off.x, p.y, off.y)), lumpy = AfarLumpy(s, p.y), skin = AfarSkinOf(solid, lumpy, float2(Of(headsX, at), Of(headsY, at)));
                    float base = out_ < 1.8 ? BodyBaseOf(s, off, Of(rag, at)) : 0.0;
                    bool low = p.y < _CloudBase + 1500.0;
                    float loose = solid < AfarBareUpTo * lumpy ? (low ? max(skin, base - p.y) : skin) : 1e6;
                    loose = low && out_ > 0.2 && out_ < 1.8 ? min(loose, ShelfAt(s, off, p.y, Of(rolled, at) * 2.0) - ShelfHeads * Of(shelves, at)) : loose;
                    float under = low ? UnderBaseThick * smoothstep(base + 100.0, base - 100.0, p.y) * (1.0 - smoothstep(0.9, 1.3, out_)) : 0.0;
                    Change(a.dens, max(Of(a.dens, at), _StormAfar[n].w * max(BodyLightThick * smoothstep(120.0, -500.0, loose), under)), at);
                }
            }
        }
    }
}

void CastTowardSun(Stretch s, inout TowardSun a)
{
    float whole = s.whole - CastGathers * (1.0 - s.cast);
    float2x4 ways, torn, rag;
    float2 start = 0.0;
    EACH_ROW
    {
        float4 layer;
        Flats column;
        Places q = PlainFour(RowOf(a, row), layer, column);
        Flats bends = CastBendsFour(q);
        ways[row] = bends.x;
        torn[row] = CastTornFour(q, bends, whole);
        rag[row] = LumpFour(q, 390.0, log2(FluffLightStep), 2400.0, ShownFour(FluffLightStep, 2400.0), false) - 0.3;
        start = row == 0 ? float2(q.x.x, q.z.x) : start;
    }
    float sag = Noise2(start / 8000.0, 0.83);
    LIGHTS_IN_TURN
    {
        float2x4 at = ByEight(lit_);
        float up = Of(a.y, at) - _CloudBase, cover = CastClosed(Of(torn, at), -1.0);
        float sheet = up > 0.0 && up <= CastDeep + CastSag && cover >= -CastRagged ? CastThick(cover, CastWayOf(Of(ways, at)), sag, Of(rag, at), up) : 0.0;
        Change(a.dens, max(Of(a.dens, at) - CastClears * smoothstep(0.4, 1.0, s.cast), 0.0) + sheet, at);
    }
}

void DensityTowardSun(Stretch s, inout TowardSun a)
{
    a.dens = 0.0;
    [branch] if (s.cast < 1.0)
    {
        [branch] if (s.plain > 0.5) PlainTowardSun(a);
        else
        {
            HeavyTowardSun(s, a);
            [branch] if (_StormAfarWay.w > 0.0) StormTowardSun(a);
        }
    }
    [branch] if (s.cast > 0.0) CastTowardSun(s, a);
}

#endif
