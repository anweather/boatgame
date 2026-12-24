using UnityEngine;
using static IslandPlantPalette;

// The shapes of home's own trees (#202, -home-planted): the breadfruit and the tall one Kas climbs, the candlenut, the hill's trees (tall and the low mossy ones up in the cloud), the tree nobody has cut, the ironwood bent by the weather, the pandanus on its props and the bamboo. Each keeps its outline from level to level, so nothing jumps as one walks.
public static partial class IslandPlantShapes
{
    struct Leafage
    {
        public Color deep, lit;
        public float length, wide, flat;
        public int whole, low, sprays;
        public LeafSpray? spray;
        public Vector3 fork;
        public float reach;
        public Color? tint;
    }

    static void Crown(PlantBrush b, Vector3 at, float r, in Leafage l, Level level, float dark = 0.7f)
    {
        if (CutHere(l, level))
        {
            Head(b, at, r, l, level);
            return;
        }
        var size = V(r, r * l.flat, r);
        if (level == Level.Far)
        {
            b.Lump(at, size * 1.06f, 5, 2, Color.Lerp(l.deep, l.lit, 0.12f), Color.Lerp(l.deep, l.lit, 0.72f), 0.35f, 0.2f, 0.45f);
            return;
        }
        b.Lump(at, size * By(level, 54, 60, 0) * 0.01f, By(level, 7, 6, 5), By(level, 3, 3, 2), l.deep * dark, Color.Lerp(l.deep, l.lit, 0.3f), 0.55f, 0.2f, 0.45f);
        b.Leaves(at, size, By(level, l.whole * 13 / 10, l.low, 0), l.length * By(level, 84, 165, 0) * 0.01f, l.wide * By(level, 80, 165, 0) * 0.01f, l.deep, l.lit, 0.3f);
    }

    static ForestShapes.Shape FarTree(PlantBrush b, float high, float reach, in Leafage l, Color bark)
    {
        b.Stem(V(0f, -0.2f, 0f), V(0f, high * 0.7f, 0f), 0.4f, bark);
        if (CutLeaves.On && l.spray != null)
        {
            FarCrown(b, V(0f, high * 0.62f, 0f), V(reach, high * 0.36f, reach), l);
            return b.Done(0.22f);
        }
        for (int k = 0; k < 3; k++)
        {
            float a = k * 2.0944f + 0.5f, r = reach * (k == 0 ? 0.74f : 0.66f);
            b.Lump(V(Mathf.Sin(a) * reach * 0.42f, high * (0.68f + 0.07f * k), Mathf.Cos(a) * reach * 0.42f), V(r, high * 0.15f, r), 5, 2, Color.Lerp(l.deep, l.lit, 0.08f), Color.Lerp(l.deep, l.lit, 0.72f), 0.3f, 0.2f, 0.45f);
        }
        return b.Done(0.22f);
    }

    static ForestShapes.Shape Roofed((float high, float reach, Leafage leaves, int seed) tree, Level level)
    {
        var b = new PlantBrush(tree.seed);
        RoofCrown(b, V(0f, tree.high * 0.6f, 0f), V(tree.reach, tree.high * 0.38f, tree.reach), tree.leaves, By(level, 0, 7, 3));
        return b.Done(0.22f);
    }

    static Vector3 Trunk(PlantBrush b, Level level, float high, float foot, float lean, float turn, Color bark, Color top)
    {
        var w = V(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
        var end = w * lean + V(0f, high, 0f);
        if (level == Level.Far) b.Stem(V(0f, -0.2f, 0f), end, foot * 1.1f, bark);
        else b.Tube(new[] { V(0f, -0.3f, 0f), V(0f, 0.4f, 0f), w * (lean * 0.3f) + V(0f, high * 0.45f, 0f), end }, new[] { foot * 1.7f, foot * 1.05f, foot * 0.85f, foot * 0.5f }, By(level, 9, 5, 3), bark * 0.8f, top, 0.12f);
        return end;
    }

    static void Limb(PlantBrush b, Level level, Vector3 from, Vector3 to, float thick, Color c)
    {
        if (level == Level.Whole) b.Tube(new[] { from, Vector3.Lerp(from, to, 0.55f) + V(0f, (to.y - from.y) * 0.12f, 0f), to }, new[] { thick, thick * 0.7f, thick * 0.3f }, 5, c, c * 1.1f, 0.1f);
        else if (level == Level.Low) b.Stem(from, to, thick, c);
    }

    static ForestShapes.Shape Breadfruit(int shape, Level level)
    {
        var b = new PlantBrush(31100 + shape * 37);
        float high = shape == 0 ? 11.5f : shape == 1 ? 9.6f : 13f;
        var fork = Trunk(b, level, high * 0.4f, 0.34f, 0.25f + 0.2f * shape, shape * 2.1f, BreadBark, BreadBarkTop);
        var leaves = new Leafage { deep = BreadDeep, lit = BreadLit, length = 0.98f, wide = 0.6f, flat = 0.72f, whole = 78, low = 28, spray = LeafSpray.Breadfruit, sprays = 9, fork = fork, reach = high * 0.4f };
        if (level == Level.Far) return FarTree(new PlantBrush(39000 + shape * 7), high, high * 0.4f, leaves, BreadBark);
        int limbs = 6;
        for (int k = 0; k < limbs; k++)
        {
            float a = k * 2.39996f + shape, up = Mathf.Lerp(0.52f, 0.86f, k / (limbs - 1f)), reach = high * Mathf.Lerp(0.25f, 0.1f, k / (limbs - 1f)) * b.U(0.9f, 1.15f), r = high * b.U(0.145f, 0.18f);
            var at = V(fork.x + Mathf.Sin(a) * reach, high * up, fork.z + Mathf.Cos(a) * reach);
            Limb(b, level, fork - V(0f, 0.2f * k, 0f), at, 0.15f, BreadBark);
            Crown(b, at, r, leaves, level);
            Fruits(b, at, r, By(level, 3, 1, 0), level);
        }
        return b.Done(0.22f);
    }

    static void Fruits(PlantBrush b, Vector3 at, float r, int count, Level level)
    {
        for (int i = 0; i < count; i++)
        {
            float t = i * 2.4f + at.x * 3f;
            float out_ = CutLeaves.On ? 0.5f : 1.02f, big = CutLeaves.On ? 0.75f : 1f;
            var hang = at + V(Mathf.Sin(t) * r * out_, -r * (CutLeaves.On ? 0.34f : 0.32f), Mathf.Cos(t) * r * out_);
            if (CutLeaves.On) b.Stem(at, hang, 0.025f, BreadBark * 0.7f);
            b.Lump(hang, V(0.17f, 0.2f, 0.17f) * big * By(level, 100, 130, 0) * 0.01f, By(level, 6, 4, 0), By(level, 4, 2, 0), BreadFruit * 0.5f, BreadFruit * 0.8f, 0.05f, 0.3f);
        }
    }

    static ForestShapes.Shape TallBreadfruit(int shape, Level level)
    {
        var b = new PlantBrush(31500);
        const float high = 23.4f;
        var fork = Trunk(b, level, high * 0.46f, 0.56f, 0.5f, 0.4f, BreadBark, BreadBarkTop);
        var leaves = new Leafage { deep = BreadDeep, lit = BreadLit, length = 1.1f, wide = 0.66f, flat = 0.6f, whole = 100, low = 38, spray = LeafSpray.Breadfruit, sprays = 10, fork = fork, reach = 6.6f };
        if (level == Level.Far && CutLeaves.On) return FarTree(new PlantBrush(39900), high, 6.6f, leaves, BreadBark);
        var peak = fork + V(0.3f, high * 0.4f, 0.1f);
        Limb(b, level, fork, peak, 0.3f, BreadBark);
        if (level == Level.Far) b.Stem(fork, peak, 0.3f, BreadBark);
        for (int k = 0; k < 9; k++)
        {
            float t = k / 8f, a = k * 2.39996f + 0.7f, reach = Mathf.Lerp(4.6f, 0.2f, t * t), r = Mathf.Lerp(2.4f, 1.9f, t);
            var at = V(fork.x + Mathf.Sin(a) * reach, Mathf.Lerp(high * 0.5f, high - r * (CutLeaves.On ? 1.05f : 0.62f), t), fork.z + Mathf.Cos(a) * reach);
            Limb(b, level, Vector3.Lerp(fork, peak, t * 0.8f), at, 0.17f, BreadBark);
            Crown(b, at, r, leaves, level);
            Fruits(b, at, r, By(level, 4, 2, 0), level);
        }
        for (int k = 0; k < By(level, 13, 8, 0); k++)
        {
            float a = 0.4f + (k % 2 == 0 ? 0.35f : -0.35f), up = 0.7f + k * By(level, 70, 115, 0) * 0.01f;
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            b.Stem(w * 0.4f + V(0f, up, 0f), w * 0.86f + V(0f, up + 0.05f, 0f), 0.05f, PoleCane);
        }
        return b.Done(0.2f);
    }

    static float CandlenutHigh(int shape) => shape == 0 ? 13f : shape == 1 ? 10.5f : 14f;

    static Leafage CandlenutLeaves(int shape, float high) => new Leafage { deep = NutDeep, lit = NutLit, length = 0.62f, wide = 0.42f, flat = 0.6f, whole = 110, low = 34, spray = LeafSpray.Candlenut, sprays = 9, reach = high * 0.44f };

    static (float high, float reach, Leafage leaves, int seed) CandlenutRoof(int shape) => (CandlenutHigh(shape), CandlenutHigh(shape) * 0.44f, CandlenutLeaves(shape, CandlenutHigh(shape)), 31900 + shape);

    static ForestShapes.Shape Candlenut(int shape, Level level)
    {
        if (shape >= 3 && level != Level.Whole && CutLeaves.On) return Roofed(CandlenutRoof(shape - 3), level);
        shape %= 3;
        var b = new PlantBrush(31900 + shape * 41);
        float high = CandlenutHigh(shape);
        var fork = Trunk(b, level, high * 0.42f, 0.36f, 0.5f, shape * 1.7f, NutBark, NutBark * 1.15f);
        var leaves = CandlenutLeaves(shape, high);
        leaves.fork = fork;
        if (level == Level.Far) return FarTree(new PlantBrush(39000 + shape * 7), high, high * 0.44f, leaves, NutBark);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 2.39996f + shape * 0.9f, t = k / 5f, reach = high * Mathf.Lerp(0.29f, 0.06f, t) * b.U(0.9f, 1.12f), r = high * b.U(0.15f, 0.19f);
            var at = V(fork.x + Mathf.Sin(a) * reach, high * Mathf.Lerp(0.6f, 0.9f, t), fork.z + Mathf.Cos(a) * reach);
            Limb(b, level, fork, at, 0.17f, NutBark);
            Crown(b, at, r, leaves, level, 0.62f);
            for (int i = 0; i < By(level, 5, 0, 0); i++)
            {
                var w = PlantBrush.Way(i * 2.4f + k, b.U(0.4f, 1.2f));
                b.Fan(at + Vector3.Scale(w, V(r, r * 0.6f, r)) * 1.06f, w, 0.2f, 6, NutBloom, NutBloom, 0.2f);
            }
        }
        return b.Done(0.26f);
    }

    static float HillTreeHigh(int shape) => shape == 0 ? 14f : shape == 1 ? 11.5f : 15.5f;

    static Leafage HillTreeLeaves(int shape, float high) => new Leafage { deep = HillDeep, lit = Color.Lerp(HillLit, HillNew, 0.12f * shape), length = 0.66f, wide = 0.34f, flat = shape == 2 ? 0.75f : 0.58f, whole = 110, low = 34, spray = LeafSpray.HillLeaf, sprays = 9, reach = high * 0.42f };

    static (float high, float reach, Leafage leaves, int seed) HillTreeRoof(int shape) => (HillTreeHigh(shape), HillTreeHigh(shape) * 0.42f, HillTreeLeaves(shape, HillTreeHigh(shape)), 32300 + shape);

    static ForestShapes.Shape HillTree(int shape, Level level)
    {
        if (shape >= 5 && level != Level.Whole && CutLeaves.On) return Roofed(HillTreeRoof(shape - 5), level);
        if (shape >= 5) shape -= 5;
        if (shape >= 3) return CloudTree(shape - 3, level);
        var b = new PlantBrush(32300 + shape * 43);
        float high = HillTreeHigh(shape);
        var fork = Trunk(b, level, high * 0.48f, 0.4f, 0.4f, shape * 2.3f, HillBark, HillBarkTop);
        var leaves = HillTreeLeaves(shape, high);
        leaves.fork = fork;
        if (level == Level.Far) return FarTree(new PlantBrush(39000 + shape * 7), high, high * 0.42f, leaves, HillBark);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 2.39996f + shape * 1.3f, t = k / 5f, reach = high * Mathf.Lerp(0.27f, 0.05f, t) * b.U(0.88f, 1.15f), r = high * b.U(0.14f, 0.18f);
            var at = V(fork.x + Mathf.Sin(a) * reach, high * Mathf.Lerp(0.62f, 0.9f, t), fork.z + Mathf.Cos(a) * reach);
            Limb(b, level, fork, at, 0.18f, HillBark);
            Crown(b, at, r, leaves, level);
        }
        return b.Done(0.22f);
    }

    static ForestShapes.Shape CloudTree(int shape, Level level)
    {
        var b = new PlantBrush(32700 + shape * 47);
        float high = shape == 0 ? 6.2f : 4.8f;
        var fork = V(0.3f, high * 0.42f, 0.5f);
        if (level == Level.Far) b.Stem(V(0f, -0.2f, 0f), fork, 0.24f, HillBark);
        else b.Tube(new[] { V(0f, -0.2f, 0f), V(-0.25f, high * 0.2f, 0.2f), fork }, new[] { 0.3f, 0.2f, 0.17f }, By(level, 7, 4, 3), CloudMoss * 0.6f, CloudMoss, 0.35f);
        var leaves = new Leafage { deep = CloudDeep, lit = CloudLit, length = 0.4f, wide = 0.24f, flat = 0.55f, whole = 80, low = 26, spray = LeafSpray.CloudLeaf, sprays = 8, fork = fork, reach = high * 0.46f };
        if (level == Level.Far) return FarTree(new PlantBrush(39000 + shape * 7), high, high * 0.46f, leaves, HillBark);
        for (int k = 0; k < 5; k++)
        {
            float a = k * 2.39996f + shape, reach = high * (k == 0 ? 0.05f : b.U(0.2f, 0.32f)), r = high * b.U(0.18f, 0.24f);
            var at = V(fork.x + Mathf.Sin(a) * reach, high * (k == 0 ? 0.88f : b.U(0.6f, 0.8f)), fork.z + Mathf.Cos(a) * reach);
            Limb(b, level, fork, at, 0.11f, HillBark);
            Crown(b, at, r, leaves, level);
            if (CutLeaves.On)
            {
                for (int i = 0; i < By(level, 2, 0, 0); i++) b.Stem(at, at + V(b.U(-r, r), -r * 0.2f, b.U(-r, r)) * 0.6f, 0.03f, CloudMoss * 0.6f);
                continue;
            }
            for (int i = 0; i < By(level, 4, 0, 0); i++) b.Stem(at + V(b.U(-r, r) * 0.6f, -r * 0.35f, b.U(-r, r) * 0.6f), at + V(b.U(-r, r) * 0.6f, -r * 0.35f - b.U(0.4f, 1.1f), b.U(-r, r) * 0.6f), 0.04f, CloudMoss, 1f, 0.3f);
        }
        return b.Done(0.15f);
    }

    static ForestShapes.Shape UncutTree(int shape, Level level)
    {
        var b = new PlantBrush(33100);
        const float high = 18.5f;
        var fork = V(0f, 5.6f, 0f);
        if (level == Level.Far) b.Stem(V(0f, -0.3f, 0f), fork, 2f, UncutBark);
        else
        {
            b.Tube(new[] { V(0f, -0.4f, 0f), V(0f, 0.9f, 0f), V(0.1f, 3f, 0f), fork }, new[] { 2.1f, 1.45f, 1.25f, 1.5f }, By(level, 14, 8, 4), UncutBark * 0.7f, UncutBark, 0.3f);
            for (int k = 0; k < By(level, 11, 7, 0); k++)
            {
                float a = k * 2f * Mathf.PI / By(level, 11, 7, 1) + b.U(-0.15f, 0.15f), out2 = b.U(1.2f, 1.6f), run = b.U(2.6f, 4.6f);
                Vector3 w = V(Mathf.Sin(a), 0f, Mathf.Cos(a)), aside = V(w.z, 0f, -w.x) * b.U(-0.9f, 0.9f);
                if (level == Level.Whole) b.Tube(new[] { w * 1.1f + V(0f, b.U(2.4f, 4.6f), 0f), w * out2 + V(0f, 1f, 0f), w * (run * 0.62f) + aside * 0.5f + V(0f, 0.22f, 0f), w * run + aside + V(0f, -0.25f, 0f) }, new[] { 0.16f, 0.3f, 0.24f, 0.1f }, 6, UncutBark, UncutRoot, 0.2f);
                else b.Stem(w * out2 + V(0f, 1.8f, 0f), w * run + aside + V(0f, -0.2f, 0f), 0.3f, UncutRoot);
            }
        }
        var leaves = new Leafage { deep = UncutDeep, lit = UncutLit, length = 0.7f, wide = 0.4f, flat = 0.5f, whole = 170, low = 56, spray = LeafSpray.GreatLeaf, sprays = 14, fork = fork, reach = 13f };
        const int limbs = 13;
        for (int k = 0; k < limbs; k++)
        {
            float a = k * 2.39996f, t = k / (limbs - 1f), reach = Mathf.Lerp(10.2f, 0.4f, Mathf.Pow(t, 1.4f)), r = Mathf.Lerp(3.3f, 4.1f, t);
            var at = V(Mathf.Sin(a) * reach, Mathf.Lerp(9.4f, high - 2f, t), Mathf.Cos(a) * reach);
            var from = fork + V(Mathf.Sin(a) * 0.6f, 0.2f, Mathf.Cos(a) * 0.6f);
            if (level == Level.Whole) b.Tube(new[] { from, Vector3.Lerp(from, at, 0.4f) + V(0f, 1f, 0f), Vector3.Lerp(from, at, 0.75f) + V(0f, 0.7f, 0f), at }, new[] { 0.62f, 0.42f, 0.28f, 0.1f }, 7, UncutBark, UncutRoot, 0.18f);
            else if (level == Level.Low) b.Stem(from, at, 0.5f, UncutBark);
            Crown(b, at, r, leaves, level);
            if (t > 0.6f || k % 2 == 1) continue;
            for (int i = 0; i < By(level, 3, 1, 0); i++)
            {
                var hang = Vector3.Lerp(from, at, 0.55f + 0.14f * i) + V(0f, 0.4f, 0f);
                b.Stem(V(hang.x + b.U(-0.2f, 0.2f), i == 0 ? -0.2f : hang.y * b.U(0.25f, 0.5f), hang.z), hang, By(level, 9, 13, 0) * 0.01f, UncutRoot);
                if (level == Level.Whole) b.Stem(hang, V(hang.x, i == 0 ? 0f : hang.y * 0.4f, hang.z + 0.1f), 0.05f, UncutRoot);
            }
        }
        return b.Done(0.12f);
    }

    static ForestShapes.Shape Ironwood(int shape, Level level)
    {
        var b = new PlantBrush(33500 + shape * 53);
        float high = shape == 0 ? 7.2f : shape == 1 ? 5.4f : 8f, lean = shape == 1 ? 3.4f : 2.3f;
        Vector3 Along(float t) => V(0.15f * Mathf.Sin(t * 5f + shape), high * (t - 0.12f * t * t), lean * t * t);
        if (level == Level.Far) b.Stem(V(0f, -0.2f, 0f), Along(0.8f), 0.2f, IronBark);
        else b.Tube(new[] { V(0f, -0.25f, 0f), Along(0.25f), Along(0.55f), Along(0.9f) }, new[] { 0.3f, 0.2f, 0.15f, 0.05f }, By(level, 7, 4, 3), IronBark * 0.8f, IronBark * 1.3f, 0.15f);
        int tufts = 6;
        for (int k = 0; k < tufts; k++)
        {
            if (level == Level.Far && k % 2 == 1) continue;
            float t = Mathf.Lerp(0.42f, 1f, k / (tufts - 1f)), a = k * 2.39996f + shape, r = high * Mathf.Lerp(0.2f, 0.11f, t);
            var at = Along(t) + V(Mathf.Sin(a) * r * 0.9f, 0f, r * 0.75f + Mathf.Cos(a) * r * 0.4f);
            if (level != Level.Far) b.Stem(Along(t - 0.1f), at, 0.07f, IronBark);
            var size = V(r * 0.95f, r * 0.5f, r * 1.5f);
            if (CutLeaves.On && level != Level.Far)
            {
                Tuft(b, at, r * 1.15f, By(level, 6, 3, 0), level);
                continue;
            }
            b.Lump(at, size * (level == Level.Far ? 1.35f : 0.6f), 5, 2, IronDeep * (level == Level.Far ? 1.05f : 0.8f), Color.Lerp(IronDeep, IronLit, level == Level.Far ? 0.6f : 0.2f), 0.4f, 0.4f, 0.4f);
            for (int i = 0; i < By(level, 26, 8, 0); i++)
            {
                var w = PlantBrush.Way(i * 2.39996f, Mathf.Asin(Mathf.Clamp(b.U(-0.6f, 1f), -1f, 1f)));
                var foot = at + Vector3.Scale(w, size) * 0.62f;
                b.Kite(foot, (w * 0.5f + V(0f, -0.15f, 1.1f)).normalized, (w + Vector3.up * 0.8f).normalized, b.U(0.7f, 1.15f) * By(level, 100, 135, 0) * 0.01f, By(level, 9, 24, 0) * 0.01f, IronDeep, IronLit, 0.6f, 0.3f);
            }
        }
        return b.Done(0.34f);
    }

    static ForestShapes.Shape Pandanus(int shape, Level level)
    {
        var b = new PlantBrush(33900 + shape * 59);
        float high = shape == 0 ? 3.7f : 2.7f;
        var fork = V(0.2f, high * 0.62f, 0f);
        int props = By(level, 8, 5, 3);
        for (int k = 0; k < props; k++)
        {
            float a = k * 2f * Mathf.PI / props + 0.3f, out2 = b.U(0.5f, 0.85f);
            Vector3 from = V(0f, high * b.U(0.22f, 0.36f), 0f), to = V(Mathf.Sin(a) * out2, -0.15f, Mathf.Cos(a) * out2);
            if (level == Level.Whole) b.Tube(new[] { from, to }, new[] { 0.05f, 0.045f }, 4, PropRoot, PropRoot * 0.85f);
            else b.Stem(to, from, By(level, 0, 55, 80) * 0.001f, PropRoot);
        }
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), fork, 0.13f, PropBark);
        else b.Tube(new[] { V(0f, 0.2f, 0f), V(0.05f, high * 0.4f, 0f), fork }, new[] { 0.13f, 0.12f, 0.11f }, By(level, 7, 4, 3), PropBark * 0.85f, PropBark, 0.15f);
        int heads = shape == 0 ? 4 : 3;
        for (int h = 0; h < heads; h++)
        {
            float a = h * 2f * Mathf.PI / heads + 0.8f * shape;
            var head = fork + V(Mathf.Sin(a) * high * 0.3f, high * b.U(0.22f, 0.42f), Mathf.Cos(a) * high * 0.3f);
            if (level == Level.Whole) b.Tube(new[] { fork, head }, new[] { 0.09f, 0.08f }, 5, PropBark, PropBark * 1.1f);
            else b.Stem(fork, head, 0.09f, PropBark);
            int blades = CutLeaves.On ? By(level, 17, 9, 5) : By(level, 24, 12, 7);
            for (int k = 0; k < blades; k++)
            {
                float turn = k * 2.39996f, up = Mathf.Lerp(1.35f, 0.05f, k / (float)blades);
                if (CutLeaves.On)
                {
                    LongBlade(b, head, PlantBrush.Way(turn, up), b.U(1.15f, 1.6f) * By(level, 100, 112, 130) * 0.01f, k > blades * 0.88f, By(level, 2, 1, 1), Mathf.Lerp(1f, 0.5f, k / (float)blades));
                    continue;
                }
                b.Blade(head, PlantBrush.Way(turn, up), b.U(1.1f, 1.45f), By(level, 85, 130, 260) * 0.001f, 1.5f, BladeDeep, k > blades * 0.88f ? BladeDead : BladeLit, By(level, 4, 3, 2));
            }
            if (h == 1 && level != Level.Far) b.Lump(head + V(0.18f, -0.3f, 0.1f), V(0.17f, 0.2f, 0.17f), By(level, 7, 5, 0), 3, PandanFruit * 0.7f, PandanFruit, 0.1f);
        }
        return b.Done(0.18f);
    }

    static ForestShapes.Shape Bamboo(int shape, Level level)
    {
        if (shape >= 2 && level != Level.Whole && CutLeaves.On) return Roofed((shape == 2 ? 10.5f : 8.4f, 3.4f, new Leafage { spray = LeafSpray.CaneLeaf, tint = new Color(0.66f, 0.8f, 0.66f) }, 34300 + shape), level);
        shape %= 2;
        var b = new PlantBrush(34300 + shape * 61);
        float high = shape == 0 ? 10.5f : 8.4f;
        int canes = By(level, 15, 9, 3);
        for (int k = 0; k < canes; k++)
        {
            float a = k * 2.39996f, foot = 0.75f * Mathf.Sqrt((k + 0.5f) / canes), tall = high * b.U(0.78f, 1f), bend = tall * b.U(0.16f, 0.34f);
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            Vector3 Up(float t) => w * (foot + bend * t * t * t) + V(0f, tall * (t - 0.1f * t * t * t), 0f);
            var cane = Color.Lerp(CaneDeep, CaneLit, b.U());
            if (level == Level.Whole) b.Tube(new[] { Up(0f), Up(0.35f), Up(0.7f), Up(1f) }, new[] { 0.055f, 0.05f, 0.035f, 0.008f }, 5, cane * 0.85f, cane);
            else
            {
                b.Stem(Up(0f), Up(0.6f), By(level, 0, 75, 120) * 0.001f, cane);
                b.Stem(Up(0.55f), Up(1f), By(level, 0, 45, 80) * 0.001f, cane);
            }
            if (level == Level.Far)
            {
                b.Lump(Up(0.82f), V(1.5f, 2f, 1.5f), 5, 2, Color.Lerp(CaneLeafDeep, CaneLeafLit, 0.15f), Color.Lerp(CaneLeafDeep, CaneLeafLit, 0.7f), 0.4f, 0.5f, 0.4f);
                continue;
            }
            if (CutLeaves.On)
            {
                for (int i = 0; i < By(level, 5, 3, 0); i++)
                {
                    float t = Mathf.Lerp(0.26f, 0.98f, (i + b.U(0.05f, 0.95f)) / By(level, 5, 3, 1)), way = a + b.U(-1.6f, 1.6f);
                    CaneLeaves(b, Up(t), V(Mathf.Sin(way), 0f, Mathf.Cos(way)), b.U(1.3f, 1.9f) * By(level, 100, 125, 0) * 0.01f, level, 0.25f + 0.5f * t);
                }
                continue;
            }
            for (int i = 0; i < By(level, 11, 6, 0); i++)
            {
                float t = Mathf.Lerp(0.38f, 1f, i / (float)By(level, 10, 5, 1)), s = b.U() * 6.28f;
                var at = Up(t);
                for (int j = 0; j < By(level, 4, 2, 0); j++)
                    b.Kite(at + V(Mathf.Sin(s + j) * 0.3f, b.U(-0.2f, 0.2f), Mathf.Cos(s + j) * 0.3f), V(Mathf.Sin(s + j * 1.5f), -0.35f, Mathf.Cos(s + j * 1.5f)), V(Mathf.Sin(s) * 0.4f, 1f, Mathf.Cos(s) * 0.4f).normalized, By(level, 85, 170, 0) * 0.01f, By(level, 20, 62, 0) * 0.01f, CaneLeafDeep, CaneLeafLit, 0.7f, 0.35f);
            }
        }
        return b.Done(0.5f);
    }
}
