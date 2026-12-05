using System.Collections.Generic;
using UnityEngine;

// A square's streets from another terrace (C119, the user, 2026-12-05: "a street from another terrace stops at its own terrace's edge and runs along it to where a stair fits; a square is levelled whole only where every such street has its stair, otherwise it stays stepped"): a street ending on a square's edge whose own height, OwnBack along it from the edge, stands more than StreetBeds.MeetMost (the most the beds bring a street to a square's top) over the square's top is cut back to where it leaves its own terrace (OnItsOwn under that height), and a terrace stair runs from there down to the square's edge; where the stair does not fit the ground (TerraceStairFit), the street is carried along its terrace's edge to where one does (TerraceAlong); never where another street ends on the piece it would cut away (Met: an end off the square and off the street kept on it, within StreetBeds.MeetWithin of its side, which the cut would leave short of any street). A street from a lower terrace has no such stair, as a terrace stair is laid down from its street. Only where every such street of a square has its stair is the square levelled whole and its stairs kept; else every one of its streets is put back as it was and the square is stepped.
public static class SquareStairs
{
    public const float OwnBack = 20f, OnItsOwn = 0.5f, EdgeSlack = 0.5f, SignOn = 0.01f;

    public sealed class Said
    {
        public int squares, whole, streets, stairs, carried, fromBelow, unfit;
        public readonly List<CityStreet> held = new();
        public readonly Dictionary<CityStreet, Vector2> served = new();
        public readonly List<Vector2> refused = new();
    }

    public static bool Lay(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets, Said said = null)
    {
        if (said != null && said.refused.Contains(a.at))
        {
            said.squares++;
            return false;
        }
        var made = new List<(CityStreet s, List<Vector3> was, CityStair t, Vector3 end)>();
        bool all = true;
        int fromBelow = 0, unfit = 0, carried = 0, others = 0;
        foreach (var s in streets)
        {
            var pts = s.way.points;
            if (s.island || pts.Count < 2 || plan.stairs.Exists(t => t.street == s) || made.Exists(m => m.s == s)) continue;
            bool atEnd = OnEdge(a, pts[pts.Count - 1]), atStart = OnEdge(a, pts[0]);
            if (atEnd == atStart) continue;
            var line = new List<Vector3>(pts);
            if (atStart) line.Reverse();
            float own = Back(line, OwnBack);
            if (Mathf.Abs(own - a.top) <= StreetBeds.MeetMost) continue;
            others++;
            if (own < a.top || atStart && plan.waterfront.Exists(e => e.street == s))
            {
                fromBelow++;
                all = false;
                continue;
            }
            int cut = line.Count - 1;
            while (cut > 0 && line[cut].y < own - OnItsOwn) cut--;
            var top = line[cut];
            var head = new Vector2(top.x, top.z);
            if (cut < 1 || (head - a.at).magnitude < a.radius - EdgeSlack)
            {
                unfit++;
                all = false;
                continue;
            }
            if (Met(a, streets, s, line, cut))
            {
                unfit++;
                all = false;
                continue;
            }
            var edge = a.at + (head - a.at).normalized * a.radius;
            var stair = new CityStair { street = s, top = top, foot = new Vector3(edge.x, a.top, edge.y) };
            var was = new List<Vector3>(pts);
            pts.Clear();
            pts.AddRange(line.GetRange(0, cut + 1));
            s.way.Seal();
            if (!TerraceStairFit.Fits(plan, stair, shape.Height))
            {
                var c = TerraceAlong.Search(plan, stair, shape.Height, out _);
                if (c == null)
                {
                    Put(s, was);
                    unfit++;
                    all = false;
                    continue;
                }
                pts.AddRange(c.line);
                s.way.Seal();
                c.stair.carriedFrom = top;
                stair = c.stair;
                carried++;
            }
            made.Add((s, was, stair, line[line.Count - 1]));
        }
        if (said != null)
        {
            said.squares++;
            said.streets += others;
            said.fromBelow += fromBelow;
            said.unfit += unfit;
        }
        if (!all)
        {
            foreach (var (s, was, _, _) in made) Put(s, was);
            return false;
        }
        foreach (var m in made)
        {
            plan.stairs.Add(m.t);
            foreach (var g in plan.signs)
                if (g.words == m.s.name && (g.at - new Vector2(m.end.x, m.end.z)).magnitude < SignOn) shape.beds.MoveSign(g, new Vector2(m.t.top.x, m.t.top.z));
        }
        if (said != null)
        {
            foreach (var m in made)
            {
                said.held.Add(m.s);
                said.served[m.s] = a.at;
            }
            said.whole++;
            said.stairs += made.Count;
            said.carried += carried;
        }
        return true;
    }

    public static bool Lost(CityPlan plan)
    {
        var said = plan.squareStairs;
        if (said == null) return false;
        bool lost = false;
        foreach (var t in plan.cutBack)
            if (said.served.TryGetValue(t.street, out var at) && !said.refused.Contains(at))
            {
                said.refused.Add(at);
                lost = true;
            }
        return lost;
    }

    public static bool Holds(CityPlan plan, CityStreet s) => plan.squareStairs != null && plan.squareStairs.held.Contains(s);

    public static bool OnEdge(CityArea a, Vector3 p) => Mathf.Abs((new Vector2(p.x, p.z) - a.at).magnitude - a.radius) <= StreetBeds.MeetWithin;

    static bool Met(CityArea a, List<CityStreet> streets, CityStreet s, List<Vector3> line, int cut)
    {
        foreach (var o in streets)
        {
            if (o == s) continue;
            foreach (var e in new[] { o.way.points[0], o.way.points[o.way.points.Count - 1] })
                if (!OnEdge(a, e) && (new Vector2(e.x, e.z) - a.at).magnitude > a.radius && Along(line, 0, cut, e) > o.way.halfWidth + s.way.halfWidth)
                for (int k = cut; k + 1 < line.Count; k++)
                    if (Along(line, k, k + 1, e) <= o.way.halfWidth + s.way.halfWidth + StreetBeds.MeetWithin) return true;
        }
        return false;
    }

    static float Along(List<Vector3> line, int from, int to, Vector3 e)
    {
        float best = new Vector2(e.x - line[from].x, e.z - line[from].z).magnitude;
        for (int k = from; k < to; k++) best = Mathf.Min(best, Segment(new Vector2(e.x, e.z), new Vector2(line[k].x, line[k].z), new Vector2(line[k + 1].x, line[k + 1].z)));
        return best;
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (a + ab * t - p).magnitude;
    }

    public static float Back(List<Vector3> line, float back)
    {
        float walked = 0f;
        for (int k = line.Count - 1; k >= 1; k--)
        {
            walked += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
            if (walked >= back) return line[k - 1].y;
        }
        return line[0].y;
    }

    static void Put(CityStreet s, List<Vector3> was)
    {
        s.way.points.Clear();
        s.way.points.AddRange(was);
        s.way.Seal();
    }
}
