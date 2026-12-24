using System.Collections.Generic;
using UnityEngine;

// One mending of a city's streets where they meet (C84): a street taken off where it runs inside another, one that crosses another cut in two at it, each end laid again square onto the street it ends on or mitred with the one it meets end to end, for as many passes as move an end; then the ends that double back laid straight, and a small square over what is left.
internal sealed class CityMending
{
    const int EndPasses = 4;
    const float RankSlack = 0.5f, MitreBend = 100f, AlongEvery = 1f, AlongDegrees = 45f, AlongBeside = 3f;

    readonly CityWork w;
    readonly CityPlan plan;
    readonly CityJoins.Said said = new();
    readonly CityTakenGround taken;
    readonly Dictionary<CityStreet, (float length, int order)> asLaid = new();
    readonly List<(Vector2 at, float radius, string why)> stuck = new();

    public CityMending(CityWork w)
    {
        this.w = w;
        plan = w.plan;
        taken = new CityTakenGround(plan);
        for (int k = 0; k < plan.streets.Count; k++) asLaid[plan.streets[k]] = (plan.streets[k].Length, k);
    }

    public CityJoins.Said Mend()
    {
        foreach (var a in plan.streets.ToArray())
            if (CityStreetLines.Editable(a) && plan.streets.Contains(a)) OffAlongside(a);
        CutWhereTheyCross();
        for (int pass = 0; pass < EndPasses; pass++)
        {
            int before = said.relaid;
            stuck.Clear();
            said.left.Clear();
            said.kept = 0;
            said.already = 0;
            said.passes++;
            foreach (var a in plan.streets.ToArray())
                if (CityStreetLines.Editable(a))
                {
                    End(a, true);
                    End(a, false);
                }
            said.perPass.Add(said.relaid - before);
            if (said.relaid == before) break;
        }
        foreach (var a in plan.streets)
            if (CityStreetLines.Editable(a) && a.rank != RoadRank.Major) CityHooks.Unhook(w, a, said);
        CityJoins.Sweep(plan, said, stuck);
        return said;
    }

    bool Clear(List<Vector2> line, float from, float half)
    {
        float walked = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            var ab = line[k] - line[k - 1];
            float len = ab.magnitude;
            if (len < 1e-6f) continue;
            var side = new Vector2(ab.y, -ab.x) / len;
            for (float t = 0f; t <= len; t += CitySquareEnds.Sample * 2f)
                if (walked + t >= from && !ClearAcross(line[k - 1] + ab * (t / len), side, half)) return false;
            walked += len;
        }
        return true;
    }

    bool ClearAcross(Vector2 c, Vector2 side, float half)
    {
        if (w.H(c, out bool lake) < 0f || lake) return false;
        for (float o = -half; o <= half + 1e-3f; o += CitySquareEnds.Sample * 2f)
            if (taken.Hits(c + side * o, CityPlans.StreetClear)) return false;
        return true;
    }

    bool InAPlace(Vector2 p, float half) => (p - plan.market).magnitude <= plan.marketRadius + half || CityPlaces.PlaceAt(plan, p) != null;

    bool GivesWay(CityStreet a, CityStreet b)
    {
        if (!CityStreetLines.Editable(a) || a.rank == RoadRank.Major && b.rank == RoadRank.Major) return false;
        if (!CityStreetLines.Editable(b)) return true;
        if (a.rank != b.rank) return a.rank > b.rank;
        var (la, oa) = asLaid.TryGetValue(a, out var x) ? x : (a.Length, int.MaxValue);
        var (lb, ob) = asLaid.TryGetValue(b, out var y) ? y : (b.Length, int.MaxValue);
        return Mathf.Abs(la - lb) > 0.01f ? la < lb : oa >= ob;
    }

    CityStreet Piece(CityStreet of, List<Vector2> line)
    {
        var piece = new CityStreet { name = of.name, kind = of.kind, rank = of.rank, borrowed = true, way = CityStreetLines.Made(w, of, line) };
        if (asLaid.TryGetValue(of, out var f)) asLaid[piece] = f;
        return piece;
    }

    void OffAlongside(CityStreet a)
    {
        var (points, corner) = Sampled(CityStreetLines.Flat(a));
        var inside = new bool[points.Count];
        bool any = false;
        foreach (var b in plan.streets)
            if (b != a && CityStreetLines.Drawn(b) && GivesWay(a, b)) any |= MarkInside(inside, points, CityStreetCrossings.HalfOf(a), CityStreetLines.Flat(b), CityStreetCrossings.HalfOf(b));
        if (!any) return;
        var pieces = Outside(points, corner, inside, out float metres);
        pieces.RemoveAll(p => p.Count < 2 || CityStreetLines.Length(p) < CityPlans.LeastStreet);
        said.alongside++;
        said.alongsideMetres += metres;
        if (pieces.Count == 0)
        {
            w.Take(a);
            foreach (var p in plan.plots) if (p.street == a) p.street = NearestStreet(p.at);
            foreach (var p in plan.open) if (p.street == a) p.street = NearestStreet(p.at);
            return;
        }
        int at = plan.streets.IndexOf(a);
        for (int k = 1; k < pieces.Count; k++) plan.streets.Insert(at + k, Piece(a, pieces[k]));
        a.way = CityStreetLines.Made(w, a, pieces[0]);
    }

    static (List<Vector2> points, List<bool> corner) Sampled(List<Vector2> line)
    {
        var points = new List<Vector2> { line[0] };
        var corner = new List<bool> { true };
        for (int k = 1; k < line.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((line[k] - line[k - 1]).magnitude / AlongEvery));
            for (int j = 1; j <= n; j++)
            {
                points.Add(Vector2.Lerp(line[k - 1], line[k], j / (float)n));
                corner.Add(j == n);
            }
        }
        return (points, corner);
    }

    static bool MarkInside(bool[] inside, List<Vector2> points, float ha, List<Vector2> lb, float hb)
    {
        bool any = false;
        var box = new LineBox(lb);
        for (int k = 0; k < points.Count; k++)
        {
            if (inside[k] || box.Beyond(points[k], hb + ha + AlongBeside)) continue;
            float d = CityStreetCrossings.Nearest(lb, points[k], out int seg, out var foot);
            if (d > hb + ha + AlongBeside) continue;
            if ((foot - lb[0]).magnitude <= ha + hb || (foot - lb[lb.Count - 1]).magnitude <= ha + hb) continue;
            var dir = points[Mathf.Min(points.Count - 1, k + 1)] - points[Mathf.Max(0, k - 1)];
            float angle = Vector2.Angle(dir, lb[seg + 1] - lb[seg]);
            if (Mathf.Min(angle, 180f - angle) > AlongDegrees) continue;
            inside[k] = true;
            any = true;
        }
        return any;
    }

    static List<List<Vector2>> Outside(List<Vector2> points, List<bool> corner, bool[] inside, out float metres)
    {
        var pieces = new List<List<Vector2>>();
        var piece = new List<Vector2>();
        metres = 0f;
        for (int k = 0; k < points.Count; k++)
        {
            if (!inside[k])
            {
                if (corner[k] || k == 0 || inside[k - 1] || k == points.Count - 1 || inside[k + 1]) piece.Add(points[k]);
                continue;
            }
            if (k > 0) metres += (points[k] - points[k - 1]).magnitude;
            if (piece.Count > 0) pieces.Add(piece);
            piece = new List<Vector2>();
        }
        if (piece.Count > 0) pieces.Add(piece);
        return pieces;
    }

    CityStreet NearestStreet(Vector2 at)
    {
        CityStreet best = null;
        float least = float.MaxValue;
        foreach (var s in plan.streets)
        {
            if (!CityStreetLines.Drawn(s)) continue;
            float d = s.way.Nearest(at, out _);
            if (d >= least) continue;
            least = d;
            best = s;
        }
        return best;
    }

    void CutWhereTheyCross()
    {
        for (int i = 0; i < plan.streets.Count; i++)
        {
            var a = plan.streets[i];
            if (!CityStreetLines.Drawn(a)) continue;
            for (int j = 0; j < plan.streets.Count; j++)
            {
                var b = plan.streets[j];
                if (j == i || !CityStreetLines.Drawn(b) || !GivesWay(a, b)) continue;
                foreach (var (at, _) in CityStreetCrossings.Crossings(CityStreetLines.Flat(a), CityStreetLines.Flat(b)))
                    if (!InAPlace(at, a.way.halfWidth) && Split(a, b, at)) break;
            }
        }
    }

    bool Split(CityStreet a, CityStreet b, Vector2 at)
    {
        var la = CityStreetLines.Flat(a);
        CityStreetCrossings.Nearest(la, at, out int seg, out var foot);
        var first = la.GetRange(0, seg + 1);
        first.Add(foot);
        var second = new List<Vector2> { foot };
        second.AddRange(la.GetRange(seg + 1, la.Count - seg - 1));
        second.Reverse();
        var lb = CityStreetLines.Flat(b);
        if (!Half(a, first, b, lb, out var one) || !Half(a, second, b, lb, out var two) || one == null && two == null) return false;
        two?.Reverse();
        var other = one != null && two != null ? Piece(a, two) : null;
        CityStreetLines.Relay(w, a, one ?? two, said);
        if (other != null)
        {
            plan.streets.Insert(plan.streets.IndexOf(a) + 1, other);
            CityStreetLines.Mark(w, other);
        }
        said.split++;
        return true;
    }

    bool Half(CityStreet a, List<Vector2> line, CityStreet b, List<Vector2> lb, out List<Vector2> laid)
    {
        float ha = CityStreetCrossings.HalfOf(a), hb = CityStreetCrossings.HalfOf(b);
        laid = null;
        if (CityStreetLines.Length(line) <= hb + ha + CitySquareEnds.Least) return true;
        laid = CitySquareEnds.Onto(line, lb, ha, hb, Clear, out _);
        return laid != null;
    }

    void End(CityStreet a, bool start)
    {
        var la = CityStreetLines.Flat(a);
        if (la.Count < 2) return;
        if (start) la.Reverse();
        var e = la[la.Count - 1];
        if (InAPlace(e, a.way.halfWidth) || ReachesTheGreat(a, e)) return;
        var b = EndsOn(a, e);
        if (b == null) return;
        var lb = CityStreetLines.Flat(b);
        if (CitySquareEnds.Already(la, lb, CityStreetCrossings.HalfOf(b)))
        {
            said.already++;
            return;
        }
        bool atItsStart = MeetsAt(a, b, e, lb[0]), atItsEnd = !atItsStart && MeetsAt(a, b, e, lb[lb.Count - 1]);
        if (atItsEnd) lb.Reverse();
        if ((atItsStart || atItsEnd) && Vector2.Angle((la[la.Count - 1] - la[la.Count - 2]).normalized, (lb[1] - lb[0]).normalized) <= MitreBend)
        {
            if (Mitred(a, la, start, b, lb, atItsEnd, true) || Mitred(a, la, start, b, lb, atItsEnd, false)) said.mitres++;
            else Stuck(a, b, e, lb, "no room to mitre them");
            return;
        }
        if (atItsEnd) lb.Reverse();
        Squared(a, la, start, b, lb);
    }

    void Squared(CityStreet a, List<Vector2> la, bool start, CityStreet b, List<Vector2> lb)
    {
        float ha = CityStreetCrossings.HalfOf(a), hb = CityStreetCrossings.HalfOf(b);
        var laid = CitySquareEnds.Onto(la, lb, ha, hb, Clear, out bool across);
        if (laid == null)
        {
            Stuck(a, b, la[la.Count - 1], lb, CitySquareEnds.Blocked(la, lb, ha, hb) ? "a plot or the water in the way" : "no clear square way");
            return;
        }
        if (start) laid.Reverse();
        CityStreetLines.Relay(w, a, laid, said);
        if (across) said.across++;
        else said.stubs++;
    }

    bool ReachesTheGreat(CityStreet s, Vector2 end)
    {
        if (plan.great == null || s.rank != RoadRank.Major) return false;
        var front = plan.great.at + plan.great.front * (plan.great.depth * 0.5f);
        return (end - front).magnitude <= s.way.halfWidth + CityRoads.FrontWithin;
    }

    CityStreet EndsOn(CityStreet a, Vector2 e)
    {
        CityStreet best = null;
        float bestOff = float.MaxValue;
        foreach (var b in plan.streets)
        {
            if (b == a || !CityStreetLines.Drawn(b) || new LineBox(b.way.points).Beyond(e, CityStreetCrossings.HalfOf(b) + CityStreetSurface.GapReach)) continue;
            float off = CityStreetCrossings.Nearest(CityStreetLines.Flat(b), e, out _, out _) - CityStreetCrossings.HalfOf(b);
            if (off > CityStreetSurface.GapReach) continue;
            if (best != null && !(off < bestOff - RankSlack || off < bestOff + RankSlack && b.rank < best.rank || off < bestOff && b.rank == best.rank)) continue;
            bestOff = off;
            best = b;
        }
        return best;
    }

    bool MeetsAt(CityStreet a, CityStreet b, Vector2 e, Vector2 itsEnd) => (itsEnd - e).magnitude <= CityStreetCrossings.HalfOf(b) + CityStreetCrossings.HalfOf(a) && !Between(a, b, e, itsEnd);

    bool Between(CityStreet a, CityStreet b, Vector2 p, Vector2 q)
    {
        var mid = (p + q) * 0.5f;
        return plan.streets.Exists(c => c != a && c != b && CityStreetLines.Drawn(c) && c.way.Nearest(mid, out _) < CityStreetCrossings.HalfOf(c));
    }

    bool Mitred(CityStreet a, List<Vector2> la, bool aReversed, CityStreet b, List<Vector2> lb, bool bReversed, bool both)
    {
        var e = la[la.Count - 1];
        var m = (e + lb[0]) * 0.5f;
        var dA = (e - la[la.Count - 2]).normalized;
        var dB = (lb[1] - lb[0]).normalized;
        float bend = Vector2.Angle(dA, dB);
        if ((e - m).magnitude < 0.05f && bend < 1f) return true;
        both &= CityStreetLines.Editable(b) && b.rank >= a.rank;
        var mid = (dA + dB).sqrMagnitude > 1e-4f ? (dA + dB).normalized : dA;
        if (!both)
        {
            mid = dB;
            m = lb[0];
        }
        float h = Mathf.Max(CityStreetCrossings.HalfOf(a), CityStreetCrossings.HalfOf(b));
        float stub = h * Mathf.Tan(Mathf.Min(bend, 80f) * 0.5f * Mathf.Deg2Rad) + CitySquareEnds.StubPast;
        if (!ToTheMitre(a, la, m, -mid, stub, out var na)) return false;
        List<Vector2> nb = null;
        if (both)
        {
            var towards = new List<Vector2>(lb);
            towards.Reverse();
            if (!ToTheMitre(b, towards, m, mid, stub, out nb)) return false;
            if (!bReversed) nb.Reverse();
        }
        if (aReversed) na.Reverse();
        CityStreetLines.Relay(w, a, na, said);
        if (nb != null) CityStreetLines.Relay(w, b, nb, said);
        return true;
    }

    bool ToTheMitre(CityStreet s, List<Vector2> line, Vector2 m, Vector2 back, float stub, out List<Vector2> laid)
    {
        laid = CityStreetLines.CutFromEnd(line, stub * 2f + (line[line.Count - 1] - m).magnitude + CitySquareEnds.StubPast);
        laid.Add(m + back * stub);
        laid.Add(m);
        float half = CityStreetCrossings.HalfOf(s), length = CityStreetLines.Length(laid);
        return length >= half + CitySquareEnds.Least && Clear(laid, length - stub * 4f, half);
    }

    void Stuck(CityStreet a, CityStreet b, Vector2 e, List<Vector2> lb, string why)
    {
        said.kept++;
        string line = $"{CityStreetLines.Named(a)} at {e.x - plan.market.x:0},{e.y - plan.market.y:0} onto {CityStreetLines.Named(b)}: {why}";
        said.left.Add(line);
        float hb = CityStreetCrossings.HalfOf(b), ha = CityStreetCrossings.HalfOf(a);
        float d = CityStreetLines.Off(lb, e, out var foot, out var n);
        var edge = foot + n * Mathf.Min(d, hb);
        stuck.Add(((e + edge) * 0.5f, Mathf.Max(ha, hb) + (e - edge).magnitude * 0.5f + CityJoins.JointPad, line));
    }
}
