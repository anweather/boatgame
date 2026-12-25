// `islands ground-whole <walls> <seed,seed,...> [<widest half, m>] [<levels>] [<most a seed>] [<over this half>]`: every made island no wider than asked, its ground looked down on where its broken cliffs take squares out (GroundWhole), a line an island with something missing and the sum of them all.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

[PlaceTool("ground-whole")]
public static class GroundWholeTool
{
    public static int Run(string[] args)
    {
        float widest = args.Length > 3 ? float.Parse(args[3]) : 330f;
        var levels = args.Length > 4 ? args[4].Split(',').Select(int.Parse).ToArray() : new[] { 0, 1, 2, 3 };
        int most = args.Length > 5 ? int.Parse(args[5]) : int.MaxValue;
        var clock = Stopwatch.StartNew();
        int isles = 0;
        int[] holed = new int[levels.Length], slit = new int[levels.Length];
        foreach (int seed in args[2].Split(',').Select(int.Parse))
        {
            var world = new IslandWorld();
            MadeIslands.Use(world);
            foreach (var placed in IslandLayout.All(seed, world.HandMade(seed)).Where(p => p.recipe.LandReach <= widest && p.recipe.LandReach > (args.Length > 6 ? float.Parse(args[6]) : 0f)).Take(most))
            {
                var isle = new BrokenCliffsIsle($"{seed}:{placed.key}");
                var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(args[1], isle.Rock), isle.kept);
                if (!of.Any) continue;
                isles++;
                for (int l = 0; l < levels.Length; l++)
                {
                    var whole = GroundWhole.Of(of, levels[l]);
                    if (whole.bare > 0) holed[l]++;
                    if (whole.slits > 0) slit[l]++;
                    if (whole.bare > 0 || whole.slitMost > 0.1f) Console.WriteLine($"{isle.name} half {isle.half:0} step {isle.step:0.00}, {CliffKey.CellOf(levels[l])} m: {whole}");
                }
            }
        }
        Console.WriteLine($"{isles} islands with broken cliffs, {clock.Elapsed.TotalSeconds:0} s; " + string.Join("; ", levels.Select((l, k) => $"{CliffKey.CellOf(l)} m: {holed[k]} with ground missing, {slit[k]} with a slit")));
        return 0;
    }
}
