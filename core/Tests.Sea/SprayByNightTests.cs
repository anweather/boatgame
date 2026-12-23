using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// Spray in the dark (Spray.shader): by night a speck is lit by the haze behind it and the moon, not by the light the ground is given so it can be walked on, which stood the crests' spray up as pale round discs over the sea; read from the shader's own text, for no Unity is here.
public class SprayByNightTests
{
    static string Shader([CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sea/Shaders/Spray.shader"));

    static float Number(string name) => float.Parse(Regex.Match(Shader(), name + @" = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    [Test]
    public void EveryKindOfSprayTakesTheNightsOwnLight()
    {
        var lights = Regex.Matches(Shader(), @"half3 lit = (.*);");
        Assert.That(lights.Count, Is.EqualTo(2));
        foreach (Match light in lights) Assert.That(light.Groups[1].Value, Does.StartWith("ByNight("));
    }

    [Test]
    public void ASpeckIsBarelySeenAgainstAMoonlessSky()
    {
        const float haze = 0.0133f, ground = 0.06f, thickest = 0.7f;
        float before = haze + (1.5f * ground - haze) * thickest, now = haze + (Number("NightSpray") * haze - haze) * thickest;
        Assert.That(before / haze, Is.GreaterThan(4f));
        Assert.That(now / haze, Is.InRange(1f, 1.3f));
    }

    [Test]
    public void ByDayItIsLitAsItWas()
    {
        Assert.That(Shader(), Does.Contain("saturate(_Night.x)"));
        Assert.That(Shader(), Does.Contain("GetMainLight().color * 0.45 + SampleSH(half3(0, 1, 0)) * 1.5,"));
        Assert.That(Shader(), Does.Contain("sun.color * (0.4 + 0.9 * behind) + SampleSH(half3(0, 1, 0)) * 2.3,"));
    }
}
