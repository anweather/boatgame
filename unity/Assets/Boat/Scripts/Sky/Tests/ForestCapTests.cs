using NUnit.Framework;
using UnityEngine;

// The forest island's cloud cap (B148, ForestCap) in the core and the Editor: none in dry air, thick in damp air with a wind over the ridge, gone under a storm's own cloud, streaming downwind and longer in a stronger wind, rain on the weather side only when it is thick, and the same every run (D2). ForestCapTests.Table(1) prints the hours with a cap over a day of the world.
public class ForestCapTests
{
    const int Seed = 1;

    static IslandSeen Forest => IslandsSeen.Forest(Seed);

    static ForestCap.Cap With(float humidity, Vector2 wind, float storm = 0f) =>
        ForestCap.Of(Forest, new WeatherCells.Local { humidity = humidity, storm = storm }, wind);

    public static string Table(int seed) => ForestCap.Table(seed, PaceSettings.Default, 8);

    [Test]
    public void NoneInDryAir()
    {
        var c = With(0.15f, new Vector2(6f, 0f));
        Assert.That(c.amount, Is.EqualTo(0f));
        Assert.That(c.rain, Is.EqualTo(0f));
    }

    [Test]
    public void ThickInDampAirWithAWindOverTheRidge()
    {
        var c = With(0.8f, new Vector2(0f, 8f));
        Assert.That(c.amount, Is.GreaterThan(0.95f));
        Assert.That(c.rain, Is.GreaterThan(0.9f));
        var still = With(0.8f, Vector2.zero);
        Assert.That(still.amount, Is.LessThan(c.amount * 0.5f));
        Assert.That(still.rain, Is.EqualTo(0f));
    }

    [Test]
    public void LostInAStormsOwnCloud()
    {
        Assert.That(With(0.9f, new Vector2(8f, 0f), 0.8f).amount, Is.EqualTo(0f));
    }

    [Test]
    public void StreamsDownwindOverThePeak()
    {
        var light = With(0.6f, new Vector2(2f, 0f));
        var strong = With(0.6f, new Vector2(10f, 0f));
        Assert.That(Vector2.Dot(light.downwind, Vector2.right), Is.GreaterThan(0.999f));
        Assert.That(strong.length, Is.GreaterThan(light.length * 1.5f));
        Assert.That((light.over - Forest.TallTop).magnitude, Is.LessThan(0.01f));
    }

    [Test]
    public void SomeHoursOfTheDayAndTheSameEveryRun()
    {
        var pace = PaceSettings.Default;
        pace[FairStart.Minutes] = 0f;
        var a = ForestCap.Day(Seed, pace);
        var b = ForestCap.Day(Seed, pace);
        int capped = 0;
        for (int i = 0; i < a.Length; i++)
        {
            Assert.That(a[i].amount, Is.EqualTo(b[i].amount));
            if (a[i].amount >= ForestCap.Seen) capped++;
        }
        TestContext.Out?.WriteLine(Table(Seed));
        Assert.That(capped, Is.GreaterThan(0));
    }
}
