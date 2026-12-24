// The skin of the hollow's solid in one piece, with no seams: one point in every cell its surface passes through, on a grid whose lines stand close where the town is and far apart where nobody goes, two triangles an edge.
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowSkin
{
    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();

    static readonly int[] EdgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 }, EdgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };

    public static float[] Lines(float from, float to, System.Func<float, float> step)
    {
        var l = new List<float> { from };
        while (l[^1] < to) l.Add(l[^1] + step(l[^1]));
        return l.ToArray();
    }

    public static HollowSkin Made(HollowSolid of, float[] xs, float[] ys, float[] zs)
    {
        int nx = xs.Length, ny = ys.Length, nz = zs.Length;
        var solid = new float[(long)nx * ny * nz];
        LowWork.For(0, nz, k =>
        {
            for (int i = 0; i < nx; i++)
            {
                var c = of.At(xs[i], zs[k]);
                for (int j = 0; j < ny; j++) solid[(k * ny + j) * nx + i] = of.Rock(c, xs[i], ys[j], zs[k]);
            }
        });
        var skin = new HollowSkin();
        var place = new Dictionary<int, int>();
        var corner = new float[8];
        for (int k = 0; k < nz - 1; k++)
            for (int j = 0; j < ny - 1; j++)
                for (int i = 0; i < nx - 1; i++)
                {
                    int o = (k * ny + j) * nx + i, inside = 0;
                    for (int c = 0; c < 8; c++)
                    {
                        corner[c] = solid[o + (c & 1) + (c >> 1 & 1) * nx + (c >> 2) * nx * ny];
                        if (corner[c] > 0f) inside++;
                    }
                    if (inside == 0 || inside == 8) continue;
                    var sum = Vector3.zero;
                    int count = 0;
                    for (int e = 0; e < 12; e++)
                    {
                        float a = corner[EdgeA[e]], b = corner[EdgeB[e]];
                        if (a > 0f == b > 0f) continue;
                        sum += Vector3.Lerp(Corner(EdgeA[e]), Corner(EdgeB[e]), a / (a - b));
                        count++;
                    }
                    sum /= count;
                    place[o] = skin.at.Count;
                    skin.at.Add(new Vector3(Mathf.Lerp(xs[i], xs[i + 1], sum.x), Mathf.Lerp(ys[j], ys[j + 1], sum.y), Mathf.Lerp(zs[k], zs[k + 1], sum.z)));
                }
        for (int k = 1; k < nz - 1; k++)
            for (int j = 1; j < ny - 1; j++)
                for (int i = 1; i < nx - 1; i++)
                {
                    int o = (k * ny + j) * nx + i;
                    float here = solid[o];
                    skin.Edge(place, here, solid[o + 1], o, nx, nx * ny);
                    skin.Edge(place, here, solid[o + nx], o, nx * ny, 1);
                    skin.Edge(place, here, solid[o + nx * ny], o, 1, nx);
                }
        skin.Eased();
        return skin;
    }

    void Eased()
    {
        var sum = new Vector3[at.Count];
        var many = new int[at.Count];
        for (int t = 0; t < tris.Count; t += 3)
            for (int c = 0; c < 3; c++)
            {
                sum[tris[t + c]] += at[tris[t + (c + 1) % 3]] + at[tris[t + (c + 2) % 3]];
                many[tris[t + c]] += 2;
            }
        for (int i = 0; i < at.Count; i++)
            if (many[i] > 0) at[i] = Vector3.Lerp(at[i], sum[i] / many[i], 0.4f);
    }

    static Vector3 Corner(int c) => new(c & 1, c >> 1 & 1, c >> 2);

    void Edge(Dictionary<int, int> place, float here, float there, int o, int u, int v)
    {
        if (here > 0f == there > 0f) return;
        if (!place.TryGetValue(o, out int a) || !place.TryGetValue(o - u, out int b) || !place.TryGetValue(o - u - v, out int c) || !place.TryGetValue(o - v, out int d)) return;
        if ((at[a] - at[c]).sqrMagnitude > (at[b] - at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        if (here > 0f) (b, d) = (d, b);
        tris.Add(a); tris.Add(c); tris.Add(b);
        tris.Add(a); tris.Add(d); tris.Add(c);
    }
}
