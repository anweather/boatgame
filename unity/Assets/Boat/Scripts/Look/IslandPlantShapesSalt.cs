using UnityEngine;
using static StrangePalette;

// The shapes of the white islands' things (#202). Salt pans: pillars the wind has cut a waist in, the raised edges of the crust's plates, red glasswort, grey saltbush, a date palm, blades of clear gypsum, a desert rose as big as a cart; and the crusted thorn, a dead tree whose salt has grown out in white flags toward the side the weather comes from. Ice-bound skerry: blocks of blue ice, snow lying in a long tail behind a stone, dwarf willow, foam lichen, a window of ice; and the frost fern, a fern with nothing in it but ice.
public static partial class IslandPlantShapes
{
    static Vector2[] O(params float[] v)
    {
        var o = new Vector2[v.Length / 2];
        for (int k = 0; k < o.Length; k++) o[k] = new Vector2(v[k * 2], v[k * 2 + 1]);
        return o;
    }

    static Quaternion Leaning(float x, float z) => Quaternion.FromToRotation(Vector3.up, V(x, 1f, z).normalized);

    static ForestShapes.Shape SaltPillar(int shape, Level level)
    {
        var b = new PlantBrush(31100 + shape * 37);
        int count = shape == 2 ? By(level, 3, 3, 2) : 1;
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.2f, r = k == 0 ? 0f : 1.1f, s = k == 0 ? 1f : 0.62f, tall = shape == 1 ? 1.5f : 1f;
            b.Turned(V(Mathf.Sin(a) * r, -0.1f, Mathf.Cos(a) * r), Leaning(0f, 0.1f + 0.05f * k), O(0.6f * s, 0f, 0.4f * s, 0.18f * s, 0.24f * s, 0.5f * tall * s, 0.26f * s, 0.9f * tall * s, 0.5f * s, 1.25f * tall * s, 0.62f * s, 1.5f * tall * s, 0.44f * s, 1.72f * tall * s, 0f, 1.8f * tall * s),
                new[] { SaltPink, SaltShade, SaltPink, SaltWhite, SaltPink, SaltWhite, SaltCrest, SaltCrest }, By(level, 9, 6, 4), 0.3f);
        }
        for (int k = 0; k < By(level, 7, 0, 0); k++) b.Crystal(V(Mathf.Sin(k * 2.4f) * 0.6f, -0.02f, Mathf.Cos(k * 2.4f) * 0.6f), V(Mathf.Sin(k * 2.4f), 1.2f, Mathf.Cos(k * 2.4f)), b.U(0.12f, 0.26f), 0.05f, 4, SaltShade, SaltCrest);
        return b.Done(0f);
    }

    static ForestShapes.Shape SaltRidges(int shape, Level level)
    {
        var b = new PlantBrush(31500 + shape * 41);
        int sides = shape == 0 ? 6 : 5;
        for (int k = 0; k < sides; k++)
        {
            float u = k * 2f * Mathf.PI / sides, v = (k + 1) * 2f * Mathf.PI / sides, ru = 0.98f + 0.14f * Mathf.Sin(k * 2.7f + shape), rv = 0.98f + 0.14f * Mathf.Sin((k + 1) % sides * 2.7f + shape), high = b.U(0.07f, 0.15f);
            Vector3 p = V(Mathf.Sin(u) * ru, 0f, Mathf.Cos(u) * ru), q = V(Mathf.Sin(v) * rv, 0f, Mathf.Cos(v) * rv), out2 = (p + q).normalized;
            Vector3 pt = p + Vector3.up * high, qt = q + Vector3.up * (high * b.U(0.7f, 1.2f));
            Vector3 no = (out2 + Vector3.up).normalized, ni = (Vector3.up - out2).normalized;
            float w = 0.09f;
            b.Tri(b.Corner(p + out2 * w, no, SaltShade), b.Corner(q + out2 * w, no, SaltShade), b.Corner(qt, no, SaltCrest));
            b.Tri(b.Corner(p + out2 * w, no, SaltShade), b.Corner(qt, no, SaltCrest), b.Corner(pt, no, SaltCrest));
            if (level == Level.Far) continue;
            b.Tri(b.Corner(p - out2 * w, ni, SaltPink), b.Corner(q - out2 * w, ni, SaltPink), b.Corner(qt, ni, SaltCrest));
            b.Tri(b.Corner(p - out2 * w, ni, SaltPink), b.Corner(qt, ni, SaltCrest), b.Corner(pt, ni, SaltCrest));
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Glasswort(int shape, Level level)
    {
        var b = new PlantBrush(31900 + shape * 43);
        int stems = By(level, 13, 7, 4);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f, r = 0.36f * Mathf.Sqrt((k + 0.3f) / stems), high = b.U(0.14f, 0.3f);
            Vector3 foot = V(Mathf.Sin(a) * r, -0.01f, Mathf.Cos(a) * r), top = foot + V(Mathf.Sin(a) * 0.06f, high, Mathf.Cos(a) * 0.06f);
            Color low = k % 4 == 3 ? WortGreen : WortRed, tip = k % 4 == 3 ? WortPink : k % 2 == 0 ? WortPink : WortRed;
            b.Kite(foot, top - foot, V(Mathf.Sin(a), 0.6f, Mathf.Cos(a)).normalized, high, By(level, 4, 7, 13) * 0.01f, low, tip, 0.06f, 0f);
            if (level == Level.Whole)
                for (int i = 0; i < 2; i++) b.Kite(Vector3.Lerp(foot, top, 0.35f + 0.25f * i), PlantBrush.Way(a + (i * 2 - 1) * 1.6f, 0.9f), Vector3.up, high * 0.5f, 0.03f, low, tip, 0.06f, 0f);
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape Saltbush(int shape, Level level)
    {
        var b = new PlantBrush(32300 + shape * 47);
        for (int k = 0; k < By(level, 3, 3, 1); k++)
        {
            float a = k * 2.1f + shape, s = level == Level.Far ? 1.35f : 1f - 0.2f * k;
            var at = V(Mathf.Sin(a) * 0.32f * k, 0.3f * s, Mathf.Cos(a) * 0.32f * k);
            b.Lump(at, V(0.46f, 0.36f, 0.44f) * s, By(level, 7, 6, 5), By(level, 4, 3, 2), BushCore, BushGrey, 0.35f, 0.1f, 0.3f);
            if (level != Level.Far) b.Leaves(at, V(0.52f, 0.42f, 0.5f) * s, By(level, 46, 12, 0), By(level, 13, 24, 0) * 0.01f, By(level, 6, 13, 0) * 0.01f, BushGrey, BushPale, 0.2f);
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape CrustedThorn(int shape, Level level)
    {
        var b = new PlantBrush(32700 + shape * 53);
        float high = shape == 0 ? 3.4f : 2.5f;
        var fork = V(0.1f, high * 0.35f, 0.15f);
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0.12f, high * 0.18f, 0.02f), fork }, new[] { 0.2f, 0.14f, 0.12f }, By(level, 6, 4, 3), SaltDead, SaltDeadTop, 0.3f);
        for (int k = 0; k < By(level, 7, 6, 4); k++)
        {
            float a = k * 2.39996f, reach = high * b.U(0.3f, 0.46f), up = high * b.U(0.25f, 0.62f);
            var elbow = fork + V(Mathf.Sin(a) * reach * 0.5f, up * 0.6f, Mathf.Cos(a) * reach * 0.5f);
            var end = fork + V(Mathf.Sin(a) * reach, up, Mathf.Cos(a) * reach + 0.2f);
            b.Tube(new[] { fork, elbow, end }, new[] { 0.09f, 0.055f, 0.016f }, By(level, 4, 3, 3), SaltDead, SaltWhite, 0.2f);
            int flags = By(level, 15, 6, 2);
            for (int i = 0; i < flags; i++)
            {
                float t = (i + 0.6f) / flags;
                var on = t < 0.5f ? Vector3.Lerp(fork, elbow, t * 2f) : Vector3.Lerp(elbow, end, t * 2f - 1f);
                b.Gloss = 0.35f;
                b.Kite(on, V(b.U(-0.25f, 0.25f), b.U(-0.3f, 0.1f), -1f), V(b.U(-0.8f, 0.8f), 0.8f, -0.2f).normalized, b.U(0.3f, 0.68f), By(level, 14, 28, 50) * 0.01f, SaltWhite, SaltCrest, 0f, 0.1f);
                b.Gloss = 0f;
            }
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape DatePalm(int shape, Level level)
    {
        var b = new PlantBrush(33100 + shape * 59);
        float high = shape == 0 ? 6.4f : 5f;
        var top = V(0.5f, high, 0.2f);
        b.Tube(new[] { V(0f, -0.2f, 0f), V(0.05f, high * 0.3f, 0f), V(0.2f, high * 0.7f, 0.1f), top }, new[] { 0.28f, 0.2f, 0.19f, 0.22f }, By(level, 8, 5, 3), DateBark * 0.8f, DateBark, 0.35f);
        int fronds = By(level, 15, 10, 6);
        for (int k = 0; k < fronds; k++)
        {
            float a = k * 2.39996f, up = Mathf.Lerp(1.1f, -0.1f, k / (float)fronds);
            var way = PlantBrush.Way(a, up);
            if (level == Level.Whole)
            {
                Vector3 at = top, on = way;
                for (int i = 0; i < 6; i++)
                {
                    var next = at + on * 0.42f;
                    b.Stem(at, next, 0.02f, DateLit);
                    var across = V(Mathf.Cos(a), 0f, -Mathf.Sin(a));
                    foreach (float side in new[] { -1f, 1f })
                        for (int j = 0; j < 2; j++) b.Kite(Vector3.Lerp(at, next, j * 0.5f), across * side + on * 0.7f + Vector3.up * 0.25f, Vector3.up, 0.62f * (1f - 0.09f * i), 0.075f, DateDeep, DateLit, 0.3f, 0.25f);
                    at = next;
                    on = (on + Vector3.down * 0.27f).normalized;
                }
            }
            else b.Blade(top, way, 2.5f, By(level, 0, 55, 80) * 0.01f, 1.5f, DateDeep, DateLit, By(level, 0, 3, 2));
        }
        if (level != Level.Far)
            for (int k = 0; k < 4; k++) b.Lump(top + V(Mathf.Sin(k * 1.6f) * 0.42f, -0.55f, Mathf.Cos(k * 1.6f) * 0.42f), V(0.16f, 0.34f, 0.16f), 5, 3, DateFruit * 0.7f, DateFruit, 0.4f);
        return b.Done(0.12f);
    }

    static ForestShapes.Shape Gypsum(int shape, Level level)
    {
        var b = new PlantBrush(33500 + shape * 61) { Gloss = 0.9f };
        for (int k = 0; k < By(level, 9, 6, 3); k++)
        {
            float a = k * 2.39996f + shape, r = 0.12f * k;
            b.Crystal(V(Mathf.Sin(a) * r * 0.5f, -0.1f, Mathf.Cos(a) * r * 0.5f), V(Mathf.Sin(a) * b.U(0.2f, 0.9f), 1f, Mathf.Cos(a) * b.U(0.2f, 0.9f)), b.U(0.5f, 1.5f) * (k == 0 ? 1.3f : 0.8f), b.U(0.09f, 0.17f), 4, GypsumLow, GypsumHigh, 0.3f, 0.4f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape DesertRose(int shape, Level level)
    {
        var b = new PlantBrush(33900) { Gloss = 0.25f };
        int petals = By(level, 26, 18, 9);
        for (int k = 0; k < petals; k++)
        {
            float a = k * 2.39996f, t = k / (float)petals, r = 0.25f + 1.15f * t;
            var up = V(Mathf.Sin(a), Mathf.Lerp(0.15f, 0.9f, t), Mathf.Cos(a));
            b.Slab(V(Mathf.Sin(a) * r * 0.75f, Mathf.Lerp(1.25f, 0.15f, t), Mathf.Cos(a) * r * 0.75f), Mathf.Lerp(0.85f, 0.62f, t), Mathf.Lerp(0.95f, 0.7f, t), 0.07f, b.U() * 3f, up, By(level, 8, 6, 5), RoseSand, Color.Lerp(RosePale, SaltCrest, t * 0.6f), 0.22f);
        }
        b.Lump(V(0f, 0.3f, 0f), V(1.1f, 0.9f, 1.1f), 7, 4, RoseSand * 0.8f, RosePale, 0.3f);
        return b.Done(0f);
    }

    static ForestShapes.Shape IceBlock(int shape, Level level)
    {
        var b = new PlantBrush(34300 + shape * 67) { Gloss = 0.7f };
        for (int k = 0; k < By(level, 5, 4, 2); k++)
        {
            float a = k * 2.4f + shape, s = k == 0 ? 1f : b.U(0.35f, 0.65f), r = k == 0 ? 0f : 0.85f;
            b.Crystal(V(Mathf.Sin(a) * r, -0.25f, Mathf.Cos(a) * r), V(b.U(-0.35f, 0.35f), 1f, b.U(-0.35f, 0.35f)), 2.1f * s, 0.72f * s, 5, IceDeep, IcePale, shape == 1 ? 0.5f : 0.2f, 0.8f);
        }
        b.Gloss = 0f;
        b.Lump(V(0f, -0.05f, 0.5f), V(1.2f, 0.3f, 1.5f), By(level, 9, 7, 5), 3, SnowShade, SnowWhite, 0.2f, 0f, 1f);
        return b.Done(0f);
    }

    static ForestShapes.Shape SnowTail(int shape, Level level)
    {
        var b = new PlantBrush(34700 + shape * 71);
        b.Stone(V(0f, 0.18f, 0f), V(0.52f, 0.46f, 0.44f), By(level, 8, 6, 5), By(level, 4, 3, 2), RockDark, RockPale, 0.4f);
        b.Lump(V(0f, 0.02f, 1.15f), V(0.46f, 0.32f, 1.5f), By(level, 10, 7, 5), 4, SnowShade, SnowWhite, 0.08f, 0f, 1f);
        if (level == Level.Whole) b.Lump(V(0.2f, 0.52f, 0.12f), V(0.3f, 0.1f, 0.3f), 7, 3, SnowShade, SnowWhite, 0.15f, 0f, 1f);
        return b.Done(0f);
    }

    static ForestShapes.Shape DwarfWillow(int shape, Level level)
    {
        var b = new PlantBrush(35100 + shape * 73);
        for (int k = 0; k < By(level, 5, 0, 0); k++) b.Stem(V(0f, 0.02f, 0f), V(Mathf.Sin(k * 1.3f) * 0.55f, 0.05f, Mathf.Cos(k * 1.3f) * 0.55f), 0.012f, WillowStem);
        int leaves = By(level, 34, 14, 6);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f, r = 0.62f * Mathf.Sqrt((k + 0.5f) / leaves);
            var c = k % 3 == 0 ? WillowGold : WillowRed;
            b.Kite(V(Mathf.Sin(a) * r, 0.03f, Mathf.Cos(a) * r), PlantBrush.Way(a + b.U(-0.8f, 0.8f), b.U(0.2f, 0.7f)), Vector3.up, By(level, 11, 17, 30) * 0.01f, By(level, 6, 12, 24) * 0.01f, c * 0.7f, c, 0.04f, 0.1f);
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape FoamLichen(int shape, Level level)
    {
        var b = new PlantBrush(35500 + shape * 79);
        for (int k = 0; k < By(level, 7, 5, 2); k++)
        {
            float a = k * 2.39996f, r = 0.17f * Mathf.Sqrt(k) * 1.5f, s = b.U(0.13f, 0.24f) * (level == Level.Far ? 1.7f : 1f);
            b.Lump(V(Mathf.Sin(a) * r, s * 0.25f, Mathf.Cos(a) * r), V(s, s * 0.7f, s), By(level, 6, 5, 4), By(level, 3, 2, 2), FoamDeep, k % 2 == 0 ? FoamPale : SnowWhite, 0.4f, 0f, 0.4f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape FrostFern(int shape, Level level)
    {
        var b = new PlantBrush(35900 + shape * 83) { Gloss = 1f };
        int fronds = By(level, 8, 6, 5);
        for (int k = 0; k < fronds; k++)
        {
            float a = k * 2f * Mathf.PI / fronds + shape * 0.4f, long2 = b.U(0.8f, 1.25f);
            Vector3 at = V(0f, 0f, 0f), on = PlantBrush.Way(a, 1.05f), across = V(Mathf.Cos(a), 0f, -Mathf.Sin(a));
            if (level == Level.Far)
            {
                b.Blade(at, on, long2, 0.34f, 1.2f, IceMid, SnowWhite, 2);
                continue;
            }
            int parts = By(level, 7, 4, 0);
            for (int i = 0; i < parts; i++)
            {
                var next = at + on * (long2 / parts);
                b.Stem(at, next, 0.014f, IceMid);
                float w = 0.34f * Mathf.Sin(Mathf.PI * (i + 0.8f) / (parts + 0.8f));
                foreach (float side in new[] { -1f, 1f }) b.Kite(at, across * side + on * 0.8f, V(0f, 1f, 0f), w, By(level, 7, 15, 0) * 0.01f, IceMid, SnowWhite, 0f, 0f);
                at = next;
                on = (on + Vector3.down * (1.5f / parts)).normalized;
            }
        }
        b.Turned(V(0f, -0.02f, 0f), Quaternion.identity, O(0.42f, 0f, 0.3f, 0.07f, 0.17f, 0.05f, 0f, 0.03f), new[] { SnowShade, SnowWhite, IceDeep, IceDeep * 0.4f }, By(level, 10, 7, 5), 0.2f);
        return b.Done(0f);
    }

    static ForestShapes.Shape IceWindow(int shape, Level level)
    {
        var b = new PlantBrush(36300) { Gloss = 0.8f };
        int parts = By(level, 12, 9, 6);
        var line = new Vector3[parts + 1];
        var radius = new float[parts + 1];
        for (int k = 0; k <= parts; k++)
        {
            float t = Mathf.PI * k / parts;
            line[k] = V(-Mathf.Cos(t) * 2f, Mathf.Sin(t) * 3f - 0.3f, 0.3f * Mathf.Sin(t * 2f));
            radius[k] = 0.62f + 0.45f * Mathf.Abs(Mathf.Cos(t)) + b.U(-0.08f, 0.12f);
        }
        b.Rope(line, radius, By(level, 8, 6, 5), IceDeep, IceMid, 0.3f);
        for (int k = 1; k < parts; k++) b.Crystal(line[k] + Vector3.up * 0.2f, (line[k] - V(0f, 0.6f, 0f)).normalized + V(0f, 0.2f, b.U(-0.5f, 0.5f)), b.U(0.7f, 1.2f), 0.34f, 5, IceMid, IcePale, 0.4f);
        if (level != Level.Far)
            for (int k = 0; k < 9; k++)
            {
                float t = Mathf.PI * (k + 1.5f) / 12f;
                b.Crystal(V(-Mathf.Cos(t) * 1.5f, Mathf.Sin(t) * 2.45f - 0.3f, 0f), Vector3.down, b.U(0.3f, 0.8f), 0.06f, 4, IceMid, SnowWhite, 0.85f);
            }
        return b.Done(0f);
    }
}
