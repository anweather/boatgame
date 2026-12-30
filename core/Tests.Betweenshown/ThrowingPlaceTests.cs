using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The place on home's beach to throw things about: found on every home, flat and free, the sea behind the hoop; what goes through the hoop is seen, however fast, and what goes by is not.
public class ThrowingPlaceTests
{
    [Test]
    public void EveryHomeHasOneWithTheSeaBehindTheHoop([NUnit.Framework.Values(1, 2, 3, 4)] int seed)
    {
        var plan = IslandPlan.Home(seed);
        var p = HomeSites.ToThrowAt(seed);
        Assert.That(p, Is.Not.Null);
        TestContext.Out?.WriteLine($"seed {seed}: village {plan.village}, stand {p.stand}, hoop {p.hoop}");
        var (stand, hoop) = (new Vector2(p.stand.x, p.stand.z), new Vector2(p.hoop.x, p.hoop.z));
        Assert.That((hoop - stand).magnitude, Is.EqualTo(ThrowingPlace.Off).Within(0.01f));
        Assert.That(PalmGroves.InTheWay(plan, stand) || PalmGroves.InTheWay(plan, hoop), Is.False);
        bool sea = false;
        for (float s = 0f; s < ThrowingPlace.SeaWithin + 1f; s += 1f) sea |= plan.Height(hoop + p.way * s) < -0.3f;
        Assert.That(sea, Is.True);
        for (int i = 0; i < Pails.Places; i++) Assert.That(plan.Height(Pails.PlaceAt(i, stand, p.way)), Is.GreaterThan(0.4f), "the buckets lie dry");
    }

    [Test]
    public void ItKeepsClearOfTheCoalAndTheMast([NUnit.Framework.Values(1, 2, 3)] int seed)
    {
        var s = HomeSites.AtHome(seed);
        var p = HomeSites.ToThrowAt(seed);
        foreach (var at in new[] { s.fire, s.beacon, s.mast, s.crutches })
            Assert.That(new Vector2(at.x - p.hoop.x, at.z - p.hoop.z).magnitude, Is.GreaterThan(3f));
    }

    [Test]
    public void ACoconutThrownWellGoesThroughTheHoop()
    {
        var p = new ThrowingPlace { stand = Vector3.zero, hoop = new Vector3(0f, ThrowingPlace.HoopHigh, ThrowingPlace.Off), way = Vector2.up };
        float most = LooseWays.Of((int)LooseKind.Coconut).fastest;
        int through = 0;
        for (float held = 0.25f; held < 1.4f; held += 0.05f)
        {
            var going = HandsBetween.Throw(new Vector3(0f, 0.1f, 1f), held, most);
            var at = new Vector3(0.2f, 1.24f, 0.5f);
            for (float t = 0f; t < 2f; t += 0.05f)
            {
                var next = at + going * 0.05f;
                going += Vector3.down * (SharedThing.Gravity * 0.05f);
                if (p.Through(at, next)) through++;
                at = next;
            }
        }
        Assert.That(through, Is.InRange(1, 12), "some holds are right, others too short or too long");
    }

    [Test]
    public void WhatGoesByIsNotThrough()
    {
        var p = new ThrowingPlace { hoop = new Vector3(0f, 2f, 7f), way = Vector2.up };
        Assert.That(p.Through(new Vector3(0f, 2f, 5f), new Vector3(0f, 2f, 9f)), Is.True);
        Assert.That(p.Through(new Vector3(0f, 2f, 9f), new Vector3(0f, 2f, 5f)), Is.True, "from the sea too");
        Assert.That(p.Through(new Vector3(0.7f, 2f, 5f), new Vector3(0.7f, 2f, 9f)), Is.False);
        Assert.That(p.Through(new Vector3(0f, 2f, 5f), new Vector3(0f, 2f, 6f)), Is.False);
        Assert.That(ThrowingPlace.Swung(ThrowingPlace.Swings + 0.1), Is.Zero);
    }

    [Test]
    public void ABareRockHasNone() => Assert.That(ThrowingPlace.Near(Vector2.zero, _ => 30f, _ => false, new List<BetweenSites.Trunk>()), Is.Null);
}
