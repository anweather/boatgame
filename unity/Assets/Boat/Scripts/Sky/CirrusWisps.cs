using System;
using System.Threading.Tasks;

// The shapes the combed cirrus is drawn from (experiment #1491), each made of a few thousand threads, as real ones are made of falling ice. Eight are mares' tails for a fair sky: short plumes sweep back from above into a ragged head, turn there along one line, which is why that edge is crisp and white, and run away down a long tail that fans out and thins to nothing. Four are sheets for the sky ahead of a front: threads falling from tufts along the top, all sweeping the same way in one long curve, a few bright strands in a thin veil. They are drawn once, from fixed seeds, so every player sees the same ones, into one texture (CirrusCombed) that SkyCommon.hlsl's Wisp lays across the sky.
public static class CirrusWisps
{
    public const int Wide = 1024, High = 512, Columns = 2, Rows = 6, Tails = 8, Sheets = 4, Count = Tails + Sheets;
    public const float Head = 0.11f;

    const int Plumes = 64, Threads = 30, PlumeSteps = 220, TailSteps = 700, Margin = 24, Strands = 90, Singles = 2200, FallSteps = 420;
    const float Lean = 0.13f, TurnLine = 0.235f, Ink = 26f, Thick = 1.7f, TailLit = 0.8f, TailEnds = 0.955f, SheetThick = 1.0f, BodyMost = 0.72f, CoreThick = 1.0f, Fringe = 0.011f;

    readonly struct Shape
    {
        public readonly int seed, tufts;
        public readonly float sag, tail, comb, broad, plume, body;

        public Shape(int seed, int tufts, float sag = 0.12f, float tail = 0.66f, float comb = 0.125f, float broad = 0.05f, float plume = 2.6f, float body = 1f)
        {
            (this.seed, this.tufts, this.sag, this.tail, this.comb, this.broad, this.plume, this.body) = (seed, tufts, sag, tail, comb, broad, plume, body);
        }

        public float Turn(float x) => TurnLine + sag * (1f - MathF.Exp(-2.4f * Math.Clamp(x - Head, -0.1f, 2f))) + 0.006f * MathF.Sin(7f * x + seed * 1.7f);
    }

    static readonly Shape[] Shapes =
    {
        new(1, 1, sag: 0.22f),
        new(2, 1, sag: 0.15f, tail: 0.75f, comb: 0.10f),
        new(3, 2, sag: 0.17f),
        new(4, 3, sag: 0.19f),
        new(5, 2, sag: 0.22f, comb: 0.16f),
        new(6, 1, sag: 0.18f, comb: 0.09f, broad: 0.07f),
        new(7, 1, sag: 0.24f, comb: 0.17f, plume: 3.4f, body: 0.7f),
        new(8, 3, sag: 0.15f, comb: 0.11f, body: 0.7f),
    };

    internal struct Draws
    {
        ulong state;

        public Draws(int seed) => state = Mixed((ulong)seed * 0xD1B54A32D192ED03UL + 0x632BE59BD9B4E019UL);

        static ulong Mixed(ulong z)
        {
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public float Unit() => (Mixed(state += 0x9E3779B97F4A7C15UL) >> 40) * (1f / (1 << 24));

        public float Between(float a, float b) => a + (b - a) * Unit();
        public float Fading() => -MathF.Log(1f - Unit());

        public float Bell()
        {
            float u = 1f - Unit(), v = Unit();
            return MathF.Sqrt(-2f * MathF.Log(u)) * MathF.Cos(2f * MathF.PI * v);
        }
    }

    public static byte[] Texture()
    {
        var texture = new byte[Columns * Wide * Rows * High];
        Parallel.For(0, Count, which =>
        {
            var one = Drawn(which);
            int left = which % Columns * Wide, top = which / Columns * High, last = Rows * High - 1;
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++) texture[(last - top - y) * Columns * Wide + left + x] = (byte)(one[y * Wide + x] * 255f + 0.5f);
        });
        return texture;
    }

    public static float[] Drawn(int which) => which < Tails ? Tail(which) : Sheet(which);

    static float[] Sheet(int which)
    {
        var draws = new Draws(which + 1);
        var ink = new float[Wide * High];
        var gaps = new Grain(5, 2, ref draws);
        float wave = draws.Between(0f, 6f), sweep = draws.Between(0.20f, 0.28f);
        for (int n = 0; n < Strands; n++)
        {
            float x = draws.Between(0.03f, 0.72f), lit = MathF.Exp(0.7f * draws.Bell()) * 1.3f, down = draws.Between(0.24f, 0.36f), along = sweep * draws.Between(0.8f, 1.25f), wide = draws.Between(0.002f, 0.010f), high = draws.Bell() * 0.02f;
            for (int k = 22; k > 0; k--) Fall(ink, x + draws.Bell() * wide, high + draws.Bell() * 0.012f, down * draws.Between(0.85f, 1.1f), along * draws.Between(0.93f, 1.07f), lit, wave, gaps, ref draws);
        }
        for (int n = 0; n < Singles; n++) Fall(ink, draws.Between(0.02f, 0.76f), draws.Bell() * 0.035f, draws.Between(0.12f, 0.36f), sweep * draws.Between(0.6f, 1.3f), MathF.Exp(0.6f * draws.Bell()), wave, gaps, ref draws);
        for (int i = 0; i < ink.Length; i++) ink[i] /= Ink;
        var fine = Blurred(ink, 0.8f);
        var soft = Blurred(ink, 2.6f);
        var wider = Blurred(ink, 12f);
        for (int i = 0; i < ink.Length; i++) ink[i] = SheetThick * (0.42f * fine[i] + 0.5f * soft[i] + 0.6f * wider[i]);
        return Ragged(ink, 0.0016f, ref draws);
    }

    static float Top(float x, float wave) => 0.095f + 0.028f * MathF.Sin(5f * x + wave) + 0.012f * MathF.Sin(13f * x + 2.3f * wave);

    static void Fall(float[] ink, float x, float high, float down, float along, float lit, float wave, Grain gaps, ref Draws draws)
    {
        float top = Top(x, wave) + high, bend = draws.Between(1.9f, 2.6f), last = draws.Between(0.55f, 1f), wander = draws.Bell() * 0.006f, turns = draws.Between(3f, 7f);
        float step = MathF.Sqrt(down * down + along * along) * Wide / FallSteps * lit * (0.25f + 1.5f * MathF.Max(0f, gaps.At(x, 0.3f) - 0.25f));
        for (int i = 0; i < FallSteps; i++)
        {
            float t = i / (FallSteps - 1f) * last, up = 1f - t;
            float seen = MathF.Min(1f, t / 0.06f) * (0.55f + 0.9f * t) * MathF.Min(1f, (last - t) / (0.45f * last));
            Dab(ink, (x + along * (0.22f * t + 0.78f * MathF.Pow(t, bend)) + wander * MathF.Sin(turns * t)) * Wide, (top + down * (1f - MathF.Pow(up, 1.35f))) * Wide, step * seen);
        }
    }

    static float[] Tail(int which)
    {
        var shape = Shapes[which];
        var draws = new Draws(shape.seed);
        var at = new float[shape.tufts];
        var weight = new float[shape.tufts];
        (at[0], weight[0]) = (Head, 1f);
        for (int k = 1; k < shape.tufts; k++) (at[k], weight[k]) = (Head + draws.Between(0.15f, 0.42f), draws.Between(0.3f, 0.7f));
        var ink = new float[Wide * High];
        Comb(ink, shape, at, weight, ref draws);
        for (int i = 0; i < ink.Length; i++) ink[i] /= Ink;
        var fine = Blurred(ink, 0.7f);
        var soft = Blurred(ink, 2.4f);
        var wide = Blurred(ink, 9f);
        var core = new float[ink.Length];
        Tufts(core, shape, at, weight, ref draws);
        for (int i = 0; i < ink.Length; i++)
        {
            float body = 0.62f * fine[i] + 0.42f * soft[i] + 0.3f * wide[i], veil = BodyMost * (1f - MathF.Exp(-body * Thick / BodyMost));
            ink[i] = -MathF.Log(MathF.Max(1e-4f, (1f - veil) * MathF.Exp(-CoreThick * core[i]))) / Thick;
        }
        return Ragged(ink, 0.0055f, ref draws);
    }

    static void Comb(float[] ink, Shape shape, float[] at, float[] weight, ref Draws draws)
    {
        var rise = new float[PlumeSteps];
        var swept = new float[PlumeSteps];
        var thins = new float[PlumeSteps];
        for (int i = 0; i < PlumeSteps; i++)
        {
            float q = i / (PlumeSteps - 1f);
            rise[i] = 1f - MathF.Pow(1f - q, 1.6f);
            swept[i] = MathF.Pow(q, 1.8f);
            thins[i] = MathF.Pow(1f - q, 1.25f) * Math.Clamp(0.3f + q / 0.1f, 0f, 1f);
        }
        var fades = new float[TailSteps];
        for (int i = 0; i < TailSteps; i++)
        {
            float t = i / (TailSteps - 1f);
            fades[i] = MathF.Pow(1f - t, 1.35f) * (1f + 0.8f * t);
        }
        var bent = new float[7];
        float all = 0f;
        foreach (float w in weight) all += w;
        for (int n = 0; n < Plumes; n++)
        {
            int k = 0;
            for (float pick = draws.Unit() * all; k < weight.Length - 1 && pick > weight[k]; k++) pick -= weight[k];
            float back = draws.Fading(), near = MathF.Exp(-0.5f * back) * weight[k];
            float root = at[k] - 0.018f + 0.075f * back * (0.5f + draws.Unit());
            float tall = shape.comb * (0.3f + 0.95f * draws.Unit()) * (0.45f + 0.55f * near), lean = Lean * (0.35f + 1.1f * draws.Unit());
            float spread = 0.004f + 0.011f * draws.Unit(), lit = MathF.Exp(0.5f * draws.Bell()) * (0.3f + 0.9f * near), rootTurn = shape.Turn(root);
            for (int m = 0; m < Threads; m++)
            {
                float off = draws.Bell() * spread, reach = 0.5f + 0.6f * draws.Unit();
                for (int b = 0; b < 6; b++) bent[b] = draws.Bell();
                float step = MathF.Sqrt(lean * lean + tall * tall) * reach * Wide / PlumeSteps * shape.plume * lit;
                for (int i = 0; i < PlumeSteps; i++)
                {
                    float q = i / (PlumeSteps - 1f);
                    float x = root + off * (1f - 0.88f * q) + lean * reach * swept[i] + Curve(bent, 6, q) * 0.003f * q;
                    Dab(ink, x * Wide, (rootTurn - tall * reach * rise[i]) * Wide, thins[i] * step);
                }
                float along = MathF.Min(shape.tail * (0.1f + 1.05f * MathF.Pow(draws.Unit(), 1.35f)), TailEnds - root), far = draws.Unit();
                float side = shape.broad * (MathF.Pow(far, 1.25f) - 0.1f) * (0.55f + 0.6f * near), stray = draws.Unit() < 0.5f ? Fringe * MathF.Min(draws.Fading(), 2.2f) * (0.35f + 0.65f * near) : 0f;
                float strand = (draws.Unit() < 0.14f ? 4f : 0.75f) * TailLit * lit * (0.62f + 0.5f * (1f - far)) * along * Wide / TailSteps;
                for (int b = 0; b < 7; b++) bent[b] = draws.Bell();
                for (int i = 0; i < TailSteps; i++)
                {
                    float t = i / (TailSteps - 1f), x = root + off * (1f - t) + along * t;
                    float fan = 0.45f + 2.3f * MathF.Pow(MathF.Min(t * along, 0.62f), 1.1f), falls = stray * t * (1f - t) * 4f;
                    Dab(ink, x * Wide, (shape.Turn(x) - side * fan + falls + Curve(bent, 7, t) * 0.0035f * MathF.Sqrt(t)) * Wide, fades[i] * strand);
                }
            }
        }
    }

    static void Tufts(float[] ink, Shape shape, float[] at, float[] weight, ref Draws draws)
    {
        for (int k = 0; k < at.Length; k++)
            for (int n = (int)(26f * weight[k]) + 6; n > 0; n--)
            {
                float back = 0.045f * draws.Fading(), size = draws.Between(0.007f, 0.020f) * (0.7f + 0.5f * weight[k]) * MathF.Exp(-5f * back);
                float x = at[k] - 0.004f + back, y = shape.Turn(x) - 0.85f * size - MathF.Abs(draws.Bell()) * 0.022f * MathF.Exp(-7f * back);
                float slope = (shape.Turn(x + 0.01f) - shape.Turn(x - 0.01f)) / 0.02f, lit = 0.3f * shape.body * weight[k] * MathF.Exp(-4f * back);
                int reach = (int)(size * 5f * Wide) + 1, cx = (int)(x * Wide), cy = (int)(y * Wide);
                for (int j = Math.Max(0, cy - reach); j < Math.Min(High, cy + reach); j++)
                    for (int i = Math.Max(0, cx - reach); i < Math.Min(Wide, cx + reach); i++)
                    {
                        float dx = i / (float)Wide - x, dy = j / (float)Wide - y - slope * dx, a = dx / (2f * size), b = dy / size, d = a * a + b * b;
                        if (d < 9f) ink[j * Wide + i] += lit * MathF.Exp(-d);
                    }
            }
    }

    static float[] Ragged(float[] ink, float frayed, ref Draws draws)
    {
        const float slow = 0.022f * Wide;
        float quick = frayed * Wide;
        var slowX = new Grain(6, 2, ref draws);
        var slowY = new Grain(6, 2, ref draws);
        var quickX = new Grain(34, 3, ref draws);
        var quickY = new Grain(34, 3, ref draws);
        var thick = new Grain(24, 4, ref draws);
        var ragged = new float[ink.Length];
        for (int j = 0; j < High; j++)
            for (int i = 0; i < Wide; i++)
            {
                float x = i / (float)Wide, y = j / (float)Wide;
                float fromX = i + (slowX.At(x, y) - 0.5f) * 2f * slow + (quickX.At(x, y) - 0.5f) * 2f * quick;
                float fromY = j + (slowY.At(x, y) - 0.5f) * 2f * slow + (quickY.At(x, y) - 0.5f) * 2f * quick;
                float deep = Read(ink, fromX, fromY) * (0.6f + 0.8f * thick.At(x, y));
                float edge = Math.Clamp(Math.Min(Math.Min(i, Wide - 1 - i), Math.Min(j, High - 1 - j)) / (float)Margin, 0f, 1f);
                ragged[j * Wide + i] = (1f - MathF.Exp(-Thick * deep)) * edge;
            }
        return ragged;
    }

    internal sealed class Grain
    {
        readonly int cells, octaves;
        readonly float[][] lattices;

        public Grain(int cells, int octaves, ref Draws draws)
        {
            (this.cells, this.octaves) = (cells, octaves);
            lattices = new float[octaves][];
            for (int o = 0; o < octaves; o++)
            {
                int side = (cells << o) + 2;
                lattices[o] = new float[side * side];
                for (int i = 0; i < lattices[o].Length; i++) lattices[o][i] = draws.Unit();
            }
        }

        public float At(float x, float y)
        {
            float sum = 0f, all = 0f, share = 1f;
            for (int o = 0; o < octaves; o++, share *= 0.55f)
            {
                int count = cells << o, side = count + 2;
                float u = x * count, v = y * count;
                int i = (int)u, j = (int)v;
                float f = u - i, g = v - j;
                f = f * f * (3f - 2f * f);
                g = g * g * (3f - 2f * g);
                var a = lattices[o];
                int k = j * side + i;
                sum += share * ((a[k] * (1f - f) + a[k + 1] * f) * (1f - g) + (a[k + side] * (1f - f) + a[k + side + 1] * f) * g);
                all += share;
            }
            return sum / all;
        }
    }

    internal static float Curve(float[] knots, int count, float t)
    {
        float x = t * (count - 3);
        int i = Math.Min((int)x, count - 4);
        float f = x - i, g = 1f - f;
        return (knots[i] * g * g * g + knots[i + 1] * (3f * f * f * f - 6f * f * f + 4f) + knots[i + 2] * (-3f * f * f * f + 3f * f * f + 3f * f + 1f) + knots[i + 3] * f * f * f) / 6f;
    }

    internal static void Dab(float[] ink, float x, float y, float lit, int wide = Wide, int high = High)
    {
        if (x < 0f || y < 0f || x >= wide - 1 || y >= high - 1) return;
        int i = (int)x, j = (int)y, k = j * wide + i;
        float f = x - i, g = y - j;
        ink[k] += lit * (1f - f) * (1f - g);
        ink[k + 1] += lit * f * (1f - g);
        ink[k + wide] += lit * (1f - f) * g;
        ink[k + wide + 1] += lit * f * g;
    }

    internal static float Read(float[] ink, float x, float y, int wide = Wide, int high = High)
    {
        x = Math.Clamp(x, 0f, wide - 1.01f);
        y = Math.Clamp(y, 0f, high - 1.01f);
        int i = (int)x, j = (int)y, k = j * wide + i;
        float f = x - i, g = y - j;
        return (ink[k] * (1f - f) + ink[k + 1] * f) * (1f - g) + (ink[k + wide] * (1f - f) + ink[k + wide + 1] * f) * g;
    }

    internal static float[] Blurred(float[] ink, float size, int wide = Wide, int high = High)
    {
        int n = (int)MathF.Ceiling(size * 3f);
        var share = new float[2 * n + 1];
        float all = 0f;
        for (int i = -n; i <= n; i++) all += share[i + n] = MathF.Exp(-0.5f * i * i / (size * size));
        var across = new float[ink.Length];
        var both = new float[ink.Length];
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                float sum = 0f;
                for (int o = Math.Max(-n, -i); o <= Math.Min(n, wide - 1 - i); o++) sum += share[o + n] * ink[j * wide + i + o];
                across[j * wide + i] = sum / all;
            }
        for (int j = 0; j < high; j++)
            for (int o = Math.Max(-n, -j); o <= Math.Min(n, high - 1 - j); o++)
            {
                float s = share[o + n] / all;
                int to = j * wide, from = (j + o) * wide;
                for (int i = 0; i < wide; i++) both[to + i] += s * across[from + i];
            }
        return both;
    }
}
