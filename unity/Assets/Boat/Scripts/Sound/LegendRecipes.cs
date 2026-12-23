using UnityEngine;

// The sounds of the creatures of legend as plain sums (K43, K45): the hush coming down on the birds' island (a rookery's thousand voices thinning, sinking and stopping, the last wings folded, and nothing), the rush of air under the great shadow with one slow beat in it, the one bird that calls first, a drip where something drank, and once, far off, a breath.
public static class LegendRecipes
{
    const float Turn = Mathf.PI * 2f;

    public static readonly SoundRecipe Hush = new("Legend: hush", 5.5f, 1633u, (ref Maker m) =>
    {
        float left = 1f - Mathf.SmoothStep(0f, 1f, m.t / 3.4f), sink = Mathf.Lerp(0.62f, 1f, left), sum = 0f;
        var s = m.Bank(42);
        for (int k = 0; k < 14; k++)
        {
            float stops = 0.5f + 2.9f * Seeded.Unit(1633, k, 1), every = 0.16f + 0.23f * Seeded.Unit(1633, k, 2);
            float into = (m.t + every * Seeded.Unit(1633, k, 3)) % every / every, hz = (780f + 1500f * Seeded.Unit(1633, k, 4)) * sink * (1.12f - 0.3f * into);
            s[k] = (s[k] + hz / Noise.Rate) % 1f;
            float calls = Mathf.Clamp01((stops - m.t) * 3f) * Mathf.Sin(Mathf.PI * into) * Mathf.Sin(Mathf.PI * into);
            sum += calls * (Mathf.Sin(s[k] * Turn) + 0.6f * Mathf.Sin(s[k] * 2f * Turn) + 0.4f * Mathf.Sin(s[k] * 3f * Turn)) * (0.5f + 0.5f * Seeded.Unit(1633, k, 5));
        }
        float air = m.White();
        Noise.Low(ref m.a, air, Noise.Pass(1500f));
        Noise.Low(ref m.b, m.a, Noise.Pass(260f));
        float wings = Mathf.Max(0f, Mathf.Sin(Turn * (9f * m.t - 0.8f * m.t * m.t))) * Mathf.SmoothStep(0f, 1f, m.t / 0.8f) * (1f - Mathf.SmoothStep(0f, 1f, (m.t - 2.4f) / 1.9f));
        return 0.055f * sum + 0.9f * (m.a - m.b) * (0.5f * left + 0.55f * wings);
    }, 0.09f);

    public static readonly SoundRecipe Rush = new("Legend: rush", 8f, 1634u, (ref Maker m) =>
    {
        float come = Mathf.SmoothStep(0f, 1f, m.t / 3f), gone = 1f - Mathf.SmoothStep(0f, 1f, (m.t - 3.8f) / 4f), swell = come * come * gone;
        float beat = 1f + 0.55f * Mathf.Sin(Turn * Mathf.Clamp01((m.t - 2.2f) / 3f)) * Mathf.Clamp01((m.t - 2.2f) * 4f);
        float w = m.White();
        Noise.Low(ref m.a, w, Noise.Pass(90f + 520f * swell));
        Noise.Low(ref m.b, m.a, Noise.Pass(90f + 520f * swell));
        Noise.Low(ref m.c, m.b, Noise.Pass(38f));
        Noise.Low(ref m.d, w, Noise.Pass(2600f));
        float grass = (w - m.d) * 0.05f * swell * swell * (0.6f + 0.4f * Mathf.Sin(Turn * 5.3f * m.t + 2f * Mathf.Sin(m.t * 3.1f)));
        return swell * beat * (3.2f * (m.b - m.c) + 2.2f * m.c) + grass;
    }, 0.13f);

    public static readonly SoundRecipe FirstBird = new("Legend: first bird", 1.7f, 1635u, (ref Maker m) =>
    {
        float one = Call(m.t - 0.05f, 0.24f), two = Call(m.t - 0.95f, 0.42f), into = m.t < 0.8f ? (m.t - 0.05f) / 0.24f : (m.t - 0.95f) / 0.42f;
        m.a = (m.a + (1750f - 420f * Mathf.Clamp01(into) + 60f * Mathf.Sin(Turn * 27f * m.t)) / Noise.Rate) % 1f;
        float voice = Mathf.Sin(m.a * Turn) + 0.55f * Mathf.Sin(m.a * 2f * Turn) + 0.3f * Mathf.Sin(m.a * 3f * Turn);
        Noise.Low(ref m.b, m.White(), Noise.Pass(3400f));
        return (0.45f * one + two) * (voice * (0.75f + 0.25f * Mathf.Sin(Turn * 41f * m.t)) + 0.22f * m.b);
    });

    static float Call(float t, float takes) => t <= 0f || t >= takes ? 0f : Mathf.Pow(Mathf.Sin(Mathf.PI * t / takes), 0.7f);

    public static readonly SoundRecipe Drip = new("Legend: drip", 0.6f, 1636u, (ref Maker m) =>
    {
        float t = m.t - 0.01f, u = m.t - 0.17f;
        m.a = (m.a + (980f + 900f * Mathf.Clamp01(t / 0.05f)) / Noise.Rate) % 1f;
        m.b = (m.b + (1340f + 700f * Mathf.Clamp01(u / 0.04f)) / Noise.Rate) % 1f;
        return Mathf.Clamp01(t * 400f) * Noise.Decay(t, 0.035f) * Mathf.Sin(m.a * Turn) + 0.35f * Mathf.Clamp01(u * 400f) * Noise.Decay(u, 0.03f) * Mathf.Sin(m.b * Turn);
    });

    public static readonly SoundRecipe Breath = new("Legend: breath", 3.2f, 1637u, (ref Maker m) =>
    {
        float drawn = Mathf.Sin(Mathf.PI * Mathf.Clamp01(m.t / 1.1f)), let = Mathf.SmoothStep(0f, 1f, (m.t - 1.25f) / 0.18f) * Noise.Decay(Mathf.Max(0f, m.t - 1.4f), 0.5f);
        float w = m.White(), flutter = 1f + 0.45f * Mathf.Sin(Turn * 17f * m.t) * Mathf.Clamp01((m.t - 1.4f) * 4f);
        Noise.Low(ref m.a, w, Noise.Pass(620f));
        Noise.Low(ref m.b, m.a, Noise.Pass(180f));
        Noise.Low(ref m.c, w, Noise.Pass(1500f));
        return 0.35f * drawn * (m.c - m.a) + let * flutter * (1.9f * (m.a - m.b) + 0.9f * m.b);
    });
}
