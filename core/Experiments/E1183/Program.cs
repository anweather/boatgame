// Experiment #1183: would a tall island cast a wind shadow a crew can read, shelter in and be caught by? The shadow's numbers behind the home and forest islands, the islands near home that cast one, and how fast the wind falls and how much harder it gusts at the shadow's edges. dotnet run --project core/Experiments/E1183 -c Release -- <islands|line|map|edges|all> <folder>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public const int World = 1;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all";
        string folder = args.Length > 1 ? args[1] : "e1183";
        Directory.CreateDirectory(folder);
        var home = IslandPlan.MakeGrownHome(World);
        var forest = IslandPlan.Forest(World);
        var named = new[] { ("home", Of(home)), ("today's home", Of(IslandPlan.MakeHome(World))), ("forest", Of(forest)) };
        if (what is "islands" or "all") Islands(folder, home, named);
        if (what is "line" or "all") Line(folder, named);
        if (what is "map" or "all") Map(folder, named);
        if (what is "edges" or "all") Edges(folder, named);
    }

    static string F(float v, string f = "0.##") => v.ToString(f, Inv);

    static WindShadow.Island Of(IslandPlan p) => WindShadow.Of(new IslandSeen(p));

    static void Islands(string folder, IslandPlan home, (string, WindShadow.Island)[] named)
    {
        foreach (var (name, i) in named)
            Console.WriteLine($"{name}: high ground {F(i.height, "0")} m, half as long {F(i.length, "0")} m and half as wide {F(i.width, "0")} m, across this wind (toward north) {F(WindShadow.HalfWidth(i, Toward), "0")} m, shadow deepest {F(WindShadow.FullFrom * i.height, "0")} to {F(WindShadow.EasesFrom * i.height, "0")} m downwind, gone at {F(WindShadow.Length(i), "0")} m");
        var near = new List<IslandPlan>();
        IslandPlan.Near(World, home.centre, 30000f, near);
        using var csv = new StreamWriter(Path.Combine(folder, "islands.csv"));
        csv.WriteLine("seed,kind,distance_m,height_m,half_width_m,casts,shadow_m");
        foreach (var p in near.OrderBy(p => (p.centre - home.centre).magnitude))
        {
            var i = Of(p);
            csv.WriteLine($"{p.seed},{p.kind},{F((p.centre - home.centre).magnitude, "0")},{F(i.height, "0.#")},{F(WindShadow.Widest(i), "0")},{WindShadow.Casts(i)},{F(WindShadow.Casts(i) ? WindShadow.Length(i) : 0f, "0")}");
        }
        Console.WriteLine($"within 30 km of home: {near.Count} islands");
        foreach (var g in near.GroupBy(p => p.kind).OrderBy(g => g.Key))
        {
            var cast = g.Select(Of).Where(i => WindShadow.Casts(i)).Select(i => WindShadow.Length(i)).OrderBy(x => x).ToList();
            string spread = cast.Count > 0 ? $", shadows {F(cast[0], "0")} to {F(cast[^1], "0")} m, middle {F(cast[cast.Count / 2], "0")} m" : "";
            Console.WriteLine($"  {g.Key}: {g.Count()}, {cast.Count} cast a shadow{spread}");
        }
    }

    static WindShadow Lone(WindShadow.Island i)
    {
        var s = new WindShadow();
        i.centre = Vector2.zero;
        s.Set(i);
        return s;
    }

    static readonly Vector2 Toward = new Vector2(0f, 1f);

    static void Line(string folder, (string, WindShadow.Island)[] named)
    {
        using var csv = new StreamWriter(Path.Combine(folder, "line.csv"));
        csv.WriteLine("island,heights_downwind,metres,aside_share_of_width,share,edge,turn_deg");
        foreach (var (name, i) in named)
        {
            var s = Lone(i);
            Console.WriteLine($"{name}, straight downwind of the high ground (share of the wind):");
            var row = new List<string>();
            foreach (float h in new[] { -5f, 0f, 2f, 4f, 6f, 10f, 15f, 20f, 25f, 30f })
            {
                var f = s.At(Toward, new Vector2(0f, h * i.height));
                row.Add($"{F(h, "0")}h ({F(h * i.height, "0")} m) {F(f.share)}");
            }
            Console.WriteLine("  " + string.Join(", ", row));
            for (float h = -5f; h <= 35f; h += 0.5f)
                for (float a = 0f; a <= 2f; a += 0.1f)
                {
                    var f = s.At(Toward, new Vector2(a * WindShadow.HalfWidth(i, Toward), h * i.height));
                    csv.WriteLine($"{name},{F(h)},{F(h * i.height, "0")},{F(a)},{F(f.share, "0.###")},{F(f.edge, "0.###")},{F(f.turn, "0.#")}");
                }
            Console.WriteLine($"  across at 7 heights: " + string.Join(", ", new[] { 0f, 0.5f, 0.8f, 1f, 1.2f, 1.5f }.Select(a => { var f = s.At(Toward, new Vector2(a * WindShadow.HalfWidth(i, Toward), 7f * i.height)); return $"{F(a)}w share {F(f.share)} edge {F(f.edge)} turn {F(f.turn, "0")}°"; })));
        }
    }

    static void Map(string folder, (string, WindShadow.Island)[] named)
    {
        using var txt = new StreamWriter(Path.Combine(folder, "map.txt"));
        foreach (var (name, i) in named)
        {
            var s = Lone(i);
            txt.WriteLine($"{name}: the wind blows down the page; # the island, then the wind's share: ' ' whole, '.' 0.9, ':' 0.7, '+' 0.5, '@' under 0.4; '!' the gusty edge");
            float across = 3f * WindShadow.HalfWidth(i, Toward), down = 30f * i.height;
            for (int r = 0; r <= 32; r++)
            {
                float z = -0.1f * down + r * (1.1f * down / 32f);
                var line = new char[61];
                float hw = WindShadow.HalfWidth(i, Toward);
                for (int c = 0; c <= 60; c++)
                {
                    float x = -across + c * (2f * across / 60f);
                    var at = new Vector2(x, z);
                    var f = s.At(Toward, at);
                    line[c] = Mathf.Abs(x) < hw && Mathf.Abs(z) < hw * 0.8f ? '#' : f.edge > 0.5f ? '!' : f.share < 0.4f ? '@' : f.share < 0.5f ? '+' : f.share < 0.7f ? ':' : f.share < 0.9f ? '.' : ' ';
                }
                txt.WriteLine($"{F(z, "0"),6} m |{new string(line)}|");
            }
            txt.WriteLine();
        }
        Console.Write(File.ReadAllText(Path.Combine(folder, "map.txt")));
    }

    static void Edges(string folder, (string, WindShadow.Island)[] named)
    {
        using var txt = new StreamWriter(Path.Combine(folder, "edges.txt"));
        void Say(string line)
        {
            Console.WriteLine(line);
            txt.WriteLine(line);
        }
        var gusts = new WindGusts();
        gusts.Set(QuickRun.Seed, QuickRun.TourClock);
        foreach (float g in new[] { 0.15f, 0.4f })
        {
            var open = new List<float>();
            var edge = new List<float>();
            for (int k = 0; k < 4000; k++)
            {
                var at = new Vector3(k * 37.1f % 3000f, 0f, k * 53.3f % 2900f);
                float gust = gusts.At(at, g);
                open.Add(gust);
                edge.Add(WindShadow.Gust(gust, 1f));
            }
            float Spread(List<float> v) { var o = v.OrderBy(x => x).ToList(); return o[(int)(0.95f * o.Count)] - o[(int)(0.05f * o.Count)]; }
            Say($"gustiness {F(g)}: the wind's swing from lull to gust (5% to 95%) open {F(Spread(open) * 100f, "0")}% of the wind, at the shadow's edge {F(Spread(edge) * 100f, "0")}%; strongest {F(open.Max(), "0.00")} and {F(edge.Max(), "0.00")} times the wind");
        }
        foreach (var (name, i) in named)
        {
            var s = Lone(i);
            float hw = WindShadow.HalfWidth(i, Toward), z = 7f * i.height;
            float from90 = float.NaN, to50 = float.NaN;
            for (float x = 2f * hw; x > 0f; x -= 1f)
            {
                float share = s.At(Toward, new Vector2(x, z)).share;
                if (float.IsNaN(from90) && share < 0.9f) from90 = x;
                if (float.IsNaN(to50) && share < 0.5f) to50 = x;
            }
            float along90 = float.NaN, along50 = float.NaN;
            for (float d = 0f; d < 10f * i.height; d += 1f)
            {
                float share = s.At(Toward, new Vector2(0f, d)).share;
                if (float.IsNaN(along90) && share < 0.9f) along90 = d;
                if (float.IsNaN(along50) && share < 0.5f) along50 = d;
            }
            Say($"{name}: across the shadow's edge at 7 heights the wind falls from 90% to 50% in {F(from90 - to50, "0")} m (a boat at 4 m/s: {F((from90 - to50) / 4f, "0")} s); straight down the middle from 90% at {F(along90, "0")} m to 50% at {F(along50, "0")} m from the high ground ({F(along50 - along90, "0")} m, {F((along50 - along90) / 4f, "0")} s at 4 m/s)");
        }
    }
}
