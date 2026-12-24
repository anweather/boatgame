// The fjord island (C168): the fjord test ground kept to the centimetre inside its kept ground, which holds every building of the fjord village and the fjord town; the trough carried out to the open sea between high walls that stand at its mouth; a second, bending inlet with a curved head, a delta and a fall from a hanging valley; a strandflat wide in some reaches and absent in others, cliffs toward the weather; skerries denser near the coast, lined along the grain, of several sizes and clear of the lanes; fells cut by cirques, tarns and hanging valleys and as worked as the kept walls; no inlet's channel running on across the shelf; a boat's lane deep enough from the open sea to the village's slip and a landing there; no seam where the kept ground meets the island's own; the same seed the same island; and its place in the cold band clear of the other islands and the sea lanes.
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FjordIslandTests
{
    static FjordIsland Island => FjordIsland.For(1);

    public static readonly (Vector2 from, Vector2 to)[] TownSpans =
    {
        (new Vector2(279f, 519f), new Vector2(543f, 869f)),
        (new Vector2(522f, 352f), new Vector2(549f, 380f)),
    };

    [Test]
    public void EveryHeightInsideTheKeptGroundIsTheFjordTestGroundsToTheCentimetre()
    {
        var island = Island;
        var site = island.site;
        float worst = 0f;
        int count = 0;
        for (float x = site.keptMin.x; x <= site.keptMax.x; x += 1.7f)
            for (float z = site.keptMin.y; z <= site.keptMax.y; z += 1.7f)
            {
                var s = new Vector2(x, z);
                if (site.Outside(s) > -0.01f) continue;
                float off = Mathf.Abs(island.Height(site.ToIsland(s)) - FjordGround.Height(x, z));
                worst = Mathf.Max(worst, off);
                count++;
                Assert.That(off, Is.LessThan(0.01f), $"at {s} in the site's frame");
            }
        TestContext.Out?.WriteLine($"{count} heights inside the kept ground, the worst {worst * 1000f:0.000} mm off the test ground");
        Assert.That(count, Is.GreaterThan(80000));
    }

    static IEnumerable<(string what, Vector2 at)> VillagePoints()
    {
        var plan = TestGroundVillages.Fjord;
        foreach (var b in plan.buildings)
            foreach (var c in b.pad.Corners) yield return (b.name, c);
        foreach (var t in plan.terraces)
            foreach (var c in t.Corners) yield return ("a terrace", c);
        foreach (var p in plan.plots)
            foreach (var c in p.edge) yield return (p.name, c);
        foreach (var l in plan.lanes)
            foreach (var c in l.line) yield return (l.name, c);
        foreach (var w in plan.works)
        {
            yield return (w.name, w.from);
            yield return (w.name, w.to);
        }
    }

    static IEnumerable<(string what, Vector2 at)> TownPoints()
    {
        var town = Type.GetType("FjordCity");
        if (town == null)
        {
            foreach (var (from, to) in TownSpans)
            {
                yield return ("the town's span", from);
                yield return ("the town's span", to);
                yield return ("the town's span", new Vector2(from.x, to.y));
                yield return ("the town's span", new Vector2(to.x, from.y));
            }
            yield break;
        }
        var plan = town.GetProperty("Plan").GetValue(null);
        foreach (var b in (IEnumerable)plan.GetType().GetField("buildings").GetValue(plan))
        {
            var pad = (FjordPad)b.GetType().GetField("pad").GetValue(b);
            string name = (string)b.GetType().GetField("name").GetValue(b);
            foreach (var c in pad.Corners) yield return (name, c);
        }
    }

    [Test]
    public void TheVillagesAndTheTownsBuildingsAllStandInsideIt()
    {
        var site = Island.site;
        int n = 0;
        float closest = float.MaxValue;
        foreach (var (what, at) in VillagePoints())
        {
            Assert.That(site.Outside(at), Is.LessThan(0f), $"the village's {what} at {at}");
            closest = Mathf.Min(closest, -site.Outside(at));
            n++;
        }
        foreach (var (what, at) in TownPoints())
        {
            Assert.That(site.Outside(at), Is.LessThan(0f), $"the town's {what} at {at}");
            closest = Mathf.Min(closest, -site.Outside(at));
            n++;
        }
        TestContext.Out?.WriteLine($"{n} corners and points of the village and the town inside the kept ground, the nearest {closest:0} m in from its edge (the town {(Type.GetType("FjordCity") == null ? "by its plan's spans, C152" : "by its plan")})");
    }

    [Test]
    public void TheTroughIsCarriedOutToTheOpenSeaBetweenHighWallsThatStandAtItsMouth()
    {
        var island = Island;
        foreach (var (z, wide, west, east) in island.InletWidths(-800f, 0f, 50f))
        {
            TestContext.Out?.WriteLine($"z {z:0}: water {wide:0} m wide, walls {west:0} and {east:0} m");
            Assert.That(wide, Is.InRange(200f, 320f), $"the water's width at {z}");
            if (z >= -450f) Assert.That(Mathf.Min(west, east), Is.GreaterThan(180f), $"the walls at {z}");
            if (z >= -400f) Assert.That(Mathf.Max(west, east), Is.GreaterThan(300f), $"the higher wall at {z}");
            if (z >= -700f) Assert.That(Mathf.Min(west, east), Is.GreaterThan(120f), $"both walls stand at the mouth, at {z}");
            if (z >= -800f) Assert.That(Mathf.Max(west, east), Is.GreaterThan(250f), $"a wall stands over the mouth from the sea, at {z}");
        }
        var mouth = island.site.ToIsland(FjordGround.Axis[0]);
        Assert.That(island.Inland(island.site.ToSite(mouth)), Is.LessThan(150f), "the trough reaches the coast");
        Assert.That(island.Height(mouth), Is.LessThan(-FjordIsland.ShipDeep), "and is open water there");
    }

    [Test]
    public void ASecondInletHasACurvedHeadWithADeltaAndAStreamFromAHangingValley()
    {
        var island = Island;
        float L = island.secondLength;
        for (float s = 100f; s <= L - 150f; s += 50f)
        {
            var q = FjordSecondInlet.SecondAt(island, s);
            var ahead = (FjordSecondInlet.SecondAt(island, s + 5f) - FjordSecondInlet.SecondAt(island, s - 5f)).normalized;
            var across = new Vector2(ahead.y, -ahead.x);
            Assert.That(island.Height(island.site.ToIsland(q)), Is.LessThan(-5f), $"water along it at {s:0} m");
            float wall = 0f;
            for (float a = -400f; a <= 400f; a += 5f) wall = Mathf.Max(wall, island.Height(island.site.ToIsland(q + across * a)));
            if (s >= 500f) Assert.That(wall, Is.GreaterThan(200f), $"walls over it at {s:0} m");
        }
        var first = (FjordSecondInlet.SecondAt(island, L * 0.3f) - FjordSecondInlet.SecondAt(island, 0f)).normalized;
        var last = (island.SecondEnd - FjordSecondInlet.SecondAt(island, L - 100f)).normalized;
        float bend = Vector2.Angle(first, last);
        TestContext.Out?.WriteLine($"{L:0} m long, bending {bend:0.0} degrees");
        Assert.That(bend, Is.GreaterThan(5f), "its course bends");
        float delta = island.Height(island.site.ToIsland(FjordSecondInlet.SecondAt(island, L + 70f)));
        Assert.That(delta, Is.InRange(0.3f, 4f), "a delta's flat at its head");
        var back = (island.SecondEnd - island.secondApex).normalized;
        float Front(float turn)
        {
            float c = Mathf.Cos(turn * Mathf.Deg2Rad), sn = Mathf.Sin(turn * Mathf.Deg2Rad);
            var way = new Vector2(back.x * c + back.y * sn, -back.x * sn + back.y * c);
            for (float r = 0f; r < 400f; r += 2f)
                if (island.Height(island.site.ToIsland(island.secondApex + way * r)) < 0f) return r;
            return 400f;
        }
        float ahead0 = Front(0f), left = Front(45f), right = Front(-45f);
        TestContext.Out?.WriteLine($"the delta's front from its apex: {ahead0:0} m straight down the inlet, {left:0} and {right:0} m at 45 degrees either side");
        Assert.That(left / ahead0, Is.InRange(0.7f, 1.3f), "the delta's front curves round its apex, not straight across");
        Assert.That(right / ahead0, Is.InRange(0.7f, 1.3f), "the delta's front curves round its apex, not straight across");
        var feeder = island.valleys.Find(v => v.falls && Vector2.Distance(v.fallTo, island.secondApex) < 40f);
        Assert.That(feeder, Is.Not.Null, "a hanging valley over its head");
        Assert.That(feeder.mouthFloor, Is.GreaterThan(120f), "its lip hangs over the delta");
        Assert.That(FjordCovers.Cover(island, island.site.ToIsland(Vector2.Lerp(feeder.lip, feeder.fallTo, 0.5f))), Is.EqualTo(FjordCover.Water), "its stream falls to the delta");
        Assert.That(L, Is.InRange(FjordIsland.SecondLeast, FjordIsland.SecondMost));
    }

    [Test]
    public void TheSecondInletHasAFjordsPlanWindingBreathingWithANarrowsASillAndSkerriesAtItsMouth()
    {
        var island = Island;
        float L = island.secondLength;
        var from = FjordSecondInlet.SecondAt(island, island.secondShore);
        var to = island.SecondEnd;
        var chord = (to - from).normalized;
        float winds = 0f;
        for (float s = island.secondShore; s <= L; s += 10f)
        {
            var p = FjordSecondInlet.SecondAt(island, s) - from;
            winds = Mathf.Max(winds, Mathf.Abs(chord.x * p.y - chord.y * p.x));
        }
        float widest = 0f, narrowest = float.MaxValue, narrowsAt = 0f, sides = 0f;
        int stations = 0;
        for (float s = island.secondShore + 80f; s <= L - 250f; s += 10f)
        {
            float east = FjordSecondInlet.SecondHalf(island, s, 1f), west = FjordSecondInlet.SecondHalf(island, s, -1f), both = east + west;
            widest = Mathf.Max(widest, both);
            if (both < narrowest)
            {
                narrowest = both;
                narrowsAt = s;
            }
            sides += Mathf.Abs(east - west) / both;
            stations++;
        }
        sides /= stations;
        float sill = FjordSecondInlet.SecondBottom(island, island.secondShore), threshold = FjordSecondInlet.SecondBottom(island, narrowsAt);
        float outer = 0f, inner = 0f;
        for (float s = island.secondShore; s < narrowsAt; s += 5f) outer = Mathf.Min(outer, FjordSecondInlet.SecondBottom(island, s));
        for (float s = narrowsAt; s < L - 100f; s += 5f) inner = Mathf.Min(inner, FjordSecondInlet.SecondBottom(island, s));
        var mouth = FjordSecondInlet.SecondAt(island, island.secondShore);
        int atMouth = island.Skerries(FjordIsland.GridStep).FindAll(k => Vector2.Distance(k.at, mouth) < 350f).Count;
        TestContext.Out?.WriteLine($"its axis winds {winds:0} m off the line from its mouth to its head; {narrowest:0} to {widest:0} m across, the narrows {narrowsAt:0} m in; its sides differ by {sides * 100f:0}% on average; the sill {sill:0.0} m, the outer basin {outer:0.0} m, the threshold at the narrows {threshold:0.0} m, the inner basin {inner:0.0} m; {atMouth} skerries within 350 m of its mouth");
        Assert.That(winds, Is.GreaterThan(40f), "a sinuous axis, not a ruler's");
        Assert.That(narrowest / widest, Is.LessThan(0.7f), "the width breathes, with a narrows");
        Assert.That(sides, Is.GreaterThan(0.08f), "its two sides are not parallel: spurs and bays");
        Assert.That(sill, Is.GreaterThan(-10f), "a sill at its mouth");
        Assert.That(outer, Is.LessThan(sill - 15f), "a basin behind the sill");
        Assert.That(threshold, Is.GreaterThan(Mathf.Max(outer, inner) + 5f), "a threshold at the narrows between two basins");
        Assert.That(atMouth, Is.GreaterThanOrEqualTo(2), "skerries at its mouth");
    }

    [Test]
    public void TheMainTroughEndsAtItsSillAndTheShelfBeyondIsTheShelf()
    {
        var island = Island;
        var mouth = FjordGround.Axis[0];
        var outward = (FjordGround.Axis[0] - FjordGround.Axis[1]).normalized;
        var side = new Vector2(outward.y, -outward.x);
        float sill = float.MinValue, deepestBeyond = 0f, worst = 0f;
        for (float t = -300f; t <= 600f; t += 5f)
        {
            var q = mouth + outward * t;
            float d = island.Inland(q), h = island.OwnSite(q);
            if (d > -20f && d < 60f) sill = Mathf.Max(sill, -h);
            if (d < -60f)
            {
                float beside = Mathf.Min(island.OwnSite(q + side * 200f), island.OwnSite(q - side * 200f));
                worst = Mathf.Max(worst, beside - h);
                deepestBeyond = Mathf.Max(deepestBeyond, -h);
            }
        }
        float basin = -island.OwnSite(mouth - outward * 500f);
        TestContext.Out?.WriteLine($"the main inlet's sill {sill:0.0} m deep, the basin 500 m inside it {basin:0} m; from 60 m off the coast the lane at most {worst:0.0} m deeper than the shelf 200 m either side");
        Assert.That(sill, Is.LessThan(25f), "the trough ends at its sill");
        Assert.That(basin, Is.GreaterThan(sill + 15f), "a deeper basin inside it");
        Assert.That(worst, Is.LessThan(3f), "no channel runs on across the shelf");
        Assert.That(island.LaneLeast(true), Is.GreaterThanOrEqualTo(FjordSea.ChannelDeep - 0.6f), "the lane keeps its depth");
    }

    [Test]
    public void TheEastMassifIsCutByAThroughValleyAndTheSkylineFromTheSeaHasDistinctPeaks()
    {
        var island = Island;
        float col = float.MaxValue, south = 0f, north = 0f;
        var line = island.through;
        float total = FjordIsland.Length(line);
        for (float s = 0f; s <= total; s += 10f)
        {
            var p = PointAlong(line, s);
            float h = island.OwnSite(p);
            if (island.Inland(p) > 150f) col = Mathf.Min(col, Mathf.Max(h, 0f) == 0f ? col : h);
        }
        float highestCol = 0f;
        for (float s = 0f; s <= total; s += 10f)
        {
            var p = PointAlong(line, s);
            if (island.Inland(p) > 0f) highestCol = Mathf.Max(highestCol, island.OwnSite(p));
        }
        south = island.OwnSite(PointAlong(line, 0f));
        north = island.OwnSite(PointAlong(line, total));
        var angles = island.Skyline(island.SkylineEyeAt, island.site.ToIsland(FjordIsland.SiteMiddle), FjordIsland.SkylineField, 360, out var heights);
        var peaks = FjordSurvey.Peaks(angles, heights, FjordIsland.PeakStands);
        var tops = peaks.ConvertAll(p => p.height);
        tops.Sort();
        int distinct = tops.Count > 0 ? 1 : 0;
        for (int k = 1; k < tops.Count; k++)
            if (tops[k] - tops[k - 1] >= 30f) distinct++;
        TestContext.Out?.WriteLine($"the through valley's floor rises to {highestCol:0} m at its col, open to the sea at both ends ({south:0.0} and {north:0.0} m); from {FjordIsland.SkylineOff / 1000f:0} km off the main mouth {peaks.Count} peaks stand {FjordIsland.PeakStands:0.0} degrees over their cols ({string.Join(", ", peaks.ConvertAll(p => $"{p.height:0} m"))}), {distinct} of distinct heights");
        Assert.That(highestCol, Is.LessThan(220f), "a deep col through the east massif");
        Assert.That(south, Is.LessThan(0f), "the through valley opens to the sea in the south");
        Assert.That(north, Is.LessThan(0f), "and in the east");
        Assert.That(peaks.Count, Is.InRange(4, 8), "the skyline has several peaks, not two lumps");
        Assert.That(distinct, Is.GreaterThanOrEqualTo(4), "of different heights");
    }

    static Vector2 PointAlong(Vector2[] line, float s)
    {
        float run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            float len = Vector2.Distance(line[k - 1], line[k]);
            if (run + len >= s) return Vector2.Lerp(line[k - 1], line[k], (s - run) / len);
            run += len;
        }
        return line[line.Length - 1];
    }

    [Test]
    public void TheWideStrandflatIsCutBySoundsIntoLowIslandsAndAnOuterReefBreaksTheSwell()
    {
        var island = Island;
        var middle = FjordIsland.SiteMiddle;
        int wide = 0, cut = 0, reefBearings = 0, breaking = 0, onBand = 0;
        for (int k = 0; k < 180; k++)
        {
            var way = IslandShape.Compass(k * 2f);
            float coast = float.NaN;
            for (float t = 2000f; t > 0f; t -= 2f)
            {
                var q = middle + way * t;
                if (island.Inland(q) >= 0f)
                {
                    coast = t;
                    break;
                }
            }
            if (float.IsNaN(coast)) continue;
            var shore = middle + way * coast;
            float w = island.StrandWidth(shore);
            if (w > 150f && FjordIsland.ToLine(island.secondLine, shore) > 400f && FjordIsland.ToLine(island.mainLane, shore) > 400f)
            {
                wide++;
                bool water = false;
                for (float t = coast - 10f; t > coast - 0.8f * w; t -= 2f)
                    if (island.OwnSite(middle + way * t) < 0f) water = true;
                if (water) cut++;
            }
            bool reef = false;
            for (float t = coast + FjordSea.ReefLeast; t < coast + 600f; t += 4f)
            {
                var q = middle + way * t;
                if (FjordSea.Reef(island, q, island.Inland(q)) > 0.9f)
                {
                    reef = true;
                    onBand++;
                    float h = island.OwnSite(q);
                    if (FjordCovers.Breaking(island, q, h) || h > 0f) breaking++;
                }
            }
            if (reef) reefBearings++;
        }
        TestContext.Out?.WriteLine($"of {wide} bearings across the wide strandflat, {cut} cross a sound or channel inside it; the outer reef lies on {reefBearings} of 180 bearings, {breaking} of its {onBand} points awash or breaking");
        Assert.That(cut, Is.GreaterThanOrEqualTo(0.4f * wide), "the strandflat cut by sounds, not a band");
        Assert.That(cut, Is.LessThan(wide), "but not all water");
        Assert.That(reefBearings, Is.InRange(15, 120), "an outer reef line, broken");
        Assert.That(breaking, Is.GreaterThan(0.5f * onBand), "where the swell breaks");
    }

    [Test]
    public void EachCirqueOpensToItsValleyOverALipAndATarnSpillsByItsOutlet()
    {
        var island = Island;
        int tarns = 0;
        foreach (var v in island.valleys)
        {
            float lip = v.Floor(v.cirque), below = v.Floor(v.cirque + FjordValley.Step + 20f);
            Assert.That(lip, Is.GreaterThan(v.headFloor), $"the cirque at {v.line[0]} has a lip");
            Assert.That(below, Is.LessThan(lip - 5f), $"its floor steps down past the lip");
            if (!v.tarn) continue;
            tarns++;
            var outlet = FjordValleyPoint(v, v.cirque);
            var downstream = FjordValleyPoint(v, v.cirque + 30f);
            float spill = float.MaxValue;
            bool stream = false;
            for (float a = -40f; a <= 40f; a += 2f)
                for (float b = -40f; b <= 40f; b += 2f)
                {
                    var o = new Vector2(a, b);
                    spill = Mathf.Min(spill, v.Height(outlet + o, out _, out _, out _, out _));
                    var w = downstream + o;
                    if (v.Water(w, v.Height(w, out _, out _, out _, out _))) stream = true;
                }
            Assert.That(spill, Is.LessThan(v.TarnLevel), $"the tarn at {v.line[0]} spills by a notch in its lip");
            Assert.That(stream, Is.True, "and a stream runs on from it");
        }
        Assert.That(tarns, Is.GreaterThanOrEqualTo(1));
    }

    [Test]
    public void SandLiesOnlyInShelteredCovesAndOnTheDeltaAndTheWeatherShoreIsBareRock()
    {
        var island = Island;
        var site = island.site;
        int sand = 0, sheltered = 0, exposed = 0, bare = 0;
        for (float x = -900f; x <= 1800f; x += 6f)
            for (float z = -1100f; z <= 1900f; z += 6f)
            {
                var s = new Vector2(x, z);
                if (site.Outside(s) <= site.blend) continue;
                float d = island.Inland(s);
                if (d < 0f || d > 60f) continue;
                var p = site.ToIsland(s);
                float h = island.Height(p);
                if (h < 0f || h > 3f) continue;
                var cover = FjordCovers.Cover(island, p);
                if (cover == FjordCover.Water) continue;
                if (cover == FjordCover.Sand || cover == FjordCover.Mud)
                {
                    sand++;
                    if (FjordCovers.Shelter(island, s) > 0.5f || Vector2.Distance(s, island.secondApex) < 1.4f * FjordIsland.DeltaReach) sheltered++;
                }
                if (FjordCovers.Exposure(island, s) > 0.4f && FjordCovers.Shelter(island, s) < 0.2f)
                {
                    exposed++;
                    if (cover == FjordCover.Rock) bare++;
                }
            }
        TestContext.Out?.WriteLine($"{sand} points of sand or mud on the shore, {sheltered} of them in a sheltered cove, an inlet or on the delta; {bare} of {exposed} points of the weather shore bare rock");
        Assert.That(sand, Is.GreaterThan(0));
        Assert.That(sheltered, Is.EqualTo(sand), "sand only where the shore is sheltered");
        Assert.That(bare, Is.GreaterThan(0.85f * exposed), "the weather shore bare rock");
    }

    [Test]
    public void TheStrandflatIsWideInSomeReachesAndAbsentInOthersWhereTheFellsMeetTheWeatherAsCliffs()
    {
        var island = Island;
        var middle = FjordIsland.SiteMiddle;
        int bearings = 0, wide = 0, cliff = 0;
        float wideWeather = 0f, cliffWeather = 0f;
        for (int k = 0; k < 72; k++)
        {
            var way = IslandShape.Compass(k * 5f);
            float shore = float.NaN;
            for (float t = 2000f; t > 0f; t -= 2f)
            {
                var q = middle + way * t;
                if (FjordIsland.ToLine(island.mainLane, q) < 400f || FjordIsland.ToLine(island.secondLine, q) < 350f) break;
                if (island.Height(island.site.ToIsland(q)) > 0f)
                {
                    shore = t;
                    break;
                }
            }
            if (float.IsNaN(shore)) continue;
            bearings++;
            float low = 0f;
            for (float t = shore; t > shore - 400f; t -= 2f)
                if (island.Height(island.site.ToIsland(middle + way * t)) < 8f) low += 2f;
                else break;
            float weather = Vector2.Dot(way, island.weather);
            if (low >= 60f)
            {
                wide++;
                wideWeather += weather;
            }
            if (low < 16f && island.Height(island.site.ToIsland(middle + way * (shore - 80f))) > 40f)
            {
                cliff++;
                cliffWeather += weather;
            }
        }
        wideWeather /= Mathf.Max(1, wide);
        cliffWeather /= Mathf.Max(1, cliff);
        TestContext.Out?.WriteLine($"of {bearings} bearings off the inlets, {wide} cross low rock 60 m wide or more, {cliff} meet a cliff over 40 m within 80 m of the shore; toward the weather {wideWeather:0.00} and {cliffWeather:0.00} on average");
        Assert.That(wide, Is.InRange(0.3f * bearings, 0.8f * bearings), "the strandflat wide in some reaches");
        Assert.That(cliff, Is.GreaterThanOrEqualTo(0.15f * bearings), "and absent in others, the fells coming down to the sea");
        Assert.That(cliffWeather, Is.GreaterThan(wideWeather + 0.2f), "the cliffs lean to the weather side");
    }

    [Test]
    public void SkerriesAreDenserNearTheCoastLinedAlongTheGrainInSeveralSizesAndClearOfTheLanes()
    {
        var island = Island;
        var skerries = island.Skerries(FjordIsland.GridStep);
        int near = 0, far = 0, small = 0, large = 0;
        float stretch = 0f;
        foreach (var (at, area, off, along, across) in skerries)
        {
            if (off < 200f) near++;
            else if (off < 500f) far++;
            if (area < 400f) small++;
            if (area > 1500f) large++;
            stretch += along / across;
            Assert.That(FjordIsland.ToLine(island.mainLane, at), Is.GreaterThan(FjordSea.SkerryLaneClear), $"the skerry at {at} keeps off the main lane");
            Assert.That(FjordIsland.ToLine(island.secondLane, at), Is.GreaterThan(FjordSea.SecondLaneClear), $"the skerry at {at} keeps a boat's way clear up the second inlet");
        }
        stretch /= Mathf.Max(1, skerries.Count);
        TestContext.Out?.WriteLine($"{skerries.Count} skerries: {near} within 200 m of the coast, {far} 200 to 500 m out; {small} under 400 m2, {large} over 1500 m2; {stretch:0.0} times as long along the grain as across on average");
        Assert.That(skerries.Count, Is.GreaterThan(40));
        Assert.That(near / 200f, Is.GreaterThan(1.5f * far / 300f), "denser near the coast");
        Assert.That(small, Is.GreaterThan(10), "small ones");
        Assert.That(large, Is.GreaterThanOrEqualTo(3), "and large ones");
        Assert.That(stretch, Is.GreaterThan(1.5f), "lined along the grain");
    }

    [Test]
    public void TheFellsAreCutByCirquesAndHangingValleysWithATarnOrTwoAndAreAsWorkedAsTheKeptWalls()
    {
        var island = Island;
        int hanging = 0, tarns = 0;
        foreach (var v in island.valleys)
        {
            if (v.falls) hanging++;
            if (!v.tarn) continue;
            var cirque = FjordValleyPoint(v, v.cirque * 0.5f);
            float h = island.Height(island.site.ToIsland(cirque));
            if (Mathf.Abs(h - v.TarnLevel) < 0.05f && FjordCovers.Cover(island, island.site.ToIsland(cirque)) == FjordCover.Water) tarns++;
        }
        var east = island.valleys.Find(v => Vector2.Distance(v.lip, new Vector2(790f, FjordGround.HangingZ(790f))) < 30f);
        TestContext.Out?.WriteLine($"{island.valleys.Count} valleys, {hanging} hanging, {tarns} tarns");
        Assert.That(island.valleys.Count, Is.GreaterThanOrEqualTo(6));
        Assert.That(hanging, Is.GreaterThanOrEqualTo(3));
        Assert.That(tarns, Is.InRange(1, 3), "a tarn or two");
        Assert.That(east, Is.Not.Null, "the test ground's hanging valley runs on east as a valley of its own, to a cirque");
        var site = island.site;
        float Bend(Vector2 s) => Mathf.Abs(island.Height(site.ToIsland(s + new Vector2(8f, 0f))) + island.Height(site.ToIsland(s - new Vector2(8f, 0f))) - 2f * island.Height(site.ToIsland(s))) + Mathf.Abs(island.Height(site.ToIsland(s + new Vector2(0f, 8f))) + island.Height(site.ToIsland(s - new Vector2(0f, 8f))) - 2f * island.Height(site.ToIsland(s)));
        float kept = 0f, own = 0f;
        int nk = 0, no = 0;
        for (float x = -900f; x <= 1800f; x += 13f)
            for (float z = -1000f; z <= 1900f; z += 13f)
            {
                var s = new Vector2(x, z);
                if (island.Height(site.ToIsland(s)) < 120f) continue;
                if (site.Outside(s) <= 0f)
                {
                    kept += Bend(s);
                    nk++;
                }
                else if (site.Outside(s) > site.blend + 50f)
                {
                    own += Bend(s);
                    no++;
                }
            }
        kept /= nk;
        own /= no;
        TestContext.Out?.WriteLine($"the mean bend over 8 m on ground over 120 m: the kept ground's {kept:0.00} m ({nk} points), the island's own {own:0.00} m ({no} points)");
        Assert.That(own, Is.GreaterThan(0.7f * kept), "the island's own fells as worked as the kept walls");
    }

    static Vector2 FjordValleyPoint(FjordValley v, float s)
    {
        float run = 0f;
        for (int k = 1; k < v.line.Length; k++)
        {
            float len = Vector2.Distance(v.line[k - 1], v.line[k]);
            if (run + len >= s) return Vector2.Lerp(v.line[k - 1], v.line[k], (s - run) / len);
            run += len;
        }
        return v.lip;
    }

    [Test]
    public void NeitherInletsChannelRunsOnAcrossTheShelf()
    {
        var island = Island;
        foreach (var (name, lane) in new[] { ("main", island.mainLane), ("second", island.secondLane) })
        {
            var mouthIn = lane[1];
            var outward = (lane[0] - lane[1]).normalized;
            var side = new Vector2(outward.y, -outward.x);
            float worst = 0f;
            for (float t = 0f; t < FjordIsland.LaneSeaOut; t += 10f)
            {
                var q = lane[1] + outward * t;
                if (island.Inland(q) > -200f) continue;
                float onLine = island.OwnSite(q);
                float beside = Mathf.Min(island.OwnSite(q + side * 220f), island.OwnSite(q - side * 220f));
                worst = Mathf.Max(worst, beside - onLine);
            }
            TestContext.Out?.WriteLine($"the {name} lane from 200 m off the coast: at most {worst:0.0} m deeper than the shelf 220 m either side");
            Assert.That(worst, Is.LessThan(9f), $"the {name} inlet's channel fades into the shelf");
        }
    }

    [Test]
    public void ItsCoastLiesInsideItsLandReachAndItsSkerriesInsideItsGrid()
    {
        var island = Island;
        for (int k = 0; k < 360; k++)
        {
            var q = FjordIsland.SiteMiddle + IslandShape.Compass(k) * FjordIsland.LandReach;
            Assert.That(island.Inland(q), Is.LessThan(0f), $"the coast inside its land reach at {k} degrees");
        }
        foreach (var (at, area, _, along, _) in island.Skerries(FjordIsland.GridStep))
            Assert.That(Vector2.Distance(at, FjordIsland.SiteMiddle) + along, Is.LessThan(island.Reach), $"the skerry at {at} inside the grid");
    }

    [Test]
    public void ABoatsLaneRunsDeepFromTheOpenSeaUpTheInletToTheVillagesSlipAndLandsThere()
    {
        var island = Island;
        var start = island.site.ToIsland(island.mainLane[0]);
        Assert.That(island.Inland(island.mainLane[0]), Is.LessThan(-FjordIsland.LaneSeaOut * 0.5f), "it starts on the open sea");
        Assert.That(island.Height(start), Is.LessThan(-10f));
        float fjord = island.LaneLeast(true), river = island.LaneLeast(false);
        bool lands = island.LandsAtTheSlip(out var shore);
        TestContext.Out?.WriteLine($"{FjordIsland.Length(island.mainLane):0} m; the least depth up the fjord {fjord:0.0} m, up the river {river:0.0} m; the slip's shore at {shore}");
        Assert.That(fjord, Is.GreaterThanOrEqualTo(FjordIsland.ShipDeep), "a ship's depth up the fjord to the river's mouth");
        Assert.That(river, Is.GreaterThanOrEqualTo(IslandCheck.Draft), "a boat's draft up the river to the slip");
        Assert.That(lands, Is.True, "the landing check at the slip");
        Assert.That(FjordIsland.ToLine(new[] { FjordIsland.VillageSlipFoot, FjordSurvey.VillageSlipHead }, shore), Is.LessThan(3f), "landing on the slip");
    }

    [Test]
    public void ThereIsNoSeamWhereTheKeptGroundMeetsTheIslandsOwn()
    {
        var island = Island;
        var site = island.site;
        foreach (float grow in new[] { 0f, site.blend })
        {
            var edge = site.Outline(2f, grow);
            float MeanBend(float off, out float steepest)
            {
                float sum = 0f;
                steepest = 0f;
                int n = 0;
                for (int k = 0; k < edge.Length - 1; k++)
                {
                    var tangent = (edge[k + 1] - edge[k]).normalized;
                    var normal = new Vector2(tangent.y, -tangent.x);
                    var p = edge[k] + normal * off;
                    float a = island.Height(p - normal * 4f), b = island.Height(p), c = island.Height(p + normal * 4f);
                    sum += Mathf.Abs(a - 2f * b + c);
                    steepest = Mathf.Max(steepest, Mathf.Abs(c - a) / 8f);
                    n++;
                }
                return sum / n;
            }
            float on = MeanBend(0f, out float steepOn);
            float inside = MeanBend(-12f, out float steepIn), outside = MeanBend(12f, out float steepOut);
            TestContext.Out?.WriteLine($"{grow:0} m out from the kept ground: the mean bend across its line over 8 m {on:0.00} m, 12 m inside {inside:0.00} m, 12 m outside {outside:0.00} m; the steepest across it {steepOn:0.00}, inside {steepIn:0.00}, outside {steepOut:0.00}");
            Assert.That(on, Is.LessThanOrEqualTo(1.2f * Mathf.Max(inside, outside) + 0.05f), $"a crease along the line {grow:0} m out");
            Assert.That(steepOn, Is.LessThanOrEqualTo(1.2f * Mathf.Max(steepIn, steepOut) + 0.05f), $"a cliff along the line {grow:0} m out");
        }
    }

    [Test]
    public void TheSameSeedMakesTheSameIslandAndAnotherSeedKeepsTheSameKeptGround()
    {
        var a = new FjordIsland(1);
        var b = new FjordIsland(1);
        var c = new FjordIsland(7);
        for (float x = -1500f; x <= 1500f; x += 97f)
            for (float z = -1500f; z <= 1500f; z += 97f)
            {
                var p = new Vector2(x, z);
                Assert.That(b.Height(p), Is.EqualTo(a.Height(p)));
            }
        Assert.That(c.secondMouth, Is.Not.EqualTo(a.secondMouth), "the second inlet is the seed's");
        for (float x = 300f; x <= 650f; x += 23f)
            for (float z = 350f; z <= 850f; z += 23f)
            {
                var s = new Vector2(x, z);
                Assert.That(c.Height(c.site.ToIsland(s)), Is.EqualTo(a.Height(a.site.ToIsland(s))).Within(0.01f), $"the kept ground in every seed at {s}");
            }
    }

    [Test]
    public void ItStandsInTheColdBandWithItsInletOpenTowardHome()
    {
        var at = FjordIsland.Centre;
        float north = at.y - World.HomeCentre.y;
        Assert.That(north, Is.InRange(40000f, World.North - World.HomeCentre.y - FjordIsland.LandReach), "in the cold band, its land inside the world's north edge");
        var island = Island;
        var outward = island.site.IslandWay((FjordGround.Axis[0] - FjordGround.Axis[3]).normalized);
        var home = (World.HomeCentre - at).normalized;
        Assert.That(Vector2.Angle(outward, home), Is.LessThan(0.5f), "the inlet's mouth faces home");
    }

    [Test, Category("Long")]
    public void ItsPlaceIsClearOfEveryOtherIslandAndTheSeaLanes()
    {
        var world = new IslandWorld();
        for (int seed = 1; seed <= 20; seed++)
        {
            var placed = IslandLayout.All(seed, world.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var planned = new List<(Vector2, float)>();
            for (int j = 6; j <= 10; j++)
                for (int i = -3; i <= 3; i++)
                {
                    var p = world.For(seed, i, j);
                    if (p != null) planned.Add((p.centre, p.half));
                }
            float clear = FjordSurvey.Clearance(placed, sites.lanes, planned, FjordIsland.Centre, FjordIsland.LandReach, out string by);
            TestContext.Out?.WriteLine($"seed {seed}: {clear:0} m clear past the layout's apart and a lane's kilometre, nearest {by}");
            Assert.That(clear, Is.GreaterThan(0f), $"seed {seed}: {by}");
        }
    }

    [Test]
    public void ItsGridIsAboutTheValleyIslesAndItsHeightsFitInAFewMegabytes()
    {
        var island = new FjordIsland(3);
        var grid = island.Grid(FjordIsland.GridStep, out int points, out float from);
        TestContext.Out?.WriteLine($"{points} x {points} at {FjordIsland.GridStep:0} m from {from:0} m, {grid.Length * 4 / 1048576f:0.0} MB of heights");
        Assert.That(points, Is.LessThan(900), "about the valley isle's grid");
        Assert.That(grid.Length * 4, Is.LessThan(4 * 1048576));
    }
}
