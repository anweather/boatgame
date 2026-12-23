// The wake's height stepped through a kernel of 13 by 13 texels in place of the four neighbours (#1605): the kernel stands for gravity times the wavenumber, either Tessendorf's own (iWave) or the one of that size that comes nearest over the wake's waves; the symbol says what speed it gives a wave of any length.
using System;
using System.Numerics;
using System.Threading.Tasks;

public class KernelWake
{
    public const int Reach = 6;

    public readonly int N;
    public readonly double Texel;
    public float[] Now, Was;
    readonly double[,] weights;
    readonly float[] pulled;

    public KernelWake(int n, double span, double[,] weights)
    {
        N = n;
        Texel = span / n;
        this.weights = weights;
        Now = new float[n * n];
        Was = new float[n * n];
        pulled = new float[n * n];
    }

    static double Along(int a, double angle) => a == 0 ? 1.0 : 2.0 * Math.Cos(a * angle);

    public static double Symbol(double[,] w, double texel, double kx, double ky)
    {
        double s = 0.0;
        for (int a = 0; a <= Reach; a++)
            for (int b = 0; b <= Reach; b++) s += w[a, b] * Along(a, ky * texel) * Along(b, kx * texel);
        return s;
    }

    public static double[,] Tessendorf(double texel)
    {
        const double Step = 0.001, Soft = 1.0;
        const int Count = 10000;
        var w = new double[Reach + 1, Reach + 1];
        for (int n = 1; n <= Count; n++)
        {
            double q = n * Step, part = q * q * Math.Exp(-Soft * q * q);
            for (int a = 0; a <= Reach; a++)
                for (int b = 0; b <= Reach; b++) w[a, b] += part * Bessel(q * Math.Sqrt(a * a + b * b));
        }
        for (int a = 0; a <= Reach; a++)
            for (int b = 0; b <= Reach; b++) w[a, b] *= ExactWake.G * Step / (2.0 * Math.PI * texel);
        return w;
    }

    static double Bessel(double x)
    {
        const int Parts = 64;
        double s = 0.0;
        for (int i = 0; i < Parts; i++) s += Math.Cos(x * Math.Sin(Math.PI * (i + 0.5) / Parts));
        return s / Parts;
    }

    public static double[,] Nearest(double texel, double lowest, double highest)
    {
        double rest = 0.001;
        while (true)
        {
            var w = Nearest(texel, lowest, highest, rest);
            var (least, most) = Bounds(w, texel);
            if (least > -1e-6 && most < 3600.0 || rest > 1e6) return w;
            rest *= 1.5;
        }
    }

    public static (double least, double most) Bounds(double[,] w, double texel)
    {
        const int Tried = 96;
        double least = double.MaxValue, most = double.MinValue;
        for (int j = 0; j <= Tried; j++)
            for (int i = 0; i <= Tried; i++)
            {
                double s = Symbol(w, texel, Math.PI / texel * i / Tried, Math.PI / texel * j / Tried);
                least = Math.Min(least, s);
                most = Math.Max(most, s);
            }
        return (least, most);
    }

    static double[,] Nearest(double texel, double lowest, double highest, double rest)
    {
        const int Shapes = 27, Lengths = 160, Ways = 9;
        var of = new (int a, int b)[Shapes];
        int count = 0;
        for (int a = 1; a <= Reach; a++)
            for (int b = 0; b <= a; b++) of[count++] = (a, b);
        var m = new double[Shapes, Shapes + 1];
        double most = Math.PI / texel * Math.Sqrt(2.0);
        for (int l = 0; l < Lengths; l++)
        {
            double k = lowest * Math.Pow(most / lowest, l / (Lengths - 1.0)), weight = (k <= highest ? 1.0 : rest) / (k * k);
            for (int way = 0; way < Ways; way++)
            {
                double turn = Math.PI / 4.0 * way / (Ways - 1), x = k * Math.Cos(turn) * texel, y = k * Math.Sin(turn) * texel;
                if (x > Math.PI + 1e-9) continue;
                var row = new double[Shapes];
                for (int s = 0; s < Shapes; s++)
                {
                    var (a, b) = of[s];
                    row[s] = Along(a, x) * Along(b, y) - Along(a, 0) * Along(b, 0);
                    if (a != b) row[s] += Along(b, x) * Along(a, y) - Along(b, 0) * Along(a, 0);
                }
                for (int p = 0; p < Shapes; p++)
                {
                    for (int q = 0; q < Shapes; q++) m[p, q] += weight * row[p] * row[q];
                    m[p, Shapes] += weight * row[p] * ExactWake.G * k;
                }
            }
        }
        for (int p = 0; p < Shapes; p++) m[p, p] *= 1.0 + 1e-9;
        for (int p = 0; p < Shapes; p++)
        {
            int best = p;
            for (int r = p + 1; r < Shapes; r++)
                if (Math.Abs(m[r, p]) > Math.Abs(m[best, p])) best = r;
            for (int q = 0; q <= Shapes; q++) (m[p, q], m[best, q]) = (m[best, q], m[p, q]);
            for (int r = 0; r < Shapes; r++)
            {
                if (r == p) continue;
                double f = m[r, p] / m[p, p];
                for (int q = p; q <= Shapes; q++) m[r, q] -= f * m[p, q];
            }
        }
        var w = new double[Reach + 1, Reach + 1];
        for (int s = 0; s < Shapes; s++)
        {
            var (a, b) = of[s];
            double v = m[s, Shapes] / m[s, s];
            w[a, b] = w[b, a] = v;
            w[0, 0] -= v * Along(a, 0) * Along(b, 0) * (a == b ? 1.0 : 2.0);
        }
        return w;
    }

    public void Step(float[] pushed, double damp, double dt)
    {
        Parallel.For(0, N / 8, block =>
        {
            var row = new float[N + 2 * Reach];
            for (int j = block * 8; j < (block + 1) * 8; j++)
            {
                Array.Clear(pulled, j * N, N);
                for (int a = 0; a <= Reach; a++)
                {
                    int up = ((j + a) % N) * N, down = ((j - a + N) % N) * N, wide = Vector<float>.Count;
                    for (int i = 0; i < N; i += wide)
                    {
                        var v = new Vector<float>(Now, up + i);
                        if (a > 0) v += new Vector<float>(Now, down + i);
                        v.CopyTo(row, Reach + i);
                    }
                    Array.Copy(row, N, row, 0, Reach);
                    Array.Copy(row, Reach, row, N + Reach, Reach);
                    for (int b = 0; b <= Reach; b++)
                    {
                        var w = new Vector<float>((float)weights[a, b]);
                        for (int i = 0; i < N; i += wide)
                        {
                            var v = new Vector<float>(row, Reach + i - b);
                            if (b > 0) v += new Vector<float>(row, Reach + i + b);
                            (new Vector<float>(pulled, j * N + i) + w * v).CopyTo(pulled, j * N + i);
                        }
                    }
                }
            }
        });
        float keep = (float)(1.0 - 2.0 * damp * dt), pull = (float)(dt * dt);
        for (int at = 0; at < Now.Length; at++)
            Was[at] = Now[at] + (Now[at] - Was[at]) * keep - pull * pulled[at] + pushed[at];
        (Now, Was) = (Was, Now);
    }
}
