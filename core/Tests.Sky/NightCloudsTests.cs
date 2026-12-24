// A covered night is never black (NightClouds): nothing by day, on a clear night or under single clouds, twice as much with the moon behind the cloud as without, darker than a clear moonless sky even to an eye used to it, no step anywhere, half a minute to get used to the dark and a second or two to lose it to a fire; and the shader asks nothing of a sky that does not glow.
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class NightCloudsTests
{
    static float Seen(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static readonly WeatherCells.Local Covered = new() { humidity = 0.9f, overcast = 0.5f };

    static float GetsUsed(float closed, float night, float moon, float fireDim, float seconds, float from = 0f)
    {
        for (float t = 0f; t < seconds; t += 0.05f) from = NightClouds.Eye(from, closed, night, moon, fireDim, 0.05f);
        return from;
    }

    [Test]
    public void NothingByDayOrOnAClearNight()
    {
        Assert.That(NightClouds.Glow(1f, 0f, 1f, 1f, 1f), Is.EqualTo(Vector3.zero));
        Assert.That(NightClouds.Closed(default), Is.EqualTo(0f));
        Assert.That(NightClouds.Closed(new WeatherCells.Local { humidity = 0.45f }), Is.EqualTo(0f), "single clouds");
        Assert.That(NightClouds.Closed(Covered), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(NightClouds.Closed(new WeatherCells.Local { rainSheet = 0.6f }), Is.EqualTo(1f).Within(1e-5f), "under rain");
        Assert.That(GetsUsed(0f, 1f, 0f, 1f, 60f), Is.EqualTo(0f), "a clear moonless night stays as dark as its sky (D60)");
    }

    [Test]
    public void TheMoonLightsTheCloudAndWithoutOneItIsTheDarkestThereIs()
    {
        const float clearSky = 0.0135f;
        float used = Seen(NightClouds.Glow(1f, 1f, 0f, 1f, 1f)), fresh = Seen(NightClouds.Glow(1f, 1f, 0f, 0f, 1f)), moonlit = Seen(NightClouds.Glow(1f, 1f, 1f, 0f, 1f));
        Assert.That(moonlit, Is.GreaterThan(fresh * 1.9f));
        Assert.That(used, Is.InRange(fresh * 1.5f, clearSky * 0.7f));
    }

    [Test]
    public void HalfAMinuteToGetUsedToItAndAFireTakesItAway()
    {
        Assert.That(GetsUsed(1f, 1f, 0f, 1f, 10f), Is.InRange(0.3f, 0.36f));
        Assert.That(GetsUsed(1f, 1f, 0f, 1f, NightClouds.GetsUsed + 1f), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(GetsUsed(1f, 1f, 0f, 0.3f, 2f, 1f), Is.EqualTo(0f), "a torch in the hand");
        Assert.That(GetsUsed(1f, 1f, 1f, 1f, 60f), Is.EqualTo(0f), "nothing to get used to under a moon");
    }

    [Test]
    public void NoStepAsTheMoonRisesOrTheCloudCloses()
    {
        const float step = 0.002f;
        for (float t = 0f; t < 1f; t += step)
        {
            Assert.That(Mathf.Abs(Seen(NightClouds.Glow(1f, 1f, t + step, 0f, 1f)) - Seen(NightClouds.Glow(1f, 1f, t, 0f, 1f))), Is.LessThan(1e-4f));
            var (a, b) = (new WeatherCells.Local { humidity = t }, new WeatherCells.Local { humidity = t + step });
            Assert.That(NightClouds.Closed(b) - NightClouds.Closed(a), Is.InRange(0f, 0.02f));
        }
    }

    [Test]
    public void TheSkyAsksOnlyWhenItGlowsAndAfterTheSilver()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string over = File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders/SkyOver.hlsl"));
        Assert.That(over, Does.Match(@"seen = Silvered\([^;]*;\s+\[branch\] if \(_CloudGlow\.g > 0\.0\) seen = CloudGlows\("));
    }
}
