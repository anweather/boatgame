// Time that runs by when everybody sits, wherever each is (#1667): who asks and who only looks (SittingAsks), the pace decided in one place for a crew at sea, ashore or parted (SitTogether), and what each of them is told (SitAsked).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SitTogetherTests
{
    const float Frame = 1f / 60f;
    const Hurry.Why Calm = Hurry.Why.None;
    const PassingTime.Why Quiet = PassingTime.Why.None;

    static bool Sits(SittingAsks a, float seconds, float turnsBy = 0f, bool lies = false)
    {
        for (float t = 0f; t < seconds; t += Frame) a.Step(true, lies, turnsBy * t, 0f, Frame);
        return a.Asks;
    }

    [Test]
    public void SittingStillAsksAndLookingAboutDoesNot()
    {
        Assert.IsFalse(Sits(new SittingAsks(), SittingAsks.StillFor - 0.5f));
        Assert.IsTrue(Sits(new SittingAsks(), SittingAsks.StillFor + 0.5f));
        Assert.IsFalse(Sits(new SittingAsks(), 60f, 20f), "a minute of looking round");
        Assert.IsTrue(Sits(new SittingAsks(), SittingAsks.LiesFor + 0.2f, 20f, true), "lying back is asking, whatever one looks at");
    }

    [Test]
    public void ALookAroundTakesItBackAndTheNextTimeWaitsLonger()
    {
        var a = new SittingAsks();
        Assert.IsTrue(Sits(a, SittingAsks.StillFor + 1f));
        a.Step(true, false, 40f, 0f, Frame);
        Assert.IsFalse(a.Asks);
        for (float t = 0f; t < SittingAsks.StillFor * 2f - 0.5f; t += Frame) a.Step(true, false, 40f, 0f, Frame);
        Assert.IsFalse(a.Asks);
        for (float t = 0f; t < SittingAsks.TakesBackWithin + 1f; t += Frame) a.Step(true, false, 40f, 0f, Frame);
        Assert.IsTrue(a.Asks);
        for (float t = 0f; t < 3f; t += Frame) a.Step(true, false, 40f, 0f, Frame);
        a.Step(true, false, 120f, 0f, Frame);
        Assert.IsTrue(a.Asks, "once it runs one may look where one likes");
        a.Step(false, false, 120f, 0f, Frame);
        Assert.IsFalse(a.Asks);
    }

    [Test]
    public void SittingAtAFriendsAskingAsksAtOnce()
    {
        var a = new SittingAsks();
        a.Answers();
        for (int i = 0; i < 30; i++) a.Step(false, false, 0f, 0f, Frame);
        Assert.IsTrue(a.Step(true, false, 0f, 0f, Frame));
        a.Step(true, false, 90f, 0f, Frame);
        Assert.IsTrue(a.Asks);
    }

    [Test]
    public void ASailThatWasThereAlreadyDoesNotWakeTheSleeperAndOneThatComesDoes()
    {
        var a = new SittingAsks();
        for (int k = 0; k < 40; k++) a.Step(true, true, 0f, 0f, 0.1f);
        Assert.IsTrue(a.Asks);
        Assert.IsFalse(a.SailComes(80f), "it lay there as one lay down");
        Assert.IsFalse(a.SailComes(90f));
        Assert.IsFalse(a.SailComes(400f));
        Assert.IsTrue(a.SailComes(150f), "one that comes");
        a.Step(false, false, 0f, 0f, 0.1f);
        Assert.IsFalse(a.SailComes(150f), "the next time one lies down it is there already");
    }

    [Test]
    public void SomethingThatComesRousesOneUntilOneSitsDownAgain()
    {
        var a = new SittingAsks();
        Sits(a, SittingAsks.StillFor + 5f);
        a.Rouses();
        Assert.IsFalse(Sits(a, 60f), "still sitting, looking at what came");
        Assert.IsTrue(a.Roused);
        a.Step(false, false, 0f, 0f, Frame);
        Assert.IsTrue(Sits(a, SittingAsks.StillFor + 0.5f));
    }

    sealed class Crew
    {
        public readonly SitTogether rule = new();
        public double world, mark = 1e9;
        public int players = 2, asking = 2, inBed, underway;
        public Hurry.Why sea = Calm;
        public PassingTime.Why shore = Quiet;
        public float land = float.PositiveInfinity;

        public void Runs(float seconds)
        {
            for (float t = 0f; t < seconds; t += Frame) Once();
        }

        public void Once()
        {
            rule.Seats(players, asking, underway, Frame);
            rule.StepPassage(players, asking, sea, shore, land, HurryAshore.TopFor(true, 1, land, float.PositiveInfinity, 1.7f), Frame);
            float dt = Frame * rule.hurry.Times;
            world = rule.StepAshore(players, asking, inBed, underway, shore, dt, 30f, world, mark);
        }
    }

    [Test]
    public void NobodyIsHurriedWhileOneStands()
    {
        foreach (int underway in new[] { 0, 1 })
        {
            var c = new Crew { asking = 1, underway = underway };
            c.Runs(30f);
            Assert.AreEqual(1f, c.rule.Pace);
            Assert.AreEqual(30.0, c.world, 0.1);
        }
    }

    [Test]
    public void AshoreItRunsAndDeepensAndStopsAtOnce()
    {
        var c = new Crew();
        c.Runs(PassingTime.Rises + 1f);
        Assert.AreEqual(PassingTime.Sitting, c.rule.Pace, 1e-3f);
        Assert.IsFalse(c.rule.hurry.Hurrying, "no boat of theirs is under way: the sea keeps its pace");
        c.Runs(40f);
        Assert.AreEqual(SitTogether.Deepest, c.rule.Pace, 1e-3f);
        c.asking = 1;
        c.Once();
        Assert.AreEqual(1f, c.rule.Pace);
    }

    [Test]
    public void AshoreItStopsAtTheDawnTheyWaitedFor()
    {
        var c = new Crew { mark = 60.0 };
        c.Runs(20f);
        Assert.AreEqual(1f, c.rule.Pace);
        Assert.AreEqual(PassingTime.Why.Light, c.rule.passing.Stopped);
    }

    [Test]
    public void PartedTheyRunTogetherAndLandAKilometreOffStopsItOnce()
    {
        var c = new Crew { underway = 1 };
        c.Runs(6f);
        Assert.AreEqual(Hurry.OpenSea, c.rule.hurry.Times, 1e-3f);
        Assert.IsFalse(c.rule.passing.Passing, "one pace, not two on top of each other");
        c.land = 990f;
        c.Runs(1.2f);
        Assert.AreEqual(1f, c.rule.Pace);
        Assert.AreEqual(Hurry.Why.Land, c.rule.hurry.Stopped);
        c.Runs(10f);
        Assert.AreEqual(1f, c.rule.Pace, "it waits for them");
        c.asking = 1;
        c.Runs(0.5f);
        c.asking = 2;
        c.Runs(6f);
        Assert.AreEqual(Hurry.Top, c.rule.hurry.Times, 1e-3f, "sitting down again goes on, slower");
    }

    [Test]
    public void ALandLeftBehindDoesNotStopTheStart()
    {
        var c = new Crew { underway = 1, land = 400f };
        c.Runs(6f);
        Assert.AreEqual(Hurry.Top, c.rule.hurry.Times, 1e-3f);
    }

    [Test]
    public void ADangerToTheOneAshoreStopsThePassageToo()
    {
        var c = new Crew { underway = 1 };
        c.Runs(6f);
        c.shore = PassingTime.Why.Danger;
        c.Runs(1.2f);
        Assert.AreEqual(1f, c.rule.Pace);
        Assert.AreEqual(Hurry.Why.Ashore, c.rule.hurry.Stopped);
    }

    [Test]
    public void ABoatThatComesLooseStopsThoseAshore()
    {
        var c = new Crew();
        c.Runs(10f);
        c.underway = 1;
        c.Runs(2f);
        Assert.AreEqual(1f, c.rule.Pace);
        Assert.AreEqual(PassingTime.Why.Underway, c.rule.passing.Stopped);
    }

    [Test]
    public void OneWhoJoinsStopsItAndOneWhoLeavesLetsItGoOn()
    {
        var c = new Crew();
        c.Runs(10f);
        double before = c.world;
        c.players = 3;
        c.Once();
        Assert.AreEqual(1f, c.rule.Pace);
        Assert.AreEqual(before + Frame, c.world, 1e-4, "nothing leaps");
        c.players = 2;
        c.Runs(5f);
        Assert.Greater(c.rule.Pace, 3.9f);
    }

    [Test]
    public void ABoatThatLiesStillIsNotUnderWay()
    {
        Assert.IsTrue(SitTogether.UnderWay(false, false, false, 0f));
        Assert.IsFalse(SitTogether.UnderWay(true, false, false, 1f));
        Assert.IsFalse(SitTogether.UnderWay(false, true, false, 1f));
        Assert.IsFalse(SitTogether.UnderWay(false, false, true, 0.1f));
        Assert.IsTrue(SitTogether.UnderWay(false, false, true, 0.8f), "her stone drags");
    }

    [Test]
    public void EachMachineTellsOfItsOwnBoatsAndTheHostTakesThemTogether()
    {
        var mine = new Voyage { underway = true, why = Hurry.Why.Light, top = 8f, landAhead = 4000f };
        var theirs = new Voyage { underway = true, why = Hurry.Why.Touched, top = 4f, landAhead = 730f };
        var both = Voyage.Both(mine, Voyage.From(theirs.Packed()));
        Assert.AreEqual(Hurry.Why.Touched, both.why);
        Assert.AreEqual(4f, both.top);
        Assert.AreEqual(730f, both.landAhead);
        Assert.IsFalse(Voyage.From(Vector4.zero).underway, "a machine that has said nothing yet");
        Assert.AreEqual(Hurry.OpenSea, Voyage.Both(Voyage.None, mine).top, "one ashore tells of no boat");
        Assert.AreEqual(Hurry.OpenSea, Voyage.Both(mine, Voyage.From(Voyage.None.Packed())).top);
    }

    static List<SitAsked.Mate> Mate(bool asks, bool told = false) => new() { new() { id = 1, asks = asks, told = told } };

    static float Shown(SitAsked s, bool asks, bool busy, List<SitAsked.Mate> mates, float seconds, SitAsked.Line line)
    {
        float shown = 0f;
        for (float t = 0f; t < seconds; t += Frame)
        {
            s.Step(asks, busy, mates, Frame);
            if (s.Now == line) shown += Frame;
        }
        return shown;
    }

    [Test]
    public void AFriendsSittingIsSaidOnceAndGoesByItself()
    {
        var s = new SitAsked();
        Assert.AreEqual(SitAsked.Stays + SitAsked.Fades, Shown(s, false, false, Mate(true), 300f, SitAsked.Line.SitToo), 0.1f, "once, however long they sit");
        Assert.IsTrue(s.Told);
        Assert.AreEqual(1, s.About < 0 ? 1 : s.About);
    }

    [Test]
    public void NeverTwiceInAMinute()
    {
        var s = new SitAsked();
        float shown = 0f;
        for (int k = 0; k < 6; k++)
        {
            shown += Shown(s, false, false, Mate(true), 5f, SitAsked.Line.SitToo);
            shown += Shown(s, false, false, Mate(false), 5f, SitAsked.Line.SitToo);
        }
        Assert.Less(shown, SitAsked.Stays + 1f, "a friend up and down six times in a minute");
        Assert.Greater(Shown(s, false, false, Mate(true), 5f, SitAsked.Line.SitToo), 4f, "and after it, again");
    }

    [Test]
    public void ItWaitsWhileTheHandsAreFullInABlow()
    {
        var s = new SitAsked();
        Assert.IsTrue(SitAsked.Busy(false, false, false, false, true, 3.4f));
        Assert.IsFalse(SitAsked.Busy(false, false, false, false, true, 2f));
        Assert.IsTrue(SitAsked.Busy(true, false, false, false, false, 0f));
        Assert.AreEqual(0f, Shown(s, false, true, Mate(true), 30f, SitAsked.Line.SitToo));
        Assert.IsFalse(s.Told, "and the friend sees they were not asked yet");
        Assert.Greater(Shown(s, false, false, Mate(true), 5f, SitAsked.Line.SitToo), 4f);
    }

    [Test]
    public void TheKeyAnswersOnlyWhileItIsAsked()
    {
        var s = new SitAsked();
        Assert.IsFalse(s.Answered(true));
        s.Step(false, false, Mate(true), Frame);
        Assert.IsTrue(s.Answered(true));
        Assert.IsTrue(s.WalkWaits(true, Frame), "a foot still on its way does not stand one up again");
        Assert.IsFalse(s.WalkWaits(false, Frame));
        Assert.IsFalse(s.Answered(true));
    }

    [Test]
    public void OneWhoSitsSeesWhoIsUpAndThenWhoGotUp()
    {
        var s = new SitAsked();
        Assert.AreEqual(SitAsked.Stays, Shown(s, true, false, Mate(false), 20f, SitAsked.Line.StillUp), 0.6f);
        Assert.AreEqual(SitAsked.StaysAgain, Shown(s, true, false, Mate(false, true), 20f, SitAsked.Line.StillUp), 0.6f, "again, when they were asked");
        Assert.AreEqual(0f, Shown(s, true, false, Mate(true), 5f, SitAsked.Line.GotUp));
        Assert.Greater(Shown(s, true, false, Mate(false), 5f, SitAsked.Line.GotUp), 3.5f);
        Assert.AreEqual(0f, Shown(s, true, false, new(), 5f, SitAsked.Line.GotUp), "one who left did not get up");
    }

    [Test]
    public void GettingUpOneselfIsNotAnsweredByAQuestion()
    {
        var s = new SitAsked();
        Shown(s, true, false, Mate(true), 70f, SitAsked.Line.SitToo);
        Assert.AreEqual(0f, Shown(s, false, false, Mate(true), 30f, SitAsked.Line.SitToo));
    }

    [Test]
    public void ItIsOffUnlessAskedFor() => Assert.IsFalse(CommandLine.Has(SitWords.Flag));

    [Test]
    public void TheCodeCarriesItBesideThePose()
    {
        int code = SitWords.Code(Rest.Code(Rest.Pose.Lying, true), true, false);
        Assert.AreEqual(Rest.Pose.Lying, Rest.PoseOf(code));
        Assert.IsTrue(Rest.EdgeOf(code) && SitWords.Asks(code) && !SitWords.Told(code));
        Assert.AreEqual(Rest.Code(Rest.Pose.Sitting, false), SitWords.Code(Rest.Code(Rest.Pose.Sitting, false), false, false), "off, the code is as it was");
    }
}
