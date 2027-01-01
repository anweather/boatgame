// What the finest skin of a broken cliff tells its shader of its edges (711, WornRock.hlsl), so that a knife edge is drawn worn round and chipped, outline and all, with no more triangles: the skin's triangles follow no block's edge, so each is told the planes of the faces beyond the sharp edges near it, four at most and how wide each may wear, and the stone at a dot is what lies under all of them. Both sides of an edge know each other's plane, and every triangle round a corner the faces that meet there, so no side sees through; a triangle's own edges come before those it only meets at a corner; where two neighbours were told of other planes the wear is narrowed until they agree, and toward an inner corner or the chunk's own side it runs out, or one would look into the rock beside it. A triangle's planes lie on its first corner alone, which it shares with no other triangle that has any.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class CliffEdges
{
    public const int Planes = 4;
    public const float Wide = 0.14f, Reaches = 3.4f, SharpFrom = 0.42f, Beneath = 0.012f, WearsOf = 0.15f, WideLeast = 0.006f;
    const int Rounds = 12, Spots = 4, Most = 24;
    public const float Broken = 0.7f;
    const float Lessens = 0.72f, Agrees = 0.05f, Alike = 0.985f, AlikeOff = 0.03f, SamePatch = 0.8f, AcrossMost = 1.2f, Folded = -0.88f, NookFrom = 0.94f, ChipMost = 0.18f, InNook = 0.02f, AtASide = 0.002f, NookReach = 0.35f, OwnFirst = 4f, AtACorner = 0.2f;
    static readonly float Sharp = Mathf.Cos(SharpFrom);

    struct Edge
    {
        public int here, there;
        public Vector3 from, to;
        public float first, last;

        public float Along(Vector3 p) => Vector3.Dot(p - from, to - from) / Mathf.Max((to - from).sqrMagnitude, 1e-8f);

        public float Wide(Vector3 p) => Mathf.Clamp(Mathf.LerpUnclamped(first, last, Along(p)), 0f, CliffEdges.Wide);

        public float Most => Mathf.Max(first, last);
    }

    readonly Vector3[] at;
    readonly int[] tris;
    readonly int many;
    readonly Vector3[] ways;
    readonly float[] offs;
    readonly int[] beside;
    readonly List<Edge> edges = new();
    readonly int[] told;
    readonly float[] much, nookMuch;
    readonly int[] nook;
    readonly List<int> front = new();
    readonly int[] visited;
    int visit;

    public static (CliffWornCorner[] corners, ushort[] tris) Of(CliffPiece.Corner[] corners, int[] tris, int upTo, System.Func<CliffPiece.Corner, bool> wears = null)
    {
        var worn = new CliffEdges(corners, tris, upTo, wears);
        worn.Told();
        return worn.Laid(corners, tris);
    }

    CliffEdges(CliffPiece.Corner[] corners, int[] all, int upTo, System.Func<CliffPiece.Corner, bool> wears)
    {
        many = upTo / 3;
        tris = new int[3 * many];
        var places = new Dictionary<Vector3, int>(corners.Length);
        var spots = new List<Vector3>(corners.Length);
        var place = new int[corners.Length];
        for (int k = 0; k < corners.Length; k++)
        {
            var spot = corners[k].at;
            if (!places.TryGetValue(spot, out int p))
            {
                places[spot] = p = spots.Count;
                spots.Add(spot);
            }
            place[k] = p;
        }
        at = spots.ToArray();
        (ways, offs) = (new Vector3[many], new float[many]);
        for (int k = 0; k < tris.Length; k++) tris[k] = place[all[k]];
        for (int t = 0; t < many; t++)
        {
            Vector3 a = at[tris[3 * t]], n = Vector3.Cross(at[tris[3 * t + 1]] - a, at[tris[3 * t + 2]] - a);
            float size = n.magnitude;
            ways[t] = size > 1e-7f && (wears == null || wears(corners[all[3 * t]])) ? n / size : Vector3.zero;
            offs[t] = Vector3.Dot(ways[t], a);
        }
        beside = new int[tris.Length];
        var open = new Dictionary<long, int>(tris.Length);
        for (int k = 0; k < tris.Length; k++)
        {
            beside[k] = -1;
            long a = tris[k], b = tris[Next(k)];
            if (!open.TryGetValue(b << 32 | a, out int other))
            {
                open[a << 32 | b] = k;
                continue;
            }
            open.Remove(b << 32 | a);
            (beside[k], beside[other]) = (other, k);
        }
        told = new int[many * Planes];
        much = new float[many * Planes];
        (nook, nookMuch) = (new int[many], new float[many]);
        System.Array.Fill(nook, -1);
        System.Array.Fill(told, -1);
        visited = new int[many];
    }

    static int Next(int k) => k - k % 3 + (k + 1) % 3;

    float Over(int plane, Vector3 p) => Vector3.Dot(ways[plane], p) - offs[plane];

    int PlaneOf(int code) => (code & 1) == 0 ? edges[code >> 1].there : edges[code >> 1].here;

    bool IsSharp(int k) => beside[k] is >= 0 and var o && Vector3.Dot(ways[k / 3], ways[o / 3]) is > Folded and var alike && alike < Sharp && ways[k / 3] != Vector3.zero && ways[o / 3] != Vector3.zero;

    void Told()
    {
        var round = new List<int>[at.Length];
        for (int k = 0; k < tris.Length; k++)
        {
            int o = beside[k];
            if (o < k || !IsSharp(k) || Over(k / 3, at[tris[Next(Next(o))]]) > 0f) continue;
            int e = edges.Count;
            float wide = Mathf.Min(Wide, WearsOf * Mathf.Min(Across(k), Across(o))) * Turned(k / 3, o / 3);
            edges.Add(new Edge { here = k / 3, there = o / 3, from = at[tris[k]], to = at[tris[Next(k)]], first = wide, last = wide });
            (round[tris[k]] ??= new List<int>(4)).Add(e);
            (round[tris[Next(k)]] ??= new List<int>(4)).Add(e);
            Spread(k, 2 * e);
            Spread(o, 2 * e + 1);
        }
        for (int k = 0; k < tris.Length; k++)
            if (round[tris[k]] != null) Round(k / 3, round[tris[k]]);
        Nooks();
        for (int t = 0; t < many; t++)
            if (nook[t] >= 0) told[Least(t)] = -1;
        Agreed();
    }

    int Least(int t)
    {
        int last = (t + 1) * Planes - 1, least = last;
        if (told[last] < 0) return last;
        for (int k = t * Planes; k < last; k++)
            if (much[k] < much[least]) least = k;
        told[least] = told[last];
        return last;
    }

    void Round(int t, List<int> some)
    {
        foreach (int e in some)
        {
            Offer(t, 2 * e);
            Offer(t, 2 * e + 1);
        }
    }

    float Turned(int a, int b)
    {
        float c = Vector3.Dot(ways[a], ways[b]);
        return Mathf.Sqrt(Mathf.Sqrt(Mathf.Max(0f, 1f - c * c)));
    }

    float Across(int k)
    {
        Vector3 from = at[tris[k]], along = (at[tris[Next(k)]] - from).normalized;
        float most = 0f;
        Patch(k / 3, t =>
        {
            for (int c = 0; c < 3; c++) most = Mathf.Max(most, Vector3.Cross(at[tris[3 * t + c]] - from, along).magnitude);
            return most < AcrossMost;
        });
        return most;
    }

    void Spread(int k, int code)
    {
        Patch(k / 3, t => Offer(t, code));
    }

    void Nooks()
    {
        var blocks = new List<int>[at.Length];
        for (int k = 0; k < tris.Length; k++)
        {
            int o = beside[k];
            if (o < 0 || !Nook(k, o)) continue;
            Meets(k, o / 3);
            (blocks[tris[k]] ??= new List<int>(4)).Add(o / 3);
            (blocks[tris[Next(k)]] ??= new List<int>(4)).Add(o / 3);
        }
        for (int k = 0; k < tris.Length; k++)
            if (blocks[tris[k]] != null && told[k / 3 * Planes] >= 0) Touches(k / 3, blocks[tris[k]]);
    }

    void Touches(int t, List<int> blocks)
    {
        foreach (int block in blocks)
        {
            if (block == t || nookMuch[t] >= AtACorner || Vector3.Dot(ways[block], ways[t]) > NookFrom || !Before(block, t)) continue;
            (nook[t], nookMuch[t]) = (block, AtACorner);
        }
    }

    bool Before(int block, int t) => Mathf.Min(Over(block, at[tris[3 * t]]), Mathf.Min(Over(block, at[tris[3 * t + 1]]), Over(block, at[tris[3 * t + 2]]))) >= -Beneath;

    void Meets(int k, int block)
    {
        var seam = new Edge { from = at[tris[k]], to = at[tris[Next(k)]] };
        Patch(k / 3, t =>
        {
            float sum = told[t * Planes] < 0 ? 0f : NookReach - Near(t, seam);
            if (t == k / 3) sum *= 2f;
            if (sum > 0f && !Before(block, t)) sum = 0f;
            if (sum > nookMuch[t]) (nook[t], nookMuch[t]) = (block, sum);
            return t == k / 3 || sum > 0f;
        });
    }

    void Patch(int from, System.Func<int, bool> goesOn)
    {
        visit++;
        front.Clear();
        front.Add(from);
        visited[from] = visit;
        for (int k = 0; k < front.Count && k < Most; k++)
        {
            int t = front[k];
            if (!goesOn(t)) continue;
            for (int c = 0; c < 3; c++)
            {
                int o = beside[3 * t + c];
                if (o < 0 || visited[o / 3] == visit || Vector3.Dot(ways[o / 3], ways[from]) < SamePatch || IsSharp(o)) continue;
                visited[o / 3] = visit;
                front.Add(o / 3);
            }
        }
    }

    float Near(int t, in Edge edge)
    {
        Vector3 a = at[tris[3 * t]], b = at[tris[3 * t + 1]], c = at[tris[3 * t + 2]];
        float least = Mathf.Min(OffLine(a, edge.from, edge.to), Mathf.Min(OffLine(b, edge.from, edge.to), OffLine(c, edge.from, edge.to)));
        return Mathf.Sqrt(Mathf.Min(least, Mathf.Min(OffFace(t, edge.from, a, b, c), OffFace(t, edge.to, a, b, c))));
    }

    static float OffLine(Vector3 p, Vector3 from, Vector3 to)
    {
        var along = to - from;
        return (p - from - along * Mathf.Clamp01(Vector3.Dot(p - from, along) / Mathf.Max(along.sqrMagnitude, 1e-8f))).sqrMagnitude;
    }

    float OffFace(int t, Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        var n = ways[t];
        if (Vector3.Dot(Vector3.Cross(b - a, p - a), n) >= 0f && Vector3.Dot(Vector3.Cross(c - b, p - b), n) >= 0f && Vector3.Dot(Vector3.Cross(a - c, p - c), n) >= 0f) return Over(t, p) * Over(t, p);
        return Mathf.Min(OffLine(p, a, b), Mathf.Min(OffLine(p, b, c), OffLine(p, c, a)));
    }

    bool Offer(int t, int code)
    {
        int plane = PlaneOf(code);
        if (plane == t || ways[t] == Vector3.zero || !(Vector3.Dot(ways[plane], ways[t]) is > Folded and var alike && alike < Sharp)) return false;
        if (!Bounds(plane, t)) return false;
        float sum = Reaches * edges[code >> 1].Most - Near(t, edges[code >> 1]);
        if (sum <= 0f) return false;
        if (edges[code >> 1].here == t || edges[code >> 1].there == t) sum *= OwnFirst;
        int least = t * Planes;
        for (int k = t * Planes; k < (t + 1) * Planes; k++)
        {
            if (told[k] < 0)
            {
                (told[k], much[k]) = (code, sum);
                return true;
            }
            if (Same(PlaneOf(told[k]), plane, at[tris[3 * t]]))
            {
                if (sum > much[k]) (told[k], much[k]) = (code, sum);
                return true;
            }
            if (much[k] < much[least]) least = k;
        }
        if (sum > much[least]) (told[least], much[least]) = (code, sum);
        return true;
    }

    bool Same(int a, int b, Vector3 by) => a == b || Vector3.Dot(ways[a], ways[b]) > Alike && Mathf.Abs(Over(a, by) - Over(b, by)) < AlikeOff;

    bool Bounds(int plane, int t) => plane == t || Mathf.Max(Over(plane, at[tris[3 * t]]), Mathf.Max(Over(plane, at[tris[3 * t + 1]]), Over(plane, at[tris[3 * t + 2]]))) <= Beneath;

    (CliffWornCorner[], ushort[]) Laid(CliffPiece.Corner[] corners, int[] all)
    {
        var laid = new List<CliffWornCorner>(corners.Length + corners.Length / 2);
        foreach (var c in corners) laid.Add(new CliffWornCorner { at = c.at, look = c.look, way = c.way });
        var own = new bool[corners.Length];
        var turned = new ushort[all.Length];
        for (int k = 0; k < all.Length; k++) turned[k] = (ushort)all[k];
        for (int t = 0; t < many; t++)
        {
            if (told[t * Planes] < 0) continue;
            int first = 0;
            while (first < 3 && own[all[3 * t + first]]) first++;
            int corner = first < 3 ? all[3 * t + first] : laid.Count;
            if (first == 3)
            {
                if (laid.Count >= CliffPacked.MostCorners) continue;
                first = 0;
                laid.Add(laid[all[3 * t]]);
            }
            else own[corner] = true;
            var c = laid[corner];
            (c.first, c.second, c.third, c.fourth) = (Plane(t, 0, c.at), Plane(t, 1, c.at), Plane(t, 2, c.at), Plane(t, 3, c.at));
            laid[corner] = c;
            turned[3 * t] = (ushort)corner;
            turned[3 * t + 1] = (ushort)all[3 * t + (first + 1) % 3];
            turned[3 * t + 2] = (ushort)all[3 * t + (first + 2) % 3];
        }
        for (int t = 0; t < all.Length / 3; t++)
        {
            if (t < many && told[t * Planes] >= 0) continue;
            int first = 0;
            while (first < 3 && all[3 * t + first] is var c && laid[c].first.wide + laid[c].second.wide + laid[c].third.wide + laid[c].fourth.wide != 0) first++;
            if (first == 3)
            {
                if (laid.Count >= CliffPacked.MostCorners) continue;
                first = 0;
                var plain = corners[all[3 * t]];
                laid.Add(new CliffWornCorner { at = plain.at, look = plain.look, way = plain.way });
                turned[3 * t] = (ushort)(laid.Count - 1);
            }
            else turned[3 * t] = (ushort)all[3 * t + first];
            turned[3 * t + 1] = (ushort)all[3 * t + (first + 1) % 3];
            turned[3 * t + 2] = (ushort)all[3 * t + (first + 2) % 3];
        }
        return (laid.ToArray(), turned);
    }

    CliffPlane Plane(int t, int k, Vector3 by)
    {
        int code = told[t * Planes + k];
        if (k == Planes - 1 && nook[t] >= 0) return CliffPlane.Beside(ways[nook[t]], -Over(nook[t], by));
        if (code < 0 || edges[code >> 1].Most < WideLeast) return default;
        var edge = edges[code >> 1];
        int plane = PlaneOf(code);
        var way = Vector3.Cross(ways[t], ways[plane]).normalized;
        float grows = (edge.last - edge.first) / Mathf.Max((edge.to - edge.from).magnitude, 0.05f);
        return CliffPlane.Of(ways[plane], -Over(plane, by), Mathf.LerpUnclamped(edge.first, edge.last, edge.Along(by)), Vector3.Dot(way, edge.to - edge.from) > 0f ? grows : -grows);
    }
}
