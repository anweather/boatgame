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

    static bool HeldByItsShare => Shader("SeaBlue.hlsl").Contains("* min(1.0 / max(BlueNightOver * mirrored, 1e-2), 1.0);");

    static double Kept(double light, double line, double night, double fewStars, double mirrored = 0.0)
    {
        double starry = Math.Clamp(night, 0.0, 1.0) * Math.Clamp(2.0 * fewStars - 1.0, 0.0, 1.0);
        double held = Math.Min(Over * line * (HeldByItsShare ? Math.Min(1.0 / Math.Max(Over * mirrored, 1e-2), 1.0) : 1.0) / light, 1.0);
        return light * (1.0 + (held - 1.0) * starry);
    }

    [Test]
    public void AMoonlessSeaTakesNoMoreThanTheSkyAtTheLineAllows()
    {
        Assert.That(Kept(0.081, 0.0147, 1.0, 1.0), Is.EqualTo(Over * 0.0147).Within(1e-9));
        Assert.That(Kept(0.01, 0.0147, 1.0, 1.0), Is.EqualTo(0.01).Within(1e-9), "a sky no brighter than its line is left as it is");
    }

    [Test]
    public void ACalmNightsSeaMirrorsNoMoreThanItsSkyHoldsAtTheLine()
    {
        const double line = 0.0129, bright = 0.2;
        foreach (double share in new[] { 0.35, 0.46, 0.7, 0.93 })
            Assert.That(share * Kept(bright, line, 1.0, 1.0, share), Is.LessThanOrEqualTo(line * 1.0001), $"a sea that mirrors {share} of what is over it");
        Assert.That(Kept(bright, line, 1.0, 1.0, 0.2), Is.EqualTo(Over * line).Within(1e-9), "water one looks down into is left as it was");
        Assert.That(Shader("Sea.shader"), Does.Contain("sky, stormMet), p - _WorldSpaceCameraPos, mirrorShare), blue);"), "a storm in the water's mirror is held as the sky beside it");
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
}
