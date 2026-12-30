// What the valley isle's worn mountains (#1770, -worn-valley) add to the wait until the isle stands, and what their rock weighs: `ashorelaid.dll worn-wait`: the ground read and every raising step made with the broken rock on, as the isle is today, with its river, and with its river, worn and grown over, three times each (WORN_WAIT_KEPT=<an empty folder> keeps its long sums there, as the game does from its first start on), with the seconds of each step over a twentieth.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

public static class WornWait
{
    static void Parts()
    {
        var clock = Stopwatch.StartNew();
        double from = 0.0;
        var said = new System.Collections.Generic.List<string>();
        T Took<T>(string what, Func<T> of)
        {
            var made = of();
            said.Add(FormattableString.Invariant($"{what} {clock.Elapsed.TotalSeconds - from:0.00}"));
            from = clock.Elapsed.TotalSeconds;
            return made;
        }
        var file = Took("the file read and eased", () => IsleFileGround.Read("unity/Assets/StreamingAssets/ValleyIsle").Eased(true));
        var dress = Took("dressed", () => ValleyIsleDress.Of(file));
        var worn = Took("worn", () => WornValley.Of(file, dress.places.ConvertAll(p => p.at)));
        var first = Took("the river before the floor", () => ValleyIsleDress.Rivered(worn));
        var floor = Took("the floor", () => ValleyFloor.Of(worn, first.land));
        var last = Took("the river", () => ValleyIsleDress.Rivered(floor));
        Took("what grows", () => new ValleyLife(last, floor, IslandPlan.ValleyHalf));
        Console.WriteLine("the ground: " + string.Join(", ", said));
    }

    public static void Say(ValleyRock rock)
    {
        UnderfootLook.On = CutLeaves.On = BrokenCliffsStep.On = CliffLayersSwitch.On = true;
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        CliffsAnswered.Fill();
        for (int round = 0; round < 3; round++) Parts();
        string kept = Environment.GetEnvironmentVariable("WORN_WAIT_KEPT");
        for (int round = 0; round < 3; round++)
            foreach (var (river, worn) in new[] { (false, false), (true, false), (true, true) })
            {
                if (kept != null)
                {
                    WorkKept.CodeFrom(() => $"{river} {worn}");
                    RockKept.Folder = kept;
                }
                var clock = Stopwatch.StartNew();
                var world = new IslandWorld();
                ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", river, worn, rock);
                double read = clock.Elapsed.TotalSeconds;
                var island = new RaisedIsland(world.Valley(1), 1);
                var slow = new System.Collections.Generic.List<string>();
                foreach (var step in RaisingStep.ByMake)
                {
                    double from = clock.Elapsed.TotalSeconds;
                    step.Make(island);
                    double took = clock.Elapsed.TotalSeconds - from;
                    if (took > 0.05) slow.Add(FormattableString.Invariant($"{step.GetType().Name} {took:0.00}"));
                }
                var cliffs = island.Of<BrokenCliffsStep.Made>();
                Console.WriteLine(FormattableString.Invariant($"{(worn ? "worn" : river ? "river" : "today")}: {clock.Elapsed.TotalSeconds:0.0} s in all, {read:0.0} of it the ground read; rock always there: {(cliffs.kept?.Sum(k => (long)k.rock.tris.Length / 3) ?? 0) / 1000} thousand triangles in {cliffs.kept?.Length ?? 0} pieces, {(cliffs.kept?.Sum(k => (long)k.Bytes) ?? 0) / 1048576} MB; {string.Join(", ", slow)}"));
                if (kept == null) continue;
                System.Threading.Thread.Sleep(1500);
                WorkKept.Written();
            }
    }
}
