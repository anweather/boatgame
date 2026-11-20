using NUnit.Framework;
using UnityEngine;

// The one air (B166) against the formulas it took over from Sky, SkyFog, ForestBeacon and Underwater, kept here word for word: the scene's fog density (the clear haze up to four times in dark and rain, or the fog's), the fog's added haze, the far air's reach and extra haze, the fog colour greyed by the fog's look, and the water's own under the surface; bit for bit over a grid of weathers.
public class AirTests
{
    static class Old
    {
        public static float HazeFelt(float fogDensity, float dark, float rainSheet) => fogDensity * Mathf.Lerp(1f, 4f, Mathf.Max(dark, rainSheet * 0.7f));

        public static float SceneDensity(float hazeFelt, float fogDensity) => Mathf.Max(hazeFelt, fogDensity);

        public static float FogAdded(float fogDensity, float clear) => Mathf.Sqrt(Mathf.Max(0f, fogDensity * fogDensity - clear * clear));

        public static Vector4 FarAir(float humidity, float clear, float hazeFelt, float fogDensity)
        {
            float reach = Mathf.Lerp(30000f, 9000f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.9f, humidity)));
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
    public void TheSceneFogIsAsBefore()
    {
        int n = 0;
        foreach (float dark in Shares)
            foreach (float rain in Shares)
                foreach (float look in Shares)
                {
                    float fog = look * look * 0.0144f;
                    var air = Air.Of(Air.Clear, dark, rain, 0.5f, fog, look, 0f, 0f, Color.white);
                    float felt = Old.HazeFelt(Air.Clear, dark, rain);
                    Assert.AreEqual(Old.SceneDensity(felt, fog), air.Density, $"dark {dark}, rain {rain}, look {look}");
                    Assert.AreEqual(Old.FogAdded(fog, Air.Clear), air.Added, $"dark {dark}, rain {rain}, look {look}");
                    Assert.AreEqual(air.Added, air.FogLook.y);
                    n++;
                }
        TestContext.Out?.WriteLine($"{n} weathers, the scene's fog and the fog's added haze bit for bit");
    }

    [Test]
    public void TheFarAirIsAsBefore()
    {
        int n = 0;
        foreach (float humidity in Shares)
            foreach (float dark in Shares)
                foreach (float look in Shares)
                {
                    float fog = look * look * 0.0144f;
                    var air = Air.Of(Air.Clear, dark, dark * 0.5f, humidity, fog, look, 0f, 0f, Color.white);
                    var old = Old.FarAir(humidity, Air.Clear, Old.HazeFelt(Air.Clear, dark, dark * 0.5f), fog);
                    Assert.AreEqual(old, air.FarAir, $"humidity {humidity}, dark {dark}, look {look}");
                    n++;
                }
        var dry = Air.Of(Air.Clear, 0f, 0f, 0.25f, 0f, 0f, 0f, 0f, Color.white);
        var damp = Air.Of(Air.Clear, 0f, 0f, 0.75f, 0f, 0f, 0f, 0f, Color.white);
        TestContext.Out?.WriteLine($"{n} weathers bit for bit; reach dry {dry.reach:0} m, damp {damp.reach:0} m; no extra haze in clear air: {dry.Extra}");
        Assert.AreEqual(0f, dry.Extra);
        Assert.Greater(dry.reach, damp.reach);
    }

    [Test]
    public void TheFogColourGreysAsBefore()
    {
        var colours = new[] { new Color(0.66f, 0.77f, 0.88f), new Color(0.9f, 0.6f, 0.3f), new Color(0.05f, 0.06f, 0.1f), new Color(1.2f, 1.1f, 0.9f) };
        foreach (var c in colours)
            foreach (float look in Shares)
                Assert.AreEqual(Old.FogColor(c, look), Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, look, 0f, 0f, c).Seen, $"{c} at {look}");
    }

    [Test]
    public void UnderTheWaterTheWaterIsTheAir()
    {
        var air = Air.Of(Air.Clear, 0.5f, 0.2f, 0.6f, 0f, 0f, 0f, 0.3f, Color.white);
        var water = new Color(0.03f, 0.2f, 0.24f);
        var under = air.Under(water, 1.2f / 22f);
        Assert.AreEqual(1.2f / 22f, under.Density);
        Assert.AreEqual(water, under.Seen);
        Assert.AreEqual(air.FarAir, under.FarAir);
        Assert.AreEqual(air.FogLook, under.FogLook);
        Assert.AreEqual(air.murk, under.murk);
    }
}
