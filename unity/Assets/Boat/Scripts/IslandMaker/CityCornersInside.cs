using System.Collections.Generic;
using UnityEngine;

// A street's corner that lies just outside the city's wall (C98), out of one gate and back in by the next, cut across inside it, with every street that ended on the corner met again.
public static class CityCornersInside
{
    public const float OutsideMost = 60f, CutBackLeast = 8f, CutBackMost = 40f, CutBackStep = 4f, WallRoom = 1f, FrontLoss = 3f;

    public sealed class Corner
    {
        public CityStreet first, second;
        public List<Vector2> line;
        public int joint;
        public Vector2 at;
    }

    public static List<Corner> CornersOutside(CityPlan plan)
    {
        var found = new List<Corner>();
        var wall = plan.wall;
        if (wall == null || wall.gates.Count < 2 || wall.runs.Count == 0) return found;
        for (int ai = 0; ai < plan.streets.Count; ai++)
        {
            var a = plan.streets[ai];
            if (!CityStreetLines.Editable(a)) continue;
            var la = CityStreetLines.Flat(a);
            for (int k = 1; k + 1 < la.Count; k++)
                if (Comes(la, k, wall)) found.Add(new Corner { first = a, line = la, joint = k, at = la[k] });
            for (int bi = ai + 1; bi < plan.streets.Count; bi++)
            {
                var b = plan.streets[bi];
                if (!CityStreetLines.Editable(b) || b.rank != a.rank) continue;
                var lb = CityStreetLines.Flat(b);
                foreach (bool aEnd in new[] { true, false })
                    foreach (bool bStart in new[] { true, false })
                    {
                        var ja = aEnd ? la[la.Count - 1] : la[0];
                        var jb = bStart ? lb[0] : lb[lb.Count - 1];
                        if ((ja - jb).sqrMagnitude > 0.25f) continue;
                        var one = new List<Vector2>(la);
                        if (!aEnd) one.Reverse();
                        var two = new List<Vector2>(lb);
                        if (!bStart) two.Reverse();
                        var l = new List<Vector2>(one);
                        l.AddRange(two.GetRange(1, two.Count - 1));
                        if (Comes(l, one.Count - 1, wall)) found.Add(new Corner { first = a, second = b, line = l, joint = one.Count - 1, at = ja });
                    }
            }
        }
        return found;
    }

    static bool Comes(List<Vector2> l, int k, CityWall wall) => InsideWithin(l, k, -1, wall) >= 0 && InsideWithin(l, k, 1, wall) >= 0;

    static int InsideWithin(List<Vector2> l, int k, int way, CityWall wall)
    {
        float walked = 0f;
        for (int i = k + way; i >= 0 && i < l.Count; i += way)
        {
            walked += (l[i] - l[i - way]).magnitude;
            if (walked > OutsideMost) return -1;
            if (CrossesTheWall(wall, l[i - way], l[i])) return i;
        }
        return -1;
    }

    static bool CrossesTheWall(CityWall wall, Vector2 a, Vector2 b)
    {
        foreach (var run in wall.runs)
            foreach (var (p, q) in run.Segments())
                if (Crossing(a, b, p, q, out _)) return true;
        return false;
    }

    public static void InsideTheWall(CityWork w)
    {
        var plan = w.plan;
        if (plan.wall == null || plan.wall.gates.Count < 2) return;
        var said = plan.joins ??= new CityJoins.Said();
        bool changed = false;
        for (int pass = 0; pass < 8; pass++)
        {
            var corners = CornersOutside(plan);
            said.cornersLeft = corners.Count;
            if (corners.Count == 0) break;
            bool any = false;
            foreach (var c in corners)
                if (CutInside(w, c, said)) { any = true; break; }
            if (!any) break;
            changed = true;
        }
        if (changed)
        {
            CityWallGates.Regate(w.shape, plan, plan.wall);
            said.cornersLeft = CornersOutside(plan).Count;
        }
    }

    static bool CutInside(CityWork w, Corner c, CityJoins.Said said)
    {
        var wall = w.plan.wall;
        float half = c.first.way.halfWidth;
        int inA = InsideWithin(c.line, c.joint, -1, wall), inB = InsideWithin(c.line, c.joint, 1, wall);
        for (float back = CutBackLeast; back <= CutBackMost; back += CutBackStep)
        {
            if (!Along(c.line, inA, -1, back, out var a, out int ia) || !Along(c.line, inB, 1, back, out var b, out int ib)) return false;
            var cut = new List<Vector2>(c.line.GetRange(0, ia + 1)) { a, b };
            cut.AddRange(c.line.GetRange(ib, c.line.Count - ib));
            if (!Clear(w.plan, c, a, b, half, cut)) continue;
            var m = (a + b) * 0.5f;
            var first = new List<Vector2>(c.line.GetRange(0, ia + 1));
            first.AddRange(Fillet(first[first.Count - 1], a, m));
            first.Add(m);
            var second = new List<Vector2> { m };
            second.AddRange(Fillet(m, b, c.line[ib]));
            second.AddRange(c.line.GetRange(ib, c.line.Count - ib));
            var whole = new List<Vector2>(first);
            whole.AddRange(second.GetRange(1, second.Count - 1));
            var squares = new List<(Vector2 at, float radius, string kind, string why)>();
            var met = MetAgain(w.plan, c, whole, a, b, half, squares);
            if (met == null) continue;
            foreach (var (o, line) in met) RelayKeepingSigns(w, o, line, said);
            foreach (var (at, radius, kind, why) in squares)
            {
                w.plan.areas.Add(new CityArea { kind = kind, at = at, radius = radius });
                said.joints++;
                said.squares.Add($"at {at.x - w.plan.market.x:0},{at.y - w.plan.market.y:0}, {radius:0.0} m: {why}");
            }
            if (c.second == null)
            {
                first.AddRange(second.GetRange(1, second.Count - 1));
                RelayKeepingSigns(w, c.first, Tidy(first), said);
            }
            else
            {
                var was = CityStreetLines.Flat(c.first);
                if ((was[was.Count - 1] - c.at).sqrMagnitude > 0.25f) first.Reverse();
                var wasB = CityStreetLines.Flat(c.second);
                if ((wasB[0] - c.at).sqrMagnitude > 0.25f) second.Reverse();
                RelayKeepingSigns(w, c.first, Tidy(first), said);
                RelayKeepingSigns(w, c.second, Tidy(second), said);
            }
            said.cornersIn++;
            return true;
        }
        return false;
    }

    public const float MeetSlack = 1f, MeetReach = 15f, MeetAngle = 60f;

    static List<(CityStreet, List<Vector2>)> MetAgain(CityPlan plan, Corner c, List<Vector2> whole, Vector2 a, Vector2 b, float half, List<(Vector2, float, string, string)> squares)
    {
        var relays = new List<(CityStreet, List<Vector2>)>();
        foreach (var o in plan.streets)
        {
            if (o == c.first || o == c.second || !CityStreetLines.Editable(o)) continue;
            var lo = CityStreetLines.Flat(o);
            var changed = false;
            foreach (bool atEnd in new[] { false, true })
            {
                if (atEnd) lo.Reverse();
                var e = lo[0];
                if (Off(c.line, e) > half + MeetSlack) { if (atEnd) lo.Reverse(); continue; }
                Vector2 meet;
                int keepFrom;
                if (Off(whole, e) <= half + MeetSlack) { meet = e; keepFrom = 0; }
                else if (!Meet(lo, whole, out meet, out keepFrom)) return null;
                var dir = (lo[Mathf.Min(keepFrom + 1, lo.Count - 1)] - meet).normalized;
                Off(whole, meet, out var along);
                float degrees = Mathf.Min(Vector2.Angle(dir, along), Vector2.Angle(dir, -along));
                if (degrees < MeetAngle) squares.Add((meet, CityStreetCrossings.HalfOf(o) + CityStreetCrossings.HalfOf(c.first) + CityJoins.JointPad, o.rank == RoadRank.Lane && c.first.rank == RoadRank.Lane ? CityJoins.LaneJoint : CityJoins.Joint, $"{CityStreetLines.Named(o)} ends on {CityStreetLines.Named(c.first)} at {degrees:0} degrees, where the corner outside the wall was cut inside it"));
                if (keepFrom > 0 || meet != e)
                {
                    var line = new List<Vector2> { meet };
                    line.AddRange(lo.GetRange(keepFrom + 1, lo.Count - keepFrom - 1));
                    for (float t = 0f; t <= (e - meet).magnitude; t += 1f)
                    {
                        var p = e + (meet - e).normalized * t;
                        foreach (var q in plan.plots)
                            if ((q.at - p).sqrMagnitude < 900f && CityWallOutside.FromPlot(q, p) < o.way.halfWidth) return null;
                    }
                    lo = Tidy(line);
                    changed = true;
                }
                if (atEnd) lo.Reverse();
            }
            if (changed && lo.Count >= 2) relays.Add((o, lo));
        }
        return relays;
    }

    static bool Meet(List<Vector2> lo, List<Vector2> whole, out Vector2 meet, out int keepFrom)
    {
        float walked = 0f;
        for (int k = 1; k < lo.Count && walked <= MeetReach; k++)
        {
            for (int j = 1; j < whole.Count; j++)
                if (Crossing(lo[k - 1], lo[k], whole[j - 1], whole[j], out meet)) { keepFrom = k - 1; return true; }
            walked += (lo[k] - lo[k - 1]).magnitude;
        }
        var way = lo.Count > 1 ? (lo[0] - lo[1]).normalized : Vector2.zero;
        for (int j = 1; j < whole.Count; j++)
            if (Crossing(lo[0], lo[0] + way * MeetReach, whole[j - 1], whole[j], out meet)) { keepFrom = 0; return true; }
        meet = default;
        keepFrom = 0;
        return false;
    }

    static bool Crossing(Vector2 a, Vector2 b, Vector2 p, Vector2 q, out Vector2 at)
    {
        var r = b - a;
        var s = q - p;
        float d = r.x * s.y - r.y * s.x;
        at = default;
        if (Mathf.Abs(d) < 1e-6f) return false;
        var ap = p - a;
        float t = (ap.x * s.y - ap.y * s.x) / d, u = (ap.x * r.y - ap.y * r.x) / d;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        at = a + r * t;
        return true;
    }

    static float Off(List<Vector2> l, Vector2 p) => Off(l, p, out _);

    static float Off(List<Vector2> l, Vector2 p, out Vector2 along)
    {
        float best = float.MaxValue;
        along = Vector2.right;
        for (int k = 1; k < l.Count; k++)
        {
            var ab = l[k] - l[k - 1];
            float t = Mathf.Clamp01(Vector2.Dot(p - l[k - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (l[k - 1] + ab * t - p).magnitude;
            if (d < best) { best = d; along = ab.normalized; }
        }
        return best;
    }

    public const float RoundMost = 8f;
    const int RoundSteps = 6;

    static List<Vector2> Fillet(Vector2 from, Vector2 corner, Vector2 to)
    {
        float r1 = Mathf.Min(RoundMost, (from - corner).magnitude * 0.45f), r2 = Mathf.Min(RoundMost, (to - corner).magnitude * 0.45f);
        var p = corner + (from - corner).normalized * r1;
        var q = corner + (to - corner).normalized * r2;
        var l = new List<Vector2>();
        for (int i = 0; i <= RoundSteps; i++)
        {
            float t = i / (float)RoundSteps;
            l.Add((1f - t) * (1f - t) * p + 2f * (1f - t) * t * corner + t * t * q);
        }
        return l;
    }

    static void RelayKeepingSigns(CityWork w, CityStreet s, List<Vector2> line, CityJoins.Said said)
    {
        var start = CityStreetEnds.End(s, true);
        var end = CityStreetEnds.End(s, false);
        CityStreetLines.Relay(w, s, line, said);
        foreach (var sign in w.plan.signs)
        {
            if (sign.on != "street corner" || sign.words != s.name || s.name == null) continue;
            if ((sign.at - start).sqrMagnitude < 1e-4f) sign.at = CityStreetEnds.End(s, true);
            else if ((sign.at - end).sqrMagnitude < 1e-4f) sign.at = CityStreetEnds.End(s, false);
        }
    }

    static List<Vector2> Tidy(List<Vector2> l)
    {
        var t = new List<Vector2>();
        foreach (var p in l)
            if (t.Count == 0 || (p - t[t.Count - 1]).sqrMagnitude > 0.25f) t.Add(p);
        return t;
    }

    static bool Along(List<Vector2> l, int from, int way, float reach, out Vector2 at, out int before)
    {
        float walked = 0f;
        at = l[from];
        before = from;
        for (int i = from; i + way >= 0 && i + way < l.Count; i += way)
        {
            float len = (l[i + way] - l[i]).magnitude;
            if (walked + len >= reach)
            {
                at = l[i] + (l[i + way] - l[i]) * ((reach - walked) / Mathf.Max(len, 1e-4f));
                before = way < 0 ? i + way : i + way;
                return true;
            }
            walked += len;
        }
        return false;
    }

    static bool Clear(CityPlan plan, Corner c, Vector2 a, Vector2 b, float half, List<Vector2> cut)
    {
        var wall = plan.wall;
        if (CrossesTheWall(wall, a, b)) return false;
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += 1f)
        {
            var p = Vector2.Lerp(a, b, len < 1e-3f ? 0f : t / len);
            if (FromWall(wall, p) < half + wall.style.Inner + WallRoom) return false;
            foreach (var q in plan.plots)
                if ((q.at - p).sqrMagnitude < 900f && CityWallOutside.FromPlot(q, p) < half) return false;
        }
        foreach (var q in plan.plots)
        {
            if (q.street != c.first && q.street != c.second) continue;
            if (Nearest(cut, q) > Nearest(c.line, q) + FrontLoss) return false;
        }
        return true;
    }

    static float Nearest(List<Vector2> l, CityPlot q)
    {
        float best = float.MaxValue;
        for (int k = 1; k < l.Count; k++)
        {
            var ab = l[k] - l[k - 1];
            float t = Mathf.Clamp01(Vector2.Dot(q.at - l[k - 1], ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            best = Mathf.Min(best, CityWallOutside.FromPlot(q, l[k - 1] + ab * t));
        }
        return best;
    }

    static float FromWall(CityWall wall, Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var run in wall.runs)
            foreach (var (x, y) in run.Segments())
            {
                var ab = y - x;
                float t = Mathf.Clamp01(Vector2.Dot(p - x, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                best = Mathf.Min(best, (x + ab * t - p).magnitude);
            }
        return best;
    }
}
