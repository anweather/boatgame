using UnityEngine;

// The thunder's sound as plain sums (R04, T179), compiled by Unity and the core alike: a rumble for any strike and a crack on top for a near one (Lightning), made from numbers with their own fixed seeds (D2).
public static class ThunderSound
{
    public static float[] RumbleSamples()
    {
        const int rate = 22050;
        var data = new float[rate * 8];
        uint state = 987654321u;
        float low = 0f, lower = 0f, lump = 0f, peak = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            low += (White(ref state) - low) * 0.03f;
            lower += (low - lower) * 0.03f;
            lump += (White(ref state) - lump) * 0.0006f;
            float swell = (1f - Mathf.Exp(-t / 0.06f)) * Mathf.Exp(-t / 2.4f) * Mathf.Clamp(1f + lump * 45f, 0.25f, 2f);
            data[i] = lower * swell;
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
        return data;
    }

    public static float[] CrackSamples()
    {
        const int rate = 22050;
        var data = new float[rate];
        uint state = 192837465u;
        float low = 0f, peak = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate, white = White(ref state);
            low += (white - low) * 0.25f;
            data[i] = (white * 0.5f + low) * (Mathf.Exp(-t / 0.05f) + 0.35f * Mathf.Exp(-t / 0.3f));
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
        return data;
    }

    static float White(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state >> 8) / 8388608f - 1f;
    }
}
