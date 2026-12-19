using NUnit.Framework;
using UnityEngine;

// The one air (B166, B167) against the formulas it took over from Sky, SkyFog, ForestBeacon and Underwater, kept here word for word but for B242's twice as far (the far air's reach doubled, the weather's added haze halved): the weather's haze (the clear haze thickened in dark and rain, or the fog's), the fog's added haze, the far air every shader now draws by, the fog colour greyed by the fog's look, bit for bit over a grid of weathers; URP's fog for the Lit things matched to it; fog hiding a shape as the scene's fog did (rain and a storm's dark now hide it half as near: SeeFarTests, B242); and the water's own haze under the surface, as before.
public class AirTests
{
    static class Old
    {
        public static float HazeFelt(float fogDensity, float dark, float rainSheet)
        {
            float t = Mathf.Lerp(1f, 4f, Mathf.Max(dark, rainSheet * 0.7f));
            return fogDensity * Mathf.Sqrt(1f + (t * t - 1f) / 4f);
        }

        public static float SceneDensity(float hazeFelt, float fogDensity) => Mathf.Max(hazeFelt, fogDensity);

        public static float FogAdded(float fogDensity, float clear) => Mathf.Sqrt(Mathf.Max(0f, fogDensity * fogDensity - clear * clear));

        public static Vector4 FarAir(float humidity, float clear, float hazeFelt, float fogDensity)
        {
            float reach = Mathf.Lerp(60000f, 18000f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.9f, humidity)));
            float felt = Mathf.Max(hazeFelt >= 0f ? hazeFelt : clear, fogDensity);
            float extra = Mathf.Sqrt(Mathf.Max(0f, felt * felt - clear * clear));
            return new Vector4(1f / reach, extra, 7000f, 0f);
        }

        public static Color FogColor(Color c, float look)
        {
            float l = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
            var grey = new Color(l * 0.98f, l, l * 1.02f);
            return Color.Lerp(c, grey, look);
        }
    }

    static readonly float[] Shares = { 0f, 0.1f, 0.25f, 0.4f, 0.5f, 0.63f, 0.7f, 0.85f, 0.9f, 1f };

    [Test]
    public void TheWeathersHazeIsAsBefore()
    {
        int n = 0;
        foreach (float dark in Shares)
            foreach (float rain in Shares)
                foreach (float look in Shares)
                {
                    float fog = look * look * 0.0144f;
                    var air = Air.Of(Air.Clear, dark, rain, 0.5f, fog, look, 0f, 0f, Color.white);
                    float felt = Old.HazeFelt(Air.Clear, dark, rain);
                    Assert.AreEqual(Old.SceneDensity(felt, fog), air.Felt, $"dark {dark}, rain {rain}, look {look}");
                    Assert.AreEqual(Old.FogAdded(fog, Air.Clear), air.Added, $"dark {dark}, rain {rain}, look {look}");
                    Assert.AreEqual(air.Added, air.FogLook.y);
                    n++;
                }
        TestContext.Out?.WriteLine($"{n} weathers, the weather's haze and the fog's added haze bit for bit");
    }

    [Test]
    public void EveryShaderDrawsByTheFarAir()
    {
        int n = 0;
        foreach (float humidity in Shares)
            foreach (float dark in Shares)
                foreach (float look in Shares)
                {
                    float fog = look * look * 0.0144f;
                    var air = Air.Of(Air.Clear, dark, dark * 0.5f, humidity, fog, look, 0f, 0f, Color.white);
                    var old = Old.FarAir(humidity, Air.Clear, Old.HazeFelt(Air.Clear, dark, dark * 0.5f), fog);
                    Assert.AreEqual(new Vector4(old.x, old.y, Air.DrawnAt, 0f), air.Shaders, $"humidity {humidity}, dark {dark}, look {look}");
                    n++;
                }
        var dry = Air.Of(Air.Clear, 0f, 0f, 0.25f, 0f, 0f, 0f, 0f, Color.white);
        var damp = Air.Of(Air.Clear, 0f, 0f, 0.75f, 0f, 0f, 0f, 0f, Color.white);
        TestContext.Out?.WriteLine($"{n} weathers bit for bit; reach dry {dry.reach:0} m, damp {damp.reach:0} m; no extra haze in clear air: {dry.Extra}");
        Assert.AreEqual(0f, dry.Extra);
        Assert.Greater(dry.reach, damp.reach);
    }

    [Test]
    public void TheLitThingsAreMatchedToTheAir()
    {
        foreach (float humidity in new[] { 0.25f, 0.5f, 0.75f })
            foreach (float dark in new[] { 0f, 0.5f, 1f })
            {
                var air = Air.Of(Air.Clear, dark, 0f, humidity, 0f, 0f, 0f, 0f, Color.white);
                float at = Air.LitMatchedAt, lit = Mathf.Exp(-(air.Density * at) * (air.Density * at));
                Assert.AreEqual(air.Seen(at), lit, 1e-5f, $"humidity {humidity}, dark {dark}");
                float worst = 0f;
                for (float d = 100f; d <= 2000f; d += 100f)
                    worst = Mathf.Max(worst, Mathf.Abs(air.Seen(d) - Mathf.Exp(-(air.Density * d) * (air.Density * d))));
                TestContext.Out?.WriteLine($"humidity {humidity}, dark {dark}: a Lit shape left {lit:0.000} at {at:0} m, as the air; at most {worst:0.000} apart to 2 km");
                Assert.Less(worst, 0.06f, $"humidity {humidity}, dark {dark}");
            }
    }

    [Test]
    public void RainAndFogHideAShapeAsTheSceneFogDid()
    {
        var weathers = new[] { (0f, 0f, 0.0144f, "fog"), (0f, 0f, 0.0432f, "thick fog") };
        foreach (var (dark, rain, fog, what) in weathers)
        {
            var air = Air.Of(Air.Clear, dark, rain, 0.9f, fog, fog > 0f ? 1f : 0f, 0f, 0f, Color.white);
            float worst = 0f, at = 0f;
            for (float d = 10f; d <= 3000f; d += 10f)
            {
                float before = Mathf.Exp(-(air.Felt * d) * (air.Felt * d)), now = air.Seen(d);
                if (Mathf.Abs(now - before) > worst) { worst = Mathf.Abs(now - before); at = d; }
            }
            TestContext.Out?.WriteLine($"{what}: at most {worst:0.000} more of a shape left than in the scene's fog, at {at:0} m");
            Assert.Less(worst, 0.05f, what);
        }
    }

    [Test]
    public void TheFogColourGreysAsBefore()
    {
        var colours = new[] { new Color(0.66f, 0.77f, 0.88f), new Color(0.9f, 0.6f, 0.3f), new Color(0.05f, 0.06f, 0.1f), new Color(1.2f, 1.1f, 0.9f) };
        foreach (var c in colours)
            foreach (float look in Shares)
                Assert.AreEqual(Old.FogColor(c, look), Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, look, 0f, 0f, c).Haze, $"{c} at {look}");
    }

    [Test]
    public void UnderTheWaterTheWaterIsTheAir()
    {
        var air = Air.Of(Air.Clear, 0.5f, 0.2f, 0.6f, 0f, 0f, 0f, 0.3f, Color.white);
        var water = new Color(0.03f, 0.2f, 0.24f);
        var under = air.Under(water, 1.2f / 22f);
        Assert.AreEqual(1.2f / 22f, under.Density);
        Assert.AreEqual(water, under.Haze);
        Assert.AreEqual(new Vector4(0f, 1.2f / 22f, Air.DrawnAt, 0f), under.Shaders);
        Assert.AreEqual(Mathf.Exp(-(under.Density * 15f) * (under.Density * 15f)), under.Seen(15f), 1e-6f);
        Assert.AreEqual(air.FogLook, under.FogLook);
        Assert.AreEqual(air.murk, under.murk);
    }

    [Test]
    public void ClearAirHoldsNoGlowAndHazeRainAndFogDo()
    {
        var c = new Color(0.5f, 0.5f, 0.5f);
        Assert.That(Air.Of(Air.Clear, 0f, 0f, 0.2f, 0f, 0f, 0f, 0f, c).HoldsGlow, Is.EqualTo(0f));
        Assert.That(Air.Of(Air.Clear, 0f, 0f, 0.9f, 0f, 0f, 0f, 0f, c).HoldsGlow, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(Air.Of(Air.Clear, 0f, 1f, 0.2f, 0f, 0f, 0f, 0f, c).HoldsGlow, Is.EqualTo(Air.RainThickens).Within(1e-4f));
        Assert.That(Air.Of(Air.Clear, 0f, 0f, 0.2f, 0.01f, 0.6f, 0f, 0f, c).HoldsGlow, Is.EqualTo(0.6f).Within(1e-5f));
        float half = Air.Of(Air.Clear, 0f, 0f, 0.55f, 0f, 0f, 0f, 0f, c).HoldsGlow;
        Assert.That(half, Is.GreaterThan(0.1f).And.LessThan(0.5f));
    }

    [Test]
    public void TheCloudsShadowsInTheAirAreFaintInClearAirAndFullInHazeRainAndFog()
    {
        var c = new Color(0.5f, 0.5f, 0.5f);
        float Caught(float rain, float humidity, float fog, float look) => Air.Of(Air.Clear, 0f, rain, humidity, fog, look, 0f, 0f, c).RaysCaught;
        Assert.That(Caught(0f, 0.2f, 0f, 0f), Is.EqualTo(Air.RaysInClearAir).Within(1e-5f));
        Assert.That(Caught(0f, 0.35f, 0f, 0f), Is.LessThan(0.35f), "the ice wall's fair air (W21's views)");
        Assert.That(Caught(0f, 0.41f, 0f, 0f), Is.GreaterThan(Caught(0f, 0.35f, 0f, 0f)), "home's a little damper");
        Assert.That(Caught(0f, 0.9f, 0f, 0f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(Caught(1f, 0.2f, 0f, 0f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(Caught(0f, 0.2f, 0.01f, 0.6f), Is.EqualTo(1f).Within(1e-5f));
        for (float h = 0.2f; h < 0.9f; h += 0.05f)
            Assert.That(Caught(0f, h + 0.05f, 0f, 0f), Is.GreaterThanOrEqualTo(Caught(0f, h, 0f, 0f)), $"at humidity {h}");
    }
}
