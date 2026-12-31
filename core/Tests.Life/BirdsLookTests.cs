// The birds' look every two seconds (710), counted and not timed: standing in one place no island's colonies are made a second time, though the frigatebirds ask further off than the eye does; what is asked on the picture's own thread is one storm a colony and a few more for each robber; and whom each robs is whom it robbed when every island in reach was gone through.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "empties what the process knows of the birds' colonies and counts what it makes")]
public class BirdsLookTests
{
    const float Within = 1500f;

    static readonly Vector2 RiversMouth = new(-8440f, 8776f);

    static readonly Vector2[] Places = { World.HomeCentre, RiversMouth, new(9000f, 4000f), new(-3000f, -7000f) };

    [SetUp, TearDown]
    public void Forgotten()
    {
        Colony.Crowds = null;
        Colony.Forget();
    }

    [TestCaseSource(nameof(Places))]
    public void StandingStillNoColoniesAreMadeASecondTime(Vector2 eye)
    {
        int made = 0;
        Colony.Crowds = _ =>
        {
            made++;
            return 1;
        };
        var flocks = new Flocks(_ => 0f, (_, _) => { });
        flocks.Look(1, eye, Within, 12f, 600.0);
        Assert.Greater(made, 0);
        Assert.IsTrue(flocks.All.Any(f => f.colony.kind.pirate), "a robber asks further off than the eye");
        made = 0;
        for (int k = 1; k <= 10; k++) flocks.Look(1, eye, Within, 12f, 600.0 + 2 * k);
        Assert.AreEqual(0, made);
    }

    [Test]
    public void NorAnywhereOnALongWayHoweverFarARobberLooks([Values(20f, 48f, 120f)] float dayMinutes)
    {
        var day = Pace.Settings;
        float was = day.dayMinutes;
        try
        {
            day.dayMinutes = dayMinutes;
            Pace.Use(day);
            NoneMadeTwiceOnTheWay();
        }
        finally
        {
            day.dayMinutes = was;
            Pace.Use(day);
        }
    }

    static void NoneMadeTwiceOnTheWay()
    {
        int made = 0;
        Colony.Crowds = _ =>
        {
            made++;
            return 1;
        };
        for (int k = 0; k < 60; k++)
        {
            var eye = RiversMouth + new Vector2(k * 900f, k * -700f);
            BirdsAround.Of(1, eye, Within);
            made = 0;
            BirdsAround.Of(1, eye, Within);
            Assert.AreEqual(0, made, $"at {eye}");
        }
    }

    [Test]
    public void SailedAwayTheRobbersIslandsAreForgottenToo()
    {
        BirdsAround.Of(1, RiversMouth, Within);
        var there = RiversMouth + new Vector2(60000f, 0f);
        var near = BirdsAround.Of(1, there, Within);
        BirdsAround.Of(1, there, Within);
        int known = Colony.KnownNow;
        Colony.Forget();
        BirdsAround.Of(1, there, Within);
        Assert.AreEqual(Colony.KnownNow, known);
        Assert.IsTrue(near.StillStands);
    }

    [TestCaseSource(nameof(Places))]
    public void ThePictureAsksAFewStormsAndMakesNothing(Vector2 eye)
    {
        int storms = 0, made = 0;
        Colony.Crowds = _ =>
        {
            made++;
            return 1;
        };
        var around = BirdsAround.Of(1, eye, Within);
        made = 0;
        var flocks = new Flocks(_ =>
        {
            storms++;
            return 0f;
        }, (_, _) => { });
        flocks.Take(around, Within, 12f, 600.0);
        Assert.AreEqual(0, made);
        Assert.LessOrEqual(storms, around.colonies.Count + around.robbable.Count);
        Assert.AreEqual(around.colonies.Count, flocks.All.Count);
    }

    [TestCaseSource(nameof(Places))]
    public void EachRobsWhomItRobbedBefore(Vector2 eye)
    {
        int robbed = 0;
        foreach (int seed in new[] { 1, 6 })
        {
            Colony.Forget();
            foreach (var (pirate, nearestFirst) in BirdsAround.Of(seed, eye, Within).robbable)
                foreach (float hour in new[] { 6f, 7.2f, 12f, 17.5f, 19f })
                    foreach (var storm in new System.Func<Vector2, float>[] { null, at => Seeded.Unit(seed, (int)at.x, (int)at.y) })
                    {
                        var was = AsBefore(seed, pirate, hour, storm);
                        Assert.AreEqual(was?.seed, Colony.Robbed(nearestFirst, hour, storm)?.seed);
                        if (was != null) robbed++;
                    }
        }
        TestContext.Out?.WriteLine($"{robbed} robbed");
    }

    static Colony AsBefore(int seed, Colony pirate, float hour, System.Func<Vector2, float> storm)
    {
        var home = new Vector2(pirate.roost.x, pirate.roost.z);
        var all = new List<Colony>();
        Colony.Near(seed, home, pirate.Far, all, new List<IslandPlan>());
        Colony best = null;
        float nearest = float.MaxValue, reach = pirate.Far + pirate.kind.wheel * 1.5f;
        foreach (var c in all)
        {
            if (c.kind.pirate || c.kind.hunter) continue;
            if (hour < c.kind.leave + 1.2f || hour > c.kind.home) continue;
            if (storm != null && storm(new Vector2(c.roost.x, c.roost.z)) > 0.45f) continue;
            float apart = (new Vector2(c.roost.x, c.roost.z) - home).magnitude;
            if (apart + c.Far > reach || apart >= nearest) continue;
            nearest = apart;
            best = c;
        }
        return best;
    }
}
