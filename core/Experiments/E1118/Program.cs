// Experiment #1118 (T162): would a made island's streams read as real as a branching network, each as wide as its catchment? dotnet run --project core/Experiments/E1118 -c Release -- <folder> <real heights folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public const float Cell = 8f, AtHead = 0.5f, Widest = 5f;
    public static readonly float[] Thresholds = { 150000f, 50000f, 20000f, 8000f };
    public const float Chosen = 20000f;

    public static List<IslandShape> Wet(int count, int from)
    {
        var wet = Biomes.All.Where(b => b.wetness >= IslandMaker.RiverWetness).ToArray();
        var found = new List<IslandShape>();
        for (int seed = from; found.Count < count; seed++)
        {
            var b = wet[seed % wet.Length];
            var r = IslandRecipe.Of(b, 9000 + seed * 7919);
            if (r.peak < IslandMaker.RiverPeak) continue;
            var shape = IslandMaker.Fitted(r, out int tries);
            if (tries > 1) continue;
            found.Add(shape);
        }
        return found;
    }

    public static Flood FloodOf(IslandShape shape, out Vector2 origin)
    {
        float reach = shape.recipe.Reach;
        int n = Mathf.Clamp(Mathf.CeilToInt(2f * reach / Cell), 32, 360);
        float step = 2f * reach / (n - 1);
        origin = new Vector2(-reach, -reach);
        var h = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) h[j * n + i] = shape.Height(new Vector2(-reach + i * step, -reach + j * step));
        return new Flood(h, n, n, step);
    }

    public static Flood FloodOf(Relief r) => new Flood(r.h, r.width, r.height, r.metres);

    static string Orders(Streams s)
    {
        var f = s.flood;
        var counts = new int[12];
        int most = 0;
        for (int c = 0; c < s.strahler.Length; c++)
        {
            int o = s.strahler[c];
            if (o == 0) continue;
            int down = f.flow[c];
            if (down >= 0 && s.strahler[down] == o && f.ground[down] > 0f) continue;
            counts[Mathf.Min(o, 11)]++;
            most = Mathf.Max(most, o);
        }
        var ratios = new List<float>();
        for (int o = 1; o < most; o++)
            if (counts[o + 1] > 0) ratios.Add((float)counts[o] / counts[o + 1]);
        return $"{string.Join("/", counts.Skip(1).Take(most))}{(ratios.Count > 0 ? $", bifurcation {ratios.Average():0.0}" : "")}";
    }

    static void Draw(Picture pic, Relief r, IEnumerable<GorgePlan> plans, float scaleUp)
    {
        float span = Mathf.Max(r.width, r.height);
        foreach (var plan in plans)
            for (int k = 1; k < plan.river.Count; k++)
            {
                var a = plan.river[k - 1];
                var b = plan.river[k];
                float len = (b.at - a.at).magnitude;
                for (float t = 0f; t <= len; t += r.metres * 0.5f)
                {
                    var p = Vector2.Lerp(a.at, b.at, len > 0f ? t / len : 0f);
                    float half = Mathf.Lerp(a.halfWidth, b.halfWidth, len > 0f ? t / len : 0f);
                    int px = (int)((p.x - r.origin.x) / r.metres / span * pic.width), py = pic.height - 1 - (int)((p.y - r.origin.y) / r.metres / span * pic.height);
                    pic.Dot(px, py, Mathf.Max(0, Mathf.RoundToInt(half * scaleUp / r.metres / span * pic.width)), 0.1f, 0.35f, 0.85f);
                }
            }
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1118";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var shapes = Wet(6, 1);
        var befores = new List<Picture>();
        var afters = new List<Picture>();
        var slants = new List<Picture>();
        Console.WriteLine("| island | today: river points, time | streams at 0.15 / 0.05 / 0.02 / 0.008 km2 | at 0.02 km2: joined before the sea, Strahler orders | time to lay the network | landings and fit before, after | time of the island's heights, after |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            GorgePlan today = null;
            double tToday = Relief.Millis(() => today = Gorge.River(shape, false), 1);
            Flood flood = null;
            Vector2 origin = default;
            double tFlood = Relief.Millis(() => flood = FloodOf(shape, out origin), 1);
            var counts = Thresholds.Select(t => new Streams(flood, t).all.Count).ToArray();
            Streams net = null;
            List<RiverWork> works = null;
            double tNet = Relief.Millis(() =>
            {
                net = new Streams(flood, Chosen);
                works = net.Works(shape, origin, AtHead, Widest);
            }, 1);
            var cut = new IslandShape(rec);
            int landBefore = IslandCheck.Landings(cut).Count;
            bool fitBefore = IslandCheck.Fit(cut);
            float step = 2f * rec.Reach / 240f;
            double tH0 = Relief.Millis(() => { for (int j = 0; j < 241; j++) for (int i = 0; i < 241; i++) cut.Height(new Vector2(-rec.Reach + i * step, -rec.Reach + j * step)); }, 1);
            cut.rivers.AddRange(works);
            int landAfter = IslandCheck.Landings(cut).Count;
            bool fitAfter = IslandCheck.Fit(cut);
            double tH1 = Relief.Millis(() => { for (int j = 0; j < 241; j++) for (int i = 0; i < 241; i++) cut.Height(new Vector2(-rec.Reach + i * step, -rec.Reach + j * step)); }, 1);
            int joined = net.all.Count(s => s.joins);
            Console.WriteLine($"| {rec.biome.id} {rec.form} {rec.radius:0} m x{rec.stretch:0.0}, peak {rec.peak:0} m, wet {rec.wetness:0.00} (seed {rec.seed}) | {today.river.Count}, {tToday:0} ms | {string.Join(" / ", counts)} | {joined} of {net.all.Count}, {Orders(net)} | {tNet:0} ms (+ the flood {tFlood:0} ms, as today's) | {landBefore} {fitBefore}, {landAfter} {fitAfter} | {tH0:0} to {tH1:0} ms |");
            float reach = rec.OwnLandReach + 20f;
            var plain = Relief.Of(shape.Height, reach, 3f);
            var pb = plain.Hillshade(320);
            if (today.river.Count > 0) Draw(pb, plain, new[] { today }, 2f);
            befores.Add(pb);
            var pa = plain.Hillshade(320);
            Draw(pa, plain, works.Select(x => x.plan), 2f);
            afters.Add(pa);
            var cutRelief = Relief.Of(cut.Height, reach, 3f);
            cutRelief.paint = new Color[cutRelief.h.Length];
            for (int c = 0; c < cutRelief.h.Length; c++)
            {
                var p = cutRelief.At(c % cutRelief.width, c / cutRelief.width);
                foreach (var wk in works)
                    if (wk.InWater(p, cutRelief.h[c]))
                    {
                        cutRelief.paint[c] = new Color(0.2f, 0.45f, 0.85f, 1f);
                        break;
                    }
            }
            slants.Add(cutRelief.Slant(420, 260, rec.beachBearing, 35f));
        }
        foreach (var (skip, part) in new[] { (0, "1"), (3, "2") })
            Relief.Column(new[] { Relief.Row(befores.Skip(skip).Take(3).ToList()), Relief.Row(afters.Skip(skip).Take(3).ToList()) }).Save(Path.Combine(folder, $"plan-{part}.png"));
        Relief.Column(new[] { Relief.Row(slants.Take(3).ToList()), Relief.Row(slants.Skip(3).ToList()) }).Save(Path.Combine(folder, "slant.png"));
        if (real == null) return;
        foreach (var name in new[] { "kauai", "moorea" })
        {
            var r = Relief.Real(real, name);
            for (int c = 0; c < r.h.Length; c++) if (r.h[c] < 3f) r.h[c] = Mathf.Min(r.h[c], 0f);
            var f = FloodOf(r);
            float land = f.ground.Count(v => v > 0f) * r.metres * r.metres;
            foreach (var share in new[] { 0.0005f, 0.002f, 0.02f })
            {
                var s = new Streams(f, land * share);
                Console.WriteLine($"{name}: land {land / 1e6f:0} km2; streams from {land * share / 1e6f:0.00} km2 ({share * 100f:0.##}% of the land): {s.all.Count}, joined {s.all.Count(x => x.joins)}, orders {Orders(s)}");
                if (share == 0.002f)
                {
                    var pic = r.Hillshade(640);
                    var plans = s.all.Where(x => x.cells.Count > 1).Select(x =>
                    {
                        var g = new GorgePlan();
                        foreach (int c in x.cells) g.river.Add(new RiverPoint { at = f.At(c, r.origin), halfWidth = s.HalfWidth(c, r.metres * 0.15f, r.metres * 0.6f) });
                        return g;
                    });
                    Draw(pic, r, plans, 1f);
                    pic.Save(Path.Combine(folder, name + "-streams.png"));
                }
            }
        }
        foreach (var share in new[] { 0.002f, 0.02f })
        {
            var made = shapes.Select(sh => { var fl = FloodOf(sh, out _); float land = fl.ground.Count(v => v > 0f) * fl.cell * fl.cell; var s = new Streams(fl, land * share); return $"{s.all.Count} ({s.all.Count(x => x.joins)} joined; {Orders(s)})"; });
            Console.WriteLine($"made islands, streams from {share * 100f:0.##}% of their land: {string.Join(", ", made)}");
        }
    }
}
