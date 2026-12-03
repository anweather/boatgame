using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The great storms' seas GreatStormTests measures, by themselves so the core's raft on the biggest (StormSeaRaftTests) can be built without GreatStormTests' own tests: the storms at the pace they were measured at, their hearts and the seas raised there.
public partial class GreatStormTests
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
}
