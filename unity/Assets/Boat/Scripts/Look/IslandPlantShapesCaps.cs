using UnityEngine;
using static StrangePalette;

// The shapes of the shaded strange islands (#202). Mushroom wood: caps as tall as trees, puffballs, shelves on a fallen stalk's stump, glowing moss; and two small mushrooms, the plain brown one the snails have bitten and the bright one they have left whole. Lantern moss: the lantern tree, dark and drooping, a pale light hung on each cord. Singing bamboo: green culms, silver ones with holes in them that the wind plays, banana, red ginger, tea clipped round, fallen culms, fluted limestone, flutes hung in a frame. Geode isle: crystals in three depths of violet, stones like grey eggs, some split, lilac grass, and half an egg big enough to sit in.
public static partial class IslandPlantShapes
{
    static void Cap(PlantBrush b, Vector3 at, Quaternion stand, float r, float high, float flat, Color rim, Color crown, Color gill, Color gillDark, int round, int leftOut = 0)
    {
        b.Turned(at, stand, O(r * 0.93f, -0.14f * high, r, 0f, r * 0.9f, high * (0.35f + 0.25f * flat), r * 0.6f, high * (0.75f + 0.15f * flat), r * 0.25f, high * 0.97f, 0f, high), new[] { rim * 0.8f, rim, Color.Lerp(rim, crown, 0.4f), crown, crown, crown }, round, 0.07f, leftOut);
        int first = -1, before = -1;
        for (int k = leftOut; k <= round; k++)
        {
            float a = 2f * Mathf.PI * k / round;
            var n = stand * Vector3.down;
            int c = b.Corner(at + stand * V(Mathf.Sin(a) * r * 0.12f, high * 0.22f, Mathf.Cos(a) * r * 0.12f), n, gillDark), e = b.Corner(at + stand * V(Mathf.Sin(a) * r * 0.93f, -0.13f * high, Mathf.Cos(a) * r * 0.93f), n, k % 2 == 0 ? gill : gillDark);
            if (first >= 0)
            {
                b.Tri(first, before, e);
                b.Tri(first, e, c);
            }
            first = c;
            before = e;
        }
    }

    static ForestShapes.Shape GiantCap(int shape, Level level)
    {
        var b = new PlantBrush(51100 + shape * 241);
        float high = shape == 0 ? 6.2f : shape == 1 ? 7.4f : shape == 2 ? 5.2f : 4.4f, r = shape == 0 ? 2.6f : shape == 1 ? 3.4f : shape == 2 ? 1.7f : 4.6f, dome = shape == 0 ? 1.7f : shape == 1 ? 0.8f : shape == 2 ? 2.6f : 1.4f;
        Color rim = shape == 0 ? CapRustPale : shape == 1 ? CapOchrePale : shape == 2 ? CapVioletPale : CapRustPale, crown = shape == 0 ? CapRust : shape == 1 ? CapOchre : shape == 2 ? CapViolet : CapRust;
        var top = V(0.5f, high, 0.25f);
        float stalk = shape == 3 ? 0.6f : 0.42f;
        b.Tube(new[] { V(0f, -0.3f, 0f), V(-0.1f, high * 0.25f, 0.1f), V(0.12f, high * 0.65f, 0.2f), top }, new[] { stalk * 1.5f, stalk, stalk * 0.82f, stalk * 0.95f }, By(level, 9, 6, 4), CapStalkLow, CapStalk, 0.16f);
        var stand = Leaning(0.12f, 0.08f);
        Cap(b, top, stand, r, dome, shape == 1 || shape == 3 ? 1f : 0f, rim, crown, CapGill, CapGillDark, By(level, 26, 14, 8));
        if (level != Level.Far) b.Turned(V(0.2f, high * 0.72f, 0.2f), stand, O(stalk * 2f, -0.35f, stalk * 1.6f, -0.1f, stalk * 0.85f, 0.1f), new[] { CapGill, CapStalk, CapStalk }, By(level, 12, 7, 0), 0.25f, 0, 0.1f, 0.08f);
        if (shape == 1 || level == Level.Far) return b.Done(0.02f);
        for (int k = 0; k < By(level, 20, 9, 0); k++)
        {
            float a = k * 2.39996f, t = Mathf.Sqrt((k + 0.5f) / By(level, 20, 9, 1)) * 0.86f, y = dome * (1f - Mathf.Pow(t, shape == 2 ? 2.6f : 3f) * 0.74f);
            b.Slab(top + stand * V(Mathf.Sin(a) * r * t, y - 0.05f, Mathf.Cos(a) * r * t), b.U(0.12f, 0.26f), b.U(0.12f, 0.24f), 0.1f, a, stand * V(Mathf.Sin(a) * t * dome / r * 1.6f, 1f, Mathf.Cos(a) * t * dome / r * 1.6f), 5, CapWart, CapWart, 0.3f);
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape SmallCaps(int shape, Level level)
    {
        var b = new PlantBrush(51500 + shape * 251);
        bool safe = shape < 2;
        for (int k = 0; k < By(level, 7, 4, 2); k++)
        {
            float a = k * 2.39996f + shape, r = 0.17f * Mathf.Sqrt(k) * 1.5f, high = b.U(0.16f, 0.5f) * (k == 0 ? 1.4f : 1f), wide = b.U(0.1f, 0.2f) * (safe ? 1.2f : 1f) * (k == 0 ? 1.4f : 1f);
            Vector3 foot = V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r), top = foot + V(Mathf.Sin(a) * 0.06f, high, Mathf.Cos(a) * 0.06f);
            b.Tube(new[] { foot, top }, new[] { 0.035f, 0.026f }, By(level, 5, 3, 3), CapStalkLow, CapStalk, 0.1f);
            var stand = Leaning(Mathf.Sin(a) * 0.25f, Mathf.Cos(a) * 0.25f);
            int round = By(level, 10, 6, 5), bite = safe && level != Level.Far ? 1 + k % 3 : 0;
            if (safe) Cap(b, top, stand, wide, wide * 0.6f, 0.6f, SafeCapPale, SafeCap, SafeFlesh, CapGillDark, round, bite);
            else Cap(b, top, stand, wide, wide * 1.1f, 0f, FairCapPale, FairCap, FairFrill, FairCapPale, round);
            if (!safe && level != Level.Far) b.Turned(Vector3.Lerp(foot, top, 0.7f), stand, O(0.075f, -0.05f, 0.03f, 0.02f), new[] { FairFrill, FairFrill }, By(level, 8, 5, 0), 0.1f, 0, 0f, 0.15f);
            if (safe && level == Level.Whole && k == 0)
                for (int i = 0; i < 7; i++) b.Fan(V(0.25f + 0.13f * i, 0.012f, 0.1f * Mathf.Sin(i * 0.9f)), Vector3.up, 0.065f, 5, SafeTrail, SafeTrail, 0f, 0f);
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape Puffball(int shape, Level level)
    {
        var b = new PlantBrush(51900 + shape * 257);
        for (int k = 0; k < (shape == 0 ? 1 : By(level, 4, 3, 2)); k++)
        {
            float a = k * 2.2f + shape, s = k == 0 ? 0.85f : b.U(0.28f, 0.5f), r = k == 0 ? 0f : 1f;
            b.Turned(V(Mathf.Sin(a) * r, -0.1f, Mathf.Cos(a) * r), Leaning(0.08f * k, 0.1f), O(0.4f * s, 0f, 0.86f * s, 0.35f * s, 1f * s, 0.85f * s, 0.82f * s, 1.35f * s, 0.42f * s, 1.64f * s, 0.16f * s, 1.66f * s, 0f, 1.52f * s), new[] { PuffLow, PuffLow, PuffHigh, PuffHigh, PuffHigh, PuffStar, PuffStar }, By(level, 14, 9, 6), 0.08f);
            for (int i = 0; i < By(level, 18, 0, 0); i++)
            {
                float u = i * 2.39996f, y = 0.6f + 0.95f * i / 18f, w = Mathf.Sqrt(Mathf.Max(0.05f, 1f - Mathf.Pow((y - 0.85f) / 0.85f, 2f)));
                b.Fan(V(Mathf.Sin(a) * r + Mathf.Sin(u) * w * s * 1.01f, y * s - 0.08f, Mathf.Cos(a) * r + Mathf.Cos(u) * w * s * 1.01f), V(Mathf.Sin(u), y - 0.8f, Mathf.Cos(u)), 0.05f * s, 4, PuffStar, PuffLow, 0.2f, 0f);
            }
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape ShelfStump(int shape, Level level)
    {
        var b = new PlantBrush(52300 + shape * 263);
        float high = shape == 0 ? 1.9f : 1.1f;
        b.Tube(new[] { V(0f, -0.2f, 0f), V(0.06f, high * 0.5f, 0f), V(0.16f, high, 0.08f) }, new[] { 0.46f, 0.36f, 0.31f }, By(level, 9, 6, 4), CapStalkLow * 0.8f, CapStalkLow, 0.3f);
        b.Fan(V(0.16f, high - 0.03f, 0.08f), V(0.3f, 1f, 0.2f), 0.33f, By(level, 9, 6, 4), CapStalkLow * 0.5f, CapStalk, 0.3f, 0f);
        for (int k = 0; k < By(level, 9, 5, 2); k++)
        {
            float a = k * 1.3f + shape, y = high * (0.12f + 0.78f * k / By(level, 9, 5, 2)), s = b.U(0.25f, 0.46f);
            b.Turned(V(Mathf.Sin(a) * 0.36f, y, Mathf.Cos(a) * 0.36f), Leaning(Mathf.Sin(a) * 0.15f, Mathf.Cos(a) * 0.15f), O(0f, -0.1f, s * 0.7f, -0.05f, s, 0.02f, s * 0.6f, 0.08f, 0f, 0.1f), new[] { ShelfPale, ShelfPale, SaltCrest, ShelfOrange, CapRust }, By(level, 10, 7, 5), 0.12f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape GlowMoss(int shape, Level level)
    {
        var b = new PlantBrush(52700 + shape * 269);
        for (int k = 0; k < By(level, 5, 4, 2); k++)
        {
            float a = k * 2.39996f + shape, r = 0.23f * Mathf.Sqrt(k), s = b.U(0.16f, 0.32f) * (level == Level.Far ? 1.6f : 1f);
            b.Lump(V(Mathf.Sin(a) * r, 0.01f, Mathf.Cos(a) * r), V(s, s * 0.42f, s), By(level, 7, 5, 4), By(level, 3, 2, 2), GlowDeep, GlowLit, 0.2f, 0f, 0.8f);
        }
        for (int k = 0; k < By(level, 16, 5, 0); k++)
        {
            float a = k * 2.39996f, r = 0.42f * Mathf.Sqrt((k + 0.5f) / 16f);
            var foot = V(Mathf.Sin(a) * r, 0.06f, Mathf.Cos(a) * r);
            b.Kite(foot, V(b.U(-0.3f, 0.3f), 1f, b.U(-0.3f, 0.3f)), V(Mathf.Sin(a), 0.7f, Mathf.Cos(a)).normalized, b.U(0.09f, 0.17f), By(level, 3, 6, 0) * 0.01f, GlowLit, GlowTip, 0.03f, 0f);
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape LanternTree(int shape, Level level)
    {
        var b = new PlantBrush(53100 + shape * 271);
        float high = shape == 0 ? 7f : shape == 1 ? 5.4f : 8.2f;
        var fork = V(0.3f, high * 0.5f, -0.1f);
        b.Tube(new[] { V(0f, -0.2f, 0f), V(-0.2f, high * 0.16f, 0.1f), V(0.12f, high * 0.33f, 0.16f), fork }, new[] { shape == 2 ? 0.95f : 0.6f, 0.36f, 0.3f, 0.26f }, By(level, 8, 5, 4), LanternBark, LanternBarkTop, 0.4f);
        for (int k = 0; k < By(level, 5, 0, 0); k++) b.Tube(new[] { V(0f, 0.55f, 0f), V(Mathf.Sin(k * 1.26f) * 0.7f, 0.2f, Mathf.Cos(k * 1.26f) * 0.7f), V(Mathf.Sin(k * 1.26f) * 1.4f, -0.12f, Mathf.Cos(k * 1.26f) * 1.4f) }, new[] { 0.2f, 0.15f, 0.05f }, 4, LanternBark, LanternBark, 0.3f);
        int limbs = By(level, 7, 6, 4);
        for (int k = 0; k < limbs; k++)
        {
            float a = k * 2.39996f + shape, r = high * b.U(0.24f, 0.4f), up = high * (k < 2 ? 0.42f : b.U(0.12f, 0.32f));
            var elbow = fork + V(Mathf.Sin(a) * r * 0.55f, up, Mathf.Cos(a) * r * 0.55f);
            var end = fork + V(Mathf.Sin(a) * r, up * 0.72f, Mathf.Cos(a) * r);
            if (level != Level.Far) b.Tube(new[] { fork, elbow, end }, new[] { 0.16f, 0.1f, 0.04f }, By(level, 5, 3, 0), LanternBark, LanternBarkTop, 0.25f);
            var size = V(1.25f, 0.5f, 1.25f) * b.U(0.85f, 1.15f);
            b.Lump(end + V(0f, 0.1f, 0f), size * 0.86f, By(level, 8, 6, 5), By(level, 4, 3, 2), LanternCore, LanternDeep, 0.35f, 0.15f, 0.2f);
            if (level != Level.Far) b.Leaves(end, size, By(level, 46, 16, 0), By(level, 30, 56, 0) * 0.01f, By(level, 11, 24, 0) * 0.01f, LanternDeep, LanternLit, 0.25f, -0.55f);
            for (int i = 0; i < By(level, 4, 3, 2); i++)
            {
                float u = i * 1.9f + k, drop = b.U(0.9f, 2.1f);
                var from = end + V(Mathf.Sin(u) * 0.8f, -0.15f, Mathf.Cos(u) * 0.8f);
                var at = from + Vector3.down * Mathf.Min(drop, from.y - 1.9f);
                if (level != Level.Far) b.Stem(from, at, 0.012f, LanternCord, 0.6f, 0.3f);
                b.Lump(at, V(0.13f, 0.18f, 0.13f) * By(level, 10, 13, 19) * 0.1f, By(level, 6, 5, 4), By(level, 4, 2, 2), LanternRim, LanternGlow, 0f, 0.3f, 0.7f);
            }
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape BambooStand(int shape, Level level)
    {
        var b = new PlantBrush(53500 + shape * 277);
        bool silver = shape > 1;
        int culms = By(level, 9, 7, 5);
        for (int k = 0; k < culms; k++)
        {
            float a = k * 2.39996f + shape, r = 0.28f * Mathf.Sqrt(k), high = (silver ? b.U(3.4f, 6.4f) : b.U(7f, 10.5f)) * (shape == 1 ? 0.8f : 1f), wide = By(level, 75, 85, 110) * 0.001f;
            Vector3 foot = V(Mathf.Sin(a) * r, -0.15f, Mathf.Cos(a) * r), mid = foot + V(Mathf.Sin(a) * 0.35f, high * 0.55f, Mathf.Cos(a) * 0.35f), top = foot + V(Mathf.Sin(a) * 1.5f, high, Mathf.Cos(a) * 1.5f);
            Color low = silver ? CulmGrey : CulmGreen, up = silver ? CulmPale : CulmLit;
            b.Tube(silver ? new[] { foot, mid } : new[] { foot, mid, top }, silver ? new[] { wide, wide * 0.92f } : new[] { wide, wide * 0.8f, 0.018f }, By(level, 6, 4, 3), low, k % 3 == 0 ? up : Color.Lerp(low, up, 0.6f), 0f);
            for (int i = 1; i < By(level, 9, 0, 0); i++)
            {
                var on = Vector3.Lerp(foot, mid, i / 9f);
                b.Tube(new[] { on, on + Vector3.up * 0.035f }, new[] { wide * 1.22f, wide * 1.1f }, 6, CulmNode, CulmNode * 0.8f, 0f);
            }
            if (silver)
            {
                if (level != Level.Far)
                    for (int i = 0; i < By(level, 5, 3, 0); i++) b.Fan(Vector3.Lerp(foot, mid, 0.42f + 0.13f * i) + V(0f, 0f, -wide * 1.04f), V(0f, 0f, -1f), wide * 0.62f, 5, CulmHole, CulmHole, 0f, 0f);
                b.Fan(mid, V(0f, 1f, -0.5f), wide * 1.2f, By(level, 6, 4, 3), CulmHole, CulmPale, 0f, 0f);
                continue;
            }
            int sprays = By(level, 6, 5, 3);
            for (int i = 0; i < sprays; i++)
            {
                float t = 0.25f + 0.75f * i / (sprays - 1f);
                var on = Vector3.Lerp(mid, top, t);
                b.Leaves(on, V(0.75f, 0.5f, 0.75f) * (1.15f - 0.5f * t), By(level, 11, 5, 3), By(level, 40, 66, 110) * 0.01f, By(level, 8, 18, 40) * 0.01f, SprayDeep, SprayLit, 0.6f, -0.2f);
            }
        }
        return b.Done(silver ? 0.02f : 0.3f);
    }

    static ForestShapes.Shape Banana(int shape, Level level)
    {
        var b = new PlantBrush(53900 + shape * 281);
        float high = shape == 0 ? 2.1f : 1.4f;
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0.04f, high * 0.6f, 0f), V(0.06f, high, 0.03f) }, new[] { 0.17f, 0.13f, 0.09f }, By(level, 8, 5, 3), BananaStalk * 0.8f, BananaStalk, 0.1f);
        int leaves = By(level, 9, 8, 5);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f;
            if (CutLeaves.On)
            {
                CutBanana(b, V(0.06f, high - 0.02f * k, 0.03f), PlantBrush.Way(a, Mathf.Lerp(1.4f, 0.5f, k / (float)leaves)), b.U(1.9f, 2.5f), By(level, 4, 3, 2));
                continue;
            }
            b.Blade(V(0.06f, high - 0.05f * k * 0.4f, 0.03f), PlantBrush.Way(a, Mathf.Lerp(1.25f, 0.45f, k / (float)leaves)), b.U(1.6f, 2.3f), 0.62f, 1.3f, BananaDeep, k % 3 == 0 ? BananaLit : Color.Lerp(BananaDeep, BananaLit, 0.55f), By(level, 6, 3, 2));
        }
        if (shape == 0 && level != Level.Far)
        {
            for (int k = 0; k < By(level, 14, 4, 0); k++) b.Kite(V(0.32f + 0.12f * Mathf.Sin(k * 2.4f), high - 0.2f - 0.035f * k, 0.12f * Mathf.Cos(k * 2.4f)), V(Mathf.Sin(k * 2.4f), 0.8f, Mathf.Cos(k * 2.4f)), V(Mathf.Sin(k * 2.4f), 0.4f, Mathf.Cos(k * 2.4f)).normalized, 0.2f, 0.07f, BananaFruit * 0.8f, BananaFruit, 0f, 0f);
            b.Lump(V(0.34f, high - 0.95f, 0f), V(0.09f, 0.17f, 0.09f), 6, 4, BananaBud * 0.7f, BananaBud, 0.1f);
        }
        return b.Done(0.35f);
    }

    static ForestShapes.Shape RedGinger(int shape, Level level)
    {
        var b = new PlantBrush(54300 + shape * 283);
        for (int k = 0; k < By(level, 7, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, high = b.U(0.7f, 1.3f), r = 0.12f * Mathf.Sqrt(k);
            Vector3 foot = V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), top = foot + V(Mathf.Sin(a) * 0.3f, high, Mathf.Cos(a) * 0.3f);
            b.Stem(foot, top, By(level, 13, 17, 24) * 0.001f, GingerStem, 1f, 0.3f);
            int leaves = By(level, 7, 4, 2);
            for (int i = 0; i < leaves; i++) b.Kite(Vector3.Lerp(foot, top, 0.15f + 0.75f * i / leaves), PlantBrush.Way(a + (i % 2 == 0 ? 1.2f : -1.6f), 0.4f), Vector3.up, By(level, 42, 50, 60) * 0.01f, By(level, 11, 17, 28) * 0.01f, BananaDeep, BananaLit, 0.2f, 0.25f);
            if (k % 2 == 0) b.Lump(top + V(0f, 0.09f, 0f), V(0.065f, 0.17f, 0.065f) * By(level, 10, 12, 15) * 0.1f, By(level, 6, 4, 4), By(level, 4, 3, 2), GingerRed, k % 4 == 0 ? GingerPink : GingerRed, 0.35f, 0.3f);
        }
        return b.Done(0.25f);
    }

    static ForestShapes.Shape BambooLitter(int shape, Level level)
    {
        var b = new PlantBrush(54700 + shape * 293);
        for (int k = 0; k < By(level, 26, 11, 5); k++)
        {
            float a = k * 2.39996f, r = 0.75f * Mathf.Sqrt((k + 0.5f) / By(level, 26, 11, 5));
            var c = k % 3 == 0 ? LitterBrown : LitterStraw;
            b.Kite(V(Mathf.Sin(a) * r, 0.015f + 0.001f * k, Mathf.Cos(a) * r), PlantBrush.Way(b.U() * 6.28f, 0.03f), Vector3.up, By(level, 20, 30, 50) * 0.01f, By(level, 4, 8, 16) * 0.01f, c * 0.9f, c, 0f, -0.05f);
        }
        if (shape == 1) b.Tube(new[] { V(-1.4f, 0.07f, 0.2f), V(0f, 0.09f, 0f), V(1.5f, 0.06f, -0.3f) }, new[] { 0.075f, 0.07f, 0.055f }, By(level, 6, 4, 3), CulmGrey, CulmPale, 0f);
        return b.Done(0f);
    }

    static ForestShapes.Shape TeaBush(int shape, Level level)
    {
        var b = new PlantBrush(57900 + shape * 389);
        int count = level == Level.Far ? 1 : 2;
        for (int k = 0; k < count; k++)
        {
            var at = V(level == Level.Far ? 0f : k * 0.9f - 0.45f, 0.3f, 0f);
            var size = V(level == Level.Far ? 0.95f : 0.56f, 0.42f, 0.5f);
            b.Lump(at, size, By(level, 8, 6, 6), By(level, 5, 3, 3), TeaDeep, TeaLit * 0.85f, 0.12f, 0.05f, 0.5f);
            if (level != Level.Far) b.Leaves(at, size * 1.04f, By(level, 34, 9, 0), By(level, 11, 22, 0) * 0.01f, By(level, 5, 12, 0) * 0.01f, TeaLit, TeaTip, 0.05f, 0.8f);
            for (int i = 0; i < By(level, 4, 0, 0); i++) b.Fan(at + V(Mathf.Sin(i * 2.4f + shape) * 0.34f, 0.36f, Mathf.Cos(i * 2.4f) * 0.3f), Vector3.up, 0.05f, 6, IslandPlantPalette.HibiscusGold, TeaBloom, 0.2f, 0.05f);
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape Pinnacle(int shape, Level level)
    {
        var b = new PlantBrush(55100 + shape * 307);
        for (int k = 0; k < By(level, 6, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : 0.42f + 0.1f * k, high = (k == 0 ? 3.2f : b.U(1.1f, 2.4f)) * (shape == 1 ? 0.7f : 1f), w = 0.44f * b.U(0.8f, 1.2f);
            b.Turned(V(Mathf.Sin(a) * r, -0.25f, Mathf.Cos(a) * r), Leaning(b.U(-0.1f, 0.1f), b.U(-0.1f, 0.1f)), O(w * 1.3f, 0f, w, high * 0.25f, w * 0.72f, high * 0.55f, w * 0.4f, high * 0.82f, 0f, high), new[] { LimeMoss, LimeLow, LimeHigh, LimeHigh, SaltCrest }, By(level, 10, 7, 5), 0.2f, 0, 0.2f, By(level, 16, 14, 0) * 0.01f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape WindFlutes(int shape, Level level)
    {
        var b = new PlantBrush(55500);
        foreach (float side in new[] { -1f, 1f }) b.Tube(new[] { V(side * 1.7f, -0.3f, 0f), V(side * 1.62f, 3.3f, 0f) }, new[] { 0.09f, 0.075f }, By(level, 7, 5, 3), CulmGrey, CulmPale, 0.05f);
        b.Tube(new[] { V(-2f, 3.02f, 0f), V(0f, 3.12f, 0f), V(2f, 3.02f, 0f) }, new[] { 0.075f, 0.08f, 0.075f }, By(level, 7, 5, 3), CulmGrey, CulmPale, 0.05f);
        for (int k = 0; k < 9; k++)
        {
            float x = -1.28f + 0.32f * k, long2 = 0.7f + 0.17f * k;
            Vector3 top = V(x, 2.72f, 0.04f * (k % 2)), end = top + Vector3.down * long2;
            b.Stem(V(x, 3.08f, 0f), top, 0.012f, LitterStraw);
            b.Tube(new[] { end, top }, new[] { 0.055f + 0.004f * k, 0.055f + 0.004f * k }, By(level, 7, 5, 3), CulmPale, k % 2 == 0 ? CulmGrey : CulmPale, 0f);
            if (level != Level.Far) b.Fan(Vector3.Lerp(top, end, 0.2f) + V(0f, 0f, 0.075f + 0.004f * k), V(0f, 0f, 1f), 0.04f, 5, CulmHole, CulmHole, 0f, 0f);
        }
        return b.Done(0.02f);
    }

    static void Gem(int depth, out Color low, out Color high)
    {
        low = depth == 0 ? GemPaleLow : depth == 1 ? GemMidLow : GemDeepLow;
        high = depth == 0 ? GemPaleHigh : depth == 1 ? GemMidHigh : GemDeepHigh;
    }

    static ForestShapes.Shape Amethyst(int shape, Level level)
    {
        var b = new PlantBrush(55900 + shape * 311) { Gloss = 1f };
        Gem(shape / 2, out var low, out var high);
        for (int k = 0; k < By(level, 11, 7, 3); k++)
        {
            float a = k * 2.39996f + shape, out2 = k == 0 ? 0f : b.U(0.35f, 1.05f), long2 = (k == 0 ? 1.5f : b.U(0.45f, 1.1f)) * (shape % 2 == 0 ? 1f : 0.7f);
            b.Crystal(V(Mathf.Sin(a) * 0.28f * out2, -0.12f, Mathf.Cos(a) * 0.28f * out2), V(Mathf.Sin(a) * out2, 1f, Mathf.Cos(a) * out2), long2, long2 * 0.16f + 0.03f, By(level, 6, 5, 4), low, high);
        }
        return b.Done(0f);
    }

    static void HalfEgg(PlantBrush b, Vector3 at, Quaternion stand, float s, int gems, int depth, Level level)
    {
        b.Turned(at, stand, O(0f, -1f * s, 0.62f * s, -0.8f * s, 0.95f * s, -0.34f * s, 1f * s, 0f, 0.86f * s, 0.01f * s, 0.8f * s, -0.32f * s, 0.5f * s, -0.66f * s, 0f, -0.8f * s), new[] { EggOut, EggOut, EggPale, EggOut, EggRind, EggBand, GemDeepLow, GemDeepLow }, By(level, 14, 10, 6), 0.1f);
        Gem(depth, out var low, out var high);
        b.Gloss = 1f;
        for (int k = 0; k < gems; k++)
        {
            float a = k * 2.39996f, t = Mathf.Sqrt((k + 0.5f) / gems) * 1.25f;
            var on = V(Mathf.Sin(a) * Mathf.Sin(t) * 0.82f, -Mathf.Cos(t) * 0.78f, Mathf.Cos(a) * Mathf.Sin(t) * 0.82f) * s;
            b.Crystal(at + stand * on, stand * (on * -1f + V(0f, 0.12f, 0f)), s * b.U(0.22f, 0.5f), s * b.U(0.07f, 0.11f), By(level, 5, 4, 3), k % 3 == 0 ? low : GemMidLow, k % 4 == 0 ? GemPaleHigh : k % 2 == 0 ? GemMidHigh : high);
        }
        b.Gloss = 0f;
    }

    static ForestShapes.Shape GeodeEgg(int shape, Level level)
    {
        var b = new PlantBrush(56300 + shape * 313);
        if (shape == 2)
        {
            for (int k = 0; k < By(level, 3, 3, 2); k++) b.Stone(V(Mathf.Sin(k * 2.3f) * 0.75f * Mathf.Min(k, 1), 0.25f - 0.08f * k, Mathf.Cos(k * 2.3f) * 0.75f * Mathf.Min(k, 1)), V(0.55f, 0.48f, 0.5f) * (1f - 0.25f * k), By(level, 9, 7, 5), By(level, 5, 4, 3), EggOut, EggPale, 0.16f);
            return b.Done(0f);
        }
        HalfEgg(b, V(0f, 0.62f, 0f), Leaning(0.15f, 1.5f), 0.72f, By(level, 24, 12, 5), 1 + shape, level);
        if (shape == 1) HalfEgg(b, V(0.95f, 0.3f, 0.75f), Leaning(-0.2f, 0.25f), 0.5f, By(level, 14, 6, 3), 1, level);
        return b.Done(0f);
    }

    static ForestShapes.Shape LilacGrass(int shape, Level level)
    {
        var b = new PlantBrush(56700 + shape * 317);
        int blades = By(level, 15, 7, 4);
        for (int k = 0; k < blades; k++)
        {
            float a = k * 2.39996f, r = 0.26f * Mathf.Sqrt(k / (float)blades);
            b.Blade(V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), PlantBrush.Way(a, b.U(0.9f, 1.4f)), b.U(0.35f, 0.75f), By(level, 25, 48, 95) * 0.001f, 0.6f, LilacLow, k % 3 == 0 ? LilacTip : LilacMid, By(level, 3, 2, 1));
        }
        return b.Done(0.35f);
    }

    static ForestShapes.Shape CrystalCrust(int shape, Level level)
    {
        var b = new PlantBrush(57100 + shape * 331) { Gloss = 0.8f };
        for (int k = 0; k < By(level, 14, 7, 3); k++)
        {
            float a = k * 2.39996f, r = 0.55f * Mathf.Sqrt((k + 0.4f) / 14f);
            b.Crystal(V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r), V(b.U(-0.7f, 0.7f), 1f, b.U(-0.7f, 0.7f)), b.U(0.08f, 0.24f), By(level, 25, 40, 75) * 0.001f, 4, shape == 0 ? GemMidLow : GemPaleLow, shape == 0 ? GemMidHigh : GemPaleHigh);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape EggSeat(int shape, Level level)
    {
        var b = new PlantBrush(57500);
        HalfEgg(b, V(0f, 1.75f, 0f), Leaning(0f, 2.2f), 2.35f, By(level, 85, 45, 14), 2, level);
        b.Slab(V(0f, 0.05f, 0.75f), 1.25f, 0.85f, 0.38f, 0.3f, V(0f, 1f, 0.03f), By(level, 9, 7, 5), EggOut, EggPale, 0.15f);
        for (int k = 0; k < By(level, 6, 4, 0); k++) b.Stone(V(Mathf.Sin(k * 1.05f - 1.3f) * 2.4f, 0.1f, Mathf.Cos(k * 1.05f - 1.3f) * 1.4f), V(0.4f, 0.3f, 0.36f), By(level, 7, 5, 0), 3, EggOut, EggPale, 0.25f);
        return b.Done(0f);
    }
}
