using UnityEngine;

// The deep's own sounds made from numbers (brief 336), for which no clean free recording was found: the water's low body, the swell going over far above, a current's rush, parrotfish biting coral, rain on the surface heard from below, a boat's wood knocking overhead, a heart in one's own ears, and what the great grotto gives back to a hum. Nothing here rings above the middle of a voice.
public static class DeepRecipes
{
    public static readonly SoundRecipe Body = new("Deep: body", 23f, 33601u, (ref Maker m) =>
    {
        var s = m.Bank(6);
        float n = m.White();
        Noise.Low(ref s[1], Noise.Low(ref s[0], n, Noise.Pass(150f)), Noise.Pass(120f));
        Noise.Low(ref s[3], Noise.Low(ref s[2], n, Noise.Pass(520f)), Noise.Pass(420f));
        float slow = Noise.Wander(ref s[4], m.White(), Noise.Slow(3.5f));
        return (2.2f * s[1] + 0.8f * s[3]) * (1f + 0.22f * Mathf.Clamp(slow, -2f, 2f));
    }, 0.1f);

    public static readonly SoundRecipe Swell = new("Deep: swell", 41f, 33611u, (ref Maker m) =>
    {
        var s = m.Bank(5);
        float n = m.White(), sum = 0f;
        for (int k = 0; k < 6; k++)
        {
            float t = m.t - 1.2f - 6.7f * k - 1.6f * Seeded.Unit(336, k, 1), loud = 0.55f + 0.45f * Seeded.Unit(336, k, 2);
            if (t > -1.2f && t < 5f) sum += loud * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t + 1.2f) / 1.2f)) * (t < 0f ? 1f : Noise.Decay(t, 1.1f));
        }
        Noise.Low(ref s[1], Noise.Low(ref s[0], n, Noise.Pass(170f)), Noise.Pass(140f));
        Noise.Low(ref s[2], n, Noise.Pass(900f));
        return s[1] * (0.25f + 3.2f * sum) + 0.12f * s[2] * sum * sum;
    }, 0.1f);

    public static readonly SoundRecipe Rush = new("Deep: rush", 29f, 33621u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        float n = m.White(), gust = Mathf.Clamp(Noise.Wander(ref s[5], m.White(), Noise.Slow(1.1f)), -1.8f, 1.8f), slow = Mathf.Clamp(Noise.Wander(ref s[6], m.White(), Noise.Slow(4f)), -1.8f, 1.8f);
        float top = Noise.Pass(360f * Mathf.Pow(1.5f, gust * 0.5f + slow * 0.6f));
        Noise.Low(ref s[1], Noise.Low(ref s[0], n, top), top);
        Noise.Low(ref s[2], s[1], Noise.Pass(75f));
        Noise.Low(ref s[4], Noise.Low(ref s[3], n, Noise.Pass(95f)), Noise.Pass(95f));
        return (s[1] - 0.8f * s[2]) * (1f + 0.35f * gust) + 1.3f * s[4] * (1f + 0.25f * slow);
    }, 0.1f);

    public static readonly SoundRecipe Rain = new("Deep: rain from below", 17f, 33631u, (ref Maker m) =>
    {
        var s = m.Bank(Noise.BubbleBank + 3);
        int e = Noise.BubbleBank;
        float n = m.White(), slow = Mathf.Clamp(Noise.Wander(ref s[e + 2], m.White(), Noise.Slow(1.7f)), -2f, 2f);
        float hiss = n - Noise.Low(ref s[e], n, Noise.Pass(1500f));
        return (0.5f * Noise.Low(ref s[e + 1], hiss, Noise.Pass(5200f)) + 0.16f * Noise.Bubbles(ref m, s, 0, 340f, 900f, 4200f, 0.0002f, 3f, 7f)) * (1f + 0.1f * slow);
    }, 0.1f);

    public static readonly SoundRecipe[] Crunch = SoundRecipe.Takes("Deep: parrotfish bite", 33641u, 8, (ref Maker m) =>
    {
        var s = m.Bank(2 * Noise.Mode + 3);
        const int e = 2 * Noise.Mode;
        if (m.t <= 0f)
        {
            Noise.Tune(s, 0, 540f * (1f + 0.2f * m.e), 0.006f, 1f);
            Noise.Tune(s, 1, 1230f * (1f - 0.15f * m.e), 0.003f, 0.8f);
        }
        float bite = 0f, n = m.White();
        for (int k = 0; k < 3; k++)
        {
            float t = m.t - 0.01f - k * (0.055f + 0.02f * m.e);
            if (t < 0f || t > 0.05f) continue;
            if (m.Unit() < 0.05f) s[e] = m.White();
            bite += (1f - 0.22f * k) * (1f - Noise.Decay(t, 0.003f)) * Noise.Decay(t, 0.02f);
        }
        s[e] *= 0.86f;
        float grit = (0.4f * n + 1.6f * s[e]) * bite;
        return Noise.Low(ref s[e + 1], grit, Noise.Pass(2600f)) + 0.7f * Noise.Ring(s, 0, 2, grit);
    }, 0.26f);

    public static readonly SoundRecipe[] Hull = SoundRecipe.Takes("Deep: a hull overhead", 33661u, 4, (ref Maker m) =>
    {
        float n = m.White(), t = m.t - 0.01f;
        Noise.Low(ref m.a, n, Noise.Pass(300f));
        return Noise.Knock(t, 92f * (1f + 0.08f * m.e), 0.13f) + 0.5f * Noise.Knock(t, 151f * (1f - 0.05f * m.e), 0.08f) + 0.25f * Noise.Knock(t, 243f, 0.04f) + 0.9f * m.a * Noise.Decay(t, 0.035f);
    }, 0.7f);

    public static readonly SoundRecipe[] Heart = SoundRecipe.Takes("Deep: heart", 33671u, 3, (ref Maker m) =>
    {
        float n = Noise.Low(ref m.b, Noise.Low(ref m.a, m.White(), Noise.Pass(190f)), Noise.Pass(190f));
        float Beat(float t, float hz, float wide) => t < 0f || t > wide ? 0f : Mathf.Sin(Mathf.PI * t / wide) * Mathf.Sin(Mathf.PI * t / wide) * (Mathf.Sin(2f * Mathf.PI * hz * t) + 0.45f * Mathf.Sin(2f * Mathf.PI * hz * 2.1f * t));
        float second = 0.31f + 0.012f * m.e;
        float first = Beat(m.t - 0.01f, 47f, 0.12f), then = Beat(m.t - second, 58f, 0.085f);
        return first + 0.6f * then + n * (3f * Mathf.Abs(first) + 2f * Mathf.Abs(then));
    }, 0.55f);

    public const float GrottoSeconds = 3f;
    static readonly float[] grottoHz = { 82.5f, 123.75f, 165f, 206.25f, 247.5f, 330f, 412.5f, 495f }, grottoLoud = { 0.5f, 0.7f, 0.9f, 1f, 1f, 1f, 0.8f, 0.5f }, grottoRings = { 0.62f, 0.6f, 0.55f, 0.5f, 0.45f, 0.36f, 0.28f, 0.22f };

    static bool Early(float t, int side) => t < 0.12f && Seeded.Unit(33692, (int)(t / 0.0015f), side) < 0.12f;

    public static float[] Grotto(bool right, int rate)
    {
        var made = new float[(int)(GrottoSeconds * rate)];
        float a = 0f, b = 0f, k = 1f - Mathf.Exp(-2f * Mathf.PI * 420f / rate);
        int side = right ? 2 : 1;
        for (int i = 0; i < made.Length; i++)
        {
            float t = i / (float)rate, comes = 1f - Mathf.Exp(-t / 0.16f), n = 2f * Seeded.Unit(33691, i, side) - 1f, sum = 0f;
            for (int h = 0; h < grottoHz.Length; h++) sum += grottoLoud[h] * Mathf.Exp(-t / grottoRings[h]) * Mathf.Sin(2f * Mathf.PI * grottoHz[h] * (1f + (right ? 0.0012f : -0.0012f)) * t + h * 1.3f + 0.35f * side);
            a += (n - a) * k;
            b += (a - b) * k;
            made[i] = comes * Mathf.Clamp01((GrottoSeconds - t) / 0.8f) * (sum + (5f * b + (Early(t, side) ? 4f * n : 0f)) * Mathf.Exp(-t / 0.4f));
        }
        float most = 0f;
        foreach (float hz in grottoHz)
        {
            double x = 0.0, y = 0.0, w = 2.0 * System.Math.PI * hz / rate;
            for (int i = 0; i < made.Length; i++)
            {
                x += made[i] * System.Math.Cos(w * i);
                y += made[i] * System.Math.Sin(w * i);
            }
            most = Mathf.Max(most, (float)System.Math.Sqrt(x * x + y * y));
        }
        float even = 1f / most;
        for (int i = 0; i < made.Length; i++) made[i] *= even;
        return made;
    }

    public static readonly SoundRecipe[] Loops = { Body, Swell, Rush, Rain };

    public static readonly (string name, SoundRecipe[] takes)[] Strokes = { ("crunch", Crunch), ("hull", Hull), ("heart", Heart), ("plop", CaveRecipes.IntoWater) };
}
