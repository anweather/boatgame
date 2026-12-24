using System.Collections.Generic;
using UnityEngine;

// Where a city's streets meet, one surface (C84, the user: "the roads just all kind of overlap and clip"): run once the streets are named, before the signs. First a street of lower rank (or the shorter of one rank) is taken off where it runs inside another (Alongside: its edge within AlongBeside of the other's, at under AlongDegrees to it, where no house could stand between them, away from the other's ends), its pieces of LeastStreet or more kept; then a street that crosses another is cut in two at it, each half ending on the other's edge (Split, the lower rank cut, never a street cut into the ground or an island's own path); a street's end on another (or within GapReach short of it) is laid again to end on that street's edge, square to it: near square already, by a short stub square to it (Stub); at a slant, from where it stands clear of that street straight across to its edge (Across); two streets that meet end to end end on one mitred line (Mitre). A new line is kept only if it keeps StreetClear off every plot and stays over the sea; where none is, and over what CityStreetSurface still finds (a sliver, a crossing, a gap, a patch of street on street, in balls up to JointMost across), a small square is laid (a CityArea of kind Joint, or LaneJoint where two lanes meet), in up to SweepPasses passes. Said says what was done and why each square was laid.
public static class CityJoins
{
    public const string Joint = "joint", LaneJoint = "lane joint";
    public const int SweepPasses = 3, EndPasses = 4;
    public const float RankSlack = 0.5f;

    public static bool IsJoint(CityArea a) => a.kind == Joint || a.kind == LaneJoint || CityPlaces.IsPlace(a);
    public const float Sample = 0.25f, StubPast = 0.5f, AcrossClear = 1f, AcrossMost = 30f, NearSquare = 30f, MitreBend = 100f, JointPad = 1.5f, JointMost = 12f, Least = 2f, BucketSize = 16f;

    public sealed class Said
    {
        public int alongside, split, stubs, across, mitres, joints, kept, already, passes, relaid, unhooked, cornersIn, cornersLeft;
        public float alongsideMetres;
        public readonly List<string> left = new(), squares = new();
        public readonly List<int> perPass = new();

        public override string ToString() => $"{alongside} streets taken off where they ran inside another ({alongsideMetres:0} m), {split} crossings cut in two, {stubs} ends squared by a stub, {across} laid across square, {mitres} ends mitred, {joints} squares laid, {already} square already, {kept} left as they were, the ends in {passes} passes ({string.Join(", ", perPass)} laid again), {unhooked} ends that doubled back laid straight";
    }

    sealed class Rects
    {
        readonly Dictionary<(int, int), List<(Vector2 at, Vector2 front, float w, float d)>> cells = new();

        public void Add(Vector2 at, Vector2 front, float w, float d)
        {
            float r = 0.5f * Mathf.Sqrt(w * w + d * d);
            for (int i = Mathf.FloorToInt((at.x - r) / BucketSize); i <= Mathf.FloorToInt((at.x + r) / BucketSize); i++)
                for (int j = Mathf.FloorToInt((at.y - r) / BucketSize); j <= Mathf.FloorToInt((at.y + r) / BucketSize); j++)
                {
                    if (!cells.TryGetValue((i, j), out var l)) cells[(i, j)] = l = new();
                    l.Add((at, front, w, d));
                }
        }

        public bool Hits(Vector2 p, float pad)
        {
            int i0 = Mathf.FloorToInt((p.x - pad) / BucketSize), i1 = Mathf.FloorToInt((p.x + pad) / BucketSize);
            int j0 = Mathf.FloorToInt((p.y - pad) / BucketSize), j1 = Mathf.FloorToInt((p.y + pad) / BucketSize);
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    if (!cells.TryGetValue((i, j), out var l)) continue;
                    foreach (var (at, front, w, d) in l)
                    {
                        var o = p - at;
                        var side = new Vector2(front.y, -front.x);
                        if (Mathf.Abs(Vector2.Dot(o, side)) <= w * 0.5f + pad && Mathf.Abs(Vector2.Dot(o, front)) <= d * 0.5f + pad) return true;
                    }
                }
            return false;
        }
    }

    static bool ReachesTheGreat(CityPlan plan, CityStreet s, Vector2 end)
    {
        if (plan.great == null || s.rank != RoadRank.Major) return false;
        var front = plan.great.at + plan.great.front * (plan.great.depth * 0.5f);
        return (end - front).magnitude <= s.way.halfWidth + CityRoads.FrontWithin;
    }

    static bool Editable(CityStreet s) => s.kind != CityStreetKind.Bridge && !s.cut && !s.island && s.way.points.Count >= 2;

    static bool Drawn(CityStreet s) => CityStreetSurface.Drawn(s);

    static List<Vector2> Flat(CityStreet s)
    {
        var l = new List<Vector2>();
        foreach (var p in s.way.points)
            if (l.Count == 0 || (new Vector2(p.x, p.z) - l[l.Count - 1]).sqrMagnitude > 1e-6f) l.Add(new Vector2(p.x, p.z));
        return l;
    }

    static float Length(List<Vector2> l)
    {
        float sum = 0f;
        for (int k = 1; k < l.Count; k++) sum += (l[k] - l[k - 1]).magnitude;
        return sum;
    }

    static Vector2 AtFromEnd(List<Vector2> l, float back, out int index)
    {
        for (int k = l.Count - 1; k > 0; k--)
        {
            float seg = (l[k] - l[k - 1]).magnitude;
            if (back <= seg)
            {
                index = k;
                return Vector2.Lerp(l[k], l[k - 1], seg > 1e-6f ? back / seg : 0f);
            }
            back -= seg;
        }
        index = 0;
        return l[0];
    }

    static List<Vector2> CutFromEnd(List<Vector2> l, float back)
    {
        var p = AtFromEnd(l, back, out int k);
        var kept = l.GetRange(0, Mathf.Max(1, k));
        if ((kept[kept.Count - 1] - p).sqrMagnitude > 1e-6f) kept.Add(p);
        return kept;
    }

    static float Off(List<Vector2> b, Vector2 p, out Vector2 foot, out Vector2 normal)
    {
        float d = CityStreetSurface.Nearest(b, p, out int seg, out foot);
        var along = (b[seg + 1] - b[seg]).normalized;
        normal = new Vector2(-along.y, along.x);
        if (Vector2.Dot(p - foot, normal) < 0f) normal = -normal;
        return d;
    }

    public static Said Mend(CityWork w)
    {
        var plan = w.plan;
        var said = new Said();
        var rects = new Rects();
        foreach (var p in plan.plots) rects.Add(p.at, p.front, p.width, p.depth);
        foreach (var p in plan.open) rects.Add(p.at, p.front, p.width, p.depth);
        foreach (var a in plan.areas)
            if (a.width > 0f && a.depth > 0f) rects.Add(a.at, a.front, a.width, a.depth);
        bool Clear(List<Vector2> line, float from, float half)
        {
            float walked = 0f;
            for (int k = 1; k < line.Count; k++)
            {
                var a = line[k - 1];
                var ab = line[k] - a;
                float len = ab.magnitude;
                if (len < 1e-6f) continue;
                var side = new Vector2(ab.y, -ab.x) / len;
                for (float t = 0f; t <= len; t += Sample * 2f)
                {
                    if (walked + t < from) continue;
                    var c = a + ab * (t / len);
                    if (w.H(c, out bool lake) < 0f || lake) return false;
                    for (float o = -half; o <= half + 1e-3f; o += Sample * 2f)
                        if (rects.Hits(c + side * o, CityPlans.StreetClear)) return false;
                }
                walked += len;
            }
            return true;
        }
        bool InMarket(Vector2 p, float half) => (p - plan.market).magnitude <= plan.marketRadius + half || CityPlaces.PlaceAt(plan, p) != null;

        var first = new Dictionary<CityStreet, (float length, int order)>();
        for (int k = 0; k < plan.streets.Count; k++) first[plan.streets[k]] = (plan.streets[k].Length, k);
        foreach (var a in new List<CityStreet>(plan.streets))
            if (Editable(a) && plan.streets.Contains(a)) Alongside(w, a, said, first);

        for (int i = 0; i < plan.streets.Count; i++)
        {
            var a = plan.streets[i];
            if (!Drawn(a)) continue;
            for (int j = 0; j < plan.streets.Count; j++)
            {
                if (j == i) continue;
                var b = plan.streets[j];
                if (!Drawn(b)) continue;
                var cut = Cutter(a, b, first);
                if (cut != a || a.rank == RoadRank.Major && b.rank == RoadRank.Major) continue;
                var la = Flat(a);
                var lb = Flat(b);
                foreach (var (at, _) in CityStreetSurface.Crossings(la, lb))
                {
                    if (InMarket(at, a.way.halfWidth)) continue;
                    if (Split(w, a, b, at, Clear, said, first)) { la = Flat(a); break; }
                }
            }
        }

        var stuck = new List<(Vector2 at, float radius, string why)>();
        void Ends()
        {
            foreach (var a in new List<CityStreet>(plan.streets))
            {
                if (!Editable(a)) continue;
                for (int end = 0; end < 2; end++)
                {
                    var la = Flat(a);
                    if (la.Count < 2) break;
                    if (end == 0) la.Reverse();
                    var e = la[la.Count - 1];
                    if (InMarket(e, a.way.halfWidth) || ReachesTheGreat(plan, a, e)) continue;
                    CityStreet best = null;
                    float bestOff = float.MaxValue;
                    foreach (var b in plan.streets)
                    {
                        if (b == a || !Drawn(b) || new LineBox(b.way.points).Beyond(e, CityStreetSurface.HalfOf(b) + CityStreetSurface.GapReach)) continue;
                        float off = CityStreetSurface.Nearest(Flat(b), e, out _, out _) - CityStreetSurface.HalfOf(b);
                        if (off > CityStreetSurface.GapReach) continue;
                        bool nearer = off < bestOff - RankSlack || off < bestOff + RankSlack && best != null && b.rank < best.rank || off < bestOff && best != null && b.rank == best.rank;
                        if (best == null || nearer) { bestOff = off; best = b; }
                    }
                    if (best == null) continue;
                    var lb = Flat(best);
                    if (Already(la, lb, CityStreetSurface.HalfOf(best))) { said.already++; continue; }
                    bool atItsEnd = false, atItsStart = false;
                    if ((lb[0] - e).magnitude <= CityStreetSurface.HalfOf(best) + CityStreetSurface.HalfOf(a) && !Between(plan, a, best, e, lb[0])) atItsStart = true;
                    else if ((lb[lb.Count - 1] - e).magnitude <= CityStreetSurface.HalfOf(best) + CityStreetSurface.HalfOf(a) && !Between(plan, a, best, e, lb[lb.Count - 1])) atItsEnd = true;
                    List<Vector2> made = null;
                    if (atItsStart || atItsEnd)
                    {
                        if (atItsEnd) lb.Reverse();
                        var dA = (la[la.Count - 1] - la[la.Count - 2]).normalized;
                        var dB = (lb[1] - lb[0]).normalized;
                        if (Vector2.Angle(dA, dB) <= MitreBend)
                        {
                            if (Mitre(w, said, a, la, end == 0, best, lb, atItsEnd, Clear) || Mitre(w, said, a, la, end == 0, best, lb, atItsEnd, Clear, false)) said.mitres++;
                            else Stuck(plan, said, stuck, a, best, e, lb, "no room to mitre them");
                            continue;
                        }
                        if (atItsEnd) lb.Reverse();
                    }
                    made = Onto(la, lb, CityStreetSurface.HalfOf(a), CityStreetSurface.HalfOf(best), Clear, out bool across);
                    if (made == null)
                    {
                        Stuck(plan, said, stuck, a, best, e, lb, Blocked(la, lb, CityStreetSurface.HalfOf(a), CityStreetSurface.HalfOf(best)) ? "a plot or the water in the way" : "no clear square way");
                        continue;
                    }
                    if (end == 0) made.Reverse();
                    Relay(w, a, made, said);
                    if (across) said.across++;
                    else said.stubs++;
                }
            }
        }

        for (int pass = 0; pass < EndPasses; pass++)
        {
            int changed = said.relaid;
            stuck.Clear();
            said.left.Clear();
            said.kept = 0;
            said.already = 0;
            said.passes++;
            Ends();
            said.perPass.Add(said.relaid - changed);
            if (said.relaid == changed) break;
        }
        foreach (var a in plan.streets)
            if (Editable(a) && a.rank != RoadRank.Major) Unhook(w, a, said);
        Sweep(plan, said, stuck);
        return said;
    }

    public static void Sweep(CityPlan plan, Said said, List<(Vector2 at, float radius, string why)> stuck = null)
    {
        int Grown = 0;
        int before = -1;
        void Lay(Vector2 at, float radius, string kind, string why)
        {
            var near = plan.areas.Find(a => IsJoint(a) && (a.at - at).magnitude < a.radius && (a.at - at).magnitude + radius <= JointMost);
            if (near != null)
            {
                float grown = Mathf.Max(near.radius, (at - near.at).magnitude + radius);
                if (grown > near.radius + 0.01f) Grown++;
                near.radius = grown;
                return;
            }
            plan.areas.Add(new CityArea { kind = kind, at = at, radius = radius });
            said.joints++;
            said.squares.Add($"at {at.x - plan.market.x:0},{at.y - plan.market.y:0}, {radius:0.0} m: {why}");
        }
        if (stuck != null)
            foreach (var (at, radius, why) in stuck) Lay(at, radius, Joint, why);
        for (int pass = 0; pass < SweepPasses && said.joints + Grown != before; pass++)
        {
            before = said.joints + Grown;
            var surface = new CityStreetSurface(plan);
            foreach (var m in surface.meetings)
            {
                bool sliver = m.degrees < CityStreetSurface.SquareLeast && !m.squared && !m.ends;
                bool crossing = !m.end && !m.squared;
                if (!sliver && !crossing) continue;
                Lay(m.at, CityStreetSurface.HalfOf(m.street) + CityStreetSurface.HalfOf(m.other) + JointPad, m.street.rank == RoadRank.Lane && m.other.rank == RoadRank.Lane ? LaneJoint : Joint, $"{Named(m.street)} {(m.end ? "ends on" : "crosses")} {Named(m.other)} at {m.degrees:0} degrees");
            }
            foreach (var g in surface.gaps) Lay(g.at, CityStreetSurface.HalfOf(g.street) + g.metres + JointPad, g.street.rank == RoadRank.Lane ? LaneJoint : Joint, $"{Named(g.street)} ends {g.metres:0.0} m short");
            var cells = surface.OverlapCells();
            var used = new bool[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                if (used[i]) continue;
                var group = new List<Vector2> { cells[i] };
                used[i] = true;
                for (int g = 0; g < group.Count; g++)
                    for (int j = 0; j < cells.Count; j++)
                        if (!used[j] && (cells[j] - group[g]).sqrMagnitude <= CityStreetSurface.Cell * CityStreetSurface.Cell * 2.1f) { used[j] = true; group.Add(cells[j]); }
                foreach (var ball in Balls(group, JointMost - JointPad))
                {
                    var mid = Vector2.zero;
                    foreach (var c in ball) mid += c;
                    mid /= ball.Count;
                    float r = 0f;
                    foreach (var c in ball) r = Mathf.Max(r, (c - mid).magnitude);
                    Lay(mid, r + JointPad, Joint, $"{ball.Count * CityStreetSurface.Cell * CityStreetSurface.Cell:0.0} m2 of two streets on one another");
                }
            }
        }
    }

    static List<List<Vector2>> Balls(List<Vector2> cells, float most)
    {
        var balls = new List<List<Vector2>>();
        var left = new List<Vector2>(cells);
        while (left.Count > 0)
        {
            var seed = left[0];
            var ball = left.FindAll(c => (c - seed).magnitude <= most * 0.5f);
            left.RemoveAll(c => (c - seed).magnitude <= most * 0.5f);
            balls.Add(ball);
        }
        return balls;
    }

    static void Stuck(CityPlan plan, Said said, List<(Vector2, float, string)> stuck, CityStreet a, CityStreet b, Vector2 e, List<Vector2> lb, string why)
    {
        said.kept++;
        string said1 = $"{Named(a)} at {e.x - plan.market.x:0},{e.y - plan.market.y:0} onto {Named(b)}: {why}";
        said.left.Add(said1);
        float hb = CityStreetSurface.HalfOf(b), ha = CityStreetSurface.HalfOf(a);
        float d = Off(lb, e, out var foot, out var n);
        var edge = foot + n * Mathf.Min(d, hb);
        stuck.Add(((e + edge) * 0.5f, Mathf.Max(ha, hb) + (e - edge).magnitude * 0.5f + JointPad, said1));
    }

    static string Named(CityStreet s) => $"{s.name ?? s.kind.ToString()} ({s.rank})";

    static bool Blocked(List<Vector2> la, List<Vector2> lb, float ha, float hb) => Onto(la, lb, ha, hb, (_, _, _) => true, out _) != null;

    static bool Between(CityPlan plan, CityStreet a, CityStreet b, Vector2 p, Vector2 q)
    {
        var mid = (p + q) * 0.5f;
        foreach (var c in plan.streets)
            if (c != a && c != b && Drawn(c) && c.way.Nearest(mid, out _) < CityStreetSurface.HalfOf(c)) return true;
        return false;
    }

    static bool Already(List<Vector2> la, List<Vector2> lb, float hb)
    {
        var e = la[la.Count - 1];
        var dA = (e - la[la.Count - 2]).normalized;
        if ((lb[0] - e).magnitude < 0.05f && Vector2.Angle(dA, lb[1] - lb[0]) < 1f) return true;
        if ((lb[lb.Count - 1] - e).magnitude < 0.05f && Vector2.Angle(dA, lb[lb.Count - 2] - lb[lb.Count - 1]) < 1f) return true;
        float d = Off(lb, e, out _, out var n);
        return Mathf.Abs(d - hb) < 0.05f && Vector2.Angle(dA, -n) < 1f;
    }

    public const float AlongEvery = 1f, AlongDegrees = 45f, AlongBeside = 3f;

    static void Alongside(CityWork w, CityStreet a, Said said, Dictionary<CityStreet, (float length, int order)> firsts)
    {
        var plan = w.plan;
        var la = Flat(a);
        var pts = new List<Vector2> { la[0] };
        var vertex = new List<bool> { true };
        for (int k = 1; k < la.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((la[k] - la[k - 1]).magnitude / AlongEvery));
            for (int j = 1; j <= n; j++)
            {
                pts.Add(Vector2.Lerp(la[k - 1], la[k], j / (float)n));
                vertex.Add(j == n);
            }
        }
        var inside = new bool[pts.Count];
        bool any = false;
        float ha = CityStreetSurface.HalfOf(a);
        foreach (var b in plan.streets)
        {
            if (b == a || !Drawn(b) || Cutter(a, b, firsts) != a || a.rank == RoadRank.Major && b.rank == RoadRank.Major) continue;
            var lb = Flat(b);
            float hb = CityStreetSurface.HalfOf(b);
            var box = new LineBox(lb);
            for (int k = 0; k < pts.Count; k++)
            {
                if (inside[k] || box.Beyond(pts[k], hb + ha + AlongBeside)) continue;
                float d = CityStreetSurface.Nearest(lb, pts[k], out int seg, out var foot);
                if (d > hb + ha + AlongBeside) continue;
                if ((foot - lb[0]).magnitude <= ha + hb || (foot - lb[lb.Count - 1]).magnitude <= ha + hb) continue;
                var dir = pts[Mathf.Min(pts.Count - 1, k + 1)] - pts[Mathf.Max(0, k - 1)];
                float angle = Vector2.Angle(dir, lb[seg + 1] - lb[seg]);
                if (Mathf.Min(angle, 180f - angle) > AlongDegrees) continue;
                inside[k] = true;
                any = true;
            }
        }
        if (!any) return;
        var pieces = new List<List<Vector2>>();
        var piece = new List<Vector2>();
        float taken = 0f;
        for (int k = 0; k < pts.Count; k++)
        {
            if (!inside[k])
            {
                bool edge = k == 0 || inside[k - 1] || k == pts.Count - 1 || inside[k + 1];
                if (vertex[k] || edge) piece.Add(pts[k]);
                continue;
            }
            if (k > 0) taken += (pts[k] - pts[k - 1]).magnitude;
            if (piece.Count > 0) pieces.Add(piece);
            piece = new List<Vector2>();
        }
        if (piece.Count > 0) pieces.Add(piece);
        pieces.RemoveAll(p => p.Count < 2 || Length(p) < CityPlans.LeastStreet);
        said.alongside++;
        said.alongsideMetres += taken;
        var made = new List<CityStreet>();
        if (pieces.Count == 0) w.Take(a);
        else
        {
            int at = plan.streets.IndexOf(a);
            for (int k = 1; k < pieces.Count; k++)
            {
                var other = new CityStreet { name = a.name, kind = a.kind, rank = a.rank, borrowed = true, way = Made(w, a, pieces[k]) };
                plan.streets.Insert(at + k, other);
                if (firsts.TryGetValue(a, out var f)) firsts[other] = f;
                made.Add(other);
            }
            a.way = Made(w, a, pieces[0]);
            made.Insert(0, a);
        }
        if (made.Count > 0) return;
        foreach (var p in plan.plots) if (p.street == a) p.street = NearestOf(plan, p.at, made);
        foreach (var p in plan.open) if (p.street == a) p.street = NearestOf(plan, p.at, made);
    }

    static CityStreet NearestOf(CityPlan plan, Vector2 at, List<CityStreet> first)
    {
        CityStreet best = null;
        float bd = float.MaxValue;
        foreach (var s in first.Count > 0 ? first : plan.streets)
        {
            if (!Drawn(s)) continue;
            float d = s.way.Nearest(at, out _);
            if (d < bd) { bd = d; best = s; }
        }
        return best;
    }

    static readonly Dictionary<CityStreet, (float length, int order)> NoneFirst = new();

    static CityStreet Cutter(CityStreet a, CityStreet b, Dictionary<CityStreet, (float length, int order)> firsts = null)
    {
        bool ea = Editable(a), eb = Editable(b);
        if (!ea && !eb) return null;
        if (!eb) return a;
        if (!ea) return b;
        if (a.rank != b.rank) return a.rank > b.rank ? a : b;
        firsts ??= NoneFirst;
        (float length, int order) fa = firsts.TryGetValue(a, out var x) ? x : (a.Length, int.MaxValue);
        (float length, int order) fb = firsts.TryGetValue(b, out var y) ? y : (b.Length, int.MaxValue);
        if (Mathf.Abs(fa.length - fb.length) > 0.01f) return fa.length < fb.length ? a : b;
        return fa.order >= fb.order ? a : b;
    }

    static bool Split(CityWork w, CityStreet a, CityStreet b, Vector2 at, System.Func<List<Vector2>, float, float, bool> clear, Said said, Dictionary<CityStreet, (float length, int order)> firsts)
    {
        var la = Flat(a);
        CityStreetSurface.Nearest(la, at, out int seg, out var foot);
        var first = la.GetRange(0, seg + 1);
        first.Add(foot);
        var second = new List<Vector2> { foot };
        second.AddRange(la.GetRange(seg + 1, la.Count - seg - 1));
        var lb = Flat(b);
        float ha = CityStreetSurface.HalfOf(a), hb = CityStreetSurface.HalfOf(b);
        List<Vector2> one = null, two = null;
        bool keepOne = Length(first) > hb + ha + Least, keepTwo = Length(second) > hb + ha + Least;
        if (keepOne)
        {
            one = Onto(first, lb, ha, hb, clear, out _);
            if (one == null) return false;
        }
        if (keepTwo)
        {
            second.Reverse();
            two = Onto(second, lb, ha, hb, clear, out _);
            if (two == null) return false;
            two.Reverse();
        }
        if (one == null && two == null) return false;
        var plan = w.plan;
        if (one != null && two != null)
        {
            var other = new CityStreet { name = a.name, kind = a.kind, rank = a.rank, borrowed = true, way = Made(w, a, two) };
            Relay(w, a, one, said);
            plan.streets.Insert(plan.streets.IndexOf(a) + 1, other);
            if (firsts.TryGetValue(a, out var f)) firsts[other] = f;
            Mark(w, other);
        }
        else Relay(w, a, one ?? two, said);
        said.split++;
        return true;
    }

    static List<Vector2> Onto(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear, out bool across)
    {
        across = false;
        var made = Stub(la, lb, ha, hb, clear);
        if (made != null) return made;
        across = true;
        return Across(la, lb, ha, hb, clear);
    }

    static List<Vector2> Stub(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear)
    {
        var e = la[la.Count - 1];
        float d = Off(lb, e, out _, out _);
        List<Vector2> line;
        if (d > hb)
        {
            var dir = (la[la.Count - 1] - la[la.Count - 2]).normalized;
            line = new List<Vector2>(la);
            var p = e;
            for (float t = Sample; t <= CityStreetSurface.GapReach + ha * 2f; t += Sample)
            {
                p = e + dir * t;
                if (Off(lb, p, out _, out _) <= hb) break;
            }
            if (Off(lb, p, out _, out _) > hb + Sample) return null;
            line.Add(p);
        }
        else
        {
            float back = 0f, total = Length(la);
            while (back < total && Off(lb, AtFromEnd(la, back, out _), out _, out _) < hb) back += Sample;
            if (back >= total) return null;
            line = CutFromEnd(la, back);
            if (line.Count < 2) return null;
        }
        var x = line[line.Count - 1];
        Off(lb, x, out var fx, out var n);
        var into = (line[line.Count - 1] - line[line.Count - 2]).normalized;
        float off = Vector2.Angle(into, -n);
        if (off > NearSquare) return null;
        x = fx + n * hb;
        line[line.Count - 1] = x;
        float stub = ha * Mathf.Tan(off * Mathf.Deg2Rad) + StubPast;
        if (off < 1f) return Length(line) >= ha + Least && clear(line, Length(line) - stub * 2f - ha, ha) ? line : null;
        var cutBack = CutFromEnd(line, stub * 2f + StubPast);
        cutBack.Add(x + n * stub);
        cutBack.Add(x);
        if (Length(cutBack) < ha + Least) return null;
        return clear(cutBack, Length(cutBack) - stub * 3f - StubPast * 2f, ha) ? cutBack : null;
    }

    static List<Vector2> Across(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear)
    {
        float need = hb + ha + AcrossClear, back = 0f, most = Mathf.Min(Length(la), AcrossMost);
        while (back < most && Off(lb, AtFromEnd(la, back, out _), out _, out _) < need) back += Sample;
        if (back >= most - Sample) return null;
        var kept = CutFromEnd(la, back);
        var pk = kept[kept.Count - 1];
        Off(lb, pk, out var fp, out var np);
        var x = fp + np * hb;
        kept.Add(x);
        if (Length(kept) < ha + Least) return null;
        return clear(kept, Length(kept) - (pk - x).magnitude - ha * 2f, ha) ? kept : null;
    }

    static bool Mitre(CityWork w, Said said, CityStreet a, List<Vector2> la, bool aReversed, CityStreet b, List<Vector2> lb, bool bReversed, System.Func<List<Vector2>, float, float, bool> clear, bool both = true)
    {
        var m = (la[la.Count - 1] + lb[0]) * 0.5f;
        var dA = (la[la.Count - 1] - la[la.Count - 2]).normalized;
        var dB = (lb[1] - lb[0]).normalized;
        float bend = Vector2.Angle(dA, dB);
        var mid = (dA + dB).sqrMagnitude > 1e-4f ? (dA + dB).normalized : dA;
        float h = Mathf.Max(CityStreetSurface.HalfOf(a), CityStreetSurface.HalfOf(b));
        float stub = h * Mathf.Tan(Mathf.Min(bend, 80f) * 0.5f * Mathf.Deg2Rad) + StubPast;
        if ((la[la.Count - 1] - m).magnitude < 0.05f && bend < 1f) return true;
        bool bEditable = both && Editable(b) && b.rank >= a.rank;
        if (!bEditable)
        {
            mid = dB;
            m = lb[0];
        }
        var na = CutFromEnd(la, stub * 2f + (la[la.Count - 1] - m).magnitude + StubPast);
        na.Add(m - mid * stub);
        na.Add(m);
        if (Length(na) < CityStreetSurface.HalfOf(a) + Least || !clear(na, Length(na) - stub * 4f, CityStreetSurface.HalfOf(a))) return false;
        List<Vector2> nb = null;
        if (bEditable)
        {
            var rb = new List<Vector2>(lb);
            rb.Reverse();
            nb = CutFromEnd(rb, stub * 2f + (lb[0] - m).magnitude + StubPast);
            nb.Add(m + mid * stub);
            nb.Add(m);
            if (Length(nb) < CityStreetSurface.HalfOf(b) + Least || !clear(nb, Length(nb) - stub * 4f, CityStreetSurface.HalfOf(b))) return false;
            nb.Reverse();
            if (bReversed) nb.Reverse();
        }
        if (aReversed) na.Reverse();
        Relay(w, a, na, said);
        if (nb != null) Relay(w, b, nb, said);
        return true;
    }

    public const float OnTheOld = 0.05f;

    static Way Made(CityWork w, CityStreet like, List<Vector2> line)
    {
        var old = like.way;
        var way = new Way { kind = old.kind, halfWidth = old.halfWidth, grade = old.grade, steps = old.steps, laid = old.laid };
        var made = new bool[line.Count];
        for (int k = 0; k < line.Count; k++)
        {
            old.Nearest(line[k], out float y);
            made[k] = !old.points.Exists(q => (new Vector2(q.x, q.z) - line[k]).sqrMagnitude < OnTheOld * OnTheOld);
            way.points.Add(new Vector3(line[k].x, y, line[k].y));
        }
        var pts = way.points;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < pts.Count; i++)
            {
                int k = pass == 0 ? i : pts.Count - 1 - i, from = pass == 0 ? k - 1 : k + 1;
                if (!made[k] || from < 0 || from >= pts.Count) continue;
                float most = old.grade * new Vector2(pts[k].x - pts[from].x, pts[k].z - pts[from].z).magnitude;
                pts[k] = new Vector3(pts[k].x, Mathf.Clamp(pts[k].y, pts[from].y - most, pts[from].y + most), pts[k].z);
            }
        if (w.afloat)
            for (int k = 0; k < pts.Count; k++) pts[k] = new Vector3(pts[k].x, CityPlans.Freeboard, pts[k].z);
        way.Seal();
        return way;
    }

    public const float HookBack = 120f, HookReach = 20f, GateHookBack = 90f, GateWithin = 40f, HookSteepest = 2f;

    public static bool Hooked(List<Vector2> l, int corner, float most = HookBack) => corner >= 1 && corner + 1 < l.Count && Vector2.Angle(l[corner] - l[corner - 1], l[corner + 1] - l[corner]) > most;

    public static int HookNearAnEnd(List<Vector2> l, List<Vector2> gates = null)
    {
        float Most(Vector2 at)
        {
            if (gates == null) return HookBack;
            foreach (var g in gates)
                if ((g - at).magnitude <= GateWithin) return GateHookBack;
            return 180f;
        }
        float walked = 0f;
        for (int k = 1; k + 1 < l.Count && (k == 1 || walked <= HookReach); k++)
        {
            walked += (l[k] - l[k - 1]).magnitude;
            if (Hooked(l, k, Most(l[k]))) return k;
        }
        walked = 0f;
        for (int k = l.Count - 2; k >= 1 && (k == l.Count - 2 || walked <= HookReach); k--)
        {
            walked += (l[k + 1] - l[k]).magnitude;
            if (Hooked(l, k, Most(l[k]))) return k;
        }
        return -1;
    }

    public static void Unhook(CityWork w)
    {
        var said = w.plan.joins ?? new Said();
        var gates = new List<Vector2>();
        if (w.plan.wall != null) foreach (var g in w.plan.wall.gates) gates.Add(g.at);
        foreach (var a in new List<CityStreet>(w.plan.streets))
        {
            if (!Editable(a) || a.rank == RoadRank.Major) continue;
            if (LoopsByAGate(a, gates) && ServesNothing(w.plan, a)) TakeOff(w, a, said);
            else Unhook(w, a, said, gates);
        }
    }

    static bool LoopsByAGate(CityStreet s, List<Vector2> gates)
    {
        var line = Flat(s);
        return line.Count > 2 && (line[0] - line[^1]).magnitude <= s.way.halfWidth && gates.Exists(g => line.Exists(p => (g - p).magnitude <= GateWithin));
    }

    static bool ServesNothing(CityPlan plan, CityStreet s)
    {
        if (plan.plots.Exists(p => p.street == s || CityKnits.FrontsOnly(plan, p, s)) || plan.open.Exists(p => p.street == s)) return false;
        var mouth = Flat(s)[0];
        return !plan.streets.Exists(o => o != s && o.kind != CityStreetKind.Bridge && Flat(o) is var l && (EndsUpIt(l[0]) || EndsUpIt(l[^1])));

        bool EndsUpIt(Vector2 end) => (end - mouth).magnitude > CityRoads.JoinWithin && s.way.Nearest(end, out _) <= s.way.halfWidth + StubPast;
    }

    static void TakeOff(CityWork w, CityStreet s, Said said)
    {
        var line = Flat(s);
        w.Take(s);
        w.plan.signs.RemoveAll(sign => sign.on == "street corner" && sign.words == s.name && ((sign.at - line[0]).magnitude < 1f || (sign.at - line[^1]).magnitude < 1f));
        said.unhooked++;
    }

    static void Unhook(CityWork w, CityStreet s, Said said, List<Vector2> gates = null)
    {
        var line = Flat(s);
        bool changed = false;
        float most = CityLayouts.GradeOf(s.rank) * HookSteepest;
        for (int k; line.Count > 2 && (k = HookNearAnEnd(line, gates)) >= 0; changed = true)
        {
            var a = line[k - 1];
            var b = line[k + 1];
            float run = (b - a).magnitude;
            if (run > 1e-3f && Mathf.Abs(w.H(b, out _) - w.H(a, out _)) / run > most) break;
            var taken = new List<Vector2>(line);
            taken.RemoveAt(k);
            if (!LeavesAFrontless(w.plan, s, line, taken))
            {
                line = taken;
                continue;
            }
            var cut = EndsAtTheCorner(line, k);
            if (cut.Count < 2 || LeavesAFrontless(w.plan, s, line, cut)) break;
            line = cut;
        }
        if (!changed) return;
        said.unhooked++;
        Relay(w, s, line, said);
    }

    static List<Vector2> EndsAtTheCorner(List<Vector2> line, int corner)
    {
        bool nearerTheEnd = Length(line.GetRange(corner, line.Count - corner)) <= Length(line.GetRange(0, corner + 1));
        return nearerTheEnd ? line.GetRange(0, corner + 1) : line.GetRange(corner, line.Count - corner);
    }

    static bool LeavesAFrontless(CityPlan plan, CityStreet s, List<Vector2> was, List<Vector2> now)
    {
        float reach = s.way.halfWidth + CityRoads.FrontWithin;
        foreach (var p in plan.plots)
        {
            if (p.type.floating || p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) continue;
            var front = p.at + p.front * (p.depth * 0.5f);
            if (CityStreetSurface.Nearest(was, front, out _, out _) > reach || CityStreetSurface.Nearest(now, front, out _, out _) <= reach) continue;
            if (!plan.streets.Exists(o => o != s && o.way.Nearest(front, out _) <= o.way.halfWidth + CityRoads.FrontWithin)) return true;
        }
        return false;
    }

    static void Relay(CityWork w, CityStreet s, List<Vector2> line, Said said)
    {
        var old = Flat(s);
        bool same = old.Count == line.Count;
        for (int k = 0; same && k < line.Count; k++) same = (old[k] - line[k]).sqrMagnitude < 1e-4f;
        if (same) return;
        s.way = Made(w, s, line);
        Mark(w, s);
        said.relaid++;
    }

    static void Mark(CityWork w, CityStreet s)
    {
        var pts = s.way.points;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half, CityWork.Road, CityWork.Free);
    }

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
            if (!Editable(a)) continue;
            var la = Flat(a);
            for (int k = 1; k + 1 < la.Count; k++)
                if (Comes(la, k, wall)) found.Add(new Corner { first = a, line = la, joint = k, at = la[k] });
            for (int bi = ai + 1; bi < plan.streets.Count; bi++)
            {
                var b = plan.streets[bi];
                if (!Editable(b) || b.rank != a.rank) continue;
                var lb = Flat(b);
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
        var said = plan.joins ??= new Said();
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

    static bool CutInside(CityWork w, Corner c, Said said)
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
                var was = Flat(c.first);
                if ((was[was.Count - 1] - c.at).sqrMagnitude > 0.25f) first.Reverse();
                var wasB = Flat(c.second);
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
            if (o == c.first || o == c.second || !Editable(o)) continue;
            var lo = Flat(o);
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
                if (degrees < MeetAngle) squares.Add((meet, CityStreetSurface.HalfOf(o) + CityStreetSurface.HalfOf(c.first) + JointPad, o.rank == RoadRank.Lane && c.first.rank == RoadRank.Lane ? LaneJoint : Joint, $"{Named(o)} ends on {Named(c.first)} at {degrees:0} degrees, where the corner outside the wall was cut inside it"));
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

    static void RelayKeepingSigns(CityWork w, CityStreet s, List<Vector2> line, Said said)
    {
        var start = CityStreetEnds.End(s, true);
        var end = CityStreetEnds.End(s, false);
        Relay(w, s, line, said);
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
