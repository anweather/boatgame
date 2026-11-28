using NUnit.Framework;
using UnityEngine;

// Hurrying a passage (B131) without Play mode: every player aboard sitting eases the game up to its top speed; standing, leaving or a reason drops it within a second; a reason holds it until the crew stands and sits again; land ahead within the safe distance at the boat's speed; tipping; dawn and dusk passing without a stop while every other reason still stops it and four times stays the top (C67); how it shows (B176): the wake and the wind lines stretch and the sound lifts a little, from the multiplier alone; and a seated body's stroke goes at the plain pace hurried and catches up without a jump after (B220).
public class HurryTests
{
    static void Run(Hurry h, int aboard, int seated, Hurry.Why why, float seconds)
    {
        for (float t = 0f; t < seconds - 1e-4f; t += 0.05f) h.Step(2, aboard, seated, why, 0.05f);
    }

    [Test]
    public void EveryoneSittingEasesUpToTheTop()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 1f);
        Assert.That(h.Times, Is.GreaterThan(1.5f).And.LessThan(Hurry.Top));
        Run(h, 2, 2, Hurry.Why.None, Hurry.Rises);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void NobodyAboardOrOneStandingNeverHurries()
    {
        var h = new Hurry();
        Run(h, 0, 0, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
        Run(h, 2, 1, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
    }

    [Test]
    public void StandingDropsItWithinASecond()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Run(h, 2, 1, Hurry.Why.None, Hurry.Falls);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Standing, h.Stopped);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        Run(h, 1, 1, Hurry.Why.None, Hurry.Falls);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Left, h.Stopped);
    }

    [Test]
    public void AReasonHoldsItUntilTheCrewStandsAndSitsAgain()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        bool stopped = false;
        for (float t = 0f; t < Hurry.Falls + 0.01f; t += 0.05f) stopped |= h.Step(2, 2, 2, Hurry.Why.Warning, 0.05f);
        Assert.IsTrue(stopped);
        Assert.AreEqual(1f, h.Times);
        Assert.AreEqual(Hurry.Why.Warning, h.Stopped);
        Run(h, 2, 2, Hurry.Why.None, 10f);
        Assert.AreEqual(1f, h.Times);
        Assert.IsTrue(h.Held);
        Run(h, 2, 1, Hurry.Why.None, 0.5f);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void LandAheadWithinTheSafeDistance()
    {
        float Shore(Vector2 p) => p.x > 300f ? 1f : -20f;
        Assert.IsTrue(Hurry.LandAhead(Shore, Vector2.zero, Vector2.right, 3f));
        Assert.IsFalse(Hurry.LandAhead(Shore, Vector2.zero, Vector2.right, 1f));
        Assert.IsFalse(Hurry.LandAhead(Shore, Vector2.zero, Vector2.left, 3f));
        Assert.IsTrue(Hurry.LandAhead(p => p.x > 100f ? -1f : -20f, Vector2.zero, Vector2.right, 0f));
    }

    [Test]
    public void TippingIsAReasonAndTheLightTurningIsSeen()
    {
        Assert.IsTrue(Hurry.Tipped(25f));
        Assert.IsFalse(Hurry.Tipped(10f));
        Assert.IsTrue(Hurry.LightTurns(5.9f, 6.01f));
        Assert.IsTrue(Hurry.LightTurns(17.99f, 18.2f));
        Assert.IsFalse(Hurry.LightTurns(12f, 12.5f));
        Assert.IsFalse(Hurry.LightTurns(23.9f, 0.1f));
        Assert.IsFalse(Hurry.LightTurns(-1f, 6.5f));
    }

    [Test]
    public void DawnAndDuskPassWithoutStoppingAHurriedPassage()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        bool stopped = false;
        for (float t = 0f; t < 10f; t += 0.05f) stopped |= h.Step(2, 2, 2, Hurry.Why.Light, 0.05f);
        Assert.IsFalse(stopped);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        Assert.AreEqual(Hurry.Why.None, h.Stopped);
        Assert.IsFalse(h.Held);
        Assert.IsFalse(Hurry.StopsFor(Hurry.Why.Light));
        Assert.IsFalse(Hurry.StopsFor(Hurry.Why.None));
    }

    [Test]
    public void EveryOtherReasonStillStopsItAndFourTimesStaysTheTop()
    {
        Assert.AreEqual(4f, Hurry.Top);
        foreach (var why in new[] { Hurry.Why.Warning, Hurry.Why.Land, Hurry.Why.Touched, Hurry.Why.Tipped, Hurry.Why.Water })
        {
            var h = new Hurry();
            Run(h, 2, 2, Hurry.Why.None, 6f);
            Assert.AreEqual(Hurry.Top, h.Times, 1e-4f, $"{why}");
            Run(h, 2, 2, why, Hurry.Falls + 0.05f);
            Assert.AreEqual(1f, h.Times, $"{why}");
            Assert.AreEqual(why, h.Stopped);
            Assert.IsTrue(h.Held, $"{why}");
            Assert.IsTrue(Hurry.StopsFor(why), $"{why}");
        }
    }

    [Test]
    public void TheHurryShowsInTheWakeTheWindLinesAndThePitch()
    {
        Assert.AreEqual(1f, Hurry.Stretch(1f));
        Assert.AreEqual(1f, Hurry.Lift(1f));
        Assert.AreEqual(1f, Hurry.Stretch(0.5f));
        Assert.AreEqual(1f, Hurry.Lift(0.5f));
        Assert.Greater(Hurry.Stretch(2f), 1f);
        Assert.Less(Hurry.Stretch(2f), Hurry.Stretch(Hurry.Top));
        Assert.AreEqual(2.5f, Hurry.Stretch(Hurry.Top), 1e-4f);
        Assert.That(Hurry.Lift(Hurry.Top), Is.GreaterThan(1.05f).And.LessThan(1.2f));
        Assert.LessOrEqual(Hurry.Lift(100f), Hurry.MostLift);
    }

    [Test]
    public void FramesThatCarryTooMuchOfTheWorldEaseTheTopDownUntilTheCrewStands()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        Assert.AreEqual(Hurry.Top - Hurry.EasesBy, h.Most, 1e-4f);
        Run(h, 2, 2, Hurry.Why.None, 10f);
        Assert.AreEqual(h.Most, h.Times, 1e-4f);
        Assert.IsTrue(h.Hurrying);
        Assert.AreEqual(Hurry.Why.None, h.Stopped);
        Run(h, 2, 1, Hurry.Why.None, 2f);
        Run(h, 2, 2, Hurry.Why.None, 6f);
        Assert.AreEqual(Hurry.Top, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test, Category("Smoke")]
    public void OneHitchDoesNotEaseIt()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        h.Step(2, 2, 2, Hurry.Why.None, 0.4f);
        Run(h, 2, 2, Hurry.Why.None, 2f);
        Assert.AreEqual(Hurry.Top, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Top, h.Times, 1e-4f);
    }

    [Test]
    public void SlowFramesNeverEaseItUnderTheLeast()
    {
        var h = new Hurry();
        Run(h, 2, 2, Hurry.Why.None, 6f);
        for (int i = 0; i < 200; i++) h.Step(2, 2, 2, Hurry.Why.None, 0.3f);
        Assert.AreEqual(Hurry.Least, h.Most, 1e-4f);
        Assert.AreEqual(Hurry.Least, h.Times, 1e-4f);
    }

    const float Frame = 1f / 30f;

    static float Wrapped(float d) => Mathf.Repeat(d + 0.5f, 1f) - 0.5f;

    [Test]
    public void HurriedABodyStrokesAtThePlainPace()
    {
        float live = 0f, behind = 0f, shownWent = 0f, liveWent = 0f;
        for (float t = 0f; t < 3f - 1e-4f; t += Frame)
        {
            float step = Frame * Hurry.Top, shownWas = live - behind;
            live = Mathf.Repeat(live + step, 1f);
            behind = Hurry.Behind(behind, step, 1f, Hurry.Top, Frame);
            shownWent += Wrapped(live - behind - shownWas);
            liveWent += step;
        }
        Assert.AreEqual(12f, liveWent, 0.01f);
        Assert.AreEqual(3f, shownWent, 0.01f);
    }

    [Test]
    public void StandingFromTheHurryCatchesUpWithoutAJump()
    {
        var h = new Hurry();
        float live = 0f, behind = 0f, most = 0f;
        for (int i = 0; i < 600; i++)
        {
            bool seated = i < 300;
            h.Step(1, 1, seated ? 1 : 0, Hurry.Why.None, Frame);
            float step = Frame * h.Times, shownWas = live - behind;
            live = Mathf.Repeat(live + step, 1f);
            behind = Hurry.Behind(behind, step, 1f, seated ? h.Times : 1f, Frame);
            if (i > 0) most = Mathf.Max(most, Mathf.Abs(Wrapped(live - behind - shownWas)));
        }
        Assert.That(most, Is.LessThan(Frame * Hurry.Top + 0.04f));
        Assert.That(Mathf.Abs(behind), Is.LessThan(1e-3f));
    }

    [Test]
    public void NeverHurriedTheBodyKeepsTheLivePace()
    {
        float behind = 0f;
        for (int i = 0; i < 100; i++) behind = Hurry.Behind(behind, Frame, 1f, 1f, Frame);
        Assert.AreEqual(0f, behind);
        Assert.AreEqual(1f, Hurry.BodyPace(1f));
        Assert.AreEqual(0.25f, Hurry.BodyPace(4f));
    }
}
