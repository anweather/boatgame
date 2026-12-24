using System.Collections.Generic;
using UnityEngine;

// The roads a city's wall asks for (C52, C70): a street through a gate on no main road led outside to a main road's gate instead, and the land gate's own lane where no road leaves the town on its land side.
public static class CityWallRoads
{
    public const int GateEvery = 3;
    public const float GateLeg = 4f;
    public const float FoldGates = 160f, FoldReach = 80f, FoldJoin = 40f, FoldClear = 4f;
    public const float GateFromEnd = 20f, GateInReach = 40f, GateOut = 30f, GatePathReach = 150f, GateTurnCost = 200f, GateSteepCost = 500f;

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
        var pts = s.way.points;
        var line = pts.ConvertAll(q => new Vector2(q.x, q.z));
        int cross = -1;
        for (int k = 1; k < line.Count && cross < 0; k++)
            foreach (var run in wall.runs)
                foreach (var (p, q) in run.Segments())
                    if (cross < 0 && CityLines.Cross(line[k - 1], line[k], p, q, out var x) && (x - g.at).magnitude <= g.width + CityWalls.Step) cross = k;
        if (cross < 0) return false;
        int inward = wall.Inside(line[cross - 1]) ? -1 : 1;
        int first = inward < 0 ? cross - 1 : cross;
        int inAt = -1;
        float walked = 0f;
        for (int k = first; k >= 0 && k < line.Count && walked <= FoldReach && inAt < 0; k += inward)
        {
            if (k != first) walked += (line[k] - line[k - inward]).magnitude;
            if (!wall.Inside(line[k])) continue;
            foreach (var m in majors)
                if (m.way.Near(line[k]) && m.way.Nearest(line[k], out _) <= m.way.halfWidth + s.way.halfWidth + CityRoads.JoinWithin) { inAt = k; break; }
        }
        if (inAt < 0) return false;
        int outAt = -1;
        var to = Vector2.zero;
        float best = float.MaxValue;
        walked = 0f;
        int start = inward < 0 ? cross : cross - 1;
        for (int k = start; k >= 0 && k < line.Count && walked <= FoldReach; k -= inward)
        {
            if (k != start) walked += (line[k] - line[k + inward]).magnitude;
            if (wall.Inside(line[k]) || wall.Nearest(line[k]) < FoldClear) continue;
            foreach (var m in majors)
            {
                if (!m.way.NearestWithin(line[k], FoldJoin, out float d, out _, out var at) || d >= best || wall.Inside(at) || wall.Nearest(at) < FoldClear) continue;
                bool over = false;
                foreach (var run in wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (CityLines.Cross(line[k], at, p, q, out _)) over = true;
                if (over) continue;
                best = d;
                outAt = k;
                to = at;
            }
        }
        if (outAt < 0) return false;
        int lo = Mathf.Min(inAt, outAt), hi = Mathf.Max(inAt, outAt);
        if ((to - line[outAt]).magnitude > s.way.halfWidth + CityRoads.JoinWithin && lane(CityWork.Line(line[outAt], to)) == null) return false;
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
        return true;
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

    public static bool LandGate(IslandShape shape, CityPlan plan, CityWall wall, float sea, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (lane == null) return false;
        var inner = new List<(Vector2 at, CityStreet street)>();
        var lines = new Dictionary<CityStreet, List<Vector2>>();
        var paths = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var p in CityWalls.Along(s.way, CityWalls.Step))
                if (s.island) paths.Add(p);
                else if (wall.Inside(p)) inner.Add((p, s));
        }
        float room = plan.Rules.laneHalf + CityWalls.StreetPad;
        bool Walkable(Vector2 a, Vector2 b, CityWallRun self, int at)
        {
            float len = (b - a).magnitude;
            for (float t = 0f; t <= len; t += 1f)
            {
                var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
                if (CityWallWater.Wet(shape, p, sea) || shape.GroundAt(p) is IslandGround.River or IslandGround.Cliff || CityWallWater.NearTheWaterfront(plan, p)) return false;
                foreach (var q in plan.plots)
                    if ((q.at - p).sqrMagnitude < 900f && CityWallOutside.FromPlot(q, p) < room) return false;
                foreach (var q in plan.open)
                    if ((q.at - p).sqrMagnitude < 900f && CityWallOutside.FromPlot(q, p) < room) return false;
            }
            foreach (var run in wall.runs)
            {
                int k = 0;
                foreach (var (p, q) in run.Segments())
                {
                    if (!(run == self && Mathf.Abs(k - at) <= 2) && CityLines.Cross(a, b, p, q, out _)) return false;
                    k++;
                }
            }
            return true;
        }
        var choices = new List<(float cost, List<Vector2> line)>();
        foreach (var run in wall.runs)
        {
            int n = run.line.Count, edge = Mathf.RoundToInt(GateFromEnd / CityWalls.Step);
            int first = run.closed ? 0 : run.shoreStart + edge, last = run.closed ? n - 1 : n - 1 - run.shoreEnd - edge;
            for (int i = first; i <= last; i += GateEvery)
            {
                var p = run.line[i];
                var d = run.line[Mathf.Min(n - 1, i + 1)] - run.line[Mathf.Max(0, i - 1)];
                if (d.sqrMagnitude < 1e-6f) continue;
                d = d.normalized;
                var outward = new Vector2(d.y, -d.x);
                if (wall.Inside(p + outward * (wall.style.Outer + 2f))) outward = -outward;
                var inside = p - outward * (wall.style.Inner + room + 1f);
                var outside = p + outward * (wall.style.Outer + room + 1f);
                if (wall.Inside(outside) || !wall.Inside(inside)) continue;
                Vector2 from = default, leg = default;
                float fromLen = GateInReach;
                foreach (var (q, street) in inner)
                {
                    float l = (q - inside).magnitude;
                    if (l >= fromLen) continue;
                    if (!lines.TryGetValue(street, out var streetLine)) lines[street] = streetLine = CityStreetSurface.Line(street);
                    var (onTheStreet, square) = SquareOff(streetLine, street.way.halfWidth, q, inside);
                    if (Walkable(onTheStreet, square, run, i) && Walkable(square, inside, run, i))
                    {
                        fromLen = l;
                        from = onTheStreet;
                        leg = square;
                    }
                }
                if (fromLen >= GateInReach) continue;
                var to = outside + outward * GateOut;
                float toLen = GateOut;
                bool joins = false;
                foreach (var q in paths)
                {
                    float l = (q - outside).magnitude;
                    if (l < GatePathReach && !wall.Inside(q) && Vector2.Dot(q - outside, outward) > 0f && (!joins || l < toLen) && Walkable(outside, q, run, i))
                    {
                        to = q;
                        toLen = l;
                        joins = true;
                    }
                }
                if (!joins && !Walkable(outside, to, run, i)) continue;
                if (!Walkable(inside, outside, run, i)) continue;
                float toward = p.sqrMagnitude > 1e-6f ? Vector2.Dot(outward, -p.normalized) : 0f;
                float steep = 0f;
                var line = new List<Vector2> { from, leg, inside, outside, to };
                for (int k = 1; k < line.Count; k++)
                {
                    float len = (line[k] - line[k - 1]).magnitude;
                    for (float t = 0f; t + 1f <= len; t += 2f)
                    {
                        var a = Vector2.Lerp(line[k - 1], line[k], t / len);
                        var b = Vector2.Lerp(line[k - 1], line[k], Mathf.Min(len, t + 2f) / len);
                        steep = Mathf.Max(steep, Mathf.Abs(shape.Height(b) - shape.Height(a)) / Mathf.Max(0.1f, (b - a).magnitude));
                    }
                }
                float cost = fromLen + toLen + GateTurnCost * (1f - toward) + GateSteepCost * steep;
                choices.Add((cost, line));
            }
        }
        choices.Sort((x, y) => x.cost.CompareTo(y.cost));
        foreach (var (cost, line) in choices)
        {
            var s = lane(line);
            if (s == null) continue;
            wall.landGate = s;
            return true;
        }
        return false;
    }

    static (Vector2 edge, Vector2 square) SquareOff(List<Vector2> line, float half, Vector2 on, Vector2 toward)
    {
        CityStreetSurface.Nearest(line, on, out int seg, out var foot);
        var along = line.Count > 1 ? (line[seg + 1] - line[seg]).normalized : Vector2.right;
        var normal = new Vector2(-along.y, along.x);
        if (Vector2.Dot(toward - foot, normal) < 0f) normal = -normal;
        var edge = foot + normal * half;
        return (edge, edge + normal * GateLeg);
    }
}
