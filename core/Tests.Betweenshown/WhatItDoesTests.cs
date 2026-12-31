using NUnit.Framework;
using UnityEngine;

// What each loose thing is to the hands and what it does when thrown: every kind has its row, what is light flies far and what is heavy slides, a fish has to be caught three times, a bucket spills, an egg breaks, a coconut on a head only makes it swim, and what lies in the sea by home comes in with the waves.
public class WhatItDoesTests
{
    sealed class Flat : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    static readonly HandsOfOne body = new() { who = 0, chest = new Vector3(0f, 1.1f, 0f), left = new Vector3(-0.27f, 1.1f, 0.5f), right = new Vector3(0.27f, 1.1f, 0.5f) };

    static (BetweenTwo all, SharedThing x) With(LooseKind kind, Vector3 at)
    {
        var all = new BetweenTwo { Kinds = LooseWays.Of };
        return (all, all.Comes(LooseWays.Id(1), LooseWays.Of((int)kind), at, at));
    }

    [Test]
    public void EveryKindHasItsRowAndIsKnownByItsNumber()
    {
        foreach (LooseKind kind in System.Enum.GetValues(typeof(LooseKind)))
        {
            var row = LooseWays.Of((int)kind);
            Assert.That((row.number, row.rolls, row.passes), Is.EqualTo(((int)kind, true, false)), kind.ToString());
            Assert.That(LooseWays.Kilos(kind), Is.GreaterThan(0f), kind.ToString());
            if (row.thrown) Assert.That(row.fastest, Is.InRange(4f, 14f), kind.ToString());
        }
        Assert.That(LooseWays.Of(9999), Is.Null);
        Assert.That(LooseWays.Loose(LooseWays.Id(1010)), Is.EqualTo(1010));
    }

    [Test]
    public void ALightThingFliesFartherThanAHeavyOne()
    {
        float Fast(LooseKind kind) => LooseWays.Of((int)kind).fastest;
        Assert.That(Fast(LooseKind.Egg), Is.GreaterThan(Fast(LooseKind.Coconut)));
        Assert.That(Fast(LooseKind.Coconut), Is.GreaterThan(Fast(LooseKind.Flax)));
        Assert.That(Fast(LooseKind.Flax), Is.GreaterThan(Fast(LooseKind.WovenSail)));
    }

    [Test]
    public void ALogIsNotThrownButSlidesAlongTheGround()
    {
        var (all, log) = With(LooseKind.Log, new Vector3(0f, 0.3f, 1f));
        Assert.That(all.Take(log, 0, ThingGrip.Both, body.chest, 1), Is.True);
        all.LetGo(log, body.Palm(ThingGrip.Both), new Vector3(0f, 9f, 9f), 2);
        Assert.That((log.going.y, log.going.magnitude), Is.EqualTo((0f, LooseWays.Slides)));
        Assert.That(WhatItDoes.GoesOn(LooseKind.Log, new Vector3(0f, -4f, 3f), false), Is.EqualTo(new Vector3(0f, 0f, 3f)), "on the ground it goes on");
    }

    [Test]
    public void AFishIsInTheHandOnceItHasBeenCaughtThreeTimes()
    {
        var (all, fish) = With(LooseKind.Fish, new Vector3(0f, 0.3f, 1f));
        var flat = new Flat();
        double now = 1;
        Assert.That(all.Take(fish, 0, ThingGrip.Left, body.chest, now), Is.True);
        Assert.That(WhatItDoes.Slips(all, fish, body, Vector3.forward, now + 5), Is.False, "picked up it stays");
        all.LetGo(fish, body.left, new Vector3(0f, 6f, 0f), now);
        int slipped = 0;
        for (int catches = 0; catches < 3; catches++)
        {
            all.Step(now += 0.1, new[] { body }, flat);
            Assert.That(all.Take(fish, 0, catches % 2, body.chest, now), Is.True, "caught again");
            Assert.That(WhatItDoes.Slips(all, fish, body, Vector3.forward, now + 0.1), Is.False);
            if (WhatItDoes.Slips(all, fish, body, Vector3.forward, now += WhatItDoes.SlipsAfter + 0.01)) slipped++;
        }
        Assert.That((slipped, fish.Held), Is.EqualTo((2, true)));
    }

    [Test]
    public void AFishThatSlipsCanBeCaughtByTheOtherHand()
    {
        var (all, fish) = With(LooseKind.Fish, body.chest);
        (float top, double now) = (0f, 10);
        all.Take(fish, 0, ThingGrip.Left, body.chest, now);
        all.LetGo(fish, body.left, Vector3.forward * 0.5f + Vector3.up * WhatItDoes.HopsUp, now);
        var flat = new Flat();
        double inReach = 0;
        for (int i = 0; i < 60 && fish.flies; i++)
        {
            all.Step(now += 1 / 60.0, new[] { body }, flat);
            top = Mathf.Max(top, fish.a.y);
            if ((fish.a - body.chest).magnitude < fish.kind.reach) inReach += 1 / 60.0;
        }
        Assert.That(top, Is.InRange(1.4f, 1.9f));
        Assert.That(inReach, Is.GreaterThan(0.6), "there is time to close the other hand");
    }

    [Test]
    public void AnEggBreaksOnTheGroundAndNotInAHandOrInTheSea()
    {
        Assert.That(WhatItDoes.Breaks(LooseKind.Egg, new Vector3(0f, -4f, 0f), false), Is.True);
        Assert.That(WhatItDoes.Breaks(LooseKind.Egg, new Vector3(0f, -4f, 0f), true), Is.False);
        Assert.That(WhatItDoes.Breaks(LooseKind.Egg, new Vector3(0f, -1f, 0f), false), Is.False, "laid down it is whole");
        Assert.That(WhatItDoes.Breaks(LooseKind.Coconut, new Vector3(0f, -9f, 0f), false), Is.False);
    }

    [Test]
    public void ABucketIsFilledInTheSeaAndEmptyWhereItLands()
    {
        Assert.That(WhatItDoes.Fills(LooseKind.Bucket, 0f, new Vector3(0f, -0.2f, 0f), 0f), Is.True);
        Assert.That(WhatItDoes.Fills(LooseKind.Bucket, 0f, new Vector3(0f, 0.3f, 0f), 0f), Is.False);
        Assert.That(WhatItDoes.Fills(LooseKind.Basket, 0f, new Vector3(0f, -0.2f, 0f), 0f), Is.False);
        Assert.That(WhatItDoes.Spills(LooseKind.Bucket, 1f, new Vector3(2f, -4f, 0f)), Is.True);
        Assert.That(WhatItDoes.Spills(LooseKind.Bucket, 0f, new Vector3(2f, -4f, 0f)), Is.False);
    }

    [Test]
    public void AThingAtRestAsksTheSeaSeldomAndIsAsWetAsOneThatAsksAtEveryFrame([Values(-0.6f, 0.4f, 1.2f, 2.6f, 4f)] float lies, [Values] bool bucket)
    {
        float full = 0f, fullAlways = 0f, was = 0f;
        double when = double.NegativeInfinity;
        int asks = 0;
        const int Frames = 60 * 60;
        for (int f = 0; f < Frames; f++)
        {
            double now = f / 60.0;
            float sea = 1.8f * Mathf.Sin((float)now * 2f * Mathf.PI / 6f);
            var at = new Vector3(0f, lies, 0f);
            var kind = bucket ? LooseKind.Bucket : LooseKind.Basket;
            if (WhatItDoes.Fills(kind, fullAlways, at, sea)) fullAlways = 1f;
            bool asked = WhatItDoes.AsksTheSea(WhatItDoes.MayFill(kind, full), true, true, lies, was, now - when);
            if (asked)
            {
                asks++;
                (was, when) = (sea, now);
                if (WhatItDoes.Fills(kind, full, at, sea)) full = 1f;
            }
            else Assert.That(lies, Is.GreaterThan(sea + 0.5f), $"let alone while the sea may reach it, at {now:0.00} s");
            Assert.That(full, Is.EqualTo(fullAlways), $"at {now:0.00} s");
        }
        if (lies >= 4f) Assert.That(asks, Is.LessThan(Frames / 14));
        Assert.That(WhatItDoes.AsksTheSea(false, false, true, 9f, 0f, 9.0), Is.False);
    }

    [Test]
    public void WhatFliesPastBetweenTwoFramesIsStillPassed()
    {
        Assert.That(WhatItDoes.Passed(new Vector3(-3f, 1f, 0f), new Vector3(3f, 1f, 0f), new Vector3(0f, 1.5f, 0f), WhatItDoes.LightsWithin), Is.True);
        Assert.That(WhatItDoes.Passed(new Vector3(-3f, 1f, 0f), new Vector3(-2f, 1f, 0f), new Vector3(0f, 1.5f, 0f), WhatItDoes.LightsWithin), Is.False);
        Assert.That(WhatItDoes.Passed(Vector3.up, Vector3.up, Vector3.up, 0.1f), Is.True);
    }

    [Test]
    public void ACoconutOnAFriendsHeadStopsThereAndMakesItSwimForAMoment()
    {
        var (all, nut) = With(LooseKind.Coconut, new Vector3(0f, 1f, 0.5f));
        var friend = new HandsOfOne { who = 1, chest = new Vector3(0f, 1.1f, 4f), left = new Vector3(0f, 1f, 4f), right = new Vector3(0f, 1f, 4f) };
        all.Take(nut, 0, ThingGrip.Left, body.chest, 1);
        all.LetGo(nut, new Vector3(0f, 1.6f, 0.5f), new Vector3(0f, 1.6f, 10f), 1);
        for (double now = 1; now < 3 && nut.flies; now += 1 / 60.0) all.Step(now, new[] { body, friend }, new Flat());
        Assert.That(nut.bumped, Is.EqualTo(1));
        Assert.That(nut.a.z, Is.EqualTo(4f).Within(0.35f));
        Assert.That(WhatItDoes.GoesOn(LooseKind.Coconut, nut.met, true).z, Is.LessThan(0f), "it comes back off the head");
        float most = 0f;
        for (float t = 0f; t < 2f; t += 0.02f) most = Mathf.Max(most, WhatItDoes.Wobbles(t, Haul.NutMass).magnitude);
        Assert.That(most, Is.InRange(0.03f, 0.15f), "seen, and no more");
        Assert.That(WhatItDoes.Wobbles(WhatItDoes.WobblesFor + 0.01f, Haul.NutMass), Is.EqualTo(Vector3.zero));
        Assert.That(WhatItDoes.Wobbles(0.1f, Pails.EggKilos), Is.EqualTo(Vector3.zero), "an egg is not felt");
    }

    [Test]
    public void NobodyIsHitByWhatTheyJustThrew()
    {
        var (all, nut) = With(LooseKind.Coconut, new Vector3(0f, 1f, 0.5f));
        all.Take(nut, 0, ThingGrip.Left, body.chest, 1);
        all.LetGo(nut, body.chest + Vector3.up * BetweenTwo.HeadOver, Vector3.up * 3f, 1);
        all.Step(1.3, new[] { body }, new Flat());
        Assert.That((nut.flies, nut.bumped), Is.EqualTo((true, ThingGrip.Nobody)));
    }

    [Test]
    public void WhatLiesInTheSeaByHomeComesInWithTheWavesAndNotAgainstThem()
    {
        static float Bed(Vector2 p) => 3f - p.magnitude * 0.1f;
        var (at, going) = (new Vector3(55f, 0f, 0f), Vector3.zero);
        for (float t = 0f; t < 180f; t += 0.05f)
        {
            float rising = Mathf.Cos(t * 1.2f) * 0.4f;
            var push = WhatItDoes.HomeWithTheWaves(Bed, at, 0f, rising, going);
            Assert.That(rising > 0f || push == Vector3.zero, Is.True, "only as a wave lifts it");
            going += push * 0.05f;
            going *= 1f - 0.4f * 0.05f;
            at += going * 0.05f;
            if (at.x < 30f) break;
        }
        Assert.That(at.x, Is.LessThan(30f), "on the beach within three minutes");
        Assert.That(WhatItDoes.HomeWithTheWaves(_ => -4f, at, 0f, 1f, Vector3.zero), Is.EqualTo(Vector3.zero), "far out nothing pulls");
    }

    [Test]
    public void TheEggsLieApartByTheFireAndNewOnesComeInTheMorning()
    {
        for (int i = 0; i < Pails.Places; i++)
            for (int k = 0; k < i; k++)
                Assert.That((Pails.PlaceAt(i, Vector2.zero, Vector2.up) - Pails.PlaceAt(k, Vector2.zero, Vector2.up)).magnitude, Is.GreaterThan(0.1f), $"{i} and {k}");
        Assert.That(Pails.NewEggs(5.99f, 6.01f), Is.True);
        Assert.That(Pails.NewEggs(6.01f, 6.02f), Is.False);
    }
}
