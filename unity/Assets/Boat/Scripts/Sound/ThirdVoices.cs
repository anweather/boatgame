using System;
using UnityEngine;

// The throats of the third note made live (brief 390), as its page has them (tools/third-note/page/voices.js) with no engine: each note one wave of a throat's own partials that beats like a loose drum, so that two of them together truly beat; theirs dulled by the water between and a little to one side, one's own through one's own bones, a friend's as a third throat, and the whole chord in the skull when a note is in. The game's thread says what each hums, the sound's thread runs it.
public sealed class ThirdVoices
{
    public const float Own = 0.1f, Rings = 0.55f, TownClip = 0.5f, Sides = 0.3f, Volume = 1.7f;
    public const int Wave = 2048, TownStep = 4;
    const float Quick = 0.022f, Eases = 0.12f, Skull = 620f, Bones = 760f;

    static readonly float[] wave = Waved(1.6f), purrs = { 29f, 19f, 23f, 25f, 21f, 21f, 21f, 21f };

    public readonly ThirdEar ear = new();
    public float[] town;

    struct Tone
    {
        public double phase;
        public float hz, loud;
    }

    struct Throat
    {
        public Tone a, b, c;
        public float near, side, low, lower;
        public double drum;
    }

    readonly int rate;
    readonly Throat[] throats = new Throat[ThirdEar.Throats];
    readonly ThirdEar.Said[] now = new ThirdEar.Said[ThirdEar.Throats];
    readonly float[] left = new float[ThirdEar.Throats];
    readonly float quick, eases;
    Tone own;
    float bones, bonesToo, rings, inSkull, inSkullToo;
    double drum, townNow = double.MinValue;

    public ThirdVoices(int rate)
    {
        this.rate = rate;
        (quick, eases) = (1f - Mathf.Exp(-1f / (Quick * rate)), 1f - Mathf.Exp(-1f / (Eases * rate)));
    }

    static float[] Waved(float ratio)
    {
        var made = new float[Wave + 1];
        double whole = 0.0;
        for (int h = 1; h <= ThirdTone.Partials; h++)
        {
            float much = Math.Max(0.02f, ThirdTone.Partial(h, ratio * ReefSpeaks.Ground));
            whole += much * much;
            for (int i = 0; i <= Wave; i++) made[i] += much * (float)Math.Sin(2.0 * Math.PI * h * i / Wave);
        }
        for (int i = 0; i <= Wave; i++) made[i] /= (float)Math.Sqrt(whole);
        return made;
    }

    float Sings(ref Tone t, float ratio, float loud, float beats)
    {
        if (loud <= 0f && t.loud < 1e-5f) return 0f;
        float to = ratio * ReefSpeaks.Ground;
        t.hz = t.loud < 1e-4f ? to : t.hz + (to - t.hz) * quick;
        t.loud += (loud - t.loud) * quick;
        t.phase += t.hz / rate;
        t.phase -= Math.Floor(t.phase);
        double at = t.phase * Wave;
        int i = (int)at;
        return (wave[i] + (wave[i + 1] - wave[i]) * (float)(at - i)) * t.loud * beats;
    }

    float Dulls(float hz) => 1f - Mathf.Exp(-2f * Mathf.PI * hz * 1.4f / rate);

    public void Run(float[] data, int channels)
    {
        int frames = data.Length / channels;
        Array.Copy(ear.said, now, ThirdEar.Throats);
        for (int k = 0; k < ThirdEar.Throats; k++) left[k] = Dulls(Mathf.Max(60f, now[k].hz));
        float dullBones = Dulls(Bones), dullSkull = Dulls(Skull);
        if (Math.Abs(townNow - ear.townAt) > 0.08) townNow = ear.townAt;
        for (int f = 0; f < frames; f++)
        {
            float l = 0f, r = 0f, near = 0f;
            for (int k = 0; k < ThirdEar.Throats; k++) near += Hums(ref throats[k], now[k], purrs[k], left[k], ref l, ref r);
            float mine = Mine(dullBones) + InTheSkull(near, dullSkull);
            Towned(ref l, ref r);
            float a = Eased((l + mine) * Volume), b = Eased((r + mine) * Volume);
            if (channels == 1) data[f] += 0.5f * (a + b);
            else (data[f * channels], data[f * channels + 1]) = (data[f * channels] + a, data[f * channels + 1] + b);
        }
    }

    static float Eased(float v) => Math.Abs(v) < 0.6f ? v : Math.Sign(v) * (0.6f + 0.3f * (Math.Abs(v) - 0.6f) / (Math.Abs(v) - 0.3f));

    float Hums(ref Throat t, in ThirdEar.Said s, float purr, float dull, ref float l, ref float r)
    {
        bool silent = s.l0 + s.l1 + s.l2 <= 0f && t.a.loud + t.b.loud + t.c.loud < 1e-5f;
        if (silent && Math.Abs(t.lower) < 1e-7f) return 0f;
        t.near += (s.near - t.near) * eases;
        t.side += (s.side - t.side) * eases;
        t.drum += purr / rate;
        t.drum -= Math.Floor(t.drum);
        float beat = (float)Math.Sin(2.0 * Math.PI * t.drum);
        float v = Sings(ref t.a, s.r0, s.l0, 0.88f + 0.12f * beat) + Sings(ref t.b, s.r1, s.l1, 0.88f + 0.12f * beat) + Sings(ref t.c, s.r2, s.l2, 0.96f + 0.04f * beat);
        t.low += (v - t.low) * dull;
        t.lower += (t.low - t.lower) * dull;
        float heard = t.lower * t.near;
        l += heard * (1f - Sides * t.side);
        r += heard * (1f + Sides * t.side);
        return heard;
    }

    float Mine(float dull)
    {
        drum += 21.0 / rate;
        drum -= Math.Floor(drum);
        float v = Sings(ref own, ear.ownRatio, Own * ear.ownLoud, 0.95f + 0.05f * (float)Math.Sin(2.0 * Math.PI * drum));
        bones += (v - bones) * dull;
        bonesToo += (bones - bonesToo) * dull;
        return bonesToo;
    }

    float InTheSkull(float near, float dull)
    {
        rings += (Rings * ear.skull - rings) * eases;
        inSkull += (near * rings - inSkull) * dull;
        inSkullToo += (inSkull - inSkullToo) * dull;
        return inSkullToo;
    }

    void Towned(ref float l, ref float r)
    {
        if (town == null || townNow < -1.0) return;
        double at = townNow * Noise.Rate / TownStep;
        townNow += 1.0 / rate;
        int i = (int)at, whole = town.Length / 2;
        if (at < 0.0 || i + 1 >= whole) return;
        float u = (float)(at - i);
        l += TownClip * Mathf.Lerp(town[i * 2], town[i * 2 + 2], u);
        r += TownClip * Mathf.Lerp(town[i * 2 + 1], town[i * 2 + 3], u);
    }

    public static float[] TownHummed()
    {
        var notes = ReefSpeaks.Of(ReefSpeaks.Saying.Town, 0);
        float[] left = ReefSpeaks.Hummed(notes, 0), right = ReefSpeaks.Hummed(notes, 1), made = new float[left.Length / TownStep * 2];
        for (int i = 0; i < made.Length / 2; i++)
            for (int k = 0; k < TownStep; k++)
            {
                made[i * 2] += left[i * TownStep + k] / TownStep;
                made[i * 2 + 1] += right[i * TownStep + k] / TownStep;
            }
        return made;
    }
}
