// The autopilot peg's plan (B253, PegPlan): it puts the tiller toward the heading it holds, eases it as the boat swings toward it, and finds land within 100 m but not past it.
using NUnit.Framework;
using UnityEngine;

public class PegTests
{
    [Test]
    public void ItSteersTowardItsHeadingTheShortWayRound()
    {
        Assert.That(PegPlan.Steer(10f, 350f, 0f), Is.GreaterThan(0f), "20 degrees to starboard of 350 is 10");
        Assert.That(PegPlan.Steer(350f, 10f, 0f), Is.LessThan(0f));
        Assert.AreEqual(0f, PegPlan.Steer(90f, 90f, 0f), 1e-5f);
        Assert.AreEqual(1f, PegPlan.Steer(180f, 0f, 0f), 1e-5f, "far off, the tiller hard over");
    }

    [Test]
    public void ItEasesTheTillerAsTheBoatSwingsBack()
    {
        Assert.That(PegPlan.Steer(100f, 90f, 20f), Is.LessThan(PegPlan.Steer(100f, 90f, 0f)));
    }

    [Test]
    public void ItFindsLandWithinAHundredMetresAndNotPast()
    {
        static float Shore(Vector2 p) => p.x > 0f ? 1f : -5f;
        Assert.IsTrue(PegPlan.LandNear(new Vector2(-90f, 0f), Shore, 0f));
        Assert.IsFalse(PegPlan.LandNear(new Vector2(-110f, 0f), Shore, 0f));
        Assert.IsFalse(PegPlan.LandNear(new Vector2(-50f, 0f), _ => -5f, 0f), "open sea");
    }

    [Test]
    public void TheHeadingIsTheCompass()
    {
        Assert.AreEqual(0f, PegPlan.Heading(new Vector3(0f, 0f, 1f)), 1e-4f);
        Assert.AreEqual(90f, PegPlan.Heading(new Vector3(1f, 0f, 0f)), 1e-4f);
        Assert.AreEqual(270f, PegPlan.Heading(new Vector3(-1f, 0f, 0f)), 1e-4f);
    }

    [Test]
    public void HandsTurningHerFromTheOarsTakeTheCourseOnlyWhenItIsAskedFor()
    {
        Assert.IsFalse(PegPlan.OarsTakeIt, "off unless started with " + PegPlan.OarsFlag);
        Assert.IsTrue(PegPlan.SteeredFromTheOars(1f, -1f), "one side pulls, the other backs");
        Assert.IsTrue(PegPlan.SteeredFromTheOars(1f, 0.4f));
        Assert.IsFalse(PegPlan.SteeredFromTheOars(1f, 1f), "a straight stroke leaves the course to her crew");
        Assert.IsFalse(PegPlan.SteeredFromTheOars(-1f, -1f), "and so does backing water");
    }
}
