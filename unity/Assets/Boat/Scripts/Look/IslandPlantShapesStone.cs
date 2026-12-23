using UnityEngine;
using static IslandPlantPalette;

// The shapes of the stony islands' things and of what people left on the ordinary islands' paths (#202): stumps of six-sided basalt columns, cinders, the fire lily; a cairn of flat stones, a log let into a steep path with a peg at each end, and branches laid over a wet one.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape ColumnStumps(int shape, Level level)
    {
        var b = new PlantBrush(26100 + shape * 37);
        int count = By(level, 6, 5, 3);
        for (int k = 0; k < count; k++)
        {
            float a = Mathf.Floor(k * 1.5f) * 1.0472f, r = k == 0 ? 0f : 0.66f, high = b.U(0.25f, 1.15f) * (shape == 2 ? 0.6f : 1f);
            var at = V(Mathf.Sin(a + k) * r, -0.2f, Mathf.Cos(a + k) * r);
            var top = at + V(b.U(-0.06f, 0.06f), high + 0.2f, b.U(-0.06f, 0.06f));
            Color side = Color.Lerp(ColumnLow, ColumnHigh, b.U());
            for (int s = 0; s < 6; s++)
            {
                float u = s * 1.0472f, v = (s + 1) * 1.0472f;
                Vector3 p = V(Mathf.Sin(u), 0f, Mathf.Cos(u)) * 0.34f, q = V(Mathf.Sin(v), 0f, Mathf.Cos(v)) * 0.34f, n = (p + q).normalized;
                int i = b.Corner(at + p, n, ColumnLow), j = b.Corner(at + q, n, ColumnLow), l = b.Corner(top + q, n, side), m = b.Corner(top + p, n, side);
                b.Tri(i, j, l);
                b.Tri(i, l, m);
            }
            b.Fan(top, Vector3.up, 0.345f, 6, k % 3 == 0 ? SarsenHigh : ColumnTop, ColumnTop, 0f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape CinderStones(int shape, Level level)
    {
        var b = new PlantBrush(26500 + shape * 41);
        for (int k = 0; k < By(level, 6, 4, 2); k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.35f, 0.95f), s = k == 0 ? 0.32f : b.U(0.06f, 0.17f);
            b.Stone(V(Mathf.Sin(a) * r, s * 0.3f, Mathf.Cos(a) * r), V(s * b.U(0.9f, 1.3f), s * b.U(0.6f, 1f), s), By(level, k == 0 ? 7 : 5, 5, 4), By(level, 3, 2, 2), CinderLow, k % 3 == 1 ? CinderRust : CinderHigh, 0.55f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape FireLily(int shape, Level level)
    {
        var b = new PlantBrush(26900 + shape * 43);
        int stems = By(level, 5, 4, 3);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f + shape, r = 0.42f * Mathf.Sqrt(k * 0.5f), high = b.U(0.4f, 0.72f);
            var foot = V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
            var top = foot + V(b.U(-0.08f, 0.08f), high, b.U(-0.08f, 0.08f));
            b.Stem(foot, top, By(level, 8, 13, 20) * 0.001f, FireStem, 1f, 0.2f);
            for (int i = 0; i < By(level, 6, 2, 1); i++) b.Kite(Vector3.Lerp(foot, top, 0.15f + 0.12f * i), PlantBrush.Way(i * 2.4f, 0.4f), Vector3.up, 0.2f, 0.035f, FireStem * 0.8f, FireLeafLit, 0.15f, 0.2f);
            int petals = By(level, 6, 5, 4);
            for (int i = 0; i < petals; i++)
            {
                float u = i * 2f * Mathf.PI / petals;
                b.Kite(top, V(Mathf.Sin(u), 0.75f, Mathf.Cos(u)), V(Mathf.Sin(u) * 0.3f, 1f, Mathf.Cos(u) * 0.3f).normalized, By(level, 17, 21, 30) * 0.01f, By(level, 7, 11, 19) * 0.01f, FireThroat, k % 2 == 0 ? FirePetal : FirePetalTwo, 0.2f, 0.2f);
            }
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape Cairn(int shape, Level level)
    {
        var b = new PlantBrush(27300 + shape * 47);
        int stones = shape == 0 ? By(level, 4, 4, 3) : By(level, 7, 6, 4);
        float high = shape == 0 ? 0.62f : 1.35f, wide = shape == 0 ? 0.3f : 0.5f, at = 0f;
        for (int k = 0; k < stones; k++)
        {
            float t = k / (float)stones, thick = high / stones * b.U(0.8f, 1.2f), r = wide * (1f - 0.7f * t) * b.U(0.82f, 1.12f);
            b.Stone(V(b.U(-0.05f, 0.05f), at + thick * 0.5f, b.U(-0.05f, 0.05f)), V(r, thick * 0.8f, r * b.U(0.72f, 1f)), By(level, 7, 5, 4), By(level, 4, 3, 2), GreyStonesLow, Color.Lerp(GreyStonesHigh, SarsenHigh, b.U()), 0.2f);
            at += thick;
        }
        for (int k = 0; k < By(level, shape == 0 ? 5 : 9, 0, 0); k++)
        {
            float a = k * 2.4f, s = b.U(0.06f, 0.12f);
            b.Stone(V(Mathf.Sin(a) * wide * 1.3f, s * 0.3f, Mathf.Cos(a) * wide * 1.3f), V(s * 1.3f, s * 0.7f, s), 5, 2, GreyStonesLow, GreyStonesHigh, 0.4f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape StepLog(int shape, Level level)
    {
        var b = new PlantBrush(27700 + shape * 53);
        b.Tube(new[] { V(-0.72f, 0.02f, 0f), V(0f, 0.035f, 0.03f), V(0.72f, 0.015f, 0f) }, new[] { 0.085f, 0.095f, 0.08f }, By(level, 6, 4, 3), DeadWoodDark, DeadWood, 0.12f);
        if (level == Level.Far) return b.Done(0f);
        foreach (float x in new[] { -0.6f, 0.6f }) b.Stem(V(x, -0.1f, -0.1f), V(x + 0.01f, 0.11f, -0.105f), 0.022f, DeadWood);
        b.Fan(V(-0.72f, 0.02f, 0f), V(-1f, 0f, 0f), 0.08f, 6, BoughTouchA, BoughTouchB, 0f, 0f);
        b.Fan(V(0.72f, 0.015f, 0f), V(1f, 0f, 0f), 0.076f, 6, BoughTouchA, BoughTouchB, 0f, 0f);
        return b.Done(0f);
    }

    static ForestShapes.Shape LaidBranch(int shape, Level level)
    {
        var b = new PlantBrush(28100 + shape * 59);
        float r = shape == 0 ? 0.055f : 0.042f, bend = b.U(-0.06f, 0.06f);
        b.Tube(new[] { V(-0.85f, 0.03f, bend), V(-0.1f, 0.045f, 0f), V(0.85f, 0.03f, -bend) }, new[] { r, r * 0.9f, r * 0.6f }, By(level, 5, 3, 3), DeadWoodDark, DeadWood, 0.2f);
        if (level == Level.Whole) b.Stem(V(0.3f, 0.04f, 0f), V(0.62f, 0.06f, 0.24f), r * 0.5f, DeadWood);
        return b.Done(0f);
    }
}
