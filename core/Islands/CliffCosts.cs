// What an island's cliffs cost to make (#1660): the whole plan, then a share of its chunks at each fineness on one thread, as blocks and in the layers of their own rock, and in masses without columns (618), in turn, the first of each not to be read; seconds, the slowest chunk and the triangles.
using System;
using System.Diagnostics;
using UnityEngine;

public static class CliffCosts
{
    public static int Of(BrokenCliffsIsle isle, string walls)
    {
        BrokenCliffs Rock(LayerPage page) => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), page, isle.biome.wetness > CliffsKept.WetFrom);
        var clock = Stopwatch.StartNew();
        var layered = CliffsKept.PageOf(isle.biome.id);
        foreach (var page in new[] { layered, layered?.WithoutColumns, layered, layered?.WithoutColumns, layered, layered?.WithoutColumns, null, null })
        {
            double began = clock.Elapsed.TotalSeconds;
            var of = Rock(page);
            string row = $"{isle.name} {page?.name ?? "blocks"}: the plan {clock.Elapsed.TotalSeconds - began:0.0} s";
            var open = new CliffOpen(of);
            for (int level = 0; level < CliffKey.Levels; level++)
            {
                var chunks = BrokenSkin.Chunks(of, CliffKey.CellOf(level));
                int part = Math.Max(1, chunks.Count / 200);
                long triangles = 0;
                double slowest = 0.0;
                began = clock.Elapsed.TotalSeconds;
                for (int k = 0; k < chunks.Count; k += part)
                {
                    double from = clock.Elapsed.TotalSeconds;
                    triangles += CliffPiece.Made(of, open, new CliffKey(level, chunks[k].x, chunks[k].y, chunks[k].z)).Triangles;
                    slowest = Math.Max(slowest, 1000.0 * (clock.Elapsed.TotalSeconds - from));
                }
                row += $"; {CliffKey.CellOf(level)} m {(clock.Elapsed.TotalSeconds - began) * part:0.0} s, slowest chunk {slowest:0} ms, {triangles * part / 1000} thousand triangles";
            }
            Console.WriteLine(row);
        }
        return 0;
    }
}
