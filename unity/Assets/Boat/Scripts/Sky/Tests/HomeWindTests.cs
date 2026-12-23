using NUnit.Framework;
using UnityEngine;

// The home waters keep the weather they had before the world wrapped (W02): near home the pressure systems stand on the old grid along the steering way, and from HomeKeep east or west of the home island they hand over to the wrapping grid by HomeFade, so the wind at the dock and the wreck over the first hour is as it was (seed 1, kept from before W02, the dock at minutes 55 and 56 since the breezes run by each place's own hour, W21) and the hand-over is smooth.
public class HomeWindTests
{
    static readonly float[,] Before =
    {
        { 1.106f, 31.1f, 1.108f, 33.5f },
        { 1.155f, 32.1f, 1.157f, 35.0f },
        { 1.204f, 33.8f, 1.205f, 37.3f },
        { 1.252f, 36.4f, 1.254f, 40.4f },
        { 1.299f, 39.9f, 1.303f, 43.1f },
        { 1.347f, 42.3f, 1.345f, 42.7f },
        { 1.389f, 41.8f, 1.389f, 42.1f },
        { 1.433f, 41.2f, 1.434f, 41.3f },
        { 1.493f, 40.4f, 1.580f, 40.5f },
        { 1.780f, 39.6f, 1.960f, 39.5f },
        { 2.178f, 38.6f, 2.327f, 38.6f },
        { 2.505f, 37.7f, 2.578f, 37.7f },
        { 2.638f, 37.3f, 2.625f, 38.3f },
        { 2.609f, 41.9f, 2.494f, 59.2f },
        { 2.975f, 91.3f, 3.302f, 104.6f },
        { 3.060f, 106.9f, 2.526f, 107.5f },
        { 2.349f, 106.9f, 2.347f, 106.9f },
        { 2.344f, 106.0f, 2.340f, 105.9f },
        { 2.338f, 105.0f, 2.333f, 105.0f },
        { 2.334f, 104.1f, 2.330f, 104.0f },
        { 2.333f, 103.2f, 2.330f, 103.2f },
        { 2.335f, 102.3f, 2.332f, 102.4f },
        { 2.341f, 101.4f, 2.338f, 101.5f },
        { 2.350f, 100.5f, 2.347f, 100.7f },
        { 2.364f, 99.6f, 2.360f, 99.8f },
        { 2.381f, 98.6f, 2.377f, 98.8f },
        { 2.403f, 97.6f, 2.398f, 97.8f },
        { 2.429f, 96.5f, 2.423f, 96.7f },
        { 2.459f, 95.4f, 2.453f, 95.6f },
        { 2.496f, 94.6f, 2.484f, 94.5f },
        { 3.266f, 113.7f, 3.053f, 108.6f },
        { 3.477f, 126.6f, 3.490f, 122.0f },
        { 3.625f, 160.8f, 3.603f, 154.7f },
        { 3.192f, 172.8f, 3.388f, 169.8f },
        { 2.941f, 175.8f, 2.947f, 175.9f },
        { 2.906f, 174.8f, 2.913f, 175.0f },
        { 2.852f, 173.7f, 2.858f, 173.8f },
        { 2.819f, 172.7f, 2.824f, 172.8f },
        { 2.788f, 171.8f, 2.791f, 171.9f },
        { 2.767f, 171.0f, 2.769f, 171.1f },
        { 2.738f, 170.3f, 2.739f, 170.3f },
        { 2.701f, 169.7f, 2.697f, 169.5f },
        { 2.643f, 169.5f, 2.637f, 169.1f },
        { 2.562f, 169.2f, 2.557f, 168.8f },
        { 2.464f, 168.7f, 2.459f, 168.4f },
        { 2.352f, 168.1f, 2.347f, 167.8f },
        { 2.230f, 167.4f, 2.226f, 167.1f },
        { 2.104f, 166.5f, 2.099f, 166.3f },
        { 1.968f, 165.5f, 1.964f, 165.3f },
        { 1.810f, 164.4f, 1.805f, 164.1f },
        { 1.657f, 163.1f, 1.653f, 162.9f },
        { 1.509f, 161.6f, 1.506f, 161.4f },
        { 1.366f, 159.9f, 1.363f, 159.7f },
        { 1.237f, 158.0f, 1.235f, 157.9f },
        { 1.125f, 156.1f, 1.123f, 156.0f },
        { 1.001f, 154.2f, 1.010f, 154.1f },
        { 0.341f, 152.5f, 0.174f, 152.5f },
        { 0.144f, 151.1f, 0.143f, 151.1f },
        { 0.123f, 150.2f, 0.122f, 150.2f },
        { 0.111f, 149.9f, 0.110f, 149.9f },
        { 0.109f, 150.1f, 0.108f, 150.2f },
    };

    static void Felt(WeatherAhead.Moment m, out float level, out float from)
    {
        level = WeatherCells.Strength(m.own.magnitude);
        from = Mathf.Repeat(Mathf.Atan2(-m.own.x, -m.own.y) * Mathf.Rad2Deg, 360f);
    }

    [Test]
    public void TheFirstHoursWindAtTheDockAndTheWreckIsAsBefore()
    {
        const int seed = 1;
        var pace = PaceSettings.Default;
        pace[WindBelts.Share] = 0f;
        pace[LandAndSeaBreeze.BreezeKm] = 3f;
        pace[FrontSqualls.GetsUp] = 0f;
        pace[FairStart.Minutes] = 0f;
        pace[Fog.FogDays] = 1f;
        var s = new WeatherCells.Systems();
        var dock = IslandPlan.Home(seed).DockHead;
        var wreck = IslandPlan.Wreck(seed).dockFrom;
        float most = 0f, mostWay = 0f;
        TestContext.Out?.WriteLine("min | the dock: before, now (wind level from deg) | the wreck: before, now");
        for (int m = 0; m <= 60; m++)
        {
            Felt(WeatherAhead.At(seed, dock, m * 60.0, pace, 0f, Sky.DefaultLatitude, s), out float dl, out float df);
            Felt(WeatherAhead.At(seed, wreck, m * 60.0, pace, 0f, Sky.DefaultLatitude, s), out float wl, out float wf);
            TestContext.Out?.WriteLine($"{m,3} | {Before[m, 0],5:0.00} {Before[m, 1],4:0}  {dl,5:0.00} {df,4:0} | {Before[m, 2],5:0.00} {Before[m, 3],4:0}  {wl,5:0.00} {wf,4:0}");
            most = Mathf.Max(most, Mathf.Max(Mathf.Abs(dl - Before[m, 0]), Mathf.Abs(wl - Before[m, 2])));
            if (dl > 0.3f) mostWay = Mathf.Max(mostWay, Mathf.Abs(Mathf.DeltaAngle(df, Before[m, 1])));
            if (wl > 0.3f) mostWay = Mathf.Max(mostWay, Mathf.Abs(Mathf.DeltaAngle(wf, Before[m, 3])));
        }
        TestContext.Out?.WriteLine($"at most {most:0.000} wind levels and {mostWay:0.0} degrees from before");
        Assert.Less(most, 0.02f, "the wind's level at the dock and the wreck as before W02");
        Assert.Less(mostWay, 1f, "and its way");
        Assert.Less(Mathf.Abs(Before[0, 0] - 1.1f), 0.1f);
    }

    [Test, Category("Long")]
    public void TheHandOverToTheWrappingGridIsSmooth()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        float most = 0f, mostHome = 0f;
        foreach (int seed in new[] { 1, 7, 2026 })
        {
            float homeX = World.HomeCentre.x;
            foreach (double t in new[] { 0.0, 1500.0, 20000.0, 90000.0 })
                for (float z = -40000f; z <= 40000f; z += 20000f)
                    foreach (int side in new[] { -1, 1 })
                    {
                        most = Mathf.Max(most, Walk(seed, t, pace, s, homeX + side * (WeatherCells.HomeKeep - 5000f), side, WeatherCells.HomeFade - WeatherCells.HomeKeep + 10000f, z));
                        mostHome = Mathf.Max(mostHome, Walk(seed, t, pace, s, homeX - 15000f, 1, 30000f, z));
                    }
        }
        TestContext.Out?.WriteLine($"10 m along, the wind changes at most {most:0.000} m/s through the hand-over ({mostHome:0.000} m/s by the home island)");
        Assert.Less(most, Mathf.Max(0.3f, 2f * mostHome), "no jump where the home waters' grid hands over");
    }

    static float Walk(int seed, double t, PaceSettings pace, WeatherCells.Systems s, float fromX, int side, float length, float z)
    {
        float most = 0f;
        Vector2 last = default;
        for (float d = 0f; d <= length; d += 10f)
        {
            var at = new Vector2(fromX + side * d, z);
            if (d % 5000f == 0f) WeatherCells.Now(seed, t, pace, at, s, 40000f);
            var w = WeatherCells.Wind(seed, at, s);
            if (d > 0f) most = Mathf.Max(most, (w - last).magnitude);
            last = w;
        }
        return most;
    }
}
