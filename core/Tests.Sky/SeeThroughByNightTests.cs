using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The see-through things in the dark (#1689): by night smoke, a peak's cap of cloud, its rain and a waterfall's mist take the haze's light and not the light the ground is given to be walked on, which stood the home island's cap in the sky as a row of pale plates; by day they are lit as they were; and a cap's heaps thin so evenly to their rims that none shows an edge over another. Read from the shaders' own text, for no Unity is here.
public class SeeThroughByNightTests
{
    const float Haze = 0.0131f, Ground = 0.056f;

    static string Shader(string file, [CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", file));

    static float Number(string shader, string name) => float.Parse(Regex.Match(shader, name + @" = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    [TestCase("Land/Shaders/Smoke.shader", 1.1f)]
    [TestCase("Far/Shaders/FarCap.shader", 1.3f)]
    [TestCase("Land/Shaders/FallsMist.shader", 1.1f)]
    public void TheSkysLightIsAskedOnceAtTheCornersAndGivesWayByNight(string file, float byDay)
    {
        string shader = Shader(file);
        Assert.That(Regex.Matches(shader, "SampleSH").Count, Is.EqualTo(1));
        Assert.That(shader, Does.Contain("SkyLightBy(SampleSH(half3(0, 1, 0)) * " + byDay.ToString(CultureInfo.InvariantCulture)));
        Assert.That(shader, Does.Match(@"SkyLightBy\(.*(_Night\.x|_FarCap\.w)\);"));
        Assert.That(shader.IndexOf("SampleSH"), Is.LessThan(shader.IndexOf("half4 Frag(")));
    }

    [Test]
    public void ByDayTheSharedSumIsTheDaysLight() =>
        Assert.That(Shader("Air/Shaders/Air.hlsl"), Does.Contain("return lerp(byDay, HazeToward(trueWS - _WorldSpaceCameraPos) * byNight, (half)saturate(night));"));

    [Test]
    public void TheRainUnderACapIsTheHazesOwnColourByNight() =>
        Assert.That(Shader("Far/Shaders/FarRain.shader"), Does.Contain("0.6 * (1.0 - saturate(_FarRain.z))"));

    [Test]
    public void TheSkyHandsTheFarShadersTheNight()
    {
        string beacon = Shader("Sky/ForestBeacon.cs");
        Assert.That(beacon, Does.Contain("night = sky.Night;"));
        Assert.That(beacon, Does.Contain("new Vector4(c.rain * rainThick, drift, night, 0f)"));
        Assert.That(beacon, Does.Contain("near, night)"));
    }

    [TestCase(0.45f)]
    [TestCase(0.9f)]
    [TestCase(1f)]
    public void NoSmokeOrSteamIsPaleByNight(float albedo)
    {
        string shader = Shader("Land/Shaders/Smoke.shader");
        float light = System.Math.Min(Number(shader, "NightSmoke"), Number(shader, "NightPalest") / albedo);
        Assert.That(albedo * 1.1f * Ground / Haze, Is.GreaterThan(2f));
        Assert.That(albedo * light, Is.InRange(0.7f, 1f));
    }

    [Test]
    public void ACapsHeapsThinOverMostOfTheirWidth() =>
        Assert.That(Number(Shader("Far/Shaders/FarCap.shader"), "RimWide"), Is.GreaterThan(0.6f));
}
