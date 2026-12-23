using System;

// One clip's samples read as a run that never ends (NeverTwice, -ears), handed out a block at a time to whoever plays it, on the audio thread: two stretches at most laid over each other, no memory asked for, the same from the same seed; the clip kept packed in sixteen bits, half the memory of what a mixer reads.
public sealed class EndlessRun
{
    const float Whole = 1f / 32767f;

    public static short[] Packed(float[] samples) => Array.ConvertAll(samples, x => (short)Math.Round(Math.Clamp(x, -1f, 1f) * 32767f));

    public static float[] Unpacked(short[] samples) => Array.ConvertAll(samples, x => x * Whole);

    readonly short[] clip;
    readonly int rate;
    readonly NeverTwice places;
    HeardStretch now, before;
    long at;

    public EndlessRun(short[] clip, int rate, int seed)
    {
        this.clip = clip;
        this.rate = rate;
        places = new NeverTwice(seed, clip.Length / (double)rate);
        now = places.Now;
    }

    public void Read(float[] into)
    {
        for (int i = 0; i < into.Length; i++, at++)
        {
            double t = at / (double)rate;
            if (t >= now.Ends - NeverTwice.Over)
            {
                before = now;
                now = places.After();
            }
            float x = At(now, t);
            if (t < before.Ends) x += At(before, t);
            into[i] = x;
        }
    }

    float At(in HeardStretch s, double t)
    {
        double since = t - s.at;
        return clip[(int)(((long)((s.from + since) * rate)) % clip.Length)] * Whole * NeverTwice.Share(since, s.lasts);
    }
}
