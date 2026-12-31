using System.Collections.Generic;
using UnityEngine;

// Which squares of an island's grid the ground's fine skin is laid over: those within reach of an area of worked ground, each as fine as the finest area asks, but for the ones left to cut rock (brief 694, BrookSquares).
public sealed partial class FineGround
{
    void TakeAll(IReadOnlyList<FineArea> areas, Vector2 centre, HashSet<int> leaves)
    {
        float corner = step * 0.70711f;
        foreach (var a in areas)
        {
            float margin = a.grassy ? 0f : Margin, inside = a.grassy ? 0f : corner, round = new Vector2(a.wide, a.deep).magnitude * 0.5f + margin + corner;
            var low = a.centre - centre + new Vector2(half - round, half - round);
            for (int j = Mathf.Max(0, Mathf.FloorToInt(low.y / step) - 1); j < n - 1 && j <= (low.y + 2f * round) / step + 1f; j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt(low.x / step) - 1); i < n - 1 && i <= (low.x + 2f * round) / step + 1f; i++)
                    if ((leaves == null || !leaves.Contains(j * n + i)) && (!cells.Contains(j * n + i) || Every(j * n + i) > a.every) && a.Outside(centre + new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step)) - inside <= margin) Take(j * n + i, k % a.every == 0 ? a.every : 1);
        }
    }

    public static HashSet<int> Squares(IReadOnlyList<FineArea> areas, int n, float step, float half, Vector2 centre)
    {
        var g = new FineGround(n, step, half);
        g.TakeAll(areas, centre, null);
        return g.cells;
    }
}
