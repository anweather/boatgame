using System.Collections.Generic;
using UnityEngine;

// Where a city's major roads lie inside one another's width (C47): a point every 2 m along each major road's middle that lies on another major road's paving (within the two half widths of its middle) is inside it, but where the two meet (within MeetReach of a place where their middles cross at MeetAngle or more, or where one ends on the other's paving) and in the market's square and round its edge, where every major road meets.
public static class CityMajors
{
    public const float Every = 2f, MeetReach = 24f, MarketReach = 24f, MeetAngle = 20f;
    public const int MostCuts = 400;

    public sealed class Inside
    {
        public CityStreet road, within;
        public float metres;
        public readonly List<Vector2> points = new();
    }

    public static List<CityStreet> Of(CityPlan plan) => plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<Vector2> Middle(CityStreet s)
    {
        var line = new List<Vector2>();
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
            for (int i = 0; i < steps; i++) line.Add(Vector2.Lerp(a, b, i / (float)steps));
        }
        var last = pts[pts.Count - 1];
        line.Add(new Vector2(last.x, last.z));
        return line;
    }

    public static List<Vector2> Meetings(CityStreet a, List<Vector2> aLine, CityStreet b, List<Vector2> bLine)
    {
        var meet = new List<Vector2>();
        float both = a.way.halfWidth + b.way.halfWidth + CityLayouts.JoinWithin, least = Mathf.Sin(MeetAngle * Mathf.Deg2Rad);
        for (int i = 1; i < aLine.Count; i++)
        {
            var p = aLine[i - 1];
            var r = aLine[i] - p;
            if (b.way.Nearest(p, out _) > Every * 2f) continue;
            for (int j = 1; j < bLine.Count; j++)
            {
                var q = bLine[j - 1];
                var s = bLine[j] - q;
                float cross = r.x * s.y - r.y * s.x;
                if (Mathf.Abs(cross) < least * r.magnitude * s.magnitude) continue;
                var qp = q - p;
                float t = (qp.x * s.y - qp.y * s.x) / cross, u = (qp.x * r.y - qp.y * r.x) / cross;
                if (t >= 0f && t <= 1f && u >= 0f && u <= 1f) meet.Add(p + r * t);
            }
        }
        foreach (var (line, other) in new[] { (aLine, b), (bLine, a) })
            foreach (var e in new[] { line[0], line[line.Count - 1] })
                if (other.way.Nearest(e, out _) <= both) meet.Add(e);
        return meet;
    }

    public static bool AtTheMarket(CityPlan plan, Vector2 p) => (p - plan.market).magnitude < plan.marketRadius + MarketReach;

    public static List<Vector2> Within(CityPlan plan, CityStreet a, List<Vector2> aLine, CityStreet b, List<Vector2> bLine)
    {
        float within = a.way.halfWidth + b.way.halfWidth;
        List<Vector2> meet = null;
        var counted = new List<Vector2>();
        foreach (var p in aLine)
        {
            if (AtTheMarket(plan, p) || b.way.Nearest(p, out _) >= within) continue;
            meet ??= Meetings(a, aLine, b, bLine);
            bool atMeeting = false;
            foreach (var m in meet)
                if ((m - p).sqrMagnitude <= MeetReach * MeetReach)
                {
                    atMeeting = true;
                    break;
                }
            if (!atMeeting) counted.Add(p);
        }
        return counted;
    }

    public static List<Inside> All(CityPlan plan)
    {
        var roads = Of(plan);
        var lines = roads.ConvertAll(Middle);
        var found = new List<Inside>();
        for (int i = 0; i < roads.Count; i++)
            for (int j = 0; j < roads.Count; j++)
            {
                if (i == j) continue;
                var counted = Within(plan, roads[i], lines[i], roads[j], lines[j]);
                if (counted.Count == 0) continue;
                var x = new Inside { road = roads[i], within = roads[j], metres = counted.Count * Every };
                x.points.AddRange(counted);
                found.Add(x);
            }
        return found;
    }

    public static float Metres(CityPlan plan)
    {
        var seen = new HashSet<(CityStreet, Vector2)>();
        foreach (var x in All(plan))
            foreach (var p in x.points) seen.Add((x.road, p));
        return seen.Count * Every;
    }

    public static int Apart(CityWork w)
    {
        var plan = w.plan;
        int cut = 0;
        for (int guard = 0; guard < MostCuts; guard++)
        {
            var roads = Of(plan);
            var lines = roads.ConvertAll(Middle);
            int at = -1;
            var drop = new HashSet<Vector2>();
            for (int later = 1; later >= 0 && at < 0; later--)
                for (int i = 0; i < roads.Count && at < 0; i++)
                {
                    if (roads[i].island) continue;
                    for (int j = 0; j < roads.Count; j++)
                        if (j != i && (j < i) == (later == 1))
                            foreach (var p in Within(plan, roads[i], lines[i], roads[j], lines[j])) drop.Add(p);
                    if (drop.Count > 0) at = i;
                }
            for (int i = 0; i < roads.Count && at < 0; i++)
            {
                if (!roads[i].island) continue;
                for (int j = 0; j < roads.Count && at < 0; j++)
                {
                    if (j == i || roads[j].island) continue;
                    var inside = Within(plan, roads[i], lines[i], roads[j], lines[j]);
                    float within = roads[i].way.halfWidth + roads[j].way.halfWidth;
                    foreach (var q in lines[j])
                        foreach (var p in inside)
                            if ((q - p).sqrMagnitude < within * within)
                            {
                                drop.Add(q);
                                break;
                            }
                    if (drop.Count > 0) at = j;
                }
            }
            if (at < 0) break;
            var a = roads[at];
            var line = lines[at];
            bool Covered(List<Vector2> run)
            {
                foreach (var p in run)
                {
                    bool inside = false;
                    for (int j = 0; j < roads.Count && !inside; j++)
                        inside = j != at && roads[j].way.Nearest(p, out _) < a.way.halfWidth + roads[j].way.halfWidth;
                    if (!inside) return false;
                }
                return true;
            }
            var runs = new List<List<Vector2>>();
            var run = new List<Vector2>();
            foreach (var p in line)
            {
                if (!drop.Contains(p))
                {
                    run.Add(p);
                    continue;
                }
                if (run.Count > 0) runs.Add(run);
                run = new List<Vector2>();
            }
            if (run.Count > 0) runs.Add(run);
            runs.RemoveAll(r => Length(r) < CityPlans.LeastStreet || Covered(r));
            runs.Sort((x, y) => Length(y).CompareTo(Length(x)));
            w.Take(a);
            for (int k = 0; k < runs.Count; k++)
            {
                var laid = w.Lay(runs[k], a.kind, a.rank, k == 0 ? a.name : null);
                if (laid != null && w.joining.Contains(a)) w.joining.Add(laid);
            }
            cut++;
        }
        return cut;
    }

    static float Length(List<Vector2> line)
    {
        float len = 0f;
        for (int k = 1; k < line.Count; k++) len += (line[k] - line[k - 1]).magnitude;
        return len;
    }
}
