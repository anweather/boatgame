using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

// What the rock of the city above the clouds costs an isle that raises it (-town peak-hanging): `peak-rock` raises it as BrokenCliffsStep does, from the mountain's heights (PeakMountain), and prints its chunks, triangles, bytes and seconds at each fineness, and what the town's file is given to stand on.
[PlaceTool("peak-rock")]
public static class PeakRockTool
{
    public static PeakCliffs Raised(out float[] heights)
    {
        var spot = TownSpots.Of(PeakHanging.Key).Value;
        var ground = new PeakMountain();
        int n = Mathf.RoundToInt(spot.Half * 2f / spot.Step) + 1;
        var high = new float[n * n];
        float step = spot.Half * 2f / (n - 1);
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = ground.Height(i * step - spot.rim, j * step - spot.rim) - spot.sea;
        });
        heights = high;
        return new PeakCliffs(spot, high, n, step, spot.Half);
    }

    public static int Run(string[] args)
    {
        var clock = Stopwatch.StartNew();
        double Took()
        {
            double s = clock.Elapsed.TotalSeconds;
            clock.Restart();
            return s;
        }
        var rock = Raised(out _);
        Console.WriteLine(FormattableString.Invariant($"heights and chunks found: {Took():0.0} s"));
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keys = rock.Chunks.At(level);
            var made = new (int tris, int bytes, int solid, double ms)[keys.Count];
            LowWork.For(0, keys.Count, k =>
            {
                var own = Stopwatch.StartNew();
                var piece = rock.Piece(keys[k], out var met);
                made[k] = (piece.rock.tris.Length / 3, new CliffPacked(piece.rock).Bytes, (met?.tris.Length ?? 0) / 3, own.Elapsed.TotalMilliseconds);
            });
            Console.WriteLine(FormattableString.Invariant($"{CliffKey.CellOf(level)} m: {keys.Count} chunks, {made.Sum(m => (long)m.tris) / 1000} k triangles (most {made.Max(m => m.tris)}), {made.Sum(m => (long)m.bytes) / 1e6:0.0} MB, solid {made.Sum(m => (long)m.solid) / 1000} k, {Took():0.0} s on {Environment.ProcessorCount} workers, {made.Average(m => m.ms):0} ms a chunk"));
        }
        var on = PeakCliffs.Met(TownSpots.Of(PeakHanging.Key).Value);
        Console.WriteLine(FormattableString.Invariant($"walked on, in the town's file: {on.Sum(m => m.tris.Length / 3) / 1000} k triangles in {on.Count} pieces, {Took():0.0} s"));
        return 0;
    }
}
