using System.Collections.Generic;
using UnityEngine;

// The corners a finer ground leaves out along a side it shares with a coarser one (#1804): a corner that lies on the other's long edge is on that edge in the island's own metres and off it by a few millimetres once the place in the world and the camera's sums are rounded, so far from the world's middle the ground gaped there in rows of black dots. Along such a side the finer triangles reach to the coarser one's corners and to no others; a square whose corners were moved so is split the other way where its own split would turn a face over or lay it on a line.
public static class SharedSide
{
    public static int Kept(int along, int coarser) => coarser * ((2 * along + coarser - 1) / (2 * coarser));

    public static int[] Whole(int[] tris)
    {
        var kept = new List<int>(tris.Length);
        for (int m = 0; m < tris.Length; m += 3)
        {
            int a = tris[m], b = tris[m + 1], c = tris[m + 2];
            if (a != b && b != c && c != a) kept.AddRange(new[] { a, b, c });
        }
        return kept.ToArray();
    }
}

public sealed partial class FineGround
{
    int OfNeighbour(int i, int j) => i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Holds(i, j) ? Every(j * n + i) : Left(i, j) ? 1 : k;

    void MeetsTheCoarser()
    {
        var leftOut = new Dictionary<int, int>();
        foreach (int cell in cells)
        {
            int i = cell % n, j = cell / n, every = Every(cell);
            void Side(int coarser, int a, int b, int da, int db)
            {
                if (coarser <= every) return;
                int At(int t) => index[(long)(j * k + b + db * t) * side + (i * k + a + da * t)];
                for (int t = every; t < k; t += every)
                    if (SharedSide.Kept(t, coarser) is var kept && kept != t) leftOut[At(t)] = At(kept);
            }
            Side(OfNeighbour(i - 1, j), 0, 0, 0, 1);
            Side(OfNeighbour(i + 1, j), k, 0, 0, 1);
            Side(OfNeighbour(i, j - 1), 0, 0, 1, 0);
            Side(OfNeighbour(i, j + 1), 0, k, 1, 0);
        }
        int One(int corner) => twinOf != null && twinOf.TryGetValue(corner, out int one) ? one : corner;
        int Met(int corner) => leftOut.TryGetValue(One(corner), out int kept) ? kept : corner;
        float Up(int a, int b, int c)
        {
            if (a == b || b == c || c == a) return float.MaxValue;
            Vector3 along = verts[b] - verts[a], across = verts[c] - verts[a];
            return along.z * across.x - along.x * across.z;
        }
        for (int m = 0; m < tris.Length; m += 6)
        {
            bool level = One(tris[m + 3]) == One(tris[m]);
            int p = Met(tris[m]), r = Met(tris[m + 1]), q = Met(tris[m + (level ? 5 : 2)]), d = Met(tris[m + (level ? 2 : 5)]);
            bool moved = p != tris[m] || r != tris[m + 1] || q != tris[m + (level ? 5 : 2)] || d != tris[m + (level ? 2 : 5)];
            for (int t = m; t < m + 6; t++) tris[t] = Met(tris[t]);
            if (!moved) continue;
            float byPD = Mathf.Min(Up(p, r, d), Up(p, d, q)), byQR = Mathf.Min(Up(p, r, q), Up(q, r, d));
            if (level ? byPD > 0f || byQR <= byPD : byQR > 0f || byPD <= byQR) continue;
            if (level) (tris[m + 2], tris[m + 3], tris[m + 4], tris[m + 5]) = (q, q, r, d);
            else (tris[m + 2], tris[m + 3], tris[m + 4], tris[m + 5]) = (d, p, d, q);
        }
        tris = SharedSide.Whole(tris);
    }
}
