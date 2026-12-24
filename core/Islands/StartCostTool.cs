// The island tool's `start-cost <home|jungle|dinosaurs|ordinary|town|city> [off|whole] [seed] [kept <folder>]`: one island raised as the game raises it, all but Unity's half, with everything new on (or `off`; `whole`, with the cliffs left whole): seconds and one core's seconds, each step's share, the most memory held while it is made and what is held after, and a print of its broken rock, its trees and its grid, the same print meaning the same stones. With `kept`, its rock is read from the folder if it is there and put there if not (RockKept). Run each by itself, with nothing beside it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("start-cost")]
public static class StartCostTool
{
    static readonly Dictionary<string, int> Isles = new() { ["jungle"] = 537460720, ["town"] = 537329712 };

    static string Walls()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static void Switch(bool on, bool cliffs)
    {
        IslandWorld.Use(new IslandWorld(new IslandOptions(homePlanted: on)));
        HomeVillageLaid.Made = on;
        HomeVillageLaid.Fill();
        IslandPlantsSwitch.On = on;
        HomesLand.On = on;
        TroddenLook.Shown = on;
        DinosaurSwitch.On = on;
        WildWoods.Settles = on ? DinosaurIsle.Settle : null;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
        BrokenCliffsStep.On = cliffs;
    }

    static PlacedIsland Placed(string what, int seed, List<PlacedIsland> all)
    {
        if (Isles.TryGetValue(what, out int key)) return all.First(p => p.key == key);
        var sites = WorldSites.Make(seed, all);
        if (what == "dinosaurs") return all.First(p => p.key == sites.dinosaurKey);
        var home = IslandWorld.Current.Home(seed).centre;
        return all.Where(p => sites.cityKeys.Contains(p.key) == (what == "city")).OrderBy(p => (p.centre - home).sqrMagnitude).First();
    }

    public static int Run(string[] args)
    {
        string what = args[1];
        bool on = !args.Contains("off");
        int seed = args.Skip(2).Select(a => int.TryParse(a, out int s) ? s : 0).FirstOrDefault(s => s > 0);
        if (seed == 0) seed = 1;
        Switch(on, on && !args.Contains("whole"));
        WorkKept.CodeFrom(() => WorkKept.CodeOf(new[] { on ? "-on" : "-off" }, WallSets.PrintOf(Walls()), typeof(RaisingStep).Assembly));
        RockKept.Folder = args.SkipWhile(a => a != "kept").Skip(1).FirstOrDefault();
        PlacedIsland there = null;
        MadeIslands source = null;
        if (what != "home")
        {
            source = MadeIslands.Use(IslandWorld.Current);
            there = Placed(what, seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)));
            source.Only = there.key;
        }
        long before = GC.GetTotalMemory(true), most = before;
        using var over = new CancellationTokenSource();
        var watching = new Thread(() =>
        {
            while (!over.IsCancellationRequested)
            {
                most = Math.Max(most, GC.GetTotalMemory(false));
                Thread.Sleep(2);
            }
        }) { Priority = ThreadPriority.AboveNormal, IsBackground = true };
        watching.Start();
        long passed = GC.GetTotalAllocatedBytes(true);
        var core = Process.GetCurrentProcess().TotalProcessorTime;
        var clock = Stopwatch.StartNew();
        IslandPlan plan;
        if (there == null) plan = IslandPlan.Home(seed);
        else
        {
            var found = new List<IslandPlan>();
            source.In(seed, there.i, there.j, found);
            plan = found[0];
        }
        double planned = clock.Elapsed.TotalSeconds;
        var island = new RaisedIsland(plan, seed);
        var steps = Make(island);
        double took = clock.Elapsed.TotalSeconds, cores = (Process.GetCurrentProcess().TotalProcessorTime - core).TotalSeconds;
        over.Cancel();
        watching.Join();
        passed = GC.GetTotalAllocatedBytes(true) - passed;
        long held = GC.GetTotalMemory(true);
        var inv = CultureInfo.InvariantCulture;
        Console.WriteLine(string.Format(inv, "{0} {1}: {2:0.00} s ({3:0.0} of one core), plan {4:0.00}, most {5:0} MB, kept {6:0} MB, passed through {7:0} MB ", what, (on ? args.Contains("whole") ? "all new but the cliffs" : "all new" : "off") + (island.Of<BrokenCliffsStep.Made>().read ? ", its rock kept" : ""), took, cores, planned, most / 1e6, (held - before) / 1e6, passed / 1e6));
        if (island.Of<BrokenCliffsStep.Made>().later is { } later)
        {
            clock.Restart();
            later.Whole();
            Console.WriteLine(string.Format(inv, "  then the 2 m rock, once it stands: {0:0.00} s, {1:0} MB more", clock.Elapsed.TotalSeconds, (GC.GetTotalMemory(true) - held) / 1e6));
        }
        Console.WriteLine("  " + string.Join(", ", steps.Where(s => s.seconds >= 0.02).Select(s => string.Format(inv, "{0} {1:0.00}", s.step, s.seconds))));
        WorkKept.Written();
        Console.WriteLine("  print " + Print(island));
        GC.KeepAlive(island);
        return 0;
    }

    static List<(string step, double seconds)> Make(RaisedIsland island)
    {
        var steps = new List<(string, double)>();
        double Timed(RaisingStep s)
        {
            var clock = Stopwatch.StartNew();
            s.Make(island);
            return clock.Elapsed.TotalSeconds;
        }
        LowWork.Run(() =>
        {
            var ahead = RaisingStep.ByMake.Where(s => s.MadeFromThePlanAlone).ToDictionary(s => s, s => LowWork.Run(() => Timed(s)));
            foreach (var s in RaisingStep.ByMake) steps.Add((s.GetType().Name, ahead.TryGetValue(s, out var made) ? made.Result : Timed(s)));
        }).Wait();
        return steps;
    }

    public static string Print(RaisedIsland island)
    {
        MadeWhole.Fill(island);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void Bits<T>(T[] all) where T : struct
        {
            hash.AppendData(BitConverter.GetBytes(all?.Length ?? -1));
            if (all != null) hash.AppendData(MemoryMarshal.AsBytes(all.AsSpan()));
        }
        Bits(island.heights);
        Bits(island.Of<GroundStep.Made>().tris);
        var g = island.Of<BrokenCliffsStep.Made>();
        if (g.rock != null)
        {
            for (int level = 0; level < CliffKey.Levels; level++)
                foreach (var key in g.rock.Chunks.At(level)) Bits(new[] { key.level, key.x, key.y, key.z });
            foreach (var p in g.kept.Concat(g.later?.Whole() ?? Array.Empty<BrokenCliffsStep.Handed>()).OrderBy(p => (p.key.level, p.key.x, p.key.y, p.key.z)))
            {
                Bits(p.rock.corners);
                Bits(p.rock.tris);
                Bits(p.turf);
                Bits(p.madeTurf);
                Bits(p.turfTris);
                Bits(p.solid?.at);
                Bits(p.solid?.tris);
            }
            int q = island.n - 1;
            Bits(Enumerable.Range(0, q * q).Select(k => g.bare(k % q, k / q)).ToArray());
        }
        Bits(g.trees?.SelectMany(t => new[] { t.foot, t.tip }).ToArray());
        Bits(island.Of<PalmsStep.Made>().palms?.Select(p => p.at).ToArray());
        Bits(island.Of<PlantsStep.Made>().beach?.Select(p => p.at).ToArray());
        Bits(island.Of<PlantsStep.Made>().inland?.Select(p => p.at).ToArray());
        Bits(island.Of<PlantsStep.Made>().flora?.Select(p => p.at).ToArray());
        Bits(island.Of<IslandPlantsStep.Made>().planting?.pieces.Select(p => p.at).ToArray());
        return Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }
}
