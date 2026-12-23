// Experiment #1430's rain by what it falls on within a few metres of the ears, four loops laid over the rain the game already plays far off: on a wooden deck single drops ticking the planks' upper modes; on cloth overhead (a sail, an awning) soft thumps of the cloth's low modes; on thatch overhead a dull drumming of many small blows; on open water a hiss of countless tiny splashes with a few bigger ones. Each drop's moment and size from the loop's own seed (D2), the bigger drops rarer, the fall wandering over seconds as rain does in gusts.
using UnityEngine;

public static class RainTrial
{
    public const float Seconds = 30f;

    static readonly float[] woodHz = { 700f, 1150f, 1800f, 2700f, 4000f }, woodSeconds = { 0.01f, 0.007f, 0.005f, 0.0035f, 0.0025f }, woodGain = { 0.7f, 0.9f, 1f, 0.8f, 0.6f };
    static readonly float[] clothHz = { 160f, 290f, 470f, 700f }, clothSeconds = { 0.03f, 0.02f, 0.014f, 0.01f }, clothGain = { 1f, 0.85f, 0.6f, 0.4f };
    static readonly float[] thatchHz = { 220f, 380f }, thatchSeconds = { 0.008f, 0.006f }, thatchGain = { 1f, 0.7f };

    static float Drop(ref Maker m, float[] s, int at, float perSecond, float bigShare)
    {
        float fall = Mathf.Clamp(1f + Noise.Wander(ref s[at], m.White(), Noise.Slow(2.5f)) * 0.35f, 0.3f, 1.8f);
        if (m.Unit() >= perSecond * fall / Noise.Rate) return 0f;
        float size = m.Unit();
        return 0.12f + 0.88f * Mathf.Pow(size, 1f / Mathf.Max(bigShare, 0.05f));
    }

    public static readonly SoundRecipe Deck = new("Rain: deck", Seconds, 14301u, (ref Maker m) =>
    {
        const int f = 5 * Noise.Mode;
        if (m.bank == null)
        {
            m.Bank(f + 4);
            Noise.Tune(ref m, 0, woodHz, woodSeconds, woodGain, 0.05f);
        }
        float x = Drop(ref m, m.bank, f, 220f, 0.25f);
        return Noise.Ring(m.bank, 0, 5, x) + 0.15f * x * m.White();
    }, 0.06f);

    public static readonly SoundRecipe Cloth = new("Rain: cloth", Seconds, 14302u, (ref Maker m) =>
    {
        const int f = 4 * Noise.Mode;
        if (m.bank == null)
        {
            m.Bank(f + 4);
            Noise.Tune(ref m, 0, clothHz, clothSeconds, clothGain, 0.08f);
        }
        var s = m.bank;
        float x = Drop(ref m, s, f, 160f, 0.3f);
        Noise.Low(ref s[f + 1], x, Noise.Pass(2500f));
        return Noise.Ring(s, 0, 4, s[f + 1]) + 0.5f * s[f + 1];
    }, 0.06f);

    public static readonly SoundRecipe Thatch = new("Rain: thatch", Seconds, 14303u, (ref Maker m) =>
    {
        const int f = 2 * Noise.Mode;
        if (m.bank == null)
        {
            m.Bank(f + 6);
            Noise.Tune(ref m, 0, thatchHz, thatchSeconds, thatchGain, 0.1f);
        }
        var s = m.bank;
        float x = Drop(ref m, s, f, 1400f, 0.5f) * m.White();
        Noise.Low(ref s[f + 1], x, Noise.Pass(800f));
        Noise.Low(ref s[f + 2], s[f + 1], Noise.Pass(800f));
        return Noise.Ring(s, 0, 2, s[f + 2]) + 0.6f * s[f + 2];
    }, 0.06f);

    public static readonly SoundRecipe Water = new("Rain: water", Seconds, 14304u, (ref Maker m) =>
    {
        const int f = 0;
        if (m.bank == null) m.Bank(8);
        var s = m.bank;
        float tiny = Drop(ref m, s, f, 6000f, 0.6f) * m.White();
        float big = Drop(ref m, s, f + 1, 35f, 0.3f);
        if (big > 0f) s[f + 2] = big;
        s[f + 2] *= 1f - 1f / (0.004f * Noise.Rate);
        float x = tiny + s[f + 2] * m.White();
        Noise.Low(ref s[f + 3], x, Noise.Pass(1800f));
        Noise.Low(ref s[f + 4], s[f + 3], Noise.Pass(1800f));
        Noise.Low(ref s[f + 5], x, Noise.Pass(8000f));
        return s[f + 5] - s[f + 4];
    }, 0.06f);
}
