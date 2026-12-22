using UnityEngine;

// The grown home island's ground as the land shader draws it (C159): grass on slopes as steep as a wet tropical ridge carries it, on the ridge only (from RidgeFrom to RidgeFull metres up: the shore and the dock keep today's patches of sand among the grass, F65), earth not beach sand above the shore, and the ground's noise read round today's middle as the plants are; nothing for any other island.
public static class GrownGroundLook
{
    public const float GrassSteeper = 0.3f, RidgeFrom = 6f, RidgeFull = 12f;

    public static float SteeperAt(Vector4 grown, float y)
    {
        float t = Mathf.Clamp01((y - RidgeFrom) / (RidgeFull - RidgeFrom));
        return grown.x * t * t * (3f - 2f * t);
    }

    public const float WetFrom = 16f, WetFull = 60f;

    public static System.Func<Vector2, Vector2> WetOf(IslandPlan plan)
    {
        var g = plan.Grown;
        if (g == null) return null;
        return local =>
        {
            var xz = plan.centre + local;
            float outside = float.MaxValue;
            foreach (var p in g.kept) outside = Mathf.Min(outside, p.Outside(xz));
            float share = Mathf.Clamp01((outside - WetFrom) / (WetFull - WetFrom));
            return share <= 0f ? Vector2.zero : new Vector2(g.Wetness(xz), share * share * (3f - 2f * share));
        };
    }

    public static Vector4 Of(IslandPlan plan) => plan.Grown == null ? Vector4.zero : new Vector4(GrassSteeper, 1f, plan.AnchorShift.x, plan.AnchorShift.y);
}
