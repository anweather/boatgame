using System.Collections.Generic;
using UnityEngine;

// The village's smokehouse as numbers (X30; GLOSSARY: village works, "smoke over a hut by the dock and fish on racks"): a small round house of the huts' wattle and thatch, its door to the place looked from, on the first level ground clear of every hut, every other house (the grown village's rooms, by their reach), the things laid by the dock (the shelf of moulds, the new mast, the flax rack, the canoe's trestles) and every worn path's line (B426: it stood on the shelf of moulds and the way from the dock to the canoe yard); looked for first by the dock's landward end (ByTheDock, from OffTheWalk to either side of the walk up from it), then just outside the ring of huts from the village's back (Rings); none where no level ground is clear.
public static class SmokehousePlan
{
    public const float OffTheWalk = 40f, Radius = 1.5f, Wall = 2.05f, RoofHigh = 1.8f, Clear = 1.2f, Level = 0.35f, AboveSea = 1f, AngleStep = 10f, Widest = 130f;
    public static readonly float[] Rings = { 14f, 15.5f, 17f, 18.5f, 20f };
    public static readonly float[] ByTheDock = { 5f, 6.5f, 8f, 9.5f, 11f };

    public static HutPlan.Hut Shaped(Vector3 at, float doorTo)
    {
        float f = HutPlan.Overhang / (Radius + HutPlan.Overhang);
        float drop = RoofHigh * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
        return new HutPlan.Hut(at, Radius, Wall, RoofHigh, Wall - drop, doorTo);
    }

    public static HutPlan.Hut? Find(IReadOnlyList<HutPlan.Hut> huts, Vector3 middle, float facing, System.Func<Vector2, float> height, IReadOnlyList<(Vector2 at, float reach)> others = null, float[] rings = null, float fewest = 0f, IReadOnlyList<WornPath> paths = null)
    {
        foreach (float ring in rings ?? Rings)
            for (float off = fewest; off <= Widest; off += AngleStep)
                for (int side = -1; side <= 1; side += 2)
                {
                    if (off == 0f && side > 0) continue;
                    float a = facing + 180f + side * off;
                    var flat = middle + Quaternion.Euler(0f, a, 0f) * Vector3.forward * ring;
                    if (!ClearOf(huts, flat) || !ClearOf(others, flat) || !ClearOf(paths, flat)) continue;
                    float y = height(new Vector2(flat.x, flat.z));
                    if (y < AboveSea || !LevelAt(flat, y, height)) continue;
                    return Shaped(new Vector3(flat.x, y, flat.z), a + 180f);
                }
        return null;
    }

    static bool ClearOf(IReadOnlyList<HutPlan.Hut> huts, Vector3 at)
    {
        foreach (var h in huts)
        {
            float d = new Vector2(at.x - h.middle.x, at.z - h.middle.z).magnitude;
            if (d < h.r + Radius + Clear) return false;
        }
        return true;
    }

    static bool ClearOf(IReadOnlyList<(Vector2 at, float reach)> others, Vector3 at)
    {
        if (others == null) return true;
        foreach (var (o, reach) in others)
            if ((new Vector2(at.x, at.z) - o).magnitude < reach + Radius + Clear) return false;
        return true;
    }

    static bool ClearOf(IReadOnlyList<WornPath> paths, Vector3 at)
    {
        if (paths == null) return true;
        var on = new Vector2(at.x, at.z);
        foreach (var path in paths)
        {
            if (path.Area) continue;
            if (path.From(on, out float wide) < wide + Radius + Clear) return false;
        }
        return true;
    }

    static bool LevelAt(Vector3 at, float y, System.Func<Vector2, float> height)
    {
        float reach = Radius + HutPlan.Overhang;
        for (int k = 0; k < 8; k++)
        {
            var p = at + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * reach;
            if (Mathf.Abs(height(new Vector2(p.x, p.z)) - y) > Level) return false;
        }
        return true;
    }
}
