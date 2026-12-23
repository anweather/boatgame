// The places home's asks and the chart's deeds name, on the island maker's world (#228), where several islands share a square: no two islands within 40 km of home share a number, home is still place 1, an island's number is the same whichever way it is asked for, every number is above none, and an island not yet made (the outline play is given) has the number it keeps once made.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class MadePlacesTests
{
    [SetUp]
    public void Made() => MadeIslands.Use(true);

    [TearDown]
    public void Squares() => MadeIslands.Stop();

    [Test]
    public void NoTwoIslandsShareANumber([NUnit.Framework.Range(1, 5)] int seed)
    {
        var near = new List<IslandPlan>();
        IslandPlan.NearInWorld(seed, World.HomeCentre, 40000f, near);
        var deeds = new ChartDeeds(new Chart(seed));
        var keys = near.Select(p => Chart.KeyOf(p.centre)).Distinct().ToList();
        var places = keys.ToDictionary(k => k, deeds.PlaceOf);
        TestContext.Out?.WriteLine($"seed {seed}: {keys.Count} islands, {places.Values.Count(p => p > 8192 * 8192)} not the first in their square");
        CollectionAssert.AllItemsAreUnique(places.Values);
        Assert.IsTrue(places.Values.All(p => p > 0));
        if (seed == 1) Assert.Greater(places.Values.Count(p => p > 8192 * 8192), 0, "some squares hold more than one");
        Assert.AreEqual(HomeSea.Home, places[Chart.KeyOf(IslandPlan.Home(seed).centre)]);
        foreach (var p in HomePlaces.Of(seed, null, 13f)) Assert.AreEqual(p.key, deeds.PlaceOf(p.island));
    }

    [Test]
    public void AnIslandKeepsItsNumberOnceMade()
    {
        var outlined = HomePlaces.Of(1, null).Select(p => (p.key, p.island)).ToList();
        MadeIslands.Use();
        CollectionAssert.AreEqual(outlined, HomePlaces.Of(1, null).Select(p => (p.key, p.island)));
    }
}
