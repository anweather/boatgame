// A cave's rock as the very triangles the game collides with, asked as PassageRock is: the distance to the nearest of them, out in the air above nothing and behind them below, no farther than it feels; the water is still the net's own. So one body goes by one set of rules over the sums and over the shapes.
using System.Collections.Generic;
using UnityEngine;

public sealed class PassageShape : ICaveRock
{
    public const float Box = 0.5f, Feels = 1f, Level = 1e-4f;

    readonly PassageRock water;
    readonly Vector3[] at;
    readonly int[] tris;
    readonly Vector4[] faces;
    readonly Dictionary<long, int[]> boxes = new();
    readonly Vector3 low;
    readonly int wide, tall;

    public PassageShape(PassageRock water, Vector3[] at, int[] tris)
    {
        this.water = water;
        this.at = at;
        this.tris = tris;
        Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
        foreach (var p in at) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        low = lo - Vector3.one * Box;
        wide = Mathf.CeilToInt((hi.x - low.x) / Box) + 2;
        tall = Mathf.CeilToInt((hi.y - low.y) / Box) + 2;
        faces = new Vector4[tris.Length / 3];
        var lists = new Dictionary<long, List<int>>();
        for (int t = 0; t < tris.Length; t += 3)
        {
            Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]], from = Vector3.Min(a, Vector3.Min(b, c)), to = Vector3.Max(a, Vector3.Max(b, c)), face = Vector3.Cross(b - a, c - a);
            float size = face.magnitude;
            if (size < 1e-9f) continue;
            face /= size;
            faces[t / 3] = new Vector4(face.x, face.y, face.z, Vector3.Dot(face, a));
            Sorted(lists, t, from, to);
        }
        foreach (var (key, list) in lists) boxes[key] = list.ToArray();
    }

    void Sorted(Dictionary<long, List<int>> lists, int t, Vector3 from, Vector3 to)
    {
        int i0 = Of(from.x, low.x), i1 = Of(to.x, low.x), j0 = Of(from.y, low.y), j1 = Of(to.y, low.y), across = i1 - i0 + 1, up = j1 - j0 + 1;
        for (int k = Of(from.z, low.z); k <= Of(to.z, low.z); k++)
            for (int n = 0; n < across * up; n++)
            {
                long key = Key(i0 + n % across, j0 + n / across, k);
                if (!lists.TryGetValue(key, out var list)) lists[key] = list = new List<int>();
                list.Add(t);
            }
    }

    public PassageNet Net => water.net;

    public int Triangles => tris.Length / 3;

    static int Of(float v, float from) => Mathf.FloorToInt((v - from) / Box);

    long Key(int i, int j, int k) => ((long)k * tall + j) * wide + i;

    public float WaterAt(float x, float y, float z) => water.WaterAt(x, y, z);

    public float Air(float x, float y, float z) => Nearest(new Vector3(x, y, z), out _);

    public Vector3 Out(float x, float y, float z, float e)
    {
        float air = Nearest(new Vector3(x, y, z), out var way);
        return Mathf.Abs(air) >= Feels ? Vector3.up : way;
    }

    float Nearest(Vector3 p, out Vector3 way)
    {
        float best = Feels * Feels, facing = 0f;
        way = Vector3.up;
        var off = Vector3.zero;
        int ci = Of(p.x, low.x), cj = Of(p.y, low.y), ck = Of(p.z, low.z), rings = Mathf.CeilToInt(Feels / Box);
        for (int ring = 0; ring <= rings; ring++)
        {
            float sure = Mathf.Max(0f, (ring - 1) * Box + Clear(p));
            if (ring > 0 && sure * sure > best) break;
            for (int k = -ring; k <= ring; k++)
                for (int j = -ring; j <= ring; j++)
                    for (int i = -ring; i <= ring; i += Mathf.Abs(k) == ring || Mathf.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                    {
                        if (ring > 0 && Away(p, ci + i, cj + j, ck + k) > best) continue;
                        if (ci + i < 0 || cj + j < 0 || ck + k < 0 || ci + i >= wide || cj + j >= tall || !boxes.TryGetValue(Key(ci + i, cj + j, ck + k), out var list)) continue;
                        foreach (int t in list) Try(t, p, ref best, ref facing, ref off, ref way);
                    }
        }
        if (best >= Feels * Feels) return Feels;
        float far = Mathf.Sqrt(best);
        if (far > 1e-3f) way = off / (facing >= 0f ? far : -far);
        return facing >= 0f ? far : -far;
    }

    float Away(Vector3 p, int i, int j, int k)
    {
        static float Off(float v, float from, int cell)
        {
            float lo = from + cell * Box;
            return Mathf.Max(0f, Mathf.Max(lo - v, v - lo - Box));
        }
        float x = Off(p.x, low.x, i), y = Off(p.y, low.y, j), z = Off(p.z, low.z, k);
        return x * x + y * y + z * z;
    }

    float Clear(Vector3 p)
    {
        float Side(float v, float from)
        {
            float t = (v - from) / Box, f = t - Mathf.Floor(t);
            return Mathf.Min(f, 1f - f) * Box;
        }
        return Mathf.Min(Side(p.x, low.x), Mathf.Min(Side(p.y, low.y), Side(p.z, low.z)));
    }

    void Try(int t, Vector3 p, ref float best, ref float facing, ref Vector3 off, ref Vector3 way)
    {
        var face = faces[t / 3];
        float side = face.x * p.x + face.y * p.y + face.z * p.z - face.w;
        if (side * side > best + Level) return;
        var to = p - Met(p, at[tris[t]], at[tris[t + 1]], at[tris[t + 2]]);
        float far = to.sqrMagnitude;
        if (far > best + Level) return;
        float sure = side / Mathf.Max(Mathf.Sqrt(far), 1e-6f);
        if (far > best - Level && Mathf.Abs(sure) <= Mathf.Abs(facing)) return;
        best = Mathf.Min(best, far);
        facing = Mathf.Abs(sure) < 1e-6f ? 1e-6f : sure;
        off = to;
        way = new Vector3(face.x, face.y, face.z);
    }

    static Vector3 Met(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a;
        var bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b;
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));
        var cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c;
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6));
        float whole = 1f / (va + vb + vc);
        return a + ab * (vb * whole) + ac * (vc * whole);
    }
}
