// The great cities' themes, regions and names (C30): five cities and five different themes on every seed, the giant city always the giant's, the city of hulks wherever the ground of a city but the nearest fits it, the city nearest home always a kind that builds ships (#1657), every island in exactly one region with a share between 0 and 1, the same seed the same table, names by the loop prototype's own rule and no two alike in a world, and every city's materials its own biome's.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityThemesTests
{
    static readonly Dictionary<int, (List<PlacedIsland> placed, WorldSites ws)> worlds = new();

    public static (List<PlacedIsland> placed, WorldSites ws) World1(int seed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(seed, out var w)) return w;
            var avoid = IslandWorld.Current.HandMade(seed);
            var placed = IslandLayout.All(seed, avoid);
            w = (placed, WorldSites.Make(seed, placed));
            worlds[seed] = w;
            return w;
        }
    }

    static int NearestHome(List<PlacedIsland> placed, WorldSites ws) => placed.Where(p => ws.cityKeys.Contains(p.key)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).First().key;

    [Test]
    public void TheCityNearestHomeBuildsShipsOnSeedsOneToTwoHundred()
    {
        var kinds = new CityTheme[201];
        System.Threading.Tasks.Parallel.For(1, 201, seed =>
        {
            var placed = IslandLayout.All(seed, new IslandWorld(IslandWorld.Current.Options).HandMade(seed));
            var ws = WorldSites.Make(seed, placed);
            kinds[seed] = ws.ThemeOf(NearestHome(placed, ws));
        });
        for (int seed = 1; seed <= 200; seed++) Assert.IsTrue(kinds[seed].buildsShips, $"seed {seed}: the crew's ship cannot be ordered at {kinds[seed].name}");
        TestContext.Out?.WriteLine(string.Join(", ", kinds.Skip(1).GroupBy(t => t.id).Select(g => $"{g.Key} {g.Count()}")));
    }

    [TestCase(168)]
    [TestCase(7)]
    public void AKindWithNoYardGoesToAFartherCityWhereItFits(int seed)
    {
        var (placed, ws) = World1(seed);
        Assert.IsTrue(ws.cityKeys.Any(k => !ws.ThemeOf(k).buildsShips), "the world keeps its grid or its hulks");
        Assert.IsTrue(ws.ThemeOf(NearestHome(placed, ws)).buildsShips);
    }

    [Test]
    public void FiveCitiesFiveThemesOnSeedsOneToTwenty()
    {
        int both = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var (placed, ws) = World1(seed);
            Assert.AreEqual(WorldSites.Cities, ws.cityKeys.Count, $"seed {seed}");
            var themes = ws.cityKeys.Select(k => ws.ThemeOf(k)).ToList();
            Assert.IsTrue(themes.All(t => t != null), $"seed {seed}");
            Assert.AreEqual(5, themes.Select(t => t.id).Distinct().Count(), $"seed {seed}: " + string.Join(", ", themes.Select(t => t.id)));
            if (ws.giantKey >= 0) Assert.AreEqual("giant", ws.ThemeOf(ws.giantKey).id, $"seed {seed}");
            foreach (var k in ws.cityKeys)
                if (k != ws.giantKey) Assert.AreNotEqual("giant", ws.ThemeOf(k).id, $"seed {seed}");
            bool fits = ws.cityKeys.Any(k => k != ws.giantKey && k != NearestHome(placed, ws) && CityThemes.Find("hulks").Fit(placed.First(p => p.key == k).recipe) >= CityThemes.HulksFitLeast);
            bool hulks = themes.Any(t => t.id == "hulks");
            if (fits) Assert.IsTrue(hulks, $"seed {seed}: ground fits the hulks but no city is theirs");
            if (hulks && ws.giantKey >= 0) both++;
        }
        TestContext.Out?.WriteLine($"seeds of 1 to 20 with both the giant's city and the hulks': {both}");
    }

    [Test]
    public void EveryIslandBelongsToExactlyOneRegionAndTheSameSeedGivesTheSameTable()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var (placed, ws) = World1(seed);
            var a = CityRegions.Make(ws, placed);
            Assert.AreEqual(placed.Count, a.all.Count, $"seed {seed}");
            Assert.AreEqual(placed.Count, a.byKey.Count, $"seed {seed}: an island in two regions");
            foreach (var r in a.all)
            {
                Assert.That(r.city, Is.InRange(0, WorldSites.Cities - 1));
                Assert.That(r.share, Is.InRange(0f, 1f));
            }
            for (int c = 0; c < ws.cityKeys.Count; c++) Assert.AreEqual(c, a.byKey[ws.cityKeys[c]].city, "a city is its own region");
            var b = CityRegions.Make(ws, placed);
            Assert.AreEqual(string.Join(";", a.all.Select(r => $"{r.key}:{r.city}:{r.share:0.000}:{r.traits.Line()}")), string.Join(";", b.all.Select(r => $"{r.key}:{r.city}:{r.share:0.000}:{r.traits.Line()}")));
        }
    }

    [Test]
    public void AnArchipelagoBelongsWholeToOneCity()
    {
        var (placed, ws) = World1(1);
        var r = CityRegions.Make(ws, placed);
        foreach (var group in placed.Where(p => p.sea == Seascape.Archipelago && !ws.cityKeys.Contains(p.key)).GroupBy(p => (p.i, p.j)))
            Assert.AreEqual(1, group.Select(p => r.byKey[p.key].city).Distinct().Count(), $"{group.Key}");
    }

    [Test]
    public void TownsTakeAfterTheirCityByTheFadingRule()
    {
        var (placed, ws) = World1(1);
        var regions = CityRegions.Make(ws, placed);
        foreach (var r in regions.all)
        {
            var t = r.traits;
            Assert.IsNotNull(t.colour);
            Assert.IsNotNull(t.mark);
            if (r.edge)
            {
                Assert.AreEqual(regions.cityThemes[r.city], t.plan);
                Assert.AreEqual(regions.cityThemes[r.other], t.roof);
                continue;
            }
            Assert.AreEqual(r.share < CityRegions.PlanBelow, t.plan != null);
            Assert.AreEqual(r.share < CityRegions.HouseBelow, t.house != null);
            Assert.AreEqual(r.share < CityRegions.RoofBelow, t.roof != null);
        }
    }

    [Test]
    public void NamesFollowTheLoopPrototypesRuleAndNoTwoAreAlikeInAWorld()
    {
        Assert.AreEqual(0.5004842067137361, Seeded.Loop(0, 1, 77), 1e-12);
        Assert.AreEqual(0.6057584674563259, Seeded.Loop(1, 3, 77), 1e-12);
        var expected = new Dictionary<int, string> { { 0, "Porur" }, { 1, "Posel" }, { 12345, "Pes" }, { -7, "Far" }, { 33558528, "Nino" }, { 268468227, "Pegok" } };
        foreach (var kv in expected) Assert.AreEqual(kv.Value, CityNames.For(kv.Key));
        for (int seed = 1; seed <= 3; seed++)
        {
            var (placed, ws) = World1(seed);
            var names = placed.Select(p => ws.NameOf(p.key)).ToList();
            Assert.AreEqual(names.Count, names.Distinct().Count(), $"seed {seed}");
            var again = WorldSites.Make(seed, placed);
            Assert.AreEqual(names, placed.Select(p => again.NameOf(p.key)).ToList());
        }
    }

    [Test]
    public void TheCitiesWindIsTheWeathersOwnSide()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var a = WorldSites.WeatherFrom(seed);
            var b = GroundLayers.WeatherFrom(seed);
            Assert.AreEqual(b.x, a.x, 1e-6f);
            Assert.AreEqual(b.y, a.y, 1e-6f);
        }
    }

    [Test]
    public void EveryCitysMaterialsAreItsOwnBiomes()
    {
        foreach (var theme in CityThemes.All)
            foreach (var biome in Biomes.All)
            {
                var m = CityMaterials.For(theme, biome);
                var nature = Natures.Of(biome.id);
                var own = new HashSet<string>(nature.plants.Select(p => p.name).Concat(nature.stones.Select(s => s.name)).Concat(nature.made.Keys).Concat(biome.goods).Concat(biome.growth).Concat(biome.wrecks).Concat(biome.fields.Select(f => f.name)));
                foreach (var name in m.Names())
                    Assert.IsTrue(own.Contains(name) || theme.afloat && CityMaterials.KitLooks.Contains(name), $"{theme.id} on {biome.id}: {name}");
            }
    }
}
