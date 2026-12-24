using System.Collections.Generic;
using UnityEngine;

// The two beds of a lived-in place (-ears), each made of small things and different in every town: its talk, a dozen of its own people saying its own lines in its own melody at once, over each other as people do, far enough off that nothing can be followed, over a thin floor of real voices; and its work, bouts of its own tools' strokes from all over, dulled by the way they have come. Loops whose ends run into their starts, the same from the seed on every machine.
public static class LivingBeds
{
    public const float TalkSeconds = 21f, WorkSeconds = 27f, Rms = 0.16f, TalkDull = 1900f, WorkDull = 1500f, FloorShare = 0.55f;
    public const int Bouts = 15;

    public static float[] Talk(IReadOnlyList<HumLine> lines, float[] floor, int seed)
    {
        var loop = new float[(int)(TalkSeconds * Noise.Rate)];
        float at = 0f;
        for (int i = 0; i < lines.Count; i++)
        {
            var one = VoicesMade.Of(lines[i]);
            float near = 0.35f + 0.65f * Seeded.Unit(seed, i, 22801);
            Lay(loop, one, at + 0.7f * Seeded.Unit(seed, i, 22802), near, 1f);
            at += TalkSeconds / lines.Count;
        }
        Dull(loop, TalkDull);
        Level(loop, Rms);
        if (floor != null && floor.Length > Noise.Rate)
        {
            float k = FloorShare * Rms / Mathf.Max(1e-5f, Noise.Rms(floor));
            int lap = Noise.Rate;
            for (int i = 0; i < loop.Length; i++)
            {
                float v = floor[i % floor.Length];
                if (i < lap) v = v * Mathf.Sin(0.5f * Mathf.PI * i / lap) + floor[(loop.Length + i) % floor.Length] * Mathf.Cos(0.5f * Mathf.PI * i / lap);
                loop[i] += k * v;
            }
            Level(loop, Rms);
        }
        return loop;
    }

    public static float[][] Calls(bool woman, int seed)
    {
        var all = new float[4][];
        for (int i = 0; i < all.Length; i++)
        {
            float U(int k) => Seeded.Unit(seed, i, k + (woman ? 9 : 0), 22807);
            float one = 0.24f + 0.12f * U(0), two = 0.5f + 0.35f * U(1), rise = 2f + 4f * U(2);
            var notes = new List<HumNote> { new(0.05f, one, 5f, 0.8f, false, false, 'h', 'e'), new(0.05f + one, one, 5f + rise, 0.9f, true, false, 'l', 'a'), new(0.05f + 2f * one, two, 4f + rise * 0.6f, 1f, true, true, 'w', 'o') };
            all[i] = VoicesMade.Of(new HumLine { notes = notes, mouth = HumMouth.Of(seed + 31 * i, woman, false, false), moment = 900 + i });
        }
        return all;
    }

    public static int LinesFor(int people) => Mathf.Clamp(people / 3, 8, 30);

    public static List<LivingRow> Tools(string town)
    {
        var all = new List<LivingRow>();
        foreach (var r in LivingDeeds.Things)
            if (r.town == town && !r.thing) all.Add(r);
        foreach (string deed in town == "home" ? new[] { "hammering", "scraping a hull", "weaving", "digging", "grating a nut" } : new[] { "hammering", "weaving", "digging" })
            all.AddRange(LivingDeeds.RowsOf(town, deed, false));
        return all;
    }

    public static float[] Work(IReadOnlyList<(LivingRow row, float[][] takes)> tools, int seed)
    {
        var loop = new float[(int)(WorkSeconds * Noise.Rate)];
        if (tools.Count == 0) return loop;
        for (int b = 0; b < Bouts; b++)
        {
            float U(int k) => Seeded.Unit(seed, b, k, 22803);
            var (row, takes) = tools[b % tools.Count];
            float at = U(0) * WorkSeconds, lasts = row.works > 0f ? Mathf.Min(8f, row.works * 0.6f) : row.every * 1.5f, near = row.loud * (0.35f + 0.65f * U(1)), pitch = row.high * (0.92f + 0.16f * U(2));
            for (int k = 0; k * row.every < lasts && k < 24; k++)
                Lay(loop, takes[(int)(Seeded.Unit(seed, b * 64 + k, 22804) * takes.Length) % takes.Length], at + (k + row.loose * (Seeded.Unit(seed, b * 64 + k, 22805) - 0.5f)) * row.every, near * (0.75f + 0.25f * Seeded.Unit(seed, b * 64 + k, 22806)), pitch);
        }
        Dull(loop, WorkDull);
        Level(loop, Rms * 0.7f);
        return loop;
    }

    static void Lay(float[] loop, float[] clip, float seconds, float loud, float pitch)
    {
        int n = loop.Length, at = (int)(Mathf.Repeat(seconds, n / (float)Noise.Rate) * Noise.Rate);
        double source = 0.0;
        for (int i = 0; source < clip.Length - 1; i++, source += pitch)
        {
            int k = (int)source;
            loop[(at + i) % n] += loud * (clip[k] + (clip[k + 1] - clip[k]) * (float)(source - k));
        }
    }

    static void Dull(float[] loop, float hz)
    {
        float k = Noise.Pass(hz), one = 0f, two = 0f;
        for (int turn = 0; turn < 2; turn++)
            for (int i = 0; i < loop.Length; i++)
            {
                if (turn == 0 && i < loop.Length - Noise.Rate / 10) continue;
                float v = Noise.Low(ref two, Noise.Low(ref one, loop[i], k), k);
                if (turn == 1) loop[i] = v;
            }
    }

    static void Level(float[] loop, float rms)
    {
        float k = rms / Mathf.Max(1e-6f, Noise.Rms(loop));
        for (int i = 0; i < loop.Length; i++) loop[i] = PartsMixer.Soft(loop[i] * k);
    }
}
