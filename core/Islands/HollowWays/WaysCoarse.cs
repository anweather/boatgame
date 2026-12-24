using System;
using UnityEngine;

// A chunk of a cave's skin on a lattice of any number of cells, by the same sums as GorgeSkin, for the rock seen from far.
public static class WaysCoarse
{
    static readonly int[] EdgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 }, EdgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };

    public static void Into(GorgeSkin skin, Func<Vector3, float> rock, float[][] lines)
    {
        int m = lines[0].Length;
        var solid = new float[m * m * m];
        for (int k = 0; k < m; k++)
            for (int j = 0; j < m; j++)
                for (int i = 0; i < m; i++) solid[(k * m + j) * m + i] = rock(new Vector3(lines[0][i], lines[1][j], lines[2][k]));
        var place = new int[solid.Length];
        Array.Fill(place, -1);
        var corner = new float[8];
        for (int k = 0; k < m - 1; k++)
            for (int j = 0; j < m - 1; j++)
                for (int i = 0; i < m - 1; i++)
                {
                    int o = (k * m + j) * m + i, inside = 0;
                    for (int c = 0; c < 8; c++) if ((corner[c] = solid[o + (c & 1) + (c >> 1 & 1) * m + (c >> 2) * m * m]) > 0f) inside++;
                    if (inside is 0 or 8) continue;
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
                    skin.at.Add(new Vector3(Mathf.Lerp(lines[0][i], lines[0][i + 1], sum.x), Mathf.Lerp(lines[1][j], lines[1][j + 1], sum.y), Mathf.Lerp(lines[2][k], lines[2][k + 1], sum.z)));
                }
        for (int k = 1; k < m - 2; k++)
            for (int j = 1; j < m - 2; j++)
                for (int i = 1; i < m - 2; i++)
                {
                    int o = (k * m + j) * m + i;
                    Edge(skin, place, solid[o], solid[o + 1], o, m, m * m);
                    Edge(skin, place, solid[o], solid[o + m], o, m * m, 1);
                    Edge(skin, place, solid[o], solid[o + m * m], o, 1, m);
                }
    }

    static Vector3 Corner(int c) => new(c & 1, c >> 1 & 1, c >> 2);

    static void Edge(GorgeSkin skin, int[] place, float here, float there, int o, int u, int v)
    {
        if (here > 0f == there > 0f) return;
        int a = place[o], b = place[o - u], c = place[o - u - v], d = place[o - v];
        if (a < 0 || b < 0 || c < 0 || d < 0) return;
        if ((skin.at[a] - skin.at[c]).sqrMagnitude > (skin.at[b] - skin.at[d]).sqrMagnitude) (a, b, c, d) = (b, c, d, a);
        if (here > 0f) (b, d) = (d, b);
        skin.tris.AddRange(new[] { a, c, b, a, d, c });
    }
}
