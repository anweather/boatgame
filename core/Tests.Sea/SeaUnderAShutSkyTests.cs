using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The new sea under a shut sky (SeaBlue.hlsl): the water's own colour falls with the light that enters it, it is slate and not blue, and the grey over it lies on it as grey; at a low sun too when the weather itself is shut (#1712); under an open sky and by night nothing of this is asked. Read from the shader's own text and summed again here, for no Unity is here.
public class SeaUnderAShutSkyTests
{
    static readonly double[] grey = { 0.207, 0.226, 0.257 }, blue = { 0.108, 0.165, 0.285 };

    static string Shader(string name = "SeaBlue.hlsl", [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));

    static double Number(string name) => double.Parse(Regex.Match(Shader(), $@"\b{name} = (-?[\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    static double[] Slate => Array.ConvertAll(Regex.Match(Shader(), @"\bBlueSlate = half3\(([^)]+)\)").Groups[1].Value.Split(','), v => double.Parse(v, CultureInfo.InvariantCulture));

    static double Eased(double from, double to, double at)
    {
        double t = Math.Clamp((at - from) / (to - from), 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }

    static double Shut(double[] above, double gloom, double sunDim, double sunY, double cooled = 0.0) =>
        Math.Max(Eased(Number("BlueShutFrom"), Number("BlueShutWhole"), gloom) * Eased(Number("BlueShutUnlit"), 0.0, sunY), Eased(Number("BlueDimFrom"), Number("BlueDimWhole"), 1.0 - sunDim) * Eased(Number("BlueSunLow"), Number("BlueSunHigh"), sunY))
        * (1.0 - Eased(Number("BlueGreyAbove"), Number("BlueBlueAbove"), above[2] / (above[0] * (Shader().Contains("above.r * (1.0 + _SkyHere.w)") ? 1.0 + cooled : 1.0))));

    [Test]
    public void AShutSkyIsShutAndAnOpenOneIsNot()
    {
        Assert.That(Shut(grey, 0.57, 0.4, 0.96), Is.EqualTo(1.0).Within(1e-9), "noon under a closed deck");
        Assert.That(Shut(grey, 0.0, 0.35, 0.96), Is.EqualTo(1.0).Within(1e-9), "noon under a front's grey veil");
        Assert.That(Shut(blue, 0.0, 1.0, 0.96), Is.Zero, "a clear noon");
        Assert.That(Shut(blue, 0.4, 0.4, 0.96), Is.Zero, "blue overhead");
        Assert.That(Shut(grey, 0.57, 0.4, 0.02), Is.EqualTo(1.0).Within(1e-9), "a grey dusk is grey");
        Assert.That(Shut(grey, 0.57, 0.4, -0.13), Is.Zero, "a grey dawn before the sun is up");
        Assert.That(Shut(grey, 0.0, 0.4, 0.02), Is.Zero, "a cloud before the evening's sun, the sky open");
    }

    [Test]
    public void AGreyDuskIsGreyUnderTheLightTheEveningCoolsForTheLand()
    {
        var cool = Array.ConvertAll(Regex.Match(Shader("../../Light/EveningLight.cs"), @"ShadeCool = new\(([^)]+)\)").Groups[1].Value.Split(','), v => double.Parse(v.Trim().TrimEnd('f'), CultureInfo.InvariantCulture));
        foreach (double share in new[] { 0.25, 0.5, 1.0 })
        {
            double[] Cooled(double[] above) => new[] { above[0] * (1.0 + (cool[0] - 1.0) * share), above[1] * (1.0 + (cool[1] - 1.0) * share), above[2] * (1.0 + (cool[2] - 1.0) * share) };
            double cooled = (1.0 + (cool[2] - 1.0) * share) / (1.0 + (cool[0] - 1.0) * share) - 1.0;
            Assert.That(Shut(Cooled(grey), 0.48, 1.0, 0.026, cooled), Is.EqualTo(Shut(grey, 0.48, 1.0, 0.026)).Within(1e-9).And.GreaterThan(0.95), $"a grey dusk, {share} of the evening's cooling");
            Assert.That(Shut(Cooled(blue), 0.48, 1.0, 0.026, cooled), Is.Zero, "blue overhead");
        }
        Assert.That(Shader("../../Sky/Sky.cs"), Does.Contain("Here.Seen.overcast, shadeCooled));").And.Contain("FarHazeNow(fogColor, EveningLight.ShadeCooled(sunUp));"));
    }

    [Test]
    public void TheWatersOwnColourFallsWithTheLightThatEntersIt()
    {
        Assert.That(Shader(), Does.Contain("open = lerp(open, BlueSlate * light * seen, BlueShut);"));
        Assert.That(Shader(), Does.Contain("open = lerp(BlueLowWater(into, sunward), open, BlueUp);"));
        double Own(double share, int c) => Slate[c] * grey[c] * share;
        for (int c = 0; c < 3; c++) Assert.That(Own(0.5, c), Is.EqualTo(Own(1.0, c) * 0.5).Within(1e-9));
    }

    [Test]
    public void ItIsSlateAndDarkerThanTheSkyOverIt()
    {
        double r = Slate[0] * grey[0], g = Slate[1] * grey[1], b = Slate[2] * grey[2];
        Assert.That(b / g, Is.InRange(0.9, 1.5));
        Assert.That(g, Is.LessThan(grey[1] * 0.12));
        Assert.That(r, Is.GreaterThan(b * 0.25));
    }

    [Test]
    public void TheGreyOverItLiesOnItAsGreyBeforeAnyTint()
    {
        string shader = Shader();
        string mirrored = shader[shader.IndexOf("half3 BlueSky(", StringComparison.Ordinal)..shader.IndexOf("float BlueStarry()", StringComparison.Ordinal)];
        Assert.That(mirrored, Does.Contain("[branch] if (BlueShut >= 1.0) return sky;").And.Contain("return lerp(open, sky, BlueShut);").And.Not.Contain(" sky ="));
        Assert.That(Shader("Sea.shader"), Does.Contain("BlueShutUnder(SampleSH(half3(0, 1, 0)), toSun.y)").And.Contain("BlueShut = StormRaised(input.atTheEye.w,"));
    }
}
