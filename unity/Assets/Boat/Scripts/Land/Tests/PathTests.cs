using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The hill path and the shrine (B81) without Play mode: the home island has a path from the village to its top, the same every time (D2); it winds (at least half again as long as the straight line); walked on the ground as drawn (the island's own mesh) it is nowhere steeper than a person walks; no rock stands on it, some lie beside it; and the top is levelled round the shrine. PathTests.Table(1) prints the numbers.
public class PathTests
{
    public const float Steepest = 0.75f, Walks = 3.2f;

    public struct Walked
    {
        public float length, straight, steepest, rise, seconds, steepestFrom;
        public Vector2 steepestAt;
    }

    public static Walked Walk(int seed)
    {
        var plan = IslandPlan.Home(seed);
        Islands.RocksOf(plan, seed, out var heights, out int n, out float step);
        var path = plan.path;
        var w = new Walked { straight = path.straight };
        float Ground(Vector2 xz) => IslandRocks.GroundAt(heights, n, step, plan.half, xz - plan.centre);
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
                float grade = Mathf.Abs(h - h0) / Mathf.Max(run, 1e-4f);
                if (grade > w.steepest)
                {
                    w.steepest = grade;
                    w.steepestAt = q;
                    w.steepestFrom = (q - path.Top).magnitude;
                }
                before = q;
                h0 = h;
            }
        }
        w.rise = h0 - Ground(path.Start);
        w.seconds = w.length / Walks;
        return w;
    }

    [Test]
    public void TheHomeIslandHasOne()
    {
        var plan = IslandPlan.Home(1);
        Assert.IsNotNull(plan.path, "a path on the home island");
        var path = plan.path;
        Assert.Less((path.Start - plan.village).magnitude, plan.villageRound, "it leaves the village");
        Assert.Less(Mathf.Abs(path.top.y - plan.Height(path.Top)), 0.05f, "the top levelled round the shrine");
        const float ItsHill = 120f;
        float peak = float.MinValue;
        for (float z = -ItsHill; z <= ItsHill; z += 4f)
            for (float x = -ItsHill; x <= ItsHill; x += 4f)
                peak = Mathf.Max(peak, plan.Height(path.Top + new Vector2(x, z)));
        Assert.Less(peak - path.top.y, 1f, "the shrine on its hill's top, the great ridge another hill");
    }

    [Test]
    public void TheSameEveryTime()
    {
        var a = IslandPlan.Home(1).path;
        var b = IslandPlan.MakeHome(1).path;
        Assert.AreEqual(a.points.Count, b.points.Count);
        for (int i = 0; i < a.points.Count; i += 7) Assert.AreEqual(a.points[i], b.points[i]);
    }

    [Test]
    public void ItWindsAndCanBeWalked()
    {
        var w = Walk(1);
        Assert.GreaterOrEqual(w.length / w.straight, 1.5f, "it winds");
        Assert.LessOrEqual(w.steepest, Steepest, $"steepest {w.steepest:0.00} at {w.steepestAt}");
        Assert.Greater(w.rise, 10f, "it climbs");
    }

    [Test]
    public void RocksBesideItNoneOnIt()
    {
        var plan = IslandPlan.Home(1);
        var made = Islands.RocksOf(plan, 1, out _, out _, out _);
        int beside = 0;
        foreach (var r in made.rocks)
        {
            var at = plan.centre + new Vector2(r.at.x, r.at.z);
            float from = plan.path.From(at);
            Assert.GreaterOrEqual(from, HillPath.Worn + r.size.x * 0.5f, $"a {r.kind} at {at} on the path");
            Assert.Greater((at - plan.path.Top).magnitude, HillPath.Pad * 1.5f, $"a {r.kind} at {at} by the shrine");
            if (from < HillPath.Flat + HillPath.Eased + 2f) beside++;
        }
        Assert.GreaterOrEqual(beside, 8, "rocks beside the path");
    }

    public static string Table(int seed)
    {
        var plan = IslandPlan.Home(seed);
        var path = plan.path;
        if (path == null) return "no path";
        var w = Walk(seed);
        var made = Islands.RocksOf(plan, seed, out _, out _, out _);
        int beside = 0;
        foreach (var r in made.rocks)
            if (path.From(plan.centre + new Vector2(r.at.x, r.at.z)) < HillPath.Flat + HillPath.Eased + 2f) beside++;
        var sb = new StringBuilder();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        sb.AppendLine(string.Format(inv, "from {0:0.0}, {1:0.0} (the village, {2:0.0} m up) to the shrine at {3:0.0}, {4:0.0} ({5:0.0} m up)", path.Start.x, path.Start.y, plan.villageLevel, path.top.x, path.top.z, path.top.y));
        sb.AppendLine(string.Format(inv, "length {0:0} m, straight line {1:0} m: {2:0.00} times; {3} hairpins; laid at a grade of {4:0.00}", w.length, w.straight, w.length / w.straight, path.turns, path.grade));
        sb.AppendLine(string.Format(inv, "on the ground as drawn: steepest {0:0.00} ({1:0} degrees), {2:0.0} m from the top; rise {3:0.0} m", w.steepest, Mathf.Atan(w.steepest) * Mathf.Rad2Deg, w.steepestFrom, w.rise));
        sb.AppendLine(string.Format(inv, "a walk of {0:0} s at {1} m/s; {2} rocks beside it, {3} on the island", w.seconds, Walks, beside, made.rocks.Count));
        return sb.ToString();
    }
}
