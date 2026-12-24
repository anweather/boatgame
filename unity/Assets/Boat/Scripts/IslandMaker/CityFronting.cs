using System.Collections.Generic;
using UnityEngine;

// Every building's front on a street (C30): what counts as fronting, the footpath laid to a street from a building with none, and a building that cannot have one moved to the nearest street that has room.
public static class CityFronting
{
    public const float FrontingMost = 20f, EndOnLeast = 30f, MoveMost = 120f, MoveStep = 6f;

    internal static int Fronting(CityWork w, int tries = 1)
    {
        var blocked = w.blocked;
        w.blocked = null;
        int lanes = Footpaths(w, tries);
        w.blocked = blocked;
        return lanes;
    }

    static int Footpaths(CityWork w, int tries)
    {
        var plan = w.plan;
        int lanes = 0;
        var drop = new List<CityPlot>();
        foreach (var p in plan.plots)
        {
            var front = p.at + p.front * (p.depth * 0.5f);
            if (p.type.floating || Fronts(plan, p)) continue;
            var targets = tries > 1 ? NearestOfEachStreet(plan, front, tries) : new List<Vector2> { w.NearestStreet(front) };
            foreach (var to in targets)
            {
                var line = CityWork.Line(front + p.front * (tries > 1 ? w.Rules.laneHalf + CityPlans.Cell + 0.5f : 0.5f), to);
                bool clear = line.Count >= 2;
                foreach (var q in line)
                    if ((q - front).magnitude > 3f && (w.State(q) == CityWork.Plot || !w.Land(q))) clear = false;
                if (tries > 1 && clear)
                    for (int k = 1; k < line.Count && clear; k++)
                        for (float f = 0f; f <= 1f && clear; f += CityPlans.Cell / Mathf.Max((line[k] - line[k - 1]).magnitude, CityPlans.Cell))
                        {
                            var q = Vector2.Lerp(line[k - 1], line[k], f);
                            if ((q - to).magnitude > w.Rules.laneHalf + CityPlans.Cell && plan.streets.Exists(o => o.kind != CityStreetKind.Bridge && o.way.Nearest(q, out _) <= o.way.halfWidth + w.Rules.laneHalf)) clear = false;
                        }
                if (clear && w.Lay(line, CityStreetKind.Lane, RoadRank.Lane, null) != null) lanes++;
                if (Fronts(plan, p)) break;
            }
            if (!Fronts(plan, p) && tries == 1) drop.Add(p);
        }
        foreach (var p in drop) plan.plots.Remove(p);
        if (plan.great != null && !plan.plots.Contains(plan.great)) plan.great = null;
        if (plan.shipyard != null && !plan.plots.Contains(plan.shipyard)) plan.shipyard = null;
        return lanes;
    }

    internal static void MovedToAStreet(CityWork w) => Moved(w, p => !Fronts(w.plan, p), "a street, its own taken by a join");

    internal static void Moved(CityWork w, System.Func<CityPlot, bool> off, string to, bool orLeft = false)
    {
        var plan = w.plan;
        foreach (var p in plan.plots.ToArray())
        {
            if (p.type.floating || p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse || p == plan.great || p == plan.shipyard || !off(p)) continue;
            int at = plan.plots.IndexOf(p);
            w.Unplace(p);
            bool walled = plan.wall != null && plan.wall.Stands;
            bool inside = !walled || plan.wall.Inside(p.at) || CityWallOutside.Crowds(plan.wall, p);
            bool Fit(CityPlot q, bool within) => Fronts(plan, q) && !off(q) && !CityYard.OverWater(w.shape, plan, q) && (!walled || !CityWallOutside.Crowds(plan.wall, q) && plan.wall.Inside(q.at) == within);
            var put = NearAStreet(w, p, q => Fit(q, inside && !(walled && plan.wall.outside.Contains(p))));
            if (put == null && walled)
            {
                put = NearAStreet(w, p, q => Fit(q, false));
                if (put != null) plan.wall.outside.Add(put);
            }
            if (put == null && orLeft)
            {
                plan.absent.Add($"{p.type.name}: no ground in the city fits it off the wall's line");
                continue;
            }
            if (put == null)
            {
                w.MarkPlot(p);
                plan.plots.Insert(at, p);
                continue;
            }
            put.zone = p.zone;
            put.standing = p.standing;
            put.quarter = p.quarter;
            put.name = p.name;
            put.sign = p.sign;
            plan.gave.Add($"a {p.type.name} moved to {to}");
        }
    }

    static CityPlot NearAStreet(CityWork w, CityPlot was, System.Func<CityPlot, bool> ok)
    {
        var near = w.PlaceNear(was.type, was.at, null, MoveMost, ok);
        if (near != null) return near;
        int rings = Mathf.CeilToInt(MoveMost / MoveStep);
        for (int r = 0; r <= rings; r++)
        {
            int around = r == 0 ? 1 : Mathf.Max(6, r * 6);
            for (int k = 0; k < around; k++)
            {
                float a = (k + 0.5f * (r % 2)) * Mathf.PI * 2f / around;
                var at = was.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (r * MoveStep);
                var back = was.at - at;
                foreach (var toward in new[] { w.NearestStreet(at) - at, back, new Vector2(-back.y, back.x) })
                {
                    if (toward.sqrMagnitude < 1e-3f) continue;
                    var p = new CityPlot { type = was.type, at = at, front = toward.normalized, width = was.type.width + CityPlans.NearPad, depth = was.type.depth + CityPlans.NearPad };
                    if ((p.at - w.plan.market).magnitude > CityLayouts.MarketWalk || !w.Fits(p) || !ok(p)) continue;
                    w.MarkPlot(p);
                    w.plan.plots.Add(p);
                    return p;
                }
            }
        }
        return null;
    }

    static List<Vector2> NearestOfEachStreet(CityPlan plan, Vector2 at, int most)
    {
        var found = new List<(float d, Vector2 p)>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2 || s.Length < CityPlans.LeastStreet) continue;
            var pts = s.way.points;
            var best = Vector2.zero;
            float near = float.MaxValue;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var ab = new Vector2(pts[k].x, pts[k].z) - a;
                float t = Vector2.Dot(at - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f);
                if (t <= 0f || t >= 1f) continue;
                var q = a + ab * t;
                float d = (q - at).sqrMagnitude;
                if (d < near)
                {
                    near = d;
                    best = q;
                }
            }
            if (near <= FrontingMost * FrontingMost)
            {
                var edge = best + (at - best).normalized * (s.way.halfWidth + CityPlans.Cell);
                found.Add((near, (at - best).sqrMagnitude > s.way.halfWidth * s.way.halfWidth ? edge : best));
            }
            foreach (bool last in new[] { false, true })
            {
                var e = pts[last ? pts.Count - 1 : 0];
                var o = pts[last ? pts.Count - 2 : 1];
                var end = new Vector2(e.x, e.z);
                var outward = (end - new Vector2(o.x, o.z)).normalized;
                float d = (end - at).sqrMagnitude;
                if (d <= FrontingMost * FrontingMost && Vector2.Angle(outward, at - end) <= EndOnLeast) found.Add((d, end + outward * CityPlans.Cell));
            }
        }
        found.Sort((a, b) => a.d.CompareTo(b.d));
        return found.GetRange(0, Mathf.Min(most, found.Count)).ConvertAll(f => f.p);
    }

    public static List<CityStreet> UnnamedFronted(CityPlan plan)
    {
        var found = new List<CityStreet>();
        foreach (var p in plan.plots)
        {
            if (p.type.zone != CityZone.Dwelling) continue;
            var door = CityNetwork.Door(p);
            foreach (var s in plan.streets)
                if (s.name == null && s.kind != CityStreetKind.Bridge && !found.Contains(s) && s.way.Nearest(door, out _) <= s.way.halfWidth + CityRoads.FrontWithin) found.Add(s);
        }
        return found;
    }

    public static bool Fronts(CityPlan plan, CityPlot p) => FrontsRank(plan, p, RoadRank.Lane);

    public static bool FrontsRank(CityPlan plan, CityPlot p, RoadRank most)
    {
        var front = p.at + p.front * (p.depth * 0.5f);
        foreach (var s in plan.streets)
            if (s.rank <= most && s.way.Nearest(front, out _) <= s.way.halfWidth + CityRoads.FrontWithin) return true;
        return CitySquares.Fronts(plan, front, most);
    }
}
