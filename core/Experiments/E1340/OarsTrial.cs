// Experiment #1340's oar stroke: the blade's catch (a short splash under 20 ms with the hollow gloop of the air it drags under), the pull's swirl in the low middle, the blade leaving with a smaller brighter splash, the loom knocking in its pin at the catch and at the release, and a few drips running off as the blade swings forward; eight takes, each from its own seed (D2), and which take, its pitch, its loudness and how far one side lags the other by the stroke's own count and side (Seeded).
using UnityEngine;

public static class OarsTrial
{
    public const int Takes = 8, StrokeSeed = 13401;
    public const float Seconds = 1.6f;

    static readonly float[] pinHz = { 620f, 980f, 1500f, 2300f }, pinSeconds = { 0.02f, 0.012f, 0.008f, 0.005f }, pinGain = { 1f, 0.8f, 0.55f, 0.35f };

    public static readonly SoundRecipe[] Stroke = SoundRecipe.Takes("Oar: stroke", 1340u, Takes, (ref Maker m) =>
    {
        const int p = 4 * Noise.Mode, g = p + Noise.Mode, f = g + Noise.Mode;
        if (m.bank == null)
        {
            m.Bank(f + 24);
            Noise.Tune(ref m, 0, pinHz, pinSeconds, pinGain, 0.1f);
            Noise.Tune(m.bank, 4, 150f + 130f * m.Unit(), 0.05f + 0.04f * m.Unit(), 1f);
            Noise.Tune(m.bank, 5, 1300f + 900f * m.Unit(), 0.006f, 1f);
            var s0 = m.bank;
            s0[f + 10] = 0.4f + 0.5f * m.Unit();
            s0[f + 11] = 0.4f + 0.6f * m.Unit();
            s0[f + 12] = 0.4f + 0.6f * m.Unit();
            s0[f + 13] = 0.3f + 0.7f * m.Unit();
            s0[f + 14] = 3f + 14f * m.Unit();
            s0[f + 15] = 0.3f + 0.7f * m.Unit();
            s0[f + 16] = 0.16f * m.Unit();
        }
        var s = m.bank;
        float leave = s[f + 10], catchHard = s[f + 11], leaveHard = s[f + 12], knockAt = s[f + 13], drips = s[f + 14], swirl = s[f + 15];
        float u = m.t - 1f / Noise.Rate - s[f + 16], off = u - leave;
        float w = m.White();
        Noise.Low(ref s[f], w, Noise.Pass(2400f));
        Noise.Low(ref s[f + 1], s[f], Noise.Pass(2400f));
        Noise.Low(ref s[f + 2], s[f + 1], Noise.Pass(250f));
        float splashBand = s[f + 1] - s[f + 2];
        Noise.Low(ref s[f + 3], w, Noise.Pass(4000f));
        Noise.Low(ref s[f + 4], s[f + 3], Noise.Pass(500f));
        float brightBand = s[f + 3] - s[f + 4];
        float v = m.White();
        Noise.Low(ref s[f + 5], v, Noise.Pass(320f));
        Noise.Low(ref s[f + 6], s[f + 5], Noise.Pass(320f));
        Noise.Low(ref s[f + 7], s[f + 6], Noise.Pass(80f));
        Noise.Low(ref s[f + 8], m.White(), Noise.Pass(3f));
        float swirlBand = (s[f + 6] - s[f + 7]) * (0.7f + 6f * s[f + 8]);
        float catching = catchHard * (1f - Noise.Decay(u, 0.002f)) * Noise.Decay(u, 0.022f);
        float along = Mathf.Clamp01((u - 0.04f) / (leave - 0.04f));
        float pulling = u > 0.04f && u < leave ? swirl * Mathf.Pow(Mathf.Sin(along * Mathf.PI), 1.5f) : 0f;
        float leaving = leaveHard * (1f - Noise.Decay(off, 0.004f)) * Noise.Decay(off, 0.035f);
        float hit = Noise.Hit(u - 0.003f, 0.0008f) + knockAt * Noise.Hit(off + 0.01f, 0.0008f);
        float pin = Noise.Ring(s, 0, 4, hit);
        float gloop = Noise.Ring(s, 4, 1, catchHard * Noise.Hit(u - 0.004f, 0.004f));
        bool dripping = u > 0f && off > 0.12f && off < 0.9f && m.Unit() < drips * Noise.Decay(off - 0.12f, 0.35f) / Noise.Rate;
        float drop = Noise.Ring(s, 5, 1, dripping ? 0.3f + 0.7f * m.Unit() : 0f);
        return 2.2f * splashBand * catching + 0.08f * gloop + 0.7f * swirlBand * pulling + 2.4f * brightBand * leaving + 0.4f * pin + 0.15f * drop;
    }, Seconds);

    public static int TakeOf(int stroke, int side) => Mathf.Min((int)(Seeded.Unit(StrokeSeed, stroke, side) * Takes), Takes - 1);

    public static float PitchOf(int stroke, int side) => 0.86f + 0.28f * Seeded.Unit(StrokeSeed, stroke, side + 2);

    public static float LoudOf(int stroke, int side) => 0.75f + 0.5f * Seeded.Unit(StrokeSeed, stroke, side + 4);

    public static float LagOf(int stroke, int side) => 0.06f * Seeded.Unit(StrokeSeed, stroke, side + 6);
}
