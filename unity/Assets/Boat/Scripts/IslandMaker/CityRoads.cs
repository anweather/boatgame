using System.Collections.Generic;
using UnityEngine;

// How a great city's major roads are laid (C30): one road from here to there with its lead, wide as the theme's rules say; the road to the great building, the road out of town and the one to the quay; which majors touch each other, and the pieces that join those that do not, or give up their rank.
public static class CityRoads
{
    public const float FrontWithin = 10f, JoinWithin = 3f;
    public const int QuayRoadTries = 12, JoinEvery = 2;
    public const float MajorJoinReach = 80f, SpurLead = 24f;

    internal static void MainStreet(CityWork w, CityStreet s)
    {
        if (s == null || !w.Rules.Ordered) return;
        s.main = true;
        if (s.way.halfWidth >= w.Rules.MainHalf) return;
        s.way.halfWidth = w.Rules.MainHalf;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), s.way.halfWidth + CityPlans.StreetClear, CityWork.Road, CityWork.Free);
    }

    internal static CityStreet Major(CityWork w, Vector2 from, Vector2 to, string word, bool straight = false)
    {
        Way way = null;
        if (!straight) way = WayFinder.Find(w.shape.Height, from, to, WayKind.MainStreet);
        if (way != null && w.Blocked(way)) way = null;
        if (way == null)
        {
            var laid = w.Street(CityWork.Line(from, to), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.4f));
            if (laid.Count > 0 && word != null) laid[0].name = w.Name(2 + w.plan.streets.Count, word);
            return laid.Count > 0 ? laid[0] : null;
        }
        way.halfWidth = w.Rules.majorHalf;
        way.laid = true;
        way.Seal();
        var s = new CityStreet { kind = CityStreetKind.Main, rank = RoadRank.Major, way = way, name = word != null ? w.Name(2 + w.plan.streets.Count, word) : null };
        w.Add(s);
        return s;
    }

    internal static void Spur(CityWork w, Vector2 at, Vector2 to, bool straight = false, string word = null, bool besideOk = false)
    {
        var plan = w.plan;
        int before = plan.streets.Count;
        var others = CityMeetings.Majors(plan);
        float run = (to - at).magnitude;
        if (run < 2f * SpurLead) Major(w, at, to, word, straight);
        else
        {
            var lead = at + (to - at) / run * SpurLead;
            var first = w.Street(CityWork.Line(at, lead), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.4f));
            if (first.Count > 0 && word != null) first[0].name = w.Name(2 + plan.streets.Count, word);
            Major(w, lead, to, null, straight);
        }
        if (besideOk || !Beside(plan, before, others, at, to)) return;
        while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
    }

    static bool Beside(CityPlan plan, int from, List<CityStreet> others, Vector2 at, Vector2 to)
    {
        float clear = CityMeetings.Gather + CityMeetings.ArmsOut;
        for (int k = from; k < plan.streets.Count; k++)
            foreach (var q in plan.streets[k].way.points)
            {
                var p = new Vector2(q.x, q.z);
                if ((p - at).magnitude < clear || (p - to).magnitude < clear) continue;
                foreach (var o in others)
                    if (o.way.Nearest(p, out _) < o.way.halfWidth + plan.Rules.majorHalf + JoinWithin) return true;
            }
        return false;
    }

    internal static void ToTheGreat(CityWork w, Vector2 greatAt, bool straight)
    {
        var plan = w.plan;
        var joiner = new CityForks.Joiner(plan);
        if (!joiner.FromTheMarket(greatAt))
        {
            int groups = MajorGroups(plan).Count;
            foreach (var at in joiner.From(greatAt, null, QuayRoadTries, false))
            {
                int before = plan.streets.Count;
                Spur(w, at, greatAt, straight);
                if (plan.streets.Count > before && MajorGroups(plan).Count <= groups && plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(greatAt, out _) <= s.way.halfWidth + FrontWithin)) return;
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        }
        Major(w, plan.market, greatAt, null, straight);
    }

    internal static Vector2 OnLand(CityWork w, Vector2 from, Vector2 toward, float most)
    {
        var dir = (toward - from).sqrMagnitude > 1e-3f ? (toward - from).normalized : Vector2.up;
        var last = from;
        bool seen = false;
        for (float t = 4f; t <= most; t += 4f)
        {
            var p = from + dir * t;
            if (!w.Land(p, CityPlans.PlotLowest + 0.5f))
            {
                if (seen) break;
                continue;
            }
            seen = true;
            last = p;
        }
        return last;
    }

    internal static float Run(CityWork w, Vector2 from, Vector2 dir, float most)
    {
        float t = 0f;
        for (float s = 4f; s <= most; s += 4f)
        {
            if (!w.Land(from + dir * s, CityPlans.PlotLowest + 0.5f)) break;
            t = s;
        }
        return t;
    }

    internal static void RoadOut(CityWork w, Vector2 greatAt)
    {
        var plan = w.plan;
        var inland = (plan.market - plan.quay).sqrMagnitude > 1f ? (plan.market - plan.quay).normalized : -plan.seaward;
        Vector2 best = inland, end = plan.market;
        float longest = 0f;
        var joiner = new CityForks.Joiner(plan);
        foreach (float turn in new[] { 60f, -60f, 100f, -100f })
        {
            var r = Quaternion.Euler(0f, 0f, turn) * (Vector3)inland;
            var dir = new Vector2(r.x, r.y);
            if (plan.great != null && CityLines.Segment(plan.great.at, plan.market, plan.market + dir * plan.radius) < plan.great.depth * 0.5f + plan.great.width * 0.5f + w.Rules.majorHalf) continue;
            var to = OnLand(w, plan.market, plan.market + dir, plan.radius * 1.3f);
            float run = (to - plan.market).magnitude;
            if (run <= longest) continue;
            longest = run;
            best = dir;
            end = to;
        }
        if (longest <= plan.marketRadius + 30f) return;
        bool straight = w.theme.uncut || w.theme.layout == CityLayout.DikesAndPans;
        if (!joiner.FromTheMarket(end))
        {
            int groups = MajorGroups(plan).Count;
            foreach (var at in joiner.From(end, null, QuayRoadTries))
            {
                if ((at - plan.market).magnitude > (end - plan.market).magnitude) continue;
                int before = plan.streets.Count;
                Spur(w, at, end, straight, "Road");
                if (plan.streets.Count > before && MajorGroups(plan).Count <= groups && plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(end, out _) <= s.way.halfWidth + FrontWithin)) return;
                while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
            }
        }
        Spur(w, plan.market + best * plan.marketRadius, end, straight, "Road", true);
    }

    public static List<List<CityStreet>> MajorGroups(CityPlan plan)
    {
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge);
        var group = new int[majors.Count];
        for (int k = 0; k < group.Length; k++) group[k] = k;
        int Root(int k)
        {
            for (int guard = 0; guard < group.Length && group[k] != k; guard++) k = group[k];
            return k;
        }
        bool AtMarket(CityStreet s) => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + JoinWithin;
        bool Touch(CityStreet a, CityStreet b)
        {
            foreach (var p in a.way.points)
                if (b.way.Nearest(new Vector2(p.x, p.z), out _) <= a.way.halfWidth + b.way.halfWidth + JoinWithin) return true;
            return false;
        }
        var squares = plan.areas.FindAll(CitySquares.IsSquare);
        bool Reaches(CityStreet s, CityArea q) => s.way.Nearest(q.at, out _) <= q.radius + s.way.halfWidth + JoinWithin || SquareStairs.Serves(plan, s, q);
        bool AtSquare(CityStreet a, CityStreet b)
        {
            foreach (var q in squares)
                if (Reaches(a, q))
                    foreach (var r in squares)
                        if ((r == q || (r.at - q.at).magnitude <= r.radius + q.radius + JoinWithin) && Reaches(b, r)) return true;
            return false;
        }
        for (int a = 0; a < majors.Count; a++)
            for (int b = a + 1; b < majors.Count; b++)
                if ((AtMarket(majors[a]) && AtMarket(majors[b])) || Touch(majors[a], majors[b]) || AtSquare(majors[a], majors[b])) group[Root(a)] = Root(b);
        var by = new Dictionary<int, List<CityStreet>>();
        for (int k = 0; k < majors.Count; k++)
        {
            int r = Root(k);
            if (!by.TryGetValue(r, out var list)) by[r] = list = new List<CityStreet>();
            list.Add(majors[k]);
        }
        var groups = new List<List<CityStreet>>(by.Values);
        groups.Sort((x, y) => (x.Exists(AtMarket) ? 0 : 1).CompareTo(y.Exists(AtMarket) ? 0 : 1));
        return groups;
    }

    internal static void QuayRoad(CityWork w)
    {
        var plan = w.plan;
        if (plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + FrontWithin)) return;
        Link(w, plan.quay, () => plan.streets.Exists(s => s.rank == RoadRank.Major && s.way.Nearest(plan.quay, out _) <= s.way.halfWidth + FrontWithin), 4f);
    }

    internal static void Link(CityWork w, Vector2 from, System.Func<bool> done, float off = 0f)
    {
        var plan = w.plan;
        List<Vector2> nearest = null;
        float least = float.MaxValue;
        bool Keep(Vector2 p) => w.Inside(p, 1.6f) && w.Land(p, CityPlans.WetLowest);
        int groups = MajorGroups(plan).Count;
        foreach (var to in new CityForks.Joiner(plan).From(from, null, QuayRoadTries))
        {
            int before = plan.streets.Count;
            var dir = (to - from).sqrMagnitude > 1f ? (to - from).normalized : -plan.seaward;
            var line = CityWork.Line(from + dir * off, to);
            w.Street(line, CityStreetKind.Main, RoadRank.Major, null, Keep);
            if (done() && MajorGroups(plan).Count <= groups)
            {
                for (int k = before; k < plan.streets.Count; k++) w.joining.Add(plan.streets[k]);
                return;
            }
            for (int k = before; k < plan.streets.Count; k++)
            {
                float d = plan.streets[k].way.Nearest(from, out _);
                if (d >= least) continue;
                least = d;
                nearest = line;
            }
            while (plan.streets.Count > before) plan.streets.RemoveAt(plan.streets.Count - 1);
        }
        if (nearest != null) w.joining.UnionWith(w.Street(nearest, CityStreetKind.Main, RoadRank.Major, null, Keep));
    }

    internal static void JoinMajors(CityWork w)
    {
        var plan = w.plan;
        var groups = MajorGroups(plan);
        for (int g = 1; g < groups.Count; g++)
        {
            var joiner = new CityForks.Joiner(plan);
            var main = groups[0];
            bool atMarket = main.Exists(s => s.way.Nearest(plan.market, out _) <= plan.marketRadius + s.way.halfWidth + JoinWithin);
            Vector2 from = default, to = default;
            float most = float.MaxValue;
            foreach (var s in groups[g])
            {
                var line = CityStreetCrossings.Line(s);
                for (int k = 0; k < line.Count; k += JoinEvery)
                {
                    var p = line[k];
                    bool end = (p - line[0]).magnitude < CityForks.JoinEndClear || (p - line[line.Count - 1]).magnitude < CityForks.JoinEndClear;
                    foreach (var r in joiner.From(p, main.Contains, 1, atMarket))
                    {
                        float d = (r - p).magnitude;
                        if (d >= most || !end && !CityForks.Joiner.Square(line, p, r)) continue;
                        most = d;
                        from = p;
                        to = r;
                    }
                }
            }
            if (most < MajorJoinReach) w.joining.UnionWith(w.Street(CityWork.Line(from, to), CityStreetKind.Main, RoadRank.Major, null, p => w.Inside(p, 1.5f)));
        }
        groups = MajorGroups(plan);
        for (int g = 1; g < groups.Count; g++)
            foreach (var s in groups[g])
            {
                s.rank = RoadRank.Minor;
                s.way.halfWidth = w.Rules.minorHalf;
                s.main = false;
            }
    }

    internal static Vector2 NearestMajor(CityPlan plan, Vector2 at)
    {
        var best = plan.market;
        float most = float.MaxValue;
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major) continue;
            foreach (var p in s.way.points)
            {
                float d = (new Vector2(p.x, p.z) - at).sqrMagnitude;
                if (d < most)
                {
                    most = d;
                    best = new Vector2(p.x, p.z);
                }
            }
        }
        return best;
    }
}
