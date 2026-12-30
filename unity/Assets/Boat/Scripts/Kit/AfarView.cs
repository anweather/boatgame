using System;
using System.Collections.Generic;
using UnityEngine;

// A look at a shape from one way, far off (#1766): which of its triangles each dot sees (Draw), and where on that triangle (Shares).
public sealed class AfarSolid
{
    public readonly List<Vector3> at = new();
    public readonly List<Vector2> on = new();
    public readonly List<int> triangles = new(), owner = new();

    public AfarSolid()
    {
    }

    public AfarSolid(AfarShape shape)
    {
        for (int f = 0; f < shape.faces.Count; f++)
        {
            var face = shape.faces[f];
            int first = at.Count;
            at.AddRange(face.at);
            on.AddRange(face.on);
            for (int i = 1; i + 1 < face.at.Length; i++)
            {
                triangles.Add(first);
                triangles.Add(first + i);
                triangles.Add(first + i + 1);
                owner.Add(f);
            }
        }
    }

    public (Vector3 a, Vector3 b, Vector3 c) Corners(int t) => (at[triangles[t]], at[triangles[t + 1]], at[triangles[t + 2]]);

    public int Nth(int t) => triangles[t + 1] - triangles[t] - 1;

    public Vector2 On(int t, Vector3 shares) => on[triangles[t]] * shares.x + on[triangles[t + 1]] * shares.y + on[triangles[t + 2]] * shares.z;
}

public readonly struct AfarTriangle
{
    readonly Vector2 p, q, r;
    public readonly float twice;

    public AfarTriangle(Vector2 p, Vector2 q, Vector2 r)
    {
        (this.p, this.q, this.r) = (p, q, r);
        twice = (q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y);
    }

    public (int x0, int x1, int y0, int y1) Within(int wide, int high)
    {
        static (int, int) Span(float a, float b, float c, int most) => (Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a, Mathf.Min(b, c)) - 0.5f)), Mathf.Min(most - 1, Mathf.FloorToInt(Mathf.Max(a, Mathf.Max(b, c)) - 0.5f)));
        var (x0, x1) = Span(p.x, q.x, r.x, wide);
        var (y0, y1) = Span(p.y, q.y, r.y, high);
        return (x0, x1, y0, y1);
    }

    public Vector3 Shares(int x, int y)
    {
        float dx = x + 0.5f - p.x, dy = y + 0.5f - p.y, v = (dx * (r.y - p.y) - (r.x - p.x) * dy) / twice, w = ((q.x - p.x) * dy - dx * (q.y - p.y)) / twice;
        return new Vector3(1f - v - w, v, w);
    }

    public static bool Holds(Vector3 shares) => shares.x >= 0f && shares.y >= 0f && shares.z >= 0f;
}

public sealed class AfarView
{
    public const int Nothing = -1;
    const float Edgewise = 1e-6f;

    public readonly int[] hit;
    readonly float[] deep;
    readonly int wide, high;

    public int Wide => wide;

    public int Count => wide * high;

    readonly Vector3 right, up, toward, middle;
    readonly float scale;

    public AfarView(Vector3 toward, Vector3 lo, Vector3 hi, int dots, AfarRoom room = null)
    {
        this.toward = toward;
        right = Vector3.Cross(Vector3.up, toward).normalized;
        up = Vector3.Cross(toward, right);
        middle = (lo + hi) * 0.5f;
        var half = (hi - lo) * 0.5f;
        float Reach(Vector3 way) => Mathf.Abs(way.x) * half.x + Mathf.Abs(way.y) * half.y + Mathf.Abs(way.z) * half.z;
        scale = dots / (2f * Mathf.Max(Reach(right), Reach(up)));
        wide = Mathf.CeilToInt(Reach(right) * 2f * scale) + 2;
        high = Mathf.CeilToInt(Reach(up) * 2f * scale) + 2;
        (hit, deep) = room?.looks.Look(Count) ?? (new int[Count], new float[Count]);
        for (int dot = 0; dot < Count; dot++) (hit[dot], deep[dot]) = (Nothing, float.MinValue);
    }

    public (float[] rows, float middle) Rows()
    {
        var rows = new float[high - 2];
        float sum = 0f, all = 0f;
        for (int y = 1; y < high - 1; y++)
            for (int x = 0; x < wide; x++)
            {
                if (hit[y * wide + x] == Nothing) continue;
                rows[y - 1] += 1f / scale;
                sum += x + 0.5f;
                all++;
            }
        return (rows, Vector3.Dot(middle, right) + (all > 0f ? sum / all - wide * 0.5f : 0f) / scale);
    }

    Vector3 On(Vector3 p)
    {
        var d = p - middle;
        return new Vector3(Vector3.Dot(d, right) * scale + wide * 0.5f, Vector3.Dot(d, up) * scale + high * 0.5f, Vector3.Dot(d, toward));
    }

    public Vector3 Shares(int dot, (Vector3 a, Vector3 b, Vector3 c) of) => new AfarTriangle(On(of.a), On(of.b), On(of.c)).Shares(dot % wide, dot / wide);

    public AfarView Draw(AfarSolid of)
    {
        for (int t = 0; t < of.triangles.Count; t += 3)
        {
            var (a, b, c) = of.Corners(t);
            Vector3 p = On(a), q = On(b), r = On(c);
            var flat = new AfarTriangle(p, q, r);
            if (flat.twice > Edgewise) Draw(flat, new Vector3(p.z, q.z, r.z), t);
        }
        return this;
    }

    Vector3[] seen = System.Array.Empty<Vector3>();

    public void Covers(AfarRoom of, int first, uint[] into)
    {
        if (seen.Length < of.at.Count) seen = new Vector3[of.at.Count * 2];
        for (int i = 0; i < of.at.Count; i++) seen[i] = On(of.at[i]);
        for (int t = 0; t < of.triangles.Count; t += 3)
        {
            Vector3 p = seen[of.triangles[t]], q = seen[of.triangles[t + 1]], r = seen[of.triangles[t + 2]];
            if ((q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y) <= Edgewise) continue;
            int from = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(p.y, Mathf.Min(q.y, r.y)) - 0.5f)), to = Mathf.Min(high - 1, Mathf.FloorToInt(Mathf.Max(p.y, Mathf.Max(q.y, r.y)) - 0.5f));
            for (int y = from; y <= to; y++)
            {
                float left = float.MaxValue, right = float.MinValue, up = y + 0.5f;
                Crossed(p, q, up, ref left, ref right);
                Crossed(q, r, up, ref left, ref right);
                Crossed(r, p, up, ref left, ref right);
                if (left > right) continue;
                int row = first + y * wide;
                AfarDots.Lay(into, row + Mathf.Max(0, Mathf.CeilToInt(left - 0.5f)), row + Mathf.Min(wide - 1, Mathf.FloorToInt(right - 0.5f)));
            }
        }
    }

    static void Crossed(Vector3 a, Vector3 b, float y, ref float left, ref float right)
    {
        if (a.y > y == b.y > y) return;
        float x = a.x + (b.x - a.x) * ((y - a.y) / (b.y - a.y));
        if (x < left) left = x;
        if (x > right) right = x;
    }

    void Draw(AfarTriangle flat, Vector3 depths, int t)
    {
        var (x0, x1, y0, y1) = flat.Within(wide, high);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var shares = flat.Shares(x, y);
                float d = Vector3.Dot(shares, depths);
                if (!AfarTriangle.Holds(shares) || d <= deep[y * wide + x]) continue;
                deep[y * wide + x] = d;
                hit[y * wide + x] = t;
            }
    }
}
