// The island tool's `island-sums <home|key|castle,...> [rounds] [switches]`: what each step of making an island asks of the processor, all cores together, beside the plain sum StartsQuicklyTests counts in (#1827): the middle of so many rounds, step by step, in plain sums and in seconds of one core. With -all-new and the play build's switches behind it, the islands as a player has them; with none, as the test has them.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("island-sums")]
public static class IslandSumsTool
{
    static string Walls()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static double Worked() => Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static double Seconds(Action work)
    {
        double from = Worked();
        work();
        return Worked() - from;
    }

    static void PlainSum()
    {
        var sums = new float[600];
        LowWork.For(0, sums.Length, k =>
        {
            float sum = 0f;
            for (int i = 0; i < 30000; i++) sum += BrokenCliffs.Noise(i * 0.37f, k * 0.61f, 3);
            sums[k] = sum;
        });
    }

    static IslandPlan Plan(string what)
    {
        if (what == "home") return IslandPlan.Home(1);
        int key = int.Parse(what, CultureInfo.InvariantCulture);
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = key;
        var placed = source.PlacedIn(1).First(q => q.key == key);
        var found = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, found);
        return found[0];
    }

    static double Middle(IEnumerable<double> of)
    {
        var all = of.OrderBy(x => x).ToArray();
        return all[all.Length / 2];
    }

    public static int Run(string[] args)
    {
        var inv = CultureInfo.InvariantCulture;
        int rounds = args.Length > 2 && int.TryParse(args[2], out int asked) ? asked : 7;
        IslandWorld.Use(new IslandWorld());
        if (!CommandLine.Given.Contains(AllNew.Flag)) IslandPlantsSwitch.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
        BrokenCliffsStep.On = true;
        foreach (string what in args[1].Split(','))
        {
            var plan = Plan(what);
            RaisedIsland Raised(Dictionary<string, List<double>> into)
            {
                var island = new RaisedIsland(plan, 1);
                foreach (var step in RaisingStep.ByMake)
                {
                    double took = Seconds(() => step.Make(island));
                    string name = step.GetType().Name;
                    if (!into.ContainsKey(name)) into[name] = new List<double>();
                    into[name].Add(took);
                }
                island.Kept.LetGo();
                return island;
            }
            for (int k = 0; k < 3; k++) Raised(new Dictionary<string, List<double>>());
            PlainSum();
            var steps = new Dictionary<string, List<double>>();
            var plain = new List<double>();
            var whole = new List<double>();
            for (int k = 0; k < rounds; k++)
            {
                plain.Add(Seconds(PlainSum));
                whole.Add(Seconds(() => Raised(steps)));
            }
            double sum = Middle(plain);
            Console.WriteLine(string.Format(inv, "{0}: {1:0.0} plain sums, {2:0.00} s of one core (a plain sum {3:0.000} s)", what, Middle(whole) / sum, Middle(whole), sum));
            foreach (var step in steps.OrderByDescending(s => Middle(s.Value)).Where(s => Middle(s.Value) >= 0.02)) Console.WriteLine(string.Format(inv, "  {0,-22} {1,6:0.00} sums {2,6:0.00} s", step.Key, Middle(step.Value) / sum, Middle(step.Value)));
        }
        return 0;
    }
}
