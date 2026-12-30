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
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = (true, true, "unity/Assets/StreamingAssets/" + WallSets.FolderName);
        IslandWorld.Current.OldLand = on;
        var source = MadeIslands.Use();
        foreach (int key in keys)
        {
            var placed = source.PlacedIn(world).First(p => p.key == key);
            source.Only = key;
            var into = new List<IslandPlan>();
            source.In(world, placed.i, placed.j, into);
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

    static void Banks(RaisedIsland island, IBrokenRock rock, int key)
    {
        var cliffs = ((IslandCliffs)rock).cliffs;
        var seen = new BrokenCliffs.Seen();
        foreach (int level in new[] { CliffKey.Feet, CliffKey.Near })
        {
            var edges = new EdgesWhole(rock, island.n, island.step, island.plan.half, level);
            Console.WriteLine($"{key} {CliffKey.CellOf(level)} m {edges}");
            foreach (var (at, high) in edges.opens.OrderByDescending(o => o.high).Take(400).Where((_, k) => k % 40 == 0))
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
