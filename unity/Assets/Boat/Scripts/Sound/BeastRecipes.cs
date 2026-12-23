using UnityEngine;

// The island of dinosaurs' sounds from numbers (K44, #1634), asked for by name (DinosaurVoices): a long-neck's foot (a thud that starts at a knee's height and sinks under hearing, and what it crushes), its call (a throat as long as a street: pulses at forty a second with two hollows of the throat in them, rising and falling once, and the island's answer behind it), the calf's (the same, an octave and a half up and unsure), leaves stripped off a bough, the chew, the fall of its whole weight lying down; the pack's click (a hollow bill shut three times) and its rush (feet, and breath let out).
public static class BeastRecipes
{
    const float Tau = Mathf.PI * 2f;

    static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Thud(float t, float hz, float drop, float seconds) => t < 0f ? 0f : Mathf.Sin(Tau * (hz * t + drop * 0.05f * (1f - Mathf.Exp(-t / 0.05f)))) * Mathf.Exp(-t / seconds) * Mathf.Clamp01(t * 300f);

    static float Throat(float t, float seconds, float low, float rise, float hollowA, float hollowB, float unsure)
    {
        if (t < 0f || t > seconds) return 0f;
        float u = t / seconds, bend = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f));
        float turns = low * t + rise * seconds * (0.5f - 0.5f * Mathf.Cos(Mathf.PI * u)) * 0.64f + unsure * Mathf.Sin(t * 17f) * 0.35f, sum = 0f, hz = low + rise * bend;
        for (int k = 1; k <= 14; k++)
        {
            float at = hz * k, a = (at - hollowA) / (hollowA * 0.32f), b = (at - hollowB) / (hollowB * 0.24f);
            float loud = 0.16f / k + 0.75f / (1f + a * a) + 0.42f / (1f + b * b);
            sum += loud * Mathf.Sin(Tau * turns * k + k * k * 0.7f) / Mathf.Sqrt(k);
        }
        return sum * S(0f, 0.16f, u) * (1f - S(0.62f, 1f, u)) * (1f + 0.18f * Mathf.Sin(Tau * 9.5f * t));
    }

    public static readonly (string group, SoundRecipe recipe)[] All =
    {
        ("Beast", new SoundRecipe("Long-neck: step", 1.9f, 1634u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.035f;
            m.b += (m.White() - m.b) * 0.22f;
            float crush = Mathf.Max(0f, Mathf.Sin(m.t * 190f) * Mathf.Sin(m.t * 73f + 1f)) * Noise.Decay(m.t - 0.02f, 0.11f);
            return 0.95f * Thud(m.t, 27f, 34f, 0.42f) + 0.5f * Thud(m.t, 52f, 46f, 0.17f) + 0.22f * Thud(m.t - 0.012f, 96f, 50f, 0.07f) + 2.1f * m.a * Noise.Decay(m.t, 0.2f) + 0.14f * (m.White() - m.b) * crush;
        })),
        ("Beast", new SoundRecipe("Long-neck: call", 7f, 1637u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.03f;
            float near = Throat(m.t, 4.2f, 36f, 15f, 118f, 265f, 0f), far = 0.34f * Throat(m.t - 0.62f, 4.2f, 36f, 15f, 104f, 210f, 0f) + 0.2f * Throat(m.t - 1.45f, 4.2f, 36f, 15f, 92f, 180f, 0f) + 0.11f * Throat(m.t - 2.5f, 4.2f, 36f, 15f, 84f, 160f, 0f);
            return near + far + 0.9f * m.a * S(0f, 0.7f, m.t) * (1f - S(2.4f, 4.6f, m.t));
        })),
        ("Beast", new SoundRecipe("Long-neck: calf", 2.2f, 1639u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.08f;
            return Throat(m.t, 1.5f, 112f, 62f, 330f, 760f, 1f) + 0.22f * Throat(m.t - 0.34f, 1.5f, 112f, 62f, 280f, 600f, 1f) + 0.35f * m.a * S(0f, 0.3f, m.t) * (1f - S(0.9f, 1.6f, m.t));
        })),
        ("Beast", new SoundRecipe("Long-neck: tears", 3.4f, 1643u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.1f;
            m.b += (m.a - m.b) * 0.1f;
            m.c += (m.White() - m.c) * 0.0016f;
            float pulls = 0f;
            for (int k = 0; k < 3; k++) pulls += S(0f, 0.2f, m.t - k * 1.02f) * Noise.Decay(m.t - k * 1.02f - 0.25f, 0.2f);
            float ripped = Mathf.Max(0f, Mathf.Sin(m.t * 230f + 40f * m.c)) * Mathf.Max(0f, Mathf.Sin(m.t * 47f));
            return pulls * ((m.White() - m.a) * 0.34f * (0.35f + ripped) + 0.8f * (m.a - m.b)) + 0.55f * Noise.Knock(m.t - 2.32f, 148f, 0.09f) + 0.4f * (m.White() - m.a) * (Noise.Decay(m.t - 2.32f, 0.012f) + 0.5f * Noise.Decay(m.t - 2.41f, 0.01f)) + 0.2f * (m.White() - m.a) * Noise.Decay(m.t - 2.4f, 0.3f) * (0.5f + 0.5f * Mathf.Sin(m.t * 29f));
        })),
        ("Beast", new SoundRecipe("Long-neck: chews", 1.7f, 1649u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.16f;
            m.b += (m.a - m.b) * 0.05f;
            float bites = 0f;
            for (int k = 0; k < 2; k++) bites += S(0f, 0.09f, m.t - k * 0.62f) * Noise.Decay(m.t - k * 0.62f - 0.1f, 0.11f);
            return bites * (1.9f * (m.a - m.b) * (0.4f + Mathf.Max(0f, Mathf.Sin(m.t * 310f) * Mathf.Sin(m.t * 91f))) + 0.12f * (m.White() - m.a)) + 0.3f * Thud(m.t - 0.05f, 74f, 20f, 0.06f) + 0.26f * Thud(m.t - 0.67f, 70f, 20f, 0.06f);
        })),
        ("Beast", new SoundRecipe("Long-neck: lies down", 5.6f, 1657u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.03f;
            m.b += (m.White() - m.b) * 0.18f;
            float falls = Mathf.Max(0f, Mathf.Sin(m.t * 88f) * Mathf.Sin(m.t * 31f + 0.7f)) * (Noise.Decay(m.t - 0.9f, 0.5f) + 0.7f * Noise.Decay(m.t - 1.75f, 0.7f));
            float body = Thud(m.t - 0.9f, 31f, 30f, 0.55f) + 0.9f * Thud(m.t - 1.72f, 25f, 26f, 0.8f) + 0.4f * Thud(m.t - 1.74f, 58f, 40f, 0.25f);
            float breath = S(2.4f, 3.1f, m.t) * (1f - S(3.6f, 5.4f, m.t));
            return body + 3.2f * m.a * (Noise.Decay(m.t - 0.9f, 0.4f) + 1.2f * Noise.Decay(m.t - 1.72f, 0.7f)) + 0.24f * (m.White() - m.b) * falls + 0.34f * Throat(m.t, 1.1f, 33f, 5f, 96f, 190f, 0f) + breath * (1.5f * m.a + 0.18f * m.b);
        })),
        ("Beast", new SoundRecipe("Raptor: click", 0.42f, 1663u, (ref Maker m) =>
        {
            float sum = 0f;
            foreach (var (at, loud) in new[] { (0f, 1f), (0.047f, 0.62f), (0.081f, 0.8f) })
                sum += loud * (Noise.Knock(m.t - at, 1180f, 0.012f) + 0.65f * Noise.Knock(m.t - at, 2260f, 0.006f) + 0.45f * Noise.Knock(m.t - at, 610f, 0.02f) + 0.3f * m.White() * Noise.Decay(m.t - at, 0.0016f));
            return sum;
        })),
        ("Beast", new SoundRecipe("Raptor: rush", 1.7f, 1667u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            m.b += (m.a - m.b) * 0.12f;
            float feet = 0f;
            for (int k = 0; k < 8; k++) feet += Thud(m.t - k * 0.2f, 88f, 60f, 0.035f) + 0.35f * m.White() * Noise.Decay(m.t - k * 0.2f, 0.012f);
            return 0.7f * feet + (m.a - m.b) * 1.1f * S(0.1f, 0.9f, m.t) * (1f - S(1.2f, 1.7f, m.t));
        })),
    };
}
