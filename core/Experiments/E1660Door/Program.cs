// The Evening Door in broken rock (#1660), a look at a time: `e1660door look <kept folder> <columns|blocks> <step> <out folder> <eyes: name,name> [--wide 1200] [--light noon,low] [--grey]` bakes the squares those eyes see (falls and all kept in the folder) and draws them with the experiment's ray tracer; `make <kept folder> <columns|blocks> <step> <out folder>` bakes the whole ring and writes rock.bin; `weigh <folder of rock.bin>` says how many faces each eye is shown. Through ../E1661/run.mjs's way (run.mjs here) each step says its seconds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class E1660Program
{
    static void Say(string what) => Console.WriteLine(what);

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static int Main(string[] args)
    {
        string Given(string name, string or) => Array.IndexOf(args, name) is var i && i > 0 ? args[i + 1] : or;
        if (args[0] == "weigh")
        {
            Weighed(DoorRock.Read(args[1]));
            Hanging(DoorRock.Read(args[1]));
            WalkedUp(DoorRock.Read(args[1]));
            return 0;
        }
        if (args[0] == "pops")
        {
            var rock = DoorRock.Read(args[1]);
            int n = new IslandPlan { half = EveningDoorPlace.Half }.GridPoints(out float cell);
            Pops.Run(new DoorCliffs(rock, new float[n * n], n, cell, EveningDoorPlace.Half), new[] { new[] { 430f, 800f, 1520f }, new[] { 170f, 300f, 570f }, new[] { 80f, 90f, 120f } });
            return 0;
        }
        Directory.CreateDirectory(args[1]);
        var field = new DoorField(new DoorBig(), Path.Combine(args[1], "field.bin"));
        Say("the ring's big shapes and distances");
        if (args[0] == "map")
        {
            Mapped(field.big, args[2]);
            return 0;
        }
        if (args[0] == "shape")
        {
            var bare = new DoorSeen(field.big, Array.Empty<DoorPiece>());
            foreach (string n in args[3].Split(',')) bare.Draw(DoorEyes.All.First(e => e.name == n), "west", 800, true, 2, Path.Combine(args[2], $"shape-{n}.png"));
            Say("drawn");
            return 0;
        }
        var bake = new DoorBake(field, args[2] == "columns");
        if (Given("--say", "0") == "1") bake.says = Say;
        var tiles = bake.Tiles().ToList();
        Say($"{tiles.Count} squares of rock");
        bake.Falls(Path.Combine(args[1], "falls.bin"), tiles, Say);
        float step = Number(args[3]);
        if (args[0] == "make")
        {
            var all = new DoorPiece[tiles.Count];
            var plain = new DoorPiece[tiles.Count];
            int done = 0;
            Parallel.For(0, tiles.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
            {
                all[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true);
                plain[k] = bake.columns ? bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true, true) : all[k];
                if (System.Threading.Interlocked.Increment(ref done) % 12 == 0) Say($"{done} squares");
            });
            Say($"skinned, {all.Sum(p => (long)p.look.Length)} triangles, {all.Sum(p => p.stones.Count)} stones");
            var light = new DoorLight(all, plain, Say);
            var bytes = light.Packed(field.big, all.SelectMany(p => p.stones));
            File.WriteAllBytes(Path.Combine(args[4], DoorRock.FileName), bytes);
            Say($"kept: {bytes.Length / 1048576f:0.0} MB");
            return 0;
        }
        var eyes = args[5].Split(',').Select(n => DoorEyes.All.First(e => e.name == n)).ToList();
        string only = Given("--only", "");
        var shown = tiles.Where(t => only != "" ? only == $"{t.i},{t.j}" : eyes.Any(e => DoorEyes.Sees(e, new Vector2((t.i + 0.5f) * DoorBake.Tile, (t.j + 0.5f) * DoorBake.Tile), Number(Given("--reach", "2600"))))).ToList();
        var pieces = new DoorPiece[shown.Count];
        bool stones = Given("--stones", "1") == "1";
        Parallel.For(0, shown.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => pieces[k] = bake.Kept(args[1], shown[k].i, shown[k].j, step, stones));
        Say($"{shown.Count} squares skinned, {pieces.Sum(p => (long)p.look.Length)} triangles, {pieces.Sum(p => p.stones.Count)} stones");
        var seen = new DoorSeen(field.big, pieces);
        Say("boxed for rays");
        foreach (var e in eyes)
            foreach (string light in Given("--light", "noon").Split(','))
            {
                string path = Path.Combine(args[4], $"{e.name}-{light}.png");
                seen.Draw(e, light, int.Parse(Given("--wide", "1200")), args.Contains("--grey"), int.Parse(Given("--each", "2")), path);
                Say(path);
            }
        return 0;
    }

    static void Weighed(DoorRock rock)
    {
        Say($"{rock.cubes.Count} cubes; whole ring at each fineness: {string.Join(", ", Enumerable.Range(0, DoorRock.Levels).Select(k => rock.cubes.Sum(c => c.levels[k].Faces)))}, far {rock.far.Faces}; feet {rock.cubes.Sum(c => c.feet.Faces)}; {rock.stones.Length} stones");
        foreach (var e in DoorEyes.All)
        {
            int near = 0, rest = 0, seen = 0, hems = 0, drawn = 0;
            if (rock.FarOnly(e.at)) rest = rock.far.Faces;
            else
                foreach (var c in rock.cubes)
                {
                    int level = DoorRock.LevelAt(c, e.at), faces = c.levels[level].Faces;
                    var middle = (c.lo + c.hi) * 0.5f;
                    if (DoorEyes.Sees(e, new Vector2(middle.x, middle.z), 9000f)) seen += faces;
                    if (level == 0) near += faces;
                    else rest += faces;
                    if (faces > 0) drawn++;
                    if (level < 3) hems += DoorRock.Shell(c.levels[level]).curtain.Length / 3;
                }
            var stones = rock.stones.GroupBy(s => (s.at - e.at).magnitude is var off && !DoorRock.Shows(s, e.at) ? 2 : off < 80f ? 0 : 1).ToDictionary(g => g.Key, g => g.Sum(s => rock.shapeFaces[s.shape].Length / 3));
            Say($"{e.name,8}: finest within {DoorRock.ShownTo[0]} m {near}, the rest {rest}, of both before the eye about {seen}, curtains {hems}, cubes {drawn}, stones near {stones.GetValueOrDefault(0)} and farther {stones.GetValueOrDefault(1)}");
        }
    }

    static void Hanging(DoorRock rock)
    {
        var index = new Dictionary<(int, int, int), int>();
        var up = new List<int>();
        var at = new List<Vector3>();
        var faces = new List<(int a, int b, int c)>();
        int Top(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        foreach (var c in rock.cubes)
        {
            var s = c.levels[0];
            var own = Array.ConvertAll(s.at, p =>
            {
                var key = (Mathf.RoundToInt(p.x * 128f), Mathf.RoundToInt(p.y * 128f), Mathf.RoundToInt(p.z * 128f));
                if (!index.TryGetValue(key, out int k))
                {
                    index[key] = k = up.Count;
                    up.Add(k);
                    at.Add(p);
                }
                return k;
            });
            for (int t = 0; t < s.tris.Length; t += 3)
            {
                faces.Add((own[s.tris[t]], own[s.tris[t + 1]], own[s.tris[t + 2]]));
                up[Top(own[s.tris[t]])] = Top(own[s.tris[t + 1]]);
                up[Top(own[s.tris[t + 2]])] = Top(own[s.tris[t + 1]]);
            }
        }
        var volumes = faces.GroupBy(f => Top(f.a)).ToDictionary(g => g.Key, g => g.Sum(f => Vector3.Dot(at[f.a] - at[g.Key], Vector3.Cross(at[f.b] - at[g.Key], at[f.c] - at[g.Key]))) / 6f);
        var bodies = Enumerable.Range(0, at.Count).GroupBy(Top).Select(g => (volume: volumes.GetValueOrDefault(g.Key), faces: faces.Count(f => Top(f.a) == g.Key), lo: g.Select(k => at[k]).Aggregate(Vector3.Min), hi: g.Select(k => at[k]).Aggregate(Vector3.Max))).ToList();
        var loose = bodies.Where(b => b.lo.y > 3f && (b.hi - b.lo).magnitude > 1.5f).OrderByDescending(b => (b.hi - b.lo).magnitude).ToList();
        Say($"{bodies.Count} bodies of stone; {loose.Count} longer than 1.5 m touch nothing: {string.Join("; ", loose.Take(12).Select(b => $"{(b.hi - b.lo).magnitude:0} m, {b.volume:0.0} m3, {b.faces} faces at {(b.lo + b.hi) * 0.5f}"))}");
    }

    static void WalkedUp(DoorRock rock)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        foreach (var c in rock.cubes)
        {
            int first = at.Count;
            at.AddRange(c.feet.at);
            foreach (int t in c.feet.tris) tris.Add(first + t);
        }
        var rays = new Rays(at, tris, new List<int>(new int[tris.Count / 3]));
        var big = new DoorBig();
        var way = EveningDoorIsle.WayUp;
        int steps = 0, onRock = 0, over = 0;
        float worst = 0f, steepest = 0f, before = float.NaN;
        for (int k = 1; k < way.Length; k++)
            for (float t = 0f; t < (way[k] - way[k - 1]).magnitude; t += 1f)
            {
                var p = way[k - 1] + (way[k] - way[k - 1]).normalized * t;
                float ground = DoorBig.Of(big.was, p.x, p.y), down = 6f, up = 2.2f;
                bool changed = rock.Ground(p, out _, out bool rocky);
                bool stone = rays.Hit(new Vector3(p.x, ground + 3f, p.y), Vector3.down, ref down) >= 0;
                float stands = stone ? Mathf.Max(ground + 3f - down, rocky ? -99f : ground) : rocky ? float.NaN : ground;
                steps++;
                if (stone && stands > ground) onRock++;
                if (float.IsNaN(stands)) Say($"no ground at {p}");
                else
                {
                    if (rays.Hit(new Vector3(p.x, stands + 0.2f, p.y), Vector3.up, ref up) >= 0) over++;
                    worst = Mathf.Max(worst, Mathf.Abs(stands - ground));
                    if (!float.IsNaN(before)) steepest = Mathf.Max(steepest, Mathf.Abs(stands - before));
                }
                before = stands;
            }
        Say($"the way up, {steps} m: {onRock} m on the rock, at most {worst:0.00} m off the study's ground, a step of {steepest:0.00} m at most, {over} places with stone over a walker's head");
    }

    static void Mapped(DoorBig big, string path)
    {
        using var w = new BinaryWriter(File.Create(path));
        foreach (var a in new[] { big.was, big.now, big.rocky, big.kept })
            foreach (float v in a) w.Write(v);
    }
}
