using UnityEngine;
using static IslandPlantPalette;

// What is low and thin at home cut from the leaves' sheets (#1709, -cut-leaves): the spider lily's arching leaves and its heads of thin white flowers, orchids on their stems, the creepers that hang from the great trees; and the beach's own, each a unit across as PlantShapes gives them: morning glory creeping over the sand, a tuft of sea grass, stranded weed.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape CutLily(int shape, Level level)
    {
        var b = new PlantBrush(21300 + shape * 47);
        int leaves = By(level, 10, 7, 5);
        for (int k = 0; k < leaves; k++)
        {
            float from = 0.004f + 0.166f * (int)(b.U() * 2.99f), to = from + 0.158f, up = Mathf.Lerp(1.3f, 0.6f, (k + 0.5f) / leaves);
            if (b.U() < 0.5f) (from, to) = (to, from);
            b.cut.Strip(LeafSpray.Lily, from, to, PlantBrush.Way(k * 2.4f, 0f) * 0.02f - V(0f, 0.05f, 0f), PlantBrush.Way(k * 2.39996f + shape, up), b.U(0.55f, 0.8f), 0.085f, b.U(0.45f, 0.75f), By(level, 2, 1, 1), 0.2f, Mathf.Lerp(1f, 0.6f, (float)k / leaves), 0.5f);
            b.Lay(LeafSpray.Lily, Toned(b, Color.white), 0.35f);
        }
        int stalks = shape == 0 ? 2 : 3;
        for (int s = 0; s < stalks; s++)
        {
            float a = s * 2.4f + 1f, high = b.U(0.5f, 0.68f), wide = 0.36f;
            var top = V(Mathf.Sin(a) * 0.2f, high, Mathf.Cos(a) * 0.2f);
            b.Stem(V(0f, 0f, 0f), top, By(level, 8, 10, 14) * 0.001f, LilyLit * 0.8f, 0.8f, 0.2f);
            int cards = By(level, 3, 2, 1);
            for (int c = 0; c < cards; c++)
            {
                float turn = a + c * Mathf.PI / cards + 0.4f, low = c % 2 == 0 ? 0f : 0.5f;
                var side = V(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * wide;
                b.cut.Card(LeafSpray.Lily, new Vector4(0.505f, low + 0.003f, 0.49f, 0.494f), top - V(0f, 0.47f * wide, 0f), side, V(Mathf.Sin(a) * 0.1f, 1f, Mathf.Cos(a) * 0.1f) * wide, V(Mathf.Sin(turn) * 0.4f, 1f, Mathf.Cos(turn) * 0.4f), 1f, 0.6f);
            }
            b.Lay(LeafSpray.Lily, Toned(b, Color.white), 0.4f);
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape CutOrchid(int shape, Level level)
    {
        var b = new PlantBrush(23300 + shape * 71);
        for (int k = 0; k < By(level, 6, 4, 2); k++)
        {
            float from = 0.004f + 0.166f * (k % 3), to = from + 0.158f;
            b.cut.Strip(LeafSpray.Lily, from, to, V(0f, -0.02f, 0f), PlantBrush.Way(k * 2.4f + shape, b.U(0.55f, 1.05f)), b.U(0.32f, 0.45f), 0.085f, 0.6f, By(level, 3, 1, 1), 0.2f, 0.8f, 0.4f);
            b.Lay(LeafSpray.Lily, Toned(b, new Color(0.62f, 0.75f, 0.6f)), 0.3f);
        }
        float at = shape == 0 ? 0.005f : 0.505f;
        for (int s = 0; s < By(level, 3, 2, 2); s++)
        {
            float turn = s * 2.1f + shape, high = b.U(0.58f, 0.8f);
            var side = V(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * (high * 0.5f * (b.U() < 0.5f ? 1f : -1f));
            b.cut.Card(LeafSpray.OrchidSpray, new Vector4(at, 0.003f, 0.49f, 0.994f), V(0f, -0.01f, 0f), side, V(Mathf.Sin(turn) * 0.22f, 1f, -Mathf.Cos(turn) * 0.22f) * high, V(0.3f * Mathf.Sin(turn), 1f, 0.3f * Mathf.Cos(turn)), 1f, 0.7f);
            b.Lay(LeafSpray.OrchidSpray, Toned(b, Color.white), 0.4f);
        }
        return b.Done(0.3f);
    }

    static void Creeper(PlantBrush b, Vector3 from, float drop)
    {
        int parts = Mathf.CeilToInt(drop / 1.15f);
        float swing = b.U(-0.4f, 0.4f), aside = b.U(-0.4f, 0.4f);
        Vector3 On(float t) => from + V(swing * t * t, -drop * t, aside * t * t);
        for (int k = 0; k < parts; k++)
        {
            float t = k / (float)parts, turn = b.U() * 6.28f, wide = Mathf.Lerp(0.3f, 0.13f, t) * b.U(0.7f, 1.2f);
            var down = (On(t + 1f / parts) - On(t)) * 1.12f;
            float low = b.U(0.1f, 0.3f);
            b.cut.Card(LeafSpray.GreatLeaf, new Vector4(b.U(0.24f, 0.5f), low, 0.24f, 0.62f), On(t), V(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * wide, down, V(0f, 0.7f, 0f) + V(Mathf.Sin(turn), 0f, Mathf.Cos(turn)) * 0.6f, 0.45f, 0.8f);
            b.Lay(LeafSpray.GreatLeaf, Toned(b, new Color(0.72f, 0.8f, 0.6f)), 0.6f);
        }
    }

    public static ForestShapes.Shape CutGlory(bool open)
    {
        var b = new PlantBrush(6300);
        const int Lengths = 4, Parts = 3;
        for (int k = 0; k < Lengths; k++)
        {
            int quarter = (open && k % 2 == 0 ? 0 : 2) + k / 2 % 2;
            float u = quarter % 2 * 0.5f + 0.004f, v = quarter / 2 * 0.5f + 0.004f, z = (float)k / Lengths, wide = Mathf.Lerp(1f, 0.62f, z), aside = 0.05f * Mathf.Sin(k * 2.1f);
            bool turned = b.U() < 0.5f;
            for (int i = 0; i < Parts; i++)
            {
                float from = i / (float)Parts;
                float Up(float x, float t) => 0.15f - 1.7f * Mathf.Pow(Mathf.Clamp01((z + t / Lengths - 0.75f) / 0.25f), 2f) + 0.45f * Mathf.Abs(Mathf.Sin(x * 5f + k * 1.9f + t * 4f)) * (i % 2 == 0 ? 1f : 0.55f);
                var foot = V(aside, Up(0f, from), z + (from - 0.06f) / Lengths);
                b.cut.Card(LeafSpray.Glory, new Vector4(turned ? u + 0.492f : u, v + 0.492f * from, turned ? -0.492f : 0.492f, 0.492f / Parts), foot, V(wide, 0.5f * (b.U() - 0.5f), 0f), V(0f, Up(0f, from + 1f / Parts) - Up(0f, from), 1.12f / Lengths / Parts), V(b.U(-0.2f, 0.2f), 1f, b.U(-0.2f, 0.2f)), 0.95f, 0.1f);
                b.Lay(LeafSpray.Glory, Toned(b, Color.white), 0.05f);
            }
        }
        return b.Done(0f);
    }

    public static ForestShapes.Shape CutSeaTuft()
    {
        var b = new PlantBrush(6700);
        for (int k = 0; k < 4; k++)
        {
            float a = k * 0.785f + 0.2f, at = k % 2 == 0 ? 0.005f : 0.505f, wide = 1.05f;
            var side = V(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide;
            b.cut.Card(LeafSpray.SeaTuft, new Vector4(at, 0.003f, 0.49f, 0.994f), V(Mathf.Sin(a) * 0.05f, -0.02f, Mathf.Cos(a) * 0.05f), side, V(Mathf.Sin(a) * 0.22f * (k % 2 == 0 ? 1f : -1f), b.U(0.82f, 1f), Mathf.Cos(a) * 0.22f * (k % 2 == 0 ? 1f : -1f)), V(0f, 1f, 0f), 0.95f, 0.6f);
            b.Lay(LeafSpray.SeaTuft, Toned(b, Color.white), 0.3f);
        }
        return b.Done(0.3f);
    }

    public static ForestShapes.Shape CutWeed()
    {
        var b = new PlantBrush(6900);
        for (int k = 0; k < 3; k++)
        {
            b.cut.Card(LeafSpray.StrandedWeed, new Vector4(k % 2 * 0.5f + 0.004f, k / 2 * 0.5f + 0.004f, 0.492f, 0.492f), V(b.U(-0.16f, 0.16f), 0.5f + 0.35f * k, -0.52f + 0.24f * k), V(1.05f, 0.4f, 0f), V(0.1f, -0.3f, 0.62f), Vector3.up, 1f, 0f);
            b.Lay(LeafSpray.StrandedWeed, Toned(b, Color.white), 0f);
        }
        return b.Done(0f);
    }
}
