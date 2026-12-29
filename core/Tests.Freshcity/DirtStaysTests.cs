using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the water carries off (#1819, -dirt-stays) on the two islands it was made on, the chalk city's and the jungle's: with the switch off the worn land is today's sum to the bit and holds nothing more, and with it on the budget closes for each size.
[TestFixture, NonParallelizable]
public sealed class DirtStaysTests
{
    const int Jungle = 537591808;

    static FreshLand Chalk(bool on)
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = on;
        return new FreshLand(FreshIsland.Shape(recipe.land, recipe.seed), new Vector2(0.6f, 0.8f), recipe);
    }

    [Test]
    public void OffTheLandIsTodaysToTheBit()
    {
        var land = Chalk(false);
        Assert.That(land.dirt, Is.Null);
        Assert.That(land.ages.lying, Is.Null);
        var laid = new StreamBeds(new LongAges(land.ages.asked), land.recipe.land.leastStream).Whole();
        for (int c = 0; c < laid.Length; c++) Assert.That(land.worn.v[c], Is.EqualTo(land.hills.v[c] < -FreshLand.SeaBed ? land.hills.v[c] : laid[c] / (float)WaterCuts.One));
    }

    [Test]
    public void TheSwitchMakesOtherKeptIslands()
    {
        var recipes = new[] { ("chalk.json", CityRecipes.TextOfCity("chalk")) };
        var theme = CityRecipes.ThemeOf(CityRecipes.Kept("chalk"));
        string off = new LandFirstCities(recipes).PrintOf(theme), on = new LandFirstCities(recipes, dirtStays: true).PrintOf(theme);
        Assert.That(on, Is.EqualTo(off + DirtStays.Flag));
    }

    [Test]
    public void TheChalkCitysIslandClosesItsBudget()
    {
        var land = Chalk(true);
        DirtBudget.Closes(land.dirt);
        for (int c = 0; c < land.worn.v.Length; c++) Assert.That(land.worn.v[c], Is.EqualTo(land.dirt.ground[c] / (float)WaterCuts.One));
    }

    [Test]
    public void TheJungleIslandClosesItsBudget()
    {
        var shape = IslandMaker.Fitted(IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(p => p.key == Jungle).recipe, out _);
        int wide = Mathf.CeilToInt(2f * (shape.recipe.OwnLandReach + 40f) / 4f / 8f) * 8 + 1;
        var a = new AgesAsked { seed = shape.recipe.seed, wide = wide, cell = 1024, dirtStays = true, ground = new int[wide * wide], holds = new int[wide * wide] };
        for (int c = 0; c < a.ground.Length; c++)
        {
            var p = new Vector2((c % wide - wide / 2) * 4f, (c / wide - wide / 2) * 4f);
            float inland = shape.Inland(p, out _);
            a.ground[c] = Mathf.RoundToInt(shape.Natural(p) * 100f) * 655;
            a.holds[c] = inland <= 0f ? 0 : Mathf.RoundToInt(IslandShape.Edge(12f, 34f, inland) * 256f);
        }
        a.RainFrom(87, 50);
        DirtBudget.Closes(new DirtLaid(new StreamBeds(new LongAges(a), 12000.0)));
    }

    [Test]
    public void NoLandingIsLostAndAShipGetsOutOfTheCitysYard()
    {
        int Landings(bool on, out int anchorages)
        {
            var land = Chalk(on);
            land.shape.given = p => land.worn[p];
            var found = IslandCheck.Landings(land.shape);
            anchorages = ShipAccess.All(land.shape, found).Count;
            return found.Count;
        }
        int was = Landings(false, out int lay), now = Landings(true, out int lie);
        TestContext.Out?.WriteLine($"landings {was} and {now}, places a ship can lie {lay} and {lie}");
        Assert.That(now, Is.GreaterThanOrEqualTo(was));
        Assert.That(lie, Is.GreaterThanOrEqualTo(lay));
        var recipe = CityRecipes.Kept("chalk");
        LandFirst.By = new LandFirstCities(new[] { ("chalk.json", CityRecipes.TextOfCity("chalk")) }, dirtStays: true);
        try
        {
            var order = new CityOrder { theme = CityRecipes.ThemeOf(recipe), name = "Tonos", key = 536674352, weatherFrom = WorldSites.WeatherFrom(WorldSites.GameSeed) };
            var shape = new IslandShape(LandFirst.By.Island(order.theme, WorldSites.GameSeed, order.key, 0));
            var sites = IslandMaker.Settle(shape, SiteGrant.City, order);
            Assert.That(shape.worn, Is.Not.Null, "the island takes the city");
            Assert.That(sites.city.slip.Holds, "a ship gets out");
            Assert.That(shape.Left.stones, Is.Not.Empty);
            var bytes = IslandsKept.Bytes("kept", shape, sites);
            Assert.That(IslandsKept.FromBytes("kept", bytes, out var back), IslandsKept.LastRefusal);
            Assert.That(back.shape.Left.stones, Is.EqualTo(shape.Left.stones));
            Assert.That(back.shape.Left.mud, Is.EqualTo(shape.Left.mud));
        }
        finally { LandFirst.By = null; }
    }

    [TestCase(2)]
    [TestCase(10)]
    public void TheHarbourIsNotOnABarCutOffFromTheIsland(int seed)
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = true;
        var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), new Vector2(0.6f, 0.8f), seed, recipe);
        Assert.That(city.level.ways.Sum(w => w.Length), Is.GreaterThan(500f), "streets, m");
    }
}
