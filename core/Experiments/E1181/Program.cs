using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1181: would gusts placed by the heaped clouds overhead let a crew read the next gust by the cloud coming up from windward? Sails ten minutes at a time under the game's own fair-weather clouds and measures how the wind felt follows the cloud overhead, today and with the trial, how long before a gust its cloud can be picked out, whether the cloud's shadow comes with it, and whether the clouds come from where the wind does. Run: dotnet run -c Release --project core/Experiments/E1181 -- <folder>.
public static class Program
{
    const float Step = 2f, Minutes = 10f, Gusts = 0.15f;
    static readonly int Samples = (int)(Minutes * 60f / Step);
    static readonly float[] Damps = { 0.35f, 0.5f, 0.65f, 0.8f };
    static readonly (string name, float speed)[] Boats = { ("raft", 2.5f), ("ship", 4.7f) };

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        using var file = new StreamWriter(Path.Combine(folder, "numbers.md")) { NewLine = "\n", AutoFlush = true };
        foreach (var l in Follows().Append("").Concat(Shadows()).Append("").Concat(FromWindward()))
        {
            file.WriteLine(l);
            Console.WriteLine(l);
        }
        Trace(folder);
    }

    sealed class Sail
    {
        public float[] cover = new float[Samples], today = new float[Samples], trial = new float[Samples], ahead60 = new float[Samples], ahead120 = new float[Samples];
    }

    static Sail Take(int seed, int k, float damp, float speed)
    {
        var s = new Sail();
        double start = 1200.0 + k * 977.0;
        float a = Seeded.Unit(seed, 1181, k) * 2f * Mathf.PI;
        var from = new Vector2((Seeded.Unit(seed, 1182, k) - 0.5f) * 80000f, (Seeded.Unit(seed, 1183, k) - 0.5f) * 80000f);
        var going = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed;
        var gusts = new WindGusts();
        for (int i = 0; i < Samples; i++)
        {
            double t = start + i * Step;
            var p = from + going * (i * Step);
            gusts.Set(seed, t);
            float seeded = gusts.At(new Vector3(p.x, 0f, p.y), Gusts);
            s.cover[i] = CloudGustTrial.Cover(seed, t, p, damp);
            s.today[i] = seeded;
            s.trial[i] = CloudGustTrial.Gust(seeded, CloudGustTrial.Overhead(seed, t, p, damp));
            s.ahead60[i] = CloudGustTrial.Overhead(seed, t - 60.0, p, damp);
            s.ahead120[i] = CloudGustTrial.Overhead(seed, t - 120.0, p, damp);
        }
        return s;
    }

    static float Correlation(IReadOnlyList<float> a, IReadOnlyList<float> b)
    {
        double ma = a.Average(), mb = b.Average(), ab = 0, aa = 0, bb = 0;
        for (int i = 0; i < a.Count; i++)
        {
            ab += (a[i] - ma) * (b[i] - mb);
            aa += (a[i] - ma) * (a[i] - ma);
            bb += (b[i] - mb) * (b[i] - mb);
        }
        return aa < 1e-6 || bb < 1e-6 ? float.NaN : (float)(ab / Math.Sqrt(aa * bb));
    }

    static float Q(IEnumerable<float> values, float q)
    {
        var v = values.Where(x => !float.IsNaN(x)).OrderBy(x => x).ToArray();
        return v.Length == 0 ? float.NaN : v[Mathf.RoundToInt(q * (v.Length - 1))];
    }

    static IEnumerable<string> Follows()
    {
        yield return $"Ten minutes' sailing at a time, 240 of them (seeds 1 to 3, places, times and headings from the seed), a sample every {Step:0} s, a fair day's gustiness ({Gusts}). The correlation is between the wind felt and the cloud right overhead over each ten minutes: the median, and in brackets the tenth to ninetieth of a hundred; a sail with no cloud or nothing but cloud has none and is counted apart.";
        yield return "";
        yield return "| damp | boat | sky covered | sails with both cloud and gap | today | trial | mean wind, trial against today | gusts under a heap in ten minutes | a heap overhead lasts, median | clear between, median |";
        yield return "|---|---|---|---|---|---|---|---|---|---|";
        foreach (float damp in Damps)
            foreach (var (name, speed) in Boats)
            {
                var sails = new Sail[240];
                Parallel.For(0, sails.Length, i => sails[i] = Take(1 + i % 3, i, damp, speed));
                var both = sails.Where(s => s.cover.Max() > 0.5f && s.cover.Min() < 0.1f).ToArray();
                var today = both.Select(s => Correlation(s.today, s.cover)).ToArray();
                var trial = both.Select(s => Correlation(s.trial, s.cover)).ToArray();
                var under = new List<float>();
                var clear = new List<float>();
                int onsets = 0;
                foreach (var s in sails)
                {
                    int began = 0;
                    for (int i = 1; i <= Samples; i++)
                    {
                        if (i < Samples && s.cover[i] > 0.5f == s.cover[began] > 0.5f) continue;
                        if (began > 0 && s.cover[began] > 0.5f) onsets++;
                        if (began > 0 && i < Samples) (s.cover[began] > 0.5f ? under : clear).Add((i - began) * Step);
                        began = Mathf.Min(i, Samples - 1);
                    }
                }
                string R(float[] v) => $"{Q(v, 0.5f):0.00} ({Q(v, 0.1f):0.00} to {Q(v, 0.9f):0.00})";
                yield return $"| {damp} | {name}, {speed} m/s | {100f * sails.Average(s => s.cover.Average()):0}% | {both.Length} of 240 | {R(today)} | {R(trial)} | {sails.Average(s => s.trial.Average()) / sails.Average(s => s.today.Average()):0.00} | {onsets / 240f:0.0} | {Q(under, 0.5f):0} s | {Q(clear, 0.5f):0} s |";
            }
        yield return "";
        yield return "The next gust read from the sky: the cloud's drift is steady, so where a heap will stand is known. How far off, up the way the clouds come, the heap that will be overhead in so long stands now, and how high in the sky its base is for a boat lying still:";
        yield return "";
        yield return "| in | how far away (8 m/s) | its height in the sky, base 1500 m | base 600 m |";
        yield return "|---|---|---|---|";
        foreach (float ahead in new[] { 30f, 60f, 120f, 180f, 300f })
            yield return $"| {ahead:0} s | {ahead * CloudGustTrial.DriftSpeed:0} m | {Mathf.Atan2(1500f, ahead * CloudGustTrial.DriftSpeed) * Mathf.Rad2Deg:0} deg | {Mathf.Atan2(600f, ahead * CloudGustTrial.DriftSpeed) * Mathf.Rad2Deg:0} deg |";
        var fair = new Sail[240];
        Parallel.For(0, fair.Length, i => fair[i] = Take(1 + i % 3, i, 0.35f, 2.5f));
        var mixed = fair.Where(s => s.cover.Max() > 0.5f && s.cover.Min() < 0.1f).ToArray();
        yield return "";
        yield return $"Guessing instead that the sky overhead now is what blows in 60 s: correlation {Q(mixed.Select(s => Correlation(s.trial, s.ahead60)), 0.5f):0.00}; in 120 s: {Q(mixed.Select(s => Correlation(s.trial, s.ahead120)), 0.5f):0.00}. So the crew must look up the clouds' way, not overhead.";
    }

    static IEnumerable<string> Shadows()
    {
        yield return "Does the gust come with the cloud's shadow? The shadow falls away from the sun by the base's height over the sun's height; fair weather (damp 0.35), 60 km of sea sampled every 250 m, cover overhead against cover between the sun and the place:";
        yield return "";
        yield return "| hour | the sun up | shadow from under its cloud, base 1500 m | seconds at 8 m/s | correlation | base 600 m | seconds | correlation |";
        yield return "|---|---|---|---|---|---|---|---|";
        const int n = 240;
        var over = new float[n * n];
        Parallel.For(0, over.Length, i => over[i] = CloudGustTrial.Cover(1, 0.0, new Vector2(i % n, i / n) * 250f, 0.35f));
        foreach (float hour in new[] { 8f, 10f, 12f, 14f, 16f })
        {
            var sun = Sky.SunDirection(hour, Sky.DefaultLatitude);
            var cells = new List<string>();
            foreach (float height in new[] { 1500f, 600f })
            {
                var off = new Vector2(sun.x, sun.z) / sun.y * height;
                var shade = new float[n * n];
                Parallel.For(0, shade.Length, i => shade[i] = CloudGustTrial.Cover(1, 0.0, new Vector2(i % n, i / n) * 250f + off, 0.35f));
                cells.Add($"{off.magnitude:0} m | {off.magnitude / CloudGustTrial.DriftSpeed:0} s | {Correlation(over, shade):0.00}");
            }
            yield return $"| {hour:0} h | {Mathf.Asin(sun.y) * Mathf.Rad2Deg:0} deg | {string.Join(" | ", cells)} |";
        }
    }

    static IEnumerable<string> FromWindward()
    {
        var pace = PaceSettings.Default;
        var cases = (from seed in new[] { 1, 2, 3 } from k in Enumerable.Range(0, 16) select (seed, k)).ToArray();
        var angles = new List<float>[cases.Length];
        var kinds = new int[cases.Length][];
        Parallel.For(0, cases.Length, c =>
        {
            var (seed, k) = cases[c];
            var s = new WeatherCells.Systems();
            float a = k * 22.5f * Mathf.Deg2Rad;
            var at = World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (k % 2 == 0 ? 25000f : 50000f);
            angles[c] = new List<float>();
            kinds[c] = new int[4];
            for (int i = 0; i < 300; i++)
            {
                double now = pace.Weather(1200.0 + i * 120.0);
                WeatherCells.Now(seed, now, pace, at, s, WeatherAhead.Near);
                var l = WeatherCells.At(seed, at, CloudGustTrial.Drifted(seed, now), s).Seen;
                kinds[c][0]++;
                if (l.storm > 0.1f || l.overcast > 0.4f || l.stratus > 0.3f || l.rainSheet > 0.1f) continue;
                kinds[c][1]++;
                if (l.humidity > 0.65f) continue;
                kinds[c][2]++;
                if (l.humidity > 0.25f) kinds[c][3]++;
                angles[c].Add(Vector2.Angle(WeatherCells.Wind(seed, at, s), WeatherCells.Steering(seed)));
            }
        });
        var all = angles.SelectMany(x => x).ToArray();
        int Sum(int i) => kinds.Sum(k => k[i]);
        yield return $"Does the cloud come up from windward? The wind felt against the way the clouds drift, in the seed's own weather (seeds 1 to 3, 16 places, 10 hours each, every 2 minutes), only while the sky is a fair one of heaps (no storm, deck or rain, damp 0.65 or less): median {Q(all, 0.5f):0} degrees apart; within 30 degrees {100f * all.Count(a => a < 30f) / all.Length:0}% of the time, within 60 {100f * all.Count(a => a < 60f) / all.Length:0}%, more than 120 (the clouds coming from leeward) {100f * all.Count(a => a > 120f) / all.Length:0}%.";
        yield return "";
        yield return $"How much of the time is such a sky? No storm, deck or rain: {100f * Sum(1) / Sum(0):0}%; and damp 0.65 or less, heaps with gaps between: {100f * Sum(2) / Sum(0):0}%; and more than 0.25, so there are heaps at all: {100f * Sum(3) / Sum(0):0}%.";
    }

    static void Trace(string folder)
    {
        var s = Enumerable.Range(0, 60).Select(k => Take(1, k * 3, 0.35f, 2.5f)).OrderByDescending(x => Enumerable.Range(1, Samples - 1).Count(i => x.cover[i] > 0.5f != x.cover[i - 1] > 0.5f)).First();
        const int W = 1200, H = 260;
        var png = new Png(W + 80, 2 * (H + 30));
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 250, 250, 248);
        foreach (var (line, name, row) in new[] { (s.today, "TODAY", 0), (s.trial, "WITH THE TRIAL", 1) })
        {
            int top = row * (H + 30) + 24;
            int Y(float g) => top + Mathf.RoundToInt((1.45f - g) / 0.8f * H);
            for (int x = 0; x < W; x++)
            {
                float i = x / (float)W * (Samples - 1);
                byte grey = (byte)(250f - 90f * s.cover[Mathf.RoundToInt(i)]);
                for (int y = top; y < top + H; y++) png.Set(x + 60, y, grey, grey, (byte)Mathf.Min(grey + 8, 255));
            }
            foreach (float g in new[] { 0.8f, 1f, 1.2f, 1.4f })
            {
                for (int x = 0; x < W; x += 6) png.Set(x + 60, Y(g), 120, 120, 120);
                Font.Write(png, 8, Y(g) - 5, g.ToString("0.0"), 2, 40, 40, 40);
            }
            for (int x = 0; x < W; x++)
            {
                float i = x / (float)W * (Samples - 1);
                int k = (int)i;
                int y = Y(Mathf.Lerp(line[k], line[Mathf.Min(k + 1, Samples - 1)], i - k));
                for (int d = -1; d <= 1; d++) png.Set(x + 60, y + d, 200, 60, 30);
            }
            Font.Write(png, 60, top - 18, $"{name}  WIND FELT AS A SHARE OF THE STEADY WIND  10 MINUTES  GREY = CLOUD OVERHEAD", 2, 30, 30, 30);
        }
        png.Save(Path.Combine(folder, "ten-minutes.png"));
    }
}
