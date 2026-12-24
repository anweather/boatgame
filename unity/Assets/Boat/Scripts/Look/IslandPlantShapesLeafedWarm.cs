using System;
using UnityEngine;

// The warm islands' plants with a drawn edge (#1709, IslandPlantShapesLeafed): the jungle's great tree on its buttress roots, a high broken crown over bare limbs with climbers hanging out of it and one climbing the trunk; the same tree browsed bare below; the tree fern and the taro; the mangrove on its arched stilts, and the nipa palm, a frond a card; the hibiscus.
public static partial class IslandPlantShapes
{
    static void Crowned(LeafBrush l, Vector3[] middles, Vector3[] sizes, LeafPicture outer, LeafPicture inner, int cards, float length, Level level, float low, float loose)
    {
        Vector3 lo = middles[0], hi = middles[0];
        for (int k = 0; k < middles.Length; k++) (lo, hi) = (Vector3.Min(lo, middles[k] - sizes[k]), Vector3.Max(hi, middles[k] + sizes[k]));
        var whole = LeafBrush.Under((lo + hi) * 0.5f, (hi - lo) * 0.5f, low);
        for (int k = 0; k < middles.Length; k++) l.Clump(outer, inner, middles[k], sizes[k], cards, length, level == Level.Whole, k * 1.3f, LeafBrush.Both(whole, LeafBrush.Under(middles[k], sizes[k], low)), loose);
    }

    static void Drops(LeafBrush l, Vector3 from, float drop, Level level)
    {
        float a = l.b.U() * 6.28f, long2 = By(level, 24, 32, 0) * 0.1f, wide = long2 * By(level, 85, 110, 0) * 0.01f;
        LeafBrush.Lit lit = p => ((Round(a) + Vector3.up * 0.7f).normalized, Mathf.Clamp01(0.5f + 0.05f * (from.y - p.y)));
        int parts = Mathf.CeilToInt(drop / long2);
        for (int k = 0; k < parts; k++) l.Card(LeafPicture.Climber, from - V(0f, long2 * (k + 1), 0f), Vector3.up, Round(a + 0.5f * k), long2, wide, lit, 0f, 0.4f, false, 1f);
    }

    static ForestShapes.Shape GreatTree(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(22500 + shape * 61, sheet);
        var b = l.b;
        float high = shape == 0 ? 18f : shape == 1 ? 15f : 21f;
        var line = new[] { V(0f, -0.9f, 0f), V(0f, 1.6f, 0f), V(0.35f, high * 0.32f, 0.15f), V(0.1f, high * 0.56f, -0.2f), V(0.2f, high * 0.8f, 0f) };
        l.Trunk(LeafPicture.JungleBark, line, new[] { 1.05f, 0.68f, 0.54f, 0.44f, 0.2f }, By(level, 9, 5, 2), By(level, 11, 6, 3), 0f, 0.61f, 0.8f, 0.5f, 6, 0.3f);
        for (int k = 0; k < By(level, 7, 5, 0); k++) l.Fin(LeafPicture.JungleBark, Round(k * 2f * Mathf.PI / By(level, 7, 5, 1) + 0.3f * shape + b.U(-0.2f, 0.2f)), b.U(1.8f, 2.9f), b.U(2.2f, 4.2f), 0.75f);
        int clumps = By(level, 9, 9, 6);
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            float a = k * 2.39996f + shape, reach = k == 0 ? 0f : b.U(2.5f, 4.3f), up = k == 0 ? high * 0.94f : high * b.U(0.72f, 0.92f);
            size[k] = V(1f, 0.5f, 1f) * (b.U(2.1f, 2.9f) * By(level, 100, 100, 122) * 0.01f);
            at[k] = V(Mathf.Sin(a) * reach + 0.2f, up, Mathf.Cos(a) * reach);
            if (k > 0 && level != Level.Far) l.Bough(LeafPicture.JungleBark, LeafBrush.On(line, b.U(0.66f, 0.92f)), at[k] - V(0f, 0.35f, 0f), By(level, 170, 170, 0) * 0.001f, 0.05f, By(level, 6, 3, 0), 0.4f, 0f, 0.61f, 0.55f, By(level, 3, 1, 0));
        }
        Crowned(l, at, size, LeafPicture.Canopy, LeafPicture.CanopyDeep, By(level, 17, 7, 2), By(level, 235, 345, 540) * 0.01f, level, 0.2f, 0.55f);
        for (int k = 1; k < By(level, 15, 9, 0); k++) Drops(l, at[1 + k % (clumps - 1)] + V(b.U(-1.1f, 1.1f), 0.35f, b.U(-1.1f, 1.1f)), b.U(2.4f, 8f), level);
        if (level != Level.Far && shape != 1)
            for (int k = 0; k < 3; k++)
            {
                float a = 1.1f + k * 0.9f + shape;
                LeafBrush.Lit lit = p => ((Round(a) + V(0f, 0.3f, 0f)).normalized, 0.6f);
                for (int i = 0; i < 2; i++) l.Card(LeafPicture.CanopyDeep, LeafBrush.On(line, 0.24f + 0.17f * i + 0.05f * k) + Round(a) * 0.5f, V(0f, 1f, 0f) + Round(a) * 0.14f, Round(a), 2.3f, 1.7f, lit, 0.1f, 0.2f, level == Level.Whole);
            }
        return l.Done(0.22f);
    }

    static ForestShapes.Shape BrowsedGreatTree(int shape, Level level, LeafSheet sheet)
    {
        if (shape > 2) return LeafedSnag(shape, level, sheet);
        var l = new LeafBrush(24100 + shape * 71, sheet);
        var b = l.b;
        float high = shape == 0 ? 29f : shape == 1 ? 27f : 31f, under = high * 0.76f, bend = shape - 1f;
        var line = new[] { V(0f, -0.4f, 0f), V(0f, 2f, 0f), V(0.3f * bend, high * 0.25f, 0.15f), V(0.6f * bend, high * 0.5f, 0.2f), V(0.35f * bend, high * 0.74f, 0f), V(0.3f * bend, high * 0.9f, 0f) };
        l.Trunk(LeafPicture.JungleBark, line, new[] { 1.1f, 0.8f, 0.68f, 0.56f, 0.42f, 0.16f }, By(level, 13, 7, 3), By(level, 11, 6, 3), 0f, 0.61f, 0.85f, 0.5f, 6, 0.25f);
        for (int k = 0; k < By(level, 7, 5, 0); k++) l.Fin(LeafPicture.JungleBark, Round(k * 2f * Mathf.PI / By(level, 7, 5, 1) + 0.4f * shape + b.U(-0.2f, 0.2f)), b.U(1.8f, 2.7f), b.U(2.1f, 3.8f), 0.85f);
        for (int k = 0; k < By(level, 13, 7, 0); k++)
        {
            float a = k * 2.39996f + shape * 0.8f, up = Mathf.Lerp(6.5f, under - 1f, (k + b.U(0f, 0.8f)) / By(level, 13, 7, 1)), lng = b.U(1f, 4f);
            var from = LeafBrush.On(line, 0.18f + 0.82f * up / (high * 0.9f) * 0.97f);
            l.Bough(LeafPicture.JungleBark, from, from + V(Mathf.Sin(a) * lng, lng * b.U(0f, 0.6f), Mathf.Cos(a) * lng), 0.12f, 0.03f, 4, 0.1f * lng, 0f, 0.61f, 0.6f, By(level, 2, 1, 0));
        }
        int clumps = By(level, 10, 10, 6);
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            float a = k * 2.39996f + shape, reach = k == 0 ? 0f : b.U(2.6f, 5f), up = k == 0 ? high * 0.95f : Mathf.Lerp(under + 1.4f, high * 0.92f, b.U());
            size[k] = V(1.1f, 0.44f, 1.1f) * (b.U(2.4f, 3.1f) * By(level, 100, 100, 120) * 0.01f);
            at[k] = V(Mathf.Sin(a) * reach + 0.3f * bend, up, Mathf.Cos(a) * reach);
            if (k > 0 && level != Level.Far) l.Bough(LeafPicture.JungleBark, LeafBrush.On(line, 0.8f), at[k] - V(0f, 0.35f, 0f), 0.17f, 0.05f, By(level, 6, 3, 0), 0.4f, 0f, 0.61f, 0.55f, By(level, 3, 1, 0));
        }
        Crowned(l, at, size, LeafPicture.Canopy, LeafPicture.CanopyDeep, By(level, 17, 7, 2), By(level, 250, 370, 560) * 0.01f, level, 0.2f, 0.55f);
        return l.Done(0.22f);
    }

    static ForestShapes.Shape LeafedSnag(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(24700 + shape * 71, sheet);
        var b = l.b;
        float high = shape == 3 ? 15f : 11f;
        var line = new[] { V(0f, -0.4f, 0f), V(0f, 2f, 0f), V(0.25f, high * 0.5f, 0.1f), V(0.45f, high * 0.94f, 0.2f), V(0.7f, high, 0.1f) };
        l.Trunk(LeafPicture.JungleBark, line, new[] { 1.0f, 0.74f, 0.55f, 0.4f, 0.08f }, By(level, 8, 5, 2), By(level, 10, 6, 3), 0f, 0.61f, 0.9f, 0.5f, 6);
        for (int k = 0; k < By(level, 9, 6, 3); k++)
        {
            float a = k * 2.39996f + shape, up = Mathf.Lerp(0.4f, 0.8f, k / 8f), lng = b.U(0.9f, 3.4f);
            var from = LeafBrush.On(line, up);
            l.Bough(LeafPicture.JungleBark, from, from + V(Mathf.Sin(a) * lng, lng * b.U(0.1f, 0.7f), Mathf.Cos(a) * lng), 0.14f, 0.03f, By(level, 5, 3, 3), 0.1f * lng, 0f, 0.61f, 0.7f, By(level, 2, 1, 1));
        }
        return l.Done(0.1f);
    }

    static ForestShapes.Shape LeafedTreeFern(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(22900 + shape * 67, sheet);
        var b = l.b;
        float high = shape == 0 ? 2.6f : shape == 1 ? 1.7f : 3.7f, lean = 0.12f * high;
        var crown = V(lean, high, 0f);
        l.Trunk(LeafPicture.JungleBark, new[] { V(0f, -0.2f, 0f), V(lean * 0.2f, high * 0.5f, 0f), crown }, new[] { 0.2f, 0.12f, 0.15f }, By(level, 5, 2, 1), By(level, 8, 5, 3), 0.64f, 1f, 0.6f);
        var lit = LeafBrush.Under(crown - V(0f, 0.4f, 0f), V(2.1f, 1.2f, 2.1f), 0.35f, 1f);
        int fronds = By(level, 14, 10, 6);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, lng = b.U(1.9f, 2.4f) * By(level, 100, 104, 112) * 0.01f, rise = f < fronds / 3 ? 1.3f : f < fronds * 2 / 3 ? 0.62f : 0.12f;
            var w = Round(a);
            Vector3 way = (w + V(0f, rise, 0f)).normalized, at = crown;
            float tone = b.U(0.78f, 1.08f);
            l.tint = new Color(tone * (rise < 0.2f ? 1.12f : 1f), tone, tone * 0.95f, 1f);
            Frond(l, LeafPicture.TreeFern, at, way, w, lng, lng * By(level, 66, 70, 88) * 0.01f, By(level, 4, 2, 1), f < fronds / 3 ? 0.9f : 1.05f, lit, 0.65f);
        }
        return l.Done(0.25f);
    }

    static void Frond(LeafBrush l, LeafPicture picture, Vector3 at, Vector3 way, Vector3 out_, float length, float wide, int parts, float droop, LeafBrush.Lit lit, float loose)
    {
        var b = l.b;
        var side = Vector3.Cross(out_, Vector3.up).normalized;
        float beat = b.U() * 6.28f, lean = b.U(-0.25f, 0.25f);
        int last = -1;
        for (int k = 0; k <= parts; k++)
        {
            float v = k / (float)parts, half = parts == 1 ? 0.3f : IslandLeaves.HalfAt(picture, v);
            var up = Vector3.Cross(side, way).normalized;
            if (up.y < 0f) up = -up;
            int first = b.shape.verts.Count;
            foreach (float s in new[] { -1f, 1f })
            {
                var p = at + (side + up * (0.32f * s * -s + lean * s)) * (s * half * wide);
                p -= up * (0.18f * half * wide);
                var (n, open) = lit(p);
                b.Corner(p, n, l.tint, loose * v, 0.4f, beat);
                b.shape.cut.Add(IslandLeaves.Corner(l.sheet, picture, 0.5f + s * half, v, open, loose * v));
            }
            if (last >= 0)
            {
                b.Tri(last, last + 1, first + 1);
                b.Tri(last, first + 1, first);
            }
            last = first;
            at += way * (length / parts);
            way = (way + V(0f, -droop / parts, 0f)).normalized;
        }
    }

    static ForestShapes.Shape LeafedTaro(int shape, Level level, LeafSheet sheet)
    {
        var made = CutTaro(shape, level);
        int from = (int)LeafSpray.TaroTorn;
        for (int i = 0; i < made.cut.Count; i++)
        {
            Vector2 whole = new(Mathf.Floor(made.cut[i].x), Mathf.Floor(made.cut[i].y)), at = made.cut[i] - whole;
            if (Mathf.FloorToInt(at.x * CutLeaves.Across) + CutLeaves.Across * Mathf.FloorToInt(at.y * CutLeaves.Down) == from) made.cut[i] -= new Vector2(1f / CutLeaves.Across, 0f);
        }
        return made;
    }

    static ForestShapes.Shape LeafedStilt(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(24100 + shape * 79, sheet);
        var b = l.b;
        float stand = shape == 1 ? 1.9f : 1.5f, high = shape == 2 ? 6.6f : 5.2f;
        int roots = By(level, 13, 8, 4);
        for (int k = 0; k < roots; k++)
        {
            float a = k * 2.39996f + b.U(-0.2f, 0.2f), reach = b.U(0.8f, 2f), from = stand * b.U(0.55f, 1.4f), thick = b.U(0.035f, 0.065f) * By(level, 100, 115, 150) * 0.01f;
            var w = Round(a);
            var line = new[] { V(0.02f, from, 0f), w * reach * 0.45f + V(0f, from * 0.98f, 0f), w * reach * 0.85f + V(0f, from * 0.45f, 0f), w * reach + V(0f, -0.75f, 0f) };
            l.Trunk(LeafPicture.MangleBark, line, new[] { thick * 1.2f, thick, thick, thick * 0.7f }, By(level, 6, 3, 2), By(level, 5, 3, 2), 0.64f, 1f, 0.75f);
        }
        var trunk = new[] { V(0f, -0.6f, 0f), V(0.12f * (1 - shape), stand * 1.4f, 0.08f), V(-0.1f, high * 0.55f, -0.1f), V(0.3f * (shape - 1), high * 0.8f, 0.1f) };
        l.Trunk(LeafPicture.MangleBark, trunk, new[] { 0.09f, 0.17f, 0.12f, 0.05f }, By(level, 5, 3, 1), By(level, 7, 4, 3), 0f, 0.61f, 0.6f);
        int clumps = By(level, 8, 8, 5);
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            float a = k * 2.39996f + shape, reach = k == 0 ? 0f : b.U(1f, 2f);
            size[k] = V(1.1f, 0.62f, 1.1f) * (b.U(0.9f, 1.15f) * By(level, 100, 100, 120) * 0.01f);
            at[k] = V(trunk[3].x + Mathf.Sin(a) * reach, high * (k == 0 ? 0.92f : b.U(0.6f, 0.86f)), Mathf.Cos(a) * reach);
            if (k > 0 && level != Level.Far) l.Bough(LeafPicture.MangleBark, LeafBrush.On(trunk, b.U(0.45f, 0.95f)), at[k] - V(0f, 0.15f, 0f), 0.06f, 0.02f, By(level, 4, 3, 0), 0.12f, 0f, 0.61f, 0.5f, By(level, 2, 1, 0));
        }
        Crowned(l, at, size, LeafPicture.Mangle, LeafPicture.MangleDeep, By(level, 13, 6, 2), By(level, 118, 170, 250) * 0.01f, level, 0.22f, 0.5f);
        return l.Done(0.25f);
    }

    static ForestShapes.Shape LeafedNipa(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(24500 + shape * 83, sheet);
        var b = l.b;
        var lit = LeafBrush.Under(V(0f, 1.6f, 0f), V(2.4f, 2.4f, 2.4f), 0.35f, 0.8f);
        int fronds = By(level, 11, 8, 5);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, up = Mathf.Lerp(1.42f, 0.95f, f / (float)fronds), lng = b.U(2.9f, 4f);
            Frond(l, LeafPicture.Nipa, Round(a) * 0.12f - V(0f, 0.1f, 0f), PlantBrush.Way(a, up), Round(a), lng, lng * By(level, 58, 64, 85) * 0.01f, By(level, 5, 3, 1), 0.95f, lit, 0.6f);
        }
        return l.Done(0.3f);
    }

    static ForestShapes.Shape LeafedHibiscus(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(20500 + shape * 53, sheet);
        var b = l.b;
        var picture = shape == 0 ? LeafPicture.Hibiscus : LeafPicture.HibiscusGold;
        for (int k = 0; k < By(level, 4, 3, 0); k++) l.Bough(LeafPicture.JungleBark, V(0f, -0.1f, 0f), Round(k * 1.7f + shape) * b.U(0.3f, 0.6f) + V(0f, b.U(0.7f, 1.1f), 0f), 0.05f, 0.02f, By(level, 4, 3, 0), 0.05f, 0f, 0.61f, 0.4f, 1);
        Vector3 middle = V(0f, 1.05f, 0f), size = V(1.05f, 0.8f, 1.05f);
        l.Clump(picture, picture, middle, size, By(level, 20, 9, 3), By(level, 115, 150, 215) * 0.01f, level == Level.Whole, shape, LeafBrush.Under(middle, size, 0.25f, 0.5f), 0.45f);
        return l.Done(0.25f);
    }
}
