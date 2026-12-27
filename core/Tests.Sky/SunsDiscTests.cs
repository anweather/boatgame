using System.IO;
using NUnit.Framework;
using UnityEngine;

// The light of what is left of the sun's disc (SunsDisc), and the sun's light given over to the moon's (Sky.SunKept): from ten degrees up to twelve under, a step the even sun makes in half a second changes neither by more than a little; half the disc gives half the light; nothing is left once the last sliver is gone; a sun well up is as it was; when the moon becomes the light the sun's has gone; and with every switch off none of it is there. The sun itself is drawn by the skybox alone, behind the clouds (#466).
public class SunsDiscTests
{
    const float HalfSecond = 0.15f;

    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    static Vector3 Way(float degrees) => new(-Mathf.Cos(degrees * Mathf.Deg2Rad), Up(degrees), 0f);

    [Test]
    public void AsManyPartsOfTheDiscAsStandOverTheLine()
    {
        Assert.That(SunsDisc.Left(0f), Is.EqualTo(0.5f).Within(1e-5f));
        Assert.That(SunsDisc.Left(SunsDisc.Radius), Is.EqualTo(1f));
        Assert.That(SunsDisc.Left(-SunsDisc.Radius), Is.EqualTo(0f));
        Assert.That(SunsDisc.Middle(0f), Is.EqualTo(SunsDisc.Radius * 4f / (3f * Mathf.PI)).Within(1e-5f));
    }

    [Test]
    public void TheLightGoesWithTheDiscAndNeverAtOnce()
    {
        float whole = SunsDisc.Through(Way(3f), true).x;
        for (float up = 10f; up > -12f; up -= HalfSecond)
        {
            Vector3 a = SunsDisc.Through(Way(up), true), b = SunsDisc.Through(Way(up - HalfSecond), true);
            Assert.That(b.x, Is.LessThanOrEqualTo(a.x + 1e-5f), $"{up} degrees");
            Assert.That(a.x - b.x, Is.LessThan(whole * 0.13f), $"{up} degrees");
            Assert.That((SunsDisc.Way(Way(up), true) - SunsDisc.Way(Way(up - HalfSecond), true)).magnitude, Is.LessThan(0.006f), $"{up} degrees");
        }
        Assert.That(SunsDisc.Through(Way(-0.5f), true).x, Is.GreaterThan(0f), "half the disc is still up");
        Assert.That(SunsDisc.Through(Way(-1.7f), true), Is.EqualTo(Vector3.zero));
    }

    [Test]
    public void OnlyALightOneCanSeeThrowsAShade()
    {
        Assert.That(SunsDisc.Shades(SunsDisc.Through(Way(-43f), true)), Is.False, "a night with no moon");
        Assert.That(SunsDisc.Shades(SunsDisc.Through(Way(-43f), false)), Is.False, "a night with no moon, every look off");
        Assert.That(SunsDisc.Shades(SunsDisc.Through(Way(-0.5f), true)), Is.True, "half the disc is still up");
        Assert.That(SunsDisc.Shades(new Vector3(0.62f, 0.74f, 1f) * 0.001f), Is.True, "a thin moon");
    }

    [Test]
    public void ASunWellUpIsAsItWas()
    {
        foreach (float up in new[] { 2f, 7f, 40f, 88f })
        {
            Assert.That(SunsDisc.Way(Way(up), true), Is.EqualTo(Way(up)));
            Assert.That(SunsDisc.Through(Way(up), true), Is.EqualTo(Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, Up(up))));
        }
    }

    [Test]
    public void TheMoonFindsTheSunsLightGoneAndAMoonlessDuskKeepsIt()
    {
        for (float moon = -0.03f; moon <= 1f; moon += 0.1f) Assert.That(Sky.SunKept(Sky.MoonTakesOver, moon, true), Is.EqualTo(0f).Within(1e-6f));
        Assert.That(Sky.SunKept(-0.3f, -0.2f, true), Is.EqualTo(1f));
        Assert.That(Sky.SunKept(0f, 1f, true), Is.EqualTo(1f));
        for (float up = 0f; up > -12f; up -= HalfSecond) Assert.That(Sky.SunKept(Up(up), 0.5f, true) - Sky.SunKept(Up(up - HalfSecond), 0.5f, true), Is.LessThan(0.06f));
    }

    [Test]
    public void WithEverySwitchOffTheLightIsTheDiscsMiddlesAsItWas()
    {
        for (float up = 10f; up > -12f; up -= HalfSecond)
        {
            Assert.That(SunsDisc.Way(Way(up), false), Is.EqualTo(Way(up)));
            Assert.That(SunsDisc.Through(Way(up), false), Is.EqualTo(Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, Way(up).y)));
            Assert.That(Sky.SunKept(Up(up), 0.5f, false), Is.EqualTo(1f));
        }
    }

    [Test]
    public void TheMendsComeWithTheSlowSunOrAnyLook()
    {
        Assert.IsFalse(SunsDisc.Steady(false, SkyLooks.None, 0f));
        Assert.IsTrue(SunsDisc.Steady(true, SkyLooks.None, 0f));
        Assert.IsTrue(SunsDisc.Steady(false, SkyLooks.None, 1f));
        foreach (string look in SkyLooks.Every) Assert.IsTrue(SunsDisc.Steady(false, look, 0f), look);
    }

    [Test]
    public void OnlyTheSkyboxDrawsTheSunSoNoHazePaintsItOnACloud()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
        foreach (string file in Directory.GetFiles(shaders))
        {
            string name = Path.GetFileName(file);
            if (name.EndsWith(".meta") || name is "SunSeen.hlsl" or "Sky.shader") continue;
            Assert.That(File.ReadAllText(file), Does.Not.Contain("WithTheSun(").And.Not.Contain("SunSeen.hlsl"), name);
        }
        string air = File.ReadAllText(Path.Combine(shaders, "SkyCommon.hlsl"));
        air = air.Substring(air.IndexOf("float3 Atmosphere(float3 d, float3 sun)"));
        Assert.That(air.Substring(0, air.IndexOf("\n}")), Does.Not.Contain("_SunDisc").And.Not.Contain("SunHeart"), "the air's own colour, which every haze takes, has no sun in it");
    }
}
