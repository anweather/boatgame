// How long an island takes until it stands, as far as plain sums go (brief 561): `ashorelaid.dll stand-list <seed> [switches]` says the islands of a world, its biomes and cities; `stand-play <seed> <key> <flown|come>` has the game's own order bring it: the eye set down before the island, or flown to it from 6 km at 60 m/s, every island in sight asked for, and says when each near one is known whole and made and what was worked on before it (StandPlay.cs); `stand-steps <seed> <key,key,...> [switches]` makes each twice from nothing, every stage of the island maker's worker and every raising step timed by itself, with what each allots; put `taskset -c 0` before it for one core. No island cache is read or written, but by `stand-kept <seed> <key,key,...>`, which says how long settling an island takes made and read back.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public static partial class StandWait
{
    static readonly Stopwatch clock = Stopwatch.StartNew();

    static double Now => clock.Elapsed.TotalSeconds;

    static void AsTheGame()
    {
        MadeIslands.Clock = () => Now;
        BrokenCliffsStep.Folder = System.IO.Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        IslandPlan.AsksWhoSmokes = true;
    }

    public static int List(int seed)
    {
        AsTheGame();
        IslandWorld.Use(new IslandWorld());
        double from = Now;
        var source = MadeIslands.Use();
        var all = source.PlacedIn(seed);
        Console.WriteLine($"the world laid in {Now - from:0.00} s, {all.Count} islands");
        foreach (var p in all.OrderBy(p => World.Distance(p.centre, World.HomeCentre)))
            Console.WriteLine($"{p.key}\t{p.recipe.biome.id}\t{source.GrantOf(seed, p)}\t{(source.CityAt(seed, p.centre, out string theme) != null ? theme : "")}\tradius {p.recipe.radius:0}\tpeak {p.recipe.peak:0}\t{World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} km from home\tits middle {p.centre.x:0} {p.centre.y:0}");
        return 0;
    }

    public static int Kept(int seed, string[] keys)
    {
        AsTheGame();
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        IslandsKept.Folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "stand-kept-" + Guid.NewGuid().ToString("N"));
        foreach (string key in keys)
        {
            var p = source.PlacedIn(seed).First(o => o.key == int.Parse(key));
            var said = new List<string>();
            for (int k = 0; k < 3; k++)
            {
                double from = Now;
                source.SettledOf(seed, p);
                said.Add($"{Now - from:0.00} s");
            }
            Console.WriteLine($"{key} settled: {said[0]} made and kept, read back {said[1]}, {said[2]}");
        }
        Console.WriteLine($"on the disk {System.IO.Directory.GetFiles(IslandsKept.Folder, "*", System.IO.SearchOption.AllDirectories).Sum(f => new System.IO.FileInfo(f).Length) / 1048576.0:0.0} MB");
        System.IO.Directory.Delete(IslandsKept.Folder, true);
        return 0;
    }

    public static int Steps(int seed, string[] keys)
    {
        AsTheGame();
        foreach (string key in keys)
        {
            var rows = new Dictionary<string, List<double>>();
            var order = new List<string>();
            void Row(string name, double seconds)
            {
                if (!rows.TryGetValue(name, out var of))
                {
                    rows[name] = of = new List<double>();
                    order.Add(name);
                }
                of.Add(seconds);
            }
            string said = "";
            for (int round = 0; round < 2; round++)
            {
                GC.Collect();
                IslandWorld.Use(new IslandWorld());
                var source = MadeIslands.Use();
                (source.Only, source.Warms) = (int.Parse(key), true);
                var p = source.PlacedIn(seed).First(o => o.key == source.Only);
                double from = Now, first = from;
                MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _));
                Row("worker: shape from afar", Now - from);
                from = Now;
                MadeIslands.CoarseOf(p, IslandMaker.Fitted(p.recipe, out _));
                Row("worker: coarse", Now - from);
                var into = new List<IslandPlan>();
                from = Now;
                source.In(seed, p.i, p.j, into);
                Row("worker: whole", Now - from);
                foreach (var (name, seconds) in source.StagesOf(seed, p.key)) Row("  " + name, seconds);
                var island = new RaisedIsland(into[0], seed);
                double steps = Now;
                foreach (var step in RaisingStep.ByMake)
                {
                    from = Now;
                    step.Make(island);
                    Row(step.GetType().Name, Now - from);
                }
                Row("all raising steps", Now - steps);
                Row("ALL", Now - first);
                var again = new RaisedIsland(into[0], seed);
                from = Now;
                var used = Process.GetCurrentProcess().TotalProcessorTime;
                LowWork.First(() => RaisingStep.MakeAll(again, () => Now)).Wait();
                Row("the steps as the game shares them out", Now - from);
                Row("  cores busy meanwhile", (Process.GetCurrentProcess().TotalProcessorTime - used).TotalSeconds / (Now - from));
                said = $"{p.recipe.biome.id}, {source.GrantOf(seed, p)}{(source.CityAt(seed, p.centre, out string theme) != null ? " " + theme : "")}, {island.n} points across";
            }
            Console.WriteLine($"\n| {seed} {key} {said} | first | again |\n|---|---|---|");
            foreach (string name in order)
                if (rows[name].Max() >= 0.03) Console.WriteLine($"| {name} | {string.Join(" | ", rows[name].Select(s => s.ToString("0.00")))} |");
        }
        return 0;
    }
}
