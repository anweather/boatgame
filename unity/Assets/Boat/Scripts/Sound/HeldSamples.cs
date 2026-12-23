using System;

// A run of samples kept in sixteen bits (-ears): half the memory of what a mixer reads, read back a sample at a time or a cut at a time; how the banks and the loops are held while they wait to be heard.
public sealed class HeldSamples
{
    const float Whole = 1f / 32767f;

    public readonly short[] all;
    public readonly int rate;

    public HeldSamples(short[] all, int rate = Noise.Rate)
    {
        this.all = all;
        this.rate = rate;
    }

    public int Length => all.Length;

    public float Seconds => all.Length / (float)rate;

    public float this[int i] => all[i] * Whole;

    public static short Of(float x) => (short)Math.Round(Math.Clamp(x, -1f, 1f) * 32767f);

    public static HeldSamples Of(float[] samples) => new(Array.ConvertAll(samples, Of));

    public float[] Cut(int from, int length)
    {
        var cut = new float[Math.Max(0, Math.Min(length, all.Length - from))];
        for (int i = 0; i < cut.Length; i++) cut[i] = all[from + i] * Whole;
        return cut;
    }

    public float[] Unpacked() => Cut(0, all.Length);
}
