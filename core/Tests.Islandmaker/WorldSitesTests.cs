// The world's great sites, cities and the ground they shape (D29): no two great sites in neighbouring squares; five great cities spread round the world and joined by sea lanes whose traders keep to their ways; a large island holds a city before a medium one up to 30 km nearer its mark, and not past it (WorldSites.LargeIsWorth); a city levels its land in terraces inside a rim and leaves the hills beyond, and dredges its harbour; a castle stands on a crag; a cave mouth cut from the ground grid leaves no gap: the ground's open edges are exactly the collar's, at the ground's own heights, and the throat lies inside the hill.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WorldSitesTests
{
    static WorldSites world;

    static WorldSites Sites() => world ??= WorldSites.Make(1, (i, j) => IslandPlan.For(1, i, j) != null);

    [Test]
    public void NoTwoGreatSitesWithinNineKilometres()
    {
        var w = Sites();
        var great = new List<Vector2Int>();
        foreach (var kv in w.grants)
            if (kv.Value == SiteGrant.Great || kv.Value == SiteGrant.City) great.Add(kv.Key);
        Assert.Greater(great.Count, 30);
        for (int a = 0; a < great.Count; a++)
            for (int b = a + 1; b < great.Count; b++)
                Assert.GreaterOrEqual(World.Distance(WorldSites.Middle(great[a]), WorldSites.Middle(great[b])), WorldSites.GreatClearKm * 1000f, $"{great[a]} and {great[b]}");
    }

    [Test]
    public void TheNearestCityLiesWithinTheCanoesReachOfHome()
    {
        var sb = new System.Text.StringBuilder("seed | the nearest city to home before (km) | after (km) | the cities that moved\n");
        for (int seed = 1; seed <= 10; seed++)
        {
            var home = World.HomeCentre;
            var avoid = IslandWorld.Current.HandMade(seed);
            var placed = IslandLayout.All(seed, avoid);
            var before = WorldSites.Make(seed, placed, float.PositiveInfinity);
            var after = WorldSites.Make(seed, placed);
            float Nearest(WorldSites w)
            {
                float best = float.MaxValue;
                foreach (var k in w.cityKeys) best = Mathf.Min(best, World.Distance(w.CentreOf(k), home));
                return best / 1000f;
            }
            int moved = 0;
            for (int c = 0; c < after.cityKeys.Count; c++)
                if (after.cityKeys[c] != before.cityKeys[c]) moved++;
            sb.AppendLine($"{seed} | {Nearest(before):0.0} | {Nearest(after):0.0} | {moved}");
            Assert.LessOrEqual(Nearest(after), WorldSites.HomeCityWithinKm + 1e-3f, $"seed {seed}");
            Assert.AreEqual(WorldSites.Cities, after.cityKeys.Count);
            Assert.LessOrEqual(moved, 1);
            if (Nearest(before) <= WorldSites.HomeCityWithinKm) Assert.AreEqual(0, moved, $"seed {seed} keeps its cities");
            for (int a = 0; a < after.cityKeys.Count; a++)
                for (int b = a + 1; b < after.cityKeys.Count; b++)
                    Assert.GreaterOrEqual(World.Distance(after.CentreOf(after.cityKeys[a]), after.CentreOf(after.cityKeys[b])), WorldSites.CitiesApartKm * 1000f);
        }
        TestContext.Out?.WriteLine(sb.ToString());
    }

    [Test]
    public void FiveCitiesSpreadRoundTheWorld()
    {
        var w = Sites();
        Assert.AreEqual(WorldSites.Cities, w.cities.Count);
        var columns = new HashSet<int>();
        foreach (var c in w.cities)
        {
            columns.Add(Mathf.FloorToInt((WorldSites.Middle(c).x - World.West) / (World.Around / WorldSites.Cities)));
            foreach (var o in w.cities)
                if (o != c) Assert.Greater(World.Distance(WorldSites.Middle(c), WorldSites.Middle(o)), 35000f);
        }
        Assert.GreaterOrEqual(columns.Count, 4, "one city in nearly every fifth of the world");
    }

    [Test]
    public void TheLanesJoinEveryCity()
    {
        var w = Sites();
        var reached = new HashSet<Vector2Int> { w.cities[0] };
        for (int round = 0; round < w.cities.Count; round++)
            foreach (var l in w.lanes)
                if (reached.Contains(l.from) || reached.Contains(l.to))
                {
                    reached.Add(l.from);
                    reached.Add(l.to);
                }
        Assert.AreEqual(w.cities.Count, reached.Count);
    }

    [Test]
    public void ATraderKeepsToItsWayAndItsTimetable()
    {
        var w = Sites();
        w.LayWays(IslandWorld.Current.HandMade(1));
        var lane = w.lanes[0];
        bool sailed = false, docked = false;
        for (double t = 0; t < lane.Round * 1.5; t += 60)
        {
            var p = w.TraderAt(lane, 0, t);
            Assert.IsTrue(lane.way.Within(p.at, 1f, out _, out _));
            sailed |= !p.docked;
            docked |= p.docked;
            Assert.AreEqual(p.at, w.TraderAt(lane, 0, t).at);
        }
        Assert.IsTrue(sailed && docked);
    }

    [Test]
    public void ACityLevelsItsLandAndKeepsTheHillsBeyond()
    {
        var w = Sites();
        var c = w.cities[2];
        var (shape, plan) = IslandsKeptInTheCore.For(1, c.x, c.y, SiteGrant.City);
        var city = plan.sites.Find(s => s.type.work == SiteWork.City);
        Assert.IsNotNull(city);
        var level = shape.works.Find(x => x.kind == EarthworkKind.Level);
        Assert.IsNotNull(level);
        var tops = new List<float>();
        for (int k = 0; k < 24; k++)
        {
            var p = level.at + IslandShape.Compass(k * 15f) * level.radius * 0.2f;
            if (shape.Natural(p) > level.shore + Earthwork.ShoreRamp) tops.Add(level.Apply(p, shape.Natural(p)));
        }
        foreach (var h in tops) Assert.AreEqual(level.level, h, 0.5f, "the city's first terrace is level");
        var far = level.at + (level.at.sqrMagnitude > 1f ? -level.at.normalized : Vector2.up) * (level.radius + level.rim + 20f);
        Assert.AreEqual(shape.Natural(far), shape.Height(far), 1e-4f, "beyond its rim the ground is the island's own");
        Assert.IsTrue(IslandCheck.Fit(shape), "the island still has its landing");
    }

    [Test]
    public void AHarbourIsDredgedButTheBeachStaysShallow()
    {
        var work = new Earthwork { kind = EarthworkKind.Harbour, at = Vector2.zero, radius = 100f, depth = 4f };
        Assert.AreEqual(-0.4f, work.Apply(Vector2.zero, -0.4f), 1e-5f);
        Assert.LessOrEqual(work.Apply(Vector2.zero, -2f), -3.9f);
        Assert.AreEqual(5f, work.Apply(Vector2.zero, 5f));
        Assert.AreEqual(-2f, work.Apply(new Vector2(150f, 0f), -2f));
    }

    [Test]
    public void ACastleStandsOnACrag()
    {
        var work = new Earthwork { kind = EarthworkKind.Crag, at = Vector2.zero, radius = 100f, level = 40f };
        Assert.AreEqual(40f, work.Apply(new Vector2(30f, 0f), 10f), 1e-4f);
        Assert.AreEqual(10f, work.Apply(new Vector2(120f, 0f), 10f));
        Assert.AreEqual(60f, work.Apply(Vector2.zero, 60f));
    }

    static float Slope(float x, float z) => 20f + 0.6f * x + 0.15f * z + 2f * Mathf.Sin(z * 0.2f);

    [Test]
    public void ACaveMouthLeavesNoGap()
    {
        const float gridStep = 2f;
        System.Func<Vector2, float> height = p => Slope(p.x, p.y);
        var m = CaveMouth.Cut(height, Vector2.zero, gridStep, new Vector2(10.3f, 4.1f), new Vector2(1f, 0.25f), 9f, 12f);
        Assert.Greater(m.cut.Count, 4);
        Assert.AreEqual(m.collar.Count, m.throat.Count);

        var open = new Dictionary<(Vector2Int, Vector2Int), int>();
        void Edge(Vector2Int a, Vector2Int b)
        {
            var key = a.x < b.x || (a.x == b.x && a.y < b.y) ? (a, b) : (b, a);
            open[key] = open.TryGetValue(key, out var n) ? n + 1 : 1;
        }
        for (int j = -10; j < 20; j++)
            for (int i = -10; i < 25; i++)
            {
                var c = new Vector2Int(i, j);
                if (m.cut.Contains(c)) continue;
                Edge(c, c + new Vector2Int(1, 0));
                Edge(c + new Vector2Int(1, 0), c + new Vector2Int(1, 1));
                Edge(c + new Vector2Int(1, 1), c + new Vector2Int(0, 1));
                Edge(c + new Vector2Int(0, 1), c);
            }
        var groundOpen = new HashSet<(Vector2Int, Vector2Int)>();
        foreach (var kv in open)
        {
            var (a, b) = kv.Key;
            bool border = (a.x == b.x && (a.x == -10 || a.x == 25)) || (a.y == b.y && (a.y == -10 || a.y == 20));
            if (kv.Value == 1 && !border) groundOpen.Add(kv.Key);
        }
        var collarEdges = new HashSet<(Vector2Int, Vector2Int)>();
        for (int k = 0; k < m.collarCorners.Count; k++)
        {
            var a = m.collarCorners[k];
            var b = m.collarCorners[(k + 1) % m.collarCorners.Count];
            Assert.AreEqual(1, Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y), "collar steps along grid lines");
            Assert.IsTrue(collarEdges.Add(a.x < b.x || (a.x == b.x && a.y < b.y) ? (a, b) : (b, a)), "no collar edge twice");
        }
        CollectionAssert.AreEquivalent(groundOpen, collarEdges, "the ground's hole is exactly the collar: one loop, no gap");

        for (int k = 0; k < m.collar.Count; k++)
        {
            var c = m.collar[k];
            Assert.AreEqual(height(new Vector2(c.x, c.z)), c.y, 0f, "a collar vertex is the ground's own vertex");
            var t = m.throat[k];
            Assert.Less(t.y, height(new Vector2(t.x, t.z)) - 1f, "the throat is inside the hill");
        }
    }

    [Test]
    public void EveryMouthCutsOneLoop()
    {
        for (int k = 0; k < 40; k++)
        {
            var into = IslandShape.Compass(k * 9f);
            var m = CaveMouth.Cut(p => Slope(p.x, p.y), new Vector2(-3f, 1f), 2.5f, new Vector2(k * 1.7f, k * 0.6f), into, 5f + k % 7, 10f);
            int corners = 0;
            var seen = new HashSet<Vector2Int>();
            foreach (var c in m.collarCorners)
            {
                Assert.IsTrue(seen.Add(c), "a corner once: one simple loop");
                corners++;
            }
            int expect = 0;
            foreach (var c in m.cut)
                foreach (var d in new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) })
                    if (!m.cut.Contains(c + d)) expect++;
            Assert.AreEqual(expect, corners, "every open side of the cut is on the loop");
        }
    }

    static PlacedIsland Placed(int seed, Vector2 centre, IslandScale scale, SiteSize size)
    {
        int i = Mathf.RoundToInt(centre.x / IslandRecipe.Square), j = Mathf.RoundToInt(centre.y / IslandRecipe.Square);
        var biome = System.Array.Find(Biomes.All, b => b.id == "downs") ?? Biomes.All[0];
        for (int tries = 0; tries < 50; tries++)
        {
            var recipe = IslandRecipe.Of(biome, seed * 100 + tries, scale);
            if (SiteRules.SizeOf(recipe.EstimatedLand) == size) return new PlacedIsland { key = IslandRecipe.Key(i, j) * 16, i = i, j = j, centre = centre, sea = Seascape.Scattered, recipe = recipe };
        }
        Assert.Fail($"no {size} island of {biome.id}");
        return null;
    }

    static int FirstCity(int seed, float largeFurtherKm)
    {
        var mark = WorldSites.Mark(seed, 0);
        var medium = Placed(seed, mark + new Vector2(5000f, 0f), IslandScale.Medium, SiteSize.Medium);
        var large = Placed(seed + 1, mark + new Vector2(5000f + largeFurtherKm * 1000f, 0f), IslandScale.Large, SiteSize.Large);
        var sites = WorldSites.Make(seed, new List<PlacedIsland> { medium, large }, float.PositiveInfinity);
        return sites.cityKeys[0] == large.key ? 1 : sites.cityKeys[0] == medium.key ? 0 : -1;
    }

    [Test]
    public void ALargeIslandHoldsACityBeforeAMediumOneUpToThirtyKilometresNearer()
    {
        for (int seed = 1; seed <= 2; seed++)
        {
            Assert.That(FirstCity(seed, 25f), Is.EqualTo(1), $"seed {seed}: the large island 25 km further from the city's mark");
            Assert.That(FirstCity(seed, 35f), Is.EqualTo(0), $"seed {seed}: the medium island 35 km nearer");
        }
    }

    [Test]
    public void SquaresApartAreCountedTheShortWayRoundTheWorld()
    {
        int Apart(int ax, int ay, int bx, int by) => WorldSites.Apart(new Vector2Int(ax, ay), new Vector2Int(bx, by));
        Assert.AreEqual(3, Apart(2, 0, 5, 1));
        Assert.AreEqual(3, Apart(5, 1, 2, 0));
        Assert.AreEqual(7, Apart(2, -4, 5, 3), "the farther of the two ways");
        Assert.AreEqual(7, Apart(5, 3, 2, -4));
        Assert.AreEqual(2, Apart(World.SquaresAround / 2 - 1, 0, 1 - World.SquaresAround / 2, 0), "across the seam");
        Assert.AreEqual(World.SquaresAround / 2, Apart(0, 0, World.SquaresAround / 2, 0), "the far side of the world");
    }

    [Test]
    public void WhereTheCitiesLieIsKnownBeforeTheirIslandsAreMade()
    {
        for (int seed = 1; seed <= 12; seed++)
        {
            var hand = new IslandWorld().HandMade(seed);
            var early = WorldSites.CityCentres(seed, IslandLayout.All(seed, hand));
            var whole = WorldSites.Make(seed, IslandLayout.All(seed, hand));
            CollectionAssert.AreEqual(whole.cityKeys.ConvertAll(whole.CentreOf), early, $"world {seed}");
        }
    }
}
