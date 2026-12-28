// Hold the rope (Games/RopeRound.cs) played through by hands made of rules: who holds well has the street's water in some four minutes, who holds badly feels it run and holds again, who lets go is stared at and may ask again tomorrow; what the edge, the post, the feet and the skin do; the gust that is seen before it is felt; a friend on the rope and a friend out on the beam.
using System;
using System.Collections.Generic;
using NUnit.Framework;

public class RopeRoundTests
{
    const float Dt = 1f / 30f;

    sealed class Hand
    {
        public float gives = 0.9f, reacts = 0.35f;
        public bool braces, sleeps, letsGo;
        float due;
        bool easing;
        int felt;

        public void Plays(RopeRound r, RopeHolder h, float dt)
        {
            if (h == null) return;
            h.left = h.right = true;
            if (letsGo && r.stage is RopeStage.Slips or RopeStage.Hangs)
            {
                if (letsGo && r.drop > 0f) h.left = h.right = false;
                return;
            }
            if (sleeps) return;
            h.leans = braces && r.stage is RopeStage.Leans or RopeStage.Slips;
            h.sits = braces && r.stage is RopeStage.Hangs or RopeStage.Climbs;
            if (r.stage != RopeStage.Goes && r.stage != RopeStage.Leans)
            {
                (easing, due, felt) = (false, 0f, r.tugs);
                return;
            }
            if (r.tugs >= felt + 2 && r.word == 2 && !easing)
            {
                due += dt;
                if (due > reacts) (easing, felt) = (true, r.tugs);
            }
            else if (r.word == 1) felt = r.tugs;
            if (!easing) return;
            h.right = false;
            if (r.Slack < gives) return;
            easing = false;
            due = 0f;
        }
    }

    static RopeRound Played(Hand hand, float most = 420f, List<string> told = null)
    {
        var r = new RopeRound();
        RopeHolder h = null;
        var was = RopeStage.Ties;
        float deepest = 0f, back = 9f;
        for (float t = 0f; t < most && r.stage is not (RopeStage.Done or RopeStage.Sits); t += Dt)
        {
            if (r.stage == RopeStage.Offers && h == null) h = r.Takes(1);
            hand.Plays(r, h, Dt);
            r.Step(Dt);
            if (h != null) h.back = Math.Max(0.35f, h.back - h.slides * Dt);
            deepest = Math.Max(deepest, r.drop);
            if (h != null) back = Math.Min(back, h.back);
            if (r.stage == was) continue;
            told?.Add($"{t:0.0} s {was} -> {r.stage}: out {r.outBy:0.0} drop {r.drop:0.00} deepest {deepest:0.00} slack {r.Slack:0.00} back {h?.back:0.00} heat {h?.heat:0} pulls {r.tugs}");
            was = r.stage;
        }
        return r;
    }

    [TestCase(true)]
    [TestCase(false)]
    public void WhoHoldsHasTheWaterInAboutFourMinutes(bool braces)
    {
        var told = new List<string>();
        var r = Played(new Hand { braces = braces }, told: told);
        foreach (string line in told) TestContext.Out?.WriteLine(line);
        Assert.AreEqual(RopeStage.Done, r.stage);
        Assert.IsTrue(r.held);
        Assert.AreEqual(1, r.slips);
        Assert.That(r.now, Is.InRange(120f, 330f));
        Assert.That(r.water, Is.GreaterThan(30f));
    }

    [Test]
    public void WhoLetsGoIsLookedAtAndMayAskAgain()
    {
        var told = new List<string>();
        var r = Played(new Hand { letsGo = true }, told: told);
        foreach (string line in told) TestContext.Out?.WriteLine(line);
        Assert.AreEqual(RopeStage.Sits, r.stage);
        Assert.IsFalse(r.held);
        Assert.AreEqual(0f, r.water);
        Assert.IsTrue(r.Asks());
        Assert.AreEqual(RopeStage.Tomorrow, r.stage);
    }

    [Test]
    public void WhoDropsTheRopeThreeTimesIsLeft()
    {
        var r = new RopeRound();
        RopeHolder h = null;
        for (float t = 0f; t < 200f && r.stage != RopeStage.Sits; t += Dt)
        {
            if (r.stage == RopeStage.Offers && h == null) h = r.Takes(1);
            bool drops = r.stage == RopeStage.Goes && t % 9f < 1.2f;
            if (h != null) h.left = h.right = !drops;
            float was = r.outBy;
            bool shaken = r.shaken > 0.1f && r.stage == RopeStage.Goes;
            r.Step(Dt);
            if (shaken && r.stage == RopeStage.Goes) Assert.AreEqual(was, r.outBy, 1e-4f, "she stands while she looks at you");
        }
        Assert.AreEqual(RopeStage.Sits, r.stage);
        Assert.AreEqual(3, r.dropped);
        Assert.AreEqual(0f, r.water);
    }

    [Test]
    public void SheStandsAndPullsTwiceWhenNobodyGivesAndGoesNoFarther()
    {
        var r = Played(new Hand { sleeps = true }, 60f);
        Assert.AreEqual(RopeStage.Goes, r.stage);
        Assert.AreEqual(2, r.word);
        Assert.Less(r.outBy, 1.2f);
        Assert.Greater(r.tugs, 6);
    }

    static (float drop, float heat, float back) Caught(float slack, int closedAfter, bool sits, float back = 1.4f, float aside = 0f, float wound = 0f)
    {
        var r = new RopeRound { stage = RopeStage.Slips, lifts = 2, outBy = RopeRound.BeamEnd, since = RopeRound.CreaksFor };
        var h = new RopeHolder { id = 1, left = true, right = true, sits = sits, leans = sits, back = back, aside = aside };
        r.holders.Add(h);
        r.wound = wound;
        r.paid = r.Path + slack;
        for (int i = 0; i < 180 && r.stage == RopeStage.Slips; i++)
        {
            h.right = i >= closedAfter;
            r.Step(Dt);
            h.back = Math.Max(0.35f, h.back - h.slides * Dt);
        }
        TestContext.Out?.WriteLine($"slack {slack}, closed after {closedAfter}, sits {sits}, wound {wound}: {r.stage} drop {r.drop:0.00} heat {h.heat:0} back {h.back:0.00}");
        return (r.drop, h.heat, h.back);
    }

    [Test]
    public void SlackFallsFartherAndBurnsMore()
    {
        var tight = Caught(0.2f, 0, true);
        var loose = Caught(1.1f, 0, true);
        Assert.Less(tight.drop + 0.6f, loose.drop);
        Assert.Less(tight.heat, loose.heat);
        Assert.Less(tight.drop, 1.6f);
    }

    [Test]
    public void OneOpenHandLetsItRunUntilTheOtherCloses()
    {
        var late = Caught(0.3f, 10, true);
        var never = Caught(0.3f, 999, true);
        Assert.Less(late.drop, RopeRound.Second);
        Assert.AreEqual(RopeRound.Second, never.drop, 0.01f);
        Assert.Greater(late.heat, Caught(0.3f, 0, true).heat);
    }

    [Test]
    public void FeetSlideUnlessOneIsBraced()
    {
        Assert.Less(Caught(0.3f, 0, false).back, 1f);
        Assert.Greater(Caught(0.3f, 0, true).back, 1.1f);
        Assert.Greater(Caught(0.3f, 0, false, 2f, 1.6f, 2.4f).back, 1.8f);
    }

    [Test]
    public void AnEdgeAndAPostTakeTheirShare()
    {
        float hers = RopeRound.Her * HeldRope.Gravity, inHands = HeldRope.InHands(hers, 2f, 0f);
        Assert.That(inHands, Is.InRange(290f, 340f));
        Assert.Less(HeldRope.InHands(hers, 2f, 3.14f), 0.3f * inHands);
        Assert.Less(inHands, HeldRope.TwoHold * (1f - HeldRope.BurnLoosens));
        Assert.Greater(inHands, HeldRope.OneDrags);
    }

    [Test]
    public void WalkingRoundThePostWindsAndUnwindsTheRope()
    {
        float wound = 0f, back = 2.2f, aside = 0.2f;
        void To(float b, float a)
        {
            for (int i = 1; i <= 40; i++)
            {
                float nb = back + (b - back) / (41 - i), na = aside + (a - aside) / (41 - i);
                wound = HeldRope.Wound(wound, back, aside, nb, na, 2f);
                (back, aside) = (nb, na);
            }
        }
        To(2.2f, 0.6f);
        Assert.AreEqual(0f, wound);
        To(2.2f, 2.4f);
        float once = Math.Abs(wound);
        Assert.Greater(once, 0.4f);
        To(0.8f, 2f);
        Assert.Greater(Math.Abs(wound), 1.5f);
        To(2.2f, 2.4f);
        To(2.2f, 0.2f);
        Assert.AreEqual(0f, wound);
    }

    [Test]
    public void TheGustIsAtTheNetsSecondsBeforeItIsHere()
    {
        var g = new RidgeGust();
        g.Begin();
        float nets = -1f, here = -1f, over = -1f;
        for (float t = 0f; t < 30f; t += Dt)
        {
            g.Step(Dt);
            if (nets < 0f && g.At(-54f) > 0.5f) nets = t;
            if (here < 0f && g.Here > 0.5f) here = t;
            if (here > 0f && over < 0f && g.Here <= 0f) over = t;
        }
        Assert.Greater(here - nets, 4.5f);
        Assert.That(over - here, Is.InRange(2f, 6f));
        Assert.AreEqual(1, g.many);
    }

    [Test]
    public void TwoOnTheRopeShareItAndNeitherSlides()
    {
        var r = new RopeRound { stage = RopeStage.Slips, lifts = 2, outBy = RopeRound.BeamEnd, since = RopeRound.CreaksFor };
        var one = new RopeHolder { id = 1, left = true, right = true, leans = true, back = 1.4f };
        var two = new RopeHolder { id = 2, left = true, right = true, leans = true, back = 2.6f };
        r.holders.Add(one);
        r.holders.Add(two);
        r.paid = r.Path + 0.4f;
        for (int i = 0; i < 120; i++)
        {
            r.Step(Dt);
            one.back -= one.slides * Dt;
            two.back -= two.slides * Dt;
        }
        Assert.Less(r.drop, 1.1f);
        Assert.Less(one.heat, 30f);
        Assert.Greater(one.back, 1.3f);
    }

    [Test]
    public void AFriendGoesOutInHerStead()
    {
        var r = new RopeRound { friends = 1 };
        var hand = new Hand { braces = true, reacts = 0.8f };
        RopeHolder h = null;
        for (float t = 0f; t < 420f && r.stage != RopeStage.Done; t += Dt)
        {
            if (r.stage == RopeStage.Offers && h == null) h = r.Takes(1);
            if (r.stage == RopeStage.Looks && r.since > 3f) Assert.IsTrue(r.GoesOut(2));
            hand.Plays(r, h, Dt);
            r.crouches = r.gust.Coming;
            r.go = r.stage == RopeStage.Returns ? -1f : 1f;
            r.handsOn = r.stage is RopeStage.Goes or RopeStage.Leans && !r.gust.Coming;
            if (r.stage == RopeStage.Goes && r.Slack < 0.05f && r.word != 2) r.Pulls(2);
            r.Step(Dt);
            if (h != null) h.back = Math.Max(0.35f, h.back - h.slides * Dt);
        }
        Assert.AreEqual(RopeStage.Done, r.stage);
        Assert.AreEqual(2, r.outer);
        Assert.IsNull(r.Takes(2));
        Assert.That(r.now, Is.InRange(60f, 300f));
    }

    [Test]
    public void HerPlaceIsToBeHadUntilSheIsOnTheBeam()
    {
        RopeRound At(float outBy)
        {
            var r = new RopeRound { friends = 1 };
            var hand = new Hand();
            RopeHolder h = null;
            for (float t = 0f; t < 60f && !(r.stage == RopeStage.Goes && r.outBy >= outBy); t += Dt)
            {
                if (r.stage == RopeStage.Offers && h == null) h = r.Takes(1);
                hand.Plays(r, h, Dt);
                r.Step(Dt);
            }
            return r;
        }
        var early = At(-0.5f);
        Assert.IsTrue(early.GoesOut(2));
        Assert.AreEqual(RopeRound.Boards, early.outBy);
        Assert.IsFalse(At(0.2f).GoesOut(2));
    }

    [Test]
    public void WhatIsToldIsWhatIsHeard()
    {
        var r = Played(new Hand(), 70f);
        var other = new RopeRound();
        other.Hears(r.Told());
        CollectionAssert.AreEqual(r.Told(), other.Told());
        Assert.AreEqual(r.gust.Here, other.gust.Here);
    }
}
