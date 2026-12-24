using System.Collections.Generic;
using UnityEngine;

// The streets that end on a city's squares (C126): cut at the square's edge, raised to its top, and the plots of one cut away moved to the piece left nearest.
public static class CitySquareStreets
{
    public const string CornerSign = "street corner";
    public const float LeastPiece = 2f;

    public static int Cut(CityWork w)
    {
        var plan = w.plan;
        var discs = CitySquares.Discs(plan);
        if (discs.Count == 0) return 0;
        int cut = 0;
        for (int i = 0; i < plan.streets.Count; i++)
        {
            var s = plan.streets[i];
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2 || plan.waterfront.Exists(e => e.street == s)) continue;
            var pieces = Outside(s.way.points, discs);
            if (pieces == null) continue;
            if (!s.island) Apart(pieces, s.way.halfWidth);
            plan.streets.RemoveAt(i);
            var made = new List<CityStreet>();
            foreach (var piece in pieces)
            {
                var way = new Way { kind = s.way.kind, halfWidth = s.way.halfWidth, grade = s.way.grade, steps = s.way.steps, laid = s.way.laid, hinterland = s.way.hinterland };
                way.points.AddRange(piece);
                way.Seal();
                made.Add(new CityStreet { name = s.name, kind = s.kind, rank = s.rank, way = way, cut = s.cut, island = s.island, borrowed = s.borrowed, level = s.level });
            }
            if (s.island)
                foreach (var m in made) w.islandWays[m.way] = w.islandWays.TryGetValue(s.way, out var whole) ? whole : s.way;
            plan.streets.InsertRange(i, made);
            Moved(w, s, made);
            i += made.Count - 1;
            cut++;
        }
        return cut;
    }

    public static int Raised(CityWork w)
    {
        int raised = 0;
        float line = CityShore.Line(w.shape, w.plan);
        foreach (var (piece, whole) in w.islandWays)
        {
            var before = new List<Vector3>(whole.points);
            bool moved = false;
            for (int k = 0; k < whole.points.Count; k++)
            {
                var p = whole.points[k];
                if (p.y < line && CitySquares.OnADisc(w.plan, new Vector2(p.x, p.z), 0f))
                {
                    whole.points[k] = p = new Vector3(p.x, line, p.z);
                    moved = true;
                }
                foreach (var q in piece.points)
                    if ((q.x - p.x) * (q.x - p.x) + (q.z - p.z) * (q.z - p.z) < 1e-6f && q.y > p.y)
                    {
                        whole.points[k] = new Vector3(p.x, q.y, p.z);
                        moved = true;
                    }
            }
            if (!moved) continue;
            w.shape.beds.Hold(whole, before);
            raised++;
        }
        return raised;
    }

    static void Moved(CityWork w, CityStreet from, List<CityStreet> to)
    {
        var plan = w.plan;
        CityStreet Nearest(Vector2 p)
        {
            CityStreet best = null;
            float least = float.MaxValue;
            foreach (var s in to)
            {
                float d = s.way.Nearest(p, out _);
                if (d < least)
                {
                    least = d;
                    best = s;
                }
            }
            return best;
        }
        foreach (var p in plan.plots)
            if (p.street == from) p.street = Nearest(p.at);
        foreach (var p in plan.open)
            if (p.street == from) p.street = Nearest(p.at);
        foreach (var t in plan.stairs)
            if (t.street == from) t.street = Nearest(new Vector2(t.foot.x, t.foot.z));
        foreach (var t in plan.cutBack)
            if (t.street == from) t.street = Nearest(new Vector2(t.foot.x, t.foot.z));
        if (plan.wall != null)
        {
            foreach (var g in plan.wall.gates)
            {
                if (g.street == from) g.street = Nearest(g.at);
                int at = g.streets.IndexOf(from);
                if (at >= 0) g.streets[at] = Nearest(g.at);
            }
            if (plan.wall.landGate == from) plan.wall.landGate = Nearest(CityLines.Mid(from));
        }
        if (w.joining.Remove(from)) foreach (var s in to) w.joining.Add(s);
        if (from.name == null || from.borrowed || !CityWords.Signed(from)) return;
        var ends = new[] { CityStreetEnds.End(from, true), CityStreetEnds.End(from, false) };
        plan.signs.RemoveAll(g => g.on == CornerSign && g.words == from.name && System.Array.Exists(ends, e => (g.at - e).sqrMagnitude < 1e-6f));
        foreach (var s in to)
            foreach (bool first in new[] { true, false }) plan.signs.Add(new CitySign { on = CornerSign, at = CityStreetEnds.End(s, first), facing = Vector2.up, words = s.name });
    }

    static List<List<Vector3>> Outside(List<Vector3> points, List<(Vector2 at, float radius)> discs)
    {
        bool In(Vector2 p)
        {
            foreach (var (at, r) in discs)
                if ((p - at).sqrMagnitude < r * r) return true;
            return false;
        }
        var pieces = new List<List<Vector3>>();
        var piece = new List<Vector3>();
        bool touched = false;
        void Close()
        {
            if (piece.Count >= 2 && Flat(piece) >= LeastPiece) pieces.Add(piece);
            piece = new List<Vector3>();
        }
        for (int k = 1; k < points.Count; k++)
        {
            var a = points[k - 1];
            var b = points[k];
            var a2 = new Vector2(a.x, a.z);
            var b2 = new Vector2(b.x, b.z);
            var ts = new List<float> { 0f, 1f };
            foreach (var (at, r) in discs)
                foreach (float t in Crossings(a2, b2, at, r)) ts.Add(t);
            ts.Sort();
            for (int j = 1; j < ts.Count; j++)
            {
                float t0 = ts[j - 1], t1 = ts[j];
                if (t1 - t0 < 1e-5f) continue;
                if (In(Vector2.Lerp(a2, b2, (t0 + t1) * 0.5f)))
                {
                    touched = true;
                    Close();
                    continue;
                }
                var p0 = Vector3.Lerp(a, b, t0);
                if (piece.Count == 0 || (piece[piece.Count - 1] - p0).sqrMagnitude > 1e-8f) piece.Add(p0);
                piece.Add(Vector3.Lerp(a, b, t1));
            }
        }
        Close();
        return touched ? pieces : null;
    }

    static void Apart(List<List<Vector3>> pieces, float half)
    {
        for (int i = pieces.Count - 1; i >= 0; i--)
            for (int j = 0; j < pieces.Count; j++)
            {
                if (j == i || Flat(pieces[i]) > Flat(pieces[j])) continue;
                if (!OnOneAnother(pieces[i], pieces[j], half)) continue;
                pieces.RemoveAt(i);
                break;
            }
    }

    static bool OnOneAnother(List<Vector3> piece, List<Vector3> other, float half)
    {
        var line = other.ConvertAll(p => new Vector2(p.x, p.z));
        var first = new Vector2(piece[0].x, piece[0].z);
        var last = new Vector2(piece[piece.Count - 1].x, piece[piece.Count - 1].z);
        foreach (var p in piece)
        {
            var q = new Vector2(p.x, p.z);
            if ((q - first).magnitude < CitySquares.ApartFromEnds || (q - last).magnitude < CitySquares.ApartFromEnds) continue;
            if (CityStreetCrossings.Nearest(line, q, out _, out _) < 2f * half) return true;
        }
        return false;
    }

    static float Flat(List<Vector3> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
        return sum;
    }

    static IEnumerable<float> Crossings(Vector2 a, Vector2 b, Vector2 c, float r)
    {
        var d = b - a;
        var f = a - c;
        float qa = Vector2.Dot(d, d), qb = 2f * Vector2.Dot(f, d), qc = Vector2.Dot(f, f) - r * r;
        if (qa < 1e-8f) yield break;
        float disc = qb * qb - 4f * qa * qc;
        if (disc <= 0f) yield break;
        float root = Mathf.Sqrt(disc);
        float t0 = (-qb - root) / (2f * qa), t1 = (-qb + root) / (2f * qa);
        if (t0 > 0f && t0 < 1f) yield return t0;
        if (t1 > 0f && t1 < 1f) yield return t1;
    }
}
