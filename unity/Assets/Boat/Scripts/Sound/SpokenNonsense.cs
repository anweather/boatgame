using System;
using System.Collections.Generic;
using UnityEngine;

// A line said in nonsense by a real person's voice (-ears): for each two to four beats of the line a run of syllables as they once said it (SpokenBits), none twice within eight, moved most of the way to the line's own melody and length by laying its voice's single breaths of sound, each two periods long, nearer together or farther apart (overlap and add), its throat made a little longer or shorter for the mouth that says it, joined so that no syllable stands alone, and softened by half-shut lips so that nothing in it can be taken for a word.
public static class SpokenNonsense
{
    public const float Lips = 2600f, LongestStretch = 1.7f, ShortestStretch = 0.62f, Overlap = 0.02f, KeepsTheBeat = 0.45f, OwnMelody = 0.65f, KeepsOwnPitch = 0.6f;
    const int Apart = 8;

    public static float[] Of(SpokenBits bits, HumLine line, bool levelled = true)
    {
        var notes = line.notes;
        if (notes == null || notes.Count == 0) return new float[0];
        var mouth = line.mouth;
        var speaker = bits.For(mouth);
        var data = new float[(int)((line.Seconds + HumMade.Tail) * Noise.Rate)];
        var pitch = HumMade.Pitches(line);
        int seed = unchecked(mouth.seed * 31 + line.moment);
        bool child = mouth.tract > 1.17f;
        float throat = Mathf.Clamp(child ? 1.17f * mouth.tract / HumMouth.ChildTract : mouth.tract / (mouth.hz > 150f ? HumMouth.WomanTract : 1f), child ? 1.1f : 0.95f, child ? 1.24f : 1.07f);
        float voice = Mathf.Pow(mouth.hz, 1f - KeepsOwnPitch) * Mathf.Pow(child ? mouth.hz : speaker.hz, KeepsOwnPitch);
        var said = new List<int>();
        for (int i = 0; i < notes.Count;)
        {
            int left = 1;
            while (left < 4 && i + left < notes.Count && !notes[i + left - 1].ends && notes[i + left].at - notes[i + left - 1].End < HumMade.JoinsUnder) left++;
            int pick = Pick(speaker, said, seed, i, left);
            var bit = speaker.bits[pick];
            said.Add(pick);
            int count = Mathf.Min(left, bit.Syllables);
            var times = new float[count + 1];
            for (int k = 0; k < count; k++) times[k] = notes[i + k].at;
            int last = i + count - 1;
            times[count] = last + 1 < notes.Count && notes[last + 1].at - notes[last].End < HumMade.JoinsUnder ? notes[last + 1].at : notes[last].End;
            Lay(data, bits.bank, bit, times, k => notes[i + k].loud, throat, at => voice * Mathf.Pow(2f, Pitched(pitch, at) / 12f));
            i += count;
        }
        Shut(data, Lips * Mathf.Lerp(1.5f, 0.8f, mouth.shut) * throat);
        return levelled ? HumMade.Levelled(data, line) : data;
    }

    static float Pitched(float[] pitch, float at)
    {
        float k = Mathf.Clamp(at / HumMade.FrameSeconds, 0f, pitch.Length - 1.001f);
        int i = (int)k;
        return pitch[i] + (pitch[i + 1] - pitch[i]) * (k - i);
    }

    static int Pick(SpokenBits.Speaker speaker, List<int> said, int seed, int i, int left)
    {
        int n = speaker.bits.Count, best = 0;
        float least = float.PositiveInfinity;
        for (int k = 0; k < n; k++)
        {
            int since = said.LastIndexOf(k);
            float cost = Seeded.Unit(seed, i, k, 22602) + (speaker.bits[k].Syllables > left ? 2f + speaker.bits[k].Syllables - left : 0f) + (since >= 0 && since >= said.Count - Apart ? 6f : 0f);
            if (cost < least) (least, best) = (cost, k);
        }
        return best;
    }

    static void Lay(float[] data, HeldSamples bank, SpokenBits.Bit bit, float[] times, Func<int, float> loud, float throat, Func<float, float> hz)
    {
        int count = times.Length - 1;
        float whole = bit.cuts[count] / (float)Noise.Rate, stretch = Mathf.Clamp((times[count] - times[0]) / whole, ShortestStretch, LongestStretch);
        var at = new float[count + 1];
        at[0] = times[0] - Overlap;
        for (int k = 1; k <= count; k++)
        {
            float natural = (bit.cuts[k] - bit.cuts[k - 1]) / (float)Noise.Rate, asked = times[k] - times[k - 1];
            at[k] = at[k - 1] + natural * Mathf.Clamp(Mathf.Lerp(stretch, asked / natural, KeepsTheBeat), ShortestStretch, LongestStretch);
        }
        float ends = at[count], fades = bit.cuts[count] < bit.length ? 0.07f : 0.03f;
        int first = bit.marks[0], last = Mathf.Min(bit.marks[bit.marks.Length - 1], bit.cuts[count]);
        const int hop = 110;
        for (int i = hop; i < bit.cuts[count] - hop; i += hop)
            if (i < first || i > last) Grain(data, bank, bit, i, hop, When(bit, at, i), loud(0) * 0.7f, throat);
        for (double t = When(bit, at, first); t < ends;)
        {
            float source = Source(bit, at, (float)t);
            if (source > last) break;
            int k = Nearest(bit.marks, source), syllable = 0;
            while (syllable < count - 1 && source > bit.cuts[syllable + 1]) syllable++;
            float period = k + 1 < bit.marks.Length ? bit.marks[k + 1] - bit.marks[k] : bit.marks[k] - bit.marks[k - 1];
            float goes = Mathf.Clamp(hz((float)t) * Mathf.Pow(Noise.Rate / period / bit.hz, OwnMelody), 55f, 560f);
            Grain(data, bank, bit, bit.marks[k], period, t, loud(syllable) * Mathf.Sqrt(Noise.Rate / period / goes) * Mathf.Clamp01((ends - (float)t) / fades), throat);
            t += 1.0 / goes;
        }
    }

    static float When(SpokenBits.Bit bit, float[] at, int i)
    {
        int k = 0;
        while (k < at.Length - 2 && i > bit.cuts[k + 1]) k++;
        return at[k] + (at[k + 1] - at[k]) * (i - bit.cuts[k]) / (bit.cuts[k + 1] - bit.cuts[k]);
    }

    static float Source(SpokenBits.Bit bit, float[] at, float t)
    {
        int k = 0;
        while (k < at.Length - 2 && t > at[k + 1]) k++;
        return bit.cuts[k] + (bit.cuts[k + 1] - bit.cuts[k]) * (t - at[k]) / (at[k + 1] - at[k]);
    }

    static int Nearest(int[] marks, float at)
    {
        int k = Array.BinarySearch(marks, (int)at);
        if (k >= 0) return k;
        k = ~k;
        return k <= 0 ? 0 : k >= marks.Length ? marks.Length - 1 : at - marks[k - 1] < marks[k] - at ? k - 1 : k;
    }

    static void Grain(float[] data, HeldSamples bank, SpokenBits.Bit bit, int middle, float period, double at, float loud, float throat)
    {
        int half = (int)(period / throat), centre = (int)Math.Round(at * Noise.Rate);
        for (int j = -half; j <= half; j++)
        {
            int o = centre + j;
            float source = middle + j * throat;
            int i = Mathf.FloorToInt(source);
            if (o < 0 || o >= data.Length || i < 0 || i + 1 >= bit.length) continue;
            float w = 0.5f + 0.5f * Mathf.Cos(Mathf.PI * j / (half + 1f)), a = bank[bit.from + i], b = bank[bit.from + i + 1];
            data[o] += loud * w * (a + (b - a) * (source - i));
        }
    }

    static void Shut(float[] data, float hz)
    {
        float k = Noise.Pass(hz), one = 0f;
        for (int i = 0; i < data.Length; i++) data[i] = Noise.Low(ref one, data[i], k);
    }
}
