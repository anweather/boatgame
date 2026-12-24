using UnityEngine;

// The thunder's sound as plain sums (R04, T179), compiled by Unity and the core alike: a rumble for any strike and a crack on top for a near one (Lightning), made from numbers with their own fixed seeds (D2); behind -sound-2 (E1338) a roll by the strike's distance instead, cracking near and longer and duller far, coming in lumps. It comes from the middle of its bolt (From), a near one from a point, a far one from a broad piece of sky (DegreesWide).
public static class ThunderSound
{
    public const string Rumble = "Thunder: rumble", Crack = "Thunder: crack";
    public const float NearUnder = 2000f, MiddleUnder = 5000f, RollShare = 0.5f;

    public static readonly string[] Rolls = { "Thunder: near 1", "Thunder: near 2", "Thunder: middle 1", "Thunder: middle 2", "Thunder: far 1", "Thunder: far 2" };

    static readonly (float seconds, float cut, float crack, float rise, int lumps, float spread, float dies)[] bands =
    {
        (13f, 550f, 1f, 0.6f, 6, 1.4f, 4.5f),
        (15f, 450f, 0.25f, 1.2f, 6, 1.7f, 4.5f),
        (18f, 250f, 0f, 2.2f, 7, 2f, 6f),
    };

    public static (string name, float loud)[] Heard(float distance, double at)
    {
        float rumble = Mathf.Clamp01(2200f / Mathf.Max(distance, 1f));
        if (!NewSounds.On)
            return distance < 2500f ? new[] { (Rumble, rumble), (Crack, Mathf.Clamp01(700f / Mathf.Max(distance, 1f))) } : new[] { (Rumble, rumble) };
        int band = distance < NearUnder ? 0 : distance < MiddleUnder ? 1 : 2;
        int take = (int)System.Math.Floor(at * 3.7) & 1;
        return new[] { (Rolls[band * 2 + take], rumble * RollShare) };
    }

    public const float PointUnder = 1000f, WidestFrom = 8000f, Widest = 150f;

    public static float DegreesWide(float distance) => Widest * Mathf.Clamp01((distance - PointUnder) / (WidestFrom - PointUnder));

    public static Vector3 From(Vector3 head, Vector3 foot) => (head + foot) * 0.5f;

    public static float[] Samples(string name)
    {
        if (name == Rumble) return RumbleSamples();
        if (name == Crack) return CrackSamples();
        int i = System.Array.IndexOf(Rolls, name);
        return i < 0 ? null : RolledSamples(i / 2, i % 2);
    }

    public static float[] RolledSamples(int band, int take)
    {
        const int rate = 22050;
        var (seconds, cut, crack, rise, lumps, spread, dies) = bands[band];
        var data = new float[(int)(seconds * rate)];
        uint state = 1339u + (uint)(band * 2 + take) * 40503u + 7u;
        var when = new float[lumps];
        var size = new float[lumps];
        var grow = new float[lumps];
        var fall = new float[lumps];
        float at = rise * (0.7f + 0.6f * Unit(ref state));
        for (int k = 0; k < lumps; k++)
        {
            when[k] = at;
            size[k] = k == 0 ? 1f : (0.3f + 0.7f * Unit(ref state)) * Mathf.Exp(-(at - when[0]) / dies);
            grow[k] = (k == 0 ? rise : 0.3f + 0.5f * Unit(ref state)) * (0.6f + 0.2f * band);
            fall[k] = (0.4f + 0.8f * Unit(ref state)) * (1f + 0.3f * band);
            at += spread * (0.4f + 0.9f * Unit(ref state));
        }
        float k1 = 1f - Mathf.Exp(-2f * Mathf.PI * cut / rate), k2 = 1f - Mathf.Exp(-2f * Mathf.PI * 45f / rate), kTear = 1f - Mathf.Exp(-2f * Mathf.PI * 1500f / rate);
        float a = 0f, b = 0f, floor = 0f, tear = 0f, flutter = 0f, peak = 1e-6f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate, white = White(ref state);
            a += (white - a) * k1;
            b += (a - b) * k1;
            floor += (b - floor) * k2;
            flutter += (White(ref state) - flutter) * 0.002f;
            float since = t - when[0] + grow[0], swell = since <= 0f ? 0f : 0.3f * (since < grow[0] ? since / grow[0] : Mathf.Exp(-(since - grow[0]) / dies));
            for (int k = 0; k < lumps; k++)
            {
                float u = t - when[k] + grow[k];
                if (u <= 0f) continue;
                swell += size[k] * (u < grow[k] ? Mathf.Pow(u / grow[k], 2f) : Mathf.Exp(-(u - grow[k]) / fall[k]));
            }
            float tail = Mathf.Clamp01((data.Length - i) / (rate * 1.5f));
            float roll = (b - floor) * 8f * swell * (0.7f + 0.3f * Mathf.Clamp(flutter * 40f, -1f, 1f)) * tail;
            tear += (white - tear) * kTear;
            float ripping = crack * (Unit(ref state) < 400f * Mathf.Exp(-t / 0.35f) / rate ? 1f : 0f);
            float split = crack * (white - tear) * (Mathf.Exp(-t / 0.04f) + 0.4f * Mathf.Exp(-t / 0.3f)) * Mathf.Clamp01(t * 2000f);
            data[i] = roll + split + ripping * white * 2f;
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
        return data;
    }

    static float Unit(ref uint state) => (White(ref state) + 1f) * 0.5f;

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
