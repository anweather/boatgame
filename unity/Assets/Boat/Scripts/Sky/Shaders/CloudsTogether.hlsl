// The clouds marched with few waits (#1647): SkyCommon.hlsl's Clouds asks for a step's reads, waits, and only then knows the next step; here where the
// next places lie is known beforehand, and a card is asked for all of them at once. Three ways to go on: looking ahead eight places far apart for the
// first that may hold cloud (the clouds' map alone, one wait), then four long steps until one stands beside a cloud (two), then four short ones through
// it (three, and three more for the light, HeapsTogether.hlsl). The light is worked out at the first and the last place of the four that show, and the
// ones between take their share of both. CloudsLight.cs says who has it and how many short steps a ray may take; the eye is under the clouds.
#ifndef BOAT_CLOUDS_TOGETHER
#define BOAT_CLOUDS_TOGETHER

#include "HeapsTogether.hlsl"

float2 _CloudStepsGrow;
static const int TurnsMost = 48, Ahead = 12, RoofsEvery = 3;
static const float AheadStride = 425.0, SeenTo = 60000.0, LongStepMost = 250.0, LongStepFar = 0.011, FarSteps = 12.0, SecondLitAt = 0.7, EmptyLookCosts = 1.0;
static const float ClosesFrom = 0.2, StepsGrowMost = 4.0, LongStepScaled = 0.7, FlashThinner = 0.6, FlashThickest = 1.5;
static const float LightLong[Sunward] = { 60.0, 114.0, 217.0, 411.0, 782.0, 1486.0 }, LightGone[Sunward] = { 60.0, 174.0, 391.0, 802.0, 1584.0, 3070.0 };

float LongStep(float t, float scale)
{
    return min(StepAt(t, scale) * FluffStride, max(LongStepMost, t * LongStepFar) * max(scale * LongStepScaled, 1.0));
}

float ClearAhead(float3 o, float3 d, float3 camera, float t)
{
    float2 column[Ahead];
    float low[Ahead], high[Ahead];
    float4 need[Ahead], roofs[Ahead / RoofsEvery], round[2];
    [unroll] for (int e = 0; e < 2; e++)
    {
        float3 p = AlongRay(o, d, camera, t + AheadStride * Ahead * (0.15 + 0.7 * e));
        round[e] = RegionFlat(p.xz, RoundMip);
    }
    [unroll] for (int k = 0; k < Ahead; k++)
    {
        float3 from = AlongRay(o, d, camera, t + AheadStride * k), to = AlongRay(o, d, camera, t + AheadStride * (k + 1.0)), middle = 0.5 * (from + to);
        low[k] = min(from.y, to.y);
        high[k] = max(from.y, to.y);
        column[k] = ColumnOf(middle);
        need[k] = SAMPLE_TEXTURE2D_LOD(_CloudNeeds, sampler_CloudNeeds, (column[k] + _CloudWind.xz + _CloudBy.xz) * _CloudNeedsLook.x, 0);
        if (k % RoofsEvery == 1) roofs[k / RoofsEvery] = SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, (middle.xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0);
    }
    float clear = 0.0, open = 1.0, range = _CloudTop - _CloudBase;
    [unroll] for (int i = 0; i < Ahead; i++)
    {
        float4 roof = roofs[i / RoofsEvery];
        float damp = min(min(roof.a + DampMargin, 1.0) + DampMargin, 1.0);
        RoundIs(RoundOf(round[0]));
        float top = HighestTop(need[i].xy, damp);
        RoundIs(RoundOf(round[1]));
        top = max(top, HighestTop(need[i].xy, damp));
        float3 p = AlongRay(o, d, camera, t + AheadStride * (i + 0.5));
        bool sheet = high[i] >= SheetFrom && low[i] <= SheetTo, land = LandCloudNear(p.xz), known = _CloudRegionRect.w > 0.5;
        bool overAll = known && !land && !sheet && (low[i] > roof.r || low[i] > roof.b);
        bool between = known && !land && !sheet && roof.g > 0.5 && _CloudNeedsLook.x > 0.0 && low[i] > _CloudBase + (top + TopMargin) * range;
        open *= overAll || between ? 1.0 : 0.0;
        clear += open;
    }
    return clear;
}

float4 ByStep(int k)
{
    return float4(k == 0, k == 1, k == 2, k == 3);
}

struct SpotsLit
{
    CloudSpot s[2];
};

SpotsLit SpotsOf(LightOnRay r, Stretch s, OnRay o, float2 which, float2 chance)
{
    SpotsLit two;
    TowardSun a;
    float4 reach[2];
    float3 way[2];
    float across[2], modelled = saturate(_CloudFluff), kept = lerp(1.0, SeaReachKept, modelled * (1.0 - smoothstep(0.08, 0.35, r.stands)));
    float3 sunAt[2];
    [unroll] for (int e = 0; e < 2; e++)
    {
        CloudSpot spot = (CloudSpot)0;
        a.rg[e] = 0.0;
        a.wander[e] = 0.0;
        a.maps[e] = (HeapMaps)0;
        a.castBends[e] = 0.0;
        float here = 0.0, way01 = 0.0, cover = 0.0;
        EACH_STEP
        {
            [flatten] if (k == (int)which[e])
            {
                spot.p = s.p[k];
                spot.t = s.t[k];
                spot.dens = o.dens[k];
                spot.local = o.local[k];
                spot.storm = o.storm[k];
                spot.folds = o.folds[k];
                here = o.castHere[k];
                cover = o.castCover[k];
                a.castBends[e] = o.castBends[k];
                a.rg[e] = o.rg[k];
                a.wander[e] = s.wander[k];
                a.maps[e] = o.maps[k];
            }
        }
        spot.cast = here * smoothstep(0.15, 0.4, r.stands);
        spot.castWay = CastWayOf(a.castBends[e].x);
        spot.castEdge = cover;
        spot.stormyWide = a.maps[e].wide.b;
        spot.farHeap = FarHeapShare(spot.t) * (1.0 - r.front) * (1.0 - spot.storm) > chance[e];
        float far;
        way[e] = FarHeapWay(r.d, r.from, r.mu, far, across[e]);
        [unroll] for (int j = 0; j < Sunward; j++)
        {
            int i = min(j, 2);
            float inside = FarHeapInside[i] * lerp(1.0, FarHeapInsideAcross, across[e]);
            a.p[e * Sunward + j] = spot.farHeap ? spot.p + r.d * inside + way[e] * (FarHeapReach[i] * far) : spot.p + r.from * LightGone[j];
        }
        sunAt[e] = SunAt(spot.p.y, r.sun);
        two.s[e] = spot;
    }
    DensityTowardSun(s, a);
    [unroll] for (int n = 0; n < 2; n++)
    {
        CloudSpot spot = two.s[n];
        float depth = 0.0, weight = 1.0, lit = 0.0, least = 1.0;
        [unroll] for (int j = 0; j < Sunward; j++)
        {
            float dens = a.dens[n * Sunward + j], clear = exp(-FarHeapDense * dens);
            depth += dens * weight * LightLong[j];
            weight *= kept;
            if (j < 3)
            {
                lit += FarHeapWeights[min(j, 2)] * clear;
                least = min(least, clear);
            }
        }
        spot.met = spot.farHeap ? lerp(lit, least, FarHeapFoldsDark * (1.0 - across[n])) : depth * _CloudDensity;
        spot.sunAtIt = sunAt[n];
        float flashAway = length(FlashSource(spot.p) - spot.p);
        spot.flash = _FlashColor.r > 0.0 && flashAway <= FlashFarthest ? FlashInCloud(min(spot.dens, FlashThickest) * 3.0 * FlashThinner, flashAway) : 0.0;
        two.s[n] = spot;
    }
    [branch] if (max(two.s[0].cast, two.s[1].cast) > 0.0)
    {
        float2 at = two.s[0].p.xz + _CloudWind.xz + _CloudBy.xz, bends = CastRollBends(at), aside = normalize(r.sun.xz + 1e-5) * GreyEdgeStep;
        float whole = s.whole - CastGathers * (1.0 - s.cast), toward = CastTorn(two.s[0].p.xz + (s.q[0].xz - s.p[0].xz) + aside, a.castBends[0], whole);
        float rolls = CastRolled(at, bends, GreyRound);
        [unroll] for (int m = 0; m < 2; m++)
        {
            two.s[m].castRolls = rolls;
            two.s[m].castEdge = CastEdgeOf(toward, two.s[0].castEdge);
        }
    }
    CloudLit(r, two.s[0]);
    CloudLit(r, two.s[1]);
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
        float ds[4], from[4], reached = t;
        EACH_STEP
        {
            ds[k] = melted ? (lastly - max(start, SeenTo)) / FarSteps : longSteps ? LongStep(t, scale) : StepAt(t, scale) * min(_CloudStepsGrow.x + _CloudStepsGrow.y * (within + k), StepsGrowMost);
            from[k] = reached;
            s.t[k] = reached + ds[k] * jitter;
            s.p[k] = AlongRay(o, d, camera, s.t[k]);
            reached += ds[k];
        }
        StretchRead(s);
        OnRay m;
        DensityOnRay(s, m, !longSteps);
        float beside = 0.0, back = reached;
        [unroll] for (int b = 3; b >= 0; b--)
        {
            bool near = m.beside[b] > 0.5 && s.t[b] < stop;
            beside = max(beside, near ? 1.0 : 0.0);
            back = near ? (b > 0 ? s.t[max(b - 1, 0)] : t) : back;
        }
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
        float share[4], through = g.transmit, all = 0.0;
        float2 which = float2(-1.0, 0.0);
        EACH_STEP
        {
            float tr = m.dens[k] > 0.001 && s.t[k] < stop ? exp(-m.dens[k] * _CloudDensity * ds[k]) : 1.0;
            share[k] = through * (1.0 - tr);
            through *= tr;
            all += share[k];
        }
        float gone = 0.0;
        EACH_STEP
        {
            which.x = share[k] > 0.0 && which.x < 0.0 ? k : which.x;
            which.y = share[k] > 0.0 && gone < SecondLitAt * all ? k : which.y;
            gone += share[k];
        }
        looked += all >= r.least ? 4.0 : EmptyLookCosts;
        [branch] if (all > 0.0)
        {
            float3 seen[2], rim[2];
            float far[2], cast = melted ? s.cast * smoothstep(0.15, 0.4, r.stands) : 0.0, storm = 0.0;
            seen[0] = seen[1] = melted ? behind : lightLast;
            rim[0] = rim[1] = melted ? 0.0 : rimLast;
            far[0] = far[1] = 0.0;
            [branch] if (!melted && (all >= r.least || g.weight <= 0.0))
            {
                SpotsLit two = SpotsOf(r, s, m, which, frac(jitter + float2(turn, turn + 0.5) * 0.618034));
                [unroll] for (int e = 0; e < 2; e++)
                {
                    seen[e] = two.s[e].seen;
                    rim[e] = two.s[e].rim;
                    far[e] = two.s[e].t;
                    cast = max(cast, two.s[e].cast);
                    storm = max(storm, two.s[e].storm);
                }
            }
            EACH_STEP
            {
                float between = saturate((s.t[k] - far[0]) / max(far[1] - far[0], 1.0));
                g.light += share[k] * lerp(seen[0], seen[1], between);
                g.rim += share[k] * lerp(rim[0], rim[1], between);
                g.far += share[k] * s.t[k];
                g.high += share[k] * s.p[k].y;
                g.weight += share[k];
            }
            g.cast = max(g.cast, cast);
            g.storm = max(g.storm, storm);
            g.transmit = through;
            lightLast = seen[1];
            rimLast = rim[1];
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
        float3 p[8];
        float t[8], plain = 1.0, any = 0.0, streak[8];
        float2 stray[8];
        float4 above[8], sheet[8];
        [unroll] for (int k = 0; k < RainAbreast; k++)
        {
            t[k] = ds * (turn * RainAbreast + k + jitter);
            p[k] = camera + d * t[k];
            plain = min(plain, SAMPLE_TEXTURE2D_LOD(_CloudCeilings, sampler_CloudCeilings, (p[k].xz - _CloudRegionRect.xy) * _CloudRegionRect.z, 0).g);
        }
        [branch] if (plain > 0.5 && _CloudRegionRect.w > 0.5) continue;
        float strand[8], wide[8], stormy = 0.0;
        float2 lands[8];
        [unroll] for (int j = 0; j < RainAbreast; j++) stray[j] = RainLandsAt(p[j]);
        [unroll] for (int m = 0; m < RainAbreast; m++) lands[m] = stray[m] + StrayOver(stray[m] + _CloudWind.xz + _CloudBy.xz, RainRaggedWide) * RainRagged;
        [unroll] for (int i = 0; i < RainAbreast; i++)
        {
            float3 back = p[i] - fall * _RainFall.w;
            above[i] = RegionFlat(lands[i], 0.0);
            sheet[i] = Region2Flat(lands[i]);
            streak[i] = DetailAt(float3(back.x + slant.x * back.y, back.y, back.z + slant.y * back.y) / float3(1200.0, 3000.0, 1200.0), 0.0);
            strand[i] = RainStrandAt(p[i], lands[i]);
            wide[i] = RegionFlat(lands[i], 2.0).b;
            stormy = max(stormy, above[i].b);
        }
        [unroll] for (int n = 0; n < RainAbreast; n++)
        {
            float shaft = saturate(max(above[n].g, above[n].b) * 2.5), marched = StormMarched(p[n].xz);
            [branch] if (stormy > RainMapFrom && marched > 0.0)
            {
                float middle = RainMiddleOfStorms(lands[n]);
                StormRain storm = StormRainOf(p[n], above[n], middle < 0.0 ? RainMiddleOnMap(wide[n]) : middle, strand[n]);
                float through = exp(-storm.thick * marched * ds);
                light += transmit * (StormRainLight(storm, p[n], t[n], mu, sun, air) + FlashGlow(p[n]) * RainFlash) * (1.0 - through);
                transmit *= through;
            }
            float rain = saturate(sheet[n].b * 2.2 - 1.0) * 0.5;
            float hazed = smoothstep(RainHazeFrom, RainHazeTo, t[n]), tr = exp(-rain * (0.4 + 0.6 * streak[n]) * 0.0003 * (1.0 - hazed) * ds);
            float3 haze = lerp(_HorizonColor, DeckGrey(_HorizonColor), DeckOf(above[n], float4(0.0, 0.0, sheet[n].b, 0.0)));
            float3 col = lerp(_AmbientBottom * lerp(0.55, RainShaftGrey, shaft), haze * 0.8, smoothstep(5000.0, 45000.0, t[n]) * lerp(0.6, 0.4, shaft)) + FlashGlow(p[n]) * RainFlash;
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
