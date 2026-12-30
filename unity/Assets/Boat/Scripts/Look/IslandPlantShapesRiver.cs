using UnityEngine;

// The Valley Island's own trees (#1770), two with their feet in the wet: the alder, two or three straight stems from one foot under a narrow dark crown, and the willow, a short thick trunk under a wide pale one whose twigs hang at its rim; each with a drawn edge out of the downs' leaf sheet, dyed, and plain; the ash is the oak in a cooler green.
public static partial class IslandPlantShapes
{
    static readonly Color AshDye = new(0.66f, 0.84f, 0.8f, 1f), AlderDye = new(0.62f, 0.8f, 0.72f, 1f), WillowDye = new(0.84f, 1.02f, 1.3f, 1f), AlderDeep = new(0.05f, 0.09f, 0.035f), AlderLit = new(0.15f, 0.23f, 0.08f), WillowDeep = new(0.13f, 0.17f, 0.08f), WillowLit = new(0.33f, 0.39f, 0.2f), RiverBark = new(0.17f, 0.14f, 0.11f), RiverBarkTop = new(0.27f, 0.24f, 0.2f);

    static float AlderHigh(int shape) => shape == 0 ? 10.5f : shape == 1 ? 8.6f : 12f;

    static ForestShapes.Shape LeafedAlder(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(70100 + shape * 43, sheet) { dye = AlderDye };
        var b = l.b;
        float high = AlderHigh(shape);
        int stems = shape == 1 ? 3 : 2, tiers = By(level, 7, 6, 4);
        Vector3[] at = new Vector3[stems * tiers], size = new Vector3[stems * tiers];
        for (int s = 0; s < stems; s++)
        {
            float a = s * 2f * Mathf.PI / stems + shape, tall = high * (s == 0 ? 1f : b.U(0.72f, 0.9f)), lean = b.U(0.6f, 1.1f);
            var line = new[] { Round(a) * 0.12f - V(0f, 0.5f, 0f), Round(a) * 0.3f + V(0f, tall * 0.2f, 0f), Round(a) * lean * 0.8f + V(0f, tall * 0.55f, 0f), Round(a) * lean + V(0f, tall * 0.96f, 0f) };
            l.Trunk(LeafPicture.OakBark, line, new[] { 0.24f, 0.17f, 0.11f, 0.03f }, By(level, 7, 4, 2), By(level, 7, 4, 3), 0f, 0.61f, 0.6f);
            for (int k = 0; k < tiers; k++)
            {
                float t = k / (tiers - 1f), round = Mathf.Lerp(1.75f, 0.6f, t * t) * b.U(0.85f, 1.12f) * By(level, 100, 105, 125) * 0.01f, turn = k * 2.39996f + s;
                var trunk = LeafBrush.On(line, Mathf.Lerp(0.3f, 0.99f, t));
                int i = s * tiers + k;
                at[i] = trunk + Round(turn) * round * 0.55f;
                size[i] = V(round, round * 0.72f, round);
                if (level != Level.Far && t < 0.9f) l.Bough(LeafPicture.OakBark, trunk - V(0f, 0.4f, 0f), at[i], 0.05f, 0.015f, By(level, 4, 3, 0), 0.1f, 0f, 0.61f, 0.5f);
            }
        }
        Crowned(l, at, size, LeafPicture.OakDeep, LeafPicture.OakDeep, By(level, 10, 4, 2), By(level, 125, 190, 300) * 0.01f, level, 0.2f, 0.4f);
        return l.Done(0.35f);
    }

    static ForestShapes.Shape LeafedWillow(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(70500 + shape * 47, sheet) { dye = WillowDye };
        var b = l.b;
        float lean = 0.5f + 0.5f * shape;
        var fork = V(lean, 2.3f, 0.1f);
        l.Trunk(LeafPicture.OakBark, new[] { V(0f, -0.7f, 0f), V(0.05f, 0.5f, 0f), V(lean * 0.45f, 1.4f, 0.05f), fork }, new[] { 0.72f, 0.5f, 0.44f, 0.36f }, By(level, 6, 4, 2), By(level, 10, 6, 3), 0f, 0.61f, 0.7f, 0.4f, 5, 0.3f);
        int limbs = shape == 1 ? 6 : 5, clumps = limbs + 2;
        Vector3[] at = new Vector3[clumps], size = new Vector3[clumps];
        for (int k = 0; k < clumps; k++)
        {
            bool limb = k < limbs;
            float a = k * 2f * Mathf.PI / limbs + b.U(-0.25f, 0.25f), reach = limb ? b.U(2.1f, 3.1f) : 0.8f, r = b.U(1.5f, 1.95f) * By(level, 100, 100, 118) * 0.01f;
            at[k] = fork + Round(a) * reach + V(0f, limb ? b.U(1.9f, 3f) : 3.9f + 0.5f * (k - limbs), 0f);
            size[k] = V(r, r * 0.75f, r);
            if (level != Level.Far && limb) l.Bough(LeafPicture.OakBark, fork, at[k], 0.2f, 0.05f, By(level, 6, 4, 0), -0.3f, 0f, 0.61f, 0.5f, By(level, 3, 1, 0));
        }
        Crowned(l, at, size, LeafPicture.Oak, LeafPicture.OakDeep, By(level, 13, 6, 2), By(level, 150, 225, 380) * 0.01f, level, 0.3f, 0.7f);
        int hung = By(level, 34, 16, 6);
        for (int k = 0; k < hung; k++)
        {
            float a = k * 2.39996f, drop = b.U(1.5f, 2.9f) * By(level, 100, 110, 130) * 0.01f;
            var from = at[k % limbs] + Round(a) * (size[k % limbs].x * b.U(0.7f, 1f)) + V(0f, 0.1f, 0f);
            LeafBrush.Lit lit = p => ((Round(a) + Vector3.up * 0.6f).normalized, Mathf.Clamp01(0.5f + 0.16f * (from.y - p.y)));
            float tone = b.U(0.88f, 1.12f);
            l.tint = new Color(tone, tone, tone * 0.95f, 1f);
            l.Card(LeafPicture.Oak, from, Round(a) * 0.18f - Vector3.up, Round(a + b.U(-0.6f, 0.6f)), drop, drop * By(level, 40, 48, 70) * 0.01f, lit, 0.05f, 1f, level == Level.Whole);
        }
        l.tint = Color.white;
        return l.Done(0.5f);
    }

    static readonly Color BoulderLow = new(0.085f, 0.077f, 0.068f), BoulderHigh = new(0.2f, 0.184f, 0.16f), BoulderMoss = new(0.085f, 0.125f, 0.035f);

    static ForestShapes.Shape MossBoulder(int shape, Level level)
    {
        var b = new PlantBrush(71300 + shape * 59);
        for (int k = 0; k < By(level, 4, 3, 1); k++)
        {
            float a = k * 2.39996f + shape, s = k == 0 ? 0.5f : b.U(0.14f, 0.27f), out_ = k == 0 ? 0f : b.U(0.5f, 0.85f);
            var size = V(s * b.U(0.95f, 1.3f), s * (shape == 1 ? 1f : 0.74f), s * b.U(0.8f, 1.05f));
            var at = V(Mathf.Sin(a) * out_, size.y * 0.35f, Mathf.Cos(a) * out_);
            b.Stone(at, size, By(level, k == 0 ? 9 : 6, 6, 5), By(level, k == 0 ? 5 : 3, 3, 2), BoulderLow, BoulderHigh, 0.42f);
            if (k < 2) b.Lump(at + V(0.03f, size.y * 0.62f, -0.05f) , V(size.x * 0.74f, size.y * 0.36f, size.z * 0.74f), By(level, 7, 5, 4), 2, BoulderMoss * 0.7f, BoulderMoss, 0.5f, 0f, 0.6f);
        }
        return b.Done(0f);
    }

    static readonly Color PadDeep = new(0.05f, 0.105f, 0.035f), PadLit = new(0.13f, 0.21f, 0.06f), LilyWhite = new(0.8f, 0.78f, 0.7f), LilyHeart = new(0.75f, 0.55f, 0.12f);

    static ForestShapes.Shape WaterLily(int shape, Level level)
    {
        var b = new PlantBrush(70900 + shape * 53);
        int pads = By(level, 9, 7, 4);
        for (int k = 0; k < pads; k++)
        {
            float a = k * 2.39996f + shape, out_ = 0.95f * Mathf.Sqrt((k + 0.4f) / pads), r = b.U(0.15f, 0.26f) * By(level, 100, 105, 145) * 0.01f;
            b.Fan(V(Mathf.Sin(a) * out_, 0.004f * (k % 4), Mathf.Cos(a) * out_), V(b.U(-0.05f, 0.05f), 1f, b.U(-0.05f, 0.05f)), r, By(level, 9, 6, 5), PadDeep, Color.Lerp(PadDeep, PadLit, b.U(0.5f, 1f)), 0f, 0f, 0.96f);
        }
        for (int k = 0; k < (shape == 2 ? 0 : By(level, 2, 2, 1)); k++)
        {
            float a = k * 2.8f + 1f + shape, out_ = 0.3f + 0.35f * k;
            var at = V(Mathf.Sin(a) * out_, 0.05f, Mathf.Cos(a) * out_);
            b.Fan(at, Vector3.up, 0.11f, By(level, 9, 6, 4), LilyHeart, LilyWhite, 0.55f, 0f, 0.55f);
            if (level == Level.Whole) b.Fan(at + V(0f, 0.015f, 0f), V(0.1f, 1f, 0.1f), 0.075f, 7, LilyHeart, LilyWhite, 0.9f, 0f, 0.6f);
        }
        return b.Done(0f);
    }

    static void Leafy(PlantBrush b, Vector3 at, float r, Level level, Color deep, Color lit)
    {
        var size = V(r, r * 0.75f, r);
        b.Lump(at, size * (level == Level.Far ? 1.05f : 0.72f), By(level, 6, 5, 5), By(level, 3, 2, 2), deep * 0.8f, Color.Lerp(deep, lit, 0.65f), 0.4f, 0.2f, 0.45f);
        if (level != Level.Far) b.Leaves(at, size, By(level, 48, 16, 0), By(level, 40, 80, 0) * 0.01f, By(level, 24, 50, 0) * 0.01f, deep, lit, 0.25f);
    }

    static ForestShapes.Shape Alder(int shape, Level level)
    {
        var b = new PlantBrush(70100 + shape * 43);
        float high = AlderHigh(shape);
        int stems = shape == 1 ? 3 : 2, tiers = By(level, 6, 5, 3);
        for (int s = 0; s < stems; s++)
        {
            float a = s * 2f * Mathf.PI / stems + shape, tall = high * (s == 0 ? 1f : b.U(0.72f, 0.9f)), lean = b.U(0.6f, 1.1f);
            Vector3 foot = Round(a) * 0.12f - V(0f, 0.3f, 0f), top = Round(a) * lean + V(0f, tall * 0.96f, 0f);
            b.Stem(foot, top, 0.17f, RiverBark);
            for (int k = 0; k < tiers; k++)
            {
                float t = k / (tiers - 1f), r = Mathf.Lerp(1.75f, 0.6f, t * t) * b.U(0.85f, 1.12f);
                Leafy(b, Vector3.Lerp(foot, top, Mathf.Lerp(0.35f, 0.98f, t)) + Round(k * 2.39996f + s) * r * 0.5f, r, level, AlderDeep, AlderLit);
            }
        }
        return b.Done(0.35f);
    }

    static ForestShapes.Shape Willow(int shape, Level level)
    {
        var b = new PlantBrush(70500 + shape * 47);
        var fork = V(0.5f + 0.5f * shape, 2.3f, 0.1f);
        b.Stem(V(0f, -0.4f, 0f), fork, 0.45f, RiverBark);
        int limbs = shape == 1 ? 6 : 5;
        for (int k = 0; k < limbs + 2; k++)
        {
            bool limb = k < limbs;
            float a = k * 2f * Mathf.PI / limbs;
            var at = fork + Round(a) * (limb ? b.U(2.1f, 3.1f) : 0.8f) + V(0f, limb ? b.U(1.7f, 2.8f) : 3.9f, 0f);
            if (level != Level.Far && limb) b.Stem(fork, at, 0.12f, RiverBarkTop);
            Leafy(b, at, b.U(1.5f, 1.95f), level, WillowDeep, WillowLit);
        }
        return b.Done(0.5f);
    }
}
