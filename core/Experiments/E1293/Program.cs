using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1293: would a cold front carrying a broken line of storm discs (StormLine, behind -storm-line) take a crew's day and bunch its storms differently from the storms that come on their own schedule, and could a crew seeing the line from 40, 20 or 10 km steer into one of its lit gaps in time.
public static class Program
{
    const int Seed = 1;
    const double Step = 20.0;
    const float Wet = 0.5f, Crew = 3f, Margin = 500f, Hour = 3600f;
    static readonly float[] Sights = { 40000f, 20000f, 10000f };

    enum Mode { Today, Line, LineOnly }

    static readonly string[] Names = { "today", "line on top", "line only" };

    static void Set(Mode m)
    {
        StormLine.On = m != Mode.Today;
        StormLine.Only = m == Mode.LineOnly;
    }

    static Vector2[] Places()
    {
        var list = new List<Vector2>();
        foreach (float km in new[] { 25f, 50f })
            for (int k = 0; k < 8; k++)
            {
                float a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad;
                list.Add(World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f);
            }
        return list.ToArray();
    }

    sealed class Spells
    {
        public long wet, samples, lineWet;
        public List<double> clear = new(), rain = new();
        public int mostInHour, onsets;
        public double span;
    }

    static Spells Rain(Mode mode, Vector2[] places, double from, double span)
    {
        Set(mode);
        var pace = PaceSettings.Default;
        var each = new Spells[places.Length];
        Parallel.For(0, places.Length, p =>
        {
            var s = new WeatherCells.Systems();
            var at = places[p];
            var r = new Spells { span = span };
            var onsetsAt = new List<double>();
            bool was = false;
            double began = double.NaN, ended = double.NaN;
            for (double t = from; t < from + span; t += Step)
            {
                WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
                bool wet = WeatherCells.StormAt(at, s) >= Wet;
                r.samples++;
                if (wet) r.wet++;
                if (wet && s.line != null && StormLine.StormAt(at, s) >= Wet) r.lineWet++;
                if (wet && !was)
                {
                    onsetsAt.Add(t);
                    if (!double.IsNaN(ended)) r.clear.Add(t - ended);
                    began = t;
                }
                if (!wet && was)
                {
                    ended = t;
                    r.rain.Add(t - began);
                }
                was = wet;
            }
            r.onsets = onsetsAt.Count;
            for (int i = 0, j = 0; i < onsetsAt.Count; i++)
            {
                while (onsetsAt[i] - onsetsAt[j] >= Hour) j++;
                r.mostInHour = Math.Max(r.mostInHour, i - j + 1);
            }
            each[p] = r;
        });
        var all = new Spells { span = span * places.Length };
        foreach (var r in each)
        {
            all.wet += r.wet;
            all.samples += r.samples;
            all.lineWet += r.lineWet;
            all.clear.AddRange(r.clear);
            all.rain.AddRange(r.rain);
            all.onsets += r.onsets;
            all.mostInHour = Math.Max(all.mostInHour, r.mostInHour);
        }
        return all;
    }

    sealed class Meeting
    {
        public float sight, needed, width, degrees, arrives, yaw, closing;
        public bool inWay, dry, roundEnd;
        public double t;
        public Vector2 place;
        public int discs;
    }

    static List<Meeting> Meetings(Vector2[] places, double from, double span)
    {
        Set(Mode.Line);
        var pace = PaceSettings.Default;
        var found = new List<Meeting>[places.Length];
        Parallel.For(0, places.Length, p =>
        {
            var s = new WeatherCells.Systems();
            var at = places[p];
            var list = new List<Meeting>();
            double step = 30.0;
            for (double t = from; t < from + span; t += step)
            {
                WeatherCells.Now(Seed, pace.Weather(t), pace, at, s, 50000f);
                var line = s.line;
                float closing = WeatherCells.SystemSpeed;
                for (int b = 0; b < line.bandCount; b++)
                {
                    var band = line.bands[b];
                    if (band.count == 0) continue;
                    float v = closing * Vector2.Dot(s.ahead, band.across);
                    float d = StormLine.Across(band, at, out float sc) - StormLine.Ahead;
                    if (sc < 0f || sc > WeatherCells.FrontLength) continue;
                    foreach (float sight in Sights)
                    {
                        if (d < sight || d >= sight + v * (float)step) continue;
                        list.Add(Judge(line, band, sc, d, v, sight, t, at));
                    }
                }
            }
            found[p] = list;
        });
        return found.SelectMany(x => x).ToList();
    }

    static Meeting Judge(StormLine.Laid line, StormLine.Band band, float sc, float d, float v, float sight, double t, Vector2 at)
    {
        var free = new List<(float lo, float hi)>();
        float last = float.NegativeInfinity;
        int wet = 0;
        for (int i = band.first; i < band.first + band.count; i++)
        {
            var disc = line.discs[i];
            if (disc.storm < Wet) continue;
            float r = Storms.Radius(disc.size) + Storms.RainEdge;
            free.Add((last, line.alongAt[i] - r));
            last = line.alongAt[i] + r;
            wet++;
        }
        free.Add((last, float.PositiveInfinity));
        var m = new Meeting { sight = sight, t = t, place = at, discs = wet, arrives = d / v, closing = v, yaw = (Mathf.Atan2(-band.across.x, -band.across.y) * Mathf.Rad2Deg + 360f) % 360f };
        float best = float.MaxValue;
        (float lo, float hi) pick = (0f, 0f);
        foreach (var f in free)
        {
            if (f.hi - f.lo < 2f * Margin) continue;
            float need = sc < f.lo + Margin ? f.lo + Margin - sc : sc > f.hi - Margin ? sc - (f.hi - Margin) : 0f;
            if (need < best)
            {
                best = need;
                pick = f;
            }
        }
        m.inWay = best > 0f;
        m.needed = best;
        m.roundEnd = float.IsInfinity(pick.lo) || float.IsInfinity(pick.hi);
        m.width = m.roundEnd ? float.PositiveInfinity : pick.hi - pick.lo;
        m.degrees = m.roundEnd ? float.PositiveInfinity : 2f * Mathf.Atan(0.5f * m.width / sight) * Mathf.Rad2Deg;
        m.dry = best <= Crew * m.arrives;
        return m;
    }

    static void Map(string path, Vector2 middle, double t, string title)
    {
        const int Side = 480, Head = 24;
        const float Metres = 250f;
        var pace = PaceSettings.Default;
        var modes = new[] { Mode.Today, Mode.Line, Mode.LineOnly };
        var png = new Png(Side * modes.Length, Side + Head);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 16, 20, 26);
        for (int k = 0; k < modes.Length; k++)
        {
            Set(modes[k]);
            var s = new WeatherCells.Systems();
            WeatherCells.Now(Seed, pace.Weather(t), pace, middle, s, 90000f);
            int ox = k * Side;
            Parallel.For(0, Side, py =>
            {
                for (int px = 0; px < Side; px++)
                {
                    var xz = middle + new Vector2((px - Side / 2) * Metres, (Side / 2 - py) * Metres);
                    var l = WeatherCells.At(Seed, xz, Vector2.zero, s).Seen;
                    float cloud = Mathf.Clamp01((l.humidity - 0.45f) * 2f), tops = l.tops, rain = l.storm >= Wet ? 1f : 0f;
                    float r = 28f + 120f * cloud + 90f * tops, g = 44f + 120f * cloud + 90f * tops, b = 60f + 110f * cloud + 80f * tops;
                    if (rain > 0f)
                    {
                        bool line = s.line != null && StormLine.StormAt(xz, s) >= Wet;
                        r = line ? 235f : 40f + 30f * l.size;
                        g = line ? 140f : 70f;
                        b = line ? 40f : 160f;
                    }
                    png.Set(ox + px, Head + py, (byte)Mathf.Clamp(r, 0f, 255f), (byte)Mathf.Clamp(g, 0f, 255f), (byte)Mathf.Clamp(b, 0f, 255f));
                }
            });
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = -3; dx <= 3; dx++) png.Set(ox + Side / 2 + dx, Head + Side / 2 + dy, 230, 60, 50);
            for (int ring = 1; ring <= 2; ring++)
                for (int a = 0; a < 720; a++)
                {
                    float rr = ring * 20000f / Metres, an = a * Mathf.PI / 360f;
                    png.Set(ox + Side / 2 + (int)(Mathf.Cos(an) * rr), Head + Side / 2 + (int)(Mathf.Sin(an) * rr), 200, 200, 120);
                }
            Font.Write(png, ox + 6, 6, $"{Names[(int)modes[k]]}  {title}", 2, 230, 230, 230);
        }
        Set(Mode.Today);
        png.Save(path);
    }

    static string Km(double metres) => (metres / 1000.0).ToString("0.0", CultureInfo.InvariantCulture);

    static string Min(double seconds) => (seconds / 60.0).ToString("0.0", CultureInfo.InvariantCulture);

    static double Pct(IList<double> xs, double p) => xs.Count == 0 ? 0 : xs.OrderBy(x => x).ElementAt(Math.Min(xs.Count - 1, (int)(p * xs.Count)));

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1293-storm-line";
        int days = args.Length > 1 ? int.Parse(args[1]) : 60;
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        var places = Places();
        double from = Storms.QuietSeconds(pace) + 600.0, span = days * pace.DaySeconds;
        var o = new List<string>
        {
            $"# Experiment #1293's numbers: seed {Seed}, {places.Length} open-sea places 25 and 50 km round home, {days} days of the pace ({span / 3600.0:0.0} hours of play each), sampled every {Step} s; under rain where the storm there is {Wet} or more",
            "",
            "| | under rain | minutes a 20-minute day | from the line | spells an hour | a spell, median | longest clear spell | median clear spell | most storms in an hour |",
            "|---|---|---|---|---|---|---|---|---|",
        };
        foreach (var mode in new[] { Mode.Today, Mode.Line, Mode.LineOnly })
        {
            var r = Rain(mode, places, from, span);
            double share = r.wet / (double)r.samples;
            o.Add($"| {Names[(int)mode]} | {share:P1} | {share * pace.DaySeconds / 60.0:0.0} | {(r.wet > 0 ? r.lineWet / (double)r.wet : 0):P0} | {r.onsets / (r.span / 3600.0):0.00} | {Min(Pct(r.rain, 0.5))} min | {Min(r.clear.Count > 0 ? r.clear.Max() : 0)} min | {Min(Pct(r.clear, 0.5))} min | {r.mostInHour} |");
            Console.WriteLine(o[^1]);
        }
        var meetings = Meetings(places, from, span);
        o.Add("");
        o.Add($"## A line seen coming: {meetings.Count} times a front with storms on it came toward one of the places, judged as it stood 40, 20 and 10 km off; a crew steering across it at {Crew} m/s until it arrives, needing {Margin} m clear of a disc's rain");
        o.Add("");
        o.Add("| seen from | times | arrives in, median | in a disc's way | of those, clear by steering | a gap's width, median | its angle, median | gaps under 3 degrees | way out round an end |");
        o.Add("|---|---|---|---|---|---|---|---|---|");
        foreach (float sight in Sights)
        {
            var m = meetings.Where(x => x.sight == sight).ToList();
            if (m.Count == 0) continue;
            var inWay = m.Where(x => x.inWay).ToList();
            var gaps = m.Where(x => !x.roundEnd).ToList();
            o.Add($"| {sight / 1000f:0} km | {m.Count} | {Min(Pct(m.Select(x => (double)x.arrives).ToList(), 0.5))} min | {inWay.Count / (double)m.Count:P0} | {(inWay.Count > 0 ? inWay.Count(x => x.dry) / (double)inWay.Count : 0):P0} | {Km(Pct(gaps.Select(x => (double)x.width).ToList(), 0.5))} km | {Pct(gaps.Select(x => (double)x.degrees).ToList(), 0.5):0.0} deg | {(gaps.Count > 0 ? gaps.Count(x => x.degrees < 3f) / (double)gaps.Count : 0):P0} | {(m.Count > 0 ? m.Count(x => x.roundEnd) / (double)m.Count : 0):P0} |");
            Console.WriteLine(o[^1]);
        }
        var shown = meetings.Where(x => x.sight == 20000f && x.discs >= 3 && x.inWay).OrderBy(x => x.t).FirstOrDefault();
        if (shown != null)
        {
            Map(Path.Combine(folder, "map-20km.png"), shown.place, shown.t, $"t {shown.t:0} s, the line 20 km off");
            Map(Path.Combine(folder, "map-arrives.png"), shown.place, shown.t + shown.arrives, $"t {shown.t + shown.arrives:0} s, the line arrived");
            o.Add("");
            foreach (float km in new[] { 40f, 20f, 10f, 0f })
            {
                double when = shown.t + (20000f - km * 1000f) / shown.closing;
                o.Add($"View from the seed's weather, the line {km:0} km off: place xyz:{shown.place.x:0},1.7,{shown.place.y:0} yaw {shown.yaw:0}, -weather-start {when - 2400.0:0}");
            }
            o.Add($"Maps: `map-20km.png` and `map-arrives.png`, 120 km square round ({shown.place.x:0}, {shown.place.y:0}) at {shown.t:0} s and {shown.t + shown.arrives:0} s of the weather; rings at 20 and 40 km; blue is the storms' rain on their own schedule, orange the line's.");
        }
        File.WriteAllLines(Path.Combine(folder, "numbers.md"), o);
        Console.WriteLine($"wrote {Path.Combine(folder, "numbers.md")}");
    }
}
