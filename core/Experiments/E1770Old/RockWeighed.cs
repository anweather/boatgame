// What an island's broken rock weighs in triangles, part by part, from the four places one sees it (#1770): `weigh <world> <on|off> <key ...>` raises each with its rivers and its cliffs, stands the eye at the landing, half way up the walk, at the view and at the island's highest place, and splits what the stream would show there by fineness into bare rock, turf, loose stones and the curtains at the edges; RIVERS=0 leaves the rivers out, LEVELS=1 says each fineness, EDGES=1 the points along the seams, HIDDEN=1 the faces seen from nowhere. `afar <world> <key> <metres ...>` finds a crag and eyes that far from it for the ashore bench; TRY="<slacks>;<seams>|..." `whole <world> <key>` asks whether the hill is shut at each.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RockWeighed
{
    public struct Weight
    {
        public long rock, turf, stones, curtain;

        public long All => rock + turf + stones + curtain;

        public static Weight operator +(Weight a, Weight b) => new() { rock = a.rock + b.rock, turf = a.turf + b.turf, stones = a.stones + b.stones, curtain = a.curtain + b.curtain };

        public override string ToString() => $"{All / 1000.0:0} (rock {rock / 1000.0:0}, turf {turf / 1000.0:0}, stones {stones / 1000.0:0}, curtains {curtain / 1000.0:0})";
    }

    public static (RaisedIsland island, IslandShape shape, GrowthTrail trail, string kind) Raised(int world, bool on, int key)
    {
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = Environment.GetEnvironmentVariable("PLAINLAND") == null;
        IslandsKept.Folder = null;
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder, CliffLayersSwitch.On) = (true, true, "unity/Assets/StreamingAssets/" + WallSets.FolderName, Environment.GetEnvironmentVariable("PLAINLAND") == null);
        IslandWorld.Current.OldLand = on;
        var source = MadeIslands.Use();
        IslandHomes.Islands = s => source.PlacedIn(s);
        source.rivered = source.brooked = Environment.GetEnvironmentVariable("RIVERS") != "0";
        var placed = source.PlacedIn(world).First(p => p.key == key);
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, into);
        var plan = into[0];
        var island = new RaisedIsland(plan, world);
        foreach (var step in RaisingStep.ByMake)
            if (step is PalmsStep or GroundStep) step.Make(island);
        var ground = HomesLand.Under(plan.made);
        var trail = IslandGrowth.For(ground.shape, source.SitesOf(world, key), world, GroundLayers.WeatherFrom(world), ground).trail;
        return (island, ground.shape, trail, placed.recipe.biome.id);
    }

    public static List<(string name, Vector3 at)> Eyes(RaisedIsland island, IslandShape shape, GrowthTrail trail)
    {
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        Vector3 On(Vector2 p) => new(p.x, Mathf.Max(island.plan.made.Shape(p, out _, out _, out _), rock != null && rock.InHole(p.x, p.y) ? rock.TopAt(p.x, p.y) : float.MinValue) + 1.7f, p.y);
        var landing = IslandCheck.Landings(shape)[0].shore;
        var eyes = new List<(string, Vector3)> { ("landing", On(landing - landing.normalized * 2f)) };
        if (trail != null && trail.points.Count > 1)
        {
            var middle = trail.points[trail.points.Count / 2];
            eyes.Add(("half way", On(new Vector2(middle.x, middle.z))));
            eyes.Add(("view", On(trail.view)));
        }
        int top = 0;
        for (int k = 0; k < island.heights.Length; k++)
            if (island.heights[k] > island.heights[top]) top = k;
        eyes.Add(("highest", On(new Vector2(top % island.n * island.step - island.plan.half, top / island.n * island.step - island.plan.half))));
        return eyes;
    }

    public static void Shown(RockChunks of, CliffKey key, Vector3 eye, List<CliffKey> into)
    {
        var under = of.Under(key);
        if (under.Length == 0 || of.Away(key, eye) > of.Within(under[0])) into.Add(key);
        else
            foreach (var finer in under) Shown(of, finer, eye, into);
    }

    public static void Afar(int world, int key, float[] far)
    {
        var (island, _, _, kind) = Raised(world, true, key);
        var cliffs = ((IslandCliffs)(island.Of<BrokenCliffsStep.Made>().rock is JoinedRock j ? j.cliffs : island.Of<BrokenCliffsStep.Made>().rock)).cliffs;
        float Top(Vector2 p) => Mathf.Max(cliffs.Drawn(p.x, p.y), cliffs.InHole(p.x, p.y) ? cliffs.TopAt(p.x, p.y) : float.MinValue);
        var best = (worth: 0, at: Vector3.zero, eyes: "");
        float half = island.plan.half;
        for (float z = -half; z < half; z += 24f)
            for (float x = -half; x < half; x += 24f)
            {
                var at = new Vector2(x, z);
                if (!cliffs.InHole(x, z) || Top(at) < 20f) continue;
                int rocky = 0;
                for (int k = 0; k < 64; k++)
                    if (cliffs.InHole(x + (k % 8 - 3.5f) * 5f, z + (k / 8 - 3.5f) * 5f)) rocky++;
                if (rocky < 30) continue;
                var to = new Vector3(x, Top(at) - 2f, z);
                for (int turn = 0; turn < 24; turn++)
                {
                    var way = IslandShape.Compass(turn * 15f);
                    int seen = 0;
                    var said = new List<string>();
                    foreach (float d in far)
                    {
                        var p = at + way * d;
                        if (Mathf.Abs(p.x) > half - 5f || Mathf.Abs(p.y) > half - 5f || Top(p) < 0.5f) break;
                        var eye = new Vector3(p.x, Top(p) + 1.7f, p.y);
                        int clear = 0;
                        for (int up = 0; up < 4; up++)
                        {
                            bool open = true;
                            var aim = to - Vector3.up * (up * 5f);
                            for (float s = 1f; s < d - Mathf.Min(14f, d * 0.25f) && open; s += 2f)
                            {
                                var q = Vector3.Lerp(eye, aim, s / d);
                                open = Top(new Vector2(q.x, q.z)) < q.y;
                            }
                            if (open) clear++;
                        }
                        if (clear < 2) break;
                        seen += clear;
                        said.Add(FormattableString.Invariant($"{p.x:0.0}:{p.y:0.0}:{1.7f}>{x:0.0}:{z:0.0}:{-6f}"));
                    }
                    int worth = said.Count * 1000 + seen * 10 + rocky;
                    if (worth > best.worth) best = (worth, to, string.Join(",", said));
                }
            }
        Console.WriteLine($"{key} {kind} {best.at} {best.worth}: {best.eyes}");
    }

    public static void Whole(int world, int key)
    {
        if (Environment.GetEnvironmentVariable("PLAINLAND") != null) IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = false;
        foreach (string seams in Environment.GetEnvironmentVariable("TRY").Split('|'))
        {
            var (a, b) = (seams.Split(';')[0], seams.Split(';')[1]);
            Dial("WornSlack", a);
            Dial("WornSeams", b);
            var (island, _, _, _) = Raised(world, true, key);
            var rock = island.Of<BrokenCliffsStep.Made>().rock;
            Across(rock, CliffKey.Near);
            for (int level = CliffKey.Feet; level <= CliffKey.Near; level++) Console.WriteLine($"{seams} {CliffKey.CellOf(level)}: {new PiecesWhole(rock, island.n, island.step, island.plan.half, level)}");
        }
    }

    static void Across(IBrokenRock rock, int level)
    {
        if (((rock as JoinedRock)?.cliffs ?? rock) is not IslandCliffs { cliffs: { } of }) return;
        var all = new Dictionary<(Vector3, Vector3), Vector3>();
        var keys = rock.Chunks.At(level).ToArray();
        LowWork.For(0, keys.Length, k =>
        {
            var key = keys[k];
            var skin = BrokenSkin.Made(of, key.Cell, key.x, key.y, key.z);
            var (at, tris, _) = CliffPiece.Skin(of, key, out _);
            lock (all)
                foreach (var (a, b) in CliffPiece.Open(tris).Keys)
                    if (((skin.seams.GetValueOrDefault(at[a]) | skin.seams.GetValueOrDefault(at[b])) & 7) != 0) all[(at[a], at[b])] = key.Lo;
        });
        var alone = all.Keys.Where(e => !all.ContainsKey((e.Item2, e.Item1))).ToList();
        var near = alone.ToLookup(e => (Mathf.FloorToInt(e.Item1.x / 16f), Mathf.FloorToInt(e.Item1.z / 16f)));
        var gaps = new SortedDictionary<int, int>();
        foreach (var e in alone)
        {
            var middle = (e.Item1 + e.Item2) * 0.5f;
            float least = 9f;
            for (int q = 0; q < 9; q++)
                foreach (var o in near[(Mathf.FloorToInt(middle.x / 16f) + q % 3 - 1, Mathf.FloorToInt(middle.z / 16f) + q / 3 - 1)])
                {
                    if (all[o] == all[e]) continue;
                    var along = o.Item2 - o.Item1;
                    least = Mathf.Min(least, (middle - o.Item1 - along * Mathf.Clamp01(Vector3.Dot(middle - o.Item1, along) / Mathf.Max(1e-9f, along.sqrMagnitude))).magnitude);
                }
            int step = least < 0.02f ? 2 : least < 0.05f ? 5 : least < 0.1f ? 10 : least < 0.2f ? 20 : least < 0.5f ? 50 : least < 9f ? 100 : 900;
            gaps[step] = gaps.GetValueOrDefault(step) + 1;
        }
        Console.WriteLine($"  {all.Count} edges at the seams, {alone.Count} alone; how far the nearest of the other side lies, cm: {string.Join(", ", gaps.Select(g => $"under {g.Key}: {g.Value}"))}");
    }

    static void Dial(string dial, string said) => Array.ConvertAll(said.Split(','), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).CopyTo((float[])typeof(CliffPiece).GetField(dial, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null), 0);

    static Weight Of(IBrokenRock rock, CliffKey key)
    {
        if (rock.Piece(key, out _) is not { } piece) return default;
        long stones = 0;
        if (((rock as JoinedRock)?.cliffs ?? rock) is IslandCliffs { cliffs: { } cliffs })
        {
            var (at, tris, _) = CliffPiece.Skin(cliffs, key, out _);
            stones = CliffPiece.StonesDrawn(cliffs, key, at, tris).Sum(s => (long)CliffSolid.Shape(s.shape).Item2.Length / 3);
        }
        return new Weight { rock = piece.rock.curtain / 3 - stones, turf = piece.ground.curtain / 3, stones = stones, curtain = (piece.rock.tris.Length - piece.rock.curtain + piece.ground.tris.Length - piece.ground.curtain) / 3 };
    }

    static void Edges(BrokenCliffs of, IEnumerable<CliffKey> keys)
    {
        foreach (var level in keys.GroupBy(k => k.level).OrderBy(g => g.Key))
        {
            var kinds = new SortedDictionary<string, int>();
            void Add(string what, int many = 1) { lock (kinds) kinds[what] = kinds.GetValueOrDefault(what) + many; }
            var some = level.ToArray();
            LowWork.For(0, some.Length, k =>
            {
                var key = some[k];
                var skin = BrokenSkin.Made(of, key.Cell, key.x, key.y, key.z);
                Add("raw", skin.tris.Count / 3);
                var (at, tris, _) = CliffPiece.Skin(of, key, out _);
                Add("light", tris.Length / 3);
                foreach (var (tr, p, n) in new[] { (skin.tris.ToArray(), skin.at.ToArray(), "raw"), (tris, at, "light") })
                    foreach (var (a, b) in CliffPiece.Open(tr).Keys)
                    {
                        int x = skin.seams.GetValueOrDefault(p[a]), y = skin.seams.GetValueOrDefault(p[b]), both = x & y;
                        Add(n + " " + (both == 0 ? "none" : both == 8 ? "rim" : both is 1 or 2 or 4 ? "seam" : "corner"));
                    }
            });
            Console.WriteLine($"   {CliffKey.CellOf(level.Key)} m: {string.Join(", ", kinds.Select(k => $"{k.Key} {k.Value}"))}");
        }
    }

    static void Hidden(BrokenCliffs of, IEnumerable<CliffKey> keys)
    {
        foreach (var level in keys.GroupBy(k => k.level).OrderBy(g => g.Key))
        {
            var some = level.ToArray();
            var skins = new (Vector3[] at, int[] tris)[some.Length];
            LowWork.For(0, some.Length, k =>
            {
                var (at, tris, _) = CliffPiece.Skin(of, some[k], out _);
                skins[k] = (at, tris);
            });
            float wide = 2f * CliffKey.CellOf(level.Key);
            var bins = new Dictionary<(int, int, int), List<(Vector3 a, Vector3 u, Vector3 v)>>();
            (int, int, int) Bin(Vector3 p) => (Mathf.FloorToInt(p.x / wide), Mathf.FloorToInt(p.y / wide), Mathf.FloorToInt(p.z / wide));
            foreach (var (at, tris) in skins)
                for (int t = 0; t < tris.Length; t += 3)
                {
                    Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
                    var (x0, y0, z0) = Bin(Vector3.Min(a, Vector3.Min(b, c)));
                    var (x1, y1, z1) = Bin(Vector3.Max(a, Vector3.Max(b, c)));
                    for (int x = x0; x <= x1; x++)
                        for (int y = y0; y <= y1; y++)
                            for (int z = z0; z <= z1; z++)
                            {
                                if (!bins.TryGetValue((x, y, z), out var l)) bins[(x, y, z)] = l = new();
                                l.Add((a, b - a, c - a));
                            }
                }
            bool Hits(Vector3 p, Vector3 way)
            {
                var last = (int.MinValue, 0, 0);
                for (float d = 0f; d < 40f; d += wide * 0.4f)
                {
                    var q = p + way * d;
                    if (d > 3f && !of.InHole(q.x, q.z)) return q.y < of.Drawn(q.x, q.z);
                    var bin = Bin(q);
                    if (bin == last) continue;
                    last = bin;
                    if (!bins.TryGetValue(bin, out var l)) continue;
                    foreach (var (a, u, v) in l)
                    {
                        var h = Vector3.Cross(way, v);
                        float det = Vector3.Dot(u, h);
                        if (Mathf.Abs(det) < 1e-7f) continue;
                        var s = p - a;
                        float i = Vector3.Dot(s, h) / det;
                        if (i < 0f || i > 1f) continue;
                        var r = Vector3.Cross(s, u);
                        float j = Vector3.Dot(way, r) / det;
                        if (j < 0f || i + j > 1f) continue;
                        if (Vector3.Dot(v, r) / det > 0.02f) return true;
                    }
                }
                return false;
            }
            int all = 0, shut = 0, under = 0, small = 0;
            LowWork.For(0, skins.Length, k =>
            {
                var (at, tris) = skins[k];
                for (int t = 0; t < tris.Length; t += 3)
                {
                    Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]], n = Vector3.Cross(b - a, c - a);
                    System.Threading.Interlocked.Increment(ref all);
                    if (n.magnitude < 0.5f * wide * wide * 0.25f) System.Threading.Interlocked.Increment(ref small);
                    n = n.normalized;
                    if (n.y < -0.5f) System.Threading.Interlocked.Increment(ref under);
                    bool seen = false;
                    for (int w = 0; w < 48 && !seen; w++)
                    {
                        float y = 1f - 2f * (w + 0.5f) / 48, r = Mathf.Sqrt(1f - y * y), g = w * 2.39996f;
                        var way = new Vector3(r * Mathf.Cos(g), y, r * Mathf.Sin(g));
                        if (Vector3.Dot(way, n) < 0.05f) continue;
                        for (int q = 0; q < 4 && !seen; q++)
                        {
                            var p = q == 0 ? (a + b + c) / 3f : q == 1 ? a * 0.8f + (b + c) * 0.1f : q == 2 ? b * 0.8f + (a + c) * 0.1f : c * 0.8f + (b + a) * 0.1f;
                            seen = !Hits(p + n * 0.02f, way);
                        }
                    }
                    if (!seen) System.Threading.Interlocked.Increment(ref shut);
                }
            });
            Console.WriteLine($"   {CliffKey.CellOf(level.Key)} m: {all} faces, {shut} seen from nowhere, {under} looking down, {small} under a quarter cell");
        }
    }

    public static void Said(int world, bool on, int[] keys)
    {
        foreach (string dial in new[] { "WornSlack", "WornSeams" })
            if (Environment.GetEnvironmentVariable(dial) is { } said) Dial(dial, said);
        if (Environment.GetEnvironmentVariable("FINEST") is { } near) CliffChunks.WornWithin[CliffKey.Finest] = float.Parse(near);
        foreach (int key in keys)
        {
            var (island, shape, trail, kind) = Raised(world, on, key);
            string land = on ? "worn" : "today";
            if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock)
            {
                Console.WriteLine($"{key} {kind} {land}: no rock");
                continue;
            }
            var eyes = Eyes(island, shape, trail);
            var shown = eyes.ConvertAll(e =>
            {
                var some = new List<CliffKey>();
                foreach (var coarse in rock.Chunks.At(CliffKey.Coarsest)) Shown(rock.Chunks, coarse, e.at, some);
                return some;
            });
            var all = shown.SelectMany(s => s).Distinct().ToArray();
            var weighed = new Weight[all.Length];
            LowWork.For(0, all.Length, k => weighed[k] = Of(rock, all[k]));
            var of = new Dictionary<CliffKey, Weight>();
            for (int k = 0; k < all.Length; k++) of[all[k]] = weighed[k];
            for (int e = 0; e < eyes.Count; e++)
            {
                var sum = shown[e].Aggregate(new Weight(), (w, k) => w + of[k]);
                Console.WriteLine($"{key} {kind} {land} {eyes[e].name} at {eyes[e].at}: {sum}");
                if (Environment.GetEnvironmentVariable("EDGES") != null && rock is IslandCliffs own) Edges(own.cliffs, shown[e]);
                if (Environment.GetEnvironmentVariable("HIDDEN") != null && e == eyes.Count - 1 && rock is IslandCliffs mine) Hidden(mine.cliffs, shown[e]);
                if (Environment.GetEnvironmentVariable("LEVELS") != null)
                    foreach (var level in shown[e].GroupBy(k => k.level).OrderBy(g => g.Key)) Console.WriteLine($"   {CliffKey.CellOf(level.Key)} m, {level.Count()} pieces: {level.Aggregate(new Weight(), (w, k) => w + of[k])}");
            }
        }
    }
}
