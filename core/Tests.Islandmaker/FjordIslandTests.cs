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
        var plan = FjordVillage.Plan;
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
            var q = island.SecondAt(s);
            var ahead = (island.SecondAt(s + 5f) - island.SecondAt(s - 5f)).normalized;
            var across = new Vector2(ahead.y, -ahead.x);
            Assert.That(island.Height(island.site.ToIsland(q)), Is.LessThan(-5f), $"water along it at {s:0} m");
            float wall = 0f;
            for (float a = -400f; a <= 400f; a += 5f) wall = Mathf.Max(wall, island.Height(island.site.ToIsland(q + across * a)));
            if (s >= 500f) Assert.That(wall, Is.GreaterThan(200f), $"walls over it at {s:0} m");
        }
        var first = (island.SecondAt(L * 0.3f) - island.SecondAt(0f)).normalized;
        var last = (island.SecondEnd - island.SecondAt(L - 100f)).normalized;
        float bend = Vector2.Angle(first, last);
        TestContext.Out?.WriteLine($"{L:0} m long, bending {bend:0.0} degrees");
        Assert.That(bend, Is.GreaterThan(5f), "its course bends");
        float delta = island.Height(island.site.ToIsland(island.SecondAt(L + 70f)));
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
        Assert.That(island.Cover(island.site.ToIsland(Vector2.Lerp(feeder.lip, feeder.fallTo, 0.5f))), Is.EqualTo(FjordCover.Water), "its stream falls to the delta");
        Assert.That(L, Is.InRange(FjordIsland.SecondLeast, FjordIsland.SecondMost));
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
            Assert.That(FjordIsland.ToLine(island.mainLane, at), Is.GreaterThan(FjordIsland.SkerryLaneClear), $"the skerry at {at} keeps off the main lane");
            Assert.That(FjordIsland.ToLine(island.secondLane, at), Is.GreaterThan(FjordIsland.SkerryLaneClear), $"the skerry at {at} keeps off the second lane");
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
            if (Mathf.Abs(h - v.TarnLevel) < 0.05f && island.Cover(island.site.ToIsland(cirque)) == FjordCover.Water) tarns++;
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
        Assert.That(FjordIsland.ToLine(new[] { FjordIsland.VillageSlipFoot, FjordIsland.VillageSlipHead }, shore), Is.LessThan(3f), "landing on the slip");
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
            float clear = FjordIsland.Clearance(placed, sites.lanes, planned, FjordIsland.Centre, FjordIsland.LandReach, out string by);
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
