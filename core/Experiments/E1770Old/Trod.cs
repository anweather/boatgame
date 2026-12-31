// An island's footpath as a walker's feet meet it (#1770), rock and all: how steep its worst metre is and where, how steep its last twenty metres are, and the loose rocks that lie on it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Trod
{
    const float Every = 0.5f, TooSteep = 1f;

    public static void Said(RaisedIsland island, IBrokenRock rock, int key, string kind, GrowthTrail trail)
    {
        var planted = island.plan.planted;
        if (planted == null || planted.trodden.Count == 0)
        {
            Console.WriteLine($"{key} {kind}: no footpath");
            return;
        }
        float Top(Vector2 p) => rock.InHole(p.x, p.y) ? rock.TopAt(p.x, p.y) : island.plan.made.Shape(p, out _, out _, out _);
        var at = new List<Vector2>();
        foreach (var line in planted.trodden)
            for (int k = 1; k < line.Count; k++)
                for (float d = 0f, l = (line[k] - line[k - 1]).magnitude; d < l; d += Every) at.Add(Vector2.Lerp(line[k - 1], line[k], d / l));
        float worst = 0f, last = 0f;
        int steep = 0;
        Vector2 where = default;
        for (int k = 2; k < at.Count; k++)
        {
            if ((at[k] - at[k - 2]).magnitude > 3f * Every) continue;
            float climbs = Mathf.Abs(Top(at[k]) - Top(at[k - 2])) / Mathf.Max(0.5f, (at[k] - at[k - 2]).magnitude);
            if (climbs > TooSteep) steep++;
            if (climbs > worst) (worst, where) = (climbs, at[k]);
            if (planted.view is { } view && (at[k] - view).magnitude < 20f) last = Mathf.Max(last, climbs);
        }
        var rocks = island.Of<RocksStep.Made>().rocks.rocks;
        int on = rocks.Count(r => at.Exists(p => (p - new Vector2(r.at.x, r.at.z)).magnitude < Mathf.Max(r.size.x, r.size.z) * 0.5f + 0.3f));
        float bare = 0f, asked = 0f;
        float Bare(Vector2 p) => island.plan.made.Shape(p, out _, out _, out _);
        for (int k = 2; k < at.Count; k++)
            if ((at[k] - at[k - 2]).magnitude is var far && far > 0.3f && far <= 3f * Every) bare = Mathf.Max(bare, Mathf.Abs(Bare(at[k]) - Bare(at[k - 2])) / far);
        var points = trail.points;
        for (int k = 1; k < points.Count; k++)
            for (float d = 1f, l = new Vector2(points[k].x - points[k - 1].x, points[k].z - points[k - 1].z).magnitude; d < l; d += Every)
            {
                Vector2 a = new(points[k - 1].x, points[k - 1].z), b = new(points[k].x, points[k].z);
                asked = Mathf.Max(asked, Mathf.Abs(Bare(Vector2.Lerp(a, b, d / l)) - Bare(Vector2.Lerp(a, b, (d - 1f) / l))));
            }
        if (Environment.GetEnvironmentVariable("WHY") != null)
        {
            Console.WriteLine($"   way {string.Join(" ", points.Select(q => $"({q.x:0},{q.z:0} h{q.y:0.0})"))}");
            foreach (var run in planted.trodden) Console.WriteLine($"   run {run.Count}: {string.Join(" ", run.Select(q => $"({q.x:0.0},{q.y:0.0} h{Bare(q):0.0})"))}");
        }
        Console.WriteLine($"   on the ground alone {bare:0.00}, on the way as it was found {asked:0.00}");
        Console.WriteLine($"{key} {kind}: {at.Count * Every:0} m, worst metre {worst:0.00} at {where}, {steep * Every:0.0} m steeper than {TooSteep}, the last 20 m {last:0.00}, rocks on it {on} of {rocks.Count}; view {planted.view}");
    }
}
