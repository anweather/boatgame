using NUnit.Framework;
using UnityEngine;

// The torn foam's switch and its sums (FoamTorn): off unless asked for, the same after a second whatever the frame rate, and spread along the wind.
public class FoamTornTests
{
    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-not", "foam-torn" }), Is.EqualTo(0f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-foam-torn" }), Is.EqualTo(1f));
        Assert.That(FoamTorn.Strength(new[] { "Boat.exe", "-foam-torn", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(FoamTorn.Shown(0f).x, Is.EqualTo(0f));
    }

    [Test]
    public void FadesAsFastAtAnyFrameRate()
    {
        Vector4 slow = FoamTorn.Laid(3f, 0.05f), fast = FoamTorn.Laid(3f, 0.01f);
        Assert.That(Mathf.Pow(fast.y, 5f), Is.EqualTo(slow.y).Within(1e-4f));
        Assert.That(Mathf.Pow(fast.z, 5f), Is.EqualTo(slow.z).Within(1e-4f));
        Assert.That(Mathf.Pow(fast.w, 5f), Is.EqualTo(slow.w).Within(1e-4f));
        Assert.That(FoamTorn.Spread(Vector2.up, 0.05f).z, Is.EqualTo(5f * FoamTorn.Spread(Vector2.up, 0.01f).z).Within(1e-5f));
    }

    [Test]
    public void SpreadsAlongTheWindAndNeverPastWhole()
    {
        var spread = FoamTorn.Spread(new Vector2(3f, 4f), 10f);
        Assert.That(spread.x, Is.EqualTo(0.6f).Within(1e-5f));
        Assert.That(spread.y, Is.EqualTo(0.8f).Within(1e-5f));
        Assert.That(2f * spread.z, Is.LessThan(1f));
        Assert.That(4f * spread.w, Is.LessThan(1f));
    }

    [Test]
    public void NothingChangesWithNoTimePassing()
    {
        var laid = FoamTorn.Laid(3f, 0f);
        Assert.That(new[] { laid.y, laid.z, laid.w }, Is.All.EqualTo(1f));
        Assert.That(FoamTorn.Spread(Vector2.up, 0f).z, Is.EqualTo(0f));
    }
}
