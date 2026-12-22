using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1328: would a storm's swell whose sets tell its distance (each band a few nearby periods whose spread narrows with distance, StormSwellTrial) let a crew judge from the swell alone how far off a storm is, where today's two one-period bands beat into the same sets at any distance.
public static class Program
{
    const int Seed = 1, StormsTried = 4, BeatWaves = 3;
    const float Beat = 48f, WhatIfShorter = 0.4f, Dt = 0.25f, Ripple = 0.1f, Minutes = 60f, LiveMinutes = 30f;
    static readonly float[] Kms = { 5f, 15f, 30f, 50f };

    enum Kind { Today, Trial }

    sealed class Wave
    {
        public Vector2 toward;
        public float k, omega, a, phase;
        public int band;
    }

    sealed class At
    {
        public Vector2 place;
        public double clock;
        public float[] height = new float[StormSwell.Bands], distance = new float[StormSwell.Bands];
        public Vector2[] toward = new Vector2[StormSwell.Bands], from = new Vector2[StormSwell.Bands];
    }

    sealed class Sets
    {
        public int waves;
        public float setWaves, lullWaves, lullSeconds, period, periodSpread, lowOverHigh, slowSetWaves, slowLullSeconds, swellSeconds, quietSeconds, depth;
        public bool none;
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string outDir = args.Length > 0 ? args[0] : "docs/research/experiments/1328-swell-tells-distance";
        Directory.CreateDirectory(outDir);
        var storms = Picked();
        var sb = new StringBuilder();
        sb.AppendLine($"storms tried: {storms.Count}");
        foreach (var r in storms) sb.AppendLine($"  key {r.key} size {r.size:0.00} speed {r.speed:0.0} m/s over {r.over:0} s");
        sb.AppendLine();
        sb.AppendLine("spread of the trial's periods (share of the band's period either side) by distance:");
        foreach (var km in Kms)
        {
            float s = StormSwellTrial.Spread(km * 1000f);
            sb.AppendLine($"  {km,3} km: {s:0.000}  16 s band {StormSwell.BandPeriod[0] / (1f + s):0.0}..{StormSwell.BandPeriod[0] / (1f - s):0.0} s, 12 s band {StormSwell.BandPeriod[1] / (1f + s):0.0}..{StormSwell.BandPeriod[1] / (1f - s):0.0} s");
        }
        sb.AppendLine();

        foreach (var (firstHour, shorter) in new[] { (true, 1f), (false, 1f), (false, WhatIfShorter) })
        {
            sb.AppendLine(firstHour ? "THE FIRST HOUR: only the 16 s band has come (frozen heights, 60 min, mean of the storms)" : shorter < 1f ? $"WHAT IF the 12 s band were {WhatIfShorter} of its height (not the trial's rule; frozen heights, 60 min)" : "BOTH BANDS (frozen heights, 60 min, mean of the storms)");
            sb.AppendLine("  km | today: set waves, lull waves, lull s, period s (spread) | trial: set waves, lull waves, lull s, period s (spread) | trial lowest/highest wave");
            foreach (var km in Kms)
            {
                var acc = new List<Sets>[2] { new(), new() };
                foreach (var r in storms)
                {
                    var at = Find(r, km);
                    at.height[1] *= shorter;
                    foreach (Kind kind in new[] { Kind.Today, Kind.Trial })
                        acc[(int)kind].Add(Count(Series(Waves(kind, r.key, at, firstHour ? 1 : 2), at.place, 0.0, Minutes * 60f), Dt));
                }
                sb.AppendLine($"  {km,3} | {Line(acc[0])} | {Line(acc[1])} | {acc[1].Average(x => x.lowOverHigh):0.00}");
            }
            sb.AppendLine();
        }

        sb.AppendLine("LIVE: the storm moving, its bands' heights and ways worked out again every step, 30 min round its time overhead, beside its track (storm 1)");
        sb.AppendLine("  km | today: set waves, lull waves, lull s | trial: set waves, lull waves, lull s");
        var main = storms[0];
        foreach (var km in Kms)
        {
            var today = Count(Live(Kind.Today, main, km, LiveMinutes * 60f, out _), Dt);
            var trial = Count(Live(Kind.Trial, main, km, LiveMinutes * 60f, out _), Dt);
            sb.AppendLine($"  {km,3} | {Short(today)} | {Short(trial)}");
        }
        sb.AppendLine();

        sb.AppendLine("A PLACE AHEAD OF A MOVING STORM through its whole swell, both bands as the game adds them: 30 min windows every 10 min (storm 2)");
        var moving = storms.First(x => x.speed > 0f);
        foreach (var ahead in new[] { 15f, 40f })
        {
            var place = Storms.Along(moving, moving.overheadAt, out _) + moving.way * ahead * 1000f;
            sb.AppendLine($"  {ahead} km ahead of where it stands overhead | minutes from its birth to the window's start, storm km at its middle, 16 s m, 12 s m | today: set waves, lull s | trial: set waves, lull s");
            double born = moving.overheadAt - StormSwell.RaisedBefore;
            for (double from = born; from < moving.overheadAt + moving.over + StormSwell.DiesAfter; from += 600.0)
            {
                var mid = Find(moving, 0f, from + 900.0, place);
                if (mid.height[0] < 1e-3f) continue;
                float storm = (place - Storms.Along(moving, from + 900.0, out _)).magnitude / 1000f;
                var today = Count(Window(Kind.Today, moving, place, from, 1800f), Dt);
                var trial = Count(Window(Kind.Trial, moving, place, from, 1800f), Dt);
                sb.AppendLine($"    {(from - born) / 60.0,4:0}, {storm,5:0.0}, {mid.height[0],5:0.00}, {mid.height[1],5:0.00} | {Short(today)} | {Short(trial)}");
            }
        }
        sb.AppendLine();

        sb.AppendLine("ENERGY: significant height (4 x the spread of the height) of each band alone, 60 min, today against trial, mean of the storms");
        foreach (var km in Kms)
        {
            var line = new StringBuilder($"  {km,3} km:");
            for (int band = 0; band < StormSwell.Bands; band++)
            {
                double t = 0, n = 0;
                foreach (var r in storms)
                {
                    var at = Find(r, km);
                    t += Hs(Series(Waves(Kind.Today, r.key, at, 2).Where(w => w.band == band).ToList(), at.place, 0.0, Minutes * 60f));
                    n += Hs(Series(Waves(Kind.Trial, r.key, at, 2).Where(w => w.band == band).ToList(), at.place, 0.0, Minutes * 60f));
                }
                line.Append($"  {StormSwell.BandPeriod[band]:0} s band today {t / storms.Count:0.000} m, trial {n / storms.Count:0.000} m ({n / t:0.000})");
            }
            sb.AppendLine(line.ToString());
        }

        File.WriteAllText(Path.Combine(outDir, "numbers.txt"), sb.ToString());
        Console.Write(sb.ToString());
        DrawSeries(main, outDir, false);
        DrawSeries(main, outDir, true);
        DrawField(main, outDir);
        return 0;
    }

    static List<Storms.Raised> Picked()
    {
        var pace = PaceSettings.Default;
        pace[Storms.HomeShare] = 1f;
        var found = new List<Storms.Raised>();
        Storms.Raising(Seed, 10 * 3600.0, pace, World.HomeCentre + new Vector2(80000f, 0f), 60000f, 6 * 3600.0, 6 * 3600.0, found);
        return found.OrderByDescending(r => r.size).ThenBy(r => r.key).Take(StormsTried).ToList();
    }

    static At Find(in Storms.Raised r, float km, double clock = double.NaN, Vector2? place = null)
    {
        double when = double.IsNaN(clock) ? r.overheadAt : clock;
        var at = new At { clock = when, place = place ?? Beside(r, km) };
        for (int band = 0; band < StormSwell.Bands; band++)
        {
            at.height[band] = StormSwell.Band(r, at.place, when, band, out at.toward[band], out at.from[band]);
            at.distance[band] = (at.place - at.from[band]).magnitude;
        }
        return at;
    }

    static Vector2 Beside(in Storms.Raised r, float km)
    {
        var storm = Storms.Along(r, r.overheadAt, out _);
        return storm + new Vector2(-r.way.y, r.way.x) * km * 1000f;
    }

    static List<Wave> Waves(Kind kind, int key, At at, int bands)
    {
        var list = new List<Wave>();
        for (int band = 0; band < bands; band++)
        {
            if (at.height[band] < 1e-4f) continue;
            if (kind == Kind.Today)
            {
                float length = StormSwell.Length(StormSwell.BandPeriod[band]);
                double k = 2.0 * Math.PI / length, p = StormSwell.Phase(key, band) + k * ((double)at.toward[band].x * at.from[band].x + (double)at.toward[band].y * at.from[band].y);
                p -= Math.Floor(p / (2.0 * Math.PI)) * (2.0 * Math.PI);
                list.Add(Make(at.toward[band], length, 0.5f * at.height[band], (float)p, band));
            }
            else
                for (int part = 0; part < StormSwellTrial.Parts; part++)
                {
                    var w = StormSwellTrial.Wave(key, band, at.toward[band], at.from[band], at.height[band], at.distance[band], part);
                    list.Add(Make(w.toward, w.length, w.a, w.phase, band));
                }
        }
        return list;
    }

    static Wave Make(Vector2 toward, float length, float a, float phase, int band)
    {
        float k = 2f * Mathf.PI / length;
        return new Wave { toward = toward, k = k, omega = Mathf.Sqrt(StormSwell.Gravity * k), a = a, phase = phase, band = band };
    }

    static float Height(List<Wave> waves, Vector2 x, double t)
    {
        double h = 0;
        foreach (var w in waves) h += w.a * Math.Sin(w.k * ((double)w.toward.x * x.x + (double)w.toward.y * x.y) - w.omega * t - w.phase);
        return (float)h;
    }

    static float[] Series(List<Wave> waves, Vector2 place, double from, float seconds)
    {
        int n = (int)(seconds / Dt);
        var s = new float[n];
        for (int i = 0; i < n; i++) s[i] = Height(waves, place, from + i * (double)Dt);
        return s;
    }

    static float[] Live(Kind kind, in Storms.Raised r, float km, float seconds, out float[] near)
    {
        int n = (int)(seconds / Dt), every = (int)(1f / Dt);
        var s = new float[n];
        near = new float[n];
        var place = Beside(r, km);
        double start = r.overheadAt - 0.5 * seconds;
        List<Wave> waves = null;
        for (int i = 0; i < n; i++)
        {
            double t = start + i * (double)Dt;
            if (i % every == 0) waves = Waves(kind, r.key, Find(r, km, t, place), 2);
            s[i] = Height(waves, place, t);
        }
        return s;
    }

    static float[] Window(Kind kind, in Storms.Raised r, Vector2 place, double start, float seconds)
    {
        int n = (int)(seconds / Dt), every = (int)(1f / Dt);
        var s = new float[n];
        List<Wave> waves = null;
        for (int i = 0; i < n; i++)
        {
            double t = start + i * (double)Dt;
            if (i % every == 0) waves = Waves(kind, r.key, Find(r, 0f, t, place), 2);
            s[i] = Height(waves, place, t);
        }
        return s;
    }

    static float Hs(float[] s)
    {
        double sum = 0, sq = 0;
        foreach (var v in s) { sum += v; sq += v * (double)v; }
        double mean = sum / s.Length;
        return (float)(4.0 * Math.Sqrt(Math.Max(0.0, sq / s.Length - mean * mean)));
    }

    static Sets Count(float[] series, float dt)
    {
        var (heights, periods) = Crests(series, dt, Ripple * Hs(series));
        var result = new Sets { waves = heights.Count };
        if (heights.Count < 3) return result;
        float mean = heights.Average(), lo = heights.Min(), hi = heights.Max();
        result.period = periods.Average();
        float pm = result.period;
        result.periodSpread = (float)Math.Sqrt(periods.Average(p => (p - pm) * (p - pm)));
        result.lowOverHigh = lo / hi;
        if (hi - lo < 0.05f * mean)
        {
            result.none = true;
            Spells(series, dt, result);
            return result;
        }
        var runs = Runs(heights, periods, mean);
        result.setWaves = runs.setWaves;
        result.lullWaves = runs.lullWaves;
        result.lullSeconds = runs.lullSeconds;
        var smooth = new List<float>();
        for (int i = 0; i + BeatWaves <= heights.Count; i++) smooth.Add(heights.Skip(i).Take(BeatWaves).Average());
        var slow = Runs(smooth, periods.Skip(BeatWaves / 2).Take(smooth.Count).ToList(), smooth.Average());
        result.slowSetWaves = slow.setWaves;
        result.slowLullSeconds = slow.lullSeconds;
        Spells(series, dt, result);
        return result;
    }

    static void Spells(float[] series, float dt, Sets into)
    {
        int half = (int)(0.5f * Beat / dt), n = series.Length;
        var sq = new double[n + 1];
        for (int i = 0; i < n; i++) sq[i + 1] = sq[i] + series[i] * (double)series[i];
        var env = new List<float>();
        for (int i = half; i + half < n; i++) env.Add((float)Math.Sqrt((sq[i + half] - sq[i - half]) / (2 * half)));
        float mean = env.Average(), lo = env.Min(), hi = env.Max();
        into.depth = (hi - lo) / mean;
        if (into.depth < 0.2f) return;
        var spells = new List<(bool high, int length)>();
        int start = 0;
        for (int i = 1; i <= env.Count; i++)
            if (i == env.Count || (env[i] > mean) != (env[start] > mean))
            {
                spells.Add((env[start] > mean, i - start));
                start = i;
            }
        var inner = spells.Skip(1).Take(Math.Max(0, spells.Count - 2)).ToList();
        var highs = inner.Where(x => x.high).ToList();
        var lows = inner.Where(x => !x.high).ToList();
        into.swellSeconds = highs.Count > 0 ? (float)highs.Average(x => x.length) * dt : 0f;
        into.quietSeconds = lows.Count > 0 ? (float)lows.Average(x => x.length) * dt : 0f;
    }

    static (List<float> heights, List<float> periods) Crests(float[] series, float dt, float ripple)
    {
        var heights = new List<float>();
        var periods = new List<float>();
        int last = -1;
        bool below = series.Length > 0 && series[0] < -0.5f * ripple;
        float high = float.MinValue, low = float.MaxValue;
        for (int t = 1; t < series.Length; t++)
        {
            high = Mathf.Max(high, series[t]);
            low = Mathf.Min(low, series[t]);
            if (series[t] < -0.5f * ripple) below = true;
            if (below && series[t - 1] < 0.5f * ripple && series[t] >= 0.5f * ripple)
            {
                if (last >= 0)
                {
                    heights.Add(high - low);
                    periods.Add((t - last) * dt);
                }
                last = t;
                below = false;
                high = float.MinValue;
                low = float.MaxValue;
            }
        }
        return (heights, periods);
    }

    static (float setWaves, float lullWaves, float lullSeconds) Runs(List<float> run, List<float> times, float over)
    {
        int sets = 0, inSets = 0, lulls = 0, inLulls = 0;
        float lullTime = 0f;
        int start = 0;
        while (start < run.Count && run[start] > over) start++;
        while (start < run.Count && run[start] <= over) start++;
        int i = start;
        while (i < run.Count)
        {
            bool high = run[i] > over;
            int j = i;
            float span = 0f;
            while (j < run.Count && (run[j] > over) == high)
            {
                span += times[j];
                j++;
            }
            if (j >= run.Count) break;
            if (high)
            {
                sets++;
                inSets += j - i;
            }
            else
            {
                lulls++;
                inLulls += j - i;
                lullTime += span;
            }
            i = j;
        }
        return (sets > 0 ? inSets / (float)sets : 0f, lulls > 0 ? inLulls / (float)lulls : 0f, lulls > 0 ? lullTime / lulls : 0f);
    }

    static string Line(List<Sets> s)
    {
        if (s.All(x => x.none)) return $"no sets, every wave alike     , {s.Average(x => x.period),4:0.0} ({s.Average(x => x.periodSpread):0.0}) {Felt(s)}";
        var real = s.Where(x => !x.none).ToList();
        return $"{real.Average(x => x.setWaves),4:0.0}, {real.Average(x => x.lullWaves),4:0.0}, {real.Average(x => x.lullSeconds),4:0}, {s.Average(x => x.period),4:0.0} ({s.Average(x => x.periodSpread):0.0}) [beat-smoothed {real.Average(x => x.slowSetWaves),4:0.0} waves, lull {real.Average(x => x.slowLullSeconds),4:0} s] {Felt(s)}";
    }

    static string Felt(List<Sets> s) => s.All(x => x.depth < 0.2f) ? $"{{over a beat: steady, depth {s.Average(x => x.depth):0.00}}}" : $"{{over a beat: high {s.Where(x => x.depth >= 0.2f).Average(x => x.swellSeconds),4:0} s, quiet {s.Where(x => x.depth >= 0.2f).Average(x => x.quietSeconds),4:0} s, depth {s.Average(x => x.depth):0.00}}}";

    static string Short(Sets s) => (s.none ? "no sets          " : $"{s.setWaves,4:0.0}, {s.lullWaves,4:0.0}, {s.lullSeconds,4:0}") + (s.depth < 0.2f ? "  {over a beat: steady}" : $"  {{over a beat: high {s.swellSeconds,3:0} s, quiet {s.quietSeconds,3:0} s}}");

    static void DrawSeries(in Storms.Raised r, string outDir, bool firstHour)
    {
        const int Seconds = 1200, Row = 150, Head = 28, Left = 10;
        var rows = new List<(string label, float[] s)>();
        foreach (var km in new[] { Kms[0], Kms[^1] })
        {
            var at = Find(r, km);
            foreach (Kind kind in new[] { Kind.Today, Kind.Trial })
                rows.Add(($"{km:0} KM FROM THE STORM  {(kind == Kind.Today ? "TODAY" : "TRIAL")}", Series(Waves(kind, r.key, at, firstHour ? 1 : 2), at.place, 0.0, Seconds)));
        }
        var png = new Png(Seconds + 2 * Left, Head + rows.Count * (Row + Head));
        Fill(png, 0, 0, png.width, png.height, 250, 250, 248);
        Font.Write(png, Left, 8, firstHour ? "HEIGHT AT A POINT  20 MIN  ONLY THE 16 S BAND (THE FIRST HOUR)" : "HEIGHT AT A POINT  20 MIN  BOTH BANDS", 2, 30, 30, 30);
        for (int k = 0; k < rows.Count; k++)
        {
            int top = Head + k * (Row + Head);
            float scale = 1.1f * Math.Max(rows[k & ~1].s.Max(Math.Abs), rows[k | 1].s.Max(Math.Abs));
            Font.Write(png, Left, top + 8, rows[k].label + $"  SCALE +-{scale:0.00} M", 2, 30, 30, 30);
            int mid = top + Head + Row / 2;
            for (int x = 0; x < Seconds; x++) png.Set(Left + x, mid, 200, 200, 200);
            for (int m = 0; m <= Seconds / 60; m++)
                for (int y = top + Head; y < top + Head + Row; y += 3) png.Set(Left + m * 60, y, 220, 220, 220);
            int per = (int)(1f / Dt);
            bool trial = (k & 1) == 1;
            for (int x = 0; x < Seconds; x++)
            {
                float lo = float.MaxValue, hi = float.MinValue;
                for (int i = x * per; i < Math.Min((x + 1) * per + 1, rows[k].s.Length); i++)
                {
                    lo = Math.Min(lo, rows[k].s[i]);
                    hi = Math.Max(hi, rows[k].s[i]);
                }
                int y0 = mid - (int)(hi / scale * Row / 2), y1 = mid - (int)(lo / scale * Row / 2);
                for (int y = y0; y <= y1; y++) png.Set(Left + x, y, trial ? (byte)200 : (byte)30, trial ? (byte)80 : (byte)90, trial ? (byte)30 : (byte)170);
            }
        }
        png.Save(Path.Combine(outDir, firstHour ? "series-first-hour.png" : "series-both-bands.png"));
    }

    static void DrawField(in Storms.Raised r, string outDir)
    {
        const int Side = 500, Head = 28;
        const float Metres = 12f;
        var png = new Png(2 * Side + 30, 2 * (Side + Head) + Head + 10);
        Fill(png, 0, 0, png.width, png.height, 250, 250, 248);
        Font.Write(png, 10, 8, $"THE SWELL FROM ABOVE  {Side * Metres / 1000f:0} KM SQUARE  RUNNING LEFT TO RIGHT  SHADE BY HEIGHT OVER EACH PICTURE S OWN SIGNIFICANT HEIGHT", 2, 30, 30, 30);
        int row = 0;
        foreach (var km in new[] { Kms[0], Kms[^1] })
        {
            var at = Find(r, km);
            int col = 0;
            foreach (Kind kind in new[] { Kind.Today, Kind.Trial })
            {
                var waves = Waves(kind, r.key, at, 2);
                var along = at.toward[0];
                var across = new Vector2(-along.y, along.x);
                var field = new float[Side * Side];
                for (int y = 0; y < Side; y++)
                    for (int x = 0; x < Side; x++)
                    {
                        var p = at.place + along * ((x - Side / 2) * Metres) + across * ((y - Side / 2) * Metres);
                        field[y * Side + x] = Height(waves, p, 0.0);
                    }
                float hs = Hs(field);
                int ox = 10 + col * (Side + 10), oy = Head + 10 + row * (Side + Head);
                Font.Write(png, ox, oy + 6, $"{km:0} KM  {(kind == Kind.Today ? "TODAY" : "TRIAL")}  HS {hs:0.00} M", 2, 30, 30, 30);
                for (int y = 0; y < Side; y++)
                    for (int x = 0; x < Side; x++)
                    {
                        float v = Mathf.Clamp01(0.5f + field[y * Side + x] / hs);
                        png.Set(ox + x, oy + Head + y, (byte)(20 + 200 * v), (byte)(50 + 190 * v), (byte)(90 + 160 * v));
                    }
                col++;
            }
            row++;
        }
        png.Save(Path.Combine(outDir, "field-near-far.png"));
    }

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }
}
