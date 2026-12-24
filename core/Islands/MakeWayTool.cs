// `dotnet run --project core/Islands -c Release -- make-way <what>` (#149, PeopleMakeWay): `grounds [out folder]` makes the ground the caps' and the stilts' people step aside on, holds it to the body that walks the drawn town (TownWalk) and writes the two small files; `walks <many> [place]` sends seeded walks through the three places and says what was wrong; `cost` times a frame of 150 people and four players; `film <route.json> <out folder>` writes a film's people from above, before and after.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("make-way")]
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
        "grounds" => Grounds(args.Length > 2 ? args[2] : Path.Combine(Root, "..", "..", "Resources", "Ways")),
        "walks" => Walks(int.Parse(args[2]), args.Length > 3 ? args[3].Split(',') : new[] { "caps", "stilts", "home" }),
        "cost" => Cost(),
        "at" => At(float.Parse(args[2]), float.Parse(args[3])),
        "film" => Film(args[2], args[3]),
        "one" => One(args[2], int.Parse(args[3]), args[4].Split(',').Select(int.Parse).ToArray()),
        _ => 1,
    };

    static int Grounds(string to)
    {
        Directory.CreateDirectory(to);
        foreach (var (key, make) in new (string, Func<Func<float, float, float, float>, WayGround>)[] { (CapLanding.Key, CapWayGround.Made), (StiltQuarter.Key, StiltWayGround.Made) })
        {
            var clock = Stopwatch.StartNew();
            var walk = Walked(key);
            var g = make((x, z, floor) => float.IsInfinity(floor) ? floor : walk.Near(new Vector3(x, floor, z), WayGround.Cell * 0.3f, 0.12f, 1.3f).Where(s => s.stands && s.reached).Select(s => s.at.y).DefaultIfEmpty(floor).Min());
            string file = Path.Combine(to, key + ".bytes");
            using (var f = File.Create(file)) g.Write(f);
            Console.WriteLine($"{key}: made in {clock.Elapsed.TotalSeconds:0.0} s, {g.Tiles} tiles, {new FileInfo(file).Length / 1024} kB");
            Held(key, walk, WayGround.Read(File.ReadAllBytes(file)));
        }
        return 0;
    }

    static List<(Vector2[] line, float half)> Lines(string key) => key == CapLanding.Key ? CapLanding.Plan.ways.Select(w => (w.line, w.half)).ToList() : TestGroundVillages.Plan(key).ways.ToList();

    static TownWalk Walked(string key)
    {
        var plan = TestGroundVillages.Plan(key);
        var ground = TestGrounds.Use(key);
        var mesh = QuarterPieces.Village(plan, ground.Height);
        var drawn = mesh.skins.Select((s, i) => (i, s.triangles.Select(k => s.vertices[k]).ToList())).ToList();
        var walk = new TownWalk(drawn, Lines(key).SelectMany(w => w.line.Skip(1).Select((p, k) => (Vector2.Min(p, w.line[k]) - Vector2.one * (w.half + 6f), Vector2.Max(p, w.line[k]) + Vector2.one * (w.half + 6f)))), ground.Height, ground.Water);
        foreach (var (line, _) in Lines(key))
            foreach (var p in line)
            {
                walk.SetDown(new Vector3(p.x, key == CapLanding.Key ? CapLanding.HeightAt(p.x, p.y) : plan.DeckAt(p), p.y), 0.8f, 0.4f);
                walk.Walk();
            }
        return walk;
    }

    static void Held(string key, TownWalk walk, WayGround g)
    {
        var plan = TestGroundVillages.Plan(key);
        var lines = Lines(key);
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
            foreach (var s in sum.Values.SelectMany(j => j.said).OrderBy(q => q.Contains("stepped to") ? 0 : 1).Take(90)) Console.WriteLine("    " + s);
            Console.WriteLine($"  {many} walks in {clock.Elapsed.TotalSeconds:0.0} s");
        }
        return 0;
    }

    static int At(float x, float z)
    {
        var plan = TestGroundVillages.Plan(CapLanding.Key);
        var ground = TestGrounds.Use(CapLanding.Key);
        float y = CapLanding.HeightAt(x, z);
        Console.WriteLine($"floor {y:0.00}, drawn ground {ground.Height(x, z):0.00}");
        void Says(string name, KitMesh m)
        {
            foreach (var k in m.skins)
            {
                var hit = Enumerable.Range(0, k.triangles.Count / 3).SelectMany(t => Enumerable.Range(0, 66).Select(q => (u: q % 11 / 10f, v: q / 11 / 5f)).Where(q => q.u + q.v <= 1f).Select(q => k.vertices[k.triangles[t * 3]] * (1f - q.u - q.v) + k.vertices[k.triangles[t * 3 + 1]] * q.u + k.vertices[k.triangles[t * 3 + 2]] * q.v)).Where(p => Mathf.Abs(p.x - x) < 0.2f && Mathf.Abs(p.z - z) < 0.2f).ToList();
                if (hit.Count > 0) Console.WriteLine($"  {name} {k.look}: {hit.Min(p => p.y) - y:0.00} to {hit.Max(p => p.y) - y:0.00} over the floor");
            }
        }
        foreach (var (recipe, corner, turn) in plan.pieces)
        {
            if (new Vector2(corner.x - x, corner.z - z).magnitude > 40f) continue;
            var m = new KitMesh();
            m.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
            Says(recipe.type, m);
        }
        foreach (var b in plan.buildings.Where(b => (b.at - new Vector2(x, z)).magnitude < 12f)) Console.WriteLine($"  near {b.household.name} {CapLanding.OffPlot(b, new Vector2(x, z)):0.0} m off");
        return 0;
    }

    static int Film(string route, string to)
    {
        Directory.CreateDirectory(to);
        using var read = System.Text.Json.JsonDocument.Parse(File.ReadAllText(route));
        var r = read.RootElement;
        var line = r.GetProperty("points").EnumerateArray().Select(p => new Vector2(p[0].GetSingle(), p[1].GetSingle())).ToArray();
        line = SettlementSums.Curve(line, 8);
        float start = r.GetProperty("start").GetSingle(), seconds = r.GetProperty("seconds").GetSingle(), pace = r.GetProperty("pace").GetSingle(), stopAt = r.GetProperty("stopAt").GetSingle(), stops = r.GetProperty("stops").GetSingle();
        const float rate = 60f;
        var place = Place(r.GetProperty("place").GetString());
        float before = stopAt / pace, eases = 0.5f, length = WayPlace.LengthOf(line);
        int all = (int)(seconds * rate) + 1;
        var at = new Vector2[all];
        var gone = 0f;
        float speed = pace;
        for (int f = 0; f < all; f++)
        {
            float t = f / rate, wants = t > before && t < before + stops ? 0f : pace;
            speed = Mathf.MoveTowards(speed, wants, pace / eases / rate);
            at[f] = WayPlace.PointAt(line, gone += speed / rate, out _);
        }
        Console.WriteLine($"walked {gone:0.0} of {length:0.0} m");
        var walk = new WayWalk { players = 1, start = start, seconds = seconds, at = (t, into) =>
        {
            int f = Mathf.Clamp(Mathf.RoundToInt(t * rate), 1, all - 1);
            into[0] = new WayPlayer { at = new Vector3(at[f].x, place.ground.Floor(at[f], 0f), at[f].y), going = (at[f] - at[f - 1]) * rate };
            return 1;
        } };
        if (to.EndsWith("find"))
        {
            foreach (float when in Enumerable.Range(1, 64).Select(q => q * 10f))
            {
                walk.start = when;
                var found = WayJudged.Of(place, walk);
                Console.WriteLine($"{when:0}: met {found.met}, aside {found.aside}, waited {found.waits}, run into {found.runInto}, too near {found.tooNear}, through {found.through}, behind {found.longestBehind:0.0}");
            }
            return 0;
        }
        var paths = Enumerable.Range(0, place.folk.Count).Select(_ => new List<object>()).ToArray();
        int k = 0;
        var j = WayJudged.Of(place, walk, rate, (t, way, clock, players, many) =>
        {
            if (k++ % 6 != 0) return;
            for (int i = 0; i < clock.Length; i++)
            {
                var a = way.Of(i);
                var on = a.on ? a.at : clock[i];
                if ((WayJudged.Flat(on) - at[Math.Min(all - 1, k)]).magnitude > 24f) continue;
                paths[i].Add(new[] { t - start, on.x, on.z, clock[i].x, clock[i].z, a.on ? (float)a.sign : 0f, a.on ? a.behind : 0f, a.on ? a.turn : place.folk.At(i, t).turn, a.on ? a.pace : -1f });
            }
        });
        Console.WriteLine(j);
        foreach (var w in j.said) Console.WriteLine("  " + w);
        float lx = at.Min(p => p.x) - 9f, hx = at.Max(p => p.x) + 9f, lz = at.Min(p => p.y) - 8f, hz = at.Max(p => p.y) + 8f;
        var shut = new List<int[]>();
        for (float x = lx; x < hx; x += 0.2f)
            for (float z = lz; z < hz; z += 0.2f)
                if (place.ground.Clear(new Vector2(x, z)) <= 0.02f) shut.Add(new[] { (int)((x - lx) / 0.2f), (int)((z - lz) / 0.2f) });
        float Up(int f) => place.ground.Floor(at[f], 0f) + 1.62f;
        var ups = Enumerable.Range(0, all).Select(Up).ToArray();
        float Eased(int f) => Enumerable.Range(f - 14, 29).Average(q => ups[Mathf.Clamp(q, 0, all - 1)]);
        Vector2 Looks(int f)
        {
            var sum = Vector2.zero;
            for (int q = f - 20; q <= f + 45; q += 5) sum += at[Mathf.Clamp(q + 40, 1, all - 1)] - at[Mathf.Clamp(q, 0, all - 1)];
            return sum.magnitude > 0.05f ? sum.normalized : (at[Math.Min(all - 1, f + 90)] - at[Math.Max(0, f - 90)]).normalized;
        }
        var frames = Enumerable.Range(0, all).Select(f => new { at = new[] { at[f].x, place.ground.Floor(at[f], 0f), at[f].y }, eye = new[] { at[f].x, Eased(f), at[f].y }, look = new[] { at[f].x + Looks(f).x * 6f, Eased(f) - 0.45f, at[f].y + Looks(f).y * 6f } }).ToArray();
        File.WriteAllText(Path.Combine(to, "walk.json"), System.Text.Json.JsonSerializer.Serialize(new { start, rate, seconds, frames }));
        File.WriteAllText(Path.Combine(to, "paths.json"), System.Text.Json.JsonSerializer.Serialize(new { lx, lz, hx, hz, seconds, player = at.Where((_, f) => f % 6 == 0).Select(p => new[] { p.x, p.y }), who = Enumerable.Range(0, paths.Length).Select(i => place.folk.At(i, start).who.ToString()), names = place.life.people.Select(p => p.name), paths, shut, signs = Enum.GetNames<WaySign>() }));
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
                if (!a.on) continue;
                var at = WayJudged.Flat(a.at);
                var s = p.folk.At(i, t - a.behind);
                Console.WriteLine($"{t - walk.start:0.0} {i} {s.who} at {at} own {WayJudged.Flat(s.at) - at} behind {a.behind:0.0} pace {a.pace:0.0} turn {a.turn:0}/{s.turn:0} {(a.waits ? "waits" : "")} {way.Told(i)}; players {string.Join(" ", Enumerable.Range(0, many).Select(p => (WayJudged.Flat(players[p].at) - at).ToString()))}; near {string.Join(" ", Enumerable.Range(0, clock.Length).Where(k => k != i && way.Of(k).on && (WayJudged.Flat(way.Of(k).at) - at).magnitude < 1f).Select(k => $"{k}{WayJudged.Flat(way.Of(k).at) - at}"))}");
            }
        });
        return 0;
    }

    static int Cost()
    {
        Console.WriteLine(WayCost.Of(() => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency));
        return 0;
    }
}
