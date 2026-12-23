using UnityEngine;

// The echoes round a sound made from numbers (#1628): a room or open country, as its first echoes (each a delay, a share and a dullness) and a tail of eight crossed delays that dies in so many seconds, duller as it goes. Named places: a hut, the open, a cliff over water, a hall of ribs, the arch at the new home. A plain sum over the samples, compiled by Unity and the core alike.
public readonly struct Echo
{
    public readonly float straight, tail, dies, dull, size;
    public readonly float[] first;

    public Echo(float straight, float tail, float dies, float dull, float size, params float[] first)
    {
        this.straight = straight;
        this.tail = tail;
        this.dies = dies;
        this.dull = dull;
        this.size = size;
        this.first = first;
    }
}

public static class Echoes
{
    public static readonly Echo Hut = new(1f, 0.16f, 0.32f, 2600f, 0.45f, 0.0067f, 0.32f, 3500f, 0.0113f, 0.26f, 3000f, 0.0171f, 0.2f, 2600f, 0.0239f, 0.14f, 2200f);
    public static readonly Echo Open = new(1f, 0.035f, 0.5f, 1500f, 1.4f, 0.0041f, 0.3f, 2600f, 0.061f, 0.05f, 1500f, 0.137f, 0.035f, 1100f);
    public static readonly Echo Cliffs = new(1f, 0.1f, 2.4f, 1100f, 3f, 0.0093f, 0.25f, 2200f, 0.62f, 0.26f, 1300f, 1.04f, 0.14f, 1000f, 1.71f, 0.09f, 800f, 2.48f, 0.045f, 650f);
    public static readonly Echo Ribs = new(1f, 0.22f, 1.5f, 2300f, 1.5f, 0.017f, 0.24f, 3000f, 0.031f, 0.2f, 2700f, 0.047f, 0.15f, 2400f);
    public static readonly Echo Hull = new(1f, 0.2f, 0.7f, 1700f, 0.8f, 0.009f, 0.3f, 2400f, 0.019f, 0.24f, 2000f);
    public static readonly Echo Arch = new(1f, 0.24f, 3.4f, 1900f, 3.2f, 0.021f, 0.2f, 2600f, 0.21f, 0.16f, 1900f, 0.43f, 0.12f, 1500f, 0.66f, 0.07f, 1200f);

    static readonly float[] lines = { 0.0297f, 0.0371f, 0.0411f, 0.0437f, 0.0503f, 0.0571f, 0.0613f, 0.0683f };

    public static float[] In(Echo air, float[] dry)
    {
        int n = dry.Length;
        var made = new float[n];
        for (int i = 0; i < n; i++) made[i] = dry[i] * air.straight;
        for (int e = 0; e + 2 < air.first.Length; e += 3)
        {
            int late = (int)(air.first[e] * Noise.Rate);
            float share = air.first[e + 1], k = Noise.Pass(air.first[e + 2]), a = 0f, b = 0f;
            for (int i = late; i < n; i++)
            {
                Noise.Low(ref a, dry[i - late], k);
                made[i] += share * Noise.Low(ref b, a, k);
            }
        }
        if (air.tail <= 0f) return made;
        var held = new float[lines.Length][];
        float[] damped = new float[lines.Length], gain = new float[lines.Length], read = new float[lines.Length];
        var at = new int[lines.Length];
        for (int l = 0; l < lines.Length; l++)
        {
            float seconds = lines[l] * air.size;
            held[l] = new float[Mathf.Max(8, (int)(seconds * Noise.Rate))];
            gain[l] = Mathf.Pow(10f, -3f * seconds / air.dies);
        }
        float dull = Noise.Pass(air.dull), low = 0f;
        for (int i = 0; i < n; i++)
        {
            float x = Noise.Low(ref low, dry[i], dull), all = 0f, heard = 0f;
            for (int l = 0; l < lines.Length; l++)
            {
                read[l] = Noise.Low(ref damped[l], held[l][at[l]], Mathf.Min(1f, dull * 1.6f)) * gain[l];
                all += read[l];
                heard += (l & 1) == 0 ? read[l] : -read[l];
            }
            all *= 2f / lines.Length;
            for (int l = 0; l < lines.Length; l++)
            {
                held[l][at[l]] = x + read[l] - all;
                if (++at[l] == held[l].Length) at[l] = 0;
            }
            made[i] += heard * air.tail;
        }
        return made;
    }
}
