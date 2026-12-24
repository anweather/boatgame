// The islands in chains (-no-rows, IslandChains, IslandRoom): the same islands as today in other places, the same places each time and by whole metres; home's waters, the five cities and the Evening Door's quiet water as they were; water between every two; no rows left in a full sea; every one found from every side of it; and the ships' ways hardly longer.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandChainsTests
{
    const int Seeds = 6;

    sealed class Sea
    {
        public List<Vector3> hand;
        public List<PlacedIsland> before, after;
        public WorldSites sitesBefore, sites;
    }

    static readonly Dictionary<int, Sea> seas = new();

    static Sea Of(int seed)
    {
        lock (seas)
        {
            if (seas.TryGetValue(seed, out var known)) return known;
            var hand = IslandWorld.Current.HandMade(seed);
            var sea = new Sea { hand = hand, before = IslandLayout.All(seed, hand, null), after = IslandLayout.All(seed, hand, IslandChains.Lay) };
            sea.sitesBefore = WorldSites.Make(seed, sea.before);
            sea.sites = WorldSites.Make(seed, sea.after);
            return seas[seed] = sea;
        }
    }

    [Test]
    public void ItIsOffUnlessAskedFor()
    {
        Assert.IsFalse(IslandChains.On);
        Assert.IsNull(IslandLayout.Moved);
        Assert.IsFalse(AllNew.Parts.Any(p => p.flag == IslandChains.Flag));
        Assert.IsTrue(Of(1).before.All(p => p.asLaid == null && p.StandsIn == new Vector2Int(p.i, p.j)));
    }

    [Test]
    public void TheSameIslandsStandInOtherPlaces([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var sea = Of(seed);
        CollectionAssert.AreEqual(sea.before.Select(p => p.key), sea.after.Select(p => p.key));
        for (int k = 0; k < sea.before.Count; k++)
        {
            var (was, now) = (sea.before[k], sea.after[k]);
            Assert.AreEqual(was.centre, now.Laid);
            Assert.AreEqual(IslandsKept.KeyOf(seed, was.key, was.recipe, sea.sitesBefore.GrantOf(was), sea.sitesBefore.OrderOf(was)), IslandsKept.KeyOf(seed, now.key, now.recipe, sea.sites.GrantOf(now), sea.sites.OrderOf(now)), $"{now.key}: shape, people and city as they were");
        }
        CollectionAssert.AreEqual(sea.sitesBefore.cityKeys, sea.sites.cityKeys);
        Assert.AreEqual(sea.sitesBefore.dinosaurKey, sea.sites.dinosaurKey);
        Assert.Greater(sea.after.Count(p => World.Distance(p.centre, p.Laid) > 3000f), sea.after.Count / 2);
        CollectionAssert.AreEqual(sea.after.Select(p => p.centre), IslandLayout.All(seed, sea.hand, IslandChains.Lay).Select(p => p.centre), "the same each time");
    }

    [Test]
    public void HomeTheCitiesAndTheQuietWaterAreAsTheyWere([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var sea = Of(seed);
        foreach (var p in sea.after)
        {
            bool moved = p.centre != p.Laid;
            if (sea.sites.cityKeys.Contains(p.key)) Assert.IsFalse(moved, "a city");
            float now = World.Distance(p.centre, World.HomeCentre) - p.recipe.LandReach, was = World.Distance(p.Laid, World.HomeCentre) - p.recipe.LandReach;
            Assert.IsTrue(!moved || now >= IslandSizes.HomeWaters - 1f && was >= IslandSizes.HomeWaters, $"{p.key} in home's waters");
            float reach = (p.asPlaced ?? p.recipe).LandReach;
            Assert.AreEqual(EveningDoorPlace.InQuiet(p.Laid, reach), EveningDoorPlace.InQuiet(p.centre, reach), $"{p.key} and the quiet water");
            foreach (var h in sea.hand) Assert.GreaterOrEqual(World.Distance(p.centre, new Vector2(h.x, h.y)), h.z + reach + IslandLayout.Apart - 1f);
            Assert.That(p.centre.y, Is.InRange(World.South + reach, World.North - reach));
            Assert.That(p.centre.x, Is.InRange(World.West, World.East));
        }
    }

    [Test]
    public void ThereIsWaterRoundEveryIslandAndMoreRoundABigOne([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var all = Of(seed).after;
        for (int a = 0; a < all.Count; a++)
            for (int b = 0; b < a; b++)
            {
                var (p, o) = (all[a], all[b]);
                if (p.i == o.i && p.j == o.j || p.centre == p.Laid && o.centre == o.Laid) continue;
                float big = Mathf.Max(p.recipe.LandReach, o.recipe.LandReach), water = World.Distance(p.centre, o.centre) - p.recipe.LandReach - o.recipe.LandReach;
                Assert.GreaterOrEqual(water, Mathf.Max(IslandLayout.Apart, IslandRoom.WaterRound * big) - 2f, $"{p.key} and {o.key}");
            }
    }

    [Test]
    public void ACityHasItsWaterAndAClusterStaysTogether([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var sea = Of(seed);
        foreach (var cluster in sea.after.Where(p => p.sea == Seascape.Archipelago).GroupBy(p => (p.i, p.j)))
        {
            var first = World.Offset(cluster.First().Laid, cluster.First().centre);
            foreach (var p in cluster) Assert.Less((World.Offset(p.Laid, p.centre) - first).magnitude, 2f, $"{p.key} goes with its cluster");
        }
        foreach (var city in sea.after.Where(p => sea.sites.cityKeys.Contains(p.key)))
            foreach (var p in sea.after)
                if (p.centre != p.Laid) Assert.GreaterOrEqual(World.Distance(p.centre, city.centre), city.recipe.LandReach + p.recipe.LandReach + IslandLayout.Apart - 2f, $"{p.key} by a city");
    }

    [Test]
    public void NoWaveOfSixKilometresIsLeftInTheirPlaces([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        float InStep(List<PlacedIsland> all, Vector2 way)
        {
            var ones = all.Where(p => p.k == 0).ToList();
            double c = 0, s = 0;
            foreach (var p in ones)
            {
                double t = 2.0 * System.Math.PI * Vector2.Dot(p.centre, way) / IslandRecipe.Square;
                c += System.Math.Cos(t);
                s += System.Math.Sin(t);
            }
            return (float)(System.Math.Sqrt(c * c + s * s) / ones.Count);
        }
        foreach (var way in new[] { Vector2.right, Vector2.up })
        {
            Assert.Greater(InStep(Of(seed).before, way), 0.6f, "in rows today");
            Assert.Less(InStep(Of(seed).after, way), 0.25f, "in chains");
        }
    }

    [Test]
    public void EveryIslandIsFoundFromEverySideOfIt()
    {
        var world = new IslandWorld();
        var source = MadeIslands.Use(world, true);
        source.Moved = IslandChains.Lay;
        try
        {
            var found = new List<IslandPlan>();
            foreach (var p in source.PlacedIn(4))
                for (int k = 0; k < 8; k++)
                {
                    var at = p.centre + IslandShape.Compass(k * 45f) * (p.recipe.Reach + 90f);
                    world.NearInWorld(4, at, 100f, found);
                    Assert.AreEqual(1, found.Count(f => World.Distance(f.centre, p.centre) < 0.5f), $"{p.key} from {k * 45}");
                }
        }
        finally
        {
            MadeIslands.Stop(world);
        }
    }

    [Test]
    public void TheShipsWaysAreHardlyLonger([NUnit.Framework.Range(1, Seeds)] int seed)
    {
        var sea = Of(seed);
        var sites = WorldSites.Make(seed, IslandLayout.All(seed, sea.hand, IslandChains.Lay));
        sites.LayWays(sea.hand);
        foreach (var lane in sites.lanes)
        {
            Assert.IsNotNull(lane.way);
            Assert.GreaterOrEqual(lane.way.clear, SeaWays.Clear);
            Assert.Less(lane.way.length / (lane.way.At(lane.way.length, out _) - lane.way.At(0f, out _)).magnitude, 1.25f);
        }
    }
}
