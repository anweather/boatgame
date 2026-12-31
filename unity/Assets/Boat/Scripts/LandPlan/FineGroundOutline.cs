using System.Collections.Generic;

// The corners a finer ground leaves out along a side it shares with a coarser one (#1804): a corner that lies on the other's long edge is on that edge in the island's own metres and off it by a few millimetres once the place in the world and the camera's sums are rounded, so far from the world's middle the ground gaped there in rows of black dots. Along such a side the finer triangles reach to the coarser one's corners and to no others.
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
    int OfNeighbour(int i, int j) => i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Holds(i, j) ? Every(j * n + i) : k;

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
        int Untwinned(int corner) => twinOf != null && twinOf.TryGetValue(corner, out int one) ? one : corner;
        int Met(int corner) => leftOut.TryGetValue(Untwinned(corner), out int kept) ? kept : corner;
        for (int m = 0; m < tris.Length; m += 6)
        {
            bool splitFromSideToSide = Untwinned(tris[m + 2]) == Untwinned(tris[m + 3]), acrossTheCorner = splitFromSideToSide && Met(tris[m]) == tris[m] && Met(tris[m + 1]) != tris[m + 1] && Met(tris[m + 2]) != tris[m + 2] && Met(tris[m + 5]) == tris[m + 5];
            if (acrossTheCorner) (tris[m + 2], tris[m + 3], tris[m + 4], tris[m + 5]) = (tris[m + 5], tris[m], tris[m + 5], tris[m + 2]);
        }
        for (int m = 0; m < tris.Length; m++) tris[m] = Met(tris[m]);
        tris = SharedSide.Whole(tris);
    }
}
