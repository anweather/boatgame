using UnityEngine;

// The voices of the animals people keep (#99) as plain sums: the cock's four notes, the last one long and falling; the hen's talk, short clucks and now and then one drawn out; her squawk; an old dog's one hoarse bark; his claws on planks. What needs no recording is made of wood and noise: his tail on the boards, his scratching, a breath let go, and the breath of a dog and a pig asleep. Each voice is a buzz of harmonics through the hollows of a throat, so it is somebody and not a whistle.
public static class YardRecipes
{
    static float Buzz(float turns, float hz, float low, float wide, float high, float wideHigh)
    {
        float sum = 0f, all = 0f;
        for (int h = 1; h <= 14; h++)
        {
            float f = h * hz;
            if (f > 9000f) break;
            float a = (f - low) / wide, b = (f - high) / wideHigh, loud = (Mathf.Exp(-a * a) + 0.55f * Mathf.Exp(-b * b) + 0.06f) / Mathf.Sqrt(h);
            sum += loud * Mathf.Sin(2f * Mathf.PI * Mathf.Repeat(turns * h, 1f));
            all += loud;
        }
        return sum / Mathf.Max(all, 0.2f);
    }

    static float Swell(float t, float seconds, float up, float down) => t <= 0f || t >= seconds ? 0f : Mathf.Clamp01(t / up) * Mathf.Clamp01((seconds - t) / down);

    static float Turn(float t, float from, float to, float seconds) => from * t + (to - from) * t * t / (2f * seconds);

    static readonly (float at, float seconds, float from, float to, float loud)[] crow = { (0.02f, 0.2f, 430f, 560f, 0.6f), (0.27f, 0.13f, 610f, 640f, 0.75f), (0.44f, 0.34f, 640f, 860f, 0.95f), (0.83f, 1.25f, 880f, 520f, 1f) };

    public static float Crow(ref Maker m)
    {
        float sum = 0f, breath = m.White();
        foreach (var n in crow)
        {
            float t = m.t - n.at;
            if (t <= 0f || t >= n.seconds) continue;
            float hz = n.from + (n.to - n.from) * t / n.seconds, rough = 1f - 0.3f * (0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 47f * t)) * Mathf.Clamp01(t * 3f);
            sum += n.loud * Swell(t, n.seconds, 0.03f, n.seconds > 1f ? 0.5f : 0.05f) * (rough * Buzz(Turn(t, n.from, n.to, n.seconds) + 0.012f * Mathf.Sin(2f * Mathf.PI * 6f * t), hz, 1500f, 700f, 3100f, 900f) + 0.05f * breath);
        }
        return 0.95f * sum;
    }

    static readonly (float at, float seconds, float hz, float loud)[] talk = { (0.02f, 0.07f, 410f, 0.6f), (0.2f, 0.06f, 380f, 0.5f), (0.43f, 0.07f, 430f, 0.7f), (0.58f, 0.06f, 390f, 0.5f), (0.86f, 0.42f, 520f, 0.9f) };

    public static float HenTalk(ref Maker m)
    {
        float sum = 0f;
        foreach (var n in talk)
        {
            float t = m.t - n.at;
            if (t <= 0f || t >= n.seconds) continue;
            bool drawn = n.seconds > 0.2f;
            float to = n.hz * (drawn ? 0.72f : 0.8f), rough = 1f - 0.35f * (0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 33f * t));
            sum += n.loud * Swell(t, n.seconds, 0.008f, drawn ? 0.25f : 0.04f) * rough * Buzz(Turn(t, n.hz, to, n.seconds), Mathf.Lerp(n.hz, to, t / n.seconds), 1100f, 450f, 2400f, 700f);
        }
        return 0.8f * sum;
    }

    public static float Squawk(ref Maker m)
    {
        float sum = 0f, white = m.White();
        m.a += (white - m.a) * 0.45f;
        for (int k = 0; k < 2; k++)
        {
            float t = m.t - 0.01f - 0.34f * k, seconds = k == 0 ? 0.27f : 0.5f;
            if (t <= 0f || t >= seconds) continue;
            float from = k == 0 ? 620f : 860f, to = k == 0 ? 980f : 560f, rough = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 62f * t);
            sum += Swell(t, seconds, 0.015f, 0.14f) * ((1f - 0.5f * rough) * Buzz(Turn(t, from, to, seconds), Mathf.Lerp(from, to, t / seconds), 1700f, 700f, 3400f, 1100f) + 0.22f * (white - m.a));
        }
        return 0.95f * sum;
    }

    public static float Bark(ref Maker m)
    {
        float white = m.White(), t = m.t;
        m.a += (white - m.a) * 0.22f;
        const float seconds = 0.3f;
        float rises = Mathf.Min(t, 0.05f), falls = Mathf.Max(0f, t - 0.05f), turns = Turn(rises, 250f, 440f, 0.05f) + Turn(falls, 440f, 210f, seconds), hz = t < 0.05f ? 250f + 3800f * t : 440f - 230f * falls / seconds;
        float rough = 1f - 0.4f * (0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 71f * t));
        return 0.95f * Swell(t, seconds, 0.012f, 0.2f) * (rough * Buzz(turns, hz, 760f, 380f, 1700f, 600f) + 0.5f * m.a);
    }

    public static float Claws(ref Maker m)
    {
        float sum = 0f, white = m.White();
        for (int k = 0; k < 3; k++)
        {
            float t = m.t - 0.002f - 0.017f * k;
            sum += (0.34f - 0.07f * k) * (Noise.Knock(t, 3350f + 720f * k, 0.004f) + 0.7f * Noise.Knock(t, 5100f - 410f * k, 0.003f) + (t > 0f ? 0.3f * white * Noise.Decay(t, 0.0015f) : 0f));
        }
        return sum + 0.4f * Noise.Knock(m.t, 215f, 0.018f) + 0.2f * Noise.Knock(m.t, 540f, 0.009f);
    }

    public static float Tail(ref Maker m)
    {
        m.a += (m.White() - m.a) * 0.12f;
        float t = m.t - 0.004f;
        return 0.6f * Noise.Knock(t, 128f, 0.035f) + 0.32f * Noise.Knock(t, 231f, 0.022f) + 0.14f * Noise.Knock(t, 517f, 0.009f) + (t > 0f ? 1.1f * m.a * Noise.Decay(t, 0.02f) : 0f);
    }

    public static float Scratch(ref Maker m)
    {
        float white = m.White(), sum = 0f;
        m.a += (white - m.a) * 0.5f;
        m.b += (white - m.b) * 0.09f;
        for (int k = 0; k < 5; k++)
        {
            float t = m.t - 0.01f - 0.142f * k - 0.009f * (k % 2);
            sum += (0.8f + 0.2f * (k % 3) / 2f) * Swell(t, 0.095f, 0.02f, 0.06f) * (m.a - m.b) * (0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 88f * t)) + 0.16f * Noise.Knock(t - 0.07f, 96f, 0.02f);
        }
        return 0.7f * sum;
    }

    public static float Sigh(ref Maker m)
    {
        float t = m.t - 0.01f, white = m.White();
        m.a += (white - m.a) * Mathf.Lerp(0.22f, 0.07f, Mathf.Clamp01(t / 1.1f));
        m.b += (m.a - m.b) * 0.03f;
        return 2.4f * Swell(t, 1.2f, 0.09f, 0.95f) * (m.a - m.b);
    }

    public static float Asleep(ref Maker m, float drawn, float let, float dark, float flutter)
    {
        const float Rest = 0.25f;
        float white = m.White(), t = m.t - 0.01f, u = t - drawn - Rest;
        m.a += (white - m.a) * (u < 0f ? dark : dark * 0.6f);
        m.b += (m.a - m.b) * 0.03f;
        float late = Mathf.Clamp01((t - 0.35f * drawn) / (0.4f * drawn)), rough = 1f - 0.6f * late * (0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * flutter * t));
        return 2.2f * (m.a - m.b) * (Swell(t, drawn, 0.6f * drawn, 0.25f * drawn) * rough + 0.8f * Swell(u, let, 0.15f * let, 0.8f * let));
    }
}
