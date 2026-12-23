// The wake solved exactly, wave by wave, with no steps (experiment #1172, read again by #1605): each wave a damped oscillator driven by a hull-shaped push (a Gaussian) that runs along +x at one speed and then stops, over a square of any size; and the arms' angle read from the field.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

public class ExactWake
{
    public const double Edge = 0.25, LightDamp = 0.05, G = 9.81, OneSpeed = 1.0, Damp = 0.45, HullLong = 1.5, HullWide = 0.4, Travel = 90.0;

    public readonly int N;
    public readonly double Span, Texel;

    public ExactWake(int n, double span)
    {
        N = n;
        Span = span;
        Texel = span / n;
    }

    double K(int i) => 2.0 * Math.PI * (i < N / 2 ? i : i - N) / Span;

    public Complex[] Field(double speed, bool dispersive, double after, double damp) => Field(speed, dispersive, after, damp, Travel, -Travel * 0.5 - 5.0);

    public Complex[] Field(double speed, bool dispersive, double after, double damp, double travel, double x0)
    {
        double time = travel / speed, x1 = x0 + travel;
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

    void Fft1(Complex[] a, int start, int stride, bool back)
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

    public void Fft2(Complex[] a, bool back)
    {
        Parallel.For(0, N, j => Fft1(a, j * N, 1, back));
        Parallel.For(0, N, i => Fft1(a, i, N, back));
    }

    public int At(double x) => ((int)Math.Round(x / Texel) % N + N) % N;

    public double Place(int i) => (i < N / 2 ? i : i - N) * Texel;

    public (double angle, int rows) Arms(Complex[] z, double sourceX)
    {
        var angles = new List<double>();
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
}
