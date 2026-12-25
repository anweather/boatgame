// The Evening Door in broken rock (#1660), a look at a time: `e1660door look <kept folder> <step> <out folder> <eyes: name,name> [--wide 1200] [--light noon,low] [--grey]` bakes the squares those eyes see (falls and all kept in the folder) and draws them with the experiment's ray tracer; `make <kept folder> <step> <out folder> <the island's folder in StreamingAssets>` bakes the whole ring, lets fall what has no hold, lays the stones and writes rock.bin; `draft <kept folder> <step> <out folder> [--upto <the last square east>] [--near 1]` a quick look: nothing falls, no stones lie, and without --near nothing is as fine as from close by; `strew <kept folder> <step> <out folder> <the island's folder>` lays more of the fresh scars' stones on a rock.bin already made; `graft <kept folder> <step> <out folder> <folder of rock.bin> [--only 1,1/1,2]` the squares named made anew and set into a rock.bin already made (DoorGraft); `weigh <folder of rock.bin>` says how many faces each eye is shown; `holes <folder of rock.bin>` says from each eye how much of the rock's inside is seen through its skin and where; `fallen <folder of rock.bin>` the largest stones that would have no hold as drawn; `from <folder of rock.bin> <out folder> <name:eye x,y,z,look x,y,z,lens[:light]/...>` draws a file already made. Through ../E1661/run.mjs's way (run.mjs here) each step says its seconds.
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
        if (args[0] == "from")
        {
            Drawn(DoorRock.Read(args[1]), args[2], args[3], int.Parse(Given("--wide", "960")), int.Parse(Given("--each", "2")), args.Contains("--grey"));
            return 0;
        }
        if (args[0] == "fallen")
        {
            foreach (var (cubes, at) in DoorStanding.Fallen(DoorRock.Read(args[1]), 0).OrderByDescending(f => f.cubes).Take(12)) Say($"{cubes} m3 without a hold at {at}");
            return 0;
        }
        if (args[0] == "holes")
        {
            Holed(DoorRock.Read(args[1]), Number(Given("--east", "9999")));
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
            foreach (string n in args[3].Split(',')) bare.Draw(DoorEyes.All.First(e => e.name == n), "side", 800, true, 2, Path.Combine(args[2], $"shape-{n}.png"));
            Say("drawn");
            return 0;
        }
        var bake = new DoorBake(field);
        if (Given("--say", "0") == "1") bake.says = Say;
        if (args[0] == "strew")
        {
            Strewn(bake, args[4], Path.Combine(args[3], DoorRock.FileName));
            return 0;
        }
        var tiles = bake.Tiles().ToList();
        Say($"{tiles.Count} squares of rock");
        if (args[0] == "graft") tiles = Given("--only", "0,1/1,1/2,1/0,2/1,2/2,2").Split('/').Select(t => t.Split(',')).Select(t => (int.Parse(t[0]), int.Parse(t[1]))).Where(tiles.Contains).ToList();
        bake.Falls(Path.Combine(args[1], "falls.bin"), tiles, Say);
        float step = Number(args[2]);
        foreach (var s in bake.scars.found.all) Say($"a fresh scar {s.wide:0} by {s.tall:0} m, {s.deep:0.0} deep, at {s.middle}, foot {s.foot}, outward {s.outward}, one of {bake.scars.found.stretches} stretches");
        if (args[0] == "scars")
        {
            foreach (string s in bake.scars.said) Say(s);
            return 0;
        }
        if (args[0] == "caves")
        {
            bake.caves.Asked((x, z) => bake.Body(Mathf.FloorToInt(x / DoorBake.Tile), Mathf.FloorToInt(z / DoorBake.Tile)), Say);
            return 0;
        }
        if (args[0] == "graft")
        {
            var own = new DoorPiece[tiles.Count];
            var bare = new DoorPiece[tiles.Count];
            var broadly = new DoorPiece[tiles.Count];
            Parallel.For(0, 3 * tiles.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => new[] { own, bare, broadly }[k % 3][k / 3] = bake.Kept(args[1], tiles[k / 3].i, tiles[k / 3].j, step, false, k % 3 > 0, k % 3 == 2));
            Say($"skinned, {own.Sum(p => (long)p.look.Length)} triangles");
            var fresh = DoorRock.Of(new DoorLight(own, bare, broadly, Say).Packed(field.big, new List<RockPiece>(), bake.scars.found.all));
            File.WriteAllBytes(Path.Combine(args[3], DoorRock.FileName), DoorGraft.Set(DoorRock.Read(args[4]), fresh, tiles));
            return 0;
        }
        if (args[0] == "draft")
        {
            float upTo = Number(Given("--upto", "6"));
            tiles.RemoveAll(t => t.i > upTo);
            var rough = new DoorPiece[tiles.Count];
            var close = new DoorPiece[tiles.Count];
            var broadly = new DoorPiece[tiles.Count];
            bool near = Given("--near", "0") == "1";
            Parallel.For(0, tiles.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
            {
                rough[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true, true);
                broadly[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true, true, true);
                close[k] = near ? bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true) : rough[k];
            });
            Say($"skinned, {rough.Sum(p => (long)p.look.Length)} triangles, {bake.caves.Count} caves");
            var drafted = new DoorLight(close, rough, broadly, Say);
            var bare = DoorRock.Of(drafted.Packed(field.big, new List<RockPiece>(), bake.scars.found.all));
            var blocks = new DoorLaid(DoorStanding.Bed(bare, EveningDoorHanded.Read(Given("--isle", "unity/Assets/StreamingAssets/EveningDoor"), bare))).Lay(DoorBlocks.Of(field, bake.heaps).Where(p => p.at.x < (upTo + 1f) * DoorBake.Tile), Clear(bake));
            Say($"{blocks.Count} great blocks at the foot of {DoorBlocks.Of(field, bake.heaps).Count(p => p.at.x < (upTo + 1f) * DoorBake.Tile)}: {string.Join(", ", blocks.Select(p => $"{2f * p.round:0} m at {p.at}"))}");
            File.WriteAllBytes(Path.Combine(args[3], DoorRock.FileName), drafted.Packed(field.big, blocks, bake.scars.found.all));
            return 0;
        }
        if (Given("--hold", "1") == "1") bake.Hold(Path.Combine(args[1], "cubes.bin"), tiles, Say);
        if (args[0] == "hold") return 0;
        if (args[0] == "lay")
        {
            var kept = tiles.Select(t => bake.Kept(args[1], t.i, t.j, step, true)).ToArray();
            Laid(bake, tiles, kept, DoorRock.Read(args[3]), args[4]);
            return 0;
        }
        if (args[0] == "make")
        {
            var all = new DoorPiece[tiles.Count];
            var plain = new DoorPiece[tiles.Count];
            var broad = new DoorPiece[tiles.Count];
            int done = 0;
            Parallel.For(0, tiles.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
            {
                all[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true);
                plain[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true, true);
                broad[k] = bake.Kept(args[1], tiles[k].i, tiles[k].j, step, true, true, true);
                if (System.Threading.Interlocked.Increment(ref done) % 12 == 0) Say($"{done} squares");
            });
            Say($"skinned, {all.Sum(p => (long)p.look.Length)} triangles, {all.Sum(p => p.stones.Count)} stones");
            bool Grounded(Vector3 p) => field.big.Rocky(p.x, p.z) < 3f && Mathf.Abs(p.y - field.big.Height(p.x, p.z)) < 4f;
            var light = new DoorLight(all, plain, broad, Say, Grounded);
            var before = new List<(int i, int j)>();
            int stuck = 0;
            for (int again = 0; again < MostAgain; again++)
            {
                var hurt = bake.Holding.Seen(light.levels[0].at, light.levels[0].tris);
                Say($"the skin as drawn asked: {hurt.Count} squares to skin again");
                if (hurt.Count <= FewHurt)
                {
                    var hanging = DoorStanding.Fallen(DoorRock.Of(light.Packed(field.big, new List<RockPiece>(), bake.scars.found.all)), 0);
                    foreach (var (cubes, at) in hanging.Where(h => h.cubes > 2)) Say($"{cubes} m3 hangs at {at}");
                    if (hanging.All(h => h.cubes < DoorStanding.Crumb)) break;
                    hurt = hurt.Union(bake.Holding.Loosed(hanging, 1f + stuck)).OrderBy(t => t).ToList();
                    stuck = hurt.SequenceEqual(before) ? stuck + 1 : 0;
                    before = hurt;
                    Say($"as kept in the file: {hurt.Count} squares to skin again");
                }
                if (hurt.Count == 0) break;
                bake.Holding.Settle(Say);
                Parallel.ForEach(hurt, new ParallelOptions { MaxDegreeOfParallelism = 4 }, t =>
                {
                    int k = tiles.IndexOf(t);
                    var stones = all[k].stones;
                    all[k] = bake.Kept(args[1], t.i, t.j, step, false, false, false, again + 1);
                    all[k].stones = stones;
                });
                light = new DoorLight(all, plain, broad, Say, Grounded);
            }
            var laid = Laid(bake, tiles, all, DoorRock.Of(light.Packed(field.big, new List<RockPiece>(), bake.scars.found.all)), args[4]);
            var bytes = light.Packed(field.big, laid, bake.scars.found.all);
            for (var said = Read(); said.faults.Count > 0; said = Read())
            {
                laid.RemoveAll(p => said.faults.Any(f => (f.at - p.at).magnitude < 0.06f));
                bytes = light.Packed(field.big, laid, bake.scars.found.all);
            }
            StonesLie Read() => DoorStanding.Lying(DoorRock.Of(bytes), EveningDoorHanded.Read(args[4], DoorRock.Of(bytes)));
            Say($"as read back from the file: {Read()}");
            File.WriteAllBytes(Path.Combine(args[3], DoorRock.FileName), bytes);
            Say($"kept: {bytes.Length / 1048576f:0.0} MB");
            return 0;
        }
        var eyes = args[4].Split(',').Select(n => DoorEyes.All.First(e => e.name == n)).ToList();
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
                string path = Path.Combine(args[3], $"{e.name}-{light}.png");
                seen.Draw(e, light, int.Parse(Given("--wide", "1200")), args.Contains("--grey"), int.Parse(Given("--each", "2")), path);
                Say(path);
            }
        return 0;
    }

    const int Stones = 16100, MostRounds = 24, MostAgain = 24, FewHurt = 4;

    static Func<RockPiece, Vector3, bool> Clear(DoorBake bake) => (p, at) => bake.MayLie(p, at) && at.y + 0.6f * p.round > 1f;

    static List<RockPiece> Laid(DoorBake bake, List<(int i, int j)> tiles, DoorPiece[] all, DoorRock rock, string folder)
    {
        var bed = new DoorLaid(DoorStanding.Bed(rock, EveningDoorHanded.Read(folder, rock)));
        var laid = bed.Lay(DoorBlocks.Of(bake.field, bake.heaps), Clear(bake));
        Say($"{laid.Count} great blocks at the foot, the largest {laid.Select(p => p.volume).DefaultIfEmpty().Max():0} m3");
        laid.AddRange(bed.Lay(all.SelectMany(p => p.stones), bake.MayLie));
        laid.AddRange(bed.Lay(bake.scars.Strewn(), bake.MayLie, true));
        int fallen = laid.Count;
        for (int round = 0; round < MostRounds && laid.Count < Stones; round++) laid.AddRange(bed.Lay(bake.Strewn(tiles, round), bake.MayLie).Take(Stones - laid.Count));
        Say($"{laid.Count} stones laid, {fallen} of them from where they fell; in all {string.Join(", ", bed.fates.Select(f => $"{f.Value} {f.Key}"))}");
        Say($"asked again: {bed.Asked(laid)}");
        return laid;
    }

    static void Strewn(DoorBake bake, string isle, string to)
    {
        var from = File.ReadAllBytes(Path.Combine(isle, DoorRock.FileName));
        var rock = DoorRock.Of(from);
        var bed = new DoorLaid(DoorStanding.Bed(rock, EveningDoorHanded.Read(isle, rock)));
        bed.Already(rock.stones.Select(s => DoorStanding.Resting(rock, s)));
        var laid = bed.Lay(bake.scars.Strewn(), bake.MayLie, true);
        Say($"{laid.Count} stones laid on {rock.stones.Length}; {string.Join(", ", bed.fates.Select(f => $"{f.Value} {f.Key}"))}");
        byte[] bytes;
        StonesLie said;
        do
        {
            bytes = DoorLight.WithStones(from, rock, laid);
            said = DoorStanding.Lying(DoorRock.Of(bytes), EveningDoorHanded.Read(isle, DoorRock.Of(bytes)));
        }
        while (laid.RemoveAll(p => said.faults.Any(f => (f.at - p.at).magnitude < 0.06f)) > 0);
        Say($"as read back from the file: {said}");
        File.WriteAllBytes(to, bytes);
        Say($"kept: {laid.Count} more stones, {bytes.Length / 1048576f:0.0} MB");
    }

    static void Drawn(DoorRock rock, string folder, string eyes, int wide, int each, bool grey)
    {
        var pieces = rock.cubes.Select(c => new DoorPiece { at = c.levels[0].at, tris = c.levels[0].tris, look = c.levels[0].look }).ToList();
        foreach (var s in rock.stones)
        {
            var p = DoorStones.Of(s.shape, 1f);
            float own = 0f;
            foreach (var c in DoorStones.All[s.shape].Corners()) own = Mathf.Max(own, (c - DoorStones.Middle(s.shape)).magnitude);
            float by = s.size * own / p.round;
            for (int k = 0; k < p.corners.Length; k++) p.corners[k] *= by;
            (p.at, p.turn, p.winter) = (s.at, s.turn, s.fresh ? 40 : 30);
            p.Stand();
            pieces[0].stones.Add(p);
        }
        var seen = new DoorSeen(new DoorBig(), pieces);
        Directory.CreateDirectory(folder);
        foreach (string one in eyes.Split('/'))
        {
            var part = one.Split(':');
            var v = part[1].Split(',').Select(Number).ToArray();
            seen.Draw(new Eye(part[0], new Vector3(v[0], v[1], v[2]), new Vector3(v[3], v[4], v[5]), v[6]), part.Length > 2 ? part[2] : "noon", wide, grey, each, Path.Combine(folder, part[0] + ".png"));
            Say(part[0]);
        }
    }

    static void Holed(DoorRock rock, float east)
    {
        const int Wide = 960, High = 540;
        foreach (var e in DoorEyes.All)
        {
            var at = new List<Vector3>();
            var tris = new List<int>();
            void Put(DoorRockSkin s)
            {
                int first = at.Count;
                at.AddRange(s.at);
                foreach (int t in s.tris) tris.Add(first + t);
            }
            if (rock.FarOnly(e.at)) Put(rock.far);
            else
                foreach (var c in rock.cubes) Put(c.levels[DoorRock.LevelAt(c, e.at)]);
            var rays = new Rays(at, tris, new List<int>(new int[tris.Count / 3]));
            Vector3 ahead = (e.look - e.at).normalized, right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
            float tan = Mathf.Tan(0.5f * e.lens * Mathf.Deg2Rad);
            var seen = new System.Collections.Concurrent.ConcurrentBag<Vector3>();
            Parallel.For(0, High, new ParallelOptions { MaxDegreeOfParallelism = 4 }, y =>
            {
                for (int x = 0; x < Wide; x++)
                {
                    var way = (ahead + right * (tan * (2f * (x + 0.5f) / Wide - 1f)) + up * (tan * (High - 2f * y - 1f) / Wide)).normalized;
                    float far = 9000f;
                    int hit = rays.Hit(e.at, way, ref far);
                    if (hit < 0) continue;
                    var p = e.at + way * far;
                    if (p.x < east && p.y > 0.5f && Vector3.Dot(Vector3.Cross(rays.e1[hit], rays.e2[hit]), way) > 0f) seen.Add(p);
                }
            });
            var places = seen.GroupBy(p => (Mathf.RoundToInt(p.x / 12f), Mathf.RoundToInt(p.y / 12f), Mathf.RoundToInt(p.z / 12f))).OrderByDescending(g => g.Count()).Take(4);
            Say($"{e.name,8}: {seen.Count} dots in {Wide * High} show the inside of the rock; {string.Join("; ", places.Select(g => $"{g.Count()} by {g.First()}"))}");
        }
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
