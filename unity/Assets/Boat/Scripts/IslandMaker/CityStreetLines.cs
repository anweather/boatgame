using System.Collections.Generic;
using UnityEngine;

// A street's line on the ground and a street laid on another line (C84): its points flat, so far from its end, cut short of it; the new line keeping the old one's heights where it lies on it and its grade where it does not, and marked as road.
public static class CityStreetLines
{
    internal static bool Editable(CityStreet s) => s.kind != CityStreetKind.Bridge && !s.cut && !s.island && s.way.points.Count >= 2;

    internal static bool Drawn(CityStreet s) => CityStreetCrossings.Drawn(s);

    internal static List<Vector2> Flat(CityStreet s)
    {
        var l = new List<Vector2>();
        foreach (var p in s.way.points)
            if (l.Count == 0 || (new Vector2(p.x, p.z) - l[l.Count - 1]).sqrMagnitude > 1e-6f) l.Add(new Vector2(p.x, p.z));
        return l;
    }

    internal static float Length(List<Vector2> l)
    {
        float sum = 0f;
        for (int k = 1; k < l.Count; k++) sum += (l[k] - l[k - 1]).magnitude;
        return sum;
    }

    internal static Vector2 AtFromEnd(List<Vector2> l, float back, out int index)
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

    internal static List<Vector2> CutFromEnd(List<Vector2> l, float back)
    {
        var p = AtFromEnd(l, back, out int k);
        var kept = l.GetRange(0, Mathf.Max(1, k));
        if ((kept[kept.Count - 1] - p).sqrMagnitude > 1e-6f) kept.Add(p);
        return kept;
    }

    internal static float Off(List<Vector2> b, Vector2 p, out Vector2 foot, out Vector2 normal)
    {
        float d = CityStreetCrossings.Nearest(b, p, out int seg, out foot);
        var along = (b[seg + 1] - b[seg]).normalized;
        normal = new Vector2(-along.y, along.x);
        if (Vector2.Dot(p - foot, normal) < 0f) normal = -normal;
        return d;
    }

    internal static string Named(CityStreet s) => $"{s.name ?? s.kind.ToString()} ({s.rank})";

    public const float OnTheOld = 0.05f;

    internal static Way Made(CityWork w, CityStreet like, List<Vector2> line)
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

    internal static void Relay(CityWork w, CityStreet s, List<Vector2> line, CityJoins.Said said)
    {
        var old = Flat(s);
        bool same = old.Count == line.Count;
        for (int k = 0; same && k < line.Count; k++) same = (old[k] - line[k]).sqrMagnitude < 1e-4f;
        if (same) return;
        s.way = Made(w, s, line);
        Mark(w, s);
        said.relaid++;
    }

    internal static void Mark(CityWork w, CityStreet s)
    {
        var pts = s.way.points;
        float half = s.way.halfWidth + CityPlans.StreetClear;
        for (int k = 1; k < pts.Count; k++) w.Mark(new Vector2(pts[k - 1].x, pts[k - 1].z), new Vector2(pts[k].x, pts[k].z), half, CityWork.Road, CityWork.Free);
    }
}
