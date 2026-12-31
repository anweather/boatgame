// What rock is drawn from an island's highest view (#1770): `drawn <world> on|off <key ...>` raises each island with its broken cliffs, stands the eye at the top of its trail and sums the triangles the stream would show there once all have come, by fineness, with how many of them lie in pieces wholly turned from the eye.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Drawn
{
    public static void Said(int world, bool on, int[] keys)
    {
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = Environment.GetEnvironmentVariable("TROD") != null;
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = (true, Environment.GetEnvironmentVariable("ALONE") != "ground", "unity/Assets/StreamingAssets/" + WallSets.FolderName);
        CliffLayersSwitch.On = Environment.GetEnvironmentVariable("PLAIN") == null;
        IslandWorld.Current.OldLand = on;
        var source = MadeIslands.Use();
        foreach (int key in keys)
        {
            var placed = source.PlacedIn(world).First(p => p.key == key);
            source.Only = key;
            var into = new List<IslandPlan>();
            source.In(world, placed.i, placed.j, into);
            if (Environment.GetEnvironmentVariable("PARTS") != null)
            {
                Parts(into[0], world, on);
                continue;
            }
            var from = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime;
            var island = new RaisedIsland(into[0], world);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep) step.Make(island);
            double ground = (System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime - from).TotalSeconds;
            if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock)
            {
                Console.WriteLine($"{key} no rock");
                continue;
            }
            if (Environment.GetEnvironmentVariable("ALONE") != null)
            {
                Console.WriteLine($"{key} {(on ? "worn" : "today")}: ground and rock {ground:0.0} s of the processor");
                continue;
            }
            if (Environment.GetEnvironmentVariable("TROD") != null)
            {
                foreach (var step in RaisingStep.ByMake)
                    if (step is RocksStep) step.Make(island);
                Trod.Said(island, rock, key, placed.recipe.biome.id, IslandGrowth.For(HomesLand.Under(into[0].made).shape, source.SitesOf(world, key), world, GroundLayers.WeatherFrom(world), HomesLand.Under(into[0].made)).trail);
                continue;
            }
            if (Environment.GetEnvironmentVariable("SHEETS") != null)
            {
                Sheets.Said(island, rock, key, placed.recipe.biome.id);
                continue;
            }
            if (Environment.GetEnvironmentVariable("BANKS") != null)
            {
                Banks(island, rock, key);
                continue;
            }
            int holes = 0;
            for (int k = 0; k < (island.n - 1) * (island.n - 1); k++)
                if (rock.Hole(k % (island.n - 1), k / (island.n - 1))) holes++;
            var eye = Highest(island) + Vector3.up * 1.7f;
            var shown = new List<CliffKey>();
            foreach (var coarse in rock.Chunks.At(CliffKey.Coarsest)) Shown(rock.Chunks, coarse, eye, shown);
            var many = new long[CliffKey.Levels];
            var turned = new long[CliffKey.Levels];
            Parallel.ForEach(shown, k =>
            {
                var piece = rock.Piece(k, out _);
                if (piece == null) return;
                bool faces = false;
                foreach (var part in new[] { piece.rock, piece.ground })
                    for (int t = 0; t < part.curtain && !faces; t += 3)
                    {
                        Vector3 a = part.corners[part.tris[t]].at, b = part.corners[part.tris[t + 1]].at, c = part.corners[part.tris[t + 2]].at;
                        faces = Vector3.Dot(Vector3.Cross(b - a, c - a), eye - a) > 0f;
                    }
                lock (many)
                {
                    many[k.level] += piece.Triangles;
                    if (!faces) turned[k.level] += piece.Triangles;
                }
            });
            Console.WriteLine($"{key} {(on ? "worn" : "today")}: ground and rock {ground:0.0} s of the processor, {holes * island.step * island.step / 10000f:0.0} ha of rock, eye {eye}; {many.Sum() / 1000} thousand triangles in {shown.Count} pieces: 4 m {many[0] / 1000}, 2 m {many[1] / 1000}, 1 m {many[2] / 1000}, 0.5 m {many[3] / 1000}; turned away {turned.Sum() / 1000}");
        }
    }

    public static void Asked(int world, int key)
    {
        foreach (bool on in new[] { false, true })
        {
            IslandWorld.Current.OldLand = on;
            IslandsKept.Folder = null;
            var source = MadeIslands.Use(new IslandWorld { OldLand = on });
            IslandWorld.Current.OldLand = on;
            var placed = source.PlacedIn(world).First(p => p.key == key);
            var shape = IslandMaker.Fitted(placed.recipe, out _);
            IslandMaker.Settle(shape, SiteGrant.None);
            void Time(string what, Action<Vector2> ask)
            {
                float reach = shape.recipe.LandReach;
                for (int warm = 0; warm < 2; warm++)
                {
                    var from = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime;
                    int many = 0;
                    for (float y = -reach; y < reach; y += 5f)
                        for (float x = -reach; x < reach; x += 5f, many++) ask(new Vector2(x, y));
                    double took = (System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime - from).TotalMilliseconds * 1000.0 / many;
                    if (warm == 1) Console.WriteLine($"{(on ? "worn" : "today")} {what}: {took:0.00} us");
                }
            }
            Time("Inland", p => shape.Inland(p, out _));
            Time("Natural", p => shape.Natural(p));
            Time("Height", p => shape.Height(p));
            Time("GroundAt", p => shape.GroundAt(p));
            Time("BeachAt", p => shape.BeachAt(p));
            Time("Sand", p => shape.Sand(p, 4f, 0.5f));
            if (on) Time("Old.By", p => shape.Old.By(p));
            Console.WriteLine($"rivers {shape.rivers.Count} works {shape.works.Count} ways {shape.ways.Count} lakes {shape.Water?.lakes.Count}");
        }
    }

    static void Parts(IslandPlan plan, int world, bool on)
    {
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        void Time(string what, Action does)
        {
            var from = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime;
            does();
            Console.WriteLine($"{(on ? "worn" : "today")} {n} points {what}: {(System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime - from).TotalSeconds:0.00} s");
        }
        void Each(Action<Vector2, int> does) => Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) does(new Vector2(i * step - plan.half, j * step - plan.half), j * n + i);
        });
        Time("shape", () => Each((p, k) => heights[k] = plan.Shape(plan.centre + p, out _, out _, out _)));
        Time("looks", () => Each((p, _) => MadeLooks.Drawn(plan.made, p, out bool _, out Vector4 _)));
        Time("fine areas", () => IslandPlan.FineAreasOf?.Invoke(plan));
        Time("ahead", () => plan.WornPaths());
        Time("layers", () => GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(world), plan.seed, plan.AnchorShift, null));
        Time("gorge handed", () => GorgeHanded.Of(plan, world));
        if (GorgeHanded.Of(plan, world) is { } gorge)
        {
            GorgeSolid solid = null;
            Time("gorge line and solid", () => solid = new GorgeSolid(new GorgeLine(gorge), p => 0f, step));
            Time("gorge stones", () => new GorgeStones(solid));
            Time("gorge whole", () => new GorgeRock(gorge, heights, n, step, plan.half));
            return;
        }
        CliffsAsked asked = null;
        Time("what the cliffs spare", () => asked = CliffsHanded.Of(plan, world, heights, n, step, new List<Vector2>(), new List<Vector2>()));
        BrokenCliffs cliffs = null;
        Time("cliffs", () => cliffs = new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(BrokenCliffsStep.Folder, asked.rock), asked.kept, default, asked.page, asked.wet, null, null, on));
        Console.WriteLine($"{asked.kept.Count} spared, {cliffs.Fathomed} blocks, {cliffs.holes} squares");
    }

    static void Banks(RaisedIsland island, IBrokenRock rock, int key)
    {
        var cliffs = (rock as JoinedRock)?.cliffs is IslandCliffs beside ? beside.cliffs : (rock as IslandCliffs)?.cliffs;
        if (cliffs != null)
        {
            int pits = 0, n = cliffs.n, q = n - 1, around = Mathf.CeilToInt(8f / island.step);
            for (int j = around; j < q - around; j++)
                for (int i = around; i < q - around; i++)
                {
                    if (!cliffs.hole[j * q + i]) continue;
                    float lo = float.MaxValue, hi = float.MinValue, x = (i + 0.5f) * island.step - island.plan.half, z = (j + 0.5f) * island.step - island.plan.half;
                    for (int b = -around; b <= around + 1; b++)
                        for (int a = -around; a <= around + 1; a++) (lo, hi) = (Mathf.Min(lo, cliffs.heights[(j + b) * n + i + a]), Mathf.Max(hi, cliffs.heights[(j + b) * n + i + a]));
                    if (lo > 0.5f && hi - lo < 7f && cliffs.TopAt(x, z) < cliffs.Drawn(x, z) - 1.2f) { pits++; if (Environment.GetEnvironmentVariable("BANKS") == "2") Console.WriteLine($"  pit {x:0} {z:0} ground {cliffs.Drawn(x, z):0.0} cut {cliffs.Drawn(x, z) - cliffs.TopAt(x, z):0.0} land {lo:0.0} to {hi:0.0}"); }
                }
            Console.WriteLine($"{key} PITS {pits} of {cliffs.holes} squares");
        }
        var seen = new BrokenCliffs.Seen();
        foreach (int level in new[] { CliffKey.Feet, CliffKey.Near })
        {
            var edges = new EdgesWhole(rock, island.n, island.step, island.plan.half, level);
            Console.WriteLine($"{key} {CliffKey.CellOf(level)} m {edges}");
            if (Environment.GetEnvironmentVariable("BANKS") == "2" && cliffs != null) foreach (var (at, high) in edges.opens.OrderByDescending(o => o.high).Take(400).Where((_, k) => k % 40 == 0))
            {
                string Column(Vector2 off) => string.Join("", Enumerable.Range(1, 14).Select(d => cliffs.At(new Vector3(at.x + off.x, cliffs.Drawn(at.x + off.x, at.z + off.y) - d * 0.7f, at.z + off.y), seen, out _).ToString()[0]));
                Console.WriteLine($"  {at} high {high:0.0} step {island.step}: ground {cliffs.Drawn(at.x, at.z):0.0}; " + string.Join(" | ", new[] { new Vector2(-1.5f, 0), new Vector2(-0.2f, 0), new Vector2(0.2f, 0), new Vector2(1.5f, 0), new Vector2(0, -1.5f), new Vector2(0, 1.5f) }.Select(o => $"{(cliffs.InHole(at.x + o.x, at.z + o.y) ? "in" : "out")} top {cliffs.TopAt(at.x + o.x, at.z + o.y):0.0} {Column(o)}")));
            }
        }
    }

    static Vector3 Highest(RaisedIsland island)
    {
        int at = 0;
        for (int k = 0; k < island.heights.Length; k++)
            if (island.heights[k] > island.heights[at]) at = k;
        return new Vector3(at % island.n * island.step - island.plan.half, island.heights[at], at / island.n * island.step - island.plan.half);
    }

    static void Shown(RockChunks of, CliffKey key, Vector3 eye, List<CliffKey> into)
    {
        var under = of.Under(key);
        if (under.Length == 0 || of.Away(key, eye) > of.Within(under[0])) into.Add(key);
        else
            foreach (var finer in under) Shown(of, finer, eye, into);
    }
}
