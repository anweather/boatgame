using UnityEngine;

// The castle island's own sounds from numbers (#1823), asked for by name (CastleIsle/CastleHeard), so nothing is made of them until its island is near: a bamboo cane that knocks on another (a hollow tube's few notes, gone in a twentieth of a second), a wide cane that pours itself out and strikes a stone, the temple's hanging bell struck by a beam (a deep note that beats slowly, its higher ones dying first), frogs of the flooded fields calling in a row, a crow. Nobody has judged them by ear.
public static class CastleRecipes
{
    public const string Mark = "Castle: ";
    const float Tau = Mathf.PI * 2f;

    static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Tube(float t, float hz, float rings) => t < 0f ? 0f : Mathf.Clamp01(t * 2500f) * (Noise.Knock(t, hz, rings) + 0.5f * Noise.Knock(t, hz * 2.02f, rings * 0.45f) + 0.3f * Noise.Knock(t, hz * 3.11f, rings * 0.28f) + 0.16f * Noise.Knock(t, hz * 4.6f, rings * 0.16f));

    static SoundRecipe Cane(int take, float hz, float again, float softer) => new($"Castle: bamboo {take}", 0.5f, 18230u + (uint)take, (ref Maker m) =>
    {
        float w = m.White();
        Noise.Low(ref m.a, w, Noise.Pass(3200f));
        return Tube(m.t, hz, 0.046f) + softer * Tube(m.t - again, hz * 1.13f, 0.036f) + 0.3f * Tube(m.t, hz * 0.43f, 0.03f) + 0.4f * m.a * (Noise.Decay(m.t, 0.0025f) + softer * Noise.Decay(m.t - again, 0.002f));
    });

    static SoundRecipe Frog(int take, float hz, float each, int calls) => new($"Castle: frogs {take}", 2.9f, 18240u + (uint)take, (ref Maker m) =>
    {
        int n = (int)(m.t / each);
        float into = Mathf.Max(0f, m.t - n * each), lasts = each * 0.62f, swell = S(0f, 3f, n + 1f) * (1f - S(calls - 2f, calls, n));
        if (n >= calls || into > lasts) return 0f;
        float u = into / lasts, open = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.7f)), own = hz * (1f + 0.03f * Seeded.Unit(take, n, 18243) + 0.05f * u);
        float fold = 0.35f + 0.65f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Tau * 78f * into)), 1.5f);
        return swell * open * fold * (0.55f * Mathf.Sin(Tau * own * 0.5f * into) + Mathf.Sin(Tau * own * into) + 0.5f * Mathf.Sin(Tau * own * 2.01f * into) + 0.12f * m.White());
    });

    static SoundRecipe Caws(int take, int calls, float hz) => new($"Castle: crow {take}", 0.62f * calls + 0.35f, 18250u + (uint)take, (ref Maker m) =>
    {
        const float Each = 0.62f;
        int n = Mathf.Min((int)(m.t / Each), calls - 1);
        float into = Mathf.Max(0f, m.t - n * Each), lasts = 0.36f + 0.05f * Seeded.Unit(take, n, 18253), u = into / lasts;
        float w = m.White();
        Noise.Low(ref m.b, w, Noise.Pass(26f));
        m.a = (m.a + hz * (1.06f - 0.2f * u * u + 0.05f * Mathf.Sin(Mathf.PI * u) + 1.4f * m.b) / Noise.Rate) % 1f;
        if (u > 1f) return 0f;
        float sum = 0f;
        for (int k = 1; k <= 12; k++)
        {
            float at = hz * k, first = (at - 1250f) / 360f, second = (at - 2300f) / 520f;
            sum += (0.1f / k + 1f / (1f + first * first) + 0.55f / (1f + second * second)) * Mathf.Sin(Tau * m.a * k + k * k * 0.5f);
        }
        float rough = 0.62f + 0.38f * Mathf.Sin(Tau * 64f * into + 2.5f * Mathf.Sin(Tau * 19f * into));
        return S(0f, 0.12f, u) * (1f - S(0.6f, 1f, u)) * (sum * rough * 0.4f + 0.22f * w * (1f - u));
    });

    static readonly (float ratio, float loud, float rings, float beats)[] bell = { (0.5f, 0.55f, 5.6f, 0.31f), (1f, 1f, 4.4f, 0.47f), (1.21f, 0.34f, 3.1f, 0.6f), (1.98f, 0.5f, 2.3f, 0.8f), (2.74f, 0.36f, 1.4f, 1.1f), (3.9f, 0.26f, 0.8f, 1.5f), (5.3f, 0.17f, 0.42f, 2.1f), (7.1f, 0.1f, 0.2f, 2.7f) };

    static readonly SoundRecipe rung = new("Castle: bell", 15f, 18260u, (ref Maker m) =>
    {
        const float Hz = 132f;
        float sum = 0f, w = m.White();
        foreach (var (ratio, loud, rings, beats) in bell) sum += loud * Mathf.Exp(-m.t / rings) * (Mathf.Sin(Tau * Hz * ratio * m.t) + 0.55f * Mathf.Sin(Tau * (Hz * ratio + beats) * m.t + 0.8f));
        Noise.Low(ref m.a, w, Noise.Pass(420f));
        return (S(0f, 0.012f, m.t) * sum * 0.35f + 1.3f * m.a * Noise.Decay(m.t, 0.03f) + 0.35f * Noise.Knock(m.t, 88f, 0.07f)) * (1f - S(12.5f, 15f, m.t));
    });

    static readonly SoundRecipe pours = new("Castle: spout pours", 1.5f, 18261u, (ref Maker m) =>
    {
        float w = m.White(), runs = S(0f, 0.18f, m.t) * (1f - S(0.55f, 1.4f, m.t));
        Noise.Low(ref m.a, w, Noise.Pass(2600f));
        Noise.Low(ref m.b, m.a, Noise.Pass(420f));
        Noise.Low(ref m.c, m.White(), Noise.Pass(30f));
        float drops = Mathf.Max(0f, Mathf.Sin(Tau * (31f * m.t + 6f * m.c)));
        return runs * ((m.a - m.b) * (0.6f + 0.8f * drops) + 0.25f * Mathf.Sin(Tau * (640f + 900f * m.c) * m.t) * drops * drops);
    });

    static readonly SoundRecipe knocks = new("Castle: spout knocks", 0.6f, 18262u, (ref Maker m) =>
    {
        float w = m.White();
        Noise.Low(ref m.a, w, Noise.Pass(2400f));
        return Tube(m.t, 392f, 0.075f) + 0.22f * Tube(m.t - 0.13f, 398f, 0.05f) + 0.07f * Tube(m.t - 0.225f, 400f, 0.04f) + 0.5f * Noise.Knock(m.t, 168f, 0.04f) + 0.5f * m.a * Noise.Decay(m.t, 0.003f);
    });

    public static readonly (string group, SoundRecipe recipe)[] All =
    {
        ("Ashore", Cane(1, 760f, 0.085f, 0.5f)), ("Ashore", Cane(2, 610f, 0.16f, 0.35f)), ("Ashore", Cane(3, 930f, 0.052f, 0.7f)),
        ("Ashore", pours), ("Ashore", knocks), ("Bell", rung),
        ("Ashore", Frog(1, 1720f, 0.21f, 12)), ("Ashore", Frog(2, 1480f, 0.25f, 10)), ("Ashore", Frog(3, 1950f, 0.18f, 14)),
        ("Ashore", Caws(1, 2, 505f)), ("Ashore", Caws(2, 3, 540f)), ("Ashore", Caws(3, 1, 470f)),
    };
}
