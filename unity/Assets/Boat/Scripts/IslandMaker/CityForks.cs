using System.Collections.Generic;
using UnityEngine;

// Where a new major road may leave the ones there are (C97): from a place, a road's dead end or square off its side, never at a sharp fork; and a sharp fork there is, laid again.
public static class CityForks
{
    public const float JoinApart = 45f, JoinEndClear = 30f, JoinStep = 4f, PlaceLean = 0.8f;
    public const int UnforkPasses = 12, UnforkTries = 8;

    public sealed class Joiner
    {
        readonly CityPlan plan;
        readonly List<CityStreet> majors;
        readonly List<List<Vector2>> lines;
        readonly List<CityMeetings.Meeting> meetings;
        readonly CityMeetings.Meeting market;

        public Joiner(CityPlan plan)
        {
            this.plan = plan;
            majors = CityMeetings.Majors(plan);
            lines = majors.ConvertAll(CityStreetCrossings.Line);
            meetings = CityMeetings.Find(plan);
            market = meetings.Find(m => m.atMarket);
            if (market == null)
            {
                market = new CityMeetings.Meeting { at = plan.market, atMarket = true, spread = plan.marketRadius };
                CityMeetings.ReadArms(market, majors, lines, plan.marketRadius + CityMeetings.ArmsOut);
            }
        }

        public bool FromTheMarket(Vector2 to)
        {
            var d = to - plan.market;
            float bearing = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            return market.arms.TrueForAll(a => Mathf.Abs(Mathf.DeltaAngle(a.bearing, bearing)) >= CityMeetings.SquareLeast);
        }

        public List<Vector2> From(Vector2 from, System.Predicate<CityStreet> among = null, int most = 12, bool toMarket = true)
        {
            var found = new List<(float cost, Vector2 at)>();
            void Place(CityMeetings.Meeting m, Vector2 edge)
            {
                if ((among == null || m.arms.Exists(a => among(a.street))) && Parts(m, from)) found.Add(((from - edge).magnitude * PlaceLean, edge));
            }
            if (toMarket) Place(market, plan.market + (from - plan.market).normalized * plan.marketRadius);
            foreach (var m in meetings)
                if (!m.atMarket) Place(m, m.at);
            for (int i = 0; i < majors.Count; i++)
            {
                if (among != null && !among(majors[i])) continue;
                foreach (var at in DeadEnds(i, from)) found.Add(((from - at).magnitude, at));
                foreach (var at in SquareOff(i, from)) found.Add(((from - at).magnitude, at));
            }
            found.Sort((a, b) => a.cost.CompareTo(b.cost));
            var kept = new List<Vector2>();
            foreach (var (_, at) in found)
            {
                if (kept.Count >= most) break;
                if (kept.Exists(k => (k - at).magnitude < JoinStep * 2f) || !Clear(from, at)) continue;
                kept.Add(at);
            }
            return kept;
        }

        bool Parts(CityMeetings.Meeting m, Vector2 from)
        {
            var d = from - m.at;
            if (d.sqrMagnitude < 1f) return false;
            float bearing = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            foreach (var a in m.arms)
            {
                float gap = Mathf.Abs(Mathf.DeltaAngle(a.bearing, bearing));
                if (gap >= CityMeetings.SquareLeast) continue;
                float parted = (a.street.way.halfWidth + plan.Rules.majorHalf) / (2f * Mathf.Max(CityMeetings.LeastPart, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad)));
                if (!m.atMarket || parted > plan.marketRadius) return false;
            }
            return true;
        }

        bool ByTheMarket(Vector2 p) => (p - plan.market).magnitude < plan.marketRadius + CityMajors.MarketReach;

        IEnumerable<Vector2> DeadEnds(int i, Vector2 from)
        {
            var line = lines[i];
            foreach (bool first in new[] { true, false })
            {
                var end = first ? line[0] : line[line.Count - 1];
                var before = first ? line[1] : line[line.Count - 2];
                var d = from - end;
                if (d.sqrMagnitude < 1f || Vector2.Dot(d.normalized, (end - before).normalized) < 0f || ByTheMarket(end)) continue;
                bool dead = true;
                for (int j = 0; j < lines.Count && dead; j++)
                    if (j != i && CityStreetCrossings.Nearest(lines[j], end, out _, out _) <= majors[i].way.halfWidth + majors[j].way.halfWidth + CityRoads.JoinWithin + CityMeetings.Gather) dead = false;
                if (dead) yield return end;
            }
        }

        IEnumerable<Vector2> SquareOff(int i, Vector2 from)
        {
            var line = lines[i];
            float run = 0f, length = CityStreetLines.Length(line), next = JoinEndClear;
            for (int k = 1; k < line.Count - 1; k++)
            {
                run += (line[k] - line[k - 1]).magnitude;
                if (run < next || run > length - JoinEndClear) continue;
                next = run + JoinStep;
                var q = line[k];
                var d = from - q;
                if (d.sqrMagnitude < 1f) continue;
                var t = (line[k + 1] - line[k - 1]).normalized;
                if (Mathf.Abs(Vector2.Dot(d.normalized, t)) > Mathf.Cos(CityMeetings.SquareLeast * Mathf.Deg2Rad)) continue;
                if (!ByTheMarket(q) && !meetings.Exists(m => (m.at - q).magnitude < JoinApart + m.spread)) yield return q;
            }
        }

        bool Clear(Vector2 from, Vector2 to)
        {
            var seg = new List<Vector2> { from, to };
            foreach (var line in lines)
                foreach (var (at, _) in CityStreetCrossings.Crossings(seg, line))
                    if ((at - to).magnitude > CityMeetings.Gather) return false;
            float run = (to - from).magnitude;
            for (float t = 0f; t < run - (CityMeetings.Gather + CityMeetings.ArmsOut); t += JoinStep)
            {
                var p = from + (to - from) * (t / run);
                for (int i = 0; i < lines.Count; i++)
                    if (CityStreetCrossings.Nearest(lines[i], p, out _, out _) < 2f * majors[i].way.halfWidth + CityRoads.JoinWithin) return false;
            }
            return true;
        }

        public static bool Square(List<Vector2> line, Vector2 at, Vector2 toward)
        {
            CityStreetCrossings.Nearest(line, at, out int seg, out _);
            var t = (line[Mathf.Min(seg + 1, line.Count - 1)] - line[seg]).normalized;
            var d = (toward - at).normalized;
            return Mathf.Abs(Vector2.Dot(d, t)) <= Mathf.Cos(CityMeetings.SquareLeast * Mathf.Deg2Rad);
        }
    }

    public static int Sharp(List<CityMeetings.Meeting> meetings)
    {
        int n = 0;
        foreach (var m in meetings)
            for (int k = 0; k < m.arms.Count; k++)
                if (Mathf.Repeat(m.arms[(k + 1) % m.arms.Count].bearing - m.arms[k].bearing, 360f) < CityMeetings.SquareLeast) n++;
        return n;
    }

    static CityStreet SharpJoin(CityWork w, List<CityMeetings.Meeting> meetings, HashSet<CityStreet> tried, out Vector2 far)
    {
        far = default;
        foreach (var m in meetings)
            for (int k = 0; k < m.arms.Count; k++)
            {
                var a = m.arms[k];
                var b = m.arms[(k + 1) % m.arms.Count];
                if (Mathf.Repeat(b.bearing - a.bearing, 360f) >= CityMeetings.SquareLeast) continue;
                foreach (var s in new[] { b.street, a.street })
                {
                    if (!w.joining.Contains(s) || tried.Contains(s)) continue;
                    var first = CityStreetEnds.End(s, true);
                    var last = CityStreetEnds.End(s, false);
                    float reach = m.spread + CityMeetings.ArmsOut;
                    bool endsHere = (first - m.at).magnitude <= reach || (last - m.at).magnitude <= reach;
                    if (!endsHere) continue;
                    far = (first - m.at).magnitude > (last - m.at).magnitude ? first : last;
                    return s;
                }
            }
        return null;
    }

    public static int Unfork(CityWork w, System.Action<Vector2, Vector2> lay)
    {
        var plan = w.plan;
        var tried = new HashSet<CityStreet>();
        int moved = 0;
        for (int pass = 0; pass < UnforkPasses; pass++)
        {
            var meetings = CityMeetings.Find(plan);
            int sharp = Sharp(meetings);
            var s = SharpJoin(w, meetings, tried, out var far);
            if (System.Environment.GetEnvironmentVariable("DBG") != null) { System.Console.WriteLine($"DBG unfork pass {pass} sharp {sharp} joining {w.joining.Count} s {(s == null ? "none" : CityStreetEnds.End(s, true) - plan.market + " " + (CityStreetEnds.End(s, false) - plan.market))}"); foreach (var m in meetings) System.Console.WriteLine($"DBG   meet {m.at - plan.market} {string.Join(",", m.arms.ConvertAll(a => $"{a.bearing:0}{(w.joining.Contains(a.street) ? "j" : "")}:{plan.streets.IndexOf(a.street)}"))}"); foreach (var st in plan.streets) if (st.rank == RoadRank.Major) System.Console.WriteLine($"DBG   major #{plan.streets.IndexOf(st)} {st.name} {CityStreetEnds.End(st, true) - plan.market} -> {CityStreetEnds.End(st, false) - plan.market} {(w.joining.Contains(st) ? "joining" : "")}"); }
            if (s == null) break;
            int at = plan.streets.IndexOf(s);
            plan.streets.RemoveAt(at);
            bool done = false;
            foreach (var to in new Joiner(plan).From(far, null, UnforkTries))
            {
                int before = plan.streets.Count;
                if ((to - far).magnitude >= CityPlans.LeastStreet) lay(to, far);
                bool reaches = plan.streets.Exists(x => x.rank == RoadRank.Major && x.kind != CityStreetKind.Bridge && x.way.Nearest(far, out _) <= x.way.halfWidth + CityRoads.FrontWithin);
                if (plan.streets.Count > before && reaches && CityRoads.MajorGroups(plan).Count <= 1 && Sharp(CityMeetings.Find(plan)) < sharp)
                {
                    for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                    w.joining.Remove(s);
                    moved++;
                    done = true;
                    break;
                }
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
            if (done) continue;
            plan.streets.Insert(at, s);
            tried.Add(s);
        }
        return moved;
    }
}
