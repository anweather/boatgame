// What a loose rock's shader is told corner by corner (667), in numbers its packed corner already has room for: how far the corner is from a broken edge (blue), how much moss may grow there (red), whether water stands at its foot (alpha), and in the lichen's third number which shape it has a number of its own and how round its edges are worn, 1 to 33; nought is no loose rock.
using System.Collections.Generic;
using UnityEngine;

public static class RockKnown
{
    public const int Shapes = 4;
    public const float EdgeReach = 0.5f, HardFrom = 26f, MossSunny = 0.18f, MossLow = 0.22f, MossHigh = 0.3f;

    public static float Told(RockShape shape, float own, int round) => 1f + (int)shape + Shapes * round + 0.1f + 0.8f * own;

    public static float MossOfPlace(float h, bool seaUpwind, float shelter, float damp) => damp * Smooth(seaUpwind ? 4f : 2f, seaUpwind ? 9f : 4f, h) * Mathf.Lerp(0.6f, 1f, Smooth(0f, RockWeathering.LeeRise, shelter));

    public static float MossAt(float place, Vector3 normal, float above, float high) => place * Mathf.Clamp01(MossSunny + 0.5f + 0.62f * normal.z) * (1f - Smooth(0.35f, 1f, above / (MossLow + MossHigh * high)));

    public static float DampOf(IMadeGround ground, Vector2 at)
    {
        if (ground == null) return 1f;
        var c = ground.LookAt(at);
        return Smooth(-0.02f, 0.1f, c.g - Mathf.Max(c.r, c.b));
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    internal static float[] Edges(IslandRocks.Made made, Vector3[] faces)
    {
        var edges = new float[faces.Length];
        GridRows.Each(made.rocks.Count, i =>
        {
            var r = made.rocks[i];
            if (r.shape == RockShape.Round && !RockCrag.Is(r.kind, r.size))
            {
                for (int k = 0; k < r.count; k++) edges[r.first + k] = 1f;
                return;
            }
            OfOne(made.verts, faces, r.first, r.count, edges);
        });
        return edges;
    }

    static void OfOne(Vector3[] verts, Vector3[] faces, int first, int count, float[] edges)
    {
        var places = new Dictionary<Vector3, int>();
        var at = new int[count];
        for (int k = 0; k < count; k++)
        {
            if (!places.TryGetValue(verts[first + k], out int p)) places[verts[first + k]] = p = places.Count;
            at[k] = p;
        }
        var beside = new Dictionary<(int, int), Vector3>();
        var hard = new HashSet<(int, int)>();
        static (int, int) Key(int a, int b) => a < b ? (a, b) : (b, a);
        float least = Mathf.Cos(HardFrom * Mathf.Deg2Rad);
        for (int k = 0; k < count; k++)
        {
            var key = Key(at[k], at[k / 3 * 3 + (k + 1) % 3]);
            if (beside.TryGetValue(key, out var other))
            {
                if (Vector3.Dot(other, faces[first + k]) < least) hard.Add(key);
            }
            else beside[key] = faces[first + k];
        }
        var far = new float[places.Count];
        System.Array.Fill(far, EdgeReach);
        for (int t = 0; t < count; t += 3)
            for (int e = 0; e < 3; e++)
            {
                int a = t + e, b = t + (e + 1) % 3, c = t + (e + 2) % 3;
                if (!hard.Contains(Key(at[a], at[b]))) continue;
                far[at[a]] = far[at[b]] = 0f;
                Vector3 pa = verts[first + a], ab = verts[first + b] - pa, ac = verts[first + c] - pa;
                far[at[c]] = Mathf.Min(far[at[c]], Vector3.Cross(ab, ac).magnitude / Mathf.Max(ab.magnitude, 1e-5f));
            }
        for (int k = 0; k < count; k++) edges[first + k] = far[at[k]] / EdgeReach;
    }
}
