using System;
using UnityEngine;
using static StrangePalette;

// The open islands' trees with a drawn edge (#1709, IslandPlantShapesLeafed): the wide oak on its bent limbs, the hawthorn combed by the wind with may over it, and the flat-topped thorn tree of the dry scrub; and of the strange ones, the dry reef's fans of lace and the ash garden's rings of flowers and brush trees.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape LeafedOak(int shape, Level level, LeafSheet sheet, Color? dyed = null)
    {
        var l = new LeafBrush(900 + shape * 37, sheet) { dye = dyed ?? Color.white };
        var b = l.b;
        float lean = 0.4f + 0.4f * shape;
        Vector3 fork = V(lean * 0.3f, 2.6f, 0.2f), top = V(lean * 0.5f, 5.2f, 0.3f);
        var line = new[] { V(0f, -0.9f, 0f), V(0f, 0.5f, 0f), V(lean * 0.1f, 1.4f, 0.1f), fork, Vector3.Lerp(fork, top, 0.16f) };
        l.Trunk(LeafPicture.OakBark, line, new[] { 0.8f, 0.48f, 0.4f, 0.35f, 0.2f }, By(level, 7, 4, 2), By(level, 11, 6, 3), 0f, 0.61f, 0.7f, 0.4f, 5, 0.3f);
        for (int k = 0; k < By(level, 6, 4, 0); k++) l.Fin(LeafPicture.OakBark, Round(k * 1.05f + b.U(-0.3f, 0.3f)), b.U(1.1f, 1.8f), b.U(0.5f, 1f), 0.55f, 0.6f);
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
        l.Trunk(LeafPicture.DryBark, new[] { V(0f, -0.7f, 0f), V(-0.12f, high * 0.18f, 0f), fork }, new[] { 0.32f, 0.22f, 0.2f }, By(level, 4, 2, 1), By(level, 8, 5, 3), 0f, 0.61f, 0.8f, 0.3f, 4);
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

    static ForestShapes.Shape LacedFan(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(49500 + shape * 233, sheet);
        var b = l.b;
        l.tint = Color.Lerp(shape == 0 ? FanViolet : shape == 1 ? FanOchre : FanRed, shape == 0 ? FanVioletLit : shape == 1 ? FanOchreLit : FanRedLit, 0.5f) * 1.15f;
        for (int k = 0; k < By(level, 3, 2, 1); k++)
        {
            float a = level == Level.Far ? 0f : (k - 1f) * 0.42f, size = 2f * (k == 1 || level == Level.Far ? 1f : 0.78f) * b.U(0.95f, 1.08f);
            LeafBrush.Lit lit = p => (V(Mathf.Sin(a) + p.x * 0.2f, 0.45f, Mathf.Cos(a)).normalized, 0.55f + 0.2f * Mathf.Clamp01(p.y));
            l.Card(LeafPicture.SeaLace, V((k - 1f) * 0.12f, -0.1f, (k - 1f) * 0.1f), V((k - 1f) * 0.24f, 1f, 0.05f), V(Mathf.Sin(a), 0f, Mathf.Cos(a)), size, size * 1.3f, lit, 0.07f, 0.12f, level != Level.Far);
        }
        return l.Done(0.05f);
    }

    static ForestShapes.Shape LeafedBrushTree(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(40300 + shape * 131, sheet);
        var b = l.b;
        float high = shape == 0 ? 3.6f : 2.7f;
        var fork = V(0.18f, high * 0.42f, 0.05f);
        l.Trunk(LeafPicture.DryBark, new[] { V(0f, -0.2f, 0f), V(-0.1f, high * 0.2f, 0.06f), fork }, new[] { 0.16f, 0.11f, 0.1f }, By(level, 4, 2, 1), By(level, 7, 4, 3), 0.64f, 1f, 0.7f);
        const int Clumps = 5;
        Vector3[] at = new Vector3[Clumps], size = new Vector3[Clumps];
        for (int k = 0; k < Clumps; k++)
        {
            float a = k * 2.39996f, r = high * b.U(0.17f, 0.32f);
            at[k] = fork + V(Mathf.Sin(a) * r, high * b.U(0.26f, 0.46f), Mathf.Cos(a) * r);
            size[k] = V(0.62f, 0.4f, 0.62f);
            if (level != Level.Far) l.Bough(LeafPicture.DryBark, fork, at[k], 0.075f, 0.02f, By(level, 5, 3, 0), -0.08f, 0.64f, 1f, 0.5f, By(level, 2, 1, 0));
        }
        Crowned(l, at, size, LeafPicture.Pompom, LeafPicture.Pompom, By(level, 13, 7, 2), By(level, 86, 116, 175) * 0.01f, level, 0.3f, 0.3f);
        return l.Done(0.12f);
    }

    static ForestShapes.Shape LeafedRing(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(39100 + shape * 109, sheet);
        var b = l.b;
        int heads = By(level, 9, 6, 4);
        for (int k = 0; k < heads; k++)
        {
            float a = k * 2.39996f + shape, r = 0.46f * Mathf.Sqrt((k + 0.4f) / heads), high = b.U(0.2f, 0.4f);
            Vector3 foot = Round(a) * (r * 0.7f), top = Round(a) * r + V(0f, high, 0f);
            l.tint = ringColours[shape % 5] * b.U(0.88f, 1.1f);
            l.Flat(LeafPicture.Flower, top, V(Mathf.Sin(a) * 0.5f, 1f, Mathf.Cos(a) * 0.5f), By(level, 17, 22, 36) * 0.01f * b.U(0.8f, 1.15f), 1f, 0.12f);
            if (level != Level.Whole) continue;
            l.tint = RingLeaf * 1.6f;
            l.Strip(LeafPicture.DryBark, foot, top, Round(b.U() * 6.28f) * 0.006f, 0.68f, 0.72f, Vector3.up, 0.7f, 0.12f);
            l.Strip(LeafPicture.DryBark, foot, foot + V(b.U(-0.16f, 0.16f), b.U(0.08f, 0.2f), b.U(-0.16f, 0.16f)), Round(b.U() * 6.28f) * 0.018f, 0.68f, 0.72f, Vector3.up, 0.6f, 0.08f);
        }
        return l.Done(0.12f);
    }
}
