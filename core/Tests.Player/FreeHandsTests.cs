// The arms held up with empty hands (B252, B319, FreeHands): which buttons give which pose, each side's only its own arm, only with nothing in the hands and nothing aimed at, carried over the network in the hands' bits, and where each hand goes.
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
    public void EachSidesButtonsMoveOnlyItsOwnArm()
    {
        var leftTrigger = FreeHands.From(true, false, false, false);
        var leftBumper = FreeHands.From(false, true, false, false);
        var rightTrigger = FreeHands.From(false, false, true, false);
        var rightBumper = FreeHands.From(false, false, false, true);
        Assert.AreEqual((FreePose.Ahead, FreePose.None), (leftTrigger.left, leftTrigger.right));
        Assert.AreEqual((FreePose.Above, FreePose.None), (leftBumper.left, leftBumper.right));
        Assert.AreEqual((FreePose.None, FreePose.Ahead), (rightTrigger.left, rightTrigger.right));
        Assert.AreEqual((FreePose.None, FreePose.Above), (rightBumper.left, rightBumper.right));
        var both = FreeHands.From(true, true, false, true);
        Assert.AreEqual((FreePose.Aside, FreePose.Above), (both.left, both.right));
    }

    [Test]
    public void OnlyAnEmptyHandIsHeldUpWhateverTheOtherHolds()
    {
        var up = ArmPoses.Both(FreePose.Above);
        Assert.AreEqual(up, FreeHands.Open(up, true, true, false));
        Assert.IsFalse(FreeHands.Open(up, false, false, false).Any);
        Assert.AreEqual(new ArmPoses(FreePose.None, FreePose.Above), FreeHands.Open(up, false, true, false), "a torch in the left hand, a wave with the right");
        Assert.AreEqual(new ArmPoses(FreePose.Above, FreePose.None), FreeHands.Open(up, true, false, false));
    }

    [Test]
    public void AimedAtSomethingTheTriggerTakesItButAWaveIsStillAWave()
    {
        Assert.IsTrue(FreeHands.Open(ArmPoses.Both(FreePose.Above), true, true, true).Raised, "something to take lies beside every villager");
        Assert.IsFalse(FreeHands.Open(ArmPoses.Both(FreePose.Ahead), true, true, true).Any);
        Assert.IsFalse(FreeHands.Open(ArmPoses.Both(FreePose.Aside), true, true, true).Any);
    }

    [TestCase(FreePose.Above, true)]
    [TestCase(FreePose.Aside, true)]
    [TestCase(FreePose.Ahead, false)]
    [TestCase(FreePose.None, false)]
    public void AHandAboveTheHeadOrOutToTheSideIsAWaveByEitherHand(FreePose pose, bool wave)
    {
        Assert.AreEqual(wave, new ArmPoses(pose, FreePose.None).Raised);
        Assert.AreEqual(wave, new ArmPoses(FreePose.None, pose).Raised);
    }

    [Test]
    public void EachArmsPoseGoesThroughTheHandsBitsUntouched()
    {
        var poses = new[] { FreePose.None, FreePose.Ahead, FreePose.Above, FreePose.Aside };
        foreach (var left in poses)
            foreach (var right in poses)
                Assert.AreEqual(new ArmPoses(left, right), FreeHands.FromBits(FreeHands.Bits(new ArmPoses(left, right)) | 0x7FFFFF));
    }

    [Test]
    public void WhichHandABowlIsInIsToldBesideAllElseTheHandsDo()
    {
        var others = new[] { FreeHands.AheadBit, FreeHands.AboveBit, FreeHands.LeftAheadBit, FreeHands.LeftAboveBit, FreeHands.LeftPurseBit, FreeHands.PurseBit };
        foreach (int hand in new[] { -1, 0, 1 })
        {
            int told = FreeHands.BowlBits(hand);
            Assert.AreEqual(hand, FreeHands.BowlIn(told | 0x7FFFFF | FreeHands.PurseBits(1 - Mathf.Max(0, hand)) | FreeHands.Bits(ArmPoses.Both(FreePose.Aside))));
            Assert.AreEqual(0, told & 0x7FFFFF);
            foreach (int bit in others) Assert.AreEqual(0, told & bit);
            Assert.AreEqual(-1, FreeHands.PurseIn(told));
            Assert.IsFalse(FreeHands.FromBits(told).Any);
        }
    }

    [Test]
    public void EachHandGoesTheWayOfItsPoseAtArmsLength()
    {
        var shoulder = new Vector3(1f, 1.4f, 2f);
        var ahead = FreeHands.Hand(FreePose.Ahead, 1, shoulder, Quaternion.identity, Quaternion.identity).Value - shoulder;
        var above = FreeHands.Hand(FreePose.Above, 1, shoulder, Quaternion.identity, Quaternion.identity).Value - shoulder;
        var aside = FreeHands.Hand(FreePose.Aside, 0, shoulder, Quaternion.identity, Quaternion.identity).Value - shoulder;
        Assert.Greater(ahead.z, 0.55f);
        Assert.Greater(above.y, 0.55f);
        Assert.Less(aside.x, -0.55f);
        Assert.AreEqual(FreeHands.Reach, ahead.magnitude, 1e-4f);
        Assert.IsFalse(FreeHands.Hand(FreePose.None, 0, shoulder, Quaternion.identity, Quaternion.identity).HasValue);
        var turned = FreeHands.Hand(FreePose.Ahead, 1, shoulder, Quaternion.identity, Quaternion.Euler(0f, 90f, 0f)).Value - shoulder;
        Assert.Greater(turned.x, 0.55f);
    }

    [Test]
    public void AHandHeldAheadLiesAlongTheLookNotTheBody()
    {
        var shoulder = new Vector3(1f, 1.4f, 2f);
        var down = FreeHands.Hand(FreePose.Ahead, 0, shoulder, Quaternion.Euler(0f, 40f, 0f), Quaternion.Euler(30f, 10f, 0f)).Value - shoulder;
        var look = Quaternion.Euler(30f, 10f, 0f) * Vector3.forward;
        Assert.Less(Vector3.Angle(down, look), 0.01f);
        Assert.AreEqual(FreeHands.Reach, down.magnitude, 1e-4f);
    }
}
