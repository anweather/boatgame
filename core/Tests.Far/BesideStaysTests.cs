using NUnit.Framework;
using UnityEngine;

// A great city's skyline over its shown island (#1820, BesideStays): it stays whole while the city there is not, goes within two seconds once it is, never sooner than the far shape, and neither covers a city that stood first nor waits for ever for one that never comes; its lamps and the city's own never add up to more than one.
public class BesideStaysTests
{
    const float Frame = 0.05f;

    static BesideStays Seen(bool fromAfar = true)
    {
        var s = new BesideStays();
        if (fromAfar) s.Step(false, 1f, 0f, Frame);
        return s;
    }

    static void For(BesideStays s, float seconds, float farLeft, float standing)
    {
        for (float t = 0f; t < seconds; t += Frame) s.Step(true, farLeft, standing, Frame);
    }

    [Test]
    public void ItStaysWholeOverABareIslandAndGoesOnceTheCityIsWhole()
    {
        var s = Seen();
        For(s, 60f, 0f, 0f);
        Assert.That(s.Left, Is.EqualTo(1f));
        Assert.That(s.Lights, Is.EqualTo(1f));
        For(s, 8f, 0f, 0.6f);
        Assert.That(s.Left, Is.EqualTo(1f), "the city comes in nearest first, so its far side still stands by the skyline");
        s.Step(true, 0f, 1f, Frame);
        Assert.That(s.Left, Is.InRange(0.9f, 0.99f), "by degrees, not in a frame");
        For(s, BesideStays.Fades, 0f, 1f);
        Assert.That(s.Left, Is.Zero);
    }

    [Test]
    public void ItIsNeverGoneSoonerThanTheFarShape()
    {
        var s = Seen();
        For(s, 10f, 0.7f, 1f);
        Assert.That(s.Left, Is.EqualTo(0.7f).Within(1e-5f));
    }

    [Test]
    public void ALampIsNeverLitTwice()
    {
        var s = Seen();
        for (float standing = 0f; standing <= 1f; standing += 0.02f)
        {
            s.Step(true, 0.9f, standing, Frame);
            Assert.That(s.Lights + standing, Is.LessThanOrEqualTo(1f + 1e-5f), $"the city {standing:0.00} drawn");
        }
        s.Step(true, 0.9f, 1f, Frame);
        Assert.That(s.Lights, Is.Zero);
    }

    [Test]
    public void ASkylineThatComesLateNeverCoversACityThatStands()
    {
        var s = Seen(false);
        For(s, 5f, 0f, 1f);
        Assert.That(s.Left, Is.Zero, "a save loaded in the city: its skyline is made after it stands");
    }

    [Test]
    public void ASkylineThatComesLateToABareIslandComesInByDegrees()
    {
        var s = Seen(false);
        s.Step(true, 0f, 0f, Frame);
        Assert.That(s.Left, Is.InRange(0.01f, 0.1f));
        For(s, BesideStays.Fades, 0f, 0f);
        Assert.That(s.Left, Is.EqualTo(1f));
    }

    [Test]
    public void ACityThatNeverStandsIsNotWaitedForForEver()
    {
        var s = Seen();
        For(s, BesideStays.Longest - 5f, 0f, 0f);
        Assert.That(s.Left, Is.EqualTo(1f));
        For(s, 5f + 2f * BesideStays.Fades, 0f, 0f);
        Assert.That(s.Left, Is.Zero);
    }

    [Test]
    public void ACityLetGoAndLaidAgainIsWaitedForAgain()
    {
        var s = Seen();
        For(s, 10f, 0f, 1f);
        Assert.That(s.Left, Is.Zero);
        s.Step(false, 1f, 0f, Frame);
        Assert.That(s.Left, Is.EqualTo(1f), "sailed off and seen from afar again");
        For(s, 30f, 0f, 0f);
        Assert.That(s.Left, Is.EqualTo(1f));
    }

    [Test]
    public void NobodyStandsAmongItsCrossedWalls()
    {
        var buildings = new[] { new Vector2(0f, 0f), new Vector2(300f, 0f) };
        Assert.That(BesideStays.TooClose(buildings, new Vector2(350f, 0f)), Is.True, "in the street");
        Assert.That(BesideStays.TooClose(buildings, new Vector2(300f, -510f)), Is.False, "where the testing jump puts the raft");
    }

    [Test]
    public void AnIslandNotYetSeenLeavesItAsItWas()
    {
        var s = Seen();
        for (int i = 0; i < 400; i++) s.Step(false, 1f, 0f, Frame);
        Assert.That(s.Left, Is.EqualTo(1f), "handed over in slices, none of it seen");
        For(s, 30f, 0f, 0f);
        Assert.That(s.Left, Is.EqualTo(1f), "the island is seen whole at once and its city does not stand");
    }

    [TestCase(false, false, 0, 0, 0f, TestName = "NotLaid")]
    [TestCase(true, false, 0, 0, 0f, TestName = "LaidAndNothingOfItShown")]
    [TestCase(true, false, 48, 96, 0.5f, TestName = "HalfOfItShown")]
    [TestCase(true, true, 0, 0, 1f, TestName = "Whole")]
    public void HowMuchOfItStands(bool drawn, bool whole, int shown, int all, float standing) =>
        Assert.That(BesideStays.Standing(drawn, whole, shown, all), Is.EqualTo(standing));
}
