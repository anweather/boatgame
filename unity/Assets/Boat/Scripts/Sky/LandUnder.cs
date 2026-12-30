using System.Collections.Generic;
using UnityEngine;

// What light an island throws up on the belly of its own cloud (#1109, behind -find-the-way), as plain sums of what lies below it: the turquoise of shallow water over sand, the dull green of woods, nothing of the deep sea, each by its share of what the cloud stands over. It is a colour the cloud's foot is seen through and how strongly, so it dims with the day and is gone in the dark, when the cloud itself stays as a dark shape. No cloud is made here: whether an island has one is LandCloud's alone, and a low island narrower than 600 m has none.
public static class LandUnder
{
    public const string Flag = "-find-the-way";

    public const float DarkShape = 0.6f, ShallowTo = 11f, ShallowWhole = 0.3f, LeafWhole = 1f, LeafStrength = 0.45f, LitFrom = -0.02f, LitWhole = 0.12f, FootHigh = 420f;
    const int Rings = 7, Bearings = 14;

    public static readonly Vector3 Shallow = new(0.56f, 1.2f, 1.02f), Leaf = new(0.8f, 1.08f, 0.78f);

    public static float ByNight(float day, float stilled) => Mathf.Max(day, DarkShape * stilled);

    public static float Lit(float sunUp) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LitFrom, LitWhole, sunUp));

    public static (float shallow, float land) Shares(System.Func<Vector2, float> heightAt, Vector2 middle, float reach)
    {
        float shallow = 0f, land = 0f;
        for (int r = 0; r < Rings; r++)
        {
            float round = reach * Mathf.Sqrt((r + 0.5f) / Rings);
            for (int k = 0; k < Bearings; k++)
            {
                float a = (k + 0.5f * (r & 1)) * 2f * Mathf.PI / Bearings, high = heightAt(middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * round);
                if (high > 0f) land += 1f;
                else shallow += Mathf.Clamp01(1f + high / ShallowTo);
            }
        }
        return (shallow / (Rings * Bearings), land / (Rings * Bearings));
    }

    public static Vector4 Of(float shallow, float land)
    {
        float s = Mathf.Clamp01(shallow / ShallowWhole), l = Mathf.Clamp01(land / LeafWhole) * LeafStrength * (1f - s), all = s + l;
        if (all <= 0f) return Vector4.zero;
        var tint = (Shallow * s + Leaf * l) / all;
        return new Vector4(tint.x, tint.y, tint.z, all);
    }

    static readonly Dictionary<object, Vector4> known = new();

    public static Vector4 Of(IslandSeen island, LandCloud cloud)
    {
        if (known.TryGetValue(island.plan, out var kept)) return kept;
        if (known.Count > 200) known.Clear();
        var (shallow, land) = Shares(island.Height, island.centre + cloud.aside, cloud.reach * LandCloud.SeenWide);
        return known[island.plan] = Of(shallow, land);
    }
}
