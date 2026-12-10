using System.Collections.Generic;
using UnityEngine;

// Where a shore stands steep out of deep water (B160): the feet of an island's cliffs and rocky shores, each a point just out in the water with the way the shore faces and how high it rises there, found by walking round the island's shore from its plan alone (the same for every machine, D2).
public readonly struct SeaCliff
{
    public readonly Vector2 at, facing;
    public readonly float high;

    public SeaCliff(Vector2 at, Vector2 facing, float high)
    {
        this.at = at;
        this.facing = facing;
        this.high = high;
    }
}

public static class SeaCliffs
{
    public const float Spacing = 10f, Inland = 4f, RisesAtLeast = 3f, Out = 6f, DeepAtLeast = 2f, March = 8f, OutInWater = 1.5f, Slope = 1f;

    public static SeaCliff[] Of(IslandPlan p)
    {
        var feet = new List<SeaCliff>();
        float reach = p.Grown != null ? p.Extent.LandReach : p.half;
        float outer = reach * 1.25f + 60f;
        int ways = Mathf.Max(16, Mathf.CeilToInt(2f * Mathf.PI * reach / Spacing));
        for (int k = 0; k < ways; k++)
        {
            float a = k * 2f * Mathf.PI / ways;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (!Shore(p, d, outer, out var shore)) continue;
            var facing = Downhill(p, shore, d);
            float land = p.Height(shore - facing * Inland);
            if (land < RisesAtLeast) continue;
            if (p.Height(shore + facing * Out) > -DeepAtLeast) continue;
            float high = Mathf.Max(land, p.Height(shore - facing * Inland * 2f));
            feet.Add(new SeaCliff(shore + facing * OutInWater, facing, high));
        }
        return feet.ToArray();
    }

    static bool Shore(IslandPlan p, Vector2 d, float outer, out Vector2 shore)
    {
        float wet = outer;
        shore = p.centre + d * outer;
        if (p.Height(shore) >= 0f) return false;
        float dry = -1f;
        for (float r = outer - March; r > 0f; r -= March)
        {
            if (p.Height(p.centre + d * r) >= 0f) { dry = r; break; }
            wet = r;
        }
        if (dry < 0f) return false;
        for (int n = 0; n < 6; n++)
        {
            float mid = (wet + dry) * 0.5f;
            if (p.Height(p.centre + d * mid) >= 0f) dry = mid; else wet = mid;
        }
        shore = p.centre + d * wet;
        return true;
    }

    static Vector2 Downhill(IslandPlan p, Vector2 at, Vector2 fallback)
    {
        var g = new Vector2(p.Height(at + Vector2.right * Slope) - p.Height(at - Vector2.right * Slope), p.Height(at + Vector2.up * Slope) - p.Height(at - Vector2.up * Slope));
        return g.sqrMagnitude > 1e-8f ? -g.normalized : fallback;
    }
}
