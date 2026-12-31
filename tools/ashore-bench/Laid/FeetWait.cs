// What -cliff-feet (597) adds to the wait until the valley isle stands, and to each chunk of rock made as one comes near: `ashorelaid.dll feet-wait`: every raising step over 0.2 s, without and with it, then sixty chunks of its cliffs' feet at the finest and the near fineness, all on this machine's threads one after another.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class FeetWait
{
    public static void Say()
    {
        UnderfootLook.On = CutLeaves.On = BrokenCliffsStep.On = CliffLayersSwitch.On = true;
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        CliffsAnswered.Fill();
        foreach (bool feet in new[] { false, true, false, true })
        {
            IslandWorld.Current.CliffFeet = feet;
            var world = new IslandWorld();
            ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", true, true);
            var island = new RaisedIsland(world.Valley(1), 1);
            var whole = Stopwatch.StartNew();
            string slow = "";
            foreach (var step in RaisingStep.ByMake)
            {
                var clock = Stopwatch.StartNew();
                step.Make(island);
                if (clock.Elapsed.TotalSeconds > 0.2) slow += FormattableString.Invariant($" {step.GetType().Name} {clock.Elapsed.TotalSeconds:0.0}");
            }
            Console.WriteLine(FormattableString.Invariant($"{(feet ? "with" : "without")}: {whole.Elapsed.TotalSeconds:0.0} s;{slow}"));
            var rock = (IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock;
            foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
            {
                float size = CliffKey.CellOf(level) * BrokenSkin.Cells;
                var keys = Enumerable.Range(0, 400).Select(k => new Vector2(-68f + k % 20 * 16f - 160f, -400f + k / 20 * 16f - 160f)).Where(p => rock.cliffs.HeapShare(p.x, p.y) > 0.3f).Select(p => (Mathf.FloorToInt(p.x / size), Mathf.FloorToInt(rock.cliffs.TopAt(p.x, p.y) / size), Mathf.FloorToInt(p.y / size))).Distinct().Take(30).Select(k => new CliffKey(level, k.Item1, k.Item2, k.Item3)).ToArray();
                var clock = Stopwatch.StartNew();
                long tris = 0;
                foreach (var key in keys) tris += rock.Piece(key, out _).rock.tris.Length / 3;
                Console.WriteLine(FormattableString.Invariant($"  level {level}: {keys.Length} chunks, {clock.Elapsed.TotalMilliseconds / Math.Max(1, keys.Length):0} ms each, {tris / Math.Max(1, keys.Length)} triangles each"));
            }
        }
    }
}
