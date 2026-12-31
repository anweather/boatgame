using UnityEngine;
using static StrangePalette;

// The ohia (#1807), the tree that comes first onto new lava and lives longest there: a grey trunk that leans and twists, few boughs that fork, and the leaves in close round heads with the red flowers on the side of the sun. Beside it the same tree with a drawn edge out of the volcano's own leaf sheet (LeafSheet.Lava), flowers in the outer cards alone.
public static partial class IslandPlantShapes
{
    const int OhiaHeads = 8;

    static float OhiaHigh(int shape) => shape == 0 ? 7.9f : shape == 1 ? 6.2f : 9.2f;

    static Vector3[] OhiaStem(int shape, float high) => new[] { V(0f, -0.8f, 0f), V(0f, 0.25f, 0f), V(0.16f - 0.12f * shape, high * 0.16f, 0.1f), V(-0.1f, high * 0.3f, 0.2f - 0.15f * shape), V(0.14f, high * 0.46f, 0.02f) };

    static void OhiaCrown(PlantBrush b, int shape, float high, Vector3 fork, Vector3[] at, Vector3[] size, float swollen)
    {
        for (int k = 0; k < at.Length; k++)
        {
            float a = k * 2.39996f + shape, t = k / (at.Length - 1f), reach = high * Mathf.Lerp(0.34f, 0.06f, t * t) * b.U(0.85f, 1.12f), r = high * b.U(0.135f, 0.175f) * swollen;
            at[k] = fork + V(Mathf.Sin(a) * reach, high * Mathf.Lerp(0.2f, 0.47f, t) + high * b.U(-0.03f, 0.03f), Mathf.Cos(a) * reach);
            size[k] = V(r, r * 0.68f, r);
        }
    }

    static ForestShapes.Shape Ohia(int shape, Level level)
    {
        var b = new PlantBrush(41300 + shape * 67);
        float high = OhiaHigh(shape);
        var stem = OhiaStem(shape, high);
        var fork = stem[^1];
        if (level == Level.Far) b.Stem(V(0f, -0.2f, 0f), fork, 0.34f, OhiaBark);
        else b.Tube(stem, new[] { 0.52f, 0.36f, 0.28f, 0.25f, 0.18f }, By(level, 9, 5, 3), OhiaBark * 0.75f, OhiaBark, 0.3f);
        Vector3[] at = new Vector3[OhiaHeads], size = new Vector3[OhiaHeads];
        OhiaCrown(b, shape, high, fork, at, size, 1f);
        for (int k = 0; k < OhiaHeads; k++)
        {
            Limb(b, level, Vector3.Lerp(stem[3], fork, b.U(0.3f, 1f)), at[k], 0.12f, OhiaBark);
            b.Lump(at[k], size[k] * By(level, 74, 80, 108) * 0.01f, By(level, 7, 6, 5), By(level, 3, 3, 2), OhiaDeep * 0.6f, Color.Lerp(OhiaDeep, OhiaLit, 0.4f), 0.45f, 0.2f, 0.45f);
            if (level != Level.Far) b.Leaves(at[k], size[k], By(level, 74, 24, 0), By(level, 34, 62, 0) * 0.01f, By(level, 20, 38, 0) * 0.01f, OhiaDeep, OhiaLit, 0.25f);
            for (int i = 0; i < By(level, 7, 3, 1); i++)
            {
                float u = i * 2.39996f + k, up = By(level, 55, 60, 95) * 0.01f, out_ = Mathf.Sqrt(1f - up * up);
                b.Lump(at[k] + V(Mathf.Sin(u) * out_ * size[k].x, up * size[k].y, Mathf.Cos(u) * out_ * size[k].z), V(1f, 0.8f, 1f) * By(level, 11, 17, 34) * 0.01f, By(level, 6, 5, 4), By(level, 3, 2, 2), OhiaRed * 0.55f, OhiaRed * 0.95f, 0.5f, 0.2f, 0.4f);
            }
        }
        return b.Done(0.22f);
    }

    static ForestShapes.Shape LeafedOhia(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(41300 + shape * 67, sheet);
        var b = l.b;
        float high = OhiaHigh(shape);
        var stem = OhiaStem(shape, high);
        var fork = stem[^1];
        var pale = new Color(1.5f, 1.45f, 1.4f, 1f);
        l.tint = pale;
        l.Trunk(LeafPicture.JungleBark, stem, new[] { 0.62f, 0.38f, 0.28f, 0.25f, 0.15f }, By(level, 9, 5, 2), By(level, 10, 6, 3), 0f, 0.61f, 0.8f, 0.45f, 4, 0.2f);
        for (int k = 0; k < By(level, 4, 3, 0); k++) l.Fin(LeafPicture.JungleBark, Round(k * 1.7f + shape + b.U(-0.3f, 0.3f)), b.U(0.7f, 1.2f), b.U(0.35f, 0.7f), 0.36f, 0.6f, 0.5f);
        Vector3[] at = new Vector3[OhiaHeads], size = new Vector3[OhiaHeads];
        OhiaCrown(b, shape, high, fork, at, size, By(level, 100, 100, 118) * 0.01f);
        for (int k = 0; k < OhiaHeads && level != Level.Far; k++)
        {
            var from = LeafBrush.On(stem, b.U(0.72f, 1f));
            l.tint = pale;
            l.Bough(LeafPicture.JungleBark, from, at[k], 0.13f, 0.035f, By(level, 6, 3, 0), -0.12f * (1f + k % 3), 0f, 0.61f, 0.6f, By(level, 4, 1, 0));
            if (level != Level.Whole) continue;
            foreach (float s in new[] { 0.9f, -0.9f }) l.Bough(LeafPicture.JungleBark, Vector3.Lerp(from, at[k], 0.6f), at[k] + Round(k * 2.39996f + shape + s) * (size[k].x * 0.55f) + V(0f, b.U(-0.1f, 0.3f), 0f), 0.055f, 0.018f, 4, 0.06f, 0f, 0.61f, 0.5f, 2);
        }
        l.tint = Color.white;
        for (int k = 0; k < OhiaHeads; k++)
        {
            bool flowers = level == Level.Whole ? (k + shape) % 4 != 0 : level == Level.Low ? (k + shape) % 2 != 0 : (k + shape) % 4 == 0;
            var lit = LeafBrush.Both(LeafBrush.Under(fork + V(0f, high * 0.32f, 0f), V(high * 0.48f, high * 0.3f, high * 0.48f), 0.24f), LeafBrush.Under(at[k], size[k], 0.24f));
            l.Clump(flowers ? LeafPicture.Pompom : LeafPicture.OhiaLeaf, LeafPicture.OhiaLeaf, at[k], size[k], By(level, 20, 8, 2), high * By(level, 135, 205, 350) * 0.001f, level == Level.Whole, k * 1.3f, lit, 0.4f);
        }
        return l.Done(0.25f);
    }
}
