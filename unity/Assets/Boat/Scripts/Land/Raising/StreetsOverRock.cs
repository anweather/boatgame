using System.Collections.Generic;
using UnityEngine;

// The heights broken rock is laid by on a great city's island whose streets are worn ground (#1790, brief 503): the island's own, but let down under every street by as much as the wide grid stands over the street's own finer ground, and Under more, at those corners only that no wide cell shares; so where rock and a street meet it is the street that shows, and the rock ends under its edge. A rock that is held along the edge of its hole (LayerPage.heldEdges) is laid by the island's own heights instead and leaves out every square of a street's finer ground (Covered). On an island with the pass through broken ledges they are the hill as it was before the pass (704), so that no cliff is made of its cleft.
public static class StreetsOverRock
{
    public const float Under = 0.12f;
    const int Looks = 4;

    public static float[] Heights(RaisedIsland island)
    {
        var plan = island.plan;
        if (LedgesGround.In(plan.made) is { } ledges) return BeforeTheLedges(island, ledges);
        if (!plan.streetsByTheMetre || plan.made is not IWorkedLand worked) return island.heights;
        int n = island.n;
        float step = island.step;
        var fine = Fine(plan, worked, n, step, n);
        var over = new float[n * n];
        GridRows.Each(n - 1, j =>
        {
            for (int i = 0; i < n - 1; i++)
                if (fine[j * n + i]) over[j * n + i] = Stands(island, i, j);
        });
        var laid = (float[])island.heights.Clone();
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int k = j * n + i;
                if (fine[k] && fine[k - 1] && fine[k - n] && fine[k - n - 1]) laid[k] -= Under + Mathf.Max(Mathf.Max(over[k], over[k - 1]), Mathf.Max(over[k - n], over[k - n - 1]));
            }
        return laid;
    }

    static float[] BeforeTheLedges(RaisedIsland island, LedgesGround ledges)
    {
        var (n, step, half) = (island.n, island.step, island.plan.half);
        var laid = (float[])island.heights.Clone();
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(i * step - half, j * step - half);
                if (ledges.Share(local) > 0f) laid[j * n + i] = ledges.before.Shape(local, out _, out _, out _);
            }
        });
        return laid;
    }

    public static bool[] Covered(RaisedIsland island) => island.plan.streetsByTheMetre && island.plan.made is IWorkedLand worked ? Fine(island.plan, worked, island.n - 1, island.step, island.n - 1) : null;

    static bool[] Fine(IslandPlan plan, IWorkedLand worked, int rows, float step, int wide)
    {
        var fine = new bool[rows * wide];
        foreach (var a in worked.Fine(plan.centre))
        {
            var local = a.centre - plan.centre + Vector2.one * plan.half;
            fine[Mathf.FloorToInt(local.y / step) * wide + Mathf.FloorToInt(local.x / step)] = true;
        }
        return fine;
    }

    static float Stands(RaisedIsland island, int i, int j)
    {
        var plan = island.plan;
        int k = j * island.n + i;
        float most = 0f, a = island.heights[k], b = island.heights[k + 1], c = island.heights[k + island.n], d = island.heights[k + island.n + 1];
        for (int y = 0; y <= Looks; y++)
            for (int x = 0; x <= Looks; x++)
            {
                float u = x / (float)Looks, v = y / (float)Looks;
                most = Mathf.Max(most, IslandPlan.Between(a, b, c, d, u, v) - plan.DrawnFine(plan.centre + new Vector2(-plan.half + (i + u) * island.step, -plan.half + (j + v) * island.step), out _, out _));
            }
        return most;
    }
}
