using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The new sea on a night with little moon (SeaBlue.hlsl, #1712): the reflection's small picture holds the stars far too large, so what the sea takes of it is held to the light of the drawn sky at the line; and from high up at a low sun the swells and the wind's lanes show. Read from the shaders' own text and summed again here, for no Unity is here.
public class SeaByNightTests
{
    static string Shader(string name, [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));

    static double Over => double.Parse(Regex.Match(Shader("SeaBlue.hlsl"), @"\bBlueNightOver = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    static double Number(string name) => double.Parse(Regex.Match(Shader("SeaBlue.hlsl"), $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    static double Share(double soft, double speed)
    {
        double sigma = 1.6 * Math.Sqrt(0.5 * (0.003 + 0.00512 * speed));
        return 0.02 + 0.98 * Math.Pow(1.0 - soft, 5.0 * Math.Exp(-2.69 * sigma)) / (1.0 + 22.7 * Math.Pow(sigma, 1.5));
    }

    static double Calm(double speed) => Math.Min(Share(Number("BlueNightSoft"), Number("BlueNightBreeze")) / Share(Number("BlueNightSoft"), speed), 1.0);

    static double Kept(double light, double line, double night, double fewStars, double calm = 1.0)
    {
        double starry = Math.Clamp(night, 0.0, 1.0) * Math.Clamp(2.0 * fewStars - 1.0, 0.0, 1.0);
        double held = Math.Min(Over * line * calm / light, 1.0);
        return light * (1.0 + (held - 1.0) * starry);
    }

    [Test]
    public void AMoonlessSeaTakesNoMoreThanTheSkyAtTheLineAllows()
    {
        Assert.That(Kept(0.081, 0.0147, 1.0, 1.0), Is.EqualTo(Over * 0.0147).Within(1e-9));
        Assert.That(Kept(0.01, 0.0147, 1.0, 1.0), Is.EqualTo(0.01).Within(1e-9), "a sky no brighter than its line is left as it is");
    }

    [Test]
    public void ACalmNightsSeaIsNoBrighterForMirroringMore()
    {
        const double line = 0.0129, bright = 0.2, soft = 0.15;
        double breeze = Share(soft, 6.5) * Kept(bright, line, 1.0, 1.0);
        foreach (double speed in new[] { 1.0, 3.0, 5.0 })
        {
            Assert.That(Share(soft, speed) * Kept(bright, line, 1.0, 1.0), Is.GreaterThan(breeze * 1.05), $"unheld, {speed} m/s");
            Assert.That(Share(soft, speed) * Kept(bright, line, 1.0, 1.0, Calm(speed)), Is.EqualTo(breeze).Within(breeze * 0.01), $"{speed} m/s");
        }
        Assert.That(Calm(3.0), Is.InRange(0.75, 0.85), "the storm's calm night of the horizon set: 0.85 leaves it 2.8 over its sky, 0.74 at it");
        foreach (double speed in new[] { 6.5, 6.76, 20.0 }) Assert.That(Calm(speed), Is.EqualTo(1.0), "a breeze is left as it was");
    }

    [Test]
    public void ItsWavesStayForWhatHoldsItDoesNotKnowOneFacetFromAnother()
    {
        string blue = Shader("SeaBlue.hlsl"), held = Regex.Match(blue, @"float allowed = (.+);").Groups[1].Value;
        Assert.That(held, Is.EqualTo("BlueNightOver * max(FarHazeWide(toward), 1e-4) * (mirrored ? BlueNightCalm() : 1.0)"));
        Assert.That(Regex.Match(blue, @"float BlueNightCalm\(\)\n\{\n(.+)\n\}").Groups[1].Value, Does.Contain("BlueRough(_SeaWind.w)").And.Not.Contain("sigma"));
        Assert.That(Shader("Sea.shader"), Does.Contain("sky, stormMet), p - _WorldSpaceCameraPos, true), blue);"), "a storm in the water's mirror is held as the sky beside it");
    }

    [Test]
    public void AFullMoonAndTheDayAreLeftAsTheyWere()
    {
        Assert.That(Kept(0.063, 0.0147, 1.0, 0.5), Is.EqualTo(0.063).Within(1e-9));
        Assert.That(Kept(1.4, 0.4, 0.0, 1.0), Is.EqualTo(1.4).Within(1e-9));
    }

    [Test]
    public void TheMirrorAndTheWatersOwnLightAreBothHeld()
    {
        Assert.That(Regex.Matches(Shader("Sea.shader"), @"BlueByNight\(").Count, Is.EqualTo(2));
    }

    [Test]
    public void ADarkStormFarOffLaysNoStripeAcrossTheSea()
    {
        Assert.That(Shader("SeaBlue.hlsl"), Does.Contain("BlueNightOver * max(FarHazeWide(toward)"), "held to the line as a wide eye sees it, not to the one bearing the drop lies on");
    }

    [Test]
    public void WhatALowSunShowsFromHighUpIsCompiledForNobodyLower()
    {
        string sea = Shader("Sea.shader"), outside = Regex.Replace(sea, @"#if defined\(SEA_FROM_HIGH\).*?#e(lse|ndif)", "", RegexOptions.Singleline);
        Assert.That(sea, Does.Contain("HighByLowSun(").And.Contain("1.0 - swellDaylight"));
        Assert.That(outside, Does.Not.Contain("HighByLowSun(").And.Not.Contain("HighGusts("));
    }

    [Test]
    public void FromHighUpTheSkyLiesOnlyOnWhatFacesIt()
    {
        string high = Shader("SeaFromHigh.hlsl");
        double Number(string name) => double.Parse(Regex.Match(high, $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);
        double Level(double towardEye) => Math.Clamp(Number("HighLevelAt") - towardEye * Number("HighLevelSteep"), 0.0, 1.0);
        Assert.That(Level(0.5), Is.EqualTo(0.0), "a side turned to the eye is the dark water");
        Assert.That(Level(-0.5), Is.EqualTo(1.0), "a side turned away holds the sky");
        Assert.That(Level(0.0), Is.InRange(0.4, 0.7));
    }

    [Test]
    public void TowardTheSunAndUnderAShutSkyOnlyDuskChangesTheWater()
    {
        string sea = Shader("Sea.shader");
        Assert.That(sea, Does.Contain("highOpen = (1.0 - BlueShut) * (1.0 - night)").And.Contain("BlueBehind * highOpen, highDusk").And.Contain("highDusk = saturate(_Afterglow.x) * highOpen"));
        Assert.That(Shader("SeaFromHigh.hlsl"), Does.Contain("[branch] if (lit <= 0.0) return color;"));
    }

    [Test]
    public void ByDayAndByMoonlightTheRipplesFromHighUpAreAsTheyWere()
    {
        string sea = Shader("Sea.shader"), high = Shader("SeaFromHigh.hlsl");
        Assert.That(high, Does.Contain("return (1.0 - saturate(sunUp * SwellSunUp)) * (1.0 - saturate(_Night.x));"));
        Assert.That(sea, Does.Contain("ripplesFiner = lerp(1.0, HighFiner, highLowSun * _SeaFromHigh.y)"));
        Assert.That(sea, Does.Contain("highBroken = min(high * (1.0 + HighBrokenBy * highLowSun), 1.0)").And.Contain("farShare = max(farShare, highBroken * highLowSun)"));
        Assert.That(high, Does.Contain("lerp(HighChopNear, HighChopNearLow, lowSun)").And.Contain("lowSun * _SeaFromHigh.x)"));
    }

    [Test]
    public void ThePathUnderTheGlowIsOfTheDuskAloneAndFallsEvenlyToItsSides()
    {
        Assert.That(Shader("Sea.shader"), Does.Contain("[branch] if (highDusk > 0.0) highPath = highDusk * HighPath("));
        double narrow = double.Parse(Regex.Match(Shader("SeaFromHigh.hlsl"), @"\bHighPathNarrow = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);
        double last = 1.0;
        for (int aside = 1; aside <= 60; aside++)
        {
            double path = Math.Pow(Math.Cos(aside * Math.PI / 180.0), narrow);
            Assert.That(last - path, Is.InRange(0.0, 0.035), $"{aside} degrees aside");
            last = path;
        }
        Assert.That(last, Is.LessThan(0.02));
    }
}
