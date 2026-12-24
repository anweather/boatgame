using System.Collections.Generic;
using UnityEngine;

// How far a place by a city's wall is from the water and its waterfront (C52, C55).
public static class CityWallWater
{
    public const float ShoreClear = 10f;
    public const float ShoreReach = 120f, ShoreStep = 0.5f, WaterfrontClear = 15f;

    public static bool NearTheWaterfront(CityPlan plan, Vector2 p)
    {
        foreach (var e in plan.waterfront)
        {
            foreach (var q in e.line)
                if ((q - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
            foreach (var q in e.edge)
                if ((q - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
        }
        if ((plan.quay - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
        if (plan.shipyard != null && CityWallOutside.FromPlot(plan.shipyard, p) < WaterfrontClear) return true;
        return false;
    }

    public static float FromWater(IslandShape shape, Vector2 p, float sea, float most = ShoreReach) => NearestWater(shape, p, sea, out _, most);

    public static float NearestWater(IslandShape shape, Vector2 p, float sea, out Vector2 way, float most = ShoreReach)
    {
        way = Vector2.zero;
        if (Wet(shape, p, sea)) return 0f;
        for (float r = ShoreStep * 0.5f; r <= most; r += ShoreStep * 0.5f)
        {
            int bearings = Mathf.Clamp(Mathf.CeilToInt(r * 8f), 16, 256);
            for (int k = 0; k < bearings; k++)
            {
                var d = IslandShape.Compass(k * 360f / bearings);
                if (Wet(shape, p + d * r, sea))
                {
                    way = d;
                    return r;
                }
            }
        }
        return float.MaxValue;
    }

    public static bool Wet(IslandShape shape, Vector2 p, float sea)
    {
        float h = shape.Height(p, out _, out bool lake);
        return h < sea || lake;
    }
}
