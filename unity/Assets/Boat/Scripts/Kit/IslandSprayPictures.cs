using UnityEngine;
using static IslandPlantPalette;
using static StrangePalette;

// How each picture of the other islands' leaf sheets is made (#1709, IslandSprayPaint): its foot at the middle of the lower edge, its tip up, inside the outline IslandLeaves.HalfAt gives it, the dark and the far laid first and the lit over them.
public static partial class IslandSprayPaint
{
    static Vector2 Way(float a) => IslandSprayCanvas.Way(a);

    static void Tuft(IslandSprayCanvas p, Vector2 at, float way, float r, float lit) => Tuft(p, at, way, r, lit, PineDeep, PineLit, PineBarkTop);

    static void Tuft(IslandSprayCanvas p, Vector2 at, float way, float r, float lit, Color deep, Color light, Color bud)
    {
        int needles = 21;
        for (int i = 0; i < needles; i++)
        {
            float fan = (i + 0.5f) / needles * 2f - 1f, a = way + fan * 1.75f + p.U(-0.12f, 0.12f), l = r * p.U(0.75f, 1.08f) * (1f - 0.22f * fan * fan);
            var tip = at + Way(a) * l;
            p.Twig(at + Way(a) * (r * 0.12f), tip, 1.9f, 0.9f, Color.Lerp(deep * 0.72f, light, Mathf.Clamp01(lit * p.U(0.72f, 1.2f) + 0.12f * Mathf.Sin(a))));
        }
        p.Dab(at, 2.6f, 4.4f, way, bud * (0.35f + 0.4f * lit));
    }

    static void PineCloud(IslandSprayCanvas p)
    {
        var foot = new Vector2(0.5f, 0.05f) * T;
        for (int k = 0; k < 7; k++)
        {
            float fan = k / 3f - 1f;
            Vector2 mid = foot + new Vector2(fan * 0.2f, 0.17f + 0.06f * p.U()) * T, end = foot + new Vector2(fan * 0.4f, 0.24f + 0.34f * (1f - fan * fan) + 0.05f * p.U()) * T;
            p.Twig(foot, mid, 4.4f, 3f, PineBarkLow * 0.7f);
            p.Twig(mid, end, 3f, 1.4f, PineBarkLow * 0.7f);
        }
        const int Tufts = 250;
        for (int k = 0; k < Tufts; k++)
        {
            float t = (k + 0.5f) / Tufts, x = Mathf.Repeat(k * 0.61803f + p.U(-0.06f, 0.06f), 1f) * 2f - 1f;
            float roof = 0.3f + 0.58f * Mathf.Sqrt(Mathf.Max(0f, 1f - x * x * 0.92f)) + 0.05f * Mathf.Sin(x * 9f + 1f), floor = 0.13f + 0.13f * Mathf.Abs(x) + 0.035f * Mathf.Sin(x * 13f);
            float v = Mathf.Lerp(floor, roof, Mathf.Clamp01(t * 0.92f + p.U(-0.16f, 0.12f))), lift = Mathf.InverseLerp(floor, roof, v);
            if (Mathf.Sin(x * 11f + v * 23f) * Mathf.Sin(v * 17f - x * 7f) > 0.5f) continue;
            float half = IslandLeaves.HalfAt(LeafPicture.PineCloud, v) - 0.055f;
            var at = new Vector2(0.5f + x * Mathf.Min(half, 0.45f), Mathf.Min(v, 0.93f)) * T;
            Tuft(p, at, Up - x * 0.9f + p.U(-0.35f, 0.35f), p.U(23f, 31f), 0.08f + 0.84f * lift * lift + 0.06f * t);
        }
    }

    static void PineBough(IslandSprayCanvas p) => PineBough(p, PineDeep, PineLit, PineBarkTop, PineBarkLow * 0.7f);

    static void PineBough(IslandSprayCanvas p, Color deep, Color light, Color bud, Color twig)
    {
        var foot = new Vector2(0.5f, 0.02f) * T;
        for (int layer = 0; layer < 2; layer++)
            for (int k = 0; k < 8; k++)
            {
                float fan = (k + 0.5f * layer) / 7f * 2f - 1f, way = Up - fan * 0.95f, length = T * (0.9f - 0.26f * fan * fan) * (layer == 0 ? 0.8f : 0.97f), bend = -fan * 0.25f + p.U(-0.2f, 0.2f);
                var at = foot;
                const int Joints = 11;
                for (int j = 0; j < Joints; j++)
                {
                    float t = (j + 1f) / Joints, a = way + bend * t;
                    var next = at + Way(a) * (length / Joints);
                    if (next.y > T * 0.95f || Mathf.Abs(next.x / T - 0.5f) > IslandLeaves.HalfAt(LeafPicture.PineBough, next.y / T) - 0.045f) break;
                    p.Twig(at, next, 3.2f - 2f * t, 3f - 2f * t, twig);
                    at = next;
                    if (t < 0.2f) continue;
                    float lit = 0.18f + 0.4f * layer + 0.24f * t;
                    foreach (float s in new[] { -1f, 1f }) Tuft(p, at + Way(a + s * 1.1f) * p.U(8f, 20f), a + s * p.U(0.5f, 1f), p.U(21f, 29f), lit * p.U(0.8f, 1.1f), deep, light, bud);
                    if (j == Joints - 1) Tuft(p, at, a, 30f, lit + 0.1f, deep, light, bud);
                }
            }
    }

    static void Heather(IslandSprayCanvas p)
    {
        const int Stems = 78;
        for (int k = 0; k < Stems; k++)
        {
            float t = k / (Stems - 1f), fan = Mathf.Sin(k * 2.39996f) * p.U(0.4f, 1f), high = Mathf.Lerp(0.94f, 0.4f, t) * p.U(0.82f, 1.03f) * (1f - 0.18f * fan * fan);
            var at = new Vector2(0.5f + fan * 0.39f, 0.02f) * T;
            float way = Up - fan * 0.22f + p.U(-0.1f, 0.1f), bend = p.U(-0.3f, 0.3f), length = high * T * 0.96f;
            const int Parts = 20;
            var bloom = p.U() < 0.16f ? HeatherTouchA * 0.9f : Color.Lerp(HeatherDeep, HeatherLit, p.U(0.35f, 1f)) * 1.1f;
            float lit = 0.8f + 0.42f * t, from = p.U(0.4f, 0.56f);
            for (int j = 0; j < Parts; j++)
            {
                float u = (j + 1f) / Parts, a = way + bend * u;
                var next = at + Way(a) * (length / Parts);
                if (Mathf.Abs(next.x / T - 0.5f) > 0.46f) break;
                p.Twig(at, next, 2f - 1.1f * u, 1.9f - 1.1f * u, HeatherStem * (0.7f * lit));
                foreach (float s in new[] { -1f, 1f })
                {
                    float b = a + s * p.U(0.6f, 1.1f);
                    if (u < from) p.Twig(next, next + Way(b) * p.U(10f, 17f), 1.9f, 1f, Color.Lerp(HeatherStem, HeatherTouchA, p.U(0f, 0.6f)) * (lit * (0.55f + 0.5f * u)));
                    else p.Dab(next + Way(b) * p.U(3.5f, 8f), 4.4f * (1.25f - 0.6f * u), 6.4f * (1.25f - 0.6f * u), b, bloom * (lit * p.U(0.8f, 1.15f) * (0.72f + 0.36f * u)));
                }
                at = next;
            }
        }
    }

    static void Cotton(IslandSprayCanvas p)
    {
        for (int y = 0; y < T; y++)
            for (int x = Mathf.RoundToInt(0.775f * T); x < T; x++) p.tile[y * T + x] = new Color(CottonGrassLow.r, CottonGrassLow.g, CottonGrassLow.b, 0f);
        for (int k = 0; k < 7; k++) p.Twig(new Vector2(0.89f + p.U(-0.03f, 0.03f), 0.01f) * T, new Vector2(0.89f + p.U(-0.08f, 0.08f), p.U(0.35f, 0.62f)) * T, 2.6f, 0.9f, CottonGrassLow * p.U(0.7f, 1.2f));
        foreach (var (x, y) in new[] { (0.845f, 0.72f), (0.93f, 0.8f), (0.885f, 0.9f) })
        {
            var at = new Vector2(x, y) * T;
            p.Twig(new Vector2(0.89f, 0.01f) * T, at, 2.6f, 1.8f, CottonGrassLow);
            p.Dab(at, 17f, 21f, 1.4f, CottonGrassWhite * 0.95f);
            for (int k = 0; k < 60; k++)
            {
                float a = p.U(0f, 6.28f), r = 20f * Mathf.Sqrt(p.U());
                var from = at + new Vector2(Mathf.Cos(a) * r * 0.8f, Mathf.Sin(a) * r);
                p.Twig(from, from + Way(a - 0.5f) * 9f + Vector2.down * 5f, 1.8f, 0.7f, CottonGrassWhite * (0.88f + 0.1f * Mathf.Sin(a) + 0.06f * p.U()));
            }
        }
    }

    static void Bilberry(IslandSprayCanvas p)
    {
        const int Stems = 20;
        for (int k = 0; k < Stems; k++)
        {
            float layer = k / (Stems - 1f), fan = Mathf.Sin(k * 2.39996f), way = Up - fan * 0.75f, bend = p.U(-0.35f, 0.35f), length = T * p.U(0.62f, 0.93f) * (1f - 0.22f * fan * fan) * (1f - 0.2f * layer);
            var at = new Vector2(0.5f + fan * 0.24f, 0.02f) * T;
            for (int j = 0; j < 9; j++)
            {
                float u = (j + 1f) / 9f, a = way + bend * u;
                var next = at + Way(a) * (length / 9f);
                if (Mathf.Abs(next.x / T - 0.5f) > 0.44f) break;
                p.Twig(at, next, 2.4f, 2f, BilberryDeep * 0.8f);
                at = next;
                if (j == 0) continue;
                foreach (float s in new[] { -1f, 1f })
                {
                    var c = p.U() < 0.04f ? BilberryRed : Color.Lerp(BilberryDeep, BilberryLit, Mathf.Clamp01(0.1f + 0.5f * layer + 0.35f * u * p.U(0.6f, 1.2f)));
                    p.Leaf(at, a + s * p.U(0.5f, 1.2f), p.U(26f, 38f), p.U(9f, 12f), c, BilberryLit, 0.85f, 0.15f);
                }
                if (p.U() < 0.16f) p.Dab(at + Way(a - 1.6f) * 9f, 6f, 6f, 0f, BilberryBerry * 1.3f);
            }
        }
    }

    static void Creeper(IslandSprayCanvas p, Color deep, Color mid, Color lit)
    {
        const int Runs = 15;
        for (int k = 0; k < Runs; k++)
        {
            float layer = k / (Runs - 1f), x = 0.5f + 0.4f * Mathf.Sin(k * 2.39996f), length = T * p.U(0.5f, 0.95f) * (1f - 0.55f * Mathf.Abs(x - 0.5f)), way = Up + p.U(-0.2f, 0.2f), wave = p.U(0f, 6f);
            var at = new Vector2(x, 0.03f) * T;
            int parts = Mathf.RoundToInt(length / 19f);
            for (int j = 0; j < parts; j++)
            {
                float u = (j + 1f) / parts, a = way + 0.35f * Mathf.Sin(u * 5f + wave);
                var next = at + Way(a) * 19f;
                if (next.y > T * 0.94f || Mathf.Abs(next.x / T - 0.5f) > 0.45f) break;
                p.Twig(at, next, 2.2f, 1.9f, deep * 0.9f);
                at = next;
                foreach (float s in new[] { -1f, 1f }) p.Leaf(at, a + s * p.U(0.6f, 1.5f), p.U(24f, 40f) * (1.1f - 0.35f * u), p.U(9f, 14f) * (1.1f - 0.35f * u), Color.Lerp(Color.Lerp(deep, mid, p.U(0.2f, 1f)), lit, 0.6f * layer * p.U()), lit, 0.62f, 0.18f, 0.05f);
            }
        }
    }

    static void Frond(IslandSprayCanvas p, Color deep, Color lit, Color stem, int pairs, float half, bool bare)
    {
        var foot = new Vector2(0.5f, 0.01f) * T;
        float from = bare ? 0.2f : 0.07f, length = T * 0.97f, step = length * (1f - from) / pairs;
        var at = foot + new Vector2(0f, length * from);
        p.Twig(foot, at, 5f, 4.4f, stem);
        for (int j = 0; j < pairs; j++)
        {
            float t = (j + 0.5f) / pairs, way = Up + 0.05f * Mathf.Sin(j * 0.7f), reach = T * half * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.2f + 0.78f * t)), bare ? 0.75f : 0.6f);
            var next = at + Way(way) * step;
            foreach (float s in new[] { -1f, 1f })
            {
                float a = way + s * p.U(1.08f, 1.22f), droop = -s * p.U(0.05f, 0.25f);
                var tone = Color.Lerp(deep, lit, p.U(0.35f, 0.85f)) * (s > 0f ? 1.08f : 0.9f);
                int leaflets = Mathf.Max(2, Mathf.RoundToInt(reach / 8f));
                var on = at;
                for (int i = 0; i < leaflets; i++)
                {
                    float u = (i + 1f) / leaflets, b = a - droop * u, l = (0.46f * step + 2f) * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.22f + 0.72f * u)), 0.6f);
                    var past = on + Way(b) * (reach / leaflets);
                    foreach (float q in new[] { -1f, 1f }) p.Leaf(past, b + q * 1.05f, l, 3.6f, tone * (q > 0f ? 1.1f : 0.88f) * (0.86f + 0.24f * u), lit, 0.7f, 0f);
                    on = past;
                }
                p.Twig(at, on, 1.7f, 0.8f, Color.Lerp(stem, lit, 0.5f));
            }
            p.Twig(at, next, 4.2f - 3.2f * t, 4f - 3.2f * t, stem);
            at = next;
        }
    }

    static void Feather(IslandSprayCanvas p, Color deep, Color lit, Color rib)
    {
        const int Pairs = 34;
        for (int j = 0; j < Pairs; j++)
        {
            float t = (j + 0.5f) / Pairs, y = Mathf.Lerp(0.13f, 0.95f, t), reach = T * 0.4f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.16f + 0.8f * t)), 0.55f);
            foreach (float s in new[] { -1f, 1f })
            {
                float a = Up + s * (1.05f - 0.55f * t + p.U(-0.07f, 0.07f));
                float room = (IslandLeaves.HalfAt(LeafPicture.Nipa, Mathf.Min(1f, y + 0.12f)) + 0.02f) * T / Mathf.Max(0.3f, Mathf.Abs(Mathf.Cos(a)));
                p.Leaf(new Vector2(0.5f, y) * T, a, Mathf.Min(reach * p.U(0.86f, 1.08f), Mathf.Min(room, T * (0.985f - y) / Mathf.Max(0.05f, Mathf.Sin(a)))), 7.5f, Color.Lerp(deep, lit, p.U(0.25f, 0.8f)) * (s > 0f ? 1.1f : 0.86f), lit, 0.6f, 0f);
            }
        }
        p.Twig(new Vector2(0.5f, 0.01f) * T, new Vector2(0.5f, 0.97f) * T, 6f, 1.4f, rib);
    }

    static void Branch(IslandSprayCanvas p, Color deep, Color lit, Color fresh, Color bark, float length, float half, float thick, float hurt)
    {
        var foot = new Vector2(0.5f, 0.02f) * T;
        for (int layer = 0; layer < 3; layer++)
        {
            int shoots = 6 + layer;
            for (int k = 0; k < shoots; k++)
            {
                float fan = (k + 0.5f) / shoots * 2f - 1f + p.U(-0.1f, 0.1f), way = Up - fan * 0.85f, bend = -0.2f * fan + p.U(-0.4f, 0.4f), run = T * (0.93f - 0.2f * fan * fan) * (layer == 0 ? 0.95f : layer == 1 ? 0.84f : 0.66f);
                var at = foot;
                int joints = Mathf.RoundToInt(7f * Mathf.Sqrt(thick));
                for (int j = 0; j < joints; j++)
                {
                    float t = (j + 1f) / joints, a = way + bend * t;
                    var next = at + Way(a) * (run / joints);
                    if (next.y > T * 0.93f || Mathf.Abs(next.x / T - 0.5f) > IslandLeaves.HalfAt(LeafPicture.Canopy, next.y / T) - 0.02f - 0.8f * length / T) break;
                    p.Twig(at, next, 3.8f - 2.6f * t, 3.4f - 2.6f * t, bark * 0.8f);
                    at = next;
                    if (t < 0.16f) continue;
                    int leaves = thick > 1.5f ? 4 : 3;
                    for (int i = 0; i < leaves; i++)
                    {
                        float b = a + (i % 2 == 0 ? 1f : -1f) * p.U(0.3f, 1.35f);
                        var c = Color.Lerp(deep, lit, Mathf.Clamp01(0.08f + 0.26f * layer + 0.34f * t * p.U(0.5f, 1.3f)));
                        if (layer == 2 && p.U() < 0.14f) c = Color.Lerp(c, fresh, 0.7f);
                        float l = Mathf.Min(length * p.U(0.72f, 1.14f), Mathf.Max(length * 0.5f, T * 0.985f - at.y));
                        p.Leaf(at + Way(b) * 3f, b, l, half * p.U(0.82f, 1.12f), c, Color.Lerp(c, fresh, 0.5f), 0.8f, 0.24f, hurt * 0.4f);
                    }
                }
            }
        }
    }

    static void Hanging(IslandSprayCanvas p, Color deep, Color lit, Color twig, float length, float half)
    {
        for (int layer = 0; layer < 2; layer++)
        {
            var at = new Vector2(0.5f, 0.02f) * T;
            float way = Up + (layer == 0 ? 0.24f : -0.12f);
            const int Joints = 13;
            for (int j = 0; j < Joints; j++)
            {
                float t = (j + 1f) / Joints, a = way + 0.22f * Mathf.Sin(t * 5f + layer * 2f);
                var next = at + Way(a) * (0.9f * T / Joints);
                p.Twig(at, next, 4.6f - 3.6f * t, 4.3f - 3.6f * t, twig * 0.7f);
                at = next;
                float s = j % 2 == 0 ? 1f : -1f, run = T * p.U(0.24f, 0.46f) * (1.05f - 0.55f * t), b = a + s * p.U(0.7f, 1.05f);
                var on = at;
                int parts = Mathf.RoundToInt(run / 17f);
                for (int i = 0; i < parts; i++)
                {
                    float u = (i + 1f) / parts;
                    b += s * p.U(0f, 0.16f);
                    var past = on + Way(b) * 17f;
                    if (past.y < 0.05f * T || past.y > T * 0.95f || Mathf.Abs(past.x / T - 0.5f) > IslandLeaves.HalfAt(LeafPicture.Birch, past.y / T) - 0.045f) break;
                    p.Twig(on, past, 1.9f - u, 1.7f - u, twig * 0.7f);
                    on = past;
                    for (int q = 0; q < 3; q++) p.Leaf(on, b + p.U(-1.9f, 1.9f), length * p.U(0.8f, 1.2f), half * p.U(0.85f, 1.15f), Color.Lerp(deep, lit, Mathf.Clamp01(0.05f + 0.32f * layer + 0.5f * p.U())), lit, 0.62f, 0.15f);
                }
            }
        }
    }

    static void Blooms(IslandSprayCanvas p, int count, float r, float broad, Color petal, Color eye)
    {
        for (int k = 0; k < count; k++)
        {
            float v = 0.93f - 0.68f * Mathf.Pow((k + 0.5f) / count, 0.8f), half = Mathf.Min(0.43f, IslandLeaves.HalfAt(LeafPicture.Canopy, v)) - r / T - 0.01f;
            var at = new Vector2(0.5f + half * Mathf.Sin(k * 2.39996f + p.U(-0.5f, 0.5f)) * p.U(0.4f, 1f), Mathf.Min(v, 0.97f - r / T)) * T;
            if (p.tile[Mathf.Clamp((int)at.y, 0, T - 1) * T + Mathf.Clamp((int)at.x, 0, T - 1)].a < 0.5f) continue;
            p.Flower(at, r * p.U(0.82f, 1.1f), 5, broad, petal * p.U(0.82f, 1.08f), eye, p.U(0.62f, 1f));
        }
    }

    static void Spines(IslandSprayCanvas p, Color deep, Color lit)
    {
        for (int layer = 0; layer < 3; layer++)
            for (int k = 0; k < 12; k++)
            {
                float fan = (k + 0.5f * (layer % 2)) / 11f * 2f - 1f, way = Up - fan * 0.7f, run = T * (0.95f - 0.16f * fan * fan) * (1f - 0.16f * layer) * p.U(0.85f, 1f);
                var at = new Vector2(0.5f + 0.2f * fan, 0.02f) * T;
                for (int j = 0; j < 24; j++)
                {
                    float t = (j + 1f) / 24f, a = way + 0.12f * Mathf.Sin(j + k);
                    var next = at + Way(a) * (run / 24f);
                    if (next.y > T * 0.95f || Mathf.Abs(next.x / T - 0.5f) > 0.45f) break;
                    p.Twig(at, next, 2.2f, 2f, deep);
                    at = next;
                    foreach (float s in new[] { -1f, 0.2f, 1f }) p.Twig(at, at + Way(a + s * p.U(0.5f, 1.2f)) * p.U(14f, 25f), 2.1f, 0.7f, Color.Lerp(deep, lit, Mathf.Clamp01(0.1f + 0.28f * layer + 0.4f * p.U() * t)));
                }
            }
    }

    static void Lace(IslandSprayCanvas p)
    {
        void Grow(Vector2 at, float way, float thick, float length, int left)
        {
            for (int j = 0; j < 3; j++)
            {
                var next = at + Way(way) * (length / 3f);
                way += p.U(-0.16f, 0.16f);
                if (next.y > T * 0.96f || next.y < T * 0.05f || Mathf.Abs(next.x / T - 0.5f) > IslandLeaves.HalfAt(LeafPicture.SeaLace, next.y / T) - 0.02f) return;
                float tone = Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(thick / 7f)) * p.U(0.85f, 1.1f);
                p.Twig(at, next, thick, thick * 0.86f, new Color(tone, tone, tone));
                at = next;
                thick *= 0.93f;
                if (left > 0 && j < 2) Grow(at, way + (p.U() < 0.5f ? 1f : -1f) * p.U(0.5f, 0.95f), Mathf.Max(1.5f, thick * 0.62f), length * p.U(0.6f, 0.85f), left - 2);
            }
            if (left <= 0) return;
            foreach (float s in new[] { -1f, 1f }) Grow(at, way + s * p.U(0.16f, 0.5f), Mathf.Max(1.5f, thick * 0.74f), length * p.U(0.74f, 0.94f), left - 1);
        }
        p.Twig(new Vector2(0.5f, 0.01f) * T, new Vector2(0.5f, 0.09f) * T, 11f, 8f, new Color(0.5f, 0.5f, 0.5f));
        for (int k = 0; k < 7; k++) Grow(new Vector2(0.5f, 0.07f) * T, Up + (k - 3f) * 0.36f, 6.4f - 0.5f * Mathf.Abs(k - 3f), T * 0.23f, 5);
    }

    static void Pompoms(IslandSprayCanvas p)
    {
        for (int k = 0; k < 11; k++)
        {
            float v = p.U(0.36f, 0.88f), half = IslandLeaves.HalfAt(LeafPicture.Pompom, v) - 0.1f;
            var at = new Vector2(0.5f + half * Mathf.Sin(k * 2.39996f), v) * T;
            for (int i = 0; i < 46; i++)
            {
                float a = i * 2.39996f, r = p.U(17f, 31f);
                p.Twig(at + Way(a) * 3f, at + Way(a) * r, 1.8f, 1.2f, OhiaRed * p.U(0.7f, 1.1f));
                if (i % 4 == 0) p.Dab(at + Way(a) * r, 2.4f, 2.4f, 0f, HibiscusGold);
            }
        }
    }

    static void Open(IslandSprayCanvas p)
    {
        var at = new Vector2(0.5f, 0.5f) * T;
        p.Flower(at, 0.485f * T, 8, 0.3f, new Color(0.9f, 0.9f, 0.9f), new Color(0.42f, 0.36f, 0.32f));
        p.Flower(at, 0.4f * T, 8, 0.24f, Color.white, new Color(0.34f, 0.28f, 0.24f));
        for (int k = 0; k < 90; k++)
        {
            float a = k * 2.39996f, r = 54f * Mathf.Sqrt((k + 0.5f) / 90f);
            p.Dab(at + Way(a) * r, 5f, 5f, 0f, Color.Lerp(new Color(0.16f, 0.1f, 0.05f), new Color(0.95f, 0.72f, 0.2f), r / 54f) * p.U(0.8f, 1.1f));
        }
    }

    static void Parasol(IslandSprayCanvas p)
    {
        var foot = new Vector2(0.5f, 0.03f) * T;
        for (int k = 0; k < 7; k++)
        {
            float fan = k / 3f - 1f + p.U(-0.14f, 0.14f);
            Vector2 mid = foot + new Vector2(fan * p.U(0.1f, 0.26f), p.U(0.22f, 0.36f)) * T, end = foot + new Vector2(fan * 0.41f, 0.62f + 0.1f * (1f - fan * fan)) * T;
            p.Twig(foot, mid, 5f, 3.6f, AcaciaBark);
            p.Twig(mid, end, 3.6f, 1.6f, AcaciaBark);
        }
        const int Sprigs = 330;
        for (int k = 0; k < Sprigs; k++)
        {
            float t = (k + 0.5f) / Sprigs, x = Mathf.Sin(k * 2.39996f) * Mathf.Pow(p.U(), 0.35f), top = 0.66f + 0.2f * (1f - x * x) + 0.03f * Mathf.Sin(x * 11f), under = top - 0.26f * (1f - 0.55f * x * x);
            float v = Mathf.Lerp(under, top, Mathf.Clamp01(t + p.U(-0.2f, 0.12f))), half = IslandLeaves.HalfAt(LeafPicture.ThornFlat, v) - 0.05f;
            var at = new Vector2(0.5f + x * half, v) * T;
            float a = Up - x * 0.8f + p.U(-0.6f, 0.6f), lit = Mathf.InverseLerp(under, top, v);
            for (int i = 0; i < 6; i++)
                foreach (float s in new[] { -1f, 1f }) p.Leaf(at + Way(a) * (i * 4.4f), a + s * 1.05f, 10f, 2.6f, Color.Lerp(AcaciaCore * 0.7f, AcaciaLit, Mathf.Clamp01(lit * p.U(0.65f, 1.15f))), AcaciaLit, 0.8f, 0f);
        }
    }

    static void Lock(IslandSprayCanvas p)
    {
        const int Strands = 46, Joints = 16;
        for (int k = 0; k < Strands; k++)
        {
            float layer = k / (Strands - 1f), x = 0.5f + p.U(-0.4f, 0.4f), wave = p.U(0f, 6.28f), run = p.U(0.6f, 0.96f) * (1f - 0.5f * Mathf.Abs(x - 0.5f)), foot = p.U(0.01f, 0.12f), wide = p.U(4.5f, 9f);
            Vector2 At(float t) => new((0.5f + (x - 0.5f) * (1f - 0.25f * t) + 0.03f * Mathf.Sin(t * 5f + wave)) * T, (foot + (run - foot) * t) * T);
            for (int j = 0; j < Joints; j++)
            {
                float t = (j + 0.5f) / Joints;
                var c = Color.Lerp(Color.Lerp(HairDeep, HairMid, Mathf.Clamp01(0.75f * layer + 0.35f * t)), HairTip, k % 4 == 0 ? t * t * 0.8f : t * t * 0.2f);
                p.Twig(At(j / (float)Joints), At((j + 1f) / Joints), wide * (1.05f - 0.75f * t), wide * (1f - 0.75f * t), c * (0.55f + 0.45f * layer));
            }
        }
    }

    static void Climber(IslandSprayCanvas p)
    {
        foreach (float x in new[] { -0.07f, 0.06f })
        {
            Vector2 At(float t) => new((0.5f + x + 0.035f * Mathf.Sin(t * 2f * Mathf.PI + x * 30f) + 0.012f * Mathf.Sin(t * 6f * Mathf.PI)) * T, (1f - t) * T);
            const int Joints = 30;
            for (int j = 0; j < Joints; j++)
            {
                Vector2 from = At(j / (float)Joints), to = At((j + 1f) / Joints);
                float a = Mathf.Atan2(to.y - from.y, to.x - from.x);
                p.Twig(from, to, 2.8f, 2.8f, GiantVine * 0.75f);
                foreach (float s in new[] { -1f, 1f })
                    if (p.U() < 0.62f) p.Leaf(to, a + s * p.U(0.35f, 1.3f), p.U(26f, 44f), p.U(9f, 14f), Color.Lerp(GiantDeep, GiantVineLit, p.U(0.1f, 0.75f)), GiantVineLit, 0.6f, 0.2f, 0.08f);
            }
        }
    }

    static readonly Vector2[] heart = { new(0f, 0.76f), new(0.035f, 0.83f), new(0.075f, 0.915f), new(0.15f, 0.965f), new(0.24f, 0.955f), new(0.325f, 0.89f), new(0.385f, 0.78f), new(0.41f, 0.65f), new(0.39f, 0.51f), new(0.33f, 0.375f), new(0.24f, 0.245f), new(0.13f, 0.125f), new(0f, 0.02f) };

    static void HeartLeaf(IslandSprayCanvas p)
    {
        const float Middle = CutLeaves.TaroMiddle, Held = CutLeaves.TaroHeld;
        const int Fine = 4;
        var rim = new Vector2[(heart.Length - 1) * Fine];
        for (int i = 0; i < rim.Length; i++)
        {
            int k = i / Fine;
            Vector2 At(int j) => j < 0 ? new Vector2(-heart[1].x, heart[1].y) : j >= heart.Length ? new Vector2(-heart[^2].x, heart[^2].y) : heart[j];
            float t = i % Fine / (float)Fine;
            Vector2 a = At(k - 1), b = At(k), c = At(k + 1), d = At(k + 2), q = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
            rim[i] = new Vector2(Mathf.Max(0f, q.x * (1f + 0.02f * Mathf.Sin(i * 0.8f))), q.y);
        }
        var tip = heart[^1];
        p.Paint(0, Mathf.RoundToInt(0.93f * T), (x, y) =>
        {
            float u = x / T - Middle, v = y / T, half = Mathf.Abs(u), near = 9f;
            bool inside = false;
            for (int i = 0; i < rim.Length; i++)
            {
                Vector2 a = rim[i], b = i + 1 < rim.Length ? rim[i + 1] : tip, e = b - a, w = new Vector2(half, v) - a;
                near = Mathf.Min(near, (w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Mathf.Max(1e-9f, e.sqrMagnitude))).sqrMagnitude);
                if (a.y > v != b.y > v && half < (b.x - a.x) * (v - a.y) / (b.y - a.y) + a.x) inside = !inside;
            }
            float outside = Mathf.Sqrt(near) * T * (inside ? -1f : 1f), side = u > 0f ? 1f : -1f, along = Held - v;
            float ribs = Mathf.Repeat((along + half * 0.62f - half * half * 0.55f + (side > 0f ? 0.026f : 0f) + 0.012f * p.Rough(u * 6f, v * 6f, 3)) / 0.113f, 1f), mid = Mathf.Clamp01(1.25f - half * T / Mathf.Lerp(4.5f, 1.6f, Mathf.Clamp01(along / 0.7f)));
            float vein = Mathf.Clamp01(1.3f - Mathf.Min(ribs, 1f - ribs) / Mathf.Lerp(0.055f, 0.022f, Mathf.Clamp01(half * 2.5f))), puff = Mathf.Sin(Mathf.PI * ribs), broad = p.Rough(u * 5f, v * 5f, 5);
            var c = Color.Lerp(TaroDeep, TaroLit, Mathf.Clamp01(0.36f + 0.6f * half + 0.12f * puff + 0.2f * broad)) * ((0.87f + 0.14f * puff) * (side > 0f ? 1.07f : 0.9f) * (1f + 0.06f * p.Rough(u * 90f, v * 90f, 7)));
            c = Color.Lerp(c, FernRust, Mathf.Clamp01(1f + outside / 6f) * 0.35f);
            return (outside, Color.Lerp(c, TaroRib, Mathf.Max(mid, vein * 0.42f)));
        });
        p.Bark(0.95f, 1f, (x, _) => TaroStalk * (0.9f + 0.1f * Mathf.Sin(x * T * 1.1f)));
    }
}
