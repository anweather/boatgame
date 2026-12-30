// The testing jump into a great city's waters waits until the city is drawn whole and no longer than a sensible time (#1820, SailInWait), at a stop off the island's own edge where the island is already drawn as itself.
using NUnit.Framework;

public class SailInWaitTests
{
    [TestCase(false, false, 0f, SailInWait.Now.Waits, TestName = "ItWaitsWhileTheCityIsMade")]
    [TestCase(false, false, SailInWait.Longest - 1f, SailInWait.Now.Waits, TestName = "AlsoForASlowOne")]
    [TestCase(true, false, 0f, SailInWait.Now.Sails, TestName = "ItSailsAtOnceToACityThatStands")]
    [TestCase(true, false, SailInWait.Longest + 1f, SailInWait.Now.Sails, TestName = "AndToOneThatStandsAtTheLastMoment")]
    [TestCase(false, false, SailInWait.Longest, SailInWait.Now.GivesUp, TestName = "ItGivesUpInTheEnd")]
    [TestCase(false, true, 0f, SailInWait.Now.GivesUp, TestName = "ItGivesUpAtOnceWhereNoCityIsPlanned")]
    public void WhatTheWaitDoes(bool drawnWhole, bool noCityThere, float waited, SailInWait.Now then) =>
        Assert.That(SailInWait.After(drawnWhole, noCityThere, waited), Is.EqualTo(then));

    [TestCase(600f)]
    [TestCase(1700f)]
    [TestCase(2712f)]
    [TestCase(4000f)]
    public void TheStopIsOffTheIslandAndInsideTheLineItIsShownFrom(float half)
    {
        var plan = new IslandSeen(new IslandPlan { half = half });
        float off = SailInWait.Off(Reach.NearWithin(plan));
        Assert.That(off, Is.GreaterThan(half + 100f), "in the water off its edge");
        Assert.That(Reach.FarLeft(plan, Reach.Away(UnityEngine.Vector2.zero, new UnityEngine.Vector2(off, 0f), 3f)), Is.Zero, "nothing of its far shape is left there");
    }

    [Test]
    public void TheWordsNameTheCity()
    {
        Assert.That(SailInWait.Words("Rik"), Is.EqualTo("Rik is being made"));
        Assert.That(SailInWait.GivenUp("Rik"), Does.StartWith("Rik "));
        Assert.That(SailInWait.Words(null), Does.StartWith("The city "));
    }
}
