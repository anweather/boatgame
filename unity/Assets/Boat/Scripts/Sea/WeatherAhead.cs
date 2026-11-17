using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Asking the weather (B43, GLOSSARY: weather ahead): for a place, the weather from a moment of the world's clock on,
// at a pace, worked out by the same calls the sky makes for the camera (WeatherCells, Sky.FeltStrength): the wind
// where it passes each wind level, each storm overhead (storm over 0.5) arriving and leaving, the sun setting and
// rising, night and the village's fires; and the moment of the next storm, so a world can begin a set time before
// it (StormIn, through the weather's start). Pure arithmetic from the seed and the settings (D2): tools/weather.mjs.
public static class WeatherAhead
{
    public struct Moment
    {
        public double world, weather;
        public float hour, sunHeight, strength, storm;
        public Vector2 wind;
    }

    public const float StormOverhead = 0.5f, FireLit = 17.6f, FireOut = 6.4f, Near = 1000f, SignAt = 0.4f, TowersAt = 0.3f;

    public static Moment At(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, float latitude, WeatherCells.Systems s)
    {
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, place, s, Near);
        var drifted = WeatherCells.Steering(seed) * 8f;
        var l = WeatherCells.At(seed, place, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), s);
        var wind = WeatherCells.Wind(seed, place, s);
        float hour = pace.HourAt(world, hourShift);
        return new Moment
        {
            world = world, weather = weather, hour = hour, sunHeight = Sky.SunDirection(hour, latitude).y,
            strength = Sky.FeltStrength(wind, l), storm = l.storm, wind = wind,
        };
    }

    public static double NextStorm(int seed, Vector2 place, double fromWorld, float calmBefore, PaceSettings pace, double lookSeconds = 48 * 3600.0, double step = 5.0)
    {
        var s = new WeatherCells.Systems();
        double calmSince = fromWorld, before = fromWorld;
        float was = StormAt(seed, place, fromWorld, pace, s);
        if (was >= StormOverhead) calmSince = double.NaN;
        for (double t = fromWorld + step; t <= fromWorld + lookSeconds; t += step)
        {
            float now = StormAt(seed, place, t, pace, s);
            if (now >= StormOverhead && was < StormOverhead)
            {
                double lo = before, hi = t;
                for (int k = 0; k < 24; k++)
                {
                    double mid = 0.5 * (lo + hi);
                    if (StormAt(seed, place, mid, pace, s) >= StormOverhead) hi = mid;
                    else lo = mid;
                }
                if (!double.IsNaN(calmSince) && hi - calmSince >= calmBefore) return hi;
            }
            if (now < StormOverhead && was >= StormOverhead) calmSince = t;
            was = now;
            before = t;
        }
        return double.NaN;
    }

    public struct Storm
    {
        public double arrives, leaves;
        public float most, size;
    }

    public static float SizeAt(int seed, Vector2 place, double world, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        WeatherCells.Now(seed, pace.Weather(world), pace, place, s, Near);
        return WeatherCells.At(seed, place, Vector2.zero, s).size;
    }

    public static float Sea(int seed, Vector2 place, double world, PaceSettings pace, SeaWaves waves, float[] energy, float[] scratch, WeatherCells.Systems s)
    {
        waves.Bank(seed);
        System.Array.Clear(energy, 0, energy.Length);
        var memory = SeaWaves.Memory;
        var weather = default(SeaWeather);
        for (int j = 0; j < SeaWaves.Lags.Length; j++)
        {
            var m = At(seed, place, world - SeaWaves.Lags[j], pace, 0f, 15f, s);
            var felt = new SeaWeather { windStrength = m.strength, windToward = m.wind.sqrMagnitude > 0.01f ? m.wind.normalized : Vector2.right };
            if (j == 0) weather = felt;
            waves.WindSea(felt, scratch);
            for (int i = 0; i < energy.Length; i++) energy[i] += memory[SeaWaves.Band(i), j] * scratch[i];
        }
        waves.Set(energy, weather);
        return waves.SignificantHeight;
    }

    public static float HighestSea(int seed, Vector2 place, Storm storm, PaceSettings pace, double step = 15.0)
    {
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        double end = (double.IsNaN(storm.leaves) ? storm.arrives + 600.0 : storm.leaves) + 240.0;
        float most = 0f;
        for (double t = storm.arrives - 60.0; t <= end; t += step) most = Mathf.Max(most, Sea(seed, place, t, pace, waves, energy, scratch, s));
        return most;
    }

    public static List<Storm> Storms(int seed, Vector2 place, double fromWorld, double seconds, PaceSettings pace, double step = 5.0)
    {
        var s = new WeatherCells.Systems();
        var found = new List<Storm>();
        double before = fromWorld;
        float was = StormAt(seed, place, fromWorld, pace, s);
        bool over = was >= StormOverhead;
        var storm = new Storm { arrives = over ? fromWorld : double.NaN, leaves = double.NaN, most = was };
        for (double t = fromWorld + step; t <= fromWorld + seconds; t += step)
        {
            float now = StormAt(seed, place, t, pace, s);
            if (!over && now >= StormOverhead)
            {
                storm = new Storm { arrives = Edge(seed, place, before, t, pace, s), leaves = double.NaN, most = now };
                over = true;
            }
            else if (over && now < StormOverhead)
            {
                storm.leaves = Edge(seed, place, before, t, pace, s);
                storm.size = SizeAt(seed, place, 0.5 * (storm.arrives + storm.leaves), pace);
                found.Add(storm);
                over = false;
            }
            else if (over) storm.most = Mathf.Max(storm.most, now);
            before = t;
        }
        if (over)
        {
            storm.size = SizeAt(seed, place, storm.arrives + 60.0, pace);
            found.Add(storm);
        }
        return found;
    }

    static double Edge(int seed, Vector2 place, double lo, double hi, PaceSettings pace, WeatherCells.Systems s)
    {
        bool overAtLo = StormAt(seed, place, lo, pace, s) >= StormOverhead;
        for (int k = 0; k < 24; k++)
        {
            double mid = 0.5 * (lo + hi);
            if (StormAt(seed, place, mid, pace, s) >= StormOverhead == overAtLo) lo = mid;
            else hi = mid;
        }
        return hi;
    }

    static float StormAt(int seed, Vector2 place, double world, PaceSettings pace, WeatherCells.Systems s)
    {
        WeatherCells.Now(seed, pace.Weather(world), pace, place, s, Near);
        return WeatherCells.At(seed, place, Vector2.zero, s).storm;
    }

    public struct Signs
    {
        public double cirrus, high, mid, towers;
        public bool InOrder => !double.IsNaN(high) && !double.IsNaN(mid) && !double.IsNaN(towers) && high <= mid && mid <= towers;
        public bool Bare => double.IsNaN(high) || double.IsNaN(mid);
        public double First => Min(Min(cirrus, high), Min(mid, towers));
        static double Min(double a, double b) => double.IsNaN(a) ? b : double.IsNaN(b) ? a : System.Math.Min(a, b);
    }

    public static Signs SignsBefore(int seed, Vector2 place, double arrives, PaceSettings pace, double lookBack = 1800.0, double step = 2.0)
    {
        var s = new WeatherCells.Systems();
        var signs = new Signs { cirrus = double.NaN, high = double.NaN, mid = double.NaN, towers = double.NaN };
        WeatherCells.Now(seed, pace.Weather(arrives + 1.0), pace, place, s, Near);
        if (!global::Storms.Strongest(place, s, out long i, out long j)) return signs;
        double from = System.Math.Max(arrives - lookBack, pace.WorldAt(pace.weatherStart));
        bool c = false, h = false, m = false, t = false;
        for (double at = from; at <= arrives; at += step)
        {
            WeatherCells.Now(seed, pace.Weather(at), pace, place, s, Near);
            var l = WeatherCells.At(seed, place, Vector2.zero, s);
            float towers = global::Storms.SiteAt(i, j, s, out var site) ? site.towers : 0f;
            if (l.cirrus >= SignAt) { if (!c) signs.cirrus = at; c = true; } else { c = false; signs.cirrus = double.NaN; }
            if (l.high >= SignAt) { if (!h) signs.high = at; h = true; } else { h = false; signs.high = double.NaN; }
            if (l.mid >= SignAt) { if (!m) signs.mid = at; m = true; } else { m = false; signs.mid = double.NaN; }
            if (towers >= TowersAt) { if (!t) signs.towers = at; t = true; } else { t = false; signs.towers = double.NaN; }
        }
        return signs;
    }

    public static bool StormIn(int seed, Vector2 place, float seconds)
    {
        double world = GameClock.World;
        var pace = Pace.Settings;
        double onset = NextStorm(seed, place, world, seconds, pace);
        if (double.IsNaN(onset))
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PACE no storm over ({0:0}, {1:0}) in the next 48 hours of the weather: the weather's start stays", place.x, place.y));
            return false;
        }
        var next = pace;
        next.weatherStart = pace.Weather(onset) - (world + seconds) * pace.weatherPace;
        Pace.Use(next);
        Debug.Log(string.Format(CultureInfo.InvariantCulture,
            "PACE a storm over ({0:0}, {1:0}) in {2:0} s: at {3:0.0} s of the world's clock (now {4:0.0}), {5:0.0} s into the seed's weather; the weather's start {6:0.0} s",
            place.x, place.y, seconds, world + seconds, world, pace.Weather(onset), Pace.Settings.weatherStart));
        return true;
    }

    public static double FirstReaches(int seed, Vector2 place, double fromWorld, float strength, PaceSettings pace, double lookSeconds, double step = 5.0)
    {
        var s = new WeatherCells.Systems();
        double before = fromWorld;
        float was = At(seed, place, fromWorld, pace, 0f, 15f, s).strength;
        if (was >= strength) return fromWorld;
        for (double t = fromWorld + step; t <= fromWorld + lookSeconds; t += step)
        {
            float now = At(seed, place, t, pace, 0f, 15f, s).strength;
            if (now >= strength) return before + (t - before) * (strength - was) / Mathf.Max(now - was, 1e-6f);
            was = now;
            before = t;
        }
        return double.NaN;
    }

    public static string Ahead(int seed, Vector2 place, double fromWorld, double hours, PaceSettings pace, float hourShift, float latitude, double step = 5.0)
    {
        var inv = CultureInfo.InvariantCulture;
        var s = new WeatherCells.Systems();
        var said = new List<(double at, string what)>();
        var table = new StringBuilder();
        var prev = At(seed, place, fromWorld, pace, hourShift, latitude, s);
        double end = fromWorld + hours * 3600.0, nextRow = fromWorld;
        string Clock(double world) => string.Format(inv, "+{0:0}:{1:00}", System.Math.Floor((world - fromWorld) / 60.0), System.Math.Floor((world - fromWorld) % 60.0));
        string Hour(float h) => string.Format(inv, "{0:00}:{1:00}", Mathf.Floor(h), Mathf.Floor(h % 1f * 60f));
        void Row(Moment m) => table.Append(string.Format(inv, "  {0,7} {1,8:0} s {2,8:0} s  {3}  wind level {4,4:0.0} from {5,-3} {6,4:0.0} m/s  storm {7:0.00}\n",
            Clock(m.world), m.world, m.weather, Hour(m.hour), m.strength, From(m.wind), m.wind.magnitude, m.storm));
        for (double t = fromWorld + step; t <= end + 1e-6; t += step)
        {
            var m = At(seed, place, t, pace, hourShift, latitude, s);
            double Cross(float a, float b, float level) => prev.world + (m.world - prev.world) * (level - a) / (b - a);
            for (int level = 1; level <= 6; level++)
            {
                if (prev.strength < level && m.strength >= level) said.Add((Cross(prev.strength, m.strength, level), $"the wind rises to wind level {level}"));
                if (prev.strength >= level && m.strength < level) said.Add((Cross(prev.strength, m.strength, level), $"the wind falls below wind level {level}"));
            }
            if (prev.storm < StormOverhead && m.storm >= StormOverhead)
            {
                double arrives = Cross(prev.storm, m.storm, StormOverhead);
                float size = SizeAt(seed, place, arrives + 60.0, pace);
                said.Add((arrives, string.Format(inv, "a {0} storm arrives overhead (its size {1:0.00})", global::Storms.Kind(size), size)));
                var signs = SignsBefore(seed, place, arrives, pace);
                if (!double.IsNaN(signs.cirrus)) said.Add((signs.cirrus, "its first sign: cirrus thickening"));
                if (!double.IsNaN(signs.high)) said.Add((signs.high, "its high veil"));
                if (!double.IsNaN(signs.mid)) said.Add((signs.mid, "its grey veil"));
                if (!double.IsNaN(signs.towers)) said.Add((signs.towers, "its towers building"));
            }
            if (prev.storm >= StormOverhead && m.storm < StormOverhead) said.Add((Cross(prev.storm, m.storm, StormOverhead), "the storm leaves"));
            if (prev.sunHeight >= 0f && m.sunHeight < 0f) said.Add((Cross(prev.sunHeight, m.sunHeight, 0f), "the sun sets"));
            if (prev.sunHeight >= -0.2f && m.sunHeight < -0.2f) said.Add((Cross(prev.sunHeight, m.sunHeight, -0.2f), "night: the stars all out"));
            if (prev.sunHeight < 0f && m.sunHeight >= 0f) said.Add((Cross(prev.sunHeight, m.sunHeight, 0f), "the sun rises"));
            bool litBefore = prev.hour < FireOut || prev.hour > FireLit, litNow = m.hour < FireOut || m.hour > FireLit;
            if (litBefore != litNow) said.Add((m.world, litNow ? "the village's fires are lit" : "the village's fires are put out"));
            if (prev.world >= nextRow) { Row(prev); nextRow += 600.0; }
            prev = m;
        }
        Row(prev);
        var r = new StringBuilder();
        r.Append(string.Format(inv, "The weather over ({0:0}, {1:0}), seed {2}, from {3:0} s of the world's clock for {4:0.#} hours, {5}:\n", place.x, place.y, seed, fromWorld, hours, pace));
        var first = At(seed, place, fromWorld, pace, hourShift, latitude, s);
        r.Append(string.Format(inv, "  now: {0}, wind level {1:0.0} from the {2} ({3:0.0} m/s), {4}\n", Hour(first.hour), first.strength, From(first.wind), first.wind.magnitude,
            first.storm >= StormOverhead ? "a storm overhead" : first.storm > 0.15f ? "a storm close by" : "no storm overhead"));
        said.Sort((a, b) => a.at.CompareTo(b.at));
        foreach (var (at, what) in said)
        {
            var m = At(seed, place, at, pace, hourShift, latitude, s);
            r.Append(string.Format(inv, "  {0,7}  {1,8:0.0} s of the world's clock, {2}: {3} (wind level {4:0.0} from the {5}, storm {6:0.00})\n", Clock(at), at, Hour(m.hour), what, m.strength, From(m.wind), m.storm));
        }
        if (said.Count == 0) r.Append("  nothing changes\n");
        r.Append("Every ten minutes (the time from now, the world's clock, the weather's own time, the hour):\n").Append(table);
        return r.ToString();
    }

    static readonly string[] Names = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };

    static string From(Vector2 toward) => Names[Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(-toward.x, -toward.y) * Mathf.Rad2Deg, 360f) / 22.5f) % 16];
}
