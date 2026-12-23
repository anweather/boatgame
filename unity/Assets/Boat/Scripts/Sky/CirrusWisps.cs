using System;
using System.Threading.Tasks;

// The shapes the combed cirrus is drawn from (experiment #1491). A mare's tail is a bundle of falling ice: tufts at one height, and from them a few thousand threads that sink as the wind aloft leaves them behind, the heavy ones fast and the light ones hardly, so that from the side a wisp is a head with its tail hanging a kilometre or two below and behind it, and from under it is a head combed out to one side. Each bundle's threads are laid in three dimensions, from a fixed seed, so every player sees the same ones, and drawn once from Sides directions round its long axis (Angle: 0 from one side, the middle one from straight below, the last from the other side); SkyCommon.hlsl's Wisp stands the drawing for the side it is seen from in the sky, easing between two. Ten bundles, each of its own kind: one head or a row of them, a broad fan, a torn tail with no head, a few long hairs. After them come the sheets for the sky ahead of a front, seen only from below. All are slices of one texture array (CirrusCombed).
public static class CirrusWisps
{
    public const int Wide = 768, High = 384, Sides = 7, Bundles = 10, Sheets = 4, Slices = Bundles * Sides + Sheets;
    public const float Head = 0.11f, Middle = 0.25f, Tilt = 0.2f;

    const int PlumeSteps = 170, TailSteps = 520, Margin = 20, Strands = 90, Singles = 2200, FallSteps = 420;
    const float Lean = 0.13f, Ink = 26f, SheetInk = 36f, Thick = 1.7f, SheetThick = 1.0f, BodyMost = 0.64f, CoreThick = 1.0f, FallBend = 0.62f, TailFull = 0.72f;

    readonly struct Kind
    {
        public readonly int seed, tufts, plumes, threads;
        public readonly float sag, tail, comb, broad, plume, body, falls, apart, along, gaps, strands, spread;

        public Kind(int seed, int tufts, int plumes = 64, int threads = 26, float sag = 0.18f, float tail = 0.66f, float comb = 0.11f, float broad = 0.05f, float plume = 2.4f, float body = 1f, float falls = 0.15f, float apart = 0.02f, float along = 0.3f, float gaps = 0f, float strands = 1f, float spread = 0.075f)
        {
            (this.seed, this.tufts, this.plumes, this.threads, this.sag, this.tail, this.comb, this.broad) = (seed, tufts, plumes, threads, sag, tail, comb, broad);
            (this.plume, this.body, this.falls, this.apart, this.along, this.gaps, this.strands, this.spread) = (plume, body, falls, apart, along, gaps, strands, spread);
        }

        public float Side(float x) => sag * (1f - MathF.Exp(-2.4f * Math.Clamp(x - Head, -0.1f, 2f))) - 0.35f * sag + 0.008f * MathF.Sin(7f * x + seed * 1.7f);
    }

    static readonly Kind[] Kinds =
    {
        new(1, 1, sag: 0.22f),
        new(2, 1, plumes: 34, sag: 0.13f, tail: 0.78f, comb: 0.045f, broad: 0.03f, plume: 1.2f, body: 0.7f, falls: 0.138f),
        new(3, 3, plumes: 78, sag: 0.16f, comb: 0.085f, along: 0.42f, spread: 0.06f, falls: 0.179f),
        new(4, 2, plumes: 80, sag: 0.20f, tail: 0.52f, comb: 0.16f, broad: 0.09f, plume: 3.2f, body: 0.8f, falls: 0.179f, spread: 0.11f),
        new(5, 0, plumes: 44, sag: 0.18f, tail: 0.5f, comb: 0.02f, broad: 0.045f, plume: 0.3f, gaps: 1f, spread: 0.2f, falls: 0.175f),
        new(6, 1, sag: 0.32f, tail: 0.5f, comb: 0.09f, falls: 0.179f, spread: 0.06f),
        new(7, 5, plumes: 84, sag: 0.14f, tail: 0.42f, comb: 0.085f, broad: 0.05f, plume: 2.6f, body: 0.5f, falls: 0.179f, apart: 0.045f, along: 0.45f, spread: 0.05f),
        new(8, 0, plumes: 16, sag: 0.10f, tail: 0.82f, comb: 0.015f, broad: 0.07f, plume: 0.4f, falls: 0.11f, strands: 2.2f, spread: 0.09f),
        new(9, 2, plumes: 60, sag: 0.09f, tail: 0.7f, comb: 0.05f, broad: 0.035f, plume: 1.4f, falls: 0.166f, apart: 0.09f, along: 0.2f),
        new(10, 1, plumes: 96, threads: 20, sag: 0.16f, tail: 0.6f, comb: 0.14f, broad: 0.13f, plume: 2.6f, body: 0.3f, gaps: 0.5f, falls: 0.166f, spread: 0.14f, strands: 0.4f),
    };

    struct Draws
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

    public static float Angle(int view) => MathF.PI * view / (Sides - 1);

    public static byte[] Texture()
    {
        var texture = new byte[Slices * Wide * High];
        void Lay(float[] one, int slice)
        {
            for (int i = 0, to = slice * Wide * High; i < one.Length; i++) texture[to + i] = (byte)(one[i] * 255f + 0.5f);
        }
        Parallel.For(0, Bundles + Sheets, which =>
        {
            if (which >= Bundles)
            {
                Lay(Sheet(which - Bundles), Bundles * Sides + which - Bundles);
                return;
            }
            var seen = Bundle(which);
            for (int v = 0; v < Sides; v++) Lay(seen[v], which * Sides + v);
        });
        return texture;
    }

    static float[] Sheet(int which)
    {
        var draws = new Draws(which + 9);
        var ink = new float[Wide * High];
        var gaps = new Grain(5, 2, ref draws);
        float wave = draws.Between(0f, 6f), sweep = draws.Between(0.20f, 0.28f);
        for (int n = 0; n < Strands; n++)
        {
            float x = draws.Between(0.03f, 0.72f), lit = MathF.Exp(0.7f * draws.Bell()) * 1.3f, down = draws.Between(0.24f, 0.36f), along = sweep * draws.Between(0.8f, 1.25f), wide = draws.Between(0.002f, 0.010f), high = draws.Bell() * 0.02f;
            for (int k = 22; k > 0; k--) Fall(ink, x + draws.Bell() * wide, high + draws.Bell() * 0.012f, down * draws.Between(0.85f, 1.1f), along * draws.Between(0.93f, 1.07f), lit, wave, gaps, ref draws);
        }
        for (int n = 0; n < Singles; n++) Fall(ink, draws.Between(0.02f, 0.76f), draws.Bell() * 0.035f, draws.Between(0.12f, 0.36f), sweep * draws.Between(0.6f, 1.3f), MathF.Exp(0.6f * draws.Bell()), wave, gaps, ref draws);
        for (int i = 0; i < ink.Length; i++) ink[i] /= SheetInk;
        var fine = Blurred(ink, 0.8f);
        var soft = Blurred(ink, 2.6f);
        var wider = Blurred(ink, 12f);
        for (int i = 0; i < ink.Length; i++) ink[i] = SheetThick * (0.42f * fine[i] + 0.5f * soft[i] + 0.6f * wider[i]);
        return Ragged(ink, 0.0016f, 0.022f, 6, ref draws);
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

    readonly struct Seen
    {
        public readonly float[][] ink;
        readonly float[] sin, cos;

        public Seen(int views)
        {
            (ink, sin, cos) = (new float[views][], new float[views], new float[views]);
            for (int v = 0; v < views; v++) (ink[v], sin[v], cos[v]) = (new float[Wide * High], MathF.Sin(Angle(v)), MathF.Cos(Angle(v)));
        }

        public float Up(int view, float side, float high) => Middle - side * sin[view] + high * cos[view];

        public void Dab(float x, float side, float high, float lit)
        {
            for (int v = 0; v < ink.Length; v++) CirrusWisps.Dab(ink[v], x * Wide, Up(v, side, high) * Wide, lit);
        }
    }

    static float Fallen(float past, float falls) => MathF.Max(past, 0f) * Tilt - falls * MathF.Pow(MathF.Max(past, 0f) / TailFull, FallBend);

    public static float[][] Bundle(int which)
    {
        var kind = Kinds[which];
        var draws = new Draws(kind.seed);
        int roots = Math.Max(1, kind.tufts);
        var at = new float[roots];
        var beside = new float[roots];
        var weight = new float[roots];
        (at[0], beside[0], weight[0]) = (Head, 0f, 1f);
        for (int k = 1; k < roots; k++) (at[k], beside[k], weight[k]) = (Head + kind.along * (k - 0.35f + 0.5f * draws.Unit()) / (roots - 0.5f), kind.apart * draws.Bell(), draws.Between(0.35f, 0.85f));
        var seen = new Seen(Sides);
        Comb(seen, kind, at, beside, weight, ref draws);
        var cores = new Seen(Sides);
        if (kind.tufts > 0) Tufts(cores, kind, at, beside, weight, ref draws);
        var frays = draws;
        for (int v = 0; v < Sides; v++)
        {
            var ink = seen.ink[v];
            var core = cores.ink[v];
            for (int i = 0; i < ink.Length; i++) ink[i] /= Ink;
            var fine = Blurred(ink, 0.7f);
            var soft = Blurred(ink, 2.0f);
            var wide = Blurred(ink, 7f);
            for (int i = 0; i < ink.Length; i++)
            {
                float body = 0.85f * fine[i] + 0.35f * soft[i] + 0.18f * wide[i], veil = BodyMost * (1f - MathF.Exp(-body * Thick / BodyMost));
                ink[i] = -MathF.Log(MathF.Max(1e-4f, (1f - veil) * MathF.Exp(-CoreThick * core[i]))) / Thick;
            }
            var same = frays;
            seen.ink[v] = Ragged(ink, 0.0028f, 0.011f, 3, ref same);
        }
        return seen.ink;
    }

    static void Comb(Seen seen, Kind kind, float[] at, float[] beside, float[] weight, ref Draws draws)
    {
        var gaps = new Grain(7, 2, ref draws);
        var bent = new float[7];
        var up = new float[7];
        float all = 0f;
        foreach (float w in weight) all += w;
        for (int n = 0; n < kind.plumes; n++)
        {
            int k = 0;
            for (float pick = draws.Unit() * all; k < weight.Length - 1 && pick > weight[k]; k++) pick -= weight[k];
            float back = MathF.Min(draws.Fading(), 2.6f), near = MathF.Exp(-0.5f * back) * weight[k];
            float root = MathF.Max(0.03f, at[k] - 0.012f + kind.spread * back * (0.5f + draws.Unit()) + 0.013f * draws.Bell());
            float tall = kind.comb * (0.3f + 0.95f * draws.Unit()) * (0.45f + 0.55f * near), lean = Lean * (0.35f + 1.1f * draws.Unit());
            float spread = 0.004f + 0.011f * draws.Unit(), lit = MathF.Exp(0.5f * draws.Bell()) * (0.3f + 0.9f * near), high = draws.Bell() * 0.006f;
            float missing = kind.gaps * Math.Clamp((gaps.At(MathF.Min(0.99f, root), 0.37f) - 0.42f) * 6f, 0f, 1f);
            lit *= 1f - missing;
            float from = kind.Side(root) + beside[k], turned = draws.Between(-0.5f, 1.15f), outward = MathF.Cos(turned), upward = 0.75f * MathF.Sin(turned);
            for (int m = 0; m < kind.threads; m++)
            {
                float off = draws.Bell() * spread, deep = draws.Bell() * spread * 0.8f, reach = 0.5f + 0.6f * draws.Unit(), sinks = kind.falls * (0.35f + 0.85f * draws.Unit());
                for (int b = 0; b < 6; b++) (bent[b], up[b]) = (draws.Bell(), draws.Bell());
                float step = MathF.Sqrt(lean * lean + tall * tall) * reach * Wide / PlumeSteps * kind.plume * lit;
                for (int i = 0; i < PlumeSteps; i++)
                {
                    float q = i / (PlumeSteps - 1f), narrows = 1f - 0.65f * q, swept = lean * reach * MathF.Pow(q, 1.8f);
                    float x = root + off * narrows + swept + Curve(bent, 6, q) * 0.003f * q;
                    float rises = tall * reach * (1f - MathF.Pow(1f - q, 1.6f)), side = from - outward * rises;
                    float falls = (root - Head) * Tilt + high + deep * narrows + upward * rises + Fallen(swept, sinks) + Curve(up, 6, q) * 0.003f * q;
                    seen.Dab(x, side, falls, MathF.Pow(1f - q, 1.25f) * Math.Clamp(0.3f + q / 0.1f, 0f, 1f) * step);
                }
                float along = MathF.Min(kind.tail * (0.1f + 1.05f * MathF.Pow(draws.Unit(), 1.35f)), 0.955f - root), far = draws.Unit();
                float fanned = kind.broad * (MathF.Pow(far, 1.25f) - 0.1f) * (0.55f + 0.6f * near);
                float strand = (draws.Unit() < 0.16f ? 3.6f * kind.strands : 0.7f) * 0.8f * lit * (0.62f + 0.5f * (1f - far)) * along * Wide / TailSteps;
                for (int b = 0; b < 7; b++) (bent[b], up[b]) = (draws.Bell(), draws.Bell());
                for (int i = 0; i < TailSteps; i++)
                {
                    float t = i / (TailSteps - 1f), past = along * t, x = root + off * (1f - t) + past, root2 = MathF.Sqrt(t);
                    float fan = 0.45f + 2.3f * MathF.Pow(MathF.Min(past, 0.62f), 1.1f);
                    float side = kind.Side(x) + beside[k] * (1f - 0.6f * t) - fanned * fan + Curve(bent, 7, t) * 0.0035f * root2;
                    float falls = (root - Head) * Tilt + high + deep * (1f - 0.7f * t) + Fallen(past, sinks) + Curve(up, 7, t) * 0.0035f * root2;
                    float torn = kind.gaps > 0f ? 1f - 0.8f * kind.gaps * Math.Clamp((gaps.At(MathF.Min(0.99f, x), 0.2f + far * 0.6f) - 0.5f) * 5f, 0f, 1f) : 1f;
                    seen.Dab(x, side, falls, MathF.Pow(1f - t, 1.35f) * (1f + 0.8f * t) * strand * torn);
                }
            }
        }
    }

    static void Tufts(Seen seen, Kind kind, float[] at, float[] beside, float[] weight, ref Draws draws)
    {
        for (int k = 0; k < at.Length; k++)
            for (int n = k == 0 ? 32 : (int)(20f * weight[k]) + 4; n > 0; n--)
            {
                float back = 0.045f * draws.Fading(), size = draws.Between(0.007f, 0.020f) * (0.7f + 0.5f * weight[k]) * MathF.Exp(-5f * back);
                float x = at[k] - 0.004f + back, side = kind.Side(x) + beside[k] - 0.85f * size - MathF.Abs(draws.Bell()) * 0.022f * MathF.Exp(-7f * back);
                float high = (x - Head) * Tilt + MathF.Abs(draws.Bell()) * 0.014f * MathF.Exp(-7f * back), lit = 0.3f * kind.body * (k == 0 ? 1f : 0.55f * weight[k]) * MathF.Exp(-4f * back);
                int reach = (int)(size * 5f * Wide) + 1, cx = (int)(x * Wide);
                for (int v = 0; v < Sides; v++)
                {
                    float y = seen.Up(v, side, high);
                    int cy = (int)(y * Wide);
                    var ink = seen.ink[v];
                    for (int j = Math.Max(0, cy - reach); j < Math.Min(High, cy + reach); j++)
                        for (int i = Math.Max(0, cx - reach); i < Math.Min(Wide, cx + reach); i++)
                        {
                            float a = (i / (float)Wide - x) / (2f * size), b = (j / (float)Wide - y) / size, d = a * a + b * b;
                            if (d < 9f) ink[j * Wide + i] += lit * MathF.Exp(-d);
                        }
                }
            }
    }

    static float[] Ragged(float[] ink, float frayed, float bent, int bends, ref Draws draws)
    {
        float slow = bent * Wide, quick = frayed * Wide;
        var slowX = new Grain(bends, 2, ref draws);
        var slowY = new Grain(bends, 2, ref draws);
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

    sealed class Grain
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

    static float Curve(float[] knots, int count, float t)
    {
        float x = t * (count - 3);
        int i = Math.Min((int)x, count - 4);
        float f = x - i, g = 1f - f;
        return (knots[i] * g * g * g + knots[i + 1] * (3f * f * f * f - 6f * f * f + 4f) + knots[i + 2] * (-3f * f * f * f + 3f * f * f + 3f * f + 1f) + knots[i + 3] * f * f * f) / 6f;
    }

    static void Dab(float[] ink, float x, float y, float lit)
    {
        if (x < 0f || y < 0f || x >= Wide - 1 || y >= High - 1) return;
        int i = (int)x, j = (int)y, k = j * Wide + i;
        float f = x - i, g = y - j;
        ink[k] += lit * (1f - f) * (1f - g);
        ink[k + 1] += lit * f * (1f - g);
        ink[k + Wide] += lit * (1f - f) * g;
        ink[k + Wide + 1] += lit * f * g;
    }

    static float Read(float[] ink, float x, float y)
    {
        x = Math.Clamp(x, 0f, Wide - 1.01f);
        y = Math.Clamp(y, 0f, High - 1.01f);
        int i = (int)x, j = (int)y, k = j * Wide + i;
        float f = x - i, g = y - j;
        return (ink[k] * (1f - f) + ink[k + 1] * f) * (1f - g) + (ink[k + Wide] * (1f - f) + ink[k + Wide + 1] * f) * g;
    }

    static float[] Blurred(float[] ink, float size)
    {
        int n = (int)MathF.Ceiling(size * 3f);
        var share = new float[2 * n + 1];
        float all = 0f;
        for (int i = -n; i <= n; i++) all += share[i + n] = MathF.Exp(-0.5f * i * i / (size * size));
        var across = new float[ink.Length];
        var both = new float[ink.Length];
        for (int j = 0; j < High; j++)
            for (int i = 0; i < Wide; i++)
            {
                float sum = 0f;
                for (int o = Math.Max(-n, -i); o <= Math.Min(n, Wide - 1 - i); o++) sum += share[o + n] * ink[j * Wide + i + o];
                across[j * Wide + i] = sum / all;
            }
        for (int j = 0; j < High; j++)
            for (int o = Math.Max(-n, -j); o <= Math.Min(n, High - 1 - j); o++)
            {
                float s = share[o + n] / all;
                int to = j * Wide, from = (j + o) * Wide;
                for (int i = 0; i < Wide; i++) both[to + i] += s * across[from + i];
            }
        return both;
    }
}
