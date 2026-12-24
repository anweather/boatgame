using UnityEngine;
using static IslandPlantPalette;

// The shapes of the warm wet islands' plants (#202): the fan tree, hibiscus in red flower, taro, spider lilies, old coconut husks and the raincup with water standing in its leaf; the buttressed tree with its creepers, the tree fern, orchids and the cloud harp strung with wet threads; the stilt tree on its arched roots, nipa, breathing roots, and the tide lily, made a metre high so its cup can be stood at one height.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape FanTree(int shape, Level level)
    {
        var b = new PlantBrush(20100 + shape * 37);
        float high = shape == 0 ? 2.6f : 1.4f;
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), V(0f, high, 0f), 0.2f, FanTrunk);
        else b.Tube(new[] { V(0f, -0.1f, 0f), V(0f, high * 0.5f, 0f), V(0f, high, 0f) }, new[] { 0.27f, 0.2f, 0.17f }, By(level, 7, 4, 3), FanTrunk * 0.8f, FanTrunk, 0.15f);
        int leaves = By(level, 15, 11, 7);
        for (int k = 0; k < leaves; k++)
        {
            float a = Mathf.Lerp(-1.32f, 1.32f, k / (leaves - 1f)), lng = b.U(1.5f, 1.8f);
            var way = V(Mathf.Sin(a), Mathf.Cos(a), b.U(-0.06f, 0.06f)).normalized;
            var foot = V(0f, high - 0.1f, 0f);
            var neck = foot + way * lng;
            b.Stem(foot, neck, By(level, 35, 50, 60) * 0.001f, FanStalk, 0.5f, 0.2f);
            var side = V(way.y, -way.x, 0f);
            int parts = By(level, 6, 3, 1);
            float whole = 1.9f;
            var at = neck - way * 0.15f;
            var n = V(b.U(-0.2f, 0.2f), 0.7f, 0.8f).normalized;
            float beat = b.U() * 6.28f;
            int l = -1, r = -1, m = -1;
            for (int i = 0; i <= parts; i++)
            {
                float t = i / (float)parts, w = 0.3f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.12f + t * 0.95f));
                var p = at + way * (whole * t) + V(0f, -0.55f * t * t * Mathf.Abs(way.x), 0.32f * t * t);
                var c = Color.Lerp(FanLeaf, FanLeafLit, t);
                int nm = b.Corner(p, n, c * 1.15f, t, 0.5f, beat), nl = b.Corner(p + side * w + V(0f, 0f, 0.05f), n, c, t, 0.5f, beat), nr = b.Corner(p - side * w + V(0f, 0f, 0.05f), n, c * 0.92f, t, 0.5f, beat);
                if (i > 0)
                {
                    b.Tri(l, m, nl); b.Tri(m, nm, nl);
                    b.Tri(m, r, nm); b.Tri(r, nr, nm);
                }
                l = nl; r = nr; m = nm;
            }
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Hibiscus(int shape, Level level)
    {
        if (CutLeaves.On) return CutHibiscus(shape, level);
        var b = new PlantBrush(20500 + shape * 41);
        Color bloom = shape == 0 ? HibiscusRed : HibiscusGold;
        for (int k = 0; k < By(level, 5, 3, 0); k++) b.Stem(V(0f, 0f, 0f), V(Mathf.Sin(k * 1.4f) * 0.5f, 1f, Mathf.Cos(k * 1.4f) * 0.5f), 0.03f, HibiscusWood);
        for (int k = 0; k < 4; k++)
        {
            float a = k * 2.4f;
            var at = V(k == 0 ? 0f : Mathf.Sin(a) * 0.55f, k == 0 ? 1.35f : 0.95f, k == 0 ? 0f : Mathf.Cos(a) * 0.55f);
            var size = V(0.62f, 0.5f, 0.62f);
            b.Lump(at, size * (level == Level.Far ? 1.1f : 0.74f), 6, 2, HibiscusDeep, level == Level.Far ? HibiscusLit : HibiscusDeep, 0.4f, 0.15f, 0.4f);
            if (level == Level.Far) continue;
            b.Leaves(at, size, By(level, 44, 13, 0), By(level, 20, 40, 0) * 0.01f, By(level, 14, 30, 0) * 0.01f, HibiscusDeep, HibiscusLit, 0.2f);
            for (int i = 0; i < By(level, 6, 4, 0); i++)
            {
                var w = PlantBrush.Way(i * 2.4f + k, b.U(0.1f, 1.2f));
                var p = at + Vector3.Scale(w, size) * 1.06f;
                b.Fan(p, w, By(level, 10, 15, 0) * 0.01f, 5, HibiscusEye, bloom, 0.35f, 0.15f);
                if (level == Level.Whole) b.Stem(p, p + w * 0.12f, 0.008f, HibiscusGold);
            }
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Taro(int shape, Level level)
    {
        var b = new PlantBrush(20900 + shape * 43);
        int leaves = By(level, 7, 5, 4);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f + shape, high = b.U(0.45f, 0.95f), out2 = b.U(0.18f, 0.42f);
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var top = w * out2 + V(0f, high, 0f);
            b.Stem(V(0f, 0f, 0f), top, By(level, 14, 20, 28) * 0.001f, TaroStalk, 0.7f, 0.2f);
            var tipWay = (w + V(0f, -0.75f, 0f)).normalized;
            var side = V(w.z, 0f, -w.x);
            var n = (w * 0.55f + Vector3.up).normalized;
            float s = b.U(0.32f, 0.46f), beat = b.U() * 6.28f;
            if (b.Near)
            {
                foreach (float d in new[] { 1f, -1f })
                {
                    var folded = (n + side * (d * 0.42f)).normalized;
                    Vector3 On(float out_, float down, float lift) => top + side * (d * s * out_) + tipWay * (s * down) + n * (s * lift);
                    int rib = b.Corner(top, folded, TaroRib, 0.4f, 0.35f, beat), end = b.Corner(On(0f, 1.3f, 0f), folded, TaroLit * (d > 0f ? 1f : 0.82f), 1f, 0.35f, beat), was = b.Corner(On(0.04f, -0.12f, 0.02f), folded, TaroRib, 0.4f, 0.35f, beat);
                    foreach (var (out_, down, lift, deep) in new[] { (0.26f, -0.4f, 0.03f, 0.9f), (0.52f, -0.14f, 0.1f, 0.6f), (0.54f, 0.3f, 0.12f, 0.35f), (0.34f, 0.78f, 0.07f, 0.15f) })
                    {
                        int next = b.Corner(On(out_, down, lift), folded, Color.Lerp(TaroLit, TaroDeep, deep) * (d > 0f ? 1f : 0.82f), 0.7f, 0.35f, beat);
                        b.Tri(rib, was, next);
                        was = next;
                    }
                    b.Tri(rib, was, end);
                }
                continue;
            }
            var mid = b.Corner(top, n, TaroRib, 0.4f, 0.35f, beat);
            var tip = b.Corner(top + tipWay * s * 1.25f, n, TaroLit, 1f, 0.35f, beat);
            foreach (float d in new[] { 1f, -1f })
            {
                int x = b.Corner(top + side * (d * s * 0.62f) + tipWay * s * 0.3f + V(0f, 0.04f, 0f), n, TaroLit, 0.8f, 0.35f, beat), y = b.Corner(top + side * (d * s * 0.34f) - tipWay * s * 0.42f, n, TaroDeep, 0.5f, 0.35f, beat);
                b.Tri(mid, x, tip);
                b.Tri(mid, y, x);
            }
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape SpiderLily(int shape, Level level)
    {
        if (CutLeaves.On) return CutLily(shape, level);
        var b = new PlantBrush(21300 + shape * 47);
        for (int k = 0; k < By(level, 9, 6, 4); k++) b.Blade(V(0f, 0f, 0f) + PlantBrush.Way(k * 2.4f, 0f) * 0.08f, PlantBrush.Way(k * 2.39996f, b.U(0.6f, 1.2f)), 0.52f, By(level, 45, 60, 95) * 0.001f, 0.9f, LilyDeep, LilyLit, By(level, 3, 2, 1));
        int stalks = shape == 0 ? 2 : 3;
        for (int s = 0; s < stalks; s++)
        {
            float a = s * 2.4f + 1f;
            var top = V(Mathf.Sin(a) * 0.2f, b.U(0.5f, 0.66f), Mathf.Cos(a) * 0.2f);
            b.Stem(V(0f, 0f, 0f), top, By(level, 9, 14, 20) * 0.001f, LilyLit, 0.8f, 0.2f);
            for (int k = 0; k < By(level, 14, 7, 4); k++) b.Kite(top, PlantBrush.Way(k * 2.39996f, b.U(-0.1f, 0.9f)), Vector3.up, By(level, 15, 17, 22) * 0.01f, By(level, 14, 35, 80) * 0.001f, LilyWhite, LilyWhite, 0.15f, 0.35f);
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape Husks(int shape, Level level)
    {
        var b = new PlantBrush(21700 + shape * 53);
        for (int k = 0; k < By(level, 4, 3, 2); k++)
        {
            float a = k * 2.39996f + shape, r = 0.55f * Mathf.Sqrt(k * 0.4f);
            b.Lump(V(Mathf.Sin(a) * r, 0.1f, Mathf.Cos(a) * r), V(0.16f, 0.13f, 0.13f), By(level, 7, 5, 4), By(level, 4, 2, 2), HuskDark, k % 2 == 0 ? HuskPale : HuskGreen, 0.12f);
        }
        if (level == Level.Whole) for (int k = 0; k < 7; k++) b.Kite(V(0.2f, 0.03f, -0.3f), V(b.U(-1f, 1f), 0.1f, 1f), Vector3.up, b.U(0.4f, 0.9f), 0.05f, HuskDark, HuskPale, 0f, 0f);
        return b.Done(0f);
    }

    static ForestShapes.Shape Raincup(int shape, Level level)
    {
        var b = new PlantBrush(22100 + shape * 59);
        int cups = shape == 0 ? 3 : 2;
        for (int s = 0; s < cups; s++)
        {
            float a = s * 2.3f + shape, high = 1.55f - 0.42f * s, wide = 0.52f - 0.08f * s;
            var top = V(Mathf.Sin(a) * 0.38f * s, high, Mathf.Cos(a) * 0.38f * s);
            var foot = V(Mathf.Sin(a) * 0.05f, 0f, Mathf.Cos(a) * 0.05f);
            if (level == Level.Whole) b.Tube(new[] { foot, Vector3.Lerp(foot, top, 0.5f) + V(0.03f, 0f, 0f), top }, new[] { 0.045f, 0.03f, 0.05f }, 5, CupStalk * 0.7f, CupStalk);
            else b.Stem(foot, top, By(level, 0, 38, 50) * 0.001f, CupStalk);
            int sides = By(level, 12, 8, 6), first = b.shape.verts.Count;
            float beat = s * 1.7f;
            b.Corner(top, V(0f, 1f, 0f), CupDeep, 0.2f, 0.08f, beat);
            for (int k = 0; k < sides; k++)
            {
                float t = k * 2f * Mathf.PI / sides;
                var w = V(Mathf.Sin(t), 0f, Mathf.Cos(t));
                b.Corner(top + w * wide * 0.72f + V(0f, 0.1f, 0f), (Vector3.up + w * 0.5f).normalized, CupLeaf, 0.6f, 0.08f, beat);
                b.Corner(top + w * wide * (1f + 0.05f * Mathf.Sin(t * 3f)) + V(0f, 0.3f, 0f), (w + Vector3.up * 0.5f).normalized, k % 2 == 0 ? CupRim : CupLeafLit, 1f, 0.08f, beat);
            }
            for (int k = 0; k < sides; k++)
            {
                int i = first + 1 + k * 2, j = first + 1 + (k + 1) % sides * 2;
                b.Tri(first, i, j);
                b.Tri(i, i + 1, j + 1);
                b.Tri(i, j + 1, j);
            }
            b.Fan(top + V(0f, 0.17f, 0f), Vector3.up, wide * 0.79f, sides, CupWater * 0.75f, CupWater, 0f, 0f);
        }
        for (int k = 0; k < By(level, 5, 3, 2); k++) b.Kite(V(0f, 0.02f, 0f), PlantBrush.Way(k * 1.3f, 0.5f), Vector3.up, 0.42f, 0.16f, CupDeep, CupLeafLit, 0.1f, 0.3f);
        return b.Done(0.15f);
    }

    static ForestShapes.Shape ButtressTree(int shape, Level level)
    {
        var b = new PlantBrush(22500 + shape * 61);
        float high = shape == 0 ? 18f : shape == 1 ? 15f : 21f;
        var line = new[] { V(0f, -0.3f, 0f), V(0f, 1.6f, 0f), V(0.1f, high * 0.4f, 0.1f), V(0.2f, high * 0.72f, 0f), V(0.2f, high * 0.86f, 0f) };
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), line[4], 0.5f, GiantBark);
        else
        {
            b.Tube(line, new[] { 0.95f, 0.72f, 0.55f, 0.42f, 0.2f }, By(level, 8, 5, 3), GiantBarkLow, GiantBark, 0.12f);
            int fins = By(level, 6, 4, 0);
            for (int k = 0; k < fins; k++)
            {
                float a = k * 2f * Mathf.PI / fins + 0.3f * shape;
                Vector3 w = V(Mathf.Sin(a), 0f, Mathf.Cos(a)), side = V(w.z, 0f, -w.x), tip = w * b.U(1.9f, 2.7f) + V(0f, -0.25f, 0f), up = w * 0.5f + V(0f, b.U(2.6f, 3.8f), 0f), mid = w * 1.05f + V(0f, 1.05f, 0f);
                foreach (float d in new[] { 1f, -1f })
                {
                    var n = (side * d + Vector3.up * 0.25f).normalized;
                    int o = b.Corner(w * 0.4f - V(0f, 0.3f, 0f) + side * (d * 0.14f), n, GiantBarkLow), t = b.Corner(tip, n, GiantBarkLow), m = b.Corner(mid + side * (d * 0.05f), n, GiantMoss), u = b.Corner(up, n, GiantBark);
                    b.Tri(o, t, m);
                    b.Tri(o, m, u);
                }
            }
        }
        if (CutLeaves.On && level == Level.Far)
        {
            FarCrown(b, V(0.2f, high * 0.66f, 0f), V(6.2f, high * 0.36f, 6.2f), new Leafage { spray = LeafSpray.GreatLeaf });
            return b.Done(0.22f);
        }
        for (int k = 0; k < 8; k++)
        {
            float a = k * 2.39996f + shape, reach = k == 0 ? 0f : b.U(2.4f, 4.2f), up = high * b.U(0.76f, 0.94f);
            var at = V(Mathf.Sin(a) * reach + 0.2f, k == 0 ? high * 0.97f : up, Mathf.Cos(a) * reach);
            if (reach > 0f && level != Level.Far) b.Stem(V(0.2f, high * 0.62f, 0f), at, By(level, 140, 160, 0) * 0.001f, CutLeaves.On ? GiantBark * 0.55f : GiantBark);
            var size = V(1f, 0.52f, 1f) * b.U(2.2f, 3f);
            var leaves = new Leafage { flat = 0.6f, sprays = 11, spray = LeafSpray.GreatLeaf, fork = V(0.2f, high * 0.7f, 0f), reach = 6.4f };
            if (CutHere(leaves, level)) Head(b, at, size.x * 1.05f, leaves, level);
            else b.Lump(at, size * (level == Level.Far ? 1.05f : 0.76f), By(level, 6, 6, 5), By(level, 3, 2, 2), GiantDeep, level == Level.Far ? Color.Lerp(GiantDeep, GiantLit, 0.6f) : GiantDeep, 0.5f, 0.2f, 0.45f);
            if (level != Level.Far && !CutLeaves.On) b.Leaves(at, size, By(level, 74, 24, 0), By(level, 72, 125, 0) * 0.01f, By(level, 34, 72, 0) * 0.01f, GiantDeep, GiantLit, 0.2f);
            if (level == Level.Far || k == 0) continue;
            for (int i = 0; i < By(level, 3, 1, 0); i++)
            {
                var from = at + V(b.U(-1.4f, 1.4f), -size.y * 0.5f, b.U(-1.4f, 1.4f));
                float drop = b.U(4f, 9f);
                if (CutLeaves.On)
                {
                    Creeper(b, from, drop);
                    continue;
                }
                b.Stem(from, from + V(b.U(-0.4f, 0.4f), -drop, b.U(-0.4f, 0.4f)), 0.035f, GiantVine, 1f, 0.6f);
                for (int v = 1; v < By(level, 6, 0, 0); v++) b.Kite(from + V(0f, -drop * v / 6f, 0f), V(b.U(-1f, 1f), -0.6f, b.U(-1f, 1f)), V(b.U(-1f, 1f), 1f, b.U(-1f, 1f)).normalized, 0.34f, 0.18f, GiantDeep, GiantVineLit, 0.7f, 0.1f);
            }
        }
        return b.Done(0.22f);
    }

    static ForestShapes.Shape Snag(int shape, Level level)
    {
        var b = new PlantBrush(24700 + shape * 71);
        float high = shape == 3 ? 15f : 11f;
        var trunk = new[] { V(0f, -0.3f, 0f), V(0f, 2f, 0f), V(0.2f, high * 0.5f, 0.1f), V(0.45f, high * 0.94f, 0.2f), V(0.7f, high, 0.1f) };
        b.Tube(trunk, new[] { 1.0f, 0.74f, 0.55f, 0.4f, 0.08f }, By(level, 9, 6, 4), GiantBarkLow, RubbedBark, 0.16f);
        for (int k = 0; k < By(level, 9, 7, 5); k++)
        {
            float a = k * 2.39996f + shape, up = Mathf.Lerp(high * 0.35f, high * 0.9f, k / 8f), l = b.U(0.9f, 3.4f);
            var from = V(0.2f * up / high, up, 0.1f);
            var on = from + V(Mathf.Sin(a) * l, l * b.U(0.2f, 0.9f), Mathf.Cos(a) * l);
            b.Stem(from, on, 0.13f, RubbedBark);
            if (level != Level.Far) b.Stem(on, on + V(b.U(-0.5f, 0.5f), b.U(-0.9f, 0.2f), b.U(-0.5f, 0.5f)), 0.06f, TornBark);
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape BrowsedTree(int shape, Level level)
    {
        if (shape > 2) return Snag(shape, level);
        var b = new PlantBrush(24100 + shape * 71);
        float high = shape == 0 ? 29f : shape == 1 ? 27f : 31f, line = high * 0.76f, bend = shape - 1f;
        var trunk = new[] { V(0f, -0.3f, 0f), V(0f, 2f, 0f), V(0.25f * bend, high * 0.25f, 0.15f), V(0.5f * bend, high * 0.5f, 0.2f), V(0.35f * bend, high * 0.74f, 0f), V(0.3f * bend, high * 0.9f, 0f) };
        Vector3 On(float up)
        {
            int k = 1;
            while (k < trunk.Length - 1 && trunk[k].y < up) k++;
            return Vector3.Lerp(trunk[k - 1], trunk[k], (up - trunk[k - 1].y) / (trunk[k].y - trunk[k - 1].y));
        }
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), trunk[5], 0.62f, RubbedBark);
        else
        {
            b.Tube(trunk, new[] { 1.05f, 0.82f, 0.68f, 0.56f, 0.42f, 0.2f }, By(level, 9, 6, 3), GiantBarkLow, RubbedBark, 0.12f);
            int fins = By(level, 6, 4, 0);
            for (int k = 0; k < fins; k++)
            {
                float a = k * 2f * Mathf.PI / fins + 0.4f * shape;
                Vector3 w = V(Mathf.Sin(a), 0f, Mathf.Cos(a)), side = V(w.z, 0f, -w.x), tip = w * b.U(1.9f, 2.6f) + V(0f, -0.25f, 0f), up = w * 0.6f + V(0f, b.U(2.2f, 3.4f), 0f), mid = w * 1.05f + V(0f, 0.95f, 0f);
                foreach (float d in new[] { 1f, -1f })
                {
                    var n = (side * d + Vector3.up * 0.25f).normalized;
                    int o = b.Corner(w * 0.4f - V(0f, 0.3f, 0f) + side * (d * 0.14f), n, GiantBarkLow), t = b.Corner(tip, n, GiantBarkLow), m = b.Corner(mid + side * (d * 0.05f), n, GiantBarkLow), u = b.Corner(up, n, GiantBark);
                    b.Tri(o, t, m);
                    b.Tri(o, m, u);
                }
            }
        }
        for (int k = 0; k < By(level, 15, 9, 0); k++)
        {
            float a = k * 2.39996f + shape * 0.8f, up = Mathf.Lerp(6.5f, line - 1f, (k + b.U(0f, 0.8f)) / By(level, 15, 9, 1)), broken = b.U(0.9f, 1f) * b.U(1.1f, 4.4f);
            var from = On(up);
            var way = V(Mathf.Sin(a), b.U(0.25f, 0.75f), Mathf.Cos(a)).normalized;
            var mid = from + way * broken * 0.6f;
            b.Stem(from, mid, 0.13f, GiantBark);
            b.Stem(mid, mid + (way + V(b.U(-0.4f, 0.4f), b.U(-0.5f, 0.1f), b.U(-0.4f, 0.4f))) * broken * 0.45f, 0.07f, TornBark);
        }
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2.39996f + shape, reach = k == 0 ? 0f : b.U(2.6f, 5.2f), up = k == 0 ? high * 0.98f : Mathf.Lerp(line + 1.3f, high * 0.95f, b.U(0f, 1f));
            var at = V(Mathf.Sin(a) * reach + 0.3f * bend, up, Mathf.Cos(a) * reach);
            if (reach > 0f && level != Level.Far) b.Stem(On(high * 0.7f), at, 0.15f, GiantBark);
            var size = V(1.12f, 0.42f, 1.12f) * b.U(2.4f, 3.1f);
            b.Lump(at, size * (level == Level.Far ? 1.05f : 0.76f), By(level, 6, 6, 5), By(level, 3, 2, 2), GiantDeep, level == Level.Far ? Color.Lerp(GiantDeep, GiantLit, 0.6f) : GiantDeep, 0.5f, 0.2f, 0.45f);
            if (level != Level.Far) b.Leaves(at, size, By(level, 74, 24, 0), By(level, 72, 125, 0) * 0.01f, By(level, 34, 72, 0) * 0.01f, GiantDeep, GiantLit, 0.2f);
        }
        return b.Done(0.22f);
    }

    static ForestShapes.Shape TreeFern(int shape, Level level)
    {
        var b = new PlantBrush(22900 + shape * 67);
        float high = shape == 0 ? 2.6f : shape == 1 ? 1.7f : 3.7f, lean = 0.12f * high;
        var crown = V(lean, high, 0f);
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), crown, 0.12f, FernTrunk);
        else b.Tube(new[] { V(0f, -0.1f, 0f), V(lean * 0.25f, high * 0.5f, 0f), crown }, new[] { 0.19f, 0.12f, 0.14f }, By(level, 7, 4, 3), FernTrunk * 0.7f, FernTrunk, 0.25f);
        if (CutLeaves.On) CutTreeFern(b, crown, level);
        int fronds = CutLeaves.On ? 0 : By(level, 11, 9, 7), parts = By(level, 6, 3, 2);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f, lng = b.U(1.7f, 2.2f), up = f < fronds / 3 ? 1f : 0.55f;
            var way = PlantBrush.Way(a, up);
            var at = crown;
            var lit = f % 6 == 5 ? FernRust : FernLit;
            float beat = b.U() * 6.28f;
            for (int k = 0; k < parts; k++)
            {
                var next = at + way * (lng / parts);
                float t = (k + 1f) / parts;
                if (level != Level.Far) b.Stem(at, next, 0.016f, FernStem, t, 0.6f);
                way = (way + V(0f, -1.7f / parts, 0f)).normalized;
                var side = Vector3.Cross(way, Vector3.up).normalized;
                float wide = 0.52f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + t * 0.78f));
                var n = (Vector3.up + PlantBrush.Way(a, 0f) * 0.35f).normalized;
                foreach (float s in new[] { -1f, 1f })
                {
                    b.Kite(next, side * s + way * 0.4f + V(0f, -0.15f, 0f), n, wide, By(level, 20, 48, 80) * 0.01f, FernDeep, lit, 0.4f, 0.15f);
                    if (level == Level.Whole) b.Kite(Vector3.Lerp(at, next, 0.5f), side * s + way * 0.4f + V(0f, -0.15f, 0f), n, wide, 0.2f, FernDeep, lit, 0.4f, 0.15f);
                }
                at = next;
            }
        }
        for (int k = 0; k < By(level, 3, 0, 0); k++)
        {
            var w = PlantBrush.Way(k * 2.1f + 0.5f, 1.25f);
            b.Tube(new[] { crown, crown + w * 0.45f, crown + w * 0.62f + V(0.09f, 0.02f, 0f), crown + w * 0.52f + V(0.13f, 0f, 0f) }, new[] { 0.035f, 0.03f, 0.028f, 0.02f }, 4, FernRust, FernLit);
        }
        return b.Done(0.25f);
    }

    static ForestShapes.Shape Orchid(int shape, Level level)
    {
        if (CutLeaves.On) return CutOrchid(shape, level);
        var b = new PlantBrush(23300 + shape * 71);
        Color bloom = shape == 0 ? OrchidViolet : OrchidGold;
        for (int k = 0; k < By(level, 5, 3, 2); k++) b.Blade(V(0f, 0f, 0f), PlantBrush.Way(k * 2.4f, 0.75f), 0.34f, By(level, 55, 75, 110) * 0.001f, 0.8f, TaroDeep, TaroLit, By(level, 2, 1, 1));
        for (int s = 0; s < 2; s++)
        {
            var way = PlantBrush.Way(s * 2.6f + shape, 1.05f);
            var top = way * b.U(0.5f, 0.68f);
            b.Stem(V(0f, 0f, 0f), top, By(level, 6, 11, 16) * 0.001f, LilyDeep, 1f, 0.25f);
            for (int k = 0; k < By(level, 6, 4, 2); k++)
            {
                float t = Mathf.Lerp(0.5f, 1.05f, k / 5f), a = k * 2.4f;
                b.Fan(top * t + V(0f, -0.02f, 0f), V(Mathf.Sin(a), 0.5f, Mathf.Cos(a)), By(level, 50, 70, 105) * 0.001f, 5, OrchidThroat, bloom, 0.2f, 0.25f);
            }
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape CloudHarp(int shape, Level level)
    {
        var b = new PlantBrush(23700 + shape * 73);
        float high = shape == 0 ? 2.5f : 1.9f, wide = shape == 0 ? 1.7f : 1.3f;
        int parts = By(level, 9, 5, 3);
        var bow = new Vector3[parts + 1];
        var thick = new float[parts + 1];
        for (int k = 0; k <= parts; k++)
        {
            float t = k / (float)parts;
            bow[k] = V(-wide * 0.5f + wide * t * (1.1f - 0.1f * t), high * Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.72f) * 0.86f), 0f);
            thick[k] = Mathf.Lerp(0.06f, 0.012f, t);
        }
        if (level == Level.Whole) b.Tube(bow, thick, 5, HarpWood * 0.7f, HarpWood);
        else for (int k = 0; k < parts; k++) b.Stem(bow[k], bow[k + 1], thick[k] * 1.2f, HarpWood);
        for (int k = 0; k < By(level, 4, 3, 2); k++) b.Kite(bow[0] + V(0f, 0.02f, 0f), PlantBrush.Way(k * 1.6f, 0.55f), Vector3.up, 0.5f, 0.17f, HarpLeaf, HarpLeafLit, 0.1f, 0.3f);
        int strings = By(level, 17, 7, 4);
        var thread = Color.Lerp(HarpThread, HarpLeaf, By(level, 0, 55, 80) * 0.01f);
        for (int s = 0; s < strings; s++)
        {
            float x = Mathf.Lerp(0.16f, 0.96f, s / (strings - 1f)) * parts;
            int i = Mathf.Min(parts - 1, (int)x);
            var from = Vector3.Lerp(bow[i], bow[i + 1], x - i);
            float drop = Mathf.Min(from.y - 0.14f, high * b.U(0.62f, 0.86f));
            if (drop < 0.15f) continue;
            var to = from - V(0f, drop, 0f);
            float w = By(level, 5, 16, 40) * 0.001f;
            float beat = s * 0.6f;
            foreach (var side in new[] { V(w, 0f, 0f), V(0f, 0f, w) })
            {
                var n = V(side.z, 0.6f, side.x).normalized;
                int p = b.Corner(from - side, n, thread, 0f, 0.4f, beat), q = b.Corner(from + side, n, thread, 0f, 0.4f, beat), r = b.Corner(to + side, n, thread, 0.8f, 0.4f, beat), t = b.Corner(to - side, n, thread, 0.8f, 0.4f, beat);
                b.Tri(p, q, r);
                b.Tri(p, r, t);
            }
            for (int d = 0; d < By(level, 4, 1, 0); d++) b.Fan(Vector3.Lerp(from, to, By(level, 0, 1, 0) + (d + 1f) / 4f * (level == Level.Whole ? 1f : 0f)), V(0.3f, 0.6f, 0.7f), By(level, 17, 34, 0) * 0.001f, 4, HarpDrop, HarpDrop * 0.85f, 0f, 0.4f);
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape StiltTree(int shape, Level level)
    {
        var b = new PlantBrush(24100 + shape * 79);
        float stand = shape == 1 ? 1.9f : 1.5f, high = shape == 2 ? 6.6f : 5.2f;
        int roots = By(level, 9, 6, 4);
        for (int k = 0; k < roots; k++)
        {
            float a = k * 2f * Mathf.PI / roots + b.U(-0.2f, 0.2f), reach = b.U(1f, 1.9f), from = stand * b.U(0.7f, 1.35f);
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            if (level == Level.Whole) b.Tube(new[] { V(0f, from, 0f), w * reach * 0.42f + V(0f, from * 0.98f, 0f), w * reach * 0.82f + V(0f, from * 0.52f, 0f), w * reach + V(0f, -0.7f, 0f) }, new[] { 0.07f, 0.06f, 0.05f, 0.04f }, 5, StiltBark, StiltRoot);
            else
            {
                b.Stem(V(0f, from, 0f), w * reach * 0.7f + V(0f, from * 0.75f, 0f), By(level, 0, 60, 80) * 0.001f, StiltBark);
                b.Stem(w * reach * 0.66f + V(0f, from * 0.8f, 0f), w * reach + V(0f, -0.6f, 0f), By(level, 0, 60, 80) * 0.001f, StiltRoot);
            }
        }
        var top = V(0.3f * (shape - 1), high * 0.78f, 0.1f);
        if (level == Level.Far) b.Stem(V(0f, stand * 0.8f, 0f), top, 0.13f, StiltBark);
        else b.Tube(new[] { V(0f, stand * 0.65f, 0f), V(0.05f, high * 0.5f, 0f), top }, new[] { 0.17f, 0.13f, 0.06f }, By(level, 6, 4, 3), StiltBark, StiltBark * 1.2f, 0.15f);
        for (int k = 0; k < 7; k++)
        {
            float a = k * 2.39996f, reach = k == 0 ? 0f : b.U(1f, 1.9f);
            var at = V(top.x + Mathf.Sin(a) * reach, high * (k == 0 ? 0.95f : b.U(0.66f, 0.88f)), Mathf.Cos(a) * reach);
            var size = V(1.15f, 0.68f, 1.15f) * b.U(0.9f, 1.15f);
            b.Lump(at, size * (level == Level.Far ? 1.05f : 0.76f), By(level, 6, 5, 5), By(level, 3, 2, 2), StiltDeep, level == Level.Far ? Color.Lerp(StiltDeep, StiltLit, 0.6f) : StiltDeep, 0.45f, 0.15f, 0.45f);
            if (level == Level.Far) continue;
            b.Leaves(at, size, By(level, 60, 19, 0), By(level, 34, 66, 0) * 0.01f, By(level, 17, 38, 0) * 0.01f, StiltDeep, StiltLit, 0.2f);
            if (level == Level.Whole && k % 2 == 0) b.Kite(at - V(0.2f, size.y * 0.7f, 0f), V(0f, -1f, 0f), V(1f, 0.3f, 0f), 0.4f, 0.06f, StiltLit, StiltRoot, 0.2f, 0f);
        }
        return b.Done(0.25f);
    }

    static ForestShapes.Shape Nipa(int shape, Level level)
    {
        var b = new PlantBrush(24500 + shape * 83);
        int fronds = By(level, 11, 8, 6), parts = By(level, 7, 4, 2);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, up = Mathf.Lerp(1.42f, 0.95f, f / (float)fronds), lng = b.U(2.7f, 3.9f);
            var way = PlantBrush.Way(a, up);
            var at = V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.12f;
            for (int k = 0; k < parts; k++)
            {
                var next = at + way * (lng / parts);
                float t = (k + 1f) / parts;
                b.Stem(at, next, By(level, 32, 42, 55) * 0.001f * (1.2f - t), NipaRib, t, 0.6f);
                way = (way + V(Mathf.Sin(a), -0.5f, Mathf.Cos(a)) * (0.7f / parts)).normalized;
                var side = Vector3.Cross(way, Vector3.up).normalized;
                if (t > 0.2f)
                    foreach (float s in new[] { -1f, 1f })
                        b.Kite(next, side * s + way * 0.8f, (Vector3.up + side * s * 0.3f).normalized, 0.95f * (1.15f - t * 0.6f), By(level, 15, 32, 62) * 0.01f, NipaDeep, f % 7 == 6 ? HuskPale : NipaLit, 0.5f, 0.2f);
                at = next;
            }
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape BreathingRoots(int shape, Level level)
    {
        var b = new PlantBrush(24900 + shape * 89);
        int pegs = By(level, 20, 10, 5);
        for (int k = 0; k < pegs; k++)
        {
            float a = k * 2.39996f, r = 0.85f * Mathf.Sqrt((k + b.U()) / pegs), high = b.U(0.14f, 0.34f);
            var foot = V(Mathf.Sin(a) * r, -0.05f, Mathf.Cos(a) * r);
            b.Stem(foot, foot + V(b.U(-0.04f, 0.04f), high, b.U(-0.04f, 0.04f)), By(level, 16, 26, 44) * 0.001f, k % 4 == 0 ? StiltRoot : StiltBark);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape TideLily(int shape, Level level)
    {
        var b = new PlantBrush(25300 + shape * 97);
        for (int k = 0; k < 3; k++)
        {
            float a = k * 2.0944f + shape;
            b.Stem(V(Mathf.Sin(a) * 0.24f, 0f, Mathf.Cos(a) * 0.24f), V(0f, 0.72f, 0f), By(level, 16, 22, 32) * 0.001f, TideStalk);
        }
        b.Stem(V(0f, 0.7f, 0f), V(0f, 0.92f, 0f), By(level, 22, 26, 36) * 0.001f, TideStalk);
        for (int k = 0; k < By(level, 6, 5, 4); k++) b.Kite(V(0f, 0.8f, 0f), PlantBrush.Way(k * 1.05f, 0.05f), Vector3.up, 0.4f, By(level, 17, 21, 30) * 0.01f, TideLeaf, TideLeafLit, 0.05f, 0f);
        int petals = By(level, 9, 6, 4);
        for (int k = 0; k < petals; k++)
        {
            float a = k * 2f * Mathf.PI / petals;
            b.Kite(V(0f, 0.9f, 0f), V(Mathf.Sin(a), 0.42f, Mathf.Cos(a)), V(Mathf.Sin(a) * -0.3f, 1f, Mathf.Cos(a) * -0.3f).normalized, 0.24f, By(level, 11, 16, 24) * 0.01f, TideThroat, k % 2 == 0 ? TidePetal : TidePetalTwo, 0.05f, -0.1f);
        }
        b.Fan(V(0f, 0.93f, 0f), Vector3.up, 0.05f, By(level, 6, 4, 4), TideThroat, TideThroat, -0.4f, 0f);
        return b.Done(0f);
    }
}
