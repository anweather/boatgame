// The fjord island (C168): the fjord test ground kept to the centimetre inside its kept ground, which holds every building of the fjord village and the fjord town; the trough carried out to the open sea between high walls, a second inlet with its delta, an outer strandflat and skerries clear of the lanes; a boat's lane deep enough from the open sea to the village's slip and a landing there; no seam where the kept ground meets the island's own; the same seed the same island; and its place in the cold band clear of the other islands and the sea lanes.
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
    public void TheTroughIsCarriedOutToTheOpenSeaBetweenHighWalls()
    {
        var island = Island;
        foreach (var (z, wide, west, east) in island.InletWidths(-700f, 0f, 50f))
        {
            TestContext.Out?.WriteLine($"z {z:0}: water {wide:0} m wide, walls {west:0} and {east:0} m");
            Assert.That(wide, Is.InRange(200f, 320f), $"the water's width at {z}");
            if (z >= -450f) Assert.That(Mathf.Min(west, east), Is.GreaterThan(180f), $"the walls at {z}");
            if (z >= -400f) Assert.That(Mathf.Max(west, east), Is.GreaterThan(300f), $"the higher wall at {z}");
            if (z <= -650f) Assert.That(Mathf.Min(west, east), Is.LessThan(30f), $"the walls fall to the strandflat at the mouth, at {z}");
        }
        var mouth = island.site.ToIsland(FjordGround.Axis[0]);
        Assert.That(island.Inland(island.site.ToSite(mouth)), Is.LessThan(150f), "the trough reaches the coast");
        Assert.That(island.Height(mouth), Is.LessThan(-FjordIsland.ShipDeep), "and is open water there");
    }

    [Test]
    public void ASecondInletHasItsOwnDeltaUnderHighWalls()
    {
        var island = Island;
        var way = island.secondWay;
        var across = new Vector2(way.y, -way.x);
        float L = island.secondLength;
        for (float s = 100f; s <= L - 150f; s += 50f)
        {
            var q = island.secondMouth + way * s;
            Assert.That(island.Height(island.site.ToIsland(q)), Is.LessThan(-5f), $"water along it at {s:0} m");
            float wall = 0f;
            for (float a = -400f; a <= 400f; a += 5f) wall = Mathf.Max(wall, island.Height(island.site.ToIsland(q + across * a)));
            if (s >= 500f) Assert.That(wall, Is.GreaterThan(200f), $"walls over it at {s:0} m");
        }
        float delta = island.Height(island.site.ToIsland(island.secondMouth + way * (L + 40f)));
        Assert.That(delta, Is.InRange(0.3f, 4f), "a delta's flat at its head");
        Assert.That(L, Is.InRange(FjordIsland.SecondLeast, FjordIsland.SecondMost));
    }

    [Test]
    public void AStrandflatRunsRoundTheOuterCoastWithSkerriesOffItClearOfTheLanes()
    {
        var island = Island;
        var middle = FjordIsland.SiteMiddle;
        int bearings = 0, flat = 0;
        for (int k = 0; k < 72; k++)
        {
            var way = IslandShape.Compass(k * 5f);
            float shore = float.NaN;
            for (float t = 2000f; t > 0f; t -= 2f)
            {
                var q = middle + way * t;
                if (FjordIsland.ToLine(island.mainLane, q) < 400f || FjordIsland.ToLine(island.secondLane, q) < 350f) break;
                if (island.Height(island.site.ToIsland(q)) > 0f)
                {
                    shore = t;
                    break;
                }
            }
            if (float.IsNaN(shore)) continue;
            bearings++;
            float low = 0f;
            for (float t = shore; t > shore - 300f; t -= 2f)
                if (island.Height(island.site.ToIsland(middle + way * t)) < 6f) low += 2f;
                else break;
            if (low >= 60f) flat++;
        }
        TestContext.Out?.WriteLine($"{flat} of {bearings} bearings off the inlets cross a strandflat 60 m wide or more under 6 m");
        Assert.That(flat, Is.GreaterThanOrEqualTo(0.8f * bearings));
        int skerries = 0;
        for (int j = -40; j <= 40; j++)
            for (int i = -40; i <= 40; i++)
                if (island.Skerry(i, j, out var at, out _, out _))
                {
                    skerries++;
                    Assert.That(FjordIsland.ToLine(island.mainLane, at), Is.GreaterThan(FjordIsland.SkerryLaneClear));
                    Assert.That(island.Height(island.site.ToIsland(at)), Is.GreaterThan(0f), $"the skerry at {at} stands out of the water");
                }
        TestContext.Out?.WriteLine($"{skerries} skerries");
        Assert.That(skerries, Is.GreaterThan(40));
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
