// A skin with its flat faces made one piece (#1660): edges are closed up cheapest first (quadric error, Garland and Heckbert 1997), so a flat scar of a thousand little triangles becomes a few and only the edges of the rock keep theirs. Runs down to one error after another and hands out the skin as it stands at each, so every coarser skin is made from the finer one; where eased says so a region may stray that many times as far as the rest; a point marked held never moves, for two pieces made apart to meet, and a point in a cube's wall stays in that wall (Split puts points there), so neighbours of two finenesses part in one plane; where faces of two kinds meet (kinds), the line between them strays no farther than the skin does.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class LightSkin
{
    struct Edge
    {
        public float cost;
        public int a, b, agesA, agesB;
    }

    readonly double[] q;
    readonly Vector3[] at;
    readonly int[] corner, next, head, tail, ages;
    readonly bool[] held, dead;
    readonly byte[] walls;
    readonly Func<Vector3, float> eased;
    readonly List<int> ringA = new(), ringB = new();
    readonly int[] marked;
    int mark;
    Edge[] heap;
    int count;
    public int left;
    public float turns = 0.25f;

    public LightSkin(Vector3[] at, int[] tris, Func<int, bool> holds = null, float cube = 0f, float under = 0f, Func<Vector3, float> eased = null, bool[] kinds = null)
    {
        int n = at.Length;
        this.eased = eased;
        this.at = (Vector3[])at.Clone();
        corner = (int[])tris.Clone();
        q = new double[n * 11];
        head = new int[n];
        tail = new int[n];
        ages = new int[n];
        marked = new int[n];
        held = new bool[n];
        next = new int[tris.Length];
        dead = new bool[tris.Length / 3];
        walls = new byte[n];
        if (cube > 0f)
            for (int v = 0; v < n; v++) walls[v] = (byte)((Wall(at[v].x, cube) ? 1 : 0) | (Wall(at[v].y + under, cube) ? 2 : 0) | (Wall(at[v].z, cube) ? 4 : 0));
        Array.Fill(head, -1);
        for (int v = 0; v < n; v++) held[v] = holds != null && holds(v);
        for (int t = 0; t < dead.Length; t++)
        {
            int a = corner[3 * t], b = corner[3 * t + 1], c = corner[3 * t + 2];
            var cross = Vector3.Cross(at[b] - at[a], at[c] - at[a]);
            float area = 0.5f * cross.magnitude;
            if (a == b || b == c || c == a)
            {
                dead[t] = true;
                continue;
            }
            left++;
            for (int k = 0; k < 3; k++) Hang(corner[3 * t + k], 3 * t + k);
            if (area < 1e-7f) continue;
            var m = cross / (2f * area);
            Plane(a, m, at[a], area);
            Plane(b, m, at[a], area);
            Plane(c, m, at[a], area);
        }
        for (int t = 0; t < dead.Length; t++)
            if (!dead[t])
                for (int k = 0; k < 3; k++)
                {
                    int a = corner[3 * t + k], b = corner[3 * t + (k + 1) % 3];
                    if (Shared(a, b) != 1) continue;
                    var along = at[b] - at[a];
                    var m = Vector3.Cross(along, Vector3.Cross(at[corner[3 * t + 1]] - at[corner[3 * t]], at[corner[3 * t + 2]] - at[corner[3 * t]])).normalized;
                    Plane(a, m, at[a], along.sqrMagnitude);
                    Plane(b, m, at[a], along.sqrMagnitude);
                }
        if (kinds != null) Parted(kinds);
        heap = new Edge[Math.Max(16, tris.Length)];
        for (int t = 0; t < dead.Length; t++)
            if (!dead[t])
                for (int k = 0; k < 3; k++)
                {
                    int a = corner[3 * t + k], b = corner[3 * t + (k + 1) % 3];
                    if (a < b || Shared(a, b) == 1) Offer(a, b);
                }
    }

    static bool Wall(float v, float cube) => Mathf.Abs(v - cube * Mathf.Round(v / cube)) < 1e-4f;

    public static (Vector3[] at, int[] tris) Split(Vector3[] points, int[] faces, float cube, float under)
    {
        var at = new List<Vector3>(points);
        var tris = new List<int>(faces);
        for (int axis = 0; axis < 3; axis++)
        {
            float shift = axis == 1 ? under : 0f;
            float Of(int v) => axis == 0 ? at[v].x : axis == 1 ? at[v].y + shift : at[v].z;
            Vector3 On(Vector3 p, float wall) => axis == 0 ? new Vector3(wall, p.y, p.z) : axis == 1 ? new Vector3(p.x, wall - shift, p.z) : new Vector3(p.x, p.y, wall);
            for (int v = 0; v < at.Count; v++)
            {
                float wall = cube * Mathf.Round(Of(v) / cube);
                if (Mathf.Abs(Of(v) - wall) < 0.012f) at[v] = On(at[v], wall);
            }
            var cuts = new Dictionary<(int, int), int>();
            for (int t = 0; t < tris.Count; t += 3)
            {
                while (true)
                {
                    float lo = Mathf.Min(Of(tris[t]), Mathf.Min(Of(tris[t + 1]), Of(tris[t + 2]))), hi = Mathf.Max(Of(tris[t]), Mathf.Max(Of(tris[t + 1]), Of(tris[t + 2])));
                    float wall = cube * (Mathf.Floor(lo / cube + 1e-5f) + 1f);
                    if (hi <= wall + 1e-4f) break;
                    int k = 0;
                    while (!Crosses(tris[t + k], tris[t + (k + 1) % 3], wall)) k++;
                    int a = tris[t + k], b = tris[t + (k + 1) % 3], c = tris[t + (k + 2) % 3];
                    var key = a < b ? (a, b) : (b, a);
                    if (!cuts.TryGetValue(key, out int m))
                    {
                        float u = (wall - Of(key.Item1)) / (Of(key.Item2) - Of(key.Item1));
                        m = at.Count;
                        at.Add(On(Vector3.Lerp(at[key.Item1], at[key.Item2], u), wall));
                        cuts[key] = m;
                    }
                    (tris[t], tris[t + 1], tris[t + 2]) = (a, m, c);
                    tris.Add(m);
                    tris.Add(b);
                    tris.Add(c);
                }
                bool Crosses(int a, int b, float wall) => Of(a) < wall - 1e-4f && Of(b) > wall + 1e-4f || Of(b) < wall - 1e-4f && Of(a) > wall + 1e-4f;
            }
        }
        return (at.ToArray(), tris.ToArray());
    }

    bool Apart(int a, int b)
    {
        int m = walls[a], n = walls[b], both = m & n;
        if (both != m && both != n) return true;
        return (both & 1) != 0 && Mathf.Abs(at[a].x - at[b].x) > 1e-3f || (both & 2) != 0 && Mathf.Abs(at[a].y - at[b].y) > 1e-3f || (both & 4) != 0 && Mathf.Abs(at[a].z - at[b].z) > 1e-3f;
    }

    void Hang(int v, int c)
    {
        next[c] = -1;
        if (head[v] < 0) head[v] = c;
        else next[tail[v]] = c;
        tail[v] = c;
    }

    int Shared(int a, int b)
    {
        int n = 0;
        for (int c = head[a]; c >= 0; c = next[c])
        {
            int t = c / 3;
            if (!dead[t] && (corner[3 * t] == b || corner[3 * t + 1] == b || corner[3 * t + 2] == b)) n++;
        }
        return n;
    }

    void Plane(int v, Vector3 n, Vector3 on, double w)
    {
        double x = n.x, y = n.y, z = n.z, d = -(x * on.x + y * on.y + z * on.z);
        int o = v * 11;
        q[o] += w * x * x;
        q[o + 1] += w * x * y;
        q[o + 2] += w * x * z;
        q[o + 3] += w * x * d;
        q[o + 4] += w * y * y;
        q[o + 5] += w * y * z;
        q[o + 6] += w * y * d;
        q[o + 7] += w * z * z;
        q[o + 8] += w * z * d;
        q[o + 9] += w * d * d;
        q[o + 10] += w;
    }

    float Cost(int a, int b, out Vector3 to)
    {
        Span<double> s = stackalloc double[11];
        for (int k = 0; k < 11; k++) s[k] = q[a * 11 + k] + q[b * 11 + k];
        if (held[a]) to = at[a];
        else if (held[b]) to = at[b];
        else
        {
            int wall = walls[a] | walls[b];
            Vector3 m = (at[a] + at[b]) * 0.5f, x = walls[a] == wall ? at[a] : at[b];
            m = new Vector3((wall & 1) != 0 ? x.x : m.x, (wall & 2) != 0 ? x.y : m.y, (wall & 4) != 0 ? x.z : m.z);
            double soft = 0.004 * s[10] + 1e-9, stiff = 1e7 * s[10] + 1.0, xx = s[0] + ((wall & 1) != 0 ? stiff : soft), yy = s[4] + ((wall & 2) != 0 ? stiff : soft), zz = s[7] + ((wall & 4) != 0 ? stiff : soft), xy = s[1], xz = s[2], yz = s[5];
            double bx = -(s[3] + s[0] * m.x + s[1] * m.y + s[2] * m.z), by = -(s[6] + s[1] * m.x + s[4] * m.y + s[5] * m.z), bz = -(s[8] + s[2] * m.x + s[5] * m.y + s[7] * m.z);
            double c0 = yy * zz - yz * yz, c1 = xz * yz - xy * zz, c2 = xy * yz - xz * yy, det = xx * c0 + xy * c1 + xz * c2;
            double e = xx * zz - xz * xz, f = xy * xz - xx * yz, g = xx * yy - xy * xy;
            to = m + new Vector3((float)((c0 * bx + c1 * by + c2 * bz) / det), (float)((c1 * bx + e * by + f * bz) / det), (float)((c2 * bx + f * by + g * bz) / det));
            to = new Vector3((wall & 1) != 0 ? x.x : to.x, (wall & 2) != 0 ? x.y : to.y, (wall & 4) != 0 ? x.z : to.z);
            if ((to - m).sqrMagnitude > 4f * (at[a] - at[b]).sqrMagnitude) to = m;
        }
        double u = to.x, y = to.y, z = to.z;
        double sum = u * u * s[0] + 2 * u * y * s[1] + 2 * u * z * s[2] + 2 * u * s[3] + y * y * s[4] + 2 * y * z * s[5] + 2 * y * s[6] + z * z * s[7] + 2 * z * s[8] + s[9];
        return (float)Math.Sqrt(Math.Max(sum, 0) / Math.Max(s[10], 1e-9)) + 0.0015f * (at[a] - at[b]).magnitude;
    }

    void Offer(int a, int b)
    {
        if (held[a] && held[b] || Apart(a, b)) return;
        if (count == heap.Length) Array.Resize(ref heap, count * 2);
        var e = new Edge { cost = Cost(a, b, out _) / (eased == null ? 1f : eased(at[a])), a = a, b = b, agesA = ages[a], agesB = ages[b] };
        int k = count++;
        while (k > 0 && heap[(k - 1) / 2].cost > e.cost)
        {
            heap[k] = heap[(k - 1) / 2];
            k = (k - 1) / 2;
        }
        heap[k] = e;
    }

    Edge Least()
    {
        var top = heap[0];
        var e = heap[--count];
        int k = 0;
        while (true)
        {
            int c = 2 * k + 1;
            if (c >= count) break;
            if (c + 1 < count && heap[c + 1].cost < heap[c].cost) c++;
            if (heap[c].cost >= e.cost) break;
            heap[k] = heap[c];
            k = c;
        }
        heap[k] = e;
        return top;
    }

    void Ring(int v, List<int> into)
    {
        into.Clear();
        mark++;
        marked[v] = mark;
        for (int c = head[v]; c >= 0; c = next[c])
        {
            int t = c / 3;
            if (dead[t]) continue;
            for (int k = 0; k < 3; k++)
            {
                int o = corner[3 * t + k];
                if (marked[o] == mark) continue;
                marked[o] = mark;
                into.Add(o);
            }
        }
    }

    bool Turns(int v, int other, Vector3 to)
    {
        for (int c = head[v]; c >= 0; c = next[c])
        {
            int t = c / 3;
            if (dead[t]) continue;
            int o1 = corner[3 * t + (c + 1) % 3], o2 = corner[3 * t + (c + 2) % 3];
            if (o1 == other || o2 == other) continue;
            Vector3 u = at[o1] - at[v], w = at[o2] - at[v], u2 = at[o1] - to, w2 = at[o2] - to;
            Vector3 before = Vector3.Cross(u, w), after = Vector3.Cross(u2, w2);
            float long2 = Mathf.Max(u2.sqrMagnitude, Mathf.Max(w2.sqrMagnitude, (at[o1] - at[o2]).sqrMagnitude)), area2 = after.sqrMagnitude;
            if (area2 < 0.0009f * long2 * long2 && area2 < before.sqrMagnitude * 0.5f) return true;
            if (before.sqrMagnitude > 1e-9f && Vector3.Dot(before, after) < turns * Mathf.Sqrt(before.sqrMagnitude * area2)) return true;
        }
        return false;
    }

    public void Down(float error, int least = 0)
    {
        while (count > 0 && heap[0].cost <= error && left > least)
        {
            var e = Least();
            int a = e.a, b = e.b;
            if (head[a] < 0 || head[b] < 0 || ages[a] != e.agesA || ages[b] != e.agesB) continue;
            Close(a, b);
        }
    }

    bool Close(int a, int b)
    {
        Ring(a, ringA);
        int both = 0;
        Ring(b, ringB);
        mark++;
        foreach (int o in ringA) marked[o] = mark;
        foreach (int o in ringB)
            if (marked[o] == mark) both++;
        int shared = Shared(a, b);
        if (shared == 0 || both != shared) return false;
        Cost(a, b, out var to);
        if (Turns(a, b, to) || Turns(b, a, to)) return false;
        if (held[b] && !held[a]) (a, b) = (b, a);
        at[a] = to;
        for (int k = 0; k < 11; k++) q[a * 11 + k] += q[b * 11 + k];
        for (int c = head[b]; c >= 0; c = next[c])
        {
            int t = c / 3;
            if (dead[t]) continue;
            if (corner[3 * t] == a || corner[3 * t + 1] == a || corner[3 * t + 2] == a)
            {
                dead[t] = true;
                left--;
            }
            else corner[c] = a;
        }
        next[tail[a]] = head[b];
        tail[a] = tail[b];
        head[b] = -1;
        held[a] |= held[b];
        walls[a] |= walls[b];
        int before = -1;
        for (int c = head[a]; c >= 0; c = next[c])
        {
            if (dead[c / 3]) continue;
            if (before < 0) head[a] = c;
            else next[before] = c;
            before = c;
        }
        if (before < 0) head[a] = -1;
        else
        {
            next[before] = -1;
            tail[a] = before;
        }
        ages[a]++;
        Ring(a, ringA);
        foreach (int o in ringA) Offer(a, o);
        return true;
    }

    public void Crumbs(float least)
    {
        var from = new int[at.Length];
        Array.Fill(from, -1);
        var line = new List<int>();
        for (int v = 0; v < at.Length; v++)
        {
            if (from[v] >= 0 || head[v] < 0) continue;
            line.Clear();
            line.Add(v);
            from[v] = v;
            Vector3 lo = at[v], hi = lo;
            bool holds = false;
            for (int k = 0; k < line.Count; k++)
            {
                lo = Vector3.Min(lo, at[line[k]]);
                hi = Vector3.Max(hi, at[line[k]]);
                holds |= held[line[k]];
                for (int c = head[line[k]]; c >= 0; c = next[c])
                    if (!dead[c / 3])
                        for (int i = 0; i < 3; i++)
                        {
                            int o = corner[c / 3 * 3 + i];
                            if (from[o] >= 0) continue;
                            from[o] = v;
                            line.Add(o);
                        }
            }
            if (holds || (hi - lo).magnitude >= least) continue;
            foreach (int o in line)
            {
                for (int c = head[o]; c >= 0; c = next[c])
                    if (!dead[c / 3])
                    {
                        dead[c / 3] = true;
                        left--;
                    }
                head[o] = -1;
            }
        }
    }

    public (Vector3[] at, int[] tris) Now() => Now(out _);

    public (Vector3[] at, int[] tris) Now(out int[] from)
    {
        from = new int[left];
        int kept = 0;
        var index = new int[at.Length];
        var some = new List<Vector3>();
        var tris = new List<int>(left * 3);
        for (int t = 0; t < dead.Length; t++)
        {
            if (dead[t]) continue;
            from[kept++] = t;
            for (int k = 0; k < 3; k++)
            {
                int v = corner[3 * t + k];
                if (index[v] == 0)
                {
                    some.Add(at[v]);
                    index[v] = some.Count;
                }
                tris.Add(index[v] - 1);
            }
        }
        return (some.ToArray(), tris.ToArray());
    }
}
