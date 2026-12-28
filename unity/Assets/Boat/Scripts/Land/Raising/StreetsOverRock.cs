using System.Collections.Generic;
using UnityEngine;

// The heights broken rock is laid by on a great city's island whose streets are worn ground (#1790, brief 503): the island's own, but let down under every street by as much as the wide grid stands over the street's own finer ground, and Under more, at those corners only that no wide cell shares; so where rock and a street meet it is the street that shows, and the rock ends under its edge.
public static class StreetsOverRock
{
    public const float Under = 0.12f;
    const int Looks = 4;

    public static float[] Heights(RaisedIsland island)
    {
        var plan = island.plan;
        if (!plan.streetsByTheMetre || plan.made is not IWorkedLand worked) return island.heights;
        int n = island.n;
        float step = island.step;
        var fine = new bool[n * n];
        foreach (var a in worked.Fine(plan.centre))
        {
            var local = a.centre - plan.centre + Vector2.one * plan.half;
            fine[Mathf.FloorToInt(local.y / step) * n + Mathf.FloorToInt(local.x / step)] = true;
        }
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
