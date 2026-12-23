// `islands broken-cliffs <walls> <seed:key>` and `islands wall-making <rock>`: what an island's worst kilometre of cliff costs on one thread (#1660): the plan of the whole island, then every chunk of a kilometre's square of its steepest ground at each grid; and way B, a wall made on the spot from coarser blocks, a size at a time.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static class BrokenCliffsTool
{
    static RockKind Coarser(RockKind k, float by) => new()
    {
        name = k.name, hardLeast = k.hardLeast * by, hardMost = k.hardMost * Mathf.Sqrt(by), softLeast = k.softLeast * by, softMost = k.softMost * by, hard = k.hard, soft = k.soft, tilt = k.tilt, tiltFrom = k.tiltFrom, strikes = k.strikes, lean = k.lean,
        apart = k.apart.Select(a => a * by).ToArray(), masterApart = k.masterApart, acrossApart = k.acrossApart * by, bedShare = k.bedShare, leastPiece = k.leastPiece * by, stray = k.stray, uneven = k.uneven, holds = k.holds, breaks = k.breaks, rubs = k.rubs, rough = k.rough,
        old = k.old, fresh = k.fresh, stain = k.stain, softColour = k.softColour,
    };

    public static WallPiece[] CoarseSet(string rock, float by, int seed)
    {
        var set = new WallPiece[12];
        var kind = Coarser(RockKind.Of(rock), by);
        Parallel.For(0, set.Length, k => set[k] = WallMaking.Made(kind, 9000 + 97 * seed + k));
        return set;
    }

    static T Alone<T>(Func<T> work)
    {
        T made = default;
        ThreadPool.SetMinThreads(1, 1);
        var one = new ConcurrentExclusiveSchedulerPair(TaskScheduler.Default, 1).ExclusiveScheduler;
        Task.Factory.StartNew(() => made = work(), CancellationToken.None, TaskCreationOptions.None, one).Wait();
        return made;
    }

    public static int Making(string rock)
    {
        foreach (float by in new[] { 1f, 1.5f, 2f, 3f })
        {
            var kind = Coarser(RockKind.Of(rock), by);
            Alone(() => WallMaking.Made(kind, 1));
            long bytes = GC.GetTotalAllocatedBytes(true);
            var clock = Stopwatch.StartNew();
            int blocks = 0, cuts = 0;
            for (int k = 0; k < 3; k++) cuts += Alone(() => WallMaking.Made(kind, 2 + k, out blocks, out _)).Cuts;
            Console.WriteLine($"{rock} blocks {by:0.0} times as long: {blocks} blocks, {clock.Elapsed.TotalSeconds / 3:0.00} s a wall of 64 by 64 m on one thread, {(GC.GetTotalAllocatedBytes(true) - bytes) / 3e6:0} MB passed through, {cuts / 3} cuts kept");
        }
        return 0;
    }

    public static int Run(string walls, string which)
    {
        var isle = new BrokenCliffsIsle(which);
        var set = WallSets.Of(walls, isle.Rock);
        BrokenCliffs Plan() => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, set, isle.kept);
        Plan();
        long before = GC.GetTotalMemory(true);
        var clock = Stopwatch.StartNew();
        var broken = Plan();
        double plan = clock.Elapsed.TotalSeconds;
        int side = Mathf.CeilToInt(500f / isle.step), best = 0, most = -1;
        for (int j = 0; j + side < isle.n; j += side / 4)
            for (int i = 0; i + side < isle.n; i += side / 4)
            {
                int sum = 0;
                for (int b = 0; b < side; b += 2)
                    for (int a = 0; a < side; a += 2) if (broken.hole[(j + b) * (isle.n - 1) + i + a]) sum++;
                if (sum > most) (most, best) = (sum, j * isle.n + i);
            }
        float x0 = best % isle.n * isle.step - isle.half, z0 = best / isle.n * isle.step - isle.half;
        double wall = 0.0, all = 0.0;
        for (int k = 0; k < (isle.n - 1) * (isle.n - 1); k++)
        {
            int i = k % (isle.n - 1), j = k / (isle.n - 1), o = j * isle.n + i;
            float u = (isle.heights[o + 1] - isle.heights[o]) / isle.step, v = (isle.heights[o + isle.n] - isle.heights[o]) / isle.step, x = i * isle.step - isle.half, z = j * isle.step - isle.half, s = Mathf.Sqrt(u * u + v * v);
            if (s < 1.43f || isle.heights[o] < -2f) continue;
            all += s * isle.step * isle.step;
            if (x >= x0 && z >= z0 && x < x0 + 500f && z < z0 + 500f) wall += s * isle.step * isle.step;
        }
        Console.WriteLine($"{isle.name}: the plan {plan:0.00} s; the steepest 500 m square holds {wall:0} m2 of wall as risen, the island {all:0}");
        foreach (float cell in new[] { 4f, 2f, 1f, 0.5f })
        {
            float size = BrokenSkin.Size(cell);
            var chunks = BrokenSkin.Chunks(broken, cell).Where(c => (c.x + 0.5f) * size > x0 && (c.x + 0.5f) * size < x0 + 500f && (c.z + 0.5f) * size > z0 && (c.z + 0.5f) * size < z0 + 500f).ToList();
            int part = cell < 1f ? Math.Max(1, chunks.Count / 250) : 1;
            chunks = chunks.Where((_, k) => k % part == 0).ToList();
            clock.Restart();
            long triangles = 0, asked = 0;
            double slowest = 0.0;
            foreach (var c in chunks)
            {
                double from = clock.Elapsed.TotalMilliseconds;
                var skin = BrokenSkin.Made(broken, cell, c.x, c.y, c.z);
                slowest = Math.Max(slowest, clock.Elapsed.TotalMilliseconds - from);
                triangles += skin.faces.Count;
                asked += skin.asked;
            }
            double took = clock.Elapsed.TotalSeconds * part;
            Console.WriteLine($"  {cell} m: {chunks.Count * part} chunks, {took:0.00} s on one thread, slowest {slowest:0} ms, {triangles * part} triangles, {asked * part / 1e6:0.0} M places asked; a kilometre 60 m tall: {took * 60000 / wall:0.00} s, {triangles * part * 60000 / wall:0} triangles; held {(GC.GetTotalMemory(true) - before) / 1e6:0} MB");
        }
        var open = new CliffOpen(broken);
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            float cell = CliffKey.CellOf(level), size = BrokenSkin.Size(cell);
            var chunks = BrokenSkin.Chunks(broken, cell).Where(c => (c.x + 0.5f) * size > x0 && (c.x + 0.5f) * size < x0 + 500f && (c.z + 0.5f) * size > z0 && (c.z + 0.5f) * size < z0 + 500f).ToList();
            int part = Math.Max(1, chunks.Count / 150);
            chunks = chunks.Where((_, k) => k % part == 0).ToList();
            CliffPiece.Made(broken, open, new CliffKey(level, chunks[0].x, chunks[0].y, chunks[0].z));
            clock.Restart();
            long raw = 0, rock = 0, turf = 0, curtain = 0, corners = 0, bytes = 0;
            int largest = 0;
            double slowest = 0.0;
            foreach (var c in chunks)
            {
                double from = clock.Elapsed.TotalMilliseconds;
                var p = CliffPiece.Made(broken, open, new CliffKey(level, c.x, c.y, c.z));
                slowest = Math.Max(slowest, clock.Elapsed.TotalMilliseconds - from);
                raw += p.raw;
                rock += p.rock.curtain / 3;
                turf += p.ground.curtain / 3;
                curtain += p.Triangles - (p.rock.curtain + p.ground.curtain) / 3;
                corners += p.Corners;
                bytes += p.Bytes;
                largest = Math.Max(largest, p.Bytes);
            }
            double each = part * 60000.0 / wall;
            Console.WriteLine($"  drawn at {cell} m, a kilometre 60 m tall: {clock.Elapsed.TotalSeconds * each:0.00} s, {chunks.Count * each:0} chunks, skin {raw * each:0} triangles, light {rock * each:0} rock {turf * each:0} ground {curtain * each:0} curtain, {corners * each:0} corners, {bytes * each / 1e6:0.0} MB; the most a chunk {largest / 1024} KB, slowest {slowest:0} ms");
        }
        return 0;
    }
}
