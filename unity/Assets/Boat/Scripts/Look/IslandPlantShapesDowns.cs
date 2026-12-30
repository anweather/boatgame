using UnityEngine;
using static IslandPlantPalette;

// The shapes of Green downs' plants (#202): the broad oak, the hawthorn combed by the wind and white with may, gorse in flower, bracken, the meadow's seeding grass, poppies, daisies, bluebells, foxgloves, old anthills grown over with thyme, a fallen bough, the grey sarsens and flints; and the vane, one tall pale leaf on a bare stem standing edge to the weather with a red comb down its lee side.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape Oak(int shape, Level level)
    {
        var b = new PlantBrush(900 + shape * 37);
        float lean = 0.4f + 0.4f * shape;
        Vector3 fork = V(lean * 0.3f, 2.6f, 0.2f), top = V(lean * 0.5f, 5.2f, 0.3f);
        if (level != Level.Far)
        {
            int sides = By(level, 8, 5, 3);
            b.Tube(new[] { V(0f, -0.2f, 0f), V(0f, 0.35f, 0f), V(lean * 0.1f, 1.3f, 0.1f), fork, top }, new[] { 0.78f, 0.5f, 0.4f, 0.36f, 0.15f }, sides, OakBark * 0.75f, OakBarkTop, 0.2f);
        }
        else b.Stem(V(0f, 0f, 0f), top, 0.5f, OakBark);
        int limbs = shape == 1 ? 6 : 5;
        for (int k = 0; k < limbs; k++)
        {
            float a = k * 2f * Mathf.PI / limbs + b.U(-0.3f, 0.3f), reach = b.U(2.6f, 3.9f), high = b.U(4.2f, 5.6f);
            var from = fork + V(0f, b.U(-0.4f, 1.2f), 0f);
            var elbow = from + V(Mathf.Sin(a) * reach * 0.55f, (high - from.y) * 0.35f, Mathf.Cos(a) * reach * 0.55f);
            var end = V(Mathf.Sin(a) * reach + fork.x, high, Mathf.Cos(a) * reach + fork.z);
            if (level == Level.Whole) b.Tube(new[] { from, elbow, end }, new[] { 0.22f, 0.15f, 0.06f }, 5, OakBark, OakBarkTop, 0.2f);
            else if (level == Level.Low) b.Stem(from, end, 0.16f, OakBark);
            Clump(b, end + V(0f, 0.35f, 0f), b.U(1.8f, 2.4f), level);
        }
        for (int k = 0; k < 3; k++)
        {
            float a = k * 2.1f + shape;
            Clump(b, top + V(Mathf.Sin(a) * 1.3f, 1.2f + 0.5f * k, Mathf.Cos(a) * 1.3f), b.U(1.9f, 2.4f), level);
        }
        return b.Done(0.3f);
    }

    static void Clump(PlantBrush b, Vector3 at, float r, Level level)
    {
        var size = V(r, r * 0.66f, r);
        if (level == Level.Far)
        {
            b.Lump(at, size * 1.08f, 5, 2, OakDeep, Color.Lerp(OakDeep, OakLit, 0.75f), 0.35f, 0.2f, 0.45f);
            return;
        }
        b.Lump(at, size * 0.74f, 6, 3, OakCore, Color.Lerp(OakCore, OakLit, 0.5f), 0.5f, 0.2f, 0.45f);
        b.Leaves(at, size, By(level, 84, 30, 0), By(level, 54, 96, 0) * 0.01f, By(level, 31, 60, 0) * 0.01f, OakDeep, OakLit, 0.2f);
    }

    static ForestShapes.Shape Hawthorn(int shape, Level level)
    {
        var b = new PlantBrush(1300 + shape * 41);
        var line = new[] { V(0f, -0.1f, 0f), V(0.05f, 0.7f, 0.12f), V(-0.05f, 1.35f, 0.5f), V(0f, 2f, 1.15f) };
        if (level == Level.Far) b.Stem(line[0], line[3], 0.14f, ThornBark);
        else
        {
            b.Tube(line, new[] { 0.2f, 0.14f, 0.11f, 0.06f }, By(level, 6, 4, 3), ThornBark * 0.8f, ThornBark, 0.3f);
            b.Stem(line[1], V(0.7f, 1.9f, 0.9f), 0.05f, ThornBark);
            b.Stem(line[2], V(-0.7f, 2.2f, 1.2f), 0.05f, ThornBark);
        }
        float bloom = shape == 0 ? 0.5f : 0.16f;
        for (int k = 0; k < 6; k++)
        {
            float t = k / 5f;
            var at = V(b.U(-0.75f, 0.75f), Mathf.Lerp(1.75f, 2.75f, t) + b.U(-0.15f, 0.2f), Mathf.Lerp(0f, 2.3f, t) + b.U(-0.15f, 0.15f));
            var size = V(0.72f, 0.36f, 0.85f) * Mathf.Lerp(0.8f, 1f, Mathf.Sin(t * Mathf.PI));
            if (level == Level.Far)
            {
                b.Lump(at, size * 1.15f, 5, 2, ThornDeep, Color.Lerp(ThornLit, May, bloom), 0.3f, 0.2f);
                continue;
            }
            b.Lump(at, size * 0.72f, 5, 2, ThornDeep * 0.6f, ThornDeep, 0.4f, 0.2f);
            int leaves = By(level, 46, 12, 0);
            b.Leaves(at, size, Mathf.RoundToInt(leaves * (1f - bloom * 0.6f)), By(level, 30, 62, 0) * 0.01f, By(level, 18, 40, 0) * 0.01f, ThornDeep, ThornLit, 0.35f);
            b.Leaves(at + V(0f, 0.05f, 0f), size * 1.04f, Mathf.RoundToInt(leaves * bloom), By(level, 20, 46, 0) * 0.01f, By(level, 18, 40, 0) * 0.01f, MayShade, May, 0.12f);
        }
        return b.Done(0.35f);
    }

    static ForestShapes.Shape Gorse(int shape, Level level)
    {
        var b = new PlantBrush(1700 + shape * 43);
        int heaps = shape == 0 ? 4 : 3;
        for (int k = 0; k < heaps; k++)
        {
            float a = k * 2.4f + shape, r = k == 0 ? 0f : 0.55f;
            var at = V(Mathf.Sin(a) * r, 0.45f + (k == 0 ? 0.18f : 0f), Mathf.Cos(a) * r);
            var size = V(0.62f, 0.55f + (k == 0 ? 0.15f : 0f), 0.62f) * b.U(0.85f, 1.1f);
            b.Lump(at, size * (level == Level.Far ? 1f : 0.8f), By(level, 6, 5, 5), 2, GorseDeep * 0.7f, level == Level.Far ? Color.Lerp(GorseLit, GorseGold, 0.4f) : GorseDeep, 0.35f);
            int spikes = By(level, 60, 14, 0), blooms = By(level, 46, 12, 0);
            for (int i = 0; i < spikes; i++)
            {
                var w = PlantBrush.Way(i * 2.39996f, Mathf.Lerp(-0.1f, 1.5f, b.U()));
                b.Kite(at + Vector3.Scale(w, size) * 0.72f, w, (w + Vector3.up * 0.4f).normalized, By(level, 26, 48, 0) * 0.01f, By(level, 6, 20, 0) * 0.01f, GorseDeep, GorseLit, 0.05f, 0f);
            }
            for (int i = 0; i < blooms; i++)
            {
                var w = PlantBrush.Way(i * 2.39996f + 1f, Mathf.Lerp(0.05f, 1.5f, Mathf.Sqrt(b.U())));
                var p = at + Vector3.Scale(w, size) * b.U(0.86f, 1.04f);
                b.Kite(p, (w + Vector3.up * 0.7f).normalized, w, By(level, 13, 30, 0) * 0.01f, By(level, 9, 24, 0) * 0.01f, GorseOrange, GorseGold, 0.05f, 0f);
            }
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape Bracken(int shape, Level level)
    {
        var b = new PlantBrush(2100 + shape * 47);
        int fronds = By(level, 6, 4, 3), pinnae = By(level, 7, 3, 1);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, lng = b.U(0.75f, 1.05f);
            var way = PlantBrush.Way(a, 1.15f);
            var at = V(Mathf.Sin(a) * 0.08f, 0f, Mathf.Cos(a) * 0.08f);
            var lit = f == fronds - 1 && shape == 1 ? FernRust : FernLit;
            for (int k = 0; k < pinnae; k++)
            {
                var next = at + way * (lng / pinnae);
                if (level == Level.Whole) b.Stem(at, next, 0.012f, FernStem);
                float t = (k + 1f) / pinnae;
                way = (way + V(Mathf.Sin(a), -0.75f, Mathf.Cos(a)) * (1.1f / pinnae)).normalized;
                if (t > 0.25f || level == Level.Far)
                {
                    var side = Vector3.Cross(way, Vector3.up).normalized;
                    float wide = level == Level.Far ? 0.42f : 0.42f * (1.15f - t) + 0.05f;
                    var n = (Vector3.up + PlantBrush.Way(a, 0f) * 0.3f).normalized;
                    foreach (float s in new[] { -1f, 1f })
                        b.Kite(next, side * s + way * 0.55f, n, wide, By(level, 15, 34, 60) * 0.01f, FernDeep, lit, 0.2f, 0.25f);
                }
                at = next;
            }
        }
        return b.Done(0.25f);
    }

    static ForestShapes.Shape MeadowGrass(int shape, Level level)
    {
        var b = new PlantBrush(2500 + shape * 53);
        int tufts = By(level, 5, 4, 3), blades = By(level, 2, 1, 1);
        for (int k = 0; k < tufts; k++)
        {
            float a = k * 2.39996f + shape, r = 0.78f * Mathf.Sqrt((k + 0.4f) / tufts), tall = b.U(0.75f, 1.15f) * (shape == 2 ? 0.75f : 1f);
            var foot = V(Mathf.Sin(a) * r, -0.03f, Mathf.Cos(a) * r);
            for (int i = 0; i < blades; i++)
                b.Blade(foot + V(b.U(-0.05f, 0.05f), 0f, b.U(-0.05f, 0.05f)), PlantBrush.Way(b.U() * 6.28f, b.U(1.05f, 1.4f)), 0.52f * tall, By(level, 28, 90, 170) * 0.001f, 0.5f, HayLow, HayMid, level == Level.Whole ? 2 : 1);
            for (int i = 0; i < By(level, k == 1 ? 2 : 1, 2, 1); i++)
            {
                var way = PlantBrush.Way(b.U() * 6.28f, b.U(1.25f, 1.5f));
                var top = foot + way * (0.72f * tall);
                if (level != Level.Far) b.Stem(foot, top, By(level, 5, 12, 0) * 0.001f, HayMid, 0.8f, 0.5f);
                var nods = way + V(b.U(-0.45f, 0.45f), 0f, b.U(-0.45f, 0.45f));
                b.Kite(top - way * 0.05f, nods, Vector3.up, By(level, 17, 22, 34) * 0.01f, By(level, 17, 26, 62) * 0.001f, HayMid, shape == 1 ? HayRed : HaySeed, 0.5f, 0.2f);
                for (int s = 0; s < By(level, 2, 0, 0); s++) b.Kite(top + way * (0.055f * s - 0.03f), nods + PlantBrush.Way(b.U() * 6.28f, 0f) * 0.8f, Vector3.up, 0.09f - 0.02f * s, 0.013f, HayMid, shape == 1 ? HayRed : HaySeed, 0.5f, 0.3f);
            }
        }
        return b.Done(0.5f);
    }

    struct FlowerLook
    {
        public Color stem, leaf, middle, petal, petalTwo;
        public float high, wide, cup;
        public int petals, count;
        public float parted, pale;
    }

    static readonly FlowerLook PoppyLook = new FlowerLook { stem = MeadowGrassTouchA, leaf = MeadowGrassTouchB, middle = MeadowGrassTouchC, petal = MeadowGrassTouchD, petalTwo = MeadowGrassTouchE, high = 0.52f, wide = 0.062f, cup = 0.3f, petals = 4, count = 7, parted = 0.8f };
    static readonly FlowerLook DaisyLook = new FlowerLook { stem = MeadowGrassTouchA, leaf = MeadowGrassTouchB, middle = MeadowGrassTouchF, petal = MeadowGrassTouchG, petalTwo = MeadowGrassTouchH, high = 0.4f, wide = 0.044f, cup = -0.12f, petals = 5, count = 7, parted = 0.4f, pale = 0.4f };

    static ForestShapes.Shape Flowers(int shape, Level level, FlowerLook f)
    {
        var b = new PlantBrush(2900 + shape * 59 + f.petals * 7);
        int count = By(level, f.count, f.count / 2, f.count / 3);
        float big = By(level, 100, 150, 230) * 0.01f;
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f, r = 0.75f * Mathf.Sqrt((k + b.U()) / count), high = f.high * b.U(0.65f, 1.15f);
            var foot = V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r);
            var head = foot + V(b.U(-0.07f, 0.07f), high, b.U(-0.07f, 0.07f));
            if (level == Level.Whole)
            {
                b.Stem(foot, head, 0.006f, f.stem, 1f, 0.3f);
                b.Kite(foot, PlantBrush.Way(b.U() * 6.28f, 0.7f), Vector3.up, 0.2f, 0.05f, f.leaf * 0.8f, f.leaf);
            }
            else if (level == Level.Low) b.Kite(foot, head - foot, Vector3.up, high * 0.8f, 0.04f, f.leaf * 0.8f, f.leaf);
            var n = (Vector3.up + V(b.U(-0.5f, 0.5f), 0f, b.U(-0.5f, 0.5f))).normalized;
            float wide = f.wide * big * b.U(0.8f, 1.2f);
            var petal = k % 3 == 0 ? f.petalTwo : f.petal;
            if (level != Level.Whole)
            {
                b.Fan(head, n, wide, 4, Color.Lerp(f.middle, petal, f.pale), petal, f.cup);
                continue;
            }
            b.Bloom(head, n, wide, f.petals, f.parted, f.pale > 0f ? petal * 0.8f : f.middle, petal, f.cup);
            if (f.pale > 0f) b.Fan(head + n * (wide * 0.12f), n, wide * 0.28f, 4, f.middle * 0.7f, f.middle, -0.3f);
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape Bluebell(int shape, Level level)
    {
        var b = new PlantBrush(3300 + shape * 61);
        int stems = By(level, 13, 7, 4);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f + shape, r = 0.66f * Mathf.Sqrt((k + b.U()) / stems), high = b.U(0.24f, 0.38f);
            var foot = V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r);
            float nod = b.U() * 6.28f;
            var over = V(Mathf.Sin(nod), 0f, Mathf.Cos(nod));
            if (level == Level.Whole)
            {
                b.Blade(foot, PlantBrush.Way(a + 1f, 0.8f), 0.26f, 0.022f, 0.9f, BellLeaf, BellLeafLit, 2);
                b.Stem(foot, foot + V(0f, high, 0f) + over * 0.05f, 0.006f, BellLeaf);
                for (int i = 0; i < 4; i++)
                {
                    float t = 0.62f + 0.13f * i;
                    b.Kite(foot + V(0f, high * t, 0f) + over * (0.05f * t), over + V(0f, -0.8f, 0f), (over + Vector3.up).normalized, 0.055f, 0.036f, BellDeep, BellLit, 0.3f, 0f);
                }
            }
            else
            {
                b.Kite(foot, PlantBrush.Way(a + 1f, 0.6f), Vector3.up, 0.26f, 0.07f, BellLeaf, BellLeafLit);
                b.Kite(foot + V(0f, high * 0.45f, 0f), Vector3.up + over * 0.5f, (over + Vector3.up).normalized, By(level, 0, 20, 26) * 0.01f, By(level, 0, 9, 20) * 0.01f, BellDeep, BellLit, 0.3f, 0f);
            }
        }
        return b.Done(0.4f);
    }

    static ForestShapes.Shape Foxglove(int shape, Level level)
    {
        var b = new PlantBrush(3700 + shape * 67);
        for (int k = 0; k < By(level, 5, 3, 2); k++) b.Kite(V(0f, 0.02f, 0f), PlantBrush.Way(k * 1.26f, 0.45f), Vector3.up, 0.34f, 0.13f, GloveLeaf * 0.7f, GloveLeaf, 0.1f, 0.3f);
        int spikes = shape == 0 ? 1 : 2;
        for (int s = 0; s < spikes; s++)
        {
            float high = 1.25f - 0.35f * s;
            var foot = V(0.12f * s, 0f, 0.05f * s);
            var top = foot + V(0.05f, high, 0.04f);
            b.Stem(foot, top, 0.014f, GloveLeaf, 1f, 0.15f);
            int bells = By(level, 18, 7, 3);
            for (int k = 0; k < bells; k++)
            {
                float t = Mathf.Lerp(0.38f, 0.97f, k / (bells - 1f)), a = k * 2.4f;
                var w = V(Mathf.Sin(a), -0.55f, Mathf.Cos(a));
                b.Kite(Vector3.Lerp(foot, top, t), w, (w + Vector3.up * 1.2f).normalized, Mathf.Lerp(0.11f, 0.04f, t) * By(level, 100, 170, 260) * 0.01f, Mathf.Lerp(0.08f, 0.03f, t) * By(level, 100, 190, 300) * 0.01f, GloveDeep, GloveLit, 0.1f, 0f);
            }
        }
        return b.Done(0.4f);
    }

    static ForestShapes.Shape Vane(int shape, Level level)
    {
        var b = new PlantBrush(4100 + shape * 71);
        float high = shape == 0 ? 0.62f : 0.5f, tall = shape == 0 ? 1.35f : 1.1f, lng = shape == 0 ? 0.95f : 0.8f;
        if (level == Level.Whole)
        {
            b.Tube(new[] { V(0f, -0.05f, 0f), V(0f, high * 0.5f, 0.015f), V(0f, high, 0f) }, new[] { 0.035f, 0.022f, 0.028f }, 5, VaneStem * 0.8f, VaneStem);
            for (int k = 0; k < 5; k++) b.Kite(V(0f, 0.02f, 0f), PlantBrush.Way(k * 1.26f, 0.35f), Vector3.up, 0.24f, 0.09f, VaneFoot * 0.7f, VaneFoot, 0.05f, 0.2f);
        }
        else b.Stem(V(0f, 0f, 0f), V(0f, high, 0f), By(level, 0, 3, 5) * 0.01f, VaneStem);
        int rows = By(level, 7, 4, 2);
        var edge = new Vector3[rows + 1];
        var back = new Vector3[rows + 1];
        for (int k = 0; k <= rows; k++)
        {
            float t = k / (float)rows;
            float bulge = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.75f));
            edge[k] = V(0.02f * Mathf.Sin(t * 5f), high + tall * t, 0.16f * t * t);
            back[k] = edge[k] + V(0.05f * bulge * Mathf.Sin(t * 4f + 1f), -0.12f * bulge, lng * bulge * (1f - 0.35f * t) + 0.01f);
        }
        foreach (float side in new[] { 1f, -1f })
        {
            var n = (V(side, 1.1f, 0f)).normalized;
            for (int k = 0; k < rows; k++)
            {
                float t0 = k / (float)rows, t1 = (k + 1f) / rows;
                int a = b.Corner(edge[k] + V(side * 0.004f, 0f, 0f), n, Color.Lerp(VaneMid, VanePale, t0), 0.1f, 0.5f, t0), c = b.Corner(edge[k + 1] + V(side * 0.004f, 0f, 0f), n, Color.Lerp(VaneMid, VanePale, t1), 0.2f, 0.5f, t1);
                int d = b.Corner(back[k + 1] + V(side * 0.004f, 0f, 0f), n, Color.Lerp(VaneMid, VanePale, 0.2f + 0.7f * t1), 0.8f, 0.5f, t1), e = b.Corner(back[k] + V(side * 0.004f, 0f, 0f), n, Color.Lerp(VaneMid, VanePale, 0.2f + 0.7f * t0), 0.8f, 0.5f, t0);
                if (side > 0f) { b.Tri(a, c, d); b.Tri(a, d, e); }
                else { b.Tri(a, d, c); b.Tri(a, e, d); }
            }
        }
        int combs = By(level, 14, 6, 2);
        for (int k = 0; k < combs; k++)
        {
            float x = Mathf.Lerp(0.25f, rows - 0.4f, k / Mathf.Max(1f, combs - 1f));
            int i = Mathf.Min(rows - 1, (int)x);
            var at = Vector3.Lerp(back[i], back[i + 1], x - i);
            b.Kite(at, V(0f, 0.25f, 1f), V(1f, 0.4f, 0f), By(level, 15, 22, 36) * 0.01f, By(level, 5, 10, 30) * 0.01f, VaneComb, VaneCombTip, 0.6f, 0.2f);
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape Anthill(int shape, Level level)
    {
        var b = new PlantBrush(4500 + shape * 73);
        Color sod = HillTurf * 0.62f, sodLit = HillTurf * 0.8f;
        var round = V(0.5f, 0.19f, 0.44f);
        b.Lump(V(0f, -0.03f, 0f), round, By(level, 9, 7, 6), By(level, 4, 2, 2), Color.Lerp(HillEarth * 0.6f, sod, 0.6f), sodLit, 0.42f, 0f, 1.2f);
        for (int k = 0; k < By(level, 34, 10, 0); k++)
        {
            bool rim = k % 3 != 0;
            var w = PlantBrush.Way(k * 2.39996f, rim ? b.U(0.12f, 0.45f) : b.U(0.6f, 1.5f));
            var at = V(0f, -0.03f, 0f) + Vector3.Scale(w, round) * (rim ? 0.95f : 1f);
            if (shape == 0 && !rim) b.Fan(at + w * 0.015f, w, By(level, 3, 8, 0) * 0.01f, 4, Thyme, ThymeLit, 0f, 0f);
            else b.Kite(at, (w + V(b.U(-0.6f, 0.6f), 0.5f, b.U(-0.6f, 0.6f))).normalized, w, By(level, 17, 24, 0) * 0.01f, By(level, 3, 8, 0) * 0.01f, sod, sodLit, 0.2f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Marram(int shape, Level level)
    {
        var b = new PlantBrush(6100 + shape * 97);
        int blades = By(level, 22, 9, 5);
        for (int k = 0; k < blades; k++)
        {
            float a = k * 2.39996f, r = 0.16f * Mathf.Sqrt(b.U());
            var foot = V(Mathf.Sin(a) * r, -0.04f, Mathf.Cos(a) * r);
            var c = k % 5 == 0 ? MarramDead : MarramTip;
            b.Blade(foot, PlantBrush.Way(a + 0.4f, b.U(0.75f, 1.45f)) + V(0f, 0f, 0.25f), b.U(0.55f, 0.95f), By(level, 18, 42, 90) * 0.001f, 0.75f, MarramLow, c, By(level, 3, 2, 1));
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape SeaKale(int shape, Level level)
    {
        var b = new PlantBrush(6500 + shape * 101);
        int leaves = By(level, 14, 8, 5);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f, up = Mathf.Lerp(0.25f, 1.2f, k / (float)leaves);
            var way = PlantBrush.Way(a, up);
            var lit = (Vector3.up + V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.4f).normalized;
            b.Kite(way * 0.06f, way, lit, b.U(0.32f, 0.46f), By(level, 24, 30, 40) * 0.01f, k % 4 == 0 ? KaleRib : Kale * 0.8f, KaleLit, 0.1f, 0.25f);
        }
        if (shape == 0)
            for (int k = 0; k < By(level, 16, 6, 2); k++)
            {
                float a = k * 2.39996f, r = 0.2f * Mathf.Sqrt(b.U());
                b.Fan(V(Mathf.Sin(a) * r, b.U(0.42f, 0.56f), Mathf.Cos(a) * r), V(Mathf.Sin(a) * 0.5f, 1f, Mathf.Cos(a) * 0.5f), By(level, 4, 8, 15) * 0.01f, 4, KaleBloom * 0.85f, KaleBloom, 0f, 0.1f);
            }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape Bough(int shape, Level level)
    {
        var b = new PlantBrush(4900 + shape * 79);
        float lng = shape == 0 ? 2.1f : 1.5f;
        var line = new[] { V(0.1f, 0.14f, -lng), V(0f, 0.2f, -lng * 0.3f), V(-0.12f, 0.22f, lng * 0.4f), V(0.1f, 0.34f, lng) };
        b.Tube(line, new[] { 0.26f, 0.21f, 0.15f, 0.06f }, By(level, 7, 5, 3), DeadWoodDark, DeadWood, 0.25f);
        if (level == Level.Far) return b.Done(0f);
        b.Fan(line[0], V(0f, 0f, -1f), 0.25f, 7, BoughTouchA, BoughTouchB, 0f, 0f);
        b.Stem(line[1], V(0.75f, 0.75f, 0.1f), 0.06f, DeadWood);
        b.Stem(line[2], V(-0.7f, 0.55f, 1.2f), 0.045f, DeadWood);
        b.Stem(line[2], V(0.45f, 0.85f, 1.4f), 0.04f, DeadWood);
        for (int k = 0; k < By(level, 30, 8, 0); k++)
        {
            float t = b.U(), a = b.U(-0.9f, 0.9f);
            var at = Vector3.Lerp(line[0], line[2], t) + V(Mathf.Sin(a), Mathf.Cos(a), 0f) * Mathf.Lerp(0.25f, 0.16f, t);
            b.Fan(at, V(Mathf.Sin(a), Mathf.Cos(a), 0f), By(level, 9, 20, 0) * 0.01f, 5, MossLit, Moss, -0.15f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Sarsen(int shape, Level level)
    {
        var b = new PlantBrush(5300 + shape * 83);
        var size = shape == 0 ? V(0.95f, 0.5f, 0.65f) : shape == 1 ? V(0.7f, 0.62f, 0.8f) : V(1.15f, 0.36f, 0.75f);
        b.Stone(V(0f, size.y * 0.45f, 0f), size, By(level, 9, 6, 5), By(level, 5, 3, 2), SarsenLow, SarsenHigh, 0.24f);
        for (int k = 0; k < By(level, 16, 4, 0); k++)
        {
            var w = PlantBrush.Way(k * 2.39996f, b.U(0.35f, 1.4f));
            b.Fan(V(0f, size.y * 0.45f, 0f) + Vector3.Scale(w, size) * 1.0f, w, b.U(0.05f, 0.13f), 6, k % 4 == 0 ? LichenGold : LichenPale, k % 4 == 0 ? LichenGold * 0.8f : LichenPale * 0.85f, 0f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Flint(int shape, Level level)
    {
        var b = new PlantBrush(5700 + shape * 89);
        int count = By(level, 9, 5, 3);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f, r = 0.8f * Mathf.Sqrt((k + b.U()) / count), s = b.U(0.045f, 0.12f) * (shape == 0 ? 1f : 0.8f);
            bool rind = k % 3 != 0;
            b.Stone(V(Mathf.Sin(a) * r, s * 0.35f, Mathf.Cos(a) * r), V(s * b.U(0.9f, 1.5f), s * 0.7f, s), By(level, 5, 4, 3), 2, rind ? FlintRind * 0.8f : FlintBlack, rind ? FlintRind : FlintGrey, 0.5f);
        }
        return b.Done(0f);
    }
}
