// The skin of the worn gorge's solid a chunk at a time (#203): one point in every cell its surface passes through, set where the surface crosses the cell's edges, two triangles an edge, so that chunks side by side share their points; made on any thread, for CliffPiece to be drawn and CliffSolid to be stood on.
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeSkin
{
    public const int Cells = 32;

    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();

    static readonly int[] EdgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 }, EdgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };

    public static bool Meets(GorgeSolid of, CliffKey key) => Meets(of.Rock, key.Lo, key.Size);

    public static bool Meets(System.Func<Vector3, float> of, Vector3 lo, float size)
    {
        float step = size / 8f;
        bool rock = false, air = false;
        for (int k = 0; k <= 8; k++)
            for (int j = 0; j <= 8; j++)
                for (int i = 0; i <= 8; i++)
                {
                    float v = of(lo + new Vector3(i, j, k) * step);
                    if (v > -step * 0.9f) rock = true;
                    if (v < step * 0.9f) air = true;
                    if (rock && air) return true;
                }
        return false;
    }

    public static GorgeSkin Made(GorgeSolid of, CliffKey key) => Made(of.Rock, key.Lo, key.Cell);

    public static GorgeSkin Made(System.Func<Vector3, float> rock, Vector3 from, float cell, float wildest = 3.2f)
    {
        const int m = Cells + 3;
        var lo = from - Vector3.one * cell;
        var skin = new GorgeSkin();
        var solid = new float[m * m * m];
        for (int k = 0; k < m; k++)
            for (int i = 0; i < m; i++)
                for (int j = 0; j < m;)
                {
                    float v = rock(lo + new Vector3(i, j, k) * cell);
                    solid[(k * m + j) * m + i] = v;
                    int skip = 1;
                    float far = Mathf.Abs(v) - wildest;
                    if (far > 0f) skip = Mathf.Clamp(Mathf.FloorToInt(far * 0.45f / cell) + 1, 1, m - j);
                    for (int s = 1; s < skip; s++) solid[(k * m + j + s) * m + i] = v;
                    j += skip;
                }
        var place = new int[m * m * m];
        System.Array.Fill(place, -1);
        var corner = new float[8];
        for (int k = 0; k < m - 1; k++)
            for (int j = 0; j < m - 1; j++)
                for (int i = 0; i < m - 1; i++)
                {
                    int o = (k * m + j) * m + i, inside = 0;
                    for (int c = 0; c < 8; c++)
                    {
                        corner[c] = solid[o + (c & 1) + (c >> 1 & 1) * m + (c >> 2) * m * m];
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
                    place[o] = skin.at.Count;
                    skin.at.Add(lo + (new Vector3(i, j, k) + sum / count) * cell);
                }
        for (int k = 1; k <= Cells; k++)
            for (int j = 1; j <= Cells; j++)
                for (int i = 1; i <= Cells; i++)
                {
                    int o = (k * m + j) * m + i;
                    float here = solid[o];
                    skin.Edge(place, here, solid[o + 1], o, m, m * m);
                    skin.Edge(place, here, solid[o + m], o, m * m, 1);
                    skin.Edge(place, here, solid[o + m * m], o, 1, m);
                }
        return skin;
    }

    static Vector3 Corner(int c) => new(c & 1, c >> 1 & 1, c >> 2);

    void Edge(int[] place, float here, float there, int o, int u, int v)
    {
        if (here > 0f == there > 0f) return;
        int a = place[o], b = place[o - u], c = place[o - u - v], d = place[o - v];
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        if ((at[a] - at[c]).sqrMagnitude > (at[b] - at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        if (here > 0f) (b, d) = (d, b);
        tris.Add(a); tris.Add(c); tris.Add(b);
        tris.Add(a); tris.Add(d); tris.Add(c);
    }
}
