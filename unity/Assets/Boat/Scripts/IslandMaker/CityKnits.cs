using System.Collections.Generic;
using UnityEngine;

// The lanes that make a city's streets one network (C35, the kinds in C30): Knit joins every piece that stands apart to the nearest, round what is in the way if it must; Rungs lays a lane between two streets wherever walking round is RungDetour times the way straight across, through a house or two that find another plot.
public static class CityKnits
{
    public const float KnitReach = 160f, KnitApart = 6f, RungEvery = 40f, RungStep = 10f, RungApart = 35f, RungReach = 70f, RungDetour = 1.6f, RungSlack = 12f;
    public const int MostKnits = 24, KnitTries = 24, MostRungs = 160, RungMostHouses = 2, AroundCells = 40000;

    static bool Walkable(CityWork w, Vector2 p, bool cliffs)
    {
        if (w.State(p) == CityWork.Plot) return false;
        float h = w.H(p, out bool lake);
        if (w.afloat) return !lake;
        if (h < -CityPlans.WaterfrontDeep && !lake) return false;
        return cliffs || !w.shape.OnACliff(p);
    }

    static bool Clear(CityWork w, List<Vector2> line, bool cliffs)
    {
        foreach (var p in line)
            if (!Walkable(w, p, cliffs)) return false;
        return true;
    }

    static CityStreet Join(CityWork w, Vector2 from, Vector2 to, bool cliffs)
    {
        var line = CityWork.Line(from, to);
        if (line.Count < 2 || !Clear(w, line, cliffs)) return null;
        var way = WayFinder.Along(w.shape.Height, line, CityLayouts.WayOf(RoadRank.Lane));
        way.halfWidth = w.Rules.laneHalf;
        way.laid = true;
        way.Seal();
        if (w.Blocked(way)) return null;
        var s = new CityStreet { kind = w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, rank = RoadRank.Lane, way = way };
        if (w.afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        w.Add(s);
        return s;
    }

    public static int Knit(CityWork w, bool dropLoose, BuildingType house = null)
    {
        var plan = w.plan;
        int laid = 0;
        var given = new HashSet<CityStreet>();
        for (int round = 0; round < MostKnits; round++)
        {
            var net = new CityNetwork(plan);
            var apart = net.PiecesApart().FindAll(q => !given.Contains(net.StreetsOf(q)[0]));
            if (apart.Count == 0) break;
            bool any = false;
            var near = new List<int>();
            foreach (int q in apart)
            {
                var pairs = net.Closest(q, KnitTries, KnitApart);
                if (pairs.Count > 0 && pairs[0].d <= KnitReach) near.Add(q);
                foreach (bool cliffs in new[] { false, true })
                {
                    foreach (var (d, from, to) in pairs)
                    {
                        if (d > KnitReach) break;
                        var dir = (to - from).sqrMagnitude > 1e-3f ? (to - from).normalized : Vector2.up;
                        if (Through(w, from - dir * 0.5f, to + dir * 0.5f, cliffs, house) == null) continue;
                        laid++;
                        any = true;
                        break;
                    }
                    if (any) break;
                }
                if (any) break;
            }
            if (!any)
                foreach (int q in near)
                {
                    if (Around(w, net, q) != null)
                    {
                        laid++;
                        any = true;
                        break;
                    }
                    given.Add(net.StreetsOf(q)[0]);
                }
            if (any) continue;
            if (!dropLoose) break;
            foreach (int q in apart)
                foreach (var st in net.StreetsOf(q))
                    if (!st.island && !plan.plots.Exists(x => FrontsOnly(plan, x, st)))
                    {
                        plan.streets.Remove(st);
                        plan.dropped += st.Length;
                    }
            break;
        }
        return laid;
    }

    static CityStreet Around(CityWork w, CityNetwork net, int which)
    {
        var from = new List<Vector2>();
        for (int k = 1; k < net.nodes.Count; k++)
            if (net.piece[k] == which) from.Add(net.nodes[k]);
        bool Roomy(Vector2 p)
        {
            if (!Walkable(w, p, false)) return false;
            for (int k = 0; k < 8; k++)
                if (w.State(p + IslandShape.Compass(k * 45f) * (w.Rules.laneHalf + CityPlans.StreetClear + 0.5f)) == CityWork.Plot) return false;
            return w.Inside(p, 1.6f);
        }
        bool Goal(Vector2 p)
        {
            int m = net.Nearest(p);
            return m >= 0 && net.Joined(m) && (net.nodes[m] - p).magnitude <= CityRoads.JoinWithin;
        }
        var path = w.Route(from, Goal, Roomy, AroundCells);
        if (path == null || path.Count < 2) return null;
        var line = new List<Vector2> { path[0] };
        int at = 0;
        while (at < path.Count - 1)
        {
            int next = path.Count - 1;
            while (next > at + 1 && !Clear(w, CityWork.Line(path[at], path[next]), false)) next--;
            var seg = CityWork.Line(path[at], path[next]);
            for (int k = 1; k < seg.Count; k++) line.Add(seg[k]);
            at = next;
        }
        var way = WayFinder.Along(w.shape.Height, line, CityLayouts.WayOf(RoadRank.Lane));
        way.halfWidth = w.Rules.laneHalf;
        way.laid = true;
        way.Seal();
        if (w.afloat)
        {
            for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, CityPlans.Freeboard, way.points[k].z);
            way.steps = 0;
        }
        if (w.Blocked(way)) return null;
        var s = new CityStreet { kind = w.afloat ? CityStreetKind.Walkway : CityStreetKind.Lane, rank = RoadRank.Lane, way = way };
        w.Add(s);
        return s;
    }

    internal static bool FrontsOnly(CityPlan plan, CityPlot p, CityStreet st)
    {
        var front = p.at + p.front * (p.depth * 0.5f);
        if (st.way.Nearest(front, out _) > st.way.halfWidth + CityRoads.FrontWithin) return false;
        foreach (var o in plan.streets)
            if (o != st && o.way.Nearest(front, out _) <= o.way.halfWidth + CityRoads.FrontWithin) return false;
        return true;
    }

    static List<CityPlot> InTheWay(CityPlan plan, List<Vector2> line)
    {
        var found = new List<CityPlot>();
        float pad = plan.Rules.laneHalf + CityPlans.StreetClear + CityPlans.Cell;
        foreach (var p in plan.plots)
        {
            foreach (var q in line)
            {
                var d = q - p.at;
                if (Mathf.Abs(Vector2.Dot(d, p.Side)) <= p.width * 0.5f + pad && Mathf.Abs(Vector2.Dot(d, p.front)) <= p.depth * 0.5f + pad)
                {
                    found.Add(p);
                    break;
                }
            }
        }
        return found;
    }

    static CityStreet Through(CityWork w, Vector2 from, Vector2 to, bool cliffs, BuildingType house)
    {
        var made = Join(w, from, to, cliffs);
        if (made != null || house == null) return made;
        var plan = w.plan;
        var line = CityWork.Line(from, to);
        var away = InTheWay(plan, line);
        if (away.Count == 0 || away.Count > (house.forms != null ? HouseForms.RungMostHouses : RungMostHouses) || house.forms != null && !HouseForms.Spared(plan, away) || away.Exists(x => x.type != house || x == plan.great || x == plan.shipyard || x.byYard || x.row)) return null;
        foreach (var x in away) w.Unplace(x);
        made = Join(w, from, to, cliffs);
        if (made != null)
        {
            int got = 0;
            foreach (int side in new[] { 1, -1 })
                got += w.FrontAlong(made, side, _ => house, w.narrow, w.shallow, away.Count - got);
            var elsewhere = house.forms != null && got + w.spare < away.Count ? HouseForms.Elsewhere(w, made, house, away.Count - got - w.spare) : new List<CityPlot>();
            got += elsewhere.Count;
            if (got + w.spare >= away.Count)
            {
                w.spare += got - away.Count;
                return made;
            }
            foreach (var x in elsewhere) w.Unplace(x);
            foreach (var x in w.plan.plots.FindAll(x => x.type == house && FrontsOnly(w.plan, x, made))) w.Unplace(x);
            w.Take(made);
        }
        foreach (var x in away) w.PutBack(x);
        return null;
    }

    public static int Rungs(CityWork w, bool cliffs, BuildingType house = null, int since = 0, float detour = RungDetour)
    {
        var plan = w.plan;
        var net = new CityNetwork(plan);
        var laid = new List<(Vector2 a, Vector2 b)>();
        int made = 0;
        var fresh = since > 0 ? plan.streets.GetRange(since, plan.streets.Count - since) : null;
        var order = new List<CityStreet>(net.streets.FindAll(x => fresh == null || fresh.Contains(x)));
        order.Sort((a, b) => (CityLines.Mid(a) - plan.market).sqrMagnitude.CompareTo((CityLines.Mid(b) - plan.market).sqrMagnitude));
        foreach (var s in order)
        {
            if (s.kind == CityStreetKind.Bridge || s.rank == RoadRank.Major && s.kind != CityStreetKind.Spine || s.Length < RungEvery) continue;
            for (float t = RungEvery * 0.5f; t < s.Length - RungEvery * 0.25f && made < MostRungs; t += RungStep)
            {
                var p = CityLines.Along(s.way, t, out var dir);
                if (!w.Inside(p, 1.05f)) continue;
                int at = net.Nearest(p);
                foreach (int side in new[] { -1, 1 })
                {
                    var n = CityLines.Perp(dir) * side;
                    var start = p + n * (s.way.halfWidth + CityPlans.StreetClear);
                    Vector2? hit = null;
                    for (float r = CityPlans.Cell; r <= RungReach; r += CityPlans.Cell)
                    {
                        var q = start + n * r;
                        if (!w.Inside(q, 1.05f) || house == null && !Walkable(w, q, cliffs) || house != null && !Walkable(w, q, cliffs) && w.State(q) != CityWork.Plot || w.State(q) == CityWork.Kept) break;
                        if (w.State(q) != CityWork.Road) continue;
                        int m = net.Nearest(q);
                        if (m < 0 || net.streetOf[m] == s || (net.nodes[m] - q).magnitude > w.Rules.majorHalf + 2f) continue;
                        hit = q;
                        break;
                    }
                    if (!hit.HasValue) continue;
                    var h = hit.Value;
                    if (laid.Exists(r => (p - r.a).magnitude < RungApart && (h - r.b).magnitude < RungApart || (p - r.b).magnitude < RungApart && (h - r.a).magnitude < RungApart)) continue;
                    float straight = (hit.Value - p).magnitude;
                    int to = net.Nearest(hit.Value);
                    if (net.Walk(at, to, straight * detour + RungSlack) <= straight * detour + RungSlack) continue;
                    var made2 = Through(w, start - n * 1f, hit.Value + n * 1f, cliffs, house);
                    if (made2 == null) continue;
                    laid.Add((p, hit.Value));
                    made++;
                }
            }
        }
        return made;
    }
}
