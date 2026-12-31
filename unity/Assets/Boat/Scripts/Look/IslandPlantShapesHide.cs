using UnityEngine;
using static StrangePalette;

// What grows on the back that is lived on (#1807): the old thicket, many thin stems out of one root that have grown through and round each other, bent toward the tail by years of wind and riding, its leaves in close dark heads; the young thickets cut for poles; and the mane, weed as long as a boat that hangs down the steep hide where nothing can stand. With a drawn edge each is laid of cards out of the hide's own leaf sheet (LeafSheet.Hide).
public static partial class IslandPlantShapes
{
    const int OldHeads = 11, OldStems = 9;

    static Vector3[] OldStem(PlantBrush b, int k, Vector3 head)
    {
        float a = k * 2.39996f, r = 0.3f + 0.35f * b.U(), twist = a + 1.1f + 0.7f * b.U();
        return new[] { V(Mathf.Sin(a) * r * 1.5f, -0.4f, Mathf.Cos(a) * r * 1.5f), V(Mathf.Sin(a) * r, 0.25f, Mathf.Cos(a) * r), V(Mathf.Sin(twist) * 0.42f, head.y * 0.34f, Mathf.Cos(twist) * 0.42f + 0.15f), Vector3.Lerp(V(Mathf.Sin(twist) * 0.35f, head.y * 0.55f, 0.35f), head, 0.45f), head };
    }

    static void OldCrown(PlantBrush b, int shape, Vector3[] at, Vector3[] size)
    {
        float high = shape == 0 ? 4.1f : 3.5f;
        for (int k = 0; k < OldHeads; k++)
        {
            float a = k * 2.39996f + shape, t = k / (OldHeads - 1f), reach = Mathf.Lerp(2.5f, 0.3f, t * t) * b.U(0.88f, 1.1f), r = b.U(0.95f, 1.25f);
            at[k] = V(Mathf.Sin(a) * reach, high * Mathf.Lerp(0.72f, 1.05f, t) + b.U(-0.15f, 0.15f), Mathf.Cos(a) * reach * 1.12f + 0.55f);
            size[k] = V(r, r * 0.62f, r * 1.12f);
        }
    }

    static ForestShapes.Shape OldThicket(int shape, Level level)
    {
        var b = new PlantBrush(48900 + shape * 71);
        Vector3[] at = new Vector3[OldHeads], size = new Vector3[OldHeads];
        OldCrown(b, shape, at, size);
        for (int k = 0; k < By(level, OldStems, 6, 3); k++) b.Tube(OldStem(b, k, at[k]), new[] { 0.2f, 0.14f, 0.11f, 0.08f, 0.04f }, By(level, 6, 4, 3), ThicketWood * 0.8f, ThicketWood, 0.25f);
        for (int k = 0; k < OldHeads; k++)
        {
            b.Lump(at[k], size[k] * By(level, 78, 88, 108) * 0.01f, By(level, 7, 6, 5), By(level, 4, 3, 2), ThicketDeep * 0.55f, ThicketDeep, 0.4f, 0.2f, 0.4f);
            if (level != Level.Far) b.Leaves(at[k], size[k], By(level, 80, 24, 0), By(level, 30, 56, 0) * 0.01f, By(level, 15, 30, 0) * 0.01f, ThicketDeep, ThicketLit, 0.25f);
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape LeafedOldThicket(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(48900 + shape * 71, sheet);
        var b = l.b;
        Vector3[] at = new Vector3[OldHeads], size = new Vector3[OldHeads];
        OldCrown(b, shape, at, size);
        for (int k = 0; k < By(level, OldStems, 6, 3); k++) l.Trunk(LeafPicture.DryBark, OldStem(b, k, at[k]), new[] { 0.21f, 0.15f, 0.115f, 0.08f, 0.035f }, By(level, 8, 5, 3), By(level, 6, 4, 3), 0f, 0.61f, 0.7f, 0.2f, 3, 0.15f);
        for (int k = 0; k < OldHeads; k++)
        {
            var lit = LeafBrush.Both(LeafBrush.Under(V(0f, 3.4f, 0.55f), V(3.5f, 1.7f, 3.8f), 0.22f), LeafBrush.Under(at[k], size[k], 0.24f));
            l.Clump(LeafPicture.ThicketLeaf, LeafPicture.ThicketCore, at[k], size[k], By(level, 17, 8, 3), By(level, 112, 150, 230) * 0.01f, level == Level.Whole, k * 1.3f, lit, 0.35f);
        }
        return l.Done(0.18f);
    }

    static ForestShapes.Shape LeafedBackThicket(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(47500 + shape * 211, sheet);
        var b = l.b;
        const int heads = 6;
        for (int k = 0; k < heads; k++)
        {
            float a = k * 2.39996f + shape, high = k == 0 ? 1.55f : b.U(0.75f, 1.3f), r = k == 0 ? 0.1f : b.U(0.45f, 0.75f);
            var head = V(Mathf.Sin(a) * r, high, Mathf.Cos(a) * r + 0.25f);
            if (level != Level.Far) l.Bough(LeafPicture.DryBark, V(Mathf.Sin(a) * 0.14f, -0.1f, Mathf.Cos(a) * 0.14f), head, 0.045f, 0.018f, By(level, 4, 3, 0), 0.06f, 0f, 0.61f, 0.6f, By(level, 2, 1, 0));
            var size = V(0.5f, 0.4f, 0.56f);
            var lit = LeafBrush.Both(LeafBrush.Under(V(0f, 1f, 0.25f), V(1.1f, 0.9f, 1.2f), 0.25f), LeafBrush.Under(head, size, 0.25f));
            l.Clump(LeafPicture.ThicketLeaf, LeafPicture.ThicketCore, head, size, By(level, 11, 5, 2), By(level, 62, 88, 130) * 0.01f, level == Level.Whole, k * 1.3f, lit, 0.4f);
        }
        return l.Done(0.15f);
    }

    static ForestShapes.Shape Mane(int shape, Level level)
    {
        var b = new PlantBrush(49300 + shape * 73);
        int locks = By(level, 22, 11, 5);
        for (int k = 0; k < locks; k++)
        {
            float x = Mathf.Lerp(-1.5f, 1.5f, (k + b.U()) / locks);
            b.Blade(V(x, 0.04f, b.U(-1.6f, 0.2f)), V(b.U(-0.16f, 0.16f), 0.13f, 1f), b.U(1.7f, 3.2f), By(level, 13, 22, 46) * 0.01f, 0.16f, HairDeep, k % 3 == 0 ? HairTip : HairMid, By(level, 3, 2, 1));
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape LeafedMane(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(49300 + shape * 73, sheet);
        var b = l.b;
        LeafBrush.Lit lit = p => ((Vector3.up + V(p.x * 0.22f, 0f, 0.15f)).normalized, Mathf.Clamp01(0.5f + p.y * 1.6f));
        int locks = By(level, 7, 4, 2);
        for (int k = 0; k < locks; k++)
        {
            float x = level == Level.Far ? (k - 0.5f) * 1.3f : Mathf.Lerp(-1.15f, 1.15f, (k + 0.5f) / locks) + b.U(-0.2f, 0.2f), up = 0.07f + 0.05f * (k % 3), tone = b.U(0.82f, 1.15f);
            l.tint = new Color(tone * b.U(0.95f, 1.12f), tone, tone * 0.95f, 1f);
            l.Card(LeafPicture.ManeLock, V(x, up, level == Level.Far ? -1.7f : b.U(-1.9f, -0.5f)), V(b.U(-0.12f, 0.12f), b.U(0f, 0.05f), 1f), Vector3.up + V(b.U(-0.35f, 0.35f), 0f, 0f), b.U(2.5f, 3.5f), By(level, 105, 150, 215) * 0.01f, lit, 0.05f, 0.25f, level != Level.Far);
        }
        return l.Done(0.08f);
    }
}
