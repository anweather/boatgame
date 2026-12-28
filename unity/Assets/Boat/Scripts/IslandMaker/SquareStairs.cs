using System.Collections.Generic;
using UnityEngine;

// A square's streets from another terrace (C119, the user, 2026-12-05: "a street from another terrace stops at its own terrace's edge and runs along it to where a stair fits; ..."; and round 4: "a square gets its own stair from its edge down to a lower street's end; a lane ending on ground the cut removes is cut back to the stair's head"): a street ending on a square's edge whose own height, OwnBack along it from the edge, stands more than StreetBeds.MeetMost over the square's top is cut back to where it leaves its own terrace (OnItsOwn under that height), and a terrace stair runs from there down to the square's edge; one whose own height stands that much under the top is cut back to where it leaves its own terrace upward, and the square's own stair (CityStair.square) runs from its edge down to the street's new end; the cut is tried a point further back at a time up to OwnBack until the stair fits the ground (TerraceStairFit), and a stair down to the square that still does not is carried along its terrace's edge to where one does (TerraceAlong); a lane ending on the piece the cut takes away (an end off the square within StreetBeds.MeetWithin of it) is cut back to the stair's head (ToTheHead), and where another street but a lane ends there the cut is not made. A street shorter than LongEnough, one whose stair fits nowhere or one whose cut would leave a home standing back off the building line keeps its line and is ramped to the square instead (StreetBedLaying.Meet): the square is levelled whole either way (brief 489). Not laid since brief 491: a square stands on its shelf (SquareShelf), and a street steeper than StreetGrades.StepsFrom has steps down its length (StreetSteps).
public static class SquareStairs
{
    public const float HeadPad = 1f, OwnBack = 20f, OnItsOwn = 0.5f, EdgeSlack = 0.5f, OffTheEdge = 5f, LongEnough = 30f, SignOn = 0.01f;

    public sealed class Said
    {
        public int squares, whole, streets, stairs, carried, fromBelow, unfit, fromItsEdge, lanesCut;
        public readonly List<CityStreet> held = new();
        public readonly Dictionary<CityStreet, Vector2> served = new();
        public readonly List<Vector2> refused = new();
        public readonly List<CityArea> joints = new();
    }

    sealed class Served
    {
        public CityStreet street;
        public CityStair stair;
        public Vector3 end;
        public bool carried;
        public readonly List<(CityStreet street, List<Vector3> was)> before = new();

        public void PutBack()
        {
            foreach (var (o, was) in before) Put(o, was);
        }
    }

    public static bool Lay(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets, Said said = null)
    {
        if (said != null) said.squares++;
        if (said != null && said.refused.Contains(a.at)) return false;
        var made = new List<Served>();
        int others = 0, below = 0;
        foreach (var s in streets)
        {
            if (s.island || s.way.points.Count < 2 || plan.stairs.Exists(t => t.street == s) || made.Exists(m => m.before.Exists(o => o.street == s)) || !FromAnotherTerrace(a, s, out var line, out float own)) continue;
            others++;
            if (own < a.top) below++;
            if (Serve(shape, plan, a, streets, s, line, own) is { } served) made.Add(served);
        }
        if (said != null)
        {
            said.streets += others;
            said.fromBelow += below;
            said.unfit += others - made.Count;
        }
        Keep(shape, plan, made, said);
        if (said != null) Say(said, a, made);
        return true;
    }

    static bool FromAnotherTerrace(CityArea a, CityStreet s, out List<Vector3> line, out float own)
    {
        line = new List<Vector3>(s.way.points);
        own = 0f;
        bool atEnd = OnEdge(a, line[line.Count - 1]), atStart = OnEdge(a, line[0]);
        if (atEnd == atStart) return false;
        if (atStart) line.Reverse();
        own = Back(line, OwnBack);
        return Mathf.Abs(own - a.top) > StreetBedLaying.MeetMost && Length(line) >= LongEnough;
    }

    static float Length(List<Vector3> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
        return sum;
    }

    static Served Serve(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets, CityStreet s, List<Vector3> line, float own)
    {
        bool below = own < a.top;
        if (OnEdge(a, s.way.points[0]) && plan.waterfront.Exists(e => e.street == s)) return null;
        int cut = line.Count - 1;
        while (cut > 0 && (below ? line[cut].y > own + OnItsOwn : line[cut].y < own - OnItsOwn)) cut--;
        if (cut < 1 || (new Vector2(line[cut].x, line[cut].z) - a.at).magnitude < a.radius - EdgeSlack) return null;
        var stair = Chosen(shape, plan, a, streets, s, line, below, ref cut, out var cutBack);
        if (stair == null) return null;
        var off = new HashSet<CityPlot>(plan.plots.FindAll(p => CityPlotRules.OffTheLine(plan, p)));
        var served = new Served { street = s, stair = stair, end = line[line.Count - 1] };
        served.before.Add((s, new List<Vector3>(s.way.points)));
        Put(s, line.GetRange(0, cut + 1));
        foreach (var o in cutBack)
        {
            served.before.Add((o, new List<Vector3>(o.way.points)));
            ToTheHead(o, line, cut, s.way.halfWidth, stair.top);
        }
        if (plan.plots.Exists(p => !off.Contains(p) && CityPlotRules.OffTheLine(plan, p)))
        {
            served.PutBack();
            return null;
        }
        if (TerraceStairFit.Fits(plan, stair, shape.Height)) return served;
        var c = below ? null : TerraceAlong.Search(plan, stair, shape.Height, out _);
        if (c == null)
        {
            served.PutBack();
            return null;
        }
        s.way.points.AddRange(c.line);
        s.way.Seal();
        c.stair.carriedFrom = stair.top;
        served.stair = c.stair;
        served.carried = true;
        return served;
    }

    static CityStair Chosen(IslandShape shape, CityPlan plan, CityArea a, List<CityStreet> streets, CityStreet s, List<Vector3> line, bool below, ref int cut, out List<CityStreet> cutBack)
    {
        CityStair stair = null;
        cutBack = null;
        float back = 0f;
        for (int k = cut, from = cut; k >= 1 && back <= OwnBack; k--)
        {
            if (k < from) back += new Vector2(line[k + 1].x - line[k].x, line[k + 1].z - line[k].z).magnitude;
            var t = StairAt(a, s, line[k], below);
            if (t == null) continue;
            var onIt = CutBack(a, streets, s, line, k);
            if (onIt == null) continue;
            bool fits = TerraceStairFit.Fits(plan, t, shape.Height);
            if (stair == null || fits) (stair, cutBack, cut) = (t, onIt, k);
            if (fits) break;
        }
        return stair;
    }

    static void Keep(IslandShape shape, CityPlan plan, List<Served> made, Said said)
    {
        foreach (var m in made)
        {
            if (m.before.Count < 2) continue;
            var joint = new CityArea { kind = CityJoins.LaneJoint, at = new Vector2(m.stair.top.x, m.stair.top.z), radius = m.street.way.halfWidth + HeadPad };
            plan.areas.Add(joint);
            said?.joints.Add(joint);
        }
        foreach (var m in made)
        {
            plan.stairs.Add(m.stair);
            foreach (var g in plan.signs)
                if (g.words == m.street.name && (g.at - new Vector2(m.end.x, m.end.z)).magnitude < SignOn) shape.beds.MoveSign(g, CityStreetEnds.End(m.street, false));
        }
    }

    static void Say(Said said, CityArea a, List<Served> made)
    {
        said.whole++;
        said.stairs += made.Count;
        foreach (var m in made)
        {
            said.held.Add(m.street);
            said.served[m.street] = a.at;
            said.lanesCut += m.before.Count - 1;
            if (m.carried) said.carried++;
            if (m.stair.square != null) said.fromItsEdge++;
        }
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

    public static bool EndsAtOne(CityPlan plan, CityStreet s, Vector2 p) => Holds(plan, s) && StreetBedLaying.StairAt(plan, s, new Vector3(p.x, 0f, p.y));

    public static bool OnEdge(CityArea a, Vector3 p) => Mathf.Abs((new Vector2(p.x, p.z) - a.at).magnitude - a.radius) <= StreetBedLaying.MeetWithin;

    static CityStair StairAt(CityArea a, CityStreet s, Vector3 end, bool below)
    {
        var from = new Vector2(end.x, end.z);
        if ((from - a.at).magnitude < a.radius + OffTheEdge) return null;
        var edge = a.at + (from - a.at).normalized * a.radius;
        return below
            ? new CityStair { street = s, top = new Vector3(edge.x, a.top, edge.y), foot = end, square = a }
            : new CityStair { street = s, top = end, foot = new Vector3(edge.x, a.top, edge.y) };
    }

    static List<CityStreet> CutBack(CityArea a, List<CityStreet> streets, CityStreet s, List<Vector3> line, int cut)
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
        for (int k = from; k < to; k++) best = Mathf.Min(best, CityLines.Segment(new Vector2(e.x, e.z), new Vector2(line[k].x, line[k].z), new Vector2(line[k + 1].x, line[k + 1].z)));
        return best;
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
