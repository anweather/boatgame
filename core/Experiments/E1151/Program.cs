// Experiment #1151 (T162): would our streams read as real if their beds fell in steps, nearly level runs and short drops, where now each is smoothed to an even grade? dotnet run --project core/Experiments/E1151 -c Release -- <what> <folder> [seeds]
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        if (args[0] == "forest") Forest(seed);
        else Home(seed);
    }

    static void Forest(int seed)
    {
        var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeHome(seed));
        var t = plan.tall;
        int n = plan.GridPoints(out float step);
        float along = 0f;
        Console.WriteLine($"seed {seed}: {t.stream.Count} points, grid {step} m, half {plan.half}, fallsLow {t.fallsLow:0.0} high {t.fallsHigh:0.0} pool {t.poolLevel:0.0}");
        var heights = new Dictionary<int, float>();
        for (int k = 0; k < t.stream.Count; k++)
        {
            if (k > 0) along += (t.stream[k] - t.stream[k - 1]).magnitude;
            float ground = plan.Height(t.stream[k]), drawn = plan.DrawnAt(t.stream[k], n, step, heights);
            float s = k + 1 < t.stream.Count ? (t.streamLevel[k] - t.streamLevel[k + 1]) / Mathf.Max((t.stream[k + 1] - t.stream[k]).magnitude, 0.01f) : 0f;
            Console.WriteLine($"{along,6:0.0} m  level {t.streamLevel[k],7:0.00}  ground {ground,7:0.00}  drawn {drawn,7:0.00}  slope {s * 100f,6:0.0}%  runs {FallsShape.Runs(t, k)}");
        }
    }

    static void Home(int seed)
    {
        var plan = IslandPlan.MakeGrownHome(seed);
        var g = plan.Grown;
        int n = plan.GridPoints(out float step);
        var heights = new Dictionary<int, float>();
        foreach (var s in g.streams)
        {
            Console.WriteLine($"stream: weather side {s.weatherSide}, falls {s == g.falls}, lip {g.fallsLip}, {s.at.Count} points, {s.Length:0} m, grid {step} m");
            float along = 0f;
            for (int k = 0; k < s.at.Count; k++)
            {
                if (k > 0) along += (s.at[k] - s.at[k - 1]).magnitude;
                float ground = plan.Height(s.at[k]), drawn = plan.DrawnAt(s.at[k], n, step, heights);
                var a = s.at[Mathf.Max(k - 1, 0)];
                var b = s.at[Mathf.Min(k + 1, s.at.Count - 1)];
                var down = (b - a).normalized;
                var side = new Vector2(-down.y, down.x);
                float l2 = plan.Height(s.at[k] + side * 2f), r2 = plan.Height(s.at[k] - side * 2f), l4 = plan.Height(s.at[k] + side * 4f), r4 = plan.Height(s.at[k] - side * 4f);
                float slope = k + 1 < s.at.Count ? (s.bed[k] - s.bed[k + 1]) / Mathf.Max((s.at[k + 1] - s.at[k]).magnitude, 0.01f) : 0f;
                Console.WriteLine($"{along,6:0.0} m  bed {s.bed[k],7:0.00}  water {s.bed[k] + FallsShape.GrownWater,7:0.00}  ground {ground - s.bed[k],6:0.00}  drawn {drawn - s.bed[k],6:0.00}  2 m aside {l2 - s.bed[k],5:0.00} {r2 - s.bed[k],5:0.00}  4 m {l4 - s.bed[k],5:0.00} {r4 - s.bed[k],5:0.00}  floor {s.floor[k],4:0.0}  slope {slope * 100f,6:0.0}%");
            }
        }
    }
}
