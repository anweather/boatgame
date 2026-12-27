// One's own hands in one's own picture (453, OwnHands, CarriedInSight): looking level or up or down, at 60, 75 and 90 degrees of view and at 16:9 and 21:9, a pointing, a raised and an aside hand stand in the picture from the wrist to the fingertips, where the arm everybody else sees lies out of it; a pointing arm lies along the look and never over what one points at; every carried thing but the log shows its near end (where others see it, only the tip of a rolled sail was in the picture); what others see is what it was; a thing taken comes from where it lay.
using NUnit.Framework;
using UnityEngine;

public class OwnHandsTests
{
    const float Reach = 0.5f, Long = 0.19f;
    static readonly Vector3 eyes = new(3f, 1.6f, -2f);

    static Vector3 Shoulder(int i) => eyes + new Vector3(i == 0 ? -0.18f : 0.18f, -0.2f, -0.26f);

    static bool InPicture(Vector3 p, Quaternion look, float fov, float aspect)
    {
        var v = Quaternion.Inverse(look) * (p - eyes);
        float tall = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * v.z;
        return v.z > 0.1f && Mathf.Abs(v.y) < tall && Mathf.Abs(v.x) < tall * aspect;
    }

    [Test]
    public void EveryGestureStandsInOnesOwnPicture([Values(FreePose.Ahead, FreePose.Above, FreePose.Aside)] FreePose pose, [Values(0, 1)] int i, [Values(60f, 75f, 90f)] float fov, [Values(16f / 9f, 21f / 9f)] float aspect, [Values(-40f, 0f, 35f)] float pitch)
    {
        var look = Quaternion.Euler(pitch, 0f, 0f);
        var arm = OwnHands.Seen(pose, i, eyes, look, Reach).Value;
        var fingers = OwnHands.Turned(pose, i, look, look, true).fingers;
        Assert.IsTrue(InPicture(arm.hand, look, fov, aspect), "the wrist");
        Assert.IsTrue(InPicture(arm.hand + fingers * Long, look, fov, aspect), "the fingertips");
        Assert.Less((arm.shoulder - Shoulder(i)).magnitude, 0.65f, "the shoulder comes no farther than that");
        Assert.LessOrEqual((arm.hand - arm.shoulder).magnitude, Reach / 0.95f * 1.05f, "within the arm");
    }

    [Test]
    public void TheArmOthersSeeLiesOutOfOnesOwnLevelPicture([Values(FreePose.Ahead, FreePose.Above, FreePose.Aside)] FreePose pose, [Values(0, 1)] int i)
    {
        var hand = FreeHands.Hand(pose, i, Shoulder(i), Quaternion.identity, Quaternion.identity, Reach).Value;
        Assert.IsFalse(InPicture(hand, Quaternion.identity, 60f, 16f / 9f), "so one's own has to be brought into it");
    }

    [Test]
    public void APointingArmLiesAlongTheLookBesideWhatItPointsAt([Values(0, 1)] int i, [Values(-40f, 0f, 35f)] float pitch)
    {
        var look = Quaternion.Euler(pitch, 0f, 0f);
        var arm = OwnHands.Seen(FreePose.Ahead, i, eyes, look, Reach).Value;
        Assert.Less(Vector3.Angle(arm.hand - arm.shoulder, look * Vector3.forward), 0.1f);
        for (float k = 0f; k <= Long; k += 0.01f)
        {
            var p = arm.hand + OwnHands.Turned(FreePose.Ahead, i, look, look, true).fingers * k;
            Assert.Greater(Vector3.Angle(p - eyes, look * Vector3.forward), 8f, "the middle of the picture stays free");
        }
        Assert.Less(Vector3.Angle(OwnHands.Turned(FreePose.Ahead, i, look, look, false).fingers, look * Vector3.forward), 0.1f, "for others the finger goes the arm's way");
    }

    static readonly LooseKind[] carried = { LooseKind.Flax, LooseKind.OldSail, LooseKind.WovenSail, LooseKind.Torch, LooseKind.Mould, LooseKind.Resin, LooseKind.Fish, LooseKind.Coconut, LooseKind.RaftMat, LooseKind.RackPoles, LooseKind.ShelterRoll, LooseKind.GuestsBundle };

    static float LongOf(LooseKind kind) => kind switch
    {
        LooseKind.Flax => 1.1f,
        LooseKind.OldSail or LooseKind.WovenSail => 1.6f,
        LooseKind.Torch => 0.8f,
        LooseKind.Fish => 0.48f,
        LooseKind.RaftMat => CarriedParts.MatLong,
        LooseKind.RackPoles or LooseKind.ShelterRoll => CarriedParts.BundleLong,
        _ => 0f,
    };

    static Vector3 End(CarriedInSight.Place place, LooseKind kind, int hand)
    {
        var (at, turn) = place.From(eyes, 0f, hand);
        return at + turn * Vector3.forward * (LongOf(kind) * 0.5f);
    }

    [TestCaseSource(nameof(carried))]
    public void ACarriedThingShowsItsNearEndToItsCarrier(LooseKind kind)
    {
        for (int hand = 0; hand < 2; hand++)
        {
            Assert.IsTrue(InPicture(End(CarriedInSight.ForOneself(kind), kind, hand) + Vector3.up * (kind == LooseKind.GuestsBundle ? 0.2f : 0.06f), Quaternion.identity, 60f, 16f / 9f), "seen by oneself");
            if (kind is not (LooseKind.OldSail or LooseKind.WovenSail)) Assert.IsFalse(InPicture(End(CarriedInSight.ForOthers(kind), kind, hand), Quaternion.identity, 60f, 16f / 9f), "carried where others see it, it was not");
            var end = End(CarriedInSight.ForOneself(kind), kind, hand) - eyes;
            Assert.Greater(Vector3.Angle(end, Vector3.forward), 10f, "the middle of the picture stays free");
        }
    }

    [Test]
    public void OthersSeeItCarriedAsBefore()
    {
        foreach (var kind in carried)
        {
            var p = CarriedInSight.ForOthers(kind);
            Assert.AreEqual(kind == LooseKind.Torch ? new Vector3(0.28f, -0.62f, -0.05f) : new Vector3(0.26f, -0.64f, -0.1f), p.at);
            Assert.AreEqual(kind == LooseKind.Torch ? -35f : kind == LooseKind.Mould ? 0f : -20f, p.turn.x);
        }
    }

    [Test]
    public void AThingTakenComesFromWhereItLay()
    {
        Vector3 lay = new(0f, 0f, 1f), held = new(0.3f, 1.2f, 0.5f);
        Vector3 At(float t) => CarriedInSight.Comes(lay, Quaternion.identity, held, Quaternion.identity, t).at;
        Assert.AreEqual(lay, At(0f));
        Assert.AreEqual(held, At(CarriedInSight.ComesIn));
        Assert.That((At(CarriedInSight.ComesIn * 0.5f) - (lay + held) * 0.5f).magnitude, Is.LessThan(0.01f));
    }

    [Test]
    public void AHandAtTheSandLiesFlatOnItOpenAndComesUpCurledWithItsHandful([Values(0, 1)] int i)
    {
        var sand = new Vector3(0.2f, 1f, 0.4f);
        SandHandLaid.Laid open = SandHandLaid.On(i, sand, Quaternion.identity, 0f), shut = SandHandLaid.On(i, sand, Quaternion.identity, 1f);
        Assert.Less(Vector3.Angle(open.palm, Vector3.down), 8f, "flat");
        Assert.Greater((open.wrist + open.fingers * Long).y, sand.y, "no finger in the ground");
        Assert.AreEqual(0f, ((open.wrist + open.fingers * SandHandLaid.PalmAhead) - sand).x, 1e-4f, "the palm is where the sand is worked, not the wrist");
        Assert.Greater(shut.wrist.y, open.wrist.y + 0.05f);
        Assert.Greater(shut.curl, 0.5f);
        Assert.Greater(shut.palm.x * (i == 0 ? 1f : -1f), 0.5f, "turned toward the other hand");
        Assert.AreEqual(1f, SandHandLaid.Closing(0.5f, true, SandHandLaid.ClosesIn));
    }

    [Test]
    public void OnlyAnArmBroughtForwardEases()
    {
        Assert.AreEqual(0f, OwnHands.Eased(0f, true, false, 0.05f), "a hand on the tiller is there at once");
        Assert.AreEqual(0f, OwnHands.Eased(0.7f, true, false, 0.05f), "and at once when it was brought forward the moment before");
        Assert.AreEqual(1f, OwnHands.Eased(0f, true, true, OwnHands.EasesIn));
        Assert.AreEqual(0f, OwnHands.Eased(1f, false, false, OwnHands.EasesIn));
        Assert.That(OwnHands.Eased(0f, true, true, OwnHands.EasesIn * 0.5f), Is.EqualTo(0.5f).Within(1e-4f));
        Assert.That(OwnHands.Eased(1f, false, false, OwnHands.EasesIn * 0.5f), Is.EqualTo(0.5f).Within(1e-4f));
    }

    [Test]
    public void TheShoulderComesForwardOnlyAsFarAsTheArmIsShort()
    {
        Assert.AreEqual(Shoulder(1), OwnHands.Shoulder(Shoulder(1), Shoulder(1) + Vector3.forward * 0.4f, Reach));
        Assert.AreEqual(0.2f, (OwnHands.Shoulder(Shoulder(1), Shoulder(1) + Vector3.forward * 0.7f, Reach) - Shoulder(1)).magnitude, 1e-4f);
        Assert.AreEqual(OwnHands.MostForward, (OwnHands.Shoulder(Shoulder(1), Shoulder(1) + Vector3.forward * 3f, Reach) - Shoulder(1)).magnitude, 1e-4f);
    }
}
