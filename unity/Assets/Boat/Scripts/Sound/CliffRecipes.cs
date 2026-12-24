using UnityEngine;

// The sounds a fresh scar on a cliff makes, from numbers (#1661), asked for by name (Sounds): the crack that comes some seconds before a block, dry and sharp with the rock's own low groan after it; one pebble ticking down a face; the block striking the heap, a thud in the ground with stones thrown about it.
public static class CliffRecipes
{
    public static readonly SoundRecipe Crack = new(ScarHeard.Crack, 1.6f, 1661u, (ref Maker m) =>
    {
        var s = m.Bank(3);
        float t = m.t, n = m.White(), low = Noise.Low(ref s[0], n, Noise.Pass(190f));
        float snap = (n - Noise.Low(ref s[1], n, Noise.Pass(900f))) * (Noise.Decay(t, 0.012f) + 0.7f * Noise.Decay(t - 0.055f, 0.009f) + 0.4f * Noise.Decay(t - 0.13f, 0.02f));
        float groan = low * Noise.Decay(t - 0.05f, 0.5f) * (1f + 0.5f * Mathf.Sin(t * 71f));
        return 1.1f * snap + 1.6f * groan + 0.5f * Noise.Knock(t, 134f, 0.09f) + 0.3f * Noise.Knock(t, 311f, 0.04f);
    });

    public static readonly SoundRecipe Pebble = new(ScarHeard.Pebble, 1.2f, 1662u, (ref Maker m) =>
    {
        float t = m.t, sum = 0f;
        for (int k = 0; k < 7; k++)
        {
            float at = 0.16f * k + 0.05f * Mathf.Sin(k * 5.1f), loud = 1f - 0.11f * k;
            sum += loud * (0.6f * Noise.Knock(t - at, 1650f + 260f * Mathf.Sin(k * 2.7f), 0.012f) + 0.4f * Noise.Knock(t - at, 2900f + 400f * Mathf.Sin(k * 4.3f), 0.006f) + 0.35f * m.White() * Noise.Decay(t - at, 0.003f));
        }
        return sum;
    });

    public static readonly SoundRecipe Block = new(ScarHeard.Block, 2.8f, 1663u, (ref Maker m) =>
    {
        var s = m.Bank(3);
        float t = m.t, n = m.White(), body = Noise.Low(ref s[0], n, Noise.Pass(120f)), rubble = Noise.Low(ref s[1], n, Noise.Pass(1400f)) - Noise.Low(ref s[2], n, Noise.Pass(320f));
        float tumbles = Mathf.Max(0f, Mathf.Sin(t * 31f) * Mathf.Sin(t * 19f + 1.1f) + 0.25f) * Noise.Decay(t - 0.1f, 0.7f) * Mathf.Clamp01(t / 0.08f);
        return 1.2f * Noise.Knock(t, 52f, 0.35f) + 0.7f * Noise.Knock(t, 88f, 0.2f) + 2.2f * body * Noise.Decay(t, 0.3f) + 1.5f * rubble * tumbles + 0.5f * n * Noise.Decay(t, 0.01f);
    });

    public static readonly SoundRecipe[] All = { Crack, Pebble, Block };
}
