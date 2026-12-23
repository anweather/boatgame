// Experiment #1151 (T162): would our streams read as real if their beds fell in steps, nearly level runs and short drops, where now each is smoothed to an even grade? dotnet run --project core/Experiments/E1151 -c Release -- numbers <folder> [seeds] | charts <folder> | look <folder> | plan <folder> | film <folder> <view> <seconds> | profile forest|home <seed> | standing forest|home <seeds> | cost forest|home <seed> | overlap <seeds>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string what = args[0];
        if (what == "profile") Profile(args[1], int.Parse(args[2]));
        if (what == "numbers") Numbers.Run(args[1], args.Length > 2 ? int.Parse(args[2]) : 20);
        if (what == "look") Views.Take(args[1], 1);
        if (what == "plan") Views.Plan(args[1], 1);
        if (what == "film") Views.Film(args[1], args[2], 1, float.Parse(args[3]));
        if (what == "overlap") Overlap(int.Parse(args[1]));
        if (what == "charts")
        {
            Charts.Profiles(args[1]);
            Charts.BesideReal(args[1]);
        }
        if (what == "cost") CostOf.Tell(args[1], int.Parse(args[2]));
        if (what == "standing")
            for (int seed = 1; seed <= int.Parse(args[2]); seed++) Console.WriteLine($"{args[1]} {seed}: {Standing.Said(Standing.Count(args[1], seed))}");
    }

    public static IslandPlan Island(string which, int seed) => which == "forest" ? IslandPlan.MakeForest(seed, IslandPlan.MakeHome(seed)) : IslandPlan.MakeGrownHome(seed);

    public static RaisedIsland Raised(IslandPlan plan, int seed, bool stepped, bool rocks = false)
    {
        SteppedStreams.On = stepped;
        var island = new RaisedIsland(plan, seed);
        new CliffsStep().Make(island);
        new GroundStep().Make(island);
        new WaterfallStep().Make(island);
        if (rocks) new RocksStep().Make(island);
        SteppedStreams.On = false;
        return island;
    }

    static void Overlap(int seeds)
    {
        for (int seed = 1; seed <= seeds; seed++)
        {
            var island = Raised(Island("forest", seed), seed, true);
            var rock = CliffsStep.RockOf(island);
            int both = 0, least = int.MaxValue;
            foreach (int cell in island.fine.cells)
                for (int j = -4; j <= 4; j++)
                    for (int i = -4; i <= 4; i++)
                    {
                        if (!rock.Holds(cell % island.n + i, cell / island.n + j)) continue;
                        least = Mathf.Min(least, Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)));
                        if (i == 0 && j == 0) both++;
                    }
            Console.WriteLine($"seed {seed}: {island.fine.cells.Count} fine cells, {both} of them the cut rock's too, the nearest {(least == int.MaxValue ? "over 4" : least.ToString())} cells off");
        }
    }

    static void Profile(string which, int seed)
    {
        var plan = Island(which, seed);
        foreach (var s in SteppedStreams.Of(plan))
        {
            Console.WriteLine($"{which} seed {seed}: a stretch from {s.From:0.0} to {s.To:0.0} m, {s.drops.Count} drops");
            for (int i = 0; i < s.drops.Count; i++)
                Console.WriteLine($"  drop at {s.drops[i].lip:0.0} m of {s.drops[i].height:0.00} m from {s.drops[i].lipLevel:0.00}, then a run of {s.runs[i].Long:0.0} m at {s.runs[i].slope * 100f:0.00}%, today's fall there {(s.Today(s.drops[i].lip) - s.Today(s.runs[i].to)) / (s.runs[i].to - s.drops[i].lip) * 100f:0.0}%");
        }
    }
}
