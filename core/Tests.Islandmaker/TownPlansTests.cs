// A town laid after its great city by the fading rule (C32): it takes what the city's traits hand it and its own island's best theme for the rest, a theme that stands apart or floats is never its own, a girth or hulk plan or house is never taken, it has no yard and builds no ships, its buildings the inn and at most two shops and two works none smoky, and its houses its seed's size at full ground, fewer on less, never under six.
using System.Linq;
using NUnit.Framework;

public class TownPlansTests
{
    static CityTheme Theme(string id) => CityThemes.All.Single(t => t.id == id);

    static readonly Landform[] Forms = (Landform[])System.Enum.GetValues(typeof(Landform));

    [Test]
    public void ATownsOwnThemeNeverStandsApartOrFloats()
    {
        foreach (var biome in Biomes.All)
            foreach (var form in Forms)
            {
                var own = TownPlans.Own(biome, form);
                Assert.IsNotNull(own, $"{biome.id} {form}");
                Assert.IsNull(own.ownBiome, $"{biome.id} {form}: {own.id}");
                Assert.IsFalse(own.afloat, $"{biome.id} {form}: {own.id}");
            }
    }

    [Test]
    public void AGirthOrHulkPlanOrHouseIsNeverTaken()
    {
        var biome = Biomes.All.Single(b => b.id == "downs");
        var own = TownPlans.Own(biome, Landform.Rolling);
        foreach (var id in new[] { "giant", "hulks" })
        {
            var city = Theme(id);
            var traits = new CityTraits { plan = city, house = city, roof = city, colour = city, mark = city };
            Assert.AreSame(own, TownPlans.PlanOf(traits, own), id);
            Assert.AreSame(own, TownPlans.HouseOf(traits, own), id);
            var town = TownPlans.ThemeOf(city, traits, biome, Landform.Rolling);
            Assert.AreEqual(own.layout, town.layout, id);
            Assert.AreEqual(own.house, town.house, id);
            Assert.AreEqual(city.roof, town.roof, id);
            Assert.AreEqual(city.colour, town.colour, id);
            Assert.AreEqual(city.mark, town.mark, id);
        }
    }

    [Test]
    public void NearItsCityATownTakesTheCitysPlanHouseRoofColourAndMark()
    {
        var biome = Biomes.All.Single(b => b.id == "pines");
        foreach (var city in CityThemes.All.Where(t => t.layout != CityLayout.Girths && t.layout != CityLayout.Hulks))
        {
            var traits = new CityTraits { plan = city, house = city, roof = city, colour = city, mark = city };
            var town = TownPlans.ThemeOf(city, traits, biome, Landform.Ridge);
            Assert.AreEqual(city.layout, town.layout, city.id);
            Assert.AreEqual(city.plan, town.plan, city.id);
            Assert.AreEqual(city.house, town.house, city.id);
            Assert.AreEqual(city.roof, town.roof, city.id);
            Assert.AreEqual(city.colour, town.colour, city.id);
            Assert.AreEqual(city.mark, town.mark, city.id);
        }
    }

    [Test]
    public void WithNothingHandedOnATownIsItsOwnIslandsTheme()
    {
        foreach (var biome in Biomes.All)
        {
            var own = TownPlans.Own(biome, Landform.Dome);
            var town = TownPlans.ThemeOf(Theme("chalk"), new CityTraits(), biome, Landform.Dome);
            Assert.AreEqual(own.layout, town.layout, biome.id);
            Assert.AreEqual(own.house, town.house, biome.id);
            Assert.AreEqual(own.roof, town.roof, biome.id);
            Assert.AreEqual(own.colour, town.colour, biome.id);
            Assert.AreEqual(own.mark, town.mark, biome.id);
        }
    }

    [Test]
    public void ATownHasNoYardAndBuildsNoShips()
    {
        var biome = Biomes.All.Single(b => b.id == "palms");
        foreach (var city in CityThemes.All)
        {
            var traits = new CityTraits { plan = city, house = city, roof = city, colour = city, mark = city };
            var town = TownPlans.ThemeOf(city, traits, biome, Landform.Shelf);
            Assert.IsFalse(town.shipyard, city.id);
            Assert.IsFalse(town.buildsShips, city.id);
            Assert.IsFalse(town.buildings.Any(b => b.role == BuildingRole.Shipyard), city.id);
            StringAssert.Contains(city.name, town.yardInstead, city.id);
        }
    }

    [Test]
    public void ATownsBuildingsAreItsInnAtMostTwoShopsAndTwoWorksNoneSmoky()
    {
        Assert.AreEqual(2, TownPlans.MostShops);
        Assert.AreEqual(2, TownPlans.MostWorks);
        var biome = Biomes.All.Single(b => b.id == "downs");
        foreach (var city in CityThemes.All)
        {
            var traits = new CityTraits { plan = city, house = city, roof = city, colour = city, mark = city };
            var town = TownPlans.ThemeOf(city, traits, biome, Landform.Rolling);
            Assert.IsFalse(town.buildings.Any(b => b == null), city.id);
            Assert.LessOrEqual(town.buildings.Count(b => b.role == BuildingRole.Shop && b.name != "inn"), TownPlans.MostShops, city.id);
            Assert.LessOrEqual(town.buildings.Count(b => b.role == BuildingRole.Works), TownPlans.MostWorks, city.id);
            Assert.IsFalse(town.buildings.Any(b => b.role == BuildingRole.Works && b.smoky), city.id);
            Assert.IsTrue(town.buildings.Any(b => b.role == BuildingRole.House), city.id);
            var plan = TownPlans.PlanOf(traits, TownPlans.Own(biome, Landform.Rolling));
            if (plan.All(BuildingRole.Shop).Any(b => b.name == "inn")) Assert.IsTrue(town.buildings.Any(b => b.name == "inn"), $"{city.id}: its plan's inn");
        }
    }

    [Test]
    public void ATownsHousesAreItsSeedsSizeOnFullGroundFewerOnLessNeverUnderSix()
    {
        Assert.AreEqual(6, TownPlans.HousesLeast);
        for (int seed = 1; seed <= 40; seed++)
        {
            int full = TownPlans.HousesOf(seed, TownPlans.FullAt);
            Assert.That(full, Is.InRange(TownPlans.SizeFrom / CityPlans.SizeAHouse, TownPlans.SizeTo / CityPlans.SizeAHouse), $"seed {seed}");
            Assert.AreEqual(full, TownPlans.HousesOf(seed, 1f), $"seed {seed}: more than full ground lays no more");
            int last = TownPlans.HousesLeast;
            for (float share = 0f; share <= TownPlans.FullAt + 1e-4f; share += 0.05f)
            {
                int n = TownPlans.HousesOf(seed, share);
                Assert.GreaterOrEqual(n, TownPlans.HousesLeast, $"seed {seed} at {share}");
                Assert.GreaterOrEqual(n, last, $"seed {seed} at {share}");
                last = n;
            }
            Assert.AreEqual(TownPlans.HousesLeast, TownPlans.HousesOf(seed, 0f), $"seed {seed}");
        }
    }
}
