using NUnit.Framework;
using UnityEngine;

// The clouds rimmed toward a low sun (experiment #1492): off unless asked for, whole with the sun low and gone as it climbs, as the gold.
public class CloudRimTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(CloudRim.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(CloudRim.Strength(new[] { "Boat.exe", "-not", "cloud-rim" }), Is.EqualTo(0f));
        Assert.That(CloudRim.Strength(new[] { "Boat.exe", "-cloud-rim" }), Is.EqualTo(1f));
        Assert.That(CloudRim.Strength(new[] { "Boat.exe", "-cloud-rim", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(CloudRim.Shown(0f, Up(3f)).x, Is.EqualTo(0f));
    }

    [Test]
    public void WholeWithTheSunLowAndGoneAtNoon()
    {
        Assert.That(CloudRim.Shown(1f, Up(3f)).x, Is.EqualTo(1f));
        Assert.That(CloudRim.Shown(1f, Up(20f)).x, Is.EqualTo(0f));
        Assert.That(CloudRim.Shown(1f, Up(60f)).x, Is.EqualTo(0f));
    }
}
