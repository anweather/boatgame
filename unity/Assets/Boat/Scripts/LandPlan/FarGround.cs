// The far ground of an island with broken cliffs (#1660): every fourth point of its grid as before, but round the hole the broken rock stands in the grid's own small squares, so the rock's hole is the same near and far. A small point on the side of a big square lies on that side's line, and the big square is a fan that has those points too: a point the one has and the other has not gapes far from the world's middle, where places are rounded (#1804).
using System;
using System.Collections.Generic;
using UnityEngine;

public static class FarGround
{
    public const int Every = 4;

    public static (Vector3[] verts, int[] from, int[] tris) Of(float[] heights, int n, float step, float half, Func<int, int, bool> hole)
    {
        int m = (n - 1) / Every, w = m + 1;
        var verts = new List<Vector3>(w * w);
        var from = new List<int>(w * w);
        var tris = new List<int>();
        int Point(int i, int j, float up)
        {
            verts.Add(new Vector3(i * step - half, up, j * step - half));
            from.Add(j * n + i);
            return verts.Count - 1;
        }
        for (int j = 0; j < w; j++)
            for (int i = 0; i < w; i++) Point(i * Every, j * Every, heights[j * Every * n + i * Every]);
        var gone = new int[m * m];
        for (int j = 0; j < m * Every; j++)
            for (int i = 0; i < m * Every; i++)
                if (hole(i, j)) gone[j / Every * m + i / Every]++;
        bool Big(int i, int j) => i >= 0 && j >= 0 && i < m && j < m && gone[j * m + i] == 0;
        var small = new Dictionary<int, int>();
        int Small(int i, int j)
        {
            int u = i % Every, v = j % Every, a = i / Every, b = j / Every;
            if (u == 0 && v == 0) return b * w + a;
            if (small.TryGetValue(j * n + i, out int known)) return known;
            float up = heights[j * n + i];
            if (v == 0 && (Big(a, b) || Big(a, b - 1))) up = Mathf.Lerp(heights[j * n + a * Every], heights[j * n + (a + 1) * Every], u / (float)Every);
            else if (u == 0 && (Big(a, b) || Big(a - 1, b))) up = Mathf.Lerp(heights[b * Every * n + i], heights[(b + 1) * Every * n + i], v / (float)Every);
            return small[j * n + i] = Point(i, j, up);
        }
        void Square(int a, int b, int c, int d)
        {
            tris.Add(a);
            tris.Add(c);
            tris.Add(b);
            tris.Add(b);
            tris.Add(c);
            tris.Add(d);
        }
        bool Cut(int i, int j) => i >= 0 && j >= 0 && i < m && j < m && gone[j * m + i] is > 0 and < Every * Every;
        bool BesideSmall(int a, int b) => Cut(a - 1, b) || Cut(a + 1, b) || Cut(a, b - 1) || Cut(a, b + 1);
        void Fanned(int a, int b)
        {
            int i = a * Every, j = b * Every, middle = Point(i + Every / 2, j + Every / 2, heights[(j + Every / 2) * n + i + Every / 2]);
            void Side(bool shared, int i0, int j0, int di, int dj)
            {
                int each = shared ? 1 : Every;
                for (int t = 0; t < Every; t += each)
                {
                    tris.Add(middle);
                    tris.Add(Small(i0 + di * t, j0 + dj * t));
                    tris.Add(Small(i0 + di * (t + each), j0 + dj * (t + each)));
                }
            }
            Side(Cut(a - 1, b), i, j, 0, 1);
            Side(Cut(a, b + 1), i, j + Every, 1, 0);
            Side(Cut(a + 1, b), i + Every, j + Every, 0, -1);
            Side(Cut(a, b - 1), i + Every, j, -1, 0);
        }
        for (int b = 0; b < m; b++)
            for (int a = 0; a < m; a++)
            {
                if (Big(a, b) && BesideSmall(a, b)) Fanned(a, b);
                else if (Big(a, b)) Square(b * w + a, b * w + a + 1, (b + 1) * w + a, (b + 1) * w + a + 1);
                else if (gone[b * m + a] < Every * Every)
                    for (int j = b * Every; j < (b + 1) * Every; j++)
                        for (int i = a * Every; i < (a + 1) * Every; i++)
                            if (!hole(i, j)) Square(Small(i, j), Small(i + 1, j), Small(i, j + 1), Small(i + 1, j + 1));
            }
        return (verts.ToArray(), from.ToArray(), tris.ToArray());
    }
}
