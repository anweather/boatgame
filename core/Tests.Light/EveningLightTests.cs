using NUnit.Framework;
using UnityEngine;

// The evening's light on the land (#1644): on with no switch since D65, nothing when left out, nothing at noon or once the sun is well down, the most with the sun low, the hill's shadow let go before it reaches the village under it.
public class EveningLightTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    [TearDown]
    public void AsBefore() => EveningLight.Strength = 0f;

    static void AsItWas(float degrees)
    {
        var red = new Vector3(0.5f, 0.1f, 0.01f);
        Assert.That(EveningLight.Sun(Up(degrees)), Is.EqualTo(1f).Within(1e-5f), $"the sun at {degrees}");
        Assert.That(EveningLight.SunThrough(Up(degrees)), Is.EqualTo(0f).Within(1e-5f), $"the hill at {degrees}");
        Assert.That(EveningLight.BladesCatch(Up(degrees)), Is.EqualTo(0f).Within(1e-5f), $"the grass at {degrees}");
        Assert.That(EveningLight.Colour(red, Up(degrees)), Is.EqualTo(red), $"the colour at {degrees}");
    }

    [Test]
    public void OnWithNoSwitchAndNothingWhenLeftOut()
    {
        Assert.That(EveningLight.Asked(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(EveningLight.Asked(new[] { "Boat.exe", "-not", "evening-light" }), Is.EqualTo(0f));
        Assert.That(EveningLight.Asked(new[] { "Boat.exe", "-evening-light" }), Is.EqualTo(1f));
        Assert.That(EveningLight.Asked(new[] { "Boat.exe", "-evening-light", "0.5" }), Is.EqualTo(0.5f));
        foreach (float degrees in new[] { 75f, 29f, 7f, 2f, -20f }) AsItWas(degrees);
        Assert.That(EveningLight.Shade(3f, Up(7f)), Is.EqualTo(1f));
        Assert.That(EveningLight.ShadeTint(Up(7f)), Is.EqualTo(Vector3.one));
        Assert.That(EveningLight.CloudsLeast(Up(7f)), Is.EqualTo(EveningLight.CloudsTake));
    }

    [Test]
    public void NothingAtNoonOrByNight()
    {
        EveningLight.Strength = 1f;
        AsItWas(75f);
        AsItWas(-10f);
        Assert.That(EveningLight.CloudsLeast(Up(75f)), Is.EqualTo(EveningLight.CloudsTake).Within(1e-5f));
    }

    [Test]
    public void TheMostWithTheSunLow()
    {
        EveningLight.Strength = 1f;
        Assert.That(EveningLight.Sun(Up(7f)), Is.EqualTo(EveningLight.SunMore).Within(1e-3f));
        Assert.That(EveningLight.Sun(Up(2f)), Is.EqualTo(EveningLight.SunMoreAtTheLine).Within(1e-3f));
        Assert.That(EveningLight.Sun(Up(21.7f)), Is.GreaterThan(1f).And.LessThan(1.5f));
        Assert.That(EveningLight.Shade(3f, Up(7f)), Is.EqualTo(Mathf.Pow(3f, EveningLight.ShadeMore)).Within(1e-3f));
        Assert.That(EveningLight.Colour(new Vector3(1f, 0.2f, 0.01f), Up(2f)).y, Is.EqualTo(EveningLight.LineGold.y).Within(1e-3f));
    }

    [Test]
    public void HowMuchBluerTheShadeIsMadeIsToldToWhatAsksHowGreyTheSkyIs()
    {
        EveningLight.Strength = 1f;
        foreach (float degrees in new[] { 75f, 38f, 25f, 12f, 1.5f, -3f, -10f })
        {
            var grey = Vector3.Scale(new Vector3(0.2f, 0.22f, 0.25f), EveningLight.ShadeTint(Up(degrees)));
            Assert.That(grey.z / (grey.x * (1f + EveningLight.ShadeCooled(Up(degrees)))), Is.EqualTo(1.25f).Within(1e-4f), $"the sun at {degrees}");
        }
        Assert.That(EveningLight.ShadeCooled(Up(75f)), Is.EqualTo(0f).Within(1e-6f));
        Assert.That(EveningLight.ShadeCooled(Up(1.5f)), Is.EqualTo(0.452f).Within(1e-2f));
    }

    [Test]
    public void TheHillLetsTheSunByBeforeItsShadowReachesTheVillage()
    {
        EveningLight.Strength = 1f;
        Assert.That(EveningLight.SunThrough(Up(18f)), Is.EqualTo(EveningLight.Through).Within(1e-5f));
        Assert.That(EveningLight.SunThrough(Up(40f)), Is.EqualTo(0f).Within(1e-5f));
    }
}
