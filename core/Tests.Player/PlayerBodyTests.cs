using NUnit.Framework;
using UnityEngine;

// The player's body as plain sums (R47): a limb's joint lies at its bones' lengths from both ends and bends toward its pole, the shoulders sit either side of the eyes, a swim stroke's phase wraps, the hips never lean past a right angle and more, a tube is closed and its normals point out, and the body on deck is the same either side.
public class PlayerBodyTests
{
    [Test]
    public void AJointIsABonesLengthFromEachEndAndBendsTowardItsPole()
    {
        var from = new Vector3(0f, 1f, 0f);
        var end = new Vector3(0.4f, 1f, 0f);
        var pole = new Vector3(0.2f, 0f, 0f);
        var joint = ArmsAndLegs.Joint(from, end, pole, ArmsAndLegs.UpperArm, ArmsAndLegs.Forearm);
        Assert.That((joint - from).magnitude, Is.EqualTo(ArmsAndLegs.UpperArm).Within(1e-4f));
        Assert.That((end - joint).magnitude, Is.EqualTo(ArmsAndLegs.Forearm).Within(1e-4f));
        Assert.That(joint.y, Is.LessThan(1f), "the elbow bends down toward its pole");
    }

    [Test]
    public void TheShouldersSitEitherSideOfTheEyes()
    {
        var eyes = new Vector3(1f, 2f, 3f);
        var left = SailorSums.Shoulder(eyes, Quaternion.identity, 0);
        var right = SailorSums.Shoulder(eyes, Quaternion.identity, 1);
        Assert.That(left.x, Is.LessThan(eyes.x));
        Assert.That(right.x, Is.GreaterThan(eyes.x));
        Assert.That(left.y, Is.EqualTo(right.y));
        Assert.That(ArmsAndLegs.Shoulder(eyes, Quaternion.identity, ArmsAndLegs.Side(1)), Is.EqualTo(right));
    }

    [Test]
    public void ABoneIsDrawnBetweenItsEnds()
    {
        var from = new Vector3(0f, 0f, 0f);
        var to = new Vector3(0f, 0f, 2f);
        Assert.That(ArmsAndLegs.BoneMiddle(from, to), Is.EqualTo(new Vector3(0f, 0f, 1f)));
        Assert.That(ArmsAndLegs.BoneLength(from, from), Is.EqualTo(1e-3f));
        var turned = ArmsAndLegs.BoneTurn(from, to, ArmsAndLegs.BoneLength(from, to)) * Vector3.up;
        Assert.That(turned.z, Is.EqualTo(1f).Within(1e-5f));
    }

    [Test]
    public void AStrokesPhaseWrapsAndTheHipsLeanNoFurtherThanTheyCan()
    {
        float phase = BodyPose.SwimPhase(0.9f, BodyPose.StrokeSeconds * 0.2f, 1f);
        Assert.That(phase, Is.EqualTo(0.1f).Within(1e-4f));
        Assert.That(BodyPose.HipsLean(1f, 90f), Is.EqualTo(100f));
        Assert.That(BodyPose.HipsDown(1f, 0f, 0.5f, 0.32f), Is.EqualTo(0.5f));
        Assert.That(BodyPose.HipsDown(0.3f, 0f, 0.5f, 0.32f), Is.EqualTo(0f));
        Assert.That(BodyPose.Tilt(false, 40f), Is.EqualTo(0f));
    }

    [Test]
    public void ATubeIsClosedAndItsNormalsPointOut()
    {
        BodyPose.Tube(0.1f, 0.2f, 1f, false, out var verts, out var normals, out var uvs, out var tris);
        Assert.That(normals.Length, Is.EqualTo(verts.Length));
        Assert.That(uvs.Length, Is.EqualTo(verts.Length));
        Assert.That(tris.Length % 3, Is.EqualTo(0));
        foreach (int t in tris) Assert.That(t, Is.InRange(0, verts.Length - 1));
        for (int i = 0; i < verts.Length; i++)
        {
            var flat = new Vector3(verts[i].x, 0f, verts[i].z);
            if (flat.sqrMagnitude > 1e-6f) Assert.That(Vector3.Dot(flat, normals[i]), Is.GreaterThanOrEqualTo(0f));
        }
    }

    const float Arm = 0.527f, OnTheGrip = 0.03f;

    static readonly Vector3 OwnShoulderAtRest = new(0.17f, 0.556f, 0.036f);

    static Vector3 GripAt(int side, float swept)
    {
        var (inner, _) = RaftParts.OarHeld(side, RaftParts.RaftLoom);
        return new Vector3(side * BoatDesign.Raft.beam * 0.5f, 0.05f, 0f) + Quaternion.Euler(0f, -side * swept, 0f) * inner;
    }

    static (float before, float after) OffTheGripThroughAStroke(float stoodBehind, Vector3 seaMoves)
    {
        float before = 0f, after = 0f;
        for (float swept = -30f; swept <= 30f; swept += 2f)
        {
            Vector3 left = GripAt(-1, swept), right = GripAt(1, swept);
            var moved = seaMoves + Vector3.forward * ((right.z - GripAt(1, 0f).z) * Grips.Sway + BodyPose.OwnBehind - stoodBehind);
            Vector3 l = Vector3.Scale(OwnShoulderAtRest, new Vector3(-1f, 1f, 1f)) + moved, r = OwnShoulderAtRest + moved;
            before = Mathf.Max(before, (left - l).magnitude - Arm, (right - r).magnitude - Arm);
            var slid = BodyPose.SlidToReach(l, left, Arm, r, right, Arm);
            Assert.LessOrEqual(slid.magnitude, BodyPose.MostSlide + 1e-4f);
            after = Mathf.Max(after, (left - l - slid).magnitude - Arm, (right - r - slid).magnitude - Arm);
        }
        return (before, after);
    }

    [Test]
    public void AnotherRowersArmsReachTheOarsThroughTheWholeStroke()
    {
        Assert.Less(OffTheGripThroughAStroke(BodyPose.Behind(false, 1f), Vector3.zero).before, OnTheGrip, "sat where their own shoulders were measured");
        Assert.Greater(OffTheGripThroughAStroke(BodyPose.Behind(false, 0f), Vector3.zero).before, 2f * OnTheGrip, "sat as far forward as one who does not row, the arm falls short at the end of the pull");
        Assert.AreEqual(BodyPose.OwnBehind, BodyPose.Behind(true, 0f), "one's own body stays where it is");
        Assert.AreEqual(BodyPose.OwnBehind, BodyPose.Behind(true, 1f));
    }

    [TestCase(0f, 0.08f)]
    [TestCase(-0.05f, 0.08f)]
    [TestCase(0.05f, 0.08f)]
    [TestCase(-0.05f, -0.08f)]
    [TestCase(0.05f, -0.08f)]
    public void ARowerSlidesAfterTheOarsWhereTheSeaHasMovedTheGrip(float aside, float along)
    {
        var (before, after) = OffTheGripThroughAStroke(BodyPose.Behind(false, 1f), new Vector3(aside, 0.02f, along));
        Assert.Greater(before, OnTheGrip, "out of reach but for the slide");
        Assert.Less(after, 0.01f);
    }

    [Test]
    public void AnotherRobotStandsBackToTheSheetAsOnItsOwnMachineAndReachesIt()
    {
        Vector3 cleat = new(0.6f, 0.02f, -1f), held = new(0.862f, 0.134f, -0.546f), seen = new(0.715f, 0.534f, -0.137f);
        float Short(Vector3 shoulder) => (Grips.Nearest(cleat, held, shoulder) - shoulder).magnitude - Arm;
        float back = BodyPose.StandsBackTo(Grip.Sheet, false, false) ? 1f : 0f;
        Assert.Greater(Short(seen), 0.05f, "as one run had it");
        Assert.Less(Short(seen + Vector3.forward * (BodyPose.SeenBehind - BodyPose.Behind(false, back))), 0f);
        Assert.IsFalse(BodyPose.StandsBackTo(Grip.Bucket, true, false), "a carried thing is stepped to by nobody");
        Assert.IsFalse(BodyPose.StandsBackTo(Grip.Sheet, false, true), "a person is laid from the eyes as it is");
        Assert.IsTrue(BodyPose.StandsBackTo(Grip.Oar, false, true));
    }

    [Test]
    public void NobodySlidesWithinReach()
    {
        Assert.AreEqual(Vector3.zero, BodyPose.SlidToReach(Vector3.left * 0.2f, new Vector3(-0.3f, -0.2f, 0.2f), 0.5f, Vector3.right * 0.2f, null, 0.5f));
    }

    [Test]
    public void ABodySitsBackToTheOarsInHalfASecondAndNotAtOnce()
    {
        float rows = BodyPose.ToTheOars(0f, true, 0.1f);
        Assert.That(rows, Is.InRange(0.1f, 0.4f));
        Assert.AreEqual(1f, BodyPose.ToTheOars(rows, true, 0.5f));
        Assert.AreEqual(0f, BodyPose.ToTheOars(1f, false, 0.5f));
    }

    [Test]
    public void NotANumberIsNotFinite()
    {
        Assert.That(BodyPose.Finite(Vector3.one), Is.True);
        Assert.That(BodyPose.Finite(new Vector3(float.NaN, 0f, 0f)), Is.False);
        Assert.That(BodyPose.Finite(new Vector3(0f, float.PositiveInfinity, 0f)), Is.False);
    }

    [Test]
    public void FeetOntoBeamsRiseButNeverSink()
    {
        var at = new Vector3(1f, 0.5f, 2f);
        Assert.That(BodyPose.Onto(at, 0.7f), Is.EqualTo(new Vector3(1f, 0.7f, 2f)));
        Assert.That(BodyPose.Onto(at, 0.2f), Is.EqualTo(at));
    }

    [Test]
    public void TheFeetOnDeckAndOnALadderAreMirrored()
    {
        var deck = new Vector3(0f, 1f, 0f);
        var l = AboardSums.Foot(deck, Quaternion.identity, 0);
        var r = AboardSums.Foot(deck, Quaternion.identity, 1);
        Assert.That(l.x, Is.EqualTo(-r.x));
        Assert.That(l.z, Is.EqualTo(r.z));
        var ll = SailorDeeds.LadderFoot(deck, Quaternion.identity, 0);
        var lr = SailorDeeds.LadderFoot(deck, Quaternion.identity, 1);
        Assert.That(ll.x, Is.EqualTo(-lr.x));
    }
}
