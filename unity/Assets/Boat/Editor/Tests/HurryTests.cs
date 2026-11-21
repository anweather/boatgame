using NUnit.Framework;
using UnityEngine;

// Hurrying a passage (B131) without Play mode: every player aboard sitting eases the game up to its top speed; standing, leaving or a reason drops it within a second; a reason holds it until the crew stands and sits again; land ahead within the safe distance at the boat's speed; tipping; dawn and dusk; how it shows (B176): the wake and the wind lines stretch and the sound lifts a little, from the multiplier alone.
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
    public void TippingAndTheLightTurningAreReasons()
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

    [Test]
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
}
