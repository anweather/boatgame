using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The world's pace as numbers (B43; Pace.cs says what each one is): how long a day is, the hour the world begins at, how fast the weather runs and from where, and every kind of weather's settings (W01, WeatherKind: each kind declares its own, held here by their place in the list), shared between players byte for byte and kept in a save; read from and written to pace.json's text and the command line from the declarations. No engine in it, so the .NET build (core/) has the same pace; the file, the command line at the start and changing it in play are in Pace.cs.
[System.Serializable]
public struct PaceSettings : System.IEquatable<PaceSettings>
{
    public const float NewWorldHour = 7f;

    public float dayMinutes, startHour, weatherPace;
    public double weatherStart;
    [System.NonSerialized] public WeatherDials dials;

    public float this[WeatherSetting s]
    {
        get => dials[s.Slot];
        set => dials[s.Slot] = value;
    }

    public static PaceSettings Default
    {
        get
        {
            var p = new PaceSettings { dayMinutes = GameDay.Minutes, startHour = NewWorldHour, weatherPace = 1f, weatherStart = 0.0 };
            foreach (var s in WeatherKinds.Settings) p[s] = s.byDefault;
            return p;
        }
    }

    public bool Given => dayMinutes > 0f && weatherPace > 0f;

    public bool KindGiven(WeatherKind kind) => kind.Given(this);

    public PaceSettings WithKindOf(WeatherKind kind, PaceSettings o)
    {
        var p = this;
        foreach (var s in kind.Settings) p[s] = o[s];
        return p;
    }

    public PaceSettings FilledFrom(PaceSettings o)
    {
        var p = this;
        foreach (var kind in WeatherKinds.All)
            if (!kind.Given(this)) p = p.WithKindOf(kind, o);
        return p;
    }

    public double DaySeconds => dayMinutes * 60.0;

    public double Weather(double world) => world * weatherPace + weatherStart;

    public double WorldAt(double weather) => (weather - weatherStart) / weatherPace;

    public SlowSun Sun => new(this[SunPace.Slow], 0.0, this[SunPace.NightPace]);

    public double ClockDays(double world, float hourShift) => world / DaySeconds + (startHour + hourShift) / 24.0;

    public double Days(double world, float hourShift) => Sun.SkyDays(ClockDays(world, hourShift));

    public float HourAt(double world, float hourShift) => (float)(Days(world, hourShift) % 1.0 * 24.0);

    public double DaysAt(double world, float hourShift, Vector2 place) => Sun.SkyDays(ClockDays(world, hourShift) + Warmth.DaysEast(place.x));

    public float HourAt(double world, float hourShift, Vector2 place)
    {
        var sun = Sun;
        return sun.LocalHour(HourAt(world, hourShift), Warmth.HoursEast(place.x));
    }

    public PaceSettings Evenly()
    {
        var p = this;
        p[SunPace.Slow] = p[SunPace.NightPace] = SlowSun.Even;
        return p;
    }

    public double WorldOf(double days, float hourShift, Vector2 place)
    {
        var sun = Sun;
        return (sun.On ? sun.ClockDays(days) - ClockDays(0.0, hourShift) - Warmth.DaysEast(place.x) : days - DaysAt(0.0, hourShift, place)) * DaySeconds;
    }

    public float ShiftBy(float skyHours, double world, float hourShift, float x)
    {
        var sun = Sun;
        if (!sun.On) return skyHours;
        double clock = ClockDays(world, hourShift) + Warmth.DaysEast(x);
        return (float)((sun.ClockDays(sun.SkyDays(clock) + skyHours / 24.0) - clock) * 24.0);
    }

    public PaceSettings Fit()
    {
        var p = new PaceSettings
        {
            dayMinutes = Mathf.Clamp(dayMinutes, 1f, 24f * 60f),
            startHour = Mathf.Repeat(startHour, 24f),
            weatherPace = Mathf.Clamp(weatherPace, 0.05f, 60f),
            weatherStart = double.IsNaN(weatherStart) || double.IsInfinity(weatherStart) ? 0.0 : weatherStart,
        };
        foreach (var s in WeatherKinds.Settings) p[s] = s.Fit(this[s]);
        return p;
    }

    public bool Equals(PaceSettings o) => dayMinutes == o.dayMinutes && startHour == o.startHour && weatherPace == o.weatherPace && weatherStart == o.weatherStart && dials.Equals(o.dials);

    public override bool Equals(object o) => o is PaceSettings p && Equals(p);

    public override int GetHashCode() => System.HashCode.Combine(dayMinutes, startHour, weatherPace, weatherStart, dials.GetHashCode());

    public override string ToString()
    {
        var r = new StringBuilder(string.Format(Inv,
            "a day of {0:0.##} min, the world begins at {1:0.##} h, the weather at {2:0.##} times from {3:0.#} s into the seed's weather",
            dayMinutes, startHour, weatherPace, weatherStart));
        foreach (var kind in WeatherKinds.All)
        {
            string said = kind.Say(this);
            if (!string.IsNullOrEmpty(said)) r.Append(", ").Append(said);
        }
        return r.ToString();
    }

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public string ToJson()
    {
        var r = new StringBuilder("{\n");
        r.Append("    \"dayMinutes\": ").Append(Number(dayMinutes)).Append(",\n");
        r.Append("    \"startHour\": ").Append(Number(startHour)).Append(",\n");
        r.Append("    \"weatherPace\": ").Append(Number(weatherPace)).Append(",\n");
        r.Append("    \"weatherStart\": ").Append(weatherStart.ToString("R", Inv));
        foreach (var s in WeatherKinds.Settings) r.Append(",\n    \"").Append(s.name).Append("\": ").Append(Number(this[s]));
        return r.Append("\n}\n").ToString();
    }

    static string Number(float v) => v.ToString("R", Inv);

    public static PaceSettings FromJson(string text, PaceSettings start, out bool any, bool kindsOnly = false)
    {
        var p = start;
        any = false;
        var named = new HashSet<string>();
        foreach (var (name, v) in PaceRecord.Pairs(text))
        {
            if (kindsOnly && WeatherKinds.ByName(name) == null) continue;
            if (p.Set(name, v))
            {
                any = true;
                named.Add(name);
            }
        }
        return p.WithDefaultsBesideNamed(named);
    }

    PaceSettings WithDefaultsBesideNamed(HashSet<string> named)
    {
        var p = this;
        foreach (var kind in WeatherKinds.All)
        {
            bool some = false;
            foreach (var s in kind.Settings) some |= named.Contains(s.name);
            if (!some) continue;
            foreach (var s in kind.Settings)
                if (!named.Contains(s.name)) p[s] = s.byDefault;
        }
        return p;
    }

    public static string Inside(string json, string key) => PaceRecord.Inside(json, key);

    public bool Set(string name, double v)
    {
        switch (name)
        {
            case "dayMinutes": dayMinutes = (float)v; return true;
            case "startHour": startHour = (float)v; return true;
            case "weatherPace": weatherPace = (float)v; return true;
            case "weatherStart": weatherStart = v; return true;
        }
        var s = WeatherKinds.ByName(name);
        if (s == null) return false;
        this[s] = (float)v;
        return true;
    }

    public static PaceSettings FromFlags(IList<string> words, string dash, PaceSettings start, out bool any)
    {
        var p = start;
        any = false;
        for (int i = 0; i < words.Count; i++)
        {
            string w = words[i];
            if (!w.StartsWith(dash, System.StringComparison.Ordinal) || w.Length <= dash.Length || w[dash.Length] == '-') continue;
            string name = NameOfFlag("-" + w.Substring(dash.Length));
            if (i + 1 >= words.Count || !double.TryParse(words[i + 1], NumberStyles.Float, Inv, out double v))
            {
                v = WeatherKinds.ByName(name)?.bare ?? double.NaN;
                if (double.IsNaN(v)) continue;
            }
            any |= p.Set(name, v);
        }
        return p;
    }

    static string NameOfFlag(string flag)
    {
        switch (flag)
        {
            case "-day-minutes": return "dayMinutes";
            case "-start-hour": return "startHour";
            case "-weather-pace": return "weatherPace";
            case "-weather-start": return "weatherStart";
        }
        var s = WeatherKinds.ByFlag(flag);
        return s != null ? s.name : "";
    }

    public PaceRecord Record => new() { dayMinutes = dayMinutes, startHour = startHour, weatherPace = weatherPace, weatherStart = weatherStart };

    public static PaceSettings Of(PaceRecord r, List<PaceRecord.Named> kept)
    {
        var p = new PaceSettings { dayMinutes = r.dayMinutes, startHour = r.startHour, weatherPace = r.weatherPace, weatherStart = r.weatherStart }.WithKept(kept);
        if (p.KindGiven(Storms.Weather) && (kept == null || !kept.Exists(n => n.name == WorldRadius.Km.name))) p[WorldRadius.Km] = WorldShapes.EarthKm;
        return p;
    }

    public List<PaceRecord.Named> Kept()
    {
        var list = new List<PaceRecord.Named>();
        foreach (var s in WeatherKinds.Settings) list.Add(new PaceRecord.Named { name = s.name, value = this[s] });
        return list;
    }

    public PaceSettings WithKept(List<PaceRecord.Named> kept)
    {
        var p = this;
        if (kept == null) return p;
        var named = new HashSet<string>();
        foreach (var n in kept)
        {
            var s = WeatherKinds.ByName(n.name);
            if (s == null) continue;
            p[s] = n.value;
            named.Add(n.name);
        }
        return p.WithDefaultsBesideNamed(named);
    }
}

[System.Serializable]
public struct WeatherDials : System.IEquatable<WeatherDials>
{
    public const int Count = 72;
    public Four q0, q1, q2, q3, q4, q5, q6, q7, q8, q9, q10, q11, q12, q13, q14, q15, q16, q17;

    public float this[int i]
    {
        get
        {
            if ((uint)i >= Count) throw new System.IndexOutOfRangeException();
            switch (i >> 2)
            {
                case 0: return q0[i & 3];
                case 1: return q1[i & 3];
                case 2: return q2[i & 3];
                case 3: return q3[i & 3];
                case 4: return q4[i & 3];
                case 5: return q5[i & 3];
                case 6: return q6[i & 3];
                case 7: return q7[i & 3];
                case 8: return q8[i & 3];
                case 9: return q9[i & 3];
                case 10: return q10[i & 3];
                case 11: return q11[i & 3];
                case 12: return q12[i & 3];
                case 13: return q13[i & 3];
                case 14: return q14[i & 3];
                case 15: return q15[i & 3];
                case 16: return q16[i & 3];
                default: return q17[i & 3];
            }
        }
        set
        {
            if ((uint)i >= Count) throw new System.IndexOutOfRangeException();
            switch (i >> 2)
            {
                case 0: q0[i & 3] = value; break;
                case 1: q1[i & 3] = value; break;
                case 2: q2[i & 3] = value; break;
                case 3: q3[i & 3] = value; break;
                case 4: q4[i & 3] = value; break;
                case 5: q5[i & 3] = value; break;
                case 6: q6[i & 3] = value; break;
                case 7: q7[i & 3] = value; break;
                case 8: q8[i & 3] = value; break;
                case 9: q9[i & 3] = value; break;
                case 10: q10[i & 3] = value; break;
                case 11: q11[i & 3] = value; break;
                case 12: q12[i & 3] = value; break;
                case 13: q13[i & 3] = value; break;
                case 14: q14[i & 3] = value; break;
                case 15: q15[i & 3] = value; break;
                case 16: q16[i & 3] = value; break;
                default: q17[i & 3] = value; break;
            }
        }
    }

    public bool Equals(WeatherDials o)
    {
        for (int i = 0; i < Count; i++)
            if (this[i] != o[i]) return false;
        return true;
    }

    public override bool Equals(object o) => o is WeatherDials d && Equals(d);

    public override int GetHashCode()
    {
        var h = new System.HashCode();
        for (int i = 0; i < Count; i++) h.Add(this[i]);
        return h.ToHashCode();
    }

    [System.Serializable]
    public struct Four
    {
        public float a, b, c, d;

        public float this[int i]
        {
            get
            {
                switch (i)
                {
                    case 0: return a;
                    case 1: return b;
                    case 2: return c;
                    default: return d;
                }
            }
            set
            {
                switch (i)
                {
                    case 0: a = value; break;
                    case 1: b = value; break;
                    case 2: c = value; break;
                    default: d = value; break;
                }
            }
        }
    }
}

public static partial class Pace
{
    public const float TrackSpread = 0.5f, StormShare = 0f;

    static PaceSettings settings = PaceSettings.Default;

    public static PaceSettings Settings
    {
        get => settings;
        private set
        {
            settings = value;
            WorldShapes.Km = value[WorldRadius.Km];
            SlowSun.Use(value.Sun);
        }
    }

    public static PaceSettings Mine { get; private set; } = PaceSettings.Default;

    public static double DaySeconds => Settings.DaySeconds;

    public static float HourSeconds => (float)(Settings.DaySeconds / 24.0);

    public static double Weather(double world) => Settings.Weather(world);

    public static void Use(PaceSettings p)
    {
        if (!p.Given) return;
        Settings = p.FilledFrom(Settings).Fit();
    }

    public static void UseOfAnotherWorld(PaceSettings p)
    {
        if (!p.Given) return;
        Settings = p.FilledFrom(RuiningStorm.Without(Settings)).Fit();
    }
}
