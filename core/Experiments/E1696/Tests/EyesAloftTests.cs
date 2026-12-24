// What #1696 rests on: where the eyes aboard are, that every distance is counted from water too thin for her, that her own bow, masts and sails hide what they would, and that a ray meets a box where it should.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class EyesAloftTests
{
    [Test]
    public void TheEyesStandAsHighOverTheWaterAsTheNoteWorkedOut()
    {
        Assert.That(ShipSeen.Over(ShipSeen.EyeOf("wheel")), Is.EqualTo(6.7f).Within(0.1f));
        Assert.That(ShipSeen.Over(ShipSeen.EyeOf("bow")), Is.EqualTo(6.1f).Within(0.1f));
        Assert.That(ShipSeen.Over(ShipSeen.EyeOf("nest")), Is.EqualTo(14.9f).Within(0.1f));
    }

    [Test]
    public void ARayMeetsABoxAheadAndNotOneBesideOrBehind()
    {
        ShipSeen.Block At(float x, float z) => new(new Vector3(x, 0f, z), Vector3.one, Vector3.right, Vector3.up, Vector3.forward);
        Assert.That(At(0f, 5f).Crosses(Vector3.zero, Vector3.forward, 10f), Is.True);
        Assert.That(At(2f, 5f).Crosses(Vector3.zero, Vector3.forward, 10f), Is.False);
        Assert.That(At(0f, -5f).Crosses(Vector3.zero, Vector3.forward, 10f), Is.False);
        Assert.That(At(0f, 15f).Crosses(Vector3.zero, Vector3.forward, 10f), Is.False);
    }

    [Test]
    public void EveryWayInStartsInDeepWaterAndEndsWhereSheWouldTouch()
    {
        foreach (var (name, way) in WaysIn.All())
        {
            Assert.That(way.found, Is.True, name);
            Assert.That(-way.plan.Height(way.lip), Is.LessThanOrEqualTo(Approach.Thin), name);
            for (float off = 1f; off <= 150f; off += 1f) Assert.That(-way.plan.Height(way.Stem(off)), Is.GreaterThan(Approach.Thin), $"{name}, {off} m before");
        }
    }

    [Test]
    public void TheLowSunIsAheadInTheEveningAndBehindInTheMorningOnTheWayIn()
    {
        float yaw = WaysIn.All()[0].way.yaw;
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(yaw, Approach.SunYaw(WaysIn.Evening))), Is.LessThan(1f));
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(yaw + 180f, Approach.SunYaw(WaysIn.Morning))), Is.LessThan(8f));
    }

    [Test]
    public void UnderSailTheNestSeesNoneOfTheWaterAheadAndFurledItSeesMostOfIt()
    {
        var nest = ShipSeen.EyeOf("nest");
        Assert.That(ShipSeen.Share(ShipSeen.Hull, nest, 60f, 25f), Is.GreaterThan(0.7f));
        foreach (float set in new[] { 0.5f, 1f })
            Assert.That(ShipSeen.Share(ShipSeen.Hull.Concat(ShipSeen.Sails(set, 0f)).ToArray(), nest, 60f, 25f), Is.LessThan(0.05f));
    }

    [Test]
    public void DeadAheadTheWheelSeesNoWaterNearerThanAHundredMetres()
    {
        var wheel = ShipSeen.EyeOf("wheel");
        for (float off = 5f; off <= 60f; off += 5f) Assert.That(ShipSeen.Sees(ShipSeen.Hull, wheel, new Vector2(0f, ShipPlan.Bow + off)), Is.False, $"{off} m");
    }

    [Test]
    public void SheStopsShorterThanSheTurnsWhenOneFriendBacksTheOars()
    {
        var stopped = ShipRuns.Run(4f, 1f, SailOrder.Furled, ShipRuns.Doing.Stop, 1, 0f);
        Assert.That(stopped.farthest, Is.InRange(8f, 22f));
    }
}
