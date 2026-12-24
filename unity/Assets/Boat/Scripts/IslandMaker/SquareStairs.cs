using System.Collections.Generic;
using UnityEngine;

// A square's streets from another terrace (C119, the user, 2026-12-05: "a street from another terrace stops at its own terrace's edge and runs along it to where a stair fits; a square is levelled whole only where every such street has its stair, otherwise it stays stepped"; and round 4: "a square gets its own stair from its edge down to a lower street's end; a lane ending on ground the cut removes is cut back to the stair's head"): a street ending on a square's edge whose own height, OwnBack along it from the edge, stands more than StreetBeds.MeetMost over the square's top is cut back to where it leaves its own terrace (OnItsOwn under that height), and a terrace stair runs from there down to the square's edge; one whose own height stands that much under the top is cut back to where it leaves its own terrace upward, and the square's own stair (CityStair.square) runs from its edge down to the street's new end; the cut is tried a point further back at a time up to OwnBack until the stair fits the ground (TerraceStairFit), and a stair down to the square that still does not is carried along its terrace's edge to where one does (TerraceAlong); a lane ending on the piece the cut takes away (an end off the square within StreetBeds.MeetWithin of it) is cut back to the stair's head (ToTheHead), and where another street but a lane ends there the cut is not made. Only where every such street of a square has its stair is the square levelled whole and its stairs kept; else every one of its streets and lanes is put back as it was and the square is stepped.
public static class SquareStairs
{
    public const float HeadPad = 1f, OwnBack = 20f, OnItsOwn = 0.5f, EdgeSlack = 0.5f, SignOn = 0.01f;

    public sealed class Said
    {
        public int squares, whole, streets, stairs, carried, fromBelow, unfit, fromItsEdge, lanesCut;
        public readonly List<CityStreet> held = new();
        public readonly Dictionary<CityStreet, Vector2> served = new();
        public readonly List<Vector2> refused = new();
        public readonly List<CityArea> joints = new();
    }

    public static bool Lay(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets, Said said = null)
    {
        if (said != null && said.refused.Contains(a.at))
        {
            said.squares++;
            return false;
        }
        var made = new List<(CityStreet s, List<Vector3> was, CityStair t, Vector3 end)>();
        var lanes = new List<(CityStreet s, List<Vector3> was)>();
        var heads = new List<(Vector2 at, float radius)>();
        bool all = true;
        int fromBelow = 0, unfit = 0, carried = 0, others = 0;
        foreach (var s in streets)
        {
            var pts = s.way.points;
            if (s.island || pts.Count < 2 || plan.stairs.Exists(t => t.street == s) || made.Exists(m => m.s == s) || lanes.Exists(l => l.s == s)) continue;
            bool atEnd = OnEdge(a, pts[pts.Count - 1]), atStart = OnEdge(a, pts[0]);
            if (atEnd == atStart) continue;
            var line = new List<Vector3>(pts);
            if (atStart) line.Reverse();
            float own = Back(line, OwnBack);
            if (Mathf.Abs(own - a.top) <= StreetBedLaying.MeetMost) continue;
            others++;
            bool below = own < a.top;
            if (below) fromBelow++;
            if (atStart && plan.waterfront.Exists(e => e.street == s))
            {
                unfit++;
                all = false;
                continue;
            }
            int cut = line.Count - 1;
            if (below)
                while (cut > 0 && line[cut].y > own + OnItsOwn) cut--;
            else
                while (cut > 0 && line[cut].y < own - OnItsOwn) cut--;
            var end = line[cut];
            var at = new Vector2(end.x, end.z);
            if (cut < 1 || (at - a.at).magnitude < a.radius - EdgeSlack)
            {
                unfit++;
                all = false;
                continue;
            }
            CityStair stair = null;
            List<CityStreet> cutBack = null;
            int chosen = -1;
            float back = 0f;
            for (int k = cut; k >= 1 && back <= OwnBack; k--)
            {
                if (k < cut) back += new Vector2(line[k + 1].x - line[k].x, line[k + 1].z - line[k].z).magnitude;
                var t = StairAt(a, s, line[k], below);
                if (t == null) continue;
                var onIt = CutBack(a, streets, s, line, k, new Vector2(t.top.x, t.top.z));
                if (onIt == null) continue;
                bool fits = TerraceStairFit.Fits(plan, t, shape.Height);
                if (chosen < 0 || fits) (stair, cutBack, chosen) = (t, onIt, k);
                if (fits) break;
            }
            if (stair == null)
            {
                unfit++;
                all = false;
                continue;
            }
            cut = chosen;
            var was = new List<Vector3>(pts);
            pts.Clear();
            pts.AddRange(line.GetRange(0, cut + 1));
            s.way.Seal();
            var moved = new List<(CityStreet s, List<Vector3> was)>();
            foreach (var o in cutBack)
            {
                moved.Add((o, new List<Vector3>(o.way.points)));
                ToTheHead(o, line, cut, s.way.halfWidth, stair.top);
            }
            if (!TerraceStairFit.Fits(plan, stair, shape.Height))
            {
                var c = below ? null : TerraceAlong.Search(plan, stair, shape.Height, out _);
                if (c == null)
                {
                    Put(s, was);
                    foreach (var (o, before) in moved) Put(o, before);
                    unfit++;
                    all = false;
                    continue;
                }
                pts.AddRange(c.line);
                s.way.Seal();
                c.stair.carriedFrom = stair.top;
                stair = c.stair;
                carried++;
            }
            made.Add((s, was, stair, line[line.Count - 1]));
            lanes.AddRange(moved);
            if (moved.Count > 0) heads.Add((new Vector2(stair.top.x, stair.top.z), s.way.halfWidth + HeadPad));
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
            foreach (var (o, was) in lanes) Put(o, was);
            return false;
        }
        foreach (var (at, radius) in heads)
        {
            var joint = new CityArea { kind = CityJoins.LaneJoint, at = at, radius = radius };
            plan.areas.Add(joint);
            said?.joints.Add(joint);
        }
        foreach (var m in made)
        {
            plan.stairs.Add(m.t);
            var streetEnd = m.s.way.points[m.s.way.points.Count - 1];
            foreach (var g in plan.signs)
                if (g.words == m.s.name && (g.at - new Vector2(m.end.x, m.end.z)).magnitude < SignOn) shape.beds.MoveSign(g, new Vector2(streetEnd.x, streetEnd.z));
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
            said.lanesCut += lanes.Count;
            foreach (var m in made)
                if (m.t.square != null) said.fromItsEdge++;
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

    public static void TakeUp(CityPlan plan)
    {
        if (plan.squareStairs == null) return;
        foreach (var j in plan.squareStairs.joints) plan.areas.Remove(j);
        plan.squareStairs.joints.Clear();
    }

    public static bool Serves(CityPlan plan, CityStreet s, CityArea square) => plan.squareStairs != null && plan.squareStairs.served.TryGetValue(s, out var at) && at == square.at;

    public static bool Holds(CityPlan plan, CityStreet s) => plan.squareStairs != null && plan.squareStairs.held.Contains(s);

    public static bool OnEdge(CityArea a, Vector3 p) => Mathf.Abs((new Vector2(p.x, p.z) - a.at).magnitude - a.radius) <= StreetBedLaying.MeetWithin;

    static CityStair StairAt(CityArea a, CityStreet s, Vector3 end, bool below)
    {
        var from = new Vector2(end.x, end.z);
        if ((from - a.at).magnitude < a.radius - EdgeSlack) return null;
        var edge = a.at + (from - a.at).normalized * a.radius;
        return below
            ? new CityStair { street = s, top = new Vector3(edge.x, a.top, edge.y), foot = end, square = a }
            : new CityStair { street = s, top = end, foot = new Vector3(edge.x, a.top, edge.y) };
    }

    static List<CityStreet> CutBack(CityArea a, List<CityStreet> streets, CityStreet s, List<Vector3> line, int cut, Vector2 head)
    {
        var found = new List<CityStreet>();
        foreach (var o in streets)
        {
            if (o == s) continue;
            foreach (var e in new[] { o.way.points[0], o.way.points[o.way.points.Count - 1] })
                if (!OnEdge(a, e) && (new Vector2(e.x, e.z) - a.at).magnitude > a.radius && Along(line, 0, cut, e) > o.way.halfWidth + s.way.halfWidth && Along(line, cut, line.Count - 1, e) <= o.way.halfWidth + s.way.halfWidth + StreetBedLaying.MeetWithin)
                {
                    if (o.rank != RoadRank.Lane || o.island || o.way.points.Count < 2) return null;
                    if (!found.Contains(o)) found.Add(o);
                }
        }
        return found;
    }

    static void ToTheHead(CityStreet o, List<Vector3> line, int cut, float half, Vector3 head)
    {
        var pts = o.way.points;
        float reach = o.way.halfWidth + half + StreetBedLaying.MeetWithin;
        bool atEnd = Along(line, cut, line.Count - 1, pts[pts.Count - 1]) <= reach;
        if (!atEnd) pts.Reverse();
        while (pts.Count > 2 && Along(line, cut, line.Count - 1, pts[pts.Count - 1]) <= reach) pts.RemoveAt(pts.Count - 1);
        var last = pts[pts.Count - 1];
        var to = new Vector2(head.x - last.x, head.z - last.z);
        if (to.magnitude > half + HeadPad)
        {
            var end = new Vector2(head.x, head.z) - to.normalized * (half + HeadPad);
            pts.Add(new Vector3(end.x, last.y, end.y));
        }
        if (!atEnd) pts.Reverse();
        o.way.Seal();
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
