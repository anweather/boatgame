using NUnit.Framework;
using UnityEngine;

// The weather (D11): a pure function of the seed, the clock and the place; every field in 0..1; a warm
// front's signs come in order, about ten minutes from the first overhead to the rain; the wind turns at
// a cold front (these with the storms of their own held off by a long quiet start, and no calms, B59); nothing jumps; never more than two
// storms near one place on the fronts; and storms reach the home waters, but not in the quiet start (B48).
public class WeatherTests
{
    const int Seed = 1;

    static WeatherCells.Local Weather(double t, Vector2 at, out Vector2 wind, int seed = Seed, bool storms = true)
    {
        var s = new WeatherCells.Systems();
        var pace = PaceSettings.Default;
        if (!storms)
        {
            pace[Storms.QuietDays] = 100f;
            pace[Calm.CalmDays] = 0f;
        }
        WeatherCells.Now(seed, t, pace, at, s);
        wind = WeatherCells.Wind(seed, at, s);
        return WeatherCells.At(seed, at, WeatherCells.Steering(seed) * (float)(8.0 * t), s);
    }

    static float[] Fields(WeatherCells.Local l) =>
        new[] { l.humidity, l.storm, l.overcast, l.tops, l.high, l.mid, l.rainSheet, l.stratus, l.cirrus };

    [Test, Category("Long")]
    public void SameSeedAndTimeSameWeather()
    {
        for (int k = 0; k < 20; k++)
        {
            var at = new Vector2(k * 13700f - 90000f, k * -8100f + 40000f);
            double t = 300 + k * 1111.1;
            var a = Weather(t, at, out var wa);
            var b = Weather(t, at, out var wb);
            Assert.AreEqual(Fields(a), Fields(b), $"at {at}, {t} s");
            Assert.AreEqual(wa, wb);
        }
        // And another seed gives other weather.
        int differ = 0;
        for (int k = 0; k < 20; k++)
        {
            var at = new Vector2(k * 13700f, 0f);
            if (Weather(5000, at, out _).humidity != Weather(5000, at, out _, Seed + 1).humidity) differ++;
        }
        Assert.Greater(differ, 10);
    }

    [Test]
    public void EveryFieldStaysInRange()
    {
        var s = new WeatherCells.Systems();
        for (int k = 0; k < 30; k++)
        {
            double t = k * 1733.0;
            WeatherCells.Now(Seed, t, Vector2.zero, s, 150000f);
            var drift = WeatherCells.Steering(Seed) * (float)(8.0 * t);
            for (int i = 0; i < 40; i++)
                for (int j = 0; j < 40; j++)
                {
                    var at = new Vector2(i * 5000f - 100000f, j * 5000f - 100000f);
                    foreach (float v in Fields(WeatherCells.At(Seed, at, drift, s)))
                        Assert.That(v >= 0f && v <= 1f && !float.IsNaN(v), $"{v} at {at}, {t} s");
                }
        }
    }

    // The first time from t0 on (every 10 s) that a field reaches a level at a place, or -1.
    static double First(System.Func<WeatherCells.Local, float> field, float level, Vector2 at, double t0, double t1)
    {
        for (double t = t0; t <= t1; t += 10)
            if (field(Weather(t, at, out _, storms: false)) >= level) return t;
        return -1;
    }

    [Test]
    public void AWarmFrontsSignsComeInOrder()
    {
        // At the start the start's low's warm front passes in the first quarter hour.
        var at = Vector2.zero;
        double high = First(l => l.high, 0.3f, at, 0, 2400);
        double mid = First(l => l.mid, 0.5f, at, 0, 2400);
        double rain = First(l => l.rainSheet, 0.4f, at, 0, 2400);
        double stratus = First(l => l.stratus, 0.4f, at, 0, 2400);
        Assert.That(high >= 0 && high < mid && mid < rain && rain < stratus, $"high {high}, mid {mid}, rain {rain}, stratus {stratus}");
        Assert.That(rain - high > 420 && rain - high < 840, $"the veil overhead {(rain - high) / 60:0.0} min before the rain");
        Assert.Greater(First(l => l.cirrus, 0.5f, at, 0, 2400), -1, "cirrus first");
        // The rain sheet has gone by the time the stratus is in.
        Assert.Less(Weather(stratus + 60, at, out _, storms: false).rainSheet, 0.3f);
    }

    [Test]
    public void TheWindRisesInTheRainAndTurnsAtTheColdFront()
    {
        var at = Vector2.zero;
        Weather(60, at, out var early, storms: false);
        double rain = First(l => l.rainSheet, 0.9f, at, 0, 2400);
        Weather(rain, at, out var inRain, storms: false);
        Assert.Greater(inRain.magnitude, early.magnitude * 1.4f, "rising in the rain");

        // Find the cold front's passage at the start, then compare the wind 5 min before and after.
        var s = new WeatherCells.Systems();
        double passed = -1;
        for (double t = 600; t < 3000 && passed < 0; t += 10)
        {
            WeatherCells.Now(Seed, t, at, s);
            WeatherCells.Fronts(at, s, out _, out float cold);
            if (cold < 0f) passed = t;
        }
        Assert.Greater(passed, 0, "a cold front passes");
        Weather(passed - 300, at, out var before, storms: false);
        Weather(passed + 300, at, out var after, storms: false);
        Assert.Greater(Vector2.Angle(before, after), 45f, $"from {before} to {after}");
        // Behind it the air is clearer than in the warm sector.
        Assert.Less(Weather(passed + 600, at, out _, storms: false).humidity, Weather(passed - 600, at, out _, storms: false).humidity - 0.2f);
    }

    [Test, Category("Long")]
    public void NothingJumps()
    {
        // Over time at a few places, and across space: neither a field nor the wind leaps between near samples.
        foreach (var at in new[] { Vector2.zero, new Vector2(40000f, -25000f), new Vector2(-70000f, 90000f) })
        {
            var last = Weather(0, at, out var lastWind);
            for (double t = 5; t < 7200; t += 5)
            {
                var l = Weather(t, at, out var w);
                var a = Fields(last);
                var b = Fields(l);
                for (int i = 0; i < a.Length; i++) Assert.Less(Mathf.Abs(a[i] - b[i]), 0.12f, $"field {i} at {at}, {t} s");
                Assert.Less((w - lastWind).magnitude, 3f, $"the wind at {at}, {t} s: {lastWind} to {w}");
                last = l;
                lastWind = w;
            }
        }
        for (int k = 0; k < 6; k++)
        {
            double t = 2000 + k * 2500;
            // Every 200 m: the steepest edge (the warm sector's, over 1.5 km) changes 0.2 in that.
            var last = Weather(t, new Vector2(-100000f, k * 9000f), out var lastWind);
            for (float x = -100000f + 200f; x < 100000f; x += 200f)
            {
                var at = new Vector2(x, k * 9000f);
                var l = Weather(t, at, out var w);
                var a = Fields(last);
                var b = Fields(l);
                for (int i = 0; i < a.Length; i++) Assert.Less(Mathf.Abs(a[i] - b[i]), 0.25f, $"field {i} at {at}, {t} s");
                Assert.Less((w - lastWind).magnitude, 3f, $"the wind at {at}, {t} s");
                last = l;
                lastWind = w;
            }
        }
    }

    [Test, Category("Long")]
    public void StormsCanReachTheHomeWatersButNotInTheQuietStart()
    {
        var pace = PaceSettings.Default;
        pace[Storms.HomeShare] = 1f;
        var home = IslandPlan.Home(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        foreach (var at in new[] { home.DockHead, wreck.dockFrom, 0.5f * (home.DockHead + wreck.dockFrom) })
        {
            var storms = WeatherAhead.Storms(Seed, at, 0.0, 4 * 86400.0, pace);
            Assert.Greater(storms.Count, 0, $"a storm over {at} in four days");
            Assert.Greater(storms[0].arrives, Storms.QuietSeconds(pace), $"none over {at} in the quiet start");
        }
    }

    [Test]
    public void NeverMoreThanTwoStormsNearAPlace()
    {
        var s = new WeatherCells.Systems();
        int most = 0;
        for (double t = 0; t < 30000; t += 120)
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 6; j++)
                {
                    var at = new Vector2(i * 40000f - 120000f, j * 40000f - 120000f);
                    WeatherCells.Now(Seed, t, at, s, 40000f);
                    int near = 0;
                    for (int c = 0; c < s.cellCount; c++)
                    {
                        var cell = s.cells[c];
                        if ((cell.at - at).magnitude < 40000f && cell.storm * cell.intensity > 0.3f) near++;
                    }
                    Assert.LessOrEqual(near, 2, $"at {at}, {t} s");
                    most = Mathf.Max(most, near);
                }
        Assert.Greater(most, 0, "some storms at all");
    }

    [Test]
    public void TheSwellHoldsItsQuarterAcrossACrossing()
    {
        for (int seed = 1; seed <= 6; seed++)
            for (double start = 0.0; start < 3.0 * 86400.0; start += 5300.0)
            {
                var (first, _, _) = SeaWaves.FarSwell(seed, start);
                float most = 0f;
                for (int minute = 1; minute <= 20; minute++)
                {
                    var (toward, height, length) = SeaWaves.FarSwell(seed, start + minute * 60.0);
                    most = Mathf.Max(most, Vector2.Angle(first, toward));
                    Assert.That(height, Is.InRange(1.05f, 1.35f), "the swell's height");
                    Assert.That(SeaWaves.Period(length), Is.InRange(7.5f, 8.5f), "a long swell, about 100 m");
                }
                Assert.Less(most, 10f, $"seed {seed} from {start} s: the swell's way in 20 minutes");
                var (later, _, _) = SeaWaves.FarSwell(seed, start + 3600.0);
                Assert.Less(Vector2.Angle(first, later), 30f, $"seed {seed} from {start} s: the swell's way in an hour");
            }
        Assert.AreEqual(SeaWaves.FarSwell(1, 1234.5), SeaWaves.FarSwell(1, 1234.5), "the same seed and time, the same swell");
        Assert.AreNotEqual(SeaWaves.FarSwell(1, 1234.5).toward, SeaWaves.FarSwell(2, 1234.5).toward, "each seed its own swell");
    }

    [Test]
    public void TheSwellStandsOutFromTheWindSeaOnTheFirstCrossing()
    {
        var pace = PaceSettings.Default;
        var home = IslandPlan.Home(Seed).DockHead;
        var to = WeatherTables.Neighbour(Seed);
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        int higher = 0, samples = 0;
        for (int minute = 0; minute <= 60; minute += 2, samples++)
        {
            double world = minute * 60.0;
            float windSea = WeatherAhead.Sea(Seed, Vector2.Lerp(home, to, minute / 60f), world, pace, waves, energy, scratch, s);
            var (_, height, length) = SeaWaves.FarSwell(Seed, pace.Weather(world));
            if (height > windSea) higher++;
            Assert.Greater(SeaWaves.Period(length), 1.5f * waves.MeanPeriod, $"minute {minute}: the swell's period against the wind sea's");
        }
        Assert.Greater(higher, samples / 2, "the swell higher than the wind's waves most of the crossing");
    }
}
