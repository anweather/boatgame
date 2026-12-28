using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Haze that lies low (LowHaze, -low-haze): between land under 60 m and an eye near the sea nothing is other than before, bit for bit in the air left of a thing and so in the picture; a mountain's head stands clearer than its foot; the one-step sum against the haze added up along the true line over the round world, from the sea and from the city above the clouds; more is met the farther and the lower, with no step anywhere; rain, fog and the water keep their own; and the shader's sum has the same numbers and the same lines.
public class LowHazeTests
{
    const float Bend = 1f / 2.0e6f;

    static Air In(float humidity, float dark = 0f, float fog = 0f) => Air.Of(Air.Clear, dark, dark, humidity, fog, fog > 0f ? 1f : 0f, 0f, 0f, Color.white);

    static float Before(Air air, float eye, float high, float flat) => air.Seen(Mathf.Sqrt(flat * flat + (high - eye) * (high - eye)));

    static double AddedUp(Air air, double eye, double high, double flat)
    {
        double low = LowHaze.Share(air), clear = air.Linear - low, sum = 0;
        double dist = Math.Sqrt(flat * flat + (high - eye) * (high - eye));
        const int steps = 4000;
        for (int i = 0; i < steps; i++)
        {
            double t = (i + 0.5) / steps, at = eye + (high - eye) * t - flat * flat * t * (1 - t) * 0.5 * Bend;
            sum += low * Math.Exp(-Math.Max(at - LowHaze.Even, 0) / LowHaze.High) + clear * Math.Exp(-Math.Max(at - LowHaze.Even, 0) / LowHaze.ClearHigh);
        }
        return Math.Exp(-sum / steps * dist);
    }

    [Test]
    public void LandUnderSixtyMetresIsAsItWasToWithinAStepOfColour()
    {
        float worst = 0f;
        foreach (float humidity in new[] { 0.2f, 0.5f, 0.8f, 0.95f })
            foreach (float dark in new[] { 0f, 1f })
                foreach (float eye in new[] { 0.5f, 2.5f, 12f, 60f })
                    for (float high = 0f; high <= 60f; high += 3f)
                        for (float flat = 50f; flat < 60000f; flat *= 1.3f)
                            worst = Mathf.Max(worst, Mathf.Abs(LowHaze.Seen(In(humidity, dark), eye, high, flat, Bend) - Before(In(humidity, dark), eye, high, flat)));
        TestContext.Out?.WriteLine($"at most {worst * 255f:0.0000} of a step in 255 between black and white");
        Assert.That(worst * 255f, Is.LessThan(0.05f));
    }

    [Test]
    public void TheOneStepSumIsTheHazeAddedUpAlongTheLine()
    {
        double worst = 0;
        foreach (float humidity in new[] { 0.3f, 0.5f, 0.8f })
            foreach (var (eye, high, flat) in new[] { (2.5f, 285f, 5000f), (2.5f, 285f, 20000f), (2.5f, 1088f, 12000f), (2.5f, 1088f, 25000f), (2.5f, 3230f, 25000f), (2.5f, 1500f, 50000f), (2.5f, 3230f, 50000f), (2.5f, 3230f, 90000f),
                (1400f, 0f, 3000f), (1400f, 0f, 30000f), (2225f, 0f, 20000f), (2225f, 0f, 60000f), (2225f, 0f, 90000f), (2225f, 3230f, 1500f), (2225f, 2224.6f, 40000f), (1400f, 1800f, 60000f) })
            {
                var air = In(humidity);
                double one = LowHaze.Seen(air, eye, high, flat, Bend), added = AddedUp(air, eye, high, flat);
                worst = Math.Max(worst, Math.Abs(one - added));
                TestContext.Out?.WriteLine($"humidity {humidity}, eye {eye}, {high} m at {flat / 1000f} km: before {Before(air, eye, high, flat):0.000}, now {one:0.000}, added up {added:0.000}");
            }
        Assert.That(worst, Is.LessThan(0.012));
    }

    [Test]
    public void AHeadStandsClearerThanItsFootAndNoPlaceIsHazierThanBefore()
    {
        foreach (float humidity in new[] { 0.4f, 0.8f })
            foreach (float flat in new[] { 12000f, 25000f, 50000f, 90000f })
            {
                var air = In(humidity);
                float foot = LowHaze.Seen(air, 2.5f, 100f, flat, Bend), last = foot;
                Assert.That(foot, Is.EqualTo(Before(air, 2.5f, 100f, flat)).Within(1e-4f));
                for (float high = 110f; high <= 3230f; high += 10f)
                {
                    float seen = LowHaze.Seen(air, 2.5f, high, flat, Bend);
                    Assert.That(seen, Is.GreaterThanOrEqualTo(Before(air, 2.5f, high, flat) - 1e-5f));
                    Assert.That(seen, Is.GreaterThanOrEqualTo(last - 2e-4f), $"{high} m at {flat} m, humidity {humidity}");
                    Assert.That(seen - last, Is.LessThan(0.004f), "no step on the way up");
                    last = seen;
                }
                Assert.That(last, Is.GreaterThan(foot * 1.05f));
            }
    }

    [Test]
    public void AHeadIsAskedHowFarItIsSeenAndNotAFoot()
    {
        var air = In(0.8f);
        Assert.That(LowHaze.Thinned(air, 2.5f, 60f).reach, Is.EqualTo(air.reach).Within(1f));
        Assert.That(LowHaze.Thinned(air, 2.5f, 3230f).reach, Is.GreaterThan(air.reach * 1.5f));
        Assert.That(LowHaze.Toward(air, 2.5f, 3230f).reach, Is.EqualTo(air.reach), "not asked for");
    }

    [Test]
    public void ThereIsNoStepWhereTheEyeAndThePlaceAreLevel()
    {
        foreach (float eye in new[] { 2.5f, 99.5f, 100.5f, 1400f, 2225f })
            for (float off = -3f; off < 3f; off += 0.05f)
                Assert.That(LowHaze.Met(eye, eye + off + 0.05f, 30000f, Bend), Is.EqualTo(LowHaze.Met(eye, eye + off, 30000f, Bend)).Within(6e-4f), $"{off} m over an eye at {eye} m");
    }

    [Test]
    public void FogRainAndTheWaterKeepTheirOwn()
    {
        var fog = In(0.9f, fog: 0.0144f);
        Assert.That(LowHaze.Seen(fog, 2.5f, 400f, 600f, Bend), Is.EqualTo(Before(fog, 2.5f, 400f, 600f)).Within(2e-3f));
        var under = In(0.5f).Under(new Color(0.03f, 0.2f, 0.24f), 0.05f, 0.01f);
        Assert.That(LowHaze.Share(under), Is.EqualTo(0f));
        Assert.That(LowHaze.Seen(under, -5f, -12f, 30f, Bend), Is.EqualTo(under.Seen(Mathf.Sqrt(949f))).Within(1e-6f));
    }

    [Test]
    public void OffIsNotCompiledInAndABuildLeavesItOutUnasked()
    {
        Assert.That(LowHaze.Asked, Is.False);
        Assert.That(LowHaze.Built(true, false), Is.False);
        Assert.That(LowHaze.Built(false, false) && LowHaze.Built(true, true), Is.True);
        string bare = Regex.Replace(Air_(), @"#if defined\(LOW_HAZE\)([\s\S]*?)(#else[\s\S]*?)?#endif", "$2");
        Assert.That(bare, Does.Not.Contain("_AirLow.").And.Not.Contain("LowHazeMet"));
    }

    static string Scripts([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts");

    static string Air_() => File.ReadAllText(Path.Combine(Scripts(), "Air/Shaders/Air.hlsl")).Replace("\r", "");

    [Test]
    public void TheShaderSumsByTheSameNumbers()
    {
        string air = Air_();
        static string Said(float x) => x.ToString("0.0", CultureInfo.InvariantCulture);
        Assert.That(air, Does.Contain($"LowHazeEven = {Said(LowHaze.Even)}, LowHazeHigh = {Said(LowHaze.High)}, ClearAirHigh = {Said(LowHaze.ClearHigh)};"));
        Assert.That(LowHaze.High, Is.EqualTo(Atmosphere.MieHeight * 1000f).Within(0.01f), "the sky's own haze thins as fast");
        Assert.That(LowHaze.ClearHigh, Is.EqualTo(Atmosphere.RayleighHeight * 1000f).Within(0.01f), "and its clear air");
        var air_ = In(0.8f);
        var given = LowHaze.Shaders(air_, 2225f, Bend);
        float high = 3230f, flat = 25000f, left = Mathf.Exp(-(high - LowHaze.Even) / LowHaze.High), filled = LowHaze.Even + LowHaze.High * (1f - left);
        float met = Mathf.Min((filled - given.y) / (high - given.z) * (1f + flat * flat * given.w), 1f);
        Assert.That(met, Is.EqualTo(LowHaze.Met(2225f, high, flat, Bend)).Within(1e-5f), "Air.hlsl's own lines, by hand");
    }

    [Test]
    public void EveryShaderThatAsksWhereAThingIsHasTheWord()
    {
        foreach (string file in Directory.GetFiles(Scripts(), "*.shader", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            if (new[] { "Aired(", "AiredToward(", "AiredOrSceneFog(", "AiredByAt(", "AirSeenAt(", "KitPatches.hlsl", "PalmLeaf.hlsl" }.Any(text.Contains))
                Assert.That(text, Does.Contain("#pragma multi_compile_fragment _ LOW_HAZE"), Path.GetFileName(file));
        }
    }
}
