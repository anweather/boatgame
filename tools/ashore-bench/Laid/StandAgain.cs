// What coming back to an island costs with its files on the disk (brief 572, StandWait): `ashorelaid.dll stand-again <seed> <key,key,...> [--steps] [switches]` makes each once with an empty folder and writes its files as the game does, then twice from them, and says the seconds of each, step by step with --steps, those of the surf's shore and of a big island's squares, which the game makes beside and after them, and what lies on the disk for it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static partial class StandWait
{
    static string KeptIn(string name)
    {
        string at = Path.Combine(Path.GetTempPath(), name + "-" + Guid.NewGuid().ToString("N"));
        (IslandsKept.Folder, RockKept.Folder) = (at, Path.Combine(at, "work"));
        WorkKept.CodeFrom(() => "stand");
        return at;
    }

    static (Unity.Mathematics.float4[] cells, Unity.Mathematics.float4[] ways) shore;

    static (RaisedIsland island, List<(string, double)> rows) MadeOnce(int seed, int key)
    {
        GC.Collect();
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        (source.Only, source.Warms) = (key, true);
        var p = source.PlacedIn(seed).First(o => o.key == key);
        var into = new List<IslandPlan>();
        double from = Now, first = from;
        source.In(seed, p.i, p.j, into);
        var rows = new List<(string, double)> { ("worker: whole", Now - from) };
        foreach (var (name, seconds) in source.StagesOf(seed, key)) rows.Add(("  " + name, seconds));
        var island = new RaisedIsland(into[0], seed);
        from = Now;
        LowWork.First(() => RaisingStep.MakeAll(island, () => Now)).Wait();
        rows.Add(("steps, as shared out", Now - from));
        foreach (var (name, seconds) in island.madeSteps.OrderBy(s => s.step, StringComparer.Ordinal)) rows.Add(("  " + name, seconds));
        rows.Add(("ALL", Now - first));
        rows.Add(("the surf's shore, beside them", Timed(() => shore = ShoreKept.Of(island.Kept, BrokenCliffsStep.Shoals(island), island.n, island.step, island.plan.reefAt > 0f || island.plan.laid is { Reefed: true }))));
        rows.Add(("the ground's squares, as it is raised", Timed(() =>
        {
            if (island.Of<GroundStep.Made>().points is { } points) LowWork.For(0, points.Squares, k => points.SquareOf(k));
        })));
        return (island, rows);
    }

    static void Settled(RaisedIsland island)
    {
        island.Of<BrokenCliffsStep.Made>().later?.Begin().Wait();
        WorkKept.Written();
    }

    static long OnDisk(string at) => Directory.Exists(at) ? Directory.GetFiles(at, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length) : 0;

    public static int Again(int seed, string[] keys, bool steps, int rounds = 3)
    {
        AsTheGame();
        Warmed(seed);
        Console.WriteLine("| island | made | read back | again | MB on the disk |\n|---|---|---|---|---|");
        foreach (string key in keys)
        {
            string at = KeptIn("stand-again");
            var made = new List<List<(string name, double seconds)>>();
            for (int k = 0; k < rounds; k++)
            {
                var (island, rows) = MadeOnce(seed, int.Parse(key));
                made.Add(rows);
                double written = Now;
                if (k == 0) Settled(island);
                if (k == 0) rows.Add(("the near rock made and all written, once it stands", Now - written));
                RaisingStep.TakeAllBack(island);
            }
            foreach (var (name, _) in made[0])
            {
                var all = made.Take(3).Select(r => r.Where(x => x.name == name).Sum(x => x.seconds)).ToArray();
                if (name != "ALL" && name[0] != 't' && (!steps || all.Max() < 0.02)) continue;
                Console.WriteLine($"| {key} {name} | {string.Join(" | ", all.Select(s => s.ToString("0.00")))} | {(name == "ALL" ? (OnDisk(at) / 1048576.0).ToString("0.00") : "")} |");
            }
            if (RockKept.Refused > 0) Console.WriteLine($"  REFUSED {RockKept.Refused}: {RockKept.LastRefusal}");
            if (steps)
                foreach (string f in Directory.GetFiles(at, "*", SearchOption.AllDirectories)) Console.WriteLine($"  {new FileInfo(f).Length / 1024} KB {Path.GetFileName(f)}");
            Directory.Delete(at, true);
        }
        return 0;
    }
}
