using NUnit.Framework;

// How bright the open shade stands beside the sun (#1644): as before unless asked for, all the brought-back light gone at 0 and its square root at a half.
public class ShadeKeptTests
{
    [TearDown]
    public void AsBefore() => ShadeKept.Strength = 1f;

    [Test]
    public void AsBeforeUnlessAskedFor()
    {
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe", "-shade-kept", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(ShadeKept.Of(3.4f), Is.EqualTo(3.4f));
        Assert.That(ShadeKept.Lost(3.4f), Is.EqualTo(1f));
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
}
