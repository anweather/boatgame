using System.Collections.Generic;
using UnityEngine;

// A city's streets led to its main roads' gates (C128): one that leaves by a gate on no main road, a main road's gate close by, cut back inside to where it meets a main road and joined to that road again outside.
public static class CityWallRoads
{
    public const float FoldGates = 160f, FoldReach = 80f, FoldJoin = 40f, FoldClear = 4f;

    public static int ToTheMainRoads(CityPlan plan, CityWall wall, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (lane == null || !plan.Rules.Ordered) return 0;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2);
        int folded = 0;
        foreach (var g in wall.gates.ToArray())
        {
            if (g.streets.Exists(s => s.rank == RoadRank.Major)) continue;
            if (!wall.gates.Exists(o => o != g && o.streets.Exists(s => s.rank == RoadRank.Major) && (o.at - g.at).magnitude <= FoldGates)) continue;
            foreach (var s in g.streets.ToArray())
                if (s != wall.landGate && Folded(plan, wall, s, g, majors, lane)) folded++;
        }
        if (folded > 0) plan.gave.Add($"{folded} streets through a gate on no main road led outside the wall to a main road's gate instead");
        return folded;
    }

    static bool Folded(CityPlan plan, CityWall wall, CityStreet s, CityGate g, List<CityStreet> majors, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (!plan.streets.Contains(s)) return false;
        var line = s.way.points.ConvertAll(q => new Vector2(q.x, q.z));
        int cross = CrossedAt(wall, line, g);
        if (cross < 0) return false;
        int inward = wall.Inside(line[cross - 1]) ? -1 : 1;
        int inAt = InsideAt(wall, s, line, inward < 0 ? cross - 1 : cross, inward, majors);
        if (inAt < 0) return false;
        int outAt = OutsideAt(wall, line, inward < 0 ? cross : cross - 1, -inward, majors, out var to);
        if (outAt < 0) return false;
        if ((to - line[outAt]).magnitude > s.way.halfWidth + CityRoads.JoinWithin && lane(CityWork.Line(line[outAt], to)) == null) return false;
        CutOut(plan, s, Mathf.Min(inAt, outAt), Mathf.Max(inAt, outAt));
        return true;
    }

    static int CrossedAt(CityWall wall, List<Vector2> line, CityGate g)
    {
        for (int k = 1; k < line.Count; k++)
            foreach (var run in wall.runs)
                foreach (var (p, q) in run.Segments())
                    if (CityLines.Cross(line[k - 1], line[k], p, q, out var x) && (x - g.at).magnitude <= g.width + CityWalls.Step) return k;
        return -1;
    }

    static int InsideAt(CityWall wall, CityStreet s, List<Vector2> line, int first, int way, List<CityStreet> majors)
    {
        float walked = 0f;
        for (int k = first; k >= 0 && k < line.Count && walked <= FoldReach; k += way)
        {
            if (k != first) walked += (line[k] - line[k - way]).magnitude;
            if (wall.Inside(line[k]) && majors.Exists(m => m.way.Near(line[k]) && m.way.Nearest(line[k], out _) <= m.way.halfWidth + s.way.halfWidth + CityRoads.JoinWithin)) return k;
        }
        return -1;
    }

    static int OutsideAt(CityWall wall, List<Vector2> line, int first, int way, List<CityStreet> majors, out Vector2 to)
    {
        int found = -1;
        to = Vector2.zero;
        float best = float.MaxValue, walked = 0f;
        for (int k = first; k >= 0 && k < line.Count && walked <= FoldReach; k += way)
        {
            if (k != first) walked += (line[k] - line[k - way]).magnitude;
            if (wall.Inside(line[k]) || wall.Nearest(line[k]) < FoldClear) continue;
            foreach (var m in majors)
            {
                if (!m.way.NearestWithin(line[k], FoldJoin, out float d, out _, out var at) || d >= best || wall.Inside(at) || wall.Nearest(at) < FoldClear) continue;
                if (CityWallLoops.CrossesARun(wall, line[k], at)) continue;
                best = d;
                found = k;
                to = at;
            }
        }
        return found;
    }

    static void CutOut(CityPlan plan, CityStreet s, int lo, int hi)
    {
        var pts = s.way.points;
        var pieces = new List<CityStreet>();
        foreach (var (from, end) in new[] { (0, lo), (hi, pts.Count - 1) })
        {
            if (end - from < 1) continue;
            var way = new Way { kind = s.way.kind, halfWidth = s.way.halfWidth, grade = s.way.grade, steps = s.way.steps, laid = s.way.laid, hinterland = s.way.hinterland };
            way.points.AddRange(pts.GetRange(from, end - from + 1));
            way.Seal();
            pieces.Add(new CityStreet { name = s.name, kind = s.kind, rank = s.rank, way = way, cut = s.cut, island = s.island, borrowed = s.borrowed, level = s.level, main = s.main });
        }
        int i = plan.streets.IndexOf(s);
        plan.streets.RemoveAt(i);
        plan.streets.InsertRange(i, pieces);
        foreach (var p in plan.plots)
            if (p.street == s) p.street = Nearest(pieces, p.at);
        foreach (var p in plan.open)
            if (p.street == s) p.street = Nearest(pieces, p.at);
    }

    static CityStreet Nearest(List<CityStreet> streets, Vector2 p)
    {
        CityStreet near = null;
        float best = float.MaxValue;
        foreach (var s in streets)
        {
            float d = s.way.Nearest(p, out _);
            if (d < best) { best = d; near = s; }
        }
        return near;
    }
}
