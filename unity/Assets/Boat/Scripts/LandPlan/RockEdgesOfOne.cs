// One rock's edges for RockEdges (697): its triangles joined into faces (slices of a bulged face are one, however they bend; a shallow edge between two corners is an edge), each face's outer edges, the planes beyond a narrow bevel, and the inner corners where another block comes through.
using System.Collections.Generic;
using UnityEngine;

sealed class RockEdgesOfOne
{
    const float Beneath = -0.12f, Shortest = 0.03f, Beside = 0.04f, Bevel = 0.4f, Farther = 0.2f, InnerLeast = 0.45f, Flattest = 0.35f, SpansLeast = 0.93f, EndSlack = 0.12f, InnerReach = 0.2f;
    static readonly float Soft = Mathf.Cos(RockEdges.FaceTo * Mathf.Deg2Rad), Flat = Mathf.Cos(RockEdges.FlatTo * Mathf.Deg2Rad);

    readonly struct Edge
    {
        public readonly Vector3 from, to, inward;
        public readonly float turn, share;

        public Edge(Vector3 from, Vector3 to, Vector3 inward, float turn, float share = 1f)
        {
            this.share = share;
            this.from = from;
            this.to = to;
            this.inward = inward;
            this.turn = turn;
        }

        public float Off(Vector3 p) => Vector3.Dot(inward, p - from);

        public float Away(Vector3 p)
        {
            var along = to - from;
            float t = Mathf.Clamp01(Vector3.Dot(p - from, along) / Mathf.Max(along.sqrMagnitude, 1e-8f));
            return (p - from - along * t).magnitude;
        }
    }

    readonly Vector3[] verts, faces;
    readonly int first, count, many;
    readonly int[] group, at;
    readonly HashSet<(int, int)> paired = new();
    readonly List<(int triangle, Edge edge)> hard = new();
    readonly List<(int from, int to)> met = new();

    public RockEdgesOfOne(Vector3[] verts, Vector3[] faces, int first, int count)
    {
        (this.verts, this.faces, this.first, this.count, many) = (verts, faces, first, count, count / 3);
        group = new int[many];
        for (int t = 0; t < many; t++) group[t] = t;
        at = new int[count];
        var places = new Dictionary<Vector3, int>();
        for (int k = 0; k < count; k++)
        {
            if (!places.TryGetValue(verts[first + k], out int p)) places[verts[first + k]] = p = places.Count;
            at[k] = p;
        }
        Joined(places.Count);
        Alone();
        Beyond();
        for (int a = 0; a < many; a++)
            for (int b = a + 1; b < many; b++)
                if (Root(a) != Root(b)) Through(a, b);
    }

    int Root(int t)
    {
        while (group[t] != t) t = group[t] = group[group[t]];
        return t;
    }

    static int Next(int k) => k / 3 * 3 + (k + 1) % 3;

    static (int, int) Key(int a, int b) => a < b ? (a, b) : (b, a);

    void Joined(int places)
    {
        var beside = new Dictionary<(int, int), int>();
        var pairs = new List<(int one, int other)>();
        var onRim = new bool[places];
        for (int k = 0; k < count; k++)
        {
            int next = Next(k), a = at[k], b = at[next];
            if (a == b) continue;
            var key = Key(a, b);
            if (!beside.TryGetValue(key, out int other))
            {
                beside[key] = k;
                continue;
            }
            paired.Add(key);
            pairs.Add((k, other));
            if (Vector3.Dot(faces[first + k], faces[first + other]) < Soft) onRim[a] = onRim[b] = true;
        }
        foreach (var (k, other) in pairs)
        {
            int next = Next(k);
            float alike = Vector3.Dot(faces[first + k], faces[first + other]);
            if (alike >= Flat || alike >= Soft && !(onRim[at[k]] && onRim[at[next]]))
            {
                group[Root(k / 3)] = Root(other / 3);
                continue;
            }
            met.Add((k / 3, other / 3));
            met.Add((other / 3, k / 3));
            hard.Add((k / 3, Between(verts[first + k], verts[first + next], faces[first + k], faces[first + other])));
            hard.Add((other / 3, Between(verts[first + next], verts[first + k], faces[first + other], faces[first + k])));
        }
    }

    void Alone()
    {
        for (int k = 0; k < count; k++)
        {
            int next = Next(k), a = at[k], b = at[next];
            if (a == b || paired.Contains(Key(a, b))) continue;
            Vector3 from = verts[first + k], to = verts[first + next], mine = faces[first + k];
            int other = Alongside(k / 3, (from + to) * 0.5f, mine);
            if (other < 0) continue;
            met.Add((k / 3, other));
            hard.Add((k / 3, Between(from, to, mine, faces[first + 3 * other])));
        }
    }

    public void Tell(Vector4[] told, float[] inner)
    {
        var of = new Dictionary<int, List<Edge>>();
        foreach (var (triangle, edge) in hard)
        {
            if (!of.TryGetValue(Root(triangle), out var all)) of[Root(triangle)] = all = new List<Edge>();
            all.Add(edge);
        }
        var near = new (float much, int which)[RockEdges.Edges];
        var corner = new (float much, int which)[1];
        for (int t = 0; t < many; t++)
        {
            for (int e = 0; e < RockEdges.Edges; e++) near[e] = (0f, -1);
            corner[0] = (0f, -1);
            of.TryGetValue(Root(t), out var all);
            for (int k = 0; all != null && k < all.Count; k++) Weighed(first + 3 * t, all[k], k, all[k].turn < 0f ? corner : near);
            for (int c = 0; c < 3; c++) inner[first + 3 * t + c] = corner[0].which < 0 ? RockEdges.Nothing : all[corner[0].which].Off(verts[first + 3 * t + c]);
            float code = 0f;
            for (int e = RockEdges.Edges - 1; e >= 0; e--) code = code * RockEdges.Turns + (near[e].which < 0 ? 0 : RockEdges.TurnTold(all[near[e].which].turn));
            float Off(int e, Vector3 p) => near[e].which < 0 ? RockEdges.Nothing : all[near[e].which].Off(p);
            for (int c = 0; c < 3; c++)
            {
                var p = verts[first + 3 * t + c];
                told[first + 3 * t + c] = new Vector4(Off(0, p), Off(1, p), Off(2, p), code - RockEdges.CodeFrom);
            }
        }
    }

    void Beyond()
    {
        var of = new Dictionary<int, List<int>>();
        for (int k = 0; k < met.Count; k++)
        {
            if (!of.TryGetValue(Root(met[k].from), out var all)) of[Root(met[k].from)] = all = new List<int>();
            all.Add(k);
        }
        for (int k = 0, count = met.Count; k < count; k++)
        {
            var edge = hard[k].edge;
            if (edge.turn < 0f || !of.TryGetValue(Root(met[k].to), out var onward)) continue;
            Vector3 mine = faces[first + 3 * met[k].from], middle = (edge.from + edge.to) * 0.5f;
            foreach (int o in onward)
            {
                var far = hard[o].edge;
                if (far.turn < 0f || Root(met[o].to) == Root(met[k].from) || Mathf.Min(far.Away(middle), edge.Away((far.from + far.to) * 0.5f)) > Bevel) continue;
                var way = faces[first + 3 * met[o].to];
                float alike = Vector3.Dot(mine, way), sine = Mathf.Sqrt(Mathf.Max(0f, 1f - alike * alike));
                if (sine < Flattest) continue;
                var inward = (mine * alike - way) / sine;
                float off = Vector3.Dot(way, far.from - middle) / sine;
                if (off < 0f || off > Bevel) continue;
                Vector3 on = middle - inward * off, along = Vector3.Cross(mine, inward) * (0.5f * (edge.to - edge.from).magnitude);
                hard.Add((met[k].from, new Edge(on - along, on + along, inward, Mathf.Acos(Mathf.Clamp(alike, -1f, 1f)), Farther)));
            }
        }
    }

    int Alongside(int own, Vector3 middle, Vector3 mine)
    {
        for (int t = 0; t < many; t++)
        {
            Vector3 a = verts[first + 3 * t], b = verts[first + 3 * t + 1], c = verts[first + 3 * t + 2], way = faces[first + 3 * t];
            if (t == own || Vector3.Dot(way, mine) >= Soft || Mathf.Abs(Vector3.Dot(way, middle - a)) > Beside) continue;
            float Within(Vector3 p, Vector3 q) => Vector3.Dot(Vector3.Cross(way, q - p).normalized, middle - p);
            if (Mathf.Min(Within(a, b), Mathf.Min(Within(b, c), Within(c, a))) > -Beside) return t;
        }
        return -1;
    }

    static Edge Between(Vector3 from, Vector3 to, Vector3 mine, Vector3 other)
    {
        var inward = Vector3.Cross(mine, to - from).normalized;
        float turn = Mathf.Acos(Mathf.Clamp(Vector3.Dot(mine, other), -1f, 1f));
        bool outer = Vector3.Dot(other, inward) < 0f;
        return new Edge(from, to, inward, outer ? turn : -turn);
    }

    void Weighed(int corner, Edge edge, int which, (float much, int which)[] near)
    {
        Vector3 a = verts[corner], b = verts[corner + 1], c = verts[corner + 2];
        if (Mathf.Min(edge.Off(a), Mathf.Min(edge.Off(b), edge.Off(c))) < Beneath && edge.turn > 0f) return;
        if (edge.turn < 0f && edge.turn > -InnerLeast) return;
        if (edge.turn < 0f && !Lies(edge, a, b, c)) return;
        const int Steps = 4;
        float much = 0f;
        for (int i = 0; i <= Steps; i++)
            for (int j = 0; j <= Steps - i; j++) much += Mathf.Max(0f, RockEdges.Reach - edge.Away(a + ((b - a) * i + (c - a) * j) / Steps));
        much *= edge.share;
        for (int e = 0; e < near.Length; e++)
        {
            if (much <= near[e].much) continue;
            for (int k = near.Length - 1; k > e; k--) near[k] = near[k - 1];
            near[e] = (much, which);
            return;
        }
    }

    static bool Lies(Edge edge, Vector3 a, Vector3 b, Vector3 c)
    {
        const int Steps = 12;
        var way = edge.to - edge.from;
        float longest = way.magnitude;
        way /= longest;
        int near = 0, beside = 0;
        for (int i = 0; i <= Steps; i++)
            for (int j = 0; j <= Steps - i; j++)
            {
                var p = a + ((b - a) * i + (c - a) * j) / Steps;
                if (Mathf.Abs(edge.Off(p)) > InnerReach) continue;
                near++;
                float at = Vector3.Dot(p - edge.from, way);
                if (at > -EndSlack && at < longest + EndSlack) beside++;
            }
        return near > 0 && beside >= SpansLeast * near;
    }

    void Through(int a, int b)
    {
        Vector3 na = faces[first + 3 * a], nb = faces[first + 3 * b], along = Vector3.Cross(na, nb);
        if (along.sqrMagnitude < Flattest * Flattest) return;
        along = along.normalized;
        if (!Crossed(first + 3 * a, verts[first + 3 * b], nb, along, out var a0, out var a1) || !Crossed(first + 3 * b, verts[first + 3 * a], na, along, out var b0, out var b1)) return;
        float Along(Vector3 p) => Vector3.Dot(p - a0, along);
        float from = Mathf.Max(Mathf.Min(0f, Along(a1)), Mathf.Min(Along(b0), Along(b1))), to = Mathf.Min(Mathf.Max(0f, Along(a1)), Mathf.Max(Along(b0), Along(b1)));
        if (to - from < Shortest) return;
        Vector3 p0 = a0 + along * from, p1 = a0 + along * to;
        float turn = -Mathf.Acos(Mathf.Clamp(Vector3.Dot(na, nb), -1f, 1f));
        hard.Add((a, new Edge(p0, p1, (nb - na * Vector3.Dot(na, nb)).normalized, turn)));
        hard.Add((b, new Edge(p0, p1, (na - nb * Vector3.Dot(na, nb)).normalized, turn)));
    }

    bool Crossed(int corner, Vector3 on, Vector3 way, Vector3 along, out Vector3 from, out Vector3 to)
    {
        from = to = default;
        int found = 0;
        for (int k = 0; k < 3; k++)
        {
            Vector3 p = verts[corner + k], q = verts[corner + (k + 1) % 3];
            float dp = Vector3.Dot(way, p - on), dq = Vector3.Dot(way, q - on);
            if (dp > 0f == dq > 0f) continue;
            var x = Vector3.Lerp(p, q, dp / (dp - dq));
            if (found++ == 0) from = x;
            else to = x;
        }
        return found == 2;
    }
}
