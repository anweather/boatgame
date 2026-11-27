using NUnit.Framework;
using UnityEngine;

// The weather (D11): a pure function of the seed, the clock and the place; every field in 0..1; a warm
// front's signs come in order, about ten minutes from the first overhead to the rain; the wind turns at
// a cold front (these with the storms of their own held off by a long quiet start, and no calms, B59); nothing jumps; never more than two
// storms near one place on the fronts; and storms reach the home waters, but not in the quiet start (B48).
[NonParallelizable, NUnit.Framework.Property("Alone", "sets the game's pace (Pace.Use), which every weather fixture reads")]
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
                if ((w - lastWind).magnitude >= 3f) NoLeapBetween(t, at - new Vector2(200f, 0f), at);
                last = l;
                lastWind = w;
            }
        }
    }

    static void NoLeapBetween(double t, Vector2 from, Vector2 to)
    {
        Weather(t, from, out var last);
        for (int k = 1; k <= 4; k++)
        {
            var at = Vector2.Lerp(from, to, k / 4f);
            Weather(t, at, out var w);
            Assert.Less((w - last).magnitude, 1.5f, $"the wind at {at}, {t} s: a steep front turns it, but never in a leap");
            last = w;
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

    static SeaWeather Wind => new() { windStrength = 2f, gusts = 0.15f, windToward = new Vector2(0.8f, 0.6f) };

    static SeaWeather ByHand(int seed, double weather)
    {
        var w = Wind;
        var (toward, height, length) = SeaWaves.FarSwell(seed, weather);
        w.swellToward = toward;
        w.swellHeight = height;
        w.swellLength = length;
        return w;
    }

    static SeaWaves Built(int seed, SeaWeather w)
    {
        var sea = new SeaWaves();
        sea.Build(seed, w);
        return sea;
    }

    static void TheSameWaves(SeaWaves a, SeaWaves b, string what)
    {
        Assert.AreEqual(a.drawn, b.drawn, what + ": the waves drawn");
        Assert.AreEqual(a.count, b.count, what + ": the waves floated on");
        for (int i = 0; i < a.drawn; i++)
        {
            Assert.AreEqual(a.waves[i].dir, b.waves[i].dir, what + ": wave " + i + "'s way");
            Assert.AreEqual(a.waves[i].k, b.waves[i].k, what + ": wave " + i + "'s length");
            Assert.AreEqual(a.waves[i].a, b.waves[i].a, what + ": wave " + i + "'s height");
            Assert.AreEqual(a.waves[i].q, b.waves[i].q, what + ": wave " + i + "'s sharpness");
            Assert.AreEqual(a.waves[i].omega, b.waves[i].omega, what + ": wave " + i + "'s speed");
            Assert.AreEqual(a.waves[i].phase0, b.waves[i].phase0, what + ": wave " + i + "'s phase");
        }
    }

    [Test]
    public void TheSwellDialAtOneIsTheSwellAsItWas()
    {
        Assert.AreEqual(1f, PaceSettings.Default[SeaWaves.SwellStrength]);
        for (int seed = 1; seed <= 4; seed++)
            for (double t = 0.0; t < 86400.0; t += 7300.0)
            {
                Assert.AreEqual(SeaWaves.FarSwell(seed, t), SeaWaves.FarSwell(seed, t, 1f), $"seed {seed} at {t} s");
                TheSameWaves(Built(seed, ByHand(seed, t)), Built(seed, SeaWaves.WithFarSwell(Wind, seed, t, PaceSettings.Default[SeaWaves.SwellStrength])), $"seed {seed} at {t} s");
            }
        TestContext.Out?.WriteLine($"at 1: the swell {SeaWaves.FarSwell(1, 0.0).height:0.000000} m, the same to the bit");
    }

    [Test]
    public void TheSwellDialAtNoughtLeavesTheSeaToTheWind()
    {
        for (int seed = 1; seed <= 4; seed++)
            for (double t = 0.0; t < 86400.0; t += 7300.0)
            {
                Assert.AreEqual(0f, SeaWaves.FarSwell(seed, t, 0f).height, "no swell");
                Assert.AreEqual(SeaWaves.FarSwell(seed, t).length, SeaWaves.FarSwell(seed, t, 0f).length, "its length kept");
                var none = Built(seed, SeaWaves.WithFarSwell(Wind, seed, t, 0f));
                TheSameWaves(Built(seed, Wind), none, $"seed {seed} at {t} s: the wind's sea alone");
                for (int i = 0; i < none.drawn; i++)
                    Assert.Less(2f * Mathf.PI / none.waves[i].k, 60f, $"seed {seed} at {t} s: no long swell among the waves");
            }
        var with = Built(1, SeaWaves.WithFarSwell(Wind, 1, 0.0, 1f));
        Assert.Greater(2f * Mathf.PI / with.waves[0].k, 80f, "at 1 the swell leads the waves");
        TestContext.Out?.WriteLine($"at 0: {Built(1, SeaWaves.WithFarSwell(Wind, 1, 0.0, 0f)).drawn} waves drawn, all the wind's; at 1: {with.drawn}");
    }

    [Test]
    public void TheSwellDialAtAHalfHalvesItsHeight()
    {
        for (int seed = 1; seed <= 4; seed++)
            for (double t = 0.0; t < 86400.0; t += 7300.0)
            {
                var full = SeaWaves.FarSwell(seed, t, 1f);
                var half = SeaWaves.FarSwell(seed, t, 0.5f);
                Assert.AreEqual(full.height * 0.5f, half.height, "half the height");
                Assert.AreEqual(full.length, half.length, "the length kept");
                Assert.AreEqual(full.toward, half.toward, "the way kept");
                var a = Built(seed, SeaWaves.WithFarSwell(Wind, seed, t, 1f));
                var b = Built(seed, SeaWaves.WithFarSwell(Wind, seed, t, 0.5f));
                for (int i = 0; i < 3; i++)
                {
                    Assert.AreEqual(a.waves[i].k, b.waves[i].k, $"seed {seed} at {t} s: swell wave {i}'s length");
                    Assert.AreEqual(a.waves[i].a * 0.5f, b.waves[i].a, 1e-6f, $"seed {seed} at {t} s: swell wave {i} half as high");
                }
            }
        TestContext.Out?.WriteLine($"at 0.5: the swell {SeaWaves.FarSwell(1, 0.0, 0.5f).height:0.000} m against {SeaWaves.FarSwell(1, 0.0).height:0.000} m");
    }

    [Test]
    public void APaceWithoutTheSwellDialReadsOne()
    {
        var json = PaceSettings.Default.ToJson();
        var without = string.Join("\n", System.Array.FindAll(json.Split('\n'), l => !l.Contains("\"swellStrength\"")));
        Assert.IsFalse(without.Contains("swellStrength"));
        var read = PaceSettings.FromJson(without, PaceSettings.Default, out bool any);
        Assert.IsTrue(any);
        Assert.AreEqual(1f, read[SeaWaves.SwellStrength], "a pace.json from before the dial");
        Assert.AreEqual(PaceSettings.Default, read);
        var oldSave = PaceSettings.FromJson("{\"dayMinutes\":10.0,\"stormDays\":2.0,\"stormMinutes\":5.0,\"signMinutes\":8.0}", default, out _, true);
        Assert.AreEqual(1f, oldSave[SeaWaves.SwellStrength], "an old save's pace, its storms named");
        Assert.AreEqual(2f, oldSave[Storms.StormDays]);
        var kept = PaceSettings.Default.Kept();
        kept.RemoveAll(n => n.name == "swellStrength");
        Assert.AreEqual(1f, default(PaceSettings).WithKept(kept)[SeaWaves.SwellStrength], "a save's kept weather from before the dial");
        var off = PaceSettings.Default;
        off[SeaWaves.SwellStrength] = 0f;
        Assert.AreEqual(0f, PaceSettings.FromJson(off.ToJson(), PaceSettings.Default, out _)[SeaWaves.SwellStrength], "0 kept in pace.json");
        Assert.AreEqual(0f, default(PaceSettings).WithKept(off.Kept())[SeaWaves.SwellStrength], "0 kept in a save");
        Assert.AreEqual(0.5f, PaceSettings.FromFlags(new[] { "-swell-strength", "0.5" }, "-", PaceSettings.Default, out bool given)[SeaWaves.SwellStrength], "set from the command line");
        Assert.IsTrue(given);
        var was = Pace.Settings;
        try
        {
            Pace.Use(off);
            Assert.AreEqual(0f, Pace.Settings[SeaWaves.SwellStrength], "0 kept when the pace is used");
        }
        finally { Pace.Use(was); }
        TestContext.Out?.WriteLine("swellStrength: missing reads 1; 0 and 0.5 kept");
    }
}
