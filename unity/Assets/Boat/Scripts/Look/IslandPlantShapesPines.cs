using UnityEngine;
using static IslandPlantPalette;

// The shapes of Pine fells' plants (#202): the red pine, bare and orange-barked to two thirds, its needles in level plates; the white birch; heather, bilberry, cotton grass, deep moss cushions, a mossed log with shelves of fungus, grey stones; and the lampbell, one long arched stem hung with a row of pale lit bells, each a little smaller than the last.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape RedPine(int shape, Level level)
    {
        var b = new PlantBrush(14100 + shape * 37);
        float high = shape == 0 ? 13.5f : shape == 1 ? 11.5f : 15f, bend = 0.3f * (shape - 1);
        var line = new[] { V(0f, -0.2f, 0f), V(0f, 0.6f, 0f), V(bend * 0.5f, high * 0.45f, 0.1f), V(bend, high * 0.8f, 0f), V(bend * 1.1f, high * 0.97f, 0f) };
        if (level == Level.Far) b.Stem(line[0], line[4], 0.28f, Color.Lerp(PineBarkLow, PineBarkTop, 0.5f));
        else b.Tube(line, new[] { 0.46f, 0.32f, 0.24f, 0.13f, 0.05f }, By(level, 7, 4, 3), PineBarkLow, PineBarkTop, 0.15f);
        int plates = By(level, 9, 7, 5);
        for (int k = 0; k < plates; k++)
        {
            float t = Mathf.Lerp(0.6f, 1f, k / (plates - 1f)), a = k * 2.39996f + shape;
            float reach = k == plates - 1 ? 0f : Mathf.Lerp(2f, 0.7f, (t - 0.6f) / 0.4f) * b.U(0.8f, 1.1f);
            var trunk = V(bend * t, high * t, 0f);
            var at = trunk + V(Mathf.Sin(a) * reach, 0.35f, Mathf.Cos(a) * reach);
            float r = Mathf.Lerp(1.65f, 0.95f, (t - 0.6f) / 0.4f) * b.U(0.85f, 1.15f);
            if (level != Level.Far && reach > 0f) b.Stem(trunk - V(0f, 0.3f, 0f), at, By(level, 55, 75, 0) * 0.001f, PineBarkTop);
            Needles(b, at, V(r, r * 0.42f, r), level);
        }
        if (level == Level.Whole)
            for (int k = 0; k < 6; k++)
            {
                float a = k * 2.2f, t = b.U(0.25f, 0.55f);
                b.Stem(V(bend * t, high * t, 0f), V(bend * t + Mathf.Sin(a) * 0.9f, high * t + b.U(-0.25f, 0.1f), Mathf.Cos(a) * 0.9f), 0.03f, RedPineTouchA);
            }
        return b.Done(0.32f);
    }

    static void Needles(PlantBrush b, Vector3 at, Vector3 size, Level level)
    {
        b.Lump(at, size * (level == Level.Far ? 1.1f : 0.74f), By(level, 6, 5, 5), 2, PineCore, level == Level.Far ? Color.Lerp(PineDeep, PineLit, 0.6f) : PineDeep, 0.5f, 0.2f, 0.4f);
        int count = By(level, 58, 16, 0);
        for (int k = 0; k < count; k++)
        {
            float y = 1f - 1.7f * (k + 0.5f) / count, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), a = k * 2.39996f;
            var w = V(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r);
            var way = (w + V(b.U(-0.5f, 0.5f), 0.55f, b.U(-0.5f, 0.5f))).normalized;
            b.Kite(at + Vector3.Scale(w, size) * b.U(0.72f, 0.95f), way, (w + Vector3.up * 0.8f).normalized, By(level, 48, 92, 0) * 0.01f, By(level, 15, 44, 0) * 0.01f, PineDeep, Color.Lerp(PineDeep, PineLit, Mathf.Clamp01(0.45f + 0.5f * y) * b.U(0.8f, 1.15f)), 0.2f, 0.05f);
        }
    }

    static ForestShapes.Shape Birch(int shape, Level level)
    {
        var b = new PlantBrush(14500 + shape * 41);
        float high = shape == 0 ? 8f : shape == 1 ? 6.6f : 9f, lean = 0.5f * (shape - 1) + 0.3f;
        var line = new[] { V(0f, -0.1f, 0f), V(lean * 0.2f, high * 0.3f, 0.05f), V(lean * 0.6f, high * 0.65f, 0f), V(lean, high * 0.98f, 0f) };
        if (level == Level.Far) b.Stem(line[0], line[3], 0.12f, BirchBark);
        else b.Tube(line, new[] { 0.17f, 0.12f, 0.075f, 0.02f }, By(level, 7, 4, 3), BirchBark * 0.8f, BirchBark, 0.1f);
        if (level == Level.Whole)
            for (int k = 0; k < 16; k++)
            {
                float t = b.U(0.05f, 0.6f), a = k * 2.39996f;
                var at = t < 0.306f ? Vector3.Lerp(line[0], line[1], t / 0.306f) : Vector3.Lerp(line[1], line[2], (t - 0.306f) / 0.35f);
                var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
                float r = Mathf.Lerp(0.16f, 0.085f, t / 0.6f);
                b.Kite(at + w * r - V(w.z, 0f, -w.x) * 0.07f, V(w.z, 0f, -w.x), w, 0.14f, 0.045f, BirchScar, BirchScar, 0f, 0f);
            }
        int sprays = By(level, 10, 8, 5);
        for (int k = 0; k < sprays; k++)
        {
            float t = Mathf.Lerp(0.4f, 1f, k / (sprays - 1f)), a = k * 2.39996f + shape, reach = Mathf.Lerp(1.5f, 0.15f, (t - 0.4f) / 0.6f);
            var trunk = V(lean * t, high * t, 0f);
            var at = trunk + V(Mathf.Sin(a) * reach, 0.35f, Mathf.Cos(a) * reach);
            if (level != Level.Far) b.Stem(trunk - V(0f, 0.35f, 0f), at, By(level, 22, 38, 0) * 0.001f, BirchTwig);
            if (level == Level.Far)
            {
                b.Lump(at, V(0.95f, 0.8f, 0.95f), 5, 2, BirchDeep, BirchLit, 0.4f, 0.25f, 0.4f);
                continue;
            }
            int leaves = By(level, 40, 13, 0);
            for (int i = 0; i < leaves; i++)
            {
                float u = i * 2.39996f, q = 0.85f * Mathf.Sqrt((i + 0.5f) / leaves);
                var p = at + V(Mathf.Sin(u) * q, b.U(-0.75f, 0.5f) - q * 0.35f, Mathf.Cos(u) * q);
                b.Kite(p, V(b.U(-0.6f, 0.6f), -0.7f, b.U(-0.6f, 0.6f)), (V(Mathf.Sin(u), 0.9f, Mathf.Cos(u))).normalized, By(level, 21, 48, 0) * 0.01f, By(level, 13, 34, 0) * 0.01f, BirchDeep, Color.Lerp(BirchDeep, BirchLit, b.U(0.5f, 1f)), 0.5f, 0.1f);
            }
        }
        return b.Done(0.45f);
    }

    static ForestShapes.Shape Heather(int shape, Level level)
    {
        var b = new PlantBrush(14900 + shape * 43);
        for (int k = 0; k < By(level, 4, 3, 2); k++)
            b.Lump(V(Mathf.Sin(k * 2.4f + shape) * 0.38f, 0f, Mathf.Cos(k * 2.4f + shape) * 0.38f), V(0.33f, 0.2f, 0.33f), By(level, 6, 5, 4), 2, HeatherStem, Color.Lerp(HeatherStem, HeatherDeep, 0.6f), 0.4f, 0f, 0.4f);
        int spikes = By(level, 58, 22, 9);
        for (int k = 0; k < spikes; k++)
        {
            float a = k * 2.39996f, r = 0.8f * Mathf.Sqrt((k + b.U()) / spikes);
            var foot = V(Mathf.Sin(a) * r, 0.14f * (1f - r * r), Mathf.Cos(a) * r);
            var way = V(Mathf.Sin(a) * r * 0.6f + b.U(-0.3f, 0.3f), 1f, Mathf.Cos(a) * r * 0.6f + b.U(-0.3f, 0.3f)).normalized;
            b.Kite(foot, way, (Vector3.up + way).normalized, b.U(0.17f, 0.29f), By(level, 42, 85, 170) * 0.001f, k % 6 == 0 ? HeatherStem : HeatherDeep, k % 6 == 0 ? HeatherTouchA : HeatherLit, 0.12f, 0f);
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Bilberry(int shape, Level level)
    {
        var b = new PlantBrush(15300 + shape * 47);
        Color deep = BilberryDeep, lit = BilberryLit, red = BilberryRed, berry = BilberryBerry;
        b.Lump(V(0f, 0.08f, 0f), V(0.6f, 0.18f, 0.6f), By(level, 6, 5, 5), 2, deep * 0.6f, deep, 0.4f, 0f, 0.5f);
        int leaves = By(level, 46, 16, 6);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f, r = 0.72f * Mathf.Sqrt((k + b.U()) / leaves);
            var p = V(Mathf.Sin(a) * r, 0.33f * (1f - 0.6f * r * r) * b.U(0.6f, 1.05f), Mathf.Cos(a) * r);
            b.Kite(p, V(b.U(-1f, 1f), b.U(0.1f, 0.8f), b.U(-1f, 1f)), (Vector3.up + V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r).normalized, By(level, 11, 22, 42) * 0.01f, By(level, 7, 15, 32) * 0.01f, deep, k % 7 == 0 ? red : lit, 0.12f, 0.1f);
            if (level == Level.Whole && k % 5 == 0) b.Fan(p + V(0f, 0.02f, 0f), V(Mathf.Sin(a), 0.6f, Mathf.Cos(a)), 0.022f, 5, berry * 1.6f, berry, -0.4f, 0f);
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape CottonGrass(int shape, Level level)
    {
        var b = new PlantBrush(15700 + shape * 53);
        Color low = CottonGrassLow, white = CottonGrassWhite;
        int stems = By(level, 13, 7, 4);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f, r = 0.7f * Mathf.Sqrt((k + b.U()) / stems), high = b.U(0.34f, 0.56f);
            var foot = V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r);
            var way = PlantBrush.Way(a, 1.35f);
            var top = foot + way * high;
            if (level == Level.Far) b.Kite(foot, way, Vector3.up, high, 0.07f, low, low);
            else b.Stem(foot, top, By(level, 5, 12, 0) * 0.001f, low, 1f, 0.35f);
            b.Fan(top, V(b.U(-0.4f, 0.4f), 1f, 0.5f), By(level, 40, 62, 105) * 0.001f, 5, white, white * 0.9f, -0.7f, 0.35f);
            if (level == Level.Whole && k % 2 == 0) b.Blade(foot, PlantBrush.Way(a + 1f, 1.1f), 0.36f, 0.016f, 0.5f, low * 0.8f, CottonGrassTouchA, 2);
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape MossCushion(int shape, Level level)
    {
        var b = new PlantBrush(16100 + shape * 59);
        Color deep = MossCushionDeep, lit = MossCushionLit;
        int lumps = By(level, 4, 3, 2);
        for (int k = 0; k < lumps; k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.35f, 0.6f), s = b.U(0.26f, 0.44f);
            b.Lump(V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), V(s, s * 0.42f, s), By(level, 8, 6, 5), By(level, 4, 2, 2), deep, lit, 0.14f, 0f, 0.5f);
        }
        for (int k = 0; k < By(level, 14, 0, 0); k++)
        {
            float a = k * 2.4f, r = b.U(0.05f, 0.5f);
            var foot = V(Mathf.Sin(a) * r, 0.1f, Mathf.Cos(a) * r);
            b.Stem(foot, foot + V(b.U(-0.03f, 0.03f), 0.12f, b.U(-0.03f, 0.03f)), 0.004f, MossCushionTouchA, 1f, 0.05f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape MossLog(int shape, Level level)
    {
        var b = new PlantBrush(16500 + shape * 61);
        float lng = shape == 0 ? 2.8f : 1.9f, r = shape == 0 ? 0.3f : 0.36f, bows = shape == 0 ? 0.16f : -0.1f;
        int sides = By(level, 12, 7, 4), rings = By(level, 12, 5, 2), first = b.shape.verts.Count;
        var furrows = new float[sides];
        for (int s = 0; s < sides; s++) furrows[s] = b.U(0.62f, 1.2f);
        Vector3 Middle(float t) => V(bows * Mathf.Sin(t * Mathf.PI), r * 0.42f, Mathf.Lerp(-lng, lng, t));
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                float t = k / (rings - 1f), a = s * 2f * Mathf.PI / sides;
                bool broken = k == 0 || k == rings - 1;
                var n = V(Mathf.Sin(a), Mathf.Cos(a), 0f);
                float q = r * Mathf.Lerp(1f, 0.72f, t) * b.U(0.9f, 1.08f);
                var at = Middle(t) + n * q + V(0f, 0f, broken ? b.U(-0.55f, 0.55f) * r : 0f);
                float lies = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.8f, n.y + 1.6f * (b.U() - 0.5f) - (broken ? 0.6f : 0f)));
                b.Corner(at, n, Color.Lerp(MossLogBark * (furrows[s] * b.U(0.85f, 1.1f)), Color.Lerp(MossLogMoss, MossLogMossLit, b.U() * b.U()), lies));
            }
        for (int k = 0; k + 1 < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + k * sides + s, c = first + k * sides + (s + 1) % sides;
                b.Tri(a, c, a + sides);
                b.Tri(c, c + sides, a + sides);
            }
        for (int end = 0; end < 2; end++)
        {
            int rim = first + end * (rings - 1) * sides;
            float outward = end == 0 ? -1f : 1f;
            var n = V(0f, 0f, outward);
            int heart = b.Corner(Middle(end) - n * (0.5f * r), n, MossLogTouchB * 0.35f), wood = b.shape.verts.Count;
            for (int s = 0; s < sides; s++) b.Corner(b.shape.verts[rim + s], n, Color.Lerp(MossLogTouchA, MossLogTouchB, b.U()) * b.U(0.6f, 0.9f));
            for (int s = 0; s < sides; s++) b.Tri(heart, wood + s, wood + (s + 1) % sides);
        }
        if (level == Level.Whole)
        {
            var from = Middle(0.68f) + V(0.12f, 0.5f * r, 0f);
            b.Tube(new[] { from, from + V(0.1f, 0.2f, 0.09f), from + V(0.17f, 0.34f, 0.2f) }, new[] { 0.09f, 0.065f, 0.035f }, 6, MossLogBark, MossLogTouchB * 0.7f, 0.25f);
        }
        for (int k = 0; k < By(level, 9, 4, 0); k++)
        {
            float t = (k < 6 ? 0.3f : 0.74f) + b.U(-0.09f, 0.09f), side = k < 6 ? 1f : -1f, up = b.U(-0.1f, 0.55f), q = r * Mathf.Lerp(1f, 0.72f, t) * 0.97f;
            b.Fan(Middle(t) + V(side * Mathf.Cos(up) * q, Mathf.Sin(up) * q, 0f), V(side * 0.35f, 1f, 0f), b.U(0.06f, 0.13f), 6, MossLogTouchC, MossLogTouchD, -0.1f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape GreyStones(int shape, Level level)
    {
        var b = new PlantBrush(16900 + shape * 67);
        Color low = GreyStonesLow, high = GreyStonesHigh, moss = GreyStonesMoss;
        int count = By(level, 4, 3, 1);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.55f, 1.05f), s = k == 0 ? 0.5f : b.U(0.12f, 0.28f);
            var size = V(s * b.U(0.95f, 1.35f), s * (shape == 1 ? 1.1f : 0.7f), s);
            var at = V(Mathf.Sin(a) * r, s * 0.28f, Mathf.Cos(a) * r);
            b.Stone(at, size, By(level, k == 0 ? 8 : 5, 5, 5), By(level, k == 0 ? 4 : 2, 3, 2), low, high, 0.3f);
            for (int i = 0; i < By(level, k == 0 ? 9 : 2, k == 0 ? 3 : 0, 0); i++)
            {
                var w = PlantBrush.Way(i * 2.39996f, b.U(0.6f, 1.5f));
                b.Fan(at + Vector3.Scale(w, size) * 0.99f, w, b.U(0.18f, 0.4f) * s, 6, i % 3 == 0 ? GreyStonesTouchA : moss, i % 3 == 0 ? GreyStonesTouchB : moss * 0.8f, -0.25f, 0f);
            }
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Lampbell(int shape, Level level)
    {
        var b = new PlantBrush(17300 + shape * 71);
        float high = shape == 0 ? 1.15f : 0.85f;
        var line = new Vector3[6];
        for (int k = 0; k < 6; k++)
        {
            float t = k / 5f;
            line[k] = V(0f, high * Mathf.Sin(t * Mathf.PI * 0.72f) * 1.02f, high * 0.95f * t * t);
        }
        for (int k = 0; k < By(level, 4, 3, 2); k++) b.Blade(V(0f, 0f, 0f), PlantBrush.Way(k * 1.7f + 2.4f, 1f), 0.55f, By(level, 12, 14, 20) * 0.01f, 0.9f, LampStem, LampLeaf * 1.2f, By(level, 3, 2, 1));
        if (level == Level.Whole) b.Tube(line, new[] { 0.02f, 0.017f, 0.014f, 0.011f, 0.008f, 0.004f }, 4, LampStem, LampLeaf);
        else for (int k = 1; k < 6; k += 2) b.Stem(line[k - 1], line[Mathf.Min(k + 1, 5)], By(level, 0, 14, 22) * 0.001f, LampStem);
        int bells = By(level, 7, 5, 3);
        for (int k = 0; k < bells; k++)
        {
            float x = Mathf.Lerp(2f, 4.9f, k / (bells - 1f)), size = Mathf.Lerp(1f, 0.55f, k / (bells - 1f));
            int i = Mathf.Min(4, (int)x);
            var at = Vector3.Lerp(line[i], line[i + 1], x - i) - V(0f, 0.05f, 0f);
            float r = 0.085f * size * By(level, 100, 130, 190) * 0.01f, d = 0.16f * size * By(level, 100, 120, 160) * 0.01f;
            int sides = By(level, 7, 5, 4), first = b.shape.verts.Count;
            for (int s = 0; s < sides; s++)
            {
                float a = s * 2f * Mathf.PI / sides;
                var n = V(Mathf.Sin(a), 0.5f, Mathf.Cos(a)).normalized;
                b.Corner(at + V(Mathf.Sin(a) * r * 0.35f, 0f, Mathf.Cos(a) * r * 0.35f), n, LampBell * 0.85f, 1f, 0.3f, k);
                b.Corner(at + V(Mathf.Sin(a) * r, -d, Mathf.Cos(a) * r), n, LampRim, 1f, 0.3f, k);
            }
            for (int s = 0; s < sides; s++)
            {
                int a = first + s * 2, c = first + (s + 1) % sides * 2;
                b.Tri(a, a + 1, c + 1);
                b.Tri(a, c + 1, c);
            }
            b.Fan(at - V(0f, d * 0.8f, 0f), Vector3.up, r * 0.8f, sides, LampThroat * 1.6f, LampThroat, 0f, 0.3f);
        }
        return b.Done(0.3f);
    }
}
