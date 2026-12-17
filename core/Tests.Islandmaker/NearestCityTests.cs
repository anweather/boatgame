// The nearest great city to home (K17, K29, C67) as the home lane is handed it: on the game's own seed it is the bone city, within the canoe's reach of home, and no other city of the world lies nearer; from anywhere the city found is the nearest of the world's five.
using NUnit.Framework;
using UnityEngine;

public class NearestCityTests
{
    [Test]
    public void OnTheGamesSeedTheNearestCityIsTheBoneCityWithinTheCanoesReach()
    {
        int seed = WorldSites.GameSeed;
        var home = World.HomeCentre;
        Assert.IsTrue(new NearestCity().Find(seed, home, out var city));
        Assert.LessOrEqual(World.Distance(city, home), WorldSites.HomeCityWithinKm * 1000f);
        var sites = WorldSites.Make(seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)));
        int found = -1;
        foreach (var key in sites.cityKeys)
        {
            Assert.GreaterOrEqual(World.Distance(sites.CentreOf(key), home), World.Distance(city, home) - 1e-3f);
            if (sites.CentreOf(key) == city) found = key;
        }
        Assert.AreNotEqual(-1, found);
        Assert.AreEqual(WorldSites.GameSeedsNearestCity, sites.ThemeOf(found).id);
    }

    [Test]
    public void FromAnywhereTheCityFoundIsTheNearestOfTheWorlds()
    {
        int seed = WorldSites.GameSeed;
        var sites = WorldSites.Make(seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)));
        Assert.AreEqual(5, sites.cityKeys.Count);
        foreach (var key in sites.cityKeys)
        {
            var near = sites.CentreOf(key) + new Vector2(800f, -600f);
            Assert.IsTrue(new NearestCity().Find(seed, near, out var city));
            Assert.AreEqual(sites.CentreOf(key), city, $"beside city {key}");
        }
    }
}
