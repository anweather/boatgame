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

    [TestCase(0.53f)]
    [TestCase(0.6f)]
    public void ARowersBodySwingsHalfAsFarAsTheLoomAndTheArmsDoTheRest(float arm)
    {
        const float low = 0.3f, swept = 30f;
        var (inner, _) = RaftParts.OarHeld(1, RaftParts.RaftLoom);
        float loom = Mathf.Abs(inner.x), goes = loom * Mathf.Sin(swept * Mathf.Deg2Rad), sways = goes * Grips.Sway;
        Assert.That(2f * sways, Is.InRange(0.3f, 0.45f), "the head's whole way fore and aft, 0.8 m before");
        float reach = Grips.AtRest(Grip.Oar, arm * 0.95f), ahead = Mathf.Sqrt(reach * reach - low * low);
        float furthest = new Vector2(ahead + goes - sways, low).magnitude, nearest = ahead - (goes - sways);
        Assert.Less(furthest, arm + 0.12f, "a little of the shoulders for the last of it, and the hand stays on the oar");
        Assert.Greater(nearest, 0.08f, "drawn to the chest, not through it");
        Assert.AreEqual(arm, Grips.AtRest(Grip.Tiller, arm), "only at an oar");
    }

    const float HandsLength = 0.08f;

    static float HandOffTheRope(bool followed)
    {
        const float arm = 0.53f, swings = 1.6f, ticks = 1f / 60f, late = 0.1f, smooths = 0.07f;
        var tail = new Vector3(0f, 0.2f, 0f);
        Vector3 Boom(float t) => new(Mathf.Clamp((t - 0.5f) * swings, 0f, 1.6f), 1.6f, 0.3f);
        var own = new System.Collections.Generic.List<Vector3>();
        var shoulder = new Vector3(0f, 1.3f, -0.1f);
        for (float t = 0f; t < 2.5f; t += ticks)
        {
            shoulder += Grips.Followed(shoulder, Grips.Nearest(tail, Boom(t), shoulder), arm);
            own.Add(shoulder);
        }
        int behind = Mathf.RoundToInt(late / ticks);
        var shown = own[0];
        float worst = 0f;
        for (int k = 0; k < own.Count; k++)
        {
            shown = Vector3.Lerp(shown, own[Mathf.Max(0, k - behind)], 1f - Mathf.Exp(-ticks / smooths));
            var drawn = shown;
            var rope = Grips.Nearest(tail, Boom(k * ticks), drawn);
            if (followed) drawn += Grips.Followed(drawn, rope, arm);
            var hand = drawn + Vector3.ClampMagnitude(Grips.Nearest(tail, Boom(k * ticks), drawn) - drawn, arm);
            worst = Mathf.Max(worst, (Grips.Nearest(tail, Boom(k * ticks), hand) - hand).magnitude);
        }
        return worst;
    }

    [Test]
    public void AFriendsBodyDrawnLateStepsAfterTheSheetAsTheBoomSwingsOver()
    {
        float before = HandOffTheRope(false), after = HandOffTheRope(true);
        TestContext.Out?.WriteLine($"the boom swings over at 1.6 m a second and the friend is drawn a tenth of a second late: the hand is {before:0.00} m off the sheet at most as the body is sent, {after:0.00} m as it steps after its grip");
        Assert.Greater(before, HandsLength, "the fault, seen first");
        Assert.Less(after, 0.02f);
    }

    [Test]
    public void ABodyFollowsAGripNoFartherThanItMustAndNotAtAllWithinReach()
    {
        var shoulder = new Vector3(0f, 1.3f, 0f);
        Assert.AreEqual(Vector3.zero, Grips.Followed(shoulder, new Vector3(0.3f, 1f, 0.2f), 0.53f));
        var hand = new Vector3(0.6f, 1f, 0f);
        var step = Grips.Followed(shoulder, hand, 0.53f);
        Assert.AreEqual(0f, step.y);
        Assert.AreEqual(0.53f, (hand - shoulder - step).magnitude, 1e-4f, "just within the arm's reach");
        Assert.AreEqual(Grips.MostFollowed, Grips.Followed(shoulder, new Vector3(3f, 1f, 0f), 0.53f).magnitude, 1e-4f, "a rope torn away is let be");
    }
}
