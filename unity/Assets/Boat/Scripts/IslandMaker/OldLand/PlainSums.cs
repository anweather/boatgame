using System;

// Turns, roots and powers from + - x / and Math.Sqrt alone (#1770), so that two machines whose own sines differ in the last place still give the same number to the bit.
public static class PlainSums
{
    public const double Turn = 6.283185307179586, Half = 3.141592653589793;

    public static double Sin(double a)
    {
        a -= Turn * Math.Floor(a / Turn + 0.5);
        double square = a * a, term = a, sum = a;
        for (int k = 1; k < 14; k++)
        {
            term *= -square / (2 * k * (2 * k + 1));
            sum += term;
        }
        return sum;
    }

    public static double Cos(double a) => Sin(a + Half * 0.5);

    public static double Atan2(double y, double x)
    {
        double long1 = Math.Sqrt(x * x + y * y);
        if (long1 <= 0.0) return 0.0;
        if (x < 0.0 && y == 0.0) return Half;
        double t = y / (long1 + x);
        for (int k = 0; k < 3; k++) t /= 1.0 + Math.Sqrt(1.0 + t * t);
        double square = t * t, power = t, sum = 0.0;
        for (int k = 1; k < 24; k += 2)
        {
            sum += power / k;
            power *= -square;
        }
        return sum * 16.0;
    }

    public static double Exp(double a)
    {
        double whole = Math.Floor(a / 0.6931471805599453 + 0.5), left = a - whole * 0.6931471805599453, term = 1.0, sum = 1.0;
        if (whole < -60.0) return 0.0;
        for (int k = 1; k < 16; k++)
        {
            term *= left / k;
            sum += term;
        }
        for (; whole > 0.0; whole--) sum *= 2.0;
        for (; whole < 0.0; whole++) sum *= 0.5;
        return sum;
    }

    public static double Log(double a)
    {
        double twos = 0.0;
        for (; a > 1.5; a *= 0.5) twos++;
        for (; a < 0.75; a *= 2.0) twos--;
        double t = (a - 1.0) / (a + 1.0), square = t * t, power = t, sum = 0.0;
        for (int k = 1; k < 32; k += 2)
        {
            sum += power / k;
            power *= square;
        }
        return 2.0 * sum + twos * 0.6931471805599453;
    }

    public static double Pow(double a, double power) => a <= 0.0 ? 0.0 : Exp(power * Log(a));

    public static double Edge(double from, double to, double x)
    {
        double t = Math.Max(0.0, Math.Min(1.0, (x - from) / (to - from)));
        return t * t * (3.0 - 2.0 * t);
    }

    public static double Patch(int seed, double x, double y)
    {
        int i = (int)Math.Floor(x), j = (int)Math.Floor(y);
        double u = x - i, v = y - j;
        u = u * u * (3.0 - 2.0 * u);
        v = v * v * (3.0 - 2.0 * v);
        double a = Seeded.Grain(seed, i, j), b = Seeded.Grain(seed, i + 1, j), c = Seeded.Grain(seed, i, j + 1), d = Seeded.Grain(seed, i + 1, j + 1);
        double low = a + (b - a) * u, high = c + (d - c) * u;
        return low + (high - low) * v;
    }
}
