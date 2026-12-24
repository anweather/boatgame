using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

// Asks the dark way's rock what is heard along it.
public static class Program
{
    static (float at, double db, float stands)[] Peaks(CaveHeard h)
    {
        float Of(int k, int wide) => h.Between(1, k * 0.01f, (k + wide) * 0.01f) / wide;
        return Enumerable.Range(12, h.Bins - 45).Select(k => (k, here: Of(k, 3), round: (Of(k - 12, 10) + Of(k + 6, 20)) / 2f)).Where(p => p.here > 4f * p.round).GroupBy(p => p.k / 12).Select(g => g.OrderByDescending(p => p.here).First()).Select(p => (p.k * 0.01f + 0.015f, 10 * Math.Log10(p.here * 3f), p.here / p.round)).ToArray();
    }

    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "tell")
        {
            Tell(args[1], args[2]);
            return;
        }
        if (args.Length > 0 && args[0] == "sounds")
        {
            Sounds(args[1]);
            return;
        }
        if (args.Length > 0 && args[0] == "gram")
        {
            var v = args.Skip(2).Select(float.Parse).ToArray();
            float[] ear = { v[0], v[1], v[2] };
            var froms = v.Length > 5 ? Enumerable.Range(1, v.Length / 3 - 1).Select(k => new[] { v[3 * k], v[3 * k + 1], v[3 * k + 2] }).ToArray() : new[] { ear };
            Parallel.ForEach(froms, from =>
            {
                var h = CaveEcho.Heard(DarkWay.Hollow, DarkWay.Wall, from, ear, new[] { 0f, 0f, 1f }, 5f, 420f, int.Parse(args[1]));
                Console.WriteLine($"{string.Join(",", from)} in {DarkWay.Hollow(from[0], from[1], from[2]):0.0}: " + string.Concat(Enumerable.Range(0, 50).Select(k => $"{(k % 5 == 0 ? $"[{k / 10f:0.0}] " : "")}{10 * Math.Log10(h.Between(1, k / 10f, k / 10f + 0.1f) + 1e-12):0} ")));
                Console.WriteLine($"   peaks: " + string.Join(", ", Peaks(h).Select(p => $"{p.at:0.00}s {p.db:0} x{p.stands:0}")));
            });
            return;
        }
        var at = new (string name, float[] p, float[] way)[]
        {
            ("sea cave", new[] { 0f, 2f, 10f }, new[] { 0f, 0f, 1f }), ("pocket", new[] { 0f, 0.35f, 34f }, new[] { 0f, 0f, 1f }), ("passage", new[] { 2.4f, 2.4f, 55f }, new[] { 0.2f, 0f, 1f }), ("crawl", new[] { -2f, 2.2f, 79f }, new[] { 0f, 0f, 1f }),
            ("crack", new[] { 1f, 4.4f, 95.2f }, new[] { 1f, 0f, -0.3f }), ("shaft edge", new[] { 7f, 4.5f, 110.4f }, new[] { 0.4f, 0f, 1f }), ("dead end", new[] { -6f, 4.6f, 125.2f }, new[] { -1f, 0f, 0.8f }), ("way down", new[] { 26f, -4f, 152f }, new[] { 0f, 0f, 1f }), ("mouth", new[] { 24.4f, -9.2f, 172f }, new[] { 0f, 0f, 1f }), ("ledge", new[] { 24f, -10.4f, 182f }, new[] { 0f, 0f, 1f }),
        };
        var rows = new string[at.Length];
        Parallel.For(0, at.Length, i =>
        {
            var (name, p, way) = at[i];
            var clock = Stopwatch.StartNew();
            var h = CaveEcho.Heard(DarkWay.Hollow, DarkWay.Wall, p, p, way, 6f, 420f);
            var (when, stands) = h.Answer(0.35f);
            rows[i] = $"{name,-11} at {DarkWay.Hollow(p[0], p[1], p[2]):0.00} hollow {h.hollow,9:0.0} wall {h.wall,8:0} nearest {h.nearest:0.00} lost {h.lost:0.00} close {10 * Math.Log10(h.Close + 1e-9):0} dB late {10 * Math.Log10(h.Late + 1e-9):0} dB dies {h.Dies(0):0.00}/{h.Dies(1):0.00}/{h.Dies(2):0.00} answer {when:0.00}s x{stands:0.0} ({10 * Math.Log10(h.Between(1, when, when + 0.1f) + 1e-12):0} dB) sings {h.singsHz:0} Hz {h.singsSeconds:0.00} s; {clock.ElapsedMilliseconds} ms";
        });
        Console.WriteLine(string.Join("\n", rows));
    }

    sealed class Place
    {
        public string name { get; set; }
        public float[] ear { get; set; }
        public float[] way { get; set; }
        public float[] from { get; set; }
        public int rays { get; set; } = 4000;
        public float seconds { get; set; } = 3f;
    }

    sealed class Asked
    {
        public Place[] places { get; set; }
        public float[][] nodes { get; set; }
        public Leg[] legs { get; set; }
        public System.Collections.Generic.Dictionary<string, float[]> sources { get; set; }
    }

    sealed class Leg
    {
        public string name { get; set; }
        public float[] to { get; set; }
        public float takes { get; set; }
        public string how { get; set; }
    }

    const float Often = 0.5f;

    static float[][] Walked(Leg[] legs)
    {
        var ears = new System.Collections.Generic.List<float[]>();
        float began = 0f, next = 0f;
        for (int i = 0; i < legs.Length; i++)
        {
            float[] a = legs[Math.Max(0, i - 1)].to, b = legs[i].to;
            for (; next < began + legs[i].takes || i == legs.Length - 1 && next <= began + legs[i].takes + 0.01f; next += Often)
            {
                float s = (next - began) / legs[i].takes;
                ears.Add(new[] { a[0] + (b[0] - a[0]) * s, a[1] + (b[1] - a[1]) * s, a[2] + (b[2] - a[2]) * s });
            }
            began += legs[i].takes;
        }
        return ears.ToArray();
    }

    static object Section(float[] p)
    {
        float up = CaveEcho.Reach(DarkWay.Hollow, p[0], p[1], p[2], 0f, 1f, 0f, 200f), down = CaveEcho.Reach(DarkWay.Hollow, p[0], p[1], p[2], 0f, -1f, 0f, 200f);
        return new[] { MathF.Round(p[1] - down, 2), MathF.Round(p[1] + up, 2) };
    }

    static float[] Came(CaveCome c, float[] ear) => c.comes ? new[] { MathF.Round(c.metres, 1), MathF.Round(c.dull, 3), MathF.Round(20f * MathF.Log10(c.loud), 1), MathF.Round((c.x - ear[0]) / c.metres, 3), MathF.Round((c.y - ear[1]) / c.metres, 3), MathF.Round((c.z - ear[2]) / c.metres, 3), c.corners } : null;

    static string Kept(float[] band, int bins) => string.Concat(band.Take(bins).Select(e => ((int)Math.Clamp(Math.Round((10 * Math.Log10(e + 1e-12) + 105) * 2), 0, 255)).ToString("x2")));

    static void Tell(string from, string to)
    {
        var asked = JsonSerializer.Deserialize<Asked>(File.ReadAllText(from));
        var told = new object[asked.places.Length];
        var rows = new string[told.Length];
        Parallel.For(0, told.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var p = asked.places[i];
            var h = CaveEcho.Heard(DarkWay.Hollow, DarkWay.Wall, p.from ?? p.ear, p.ear, p.way, p.seconds, 420f, p.rays);
            float all = h.Between(0, 0f, 9f) + h.Between(1, 0f, 9f), left = all;
            int bins = 8;
            for (int k = 0; k < h.Bins; k++)
            {
                left -= h.At(0, k) + h.At(1, k);
                if (left > all * 1e-6f) bins = Math.Max(bins, k + 2);
            }
            bins = Math.Min(bins, h.Bins);
            rows[i] = $"{p.name,-12} air {DarkWay.Hollow(p.ear[0], p.ear[1], p.ear[2]):0.00} hollow {h.hollow,8:0} close {10 * Math.Log10(h.Close + 1e-9):0} dB late {10 * Math.Log10(h.Late + 1e-9):0} dB dies {h.Dies(0):0.00}/{h.Dies(1):0.00}/{h.Dies(2):0.00} s sings {h.singsHz:0} Hz {h.singsSeconds:0.00} s open {h.open:0.00} large {CaveAnswer.Large(h):0.00} kept {bins * CaveEcho.Bin:0.00} s; peaks {string.Join(", ", Peaks(h).Where(q => q.stands > 5f && q.at > 0.3f).Take(8).Select(q => $"{q.at:0.00} {q.db:0} x{q.stands:0}"))}";
            told[i] = new { p.name, p.ear, p.way, p.from, h.hollow, h.wall, h.nearest, h.open, h.lost, h.singsHz, h.singsSeconds, dies = new[] { h.Dies(0), h.Dies(1), h.Dies(2) }, left = h.left.Select(b => Kept(b, bins)), right = h.right.Select(b => Kept(b, bins)) };
        });
        var ways = new CaveWays(DarkWay.Hollow, asked.nodes, 200f);
        var ears = Walked(asked.legs);
        var names = asked.sources.Keys.ToArray();
        var comes = new float[names.Length][][];
        Parallel.For(0, names.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => comes[i] = ears.Select(e => DarkWay.Hollow(e[0], e[1], e[2]) <= 0.03f ? null : Came(ways.Comes(asked.sources[names[i]], e), e)).ToArray());
        foreach (string n in names) if (DarkWay.Hollow(asked.sources[n][0], asked.sources[n][1], asked.sources[n][2]) <= 0.05f) Console.WriteLine($"{n} stands in rock");
        foreach (var n in asked.nodes) if (DarkWay.Hollow(n[0], n[1], n[2]) <= 0.05f) Console.WriteLine($"node {string.Join(",", n)} stands in rock");
        File.WriteAllText(to, JsonSerializer.Serialize(new { often = Often, places = told, comes = names.Select((n, i) => (n, i)).ToDictionary(x => x.n, x => comes[x.i]), section = ears.Select(e => DarkWay.Hollow(e[0], e[1], e[2]) <= 0.03f ? null : Section(e)) }));
        Console.WriteLine(string.Join("\n", rows));
    }

    static void Sounds(string folder)
    {
        Directory.CreateDirectory(folder);
        foreach (var (name, each, takes) in new[] { ("plop", 0.5f, CaveRecipes.IntoWater), ("pebble", 0.35f, CaveRecipes.Pebble), ("pat", 0.4f, CaveRecipes.Pat) })
        {
            var track = new Track(each * takes.Length);
            for (int k = 0; k < takes.Length; k++) track.Once(takes[k].Once(), k * each, 1f);
            track.Write(Path.Combine(folder, name + ".wav"));
        }
        var calls = StormHeard.SomeoneCallsDry();
        var call = new Track(calls.Length / (float)Noise.Rate);
        call.Once(calls, 0.0, 0.9f / calls.Max(Math.Abs));
        call.Write(Path.Combine(folder, "call.wav"));
    }
}
