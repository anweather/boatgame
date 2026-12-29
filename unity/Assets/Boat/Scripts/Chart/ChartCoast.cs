using System.Collections.Generic;
using UnityEngine;

// An island's coast as points on so many bearings from its middle (#1568, ChartOutline.Strokes of them), north up, the farthest one from the middle: looked for from the sea inward on the island's own plan. It is the same for ever, so whoever asks keeps it.
public static class ChartCoast
{
    const int Looks = 48;

    public static Vector2[] Of(Chart chart, ChartedIsland island)
    {
        var coast = new Vector2[ChartOutline.Strokes];
        var plan = ChartIslands.PlanOf(chart, island, new List<IslandPlan>());
        float most = 0f;
        for (int k = 0; k < ChartOutline.Strokes; k++)
        {
            float a = k * 2f * Mathf.PI / ChartOutline.Strokes;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float off = island.half * 0.5f;
            for (int s = Looks; plan != null && s > 0; s--)
            {
                off = island.half * s / Looks;
                if (plan.Height(plan.centre + way * off) > 0f) break;
            }
            coast[k] = way * off;
            most = Mathf.Max(most, off);
        }
        for (int k = 0; k < ChartOutline.Strokes; k++) coast[k] /= Mathf.Max(most, 1f);
        return coast;
    }
}
