using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A great storm's heart has both the wind and the seas (B107), and the biggest raise 10 m seas, in the open too (B141): wind level 5.5 and up, the sea's wind rising with the storm's size to 5.83, the grown sea held at SeaWaves.MostGrown; light and middling storms blow and raise their seas as before, and a 10 m sea's crests sharpen but seldom loop over (the raft riding it: StormSeaRaftTests, in the core). All at the storms' pace they were measured at, before K17 (a storm every 1.5 days, 6 minutes of signs, no home lane), so the storms are the same ones.
public class GreatStormTests
{
    const int Seed = 1;
    const double Step = 15.0;

    static PaceSettings MeasuredAt
    {
        get
        {
            var p = PaceSettings.Default;
            p[Storms.StormDays] = 1.5f;
            p[Storms.SignMinutes] = 6f;
            p[Storms.LaneShare] = 1f;
            return p;
        }
    }

    static readonly float[] OldSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 1f }, OldWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.35f };
    static readonly float[] B107Sizes = { 0f, 1f / 3f, 0.55f, 0.75f, 0.8f, 1f }, B107SeaWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.05f, 5.08f };

    static float BySize(float[] sizes, float[] winds, float size)
    {
        size = Mathf.Clamp01(size);
        for (int i = 1; i < sizes.Length; i++)
            if (size <= sizes[i]) return Mathf.Lerp(winds[i - 1], winds[i], (size - sizes[i - 1]) / (sizes[i] - sizes[i - 1]));
        return winds[winds.Length - 1];
    }

    static float OldStormWind(float size) => BySize(OldSizes, OldWinds, size);

    static float B107SeaWind(float size) => BySize(B107Sizes, B107SeaWinds, size);

    struct Winds
    {
        public float felt, sea, before, b107, size;
    }

    static float Mixed(float own, float storm, WeatherCells.Local l, float still) =>
        Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, storm), Mathf.SmoothStep(0f, 1f, l.storm / 0.75f)), 0.5f * (1f - still), SeaWeather.MaxStrength);

    static Winds At(Vector2 place, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        var m = WeatherAhead.At(Seed, place, world, pace, 0f, Sky.DefaultLatitude, s);
        var drifted = WeatherCells.Steering(Seed) * 8f;
        var l = WeatherCells.At(Seed, place, new Vector2((float)(drifted.x * m.weather), (float)(drifted.y * m.weather)), s);
        float own = WeatherCells.Strength(m.wind.magnitude);
        Assert.AreEqual(m.strength, Sky.FeltStrength(m.wind, l, m.still), "the wind worked out here is the forecast's");
        return new Winds { felt = m.strength, sea = m.seaStrength, before = Mixed(own, OldStormWind(l.size), l, m.still), b107 = Mixed(own, B107SeaWind(l.size), l, m.still), size = l.size };
    }

    enum Raised { Now, B107, ByTheFeltWind }

    static float Sea(Vector2 place, double world, PaceSettings pace, Raised raised, WeatherCells.Systems s, SeaWaves waves, float[] energy, float[] scratch)
    {
        waves.Bank(Seed);
        System.Array.Clear(energy, 0, energy.Length);
        var memory = SeaWaves.Memory;
        var first = default(SeaWeather);
        for (int j = 0; j < SeaWaves.Lags.Length; j++)
        {
            var w = At(place, world - SeaWaves.Lags[j], pace, s);
            var m = WeatherAhead.At(Seed, place, world - SeaWaves.Lags[j], pace, 0f, Sky.DefaultLatitude, s);
            var weather = new SeaWeather { windToward = m.wind.sqrMagnitude > 0.01f ? m.wind.normalized : Vector2.right, windStrength = w.felt };
            if (raised == Raised.Now) weather.seaBelow = w.felt - w.sea;
            else if (raised == Raised.B107) weather.seaBelow = w.felt - w.b107;
            if (j == 0) first = weather;
            waves.WindSea(weather, scratch);
            for (int i = 0; i < energy.Length; i++) energy[i] += memory[SeaWaves.Band(i), j] * scratch[i];
        }
        if (raised == Raised.Now) SeaWaves.Grown(energy);
        waves.Set(energy, first);
        return waves.SignificantHeight;
    }

    struct Heart
    {
        public double at;
        public float windNow, windMost, seaWind, seaWindB107, seaNow, seaB107, seaByFeltWind;
    }

    static Heart HeartOf(Vector2 place, WeatherAhead.Storm storm, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var best = new Heart { seaNow = -1f };
        float most = 0f;
        for (double t = storm.arrives; t <= storm.leaves; t += Step)
        {
            float sea = Sea(place, t, pace, Raised.Now, s, waves, energy, scratch);
            var w = At(place, t, pace, s);
            most = Mathf.Max(most, w.felt);
            if (sea <= best.seaNow) continue;
            best = new Heart { at = t, seaNow = sea, windNow = w.felt, seaWind = w.sea, seaWindB107 = w.b107 };
        }
        best.windMost = most;
        best.seaB107 = Sea(place, best.at, pace, Raised.B107, s, waves, energy, scratch);
        best.seaByFeltWind = Sea(place, best.at, pace, Raised.ByTheFeltWind, s, waves, energy, scratch);
        return best;
    }

    static SeaWaves SeaAt(Vector2 place, double at, Raised raised, float swell = 0f)
    {
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        Sea(place, at, MeasuredAt, raised, new WeatherCells.Systems(), waves, energy, new float[SeaWaves.BankSize]);
        if (swell > 0f) waves.Set(energy, new SeaWeather { swellHeight = swell, swellLength = StormSwell.Length(StormSwell.BandPeriod[0]), swellToward = new Vector2(0.6f, 0.8f) });
        return waves;
    }

    public static (SeaWaves b107, SeaWaves now) BiggestSeas(string name)
    {
        foreach (var (place, n, _, h) in Hearts())
            if (n == name) return (SeaAt(place, h.at, Raised.B107), SeaAt(place, h.at, Raised.Now));
        throw new System.ArgumentException(name);
    }

    static List<(Vector2 place, string name, WeatherAhead.Storm storm)> Biggest()
    {
        var pace = MeasuredAt;
        var found = new List<(Vector2, string, WeatherAhead.Storm)>();
        var home = IslandPlan.Home(Seed).centre;
        foreach (var name in new[] { "across60", "seasout", "seas" })
        {
            var first = WeatherTables.Place(Seed, pace, name);
            var outward = (first - home).normalized;
            for (int km = 0; km <= (name == "seasout" ? 12 : 0); km++)
            {
                var place = first + outward * (km * 1000f);
                var biggest = default(WeatherAhead.Storm);
                bool any = false;
                foreach (var st in WeatherAhead.Storms(Seed, place, 0.0, 60 * 3600.0, pace))
                    if (Storms.Kind(st.size) == "great" && st.most > 0.99f && !double.IsNaN(st.leaves) && (!any || st.size > biggest.size)) { biggest = st; any = true; }
                if (!any) continue;
                found.Add((place, name, biggest));
                break;
            }
        }
        return found;
    }

    static List<(Vector2 place, string name, WeatherAhead.Storm storm, Heart heart)> hearts;

    static List<(Vector2 place, string name, WeatherAhead.Storm storm, Heart heart)> Hearts()
    {
        if (hearts != null) return hearts;
        var all = new List<(Vector2, string, WeatherAhead.Storm, Heart)>();
        foreach (var (place, name, storm) in Biggest()) all.Add((place, name, storm, HeartOf(place, storm, MeasuredAt)));
        return hearts = all;
    }

    [Test]
    [Category("Long")]
    public void TheBiggestGreatStormsRaiseTenMetreSeasInTheOpenAndInTheStormySeas()
    {
        var great = Hearts();
        Assert.AreEqual(3, great.Count, "a great storm at each of three places, found at " + string.Join(", ", great.ConvertAll(g => g.name)));
        foreach (var (place, name, storm, h) in great)
        {
            TestContext.Out?.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0}: the biggest great storm in 60 hours (size {1:0.000}) at {2:0} s, overhead {3:0.0} min; its wind at most {11:0.00}; at its heart ({4:0} s, the sea at its highest): wind level {5:0.00}; B107: the sea's wind {6:0.00}, seas {7:0.00} m; now (B141): the sea's wind {8:0.00}, seas {9:0.00} m; had the sea followed the felt wind, {10:0.00} m",
                name, storm.size, storm.arrives, (storm.leaves - storm.arrives) / 60.0, h.at, h.windNow, h.seaWindB107, h.seaB107, h.seaWind, h.seaNow, h.seaByFeltWind, h.windMost));
            Assert.GreaterOrEqual(h.windMost, 5.5f, $"{name}: the storm's wind at its strongest");
            Assert.Less(h.seaB107, 8f, $"{name}: B107's seas under 8 m");
            Assert.That(h.seaNow >= 9.9f && h.seaNow <= SeaWaves.MostGrown, $"{name}: the seas at the heart of the biggest, {h.seaNow:0.00} m");
            Assert.Less(h.seaWind, h.windNow, $"{name}: the storm blows harder than the sea it raises");
        }
    }

    [Test]
    public void AGreatStormsSeaRisesWithItsSize()
    {
        float last = 0f;
        for (int i = 0; i <= 20; i++)
        {
            float size = 0.8f + 0.2f * i / 20f;
            float now = Sky.StormSeaWind(size);
            Assert.GreaterOrEqual(now, last, $"the sea's wind at size {size}");
            Assert.GreaterOrEqual(now, B107SeaWind(size), $"at least B107's sea at size {size}");
            Assert.Less(now, Sky.StormWind(size), $"a great storm of size {size} blows harder than the sea it raises");
            last = now;
        }
        Assert.AreEqual(B107SeaWind(0.8f), Sky.StormSeaWind(0.8f), "the smallest great storm's sea as B107's");
        var energy = new float[SeaWaves.BankSize];
        for (int i = 0; i < energy.Length; i++) energy[i] = 1f;
        SeaWaves.Grown(energy);
        float sum = 0f;
        foreach (var e in energy) sum += e;
        Assert.AreEqual(SeaWaves.MostGrown, 4f * Mathf.Sqrt(sum * 0.5f), 1e-3f, "the grown sea held at its most");
        for (int i = 0; i < energy.Length; i++) energy[i] = 0.01f;
        var kept = (float[])energy.Clone();
        SeaWaves.Grown(energy);
        Assert.AreEqual(kept, energy, "a sea under the most untouched");
    }

    [Test]
    [Category("Long")]
    public void OrdinaryStormsBlowAndRaiseTheirSeasAsBefore()
    {
        for (int i = 0; i <= 300; i++)
        {
            float size = 0.75f * i / 300f;
            Assert.AreEqual(OldStormWind(size), Sky.StormWind(size), $"the wind of a storm of size {size}");
            Assert.AreEqual(Sky.StormWind(size), Sky.StormSeaWind(size), $"the sea's wind of a storm of size {size}");
            Assert.AreEqual(B107SeaWind(size), Sky.StormSeaWind(size), $"the sea's wind of a storm of size {size}, as B107's");
        }
        for (float size = 0.8f; size <= 1f; size += 0.05f)
        {
            Assert.GreaterOrEqual(Sky.StormWind(size), 5.5f, $"a great storm of size {size} blows 5.5 and up");
            Assert.Less(Sky.StormSeaWind(size), Sky.StormWind(size), $"a great storm of size {size} blows harder than the sea it raises");
        }

        var pace = MeasuredAt;
        var s = new WeatherCells.Systems();
        int storms = 0, moments = 0, nearGreat = 0;
        float most = 0f;
        foreach (var name in new[] { "across40", "across60", "seasout" })
        {
            var place = WeatherTables.Place(Seed, pace, name);
            foreach (var st in WeatherAhead.Storms(Seed, place, 0.0, 30 * 3600.0, pace))
            {
                if (Storms.Kind(st.size) == "great" || double.IsNaN(st.leaves)) continue;
                storms++;
                for (double t = st.arrives - 300.0; t <= st.leaves + 300.0; t += 30.0)
                {
                    var w = At(place, t, pace, s);
                    moments++;
                    if (w.size > 0.75f)
                    {
                        nearGreat++;
                        most = Mathf.Max(most, Mathf.Abs(w.before - w.felt));
                        continue;
                    }
                    Assert.AreEqual(w.before, w.felt, $"{name}: the wind at {t:0} s under a {Storms.Kind(st.size)} storm");
                    Assert.AreEqual(w.felt, w.sea, $"{name}: the sea's wind at {t:0} s under a {Storms.Kind(st.size)} storm");
                }
            }
        }
        TestContext.Out?.WriteLine($"{storms} light and middling storms at three places, {moments} moments: the wind and the sea's wind as before at every one but {nearGreat} where a great storm's edge mixes in (the wind there {most:0.0000} of a level from before at most)");
        Assert.Less(nearGreat, moments / 20, "few moments near a great storm");
        Assert.Greater(storms, 20);
    }

    struct Steepness
    {
        public float hs, q, sharp, looped, least, steepest, steepestLength, worst, sampled;
    }

    static Steepness Measure(SeaWaves w, double at)
    {
        var r = new Steepness { hs = w.SignificantHeight, least = float.MaxValue };
        for (int k = 0; k < w.drawn; k++)
        {
            var wave = w.waves[k];
            r.q = wave.q;
            r.worst += wave.q * wave.a * wave.k;
            if (wave.a * wave.k > r.steepest) { r.steepest = wave.a * wave.k; r.steepestLength = 2f * Mathf.PI / wave.k; }
        }
        int n = 0, sharp = 0, looped = 0;
        foreach (double dt in new[] { 0.0, 4.7, 11.3, 23.9, 61.1 })
        {
            w.Advance(at + dt);
            for (int j = 0; j < 160; j++)
                for (int i = 0; i < 160; i++, n++)
                {
                    var x0 = new Vector2(i * 3.1f - 250f, j * 2.9f - 230f);
                    float jxx = 1f, jzz = 1f, jxz = 0f;
                    for (int k = 0; k < w.drawn; k++)
                    {
                        var wave = w.waves[k];
                        float s = Mathf.Sin(wave.k * Vector2.Dot(wave.dir, x0) - w.phase[k]) * wave.q * wave.a * wave.k;
                        jxx -= s * wave.dir.x * wave.dir.x;
                        jzz -= s * wave.dir.y * wave.dir.y;
                        jxz -= s * wave.dir.x * wave.dir.y;
                    }
                    float jacobian = jxx * jzz - jxz * jxz;
                    r.least = Mathf.Min(r.least, jacobian);
                    if (jacobian < 0.62f) sharp++;
                    if (jacobian < 0f) looped++;
                }
            for (int i = 0; i < 60; i++)
            {
                var x0 = new Vector2(i * 7.3f - 220f, i * -3.1f + 90f);
                var d = w.Displacement(x0);
                var (h, _) = w.Sample(x0 + new Vector2(d.x, d.z), iterations: 6);
                r.sampled = Mathf.Max(r.sampled, Mathf.Abs(h - d.y));
            }
        }
        r.sharp = (float)sharp / n;
        r.looped = (float)looped / n;
        return r;
    }

    static string Said(string what, Steepness r) => string.Format(System.Globalization.CultureInfo.InvariantCulture,
        "{0}: seas {1:0.00} m, sharpness q {2:0.000}; the steepest drawn wave a k {3:0.000} (H/L {4:0.000}, {5:0} m long); the sum of q a k over the drawn waves {6:0.00}; of the surface, {7:0.00%} sharp (Jacobian under 0.62), {8:0.000%} looped over (under 0), the least Jacobian {9:0.000}; the height found under a drawn point within {10:0.000} m",
        what, r.hs, r.q, r.steepest, r.steepest / Mathf.PI, r.steepestLength, r.worst, r.sharp, r.looped, r.least, r.sampled);

    [Test, Category("Long")]
    public void TenMetreSeasSharpenButSeldomLoopOver()
    {
        var gale = new SeaWaves();
        gale.Build(7, new SeaWeather { windStrength = 4f, windToward = new Vector2(1f, 0.3f), swellHeight = 1.2f, swellLength = 120f, swellToward = new Vector2(0.2f, 1f) });
        var g = Measure(gale, 1234.5);
        TestContext.Out?.WriteLine(Said("a gale (wind 4, SeaAndHullTests' sea)", g));
        foreach (var (place, name, _, h) in Hearts())
        {
            var before = Measure(SeaAt(place, h.at, Raised.B107), h.at);
            var now = Measure(SeaAt(place, h.at, Raised.Now), h.at);
            TestContext.Out?.WriteLine(Said($"{name}, B107's sea at the biggest storm's heart", before));
            TestContext.Out?.WriteLine(Said($"{name}, the sea there now", now));
            Assert.Greater(now.hs, 9.9f, $"{name}: a 10 m sea");
            Assert.Less(now.looped, 0.001f, $"{name}: crests loop over");
            Assert.Greater(now.sharp, 0.01f, $"{name}: a 10 m sea's crests are sharp");
            Assert.Less(now.steepest, 0.3f, $"{name}: no drawn wave steeper than a k 0.3");
            Assert.Less(now.sampled, 0.2f, $"{name}: the height under a drawn point found as the shader draws it");
            if (name != "seas") continue;
            foreach (float dial in new[] { SeaWaves.SwellStrength.byDefault, SeaWaves.SwellStrength.most })
            {
                float swell = StormSwell.GreatHeight * dial;
                var dialled = Measure(SeaAt(place, h.at, Raised.Now, swell), h.at);
                TestContext.Out?.WriteLine(Said($"{name}, the sea there now with a great storm's swell at the dial's {dial:0} ({swell:0.0} m, {StormSwell.Length(StormSwell.BandPeriod[0]):0} m long)", dialled));
                Assert.Less(dialled.looped, 0.001f, $"{name}: with the swell at {dial}, crests loop over");
                Assert.Less(dialled.hs, 11f, $"{name}: with the swell at {dial}, the seas");
            }
        }
    }

    [Test]
    public void TheSkyClosesOnlyUnderAGreatStormsRain()
    {
        static WeatherCells.Local Storm(float storm, float size) => new() { humidity = 1f, overcast = 0.7f, storm = storm, size = size };
        Assert.AreEqual(0f, Sky.Murk(new WeatherCells.Local { humidity = 0.4f }), "fair weather");
        Assert.AreEqual(0f, Sky.Murk(Storm(1f, 0.3f)), "a light storm's heart");
        Assert.AreEqual(0f, Sky.Murk(Storm(0.3f, 0.96f)), "a great storm's edge, before its rain");
        Assert.Less(Sky.Murk(Storm(1f, 0.6f)), 0.2f, "a middling storm's heart");
        Assert.Greater(Sky.Murk(Storm(1f, 0.85f)), 0.9f, "a great storm's heart");
        var s = new WeatherCells.Systems();
        var seas = Storms.SeasMiddle(Seed, MeasuredAt);
        var here = default(WeatherCells.Local);
        double clock = Storms.QuietSeconds(MeasuredAt);
        for (; clock < 6 * 3600.0; clock += 10.0)
        {
            WeatherCells.Now(Seed, clock, seas, s);
            here = WeatherCells.At(Seed, seas, Vector2.zero, s);
            if (here.storm >= 0.99f && here.size >= 0.8f) break;
        }
        TestContext.Out?.WriteLine($"the stormy seas' first great storm's heart at clock {clock:0}: storm {here.storm:0.00}, size {here.size:0.00}, murk {Sky.Murk(here):0.00}");
        Assert.Less(clock, 6 * 3600.0, "a great storm over the stormy seas");
        Assert.Greater(Sky.Murk(here), 0.9f, $"the great storm over the stormy seas at clock {clock:0}");
    }
}
