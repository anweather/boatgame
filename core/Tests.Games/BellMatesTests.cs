// A whole round with the diving bell played by its two mates, by nothing but the cord: things come up, the barrel goes back and forth, nobody swoons, the rope holds, and it takes about ten minutes; and what the mate on deck does with each word.
using NUnit.Framework;

public class BellMatesTests
{
    const float Dt = 1f / 30f;

    [Test]
    public void TwoMatesBringThingsUpByTheCordAlone()
    {
        var r = new BellRound();
        var above = new MateAbove(r, 1);
        var below = new MateBelow(r, 2);
        int step = 0;
        while (!r.ended && r.now < 900f && !(below.thing >= 3 && r.rope.paid < 0.05f))
        {
            above.Step(r, Dt);
            below.Step(r, Dt);
            r.Step(Dt);
            if (step++ % 300 == 0) TestContext.Out?.WriteLine($"{r.now:0} rim {r.rim:0.0} up {r.Inside:0.0} flame {r.air.Flame:0.00} breath {below.me.body.breath:0.00} {below.me.place} {above.does} thing {below.thing} worn {r.rope.Worn:0.00} tip {r.tip:0.00} barrel {r.barrel.depth:0.0} lamp {r.lamp.state} sent {above.sent} | {r.things[0].state} {r.things[1].state} {r.things[1].at} {r.things[2].state} asks {below.called:0}");
        }
        int up = 0;
        foreach (var t in r.things) if (t.state == ThingIs.OnDeck) up++;
        TestContext.Out?.WriteLine($"{r.now:0} s, {up} things, {above.sent} barrels, {below.trips} trips, woke {below.me.woke}");
        Assert.GreaterOrEqual(up, 2);
        Assert.AreEqual(0, below.me.woke);
        Assert.IsFalse(r.rope.parted);
    }

    [TestCase(1, MateDoes.Waits)]
    [TestCase(2, MateDoes.Lowers)]
    [TestCase(3, MateDoes.Heaves)]
    [TestCase(4, MateDoes.SendsAir)]
    public void TheMateDoesByTheWordAndSaysItBack(int pulls, MateDoes does)
    {
        var r = new BellRound { rim = 10f };
        r.rope.paid = 11.3f;
        var above = new MateAbove(r, 1);
        r.Man(2).place = BellPlace.Bell;
        r.Man(2).at = r.Bell;
        for (int i = 0; i < pulls; i++)
        {
            r.Pulls(2);
            for (int k = 0; k < 15; k++) r.Step(Dt);
        }
        for (int k = 0; k < 210; k++)
        {
            above.Step(r, Dt);
            r.Step(Dt);
        }
        Assert.AreEqual(does, above.does);
        Assert.AreEqual(pulls, r.cord.Word(CordEnd.Above));
    }

    [Test]
    public void TheMateFeelsHerHoldFastUnderTheOverhangAndSwingsHerFree()
    {
        var r = new BellRound { rim = 20.5f, yard = BellRound.YardIn, side = BellRound.YardIn };
        r.rope.paid = 20.5f + BellRound.HangsAt;
        var above = new MateAbove(r, 1);
        r.Man(2).place = BellPlace.Bell;
        for (int i = 0; i < 3; i++)
        {
            r.Pulls(2);
            for (int k = 0; k < 15; k++) r.Step(Dt);
        }
        for (float t = 0f; t < 45f; t += Dt)
        {
            above.Step(r, Dt);
            r.Step(Dt);
        }
        Assert.Less(r.rim, 14f);
        Assert.IsFalse(r.rope.parted);
    }

    [Test]
    public void TheMateBelowNeverPullsMoreThanFourWhoeverAnswers()
    {
        var r = new BellRound { rim = 14f, yard = 2f, side = 2f };
        r.rope.paid = 18f;
        var below = new MateBelow(r, 2);
        var deck = r.Man(1);
        int most = 0, words = 0;
        for (float t = 0f; t < 240f; t += Dt)
        {
            deck.left = t % 60f < 20f ? BellHold.Bar : BellHold.Nothing;
            deck.push = 2f;
            below.Step(r, Dt);
            r.Step(Dt);
            most = System.Math.Max(most, r.cord.Run(CordEnd.Below));
            words = r.cord.Words(CordEnd.Below);
        }
        Assert.LessOrEqual(most, 4);
        Assert.Greater(words, 5);
    }

    [Test]
    public void SilenceIsAskedAboutAndThenHeavedUp()
    {
        var r = new BellRound { rim = 10f };
        r.rope.paid = 11.3f;
        var above = new MateAbove(r, 1);
        r.Man(2).place = BellPlace.Bell;
        for (float t = 0f; t < 120f; t += Dt)
        {
            above.Step(r, Dt);
            r.Step(Dt);
        }
        Assert.Less(r.rim, 5f);
    }

    [Test]
    public void TheShipsHandSwingsABellThatIsUpBackToTheRail()
    {
        var r = new BellRound { yard = 3f, side = 3f };
        var hand = new MateBeside(r, 9);
        for (float t = 0f; t < 10f; t += Dt)
        {
            hand.Step(r);
            r.Step(Dt);
        }
        Assert.Greater(r.side, 4.5f);
    }

    [Test]
    public void TheShipsHandTakesABarWithOneOrTwoAndLeavesThreeAlone()
    {
        var r = new BellRound();
        var hand = new MateBeside(r, 9);
        r.Man(1).left = BellHold.Bar;
        r.Man(1).push = -1f;
        hand.Step(r);
        Assert.IsTrue(hand.me.Has(BellHold.Bar));
        Assert.AreEqual(-1f, hand.me.push);
        r.Man(2).left = BellHold.Bar;
        hand.Step(r);
        Assert.IsTrue(hand.me.Has(BellHold.Bar));
        r.Man(3).left = BellHold.Bar;
        hand.Step(r);
        Assert.IsFalse(hand.me.Has(BellHold.Bar));
    }
}
