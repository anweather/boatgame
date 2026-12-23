using UnityEngine;
using static StrangePalette;

// The shapes of the islands that were alive (#202). Whalefall: a whale's ribs standing out of the sand with its skull at the head, drums of backbone, heaps of kelp, a bright crust on the bone, two jawbones set up as a gate; and air kelp, which stands up on its floats as if the sea were still there. Sleeping giant: barnacles as high as a knee, lifted scales, hair, thicket, the folded lips of a breathing hole, and one shut eye. Risen reef: brain coral, staghorn, table coral, a clam that holds the rain; and sea fans, standing flat to the weather as they stood to the current.
public static partial class IslandPlantShapes
{
    static void Drum(PlantBrush b, Vector3 at, Quaternion stand, float r, float high, Level level)
    {
        b.Turned(at, stand, O(r, 0f, r * 0.84f, high * 0.25f, r * 0.82f, high * 0.7f, r, high, r * 0.8f, high * 1.04f, 0f, high * 0.94f), new[] { BoneMid, BoneLow, BoneMid, BoneHigh, BoneHigh, BoneMid }, By(level, 11, 7, 5), 0.12f, 0, 0.08f);
    }

    static void Rounded(ref Vector3[] line, ref float[] radius)
    {
        int n = line.Length;
        var on = new Vector3[2 * n - 2];
        var wide = new float[2 * n - 2];
        for (int k = 0; k < n - 1; k++)
        {
            float from = k == 0 ? 0f : 0.25f, to = k == n - 2 ? 1f : 0.75f;
            on[2 * k] = Vector3.Lerp(line[k], line[k + 1], from);
            on[2 * k + 1] = Vector3.Lerp(line[k], line[k + 1], to);
            wide[2 * k] = Mathf.Lerp(radius[k], radius[k + 1], from);
            wide[2 * k + 1] = Mathf.Lerp(radius[k], radius[k + 1], to);
        }
        line = on;
        radius = wide;
    }

    static ForestShapes.Shape WhaleRibs(int shape, Level level)
    {
        var b = new PlantBrush(43100 + shape * 157);
        int pairs = shape == 0 ? 8 : shape == 1 ? 6 : 3;
        float from = -(pairs - 1) * 0.62f;
        for (int k = 0; k < pairs; k++)
        {
            float t = pairs > 1 ? k / (pairs - 1f) : 0f, s = 0.55f + 0.45f * Mathf.Sin(Mathf.PI * (0.18f + 0.66f * t)), z = from + k * 1.24f;
            foreach (float side in new[] { -1f, 1f })
            {
                bool broken = (k * 5 + (side > 0f ? 3 : 0) + shape) % 7 == 1;
                var line = broken ? new[] { V(side * 0.8f, -0.3f, z), V(side * 2f * s, 0.7f * s, z + 0.08f), V(side * 2.6f * s, 1.9f * s, z + 0.15f) }
                    : new[] { V(side * 0.8f, -0.3f, z), V(side * 2.1f * s, 0.8f * s, z + 0.08f), V(side * 2.75f * s, 2.3f * s, z + 0.16f), V(side * 2.3f * s, 3.8f * s, z + 0.24f), V(side * 1.1f * s, 4.75f * s, z + 0.4f) };
                var radius = broken ? new[] { 0.2f, 0.19f, 0.03f } : new[] { 0.2f, 0.2f, 0.17f, 0.13f, 0.05f };
                if (level == Level.Whole) Rounded(ref line, ref radius);
                b.Rope(line, radius, By(level, 7, 4, 3), BoneLow, BoneHigh, 0.06f);
            }
            if (level != Level.Far || k % 2 == 0) Drum(b, V(0f, -0.12f, z), Leaning(0f, 0.12f * (k % 2)), 0.46f, 0.5f, level);
        }
        if (shape != 0) return b.Done(0f);
        float h = from - 1.5f;
        b.Lump(V(0f, 0.55f, h - 0.5f), V(1.25f, 0.95f, 1.2f), By(level, 10, 7, 5), By(level, 5, 4, 3), BoneLow, BoneHigh, 0.16f);
        b.Tube(new[] { V(0f, 0.75f, h - 1f), V(0f, 0.6f, h - 2.6f), V(0f, 0.15f, h - 4.4f) }, new[] { 0.85f, 0.5f, 0.12f }, By(level, 8, 6, 4), BoneMid, BoneHigh, 0.1f);
        foreach (float side in new[] { -1f, 1f })
        {
            b.Rope(new[] { V(side * 1.1f, 0.1f, h - 0.2f), V(side * 1.75f, 0.12f, h - 2.2f), V(side * 0.75f, 0.05f, h - 4.7f) }, new[] { 0.17f, 0.2f, 0.09f }, By(level, 6, 4, 3), BoneMid, BoneHigh, 0.1f);
            if (level != Level.Far) b.Lump(V(side * 1.02f, 0.72f, h - 0.95f), V(0.3f, 0.27f, 0.36f), 7, 4, BoneHole, BoneHole, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Backbone(int shape, Level level)
    {
        var b = new PlantBrush(43500 + shape * 163);
        int drums = shape == 0 ? 1 : By(level, 3, 3, 2);
        for (int k = 0; k < drums; k++)
        {
            float a = k * 2.2f + shape;
            var at = V(Mathf.Sin(a) * 0.62f * Mathf.Min(k, 1), k == 0 ? -0.08f : 0.2f, Mathf.Cos(a) * 0.62f * Mathf.Min(k, 1));
            var stand = k == 0 ? Leaning(0.12f, 0.08f) : Leaning(Mathf.Sin(a) * 3f, Mathf.Cos(a) * 3f);
            Drum(b, at, stand, k == 0 ? 0.42f : 0.33f, k == 0 ? 0.48f : 0.42f, level);
            if (level != Level.Far && k == 0)
                foreach (float side in new[] { -1f, 1f }) b.Slab(V(side * 0.6f, 0.16f, 0f), 0.42f, 0.15f, 0.07f, 0f, V(side * -0.25f, 1f, 0.1f), 6, BoneMid, BoneHigh, 0.15f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape KelpHeap(int shape, Level level)
    {
        var b = new PlantBrush(43900 + shape * 167) { Gloss = 0.3f };
        b.Lump(V(0f, 0.02f, 0f), V(0.62f, 0.2f, 0.5f), By(level, 8, 6, 5), By(level, 3, 2, 2), KelpDark, KelpBrown, 0.35f, 0f, 0.4f);
        for (int k = 0; k < By(level, 15, 6, 2); k++)
        {
            float a = k * 2.39996f;
            b.Blade(V(Mathf.Sin(a) * 0.14f, 0.2f, Mathf.Cos(a) * 0.14f), PlantBrush.Way(a, 0.1f), b.U(0.5f, 1.1f), By(level, 17, 24, 38) * 0.01f, 0.5f, KelpBrown, k % 3 == 0 ? KelpGold : KelpBrown, By(level, 3, 2, 1));
        }
        for (int k = 0; k < By(level, 5, 0, 0); k++) b.Lump(V(Mathf.Sin(k * 2.4f) * 0.4f, 0.17f, Mathf.Cos(k * 2.4f) * 0.4f), V(0.06f, 0.06f, 0.09f), 5, 3, KelpBrown, KelpFloat, 0f);
        return b.Done(0f);
    }

    static ForestShapes.Shape AirKelp(int shape, Level level)
    {
        var b = new PlantBrush(44300 + shape * 173) { Gloss = 0.25f };
        int stalks = By(level, 4, 4, 3);
        for (int k = 0; k < stalks; k++)
        {
            float a = k * 2.39996f + shape, high = b.U(2.6f, 4.6f) * (shape == 0 ? 1f : 0.75f), wave = b.U() * 6f;
            int parts = By(level, 9, 5, 3);
            var line = new Vector3[parts + 1];
            var radius = new float[parts + 1];
            for (int i = 0; i <= parts; i++)
            {
                float t = i / (float)parts;
                line[i] = V(Mathf.Sin(a) * 0.3f + 0.22f * Mathf.Sin(wave + t * 5f) * t, high * t - 0.05f, Mathf.Cos(a) * 0.3f + 0.22f * Mathf.Cos(wave + t * 4f) * t + 0.75f * t * t);
                radius[i] = By(level, 32, 40, 55) * 0.001f * (1f - 0.55f * t);
            }
            b.Rope(line, radius, By(level, 4, 3, 3), KelpDark, KelpBrown, 0f);
            for (int i = 1; i <= parts; i++)
            {
                float turn = i * 2.4f + a;
                b.Blade(line[i], PlantBrush.Way(turn, 0.3f) + V(0f, 0f, 0.5f), Mathf.Lerp(1.1f, 0.65f, i / (float)parts), By(level, 17, 26, 42) * 0.01f, 0.35f, KelpBrown, KelpGold, By(level, 3, 2, 1));
                if (level != Level.Far) b.Lump(line[i] + PlantBrush.Way(turn + 1.6f, 0.4f) * 0.13f, V(0.07f, 0.1f, 0.07f), By(level, 5, 4, 0), By(level, 3, 2, 0), KelpBrown, KelpFloat, 0f, 0.3f);
            }
            b.Lump(line[parts], V(0.13f, 0.2f, 0.13f), By(level, 7, 5, 4), By(level, 4, 3, 2), KelpGold, KelpFloat, 0f, 0.4f);
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape BoneCrust(int shape, Level level)
    {
        var b = new PlantBrush(44700 + shape * 179);
        bool red = shape > 1;
        for (int k = 0; k < By(level, 9, 5, 2); k++)
        {
            float a = k * 2.39996f + shape, r = 0.22f * Mathf.Sqrt(k), s = b.U(0.1f, 0.22f) * (level == Level.Far ? 1.8f : 1f);
            b.Fan(V(Mathf.Sin(a) * r, 0.018f + 0.003f * k, Mathf.Cos(a) * r), Vector3.up, s, By(level, 9, 6, 5), red ? CrustRed : CrustOrange, red ? CrustRedPale : CrustGold, 0.06f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape JawGate(int shape, Level level)
    {
        var b = new PlantBrush(45100);
        foreach (float side in new[] { -1f, 1f })
            b.Rope(new[] { V(side * 1.75f, -0.4f, 0f), V(side * 2.06f, 0.7f, 0f), V(side * 2.18f, 1.8f, 0f), V(side * 2.08f, 2.9f, 0f), V(side * 1.76f, 3.9f, 0.02f), V(side * 1.24f, 4.75f, 0.05f), V(side * 0.62f, 5.35f, side * 0.06f), V(side * -0.1f, 5.7f, side * 0.1f) }, new[] { 0.4f, 0.35f, 0.33f, 0.3f, 0.26f, 0.21f, 0.16f, 0.1f }, By(level, 9, 6, 4), BoneMid, BoneHigh, 0.1f);
        for (int k = 0; k < By(level, 7, 7, 0); k++)
        {
            float a = k * 0.9f, s = b.U(0.22f, 0.36f);
            foreach (float side in new[] { -1f, 1f }) b.Stone(V(side * 1.75f + Mathf.Sin(a) * 0.55f, 0.08f, Mathf.Cos(a) * 0.55f), V(s, s * 0.8f, s), By(level, 6, 4, 0), By(level, 3, 2, 0), BoneLow, BoneMid, 0.35f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Barnacle(int shape, Level level)
    {
        var b = new PlantBrush(45500 + shape * 181);
        int cones = shape == 2 ? 1 : By(level, 7, 5, 2);
        for (int k = 0; k < cones; k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : 0.24f + 0.13f * Mathf.Sqrt(k), s = (k == 0 ? 0.5f : b.U(0.17f, 0.32f)) * (shape == 2 ? 1.6f : 1f);
            var at = V(Mathf.Sin(a) * r * 1.6f, -0.05f, Mathf.Cos(a) * r * 1.6f);
            var stand = Leaning(Mathf.Sin(a) * 0.25f * Mathf.Min(k, 1), Mathf.Cos(a) * 0.25f * Mathf.Min(k, 1));
            b.Turned(at, stand, O(s, 0f, s * 0.82f, s * 0.55f, s * 0.56f, s * 1.15f, s * 0.42f, s * 1.18f, s * 0.36f, s * 0.95f), new[] { ShellLow, ShellPale, ShellPale, SaltCrest, ShellViolet }, By(level, 12, 8, 5), 0.1f, 0, 0.2f, 0.07f);
            if (level == Level.Far) continue;
            foreach (float side in new[] { -1f, 1f }) b.Slab(at + stand * V(side * s * 0.17f, s * 0.9f, 0f), s * 0.2f, s * 0.36f, s * 0.12f, 0f, V(side * 0.5f, 1f, 0f), 5, LidGrey, ShellViolet, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape GiantHair(int shape, Level level)
    {
        var b = new PlantBrush(45900 + shape * 191);
        int hairs = By(level, 20, 10, 5);
        for (int k = 0; k < hairs; k++)
        {
            float a = k * 2.39996f, r = 0.4f * Mathf.Sqrt((k + 0.5f) / hairs);
            b.Blade(V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r), V(Mathf.Sin(a) * 0.3f, b.U(1f, 1.7f), 0.65f), b.U(0.9f, 1.8f) * (shape == 0 ? 1f : 0.62f), By(level, 6, 11, 21) * 0.01f, 0.95f, HairDeep, k % 3 == 0 ? HairTip : HairMid, By(level, 4, 3, 2));
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape HideWeed(int shape, Level level)
    {
        var b = new PlantBrush(46300 + shape * 193);
        int hairs = By(level, 14, 7, 4);
        for (int k = 0; k < hairs; k++)
        {
            float a = k * 2.39996f, r = 0.5f * Mathf.Sqrt((k + 0.5f) / hairs);
            b.Blade(V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), V(Mathf.Sin(a) * 0.4f, 0.7f, 0.9f), b.U(0.22f, 0.45f), By(level, 4, 8, 17) * 0.01f, 0.7f, HairDeep, k % 4 == 0 ? HairTip : ThicketLit, By(level, 2, 1, 1));
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape HideScale(int shape, Level level)
    {
        var b = new PlantBrush(46700 + shape * 197) { Gloss = 0.12f };
        int scales = shape == 0 ? 1 : By(level, 4, 3, 2);
        for (int k = 0; k < scales; k++)
        {
            float s = shape == 0 ? 1.25f : 0.85f, x = shape == 0 ? 0f : (k % 2 - 0.5f) * 1.2f, z = shape == 0 ? 0f : k * 0.6f - 0.9f, lift = shape == 0 ? 0.55f : 0.32f;
            b.Slab(V(x, 0.18f * s, z), s, s * 0.86f, 0.09f, 0f, V(0f, 1f, -lift), By(level, 10, 7, 5), HideRim, Color.Lerp(HidePale, HideDark, k * 0.25f), 0.07f);
            if (level == Level.Whole) for (int i = 1; i < 4; i++) b.Slab(V(x, 0.19f * s + 0.02f * i, z - 0.02f * i), s * (0.92f - 0.2f * i), s * (0.8f - 0.18f * i), 0.09f, 0f, V(0f, 1f, -lift), 9, HideFold, i % 2 == 0 ? HidePale : HideFold, 0.05f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape BreathingHole(int shape, Level level)
    {
        var b = new PlantBrush(47100 + shape * 199);
        for (int k = By(level, 2, 1, 0); k >= 0; k--)
        {
            float s = 1f + 0.42f * k;
            b.Turned(V(0f, -0.06f, 0f), Quaternion.identity, O(1.12f * s, 0f, 1f * s, 0.52f - 0.17f * k, 0.86f * s, 0.62f - 0.19f * k, 0.72f * s, 0.46f - 0.14f * k), new[] { HideDark, HidePale, HideWarm, HideFold }, By(level, 16, 10, 6), 0.1f, 0, 0.14f, 0.045f);
        }
        b.Turned(V(0f, -0.05f, 0f), Quaternion.identity, O(0.74f, 0.47f, 0.56f, 0.34f, 0.42f, 0.2f, 0f, 0.18f), new[] { HideWarm, HideWarm * 0.5f, PoreDark, PoreDark }, By(level, 12, 8, 6), 0.1f);
        return b.Done(0f);
    }

    static ForestShapes.Shape BackThicket(int shape, Level level)
    {
        var b = new PlantBrush(47500 + shape * 211);
        for (int k = 0; k < By(level, 7, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, high = b.U(0.9f, 1.9f);
            var end = V(Mathf.Sin(a) * high * 0.42f, high, Mathf.Cos(a) * high * 0.42f + 0.35f);
            b.Tube(new[] { V(Mathf.Sin(a) * 0.12f, -0.05f, Mathf.Cos(a) * 0.12f), end * 0.5f + V(0f, 0.1f, -0.1f), end }, new[] { 0.05f, 0.035f, 0.012f }, 3, ThicketWood, ThicketWood, 0.1f);
            b.Lump(end, V(0.36f, 0.25f, 0.46f), By(level, 6, 5, 4), By(level, 3, 2, 2), ThicketDeep * 0.8f, ThicketDeep, 0.35f, 0.15f, 0.3f);
            if (level != Level.Far) b.Leaves(end, V(0.46f, 0.32f, 0.58f), By(level, 26, 8, 0), By(level, 15, 28, 0) * 0.01f, By(level, 7, 15, 0) * 0.01f, ThicketDeep, ThicketLit, 0.25f);
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape ShutEye(int shape, Level level)
    {
        var b = new PlantBrush(47900) { Gloss = 0.08f };
        b.Lump(V(0f, 0.05f, -0.4f), V(3.3f, 1.55f, 2.1f), By(level, 20, 14, 9), By(level, 8, 6, 4), HideDark, HidePale, 0.05f, 0f, 0.2f);
        b.Lump(V(0f, 0.18f, 0.35f), V(2.55f, 1.05f, 1.75f), By(level, 20, 14, 9), By(level, 8, 6, 4), HideFold, HideWarm, 0.03f, 0f, 0.1f);
        b.Lump(V(0f, -0.1f, 0.85f), V(2.95f, 0.42f, 1.75f), By(level, 18, 12, 8), By(level, 5, 4, 3), HideDark, HidePale, 0.05f, 0f, 0.2f);
        int parts = By(level, 14, 10, 7);
        Vector3 Line(float t) => V(Mathf.Lerp(-2.4f, 2.4f, t), 0.18f + 0.13f * Mathf.Sin(Mathf.PI * t), 0.9f + 1.42f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(2f * t - 1f, 2f))));
        var line = new Vector3[parts + 1];
        var thick = new float[parts + 1];
        for (int k = 0; k <= parts; k++)
        {
            line[k] = Line(k / (float)parts);
            thick[k] = 0.085f;
        }
        b.Rope(line, thick, By(level, 6, 4, 3), LidLash, LidLash, 0.1f);
        for (int k = 0; k < By(level, 21, 15, 9); k++)
        {
            float t = (k + 0.5f) / By(level, 21, 15, 9);
            var at = Line(t);
            b.Bent(at, V((t - 0.5f) * 1.7f, 0.18f, 1f), b.U(0.8f, 1.15f), 0.085f, 0.016f, -0.6f, By(level, 4, 3, 3), By(level, 4, 2, 2), LidLash, HideFold);
        }
        for (int i = 0; i < By(level, 4, 2, 0); i++)
        {
            var fold = new Vector3[9];
            var wide = new float[9];
            for (int k = 0; k < 9; k++)
            {
                float t = k / 8f, x = Mathf.Lerp(-2.3f, 2.3f, t), c = Mathf.Sqrt(Mathf.Max(0f, 1f - x * x / 6.6f));
                float up = 0.55f + 0.28f * i;
                fold[k] = V(x, 0.18f + 1.06f * c * Mathf.Sin(up), 0.35f + 1.77f * c * Mathf.Cos(up));
                wide[k] = 0.05f;
            }
            b.Tube(fold, wide, 4, HideFold, HideFold, 0.1f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape BrainCoral(int shape, Level level)
    {
        var b = new PlantBrush(48300 + shape * 223);
        int count = shape == 0 ? 1 : By(level, 3, 3, 2), round = By(level, 22, 12, 7);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.3f, s = k == 0 ? 0.95f : 0.5f, r = k == 0 ? 0f : 1.05f;
            Color light = k % 2 == shape ? BrainGold : BrainGreen;
            var o = new Vector2[8];
            var c = new Color[8];
            for (int i = 0; i < 8; i++)
            {
                float t = i / 7f * 1.75f - 0.18f, dent = i % 2 == 0 ? 1f : 0.93f;
                o[i] = new Vector2(Mathf.Max(0f, Mathf.Cos(t)) * s * dent, (0.2f + Mathf.Sin(t) * 0.8f) * s * dent);
                c[i] = i % 2 == 0 ? light : BrainGroove;
            }
            o[7].x = 0f;
            b.Turned(V(Mathf.Sin(a) * r, -0.12f, Mathf.Cos(a) * r), Leaning(0.1f, 0.06f), o, c, round, 0.09f, 0, 0.16f);
        }
        return b.Done(0f);
    }

    static void Antler(PlantBrush b, Vector3 from, Vector3 way, float length, float radius, int left, Level level)
    {
        var end = from + way * length;
        b.Tube(new[] { from, end }, new[] { radius, radius * (left == 0 ? 0.55f : 0.82f) }, By(level, 5, 3, 3), left > 1 ? ReefShade : ReefWhite, left == 0 ? ReefPink : ReefWhite, 0.15f);
        if (left == 0) return;
        int into = left > 1 ? 3 : 2;
        for (int k = 0; k < into; k++)
        {
            float a = b.U() * 1.2f + k * 6.28f / into;
            Antler(b, Vector3.Lerp(from, end, k == 0 ? 1f : b.U(0.6f, 0.95f)), (way * 0.7f + V(Mathf.Sin(a) * 0.75f, 0.35f, Mathf.Cos(a) * 0.75f)).normalized, length * b.U(0.65f, 0.9f), radius * 0.72f, left - 1, level);
        }
    }

    static ForestShapes.Shape Staghorn(int shape, Level level)
    {
        var b = new PlantBrush(48700 + shape * 227);
        for (int k = 0; k < By(level, 3, 3, 2); k++)
        {
            float a = k * 2.1f + shape;
            Antler(b, V(Mathf.Sin(a) * 0.2f, -0.1f, Mathf.Cos(a) * 0.2f), V(Mathf.Sin(a) * 0.6f, 1f, Mathf.Cos(a) * 0.6f).normalized, shape == 0 ? 0.75f : 0.52f, 0.1f, By(level, 3, 2, 1), level);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape TableCoral(int shape, Level level)
    {
        var b = new PlantBrush(49100 + shape * 229);
        int tiers = shape == 0 ? 1 : 2;
        for (int k = 0; k < tiers; k++)
        {
            float high = shape == 0 ? 2.3f : 1.1f + 1f * k, r = shape == 0 ? 2.1f : 1.6f - 0.45f * k;
            var at = V(0.35f * k, 0f, 0.2f * k);
            b.Turned(at, Leaning(0.07f, 0.05f - 0.1f * k), O(0.42f, -0.15f, 0.24f, high * 0.4f, 0.32f, high * 0.72f, r * 0.55f, high * 0.9f, r, high, r * 0.97f, high + 0.08f, r * 0.5f, high + 0.03f, 0f, high - 0.03f), new[] { ReefShade, ReefShade, ReefShade, ReefPink * 0.8f, ReefPink, ReefWhite, ReefWhite, ReefShade }, By(level, 20, 12, 8), 0.12f, 0, 0.1f, By(level, 5, 4, 0) * 0.01f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape SeaFan(int shape, Level level)
    {
        var b = new PlantBrush(49500 + shape * 233);
        Color deep = shape == 0 ? FanViolet : shape == 1 ? FanOchre : FanRed, lit = shape == 0 ? FanVioletLit : shape == 1 ? FanOchreLit : FanRedLit;
        int ribs = By(level, 11, 8, 6);
        var foot = V(0f, 0.12f, 0f);
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0f, 0.3f, 0f) }, new[] { 0.09f, 0.05f }, By(level, 5, 4, 3), deep, deep, 0.2f);
        Vector3 before = foot, beforeMid = foot;
        for (int k = 0; k < ribs; k++)
        {
            float a = Mathf.Lerp(-1.3f, 1.3f, k / (ribs - 1f)), long2 = 1.75f * (1f - 0.22f * Mathf.Abs(a)) * b.U(0.88f, 1.1f);
            var end = foot + V(Mathf.Sin(a) * long2, Mathf.Cos(a) * long2, b.U(-0.06f, 0.06f));
            var mid = foot + V(Mathf.Sin(a * 0.9f) * long2 * 0.55f, Mathf.Cos(a * 0.9f) * long2 * 0.55f, 0f);
            b.Stem(foot, mid, 0.028f, deep);
            b.Stem(mid, end, 0.02f, lit);
            if (k > 0)
            {
                var n = V(0f, 0.35f, 1f).normalized;
                int i = b.Corner(foot, n, deep * 0.8f), j = b.Corner(beforeMid, n, deep), l = b.Corner(mid, n, deep);
                b.Tri(i, j, l);
                var pocket = Vector3.Lerp(before, end, 0.5f) * 0.985f + foot * 0.015f;
                b.Tri(b.Corner(beforeMid, n, deep), b.Corner(before, n, lit), b.Corner(pocket, n, lit));
                b.Tri(b.Corner(beforeMid, n, deep), b.Corner(pocket, n, lit), b.Corner(mid, n, deep));
                b.Tri(b.Corner(mid, n, deep), b.Corner(pocket, n, lit), b.Corner(end, n, lit));
            }
            for (int i = 0; i < By(level, 4, 0, 0); i++)
            {
                var on = Vector3.Lerp(mid, end, 0.2f + 0.22f * i);
                b.Stem(on, on + V(Mathf.Sin(a + (i % 2 == 0 ? 0.8f : -0.8f)) * 0.22f, Mathf.Cos(a + (i % 2 == 0 ? 0.8f : -0.8f)) * 0.22f, 0.03f), 0.012f, lit);
            }
            before = end;
            beforeMid = mid;
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape RainClam(int shape, Level level)
    {
        var b = new PlantBrush(49900 + shape * 239);
        int ribs = By(level, 14, 10, 7);
        foreach (float side in new[] { -1f, 1f })
        {
            var hinge = V(0f, 0.12f, -0.75f);
            Vector3 lastLip = hinge, lastBelly = hinge;
            for (int k = 0; k <= ribs; k++)
            {
                float t = k / (float)ribs, a = Mathf.Lerp(-1.35f, 1.35f, t), wave = level == Level.Far ? 1f : 1f + 0.09f * (k % 2 == 0 ? 1f : -1f), open = side > 0f ? 0.95f : 0.12f;
                float x = Mathf.Sin(a) * 1.6f * wave, reach = (Mathf.Cos(a) * 0.65f + 0.9f) * 1.05f * wave;
                var lip = side > 0f ? hinge + V(x, reach * Mathf.Sin(open) * 1.15f, reach * Mathf.Cos(open) - 0.5f) : hinge + V(x, 0.42f, reach + 0.1f);
                var belly = Vector3.Lerp(hinge, lip, 0.55f) + (side > 0f ? V(0f, 0.05f, -0.42f) : V(0f, -0.42f, 0f));
                if (k > 0)
                {
                    var n = side > 0f ? V(0f, 0.5f, 0.9f).normalized : Vector3.up;
                    var o = -n;
                    int p = b.Corner(hinge, n, ClamIn), q = b.Corner(lastBelly, n, ClamIn), r = b.Corner(belly, n, ClamIn), s = b.Corner(lastLip, n, ClamIn), u = b.Corner(lip, n, SaltCrest);
                    b.Tri(p, q, r);
                    b.Tri(q, s, u);
                    b.Tri(q, u, r);
                    var out2 = side > 0f ? V(0f, 0.02f, -0.1f) : V(0f, -0.1f, 0.06f);
                    b.Tri(b.Corner(lastBelly + out2, o, ClamOut * 0.7f), b.Corner(lastLip + out2, o, ClamOut), b.Corner(lip + out2, o, ClamOut));
                    b.Tri(b.Corner(lastBelly + out2, o, ClamOut * 0.7f), b.Corner(lip + out2, o, ClamOut), b.Corner(belly + out2, o, ClamOut * 0.7f));
                    if (level != Level.Far) b.Tube(new[] { Vector3.Lerp(lastBelly, lastLip, 0.88f) + n * 0.05f, Vector3.Lerp(belly, lip, 0.88f) + n * 0.05f }, new[] { 0.07f, 0.07f }, 4, k % 2 == 0 ? ClamLipA : ClamLipB, ClamLipA, 0.1f);
                }
                lastLip = lip;
                lastBelly = belly;
            }
        }
        b.Gloss = 1f;
        b.Fan(V(0f, 0.3f, 0.12f), Vector3.up, 0.95f, By(level, 14, 10, 6), ClamWater * 0.8f, ClamWater, 0f, 0f);
        return b.Done(0f);
    }
}
