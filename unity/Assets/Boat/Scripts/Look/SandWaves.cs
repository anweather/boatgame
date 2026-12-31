using System;

// Rough and combed ground for LandingSand's pictures, made of whole waves so that it repeats without a seam: noise of a chosen band, or a field with only the waves one wants kept, by a fast Fourier transform. And its draws, from a seed.
public static class SandWaves
{
    const int Side = LandingSand.Side;

    public static float[] Noise(int seed, float fewest, float most)
    {
        var draws = new SandDraws(seed);
        var field = new float[Side * Side];
        for (int k = 0; k < field.Length; k++) field[k] = draws.Bell();
        return Kept(field, (x, y) =>
        {
            float far = MathF.Sqrt(x * x + y * y);
            return far < 0.5f ? 0f : MathF.Exp(-far * far / (most * most)) * (1f - MathF.Exp(-far * far / (fewest * fewest))) / far;
        });
    }

    public static float[] Kept(float[] field, Func<float, float, float> keep)
    {
        double[] real = Array.ConvertAll(field, v => (double)v), other = new double[Side * Side];
        Both(real, other, false);
        for (int j = 0; j < Side; j++)
            for (int i = 0; i < Side; i++)
            {
                float share = keep(i < Side / 2 ? i : i - Side, j < Side / 2 ? j : j - Side);
                real[j * Side + i] *= share;
                other[j * Side + i] *= share;
            }
        Both(real, other, true);
        double all = 0;
        foreach (double v in real) all += v * v;
        double scale = 1.0 / Math.Sqrt(all / real.Length + 1e-30);
        return Array.ConvertAll(real, v => (float)(v * scale));
    }

    static void Both(double[] real, double[] other, bool back)
    {
        for (int j = 0; j < Side; j++) Line(real, other, j * Side, back);
        Turned(real);
        Turned(other);
        for (int j = 0; j < Side; j++) Line(real, other, j * Side, back);
        Turned(real);
        Turned(other);
    }

    static void Turned(double[] a)
    {
        for (int j = 0; j < Side; j++)
            for (int i = j + 1; i < Side; i++) (a[j * Side + i], a[i * Side + j]) = (a[i * Side + j], a[j * Side + i]);
    }

    static readonly double[] Cosines = Array.ConvertAll(Counted(), k => Math.Cos(2.0 * Math.PI * k / Side)), Sines = Array.ConvertAll(Counted(), k => Math.Sin(2.0 * Math.PI * k / Side));

    static int[] Counted()
    {
        var k = new int[Side / 2];
        for (int i = 0; i < k.Length; i++) k[i] = i;
        return k;
    }

    static void Line(double[] real, double[] other, int from, bool back)
    {
        for (int i = 1, j = 0; i < Side; i++)
        {
            int bit = Side >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i >= j) continue;
            (real[from + i], real[from + j]) = (real[from + j], real[from + i]);
            (other[from + i], other[from + j]) = (other[from + j], other[from + i]);
        }
        for (int wide = 2; wide <= Side; wide <<= 1)
            for (int i = 0; i < Side; i += wide)
                for (int k = 0; k < wide / 2; k++)
                {
                    int turn = k * (Side / wide), a = from + i + k, b = a + wide / 2;
                    double c = Cosines[turn], s = back ? Sines[turn] : -Sines[turn], r = real[b] * c - other[b] * s, o = real[b] * s + other[b] * c;
                    (real[b], other[b]) = (real[a] - r, other[a] - o);
                    (real[a], other[a]) = (real[a] + r, other[a] + o);
                }
    }
}

public struct SandDraws
{
    ulong state;

    public SandDraws(int seed) => state = Mixed((ulong)seed * 0xD1B54A32D192ED03UL + 0x632BE59BD9B4E019UL);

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
