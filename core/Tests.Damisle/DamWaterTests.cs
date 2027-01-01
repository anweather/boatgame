// The dam's lake as a store of water (701): what goes out is gone, the gate one turns alone or together, how long the lake takes to go down and to come back, the warning before the stream rises, whom it bears and where the old barge lies.
using System;
using NUnit.Framework;
using UnityEngine;

public class DamWaterTests
{
    const float Day = 1200f;
    static DamIsle isle;

    [OneTimeSetUp]
    public void Raised() => isle = new DamIsle();

    static DamWater Fresh() => new(isle.stored);

    static void Runs(DamWater w, float seconds)
    {
        for (float t = 0f; t < seconds; t += 1f) w.Step(1f);
    }

    static float Until(DamWater w, Func<bool> done, float most)
    {
        for (float t = 0f; t < most; t += 1f)
        {
            if (done()) return t;
            w.Step(1f);
        }
        return most;
    }

    [Test]
    public void AFullLakeStaysFullAndWhatComesInRunsOver()
    {
        var w = Fresh();
        float at = w.level;
        Runs(w, 1200f);
        Assert.That(w.level, Is.EqualTo(at).Within(0.02f));
        Assert.That(w.over, Is.EqualTo(DamWater.Inflow).Within(0.3f));
        Assert.That(w.flood, Is.LessThan(0.02f));
    }

    [Test]
    public void TheWaterLetOutIsTheWaterThatIsGone()
    {
        var w = Fresh();
        float before = w.held;
        w.opened = 1f;
        Runs(w, 400f);
        w.opened = 0f;
        Runs(w, 300f);
        Assert.That(w.held - before, Is.EqualTo(w.came - w.gone).Within(200f));
        Assert.That(w.gone, Is.GreaterThan(40000f));
    }

    [Test]
    public void TheStreetIsDryInSixToEightMinutesAndTheLakeFullAgainWithinADay()
    {
        var w = Fresh();
        w.opened = 1f;
        float roofs = Until(w, () => w.level < 28.6f, 2000f), street = Until(w, () => w.level < 24.6f, 2000f) + roofs;
        TestContext.Out?.WriteLine($"roofs dry after {roofs / 60f:0.0} min, the street after {street / 60f:0.0}");
        Assert.That(roofs, Is.InRange(60f, 300f));
        Assert.That(street, Is.InRange(360f, 480f));
        Runs(w, 900f);
        Assert.That(w.level, Is.InRange(DamWater.KeepsUp - 0.1f, DamWater.KeepsUp + 0.4f), "it stays where the mouths can take no more than the spring brings");
        w.opened = 0f;
        float back = Until(w, () => w.level > DamWater.Full() - 0.05f, 9000f);
        TestContext.Out?.WriteLine($"full again after {back / 60f:0.0} min");
        Assert.That(back, Is.InRange(600f, Day));
    }

    [Test]
    public void TwoTurnTheWheelTwiceAsFastAsOne()
    {
        float Up(float hands)
        {
            var w = Fresh();
            float t = 0f;
            for (; w.opened < 1f; t += 0.1f) w.Turn(hands, 1f, 0.1f);
            return t;
        }
        Assert.That(Up(1f), Is.EqualTo(2f * Up(2f)).Within(0.5f));
        var left = Fresh();
        left.Turn(1f, 1f, 20f);
        float held = left.opened;
        Runs(left, 60f);
        Assert.That(left.opened, Is.EqualTo(held), "the gate stays where it was left");
    }

    [Test]
    public void TheSameStepsGiveTheSameLakeHoweverTheyAreCut()
    {
        DamWater a = Fresh(), b = Fresh();
        a.opened = b.opened = 0.7f;
        for (int k = 0; k < 600; k++) a.Step(0.5f);
        for (int k = 0; k < 1200; k++) b.Step(0.25f);
        Assert.That(a.level, Is.EqualTo(b.level).Within(0.01f));
    }

    [Test]
    public void TheHornBlowsLongBeforeTheStreamLiftsAnybody()
    {
        var w = Fresh();
        var below = new DamBelow(isle.StreamNumbers(), DamIsle.BargeLies);
        float horn = -1f, lifts = -1f;
        for (float t = 0f; t < 200f && lifts < 0f; t += 0.1f)
        {
            w.Turn(2f, 1f, 0.1f);
            w.Step(0.1f);
            if (horn < 0f && w.Horn) horn = t;
            foreach (float at in new[] { 10f, 40f, 70f, 90f })
            {
                below.At(at);
                if (below.Carries(below.x, below.z, below.bed, w.flood) > 0f) lifts = t;
            }
        }
        TestContext.Out?.WriteLine($"the horn at {horn:0.0} s, somebody lifted at {lifts:0.0} s");
        Assert.That(horn, Is.InRange(0f, 2f));
        Assert.That(lifts - horn, Is.GreaterThan(14f));
    }

    [Test]
    public void WhoeverStandsBelowIsBorneGentlyToTheBeach()
    {
        var below = new DamBelow(isle.StreamNumbers(), DamIsle.BargeLies);
        var body = new DamBody(isle.land.high, isle.SolidNumbers(), below);
        for (float at = 2f; at < 92f; at += 6f)
            for (int side = -1; side <= 1; side++)
            {
                below.At(at);
                float x = below.x - below.wayZ * side * 4f, z = below.z + below.wayX * side * 4f, fastest = 0f;
                body.Put(x, isle.land.Height(new Vector2(x, z)) + 0.1f, z);
                for (int k = 0; k < 3000 && body.z > -236f; k++)
                {
                    float fx = body.x, fz = body.z;
                    float flood = Mathf.Min(DamWater.FloodMost, k * 0.05f * DamWater.FloodMost / 20f);
                    body.Step(0f, 0f, 0.05f, 25f, flood);
                    fastest = Mathf.Max(fastest, Mathf.Sqrt((body.x - fx) * (body.x - fx) + (body.z - fz) * (body.z - fz)) / 0.05f);
                    Assert.That(body.y + 1.6f, Is.GreaterThan(body.Water(body.x, body.z, 25f, flood)), "a head above the water");
                }
                bool dry = body.y > body.Water(body.x, body.z, 25f, DamWater.FloodMost) - 1f;
                Assert.That(body.z < -234f || dry, $"from {at} m, side {side}: left at {body.x:0.0}, {body.y:0.0}, {body.z:0.0}");
                Assert.That(fastest, Is.LessThan(3.2f));
            }
    }

    [Test]
    public void TheBargeLiesDryUntilTheSluiceTakesItToTheBeach()
    {
        var below = new DamBelow(isle.StreamNumbers(), DamIsle.BargeLies);
        for (int k = 0; k < 600; k++) below.Step(0f, 0.1f);
        Assert.That(below.barge, Is.EqualTo(DamIsle.BargeLies));
        for (int k = 0; k < 3000; k++) below.Step(DamWater.FloodMost, 0.1f);
        Assert.That(below.barge, Is.EqualTo(DamBelow.BargeEnds).Within(0.1f));
        for (int k = 0; k < 600; k++) below.Step(0f, 0.1f);
        Assert.That(below.barge, Is.EqualTo(DamBelow.BargeEnds).Within(0.1f), "it stays where the water leaves it");
    }
}
