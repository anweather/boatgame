// How thick the cloud is at several places of a ray at once (#1647, for CloudsTogether.hlsl): the reads that need only the place go out for all of them together, then those that need the first
// ones' answers, then the noise of the lumps, so a card waits three or four times for four places and not ten times for each. The sums are HeapsDensity.hlsl's, PlainHeaps.hlsl's and
// BrokenOvercast.hlsl's own; a near storm's body is StormBody.hlsl's with every read asked for, so a change there goes in both. Four places on the ray (OnRay), two times four toward the light
// (TowardSun). Only with the clouds' heaps gathered (_CloudFluff) and the eye under the clouds.
#ifndef BOAT_HEAPS_TOGETHER
#define BOAT_HEAPS_TOGETHER

#define EACH_STEP [unroll] for (int k = 0; k < 4; k++)
#define EACH_LIGHT [unroll] for (int j = 0; j < Sunward * 2; j++)

static const int Sunward = 6, SunwardLumps = 5;

static const float LumpsSeenFrom = 0.03, NearLumps = 9000.0, LongStepsReach = 1.0;

struct Stretch
{
    float3 p[4], q[4];
    float2 column[4];
    float layer[4], t[4];
    float4 wander[4];
    float wobbled[4];
    float kept[4];
    float cast, whole, plain;
};

struct OnRay
{
    float dens[4], local[4], storm[4], beside[4], castHere[4], castCover[4];
    float folds[4];
    float2 castBends[4];
    float4 rg[4], field[4];
    HeapMaps maps[4];
};

float4 RegionFlat(float2 xz, float mip)
{
    float2 uv = saturate((xz - _CloudRegionRect.xy) * _CloudRegionRect.z);
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, Smooth(uv, 128.0 / exp2(mip)), mip);
}

float4 Region2Flat(float2 xz)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate((xz - _CloudRegionRect.xy) * _CloudRegionRect.z), 0);
}

float ShapeAt(float3 at)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, 0).r;
}

float DetailAt(float3 at, float lod)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, at, lod).r;
}

float LumpAt(float3 at, float stepLong, float size, float shown, bool detail)
{
    float lod = min(max(log2(stepLong * (detail ? 32.0 : 64.0) / size) - FluffSharp, 0.0), FluffMipMost);
    return lerp(0.5, detail ? DetailAt(at / size, lod) : SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at / size, lod).r, saturate(shown));
}

void StretchRead(inout Stretch s)
{
    EACH_STEP
    {
        float2 lean;
        s.q[k] = PlainPlace(s.p[k], s.layer[k], lean);
        s.column[k] = s.p[k].xz - lean;
        s.wander[k] = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, s.q[k].xz / WanderSpan, 0);
        s.wobbled[k] = WobbleRead(s.q[k]);
    }
    float2 middle = 0.5 * (s.p[1].xz + s.p[2].xz);
    float4 broad = RegionFlat(middle, CastMip), round = RegionFlat(middle, RoundMip);
    float4 roofs[2];
    [unroll] for (int e = 0; e < 2; e++) roofs[e] = SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, (s.p[e * 3].xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
    s.plain = _CloudRegionRect.w > 0.5 && min(roofs[0].g, roofs[1].g) > 0.5 && !LandCloudNear(s.p[0].xz) && !LandCloudNear(s.p[3].xz) ? 1.0 : 0.0;
    s.cast = CastShareOf(middle, broad, round, s.whole);
    EACH_STEP s.kept[k] = StormKept(s.p[k].xz);
}

void WeatherAlong(Stretch s, inout OnRay o)
{
    float4 from = RegionFlat(s.column[0] + s.wander[0].xy * 9000.0, 0.0), to = RegionFlat(s.column[3] + s.wander[3].xy * 9000.0, 0.0);
    EACH_STEP o.rg[k] = lerp(from, to, saturate((s.t[k] - s.t[0]) / max(s.t[3] - s.t[0], 1.0)));
}

bool OutOfTheLayer(float layer)
{
    return layer < 0.0 || layer > 1.0;
}

void PlainOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float split = HeapsSplit(), pushed = PushAt(s.q[1].xz).x + 0.5, envelope[4], most = 0.0;
    EACH_STEP o.field[k] = FieldRead(s.layer[k], s.q[k], s.wander[k], s.wobbled[k]);
    WeatherAlong(s, o);
    EACH_STEP
    {
        float over = o.rg[k].a * (1.0 - split), top, mountain;
        float inward = PlainHeap(o.field[k], saturate(max(o.rg[k].r * _CloudCoverage, over * 1.4)), top, mountain);
        bool within = !OutOfTheLayer(s.layer[k]) && inward >= 0.02 && s.layer[k] < top;
        o.beside[k] = within ? 1.0 : 0.0;
        o.local[k] = within ? s.layer[k] / top : 1.0;
        o.storm[k] = over * 0.5;
        envelope[k] = within ? PlainSide(inward, mountain, o.local[k]) * PlainBase(s.layer[k], pushed) : 0.0;
        envelope[k] = envelope[k] < LumpsSeenFrom ? 0.0 : envelope[k];
        most = max(most, envelope[k]);
        o.dens[k] = 0.0;
    }
    [branch] if (lumps && most > 0.0)
    {
        float broad[4], middle[4], worn[4], torn[4];
        FluffLumps f[4];
        bool close = s.t[0] < NearLumps;
        EACH_STEP
        {
            float3 q = s.q[k], dq = q + float3(0, _CloudWind.y, 0);
            float stepLong = 25.0 + s.t[k] * 0.006;
            broad[k] = ShapeAt(q / 4000.0);
            middle[k] = ShapeAt(q / 1500.0 + 0.31);
            worn[k] = DetailAt(dq / 600.0, DetailLod(s.t[k], 600.0));
            f[k].mass = LumpAt(dq + 580.0, stepLong, FluffMass, FluffShown(stepLong, FluffMass), false);
            f[k].big = LumpAt(dq + 568.0, stepLong, FluffBig, FluffShown(stepLong, FluffBig), false);
            f[k].small = LumpAt(dq + 39.0, stepLong, FluffSmall, FluffShown(stepLong, FluffSmall) * (1.0 - smoothstep(FluffSmallTill * 0.5, FluffSmallTill, s.t[k])), true);
            f[k].tiny = 0.5;
            torn[k] = worn[k];
        }
        [branch] if (close)
        {
            EACH_STEP
            {
                float3 dq = s.q[k] + float3(0, _CloudWind.y, 0);
                float stepLong = 25.0 + s.t[k] * 0.006;
                torn[k] = DetailAt(dq / 150.0 + 0.37, DetailLod(s.t[k], 150.0));
                f[k].tiny = LumpAt(dq + 77.0, stepLong, FluffTiny, FluffShown(stepLong, FluffTiny) * (1.0 - smoothstep(FluffTinyTill * 0.5, FluffTinyTill, s.t[k])), true);
            }
        }
        EACH_STEP
        {
            float whole = smoothstep(0.0, CottonWhole, envelope[k]), t = s.t[k];
            float v = (envelope[k] - CottonFrom) * CottonSteep + ((broad[k] + middle[k]) * 0.5 - 0.5) * CottonLumps * whole;
            float detail = 1.0 - smoothstep(25000.0, 50000.0, t), fine = 1.0 - smoothstep(3000.0, NearLumps, t);
            float wispy = lerp(0.5, lerp(worn[k], worn[k] * 0.65 + torn[k] * 0.35, fine), detail);
            if (detail > 0.0) v -= FluffEaten(f[k], v, 1.0, t) * lerp(1.0, FluffCrown, saturate(o.local[k] * 2.0 - 0.6)) * CottonBillows * whole;
            o.dens[k] = envelope[k] > 0.0 ? PlainThick(v, wispy) * (1.0 + 1.5 * o.storm[k]) : 0.0;
        }
    }
}

void SheetsOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float amount[4];
    EACH_STEP amount[k] = TuftAmount(s.q[k]);
    float4 above = Region2Flat(s.column[1] + s.wander[1].xy * 7000.0);
    float any = 0.0, thick[4], v[4];
    EACH_STEP
    {
        float up = (s.p[k].y - TuftBottom) / TuftThick;
        v[k] = up < 0.0 || up > 1.0 || amount[k] < 0.01 ? 0.0 : TuftWholeAt(s.q[k], up, amount[k], thick[k]);
        v[k] = v[k] > 0.02 ? v[k] : 0.0;
        any = max(any, v[k]);
    }
    [branch] if (any > 0.0)
    {
        float lod[4], torn[4];
        EACH_STEP lod[k] = MarchLod(s.p[k], s.t[k], MidLayerTexel);
        EACH_STEP torn[k] = TuftTornAt(v[k], thick[k], s.q[k], lod[k]);
        EACH_STEP
        {
            float sheet = torn[k] * saturate(1.0 - above.g * 1.6) * (1.0 + 1.5 * o.storm[k]);
            sheet = v[k] > 0.0 ? sheet : 0.0;
            o.local[k] = sheet > 0.0 && o.beside[k] < 0.5 ? TuftLit(s.p[k].y) : o.local[k];
            o.beside[k] = sheet > 0.001 ? 1.0 : o.beside[k];
            o.dens[k] = max(o.dens[k], sheet);
        }
    }
}

void HeavyOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float gather = saturate(_CloudFluff), split = HeapsSplit(), bulged[4], anvils = 0.0, scuds = 0.0, most = 0.0, thin = 0.0;
    float2 stray[4], isles[4];
    float4 front[4], ice[4];
    float anvil[4], heavy[4];
    HeapForm f[4];
    HeapBody b[4];
    EACH_STEP
    {
        HeapMaps m = (HeapMaps)0;
        float3 q = s.q[k];
        m.gather = gather;
        m.split = split;
        m.layer = s.layer[k];
        m.warp = s.wander[k].xy;
        m.wide = RegionFlat(s.column[k], 2.0);
        m.kind = KindAt(q.xz);
        m.push = PushAt(q.xz);
        m.heads = Footprints(q.xz * 0.4 + 5000.0, 24000.0).r;
        m.cells = Footprints(q.xz + m.warp * 3000.0, 24000.0);
        o.maps[k] = m;
        o.field[k] = FieldRead(m.layer, q, s.wander[k], s.wobbled[k]);
        bulged[k] = ShapeAt(q / TallBulgeSize) - 0.5;
        stray[k] = StrayOver(q.xz, 6000.0);
        heavy[k] = HeavyAt(q.xz);
    }
    WeatherAlong(s, o);
    EACH_STEP
    {
        HeapMaps m = o.maps[k];
        m.wide.gb *= s.kept[k];
        m.rg = o.rg[k] * s.kept[k];
        m.over = m.rg.a * (1.0 - split);
        isles[k] = s.column[k] + m.warp * 500.0;
        float landKept = (1.0 - s.cast) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, m.wide.a)), turn = m.layer * TallBulgeTurns + m.warp.x * 6.0;
        m.land = LandAt(isles[k]) * landKept;
        float bulges = m.layer > TallBulgeFrom && max(max(m.wide.g * 4.0, NearStormTower(m.wide)), m.land) > 0.05 ? 1.0 : 0.0;
        float2 bulge = bulges * bulged[k] * float2(cos(turn), sin(turn)) * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, m.layer);
        m.land = LandAt(isles[k] + bulge) * landKept;
        float2 at = s.column[k] + m.warp * StormWobble;
        m.towers = max(max(m.wide.g, m.wide.b) > 0.001 ? saturate(RegionFlat(at + bulge, 1.0).g * s.kept[k] * TowersBroad) : 0.0, m.land);
        m.rg.r = max(m.rg.r, m.land * 1.2);
        front[k] = Region2Flat(s.column[k] + m.warp * 7000.0 + stray[k] * 3000.0);
        ice[k] = RegionFlat(at - _CloudWindDir * AnvilDownwind, 2.0);
        m.small = Footprints(s.q[k].xz * 4.0 + m.warp * 1500.0 + m.push * 2400.0, 24000.0).r;
        o.maps[k] = m;
    }
    EACH_STEP
    {
        HeapMaps m = o.maps[k];
        m.rainSheet = front[k].b * s.kept[k];
        m.heapCells = lerp(m.cells, float2(lerp(o.field[k].r, o.field[k].a, split * SplitShare), o.field[k].g), gather);
        m.mountain = o.field[k].b;
        m.alone = gather >= 1.0 && m.rainSheet <= 0.0 && m.over <= FairSheetFrom;
        float summit = StormSummit(ice[k].b);
        anvil[k] = m.layer < 0.5 ? 0.0 : NearStormTower(ice[k]) * saturate((m.layer - summit + 0.1) / 0.04) * saturate((summit + 0.03 - m.layer) / 0.07);
        anvil[k] = anvil[k] < 0.05 ? 0.0 : anvil[k] * s.kept[k];
        anvils = max(anvils, anvil[k]);
        f[k] = HeapFormed(m);
        b[k] = HeapLifted(f[k], m);
        o.maps[k] = m;
        bool outside = OutOfTheLayer(m.layer), within = !outside && f[k].inward >= 0.02 && m.layer < f[k].top;
        o.beside[k] = within || anvil[k] > 0.0 ? 1.0 : 0.0;
        o.local[k] = within ? 0.25 : 1.0;
        o.storm[k] = outside ? 0.0 : f[k].storm;
        o.dens[k] = 0.0;
        b[k].scud = within && m.layer < b[k].bottom + b[k].lift ? b[k].scud : 0.0;
        scuds = max(scuds, b[k].scud);
        [flatten] if (within && b[k].scud <= 0.0) HeapSwelled(b[k], f[k], m, o.local[k]);
        b[k].envelope = b[k].envelope < LumpsSeenFrom ? 0.0 : b[k].envelope;
        most = max(most, b[k].envelope);
    }
    [branch] if (lumps && most > 0.0)
    {
        float broad[4], lumped[4], mixed[4], worn[4], torn[4];
        FluffLumps l[4];
        bool close = s.t[0] < NearLumps;
        EACH_STEP
        {
            HeapMaps m = o.maps[k];
            float3 qd = s.q[k] + float3(m.push.x * DeckPush + m.warp.x * DeckWander, 0.0, m.push.y * DeckPush + m.warp.y * DeckWander) * b[k].deck, dq = qd + float3(0, _CloudWind.y, 0);
            float stepLong = 25.0 + s.t[k] * 0.006;
            broad[k] = ShapeAt(qd / 4000.0);
            lumped[k] = ShapeAt(qd / 1500.0 + 0.31);
            mixed[k] = lerp(ShapeAt(qd / 1000.0 + 0.17), ShapeAt(qd / 2400.0 + 0.53), smoothstep(0.35, 0.65, m.warp.x + 0.5));
            worn[k] = DetailAt(dq / 600.0, DetailLod(s.t[k], 600.0));
            l[k].mass = LumpAt(dq + 580.0, stepLong, FluffMass, FluffShown(stepLong, FluffMass), false);
            l[k].big = LumpAt(dq + 568.0, stepLong, FluffBig, FluffShown(stepLong, FluffBig), false);
            l[k].small = 0.5;
            l[k].tiny = 0.5;
            torn[k] = worn[k];
        }
        [branch] if (close)
        {
            EACH_STEP
            {
                HeapMaps m = o.maps[k];
                float3 dq = s.q[k] + float3(m.push.x * DeckPush + m.warp.x * DeckWander, _CloudWind.y, m.push.y * DeckPush + m.warp.y * DeckWander) * float3(b[k].deck, 1.0, b[k].deck);
                float stepLong = 25.0 + s.t[k] * 0.006;
                torn[k] = DetailAt(dq / 150.0 + 0.37, DetailLod(s.t[k], 150.0));
                l[k].small = LumpAt(dq + 39.0, stepLong, FluffSmall, FluffShown(stepLong, FluffSmall) * (1.0 - smoothstep(NearLumps * 0.6, NearLumps, s.t[k])), true);
            }
        }
        EACH_STEP
        {
            HeapMaps m = o.maps[k];
            HeapBody body = b[k];
            float t = s.t[k], deck = body.deck, wholeStorm = StormSize(f[k].dark) * saturate(f[k].core * 2.0), coarse = m.warp.x + 0.5;
            float thick = deck > 0.0 ? lerp(saturate((heavy[k] * 0.65 + (m.push.x + 0.5) * 0.35 - DeckHeavyFrom) * DeckHeavySharp), 1.0, DeckHeartWhole * wholeStorm) : 1.0;
            body.carve *= lerp(1.0, lerp(DeckSmooth, DeckRough, saturate(coarse * 0.6 + thick * 0.6)), deck * (1.0 - wholeStorm));
            float n = broad[k] * body.big + lerp(lumped[k], mixed[k], deck) * (1.0 - body.big), whole = smoothstep(0.0, CottonWhole, body.envelope);
            float v = HeapRough(body, n, false, whole), detail = 1.0 - smoothstep(25000.0, 50000.0, t), fine = 1.0 - smoothstep(3000.0, NearLumps, t);
            float dn = lerp(worn[k], worn[k] * 0.65 + torn[k] * 0.35, fine);
            if (v > -0.15) v -= HeapWorn(body, f[k], m, v, dn, o.local[k], detail, t);
            v -= FluffEaten(l[k], v, lerp(0.6, 1.0, saturate(f[k].type + body.tall)) * (1.0 - deck), t) * FluffKept(body, f[k].type, o.local[k], false, whole);
            o.dens[k] = body.envelope > 0.0 ? HeapThick(body, f[k], m, v, lerp(0.5, dn, detail), thick, t, false) * f[k].boost : 0.0;
        }
    }
    [branch] if (lumps && max(scuds, anvils) > 0.0)
    {
        EACH_STEP
        {
            float3 q = s.q[k];
            float high = b[k].lift > 0.0 ? (s.layer[k] - b[k].bottom) / b[k].lift : 0.0;
            float ragged = ShapeAt(q / float3(1500.0, 600.0, 1500.0) + 0.23) * 0.6 + DetailAt(q / 600.0 + 0.61, 0.0) * 0.4;
            float scud = b[k].scud < 0.02 ? 0.0 : saturate((ragged * saturate(high / 0.3) * saturate((1.0 - high) / 0.3) - (1.0 - b[k].scud * ScudCover)) * 5.0) * ScudDense
                * (1.0 - smoothstep(ScudFarthest * 0.5, ScudFarthest, s.t[k]));
            float iced = ShapeAt(q / float3(8000.0, 4000.0, 8000.0) + 0.4) * (1.0 - AnvilFeather)
                + (ShapeAt(q / 1500.0 + 0.7) * 0.6 + DetailAt(q / 600.0 + 0.2, 0.0) * 0.4) * AnvilFeather;
            float over = anvil[k] > 0.0 ? saturate((anvil[k] - AnvilCarve * (1.0 - iced) - 0.03) * AnvilEdge) : 0.0;
            o.dens[k] = max(o.dens[k], max(scud, over) * f[k].boost);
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
    float body[4];
    EACH_STEP
    {
        body[k] = 0.0;
        o.dens[k] = s.kept[k] > 0.0 ? o.dens[k] : 0.0;
    }
    [loop] for (int n = 0; n < (int)_StormAfarWay.w; n++)
    {
        [branch] if (StormInReach(n, s.p[0], s.p[3]))
        {
            float grown = _StormAfar[n].w, shown = exp(-BodyComesByFar * (1.0 - StormMarchedShare(n)) - BodyComesByAge * (1.0 - grown));
            float finest[4], finer[4], veil[4], scrap[4];
            EACH_STEP
            {
                finest[k] = finer[k] = scrap[k] = LongStepsReach;
                veil[k] = 0.0;
            }
            [branch] if (lumps)
            {
                EACH_STEP
                {
                    AfarStorm b = AfarStormOf(n);
                    float2 off = s.p[k].xz - _StormAfar[n].xy, with_ = s.p[k].xz + _CloudWind.xz + _CloudBy.xz;
                    float3 q = float3(off.x, s.p[k].y, off.y);
                    float under;
                    b.pixel = max(s.t[k] * 0.004, 15.0);
                    finest[k] = AfarHeadsOf(q.yzx, AfarHeadsFinest, b.pixel);
                    finer[k] = AfarHeadsOf(q, BodyFinest, b.pixel);
                    veil[k] = AfarIceAt(q.xz - b.way * AfarLeans, b.way, b.radius, b.slice, b.pixel * 2.0, under);
                    scrap[k] = ShapeAt(float3(with_.x, s.p[k].y * 1.6, with_.y) / ScrapsWide);
                }
            }
            EACH_STEP
            {
                AfarStorm a = AfarStormOf(n);
                float3 p = s.p[k];
                float2 off = p.xz - _StormAfar[n].xy, with_ = p.xz + _CloudWind.xz + _CloudBy.xz;
                float dist = s.t[k], out_ = length(off) / a.radius;
                a.pixel = max(dist * 0.004, 15.0);
                float3 q = float3(off.x, p.y, off.y);
                float solid = AfarBody(a, q), lumpy = AfarLumpy(a, p.y), skin = AfarSkin(a, q), base = BodyBase(a, off, with_);
                float rolls = ShapeAt(float3(with_.x, p.y * 2.0, with_.y) / 4200.0) - 0.5, shelf = AfarHeadsOf(q + 700.0, 2300.0, a.pixel);
                bool low = p.y < _CloudBase + 1500.0;
                base = out_ < 1.8 ? base : 0.0;
                skin -= skin < 500.0 ? AfarHeadsFinestHigh * lumpy * finest[k] + BodyFinestHigh * lumpy * saturate(1.0 - dist / BodyFinestTill) * finer[k] : 0.0;
                float loose = solid < AfarBareUpTo * lumpy ? (low ? max(skin, base - p.y) : skin) : 1e6;
                float scraps = a.iced > 0.0 ? VeilThick * a.iced * veil[k] * saturate(1.0 - abs(p.y - a.top * VeilHigh) / VeilDeep) : 0.0;
                if (low && out_ > 0.2 && out_ < 1.8)
                {
                    loose = min(loose, ShelfAt(a, off, p.y, rolls * 2.0) - ShelfHeads * shelf);
                    scraps = dist < 16000.0 ? ScrapsThick * smoothstep(ScrapsFrom, ScrapsFrom + 0.3, scrap[k]) * smoothstep(base + 60.0, base - 60.0, p.y)
                        * smoothstep(base - ScrapsHigh, base - ScrapsHigh * 0.4, p.y) * (1.0 - smoothstep(1.0, 1.5, out_)) : scraps;
                }
                float soft = BodySoft + dist * BodySoftAway, whole = smoothstep(soft * 0.4, -soft, loose), thick = out_ < AfarClearsTo ? shown * max(BodyThick * whole, scraps) : 0.0;
                if (thick > body[k])
                {
                    body[k] = thick;
                    float grain = (solid - loose) / max(lumpy, 0.4), rise = p.y - _CloudBase;
                    if (thick > o.dens[k])
                    {
                        o.folds[k] = scraps > BodyThick * whole ? ScrapsLit : lerp(FoldsDark, 1.0, smoothstep(-650.0, 500.0, grain));
                        o.storm[k] = lerp(StormyMost, StormyLeast, smoothstep(StormyLow, min(StormyTill, 0.32 * (a.top - _CloudBase)), rise))
                            * lerp(0.62, 1.0, smoothstep(ShelfFromWide, ShelfWholeWide, a.radius));
                        o.local[k] = saturate(0.12 + 0.6 * smoothstep(0.0, 0.8, rise / (a.top - _CloudBase)) + (solid - loose) / (900.0 * max(lumpy, 0.3)) * 0.5);
                    }
                }
            }
        }
    }
    EACH_STEP
    {
        o.dens[k] = max(o.dens[k], body[k]);
        o.beside[k] = body[k] > 0.001 ? 1.0 : s.kept[k] > 0.0 ? o.beside[k] : 0.0;
    }
}

void CastOnRay(Stretch s, inout OnRay o, bool lumps)
{
    float sag[4], rag[4], cover[4], up[4], whole = s.whole - CastGathers * (1.0 - s.cast), any = 0.0;
    EACH_STEP
    {
        o.castBends[k] = CastBends(s.q[k].xz);
        sag[k] = Noise2(s.q[k].xz / 8000.0, 0.83);
    }
    EACH_STEP
    {
        o.castCover[k] = CastTorn(s.q[k].xz, o.castBends[k], whole);
        cover[k] = CastClosed(o.castCover[k], s.t[k]);
        up[k] = s.p[k].y - _CloudBase;
        bool within = up[k] > 0.0 && up[k] <= CastDeep + CastSag && cover[k] >= -CastRagged;
        cover[k] = within ? cover[k] : -10.0;
        any = max(any, within ? 1.0 : 0.0);
        rag[k] = 0.0;
    }
    [branch] if (lumps && any > 0.0)
    {
        EACH_STEP
        {
            float stepLong = 25.0 + s.t[k] * 0.006, t = s.t[k];
            rag[k] = LumpAt(s.q[k] + 390.0, stepLong, 2400.0, FluffShown(stepLong, 2400.0), false) - 0.3
                + (t < 15000.0 ? (0.5 - LumpAt(s.q[k], stepLong, 750.0, FluffShown(stepLong, 750.0), true)) * 0.75 : 0.0)
                + (t < 7000.0 ? (0.5 - LumpAt(s.q[k] + 150.0, stepLong, 160.0, FluffShown(stepLong, 160.0) * (1.0 - t / 7000.0), true)) * 0.6 : 0.0);
        }
    }
    EACH_STEP
    {
        bool within = cover[k] > -5.0;
        float sheet = within && lumps ? CastThick(cover[k], CastWayOf(o.castBends[k].x), sag[k], rag[k], up[k]) : 0.0;
        float heaps = max(o.dens[k] - CastClears * smoothstep(0.4, 1.0, s.cast), 0.0), high = within ? saturate(up[k] / CastDeep) : 1.0;
        o.castHere[k] = sheet > 0.0 ? sheet / (sheet + heaps) : 0.0;
        o.local[k] = heaps + sheet > 0.0 ? lerp(o.local[k], high, o.castHere[k]) : min(o.local[k], high);
        o.beside[k] = max(o.beside[k], within ? 1.0 : 0.0);
        o.dens[k] = heaps + sheet;
    }
}

void DensityOnRay(Stretch s, inout OnRay o, bool lumps)
{
    EACH_STEP
    {
        o.dens[k] = 0.0;
        o.local[k] = 1.0;
        o.storm[k] = 0.0;
        o.folds[k] = 1.0;
        o.beside[k] = 0.0;
        o.castHere[k] = 0.0;
        o.castCover[k] = 0.0;
        o.castBends[k] = 0.0;
        o.rg[k] = 0.0;
        o.field[k] = 0.0;
        o.maps[k] = (HeapMaps)0;
    }
    [branch] if (s.cast < 1.0)
    {
        [branch] if (s.plain > 0.5) PlainOnRay(s, o, lumps);
        else
        {
            [branch] if (max(max(s.kept[0], s.kept[1]), max(s.kept[2], s.kept[3])) > 0.0) HeavyOnRay(s, o, lumps);
            [branch] if (_StormAfarWay.w > 0.0) StormOnRay(s, o, lumps);
        }
        [branch] if (max(s.p[0].y, s.p[3].y) >= SheetFrom && min(s.p[0].y, s.p[3].y) <= SheetTo) SheetsOnRay(s, o, lumps);
    }
    [branch] if (s.cast > 0.0) CastOnRay(s, o, lumps);
}

struct TowardSun
{
    float3 p[Sunward * 2];
    float dens[Sunward * 2];
    float4 rg[2];
    float4 wander[2];
    HeapMaps maps[2];
    float2 castBends[2];
};

void PlainTowardSun(Stretch s, inout TowardSun a)
{
    float split = HeapsSplit(), layer[Sunward * 2], envelope[Sunward * 2], local[Sunward * 2], most = 0.0;
    float3 q[Sunward * 2];
    float4 wander[Sunward * 2], field[Sunward * 2], air[Sunward * 2];
    float2 column[Sunward * 2];
    float wobbled[Sunward * 2];
    EACH_LIGHT
    {
        float2 lean;
        q[j] = PlainPlace(a.p[j], layer[j], lean);
        column[j] = a.p[j].xz - lean;
        wander[j] = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q[j].xz / WanderSpan, 0);
        wobbled[j] = WobbleRead(q[j]);
    }
    EACH_LIGHT
    {
        field[j] = FieldRead(layer[j], q[j], wander[j], wobbled[j]);
        air[j] = RegionFlat(column[j] + wander[j].xy * 9000.0, 0.0);
    }
    EACH_LIGHT
    {
        float4 rg = air[j];
        float over = rg.a * (1.0 - split), top, mountain;
        float inward = PlainHeap(field[j], saturate(max(rg.r * _CloudCoverage, over * 1.4)), top, mountain);
        local[j] = layer[j] / top;
        envelope[j] = !OutOfTheLayer(layer[j]) && inward >= 0.02 && layer[j] < top ? PlainSide(inward, mountain, local[j]) * PlainBase(layer[j], 0.5) : 0.0;
        most = max(most, envelope[j]);
        a.dens[j] = 0.0;
    }
    [branch] if (most > LumpsSeenFrom)
    {
        float n[Sunward * 2];
        FluffLumps f[Sunward * 2];
        EACH_LIGHT
        {
            n[j] = 0.5;
            f[j].mass = f[j].big = FluffBulge;
            f[j].small = f[j].tiny = 0.5;
            [flatten] if (j % Sunward < SunwardLumps)
            {
                float3 fq = q[j] + float3(0, _CloudWind.y, 0);
                n[j] = (ShapeAt(q[j] / 4000.0) + ShapeAt(q[j] / 1500.0 + 0.31)) * 0.5;
                f[j].mass = LumpAt(fq + 580.0, FluffLightStep, FluffMass, FluffShown(FluffLightStep, FluffMass), false);
                f[j].big = LumpAt(fq + 568.0, FluffLightStep, FluffBig, FluffShown(FluffLightStep, FluffBig), false);
            }
        }
        EACH_LIGHT
        {
            float whole = smoothstep(0.0, CottonWhole, envelope[j]) * CottonLightLumps, v = (envelope[j] - CottonFrom) * CottonSteep + (n[j] - 0.5) * CottonLumps * whole;
            v -= FluffEaten(f[j], v, 1.0, -1.0) * lerp(1.0, FluffCrown, saturate(local[j] * 2.0 - 0.6)) * CottonBillows * whole;
            a.dens[j] = envelope[j] < LumpsSeenFrom ? 0.0 : PlainThickLight(v) * (1.0 + 0.75 * air[j].a * (1.0 - split));
        }
    }
}

void HeavyTowardSun(Stretch s, inout TowardSun a)
{
    float split = HeapsSplit(), layer[Sunward * 2], envelope[Sunward * 2], local[Sunward * 2], bulged[Sunward * 2], wobbled[Sunward * 2], most = 0.0;
    float2 column[Sunward * 2], bulge[Sunward * 2];
    float3 q[Sunward * 2];
    float4 field[Sunward * 2], rg[Sunward * 2], stormy[Sunward * 2];
    float2 cells[Sunward * 2];
    float small[Sunward * 2], kept[Sunward * 2];
    HeapForm f[Sunward * 2];
    HeapBody b[Sunward * 2];
    EACH_LIGHT
    {
        float2 lean;
        q[j] = PlainPlace(a.p[j], layer[j], lean);
        column[j] = a.p[j].xz - lean;
        HeapMaps m = a.maps[j / Sunward];
        bulged[j] = ShapeAt(q[j] / TallBulgeSize) - 0.5;
        wobbled[j] = WobbleRead(q[j]);
        rg[j] = RegionFlat(column[j] + m.warp * 9000.0, 0.0);
        cells[j] = Footprints(q[j].xz + m.warp * 3000.0, 24000.0);
        small[j] = Footprints(q[j].xz * 4.0 + m.warp * 1500.0 + m.push * 2400.0, 24000.0).r;
    }
    EACH_LIGHT
    {
        kept[j] = StormKept(a.p[j].xz);
        rg[j] *= kept[j];
    }
    EACH_LIGHT
    {
        HeapMaps m = a.maps[j / Sunward];
        float turn = layer[j] * TallBulgeTurns + m.warp.x * 6.0;
        bulge[j] = bulged[j] * float2(cos(turn), sin(turn)) * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, layer[j])
            * (max(max(m.wide.g * 4.0, NearStormTower(m.wide)), m.land) > 0.05 ? 1.0 : 0.0);
        stormy[j] = RegionFlat(column[j] + m.warp * StormWobble + bulge[j], 1.0);
        field[j] = FieldRead(layer[j], q[j], a.wander[j / Sunward], wobbled[j]);
    }
    EACH_LIGHT
    {
        HeapMaps m = a.maps[j / Sunward];
        m.layer = layer[j];
        m.rg = rg[j];
        m.over = m.rg.a * (1.0 - split);
        m.land = LandAt(column[j] + m.warp * 500.0 + bulge[j]) * (1.0 - s.cast) * (1.0 - m.gather * smoothstep(LandCapFrom, LandCapGone, m.wide.a));
        m.towers = max(max(m.wide.g, m.wide.b) > 0.001 ? saturate(stormy[j].g * kept[j] * TowersBroad) : 0.0, m.land);
        m.rg.r = max(m.rg.r, m.land * 1.2);
        m.cells = cells[j];
        m.small = small[j];
        m.heapCells = lerp(m.cells, float2(lerp(field[j].r, field[j].a, split * SplitShare), field[j].g), m.gather);
        m.mountain = field[j].b;
        f[j] = HeapFormed(m);
        b[j] = HeapLifted(f[j], m);
        bool within = !OutOfTheLayer(m.layer) && f[j].inward >= 0.02 && m.layer < f[j].top && m.layer >= b[j].bottom + b[j].lift;
        local[j] = 1.0;
        [flatten] if (within) HeapSwelled(b[j], f[j], m, local[j]);
        b[j].envelope = b[j].envelope < LumpsSeenFrom ? 0.0 : b[j].envelope;
        most = max(most, b[j].envelope);
        a.dens[j] = 0.0;
    }
    [branch] if (most > 0.0)
    {
        float broad[Sunward * 2], lumped[Sunward * 2];
        EACH_LIGHT
        {
            broad[j] = ShapeAt(q[j] / 4000.0);
            lumped[j] = ShapeAt(q[j] / 1500.0 + 0.31);
        }
        EACH_LIGHT
        {
            HeapMaps m = a.maps[j / Sunward];
            float n = broad[j] * b[j].big + lumped[j] * (1.0 - b[j].big), whole = smoothstep(0.0, CottonWhole, b[j].envelope), v = HeapRough(b[j], n, true, whole);
            a.dens[j] = b[j].envelope > 0.0 && kept[j] > 0.0 ? HeapThick(b[j], f[j], m, v, 0.5, 1.0, -1.0, true) * f[j].boost : 0.0;
        }
    }
}

void StormTowardSun(inout TowardSun a)
{
    [loop] for (int n = 0; n < (int)_StormAfarWay.w; n++)
    {
        [branch] if (StormInReach(n, a.p[0], a.p[Sunward - 1]) || StormInReach(n, a.p[Sunward], a.p[2 * Sunward - 1]))
        {
            EACH_LIGHT
            {
                AfarStorm s = AfarStormOf(n);
                float3 p = a.p[j];
                float2 off = p.xz - _StormAfar[n].xy, with_ = p.xz + _CloudWind.xz + _CloudBy.xz;
                float out_ = length(off) / s.radius;
                s.pixel = 90.0;
                float3 q = float3(off.x, p.y, off.y);
                float solid = AfarBody(s, q), lumpy = AfarLumpy(s, p.y), skin = AfarSkin(s, q), base = BodyBase(s, off, with_);
                float rolls = ShapeAt(float3(with_.x, p.y * 2.0, with_.y) / 4200.0) - 0.5, shelf = AfarHeadsOf(q + 700.0, 2300.0, s.pixel);
                bool low = p.y < _CloudBase + 1500.0;
                base = out_ < 1.8 ? base : 0.0;
                float loose = solid < AfarBareUpTo * lumpy ? (low ? max(skin, base - p.y) : skin) : 1e6;
                loose = low && out_ > 0.2 && out_ < 1.8 ? min(loose, ShelfAt(s, off, p.y, rolls * 2.0) - ShelfHeads * shelf) : loose;
                float under = low ? UnderBaseThick * smoothstep(base + 100.0, base - 100.0, p.y) * (1.0 - smoothstep(0.9, 1.3, out_)) : 0.0;
                a.dens[j] = max(a.dens[j], out_ < AfarClearsTo ? _StormAfar[n].w * max(BodyLightThick * smoothstep(120.0, -500.0, loose), under) : 0.0);
            }
        }
    }
}

void CastTowardSun(Stretch s, inout TowardSun a)
{
    float whole = s.whole - CastGathers * (1.0 - s.cast), cover[Sunward * 2], rag[Sunward * 2], sag[2];
    float3 q[Sunward * 2];
    float2 bends[Sunward * 2];
    EACH_LIGHT
    {
        float layer;
        float2 lean;
        q[j] = PlainPlace(a.p[j], layer, lean);
        bends[j] = CastBends(q[j].xz);
    }
    EACH_LIGHT
    {
        cover[j] = CastClosed(CastTorn(q[j].xz, bends[j], whole), -1.0);
        rag[j] = LumpAt(q[j] + 390.0, FluffLightStep, 2400.0, FluffShown(FluffLightStep, 2400.0), false) - 0.3;
    }
    [unroll] for (int e = 0; e < 2; e++) sag[e] = Noise2(q[e * Sunward].xz / 8000.0, 0.83);
    EACH_LIGHT
    {
        float up = a.p[j].y - _CloudBase;
        float sheet = up > 0.0 && up <= CastDeep + CastSag && cover[j] >= -CastRagged ? CastThick(cover[j], CastWayOf(bends[j].x), sag[j / Sunward], rag[j], up) : 0.0;
        a.dens[j] = max(a.dens[j] - CastClears * smoothstep(0.4, 1.0, s.cast), 0.0) + sheet;
    }
}

void DensityTowardSun(Stretch s, inout TowardSun a)
{
    EACH_LIGHT a.dens[j] = 0.0;
    [branch] if (s.cast < 1.0)
    {
        [branch] if (s.plain > 0.5) PlainTowardSun(s, a);
        else
        {
            HeavyTowardSun(s, a);
            [branch] if (_StormAfarWay.w > 0.0) StormTowardSun(a);
        }
    }
    [branch] if (s.cast > 0.0) CastTowardSun(s, a);
}

#endif
