using NUnit.Framework;

// How bright the open shade stands beside the sun (#1644): all the brought-back light gone at 0, the game's own since D65, its square root at a half, as before at 1.
public class ShadeKeptTests
{
    [TearDown]
    public void AsTheGameHasIt() => ShadeKept.Strength = ShadeKept.Asked(new string[0]);

    [Test]
    public void DarkWithNoSwitchAndAsBeforeWhenLeftOut()
    {
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe" }), Is.EqualTo(0f));
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe", "-not", "shade-kept" }), Is.EqualTo(1f));
        Assert.That(ShadeKept.Asked(new[] { "Boat.exe", "-shade-kept", "0.5" }), Is.EqualTo(0.5f));
        ShadeKept.Strength = 1f;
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
