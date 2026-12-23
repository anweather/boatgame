using UnityEngine;
using static StrangePalette;

// The shapes of what lies on the beaches, holds on the steep banks and is left for a crew that stays (#202). Beaches: a strewing for each island's own kind (shells, pebbles, sea glass, clinker, coral, bone, salt plates, crystal, ironstone, barnacles, nuts, ice, scraps of cap), the one big thing a storm left, and dune grass in the circles its own tips have drawn in the sand. Steep banks: a ledge with turf on it, roots hanging out of a broken edge, moss, a streak of water, icicles. For the night: a ring of hearth stones, a low curved wall against the weather, and something to sit on.
public static partial class IslandPlantShapes
{
    static readonly (Color low, Color high, Color other)[] strewn =
    {
        (StrandShell, SaltCrest, StrandPink), (StrandPink, StrandShell, StrandGold), (StrandGrey, StrandGreyPale, StrandShell), (StrandDark, StrandDarkPale, StrandGreyPale),
        (PebbleGreen, PebbleWhite, PebbleBlue), (ClinkerLow, ClinkerHigh, PumiceHigh), (ReefWhite, SaltCrest, ReefPink), (BoneMid, BoneHigh, BoneLow),
        (SaltShade, SaltCrest, SaltPink), (GemMidHigh, GemPaleHigh, EggOut), (BandBlack, BandPale, StrandGreyPale), (ShellPale, SaltCrest, ShellViolet),
        (NutBrown, NutPale, LeafScrap), (CapRust, CapRustPale, CapStalk), (IceMid, IcePale, StrandGreyPale), (CulmPale, LitterStraw, NutBrown),
    };

    static void Shell(PlantBrush b, Vector3 at, float turned, float s, Color low, Color high, Level level)
    {
        int ribs = By(level, 5, 3, 2);
        var way = PlantBrush.Way(turned, 0.1f);
        int foot = b.Corner(at + Vector3.up * 0.012f, Vector3.up, low), before = -1;
        for (int k = 0; k <= ribs; k++)
        {
            float a = turned + Mathf.Lerp(-0.95f, 0.95f, k / (float)ribs);
            int on = b.Corner(at + PlantBrush.Way(a, 0f) * s + Vector3.up * (0.012f + 0.3f * s * (k % 2 == 0 ? 1f : 0.7f)), (Vector3.up - way * 0.3f).normalized, k % 2 == 0 ? high : Color.Lerp(low, high, 0.5f));
            if (before >= 0) b.Tri(foot, before, on);
            before = on;
        }
    }

    static ForestShapes.Shape Strewn(int from, int shape, Level level)
    {
        var b = new PlantBrush(58100 + (from + shape) * 337);
        int which = from + shape;
        var (low, high, other) = strewn[which];
        bool shells = which is 0 or 1, bits = which is 6 or 7 or 15, plates = which is 8 or 13, sharp = which is 9 or 14, glass = which == 4;
        int count = By(level, 26, 13, 5);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f, r = 1.25f * Mathf.Sqrt((k + 0.4f) / count) * b.U(0.7f, 1.15f), s = b.U(0.03f, 0.08f) * (plates ? 0.72f : 1f) * By(level, 10, 13, 20) * 0.1f * (k % 9 == 0 ? 1.7f : 1f);
            var at = V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
            var c = k % 4 == 3 ? other : Color.Lerp(low, high, b.U());
            b.Gloss = glass || sharp ? 0.8f : 0f;
            if (shells && k % 3 != 2) Shell(b, at, b.U() * 6.28f, s * 1.2f, low, c, level);
            else if (bits && k % 3 != 2)
            {
                var way = PlantBrush.Way(b.U() * 6.28f, 0.08f);
                b.Tube(new[] { at + Vector3.up * s * 0.3f, at + way * s * 3.4f + Vector3.up * s * 0.4f }, new[] { s * 0.42f, s * 0.28f }, By(level, 4, 3, 3), c, high, 0.3f);
                if (which == 6 && level == Level.Whole) b.Stem(at + way * s * 1.6f, at + way * s * 2.4f + V(way.z, 0.4f, -way.x) * s * 1.6f, s * 0.24f, high);
            }
            else if (plates) b.Slab(at, s * 1.9f, s * 1.5f, s * 0.4f, a, V(b.U(-0.4f, 0.4f), 1f, b.U(-0.4f, 0.4f)), By(level, 5, 4, 3), low, c, 0.5f);
            else if (sharp) b.Crystal(at + Vector3.up * s * 0.4f, V(b.U(-1f, 1f), b.U(0.1f, 0.7f), b.U(-1f, 1f)), s * 2.6f, s * 0.62f, By(level, 4, 3, 3), c * 0.8f, c, 0.4f);
            else if (which == 11 || which == 12 && k % 2 == 0) b.Lump(at + Vector3.up * s * 0.6f, V(s, s * 0.9f, s * 1.2f), By(level, 6, 4, 4), By(level, 3, 2, 2), c * 0.8f, c, 0.15f);
            else b.Stone(at + Vector3.up * s * 0.25f, V(s * b.U(0.9f, 1.5f), s * b.U(0.45f, 0.8f), s), By(level, 6, 4, 3), By(level, 3, 2, 2), c * 0.75f, c, which == 5 || which == 10 ? 0.7f : 0.2f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape StormLeft(int shape, Level level)
    {
        var b = new PlantBrush(58900 + shape * 347);
        switch (shape)
        {
            case 0:
                b.Tube(new[] { V(-0.2f, 0.32f, -2.4f), V(0.05f, 0.24f, -0.5f), V(0f, 0.2f, 1.2f), V(0.25f, 0.14f, 2.6f) }, new[] { 0.32f, 0.27f, 0.22f, 0.12f }, By(level, 9, 6, 4), StrandWood, StrandWoodPale, 0.2f);
                for (int k = 0; k < By(level, 9, 6, 3); k++)
                {
                    float a = k * 0.7f;
                    b.Bent(V(-0.2f, 0.34f, -2.3f), V(Mathf.Sin(a), Mathf.Cos(a) * 0.95f + 0.1f, -0.45f), b.U(0.6f, 1.15f), 0.1f, 0.02f, 0.3f, By(level, 4, 3, 3), By(level, 3, 2, 1), StrandWood, StrandWoodPale, 0.3f);
                }
                break;
            case 1:
                b.Tube(new[] { V(-1.5f, 0.1f, -0.3f), V(-0.3f, 0.2f, 0.1f), V(0.9f, 0.5f, 0f), V(1.6f, 1f, 0.3f) }, new[] { 0.16f, 0.14f, 0.1f, 0.03f }, By(level, 7, 5, 3), StrandWood, StrandWoodPale, 0.25f);
                for (int k = 0; k < By(level, 6, 5, 2); k++) b.Bent(V(-0.5f + 0.35f * k, 0.22f + 0.07f * k, 0.05f), V(0.5f, 0.6f, k % 2 == 0 ? 1f : -1f), b.U(0.7f, 1.4f), 0.075f, 0.012f, -0.3f, By(level, 4, 3, 3), By(level, 3, 2, 1), StrandWood, StrandWoodPale, 0.3f);
                break;
            case 2:
                Drum(b, V(0.4f, 0.32f, 0.5f), Leaning(2.2f, 0.4f), 0.36f, 0.42f, level);
                b.Rope(new[] { V(-1.7f, -0.12f, -0.3f), V(-0.9f, 0.5f, -0.2f), V(0.3f, 0.68f, 0f), V(1.3f, 0.35f, 0.1f), V(1.9f, -0.15f, 0.2f) }, new[] { 0.13f, 0.14f, 0.13f, 0.1f, 0.05f }, By(level, 7, 5, 3), BoneMid, BoneHigh, 0.1f);
                break;
            case 3:
                b.Stone(V(0f, 0.25f, 0f), V(0.85f, 0.55f, 0.7f), By(level, 9, 7, 5), By(level, 5, 4, 2), ReefShade, ReefWhite, 0.4f);
                for (int k = 0; k < By(level, 7, 4, 2); k++) Antler(b, V(Mathf.Sin(k * 2.4f) * 0.5f, 0.45f, Mathf.Cos(k * 2.4f) * 0.4f), V(Mathf.Sin(k * 2.4f) * 0.7f, 1f, Mathf.Cos(k * 2.4f) * 0.7f).normalized, 0.32f, 0.07f, By(level, 1, 1, 0), level);
                break;
            case 4:
                b.Gloss = 0.7f;
                b.Stone(V(0f, 0.5f, 0f), V(1.25f, 0.95f, 0.95f), By(level, 9, 7, 5), By(level, 5, 4, 3), IceDeep, IcePale, 0.5f);
                b.Stone(V(1.35f, 0.18f, 0.75f), V(0.55f, 0.38f, 0.45f), By(level, 7, 5, 4), By(level, 4, 3, 2), IceMid, IcePale, 0.5f);
                break;
            case 5:
                for (int k = 0; k < By(level, 6, 5, 3); k++) b.Tube(new[] { V(-2f + b.U(-0.3f, 0.3f), 0.08f + 0.05f * (k % 3), -0.4f + 0.16f * k), V(2f + b.U(-0.4f, 0.3f), 0.1f + 0.07f * (k % 2), -0.45f + 0.2f * k + b.U(-0.3f, 0.3f)) }, new[] { 0.08f, 0.065f }, By(level, 6, 4, 3), CulmGrey, k % 2 == 0 ? CulmPale : CulmLit, 0f);
                break;
            case 6:
                for (int k = 0; k < By(level, 5, 4, 2); k++) b.Slab(V(b.U(-0.8f, 0.8f), 0.08f * k, b.U(-0.8f, 0.8f)), b.U(0.6f, 1.15f), b.U(0.5f, 0.9f), 0.13f, k, V(b.U(-0.9f, 0.9f), 1f, b.U(-0.5f, 0.5f)), By(level, 7, 6, 4), SaltPink, SaltCrest, 0.35f);
                break;
            default:
                b.Stone(V(0f, 0.3f, 0f), V(0.95f, 0.62f, 0.8f), By(level, 9, 7, 5), By(level, 5, 4, 2), StrandDark, StrandDarkPale, 0.35f);
                b.Stone(V(0.95f, 0.12f, 0.6f), V(0.42f, 0.3f, 0.36f), By(level, 7, 5, 4), 3, StrandDark, StrandDarkPale, 0.35f);
                break;
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape DuneGrass(int shape, Level level)
    {
        var b = new PlantBrush(59700 + shape * 349);
        var groove = Scratched(shape);
        int blades = By(level, 22, 11, 5);
        for (int k = 0; k < blades; k++)
        {
            float a = k * 2.39996f, r = 0.11f * Mathf.Sqrt(k / (float)blades), out2 = b.U(0.7f, 1.4f);
            b.Blade(V(Mathf.Sin(a) * r, -0.02f, Mathf.Cos(a) * r), PlantBrush.Way(a, out2) + V(0f, 0f, 0.35f), b.U(0.55f, 0.95f), By(level, 17, 32, 65) * 0.001f, 1.5f, IslandPlantPalette.MarramLow, k % 4 == 0 ? IslandPlantPalette.MarramDead : IslandPlantPalette.MarramTip, By(level, 4, 2, 2));
        }
        if (level == Level.Far) return b.Done(0.45f);
        for (int k = 0; k < By(level, 5, 3, 0); k++)
        {
            float r = 0.44f + 0.115f * k, middle = b.U(-0.5f, 0.5f), reach = b.U(1.5f, 2.9f);
            b.Scratch(r, 0.035f, middle - reach, middle + reach, By(level, 14, 7, 0), 0.014f, groove, Color.Lerp(groove, IslandPlantPalette.MarramDead, 0.25f));
        }
        return b.Done(0.45f);
    }

    static ForestShapes.Shape BankLedge(int shape, Level level)
    {
        var b = new PlantBrush(60300 + shape * 353);
        bool green = shape < 2;
        Color low = green ? BankStone : BankDry, high = green ? BankStoneHigh : BankDryHigh;
        for (int k = 0; k < By(level, 3, 2, 1); k++)
        {
            float x = (k % 2 == 0 ? -1f : 1f) * 0.62f * k, s = b.U(0.6f, 0.86f) * (shape % 2 == 0 ? 1.12f : 0.85f);
            var at = V(x, -0.2f, -0.06f - 0.16f * k);
            var level2 = V(0f, 0.62f, 0.78f * -1f).normalized;
            b.Slab(at, s, s * 0.6f, 0.5f, k, level2, By(level, 7, 6, 4), low, Color.Lerp(low, high, 0.6f), 0.4f);
            b.Slab(at + level2 * 0.42f + V(0.1f, 0f, -0.08f), s * 0.8f, s * 0.5f, 0.3f, k + 1f, level2, By(level, 7, 6, 4), Color.Lerp(low, high, 0.5f), high, 0.4f);
            if (!green) continue;
            b.Slab(at + level2 * 0.68f, s * 0.8f, s * 0.5f, 0.1f, k + 0.4f, level2, By(level, 8, 6, 4), BankMossDeep, BankTurf, 0.3f);
            for (int i = 0; i < By(level, 11, 5, 0); i++)
            {
                float a = i * 2.39996f;
                b.Blade(at + level2 * 0.76f + V(Mathf.Sin(a) * s * 0.6f, 0f, Mathf.Cos(a) * s * 0.3f), level2 + V(Mathf.Sin(a) * 0.7f, 0f, 0.5f), b.U(0.25f, 0.5f), By(level, 3, 7, 0) * 0.01f, 1.4f, BankTurf, i % 3 == 0 ? BankFern : BankTurfLit, 2);
            }
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape HangingRoots(int shape, Level level)
    {
        var b = new PlantBrush(60900 + shape * 359);
        int roots = By(level, 16, 9, 5);
        for (int k = 0; k < roots; k++)
        {
            float x = Mathf.Lerp(-1.35f, 1.35f, (k + 0.5f) / roots) + b.U(-0.1f, 0.1f), long2 = b.U(0.6f, 2.4f), wide = b.U(0.014f, 0.04f) * By(level, 10, 14, 22) * 0.1f, lift = b.U(0.06f, 0.16f);
            b.Tube(new[] { V(x * 0.8f, 0.05f, -0.4f), V(x, lift + 0.1f, 0.15f), V(x + b.U(-0.2f, 0.2f), lift, long2 * 0.6f), V(x + b.U(-0.4f, 0.4f), 0.02f, long2) }, new[] { wide, wide, wide * 0.7f, wide * 0.2f }, 3, RootDark, RootPale, 0.2f);
        }
        for (int k = 0; k < By(level, 5, 4, 2); k++) b.Lump(V(-1.2f + 0.6f * k * (level == Level.Far ? 2f : 1f), 0.06f, -0.45f), V(0.5f, 0.2f, 0.36f), By(level, 7, 5, 4), By(level, 3, 2, 2), shape == 1 ? BankDry : BankMossDeep, shape == 1 ? BankDryHigh : BankTurf, 0.35f, 0f, 0.4f);
        for (int k = 0; k < (shape == 1 ? 0 : By(level, 18, 7, 0)); k++) b.Blade(V(b.U(-1.4f, 1.4f), 0.16f, -0.3f), V(b.U(-0.3f, 0.3f), 0.8f, 0.8f), b.U(0.3f, 0.6f), By(level, 25, 60, 0) * 0.001f, 1.3f, BankTurf, BankTurfLit, 2);
        return b.Done(0.03f);
    }

    static ForestShapes.Shape BankMoss(int shape, Level level)
    {
        var b = new PlantBrush(61500 + shape * 367);
        for (int k = 0; k < By(level, 17, 8, 3); k++)
        {
            float t = (k + 0.5f) / By(level, 17, 8, 3), z = Mathf.Lerp(-1.1f, 1.9f, t), s = Mathf.Lerp(0.5f, 0.2f, t) * b.U(0.6f, 1.25f) * By(level, 10, 12, 17) * 0.1f;
            b.Lump(V(b.U(-0.8f, 0.8f) * (1.2f - t * 0.6f), 0f, z), V(s, s * 0.17f, s * b.U(1f, 1.6f)), By(level, 7, 5, 5), By(level, 3, 2, 2), BankMossDeep, k % 3 == 0 ? BankMossLit : BankTurf, 0.3f, 0f, 0.5f);
        }
        for (int k = 0; k < By(level, 7, 3, 0); k++)
        {
            var foot = V(b.U(-0.9f, 0.9f), 0.05f, b.U(-0.9f, 1.2f));
            for (int i = 0; i < By(level, 5, 3, 0); i++) b.Blade(foot, V(Mathf.Sin(i * 1.3f) * 0.9f, 0.75f, Mathf.Cos(i * 1.3f) * 0.6f + 0.6f), b.U(0.25f, 0.45f), By(level, 6, 11, 0) * 0.01f, 1.2f, BankMossDeep, BankFern, 2);
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape WetStreak(int shape, Level level)
    {
        var b = new PlantBrush(62100 + shape * 373);
        int parts = By(level, 9, 5, 3);
        for (int layer = 0; layer < 2; layer++)
        {
            b.Gloss = layer == 0 ? 0.25f : 1f;
            int first = b.shape.verts.Count;
            for (int k = 0; k <= parts; k++)
            {
                float t = k / (float)parts, bend = 0.22f * Mathf.Sin(t * 5f + shape * 2f), w = (layer == 0 ? 0.55f : 0.13f) * (0.45f + 0.75f * t) * b.U(0.8f, 1.2f);
                float high = 0.03f + 0.02f * layer + 0.05f * Mathf.Sin(Mathf.PI * t);
                var c = layer == 0 ? BankWet : Color.Lerp(BankWater, SaltCrest, k % 2);
                foreach (float side in new[] { -1f, 0f, 1f }) b.Corner(V(bend + side * w, high + (side == 0f ? 0.03f : -0.02f), Mathf.Lerp(-2.4f, 2.6f, t)), V(side * 0.3f, 1f, 0f).normalized, c, 1f, 0f);
            }
            for (int k = 0; k < parts; k++)
                for (int i = 0; i < 2; i++)
                {
                    int a = first + k * 3 + i;
                    b.Tri(a, a + 3, a + 4);
                    b.Tri(a, a + 4, a + 1);
                }
        }
        b.Gloss = 0f;
        for (int k = 0; k < By(level, 13, 6, 2); k++)
        {
            float t = (k + 0.5f) / By(level, 13, 6, 2), side = k % 2 == 0 ? -1f : 1f, s = b.U(0.2f, 0.4f);
            b.Lump(V(0.22f * Mathf.Sin(t * 5f + shape * 2f) + side * (0.45f + 0.3f * t), 0.02f, Mathf.Lerp(-2.2f, 2.4f, t)), V(s, s * 0.18f, s * 1.3f), By(level, 7, 5, 4), By(level, 3, 2, 2), BankMossDeep, BankMossLit, 0.3f, 0f, 0.5f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Icicles(int shape, Level level)
    {
        var b = new PlantBrush(62700 + shape * 379) { Gloss = 0.8f };
        int count = By(level, 17, 9, 5);
        for (int k = 0; k < count; k++)
        {
            float x = Mathf.Lerp(-1.4f, 1.4f, (k + 0.5f) / count);
            b.Crystal(V(x, 0.22f, -0.2f), V(b.U(-0.05f, 0.05f), 0.02f, 1f), b.U(0.5f, 1.9f), b.U(0.05f, 0.11f) * By(level, 10, 13, 20) * 0.1f, By(level, 5, 4, 3), IceMid, IcePale, 0.85f);
        }
        b.Gloss = 0f;
        for (int k = 0; k < By(level, 5, 4, 2); k++) b.Lump(V(-1.2f + 0.6f * k * (level == Level.Far ? 2f : 1f), 0.1f, -0.4f), V(0.52f, 0.24f, 0.42f), By(level, 7, 5, 4), By(level, 3, 2, 2), SnowShade, SnowWhite, 0.2f, 0f, 0.8f);
        return b.Done(0f);
    }

    static ForestShapes.Shape Hearth(int shape, Level level)
    {
        var b = new PlantBrush(63300);
        int stones = By(level, 10, 8, 5);
        for (int k = 0; k < stones; k++)
        {
            float a = k * 2f * Mathf.PI / stones, s = b.U(0.12f, 0.19f);
            b.Stone(V(Mathf.Sin(a) * 0.55f, 0.06f, Mathf.Cos(a) * 0.55f), V(s * 1.2f, s, s), By(level, 7, 5, 4), By(level, 4, 3, 2), HearthStone, HearthStoneHigh, 0.3f);
        }
        b.Fan(V(0f, 0.035f, 0f), Vector3.up, 0.48f, By(level, 11, 8, 5), HearthChar, HearthAsh, 0f, 0f);
        for (int k = 0; k < By(level, 4, 3, 0); k++) b.Tube(new[] { V(Mathf.Sin(k * 1.7f) * 0.4f, 0.05f, Mathf.Cos(k * 1.7f) * 0.4f), V(Mathf.Sin(k * 1.7f) * -0.12f, 0.17f, Mathf.Cos(k * 1.7f) * -0.12f) }, new[] { 0.045f, 0.03f }, By(level, 5, 3, 0), StrandWood, HearthChar, 0.2f);
        return b.Done(0f);
    }

    static ForestShapes.Shape WindWall(int shape, Level level)
    {
        var b = new PlantBrush(63700);
        int courses = By(level, 6, 4, 2), along = By(level, 11, 8, 6);
        for (int j = 0; j < courses; j++)
            for (int k = 0; k < along; k++)
            {
                float a = Mathf.PI + Mathf.Lerp(-1.05f, 1.05f, (k + 0.5f * (j % 2) + 0.25f) / along), end = Mathf.Abs(a - Mathf.PI);
                if (end > 1.15f - 0.75f * j / courses) continue;
                float high = 0.95f / courses, wide = 2.35f * 2.1f / along * 0.62f;
                b.Slab(V(Mathf.Sin(a) * (2.35f + b.U(-0.04f, 0.04f)), high * j - 0.04f, Mathf.Cos(a) * 2.35f), wide * b.U(0.85f, 1.12f), 0.3f * b.U(0.8f, 1.15f), high * b.U(0.94f, 1.1f), a, V(b.U(-0.07f, 0.07f), 1f, b.U(-0.07f, 0.07f)), By(level, 6, 5, 4), Color.Lerp(HearthStone, HearthStoneHigh, b.U()), HearthStoneHigh, 0.2f);
            }
        return b.Done(0f);
    }

    static ForestShapes.Shape Seat(int shape, Level level)
    {
        var b = new PlantBrush(64100 + shape * 383);
        if (shape == 2)
        {
            Drum(b, V(-0.5f, -0.02f, 0f), Quaternion.identity, 0.34f, 0.46f, level);
            Drum(b, V(0.42f, -0.02f, 0.1f), Leaning(0.05f, 0f), 0.3f, 0.41f, level);
            return b.Done(0f);
        }
        if (shape == 1)
        {
            b.Slab(V(0f, 0.3f, 0f), 0.92f, 0.34f, 0.13f, 0f, V(0.03f, 1f, 0.02f), By(level, 9, 7, 5), HearthStone, HearthStoneHigh, 0.16f);
            foreach (float side in new[] { -1f, 1f }) b.Stone(V(side * 0.55f, 0.13f, 0f), V(0.2f, 0.22f, 0.24f), By(level, 7, 5, 4), By(level, 4, 3, 2), HearthStone, HearthStoneHigh, 0.25f);
            return b.Done(0f);
        }
        b.Tube(new[] { V(-1.05f, 0.27f, 0f), V(0f, 0.26f, 0.03f), V(1.05f, 0.29f, 0f) }, new[] { 0.21f, 0.2f, 0.185f }, By(level, 10, 7, 4), StrandWood, SeatTop, 0.08f);
        b.Fan(V(-1.05f, 0.27f, 0f), V(-1f, 0f, 0f), 0.2f, By(level, 10, 7, 4), SeatEnd, SeatEnd * 0.8f, 0f, 0f);
        b.Fan(V(1.05f, 0.29f, 0f), V(1f, 0f, 0f), 0.18f, By(level, 10, 7, 4), SeatEnd, SeatEnd * 0.8f, 0f, 0f);
        return b.Done(0f);
    }
}
