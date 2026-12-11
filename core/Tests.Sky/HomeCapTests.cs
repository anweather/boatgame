// The grown home island's cloud cap (C159): over its summit, its base in the cloud forest's band so the top stands in cloud, there most of the time and taken only by a storm; today's island has none.
using NUnit.Framework;
using UnityEngine;

public class HomeCapTests
{
    const int Seed = 1;

    static IslandPlan Grown() => new IslandWorld(new IslandOptions(homeGrown: true)).Home(Seed);

    [Test]
    public void ItStandsOverTheSummitWithItsBaseInTheCloudForest()
    {
        var home = Grown();
        var c = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.6f }, new Vector2(5f, 0f));
        Assert.AreEqual(home.Grown.HighestAt, c.over);
        float capBase = ForestCap.HomeBase(home.Grown);
        Assert.Greater(capBase, GrownHome.CapBase);
        Assert.Less(capBase, home.Grown.Highest);
    }

    [Test]
    public void OnADryCalmDayItIsStillThereAndAStormTakesIt()
    {
        var home = Grown();
        var dry = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.1f }, Vector2.zero);
        Assert.GreaterOrEqual(dry.amount, ForestCap.HomeLeast);
        Assert.GreaterOrEqual(dry.amount, ForestCap.Seen, "seen");
        var storm = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.1f, storm = 1f }, Vector2.zero);
        Assert.Less(storm.amount, 0.01f);
    }

    [Test]
    public void DampAirMakesItFullerThanItsLeast()
    {
        var home = Grown();
        var damp = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.95f }, new Vector2(8f, 0f));
        Assert.Greater(damp.amount, ForestCap.HomeLeast);
    }

    [Test]
    public void ItsHeapsCloseAtTheirPolesWithAFlatBase()
    {
        for (int i = 0; i <= 32; i++)
        {
            float a = 2f * Mathf.PI * i / 32f;
            Assert.Less((ForestCap.HeapPoint(a, Mathf.PI * 0.5f, true) - Vector3.up).magnitude, 1e-4f, "the top closes to a point");
            Assert.AreEqual(-ForestCap.FlatBase, ForestCap.HeapPoint(a, -Mathf.PI * 0.5f, true).y, 1e-4f, "the base is flat");
            Assert.AreEqual(-ForestCap.FlatBase, ForestCap.HeapPoint(a, -Mathf.PI * 0.5f + 0.2f, true).y, 1e-4f, "the base is flat near its middle");
        }
        float spread = 0f;
        for (int i = 0; i < 32; i++)
            spread = Mathf.Max(spread, (ForestCap.HeapPoint(2f * Mathf.PI * i / 32f, -Mathf.PI * 0.5f, false) - ForestCap.HeapPoint(0f, -Mathf.PI * 0.5f, false)).magnitude);
        Assert.Greater(spread, 0.1f, "the forest's heaps, as they were, spike at the pole");
    }
}
