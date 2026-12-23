using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// White water by a low sun (FoamByLowSun.hlsl): under the sun and the sky of 17:30 foam that faces the sun is a pale gold and foam in its own shade is blue, neither the colour of rust; by a high sun and by night its light is what it was. And the far whitecaps are as many as the wind makes, not times over. Read from the shaders' own text and summed again here, for no Unity is here.
public class FoamByLowSunTests
{
    static readonly double[] sun = { 0.794, 0.394, 0.117 }, sky = { 0.0701, 0.0733, 0.0937 }, lum = { 0.2126, 0.7152, 0.0722 };

    static string Shader(string name, [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));

    static double Number(string name) => double.Parse(Regex.Match(Shader("FoamByLowSun.hlsl"), $@"\b{name} = (-?[\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    static double[] Three(string name) =>
        Array.ConvertAll(Regex.Match(Shader("FoamByLowSun.hlsl"), $@"\b{name} = half3\(([^)]+)\)").Groups[1].Value.Split(','), v => double.Parse(v, CultureInfo.InvariantCulture));

    static double Bright(double[] c) => c[0] * lum[0] + c[1] * lum[1] + c[2] * lum[2];

    static double[] Lit(double share)
    {
        double[] gold = Three("FoamGold"), shade = Three("FoamShade");
        double gilded = Number("FoamGilded"), more = Number("FoamSkyMore");
        var lit = new double[3];
        for (int c = 0; c < 3; c++)
            lit[c] = (sky[c] * 0.4 + Bright(sky) * shade[c] * 0.6) * more + (sun[c] * (1 - gilded) + Bright(sun) * gold[c] * gilded) * share;
        return lit;
    }

    [Test]
    public void FoamFacingALowSunIsPaleGoldAndNotRust()
    {
        var lit = Lit(Number("FoamSunMost"));
        double before = (0.0701 * 1.7 + 0.397) / (0.0937 * 1.7 + 0.0585);
        Assert.That(before, Is.GreaterThan(2.3));
        Assert.That(lit[0], Is.GreaterThan(lit[1]));
        Assert.That(lit[1], Is.GreaterThan(lit[2]));
        Assert.That(lit[0] / lit[2], Is.InRange(1.2, 1.9));
    }

    [Test]
    public void FoamInItsOwnShadeIsBlue()
    {
        var lit = Lit(Number("FoamSunLeast"));
        Assert.That(lit[2], Is.GreaterThan(lit[0] * 0.98));
        Assert.That(Bright(lit), Is.LessThan(Bright(Lit(Number("FoamSunMost"))) * 0.6));
    }

    [Test]
    public void ByAHighSunAndByNightItsLightIsWhatItWas()
    {
        Assert.That(Number("FoamSunHigh"), Is.LessThanOrEqualTo(0.5));
        Assert.That(Shader("FoamByLowSun.hlsl"), Does.Contain("(1.0 - smoothstep(FoamSunLow, FoamSunHigh, sunY)) * (1.0 - saturate(_Night.x))"));
    }

    [Test]
    public void TheFarthestWhitecapsAreAsManyAsTheWindMakes() =>
        Assert.That(Shader("Sea.shader"), Does.Contain("TornSpecks(still, stillDx, stillDy, caps / blows.more)"));
}
