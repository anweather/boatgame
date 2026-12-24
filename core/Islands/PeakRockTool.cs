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
        for (int level = 0; level < CliffKey.Levels && !args.Contains("eyes"); level++)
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
        if (args.Contains("eyes")) Eyes(rock);
        var on = PeakCliffs.Met(TownSpots.Of(PeakHanging.Key).Value);
        Console.WriteLine(FormattableString.Invariant($"walked on, in the town's file: {on.Sum(m => m.tris.Length / 3) / 1000} k triangles in {on.Count} pieces, {Took():0.0} s"));
        return 0;
    }

    static readonly (string name, Vector3 eye, Vector3 at)[] Stood =
    {
        ("the lift's head", new(153.9f, 5.65f, 87.6f), new(161f, 7.6f, 97f)), ("the plank street", new(141.5f, 5.7f, 92.4f), new(122f, 8.6f, 92.2f)), ("the market", new(105.2f, 13.7f, 89.2f), new(88f, 12.9f, 82.6f)), ("the goats' ledge", new(75f, 25.6f, 92.6f), new(100f, 25.6f, 95f)),
        ("the hollow", new(78f, 15.6f, 100.4f), new(60f, 15.2f, 99f)), ("the reader's bridge", new(64.6f, 27.7f, 77.6f), new(112f, 11f, 92f)), ("the reader's bench", new(61.6f, 28.3f, 68.6f), new(112f, 11f, 92f)), ("the Lip", new(36.6f, 21.6f, 112.4f), new(10f, 14f, 106f)), ("the Lip, looking back", new(26f, 21.6f, 111f), new(80f, 16f, 100f)), ("the kite maker's rock", new(98.2f, 18.8f, 66f), new(112f, 17.5f, 95f)),
    };

    public static System.Collections.Generic.IEnumerable<(string name, Vector3 eye, Vector3 at)> All => Stood.Concat(CrownInPlay.Eyes.Select((e, i) => ($"crown {i + 1}", PeakWays.CrownAt + e + Vector3.up * 1.6f, PeakWays.CrownAt + new Vector3(300f, 60f, 270f))));

    static void Eyes(PeakCliffs rock)
    {
        TownKept Kept(string key)
        {
            string file = System.IO.Path.GetTempFileName();
            TownKeepTool.Make(PlaceList.Find(key).InPlay, () => 0.0, out _).Write(file);
            var kept = TownKept.Read(file, () => 0.0);
            System.IO.File.Delete(file);
            return kept;
        }
        TownKept town = Kept(PeakHanging.Key), crown = Kept(PeakCrown.Key);
        var made = new System.Collections.Generic.Dictionary<CliffKey, int>();
        int Tris(CliffKey key) => made.TryGetValue(key, out int known) ? known : made[key] = rock.Piece(key, out _).rock.tris.Length / 3;
        foreach (var (name, eye, at) in All)
        {
            var local = eye - rock.Off;
            var ahead = (at - eye).normalized;
            int draws = 0, tris = 0, all = 0;
            void Down(CliffKey key)
            {
                var under = rock.Chunks.Under(key);
                if (under.Length > 0 && rock.Chunks.Away(key, local) < rock.Chunks.Within(under[0]))
                {
                    foreach (var u in under) Down(u);
                    return;
                }
                all++;
                var to = key.Middle - local;
                float round = key.Size * 0.87f, along = Vector3.Dot(to, ahead);
                if (along < -round || to.magnitude > round && Mathf.Acos(Mathf.Clamp(along / to.magnitude, -1f, 1f)) * Mathf.Rad2Deg > 47f + Mathf.Asin(Mathf.Min(1f, round / to.magnitude)) * Mathf.Rad2Deg) return;
                draws++;
                tris += Tris(key);
            }
            foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Down(key);
            var (town_, townDraws, solid, lamps) = TownKeepTool.Seen(town, eye, true);
            var (crown_, crownDraws, _, _) = TownKeepTool.Seen(crown, eye - PeakWays.CrownAt, true);
            Console.WriteLine($"| {name} | {town_ / 1000} k | {townDraws} | {crown_ / 1000} k | {crownDraws} | {tris / 1000} k | {draws} of {all} | {solid / 1000} k | {lamps} |");
        }
    }
}
