using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Every world has its path and its shrine (B88), without Play mode and without Unity (the core runs it too): for the world seeds 1 to 50 the home island has a path from the village to its top, where the shrine stands; walked on the ground as drawn (the plan's heights on the island's own grid, as Islands lays it) it is at least half again as long as the straight line and nowhere steeper than PathTests.Steepest; and seed 1's path is the one B81 laid.
public class PathEverySeedTests
{
    public const int Seeds = 50;
    public const float Steepest = 0.75f, Winds = 1.5f;

    static readonly Vector3[] SeedOne =
    {
        new Vector3(101.89f, 3.60f, 320.92f), new Vector3(89.31f, 4.20f, 336.19f), new Vector3(79.15f, 3.63f, 353.39f),
        new Vector3(64.39f, 4.42f, 354.88f), new Vector3(50.61f, 7.30f, 347.84f), new Vector3(38.86f, 8.85f, 363.91f),
        new Vector3(26.53f, 11.15f, 351.21f), new Vector3(17.08f, 15.36f, 348.54f), new Vector3(18.86f, 14.47f, 367.94f),
        new Vector3(5.83f, 13.11f, 360.98f), new Vector3(-3.99f, 17.14f, 376.56f),
    };

    public struct Walked
    {
        public float length, straight, steepest, peak;
    }

    public static Walked Walk(IslandPlan plan)
    {
        var path = plan.path;
        int n = plan.GridPoints(out float step);
        var heights = new Dictionary<int, float>();
        float Ground(Vector2 xz) => plan.DrawnAt(xz, n, step, heights);
        var w = new Walked { straight = path.straight };
        var before = path.Start;
        float h0 = Ground(before);
        for (int i = 1; i < path.points.Count; i++)
        {
            var a = new Vector2(path.points[i - 1].x, path.points[i - 1].z);
            var b = new Vector2(path.points[i].x, path.points[i].z);
            for (int k = 1; k <= 4; k++)
            {
                var q = Vector2.Lerp(a, b, k / 4f);
                float h = Ground(q), run = (q - before).magnitude;
                w.length += run;
                w.steepest = Mathf.Max(w.steepest, Mathf.Abs(h - h0) / Mathf.Max(run, 1e-4f));
                before = q;
                h0 = h;
            }
        }
        w.peak = float.MinValue;
        for (float z = -plan.radius * 1.4f; z <= plan.radius * 1.4f; z += 4f)
            for (float x = -plan.radius * 1.4f; x <= plan.radius * 1.4f; x += 4f)
                w.peak = Mathf.Max(w.peak, plan.Height(plan.centre + new Vector2(x, z)));
        return w;
    }

    [Test, Category("Long")]
    public void EveryWorldHasItsPathAndShrine()
    {
        var failed = new List<string>();
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var plan = IslandPlan.MakeKeptHome(seed);
            var path = plan.path;
            if (path == null)
            {
                failed.Add($"seed {seed}: no path, no shrine");
                continue;
            }
            var w = Walk(plan);
            if ((path.Start - plan.village).magnitude >= plan.villageRound) failed.Add($"seed {seed}: it does not leave the village");
            if (Mathf.Abs(path.top.y - plan.Height(path.Top)) >= 0.05f) failed.Add($"seed {seed}: the top not levelled round the shrine");
            if (w.peak - path.top.y >= 1f) failed.Add($"seed {seed}: the shrine {w.peak - path.top.y:0.0} m under the island's top");
            if (w.length / w.straight < Winds) failed.Add($"seed {seed}: winds {w.length / w.straight:0.00}");
            if (w.steepest > Steepest) failed.Add($"seed {seed}: steepest {w.steepest:0.00}");
            if (path.Steepest(plan, out var at) > HillPath.Walkable) failed.Add($"seed {seed}: steeper than the planner allows at {at}");
        }
        Assert.IsEmpty(failed, string.Join("; ", failed));
    }

    [Test]
    public void SeedOnesPathIsUnchanged()
    {
        var path = IslandPlan.MakeKeptHome(1).path;
        Assert.IsNotNull(path);
        Assert.AreEqual(219, path.points.Count);
        Assert.AreEqual(0.18f, path.grade, 1e-6f);
        for (int k = 0; k < SeedOne.Length; k++)
            Assert.Less((path.points[k * 20] - SeedOne[k]).magnitude, 0.02f, $"point {k * 20}: {path.points[k * 20]}");
    }

    public static string Table(int from, int to)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var sb = new System.Text.StringBuilder();
        for (int seed = from; seed <= to; seed++)
        {
            var plan = IslandPlan.MakeKeptHome(seed);
            if (plan.path == null)
            {
                sb.AppendLine($"{seed} no path");
                continue;
            }
            var w = Walk(plan);
            sb.AppendLine(string.Format(inv, "{0} length {1:0} m, straight {2:0} m, {3:0.00} times, steepest {4:0.00} as drawn, {5:0.00} planned, grade {6:0.00}", seed, w.length, w.straight, w.length / w.straight, w.steepest, plan.path.Steepest(plan, out _), plan.path.grade));
        }
        return sb.ToString();
    }
}
