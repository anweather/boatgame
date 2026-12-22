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
