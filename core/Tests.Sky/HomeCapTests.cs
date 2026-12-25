// The grown home island's cloud cap (C159): over its summit, its base in the cloud forest's band so the top stands in cloud, there most of the time and taken only by a storm; today's island has none.
using NUnit.Framework;
using UnityEngine;

public class HomeCapTests
{
    const int Seed = 1;

    static IslandSeen Grown() => new(new IslandWorld().Home(Seed));

    [Test]
    public void ItStandsOverTheSummitWithItsBaseInTheCloudForest()
    {
        var home = Grown();
        var c = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.6f }, new Vector2(5f, 0f));
        Assert.AreEqual(home.GrownHighestAt, c.over);
        float capBase = ForestCap.HomeBase(home);
        Assert.Greater(capBase, GrownHome.CapBase);
        Assert.Less(capBase, home.GrownHighest);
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

    static ForestCap.Soft Laid(float humidity, Vector2 wind)
    {
        var home = Grown();
        var c = ForestCap.OfHome(home, new WeatherCells.Local { humidity = humidity }, wind);
        return new ForestCap.Soft(c, c.over, ForestCap.HomeBase(home), 0f, 0f, 2f);
    }

    [Test]
    public void ItsSoftCloudLiesOverTheSummitAndStreamsDownwindInItsBox()
    {
        var laid = Laid(0.9f, new Vector2(0f, 8f));
        var summit = Grown().GrownHighestAt;
        Vector3 from = laid.Middle - laid.Size * 0.5f, to = laid.Middle + laid.Size * 0.5f;
        Assert.AreEqual(summit.x, laid.Middle.x, 0.1f);
        Assert.AreEqual(summit.y - laid.way.z, from.z, 0.5f, "it is born on the weather slope");
        Assert.AreEqual(summit.y + laid.at.w, to.z, 0.5f, "and is gone at its stream's end");
        Assert.Less(from.y, Grown().GrownHighest - laid.way.w * 0.5f, "it pours below the summit");
        Assert.Greater(to.y, Grown().GrownHighest + laid.way.w * 0.5f, "and stands over it");
    }

    [Test]
    public void DampWindMakesItsSoftCloudGreater()
    {
        Vector4 dry = Laid(0.1f, Vector2.zero).way, damp = Laid(0.95f, new Vector2(8f, 0f)).way;
        Assert.Greater(damp.z, dry.z);
        Assert.Greater(damp.w, dry.w);
    }

    [Test]
    public void TheGroundUnderItIsReadRoundTheSummit()
    {
        int n = ForestCap.GroundTexels;
        var middle = Grown().GrownHighestAt;
        Assert.Less(((ForestCap.GroundAt(middle, 0, 0) + ForestCap.GroundAt(middle, n - 1, n - 1)) * 0.5f - middle).magnitude, 0.01f);
        Assert.AreEqual(2f * ForestCap.GroundHalf / n, ForestCap.GroundAt(middle, 1, 0).x - ForestCap.GroundAt(middle, 0, 0).x, 0.01f);
    }
}
