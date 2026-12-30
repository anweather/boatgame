using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using NUnit.Framework;

// A great city made land first in the game's world (#1794): the ground kept with the island is the planner's own, the same sums give the same city on any thread, the island is written and read back as it was, the city nearest home has a slip, and with the switch off nobody is handed in.
[TestFixture, NonParallelizable]
public sealed class LandFirstTests
{
    public static readonly string[] Kinds = { "chalk", "cone", "stilt", "salt", "bone", "cliff", "caps" };

    static string Folder()
    {
        for (var up = new DirectoryInfo(AppContext.BaseDirectory); up != null; up = up.Parent)
            if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder))) return Path.Combine(up.FullName, "unity/Assets/Resources", CityRecipes.Folder);
        throw new DirectoryNotFoundException(CityRecipes.Folder);
    }

    static LandFirstCities Cities(bool handed)
    {
        string chosen = Path.Combine(Folder(), LandFirstCities.Chosen + ".txt");
        return new LandFirstCities(Kinds.Select(k => (k + ".json", File.ReadAllText(Path.Combine(Folder(), k + ".json")))), handed ? File.ReadAllText(chosen) : File.ReadLines(chosen).First(), CityRecipes.TownsKept());
    }

    static CityOrder OrderOf(string kind) => new() { theme = CityRecipes.ThemeOf(CityRecipes.Kept(kind)), name = "Tonos", key = 536674352, weatherFrom = new Vector2(0.6f, 0.8f) };

    static (IslandShape shape, IslandSites sites) Settled(string kind)
    {
        var order = OrderOf(kind);
        for (int turn = 0; turn < FirstIslands.Turns; turn++)
        {
            var shape = new IslandShape(LandFirst.By.Island(order.theme, WorldSites.GameSeed, order.key, turn));
            var sites = IslandMaker.Settle(shape, SiteGrant.City, order);
            if (shape.worn != null) return (shape, sites);
        }
        throw new AssertionException($"no island of the list takes the {kind} city");
    }

    [SetUp]
    public void HandedIn() => LandFirst.By = Cities(false);

    [TearDown]
    public void TakenBack() => LandFirst.By = null;

    [TestCaseSource(nameof(Kinds))]
    public void TheGroundKeptIsThePlannersOwnToTheBit(string kind)
    {
        var recipe = CityRecipes.Kept(kind);
        var city = new FreshCity(new IslandShape(FreshIsland.Shape(recipe.land, recipe.seed).recipe), Vector2.up, recipe.seed, recipe);
        var given = new IslandShape(FreshIsland.Shape(recipe.land, recipe.seed).recipe);
        city.life.Give(given);
        var kept = LandFirstCities.GroundOf(city);
        int asked = 0, wet = 0;
        for (float x = -900f; x <= 900f; x += 7.3f)
            for (float y = -900f; y <= 900f; y += 7.3f)
            {
                var p = new Vector2(x, y);
                if (!kept.Holds(p)) continue;
                asked++;
                Assert.That(kept.Height(p), Is.EqualTo(city.life.Ground(p)));
                Assert.That(kept.Wet(p), Is.EqualTo(given.givenWet(p)));
                if (kept.Wet(p)) wet++;
            }
        Assert.That(asked > 10000, $"{asked} places asked");
        if (kind == "chalk") Assert.That(wet > 0, "a stream runs by the chalk city");
    }

    [TestCaseSource(nameof(Kinds))]
    public void TheSameSumsOnTwoThreadsGiveTheSameCity(string kind)
    {
        var two = new string[2];
        Parallel.For(0, 2, k =>
        {
            var (shape, sites) = Settled(kind);
            two[k] = IslandsKept.Short(IslandsKept.Bytes("two", shape, sites));
        });
        Assert.That(two[1], Is.EqualTo(two[0]));
    }

    [TestCaseSource(nameof(Kinds))]
    public void AnIslandIsWrittenAndReadBackToTheBit(string kind)
    {
        var (shape, sites) = Settled(kind);
        Assert.That(shape.worn, Is.Not.Null);
        var bytes = IslandsKept.Bytes("kept", shape, sites);
        Assert.That(IslandsKept.FromBytes("kept", bytes, out var back), IslandsKept.LastRefusal);
        Assert.That(IslandsKept.Short(IslandsKept.Bytes("kept", back.shape, back.sites)), Is.EqualTo(IslandsKept.Short(bytes)));
        CityPlan was = sites.city, now = back.sites.city;
        Assert.That((now.pans.Count, now.bones.Count, now.planted.Count, now.hall), Is.EqualTo((was.pans.Count, was.bones.Count, was.planted.Count, was.hall)));
        Assert.That(now.marketForm?.shape, Is.EqualTo(was.marketForm?.shape));
        Assert.That((now.uncut, now.above?.caps.Count, now.above?.spans.Count, now.above?.rooms.Count, now.above?.queenHead), Is.EqualTo((was.uncut, was.above?.caps.Count, was.above?.spans.Count, was.above?.rooms.Count, was.above?.queenHead)));
        Assert.That(now.OffTheMarket(was.quay), Is.EqualTo(was.OffTheMarket(was.quay)));
        for (float x = -600f; x <= 600f; x += 23f)
            for (float y = -600f; y <= 600f; y += 23f)
                Assert.That(back.shape.Height(new Vector2(x, y)), Is.EqualTo(shape.Height(new Vector2(x, y))));
    }

    [TestCaseSource(nameof(Kinds))]
    public void ARecipesOwnIslandTakesItsCityUnderTheGamesWind(string kind)
    {
        var order = OrderOf(kind);
        order.weatherFrom = WorldSites.WeatherFrom(WorldSites.GameSeed);
        Assert.That(LandFirst.By.Lay(new IslandShape(LandFirst.By.Island(order.theme, WorldSites.GameSeed, order.key, 0)), order), Is.Not.Null);
    }

    [Test]
    public void ACityWhoseBanksReachTheEndOfTheLevelledGroundIsLaid()
    {
        var recipe = CityRecipes.Kept("chalk");
        Assert.DoesNotThrow(() => new FreshCity(FreshIsland.Shape(recipe.land, 11), Vector2.up, 11, recipe));
    }

    [TestCaseSource(nameof(Kinds))]
    public void TheShipCanBeOrderedAndComesOut(string kind)
    {
        var (shape, sites) = Settled(kind);
        var city = sites.city;
        Assert.That(city.shipyard, Is.Not.Null);
        Assert.That(city.slip.Holds, "the slip is deep enough and a way leads out");
        Assert.That(city.shipyard.street, Is.Not.Null);
        Assert.That(city.streets, Does.Contain(city.shipyard.street));
        Assert.That((city.shipyard.at - city.quay).magnitude < FittedOut.YardWithin);
        Assert.That(city.slip.depth >= ShipAccess.Draft - 1e-3f);
        Assert.That(city.signs, Is.Not.Empty);
        if (!city.boarded) Assert.That(city.open, Is.Not.Empty);
        Assert.That(LandFirstCities.DryPier(p => shape.worn.land[p], city), Is.LessThanOrEqualTo(LandFirstCities.DryMost), "the pier stands in the sea");
        Assert.That(city.reach > 0f, $"the sea reaches {city.reach}");
        Assert.That(city.places.places > 0);
    }

    [Test]
    public void TheIslandsHandedOutWithTheGameAreThoseTheSumsFind()
    {
        string At(bool handed)
        {
            LandFirst.By = Cities(handed);
            IslandWorld.Use(new IslandWorld());
            var placed = IslandLayout.All(WorldSites.GameSeed, IslandWorld.Current.HandMade(WorldSites.GameSeed));
            WorldSites.Make(WorldSites.GameSeed, placed);
            return string.Join("\n", FirstIslands.Lines());
        }
        var handed = File.ReadAllLines(Path.Combine(Folder(), LandFirstCities.Chosen + ".txt"));
        foreach (string found in At(false).Split('\n')) Assert.That(handed, Does.Contain(found));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void NoCityIsPlannedToChooseAnIslandHandedOut(bool dirtStays)
    {
        var kept = new HashSet<string>(File.ReadAllLines(Path.Combine(Folder(), LandFirstCities.Chosen + ".txt")).Select(l => l.Split(' ')[0]));
        var counted = new Counted(new LandFirstCities(Kinds.Select(k => (k + ".json", File.ReadAllText(Path.Combine(Folder(), k + ".json")))), File.ReadAllText(Path.Combine(Folder(), LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept(), dirtStays));
        LandFirst.By = counted;
        foreach (int world in new[] { 1, 12, 26 })
        {
            IslandWorld.Use(new IslandWorld());
            WorldSites.Make(world, IslandLayout.All(world, IslandWorld.Current.HandMade(world)));
        }
        Assert.That(counted.laid, Is.Zero, $"{kept.Count} choices handed out; after a change of the land: dotnet run --project core/Experiments/E1794 -c Release -- choices 1 12 26");
    }

    sealed class Counted : ILandFirst
    {
        readonly ILandFirst by;
        public int laid;

        public Counted(ILandFirst by) => this.by = by;

        public string Shipped => by.Shipped;

        public string WordsOf(CityTheme theme) => by.WordsOf(theme);

        public string PrintOf(CityTheme theme) => by.PrintOf(theme);

        public IslandRecipe Island(CityTheme theme, int worldSeed, int key, int turn) => by.Island(theme, worldSeed, key, turn);

        public LaidFirst Lay(IslandShape shape, CityOrder order)
        {
            System.Threading.Interlocked.Increment(ref laid);
            return by.Lay(shape, order);
        }

        public ShipsMade Ships(CityPlan plan) => by.Ships(plan);
    }

    [Test]
    public void TheCityNearestHomeIsChalkAndTheOthersKeepTodaysPlanner()
    {
        LandFirst.By = Cities(true);
        IslandWorld.Use(new IslandWorld());
        var placed = IslandLayout.All(WorldSites.GameSeed, IslandWorld.Current.HandMade(WorldSites.GameSeed));
        var sites = WorldSites.Make(WorldSites.GameSeed, placed);
        var nearest = placed.Where(p => sites.cityKeys.Contains(p.key)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).First();
        Assert.That(sites.ThemeOf(nearest.key).id, Is.EqualTo("chalk"));
        Assert.That(sites.cityKeys.Any(k => !LandFirst.Takes(sites.ThemeOf(k))));
        Assert.That(ChoicesKept.LastRefusal, Is.Null);
    }

    [Test]
    public void AChangedRecipeIsAnotherKeptIsland()
    {
        var order = OrderOf("chalk");
        var recipe = LandFirst.By.Island(order.theme, WorldSites.GameSeed, order.key, 0);
        string first = IslandsKept.KeyOf(1, 2, recipe, SiteGrant.City, order);
        string text = File.ReadAllText(Path.Combine(Folder(), "chalk.json"));
        LandFirst.By = new LandFirstCities(new[] { ("chalk.json", text + "\n") });
        string changed = IslandsKept.KeyOf(1, 2, recipe, SiteGrant.City, order);
        LandFirst.By = null;
        string off = IslandsKept.KeyOf(1, 2, recipe, SiteGrant.City, order);
        Assert.That(new HashSet<string> { first, changed, off }.Count, Is.EqualTo(3));
    }
}
