using System;
using System.Collections.Generic;
using UnityEngine;

// Rows of alike boxes laid as one (boards, rungs, shingles, courses of stone, a crate's slats): two boxes that lie the same way with the same section, end to end or side by side with no more than a tolerance's gap, become one box as long as every end of what it stands for lies within the tolerance of its faces, in the look most of it had.
public static class KitRows
{
    sealed class Row
    {
        public Vector3 at;
        public Quaternion turn;
        public Vector3 lo, hi, innerLo, innerHi;
        public Dictionary<string, float> looks = new();
        public KitSolid first;
        public int count = 1;
        public Vector3 boundLo, boundHi;

        public void Bound()
        {
            var c = at + turn * ((lo + hi) * 0.5f);
            var h = (hi - lo) * 0.5f;
            Vector3 x = turn * Vector3.right, y = turn * Vector3.up, z = turn * Vector3.forward;
            var e = new Vector3(Mathf.Abs(x.x) * h.x + Mathf.Abs(y.x) * h.y + Mathf.Abs(z.x) * h.z, Mathf.Abs(x.y) * h.x + Mathf.Abs(y.y) * h.y + Mathf.Abs(z.y) * h.z, Mathf.Abs(x.z) * h.x + Mathf.Abs(y.z) * h.y + Mathf.Abs(z.z) * h.z);
            boundLo = c - e;
            boundHi = c + e;
        }

        public float Volume => (hi.x - lo.x) * (hi.y - lo.y) * (hi.z - lo.z);
    }

    static string Plainly(string look) => KitMesh.Unworn(look);

    public static List<KitSolid> Merged(IReadOnlyList<KitSolid> boxes, float tolerance)
    {
        var rows = new List<Row>();
        foreach (var s in boxes)
        {
            var h = new Vector3(Mathf.Abs(s.size.x), Mathf.Abs(s.size.y), Mathf.Abs(s.size.z)) * 0.5f;
            var r = new Row { at = s.at, turn = s.turn, lo = -h, hi = h, innerLo = -h, innerHi = h, first = s };
            r.looks[s.look] = Mathf.Max(1e-6f, r.Volume);
            r.Bound();
            rows.Add(r);
        }
        for (int pass = 0; pass < 12; pass++)
        {
            rows.Sort((a, b) => a.boundLo.x != b.boundLo.x ? a.boundLo.x.CompareTo(b.boundLo.x) : a.boundLo.y != b.boundLo.y ? a.boundLo.y.CompareTo(b.boundLo.y) : a.boundLo.z.CompareTo(b.boundLo.z));
            bool any = false;
            var taken = new bool[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                if (taken[i]) continue;
                for (int j = i + 1; j < rows.Count && rows[j].boundLo.x <= rows[i].boundHi.x + 2f * tolerance; j++)
                {
                    if (taken[j] || !Reaches(rows[i], rows[j], 2f * tolerance)) continue;
                    if (!(rows[i].Volume >= rows[j].Volume ? Joined(rows[i], rows[j], tolerance) : Swapped(rows, i, j, tolerance))) continue;
                    taken[j] = true;
                    any = true;
                }
            }
            if (!any) break;
            var left = new List<Row>();
            for (int i = 0; i < rows.Count; i++)
                if (!taken[i]) left.Add(rows[i]);
            rows = left;
        }
        var made = new List<KitSolid>();
        foreach (var r in rows)
        {
            if (r.count == 1)
            {
                made.Add(r.first);
                continue;
            }
            string look = null;
            Vector3 lo = Vector3.Lerp(r.innerLo, r.lo, Outward), hi = Vector3.Max(lo + Vector3.one * 0.01f, Vector3.Lerp(r.innerHi, r.hi, Outward));
            foreach (var (l, v) in r.looks)
                if (look == null || v > r.looks[look] || v == r.looks[look] && string.CompareOrdinal(l, look) < 0) look = l;
            made.Add(new KitSolid(SolidShape.Box, look, r.first.part, r.at + r.turn * ((lo + hi) * 0.5f), hi - lo, r.turn, 0, 0f, BoneForm.Plain));
        }
        return made;
    }

    static bool Swapped(List<Row> rows, int i, int j, float tolerance)
    {
        if (!Joined(rows[j], rows[i], tolerance)) return false;
        rows[i] = rows[j];
        return true;
    }

    static bool Reaches(Row a, Row b, float gap) => a.boundLo.x <= b.boundHi.x + gap && b.boundLo.x <= a.boundHi.x + gap && a.boundLo.y <= b.boundHi.y + gap && b.boundLo.y <= a.boundHi.y + gap && a.boundLo.z <= b.boundHi.z + gap && b.boundLo.z <= a.boundHi.z + gap;

    static void In(Row b, Vector3 from, Quaternion frame, out Vector3 lo, out Vector3 hi, out Vector3 innerLo, out Vector3 innerHi)
    {
        var back = Quaternion.Inverse(frame);
        var by = back * b.turn;
        lo = hi = innerLo = innerHi = default;
        Vector3 x = by * Vector3.right, y = by * Vector3.up, z = by * Vector3.forward;
        var outerAt = back * (b.at + b.turn * ((b.lo + b.hi) * 0.5f) - from);
        var innerAt = back * (b.at + b.turn * ((b.innerLo + b.innerHi) * 0.5f) - from);
        Vector3 h = (b.hi - b.lo) * 0.5f, inner = Vector3.Max(Vector3.zero, (b.innerHi - b.innerLo) * 0.5f);
        for (int k = 0; k < 3; k++)
        {
            float sum = Mathf.Abs(x[k]) * h.x + Mathf.Abs(y[k]) * h.y + Mathf.Abs(z[k]) * h.z;
            float ax = Mathf.Abs(x[k]), ay = Mathf.Abs(y[k]), az = Mathf.Abs(z[k]), p = ax * inner.x, q = ay * inner.y, r = az * inner.z;
            float held = 2f * (ax >= ay && ax >= az ? p : ay >= az ? q : r) - p - q - r;
            lo[k] = outerAt[k] - sum;
            hi[k] = outerAt[k] + sum;
            innerLo[k] = innerAt[k] - held;
            innerHi[k] = innerAt[k] + held;
        }
    }

    static float Dot(Quaternion a, Quaternion b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

    static float Apart(Quaternion a, Quaternion b) => 2f * Mathf.Acos(Mathf.Min(1f, Mathf.Abs(Dot(a, b)))) * Mathf.Rad2Deg;

    static Quaternion Between(Quaternion a, Quaternion b)
    {
        float s = Dot(a, b) < 0f ? -1f : 1f, x = a.x + s * b.x, y = a.y + s * b.y, z = a.z + s * b.z, w = a.w + s * b.w, by = 1f / Mathf.Sqrt(x * x + y * y + z * z + w * w);
        return new Quaternion(x * by, y * by, z * by, w * by);
    }

    const float Striped = 2.6f, OfItsSection = 0.25f, Outward = 0.75f;

    static float Middle(Vector3 v)
    {
        float x = Mathf.Abs(v.x), y = Mathf.Abs(v.y), z = Mathf.Abs(v.z);
        return x + y + z - Mathf.Max(x, Mathf.Max(y, z)) - Mathf.Min(x, Mathf.Min(y, z));
    }

    const float Askew = 1f, MostAskew = 50f;

    static bool Joined(Row a, Row b, float tolerance)
    {
        bool alike = false, same = false;
        foreach (var l in a.looks.Keys)
            foreach (var m in b.looks.Keys)
            {
                alike |= Plainly(l) == Plainly(m);
                same |= l == m && a.looks.Count == 1 && b.looks.Count == 1;
            }
        if (!same && Mathf.Min(Middle(a.first.size), Middle(b.first.size)) > Striped * tolerance) return false;
        if (!alike) return false;
        if (Joined(a, b, a.turn, tolerance)) return true;
        var line = b.at + b.turn * ((b.lo + b.hi) * 0.5f) - a.at - a.turn * ((a.lo + a.hi) * 0.5f);
        float turned = Apart(a.turn, b.turn);
        if (turned < MostAskew && line.sqrMagnitude > 1e-6f)
        {
            Vector3 best = Vector3.zero;
            float most = 0f;
            foreach (var axis in new[] { a.turn * Vector3.right, a.turn * Vector3.up, a.turn * Vector3.forward })
                if (Mathf.Abs(Vector3.Dot(axis, line)) is var d && d > most) (best, most) = (Vector3.Dot(axis, line) < 0f ? -axis : axis, d);
            if (Joined(a, b, Quaternion.FromToRotation(best, line.normalized) * a.turn, tolerance)) return true;
        }
        return turned > Askew && turned < MostAskew && Joined(a, b, Between(a.turn, b.turn), tolerance);
    }

    static bool Joined(Row a, Row b, Quaternion frame, float tolerance)
    {
        In(a, a.at, frame, out var alo, out var ahi, out var ainLo, out var ainHi);
        In(b, a.at, frame, out var lo, out var hi, out var innerLo, out var innerHi);
        for (int along = 0; along < 3; along++)
        {
            bool fits = Mathf.Max(ainLo[along], innerLo[along]) - Mathf.Min(ainHi[along], innerHi[along]) <= 1.5f * tolerance;
            Vector3 l = Vector3.Min(alo, lo), g = Vector3.Max(ahi, hi), il = Vector3.Min(ainLo, innerLo), ig = Vector3.Max(ainHi, innerHi);
            for (int k = 0; k < 3 && fits; k++)
            {
                if (k == along) continue;
                il[k] = Mathf.Max(ainLo[k], innerLo[k]);
                ig[k] = Mathf.Min(ainHi[k], innerHi[k]);
                float slack = Mathf.Min(1.6f * tolerance, Mathf.Max(OfItsSection * Mathf.Min(ahi[k] - alo[k], hi[k] - lo[k]), 0.6f * tolerance));
                fits = il[k] - l[k] <= slack && g[k] - ig[k] <= slack;
            }
            if (!fits) continue;
            (a.turn, a.lo, a.hi, a.innerLo, a.innerHi) = (frame, l, g, il, ig);
            foreach (var (look, v) in b.looks) a.looks[look] = a.looks.TryGetValue(look, out float was) ? was + v : v;
            a.count += b.count;
            a.Bound();
            return true;
        }
        return false;
    }
}
