// The arms held up with empty hands (B252, FreeHands): which buttons give which pose, only with nothing in the hands and nothing aimed at, carried over the network in the hands' bits, and where each hand goes.
using NUnit.Framework;
using UnityEngine;

public class FreeHandsTests
{
    [Test]
    public void TheTriggerHoldsTheArmsAheadTheBumperAboveAndBothAside()
    {
        Assert.AreEqual(FreePose.Ahead, FreeHands.From(true, false));
        Assert.AreEqual(FreePose.Above, FreeHands.From(false, true));
        Assert.AreEqual(FreePose.Aside, FreeHands.From(true, true));
        Assert.AreEqual(FreePose.None, FreeHands.From(false, false));
    }

    [Test]
    public void OnlyWithEmptyHandsAndNothingAimedAt()
    {
        Assert.AreEqual(FreePose.Above, FreeHands.Open(FreePose.Above, true, false));
        Assert.AreEqual(FreePose.None, FreeHands.Open(FreePose.Above, false, false));
        Assert.AreEqual(FreePose.None, FreeHands.Open(FreePose.Above, true, true));
    }

    [Test]
    public void ThePoseGoesThroughTheHandsBitsUntouched()
    {
        foreach (var pose in new[] { FreePose.None, FreePose.Ahead, FreePose.Above, FreePose.Aside })
            Assert.AreEqual(pose, FreeHands.FromBits(FreeHands.Bits(pose) | 0x7FFFFF));
    }

    [Test]
    public void EachHandGoesTheWayOfItsPoseAtArmsLength()
    {
        var shoulder = new Vector3(1f, 1.4f, 2f);
        var ahead = FreeHands.Hand(FreePose.Ahead, 1, shoulder, Quaternion.identity).Value - shoulder;
        var above = FreeHands.Hand(FreePose.Above, 1, shoulder, Quaternion.identity).Value - shoulder;
        var aside = FreeHands.Hand(FreePose.Aside, 0, shoulder, Quaternion.identity).Value - shoulder;
        Assert.Greater(ahead.z, 0.55f);
        Assert.Greater(above.y, 0.55f);
        Assert.Less(aside.x, -0.55f);
        Assert.AreEqual(FreeHands.Reach, ahead.magnitude, 1e-4f);
        Assert.IsFalse(FreeHands.Hand(FreePose.None, 0, shoulder, Quaternion.identity).HasValue);
        var turned = FreeHands.Hand(FreePose.Ahead, 1, shoulder, Quaternion.Euler(0f, 90f, 0f)).Value - shoulder;
        Assert.Greater(turned.x, 0.55f);
    }
}
