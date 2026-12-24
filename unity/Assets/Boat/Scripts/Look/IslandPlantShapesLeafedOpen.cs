using System;
using UnityEngine;

// The open islands' trees with a drawn edge (#1709, IslandPlantShapesLeafed): the wide oak on its bent limbs, the hawthorn combed by the wind with may over it, and the flat-topped thorn tree of the dry scrub.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape LeafedOak(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(900 + shape * 37, sheet);
        var b = l.b;
        float lean = 0.4f + 0.4f * shape;
        Vector3 fork = V(lean * 0.3f, 2.6f, 0.2f), top = V(lean * 0.5f, 5.2f, 0.3f);
        var line = new[] { V(0f, -0.3f, 0f), V(0f, 0.5f, 0f), V(lean * 0.1f, 1.4f, 0.1f), fork, top };
        l.Trunk(LeafPicture.OakBark, line, new[] { 0.8f, 0.48f, 0.4f, 0.36f, 0.14f }, By(level, 7, 4, 2), By(level, 11, 6, 3), 0f, 0.61f, 0.7f, 0.4f, 5, 0.3f);
        int limbs = shape == 1 ? 6 : 5, clumps = limbs + 3;
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            bool limb = k < limbs;
            float a = limb ? k * 2f * Mathf.PI / limbs + b.U(-0.3f, 0.3f) : k * 2.1f + shape, reach = limb ? b.U(2.6f, 3.9f) : 1.3f;
            at[k] = limb ? V(Mathf.Sin(a) * reach + fork.x, b.U(4.3f, 5.7f), Mathf.Cos(a) * reach + fork.z) : top + V(Mathf.Sin(a) * reach, 1.1f + 0.45f * (k - limbs), Mathf.Cos(a) * reach);
            float r = b.U(1.8f, 2.3f) * By(level, 100, 100, 118) * 0.01f;
            size[k] = V(r, r * 0.66f, r);
            if (!limb || level == Level.Far) continue;
            var from = fork + V(0f, b.U(-0.5f, 0.9f), 0f);
            l.Bough(LeafPicture.OakBark, from, at[k], 0.22f, 0.06f, By(level, 6, 4, 0), -0.45f + b.U(0f, 0.4f), 0f, 0.61f, 0.5f, By(level, 4, 2, 0));
            if (level == Level.Whole)
                for (int i = 0; i < 2; i++) l.Bough(LeafPicture.OakBark, Vector3.Lerp(from, at[k], 0.55f), at[k] + Round(a + (i == 0 ? 0.9f : -0.9f)) * 1.1f + V(0f, b.U(-0.3f, 0.6f), 0f), 0.09f, 0.025f, 4, 0.1f, 0f, 0.61f, 0.45f, 2);
        }
        Crowned(l, at, size, LeafPicture.Oak, LeafPicture.OakDeep, By(level, 20, 8, 2), By(level, 165, 255, 420) * 0.01f, level, 0.22f, 0.45f);
        return l.Done(0.3f);
    }

    static ForestShapes.Shape LeafedHawthorn(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(1300 + shape * 41, sheet);
        var b = l.b;
        var line = new[] { V(0f, -0.2f, 0f), V(0.05f, 0.7f, 0.12f), V(-0.05f, 1.35f, 0.5f), V(0f, 2.1f, 1.15f) };
        l.Trunk(LeafPicture.OakBark, line, new[] { 0.2f, 0.14f, 0.11f, 0.05f }, By(level, 6, 3, 1), By(level, 7, 4, 3), 0.64f, 1f, 0.6f);
        if (level != Level.Far)
            foreach (float s in new[] { 1f, -1f }) l.Bough(LeafPicture.OakBark, LeafBrush.On(line, 0.5f), V(0.7f * s, 2.05f, 1f), 0.06f, 0.02f, By(level, 4, 3, 0), 0.1f, 0.64f, 1f, 0.5f);
        const int clumps = 6;
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            float t = k / 5f;
            at[k] = V(b.U(-0.7f, 0.7f), Mathf.Lerp(1.75f, 2.7f, t) + b.U(-0.15f, 0.15f), Mathf.Lerp(0f, 2.2f, t));
            size[k] = V(0.72f, 0.4f, 0.85f) * (Mathf.Lerp(0.85f, 1.05f, Mathf.Sin(t * Mathf.PI)) * By(level, 100, 100, 120) * 0.01f);
        }
        var blown = shape == 0 ? LeafPicture.May : LeafPicture.OakDeep;
        Crowned(l, at, size, blown, shape == 0 ? LeafPicture.May : LeafPicture.Oak, By(level, 11, 5, 2), By(level, 92, 130, 195) * 0.01f, level, 0.25f, 0.4f);
        return l.Done(0.35f);
    }

    static ForestShapes.Shape LeafedUmbrella(int shape, Level level, LeafSheet sheet)
    {
        var plain = UmbrellaThorn(shape, Level.Far);
        float high = 0f, reach = 0f;
        foreach (var v in plain.verts) (high, reach) = (Mathf.Max(high, v.y), Mathf.Max(reach, Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z))));
        var l = new LeafBrush(30500 + shape * 47, sheet);
        var b = l.b;
        var fork = V(0.15f, high * 0.36f, 0.1f);
        l.Trunk(LeafPicture.DryBark, new[] { V(0f, -0.3f, 0f), V(-0.12f, high * 0.18f, 0f), fork }, new[] { 0.32f, 0.22f, 0.2f }, By(level, 4, 2, 1), By(level, 8, 5, 3), 0f, 0.61f, 0.8f, 0.3f, 4);
        int plates = By(level, 9, 8, 4);
        for (int k = 0; k < plates; k++)
        {
            float a = k * 2.39996f + shape, out2 = k == 0 ? 0f : reach * 0.62f * Mathf.Sqrt(k / (plates - 1f)), r = reach * b.U(0.36f, 0.46f) * By(level, 100, 104, 140) * 0.01f;
            var at = V(Mathf.Sin(a) * out2, high * Mathf.Lerp(0.93f, 0.84f, out2 / reach) - 0.12f, Mathf.Cos(a) * out2);
            if (level != Level.Far) l.Bough(LeafPicture.DryBark, fork - V(0f, 0.2f * b.U(), 0f), at - V(0f, 0.3f, 0f), 0.12f, 0.025f, By(level, 5, 3, 0), -0.2f, 0f, 0.61f, 0.5f, By(level, 3, 1, 0));
            l.Pad(LeafPicture.ThornFlat, LeafPicture.Thorn, at, V(r, r * 0.42f, r), By(level, 3, 2, 2), By(level, 5, 3, 0), level == Level.Whole, a, 0.35f, 0.4f);
        }
        return l.Done(0.3f);
    }
}
