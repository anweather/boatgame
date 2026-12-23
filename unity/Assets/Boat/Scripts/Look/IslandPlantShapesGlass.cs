using UnityEngine;
using static StrangePalette;

// The shapes of the islands heat has worked (#202). Glass dunes: the lightning tree, the glass a strike leaves in sand standing up out of it as a branched tree; clear pipes in the hollows, fused slabs, black glass, and a night cactus with its flowers shut. Ash garden: one low flower in five colours, tall pink fireweed, a sulphur vent, a young tree with red brushes, warm pools one below another. Lodestone red: ironwood leaning to the magnet stone, banded stone, rust scrub, the great stone with every nail that ever came ashore on it; and the iron beard, black sand standing up in spikes that lean the same way.
public static partial class IslandPlantShapes
{
    static void Struck(PlantBrush b, Vector3 from, Vector3 way, float length, float radius, int left, Level level)
    {
        var bend = from + way * (length * 0.5f) + V(b.U(-0.16f, 0.16f), 0f, b.U(-0.16f, 0.16f)) * length;
        var end = from + way * length;
        float bare = left / 4f;
        b.Gloss = 1f - 0.7f * bare;
        b.Tube(new[] { from, bend, end }, new[] { radius, radius * 0.8f, radius * (left == 0 ? 0.25f : 0.62f) }, By(level, left > 1 ? 6 : 4, 3, 3), Color.Lerp(GlassGreen, CrustSand, bare), Color.Lerp(GlassPale, CrustPale, bare * 0.8f), 0.45f);
        if (left == 0) return;
        int into = left == 4 ? 3 : 2;
        for (int k = 0; k < into; k++)
        {
            float a = b.U() * 6.28f + k * 2.2f;
            var on = (way + V(Mathf.Sin(a), 0.15f, Mathf.Cos(a)) * b.U(0.55f, 0.95f)).normalized;
            Struck(b, end, on, length * b.U(0.62f, 0.86f), radius * 0.6f, left - 1, level);
        }
    }

    static ForestShapes.Shape LightningTree(int shape, Level level)
    {
        var b = new PlantBrush(37100 + shape * 89);
        Struck(b, V(0f, -0.2f, 0f), V(0.06f * shape, 1f, 0.04f).normalized, shape == 1 ? 1.4f : 1.9f, shape == 1 ? 0.13f : 0.18f, By(level, 4, 3, 2), level);
        b.Gloss = 0.6f;
        for (int k = 0; k < By(level, 6, 4, 0); k++) b.Slab(V(Mathf.Sin(k * 1.05f) * 0.5f, -0.02f, Mathf.Cos(k * 1.05f) * 0.5f), 0.42f, 0.3f, 0.06f, k * 1.05f, V(Mathf.Sin(k * 1.05f) * -0.3f, 1f, Mathf.Cos(k * 1.05f) * -0.3f), 5, Scorch, SlabTop, 0.4f);
        return b.Done(0.01f);
    }

    static ForestShapes.Shape GlassPipes(int shape, Level level)
    {
        var b = new PlantBrush(37500 + shape * 97) { Gloss = 1f };
        int pipes = By(level, 13, 7, 4);
        for (int k = 0; k < pipes; k++)
        {
            float a = k * 2.39996f, r = 0.36f * Mathf.Sqrt(k / (float)pipes), high = b.U(0.5f, 1.65f) * (1f - 0.5f * r), wide = By(level, 38, 52, 85) * 0.001f;
            Vector3 foot = V(Mathf.Sin(a) * r, -0.05f, Mathf.Cos(a) * r), top = foot + V(Mathf.Sin(a) * 0.12f, high, Mathf.Cos(a) * 0.12f);
            b.Tube(new[] { foot, top }, new[] { wide * 0.8f, wide }, By(level, 6, 4, 3), GlassEdge, GlassPale, 0f);
            if (level == Level.Whole) b.Fan(top + Vector3.down * 0.02f, Vector3.up, wide, 6, GlassEdge * 0.5f, SaltCrest, 0.2f, 0f);
        }
        return b.Done(0.02f);
    }

    static ForestShapes.Shape FusedSlabs(int shape, Level level)
    {
        var b = new PlantBrush(37900 + shape * 101) { Gloss = 0.8f };
        for (int k = 0; k < By(level, 5, 4, 2); k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.5f, 0.85f), s = k == 0 ? 0.85f : b.U(0.3f, 0.6f);
            b.Slab(V(Mathf.Sin(a) * r, 0.02f + 0.05f * k, Mathf.Cos(a) * r), s, s * b.U(0.6f, 0.9f), 0.08f, a, V(b.U(-0.5f, 0.5f), 1f, b.U(-0.5f, 0.5f)), By(level, 7, 6, 5), SlabSide, SlabTop, 0.45f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Obsidian(int shape, Level level)
    {
        var b = new PlantBrush(38300 + shape * 103) { Gloss = 1f };
        for (int k = 0; k < By(level, 6, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : 0.5f;
            b.Crystal(V(Mathf.Sin(a) * r, -0.15f, Mathf.Cos(a) * r), V(Mathf.Sin(a) * 0.6f, 1f, Mathf.Cos(a) * 0.6f), (k == 0 ? 1.5f : 0.75f) * b.U(0.8f, 1.2f), k == 0 ? 0.34f : 0.2f, k % 2 == 0 ? 4 : 3, ObsidianLow, ObsidianHigh, 0.65f, 0.6f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape NightCactus(int shape, Level level)
    {
        var b = new PlantBrush(38700 + shape * 107);
        int arms = By(level, 4, 4, 2);
        for (int k = 0; k < arms; k++)
        {
            float a = k * 1.9f + shape, high = (k == 0 ? 2.3f : b.U(1f, 1.7f)) * (shape == 0 ? 1f : 0.75f), r = k == 0 ? 0f : 0.36f;
            var foot = V(Mathf.Sin(a) * r * 0.4f, k == 0 ? -0.1f : 0.35f, Mathf.Cos(a) * r * 0.4f);
            var elbow = foot + V(Mathf.Sin(a) * r, k == 0 ? high * 0.4f : 0.15f, Mathf.Cos(a) * r);
            var top = elbow + V(0f, high * 0.6f, 0f);
            b.Tube(new[] { foot, elbow, top, top + Vector3.up * 0.1f }, new[] { 0.13f, 0.17f, 0.15f, 0.04f }, By(level, 9, 6, 4), CactusDeep, CactusLit, 0.35f);
            for (int i = 0; i < By(level, 3, 1, 0); i++)
            {
                var on = top + V(b.U(-0.1f, 0.1f), -0.25f * i, 0.16f);
                b.Lump(on + V(0f, 0.02f, 0.09f), V(0.06f, 0.07f, 0.13f), 5, 3, CactusRose, CactusBud, 0.1f);
            }
        }
        return b.Done(0.01f);
    }

    static readonly Color[] ringColours = { RingRed, RingOrange, RingGold, RingWhite, RingViolet };

    static ForestShapes.Shape RingFlower(int shape, Level level)
    {
        var b = new PlantBrush(39100 + shape * 109);
        var c = ringColours[shape % 5];
        int heads = By(level, 9, 6, 4);
        for (int k = 0; k < heads; k++)
        {
            float a = k * 2.39996f + shape, r = 0.46f * Mathf.Sqrt((k + 0.4f) / heads), high = b.U(0.2f, 0.4f);
            Vector3 foot = V(Mathf.Sin(a) * r * 0.7f, 0f, Mathf.Cos(a) * r * 0.7f), top = V(Mathf.Sin(a) * r, high, Mathf.Cos(a) * r);
            if (level != Level.Far) b.Stem(foot, top, By(level, 6, 11, 0) * 0.001f, RingLeaf, 1f, 0.12f);
            b.Fan(top, V(Mathf.Sin(a) * 0.4f, 1f, Mathf.Cos(a) * 0.4f), By(level, 8, 11, 19) * 0.01f, By(level, 7, 5, 4), level == Level.Whole ? RingEye : c * 0.8f, c, 0.25f, 0.12f);
            for (int i = 0; i < By(level, 2, 0, 0); i++) b.Kite(foot, PlantBrush.Way(a + i * 3f, 0.5f), Vector3.up, 0.2f, 0.05f, RingLeaf * 0.8f, RingLeaf, 0.08f, 0.2f);
        }
        return b.Done(0.12f);
    }

    static ForestShapes.Shape Fireweed(int shape, Level level)
    {
        var b = new PlantBrush(39500 + shape * 113);
        for (int k = 0; k < By(level, 5, 4, 3); k++)
        {
            float a = k * 2.39996f + shape, r = 0.17f * Mathf.Sqrt(k), high = b.U(0.95f, 1.5f);
            Vector3 foot = V(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), top = foot + V(Mathf.Sin(a) * 0.14f, high, Mathf.Cos(a) * 0.14f);
            b.Stem(foot, top, By(level, 9, 13, 20) * 0.001f, WeedLeaf, 1f, 0.5f);
            for (int i = 0; i < By(level, 7, 3, 1); i++) b.Kite(Vector3.Lerp(foot, top, 0.08f + 0.5f * i / By(level, 7, 3, 1)), PlantBrush.Way(i * 2.4f + a, 0.35f), Vector3.up, By(level, 24, 32, 40) * 0.01f, By(level, 4, 8, 14) * 0.01f, WeedLeaf * 0.8f, WeedLeaf, 0.2f, 0.25f);
            int bells = By(level, 11, 5, 2);
            for (int i = 0; i < bells; i++)
            {
                float t = i / (float)bells;
                b.Kite(Vector3.Lerp(foot, top, 0.55f + 0.45f * t), PlantBrush.Way(i * 2.4f, 0.5f + 0.7f * t), Vector3.up, Mathf.Lerp(By(level, 14, 18, 30), 7f, t) * 0.01f, Mathf.Lerp(By(level, 10, 16, 26), 5f, t) * 0.01f, WeedSpire, i % 3 == 0 ? WeedSpirePale : WeedSpire, 0.4f, 0.1f);
            }
        }
        return b.Done(0.4f);
    }

    static ForestShapes.Shape SulphurVent(int shape, Level level)
    {
        var b = new PlantBrush(39900 + shape * 127);
        int cones = shape == 0 ? 1 : By(level, 3, 3, 1);
        for (int k = 0; k < cones; k++)
        {
            float a = k * 2.2f, r = shape == 0 ? 0f : 0.62f, s = shape == 0 ? 1.15f : 0.6f + 0.15f * k;
            var at = V(Mathf.Sin(a) * r, -0.08f, Mathf.Cos(a) * r);
            b.Turned(at, Leaning(b.U(-0.12f, 0.12f), b.U(-0.12f, 0.12f)), O(1.1f * s, 0f, 0.78f * s, 0.2f * s, 0.52f * s, 0.55f * s, 0.36f * s, 0.85f * s, 0.26f * s, 0.88f * s, 0.18f * s, 0.7f * s, 0f, 0.62f * s), new[] { VentGrey, VentGrey, VentSulphur, VentPale, VentSulphur, VentDark, VentDark }, By(level, 11, 7, 5), 0.35f, 0, 0.18f);
            for (int i = 0; i < By(level, 12, 0, 0); i++)
            {
                float u = i * 0.6f;
                b.Crystal(at + V(Mathf.Sin(u) * 0.36f * s, 0.8f * s, Mathf.Cos(u) * 0.36f * s), V(Mathf.Sin(u), 0.7f, Mathf.Cos(u)), b.U(0.07f, 0.17f), 0.022f, 3, VentSulphur, VentPale, 0.7f);
            }
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape BrushTree(int shape, Level level)
    {
        var b = new PlantBrush(40300 + shape * 131);
        float high = shape == 0 ? 3.6f : 2.7f;
        var fork = V(0.18f, high * 0.42f, 0.05f);
        b.Tube(new[] { V(0f, -0.1f, 0f), V(-0.08f, high * 0.2f, 0.06f), fork }, new[] { 0.15f, 0.11f, 0.1f }, By(level, 6, 4, 3), OhiaBark * 0.8f, OhiaBark, 0.3f);
        for (int k = 0; k < By(level, 5, 4, 3); k++)
        {
            float a = k * 2.39996f, r = high * b.U(0.17f, 0.32f);
            var end = fork + V(Mathf.Sin(a) * r, high * b.U(0.26f, 0.5f), Mathf.Cos(a) * r);
            if (level != Level.Far) b.Tube(new[] { fork, Vector3.Lerp(fork, end, 0.55f) + V(0f, -0.1f, 0f), end }, new[] { 0.07f, 0.045f, 0.02f }, 3, OhiaBark, OhiaBark, 0.2f);
            b.Lump(end, V(0.5f, 0.3f, 0.5f), By(level, 6, 6, 5), By(level, 3, 3, 2), OhiaDeep * 0.8f, OhiaDeep, 0.4f, 0.2f, 0.3f);
            if (level != Level.Far) b.Leaves(end, V(0.6f, 0.36f, 0.6f), By(level, 26, 9, 0), By(level, 17, 32, 0) * 0.01f, By(level, 10, 20, 0) * 0.01f, OhiaDeep, OhiaLit, 0.25f);
            for (int i = 0; i < By(level, 5, 3, 2); i++)
            {
                float u = i * 2.39996f + k;
                b.Fan(end + V(Mathf.Sin(u) * 0.42f, 0.34f, Mathf.Cos(u) * 0.42f), V(Mathf.Sin(u) * 0.4f, 1f, Mathf.Cos(u) * 0.4f), By(level, 12, 17, 26) * 0.01f, By(level, 9, 5, 4), OhiaRed * 0.7f, OhiaRed, 0.5f, 0.2f);
            }
        }
        return b.Done(0.12f);
    }

    static ForestShapes.Shape WarmPools(int shape, Level level)
    {
        var b = new PlantBrush(40700);
        int pools = By(level, 7, 6, 4);
        for (int k = 0; k < pools; k++)
        {
            float t = k / (float)pools, a = 0.5f * Mathf.Sin(k * 2.1f), z = Mathf.Lerp(-1.7f, 2.2f, t), high = Mathf.Lerp(1.5f, 0.25f, t), r = b.U(0.85f, 1.25f);
            var at = V(Mathf.Sin(k * 2.4f) * 1.25f * (k == 0 ? 0.2f : 1f), -0.3f, z);
            b.Gloss = 0f;
            b.Turned(at, Quaternion.identity, O(r * 1.3f, 0f, r * 1.12f, high * 0.55f, r * 1.1f, high + 0.2f, r, high + 0.31f, r * 0.9f, high + 0.22f), new[] { PoolRust, PoolSide, PoolRim, SaltCrest, PoolRim }, By(level, 16, 11, 7), 0.16f, 0, 0.1f, By(level, 4, 0, 0) * 0.01f);
            b.Gloss = 1f;
            b.Fan(at + Vector3.up * (high + 0.24f), Vector3.up, r * 0.95f, By(level, 14, 10, 6), PoolDeep, PoolWater, 0f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape RustIronwood(int shape, Level level)
    {
        var b = new PlantBrush(41100 + shape * 137);
        float high = shape == 0 ? 4.6f : shape == 1 ? 3.6f : 5.4f;
        Vector3 knee = V(0.1f, high * 0.3f, 0.5f), fork = V(-0.05f, high * 0.55f, 1.15f);
        b.Tube(new[] { V(0f, -0.2f, 0f), V(-0.12f, high * 0.14f, 0.1f), knee, fork }, new[] { 0.42f, 0.29f, 0.24f, 0.17f }, By(level, 7, 5, 3), IronBark, IronBarkTop, 0.35f);
        for (int k = 0; k < By(level, 6, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, r = high * b.U(0.16f, 0.32f);
            var end = fork + V(Mathf.Sin(a) * r, high * b.U(0.14f, 0.42f), Mathf.Cos(a) * r * 0.8f + 0.75f);
            if (level != Level.Far) b.Tube(new[] { k % 2 == 0 ? fork : knee, Vector3.Lerp(fork, end, 0.5f) + V(0f, 0.12f, 0f), end }, new[] { 0.11f, 0.07f, 0.03f }, By(level, 4, 3, 0), IronBark, IronBarkTop, 0.25f);
            var size = V(0.75f, 0.32f, 1f) * b.U(0.85f, 1.2f);
            b.Lump(end, size * 0.85f, By(level, 7, 6, 5), By(level, 3, 3, 2), IronCore, IronLeafDeep, 0.4f, 0.1f, 0.3f);
            if (level != Level.Far) b.Leaves(end, size, By(level, 38, 13, 0), By(level, 20, 38, 0) * 0.01f, By(level, 9, 20, 0) * 0.01f, IronLeafDeep, IronLeafLit, 0.25f);
        }
        return b.Done(0.06f);
    }

    static ForestShapes.Shape IronBeard(int shape, Level level)
    {
        var b = new PlantBrush(41500 + shape * 139) { Gloss = 0.7f };
        int spikes = By(level, 30, 13, 6);
        b.Lump(V(0f, -0.02f, 0f), V(0.34f, 0.13f, 0.34f), By(level, 7, 6, 4), 2, BeardDark, BeardDark * 1.4f, 0.2f);
        for (int k = 0; k < spikes; k++)
        {
            float a = k * 2.39996f, r = 0.32f * Mathf.Sqrt((k + 0.5f) / spikes), long2 = Mathf.Lerp(0.62f, 0.2f, r / 0.34f) * b.U(0.8f, 1.15f);
            var foot = V(Mathf.Sin(a) * r, 0.06f, Mathf.Cos(a) * r);
            b.Crystal(foot, V(Mathf.Sin(a) * r * 1.8f, 1f, Mathf.Cos(a) * r * 1.8f + 0.75f), long2, By(level, 24, 40, 70) * 0.001f, 3, BeardDark, BeardTip, 0.9f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape RustScrub(int shape, Level level)
    {
        var b = new PlantBrush(41900 + shape * 149);
        int stems = By(level, 9, 6, 4);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f, high = b.U(0.5f, 0.95f);
            var end = V(Mathf.Sin(a) * high * 0.7f, high, Mathf.Cos(a) * high * 0.7f + 0.12f);
            b.Stem(V(0f, 0f, 0f), end, By(level, 14, 20, 28) * 0.001f, ScrubTwig);
            b.Leaves(end * 0.85f, V(0.27f, 0.22f, 0.27f), By(level, 12, 5, 2), By(level, 13, 24, 42) * 0.01f, By(level, 6, 13, 27) * 0.01f, ScrubDeep, ScrubLit, 0.5f);
        }
        return b.Done(0.12f);
    }

    static ForestShapes.Shape BandedStone(int shape, Level level)
    {
        var b = new PlantBrush(42300 + shape * 151);
        int bands = By(level, shape == 0 ? 7 : 5, 5, 3);
        float at = -0.15f, wide = shape == 0 ? 0.85f : 1.25f, high = (shape == 0 ? 1.9f : 1f) / bands;
        var up = V(0.1f, 1f, 0.16f + 0.12f * shape);
        for (int k = 0; k < bands; k++)
        {
            float w = wide * (1f - 0.09f * k) * b.U(0.86f, 1.1f);
            b.Slab(V(0.05f * k, at, 0.1f * k), w, w * 0.75f, high * 1.05f, shape + k * 0.13f, up, By(level, 7, 6, 4), k % 2 == 0 ? BandRed : BandBlack, k == bands - 1 ? BandPale : k % 2 == 0 ? BandRed : BandBlack, 0.22f);
            at += high;
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape NailStone(int shape, Level level)
    {
        var b = new PlantBrush(42700) { Gloss = 0.35f };
        b.Stone(V(0f, 1f, 0f), V(1.45f, 1.7f, 1.25f), By(level, 10, 8, 6), By(level, 6, 5, 3), LodeLow, LodeHigh, 0.3f);
        b.Stone(V(1.3f, 0.25f, 0.6f), V(0.7f, 0.6f, 0.6f), By(level, 7, 6, 4), 3, LodeLow, LodeHigh, 0.35f);
        for (int k = 0; k < By(level, 150, 60, 14); k++)
        {
            float y = 1f - 1.5f * (k + 0.5f) / By(level, 150, 60, 14), r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), a = k * 2.39996f;
            var out2 = V(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r);
            var on = V(0f, 1f, 0f) + Vector3.Scale(out2, V(1.36f, 1.6f, 1.17f));
            b.Stem(on, on + (out2 + V(b.U(-0.4f, 0.4f), b.U(-0.4f, 0.4f), b.U(-0.4f, 0.4f))).normalized * b.U(0.16f, 0.36f), By(level, 15, 26, 70) * 0.001f, k % 3 == 0 ? NailBright : NailRust);
        }
        b.Tube(new[] { V(-0.35f, 0.15f, 2.05f), V(-0.2f, 1.4f, 1.6f), V(-0.05f, 2.5f, 1.2f) }, new[] { 0.09f, 0.075f, 0.06f }, By(level, 6, 4, 3), NailRust * 0.6f, NailRust, 0.2f);
        b.Tube(new[] { V(-1.1f, 0.75f, 1.75f), V(-0.8f, 0.3f, 1.95f), V(-0.35f, 0.14f, 2.05f), V(0.15f, 0.3f, 2f), V(0.5f, 0.8f, 1.8f) }, new[] { 0.03f, 0.09f, 0.11f, 0.09f, 0.03f }, By(level, 6, 4, 3), NailRust, NailRust, 0.15f);
        b.Tube(new[] { V(-0.6f, 2.3f, 1.35f), V(0.5f, 2.25f, 1.25f) }, new[] { 0.055f, 0.055f }, By(level, 5, 3, 3), NailRust, NailBright * 0.7f, 0.1f);
        return b.Done(0f);
    }
}
