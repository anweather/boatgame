using System.Collections.Generic;
using UnityEngine;

// Which squares of an island's grid the ground's fine skin is laid over: those within reach of an area of worked ground, each as fine as the finest area asks, but for the ones left to cut rock (brief 694, BrookSquares); beside those the skin ends on the rock as it lies there (sill), in its own steps, and not on the wide grid.
public sealed partial class FineGround
{
    HashSet<int> leaves;
    System.Func<Vector2, float, float> sill;

    bool Left(int i, int j) => leaves != null && leaves.Contains(j * n + i);

    float BesideRock(Vector2 local, float drawn)
    {
        const float Beside = 0.01f;
        int reach = Mathf.CeilToInt(Blend / step), ci = Mathf.FloorToInt((local.x + half) / step), cj = Mathf.FloorToInt((local.y + half) / step);
        float nearest = Blend;
        var into = local;
        for (int j = cj - reach; j <= cj + reach; j++)
            for (int i = ci - reach; i <= ci + reach; i++)
            {
                if (i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Holds(i, j)) continue;
                var low = new Vector2(i, j) * step - Vector2.one * half;
                var on = new Vector2(Mathf.Clamp(local.x, low.x, low.x + step), Mathf.Clamp(local.y, low.y, low.y + step));
                float away = (on - local).magnitude;
                bool rock = Left(i, j);
                if (!rock && away < Beside) return drawn;
                if (!rock || away >= nearest) continue;
                nearest = away;
                into = new Vector2(Mathf.Clamp(local.x, low.x + Beside, low.x + step - Beside), Mathf.Clamp(local.y, low.y + Beside, low.y + step - Beside));
            }
        return nearest < Blend ? sill(nearest < Beside ? into : local, drawn) : drawn;
    }

    void TakeAll(IReadOnlyList<FineArea> areas, Vector2 centre)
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
        g.TakeAll(areas, centre);
        return g.cells;
    }
}
