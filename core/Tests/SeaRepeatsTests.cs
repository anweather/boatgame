using NUnit.Framework;
using UnityEngine;

public class SeaRepeatsTests
{
    const int Seed = 1, Points = 200;
    const float Step = 0.25f;
    static readonly Vector2 Round = new Vector2(World.Around, 0f);

    sealed class Here
    {
        public readonly SeaWaves waves = new();
        public readonly SwellBend bend = new();
        public readonly StormSwell storms = new();
        readonly float[] energy = new float[SeaWaves.BankSize];

        public Here() => waves.Bank(Seed);

        public void Set(SeaWeather weather, double world, PaceSettings pace, Vector2 view, double originX)
        {
            bend.Find(Seed, view, weather.swellToward);
            storms.Find(Seed, pace.Weather(world), pace, view, false);
            waves.bend = bend;
            waves.storms = storms.count > 0 ? storms : null;
            waves.WindSea(weather, energy);
            waves.Set(energy, weather);
            waves.Advance(world, originX, view.y);
        }

        public float Height(Vector2 x) => waves.Sample(x).height;

        public Vector2 Slope(Vector2 x) => new Vector2(Height(x + new Vector2(Step, 0f)) - Height(x - new Vector2(Step, 0f)), Height(x + new Vector2(0f, Step)) - Height(x - new Vector2(0f, Step))) / (2f * Step);

        public float Foam(Vector2 x)
        {
            var dx = (waves.Displacement(x + new Vector2(Step, 0f)) - waves.Displacement(x - new Vector2(Step, 0f))) / (2f * Step);
            var dz = (waves.Displacement(x + new Vector2(0f, Step)) - waves.Displacement(x - new Vector2(0f, Step))) / (2f * Step);
            return Mathf.Max(0f, 1f - ((1f + dx.x) * (1f + dz.z) - dx.z * dz.x));
        }
    }

    static Vector2[] Views(SeaWeather weather)
    {
        var views = new Vector2[Points];
        int n = 0;
        for (int i = -20; i < 20 && n < Points / 2; i++)
            for (int j = -3; j <= 3 && n < Points / 2; j++)
            {
                var p = IslandPlan.For(Seed, i, j);
                if (p != null) views[n++] = p.centre + weather.swellToward * 1500f + new Vector2(n * 37.5f, -n * 21.25f);
            }
        for (int k = 0; n < Points; k++) views[n++] = new Vector2(World.East - 6000f + k * 117.25f, k * 311.5f - 15000f);
        return views;
    }

    [Test]
    public void TheSeaIsTheSameAtXAndAtXLessTheWorldsWidth()
    {
        var pace = PaceSettings.Default;
        Here at = new(), less = new();
        float height = 0f, slope = 0f, foam = 0f, most = 0f;
        int bent = 0, stormy = 0;
        var offsets = new[] { Vector2.zero, new Vector2(3.5f, -2.25f), new Vector2(-11f, 7.5f) };
        for (int t = 0; t < 4; t++)
        {
            double world = Storms.QuietSeconds(pace) + t * Storms.Period(pace) / 4.0 + 123.25;
            var weather = SeaWaves.WithFarSwell(new SeaWeather { windStrength = 3f, windToward = new Vector2(0.6f, 0.8f), swellHeight = 1.5f, swellLength = 120f, swellToward = new Vector2(0.6f, 0.8f) }, Seed, pace.Weather(world), 1f);
            foreach (var view in Views(weather))
            {
                at.Set(weather, world, pace, view, view.x);
                less.Set(weather, world, pace, view - Round, (double)view.x - World.Around);
                Assert.AreEqual(at.bend.count, less.bend.count, $"the islands bending the swell at ({view.x}, {view.y})");
                Assert.AreEqual(at.storms.count, less.storms.count, "the storms' swells");
                if (at.bend.count > 0) bent++;
                if (at.storms.count > 0) stormy++;
                foreach (var o in offsets)
                {
                    height = Mathf.Max(height, Mathf.Abs(at.Height(o) - less.Height(o)));
                    slope = Mathf.Max(slope, (at.Slope(o) - less.Slope(o)).magnitude);
                    foam = Mathf.Max(foam, Mathf.Abs(at.Foam(o) - less.Foam(o)));
                    most = Mathf.Max(most, Mathf.Abs(at.Height(o)));
                }
            }
        }
        TestContext.Out?.WriteLine($"the sea at x and x - {World.Around / 1000f:0} km, {Points} places at 4 times ({bent} with the swell bent round islands, {stormy} with a storm's swell): height at most {height * 1000f:0.000} mm apart (the sea up to {most:0.00} m), slope {slope:0.000000}, foam {foam:0.000000}");
        Assert.Greater(bent, 0, "some places with the bent swell");
        Assert.Less(height, 0.001f, "the height under 1 mm apart");
        Assert.Less(slope, 0.001f, "the slope");
        Assert.Less(foam, 0.001f, "the foam");
    }
}
