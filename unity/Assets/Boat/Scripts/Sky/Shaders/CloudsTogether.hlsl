// The clouds marched with few waits (#1647): SkyCommon.hlsl's Clouds asks for a step's reads, waits, and only then knows the next step; here where the
// next places lie is known beforehand, and a card is asked for all of them at once. Three ways to go on: looking ahead eight places far apart for the
// first that may hold cloud (the clouds' map alone, one wait), then four long steps until one stands beside a cloud (two), then four short ones through
// it (three, and three more for the light, HeapsTogether.hlsl). The light is worked out at the first and the last place of the four that show, and the
// ones between take their share of both. CloudsLight.cs says who has it and how many short steps a ray may take; the eye is under the clouds.
#ifndef BOAT_CLOUDS_TOGETHER
#define BOAT_CLOUDS_TOGETHER

#include "HeapsTogether.hlsl"

float2 _CloudStepsGrow;
static const int TurnsMost = 48, Ahead = 12;
static const float AheadStride = 425.0, SeenTo = 60000.0, LongStepMost = 250.0, LongStepFar = 0.011, FarSteps = 12.0, SecondLitAt = 0.7, EmptyLookCosts = 1.0;
static const float ClosesFrom = 0.2, StepsGrowMost = 4.0, LongStepScaled = 0.7, FlashThinner = 0.6, FlashThickest = 1.5;
static const float LightLong[Sunward] = { 60.0, 114.0, 217.0, 411.0, 782.0, 1486.0 };

float LongStep(float t, float scale)
{
    return min(StepAt(t, scale) * FluffStride, max(LongStepMost, t * LongStepFar) * max(scale * LongStepScaled, 1.0));
}

float ClearAhead(float3 o, float3 d, float3 camera, float t)
{
    float3x4 needAir, needHigh;
    float4 round[2];
    [unroll] for (int e = 0; e < 2; e++) round[e] = RegionFlat(AlongRay(o, d, camera, t + AheadStride * Ahead * (0.15 + 0.7 * e)).xz, RoundMip);
    float3x4 needX = 0.0, needZ = 0.0;
    [loop] for (int going = 0; going < Ahead; going++)
    {
        float2 place = (ColumnOf(0.5 * (AlongRay(o, d, camera, t + AheadStride * going) + AlongRay(o, d, camera, t + AheadStride * (going + 1.0)))) + _CloudWind.xz + _CloudBy.xz) * _CloudNeedsLook.x;
        [unroll] for (int third = 0; third < 3; third++)
        {
            float4 at = ByStep(going - 4 * third);
            Put(needX[third], place.x, at);
            Put(needZ[third], place.y, at);
        }
    }
    [unroll] for (int row = 0; row < 3; row++)
    {
        float4x4 need = FLAT_ROWS(_CloudNeeds, sampler_CloudNeeds, needX[row], needZ[row], 0);
        needAir[row] = FIRST_OF(need);
        needHigh[row] = SECOND_OF(need);
    }
    float4 roofed = t + AheadStride * float4(1.5, 4.5, 7.5, 10.5);
    float4x4 roofs = FLAT_ROWS(_CloudCeilings, sampler_CloudCeilings, (camera.x + d.x * roofed - _CloudRegionRect.x) * _CloudRegionRect.z, (camera.z + d.z * roofed - _CloudRegionRect.y) * _CloudRegionRect.z, 0);
    float clear = 0.0, range = _CloudTop - _CloudBase;
    float3 near = RoundOf(round[0]), far = RoundOf(round[1]);
    [loop] for (int ahead = 0; ahead < Ahead; ahead++)
    {
        float3x4 at = float3x4(ByStep(ahead), ByStep(ahead - 4), ByStep(ahead - 8));
        float4 roof = Of(roofs, abs(ahead - float4(1.0, 4.0, 7.0, 10.0)) < 1.5 ? 1.0 : 0.0);
        float2 need = float2(dot(needAir[0], at[0]) + dot(needAir[1], at[1]) + dot(needAir[2], at[2]), dot(needHigh[0], at[0]) + dot(needHigh[1], at[1]) + dot(needHigh[2], at[2]));
        float damp = min(min(roof.a + DampMargin, 1.0) + DampMargin, 1.0), from = AlongRay(o, d, camera, t + AheadStride * ahead).y, to = AlongRay(o, d, camera, t + AheadStride * (ahead + 1.0)).y;
        float low = min(from, to), high = max(from, to), top = -1.0;
        [loop] for (int end = 0; end < 2; end++)
        {
            RoundIs(end == 0 ? near : far);
            top = max(top, HighestTop(need, damp));
        }
        bool sheet = high >= SheetFrom && low <= SheetTo, known = _CloudRegionRect.w > 0.5 && !LandCloudNear(AlongRay(o, d, camera, t + AheadStride * (ahead + 0.5)).xz) && !sheet;
        bool overAll = known && (low > roof.r || low > roof.b);
        bool between = known && roof.g > 0.5 && _CloudNeedsLook.x > 0.0 && low > _CloudBase + (top + TopMargin) * range;
        if (!(overAll || between)) break;
        clear += 1.0;
    }
    return clear;
}

struct SpotsLit
{
    float3 seenFirst, seenSecond, rimFirst, rimSecond;
    float2 t;
    float cast, storm;
};

SpotsLit SpotsOf(LightOnRay r, Stretch s, OnRay o, float2 which, float2 chance)
{
    SpotsLit two = (SpotsLit)0;
    float modelled = saturate(_CloudFluff), kept = lerp(1.0, SeaReachKept, modelled * (1.0 - smoothstep(0.08, 0.35, r.stands))), across, reach, rolls = 0.0;
    float4 first = ByStep((int)which.x);
    float edge = Of(o.castCover, first);
    float3 way = FarHeapWay(r.d, r.from, r.mu, reach, across);
    [loop] for (int n = 0; n < 2; n++)
    {
        bool one = n == 0;
        [branch] if (!one && which.y == which.x)
        {
            two.seenSecond = two.seenFirst;
            two.rimSecond = two.rimFirst;
            two.t.y = two.t.x;
            break;
        }
        float4 at = one ? first : ByStep((int)which.y);
        TowardSun a = (TowardSun)0;
        CloudSpot spot = (CloudSpot)0;
        spot.p = Of(s.p, at);
        spot.t = Of(s.t, at);
        spot.dens = Of(o.dens, at);
        spot.local = Of(o.local, at);
        spot.storm = Of(o.storm, at);
        spot.folds = Of(o.folds, at);
        spot.cast = Of(o.castHere, at) * smoothstep(0.15, 0.4, r.stands);
        spot.castWay = CastWayOf(Of(o.castBends.x, at));
        spot.farHeap = FarHeapShare(spot.t) * (1.0 - r.front) * (1.0 - spot.storm) > (one ? chance.x : chance.y);
        a.maps = SpotMapsOf(s, o, at);
        spot.stormyWide = a.maps.wide.b;
        PlacesToward(a, r, way, lerp(1.0, FarHeapInsideAcross, across), reach, spot.p, spot.farHeap);
        DensityTowardSun(s, a);
        spot.sunAtIt = SunAt(spot.p.y, r.sun);
        [branch] if (one && max(spot.cast, Of(o.castHere, ByStep((int)which.y))) > 0.0)
        {
            float2 rolled = spot.p.xz + _CloudWind.xz + _CloudBy.xz, bends = CastRollBends(rolled), aside = normalize(r.sun.xz + 1e-5) * GreyEdgeStep;
            float whole = s.whole - CastGathers * (1.0 - s.cast);
            rolls = CastRolled(rolled, bends, GreyRound);
            edge = CastEdgeOf(CastTorn(Of(s.q, at).xz + aside, Of(o.castBends, at), whole), edge);
        }
        spot.castRolls = rolls;
        spot.castEdge = edge;
        float depth = 0.0, weight = 1.0;
        [unroll] for (int j = 0; j < Sunward; j++)
        {
            depth += a.dens[j / 4][j % 4] * weight * LightLong[j];
            weight *= kept;
        }
        float3 clear = exp(-FarHeapDense * a.dens[0].xyz);
        float lit = dot(FarHeapWeights, clear), least = min(min(1.0, clear.x), min(clear.y, clear.z));
        spot.met = spot.farHeap ? lerp(lit, least, FarHeapFoldsDark * (1.0 - across)) : depth * _CloudDensity;
        float flashAway = length(FlashSource(spot.p) - spot.p);
        spot.flash = _FlashColor.r > 0.0 && flashAway <= FlashFarthest ? FlashInCloud(min(spot.dens, FlashThickest) * 3.0 * FlashThinner, flashAway) : 0.0;
        CloudLit(r, spot);
        two.cast = max(two.cast, spot.cast);
        two.storm = max(two.storm, spot.storm);
        two.seenFirst = one ? spot.seen : two.seenFirst;
        two.rimFirst = one ? spot.rim : two.rimFirst;
        two.t.x = one ? spot.t : two.t.x;
        two.seenSecond = spot.seen;
        two.rimSecond = spot.rim;
        two.t.y = spot.t;
    }
    return two;
}

float4 CloudsTogether(float3 d, float3 sun, float2 pixel, float jitter, float3 behind, float deckSeen, float breaks)
{
    CloudSeenAt = CloudSeenNowhere;
    if (UnderTheHorizon(d)) return float4(0, 0, 0, 1);
    float3 camera = _WorldSpaceCameraPos, o = float3(0.0, Earth + camera.y, 0.0);
    float start, end;
    if (!CloudLayerAlong(o, d, start, end)) return float4(0, 0, 0, 1);
    LightOnRay r = LightOnRayOf(d, sun, behind, breaks);
    float lastly = min(end, RoofLeft(o, d)), stop = min(lastly, SeenTo), scale = 1.0 / max(_CloudStepScale, 0.1), t = start, within = 0.0, looked = 0.0;
    float looksMost = _CloudStepsMost > 0.0 ? _CloudStepsMost : 1000.0;
    int going = 0;
    CloudsGathered g = (CloudsGathered)0;
    g.transmit = 1.0;
    float3 lightLast = 0.0, rimLast = 0.0;
    [loop] for (int turn = 0; turn < TurnsMost; turn++)
    {
        if (t > stop || g.transmit < MarchEnds)
        {
            if (going == 3 || g.transmit < MarchEnds || lastly <= SeenTo) break;
            going = 3;
            t = max(start, SeenTo);
            stop = lastly;
        }
        [branch] if (going == 0)
        {
            float clear = ClearAhead(o, d, camera, t);
            t += AheadStride * clear;
            going = clear < Ahead ? 1 : 0;
            continue;
        }
        bool longSteps = going == 1, melted = going == 3;
        Stretch s = (Stretch)0;
        float4 ds;
        float reached = t;
        ds = melted ? (lastly - max(start, SeenTo)) / FarSteps : longSteps ? LongStep(t, scale) : StepAt(t, scale) * min(_CloudStepsGrow.x + _CloudStepsGrow.y * (within + float4(0.0, 1.0, 2.0, 3.0)), StepsGrowMost);
        s.t = reached + float4(0.0, ds.x, ds.x + ds.y, ds.x + ds.y + ds.z) + ds * jitter;
        reached += ds.x + ds.y + ds.z + ds.w;
        s.p = AlongFour(o, d, camera, s.t);
        StretchRead(s);
        OnRay m;
        DensityOnRay(s, m, !longSteps);
        float beside = 0.0, back = reached;
        bool4 near = m.beside > 0.5 && s.t < stop;
        beside = any(near) ? 1.0 : 0.0;
        back = near.x ? t : near.y ? s.t.x : near.z ? s.t.y : near.w ? s.t.z : reached;
        [branch] if (longSteps)
        {
            t = beside > 0.5 ? back : reached;
            going = beside > 0.5 ? 2 : 0;
            within = 0.0;
            continue;
        }
        within += 4.0;
        t = reached;
        going = melted ? 3 : beside > 0.5 ? 2 : 0;
        float4 tr = m.dens > 0.001 && s.t < stop ? exp(-m.dens * _CloudDensity * ds) : 1.0, before = g.transmit * float4(1.0, tr.x, tr.x * tr.y, tr.x * tr.y * tr.z), share = before * (1.0 - tr);
        float through = before.w * tr.w, all = share.x + share.y + share.z + share.w;
        float4 gone = float4(0.0, share.x, share.x + share.y, share.x + share.y + share.z);
        bool4 shows = share > 0.0, late = shows && gone < SecondLitAt * all;
        float2 which = float2(shows.x ? 0.0 : shows.y ? 1.0 : shows.z ? 2.0 : 3.0, late.w ? 3.0 : late.z ? 2.0 : late.y ? 1.0 : 0.0);
        looked += all >= r.least ? 4.0 : EmptyLookCosts;
        [branch] if (all > 0.0)
        {
            SpotsLit two = (SpotsLit)0;
            two.cast = melted ? s.cast * smoothstep(0.15, 0.4, r.stands) : 0.0;
            two.seenFirst = two.seenSecond = melted ? behind : lightLast;
            two.rimFirst = two.rimSecond = melted ? 0.0 : rimLast;
            [branch] if (!melted && (all >= r.least || g.weight <= 0.0))
            {
                two = SpotsOf(r, s, m, which, frac(jitter + float2(turn, turn + 0.5) * 0.618034));
            }
            float4 between = share * saturate((s.t - two.t.x) / max(two.t.y - two.t.x, 1.0));
            float later = between.x + between.y + between.z + between.w, sooner = all - later;
            g.light += two.seenFirst * sooner + two.seenSecond * later;
            g.rim += two.rimFirst * sooner + two.rimSecond * later;
            g.far += dot(share, s.t);
            g.high += dot(share, s.p.y);
            g.weight += all;
            g.cast = max(g.cast, two.cast);
            g.storm = max(g.storm, two.storm);
            g.transmit = through;
            lightLast = two.seenSecond;
            rimLast = two.rimSecond;
        }
        [branch] if (looked >= looksMost)
        {
            float left = going == 2 && g.weight > 0.0 ? g.transmit * smoothstep(ClosesFrom, 1.0, g.transmit) : g.transmit, whole = (1.0 - left) / max(1.0 - g.transmit, 1e-4);
            g.light *= whole;
            g.rim *= whole;
            g.transmit = left;
            break;
        }
    }
    PlainHere = false;
    return CloudsEnded(g, r, start, deckSeen);
}

static const int RainAbreast = 8, RainTurns = 3;

float4 RainTogether(float3 d, float jitter, float3 air)
{
    float upto = d.y > 0.001 ? min((_CloudBase - _WorldSpaceCameraPos.y) / d.y, 50000.0) : 50000.0, ds = upto / (RainAbreast * RainTurns), transmit = 1.0;
    float3 camera = _WorldSpaceCameraPos, fall = _RainFall.y < -0.1 ? _RainFall.xyz : float3(0.0, -8.0, 0.0), light = 0.0;
    float2 slant = fall.xz / -fall.y;
    float3 sun = normalize(_SunDirection);
    float mu = dot(d, sun);
    [loop] for (int turn = 0; turn < RainTurns; turn++)
    {
        float plain = 1.0, stormy = 0.0;
        EACH_ROW
        {
            float4 along = ds * (turn * RainAbreast + row * 4.0 + float4(0.0, 1.0, 2.0, 3.0) + jitter);
            float4 low = FLAT_FOUR(_CloudCeilings, sampler_CloudCeilings, (camera.x + d.x * along - _CloudRegionRect.x) * _CloudRegionRect.z, (camera.z + d.z * along - _CloudRegionRect.y) * _CloudRegionRect.z, 0, g);
            plain = min(plain, min(min(low.x, low.y), min(low.z, low.w)));
        }
        [branch] if (plain > 0.5 && _CloudRegionRect.w > 0.5) continue;
        float2x4 landsX, landsY, showers, storms, decks, sheets, streaks, strands, wide, sunR = 0.0, sunG = 0.0, sunB = 0.0;
        EACH_ROW
        {
            float4 along = ds * (turn * RainAbreast + row * 4.0 + float4(0.0, 1.0, 2.0, 3.0) + jitter), x = camera.x + d.x * along, y = camera.y + d.y * along, z = camera.z + d.z * along;
            float4 leads = RainLeads * saturate(y / _CloudBase), ownX = x - _CloudWindDir.x * leads, ownZ = z - _CloudWindDir.y * leads;
            Flats frays = StrayFour(ownX + _CloudWind.x + _CloudBy.x, ownZ + _CloudWind.z + _CloudBy.z, RainFraysWide);
            float4 strayX = ownX + frays.x * RainFrays, strayZ = ownZ + frays.y * RainFrays;
            Flats rags = StrayFour(strayX + _CloudWind.x + _CloudBy.x, strayZ + _CloudWind.z + _CloudBy.z, RainRaggedWide);
            float4 landX = strayX + rags.x * RainRagged, landZ = strayZ + rags.y * RainRagged, backX = x - fall.x * _RainFall.w, backY = y - fall.y * _RainFall.w, backZ = z - fall.z * _RainFall.w;
            float4x4 above = RegionFour(landX, landZ, 0.0);
            float4 storming = THIRD_OF(above);
            landsX[row] = landX;
            landsY[row] = landZ;
            showers[row] = SECOND_OF(above);
            storms[row] = storming;
            decks[row] = FOURTH_OF(above);
            sheets[row] = SheetsFour(landX, landZ);
            streaks[row] = DetailFour((backX + slant.x * backY) / 1200.0, backY / 3000.0, (backZ + slant.y * backY) / 1200.0, 0.0);
            strands[row] = smoothstep(0.32, 0.68, ShapeFour((landX + _CloudWind.x + _CloudBy.x) / RainStrandsWide, y / RainStrandsLong, (landZ + _CloudWind.z + _CloudBy.z) / RainStrandsWide, 0.0));
            wide[row] = THIRD_OF(RegionFour(landX, landZ, 2.0));
            stormy = max(stormy, max(max(storming.x, storming.y), max(storming.z, storming.w)));
        }
        [branch] if (stormy > RainMapFrom)
        {
            float2x4 airU = 0.0, airV = 0.0;
            [loop] for (int high = 0; high < RainAbreast; high++)
            {
                float2 at_ = SunAirPlace((camera + d * (ds * (turn * RainAbreast + high + jitter))).y, sun);
                Put(airU, at_.x, ByEight(high));
                Put(airV, at_.y, ByEight(high));
            }
            EACH_ROW
            {
                float4x4 through = FLAT_ROWS(_AtmoTransmittance, sampler_AtmoTransmittance, airU[row], airV[row], 0);
                sunR[row] = FIRST_OF(through);
                sunG[row] = SECOND_OF(through);
                sunB[row] = THIRD_OF(through);
            }
        }
        [loop] for (int n = 0; n < RainAbreast; n++)
        {
            float2x4 at = ByEight(n);
            float t = ds * (turn * RainAbreast + n + jitter), sheet = Of(sheets, at);
            float3 p = camera + d * t;
            float4 above = float4(0.0, Of(showers, at), Of(storms, at), Of(decks, at));
            float shaft = saturate(max(above.g, above.b) * 2.5), marched = StormMarched(p.xz);
            [branch] if (stormy > RainMapFrom && marched > 0.0)
            {
                float middle = RainMiddleOfStorms(float2(Of(landsX, at), Of(landsY, at)));
                StormRain storm = StormRainOf(p, above, middle < 0.0 ? RainMiddleOnMap(Of(wide, at)) : middle, Of(strands, at));
                float through = exp(-storm.thick * marched * ds);
                light += transmit * (StormRainLightOf(storm, p, t, mu, sun, SunThrough(float3(Of(sunR, at), Of(sunG, at), Of(sunB, at)), p.y, sun), air) + FlashGlow(p) * RainFlash) * (1.0 - through);
                transmit *= through;
            }
            float rain = saturate(sheet * 2.2 - 1.0) * 0.5;
            float hazed = smoothstep(RainHazeFrom, RainHazeTo, t), tr = exp(-rain * (0.4 + 0.6 * Of(streaks, at)) * 0.0003 * (1.0 - hazed) * ds);
            float3 haze = lerp(_HorizonColor, DeckGrey(_HorizonColor), DeckOf(above, float4(0.0, 0.0, sheet, 0.0)));
            float3 col = lerp(_AmbientBottom * lerp(0.55, RainShaftGrey, shaft), haze * 0.8, smoothstep(5000.0, 45000.0, t) * lerp(0.6, 0.4, shaft)) + FlashGlow(p) * RainFlash;
            light += transmit * lerp(col, air, hazed) * (1.0 - tr);
            transmit *= tr;
        }
    }
    return float4(light, transmit);
}

float4 CloudsAndRainTogether(float3 d, float3 sun, float2 pixel, float jitter, float3 air, float deckSeen, float breaks)
{
    float4 c = CloudsTogether(d, sun, pixel, jitter, air, deckSeen, breaks), rain = RainTogether(d, jitter, air);
    return BeforeStormsAfar(float4(rain.rgb + rain.a * c.rgb, rain.a * c.a), d, sun, air, deckSeen);
}

#endif
