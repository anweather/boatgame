using System.Collections.Generic;
using UnityEngine;

// Where a village's ways cross its walls (C149, the user's rule of 2026-12-10): every way walked a quarter metre at a time and each step held against the free-standing bounds (a wall, fence or hedge, whose gates and gaps are where no bound is drawn) and the retaining walls where they stand but for the flights of steps laid up them where a way climbs (WorkedGround.Flights); a step across either is a way through a wall.
public readonly struct WallCrossing
{
    public readonly string village, wall;
    public readonly int way;
    public readonly Vector2 at;

    public WallCrossing(string village, int way, string wall, Vector2 at)
    {
        this.village = village;
        this.way = way;
        this.wall = wall;
        this.at = at;
    }

    public override string ToString() => $"{village}: way {way} through {wall} at ({at.x:0.0}, {at.y:0.0})";
}

public static class WaysThroughWalls
{
    public const float Step = 0.25f;

    public static List<Vector2> Walked(Vector2[] line, float step = Step)
    {
        var points = new List<Vector2> { line[0] };
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            int n = Mathf.Max(1, Mathf.CeilToInt(l / step));
            for (int k = 1; k <= n; k++) points.Add(Vector2.Lerp(line[i - 1], line[i], k / (float)n));
        }
        return points;
    }

    public static IEnumerable<(Vector2 a, Vector2 b, string what)> Bounds(SettlementPlan v)
    {
        foreach (var (line, kind) in v.bounds)
            for (int i = 1; i < line.Length; i++) yield return (line[i - 1], line[i], kind.ToString());
    }

    public static IEnumerable<(Vector2 a, Vector2 b, string what)> Retaining(WorkedGround g)
    {
        for (int i = 0; i < g.Works.walls.Count; i++)
        {
            var w = g.Works.walls[i];
            var dir = (w.to - w.from).normalized;
            foreach (var (from, to) in WorkedGround.Standing(w, g.Height, w.Length))
            {
                float at = from;
                var climbs = new List<(float from, float to)>();
                foreach (var f in g.Flights) if (f.wall == i) climbs.Add((f.from, f.to));
                climbs.Sort((x, y) => x.from.CompareTo(y.from));
                foreach (var (lo, hi) in climbs)
                {
                    if (hi <= at || lo >= to) continue;
                    if (lo > at) yield return (w.from + dir * at, w.from + dir * lo, "retaining wall");
                    at = Mathf.Max(at, hi);
                }
                if (at < to) yield return (w.from + dir * at, w.from + dir * to, "retaining wall");
            }
        }
    }

    public static List<WallCrossing> Crossings(string village, IReadOnlyList<Vector2[]> ways, IEnumerable<(Vector2 a, Vector2 b, string what)> walls)
    {
        var found = new List<WallCrossing>();
        var all = new List<(Vector2 a, Vector2 b, string what)>(walls);
        for (int w = 0; w < ways.Count; w++)
        {
            var walked = Walked(ways[w]);
            foreach (var wall in all)
            {
                var lo = Vector2.Min(wall.a, wall.b) - Vector2.one * Step;
                var hi = Vector2.Max(wall.a, wall.b) + Vector2.one * Step;
                for (int k = 1; k < walked.Count; k++)
                {
                    var p = walked[k - 1];
                    var q = walked[k];
                    if (Mathf.Max(p.x, q.x) < lo.x || Mathf.Min(p.x, q.x) > hi.x || Mathf.Max(p.y, q.y) < lo.y || Mathf.Min(p.y, q.y) > hi.y) continue;
                    if (Crosses(p, q, wall.a, wall.b, out var at))
                    {
                        found.Add(new WallCrossing(village, w, wall.what, at));
                        break;
                    }
                }
            }
        }
        return found;
    }

    public static bool Crosses(Vector2 p, Vector2 q, Vector2 a, Vector2 b, out Vector2 at)
    {
        at = default;
        var r = q - p;
        var s = b - a;
        float d = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(d) < 1e-9f) return false;
        var ap = a - p;
        float t = (ap.x * s.y - ap.y * s.x) / d;
        float u = (ap.x * r.y - ap.y * r.x) / d;
        if (t <= 0f || t > 1f || u < 0f || u > 1f) return false;
        at = p + r * t;
        return true;
    }
}
