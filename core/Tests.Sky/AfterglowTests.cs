using NUnit.Framework;
using UnityEngine;

// The afterglow: off unless asked for, nothing until the sun's disc touches the sea's line, coming over the whole of the setting and some ten seconds after, whole to 5 degrees under, gone by 10, in no half second a step of its own, and the darks of -sunset-blue handed over and back with it.
public class AfterglowTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(Afterglow.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(Afterglow.Strength(new[] { "Boat.exe", "-not", "afterglow" }), Is.EqualTo(0f));
        Assert.That(Afterglow.Strength(new[] { "Boat.exe", "-afterglow" }), Is.EqualTo(1f));
        Assert.That(Afterglow.Strength(new[] { "Boat.exe", "-afterglow", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(Afterglow.Share(0f, Up(-1f)), Is.EqualTo(0f));
        Assert.That(Afterglow.DarksLeft(0f, Up(-1f)), Is.EqualTo(1f));
    }

    [Test]
    public void NothingUntilTheDiscTouchesTheLine()
    {
        foreach (float up in new[] { 1.61f, 3f, 20f, 85f })
        {
            Assert.That(Afterglow.Share(1f, Up(up)), Is.EqualTo(0f));
            Assert.That(Afterglow.DarksLeft(1f, Up(up)), Is.EqualTo(1f));
        }
    }

    [Test]
    public void WholeSomeTenSecondsAfterTheDiscIsGoneAndGoneByTen()
    {
        Assert.That(Afterglow.Share(1f, Up(0f)), Is.InRange(0.1f, 0.6f));
        Assert.That(Afterglow.Share(1f, Up(-3.5f)), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(Afterglow.Share(1f, Up(-4.99f)), Is.EqualTo(1f).Within(1e-3f));
        Assert.That(Afterglow.Share(1f, Up(-10.01f)), Is.EqualTo(0f));
        Assert.That(Afterglow.Share(1f, Up(-60f)), Is.EqualTo(0f));
    }

    [Test]
    public void ComesAndGoesWithNoStepInHalfASecondOfTheEvenSun()
    {
        const float half = 0.15f;
        for (float up = 3f; up > -12f; up -= half) Assert.That(Mathf.Abs(Afterglow.Share(1f, Up(up)) - Afterglow.Share(1f, Up(up - half))), Is.LessThan(0.05f), $"{up} degrees");
    }

    [Test]
    public void SaysHowFarUnderTheSunIs()
    {
        Assert.That(Afterglow.Shown(1f, Up(-2f), 0.5f).y, Is.EqualTo(2f).Within(1e-3f));
        Assert.That(Afterglow.Shown(1f, Up(0.5f), 0.5f).y, Is.EqualTo(0f));
        Assert.That(Afterglow.Shown(1f, Up(-2f), 0.5f).z, Is.EqualTo(0.5f));
    }
}
