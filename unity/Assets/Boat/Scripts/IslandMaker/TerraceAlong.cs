using System.Collections.Generic;
using UnityEngine;

// A street cut back at its terrace's edge with no stair, carried along the terrace to the nearest place a stair fits (C100, the user: "Yes, search the edge"): from its cut end the terrace's edge is followed a Step at a time either way to AlongMost, the street's line kept its half width and Clear in from it at the terrace's height (moving no more than its grade a metre, the ground under it no more than OnTheTerrace lower or CutMost higher), never within Clear of a building, a place, the wall or another street; where the ground out from the edge falls to a foot (the first ground at least Drop under the top that lies flatter than StreetBeds.StairSteepest, no higher than the cut stair's foot and Drop) and a stair fits there by TerraceStairFit, the street is carried to that edge and ends with the stair. Plain sums on the plan and a ground.
public static class TerraceAlong
{
    public const float Step = 2f, AlongMost = 60f, EdgeLook = 8f, EdgeSearch = 0.25f, OnTheTerrace = 1f, Drop = 1.5f, FootLook = 40f, FootStep = 0.5f, Clear = 0.5f, SampleEvery = 0.5f, CutMost = 2f;

    public sealed class Carried
    {
        public CityStair stair;
        public readonly List<Vector3> line = new();
        public float along;
    }

    public static Carried Search(CityPlan plan, CityStair t, System.Func<Vector2, float> ground, out string why, List<Vector2> reached = null)
    {
        Carried best = null;
        why = null;
        foreach (int side in new[] { 1, -1 })
        {
            var c = Along(plan, t, ground, side, best?.along ?? AlongMost, out string stopped, reached);
            if (c != null) best = c;
            else why = why == null ? stopped : $"{why}; {stopped}";
        }
        if (best != null) why = null;
        return best;
    }

    static Carried Along(CityPlan plan, CityStair t, System.Func<Vector2, float> ground, int side, float most, out string why, List<Vector2> reached)
    {
        var s = t.street;
        float half = s.way.halfWidth, inset = half + Clear, grade = s.way.grade;
        var o = TerraceStairFit.Out(t);
        var a = new Vector2(o.y, -o.x) * side;
        var edge = new Vector2(t.top.x, t.top.z);
        float y = t.top.y;
        var line = new List<Vector3>();
        var last = edge;
        string where = side > 0 ? "right" : "left";
        for (float along = Step; along <= most + 1e-3f; along += Step)
        {
            if (!Edge(ground, edge + a * Step, o, y, out var next))
            {
                why = $"{where}: the terrace's edge ends {along:0} m along";
                return null;
            }
            var go = next - edge;
            if (go.sqrMagnitude < 1e-4f)
            {
                why = $"{where}: the terrace's edge turns back {along:0} m along";
                return null;
            }
            a = go.normalized;
            var turned = new Vector2(a.y, -a.x);
            o = Vector2.Dot(turned, o) >= 0f ? turned : -turned;
            edge = next;
            reached?.Add(edge);
            var c = edge - o * inset;
            float h = ground(c), to = Mathf.Clamp(h, y - grade * Step, y + grade * Step);
            if (h < to - OnTheTerrace || h > to + CutMost)
            {
                why = $"{where}: the terrace {(h < to ? "falls" : "rises")} {h - y:0.0} m in a step {along:0} m along";
                return null;
            }
            string blocked = Blocked(plan, s, last, c, half);
            if (blocked != null)
            {
                why = $"{where}: {blocked} {along:0} m along";
                return null;
            }
            y = to;
            line.Add(new Vector3(c.x, y, c.y));
            last = c;
            if (!Foot(ground, edge, o, y, out var foot) || foot.y > t.foot.y + Drop) continue;
            var top = new Vector3(edge.x, y, edge.y);
            if (Blocked(plan, s, last, edge, half) != null) continue;
            var stair = new CityStair { street = s, top = top, foot = foot };
            if (!TerraceStairFit.Fits(plan, stair, ground)) continue;
            var carried = new Carried { stair = stair, along = along };
            carried.line.AddRange(line);
            carried.line.Add(top);
            why = null;
            return carried;
        }
        why = $"{where}: no stair fits within {most:0} m";
        return null;
    }

    public static bool Edge(System.Func<Vector2, float> ground, Vector2 q, Vector2 o, float y, out Vector2 edge)
    {
        edge = q;
        float bestU = float.NaN;
        for (float u = -EdgeLook; u <= EdgeLook; u += EdgeSearch)
        {
            var p = q + o * u;
            if (ground(p) < y - OnTheTerrace || ground(p + o * Step) >= y - Drop) continue;
            if (float.IsNaN(bestU) || Mathf.Abs(u) < Mathf.Abs(bestU)) bestU = u;
        }
        if (float.IsNaN(bestU)) return false;
        edge = q + o * bestU;
        return true;
    }

    public static bool Foot(System.Func<Vector2, float> ground, Vector2 edge, Vector2 o, float y, out Vector3 foot)
    {
        foot = default;
        for (float u = FootStep; u <= FootLook; u += FootStep)
        {
            var p = edge + o * u;
            float g = ground(p);
            if (g <= 0f) return false;
            if (g > y - Drop) continue;
            if (Mathf.Abs(ground(p + o * 1f) - g) > StreetBedLaying.StairSteepest) continue;
            foot = new Vector3(p.x, g, p.y);
            return true;
        }
        return false;
    }

    static string Blocked(CityPlan plan, CityStreet own, Vector2 from, Vector2 to, float half)
    {
        float run = (to - from).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(run / SampleEvery));
        for (int i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(from, to, i / (float)n);
            string why = BlockedAt(plan, own, p, half);
            if (why != null) return why;
        }
        return null;
    }

    static string BlockedAt(CityPlan plan, CityStreet own, Vector2 p, float half)
    {
        float r = half + Clear;
        foreach (var b in plan.plots)
        {
            if (b.type.floating) continue;
            var f = b.front.sqrMagnitude > 1e-6f ? b.front.normalized : Vector2.up;
            var d = p - b.Building;
            if (Mathf.Abs(Vector2.Dot(d, f)) <= b.BuildingDepth * 0.5f + r && Mathf.Abs(d.x * f.y - d.y * f.x) <= b.BuildingWidth * 0.5f + r) return $"a {b.type.name}";
        }
        foreach (var a in plan.areas)
        {
            if (!CityPlaces.IsPlace(a)) continue;
            if (a.width > 0f && a.depth > 0f)
            {
                var f = a.front.sqrMagnitude > 1e-6f ? a.front.normalized : Vector2.up;
                var d = p - a.at;
                if (Mathf.Abs(Vector2.Dot(d, f)) <= a.depth * 0.5f + r && Mathf.Abs(d.x * f.y - d.y * f.x) <= a.width * 0.5f + r) return "a place";
            }
            else if ((p - a.at).magnitude <= a.radius + r) return "a place";
        }
        foreach (var s in plan.streets)
        {
            if (s == own || s.way.points.Count < 2) continue;
            if (s.way.Nearest(p, out _) < s.way.halfWidth + r) return $"{s.name ?? "a street"}";
        }
        if (plan.wall != null)
        {
            float wall = plan.wall.style != null ? plan.wall.style.Outer : 0f;
            foreach (var run in plan.wall.runs)
                foreach (var (a, b) in run.Segments())
                {
                    var ab = b - a;
                    float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                    if ((a + ab * k - p).magnitude < wall + r) return "the wall";
                }
        }
        return null;
    }
}
