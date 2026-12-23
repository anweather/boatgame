// Experiment #1172, the outside half: a hull's wake on the wake's own square (1024 texels, 128 m, damped as Wake.shader's step), each wave a damped oscillator driven by a hull-shaped push moving at the boat's speed, solved exactly per wave; the wake now (one speed, 1 m/s: a Mach cone) against deep water's dispersion (each wavelength at its own speed, sqrt(g k)): pictures from above, the arms' angle, and the wake left running on after the boat stops.
using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

static class Program
{
    const int N = 1024;
    const double Edge = 0.25, LightDamp = 0.05, Span = 128.0, G = 9.81, OneSpeed = 1.0, Damp = 0.45, HullLong = 1.5, HullWide = 0.4, Travel = 90.0;
    static readonly double[] Speeds = { 1.5, 4.0, 7.0 };
    static readonly double Texel = Span / N;

    static double K(int i) => 2.0 * Math.PI * (i < N / 2 ? i : i - N) / Span;

    static Complex[] Field(double speed, bool dispersive, double after, double damp)
    {
        double time = Travel / speed, x0 = -Travel * 0.5 - 5.0, x1 = x0 + Travel;
        var z = new Complex[N * N];
        Parallel.For(0, N, j =>
        {
            double ky = K(j);
            for (int i = 0; i < N; i++)
            {
                double kx = K(i), k = Math.Sqrt(kx * kx + ky * ky);
                double w = dispersive ? Math.Sqrt(G * k) : OneSpeed * k;
                double push = Math.Exp(-0.5 * (kx * kx * HullLong * HullLong + ky * ky * HullWide * HullWide));
                var decay = new Complex(damp, w);
                var going = new Complex(0.0, -kx * speed);
                var start = Complex.Exp(new Complex(0.0, -kx * x0));
                var moved = (Complex.Exp(going * time) - Complex.Exp(-decay * time)) / (decay + going) * start;
                var still = Complex.Exp(new Complex(0.0, -kx * x1));
                var run = moved * Complex.Exp(-decay * after) + still * (Complex.One - Complex.Exp(-decay * after)) / decay * (after > 0 ? 1.0 : 0.0);
                z[j * N + i] = push * run;
            }
        });
        Fft2(z, true);
        return z;
    }

    static void Fft1(Complex[] a, int start, int stride, bool back)
    {
        var buf = new Complex[N];
        for (int i = 0; i < N; i++) buf[i] = a[start + i * stride];
        for (int i = 1, j = 0; i < N; i++)
        {
            int bit = N >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) (buf[i], buf[j]) = (buf[j], buf[i]);
        }
        for (int len = 2; len <= N; len <<= 1)
        {
            double ang = 2.0 * Math.PI / len * (back ? 1 : -1);
            var wl = new Complex(Math.Cos(ang), Math.Sin(ang));
            for (int i = 0; i < N; i += len)
            {
                var w = Complex.One;
                for (int k = 0; k < len / 2; k++)
                {
                    var u = buf[i + k];
                    var v = buf[i + k + len / 2] * w;
                    buf[i + k] = u + v;
                    buf[i + k + len / 2] = u - v;
                    w *= wl;
                }
            }
        }
        for (int i = 0; i < N; i++) a[start + i * stride] = buf[i];
    }

    static void Fft2(Complex[] a, bool back)
    {
        Parallel.For(0, N, j => Fft1(a, j * N, 1, back));
        Parallel.For(0, N, i => Fft1(a, i, N, back));
    }

    static int At(double x) => ((int)Math.Round(x / Texel) % N + N) % N;

    static double Place(int i) => (i < N / 2 ? i : i - N) * Texel;

    static (double angle, int rows) Arms(Complex[] z, double sourceX)
    {
        var angles = new System.Collections.Generic.List<double>();
        for (double behind = 8.0; behind <= 40.0; behind += 1.0)
        {
            int i = At(sourceX - behind);
            var across = new double[N / 2];
            double most = 0.0;
            for (int j = 0; j < N / 2; j++)
            {
                double m = 0.0;
                foreach (int s in new[] { 1, -1 }) m += z[((s * j) % N + N) % N * N + i].Magnitude;
                across[j] = m;
                most = Math.Max(most, m);
            }
            int edge = 0;
            for (int j = N / 2 - 1; j > 0; j--)
                if (across[j] > Edge * most) { edge = j; break; }
            double y = edge * Texel;
            if (y > 0.5 && y < behind * 1.5) angles.Add(Math.Atan2(y, behind) * 180.0 / Math.PI);
        }
        angles.Sort();
        return (angles.Count > 0 ? angles[angles.Count / 2] : double.NaN, angles.Count);
    }

    static double Energy(Complex[] z, double fromX, double toX)
    {
        double e = 0.0;
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                double x = Place(i);
                if (x >= fromX && x <= toX) e += z[j * N + i].Real * z[j * N + i].Real;
            }
        return e;
    }

    static void Picture(Complex[] z, string file, string label)
    {
        int size = N / 2;
        var vals = new double[size * size];
        double peak = 0.0;
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                double v = z[((2 * j + N / 2) % N) * N + (2 * i + N / 2) % N].Real;
                vals[j * size + i] = v;
                peak = Math.Max(peak, Math.Abs(v));
            }
        var sorted = (double[])vals.Clone();
        for (int q = 0; q < sorted.Length; q++) sorted[q] = Math.Abs(sorted[q]);
        Array.Sort(sorted);
        double scale = Math.Max(sorted[(int)(sorted.Length * 0.995)], 1e-12);
        using var f = new BinaryWriter(File.Create(file));
        int row = size, pixels = row * size;
        f.Write((byte)'B'); f.Write((byte)'M'); f.Write(54 + 1024 + pixels); f.Write(0); f.Write(54 + 1024);
        f.Write(40); f.Write(size); f.Write(size); f.Write((short)1); f.Write((short)8); f.Write(0); f.Write(pixels); f.Write(2835); f.Write(2835); f.Write(256); f.Write(0);
        for (int c = 0; c < 256; c++) { f.Write((byte)c); f.Write((byte)c); f.Write((byte)c); f.Write((byte)0); }
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
                f.Write((byte)Math.Clamp(128.0 + 127.0 * vals[j * size + i] / scale, 0.0, 255.0));
    }

    static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        var inv = CultureInfo.InvariantCulture;
        var o = new StringBuilder();
        o.AppendLine(string.Format(inv, "The wake's square: {0} texels, {1} m ({2:0.000} m a texel); each wave damped as Wake.shader's step (h'' + 0.9 h' : its height e^-{3}t); the hull's push a {4} by {5} m (sigma) Gaussian; the boat runs {6} m along +x, then stops", N, Span, Texel, Damp, HullLong, HullWide, Travel));
        o.AppendLine("The arms' angle: the median, over 8 to 40 m behind the hull, of the angle to where the wave's envelope is largest across the track.");
        o.AppendLine();
        o.AppendLine(string.Format(inv, "The arms' angle: the median, over 8 to 40 m behind the hull, of the angle to the V's outer edge (the last place across the track the waves stand over {0:0%} of their largest there). Three ways: now (one speed, 1 m/s, the game's damping), dispersive (sqrt(g k), the game's damping) and dispersive, lightly damped (its height e^-{1}t, as water's own).", Edge, LightDamp));
        foreach (double v in Speeds)
        {
            double endX = -Travel * 0.5 - 5.0 + Travel;
            double mach = Math.Asin(Math.Min(1.0, OneSpeed / v)) * 180.0 / Math.PI;
            double froude = v / Math.Sqrt(G * 2.355 * HullLong);
            o.AppendLine(string.Format(inv, "{0:0.0} m/s (the Mach cone asin(1/v) {1:0.0}; Kelvin 19.5; the hull's Froude number by its length {2:0.00}; the wake's waves {3:0.0} m long across the track):", v, mach, froude, 2.0 * Math.PI * v * v / G));
            foreach (var (name, disp, damp) in new[] { ("now", false, Damp), ("dispersive", true, Damp), ("dispersive-light", true, LightDamp) })
            {
                var z = Field(v, disp, 0.0, damp);
                var (angle, rows) = Arms(z, endX);
                Picture(z, Path.Combine(folder, string.Format(inv, "{0}-{1:0.0}ms.bmp", name, v)), name);
                if (v == 4.0) Picture(Field(v, disp, 6.0, damp), Path.Combine(folder, string.Format(inv, "{0}-{1:0.0}ms-stopped-6s.bmp", name, v)), name);
                o.AppendLine(string.Format(inv, "  {0,-17} the arms at {1,5:0.0} degrees ({2} rows)", name, angle, rows));
            }
        }
        File.WriteAllText(Path.Combine(folder, "measure.txt"), o.ToString());
        Console.Write(o.ToString());
        return 0;
    }
}
