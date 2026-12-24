using System;
using UnityEngine;

// The old song's lines one at a time, as samples (SungLine, behind -song-in-pieces): one person's voice made from the mouth they talk with, seven of a village round their fire with the first of them leading, a line hummed, or a breath drawn and nothing after it. All in one timing (FireSong.Notes) and one key, so anybody may join anybody.
public static class SungLines
{
    public const float Near = 5f, Far = 90f, Loud = 0.3f, Tail = 1.4f, Low = 110f, High = 220f, HumFades = 0.09f, Peak = 0.8f;

    static readonly (int villager, float near, float late)[] round = { (0, 1f, 0f), (1, 0.8f, 0.05f), (2, 0.62f, 0.035f), (3, 0.6f, 0.11f), (6, 0.42f, 0.075f), (5, 0.5f, 0.09f), (9, 0.45f, 0.13f) };

    public static float Seconds(int line) => FireSong.Breath + FireSong.LineSeconds(line) + Tail;

    static Sung[] Notes(int line, float late, uint seed)
    {
        var notes = (Sung[])FireSong.Notes(line).Clone();
        for (int i = 0; i < notes.Length; i++) notes[i].at += FireSong.Breath + late * (0.6f + 0.8f * global::Seeded.Unit(1731, i, (int)(seed % 100003u)));
        return notes;
    }

    public static Singer VoiceOf(HumMouth m, bool old, bool child, bool hum)
    {
        float U(int k) => global::Seeded.Unit(m.seed, k, 1628);
        bool high = child || m.hz > (HumMouth.Man + HumMouth.Woman) * 0.5f;
        return new Singer
        {
            home = high ? High : Low, size = high ? m.tract : m.tract * 0.98f, breath = 1f + 1.2f * m.breath, soft = hum ? 0.18f : 0.32f + 0.25f * m.nose, tremble = child ? 4f : 9f + 12f * U(1) + 14f * m.shake,
            trembleHz = 4.6f + 1.2f * U(2), slide = 0.034f + 0.018f * U(3), loose = 1.2f + 0.4f * U(4), words = 1f, age = old ? 0.7f : 0f, hum = hum, seed = 1000u + (uint)(m.seed & 0xFFFFF),
        };
    }

    public static float[] Of(SungLine s) => NewSounds.Ears ? Truly.Set(Made(s), s.how == SungAs.BreathOnly ? Truly.BreathLufs : Truly.SungLufs) : Held(Made(s));

    static float[] Made(SungLine s) => Echoes.In(Echoes.Open, s.how switch
    {
        SungAs.TheFire => Together(s.line),
        SungAs.BreathOnly => BreathOnly(s.line),
        _ => Alone(s),
    });

    public static float PeakOf(float[] made)
    {
        float most = 0f;
        foreach (float v in made) most = Mathf.Max(most, Mathf.Abs(v));
        return most;
    }

    static float[] Held(float[] made)
    {
        float most = PeakOf(made);
        if (most <= Peak) return made;
        for (int i = 0; i < made.Length; i++) made[i] *= Peak / most;
        return made;
    }

    static float[] Alone(SungLine s)
    {
        var who = VoiceOf(s.mouth, s.old, s.child, s.how == SungAs.Hummed);
        return SungVoice.Sing(who, Notes(s.line, 0f, who.seed), Seconds(s.line));
    }

    static float[] Together(int line)
    {
        var sum = new float[(int)(Seconds(line) * Noise.Rate)];
        foreach (var (villager, near, late) in round)
        {
            var who = SongRecipes.Villager(villager);
            var voice = SungVoice.Sing(who, Notes(line, late, who.seed), Seconds(line));
            float low = 0f, dull = Noise.Pass(2200f + 4600f * near);
            for (int i = 0; i < sum.Length; i++) sum[i] += near * 0.55f * Noise.Low(ref low, voice[i], dull);
        }
        return sum;
    }

    static float[] BreathOnly(int line)
    {
        var sung = Together(line);
        int ends = (int)((Notes(line, 0f, 0u)[0].at - HumFades) * Noise.Rate), fades = (int)(0.05f * Noise.Rate);
        var made = new float[ends + Noise.Rate / 2];
        for (int i = 0; i < ends; i++) made[i] = sung[i] * Mathf.Clamp01((ends - i) / (float)fades);
        return made;
    }
}
