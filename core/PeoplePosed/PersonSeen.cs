// The faces of a figure nobody can ever see (#578), found once when a city's people are packed: at some of the acts a body is seen at, from the middle of each face lines go out all over the half of the world it looks to (from hair and cloth, which are drawn from both sides, all round), and a face whose every line soon meets the figure's own cloth or skin, at every one of the acts, is under something for good: a leg in its trousers, a shirt under a cape, a scalp under its hair. Left out, they cost nothing and nobody misses them. The face itself, its eyes and its mouth are never touched.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PersonSeen
{
    const int Ways = 26;
    const float Lifts = 0.0015f, Leaves = 0.9f;

    static readonly (string act, float at)[] acts = { ("walking", 0.1f), ("walking", 0.6f), ("talking, standing", 0.4f), ("hands in the lap, on a seat", 0f), ("digging, on the heels", 0.3f), ("hands on the hips, standing", 0f), ("sweeping", 0.5f), ("eating, on the ground", 0.3f) };

    static readonly Vector3[] ways = Enumerable.Range(0, Ways * 2).Select(i =>
    {
        float y = 1f - 2f * (i + 0.5f) / (Ways * 2), r = Mathf.Sqrt(1f - y * y), a = i * 2.39996323f;
        return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
    }).ToArray();

    sealed class Tree
    {
        readonly Vector3[] a, u, v;
        readonly int[] order;
        readonly List<(Vector3 lo, Vector3 hi, int from, int many, int right)> nodes = new();

        public Tree(int[] corners, Vector3[] at)
        {
            int n = corners.Length / 3;
            (a, u, v, order) = (new Vector3[n], new Vector3[n], new Vector3[n], Enumerable.Range(0, n).ToArray());
            for (int f = 0; f < n; f++) (a[f], u[f], v[f]) = (at[corners[f * 3]], at[corners[f * 3 + 1]] - at[corners[f * 3]], at[corners[f * 3 + 2]] - at[corners[f * 3]]);
            Cut(0, n);
        }

        int Cut(int from, int many)
        {
            Vector3 lo = Vector3.one * 9f, hi = Vector3.one * -9f;
            for (int i = from; i < from + many; i++)
                foreach (var p in new[] { a[order[i]], a[order[i]] + u[order[i]], a[order[i]] + v[order[i]] }) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
            int me = nodes.Count;
            nodes.Add((lo, hi, from, many, 0));
            if (many <= 6) return me;
            var size = hi - lo;
            int axis = size.x > size.y && size.x > size.z ? 0 : size.y > size.z ? 1 : 2;
            System.Array.Sort(order, from, many, Comparer<int>.Create((x, y) => (a[x][axis] + (u[x][axis] + v[x][axis]) / 3f).CompareTo(a[y][axis] + (u[y][axis] + v[y][axis]) / 3f)));
            Cut(from, many / 2);
            int right = Cut(from + many / 2, many - many / 2);
            nodes[me] = (lo, hi, from, 0, right);
            return me;
        }

        public bool Meets(Vector3 from, Vector3 way)
        {
            var inverse = new Vector3(1f / way.x, 1f / way.y, 1f / way.z);
            System.Span<int> open = stackalloc int[48];
            int deep = 0;
            open[deep++] = 0;
            while (deep > 0)
            {
                int me = open[--deep];
                var n = nodes[me];
                float t0 = 0f, t1 = Leaves;
                for (int k = 0; k < 3; k++)
                {
                    float p = (n.lo[k] - from[k]) * inverse[k], q = (n.hi[k] - from[k]) * inverse[k];
                    (t0, t1) = (Mathf.Max(t0, Mathf.Min(p, q)), Mathf.Min(t1, Mathf.Max(p, q)));
                }
                if (t0 > t1) continue;
                if (n.many == 0)
                {
                    open[deep++] = n.right;
                    open[deep++] = me + 1;
                    continue;
                }
                for (int i = n.from; i < n.from + n.many; i++)
                    if (Hits(order[i], from, way)) return true;
            }
            return false;
        }

        bool Hits(int f, Vector3 from, Vector3 way)
        {
            var p = Vector3.Cross(way, v[f]);
            float det = Vector3.Dot(u[f], p);
            if (Mathf.Abs(det) < 1e-12f) return false;
            var s = from - a[f];
            float x = Vector3.Dot(s, p) / det;
            if (x < 0f || x > 1f) return false;
            var q = Vector3.Cross(s, u[f]);
            float y = Vector3.Dot(way, q) / det, t = Vector3.Dot(v[f], q) / det;
            return y >= 0f && x + y <= 1f && t > 1e-5f && t < Leaves;
        }
    }

    public static PersonShape Of(PersonShape s, PersonFrame frame, PersonMoves moves)
    {
        var acting = new PersonActing(moves);
        var seen = new bool[s.Triangles];
        var lashes = s.shapes.Where(m => m.Key != PersonShape.Seated).SelectMany(m => m.Value.of).ToHashSet();
        for (int f = 0; f < seen.Length; f++) seen[f] = s.parts[f] is PersonPiece.Iris or PersonPiece.Hat or PersonPiece.Band || Enumerable.Range(f * 3, 3).Any(c => lashes.Contains(s.corners[c]));
        foreach (var (name, at) in acts)
        {
            var act = PersonActs.Of(name);
            var pose = new PersonPose(frame);
            acting.Lay(pose, act, at * acting.SecondsOf(act));
            var points = (Vector3[])s.points.Clone();
            s.Moved(points, PersonShape.Seated, PersonShape.SeatedShare(pose));
            Look(s, s.Laid(pose, points), seen);
        }
        var kept = Enumerable.Range(0, seen.Length).Where(f => seen[f]).ToArray();
        var made = new PersonShape(s.name, s.points, s.bones, s.weights, kept.SelectMany(f => new[] { s.corners[f * 3], s.corners[f * 3 + 1], s.corners[f * 3 + 2] }).ToArray(), kept.Select(f => s.planes[f]).ToArray(), kept.Select(f => s.colours[f]).ToArray(), kept.Select(f => s.parts[f]).ToArray(), new Vector3[0]);
        foreach (var (title, moved) in s.shapes) made.shapes[title] = moved;
        return made;
    }

    static void Look(PersonShape s, Vector3[] laid, bool[] seen)
    {
        var bare = Enumerable.Range(0, s.Triangles).Where(f => s.parts[f] is not (PersonPiece.Hat or PersonPiece.Band)).SelectMany(f => Enumerable.Range(f * 3, 3).Select(c => s.corners[c])).ToArray();
        var tree = new Tree(bare, laid);
        LowWork.For(0, seen.Length, f =>
        {
            if (seen[f]) return;
            Vector3 a = laid[s.corners[f * 3]], b = laid[s.corners[f * 3 + 1]], c = laid[s.corners[f * 3 + 2]], n = Vector3.Cross(b - a, c - a).normalized;
            foreach (var from in new[] { (a + b + c) / 3f, a * 0.8f + (b + c) * 0.1f, b * 0.8f + (a + c) * 0.1f, c * 0.8f + (a + b) * 0.1f })
                foreach (var way in ways)
                {
                    float looks = Vector3.Dot(way, n), side = Mathf.Sign(looks);
                    if (Mathf.Abs(looks) < 0.08f || side < 0f && s.parts[f] == PersonPiece.Skin || tree.Meets(from + n * (Lifts * side), way)) continue;
                    seen[f] = true;
                    return;
                }
        });
    }
}
