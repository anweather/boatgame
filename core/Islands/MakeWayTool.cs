// `dotnet run --project core/Islands -c Release -- make-way <what>` (#149, PeopleMakeWay): `grounds [out folder]` makes the ground the caps' and the stilts' people step aside on, holds it to the body that walks the drawn town (TownWalk) and writes the two small files; `walks <many> [place]` sends seeded walks through the three places and says what was wrong; `cost` times a frame of 150 people and four players; `film <route.json> <out folder>` writes a film's people from above, before and after.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class MakeWayTool
{
    static string Root
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine(d?.FullName ?? throw new DirectoryNotFoundException("unity/Assets/Boat/People"), "unity", "Assets", "Boat", "People");
        }
    }

    public static PeopleRows Rows => new(File.ReadAllText(Path.Combine(Root, "people.txt")), File.ReadAllText(Path.Combine(Root, "parts.txt")));
    public static Dictionary<string, PersonFrame> Frames => PersonFrame.Read(File.ReadAllText(Path.Combine(Root, "bodies.txt")));

    static WayPlace Place(string name) => name switch { "caps" => WayPlace.Caps(Rows, Frames), "stilts" => WayPlace.Stilts(Rows, Frames), "home" => WayPlace.Home(Rows, Frames), _ => throw new ArgumentException("caps, stilts or home") };

    public static int Run(string[] args) => (args.Length > 1 ? args[1] : "") switch
    {
        "grounds" => Grounds(args.Length > 2 ? args[2] : Path.Combine(Root, "Ways")),
        "walks" => Walks(int.Parse(args[2]), args.Length > 3 ? args[3].Split(',') : new[] { "caps", "stilts", "home" }),
        "cost" => Cost(),
        "one" => One(args[2], int.Parse(args[3]), args[4].Split(',').Select(int.Parse).ToArray()),
        _ => 1,
    };

    static int Grounds(string to)
    {
        Directory.CreateDirectory(to);
        foreach (var (key, make) in new (string, Func<WayGround>)[] { (CapLanding.Key, TownWayGround.OfCaps), (StiltQuarter.Key, TownWayGround.OfStilts) })
        {
            var clock = Stopwatch.StartNew();
            var g = make();
            double took = clock.Elapsed.TotalSeconds;
            string file = Path.Combine(to, key + ".bytes");
            using (var f = File.Create(file)) g.Write(f);
            Console.WriteLine($"{key}: made in {took:0.0} s, {g.Tiles} tiles, {new FileInfo(file).Length / 1024} kB");
            Held(key, WayGround.Read(File.ReadAllBytes(file)));
        }
        return 0;
    }

    static void Held(string key, WayGround g)
    {
        var plan = TestGroundVillages.Plan(key);
        var ground = TestGrounds.Use(key);
        var mesh = QuarterPieces.Village(plan, ground.Height);
        var drawn = mesh.skins.Select((s, i) => (i, s.triangles.Select(k => s.vertices[k]).ToList())).ToList();
        var lines = key == CapLanding.Key ? CapLanding.Plan.ways.Select(w => (w.line, w.half)).ToList() : plan.ways.ToList();
        var walk = new TownWalk(drawn, lines.SelectMany(w => w.line.Skip(1).Select((p, k) => (Vector2.Min(p, w.line[k]) - Vector2.one * (w.half + 2f), Vector2.Max(p, w.line[k]) + Vector2.one * (w.half + 2f)))), ground.Height, ground.Water);
        int both = 0, wrong = 0, shy = 0;
        foreach (var (line, half) in lines)
            for (float s = 0f; s < WayPlace.LengthOf(line); s += 0.7f)
            {
                var on = WayPlace.PointAt(line, s, out var way);
                for (float x = -half - 0.8f; x <= half + 0.8f; x += 0.4f)
                {
                    var p = on + new Vector2(way.y, -way.x) * x;
                    float y = g.Floor(p, float.NaN);
                    bool ours = g.Clear(p) > 0.1f && !float.IsNaN(y);
                    if (float.IsNaN(y)) y = key == CapLanding.Key ? CapLanding.HeightAt(p.x, p.y) : plan.DeckAt(p);
                    bool theirs = !float.IsInfinity(y) && walk.Near(new Vector3(p.x, y, p.y), 0.12f, 0.3f, 0.3f).Any(q => q.stands);
                    if (ours && theirs) both++;
                    else if (ours) wrong++;
                    else if (theirs) shy++;
                }
            }
        Console.WriteLine($"  held to the walked town: {both} places stand in both, {wrong} only here, {shy} only there");
    }

    static int Walks(int many, string[] places)
    {
        foreach (var name in places)
        {
            var clock = Stopwatch.StartNew();
            var place = Place(name);
            Console.WriteLine($"{place.name}: {place.folk.Count} people, ready in {clock.Elapsed.TotalSeconds:0.0} s");
            clock.Restart();
            var sum = new Dictionary<(WayManner, int), WayJudged>();
            for (int k = 0; k < many; k++)
            {
                var walk = WayWalk.Of(place, k, k % 2 == 0 ? 1 : 4);
                var j = WayJudged.Of(place, walk);
                if (!sum.TryGetValue((walk.manner, walk.players), out var all)) sum[(walk.manner, walk.players)] = all = new WayJudged();
                all.Add(j);
            }
            foreach (var kv in sum.OrderBy(q => q.Key)) Console.WriteLine($"  {kv.Key.Item1} by {kv.Key.Item2}: {kv.Value}");
            foreach (var s in sum.Values.SelectMany(j => j.said).Take(90)) Console.WriteLine("    " + s);
            Console.WriteLine($"  {many} walks in {clock.Elapsed.TotalSeconds:0.0} s");
        }
        return 0;
    }

    static int One(string place, int seed, int[] who)
    {
        var p = Place(place);
        int f = 0;
        var walk = WayWalk.Of(p, seed, seed % 2 == 0 ? 1 : 4);
        Console.WriteLine($"{walk.manner} by {walk.players} from {walk.start:0.0}");
        WayJudged.Of(p, walk, 30f, (t, way, clock, players, many) =>
        {
            if (f++ % 15 != 0) return;
            foreach (int i in who)
            {
                var a = way.Of(i);
                if (!a.on || a.behind == 0f) continue;
                var at = WayJudged.Flat(a.at);
                var s = p.folk.At(i, t - a.behind);
                Console.WriteLine($"{t - walk.start:0.0} {i} {s.who} at {at} own {WayJudged.Flat(s.at) - at} behind {a.behind:0.0} pace {a.pace:0.0} turn {a.turn:0}/{s.turn:0} {(a.waits ? "waits" : "")} {way.Told(i)}; near {string.Join(" ", Enumerable.Range(0, clock.Length).Where(k => k != i && way.Of(k).on && (WayJudged.Flat(way.Of(k).at) - at).magnitude < 1f).Select(k => $"{k}{WayJudged.Flat(way.Of(k).at) - at}"))}");
            }
        });
        return 0;
    }

    static int Cost()
    {
        Console.WriteLine(WayCost.Of());
        return 0;
    }
}
