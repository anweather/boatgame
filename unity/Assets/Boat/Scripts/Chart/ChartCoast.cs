using System.Collections.Generic;
using UnityEngine;

// An island's coast as points on so many bearings from its middle (#1568, ChartOutline.Strokes of them), north up, the farthest one from the middle: looked for from the sea inward on the island's own plan. On a bearing with only water it is drawn in, never to the middle. It is the same for ever, so whoever asks keeps it.
public static class ChartCoast
{
    const int Looks = 48;
    const float LeastShare = 0.3f;

    public static Vector2[] Of(Chart chart, ChartedIsland island) => Of(ChartIslands.PlanOf(chart, island, new List<IslandPlan>()), island.half);

    public static Vector2[] Of(IslandPlan plan, float half)
    {
        var coast = new Vector2[ChartOutline.Strokes];
        var offs = new float[ChartOutline.Strokes];
        float most = 0f;
        for (int k = 0; k < ChartOutline.Strokes; k++)
        {
            float a = k * 2f * Mathf.PI / ChartOutline.Strokes;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float off = 0f;
            for (int s = Looks; plan != null && s > 0; s--)
            {
                if (plan.Height(plan.centre + way * (half * s / Looks)) <= 0f) continue;
                off = half * s / Looks;
                break;
            }
            offs[k] = off;
            most = Mathf.Max(most, off);
        }
        for (int k = 0; k < ChartOutline.Strokes; k++)
        {
            float a = k * 2f * Mathf.PI / ChartOutline.Strokes;
            coast[k] = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (most > 0f ? Mathf.Max(offs[k] / most, LeastShare) : 1f);
        }
        return coast;
    }
}
