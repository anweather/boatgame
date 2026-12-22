// An island's shore read from its outline (#1207): the waterline traced off a field (land above 0), walked at even steps with the land on its left, how far each place on it stands out from the chord across its neighbours (points out, bays in), and the shore a boat meets on each whole bearing from the middle.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShoreKind
{
    Straight,
    Point,
    Bay,
}

public sealed class Shore
{
    public const float PointFrom = 0.06f;

    public readonly List<Vector2> line;
    public readonly float step, scale, length;
    public readonly float[] stand;
    public readonly int[] onBearing;
    public readonly float meanStand;

    public Shore(Func<Vector2, float> land, float reach, float grid, float scale)
    {
        line = Resampled(Longest(Trace(land, reach, grid)), grid);
        step = grid;
        length = line.Count * grid;
        this.scale = scale;
        int k = Mathf.Max(2, Mathf.RoundToInt(scale / step));
        stand = new float[line.Count];
        float sum = 0f;
        for (int i = 0; i < line.Count; i++)
        {
            var a = line[Wrap(i - k)];
            var b = line[Wrap(i + k)];
            var along = (b - a).normalized;
            var off = line[i] - a;
            stand[i] = -(along.x * off.y - along.y * off.x) / scale;
            sum += stand[i];
        }
        meanStand = sum / line.Count;
        for (int i = 0; i < line.Count; i++) stand[i] -= meanStand;
        onBearing = new int[360];
        var far = new float[360];
        for (int b = 0; b < 360; b++)
        {
            onBearing[b] = -1;
            far[b] = -1f;
        }
        for (int i = 0; i < line.Count; i++)
        {
            int b = Mathf.FloorToInt(IslandShape.Bearing(line[i])) % 360;
            float r = line[i].magnitude;
            if (r > far[b])
            {
                far[b] = r;
                onBearing[b] = i;
            }
        }
        for (int b = 0; b < 360; b++)
            if (onBearing[b] < 0)
                for (int d = 1; d < 180; d++)
                {
                    int l = onBearing[(b + 360 - d) % 360], r = onBearing[(b + d) % 360];
                    if (far[(b + 360 - d) % 360] >= 0f) { onBearing[b] = l; break; }
                    if (far[(b + d) % 360] >= 0f) { onBearing[b] = r; break; }
                }
    }

    public int Wrap(int i) => ((i % line.Count) + line.Count) % line.Count;

    public ShoreKind KindAt(int i) => stand[i] > PointFrom ? ShoreKind.Point : stand[i] < -PointFrom ? ShoreKind.Bay : ShoreKind.Straight;

    public ShoreKind KindOnBearing(float bearing) => KindAt(onBearing[Mathf.FloorToInt(Mathf.Repeat(bearing, 360f)) % 360]);

    public float StandOnBearing(float bearing)
    {
        float b = Mathf.Repeat(bearing, 360f);
        int lo = Mathf.FloorToInt(b) % 360, hi = (lo + 1) % 360;
        return Mathf.Lerp(stand[onBearing[lo]], stand[onBearing[hi]], b - Mathf.Floor(b));
    }

    static List<List<Vector2>> Trace(Func<Vector2, float> land, float reach, float grid)
    {
        int n = Mathf.CeilToInt(2f * reach / grid) + 1;
        var v = new float[n * n];
        Vector2 At(int i, int j) => new Vector2(-reach + i * grid, -reach + j * grid);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) v[j * n + i] = land(At(i, j));
        var links = new Dictionary<long, List<long>>();
        var points = new Dictionary<long, Vector2>();
        long H(int i, int j) => ((long)j * n + i) * 2;
        long V(int i, int j) => ((long)j * n + i) * 2 + 1;
        Vector2 Cut(int i0, int j0, int i1, int j1)
        {
            float a = v[j0 * n + i0], b = v[j1 * n + i1];
            float t = a / (a - b);
            return Vector2.Lerp(At(i0, j0), At(i1, j1), t);
        }
        void Link(long a, long b)
        {
            if (!links.TryGetValue(a, out var la)) links[a] = la = new List<long>();
            if (!links.TryGetValue(b, out var lb)) links[b] = lb = new List<long>();
            la.Add(b);
            lb.Add(a);
        }
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                bool a = v[j * n + i] > 0f, b = v[j * n + i + 1] > 0f, c = v[(j + 1) * n + i + 1] > 0f, d = v[(j + 1) * n + i] > 0f;
                var cuts = new List<long>();
                if (a != b) { cuts.Add(H(i, j)); points[H(i, j)] = Cut(i, j, i + 1, j); }
                if (b != c) { cuts.Add(V(i + 1, j)); points[V(i + 1, j)] = Cut(i + 1, j, i + 1, j + 1); }
                if (c != d) { cuts.Add(H(i, j + 1)); points[H(i, j + 1)] = Cut(i, j + 1, i + 1, j + 1); }
                if (d != a) { cuts.Add(V(i, j)); points[V(i, j)] = Cut(i, j, i, j + 1); }
                if (cuts.Count == 2) Link(cuts[0], cuts[1]);
                else if (cuts.Count == 4)
                {
                    float mid = (v[j * n + i] + v[j * n + i + 1] + v[(j + 1) * n + i + 1] + v[(j + 1) * n + i]) * 0.25f;
                    if ((mid > 0f) == a)
                    {
                        Link(cuts[0], cuts[1]);
                        Link(cuts[2], cuts[3]);
                    }
                    else
                    {
                        Link(cuts[0], cuts[3]);
                        Link(cuts[1], cuts[2]);
                    }
                }
            }
        var loops = new List<List<Vector2>>();
        var seen = new HashSet<long>();
        foreach (var start in links.Keys)
        {
            if (seen.Contains(start)) continue;
            var loop = new List<Vector2>();
            long prev = -1, at = start;
            while (!seen.Contains(at))
            {
                seen.Add(at);
                loop.Add(points[at]);
                long next = -1;
                foreach (var o in links[at])
                    if (o != prev && !seen.Contains(o)) { next = o; break; }
                if (next < 0) break;
                prev = at;
                at = next;
            }
            loops.Add(loop);
        }
        return loops;
    }

    static float Area(List<Vector2> loop)
    {
        float a = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var p = loop[i];
            var q = loop[(i + 1) % loop.Count];
            a += p.x * q.y - q.x * p.y;
        }
        return a * 0.5f;
    }

    static List<Vector2> Longest(List<List<Vector2>> loops)
    {
        List<Vector2> best = null;
        float most = 0f;
        foreach (var l in loops)
        {
            float a = Mathf.Abs(Area(l));
            if (a > most)
            {
                most = a;
                best = l;
            }
        }
        if (Area(best) < 0f) best.Reverse();
        return best;
    }

    static List<Vector2> Resampled(List<Vector2> loop, float step)
    {
        var o = new List<Vector2> { loop[0] };
        float carry = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var a = loop[i];
            var b = loop[(i + 1) % loop.Count];
            float seg = (b - a).magnitude, t = step - carry;
            while (t <= seg)
            {
                o.Add(Vector2.Lerp(a, b, t / seg));
                t += step;
            }
            carry = seg - (t - step);
        }
        if (o.Count > 1 && (o[o.Count - 1] - o[0]).magnitude < step * 0.5f) o.RemoveAt(o.Count - 1);
        return o;
    }
}
