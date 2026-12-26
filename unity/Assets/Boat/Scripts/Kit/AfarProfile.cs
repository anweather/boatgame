using System;
using System.Collections.Generic;
using UnityEngine;

// How far some of a building's triangles reach at every height within a slice of it (#477), and the few heights that keep that outline best (Rings), from which a shell is laid (Shell): an arch, a dome, a gable or a tower each in its own few bands.
public sealed class AfarProfile
{
    public const int Rows = 28, MostBands = 7, Bins = 20;
    const float Chamfer = 0.29f, Thin = 0.04f, LeastHigh = 0.25f;

    readonly struct Reach
    {
        public readonly float x0, x1, z0, z1;

        public Reach(float x0, float x1, float z0, float z1) => (this.x0, this.x1, this.z0, this.z1) = (x0, x1, z0, z1);

        public bool None => x0 > x1;

        public static Reach Nothing => new(float.MaxValue, float.MinValue, float.MaxValue, float.MinValue);

        public Reach With(Vector3 p) => new(Mathf.Min(x0, p.x), Mathf.Max(x1, p.x), Mathf.Min(z0, p.z), Mathf.Max(z1, p.z));

        public Reach With(Reach o) => new(Mathf.Min(x0, o.x0), Mathf.Max(x1, o.x1), Mathf.Min(z0, o.z0), Mathf.Max(z1, o.z1));

        public static Reach Between(Reach a, Reach b, float t) => new(Mathf.Lerp(a.x0, b.x0, t), Mathf.Lerp(a.x1, b.x1, t), Mathf.Lerp(a.z0, b.z0, t), Mathf.Lerp(a.z1, b.z1, t));

        public float Off(Reach o) => Mathf.Abs(x0 - o.x0) + Mathf.Abs(x1 - o.x1) + Mathf.Abs(z0 - o.z0) + Mathf.Abs(z1 - o.z1);
    }

    public sealed class Levels
    {
        readonly Reach[,] across = new Reach[Rows + 1, Bins], along = new Reach[Rows + 1, Bins];
        readonly float step;
        readonly Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;

        public Levels(AfarSolid solid, List<int> triangles)
        {
            foreach (int t in triangles)
            {
                var (a, b, c) = solid.Corners(t);
                lo = Vector3.Min(lo, Vector3.Min(a, Vector3.Min(b, c)));
                hi = Vector3.Max(hi, Vector3.Max(a, Vector3.Max(b, c)));
            }
            step = Mathf.Max(1e-4f, (hi.y - lo.y) / Rows);
            for (int row = 0; row <= Rows; row++)
                for (int bin = 0; bin < Bins; bin++) across[row, bin] = along[row, bin] = Reach.Nothing;
            foreach (int t in triangles)
            {
                var (a, b, c) = solid.Corners(t);
                int from = Mathf.Max(0, Mathf.CeilToInt((Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - lo.y) / step - Thin)), to = Mathf.Min(Rows, Mathf.FloorToInt((Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - lo.y) / step + Thin));
                for (int row = from; row <= to; row++) Cut(row, a, b, c);
            }
        }

        void Cut(int row, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 p = default, q = default;
            int found = 0;
            Edge(a, b);
            Edge(b, c);
            Edge(c, a);
            if (found > 0) Laid(row, p, q);

            void Edge(Vector3 from, Vector3 to)
            {
                float y = lo.y + row * step, down = Mathf.Min(from.y, to.y), up = Mathf.Max(from.y, to.y);
                if (y < down - step * Thin || y > up + step * Thin) return;
                bool level = up - down < step * Thin;
                if (level) Laid(row, from, to);
                var at = level ? from : from + (to - from) * ((y - from.y) / (to.y - from.y));
                if (found++ == 0) p = q = at;
                else if ((at - p).sqrMagnitude > (q - p).sqrMagnitude) q = at;
            }
        }

        void Laid(int row, Vector3 p, Vector3 q)
        {
            Laid(across, row, p, q, 0);
            Laid(along, row, p, q, 2);
        }

        void Laid(Reach[,] into, int row, Vector3 p, Vector3 q, int c)
        {
            if (p[c] > q[c]) (p, q) = (q, p);
            float wide = Mathf.Max(1e-4f, hi[c] - lo[c]) / Bins, way = q[c] - p[c];
            int from = Mathf.Clamp((int)((p[c] - lo[c]) / wide), 0, Bins - 1), to = Mathf.Clamp((int)((q[c] - lo[c]) / wide), 0, Bins - 1);
            if (from == to)
            {
                into[row, from] = into[row, from].With(p).With(q);
                return;
            }
            for (int bin = from; bin <= to; bin++)
            {
                float left = lo[c] + bin * wide;
                into[row, bin] = into[row, bin].With(p + (q - p) * Mathf.Clamp01((left - p[c]) / way)).With(p + (q - p) * Mathf.Clamp01((left + wide - p[c]) / way));
            }
        }

        public IEnumerable<AfarProfile> Within(bool cutAcross, int first, int last)
        {
            if (hi.y - lo.y < LeastHigh) yield break;
            var rows = new Reach[Rows + 1];
            for (int row = 0; row <= Rows; row++)
            {
                rows[row] = Reach.Nothing;
                for (int bin = first; bin < last; bin++) rows[row] = rows[row].With((cutAcross ? across : along)[row, bin]);
            }
            for (int from = 0; from < rows.Length;)
            {
                int to = from;
                while (to < rows.Length && !rows[to].None) to++;
                if (to - from >= 2) yield return new AfarProfile(rows[from..to], lo.y + from * step, step);
                from = Mathf.Max(to, from) + 1;
            }
        }
    }

    readonly Reach[] rows;
    readonly float foot, step;
    int[,] came;
    float[,] least;

    AfarProfile(Reach[] rows, float foot, float step) => (this.rows, this.foot, this.step) = (rows, foot, step);

    void Weighed()
    {
        int n = rows.Length;
        least = new float[MostBands + 1, n];
        came = new int[MostBands + 1, n];
        for (int k = 0; k <= MostBands; k++)
            for (int j = 0; j < n; j++) least[k, j] = k == 0 && j == 0 ? 0f : float.MaxValue;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++) Weigh(i, j, Off(i, j));
    }

    void Weigh(int i, int j, float off)
    {
        for (int k = 1; k <= MostBands; k++)
            if (least[k - 1, i] < float.MaxValue && least[k - 1, i] + off < least[k, j]) (least[k, j], came[k, j]) = (least[k - 1, i] + off, i);
    }

    int[] Rings(int bands)
    {
        if (least == null) Weighed();
        int n = rows.Length, used = bands;
        for (int k = bands; k > 0; k--)
            if (least[k, n - 1] <= least[used, n - 1]) used = k;
        var rings = new int[used + 1];
        for (int k = used, at = n - 1; k >= 0; at = came[k, at], k--) rings[k] = at;
        return rings;
    }

    float Off(int i, int j)
    {
        float off = 0f;
        for (int k = i + 1; k < j; k++) off += Reach.Between(rows[i], rows[j], (k - i) / (float)(j - i)).Off(rows[k]);
        return off;
    }

    static Vector3[] Ring(Reach r, float y, bool eight)
    {
        if (!eight) return new[] { new Vector3(r.x1, y, r.z1), new Vector3(r.x1, y, r.z0), new Vector3(r.x0, y, r.z0), new Vector3(r.x0, y, r.z1) };
        float w = (r.x1 - r.x0) * Chamfer, d = (r.z1 - r.z0) * Chamfer;
        return new[]
        {
            new Vector3(r.x1 - w, y, r.z1), new Vector3(r.x1, y, r.z1 - d), new Vector3(r.x1, y, r.z0 + d), new Vector3(r.x1 - w, y, r.z0),
            new Vector3(r.x0 + w, y, r.z0), new Vector3(r.x0, y, r.z0 + d), new Vector3(r.x0, y, r.z1 - d), new Vector3(r.x0 + w, y, r.z1),
        };
    }

    public AfarShape Shell(int bands, bool eight, float dots)
    {
        var rings = Rings(Mathf.Min(bands, rows.Length - 1));
        var at = Array.ConvertAll(rings, r => Ring(rows[r], foot + r * step, eight));
        var s = new AfarShape(dots);
        s.Round(at[0].Length, rings.Length - 1, (i, j) => at[j][i], AfarShape.Hard);
        var top = rows[rings[^1]];
        if (Mathf.Min(top.x1 - top.x0, top.z1 - top.z0) > Thin) s.Add(AfarShape.Hard, at[^1]);
        return s;
    }
}
