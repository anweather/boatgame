using System;

// How loud a run of samples is to an ear (-ears), in LUFS as broadcasters weigh it (ITU-R BS.1770: the head's lift over 1.5 kHz, the lows under 60 Hz left out): the level of a clip as one figure whatever made it, so that a new recipe or a new recording lands where the old one stood (Truly).
public sealed class Loudness
{
    readonly double[] b = new double[6], a = new double[6];
    double x1, x2, y1, y2, z1, z2;

    public Loudness(int rate)
    {
        double k = Math.Tan(Math.PI * 1681.974450955533 / rate), q = 0.7071752369554196, high = Math.Pow(10.0, 3.999843853973347 / 20.0), mid = Math.Pow(high, 0.4996667741545416), under = 1.0 + k / q + k * k;
        b[0] = (high + mid * k / q + k * k) / under;
        b[1] = 2.0 * (k * k - high) / under;
        b[2] = (high - mid * k / q + k * k) / under;
        a[1] = 2.0 * (k * k - 1.0) / under;
        a[2] = (1.0 - k / q + k * k) / under;
        k = Math.Tan(Math.PI * 38.13547087602444 / rate);
        q = 0.5003270373238773;
        under = 1.0 + k / q + k * k;
        a[4] = 2.0 * (k * k - 1.0) / under;
        a[5] = (1.0 - k / q + k * k) / under;
    }

    public double Weighed(double x)
    {
        double y = b[0] * x + b[1] * x1 + b[2] * x2 - a[1] * y1 - a[2] * y2;
        (x2, x1) = (x1, x);
        double z = y - 2.0 * y1 + y2 - a[4] * z1 - a[5] * z2;
        (y2, y1) = (y1, y);
        (z2, z1) = (z1, z);
        return z;
    }

    public static float Of(float[] samples, int rate, int step = 1, int from = 0)
    {
        var ear = new Loudness(rate);
        double sum = 0.0;
        int n = 0;
        for (int i = from; i < samples.Length; i += step, n++)
        {
            double v = ear.Weighed(samples[i]);
            sum += v * v;
        }
        return Lufs(n > 0 ? sum / n : 0.0);
    }

    public static float Lufs(double meanSquare) => (float)(-0.691 + 10.0 * Math.Log10(Math.Max(meanSquare, 1e-12)));
}
