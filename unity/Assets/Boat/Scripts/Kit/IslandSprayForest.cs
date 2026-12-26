using UnityEngine;
using static IslandPlantPalette;

// The pictures of the high forest island's leaf sheet (IslandSprayPaint, LeafSheet.Forest): a spruce's bough seen from above, a stem with side twigs on both sides, every twig a comb of short needles, bright at its young ends, with air between the twigs; the underwood's sprays; and one tile of three barks beside each other, the tall grey tree's rifts with lichen on them, the conifers' red-brown scales, the aspen's pale skin with its dark scars.
public static partial class IslandSprayPaint
{
    static void Needled(IslandSprayCanvas p, Vector2 from, float way, float length, float needle, float lit, float thick)
    {
        const float Step = 4.6f;
        int joints = Mathf.Max(2, Mathf.RoundToInt(length / Step));
        float bend = p.U(-0.22f, 0.22f);
        var at = from;
        for (int j = 0; j < joints; j++)
        {
            float t = (j + 1f) / joints, a = way + bend * t;
            var next = at + IslandSprayCanvas.Way(a) * Step;
            if (next.y > T * 0.985f || next.y < T * 0.02f || Mathf.Abs(next.x / T - 0.5f) > IslandLeaves.HalfAt(LeafPicture.SpruceBough, next.y / T) - 0.012f) return;
            p.Twig(at, next, thick * (1.1f - 0.6f * t), thick * (1.05f - 0.6f * t), SpruceTwig);
            at = next;
            var tone = Color.Lerp(SpruceDeep, SpruceLit, Mathf.Clamp01(lit * p.U(0.65f, 1.2f) + 0.3f * t));
            if (t > 0.74f) tone = Color.Lerp(tone, SpruceFresh, (t - 0.74f) * 2.2f * p.U(0.5f, 1f));
            foreach (float s in new[] { -1f, 1f })
            {
                float l = needle * p.U(0.8f, 1.12f) * (1f - 0.35f * t), b = a + s * p.U(0.62f, 0.98f);
                p.Twig(at, at + IslandSprayCanvas.Way(b) * l, 1.9f, 0.8f, tone * (s > 0f ? 1.1f : 0.86f));
            }
        }
        p.Twig(at, at + IslandSprayCanvas.Way(way + bend) * (needle * 0.8f), 1.9f, 0.8f, Color.Lerp(SpruceLit, SpruceFresh, lit));
    }

    static void SpruceBough(IslandSprayCanvas p)
    {
        const int Pairs = 13;
        for (int layer = 0; layer < 2; layer++)
        {
            for (int k = 0; k < Pairs; k++)
            {
                float t = (k + 0.5f * layer) / Pairs, y = 0.03f + 0.84f * t;
                foreach (float s in new[] { -1f, 1f })
                {
                    if (layer == 0 && p.U() < 0.3f) continue;
                    float a = Up - s * (1.12f - 0.42f * t + p.U(-0.13f, 0.13f)), room = (IslandLeaves.HalfAt(LeafPicture.SpruceBough, Mathf.Min(1f, y + 0.12f)) - 0.02f) * T / Mathf.Max(0.35f, Mathf.Abs(Mathf.Cos(a)));
                    float run = Mathf.Min(room, T * 0.5f) * p.U(0.72f, 1.02f) * (layer == 0 ? 0.8f : 1f), lit = layer == 0 ? 0.08f : 0.42f;
                    var foot = new Vector2(0.5f, y) * T;
                    Vector2 On(float u) => foot + IslandSprayCanvas.Way(a) * (run * u);
                    foreach (float u in new[] { 0.34f, 0.6f })
                        foreach (float q in new[] { -1f, 1f }) Needled(p, On(u), a + q * p.U(0.6f, 0.85f), run * (0.42f - 0.32f * u) * p.U(0.8f, 1.15f), 13f, lit * 0.85f, 1.5f);
                    Needled(p, foot, a, run, 16f, lit, 2.4f);
                }
            }
        }
        Needled(p, new Vector2(0.5f, 0.02f) * T, Up, T * 0.93f, 17f, 0.4f, 5f);
    }

    static void Underwood(IslandSprayCanvas p)
    {
        const int Stems = 13;
        for (int k = 0; k < Stems; k++)
        {
            float layer = k / (Stems - 1f), fan = Mathf.Sin(k * 2.39996f), way = Up - fan * 0.72f, bend = p.U(-0.3f, 0.3f) - 0.3f * fan, length = T * p.U(0.66f, 0.95f) * (1f - 0.2f * fan * fan) * (1f - 0.24f * layer);
            var at = new Vector2(0.5f + fan * 0.16f, 0.02f) * T;
            const int Joints = 8;
            for (int j = 0; j < Joints; j++)
            {
                float u = (j + 1f) / Joints, a = way + bend * u;
                var next = at + IslandSprayCanvas.Way(a) * (length / Joints);
                if (next.y > T * 0.9f || Mathf.Abs(next.x / T - 0.5f) > 0.39f) break;
                p.Twig(at, next, 3f - 1.6f * u, 2.8f - 1.6f * u, TallTwig);
                at = next;
                if (j == 0) continue;
                foreach (float s in new[] { -1f, 1f })
                    p.Leaf(at, a + s * p.U(0.45f, 1.15f), p.U(44f, 60f) * (1.1f - 0.3f * u), p.U(13f, 18f) * (1.1f - 0.3f * u), Color.Lerp(UnderwoodDeep, UnderwoodLit, Mathf.Clamp01(0.08f + 0.5f * layer + 0.4f * u * p.U(0.5f, 1.2f))), UnderwoodLit * 1.2f, 0.75f, 0.28f, 0.08f);
            }
        }
    }

    static void ForestBarks(IslandSprayCanvas p)
    {
        p.Bark(0f, 0.5f, Strip(0f, 0.49f, (u, v) =>
        {
            float sway = 0.035f * Round(u, v, 4f, 4f, 101) + 0.014f * Round(u, v, 11f, 13f, 102);
            float rift = Mathf.Clamp01(Ridge(u, v, 15f, 2.6f, sway, 103) * 2.2f), small = Mathf.Clamp01(Ridge(u, v, 34f, 9f, sway, 106) * 2.6f), grain = Round(u, v, 70f, 60f, 104), stain = 0.5f + 0.5f * Round(u, v, 3f, 3f, 105), lichen = Mathf.Clamp01(Round(u, v, 7f, 8f, 107) * 5f - 1.7f), green = Mathf.Clamp01(Round(u, v, 4f, 3f, 108) * 2.4f - 0.7f);
            var c = Color.Lerp(TallBarkLow, TallBarkTop * (0.62f + 0.3f * stain + 0.16f * small), 0.12f + 0.88f * rift * (0.7f + 0.3f * small)) * (0.92f + 0.14f * grain);
            c = Color.Lerp(c, TallBarkTop * 1.45f, lichen * 0.42f * rift);
            return Color.Lerp(c, TrunkMoss * (0.5f + 0.5f * rift), green * 0.5f);
        }));
        p.Bark(0.5f, 0.75f, Strip(0.51f, 0.74f, (u, v) =>
        {
            var (edge, own) = Plates(Mathf.Repeat(u + 0.03f * Round(u, v, 5f, 6f, 124), 1f), v + 0.03f * Round(u, v, 9f, 4f, 125), 11, 15, 121);
            float scale = Mathf.Clamp01(0.25f + edge * 2.2f), grain = Round(u, v, 60f, 80f, 122), stain = 0.5f + 0.5f * Round(u, v, 4f, 3f, 123);
            return Color.Lerp(FirBarkLow, FirBarkTop * (0.6f + 0.26f * own + 0.3f * stain), 0.34f + 0.66f * scale) * (0.9f + 0.16f * grain);
        }));
        p.Bark(0.75f, 1f, Strip(0.76f, 1f, (u, v) =>
        {
            float line = 0f;
            for (int k = 0; k < 11; k++)
            {
                float at = Hash(k, 3, 131), y = Hash(k, 5, 131), half = 0.05f + 0.15f * Hash(k, 7, 131), du = Mathf.Abs(Mathf.Repeat(u - at + 0.5f, 1f) - 0.5f), thick = 0.005f + 0.014f * Hash(k, 9, 131);
                line = Mathf.Max(line, Mathf.Clamp01(1.4f - Mathf.Abs(v - y - 0.006f * Mathf.Sin(du * 40f)) / thick) * Mathf.Clamp01((half - du) * 26f));
            }
            var c = PaleBark * (0.82f + 0.16f * Round(u, v, 5f, 5f, 132) + 0.08f * Round(u, v, 40f, 50f, 133));
            return Color.Lerp(c, PaleBarkScar, line * 0.92f);
        }));
    }
}
