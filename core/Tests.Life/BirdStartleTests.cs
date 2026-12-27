// A cliff's birds set loose (#1745, BirdStartle): hundreds go up when a boat comes near, stay over the roost and come down again, and the same boat does not send them up again at once.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns true size on and makes the colonies again")]
public class BirdStartleTests
{
    [SetUp]
    public void Truly()
    {
        Colony.Forget();
        BirdStartle.Forget();
        TrueSize.On = true;
    }

    [TearDown]
    public void AsBefore()
    {
        TrueSize.On = false;
        BirdStartle.Forget();
        Colony.Forget();
    }

    [Test]
    public void ABoatThatComesNearSetsHundredsLoose()
    {
        var colonies = new List<Colony>();
        Colony.Of(IslandPlan.Forest(1), colonies);
        const double clock = 5000.0;
        const float hour = 12f;
        int birds = 0, sat = 0, up = 0, back = 0;
        foreach (var c in colonies)
        {
            if (c.kind.pirate || c.kind.hunter) continue;
            Assert.IsFalse(BirdStartle.Hears(c.seed, c.roost, c.roost + Vector3.right * 400f, BirdStartle.Boat, clock));
            for (int b = 0; b < c.count; b++) if (c.At(b, hour, clock, 0f).perched) sat++;
            Assert.IsTrue(BirdStartle.Hears(c.seed, c.roost, c.roost + Vector3.right * 100f, BirdStartle.Boat, clock));
            Assert.IsFalse(BirdStartle.Hears(c.seed, c.roost, c.roost + Vector3.right * 90f, BirdStartle.Boat, clock + 60.0));
            for (int b = 0; b < c.count; b++)
            {
                birds++;
                var at = c.At(b, hour, clock + 12.0, 0f);
                if (at.doing == BirdDoing.Alarmed && at.at.y > c.roost.y) up++;
                if (c.At(b, hour, clock + 80.0, 0f).doing != BirdDoing.Alarmed) back++;
            }
        }
        TestContext.Out.WriteLine($"{birds} birds, {sat} sat, {up} in the air over the roost 12 s after, {back} at their own business after 80 s");
        Assert.Greater(up, 150);
        Assert.AreEqual(birds, back);
    }

    [Test]
    public void TheyGoUpFastAndComeDownSlowly()
    {
        Assert.AreEqual(0f, BirdStartle.Level(-1.0));
        Assert.Greater(BirdStartle.Level(3.0), 0.9f);
        Assert.AreEqual(1f, BirdStartle.Level(20.0));
        Assert.That(BirdStartle.Level(45.0), Is.InRange(0.3f, 0.7f));
        Assert.AreEqual(0f, BirdStartle.Level(71.0));
    }
}
