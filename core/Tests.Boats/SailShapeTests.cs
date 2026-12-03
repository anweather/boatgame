// The sail's cloth as drawn in plain sums (R28, SailShape, out of Boat): slack in a calm it hangs flat within a few hundredths of its width, full it bellies to the side the wind pushes it, aback a square sail lies on its mast down its middle, and the fill it eases toward follows the push on it.
using NUnit.Framework;
using UnityEngine;

public class SailShapeTests
{
    const float Wide = 3f, Tall = 4f, Foot = 0.6f;

    static Vector3[] Shaped(bool square, float fill, float shiver = 0f, float wind = 0f, bool aback = false, float clear = 0f)
    {
        var points = new Vector3[SailShape.Points];
        SailShape.Shape(points, square, fill, shiver, wind, 12.5f, Wide, Tall, Foot, clear, aback);
        return points;
    }

    static Vector3 At(Vector3[] points, int i, int j) => points[j * (SailShape.Across + 1) + i];

    [Test]
    public void SlackInACalmItHangsNearlyFlatFromItsFootToItsHead([Values(false, true)] bool square)
    {
        var points = Shaped(square, 0f);
        foreach (var p in points) Assert.That(Mathf.Abs(p.x), Is.LessThan(0.04f * Wide));
        Assert.That(At(points, 0, 0).y, Is.EqualTo(Foot).Within(0.13f * Tall));
        Assert.That(At(points, SailShape.Across / 2, SailShape.Up).y, Is.EqualTo(Foot + Tall).Within(1e-4f));
    }

    [Test]
    public void FullItBelliesToTheSideTheWindPushesIt([Values(false, true)] bool square)
    {
        var middle = At(Shaped(square, 1f), SailShape.Across / 2, SailShape.Up / 3);
        var other = At(Shaped(square, -1f), SailShape.Across / 2, SailShape.Up / 3);
        Assert.That(middle.x, Is.GreaterThan(0.1f * Wide));
        Assert.That(other.x, Is.EqualTo(-middle.x).Within(1e-4f));
    }

    [Test]
    public void AbackASquareSailLiesOnItsMastDownItsMiddle()
    {
        const float clear = -0.1f;
        var points = Shaped(true, -1f, aback: true, clear: clear);
        for (int j = 0; j <= SailShape.Up; j++) Assert.That(At(points, SailShape.Across / 2, j).x, Is.EqualTo(clear).Within(1e-5f));
        Assert.That(At(points, SailShape.Across / 4, SailShape.Up / 3).x, Is.LessThan(clear - 0.1f * Wide));
    }

    [Test]
    public void ItFillsWithThePushOnItAndHangsWhenStillOrBroken()
    {
        Assert.That(SailShape.Wanted(22f * 10f, 10f, 1f, false), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(SailShape.Wanted(-11f * 10f, 10f, 1f, false), Is.EqualTo(-0.5f).Within(1e-5f));
        Assert.That(SailShape.Wanted(500f, 10f, 1f, true), Is.EqualTo(0f));
        Assert.That(SailShape.Eased(0.2f, 1f, 0f, 0.22f), Is.EqualTo(1f));
        Assert.That(SailShape.Eased(0f, 1f, 0.22f, 0.22f), Is.EqualTo(1f - Mathf.Exp(-1f)).Within(1e-5f));
    }
}
