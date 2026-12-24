using System;
using System.Threading.Tasks;

// The threads the combed cirrus is made of (experiment #1491, drawn anew in #1518): one tile of the high sky seen from under it, Long by Broad metres, which repeats without a seam. Ice falls out of small loose tufts into slower air, so each tuft trails some dozens of fine threads, all combed by the one bend (Bent), each of its own length and getting lost, not ending; a tuft is no brighter than its threads. The first channel holds the strands with sky between them, the second long loose threads laid evenly, which thicken a strand and make the veil ahead of a front. From fixed seeds, so every player sees the same; CirrusCombed makes the texture and CombedCirrus.hlsl lays it across the sky.
public static class CirrusWisps
{
    public const int Wide = 2048, High = 1024, Channels = 2;
    public const float Long = 60000f, Broad = 30000f, Bend = 0.62f, BendWithin = 5200f;

    const int Strands = 64, Strays = 4200, GrainAlong = 6, GrainAcross = 5;
    const float Texel = Long / Wide, StepLong = 1.1f, Mean = 0.24f, SwaysTogether = 1000f, FineSway = 210f, ThinnedTo = 0.15f;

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

        public float Bell()
        {
            float u = 1f - Unit(), v = Unit();
            return MathF.Sqrt(-2f * MathF.Log(u)) * MathF.Cos(2f * MathF.PI * v);
        }
    }

    sealed class Grain
    {
        readonly int along, across;
        readonly float[] knots;

        public Grain(int along, int across, ref Draws draws)
        {
            (this.along, this.across) = (along, across);
            knots = new float[along * across];
            for (int i = 0; i < knots.Length; i++) knots[i] = draws.Unit();
        }

        public float At(float x, float y)
        {
            float u = x / Long * along, v = y / Broad * across, left = MathF.Floor(u), low = MathF.Floor(v), f = Eased(u - left), g = Eased(v - low);
            int i = Wrapped((int)left, along), j = Wrapped((int)low, across), i1 = (i + 1) % along, j1 = (j + 1) % across;
            return (knots[j * along + i] * (1f - f) + knots[j * along + i1] * f) * (1f - g) + (knots[j1 * along + i] * (1f - f) + knots[j1 * along + i1] * f) * g;
        }

        static int Wrapped(int i, int count) => (i % count + count) % count;
    }

    sealed class Air
    {
        readonly Grain broad, fine, thin, thinner;

        public Air(ref Draws draws) => (broad, fine, thin, thinner) = (new(GrainAlong, GrainAcross, ref draws), new(GrainAlong * 3, GrainAcross * 3, ref draws), new(GrainAlong * 2, GrainAcross * 3, ref draws), new(GrainAlong * 5, GrainAcross * 8, ref draws));

        public float Sways(float x, float y) => (broad.At(x, y) - 0.5f) * 2f * SwaysTogether + (fine.At(x, y) - 0.5f) * 2f * FineSway;

        public float Holds(float x, float y) => ThinnedTo + (1f - ThinnedTo) * Eased((0.6f * thin.At(x, y) + 0.4f * thinner.At(x, y) - 0.25f) / 0.5f);
    }

    public static float Bent(float past) => Bend * BendWithin * (1f - MathF.Exp(-past / BendWithin));

    public static float Shows(float share) => Eased(share / 0.22f) * MathF.Pow(1f - share, 1.6f);

    static float Eased(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    public static byte[] Texture()
    {
        var both = new float[Channels][];
        Parallel.For(0, Channels, c => both[c] = c == 0 ? Tufted() : Evenly());
        var texture = new byte[Wide * High * Channels];
        for (int c = 0; c < Channels; c++)
            for (int i = 0; i < both[c].Length; i++) texture[i * Channels + c] = (byte)(both[c][i] * 255f + 0.5f);
        return texture;
    }

    static float[] Tufted()
    {
        var draws = new Draws(41);
        var air = new Air(ref draws);
        var ink = new float[Wide * High];
        for (int n = 0; n < Strands; n++)
        {
            float x = draws.Between(0f, Long), y = Broad * ((n * 0.618034f + 0.02f * draws.Bell()) % 1f), length = 6500f * MathF.Exp(0.45f * draws.Bell()), lit = MathF.Exp(0.45f * draws.Bell());
            float across = draws.Between(300f, 1100f), along = draws.Between(900f, 3000f), slant = draws.Between(-0.6f, 0.6f), parts = draws.Between(-0.03f, 0.05f);
            for (int k = (int)(across / 7f); k > 0; k--)
            {
                float side = draws.Bell(), back = draws.Bell();
                Thread(ink, x + along * back, y + across * (side + slant * back), length * MathF.Exp(0.5f * draws.Bell()), lit * MathF.Exp(0.4f * draws.Bell()), parts * side + 0.012f * draws.Bell(), air, ref draws);
            }
        }
        return Kept(ink, 1.5f, 7f, 0.6f);
    }

    static float[] Evenly()
    {
        var draws = new Draws(42);
        var air = new Air(ref draws);
        var ink = new float[Wide * High];
        for (int n = 0; n < Strays; n++)
            Thread(ink, draws.Between(0f, Long), draws.Between(0f, Broad), 11000f * MathF.Exp(0.4f * draws.Bell()), MathF.Exp(0.6f * draws.Bell()), 0.02f * draws.Bell(), air, ref draws);
        return Kept(ink, 2f, 12f, 0.7f);
    }

    static void Thread(float[] ink, float x, float y, float length, float lit, float parts, Air air, ref Draws draws)
    {
        float waves = 90f * draws.Bell(), turns = draws.Between(2f, 5f), begins = draws.Between(0f, 6f);
        int steps = (int)(length * 1.05f / (Texel * StepLong));
        for (int i = 0; i < steps; i++)
        {
            float share = (i + 0.5f) / steps, past = share * length;
            float to = x + past, up = y + Bent(past) + parts * past + waves * share * MathF.Sin(turns * share + begins);
            Dab(ink, to / Texel, (up + air.Sways(to, up)) / Texel, lit * Shows(share) * air.Holds(to, up));
        }
    }

    static void Dab(float[] ink, float x, float y, float lit)
    {
        float left = MathF.Floor(x), low = MathF.Floor(y), f = x - left, g = y - low;
        int i = (int)left & (Wide - 1), j = (int)low & (High - 1), i1 = (i + 1) & (Wide - 1), j1 = (j + 1) & (High - 1);
        ink[j * Wide + i] += lit * (1f - f) * (1f - g);
        ink[j * Wide + i1] += lit * f * (1f - g);
        ink[j1 * Wide + i] += lit * (1f - f) * g;
        ink[j1 * Wide + i1] += lit * f * g;
    }

    static float[] Kept(float[] ink, float fineSize, float softSize, float soft)
    {
        var fine = Blurred(ink, fineSize);
        var wide = Blurred(ink, softSize);
        double all = 0;
        for (int i = 0; i < ink.Length; i++) all += ink[i] = fine[i] * (1f - soft) + wide[i] * soft;
        float scale = Mean / (float)(all / ink.Length);
        for (int i = 0; i < ink.Length; i++) ink[i] = 1f - MathF.Exp(-ink[i] * scale);
        return ink;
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
                for (int o = -n; o <= n; o++) sum += share[o + n] * ink[j * Wide + ((i + o) & (Wide - 1))];
                across[j * Wide + i] = sum / all;
            }
        for (int j = 0; j < High; j++)
            for (int o = -n; o <= n; o++)
            {
                float s = share[o + n] / all;
                int to = j * Wide, from = ((j + o) & (High - 1)) * Wide;
                for (int i = 0; i < Wide; i++) both[to + i] += s * across[from + i];
            }
        return both;
    }
}
