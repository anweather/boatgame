using UnityEngine;
using static IslandPlantPalette;

// The shapes of Bird mountain's plants (#202): tussocks spilling over their own pedestals of old root, tree mallows in pink flower, thrift cushions, scurvy grass, stones splashed white, a burrow's dark mouth with its apron of earth; and the cradle, a ring of stiff curved ribs woven into a bowl on a short stalk, pale eggs in its bottom.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape Tussock(int shape, Level level)
    {
        var b = new PlantBrush(11100 + shape * 37);
        float stand = shape == 0 ? 0.34f : shape == 1 ? 0.22f : 0.12f;
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0f, stand * 0.6f, 0f), V(0f, stand + 0.06f, 0f) }, new[] { 0.34f, 0.24f, 0.16f }, By(level, 6, 4, 3), TussockRoot * 0.7f, TussockRoot, 0.3f);
        int blades = By(level, 38, 20, 10);
        for (int k = 0; k < blades; k++)
        {
            float a = k * 2.39996f, t = (k + 0.5f) / blades, up = Mathf.Lerp(1.45f, 0.45f, t), r = 0.17f * Mathf.Sqrt(t);
            var c = k % 5 == 4 ? TussockDry : Color.Lerp(TussockLit, TussockLow, t * 0.4f);
            b.Blade(V(Mathf.Sin(a) * r, stand - 0.08f * t, Mathf.Cos(a) * r), PlantBrush.Way(a, up), b.U(0.7f, 1.02f), By(level, 40, 72, 135) * 0.001f, Mathf.Lerp(0.6f, 1.9f, t), TussockLow, c, By(level, 3, 2, 2));
        }
        if (level != Level.Far)
            for (int k = 0; k < By(level, 5, 2, 0); k++)
            {
                var way = PlantBrush.Way(k * 2.4f, 1.3f);
                var top = V(0f, stand, 0f) + way * b.U(0.75f, 1f);
                b.Stem(V(0f, stand, 0f), top, 0.007f, TussockDry, 0.8f, 0.4f);
                b.Kite(top - way * 0.1f, way, Vector3.up, 0.26f, 0.05f, TussockDry * 0.8f, TussockDry, 0.4f);
            }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape TreeMallow(int shape, Level level)
    {
        var b = new PlantBrush(11500 + shape * 41);
        int stems = shape == 0 ? 4 : 3;
        for (int s = 0; s < stems; s++)
        {
            float a = s * 2.1f + shape, high = b.U(1.7f, 2.5f);
            var top = V(Mathf.Sin(a) * 0.6f, high, Mathf.Cos(a) * 0.6f);
            if (level == Level.Whole) b.Tube(new[] { V(0f, -0.05f, 0f), top * 0.5f + V(0f, 0.1f, 0f), top }, new[] { 0.075f, 0.05f, 0.02f }, 5, MallowStem * 0.8f, MallowStem, 0.2f);
            else b.Stem(V(0f, 0f, 0f), top, By(level, 0, 45, 70) * 0.001f, MallowStem);
            if (level == Level.Far)
            {
                b.Lump(top + V(0f, -0.25f, 0f), V(0.62f, 0.62f, 0.62f), 5, 2, MallowDeep, Color.Lerp(MallowLit, MallowPink, 0.45f), 0.4f, 0.2f, 0.4f);
                continue;
            }
            int leaves = By(level, 20, 8, 0), blooms = By(level, 13, 6, 0);
            for (int k = 0; k < leaves; k++)
            {
                float t = Mathf.Lerp(0.42f, 1.05f, k / (float)leaves), turn = k * 2.39996f;
                var w = PlantBrush.Way(turn, 0.25f);
                b.Fan(Vector3.Lerp(V(0f, 0f, 0f), top, t) + w * b.U(0.18f, 0.42f), (w * 0.6f + Vector3.up).normalized, By(level, 15, 26, 0) * 0.01f, 5, MallowDeep, MallowLit, 0.12f, 0.25f);
            }
            for (int k = 0; k < blooms; k++)
            {
                float t = Mathf.Lerp(0.55f, 1.08f, k / (float)blooms), turn = k * 2.39996f + 1f;
                var w = PlantBrush.Way(turn, 0.45f);
                b.Fan(Vector3.Lerp(V(0f, 0f, 0f), top, t) + w * b.U(0.25f, 0.4f), w, By(level, 8, 14, 0) * 0.01f, 5, MallowEye, MallowPink, 0.25f, 0.25f);
            }
        }
        return b.Done(0.35f);
    }

    static ForestShapes.Shape Cradle(int shape, Level level)
    {
        var b = new PlantBrush(11900 + shape * 43);
        float foot = shape == 0 ? 0.34f : 0.2f, wide = shape == 0 ? 0.56f : 0.46f;
        b.Tube(new[] { V(0f, -0.05f, 0f), V(0f, foot * 0.6f, 0f), V(0f, foot, 0f) }, new[] { 0.1f, 0.075f, 0.13f }, By(level, 6, 4, 3), CradleRib * 0.6f, CradleRib);
        int ribs = By(level, 18, 10, 6);
        Vector3 On(float a, float t)
        {
            float r = wide * Mathf.Sin(Mathf.Min(1f, t * 1.15f) * Mathf.PI * 0.56f) * (t > 0.8f ? 1f - (t - 0.8f) * 0.55f : 1f);
            return V(Mathf.Sin(a) * r, foot + 0.62f * wide * 2f * (t * t * 0.75f + t * 0.1f), Mathf.Cos(a) * r);
        }
        for (int k = 0; k < ribs; k++)
        {
            float a = k * 2f * Mathf.PI / ribs;
            int parts = By(level, 4, 2, 2);
            for (int i = 0; i < parts; i++)
            {
                Vector3 p = On(a, i / (float)parts), q = On(a + 0.1f, (i + 1f) / parts);
                var w = V(Mathf.Sin(a), 0.3f, Mathf.Cos(a)).normalized;
                var side = V(Mathf.Cos(a), 0f, -Mathf.Sin(a)) * By(level, 28, 55, 110) * 0.001f;
                var c = Color.Lerp(CradleRib, CradleTip, (i + 1f) / parts);
                int l = b.Corner(p - side, w, Color.Lerp(CradleRib, CradleTip, i / (float)parts)), r = b.Corner(p + side, w, Color.Lerp(CradleRib, CradleTip, i / (float)parts)), t0 = b.Corner(q + side * 0.6f, w, c), t1 = b.Corner(q - side * 0.6f, w, c);
                b.Tri(l, r, t0);
                b.Tri(l, t0, t1);
            }
            if (level == Level.Whole) b.Kite(On(a + 0.1f, 1f), V(Mathf.Sin(a) * 0.4f, 1f, Mathf.Cos(a) * 0.4f), V(Mathf.Sin(a), 0.6f, Mathf.Cos(a)).normalized, 0.17f, 0.05f, CradleTip, CradleTouchA, 0.1f, 0f);
        }
        if (level != Level.Far)
            foreach (float t in new[] { 0.42f, 0.66f })
                for (int k = 0; k < ribs; k++)
                {
                    float a = k * 2f * Mathf.PI / ribs, n = (k + 1) * 2f * Mathf.PI / ribs;
                    var w = V(Mathf.Sin(a), 0.4f, Mathf.Cos(a)).normalized;
                    Vector3 p = On(a, t), q = On(n, t), h = V(0f, 0.035f, 0f);
                    int i0 = b.Corner(p - h, w, CradleWeave * 0.7f), i1 = b.Corner(q - h, w, CradleWeave * 0.7f), i2 = b.Corner(q + h, w, CradleWeave), i3 = b.Corner(p + h, w, CradleWeave);
                    b.Tri(i0, i1, i2);
                    b.Tri(i0, i2, i3);
                }
        b.Fan(V(0f, foot + 0.1f, 0f), Vector3.up, wide * 0.72f, By(level, 10, 6, 5), CradleDown * 0.8f, CradleDown, 0.25f, 0f);
        int eggs = level == Level.Far ? 0 : shape == 0 ? 3 : 2;
        for (int k = 0; k < eggs; k++) b.Lump(V(Mathf.Sin(k * 2.1f) * 0.13f, foot + 0.2f, Mathf.Cos(k * 2.1f) * 0.13f), V(0.085f, 0.105f, 0.085f), By(level, 7, 5, 0), By(level, 4, 2, 0), shape == 0 ? EggBlue * 0.8f : EggPale * 0.8f, shape == 0 ? EggBlue : EggPale, 0f);
        return b.Done(0.05f);
    }

    static ForestShapes.Shape Thrift(int shape, Level level)
    {
        var b = new PlantBrush(12300 + shape * 47);
        int cushions = By(level, 3, 3, 2);
        for (int k = 0; k < cushions; k++)
        {
            float a = k * 2.39996f + shape, r = 0.62f * Mathf.Sqrt((k + 0.3f) / cushions), s = b.U(0.2f, 0.32f);
            var at = V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
            b.Lump(at, V(s, s * 0.45f, s), By(level, 7, 5, 4), 2, ThriftLeaf, ThriftLeafLit, 0.2f, 0f, 0.4f);
            int heads = By(level, 9, 5, 3);
            for (int i = 0; i < heads; i++)
            {
                float t = i * 2.39996f, q = s * 0.85f * Mathf.Sqrt((i + 0.4f) / heads);
                var foot = at + V(Mathf.Sin(t) * q, s * 0.3f, Mathf.Cos(t) * q);
                var head = foot + V(b.U(-0.04f, 0.04f), b.U(0.1f, 0.18f), b.U(-0.04f, 0.04f));
                if (level == Level.Whole) b.Stem(foot, head, 0.005f, ThriftLeafLit, 1f, 0.12f);
                b.Fan(head, V(b.U(-0.3f, 0.3f), 1f, b.U(-0.3f, 0.3f)), By(level, 34, 55, 95) * 0.001f, By(level, 6, 4, 4), ThriftPale, ThriftPink, -0.35f, 0.12f);
            }
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape ScurvyGrass(int shape, Level level)
    {
        var b = new PlantBrush(12700 + shape * 53);
        Color leaf = ScurvyGrassLeaf, lit = ScurvyGrassLit, white = ScurvyGrassWhite;
        for (int k = 0; k < By(level, 20, 8, 4); k++)
        {
            float a = k * 2.39996f, r = 0.7f * Mathf.Sqrt(b.U());
            b.Fan(V(Mathf.Sin(a) * r, b.U(0.03f, 0.08f), Mathf.Cos(a) * r), V(b.U(-0.5f, 0.5f), 1f, b.U(-0.5f, 0.5f)), By(level, 6, 11, 20) * 0.01f, By(level, 5, 4, 4), leaf, lit, 0.1f, 0.05f);
        }
        for (int k = 0; k < By(level, 14, 7, 4); k++)
        {
            float a = k * 2.39996f + 1f, r = 0.68f * Mathf.Sqrt(b.U());
            b.Fan(V(Mathf.Sin(a) * r, b.U(0.1f, 0.17f), Mathf.Cos(a) * r), V(b.U(-0.4f, 0.4f), 1f, b.U(-0.4f, 0.4f)), By(level, 26, 48, 85) * 0.001f, 4, ScurvyGrassTouchA, white, 0f, 0.1f);
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Burrow(int shape, Level level)
    {
        var b = new PlantBrush(13100 + shape * 59);
        Color dark = BurrowDark, earth = BurrowEarth, pale = BurrowPale, turf = BurrowTurf;
        b.Lump(V(0f, 0.02f, -0.16f), V(0.46f, 0.3f, 0.42f), By(level, 8, 6, 5), By(level, 3, 2, 2), earth, turf, 0.22f, 0f, 0.3f);
        var into = V(0f, 0.25f, 1f).normalized;
        int first = b.Corner(V(0f, 0.12f, 0.27f), into, dark), sides = By(level, 9, 6, 4);
        for (int k = 0; k < sides; k++)
        {
            float a = k * 2f * Mathf.PI / sides;
            b.Corner(V(Mathf.Sin(a) * 0.17f, 0.12f + Mathf.Cos(a) * 0.12f, 0.27f + 0.02f * Mathf.Cos(a)), into, dark * 1.6f);
        }
        for (int k = 0; k < sides; k++) b.Tri(first, first + 1 + k, first + 1 + (k + 1) % sides);
        b.Lump(V(0f, -0.02f, 0.6f), V(0.36f, 0.07f, 0.42f), By(level, 8, 6, 4), 2, earth, pale, 0.3f);
        for (int k = 0; k < By(level, 9, 3, 0); k++)
        {
            float a = b.U(-1.4f, 1.4f);
            b.Blade(V(Mathf.Sin(a) * 0.24f, 0.26f, -0.02f + b.U(-0.1f, 0.12f)), V(Mathf.Sin(a) * 0.5f, 0.7f, 0.6f), b.U(0.16f, 0.28f), By(level, 18, 40, 0) * 0.001f, 1.2f, turf * 0.7f, TussockLit, 2);
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape WhiteStones(int shape, Level level)
    {
        var b = new PlantBrush(13500 + shape * 61);
        Color low = WhiteStonesLow, high = WhiteStonesHigh, white = WhiteStonesWhite;
        int count = By(level, 4, 3, 1);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.5f, 0.95f), s = k == 0 ? 0.46f : b.U(0.13f, 0.24f);
            var size = V(s * b.U(0.9f, 1.25f), s * (shape == 1 ? 1.2f : 0.75f), s);
            var at = V(Mathf.Sin(a) * r, s * 0.3f, Mathf.Cos(a) * r);
            b.Stone(at, size, By(level, k == 0 ? 8 : 5, 5, 5), By(level, k == 0 ? 4 : 2, 3, 2), low, level == Level.Far ? white : high, 0.32f);
            for (int i = 0; i < By(level, k == 0 ? 7 : 2, k == 0 ? 3 : 0, 0); i++)
            {
                var w = PlantBrush.Way(i * 2.39996f, b.U(0.7f, 1.5f));
                b.Fan(at + Vector3.Scale(w, size) * 0.98f, w, b.U(0.3f, 0.6f) * s, 6, white, white * 0.92f, -0.3f, 0f);
            }
        }
        return b.Done(0f);
    }
}
