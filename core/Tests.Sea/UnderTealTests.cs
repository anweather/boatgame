// The teal water under the surface (-under-teal, #1493): off unless asked for, at the strength asked, and off it changes neither the water's colour nor how fast its light falls; on, it leaves only the green deeper.
using NUnit.Framework;
using UnityEngine;

public class UnderTealTests
{
    [TearDown]
    public void AsItWas() => UnderTeal.Strength = 0f;

    [Test]
    public void OffUnlessAskedForAndAtTheStrengthAsked()
    {
        Assert.AreEqual(0f, UnderTeal.Asked(new[] { "Boat.exe" }));
        Assert.AreEqual(1f, UnderTeal.Asked(new[] { "Boat.exe", "-under-teal" }));
        Assert.AreEqual(1f, UnderTeal.Asked(new[] { "Boat.exe", "-under-teal", "-quick" }));
        Assert.AreEqual(0.4f, UnderTeal.Asked(new[] { "Boat.exe", "-under-teal", "0.4" }), 1e-6f);
        Assert.AreEqual(0f, UnderTeal.Asked(new[] { "Boat.exe", "-under-teal", "-2" }));
    }

    [Test]
    public void OffTheWaterIsAsItWasAndOnItsGreenGoesDeeper()
    {
        var water = new Color(0.02f, 0.1f, 0.2f);
        UnderTeal.Strength = 0f;
        Assert.AreEqual(water, UnderTeal.Tinted(water));
        for (int channel = 0; channel < 3; channel++) Assert.AreEqual(7f, UnderTeal.Falls(7f, channel));
        UnderTeal.Strength = 1f;
        Assert.AreEqual(UnderTeal.Water, UnderTeal.Tinted(water));
        Assert.AreEqual(7f * UnderTeal.GreenFallsSlower, UnderTeal.Falls(7f, 1), 1e-4f);
        Assert.AreEqual(7f, UnderTeal.Falls(7f, 0));
        Assert.AreEqual(7f, UnderTeal.Falls(7f, 2));
    }
}
