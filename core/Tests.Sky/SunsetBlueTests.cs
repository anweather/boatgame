using NUnit.Framework;
using UnityEngine;

// The blue kept in a low sun's sky (experiment #1549): off unless asked for, whole with the sun low, nothing at noon, the light's brightness kept.
public class SunsetBlueTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(SunsetBlue.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(SunsetBlue.Strength(new[] { "Boat.exe", "-not", "sunset-blue" }), Is.EqualTo(0f));
        Assert.That(SunsetBlue.Strength(new[] { "Boat.exe", "-sunset-blue" }), Is.EqualTo(1f));
        Assert.That(SunsetBlue.Strength(new[] { "Boat.exe", "-sunset-blue", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(SunsetBlue.Untinted(0f, Up(3f)), Is.EqualTo(0f));
        Assert.That(SunsetBlue.Deepened(0f, Up(3f)), Is.EqualTo(0f));
    }

    [Test]
    public void WholeWithTheSunLowAndNothingAtNoonOrByNight()
    {
        Assert.That(SunsetBlue.Untinted(1f, Up(3f)), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(SunsetBlue.Untinted(1f, Up(12f)), Is.EqualTo(0f).Within(1e-5f));
        Assert.That(SunsetBlue.Untinted(1f, Up(70f)), Is.EqualTo(0f));
        Assert.That(SunsetBlue.Deepened(1f, Up(3f)), Is.EqualTo(SunsetBlue.Deepening).Within(1e-5f));
        Assert.That(SunsetBlue.Deepened(1f, Up(70f)), Is.EqualTo(0f));
        Assert.That(SunsetBlue.Deepened(1f, Up(-6f)), Is.EqualTo(0f));
    }

    [Test]
    public void TheLightsBrightnessKept()
    {
        var light = new Vector3(1f, 0.89f, 0.71f);
        var white = SunsetBlue.Tint(light, 1f);
        Assert.That(white.x, Is.EqualTo(white.z));
        Assert.That(0.2126f * white.x + 0.7152f * white.y + 0.0722f * white.z, Is.EqualTo(0.2126f * light.x + 0.7152f * light.y + 0.0722f * light.z).Within(1e-5f));
    }
}
