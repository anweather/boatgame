// A crowd of clumsy visitors sent through a city at once (brief 436): `visitors <above-the-clouds|in-the-cave|under-the-sea> <folder> <visitors> <minutes>` writes what they found in lines and what the map is drawn from; `visitors again <city> <folder> <seed> <second>` goes with one of them to that second and says each of its last steps; `visitors freed <city> <folder> <seed> <second> <before> ...` goes with each to that second, nobody set back until so many seconds before it, and says what became of them. The city may be any place of the list too, a village (home-village-made).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("visitors")]
public static class VisitorsTool
{
    public static Visitor[] Sent(VisitorsCity city, int many, float seconds, int from = 0)
    {
        var all = new Visitor[many];
        Parallel.For(0, many, i =>
        {
            all[i] = new Visitor(city, from + i);
            all[i].Goes(seconds);
        });
        return all;
    }

    public const string UnderTheSea = "under-the-sea";

    public static SwimmingVisitor[] Swam(DeepKept kept, int many, float seconds, int from = 0)
    {
        var s = kept.solid;
        var lures = s.homes.SelectMany(h => h.rooms.Concat(h.doors)).Concat(s.lines.SelectMany(l => l)).Concat(s.bells.Select(b => b.at)).ToArray();
        var all = new SwimmingVisitor[many];
        Parallel.For(0, many, i =>
        {
            var own = new DeepSolid { lo = s.lo, airLo = s.airLo, nx = s.nx, ny = s.ny, nz = s.nz, ax = s.ax, ay = s.ay, az = s.az, cell = s.cell, fine = s.fine, airCell = s.airCell, pace = s.pace, wide = s.wide, rock = s.rock, far = s.far, homes = s.homes, bells = s.bells, lines = s.lines, edge = s.edge };
            all[i] = new SwimmingVisitor(own, lures, from + i);
            all[i].Goes(seconds);
        });
        return all;
    }

    public const string IntoTheCave = "into-the-cave";

    public static WaysVisitor[] InTheWays(int many, float seconds)
    {
        var ways = new HollowWays();
        var city = WaysTryTool.City();
        CityOpened.Open(ways, city);
        var shape = WaysWalked.Shape(ways, WaysKeepTool.Made(ways).rock, city);
        var begins = shape.Net.passages.SelectMany(p => p.points).Select(p => p.at + Vector3.up * 0.2f).Where(p => shape.Air(p.x, p.y + 0.9f, p.z) > 0.3f).ToArray();
        var all = new WaysVisitor[many];
        Parallel.For(0, many, i =>
        {
            all[i] = new WaysVisitor(shape, begins, i);
            all[i].Goes(seconds);
        });
        return all;
    }

    public static DeepKept Deep(string file)
    {
        if (!File.Exists(file)) DeepKept.Write(DeepTool.Make(_ => { }), file);
        return DeepKept.Read(file, () => 0.0);
    }

    static string P(Vector3 p) => $"[{p.x:0.0},{p.y:0.0},{p.z:0.0}]";

    static string Lines(IEnumerable<VisitorFound> found)
    {
        var said = new StringBuilder();
        foreach (var kind in found.GroupBy(f => f.kind).OrderBy(g => g.Key))
        {
            var places = kind.GroupBy(f => (Mathf.RoundToInt(f.at.x / 1.5f), Mathf.RoundToInt(f.at.y / 1.5f), Mathf.RoundToInt(f.at.z / 1.5f))).OrderByDescending(g => g.Count()).ToList();
            said.AppendLine($"\n== {kind.Key}: {kind.Count()} times, {places.Count} places, {kind.Select(f => f.seed).Distinct().Count()} visitors");
            foreach (var p in places.Take(40)) said.AppendLine($"{p.Count(),5} x {p.First()}");
        }
        return said.ToString();
    }

    static string Kinds(IEnumerable<VisitorFound> found) => string.Join(",", found.GroupBy(f => f.kind).Select(g => $"\"{g.Key}\":[{string.Join(",", g.GroupBy(f => (Mathf.RoundToInt(f.at.x), Mathf.RoundToInt(f.at.y), Mathf.RoundToInt(f.at.z))).Select(c => $"[{P(c.First().at)},{P(c.First().from)},{c.Count()}]"))}]"));

    static int Swims(string[] args, System.Diagnostics.Stopwatch clock)
    {
        var kept = Deep(Path.Combine(args[2], "the-deep.town"));
        Console.WriteLine($"read {clock.Elapsed.TotalSeconds:0.0} s");
        var all = Swam(kept, int.Parse(args[3]), float.Parse(args[4]) * 60f);
        Console.WriteLine($"gone in {clock.Elapsed.TotalSeconds:0.0} s");
        var been = new HashSet<(int, int, int)>(all.SelectMany(v => v.been));
        var found = all.SelectMany(v => v.found).ToList();
        var s = kept.solid;
        var rooms = s.homes.SelectMany(h => h.rooms.Select(r => (h.kind, at: r))).ToList();
        bool Came(Vector3 p)
        {
            var (x, y, z) = SwimmingVisitor.CellOf(p);
            return been.Contains((x, y, z));
        }
        var spots = new List<(Vector3 at, bool been)>();
        for (float x = -110f; x < 114f; x += 3f)
            for (float y = -58f; y < 0f; y += 3f)
                for (float z = -74f; z < 74f; z += 3f)
                {
                    var p = new Vector3(Mathf.Floor(x / 3f) * 3f + 1.5f, Mathf.Floor(y / 3f) * 3f + 1.5f, Mathf.Floor(z / 3f) * 3f + 1.5f);
                    if (s.Off(p) > DeepSwim.Wide && s.Off(p) < 2.9f) spots.Add((p, Came(p)));
                }
        var said = $"{been.Count} boxes of 3 m swum in, {spots.Count(p => p.been)} of {spots.Count} of those by the walls; {all.Sum(v => v.led)} times brought to air by the hand\nrooms nobody came into: {string.Join("; ", rooms.Where(r => !Came(r.at)).Select(r => $"{r.kind} {P(r.at)}"))}\n{Lines(found)}";
        File.WriteAllText(Path.Combine(args[2], args[1] + ".txt"), said);
        File.WriteAllText(Path.Combine(args[2], args[1] + ".json"), $"{{\"spots\":[{string.Join(",", spots.Select(p => $"[{p.at.x:0.0},{p.at.y:0.0},{p.at.z:0.0},{(p.been ? 1 : 0)}]"))}],\"off\":[],\"found\":{{{Kinds(found)}}}}}");
        Console.WriteLine(said);
        return 0;
    }

    public static int Run(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        if (args[1] == "again") return Again(args);
        if (args[1] == "look") return Look(args);
        if (args[1] == "freed") return Freed(args);
        if (args[1] == IntoTheCave)
        {
            var gone = InTheWays(int.Parse(args[3]), float.Parse(args[4]) * 60f);
            var told = $"{gone.SelectMany(v => v.been).Distinct().Count()} boxes of 1 m come to\n{Lines(gone.SelectMany(v => v.found))}";
            File.WriteAllText(Path.Combine(args[2], args[1] + ".txt"), told);
            Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s\n{told}");
            return 0;
        }
        if (args[1] == UnderTheSea) return Swims(args, clock);
        var city = VisitorsCity.Of(args[1], args[2]);
        Console.WriteLine($"{city.skin.Many} triangles, {city.spots.Count} spots, {city.ladders.Count} ladders, {clock.Elapsed.TotalSeconds:0.0} s");
        var all = Sent(city, int.Parse(args[3]), float.Parse(args[4]) * 60f);
        Console.WriteLine($"gone in {clock.Elapsed.TotalSeconds:0.0} s");
        foreach (var on in GotOn(city, all.SelectMany(v => v.found))) Console.WriteLine(on);
        foreach (var shut in Shut(city, all.SelectMany(v => v.found))) Console.WriteLine(shut);
        var been = new HashSet<int>(all.SelectMany(v => v.been));
        var found = all.SelectMany(v => v.found).ToList();
        var said = new StringBuilder();
        said.AppendLine($"{been.Count} of {city.spots.Count} spots come to");
        said.Append(Lines(found));
        File.WriteAllText(Path.Combine(args[2], args[1] + ".txt"), said.ToString());
        var off = all.SelectMany(v => v.off).GroupBy(o => o.Key).Select(g => $"[{g.Key.Item1},{g.Key.Item2},{g.Key.Item3},{g.Sum(o => o.Value)}]");
        File.WriteAllText(Path.Combine(args[2], args[1] + ".json"), $"{{\"spots\":[{string.Join(",", city.spots.Select((s, i) => $"[{s.x:0.0},{s.y:0.0},{s.z:0.0},{(been.Contains(i) ? 1 : 0)}]"))}],\"off\":[{string.Join(",", off)}],\"found\":{{{Kinds(found)}}}}}");
        Console.WriteLine(said.ToString());
        return 0;
    }

    public static List<string> GotOn(VisitorsCity city, IEnumerable<VisitorFound> found)
    {
        const float before = 14f, after = 12f;
        var set = found.Where(f => f.kind == Visitor.SetFreeKind).ToArray();
        var said = new string[set.Length];
        Parallel.For(0, set.Length, i =>
        {
            var f = set[i];
            var v = new Visitor(city, f.seed) { setBackTill = f.second - before };
            v.Goes(f.second - before);
            while (v.second < f.second + after)
            {
                v.Goes(Visitor.Dt * 0.5f);
                if (v.found.Any(o => o.second >= f.second - before && o.kind.StartsWith("stuck"))) return;
                if (v.second < f.second || (v.at - f.at).magnitude < 1f) continue;
                said[i] = $"left alone, they get away by themselves {v.second - f.second:0.0} s after they were set back: {f}";
                return;
            }
        });
        return said.Where(s => s != null).ToList();
    }

    static int Freed(string[] args)
    {
        var city = VisitorsCity.Of(args[2], args[3]);
        var said = new string[(args.Length - 4) / 3];
        Parallel.For(0, said.Length, i =>
        {
            float second = float.Parse(args[5 + i * 3]), before = float.Parse(args[6 + i * 3]);
            var v = new Visitor(city, int.Parse(args[4 + i * 3])) { setBackFrom = second - before };
            v.Goes(second - before);
            v.Goes(before + 40f);
            said[i] = $"seed {args[4 + i * 3]} second {second}: " + string.Join("; ", v.found.Where(f => f.second >= second - before).Select(f => f.ToString()));
        });
        foreach (var s in said) Console.WriteLine(s);
        return 0;
    }

    public static List<string> Shut(VisitorsCity city, IEnumerable<VisitorFound> found)
    {
        const int tries = 16;
        const float minutes = 2.4f;
        var places = found.Where(f => f.kind is "no way back").GroupBy(f => (Mathf.RoundToInt(f.at.x / 2f), Mathf.RoundToInt(f.at.y / 2f), Mathf.RoundToInt(f.at.z / 2f))).Select(g => g.First()).ToArray();
        var said = new string[places.Length];
        Parallel.For(0, places.Length, i =>
        {
            int free = 0;
            for (int k = 0; k < tries; k++)
            {
                var v = new Visitor(city, 5000 + k, places[i].at);
                v.Goes(minutes * 60f);
                if (v.Free) free++;
            }
            said[i] = $"{free,3} of {tries} come away from {places[i]}";
        });
        return said.OrderBy(s => s).ToList();
    }

    static int Look(string[] args)
    {
        var near = new VisitorSkin.Near(VisitorsCity.Of(args[2], args[3]).skin);
        float[] n = args.Skip(4).Select(float.Parse).ToArray();
        float half = n[3], step = half / 10f;
        Console.WriteLine("floor under each place, from " + (n[1] + n[4]) + " down; x across, z up the page");
        Console.WriteLine("        " + string.Join(" ", Enumerable.Range(-10, 21).Select(i => $"{n[0] + i * step,6:0.0}")));
        for (int k = 10; k >= -10; k--)
            Console.WriteLine($"{n[2] + k * step,6:0.0}: " + string.Join(" ", Enumerable.Range(-10, 21).Select(i =>
            {
                float d = near.Floor(new Vector3(n[0] + i * step + 0.003f, n[1] + n[4], n[2] + k * step + 0.002f), 14f);
                return d < 14f ? $"{n[1] + n[4] - d,6:0.0}" : "     .";
            })));
        return 0;
    }

    static int Again(string[] args)
    {
        var v = new Visitor(VisitorsCity.Of(args[2], args[3]), int.Parse(args[4]));
        float to = float.Parse(args[5]), over = args.Length > 6 ? float.Parse(args[6]) : 3f;
        v.Goes(to - over);
        for (int i = 0; v.second < to; i++)
        {
            v.Goes(Visitor.Dt * 0.5f);
            if (i % Mathf.Max(1, Mathf.RoundToInt(over / 3f)) == 0) Console.WriteLine($"{v.second:0.00}: {v.at.x:0.000} {v.at.y:0.000} {v.at.z:0.000}");
        }
        return 0;
    }
}
