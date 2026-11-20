using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A great storm's heart has both the wind and the seas (B107): wind level 5.5 and up and seas of 6 to 8 m, its wind blowing harder than the sea it raises, while light and middling storms blow and raise their seas as before.
public class GreatStormTests
{
    const int Seed = 1;
    const double Step = 15.0;

    static readonly float[] OldSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 1f }, OldWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.35f };

    static float OldStormWind(float size)
    {
        size = Mathf.Clamp01(size);
        for (int i = 1; i < OldSizes.Length; i++)
            if (size <= OldSizes[i]) return Mathf.Lerp(OldWinds[i - 1], OldWinds[i], (size - OldSizes[i - 1]) / (OldSizes[i] - OldSizes[i - 1]));
        return OldWinds[OldWinds.Length - 1];
    }

    struct Winds
    {
        public float felt, sea, before, size;
    }

    static Winds At(Vector2 place, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        var m = WeatherAhead.At(Seed, place, world, pace, 0f, Sky.DefaultLatitude, s);
        var drifted = WeatherCells.Steering(Seed) * 8f;
        var l = WeatherCells.At(Seed, place, new Vector2((float)(drifted.x * m.weather), (float)(drifted.y * m.weather)), s);
        float own = WeatherCells.Strength(m.wind.magnitude);
        float before = Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, OldStormWind(l.size)), Mathf.SmoothStep(0f, 1f, l.storm / 0.75f)), 0.5f * (1f - m.still), SeaWeather.MaxStrength);
        Assert.AreEqual(m.strength, Sky.FeltStrength(m.wind, l, m.still), "the wind worked out here is the forecast's");
        return new Winds { felt = m.strength, sea = m.seaStrength, before = before, size = l.size };
    }

    enum Raised { Now, Before, ByTheFeltWind }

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
            var weather = new SeaWeather { windToward = m.wind.sqrMagnitude > 0.01f ? m.wind.normalized : Vector2.right };
            if (raised == Raised.Now) { weather.windStrength = w.felt; weather.seaBelow = w.felt - w.sea; }
            else weather.windStrength = raised == Raised.Before ? w.before : w.felt;
            if (j == 0) first = weather;
            waves.WindSea(weather, scratch);
            for (int i = 0; i < energy.Length; i++) energy[i] += memory[SeaWaves.Band(i), j] * scratch[i];
        }
        waves.Set(energy, first);
        return waves.SignificantHeight;
    }

    struct Heart
    {
        public double at;
        public float windNow, windBefore, seaNow, seaBefore, seaByFeltWind;
    }

    static Heart HeartOf(Vector2 place, WeatherAhead.Storm storm, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var best = new Heart { seaNow = -1f };
        for (double t = storm.arrives; t <= storm.leaves; t += Step)
        {
            float sea = Sea(place, t, pace, Raised.Now, s, waves, energy, scratch);
            if (sea <= best.seaNow) continue;
            var w = At(place, t, pace, s);
            best = new Heart { at = t, seaNow = sea, windNow = w.felt, windBefore = w.before };
        }
        best.seaBefore = Sea(place, best.at, pace, Raised.Before, s, waves, energy, scratch);
        best.seaByFeltWind = Sea(place, best.at, pace, Raised.ByTheFeltWind, s, waves, energy, scratch);
        return best;
    }

    static List<(Vector2 place, string name, WeatherAhead.Storm storm)> GreatOnes()
    {
        var pace = PaceSettings.Default;
        var found = new List<(Vector2, string, WeatherAhead.Storm)>();
        foreach (var name in new[] { "across60", "seasout", "seas" })
        {
            var place = WeatherTables.Place(Seed, pace, name);
            foreach (var st in WeatherAhead.Storms(Seed, place, 0.0, 30 * 3600.0, pace))
                if (Storms.Kind(st.size) == "great" && st.most > 0.99f && !double.IsNaN(st.leaves)) { found.Add((place, name, st)); break; }
        }
        return found;
    }

    [Test]
    public void AGreatStormsHeartHasBothTheWindAndTheSeas()
    {
        var great = GreatOnes();
        Assert.AreEqual(3, great.Count, "a great storm at each of three places");
        foreach (var (place, name, storm) in great)
        {
            var h = HeartOf(place, storm, PaceSettings.Default);
            TestContext.Out?.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0}: a great storm (size {1:0.00}) at {2:0} s, overhead {3:0.0} min; at its heart ({4:0} s, the sea at its highest): before wind level {5:0.00}, seas {6:0.00} m; now wind level {7:0.00}, seas {8:0.00} m; had the sea followed the new wind, {9:0.00} m",
                name, storm.size, storm.arrives, (storm.leaves - storm.arrives) / 60.0, h.at, h.windBefore, h.seaBefore, h.windNow, h.seaNow, h.seaByFeltWind));
            Assert.Less(h.windBefore, 5.5f, $"{name}: before, the wind was under 5.5");
            Assert.GreaterOrEqual(h.windNow, 5.5f, $"{name}: the wind at the heart");
            Assert.That(h.seaNow >= 6f && h.seaNow <= 8f, $"{name}: the seas at the heart, {h.seaNow:0.00} m");
            Assert.Greater(h.seaByFeltWind, 8f, $"{name}: why the sea cannot follow the new wind");
        }
    }

    [Test]
    public void OrdinaryStormsBlowAndRaiseTheirSeasAsBefore()
    {
        for (int i = 0; i <= 300; i++)
        {
            float size = 0.75f * i / 300f;
            Assert.AreEqual(OldStormWind(size), Sky.StormWind(size), $"the wind of a storm of size {size}");
            Assert.AreEqual(Sky.StormWind(size), Sky.StormSeaWind(size), $"the sea's wind of a storm of size {size}");
        }
        for (float size = 0.8f; size <= 1f; size += 0.05f)
        {
            Assert.GreaterOrEqual(Sky.StormWind(size), 5.5f, $"a great storm of size {size} blows 5.5 and up");
            Assert.Less(Sky.StormSeaWind(size), Sky.StormWind(size), $"a great storm of size {size} blows harder than the sea it raises");
        }

        var pace = PaceSettings.Default;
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
        var seas = new Vector2(37310f, -14820f);
        var here = default(WeatherCells.Local);
        double clock = Storms.QuietSeconds(PaceSettings.Default);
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
