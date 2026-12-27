using System.Collections.Generic;
using UnityEngine;

// A house's pad cut into sloping ground, as the village plans measure it (MountainPad, TundraPad): which way the ground falls, its lowest and highest place under the pad, and the sides where the pad is cut in or held up, with how high.
public static class VillagePadShape
{
    public static Vector2 Downhill(ISettlementGround ground, Vector2 c)
    {
        float dx = ground.Height(c.x + 2f, c.y) - ground.Height(c.x - 2f, c.y);
        float dz = ground.Height(c.x, c.y + 2f) - ground.Height(c.x, c.y - 2f);
        var d = new Vector2(-dx, -dz);
        return d.sqrMagnitude < 1e-6f ? Vector2.zero : d.normalized;
    }

    public static float Extreme(ISettlementGround ground, VillageRect rect, bool lowest)
    {
        float best = lowest ? float.MaxValue : float.MinValue;
        foreach (var p in rect.Points(1f))
        {
            float h = ground.Height(p.x, p.y);
            best = lowest ? Mathf.Min(best, h) : Mathf.Max(best, h);
        }
        return best;
    }

    public static IEnumerable<(Vector2 from, Vector2 to, float high)> Edges(ISettlementGround ground, VillageRect rect, float floor, bool cut, float least)
    {
        var c = rect.Corners;
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = c[k], b = c[(k + 1) % 4];
            float high = 0f, sum = 0f;
            for (int s = 0; s <= 8; s++)
            {
                var p = Vector2.Lerp(a, b, s / 8f);
                float over = ground.Height(p.x, p.y) - floor;
                sum += over;
                high = Mathf.Max(high, cut ? over : -over);
            }
            if ((sum > 0f) == cut && high >= least) yield return (a, b, high);
        }
    }
}
