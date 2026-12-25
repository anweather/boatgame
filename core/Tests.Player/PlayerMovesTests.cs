using NUnit.Framework;
using UnityEngine;

// The player's moves as plain sums (R47): a fall gains speed to its most, the breath runs out under water and comes back above it, a climb up a hull is slower in a strong wind and slips back when not hauled, the eyes aboard spring back after a slam, the view widens only past a walking pace, and the edge of a hull holds the feet in.
public class PlayerMovesTests
{
    [Test]
    public void AFallGainsSpeedToItsMost()
    {
        Assert.That(SailorSums.Fallen(0f, 0.1f), Is.EqualTo(-SailorSums.Gravity * 0.1f).Within(1e-6f));
        Assert.That(SailorSums.Fallen(-13.9f, 1f), Is.EqualTo(SailorSums.FallsAtMost));
    }

    [Test]
    public void TheBreathRunsOutUnderAndComesBackAbove()
    {
        Assert.That(SailorSums.Breathed(1f, 1f, 1f, 10f), Is.EqualTo(0.9f).Within(1e-6f));
        Assert.That(SailorSums.Breathed(0.5f, 0f, 3f, 10f), Is.EqualTo(1f));
        Assert.That(SailorSums.Breathed(0.01f, 1f, 1f, 10f), Is.EqualTo(0f));
    }

    [Test]
    public void AClimbUpAHullIsSlowerInWindAndSlipsBackWhenNotHauled()
    {
        float calm = SailorDeeds.ClimbNeeds(false, 1f, 2f, 0f), windy = SailorDeeds.ClimbNeeds(false, 1f, 2f, 4f);
        Assert.That(windy, Is.EqualTo(calm * 2f));
        Assert.That(SailorDeeds.Climbed(0.5f, true, 1f, 2f), Is.EqualTo(1f));
        Assert.That(SailorDeeds.Climbed(0.5f, false, 1f, 2f), Is.EqualTo(0f));
        Assert.That(SailorDeeds.Hauling(new[] { true, true }, new Vector2(0f, 1f)), Is.True);
        Assert.That(SailorDeeds.Hauling(new[] { true, false }, new Vector2(0f, 1f)), Is.False);
    }

    [Test]
    public void TheEyesSpringBackAfterASlam()
    {
        float dip = 0f, speed = -AboardSums.SlamJolt(10f, 0.22f);
        Assert.That(speed, Is.EqualTo(-AboardSums.SlamAtMost * 0.22f).Within(1e-6f));
        float lowest = 0f;
        for (int i = 0; i < 200; i++)
        {
            AboardSums.Spring(ref dip, ref speed, 0.02f);
            lowest = Mathf.Min(lowest, dip);
        }
        Assert.That(lowest, Is.LessThan(-0.03f));
        Assert.That(Mathf.Abs(dip), Is.LessThan(0.01f));
        Assert.That(AboardSums.EyesUp(1.5f, 0f, -1f, 0f), Is.EqualTo(1.5f + AboardSums.DipLowest));
    }

    [Test]
    public void TheViewWidensOnlyPastAWalkingPace()
    {
        Assert.That(AboardSums.Widened(60f, 60f, new Vector3(2f, 5f, 0f), 0.9f, 1f), Is.EqualTo(60f));
        Assert.That(AboardSums.Widened(60f, 60f, new Vector3(5f, 0f, 0f), 0.9f, 1000f), Is.EqualTo(61.8f).Within(1e-3f));
    }

    [Test]
    public void TheHullsEdgeHoldsTheFeetIn()
    {
        Assert.That(AboardSums.Across(2f, 0.5f), Is.EqualTo(0.5f));
        Assert.That(SailorDeeds.WithinLength(10f, 5f), Is.EqualTo(2.1f).Within(1e-6f));
        Assert.That(SailorDeeds.WithinWidth(-3f, 1f, true), Is.EqualTo(-0.9f).Within(1e-6f));
        Assert.That(AboardSums.OnBoard(4f, 1f, new Vector3(0.5f, 0f, 1.9f)), Is.True);
        Assert.That(AboardSums.OnBoard(4f, 1f, new Vector3(1.5f, 0f, 0f)), Is.False);
        Assert.That(AboardSums.GripsAt(3f, 2), Is.EqualTo(1.5f));
        Assert.That(float.IsNaN(AboardSums.GripsAt(3f, 0)), Is.True);
    }

    [Test]
    public void AJumpGoesWhereTheMoveSaysOrAhead()
    {
        Assert.That(AboardSums.JumpWay(0f, Vector2.zero), Is.EqualTo(Vector3.forward));
        var way = AboardSums.JumpWay(90f, Vector2.zero);
        Assert.That(way.x, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(AboardSums.Heading(Vector3.right), Is.EqualTo(90f).Within(1e-4f));
        Assert.That(AboardSums.Heading(Vector3.up), Is.EqualTo(0f));
    }

    [Test]
    public void TheHarpoonGunsTriggerIsTheOtherHand()
    {
        Assert.That(AboardSums.GunHand(false, true), Is.EqualTo(1));
        Assert.That(AboardSums.GunHand(false, false), Is.EqualTo(-1));
        Assert.That(AboardSums.Trigger(1, new[] { true, false }, true), Is.True);
        Assert.That(AboardSums.Trigger(-1, new[] { true, true }, true), Is.False);
    }

    [Test]
    public void ABlowsStaggerIsForgottenAndItsLineSaysWhy()
    {
        Assert.That(SailorDeeds.StaggerForgotten(10.0, 0.0), Is.EqualTo(10.0 > PlayerBlows.StaggerFor * 5f));
        StringAssert.Contains("players cannot hurt players", SailorDeeds.Blow(50f, 1f, false, false, 1, 2));
        StringAssert.Contains("knocked down", SailorDeeds.Blow(50f, 1f, true, true, 1, 2));
        Assert.That(SailorDeeds.Knock(2.25f), Is.EqualTo("KNOCK down for 2.3 s").Or.EqualTo("KNOCK down for 2.2 s"));
    }

    [Test]
    public void TheHandsDigOnlyWhenFree()
    {
        Assert.That(SailorDeeds.HandsFreeForSand(Rest.Pose.Sitting, false, false, false, false, 0, false, false, false), Is.True);
        Assert.That(SailorDeeds.HandsFreeForSand(Rest.Pose.Up, false, false, false, false, 0, false, false, false), Is.False);
        Assert.That(SailorDeeds.HandsFreeForSand(Rest.Pose.Crouched, false, false, false, false, 0, false, false, true), Is.False);
    }

    [Test]
    public void AHiddenBodyStillCastsItsShadow()
    {
        Assert.That(SailorDeeds.CastsShadowOnly(false, false, out bool off), Is.True);
        Assert.That(off, Is.False);
        Assert.That(SailorDeeds.CastsShadowOnly(false, true, out off), Is.False);
        Assert.That(off, Is.True);
        Assert.That(SailorDeeds.CastsShadowOnly(true, false, out off), Is.False);
        Assert.That(off, Is.False);
    }

    [Test]
    public void AViewRolledByTheStrokeComesLevelWithNoHopWhenOneTakesOff()
    {
        float seen = SailorSums.Roll(false, 0f, true, Mathf.PI * 0.5f / 1.1f), was = seen;
        Assert.That(seen, Is.EqualTo(1.2f).Within(1e-3f));
        for (int frame = 0; frame < 60; frame++, was = seen)
        {
            seen = SailorSums.RollSeen(seen, SailorSums.Roll(true, 0f, false, 0f), 1f / 60f);
            Assert.That(was - seen, Is.InRange(0f, 0.17f), $"frame {frame}");
        }
        Assert.That(seen, Is.LessThan(0.01f));
    }
}
