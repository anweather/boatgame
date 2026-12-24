// The diving bell's rules: Boyle's thirds and halves, the water's level, foul air and the flame, the barrel, the brake, the worn rope, the ledge and the overhang, one breath, the cord, the lamp that is not ours, and that nobody dies.
using NUnit.Framework;
using UnityEngine;

public class DivingBellTests
{
    const float Dt = 1f / 30f;

    static void Run(BellRound r, float seconds)
    {
        for (float t = 0f; t < seconds; t += Dt) r.Step(Dt);
    }

    static BellRound At(float rim, float yard = BellRound.YardOut)
    {
        var r = new BellRound { rim = rim, yard = yard, side = yard };
        r.rope.paid = rim + BellRound.HangsAt;
        return r;
    }

    static BellMan Rider(BellRound r, int id = 1)
    {
        var m = r.Man(id);
        m.place = BellPlace.Bell;
        m.at = r.Bell + Vector3.up * 1.4f;
        return m;
    }

    [TestCase(5f, 0.667f)]
    [TestCase(10f, 0.5f)]
    [TestCase(20f, 0.333f)]
    public void TheAirIsPressedAsBoyleSaid(float depth, float kept)
    {
        Assert.AreEqual(kept, BellAir.Kept(depth), 0.001f);
        Assert.AreEqual(BellAir.Holds * kept, new BellAir().Room(depth), 0.003f);
    }

    [Test]
    public void TheWaterRisesInsideAsTheBellGoesDown()
    {
        var air = new BellAir();
        Assert.AreEqual(0f, air.WaterUp(0f), 0.001f);
        float last = 0f;
        for (float d = 2f; d <= 34f; d += 2f)
        {
            Assert.Greater(air.WaterUp(d), last);
            last = air.WaterUp(d);
        }
        Assert.Less(last, BellAir.High * 0.85f, "there is always a head's room of air");
    }

    [Test]
    public void ABarrelPushesTheWaterDownAndFreshensTheAir()
    {
        var air = new BellAir();
        for (int i = 0; i < 60 * 30; i++) air.Step(Dt, 20f, 0f, 2);
        float up = air.WaterUp(20f), flame = air.Flame;
        air.Let(AirBarrel.Air);
        Assert.Less(air.WaterUp(20f), up - 0.1f);
        Assert.Greater(air.Flame, flame + 0.05f);
    }

    [Test]
    public void TheFlameIsLowLongBeforeAnybodySwoons()
    {
        var r = At(20f);
        var a = Rider(r, 1);
        Rider(r, 2);
        float low = -1f, swooned = -1f;
        for (float t = 0f; t < 400f && swooned < 0f; t += Dt)
        {
            r.Step(Dt);
            if (low < 0f && r.air.Flame < 0.35f) low = t;
            if (a.woke > 0) swooned = t;
        }
        Assert.Greater(low, 40f);
        Assert.Greater(swooned, low + 30f, "the sign gives half a minute at the least");
        Assert.AreEqual(BellPlace.Deck, a.place, "who swoons wakes on deck");
        Assert.AreEqual(1f, a.body.breath);
    }

    [Test]
    public void ABellThatComesUpLetsItsAirOut()
    {
        var air = new BellAir();
        air.Let(3f);
        air.Step(Dt, 20f, 0f, 0);
        Assert.AreEqual(5f, air.held, 0.001f);
        air.Step(Dt, 10f, 0f, 0);
        Assert.AreEqual(4f, air.held, 0.001f);
        Assert.Greater(air.spilt, 0f);
    }

    [Test]
    public void TheBrakeHoldsUntilAHandLiftsIt()
    {
        var r = At(8f);
        var m = r.Man(1);
        Run(r, 5f);
        Assert.AreEqual(8f + BellRound.HangsAt, r.rope.paid, 0.001f);
        m.left = BellHold.Brake;
        Run(r, 2f);
        Assert.Greater(r.rope.paid, 9.5f);
        Assert.Greater(r.rope.going, 0.8f, "with no hand on the bars it runs");
    }

    [Test]
    public void AHandOnTheBarsHoldsARunningBellBack()
    {
        var alone = At(4f);
        alone.Man(1).left = BellHold.Brake;
        var held = At(4f);
        held.Man(1).left = BellHold.Brake;
        held.Man(2).left = BellHold.Bar;
        held.Man(2).push = 0f;
        Run(alone, 4f);
        Run(held, 4f);
        Assert.Greater(alone.rope.paid, held.rope.paid + 1f);
        Assert.LessOrEqual(held.rope.going, BellRope.HeldBack + 0.001f);
    }

    [Test]
    public void OneCannotHeaveADeepBellThatTwoCan()
    {
        var r = At(25f);
        r.Man(1).left = BellHold.Bar;
        r.Man(1).push = 1f;
        Run(r, 4f);
        Assert.AreEqual(25f + BellRound.HangsAt, r.rope.paid, 0.01f);
        r.Man(2).left = BellHold.Bar;
        r.Man(2).push = 1f;
        Run(r, 4f);
        Assert.Less(r.rope.paid, 25.8f);
    }

    [Test]
    public void AirSentDownMakesTheBellLighterToHeave()
    {
        Assert.Less(BellRope.Weight(25f, BellAir.Holds, 0f), BellRope.Weight(25f, 0.6f, 0f) - 1f);
        Assert.Greater(BellRope.Weight(-1f, 2f, 0f), BellRope.Weight(3f, 1.5f, 0f), "out of the water she is heavier");
    }

    [Test]
    public void ARopeThatStandsStillWearsAndOneThatIsMovedDoesNot()
    {
        var still = At(20f);
        still.now = 600f;
        var moved = At(20f);
        moved.now = 600f;
        float frayed = -1f, parted = -1f;
        for (float t = 0f; t < 400f && parted < 0f; t += Dt)
        {
            still.Step(Dt);
            if (frayed < 0f && still.rope.Worn > BellRope.FraysAt) frayed = t;
            if (still.rope.parted) parted = t;
            if (parted < 0f) moved.Step(Dt);
            if ((int)(t / 20f) != (int)((t + Dt) / 20f)) moved.rope.paid += 0.6f;
        }
        Assert.Greater(parted, frayed + 20f, "the strands stand up well before it parts");
        Assert.IsFalse(moved.rope.parted);
        Assert.Less(moved.rope.Worn, 0.5f);
    }

    [Test]
    public void WhoIsBelowWhenTheRopePartsWakesOnDeck()
    {
        var r = At(20f);
        var m = Rider(r);
        r.rope.parted = true;
        Run(r, 3f);
        Assert.AreEqual(BellPlace.Deck, m.place);
        Assert.Greater(r.rim, 22f);
        Assert.IsTrue(r.ended);
    }

    [Test]
    public void ABellLetDownCloseToTheWallCatchesOnTheLedgeAndTips()
    {
        var r = At(10f, 2f);
        r.Man(1).left = BellHold.Brake;
        for (float t = 0f; t < 9f; t += Dt) r.Step(Dt);
        Assert.Less(r.rim, 13.5f);
        Assert.Greater(r.slack, 0.5f);
        Assert.Greater(r.tip, 0.3f);
        Assert.Less(r.air.held, 1.95f, "a tipped bell spills");
        r.Man(1).left = BellHold.Bar;
        r.Man(1).push = 2f;
        Run(r, 30f);
        Assert.Less(r.tip, 0.02f, "heaving rights her");
    }

    [Test]
    public void SwungOutSheGoesDownClear()
    {
        var r = At(8f);
        var m = r.Man(1);
        for (float t = 0f; t < 120f; t += Dt)
        {
            m.left = r.rope.going < 0.5f ? BellHold.Brake : BellHold.Nothing;
            r.Step(Dt);
            Assert.Less(r.tip, 0.01f);
            if (r.rim > 32f) break;
        }
        Assert.Greater(r.rim, 32f);
    }

    [Test]
    public void HeavedUnderTheOverhangSheHoldsFastAndSwungOutSheComesFree()
    {
        var r = At(20.5f, 1.7f);
        var m = r.Man(1);
        m.left = BellHold.Bar;
        m.push = 2f;
        Run(r, 20f);
        Assert.Greater(r.rim, BellSea.OverhangEnds);
        Assert.Greater(r.strain + r.tip, 0.05f);
        m.left = BellHold.Brace;
        m.push = -1f;
        Run(r, 10f);
        m.left = BellHold.Bar;
        m.push = 2f;
        Run(r, 20f);
        Assert.Less(r.rim, 16f);
    }

    [Test]
    public void AFastDropRingsInTheEars()
    {
        var slow = At(3f);
        var fast = At(3f);
        var a = Rider(slow);
        var b = Rider(fast);
        for (float t = 0f; t < 6f; t += Dt)
        {
            slow.rope.paid += 0.4f * Dt;
            fast.rope.paid += 1.2f * Dt;
            slow.Step(Dt);
            fast.Step(Dt);
        }
        Assert.AreEqual(0f, a.body.Hurts, 0.01f);
        Assert.Greater(b.body.ringing, 0.5f);
    }

    [Test]
    public void OneBreathIsSpentSoonerUnderALoad()
    {
        var free = new BellDiver();
        var laden = new BellDiver();
        for (int i = 0; i < 300; i++)
        {
            free.Step(Dt, false, 0f, 0f, 0f);
            laden.Step(Dt, false, 0f, 0.26f, 0f);
        }
        Assert.AreEqual(1f - 10f / BellDiver.Breath, free.breath, 0.01f);
        Assert.Less(laden.breath, free.breath - 0.3f);
        Assert.Less(BellDiver.Pace(0.26f), BellDiver.Pace(0f) * 0.4f);
    }

    [Test]
    public void ABreathOfFoulAirIsAShortBreath()
    {
        var d = new BellDiver { breath = 0.2f };
        for (int i = 0; i < 300; i++) d.Step(Dt, true, 0.5f, 0f, 0f);
        Assert.AreEqual(0.65f, d.breath, 0.01f);
    }

    [Test]
    public void TheBarrelIsCaughtTippedAndItsAirGoesIn()
    {
        var r = At(20f);
        var m = Rider(r);
        r.barrel.depth = 18.6f;
        Assert.IsFalse(r.Catches(1), "it is still outside, above the rim");
        r.barrel.depth = 20.7f;
        Assert.IsTrue(r.Catches(1));
        Run(r, 2f);
        Assert.AreEqual(AirBarrel.Air, r.barrel.air, 0.001f, "held but not tipped, it keeps its air");
        float held = r.air.held;
        m.up = true;
        Run(r, 3f);
        Assert.AreEqual(held + AirBarrel.Air, r.air.held, 0.02f);
    }

    [Test]
    public void TippedOutsideItsAirIsLostAndHauledHardItIsTornAway()
    {
        var r = At(20f);
        var m = r.Man(1);
        m.place = BellPlace.Water;
        r.barrel.depth = 26f;
        m.at = r.barrel.At(r.Bell, r.now);
        Assert.IsTrue(r.Catches(1));
        m.up = true;
        float held = r.air.held;
        Run(r, 3f);
        Assert.Less(r.barrel.air, 0.01f);
        Assert.AreEqual(held, r.air.held, 0.01f);
        r.Man(2).left = BellHold.BarrelLine;
        r.Man(2).push = -1f;
        Run(r, 2f);
        Assert.AreEqual(BarrelIs.Hanging, r.barrel.state);
    }

    [Test]
    public void PullsCloseTogetherAreOneWordAndNothingSaysWhatItMeans()
    {
        var r = At(10f);
        Rider(r);
        r.Pulls(1);
        Run(r, 0.6f);
        r.Pulls(1);
        Run(r, 2.5f);
        Assert.AreEqual(2, r.cord.Word(CordEnd.Below));
        Assert.AreEqual(1, r.cord.Words(CordEnd.Below));
        r.Pulls(2);
        Run(r, 2.5f);
        Assert.AreEqual(1, r.cord.Word(CordEnd.Above));
    }

    [Test]
    public void AnAnswerFromAboveDoesNotCutAWordFromBelow()
    {
        var cord = new BellCord();
        for (int k = 0; k < 3; k++)
        {
            cord.Pull(CordEnd.Below);
            for (int i = 0; i < 9; i++) cord.Step(Dt);
            cord.Pull(CordEnd.Above);
            for (int i = 0; i < 9; i++) cord.Step(Dt);
        }
        for (int i = 0; i < 90; i++) cord.Step(Dt);
        Assert.AreEqual(3, cord.Word(CordEnd.Below));
        Assert.AreEqual(1, cord.Words(CordEnd.Below));
        Assert.AreEqual(3, cord.Word(CordEnd.Above));
    }

    [Test]
    public void TheLampThatIsNotOursPullsTheCordAndFleesASwimmer()
    {
        var r = At(30f);
        r.Man(1);
        r.Pulls(1);
        Run(r, 0.5f);
        r.Pulls(1);
        bool pulled = false;
        for (float t = 0f; t < 90f && !pulled; t += Dt)
        {
            r.Step(Dt);
            pulled = r.cord.Word(CordEnd.Nobody) == 2;
        }
        Assert.IsTrue(pulled, "it says back what it heard");
        var m = r.Man(2);
        m.place = BellPlace.Water;
        m.at = r.lamp.at;
        Run(r, 1f);
        Assert.AreEqual(LampIs.Dark, r.lamp.state);
        Assert.Less(r.lamp.light, 0.1f);
    }

    [Test]
    public void TwoCarryWhatIsSlowForOne()
    {
        var r = At(32f);
        for (int id = 1; id <= 2; id++)
        {
            r.Man(id).place = BellPlace.Water;
            r.Man(id).at = r.things[2].at;
            Assert.IsTrue(r.Takes(id, 2));
        }
        Assert.AreEqual(0.1f, r.Load(1), 0.001f);
        r.Leaves(1);
        Assert.AreEqual(0.2f, r.Load(2), 0.001f);
    }

    [Test]
    public void WhatIsLetGoAtTheRopesUnderTheRimHangsThere()
    {
        var r = At(30f);
        var m = r.Man(1);
        m.place = BellPlace.Water;
        m.at = r.things[2].at;
        Assert.IsTrue(r.Takes(1, 2));
        m.at = r.Bell + new Vector3(1.1f, -0.9f, 0f);
        r.Step(Dt);
        r.Leaves(1);
        Assert.AreEqual(ThingIs.InBell, r.things[2].state);
    }

    [Test]
    public void TheSwellTellsBeforeItComes()
    {
        Assert.Greater(BellSea.Told(320f), 0.8f);
        Assert.AreEqual(BellSea.Calm, BellSea.Swell(BellSea.GetsUpAt), 0.001f);
        Assert.Greater(BellSea.Swell(BellSea.UpBy), 0.6f);
    }
}
