using UnityEngine;

// The note of the wind in a gap between two walls of rock (brief 427), from numbers: a breath blown over a wide mouth, most of it narrow noise about one low tone and a little about its twelfth, that swells and sinks and wavers with no beat to count. Made at Hz and played faster or slower for each gap's own (WindRound.Gap.Hz).
public static class GapRecipes
{
    public const float Hz = 90f, Level = 0.55f, Seconds = 23f;

    static float Tuned(float[] s, int at, float n, float hz, float narrow)
    {
        float r = 1f - Mathf.PI * narrow / Noise.Rate, a = 2f * r * Mathf.Cos(2f * Mathf.PI * hz / Noise.Rate), y = a * s[at] - r * r * s[at + 1] + (1f - r) * n;
        (s[at + 1], s[at]) = (s[at], y);
        return y;
    }

    public static readonly SoundRecipe Note = new("The wind in a gap", Seconds, 4271u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        float t = m.t, n = m.White(), turn = 2f * Mathf.PI * t / Seconds;
        float wavers = 1f + 0.012f * Mathf.Sin(3f * turn) + 0.008f * Mathf.Sin(7f * turn + 1.3f);
        float swells = 0.66f + 0.2f * Mathf.Sin(2f * turn + 0.6f) + 0.14f * Mathf.Sin(5f * turn + 2.1f);
        float tone = Tuned(s, 0, n, Hz * wavers, 3.2f), over = Tuned(s, 2, n, 3f * Hz * wavers, 16f), breath = Noise.Low(ref s[4], n, Noise.Pass(240f)) - Noise.Low(ref s[5], n, Noise.Pass(60f));
        return swells * (3.4f * tone + 0.55f * over + 0.1f * breath);
    }, 0.12f);
}
