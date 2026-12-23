using System;
using System.Threading.Tasks;

// The shapes the combed cirrus is drawn from (experiment #1491). A mare's tail is a bundle of falling ice: a small ragged head, and from it some loose strands of a few dozen threads each. Every strand has ice of its own weight, so it sinks at its own pace as the wind aloft leaves it behind, steeply at first and then sweeping out, and the strands part and leave sky between them; from the side a wisp is a hooked head with its tail hanging a kilometre or two below and behind it, and from under it is a head combed out to one side. Each bundle's threads are laid in three dimensions, from a fixed seed, so every player sees the same ones, and drawn once from Sides directions round its long axis (Angle: 0 from one side, the middle one from straight below, the last from the other side); SkyCommon.hlsl's Wisp stands the drawing for the side it is seen from in the sky, easing between two. Ten bundles, each of its own kind: one head or a row of them, a broad fan, a torn tail with no head, a few long hairs. After them come the sheets for the sky ahead of a front, seen only from below. All are slices of one texture array (CirrusCombed).
public static class CirrusWisps
{
    public const int Wide = 768, High = 384, Sides = 7, Bundles = 10, Sheets = 4, Slices = Bundles * Sides + Sheets;
    public const float Head = 0.11f, Middle = 0.25f, Tilt = 0.2f;

    const int PlumeSteps = 170, TailSteps = 620, Margin = 20, Strands = 90, Singles = 2200, FallSteps = 420;
    const float Lean = 0.13f, Ink = 26f, SheetInk = 36f, Thick = 1.7f, SheetThick = 1.0f, BodyMost = 0.66f, BodyMostBelow = 0.42f, Parted = 0.062f, PartedBack = 0.05f, CoreThick = 1.0f, FallBend = 0.52f, TailFull = 0.72f, Golden = 0.618034f;

    readonly struct Kind
    {
        public readonly int seed, heads, strands, threads, plumes;
        public readonly float head, sag, tail, broad, falls, apart, along, gaps, lit, comb;

        public Kind(int seed, int heads, int strands, int threads = 30, int plumes = 0, float head = 1f, float sag = 0.18f, float tail = 0.72f, float broad = 0.05f, float falls = 0.17f, float apart = 0.02f, float along = 0.3f, float gaps = 0f, float lit = 1f, float comb = 0.08f)
        {
            (this.seed, this.heads, this.strands, this.threads, this.plumes, this.head, this.sag, this.tail) = (seed, heads, strands, threads, plumes, head, sag, tail);
            (this.broad, this.falls, this.apart, this.along, this.gaps, this.lit, this.comb) = (broad, falls, apart, along, gaps, lit, comb);
        }

        public float Side(float x) => sag * (1f - MathF.Exp(-2.4f * Math.Clamp(x - Head, -0.1f, 2f))) - 0.35f * sag + 0.008f * MathF.Sin(7f * x + seed * 1.7f);
    }

    static readonly Kind[] Kinds =
    {
        new(1, 1, 9, plumes: 9, head: 0.9f, sag: 0.20f, tail: 0.80f, broad: 0.035f, falls: 0.18f, comb: 0.045f),
        new(2, 1, 6, plumes: 4, head: 0.7f, sag: 0.03f, tail: 0.84f, broad: 0.028f, falls: 0.15f, lit: 0.85f, comb: 0.035f),
        new(3, 1, 13, plumes: 16, sag: 0.26f, tail: 0.72f, broad: 0.07f, falls: 0.20f, comb: 0.06f),
        new(4, 2, 18, plumes: 30, sag: 0.20f, tail: 0.62f, broad: 0.07f, falls: 0.19f, along: 0.24f, comb: 0.085f),
        new(5, 0, 13, sag: 0.18f, tail: 0.62f, broad: 0.05f, falls: 0.17f, gaps: 1f, lit: 0.95f),
        new(6, 1, 12, plumes: 22, sag: 0.32f, tail: 0.58f, broad: 0.05f, falls: 0.21f, comb: 0.075f),
        new(7, 3, 20, plumes: 26, head: 0.8f, sag: 0.14f, tail: 0.46f, broad: 0.05f, falls: 0.18f, apart: 0.035f, along: 0.42f, comb: 0.06f),
        new(8, 0, 8, threads: 26, sag: 0.10f, tail: 0.86f, broad: 0.08f, falls: 0.14f, lit: 0.9f),
        new(9, 2, 14, plumes: 12, sag: 0.08f, tail: 0.74f, broad: 0.04f, falls: 0.19f, apart: 0.08f, along: 0.2f, comb: 0.05f),
        new(10, 1, 17, threads: 26, plumes: 26, head: 0.5f, sag: 0.24f, tail: 0.70f, broad: 0.075f, falls: 0.18f, gaps: 0.6f, lit: 0.75f, comb: 0.085f),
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
        float wave = draws.Between(0f, 6f), sweep = draws.Between(0.40f, 0.52f);
        for (int n = 0; n < Strands; n++)
        {
            float x = draws.Between(0.03f, 0.50f), lit = MathF.Exp(0.7f * draws.Bell()) * 1.3f, down = draws.Between(0.05f, 0.11f), along = sweep * draws.Between(0.7f, 1.15f), wide = draws.Between(0.002f, 0.010f), high = draws.Between(-0.03f, 0.25f);
            for (int k = 22; k > 0; k--) Fall(ink, x + draws.Bell() * wide, high + draws.Bell() * 0.012f, down * draws.Between(0.85f, 1.1f), along * draws.Between(0.93f, 1.07f), lit, wave, gaps, ref draws);
        }
        for (int n = 0; n < Singles; n++) Fall(ink, draws.Between(0.02f, 0.60f), draws.Between(-0.05f, 0.28f), draws.Between(0.03f, 0.11f), sweep * draws.Between(0.5f, 1.15f), MathF.Exp(0.6f * draws.Bell()), wave, gaps, ref draws);
        for (int i = 0; i < ink.Length; i++) ink[i] /= SheetInk;
        var fine = Blurred(ink, 0.8f);
        var soft = Blurred(ink, 2.6f);
        var wider = Blurred(ink, 12f);
        for (int i = 0; i < ink.Length; i++) ink[i] = SheetThick * (0.42f * fine[i] + 0.5f * soft[i] + 0.6f * wider[i]);
        return Ragged(ink, 0.0016f, 0.014f, 4, 0f, ref draws);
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
        public readonly float[] below;

        public Seen(int views)
        {
            (ink, sin, cos, below) = (new float[views][], new float[views], new float[views], new float[views]);
            for (int v = 0; v < views; v++) (ink[v], sin[v], cos[v], below[v]) = (new float[Wide * High], MathF.Sin(Angle(v)), MathF.Cos(Angle(v)), Eased(2.2f * MathF.Sin(Angle(v)) - 1.12f));
        }

        public float Up(int view, float side, float high) => Middle - side * sin[view] + high * cos[view];

        public void Dab(float x, float side, float high, float lit, Part part)
        {
            for (int v = 0; v < ink.Length; v++) CirrusWisps.Dab(ink[v], (x + part.back * below[v]) * Wide, Up(v, side + part.Side(x) * below[v], high) * Wide, lit);
        }
    }

    readonly struct Part
    {
        readonly float beside, start;
        public readonly float back;

        public Part(Kind kind, float where)
        {
            int parts = kind.strands > 11 ? 3 : 2, which = Math.Min((int)(where * parts), parts - 1);
            beside = Parted * (parts == 3 ? which - 1f : 1.3f * which - 0.65f);
            back = PartedBack * ((which * Golden + kind.seed * 0.29f) % 1f * 1.6f - 0.3f);
            start = Head;
        }

        public float Side(float x) => beside * (0.55f + 0.9f * MathF.Pow(Math.Clamp(x - start, 0f, 1f), 0.8f));
    }

    static float Fallen(float past, float falls) => MathF.Max(past, 0f) * Tilt - falls * MathF.Pow(MathF.Max(past, 0f) / TailFull, FallBend);

    public static float[][] Bundle(int which)
    {
        var kind = Kinds[which];
        var draws = new Draws(kind.seed);
        int roots = Math.Max(1, kind.heads);
        var at = new float[roots];
        var beside = new float[roots];
        var weight = new float[roots];
        (at[0], beside[0], weight[0]) = (Head, 0f, 1f);
        for (int k = 1; k < roots; k++) (at[k], beside[k], weight[k]) = (Head + kind.along * (k - 0.35f + 0.5f * draws.Unit()) / (roots - 0.5f), kind.apart * draws.Bell(), draws.Between(0.45f, 0.9f));
        var gaps = new Grain(7, 2, ref draws);
        var seen = new Seen(Sides);
        for (int n = 0; n < kind.strands; n++) Strand(seen, kind, n, at, beside, weight, gaps, ref draws);
        for (int n = 0; n < kind.plumes; n++) Plume(seen, kind, at, beside, weight, ref draws);
        var cores = new Seen(Sides);
        if (kind.heads > 0) Tufts(cores, kind, at, beside, weight, ref draws);
        var frays = draws;
        for (int v = 0; v < Sides; v++)
        {
            var ink = seen.ink[v];
            var core = cores.ink[v];
            float most = BodyMost + (BodyMostBelow - BodyMost) * seen.below[v];
            for (int i = 0; i < ink.Length; i++) ink[i] /= Ink;
            var fine = Blurred(ink, 0.7f);
            var soft = Blurred(ink, 2.0f);
            var wide = Blurred(ink, 7f);
            for (int i = 0; i < ink.Length; i++)
            {
                float body = 0.95f * fine[i] + 0.30f * soft[i] + 0.12f * wide[i], veil = most * (1f - MathF.Exp(-body * Thick / most));
                ink[i] = -MathF.Log(MathF.Max(1e-4f, (1f - veil) * MathF.Exp(-CoreThick * core[i]))) / Thick;
            }
            var same = frays;
            seen.ink[v] = Ragged(ink, 0.0028f - 0.0010f * seen.below[v], 0.011f, 3, 0.45f * seen.below[v], ref same);
        }
        return seen.ink;
    }

    static float Eased(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    static int Picked(float[] weight, ref Draws draws)
    {
        float all = 0f;
        foreach (float w in weight) all += w;
        int k = 0;
        for (float pick = draws.Unit() * all; k < weight.Length - 1 && pick > weight[k]; k++) pick -= weight[k];
        return k;
    }

    static void Strand(Seen seen, Kind kind, int n, float[] at, float[] beside, float[] weight, Grain gaps, ref Draws draws)
    {
        int k = n < at.Length ? n : Picked(weight, ref draws);
        float heavy = (n + draws.Unit()) / kind.strands, sinks = kind.falls * (0.35f + 0.85f * heavy), where = (n * Golden + kind.seed * 0.37f) % 1f, fanned = (where * 2f - 1f) * kind.broad;
        var part = new Part(kind, where);
        float along = kind.tail * (n == 0 ? 1f : draws.Between(0.45f, 1f)), wide = draws.Between(0.0035f, 0.0125f), lit = kind.lit * MathF.Exp(0.6f * draws.Bell()) * weight[k];
        float root = MathF.Max(0.03f, at[k] - 0.006f + 0.014f * MathF.Min(draws.Fading(), 3f)), from = beside[k] + 0.007f * draws.Bell(), high = 0.005f * draws.Bell();
        if (kind.heads == 0) root += 0.30f * draws.Unit() * draws.Unit();
        var (sway, bob, side, up) = (new float[7], new float[7], new float[7], new float[7]);
        for (int b = 0; b < 7; b++) (sway[b], bob[b]) = (draws.Bell(), draws.Bell());
        for (int m = 0; m < kind.threads; m++)
        {
            float off = draws.Bell(), deep = draws.Bell(), last = MathF.Min(along * draws.Between(0.5f, 1.05f), 0.955f - root), row = draws.Unit(), begins = 0.035f * draws.Unit() * draws.Unit(), eased = draws.Between(0.012f, 0.07f), early = 0.010f * draws.Bell();
            float bright = lit * MathF.Exp(0.7f * draws.Bell()) * last * Wide / TailSteps * 1.5f;
            for (int b = 0; b < 7; b++) (side[b], up[b]) = (draws.Bell(), draws.Bell());
            for (int i = 0; i < TailSteps; i++)
            {
                float t = i / (TailSteps - 1f), past = last * t, s = past / TailFull, x = root + early * (1f - t) + past, loose = wide * (0.35f + 1.9f * t);
                float across = kind.Side(x) + from * (1f - 0.5f * t) + fanned * MathF.Pow(s, 1.25f) + off * loose + (Curve(sway, 7, t) * 0.010f + Curve(side, 7, t) * 0.0035f) * t;
                float falls = (root - Head) * Tilt + high + Fallen(past, sinks) + deep * loose * 0.8f + (Curve(bob, 7, t) * 0.007f + Curve(up, 7, t) * 0.003f) * t;
                float torn = kind.gaps > 0f ? 1f - 0.85f * kind.gaps * Math.Clamp((gaps.At(MathF.Min(0.99f, x), 0.15f + 0.7f * row) - 0.47f) * 5f, 0f, 1f) : 1f;
                seen.Dab(x, across, falls, Eased((past - begins) / eased) * MathF.Pow(1f - t, 1.2f) * (1f + 2.2f * MathF.Exp(-past / 0.07f)) * bright * torn, part);
            }
        }
    }

    static void Plume(Seen seen, Kind kind, float[] at, float[] beside, float[] weight, ref Draws draws)
    {
        int k = Picked(weight, ref draws);
        float back = MathF.Min(draws.Fading(), 2.2f), near = MathF.Exp(-0.6f * back) * weight[k], root = MathF.Max(0.03f, at[k] - 0.008f + 0.05f * back + 0.01f * draws.Bell());
        float tall = kind.comb * (0.3f + 0.95f * draws.Unit()) * (0.45f + 0.55f * near), lean = Lean * (0.35f + 1.1f * draws.Unit()), spread = 0.004f + 0.009f * draws.Unit();
        float lit = kind.lit * MathF.Exp(0.6f * draws.Bell()) * (0.3f + 0.9f * near), turned = draws.Between(-0.5f, 1.15f), outward = MathF.Cos(turned), upward = 0.75f * MathF.Sin(turned), from = kind.Side(root) + beside[k];
        var part = new Part(kind, (outward * 7.3f + root * 31f) % 1f);
        var (bent, up) = (new float[7], new float[7]);
        for (int m = 0; m < 22; m++)
        {
            float off = draws.Bell() * spread, deep = draws.Bell() * spread * 0.8f, reach = 0.5f + 0.6f * draws.Unit(), sinks = kind.falls * (0.35f + 0.85f * draws.Unit());
            for (int b = 0; b < 6; b++) (bent[b], up[b]) = (draws.Bell(), draws.Bell());
            float step = MathF.Sqrt(lean * lean + tall * tall) * reach * Wide / PlumeSteps * 1.7f * lit * MathF.Exp(0.5f * draws.Bell());
            for (int i = 0; i < PlumeSteps; i++)
            {
                float q = i / (PlumeSteps - 1f), narrows = 1f - 0.65f * q, swept = lean * reach * MathF.Pow(q, 1.8f), rises = tall * reach * (1f - MathF.Pow(1f - q, 1.6f));
                float falls = (root - Head) * Tilt + deep * narrows + upward * rises + Fallen(swept, sinks) + Curve(up, 6, q) * 0.003f * q;
                seen.Dab(root + off * narrows + swept + Curve(bent, 6, q) * 0.003f * q, from - outward * rises, falls, MathF.Pow(1f - q, 1.25f) * Math.Clamp(0.3f + q / 0.1f, 0f, 1f) * step, part);
            }
        }
    }

    static void Tufts(Seen seen, Kind kind, float[] at, float[] beside, float[] weight, ref Draws draws)
    {
        for (int k = 0; k < at.Length; k++)
            for (int n = (int)(46f * weight[k]) + 8; n > 0; n--)
            {
                float past = (0.095f * draws.Unit() * draws.Unit() + 0.004f * draws.Bell()) * kind.head, sinks = kind.falls * draws.Between(0.45f, 1.05f), s = MathF.Max(past, 0f) / TailFull, size = draws.Between(0.0025f, 0.0075f) * (0.7f + 0.4f * weight[k]) * kind.head;
                float x = at[k] - 0.004f + past, side = kind.Side(x) + beside[k] + 0.012f * draws.Bell() * kind.head + (draws.Unit() * 2f - 1f) * kind.broad * MathF.Pow(s, 1.25f);
                float high = (at[k] - Head) * Tilt + Fallen(past, sinks) + 0.007f * draws.Bell() * kind.head, lit = 0.33f * kind.head * (0.4f + 0.6f * weight[k]) * draws.Between(0.3f, 1.3f) * (1f - past / 0.1f);
                float slope = Tilt - kind.falls * 0.8f * FallBend / TailFull * MathF.Pow(MathF.Max(s, 0.004f), FallBend - 1f), spin = kind.Side(x + 0.005f) - kind.Side(x - 0.005f);
                int reach = (int)(size * 8f * Wide) + 1;
                var part = new Part(kind, (n * Golden + 0.13f * k) % 1f);
                for (int v = 0; v < Sides; v++)
                {
                    float across = x + part.back * seen.below[v], y = seen.Up(v, side + part.Side(x) * seen.below[v], high), way = seen.Up(v, spin * 100f, slope) - Middle, whole = MathF.Sqrt(1f + way * way), ca = 1f / whole, sa = way / whole;
                    int cx = (int)(across * Wide), cy = (int)(y * Wide);
                    var ink = seen.ink[v];
                    for (int j = Math.Max(0, cy - reach); j < Math.Min(High, cy + reach); j++)
                        for (int i = Math.Max(0, cx - reach); i < Math.Min(Wide, cx + reach); i++)
                        {
                            float dx = i / (float)Wide - across, dy = j / (float)Wide - y, a = (dx * ca + dy * sa) / (2.6f * size), b = (dy * ca - dx * sa) / size, d = a * a + b * b;
                            if (d < 9f) ink[j * Wide + i] += lit * MathF.Exp(-d);
                        }
                }
            }
    }

    static float[] Ragged(float[] ink, float frayed, float bent, int bends, float torn, ref Draws draws)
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
                float deep = Read(ink, fromX, fromY) * MathF.Max(0f, 0.6f - torn + (0.8f + 2f * torn) * thick.At(x, y));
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
