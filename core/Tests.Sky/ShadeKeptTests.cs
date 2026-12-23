using NUnit.Framework;
using UnityEngine;

// How bright the open shade stands beside the sun (#1644): as before unless asked for, all the brought-back light gone at 0, its square root at a half, and the evening's light raised only with the sun low.
public class ShadeKeptTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [TearDown]
    public void AsBefore()
    {
        ShadeKept.Strength = 1f;
        ShadeKept.Late = 0f;
    }

    [Test]
    public void AsBeforeUnlessAskedFor()
    {
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe" }, ShadeKept.Flag, 1f), Is.EqualTo(1f));
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe", "-shade-kept", "0.5" }, ShadeKept.Flag, 1f), Is.EqualTo(0.5f));
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe", "-shade-late" }, ShadeKept.LateFlag, 0f), Is.EqualTo(0f));
        Assert.That(ShadeKept.Of(3.4f), Is.EqualTo(3.4f));
        Assert.That(ShadeKept.Lost(3.4f), Is.EqualTo(1f));
        ShadeKept.Late = 1f;
        Assert.That(ShadeKept.Raised(ShadeKept.Lost(3.4f), Up(5f)), Is.EqualTo(1f));
    }

    [Test]
    public void HalvedAndGone()
    {
        ShadeKept.Strength = 0.5f;
        Assert.That(ShadeKept.Of(4f), Is.EqualTo(2f).Within(1e-5f));
        Assert.That(ShadeKept.Lost(4f), Is.EqualTo(2f).Within(1e-5f));
        ShadeKept.Strength = 0f;
        Assert.That(ShadeKept.Of(4f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(ShadeKept.Lost(4f), Is.EqualTo(4f).Within(1e-5f));
    }

    [Test]
    public void TheLightRaisedOnlyLate()
    {
        ShadeKept.Strength = 0f;
        Assert.That(ShadeKept.Raised(4f, Up(7f)), Is.EqualTo(1f));
        ShadeKept.Late = 0.5f;
        Assert.That(ShadeKept.Raised(4f, Up(7f)), Is.EqualTo(2f).Within(1e-4f));
        Assert.That(ShadeKept.ShadeRaised(4f, Up(7f)), Is.EqualTo(Mathf.Pow(4f, 0.75f)).Within(1e-4f));
        Assert.That(ShadeKept.ShadeRaised(4f, Up(75f)), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(ShadeKept.Raised(4f, Up(29f)), Is.GreaterThan(1.05f).And.LessThan(1.5f));
        Assert.That(ShadeKept.Raised(4f, Up(75f)), Is.EqualTo(1f).Within(1e-5f));
    }
}
