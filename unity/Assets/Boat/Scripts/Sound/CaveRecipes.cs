using UnityEngine;

// Small sounds of a cave made from numbers, for which no clean recording was found (brief 320): a drop into deep water (a low knock of the air it takes under, gone in a few hundredths of a second, so that it never rings), a pebble on rock (a short dry crack of its own size), and an open hand patting stone. Each in several takes, all the same every time from their seeds.
public static class CaveRecipes
{
    public const float DropLow = 330f, DropHigh = 620f, DropRings = 0.011f;

    public static readonly SoundRecipe[] IntoWater = SoundRecipe.Takes("Cave: drop into water", 3201u, 8, Drop, 0.45f);

    public static readonly SoundRecipe[] Pebble = SoundRecipe.Takes("Cave: pebble", 3221u, 8, Knock, 0.3f);

    public static readonly SoundRecipe[] Pat = SoundRecipe.Takes("Cave: hand on rock", 3241u, 4, Hand, 0.35f);

    static float Drop(ref Maker m)
    {
        var s = m.Bank(12);
        if (m.t <= 0f)
        {
            float hz = Mathf.Lerp(DropLow, DropHigh, (m.e + 1f) * 0.5f);
            Noise.Tune(s, 0, hz, DropRings, 1f);
            Noise.Tune(s, 1, hz * 1.6f, DropRings * 0.6f, 0.35f);
            s[10] = 0.028f + 0.012f * m.Unit();
        }
        float n = m.White(), slap = n * Noise.Decay(m.t - 0.004f, 0.0025f), under = m.t - s[10];
        Noise.Low(ref m.a, slap, 0.35f);
        Noise.Low(ref m.b, n, 0.16f);
        return 0.5f * m.a + Noise.Ring(s, 0, 2, 0.9f * n * Noise.Hit(under, 0.006f)) + 0.05f * m.b * Noise.Decay(m.t - 0.006f, 0.05f);
    }

    static float Knock(ref Maker m)
    {
        var s = m.Bank(16);
        if (m.t <= 0f)
            for (int k = 0; k < 3; k++) Noise.Tune(s, k, new[] { 780f, 1710f, 3150f }[k] * (1f + 0.22f * m.e + 0.08f * m.White()), new[] { 0.007f, 0.004f, 0.002f }[k], new[] { 1f, 0.7f, 0.5f }[k]);
        float n = m.White(), hit = n * Noise.Hit(m.t - 0.004f, 0.0016f) + 0.35f * n * Noise.Hit(m.t - 0.047f - 0.012f * m.e, 0.0014f);
        Noise.Low(ref m.a, n, 0.3f);
        return Noise.Ring(s, 0, 3, hit) + 0.5f * hit + 0.02f * m.a * Noise.Decay(m.t - 0.006f, 0.03f);
    }

    static float Hand(ref Maker m)
    {
        var s = m.Bank(12);
        if (m.t <= 0f)
        {
            Noise.Tune(s, 0, 138f * (1f + 0.1f * m.e), 0.018f, 1f);
            Noise.Tune(s, 1, 420f * (1f + 0.06f * m.e), 0.009f, 0.6f);
        }
        float n = m.White(), hit = n * Noise.Hit(m.t - 0.005f, 0.007f);
        Noise.Low(ref m.a, hit, 0.4f);
        return Noise.Ring(s, 0, 2, hit) + 0.8f * m.a;
    }
}
