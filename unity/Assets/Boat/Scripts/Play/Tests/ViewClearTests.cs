using NUnit.Framework;
using UnityEngine;

// The eyes kept out of a hull (B41) without Play mode: eyes clear of it are left where they are; eyes nearer than the clearance are moved straight away from its nearest point to the clearance; eyes inside it go out through its box's nearest side and on by the clearance; a hull coming toward the eyes counts by where it will be, no further ahead than a quarter second.
public class ViewClearTests
{
    const float Clear = ViewClear.Clear;

    [Test]
    public void EyesClearOfTheHullStayWhereTheyAre()
    {
        var eye = new Vector3(1f, 0.5f, 0f);
        Assert.AreEqual(eye, ViewClear.Out(eye, new Vector3(0.5f, 0.5f, 0f), Vector3.up, 0f, Clear));
    }

    [Test]
    public void EyesTooNearAreMovedStraightOutToTheClearance()
    {
        var nearest = new Vector3(0.5f, 0.2f, 0f);
        var moved = ViewClear.Out(new Vector3(0.55f, 0.2f, 0f), nearest, Vector3.up, 0f, Clear);
        Assert.AreEqual(Clear, (moved - nearest).magnitude, 1e-5f);
        Assert.AreEqual(0.2f, moved.y, 1e-5f);
        Assert.Greater(moved.x, nearest.x);
    }

    [Test]
    public void EyesInsideGoOutThroughTheNearestSide()
    {
        Vector3 min = new(-1.4f, -0.3f, -2.5f), max = new(1.4f, 0.25f, 2.5f);
        var way = ViewClear.OutOfBox(new Vector3(1.3f, 0f, 0.5f), min, max, out float depth);
        Assert.AreEqual(Vector3.right, way);
        Assert.AreEqual(0.1f, depth, 1e-5f);
        way = ViewClear.OutOfBox(new Vector3(0.2f, -0.25f, 0.5f), min, max, out depth);
        Assert.AreEqual(Vector3.down, way);
        Assert.AreEqual(0.05f, depth, 1e-5f);
        var eye = new Vector3(1.3f, 0f, 0.5f);
        var moved = ViewClear.Out(eye, eye, Vector3.right, 0.1f, Clear);
        Assert.AreEqual(1.4f + Clear, moved.x, 1e-5f);
    }

    [Test]
    public void AComingHullCountsByWhereItWillBe()
    {
        Assert.AreEqual(new Vector3(0f, -0.1f, 0f), ViewClear.Coming(new Vector3(0f, 1f, 0f), 0.1f));
        Assert.AreEqual(new Vector3(0f, -0.25f, 0f), ViewClear.Coming(new Vector3(0f, 1f, 0f), 2f));
    }

    static Vector3 OutOfBall(Vector3 eye, Vector3 middle, float round)
    {
        var off = eye - middle;
        float d = off.magnitude;
        return d >= round ? ViewClear.Out(eye, middle + off / d * round, Vector3.up, 0f, Clear) : ViewClear.Out(eye, eye, off / d, round - d, Clear);
    }

    static float Gap(Vector3 eye, Vector3 middle, float round) => (eye - middle).magnitude - round;

    [Test]
    public void OutOfOneHullAndNotIntoTheNext()
    {
        Vector3 a = Vector3.zero, b = new(0.9f, 0f, 0f);
        Vector3 Once(Vector3 e) => OutOfBall(OutOfBall(e, a, 0.5f), b, 0.5f);
        var eye = new Vector3(0.45f, 0.05f, 0f);
        var once = Once(eye);
        var settled = ViewClear.Settled(eye, Once);
        TestContext.Out?.WriteLine($"between two logs: one round leaves the eyes {Gap(once, a, 0.5f):0.000} m from the first, settled {Mathf.Min(Gap(settled, a, 0.5f), Gap(settled, b, 0.5f)):0.000} m from the nearer");
        Assert.That(Gap(once, a, 0.5f), Is.LessThan(Clear - 0.01f));
        Assert.That(Gap(settled, a, 0.5f), Is.GreaterThan(Clear - 1e-3f));
        Assert.That(Gap(settled, b, 0.5f), Is.GreaterThan(Clear - 1e-3f));
        var clear = new Vector3(0f, 2f, 0f);
        Assert.AreEqual(clear, ViewClear.Settled(clear, Once));
    }
}
