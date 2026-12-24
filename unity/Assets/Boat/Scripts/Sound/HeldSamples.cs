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

    public static short Of(float x) => (short)(int)Math.Round(Math.Clamp(x, -1f, 1f) * 32767f);

    public static HeldSamples Of(float[] samples) => Of(samples, 1f);

    public static HeldSamples Of(float[] samples, float most)
    {
        var all = new short[samples.Length];
        for (int i = 0; i < all.Length; i++) all[i] = Of(samples[i] / most);
        return new HeldSamples(all);
    }

    public static float Loudest(float[] samples)
    {
        float most = 1e-6f;
        for (int i = 0; i < samples.Length; i++) most = Math.Max(most, Math.Abs(samples[i]));
        return most;
    }

    public float[] Cut(int from, int length, float most = 1f)
    {
        var cut = new float[Math.Max(0, Math.Min(length, all.Length - from))];
        for (int i = 0; i < cut.Length; i++) cut[i] = all[from + i] * Whole * most;
        return cut;
    }

    public float[] Unpacked(float most = 1f) => Cut(0, all.Length, most);
}
