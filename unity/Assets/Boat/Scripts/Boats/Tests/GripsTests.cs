// Where a hand goes on what it holds (B208, Grips): every grip has a place for the hand (a new grip with none fails here), a hand takes a bar or a line at its nearest point and slides along a line as it is worked but never past its arm's reach, a body steps toward a grip out of reach and not toward one within it, and leans down to one below its shoulder.
using NUnit.Framework;
using UnityEngine;

public class GripsTests
{
    [Test]
    public void EveryGripHasAPlaceForTheHand()
    {
        foreach (Grip g in System.Enum.GetValues(typeof(Grip)))
            Assert.DoesNotThrow(() => Grips.Of(g), g.ToString());
    }

    [Test, Category("Smoke")]
    public void AHandTakesABarAtItsNearestPoint()
    {
        var a = new Vector3(0f, 0f, 0f);
        var b = new Vector3(0f, 0f, 1f);
        Assert.AreEqual(0.4f, Grips.Hand(Grips.Kind.Bar, a, b, new Vector3(0.3f, 0.5f, 0.4f), 5f).z, 1e-5f);
        Assert.AreEqual(1f, Grips.Hand(Grips.Kind.Bar, a, b, new Vector3(0f, 0f, 3f), 0f).z, 1e-5f);
    }

    [Test]
    public void AHandSlidesAlongALineAsItIsWorkedWithinItsReach()
    {
        var a = Vector3.zero;
        var b = new Vector3(0f, 2f, 0f);
        var shoulder = new Vector3(0.3f, 1f, 0f);
        float first = Grips.Hand(Grips.Kind.Line, a, b, shoulder, 0f).y;
        float later = Grips.Hand(Grips.Kind.Line, a, b, shoulder, Grips.Stroke * 0.5f).y;
        Assert.Greater(Mathf.Abs(first - later), 1e-3f);
        for (float w = 0f; w < 2f; w += 0.05f)
            Assert.LessOrEqual((Grips.Hand(Grips.Kind.Line, a, b, shoulder, w, 0.35f) - shoulder).magnitude, 0.35f + 1e-3f);
    }

    [Test]
    public void ABodyStepsTowardAGripOutOfReachAndNotOneWithinIt()
    {
        var shoulder = new Vector3(0f, 1f, 0f);
        Assert.AreEqual(Vector3.zero, Grips.Step(shoulder, new Vector3(0.4f, 1f, 0f)));
        var step = Grips.Step(shoulder, new Vector3(1f, 1f, 0f));
        Assert.AreEqual(1f - Grips.Reach, step.x, 1e-4f);
        Assert.AreEqual(0f, step.y);
    }

    [Test]
    public void ABodyLeansDownToAGripBelowItsShoulder()
    {
        Assert.AreEqual(0f, Grips.Lean(1f, 0.8f, Grips.Reach));
        Assert.Greater(Grips.Lean(1f, 0f, Grips.Reach), 0.3f);
        Assert.LessOrEqual(Grips.Lean(3f, 0f, Grips.Reach), Grips.MostLean);
    }

    [Test]
    public void ARopeOutOfReachComesToTheHandAsFarAsTheArmReaches()
    {
        var a = new Vector3(0f, 0f, 1f);
        var b = new Vector3(0f, 0f, 3f);
        var shoulder = Vector3.zero;
        var onTheRope = Grips.Hand(Grips.Kind.Line, a, b, shoulder, 0f, 0.5f);
        Assert.AreEqual(0f, onTheRope.x, 1e-5f, "to step toward, a place on the rope itself");
        Assert.AreEqual(0f, onTheRope.y, 1e-5f, "to step toward, a place on the rope itself");
        var hand = Grips.Hand(Grips.Kind.Line, a, b, shoulder, 0f, 0.5f, true);
        Assert.AreEqual(0.5f, (hand - shoulder).magnitude, 1e-5f, "the arm at its full reach");
        Assert.AreEqual(0f, Vector3.Angle(hand - shoulder, a - shoulder), 0.01f, "toward the rope's nearest point");
        var within = Grips.Hand(Grips.Kind.Line, new Vector3(0f, 0f, 0.3f), b, shoulder, 0f, 0.5f, true);
        Assert.AreEqual(0f, (Grips.Nearest(new Vector3(0f, 0f, 0.3f), b, within) - within).magnitude, 1e-5f, "a rope within reach is taken on the rope");
    }
}
