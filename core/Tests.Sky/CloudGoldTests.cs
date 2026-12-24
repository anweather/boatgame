using NUnit.Framework;
using UnityEngine;

// The heaped clouds golden in a low sun (experiment #1526): off unless asked for, whole with the sun low, gone by about 20 degrees up and by night.
public class CloudGoldTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(CloudGold.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(CloudGold.Strength(new[] { "Boat.exe", "-not", "cloud-gold" }), Is.EqualTo(0f));
        Assert.That(CloudGold.Strength(new[] { "Boat.exe", "-cloud-gold" }), Is.EqualTo(1f));
        Assert.That(CloudGold.Strength(new[] { "Boat.exe", "-cloud-gold", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(CloudGold.Shown(0f, Up(3f)).x, Is.EqualTo(0f));
    }

    [Test]
    public void WholeWithTheSunLowAndGoneAsItClimbs()
    {
        Assert.That(CloudGold.Share(Up(2f)), Is.EqualTo(1f));
        Assert.That(CloudGold.Share(Up(5f)), Is.EqualTo(1f));
        Assert.That(CloudGold.Share(Up(10f)), Is.GreaterThan(0.8f));
        Assert.That(CloudGold.Share(Up(15f)), Is.LessThan(0.5f));
        Assert.That(CloudGold.Share(Up(20f)), Is.EqualTo(0f));
        Assert.That(CloudGold.Share(Up(60f)), Is.EqualTo(0f));
        for (float d = 0f; d < 25f; d += 0.5f)
            Assert.That(CloudGold.Share(Up(d + 0.5f)), Is.LessThanOrEqualTo(CloudGold.Share(Up(d)) + 1e-6f));
    }

    [Test]
    public void GoneByNight()
    {
        Assert.That(CloudGold.Share(Up(-1f)), Is.GreaterThan(0.5f));
        Assert.That(CloudGold.Share(-0.15f), Is.EqualTo(0f));
    }
}
