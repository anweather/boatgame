// What the valley isle's worn mountains (#1770, -worn-valley) add to the wait until the isle stands, and what their rock weighs: `ashorelaid.dll worn-wait`: the ground read and every raising step made with the broken rock on, as the isle is today with its river and worn, twice each.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

public static class WornWait
{
    public static void Say()
    {
        UnderfootLook.On = CutLeaves.On = BrokenCliffsStep.On = true;
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        CliffsAnswered.Fill();
        for (int round = 0; round < 2; round++)
            foreach (bool worn in new[] { false, true })
            {
                var clock = Stopwatch.StartNew();
                var world = new IslandWorld();
                ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", true, worn);
                double read = clock.Elapsed.TotalSeconds;
                var island = new RaisedIsland(world.Valley(1), 1);
                foreach (var step in RaisingStep.ByMake) step.Make(island);
                var cliffs = island.Of<BrokenCliffsStep.Made>();
                Console.WriteLine(FormattableString.Invariant($"{(worn ? "worn" : "today")}: {clock.Elapsed.TotalSeconds:0.0} s in all, {read:0.0} of it the ground read; rock always there: {(cliffs.kept?.Sum(k => (long)k.rock.tris.Length / 3) ?? 0) / 1000} thousand triangles in {cliffs.kept?.Length ?? 0} pieces, {(cliffs.kept?.Sum(k => (long)k.Bytes) ?? 0) / 1048576} MB"));
            }
    }
}
