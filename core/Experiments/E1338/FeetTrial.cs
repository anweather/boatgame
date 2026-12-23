// Experiment #1338's footsteps as scuffs: on a deck a heel and then a toe 40 to 80 ms later, each a short blow ringing the plank's own modes and the hull's hollow under it, with the shoe's sole scraping between and after (broad friction noise, 0.7 to 2.5 kHz); on sand no ring at all, only the sand giving way under the heel and again under the toe, as many tiny grain slips whose rate follows how fast the foot presses, dulled by the sand to a crunch under 1 kHz with a soft thud. Six takes each, every take by its own seed (D2); which take, its pitch and loudness by the step's own count (Seeded).
using UnityEngine;

public static class FeetTrial
{
    public const int Takes = 6, StepSeed = 13381;

    static readonly float[] plankHz = { 95f, 170f, 260f, 390f, 560f, 820f, 1250f, 1900f };
    static readonly float[] plankSeconds = { 0.06f, 0.04f, 0.03f, 0.022f, 0.015f, 0.01f, 0.006f, 0.004f };
    static readonly float[] plankGain = { 0.5f, 0.9f, 0.95f, 0.95f, 0.85f, 0.7f, 0.55f, 0.4f };

    public static readonly SoundRecipe[] Deck = SoundRecipe.Takes("Step: boards", 1338u, Takes, (ref Maker m) =>
    {
        const int f = 8 * Noise.Mode;
        if (m.bank == null)
        {
            m.Bank(f + 10);
            Noise.Tune(ref m, 0, plankHz, plankSeconds, plankGain, 0.08f);
            m.bank[f + 2] = 0.04f + 0.04f * m.Unit();
            m.bank[f + 3] = 0.75f + 0.25f * m.Unit();
            m.bank[f + 4] = 0.45f + 0.45f * m.Unit();
            m.bank[f + 5] = 0.6f + 0.5f * m.Unit();
            m.bank[f + 6] = 0.04f + 0.05f * m.Unit();
        }
        var s = m.bank;
        float toeAt = s[f + 2], heel = s[f + 3], toe = s[f + 4], scuff = s[f + 5], push = s[f + 6];
        float u = m.t - 1f / Noise.Rate, after = u - toeAt;
        float blow = heel * Noise.Hit(u, 0.0006f) + toe * Noise.Hit(after, 0.0008f);
        float click = m.White() * (0.6f * heel * Noise.Decay(u, 0.0012f) + 0.45f * toe * Noise.Decay(after, 0.001f));
        float w = m.White();
        Noise.Low(ref s[f], w, Noise.Pass(2500f));
        Noise.Low(ref s[f + 1], s[f], Noise.Pass(700f));
        float sole = s[f] - s[f + 1];
        float rolling = u > 0.006f && u < toeAt ? Mathf.Sin((u - 0.006f) / (toeAt - 0.006f) * Mathf.PI) : 0f;
        float pushing = after > 0.01f && after < 0.01f + push ? Mathf.Sin((after - 0.01f) / push * Mathf.PI) : 0f;
        float grit = m.Unit() < 0.006f * (rolling + pushing) ? m.White() * 0.25f : 0f;
        return Noise.Ring(s, 0, 8, blow + grit) + click + sole * scuff * (0.6f * rolling + pushing * pushing);
    }, 0.35f);

    public static readonly SoundRecipe[] Sand = SoundRecipe.Takes("Step: sand", 1348u, Takes, (ref Maker m) =>
    {
        if (m.bank == null)
        {
            m.Bank(12);
            m.bank[5] = 0.09f + 0.08f * m.Unit();
            m.bank[6] = 0.75f + 0.25f * m.Unit();
            m.bank[7] = 0.45f + 0.5f * m.Unit();
            m.bank[8] = Noise.Pass(380f + 180f * m.Unit());
            m.bank[9] = 0.04f + 0.05f * m.Unit();
        }
        var s = m.bank;
        float u = m.t - 1f / Noise.Rate, after = u - s[5];
        float heel = s[6] * (1f - Noise.Decay(u, 0.012f)) * Noise.Decay(u, 0.055f);
        float toe = s[7] * (1f - Noise.Decay(after, 0.02f)) * Noise.Decay(after, s[9] + 0.03f);
        float pressing = heel + toe;
        s[0] = m.Unit() < 3200f * pressing / Noise.Rate ? m.White() * (0.4f + 0.6f * pressing) : s[0] * 0.45f;
        float k = s[8];
        Noise.Low(ref s[1], s[0], k);
        Noise.Low(ref s[2], s[1], k);
        Noise.Low(ref s[3], s[2], Noise.Pass(150f));
        Noise.Low(ref s[4], m.White(), Noise.Pass(240f));
        Noise.Low(ref s[10], s[4], Noise.Pass(240f));
        Noise.Low(ref s[11], s[10], Noise.Pass(130f));
        float thud = s[6] * (1f - Noise.Decay(u, 0.004f)) * Noise.Decay(u, 0.035f);
        return (s[2] - s[3]) + 2f * (s[10] - s[11]) * thud;
    }, 0.4f);

    public static int TakeOf(int step) => Mathf.Min((int)(Seeded.Unit(StepSeed, step, 0) * Takes), Takes - 1);

    public static float PitchOf(int step) => 0.94f + 0.12f * Seeded.Unit(StepSeed, step, 1);

    public static float LoudOf(int step) => 0.8f + 0.4f * Seeded.Unit(StepSeed, step, 2);
}
