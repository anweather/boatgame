// Storms as moving discs of rain a crew can steer round (W30, experiment #1143): a storm's rain is a disc round its
// moving middle, bigger the stronger it is (a shower about 3 km across, a great storm up to 12), with a sharp edge; it
// drifts downwind over its time, so a place on its track is under it about as long as the disc takes to cross, and a
// place beside the track is passed by. Over the open sea a place is under rain about as much of the time as before.
using NUnit.Framework;
using UnityEngine;

public class StormDiscTests
{
    const int Seed = 1;
    const float BeforeMinutes = 4f, BeforePeriodMinutes = 45f;

    static PaceSettings Anywhere
    {
        get
        {
            var p = PaceSettings.Default;
            p[Storms.HomeShare] = 1f;
            p[Storms.LaneShare] = 1f;
            p[AfternoonStorms.Share] = 0f;
            return p;
        }
    }

    [Test]
    public void TheDiscGrowsWithTheStorm()
    {
        float shower = 2f * Storms.Radius(0.2f), middling = 2f * Storms.Radius(0.5f), great = 2f * Storms.Radius(0.85f);
        TestContext.Out?.WriteLine($"across: a shower {shower / 1000f:0.0} km, a middling storm {middling / 1000f:0.0} km, a great one {great / 1000f:0.0} km; crossing {Storms.Crossing(0.2f) / 60f:0} / {Storms.Crossing(0.5f) / 60f:0} / {Storms.Crossing(0.85f) / 60f:0} min");
        Assert.That(shower >= 2500f && shower <= 4000f, "a shower 2.5 to 4 km across");
        Assert.That(middling >= 4000f && middling <= 7000f, "a middling storm 4 to 7 km across");
        Assert.That(great >= 8000f && great <= 12000f, "a great storm 8 to 12 km across");
        Assert.AreEqual(1f, Storms.Rain(0f, 0.5f), 1e-4f);
        Assert.AreEqual(0f, Storms.Rain(Storms.Radius(0.5f) + Storms.RainEdge, 0.5f), 1e-4f);
        Assert.Greater(Storms.Rain(Storms.Radius(0.5f) - 300f, 0.5f), 0.99f, "the edge is sharp");
    }

    [Test]
    [Category("Long")]
    public void APlaceIsUnderRainAboutAsOftenAsBefore()
    {
        var pace = Anywhere;
        var s = new WeatherCells.Systems();
        double from = Storms.QuietSeconds(pace) + 600.0, span = 30 * pace.DaySeconds;
        var places = new[] { new Vector2(8093f, 18685f), new Vector2(-23000f, 4100f), new Vector2(51234f, -37777f), new Vector2(-3999f, -60001f), new Vector2(12000f, 6928f), new Vector2(31000f, 2000f) };
        int under = 0, samples = 0;
        foreach (var at in places)
            for (double t = from; t < from + span; t += 20.0)
            {
                Storms.Gather(Seed, pace.Weather(t), pace, at, 1000f, s);
                if (Storms.StormAt(at, s) >= WeatherAhead.StormOverhead) under++;
                samples++;
            }
        float share = under / (float)samples, before = BeforeMinutes / BeforePeriodMinutes;
        TestContext.Out?.WriteLine($"under rain {share:P1} of the time over the open sea (before the discs about {before:P1}: {BeforeMinutes} min a {BeforePeriodMinutes} min period; a storm every {pace[Storms.StormDays]} days now)");
        Assert.AreEqual(before, share, before * 0.1f);
    }

    [Test]
    public void NoStormsRainReachesTheVillagesWaters()
    {
        var pace = PaceSettings.Default;
        var home = World.HomeCentre;
        float waters = pace[Storms.HomeKm] * 1000f;
        var raised = new System.Collections.Generic.List<Storms.Raised>();
        int storms = 0;
        float nearest = float.MaxValue;
        foreach (int seed in new[] { 1, 2, 3, 7, 13, 42 })
        {
            Storms.Raising(seed, 0.0, pace, home, 40000f, 20 * Storms.Period(pace), 0.0, raised);
            foreach (var r in raised)
            {
                bool came = false;
                for (double c = r.overheadAt - 90.0; c <= r.overheadAt + r.over + 90.0; c += 20.0)
                {
                    var at = Storms.Along(r, c, out float fade);
                    if (fade <= 0f) continue;
                    came = true;
                    float edge = World.Distance(at, home) - Storms.Radius(r.size) - Storms.RainEdge;
                    nearest = Mathf.Min(nearest, edge);
                    Assert.GreaterOrEqual(edge, waters - 1f, $"seed {seed}: storm {r.key:x} (size {r.size:0.00}) rains {edge / 1000f:0.0} km from home's middle");
                }
                if (came) storms++;
            }
        }
        TestContext.Out?.WriteLine($"{storms} storms within 40 km of home on six seeds; the nearest rain {nearest / 1000f:0.0} km from home's middle (its waters {waters / 1000f:0} km)");
        Assert.Greater(storms, 50, "storms come round home");
    }
}
