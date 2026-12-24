using System.Collections.Generic;
using UnityEngine;

// The gates in a city's wall (C52): one where a street crosses it, two close by made one, each with its piers; and what a gate opens on.
public static class CityWallGates
{
    public const float GateApart = 4f;
    public const float LeadsOutLeast = 20f;

    public static bool GatesAtTheWall(CityPlan plan) => plan.wall != null && plan.wall.Stands && plan.wall.gates.Count > 0;

    public static List<CityGate> GatesOffTheMainRoads(CityPlan plan) => plan.wall == null || !plan.wall.Stands ? new List<CityGate>() : plan.wall.gates.FindAll(g => !g.streets.Exists(s => s.rank == RoadRank.Major));

    public static List<(CityStreet street, Vector2 at)> MainRoadsUngated(CityPlan plan)
    {
        var ungated = new List<(CityStreet, Vector2)>();
        if (plan.wall == null || !plan.wall.Stands) return ungated;
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                foreach (var run in plan.wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (CityLines.Cross(a, b, p, q, out var x) && !plan.wall.gates.Exists(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f)) ungated.Add((s, x));
            }
        }
        return ungated;
    }

    public static bool LeadsOut(CityWall wall, CityGate g)
    {
        foreach (var s in g.streets)
            foreach (var p in CityWalls.Along(s.way, 2f))
                if (!wall.Inside(p) && wall.Nearest(p) >= LeadsOutLeast) return true;
        return false;
    }

    public static bool OnTheLandSide(CityWall wall, Vector2 p)
    {
        float best = float.MaxValue;
        bool land = false;
        foreach (var run in wall.runs)
        {
            int k = 0;
            foreach (var (a, b) in run.Segments())
            {
                float d = CityLines.Segment(p, a, b);
                if (d < best)
                {
                    best = d;
                    land = !run.ToTheShore(k);
                }
                k++;
            }
        }
        return land;
    }

    internal static Vector2[] GatePiers(CityWall wall, CityGate g) => new[] { g.at + g.along * (g.width * 0.5f + wall.style.pierWide * 0.5f), g.at - g.along * (g.width * 0.5f + wall.style.pierWide * 0.5f) };

    public static void Regate(IslandShape shape, CityPlan plan, CityWall wall)
    {
        foreach (var g in wall.gates)
            foreach (var p in GatePiers(wall, g)) wall.piers.Remove(p);
        wall.gates.Clear();
        Gates(shape, plan, wall);
        foreach (var g in wall.gates) wall.piers.AddRange(GatePiers(wall, g));
    }

    internal static void Gates(IslandShape shape, CityPlan plan, CityWall wall)
    {
        var crossings = new List<(Vector2 at, Vector2 along, CityStreet street, float half)>();
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                foreach (var run in wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (CityLines.Cross(a, b, p, q, out var x))
                        {
                            var along = (q - p).normalized;
                            var dir = (b - a).normalized;
                            float sin = Mathf.Max(0.3f, Mathf.Abs(along.x * dir.y - along.y * dir.x));
                            crossings.Add((x, along, s, s.way.halfWidth / sin));
                        }
            }
        }
        crossings.Sort((x, y) => y.street.way.halfWidth.CompareTo(x.street.way.halfWidth));
        foreach (var x in crossings) Open(plan, wall, x.at, x.along, x.street, x.half);
        foreach (var g in wall.gates)
        {
            g.at = OnTheLine(wall, g.at);
            g.foot = shape.Height(g.at);
        }
    }

    static void Open(CityPlan plan, CityWall wall, Vector2 at, Vector2 along, CityStreet street, float half)
    {
        var into = wall.gates.FindLast(g => Mathf.Abs(Vector2.Dot(at - g.at, g.along)) <= g.width * 0.5f + half + wall.style.pierWide * 2f + GateApart && Mathf.Abs(Vector2.Dot(at - g.at, g.outward)) < 6f);
        if (into == null)
        {
            var outward = new Vector2(along.y, -along.x);
            if (Vector2.Dot(outward, at - plan.market) < 0f) outward = -outward;
            into = new CityGate { at = at, along = along, outward = outward, width = half * 2f, street = street };
            into.streets.Add(street);
            wall.gates.Add(into);
            return;
        }
        float lo = Mathf.Min(-into.width * 0.5f, Vector2.Dot(at - into.at, into.along) - half);
        float hi = Mathf.Max(into.width * 0.5f, Vector2.Dot(at - into.at, into.along) + half);
        into.at += into.along * ((lo + hi) * 0.5f);
        into.width = hi - lo;
        if (!into.streets.Contains(street)) into.streets.Add(street);
    }

    static Vector2 OnTheLine(CityWall wall, Vector2 p)
    {
        float best = float.MaxValue;
        var on = p;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                var ab = b - a;
                float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                var q = a + ab * t;
                float d = (q - p).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    on = q;
                }
            }
        return on;
    }
}
