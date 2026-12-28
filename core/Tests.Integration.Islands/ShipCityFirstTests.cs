// The city of ships through the island maker's door (#1794, -land-first): world 1's city of hulks is this one on the island handed out for it, the island the game shapes is the one that was asked, it is written and read back whole, made alike on two threads, and what the game reads of it as a CityPlan agrees with where its ships and ways are.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class ShipCityFirstTests
{
    static string Resources(string folder)
    {
        for (var up = new DirectoryInfo(AppContext.BaseDirectory); up != null; up = up.Parent)
            if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", folder))) return Path.Combine(up.FullName, "unity/Assets/Resources", folder);
        throw new DirectoryNotFoundException(folder);
    }

    public static HulkCitiesFirst Cities(bool handed)
    {
        string chosen = File.ReadAllText(Path.Combine(Resources(CityRecipes.Folder), LandFirstCities.Chosen + ".txt"));
        return new HulkCitiesFirst(new LandFirstCities(Array.Empty<(string, string)>(), handed ? chosen : "nearest-home bone"), Directory.GetFiles(Resources(HulkRecipe.Folder), "*.json").Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList());
    }

    static (PlacedIsland placed, CityOrder order) Placed(int world)
    {
        IslandWorld.Use(new IslandWorld());
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var one = all.First(p => sites.ThemeOf(p)?.id == "hulks");
        return (one, sites.OrderOf(one));
    }

    public static (IslandShape shape, IslandSites sites, PlacedIsland placed, CityOrder order) Settled(int world)
    {
        var (placed, order) = Placed(world);
        var shape = IslandMaker.Fitted(placed.recipe, out _);
        return (shape, IslandMaker.Settle(shape, SiteGrant.City, order), placed, order);
    }

    static readonly Lazy<(IslandShape shape, IslandSites sites, PlacedIsland placed, CityOrder order)> one = new(() => Settled(1));

    [SetUp]
    public void HandedIn() => LandFirst.By = Cities(true);

    [TearDown]
    public void TakenBack() => LandFirst.By = null;

    [Test]
    public void WorldOnesCityOfHulksIsTheOneOfShips()
    {
        var plan = one.Value.sites.city;
        Assert.NotNull(plan.ships);
        Assert.AreEqual(one.Value.order.name, plan.name);
        Assert.Greater(plan.Houses, 70);
        Assert.Greater(plan.people, 300);
        Assert.IsTrue(plan.slip.Holds, "a ship gets out of the breaking yard");
        Assert.Greater(plan.slip.wayOut.Count, 2);
        Assert.IsNull(ChoicesKept.LastRefusal);
    }

    [TestCase(1), TestCase(5), TestCase(8), TestCase(26)]
    public void TheIslandTheGameShapesIsTheOneThatWasAsked(int world)
    {
        var (placed, _) = Placed(world);
        Assert.IsFalse(placed.recipe.Grown, "it lives by trade and its island is not grown");
        Assert.AreEqual(placed.recipe.seed, IslandMaker.Fitted(placed.recipe, out _).recipe.seed);
    }

    [Test]
    public void TheIslandHandedOutIsTheOneTheSumsFind()
    {
        LandFirst.By = Cities(false);
        Placed(1);
        string found = FirstIslands.Lines().Single(l => l.StartsWith("hulks/"));
        Assert.That(File.ReadAllLines(Path.Combine(Resources(CityRecipes.Folder), LandFirstCities.Chosen + ".txt")), Does.Contain(found));
    }

    static string S(Vector2 v) => $"{v.x:R},{v.y:R};";

    static string S(Vector3 v) => $"{v.x:R},{v.y:R},{v.z:R};";

    static string S(Quaternion v) => $"{v.x:R},{v.y:R},{v.z:R},{v.w:R};";

    static string Print(CityPlan plan, ShipsMade made)
    {
        var o = new System.Text.StringBuilder();
        foreach (var b in made.bodies) o.Append(b.name).Append(S(b.at)).Append(S(b.turn)).Append(b.parts.Count).Append(string.Concat(b.parts.Select(q => S(q.corner) + q.recipe.type + q.recipe.seed)));
        foreach (var p in plan.plots) o.Append(S(p.at)).Append(p.type.name).Append(p.dwellers).Append(S(p.Door));
        foreach (var s in plan.streets) o.Append(s.name).Append(string.Concat(s.way.points.Select(q => S(q))));
        return IslandsKept.Short(o.ToString());
    }

    [Test]
    public void WrittenAndReadBackItIsTheSameCityAndOnTwoThreadsToo()
    {
        var (shape, sites, _, order) = one.Value;
        string was = Print(sites.city, LandFirst.By.Ships(sites.city));
        Assert.IsTrue(IslandsKept.FromBytes(IslandsKept.Bytes(shape, sites), out var kept));
        Assert.AreEqual(was, Print(kept.sites.city, LandFirst.By.Ships(kept.sites.city)));
        for (int k = 0; k < 400; k++)
        {
            var p = new Vector2(-700f + 73f * (k % 20), -700f + 73f * (k / 20));
            Assert.AreEqual(shape.Height(p), kept.shape.Height(p));
        }
        var twice = new string[2];
        Parallel.For(0, 2, k =>
        {
            var again = IslandMaker.Fitted(shape.recipe.Copied(), out _);
            var its = IslandMaker.Settle(again, SiteGrant.City, order);
            twice[k] = Print(its.city, LandFirst.By.Ships(its.city));
        });
        Assert.AreEqual(was, twice[0]);
        Assert.AreEqual(was, twice[1]);
    }

    [Test]
    public void EveryShipIsAPlotAndABodyAndLiesInWater()
    {
        var (shape, sites, _, _) = one.Value;
        var made = LandFirst.By.Ships(sites.city);
        var ships = made.bodies.Where(b => b.plot != null).ToList();
        CollectionAssert.AreEquivalent(sites.city.plots, ships.Select(b => b.plot));
        foreach (var b in ships)
        {
            Assert.Less((new Vector2(b.at.x, b.at.z) - b.plot.at).magnitude, 0.01f, b.name);
            Assert.Less(shape.Height(b.plot.at), -2f, b.name);
            var fore = b.turn * b.parts[0].turn * Vector3.back;
            Assert.Greater(Vector2.Dot(new Vector2(fore.x, fore.z).normalized, b.plot.front), 0.99f, $"{b.name} is turned as her plot is");
        }
        foreach (var b in made.bodies) Assert.Less(b.parts.Max(q => new Vector2(q.corner.x, q.corner.z).magnitude), 30f, b.name);
        TestContext.Out.WriteLine(string.Join(", ", made.bodies.GroupBy(b => b.kind).Select(g => $"{g.Count()} {g.Key}")) + $"; {made.bodies.Sum(b => b.parts.Count)} parts, {made.lamps.Count} lamps, {made.bollards.Count} bollards, {made.fires.Count} smokes");
    }

    [Test]
    public void EveryDoorOpensOnAStreet()
    {
        var plan = one.Value.sites.city;
        foreach (var p in plan.plots)
        {
            float off = plan.streets.Min(s => s.way.Nearest(p.Door, out _) - s.way.halfWidth);
            Assert.Less(off, p == plan.great ? 8f : 1.2f, $"{p.name}, {p.type.name}");
        }
    }
}
