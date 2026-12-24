// The stand-ins for Unity's maths (T08) keep Unity's own formulas where they are easy to get wrong: Lerp and Clamp01 clamp, MoveTowards stops where it was going, Repeat stays in range, DeltaAngle wraps, SmoothStep is Unity's polynomial, a tiny vector normalises to zero, and == is Unity's near-equality; a colour of three numbers is opaque and its Lerp clamps; Euler turns as Unity does and ProjectOnPlane flattens; a matrix from a place and a turn moves a point as the turn and the place do.
using NUnit.Framework;
using UnityEngine;

public class UnityMathTests
{
    [Test]
    public void LerpClampsAndUnclampedDoesNot()
    {
        Assert.AreEqual(2f, Mathf.Lerp(0f, 2f, 3f));
        Assert.AreEqual(0f, Mathf.Lerp(0f, 2f, -1f));
        Assert.AreEqual(6f, Mathf.LerpUnclamped(0f, 2f, 3f));
    }

    [Test]
    public void APlaceMovesTowardsAnotherAndNeverPastIt()
    {
        Assert.AreEqual(new Vector3(0f, 3f, 4f).normalized.z * 2f, Vector3.MoveTowards(Vector3.zero, new Vector3(0f, 3f, 4f), 2f).z, 1e-6f);
        Assert.AreEqual(4f, Vector3.MoveTowards(Vector3.zero, new Vector3(0f, 3f, 4f), 9f).z);
        Assert.AreEqual(1f, Vector3.MoveTowards(Vector3.one, Vector3.one, 0f).x);
        Assert.AreEqual(-1f, Vector3.MoveTowards(Vector3.zero, Vector3.up, -1f).y);
    }

    [Test]
    public void RepeatAndDeltaAngleWrap()
    {
        Assert.AreEqual(350f, Mathf.Repeat(-10f, 360f), 1e-4f);
        Assert.AreEqual(-20f, Mathf.DeltaAngle(10f, 350f), 1e-4f);
        Assert.AreEqual(170f, Mathf.DeltaAngle(-170f, 0f), 1e-4f);
    }

    [Test, Category("Smoke")]
    public void SmoothStepIsUnitysPolynomial()
    {
        float t = 0.3f, s = -2f * t * t * t + 3f * t * t;
        Assert.AreEqual(5f * s + 1f * (1f - s), Mathf.SmoothStep(1f, 5f, t));
        Assert.AreEqual(5f, Mathf.SmoothStep(1f, 5f, 2f));
    }

    [Test]
    public void AColourIsOpaqueAndItsLerpClamps()
    {
        Assert.AreEqual(1f, new Color(0.2f, 0.4f, 0.6f).a);
        var c = Color.Lerp(new Color(0f, 0f, 0f, 0f), new Color(1f, 0.5f, 0.25f, 1f), 3f);
        Assert.AreEqual(new Color(1f, 0.5f, 0.25f, 1f), c);
        Assert.AreEqual(0.5f, Color.LerpUnclamped(Color.black, Color.white, 0.5f).g);
        Assert.AreEqual(2f, Color.LerpUnclamped(Color.black, Color.white, 2f).r);
    }

    [Test]
    public void RoundingFollowsSystemMath()
    {
        Assert.AreEqual(2, Mathf.RoundToInt(2.5f));
        Assert.AreEqual(-3, Mathf.FloorToInt(-2.5f));
        Assert.AreEqual(1f, Mathf.Sign(0f));
    }

    [Test]
    public void VectorsNormaliseAndCompareAsUnitysDo()
    {
        Assert.AreEqual(Vector2.zero, new Vector2(1e-6f, 0f).normalized);
        Assert.AreEqual(1f, new Vector2(3f, 4f).normalized.magnitude, 1e-6f);
        Assert.IsTrue(new Vector3(1f, 2f, 3f) == new Vector3(1f, 2f, 3f + 1e-7f));
        Assert.AreEqual(90f, Vector2.SignedAngle(Vector2.right, Vector2.up), 1e-4f);
        Assert.AreEqual(new Vector3(0f, 0f, 1f), Vector3.Cross(Vector3.right, Vector3.up));
    }

    [Test]
    public void EulerTurnsAsUnityDoesAndProjectOnPlaneFlattens()
    {
        var right = Quaternion.Euler(0f, 90f, 0f) * Vector3.forward;
        Assert.AreEqual(1f, right.x, 1e-6f);
        Assert.AreEqual(0f, right.z, 1e-6f);
        var down = Quaternion.Euler(90f, 0f, 0f) * Vector3.forward;
        Assert.AreEqual(-1f, down.y, 1e-6f);
        var rolled = Quaternion.Euler(0f, 0f, 90f) * Vector3.right;
        Assert.AreEqual(1f, rolled.y, 1e-6f);
        var both = Quaternion.Euler(0f, 90f, 0f) * (Quaternion.Euler(90f, 0f, 0f) * Vector3.up);
        var euler = Quaternion.Euler(90f, 90f, 0f) * Vector3.up;
        Assert.AreEqual(both.x, euler.x, 1e-6f);
        Assert.AreEqual(both.z, euler.z, 1e-6f);
        Assert.AreEqual(new Vector3(3f, 0f, 4f), Vector3.ProjectOnPlane(new Vector3(3f, 7f, 4f), Vector3.up));
        Assert.AreEqual(new Vector3(3f, 7f, 4f), Vector3.ProjectOnPlane(new Vector3(3f, 7f, 4f), Vector3.zero));
    }

    [Test]
    public void AMatrixFromAPlaceAndATurnMovesAPointByThem()
    {
        var turn = Quaternion.Euler(10f, 70f, -20f);
        var place = new Vector3(3f, -1f, 8f);
        var p = new Vector3(0.5f, 2f, -4f);
        var moved = Matrix4x4.TRS(place, turn, new Vector3(1f, 1f, 1f)).MultiplyPoint3x4(p);
        var expected = place + turn * p;
        Assert.AreEqual(expected.x, moved.x, 1e-5f);
        Assert.AreEqual(expected.y, moved.y, 1e-5f);
        Assert.AreEqual(expected.z, moved.z, 1e-5f);
        Assert.AreEqual(p + place, Matrix4x4.TRS(place, Quaternion.identity, new Vector3(1f, 1f, 1f)).MultiplyPoint3x4(p));
    }

    [Test]
    public void SlerpTurnsEvenlyAndMixesTheLengths()
    {
        var half = Vector3.Slerp(Vector3.right, Vector3.up * 3f, 0.5f);
        Assert.That(half.magnitude, Is.EqualTo(2f).Within(1e-4f));
        Assert.That(half.x, Is.EqualTo(half.y).Within(1e-4f));
        Assert.That((Vector3.Slerp(Vector3.forward, Vector3.forward, 0.3f) - Vector3.forward).magnitude, Is.LessThan(1e-5f));
    }
}
