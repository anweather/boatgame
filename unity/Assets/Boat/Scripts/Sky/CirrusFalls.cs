using System;
using System.Threading.Tasks;

// The shapes the combed cirrus is drawn from where it is seen low in the sky, from the side (experiment #1491): a small ragged white head at the top and under it the ice falling out of it, some hundreds of threads in loose strands that spread as they fall and end at different depths. Each is drawn hanging straight down, its width across and its fall downward; SkyCommon.hlsl's Falling hangs it from its head in the sky and bends it downwind, so one drawing gives many wisps. Two channels: how much of the sky it hides, and how much ice lies under a point, which keeps a low sun's light off it. Twelve, some all head, some only a torn tail, drawn once from fixed seeds, so every player sees the same ones (CirrusCombed makes the texture).
public static class CirrusFalls
{
    public const int Wide = 384, High = 768, Columns = 4, Rows = 3, Count = Columns * Rows, Channels = 2;
    public const float Top = 0.14f, Bottom = 0.03f;

    const int Steps = 640, Margin = 14;
    const float Ink = 9f, VeilMost = 0.66f, HeadMost = 0.9f, Under = 0.13f;

    readonly struct Shape
    {
        public readonly int seed, strands;
        public readonly float head, headWide, tail, reach, torn, veil;

        public Shape(int seed, int strands, float head = 1f, float headWide = 0.26f, float tail = 1f, float reach = 1f, float torn = 0.3f, float veil = 1f)
        {
            (this.seed, this.strands, this.head, this.headWide, this.tail, this.reach, this.torn, this.veil) = (seed, strands, head, headWide, tail, reach, torn, veil);
        }
    }

    static readonly Shape[] Shapes =
    {
        new(1, 26),
        new(2, 22, headWide: 0.24f, reach: 1f, torn: 0.2f),
        new(3, 34, headWide: 0.36f, tail: 0.9f, torn: 0.5f),
        new(4, 18, head: 0.8f, headWide: 0.22f, tail: 0.9f),
        new(5, 22, head: 1.2f, headWide: 0.30f, tail: 0.45f, reach: 0.55f),
        new(6, 20, head: 0.12f, headWide: 0.30f, tail: 0.9f, torn: 0.75f),
        new(7, 30, head: 0.9f, headWide: 0.24f, tail: 1.15f, torn: 0.35f, veil: 1.3f),
        new(8, 14, head: 0.7f, headWide: 0.2f, tail: 0.8f, torn: 0.4f, veil: 0.8f),
        new(9, 24, head: 1.1f, headWide: 0.40f, tail: 0.7f, reach: 0.8f, torn: 0.6f),
        new(10, 16, head: 0.05f, headWide: 0.22f, tail: 0.75f, torn: 0.85f, veil: 0.7f),
        new(11, 28, headWide: 0.20f, tail: 1.1f, torn: 0.15f),
        new(12, 12, head: 1f, headWide: 0.22f, tail: 0.3f, reach: 0.4f, torn: 0.5f),
    };

    public static byte[] Texture()
    {
        var texture = new byte[Columns * Wide * Rows * High * Channels];
        Parallel.For(0, Count, which =>
        {
            var one = Drawn(which);
            int left = which % Columns * Wide, top = which / Columns * High, last = Rows * High - 1;
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                    for (int c = 0; c < Channels; c++) texture[((last - top - y) * Columns * Wide + left + x) * Channels + c] = (byte)(one[(y * Wide + x) * Channels + c] * 255f + 0.5f);
        });
        return texture;
    }

    public static float[] Drawn(int which)
    {
        var shape = Shapes[which];
        var draws = new CirrusWisps.Draws(shape.seed * 71 + 5);
        var tail = new float[Wide * High];
        var gaps = new CirrusWisps.Grain(7, 3, ref draws);
        for (int n = 0; n < shape.strands; n++) Strand(tail, shape, gaps, ref draws);
        var head = new float[Wide * High];
        Head(head, shape, ref draws);
        var fine = CirrusWisps.Blurred(tail, 0.8f, Wide, High);
        var soft = CirrusWisps.Blurred(tail, 3f, Wide, High);
        var wide = CirrusWisps.Blurred(tail, 11f, Wide, High);
        var ice = new float[Wide * High];
        for (int i = 0; i < ice.Length; i++)
        {
            float body = (0.95f * fine[i] + 0.6f * soft[i] + 0.35f * wide[i]) / Ink * shape.tail;
            ice[i] = 1f - (1f - VeilMost * (1f - MathF.Exp(-body / VeilMost))) * (1f - HeadMost * (1f - MathF.Exp(-head[i])));
        }
        return Shaded(Frayed(ice, ref draws));
    }

    static float Row(float fallen) => (Top + fallen * (1f - Top - Bottom)) * High;

    static void Strand(float[] ink, Shape shape, CirrusWisps.Grain gaps, ref CirrusWisps.Draws draws)
    {
        float middle = Math.Clamp(draws.Bell() * shape.headWide * 0.7f, -0.8f, 0.8f), wide = draws.Between(0.008f, 0.04f), from = -0.03f + 0.05f * draws.Fading();
        float ends = shape.reach * draws.Between(0.45f, 1.05f), lit = MathF.Exp(0.8f * draws.Bell()), spread = draws.Between(0.5f, 1.35f), drift = draws.Bell() * 0.07f;
        int threads = 10 + (int)(26f * draws.Unit());
        var bent = new float[7];
        for (int m = 0; m < threads; m++)
        {
            float off = draws.Bell(), start = from + draws.Bell() * 0.02f, last = MathF.Min(1f, ends * draws.Between(0.6f, 1.12f)), bright = lit * MathF.Exp(0.5f * draws.Bell());
            for (int b = 0; b < 7; b++) bent[b] = draws.Bell();
            for (int i = 0; i < Steps; i++)
            {
                float t = i / (Steps - 1f), q = start + (last - start) * t;
                float x = (middle + off * wide * (1f + 1.5f * q)) * (1f + 1.1f * spread * q) + drift * q + CirrusWisps.Curve(bent, 7, t) * 0.016f * t;
                float broken = 1f - shape.torn * Math.Clamp(2.6f * (gaps.At(Math.Clamp(0.5f + 0.5f * x, 0f, 0.99f), Math.Clamp(0.12f + 0.8f * q, 0f, 0.99f)) - 0.36f), 0f, 1f);
                float seen = MathF.Min(1f, t / 0.05f) * MathF.Pow(1f - t, 0.7f) * broken;
                CirrusWisps.Dab(ink, (0.5f + 0.5f * x) * Wide, Row(q), bright * seen * shape.veil, Wide, High);
            }
        }
    }

    static void Head(float[] ink, Shape shape, ref CirrusWisps.Draws draws)
    {
        for (int n = 40; n > 0; n--)
        {
            float x = draws.Bell() * shape.headWide * 0.42f, down = -0.035f + 0.02f * draws.Bell() + 0.05f * draws.Fading() * draws.Unit(), size = draws.Between(0.02f, 0.06f), tall = draws.Between(0.006f, 0.018f), lit = shape.head * draws.Between(0.35f, 1.1f);
            float cx = (0.5f + 0.5f * x) * Wide, cy = Row(down), sx = 0.5f * size * Wide, sy = tall * High, lean = draws.Bell() * 0.25f;
            for (int j = Math.Max(0, (int)(cy - 3f * sy)); j < Math.Min(High, cy + 3f * sy); j++)
                for (int i = Math.Max(0, (int)(cx - 4f * sx)); i < Math.Min(Wide, cx + 4f * sx); i++)
                {
                    float b = (j - cy) / sy, a = (i - cx) / sx - lean * b, d = a * a + b * b;
                    if (d < 9f) ink[j * Wide + i] += lit * MathF.Exp(-d);
                }
        }
    }

    static float[] Frayed(float[] ice, ref CirrusWisps.Draws draws)
    {
        var slow = new CirrusWisps.Grain(5, 2, ref draws);
        var quick = new CirrusWisps.Grain(26, 3, ref draws);
        var down = new CirrusWisps.Grain(20, 3, ref draws);
        var thick = new CirrusWisps.Grain(9, 4, ref draws);
        var frayed = new float[ice.Length];
        for (int j = 0; j < High; j++)
            for (int i = 0; i < Wide; i++)
            {
                float x = i / (float)Wide, y = j / (float)High, atHead = 1f - Math.Clamp((y - Top) / 0.12f, 0f, 1f);
                float fromX = i + ((slow.At(x, y) - 0.5f) * 0.10f + (quick.At(x, y) - 0.5f) * (0.008f + 0.11f * atHead)) * Wide;
                float fromY = j + (down.At(x, y) - 0.5f) * (0.02f + 0.05f * atHead) * High;
                float edge = Math.Clamp(Math.Min(Math.Min(i, Wide - 1 - i), Math.Min(j, High - 1 - j)) / (float)Margin, 0f, 1f);
                frayed[j * Wide + i] = Math.Clamp(CirrusWisps.Read(ice, fromX, fromY, Wide, High) * (0.62f + 0.4f * atHead + 0.76f * thick.At(x, y)), 0f, 1f) * edge;
            }
        return frayed;
    }

    static float[] Shaded(float[] ice)
    {
        var both = new float[ice.Length * Channels];
        float kept = MathF.Exp(-1f / (Under * High));
        for (int i = 0; i < Wide; i++)
        {
            float under = 0f;
            for (int j = High - 1; j >= 0; j--)
            {
                int k = j * Wide + i;
                both[k * Channels] = ice[k];
                both[k * Channels + 1] = Math.Clamp(under, 0f, 1f);
                under = under * kept + ice[k] * (1f - kept);
            }
        }
        return both;
    }
}
