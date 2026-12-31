// One rock's edges for RockEdges (697): its triangles joined into faces (slices of a bulged face are one, however they bend; a shallow edge between two corners is an edge; a sliver folded flat onto its own face is of that face and has no edges), each face's outer edges, how wide each may wear so that no wear is wider than the smaller of its two faces holds (else its neighbours know of other edges, and the rock tears) and none much wider than the next one at its corner (else the outline has a step there), narrowed until the two triangles at every seam agree how deep the wear is there (else one sees through), and the inner corners where another block comes through.
using System.Collections.Generic;
using UnityEngine;

sealed class RockEdgesOfOne
{
    const int Gradings = 2, Rounds = 12, Seams = 6;
    const float Wears = 2.9f, Agrees = 0.006f, OnIt = 0.004f, Lessens = 0.8f, Grows = 1.8f, LeastWide = 0.036f, Folded = -0.9f, Beneath = -0.12f, Shortest = 0.03f, Beside = 0.04f, InnerLeast = 0.45f, Flattest = 0.35f, SpansLeast = 0.93f, EndSlack = 0.12f, InnerReach = 0.2f, Slack = 0.01f;
    static readonly float Soft = Mathf.Cos(RockEdges.FaceTo * Mathf.Deg2Rad), Flat = Mathf.Cos(RockEdges.FlatTo * Mathf.Deg2Rad);

    readonly struct Edge
    {
        public readonly Vector3 from, to, inward;
        public readonly float turn, wide;

        public Edge(Vector3 from, Vector3 to, Vector3 inward, float turn, float wide = 0f)
        {
            this.wide = wide;
            this.from = from;
            this.to = to;
            this.inward = inward;
            this.turn = turn;
        }

        public Edge Within(float wide) => new(from, to, inward, turn, wide);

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
    readonly bool[] folded;
    readonly HashSet<(int, int)> paired = new();
    readonly List<(int triangle, Edge edge)> hard = new();
    readonly List<(int from, int to)> met = new();
    readonly List<(int a, int b)> ends = new();
    readonly List<(int one, int other)> pairs = new();
    readonly int[,] chosen;
    readonly Vector3[] lo, hi, middle;
    readonly float[] round;
    int[] lessened;
    float[] sines, softens;
    int changes;
    readonly float widest;
    int twins;

    public RockEdgesOfOne(Vector3[] verts, Vector3[] faces, int first, int count, float widest)
    {
        (this.verts, this.faces, this.first, this.count, many) = (verts, faces, first, count, count / 3);
        this.widest = widest;
        chosen = new int[many, RockEdges.Edges + 1];
        group = new int[many];
        for (int t = 0; t < many; t++) group[t] = t;
        at = new int[count];
        folded = new bool[many];
        (lo, hi, middle, round) = (new Vector3[many], new Vector3[many], new Vector3[many], new float[many]);
        for (int t = 0; t < many; t++) Bounded(t);
        var places = new Dictionary<Vector3, int>();
        for (int k = 0; k < count; k++)
        {
            if (!places.TryGetValue(verts[first + k], out int p)) places[verts[first + k]] = p = places.Count;
            at[k] = p;
        }
        Joined(places.Count);
        twins = hard.Count / 2;
        Alone();
        Measured();
        Graded(places.Count);
        for (int a = 0; a < many; a++)
            for (int b = a + 1; b < many; b++)
                if (!folded[a] && !folded[b] && Meets(a, b) && Root(a) != Root(b)) Through(a, b);
        Chosen();
        Agreed();
    }

    void Bounded(int t)
    {
        Vector3 a = verts[first + 3 * t], b = verts[first + 3 * t + 1], c = verts[first + 3 * t + 2];
        (lo[t], hi[t]) = (Vector3.Min(a, Vector3.Min(b, c)), Vector3.Max(a, Vector3.Max(b, c)));
        middle[t] = (a + b + c) / 3f;
        round[t] = Mathf.Sqrt(Mathf.Max((a - middle[t]).sqrMagnitude, Mathf.Max((b - middle[t]).sqrMagnitude, (c - middle[t]).sqrMagnitude))) + RockEdges.Reach + Slack;
    }

    bool Meets(int a, int b) => lo[a].x <= hi[b].x + Slack && lo[b].x <= hi[a].x + Slack && lo[a].y <= hi[b].y + Slack && lo[b].y <= hi[a].y + Slack && lo[a].z <= hi[b].z + Slack && lo[b].z <= hi[a].z + Slack;

    int Root(int t)
    {
        while (group[t] != t) t = group[t] = group[group[t]];
        return t;
    }

    float Wide(int t) => Vector3.Cross(verts[first + 3 * t + 1] - verts[first + 3 * t], verts[first + 3 * t + 2] - verts[first + 3 * t]).sqrMagnitude;

    static int Next(int k) => k / 3 * 3 + (k + 1) % 3;

    static (int, int) Key(int a, int b) => a < b ? (a, b) : (b, a);

    void Joined(int places)
    {
        var beside = new Dictionary<(int, int), int>();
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
            float alike = Vector3.Dot(faces[first + k], faces[first + other]);
            if (alike < Folded) folded[Wide(k / 3) < Wide(other / 3) ? k / 3 : other / 3] = true;
            else if (alike < Soft) onRim[a] = onRim[b] = true;
        }
        foreach (var (k, other) in pairs)
        {
            int next = Next(k);
            float alike = Vector3.Dot(faces[first + k], faces[first + other]);
            if (alike < Folded || alike >= Flat || alike >= Soft && !(onRim[at[k]] && onRim[at[next]]))
            {
                group[Root(k / 3)] = Root(other / 3);
                continue;
            }
            met.Add((k / 3, other / 3));
            met.Add((other / 3, k / 3));
            ends.Add((at[k], at[next]));
            ends.Add((at[next], at[k]));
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
            ends.Add((a, b));
            hard.Add((k / 3, Between(from, to, mine, faces[first + 3 * other])));
        }
    }

    public void Tell(Vector4[] told, Vector2[] turns, float[] inner)
    {
        for (int t = 0; t < many; t++)
        {
            int Turn(int e) => chosen[t, e] < 0 ? 0 : RockEdges.Told(hard[chosen[t, e]].edge.turn, hard[chosen[t, e]].edge.wide);
            float Off(int e, Vector3 p) => chosen[t, e] < 0 ? RockEdges.Nothing : hard[chosen[t, e]].edge.Off(p);
            var code = new Vector2(Turn(0) + RockEdges.Codes * Turn(1), Turn(2) + RockEdges.Codes * Turn(3));
            for (int c = 0; c < 3; c++)
            {
                var p = verts[first + 3 * t + c];
                told[first + 3 * t + c] = new Vector4(Off(0, p), Off(1, p), Off(2, p), Off(3, p));
                inner[first + 3 * t + c] = Off(RockEdges.Edges, p);
                turns[first + 3 * t + c] = code;
            }
        }
    }

    void Chosen()
    {
        var of = new Dictionary<int, List<int>>();
        for (int k = 0; k < hard.Count; k++)
        {
            if (folded[hard[k].triangle]) continue;
            int face = Root(hard[k].triangle);
            if (!of.TryGetValue(face, out var all)) of[face] = all = new List<int>();
            all.Add(k);
        }
        var near = new (float much, int which)[RockEdges.Edges];
        var corner = new (float much, int which)[1];
        for (int t = 0; t < many; t++)
        {
            for (int e = 0; e < near.Length; e++) near[e] = (0f, -1);
            corner[0] = (0f, -1);
            if (of.TryGetValue(Root(t), out var all))
                foreach (int k in all)
                    if (hard[k].edge.Away(middle[t]) <= round[t]) Weighed(first + 3 * t, hard[k].edge, k, hard[k].edge.turn < 0f ? corner : near);
            for (int e = 0; e < near.Length; e++) chosen[t, e] = near[e].which;
            chosen[t, near.Length] = corner[0].which;
        }
    }

    float Worn(int t, Vector3 p, bool less)
    {
        float high = 0f;
        for (int e = 0; e < RockEdges.Edges; e++)
        {
            int k = chosen[t, e];
            if (k < 0) continue;
            var edge = hard[k].edge;
            float sine = sines[k], soft = softens[k] * Mathf.Min(edge.wide, widest), under = -Mathf.Max(edge.Off(p), 0f) * sine, both = Mathf.Max(soft - Mathf.Abs(high - under), 0f);
            if (both <= 0f && under < high) continue;
            high = Mathf.Max(high, under) + 0.25f * both * both / Mathf.Max(soft, 1e-5f);
            if (less && edge.Off(p) > OnIt) Lessened(k);
        }
        return high;
    }

    void Lessened(int k)
    {
        hard[k] = (hard[k].triangle, hard[k].edge.Within(Mathf.Min(hard[k].edge.wide, widest) * Lessens));
        lessened[k] = ++changes;
        if (k >= 2 * twins || hard[k ^ 1].edge.wide <= hard[k].edge.wide) return;
        hard[k ^ 1] = (hard[k ^ 1].triangle, hard[k ^ 1].edge.Within(hard[k].edge.wide));
        lessened[k ^ 1] = changes;
    }

    void Agreed()
    {
        (lessened, sines, softens) = (new int[hard.Count], new float[hard.Count], new float[hard.Count]);
        for (int k = 0; k < hard.Count; k++)
        {
            sines[k] = Mathf.Sin(hard[k].edge.turn);
            softens[k] = Wears * Mathf.Sqrt(sines[k]);
        }
        var asked = new int[pairs.Count];
        System.Array.Fill(asked, -1);
        for (int round = 0; round < Rounds; round++)
        {
            bool all = true;
            for (int p = 0; p < asked.Length; p++)
            {
                var (k, other) = pairs[p];
                if (folded[k / 3] || folded[other / 3] || asked[p] >= 0 && !Lately(k / 3, asked[p]) && !Lately(other / 3, asked[p])) continue;
                asked[p] = changes;
                if (Agree(k, other)) continue;
                all = false;
                asked[p] = -1;
            }
            if (all) return;
        }
    }

    bool Lately(int t, int since)
    {
        for (int e = 0; e < RockEdges.Edges; e++)
            if (chosen[t, e] >= 0 && lessened[chosen[t, e]] > since) return true;
        return false;
    }

    bool Agree(int k, int other)
    {
        bool all = true;
        Vector3 from = verts[first + k], to = verts[first + Next(k)];
        for (int step = 1; step < Seams; step++)
        {
            var p = Vector3.Lerp(from, to, step / (float)Seams);
            if (Mathf.Abs(Worn(k / 3, p, false) - Worn(other / 3, p, false)) < Agrees) continue;
            Worn(k / 3, p, true);
            Worn(other / 3, p, true);
            all = false;
        }
        return all;
    }

    void Measured()
    {
        var of = new Dictionary<int, List<int>>();
        for (int t = 0; t < many; t++)
        {
            if (!of.TryGetValue(Root(t), out var all)) of[Root(t)] = all = new List<int>();
            all.Add(t);
        }
        float Across(int face, Edge edge)
        {
            float most = 0f;
            var along = (edge.to - edge.from).normalized;
            foreach (int t in of[face])
                for (int c = 0; c < 3; c++) most = Mathf.Max(most, Vector3.Cross(verts[first + 3 * t + c] - edge.from, along).magnitude);
            return most;
        }
        for (int k = 0; k < met.Count; k++)
        {
            var (triangle, edge) = hard[k];
            hard[k] = (triangle, edge.Within(RockEdges.WearsOf * Mathf.Min(Across(Root(met[k].from), edge), Across(Root(met[k].to), edge))));
        }
    }

    void Graded(int places)
    {
        var least = new float[places];
        System.Array.Fill(least, float.MaxValue);
        for (int round = 0; round < Gradings; round++)
        {
            for (int k = 0; k < met.Count; k++)
            {
                if (hard[k].edge.turn < 0f || folded[hard[k].triangle]) continue;
                var (a, b) = ends[k];
                least[a] = Mathf.Min(least[a], hard[k].edge.wide);
                least[b] = Mathf.Min(least[b], hard[k].edge.wide);
            }
            for (int k = 0; k < met.Count; k++)
            {
                var (triangle, edge) = hard[k];
                hard[k] = (triangle, edge.Within(Mathf.Min(edge.wide, Grows * Mathf.Max(LeastWide, Mathf.Min(least[ends[k].a], least[ends[k].b])))));
            }
        }
    }

    int Alongside(int own, Vector3 middle, Vector3 mine)
    {
        for (int t = 0; t < many; t++)
        {
            Vector3 a = verts[first + 3 * t], b = verts[first + 3 * t + 1], c = verts[first + 3 * t + 2], way = faces[first + 3 * t];
            if (t == own || folded[t] || Vector3.Dot(way, mine) >= Soft || Mathf.Abs(Vector3.Dot(way, middle - a)) > Beside) continue;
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
