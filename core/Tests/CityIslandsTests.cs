// A great city's island is about ten times the city (C95): after the world picks its cities their islands are grown, and still no two islands' land comes within IslandLayout.Apart of each other or of the hand-made islands; every city's island but a trade city's reaches CityIslands.LandWanted or stops at a neighbour; making the world's sites again grows nothing more; every other island stands as it was placed; the bone cities' built extent is about a tenth of their island's land; and each bone city's hinterland is planned: its uses fill the land outside the city, only the uses its kind and biome give, its villages, farmsteads and fishing hamlets each with a road from a gate, the same each time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityIslandsTests
{
    public static readonly int[] Seeds = { 1, 3, 9, 13, 15 };

    public static readonly (int seed, string which)[] BoneCities = { (1, "bone"), (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone") };

    public const float ShareLeast = 0.05f, ShareMost = 0.15f;

    static List<Vector3> Avoid(int seed) => new() { Hand(IslandPlan.Home(seed)), Hand(IslandPlan.Wreck(seed)), Hand(IslandPlan.Forest(seed)) };

    static Vector3 Hand(IslandPlan p) => new Vector3(p.centre.x, p.centre.y, p.half);

    [Test]
    public void NoLandTouchesOnceTheCitiesAreGrown([ValueSource(nameof(Seeds))] int seed)
    {
        var avoid = Avoid(seed);
        var all = IslandLayout.All(seed, avoid);
        var ws = WorldSites.Make(seed, all);
        foreach (var key in ws.cityKeys)
        {
            var a = all.First(p => p.key == key);
            foreach (var b in all)
                if (b != a && World.Distance(a.centre, b.centre) < 2f * IslandRecipe.Square)
                    Assert.GreaterOrEqual(World.Distance(a.centre, b.centre), a.recipe.LandReach + b.recipe.LandReach + IslandLayout.Apart - 1f, $"seed {seed}: {ws.NameOf(key)} and island {b.key}");
            foreach (var h in avoid) Assert.GreaterOrEqual(World.Distance(a.centre, new Vector2(h.x, h.y)), h.z + a.recipe.LandReach + IslandLayout.Apart - 1f, $"seed {seed}: {ws.NameOf(key)} and a hand-made island");
            var off = a.centre - WorldSites.Middle(new Vector2Int(a.i, a.j));
            Assert.LessOrEqual(Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) + a.recipe.LandReach, IslandRecipe.Square * 0.5f - IslandLayout.Apart * 0.5f + 1f, $"seed {seed}: {ws.NameOf(key)} keeps inside its square");
        }
    }

    [Test]
    public void EveryCityIslandButATradeCitysReachesItsLandOrItsNeighbour([ValueSource(nameof(Seeds))] int seed)
    {
        var all = IslandLayout.All(seed, Avoid(seed));
        var ws = WorldSites.Make(seed, all);
        foreach (var key in ws.cityKeys)
        {
            var p = all.First(x => x.key == key);
            if (!CityIslands.Grows(ws.ThemeOf(key))) continue;
            bool reached = p.recipe.EstimatedLand >= CityIslands.LandWanted * 0.99f;
            bool stopped = p.recipe.LandReach >= CityIslands.ReachMost(p, all) - 1f;
            Assert.IsTrue(reached || stopped, $"seed {seed}: {ws.NameOf(key)} {p.recipe.EstimatedLand / 10000f:0.0} ha of {CityIslands.LandWanted / 10000f:0.0}, reach {p.recipe.LandReach:0} of {CityIslands.ReachMost(p, all):0}");
        }
    }

    [Test]
    public void MakingTheSitesAgainGrowsNothingAndMovesNoOtherIsland([ValueSource(nameof(Seeds))] int seed)
    {
        var all = IslandLayout.All(seed, Avoid(seed));
        var fresh = IslandLayout.All(seed, Avoid(seed));
        var ws = WorldSites.Make(seed, all);
        var once = all.Select(p => (p.key, p.centre, p.recipe.radius, p.recipe.peak, p.recipe.seed)).ToList();
        var again = WorldSites.Make(seed, all);
        CollectionAssert.AreEqual(ws.cityKeys, again.cityKeys);
        CollectionAssert.AreEqual(once, all.Select(p => (p.key, p.centre, p.recipe.radius, p.recipe.peak, p.recipe.seed)).ToList());
        for (int k = 0; k < all.Count; k++)
        {
            Assert.AreEqual(fresh[k].centre, all[k].centre);
            if (!ws.cityKeys.Contains(all[k].key)) Assert.AreEqual(fresh[k].recipe.radius, all[k].recipe.radius, $"island {all[k].key}");
        }
    }

    [Test]
    public void ARetriedCityIslandIsGrownToo()
    {
        var r = IslandRecipe.Of(Biomes.All.First(b => b.id == "whalefall"), 7, IslandScale.Medium);
        var grown = r.ToLand(CityIslands.LandWanted, float.MaxValue);
        Assert.AreEqual(CityIslands.LandWanted, grown.EstimatedLand, CityIslands.LandWanted * 0.01f);
        Assert.AreEqual(IslandScale.Huge, grown.scale);
        Assert.Greater(grown.peak, r.peak);
        var capped = r.ToLand(CityIslands.LandWanted, r.LandReach * 1.2f);
        Assert.AreEqual(r.LandReach * 1.2f, capped.LandReach, 1f);
        Assert.AreEqual(r.radius, r.ToLand(r.EstimatedLand * 0.5f, float.MaxValue).radius);
    }

    [Test, Category("Long")]
    public void TheBoneCitiesAreAboutATenthOfTheirIslands([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var e = CityExtent.Of(shape, sites.city);
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: city {e.city / 10000f:0.0} ha, land {e.land / 10000f:0.0} ha, share {e.Share:0.00}");
        Assert.That(e.Share, Is.InRange(ShareLeast, ShareMost), $"seed {city.seed} {sites.city.name}");
    }

    [Test, Category("Long")]
    public void TheBoneCitiesHinterlandsArePlanned([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var h = Hinterland.Plan(shape, sites);
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: " + string.Join(", ", h.areas.Select(a => $"{a.Key} {a.Value / 10000f:0.0} ha")));
        float sum = h.areas.Sum(a => a.Value);
        Assert.AreEqual(h.land, sum, Hinterland.Step * Hinterland.Step, "every land cell has one use");
        foreach (var a in h.areas)
            if (a.Key != HinterlandUse.City && a.Key != HinterlandUse.Wild) Assert.Greater(h.shares.Of(a.Key), 0f, $"{a.Key} is not the bone city's on {shape.recipe.biome.id}");
        if (!Hinterland.Farmed(shape.recipe.biome)) Assert.AreEqual(0f, h.AreaOf(HinterlandUse.Farmland));
        foreach (var use in h.shares.shares.Keys) Assert.AreEqual(h.shares.Of(use), h.AreaOf(use) / h.Hinter, 0.03f, $"{use}'s share");
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Village), 1);
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Farmstead), 1);
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Hamlet), 1);
        foreach (var p in h.places)
        {
            Assert.IsNotNull(p.road, $"a road to the {p.kind} at {p.at}");
            Assert.AreNotEqual(HinterlandUse.City, h.UseAt(p.at));
            Assert.Greater(shape.Height(p.at), 0f);
        }
        var again = Hinterland.Plan(shape, sites);
        CollectionAssert.AreEqual(h.uses, again.uses);
        CollectionAssert.AreEqual(h.places.Select(p => p.at), again.places.Select(p => p.at));
    }
}
