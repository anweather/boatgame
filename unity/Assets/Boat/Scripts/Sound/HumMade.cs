using System.Collections.Generic;
using UnityEngine;

// A person humming a sentence, made from numbers (#1567): breath through two folds that open and shut, never twice quite alike, through a throat, nose and half-shut mouth whose shape slides from one syllable's vowel to the next and closes on the sound each begins with. The pitch leans: it sinks through a sentence, climbs to a stressed syllable and gets there late, drops off at the end. The mouth (HumMouth) makes it one person's: how long the throat, how much breath, how rough, how far through the nose. The same line, the same samples on every machine.
public static class HumMade
{
    public const float Tail = 0.35f, Lead = 0.32f, FrameSeconds = 0.004f, Level = 0.16f, JoinsUnder = 0.11f, BreathesOver = 0.45f, AfterLean = 1.6f;
    const int Over = 3, Formants = 5;

    struct HumFrame
    {
        public float voice, breath, hiss, pitch, nose, open, f1, f2, f3, press, creak;
    }

    static (float f1, float f2, float f3) Vowel(char v) => v switch
    {
        'a' => (640f, 1190f, 2480f),
        'e' => (500f, 1640f, 2450f),
        'i' => (380f, 1960f, 2620f),
        'o' => (490f, 900f, 2400f),
        'u' => (390f, 1020f, 2280f),
        'y' => (390f, 1820f, 2560f),
        _ => (500f, 1380f, 2450f),
    };

    enum HumBegins { Open, Hum, Slide, Stop, Air }

    static HumBegins Onset(char c) => c switch
    {
        'm' or 'n' => HumBegins.Hum,
        'l' or 'r' or 'w' or 'y' => HumBegins.Slide,
        'b' or 'c' or 'd' or 'g' or 'k' or 'p' or 'q' or 't' or 'x' or 'j' => HumBegins.Stop,
        'f' or 'h' or 's' or 'v' or 'z' => HumBegins.Air,
        _ => HumBegins.Open,
    };

    static float Locus(char c) => c switch { 'm' or 'b' or 'p' or 'w' or 'f' or 'v' => 850f, 'n' or 'd' or 't' or 's' or 'z' or 'l' => 1650f, 'r' => 1300f, 'y' or 'j' => 2050f, _ => 1500f };

    static float Soft(float u)
    {
        u = Mathf.Clamp01(u);
        return u * u * (3f - 2f * u);
    }

    public static float[] Of(HumLine line)
    {
        var notes = line.notes;
        if (notes == null || notes.Count == 0) return new float[0];
        var frames = Frames(line);
        return Sung(line, frames, false);
    }

    public static float[] Bettered(HumLine line)
    {
        if (line.notes == null || line.notes.Count == 0) return new float[0];
        var frames = Frames(line);
        foreach (var n in line.notes)
            if (n.ends) Creaks(frames, n);
        return Sung(line, frames, true);
    }

    static void Creaks(HumFrame[] f, HumNote last)
    {
        int a = Mathf.Clamp((int)((last.at + 0.6f * last.seconds) / FrameSeconds), 0, f.Length - 1), b = Mathf.Min(f.Length, (int)((last.End + 0.12f) / FrameSeconds));
        for (int k = a; k < b; k++) f[k].creak = Soft((k - a) / (float)Mathf.Max(1, b - a) * 2f);
    }

    public static float[] Pitches(HumLine line) => System.Array.ConvertAll(Frames(line), f => f.pitch);

    static HumFrame[] Frames(HumLine line)
    {
        var notes = line.notes;
        var mouth = line.mouth;
        int seed = unchecked(mouth.seed * 31 + line.moment), count = Mathf.CeilToInt((line.Seconds + Tail) / FrameSeconds) + 1;
        float U(int i, int k) => Seeded.Unit(seed, i, k, 15672);
        float Two(int i, int k) => 2f * U(i, k) - 1f;
        var f = new HumFrame[count];
        int first = 0;
        for (int from = 0; from < notes.Count; from = first)
        {
            first = from + 1;
            while (first < notes.Count && !notes[first - 1].ends) first++;
            float begins = notes[from].at, length = Mathf.Max(0.2f, notes[first - 1].End - begins);
            bool drawsBreath = from == 0 ? begins > 0.2f : begins - notes[from - 1].End > BreathesOver;
            if (drawsBreath) Inhale(f, begins, Mathf.Min(Lead, from == 0 ? begins : begins - notes[from - 1].End - 0.08f), 0.5f + 0.5f * U(from, 1));
            var phrase = new HumPhrase { from = from, to = first, begins = begins, length = length, lifts = notes[first - 1].pitch > notes[from].pitch + 0.3f, leans = Leaned(notes, from, first, U(from, 11)) };
            for (int i = from; i < first; i++) Syllable(f, notes, i, phrase, mouth, U, Two);
        }
        Hold(f);
        Smooth(f, 0.011f, (ref HumFrame x) => ref x.voice);
        Smooth(f, 0.012f, (ref HumFrame x) => ref x.breath);
        Smooth(f, 0.012f, (ref HumFrame x) => ref x.hiss);
        Smooth(f, 0.022f, (ref HumFrame x) => ref x.nose);
        Smooth(f, 0.016f, (ref HumFrame x) => ref x.open);
        Smooth(f, 0.02f, (ref HumFrame x) => ref x.f1);
        Smooth(f, 0.03f, (ref HumFrame x) => ref x.f2);
        Smooth(f, 0.03f, (ref HumFrame x) => ref x.f3);
        Smooth(f, 0.03f, (ref HumFrame x) => ref x.press);
        Smooth(f, 0.03f, (ref HumFrame x) => ref x.pitch);
        return f;
    }

    struct HumPhrase
    {
        public int from, to, leans;
        public float begins, length;
        public bool lifts;
    }

    static int Leaned(IReadOnlyList<HumNote> notes, int from, int to, float pick)
    {
        var stressed = new List<int>();
        for (int i = from; i < to; i++)
            if (notes[i].stressed) stressed.Add(i);
        if (stressed.Count == 0) return from + Mathf.Min(to - from - 1, (int)(pick * (to - from)));
        return stressed[pick < 0.55f ? stressed.Count - 1 : Mathf.Min(stressed.Count - 1, (int)((pick - 0.55f) / 0.45f * stressed.Count))];
    }

    static void Inhale(HumFrame[] f, float before, float seconds, float much)
    {
        if (seconds < 0.1f) return;
        int a = Mathf.Max(0, (int)((before - seconds) / FrameSeconds)), b = Mathf.Min(f.Length, (int)((before - 0.04f) / FrameSeconds));
        for (int k = a; k < b; k++)
        {
            float u = (k - a) / (float)Mathf.Max(1, b - a);
            f[k].breath = 0.16f * much * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 1.5f)), 1.3f);
            f[k].open = 0.7f;
        }
    }

    static void Syllable(HumFrame[] f, IReadOnlyList<HumNote> notes, int i, HumPhrase phrase, HumMouth mouth, System.Func<int, int, float> u, System.Func<int, int, float> two)
    {
        var n = notes[i];
        int from = phrase.from, to = phrase.to;
        var kind = Onset(n.onset);
        bool last = i == to - 1, joins = i + 1 < to && notes[i + 1].at - n.End < JoinsUnder;
        float until = joins ? notes[i + 1].at : n.End;
        float closes = Mathf.Min(n.seconds * 0.42f, kind switch { HumBegins.Hum => 0.075f, HumBegins.Slide => 0.06f, HumBegins.Stop => 0.058f, HumBegins.Air => 0.066f, _ => i == from ? 0f : 0.03f } * (1f + 0.3f * two(i, 2)));
        var v = Vowel(n.vowel);
        float lax = n.stressed ? 0.12f : 0.45f;
        var (n1, n2, n3) = Vowel('.');
        float f1 = Mathf.Lerp(v.f1, n1, lax) * (1f + 0.07f * two(i, 3)), f2 = Mathf.Lerp(v.f2, n2, lax) * (1f + 0.06f * two(i, 4)), f3 = Mathf.Lerp(v.f3, n3, lax) * (1f + 0.03f * two(i, 5));
        float opens = Mathf.Lerp(0.95f, 0.45f, mouth.shut) * (n.stressed ? 1.1f : 0.82f) * (1f + 0.15f * two(i, 6));
        float climbs = (i == phrase.leans ? 6.8f + 1.5f * two(i, 7) : n.stressed && u(i, 12) < 0.55f ? 3.4f + 1.6f * two(i, 7) : -0.6f + 1.5f * two(i, 7)) * mouth.lilt;
        float peak = (last ? 0.3f : 0.4f) + 0.3f * u(i, 8), falls = (last ? phrase.lifts ? -3.2f : 5.4f : i == phrase.leans ? 4.4f : n.stressed ? 1.8f : 0.6f) * mouth.lilt * (0.7f + 0.6f * u(i, 9)) + (last && !phrase.lifts ? Mathf.Max(0f, climbs) : 0f);
        var after = i + 1 < to ? Vowel(notes[i + 1].vowel) : (n1, n2, n3);
        float strength = n.loud * (1f + 0.12f * two(i, 10));
        int a = Mathf.Max(0, (int)(n.at / FrameSeconds)), b = Mathf.Min(f.Length, (int)((until + (last ? 0.12f : 0f)) / FrameSeconds) + 1);
        for (int k = a; k < b; k++)
        {
            float t = k * FrameSeconds - n.at, into = Mathf.Clamp01(t / Mathf.Max(0.05f, n.seconds)), through = Mathf.Clamp01((k * FrameSeconds - phrase.begins) / phrase.length), arch = Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Clamp01(0.06f + 0.9f * into), 0.75f)), slides = 0.4f * Soft(into * 1.8f - 0.8f);
            ref var x = ref f[k];
            float sinks = 1.7f - 3.6f * Mathf.Pow(through, 0.7f);
            if (!phrase.lifts && phrase.leans < i) sinks -= AfterLean * mouth.lilt;
            x.pitch = n.pitch + sinks + climbs * Soft(into / peak) - falls * Soft((into - peak) / (1.05f - peak)) - (i == from ? 1.8f * (1f - Soft(t / 0.11f)) : 0f) - (kind is HumBegins.Stop or HumBegins.Air ? 0.7f * (1f - Soft(t / 0.07f)) : 0f);
            float swell = 0.55f + 0.45f * arch, ebbs = last ? 1f - Soft((t - n.seconds * 0.55f) / (n.seconds * 0.45f + 0.1f)) : 1f;
            x.voice = strength * swell * ebbs;
            x.breath = strength * (0.1f + mouth.breath) * 0.55f * (last ? 1f + 1.2f * Soft(into * 1.2f - 0.4f) : 1f) * ebbs;
            x.hiss = 0f;
            x.nose = mouth.nose * 0.6f;
            x.open = opens * (0.55f + 0.5f * arch);
            x.f1 = Mathf.Lerp(f1, after.Item1, slides) * (0.84f + 0.18f * arch);
            x.f2 = Mathf.Lerp(f2, after.Item2, slides);
            x.f3 = Mathf.Lerp(f3, after.Item3, slides);
            x.press = (n.stressed ? 1f : 0.6f) * (0.5f + 0.5f * arch);
            if (last) x.press *= 1f - 0.7f * Soft(into * 1.3f - 0.3f);
            if (t >= closes) continue;
            x.f1 = Mathf.Lerp(270f, f1, 0.15f);
            x.f2 = Mathf.Lerp(Locus(n.onset), f2, 0.35f);
            switch (kind)
            {
                case HumBegins.Hum: x.voice *= 0.72f; x.nose = 1f; x.open = 0.05f; x.breath *= 0.5f; break;
                case HumBegins.Slide: x.voice *= 0.74f; x.open *= 0.45f; break;
                case HumBegins.Stop:
                    bool lets = t > closes - 0.014f;
                    x.voice *= i == from ? 0.05f : 0.5f;
                    x.open = lets ? 0.4f : 0.05f;
                    x.breath = lets ? strength * 0.22f : 0f;
                    break;
                case HumBegins.Air: x.voice *= n.onset is 'v' or 'z' ? 0.6f : 0.35f; x.hiss = strength * (n.onset == 'h' ? 0f : 0.1f); x.breath = strength * (n.onset == 'h' ? 0.36f : 0.14f); x.open *= 0.55f; break;
                default: x.voice *= 0.8f; x.open *= 0.8f; break;
            }
        }
    }

    delegate ref float HumTrack(ref HumFrame f);

    static void Smooth(HumFrame[] f, float seconds, HumTrack of)
    {
        float k = 1f - Mathf.Exp(-FrameSeconds / seconds * 1.6f), one = of(ref f[0]), two = one;
        for (int i = 0; i < f.Length; i++)
        {
            one += (of(ref f[i]) - one) * k;
            two += (one - two) * k;
            of(ref f[i]) = two;
        }
    }

    static void Hold(HumFrame[] f)
    {
        int first = System.Array.FindIndex(f, x => x.f1 > 0f);
        var shape = f[first];
        for (int i = 0; i < f.Length; i++)
        {
            if (f[i].f1 > 0f)
            {
                shape = f[i];
                continue;
            }
            f[i].f1 = shape.f1;
            f[i].f2 = shape.f2;
            f[i].f3 = shape.f3;
            f[i].pitch = shape.pitch;
            f[i].nose = shape.nose;
            f[i].press = shape.press;
            f[i].open = Mathf.Max(f[i].open, shape.open * 0.5f);
        }
    }

    struct HumRinging
    {
        float a, b, c, y1, y2;

        public void Set(float hz, float wide)
        {
            hz = Mathf.Min(hz, Noise.Rate * 0.46f);
            float r = Mathf.Exp(-Mathf.PI * wide / Noise.Rate);
            c = -r * r;
            b = 2f * r * Mathf.Cos(2f * Mathf.PI * hz / Noise.Rate);
            a = 1f - b - c;
        }

        public float Next(float x)
        {
            float y = a * x + b * y1 + c * y2;
            y2 = y1;
            y1 = y;
            return y;
        }
    }

    static float[] Sung(HumLine line, HumFrame[] f, bool bettered)
    {
        var mouth = line.mouth;
        var m = new Maker { state = unchecked((uint)(mouth.seed * 7919 + line.moment * 104729)) * 2654435761u + 1u };
        for (int i = 0; i < 24; i++) m.White();
        int n = (int)((line.Seconds + Tail) * Noise.Rate);
        var data = new float[n];
        var throat = new HumRinging[Formants];
        var hissed = new HumRinging();
        hissed.Set(3100f, 1500f);
        float phase = 0f, jitter = 1f, shimmer = 1f, flow = 0f, lastFlow = 0f, tilt = 0f, lips = 0f, lips2 = 0f, nose1 = 0f, nose2 = 0f, drift = 0f, drift2 = 0f, turn = 0f, air = 0f, everyOther = 1f, dc = 0f, dcWas = 0f, wanders = 0f;
        var slow = Noise.Slow(0.12f);
        var slower = Noise.Slow(0.7f);
        float step = FrameSeconds * Noise.Rate;
        var now = f[0];
        float noseK = Noise.Pass(330f * mouth.tract);
        for (int i = 0; i < n; i++)
        {
            if (i % 16 == 0)
            {
                float at = i / step;
                int k = Mathf.Min((int)at, f.Length - 2);
                now = Between(f[k], f[k + 1], at - k);
                float half = mouth.tract * (1f + 0.012f * drift2);
                throat[0].Set(now.f1 * half, 75f + 70f * mouth.nose + 40f * mouth.breath);
                throat[1].Set(now.f2 * half, 110f + 60f * now.nose);
                throat[2].Set(now.f3 * half, 170f);
                throat[3].Set(3350f * mouth.tract, 280f);
                throat[4].Set(3900f * mouth.tract, 380f);
            }
            float d = Noise.Wander(ref drift, m.White(), slow), d2 = Noise.Wander(ref drift2, m.White(), slower);
            turn += 5.3f / Noise.Rate;
            float shake = mouth.shake * Mathf.Sin(2f * Mathf.PI * turn + d2);
            float hz = mouth.hz * Mathf.Pow(2f, (now.pitch + 0.16f * d + 0.3f * d2 + 0.35f * shake) / 12f) * jitter;
            if (bettered)
            {
                hz *= 1f - 0.16f * now.creak * mouth.rough;
                if (i % 16 == 0) throat[0].Set(now.f1 * mouth.tract * (1f + 0.03f * flow), 60f + 60f * mouth.nose + 40f * mouth.breath + 110f * flow);
            }
            float open = Mathf.Clamp(0.66f - 0.14f * now.press + 0.1f * mouth.breath, 0.42f, 0.8f), source = 0f;
            for (int o = 0; o < Over; o++)
            {
                phase += hz / (Noise.Rate * Over);
                if (phase >= 1f)
                {
                    phase -= 1f;
                    float ragged = mouth.rough * (0.5f + 1.2f * (1f - now.press));
                    jitter = 1f + (0.007f + 0.018f * ragged) * m.White();
                    shimmer = 1f + (0.05f + 0.12f * ragged) * m.White();
                    float halves = 0.1f * ragged + (bettered ? 0.42f * now.creak * (0.35f + mouth.rough) : 0f);
                    if (bettered)
                    {
                        wanders += (m.White() - wanders) * 0.09f;
                        jitter += 0.03f * wanders;
                        shimmer += 0.5f * wanders;
                    }
                    everyOther = everyOther > 1f ? 1f - halves : 1f + halves;
                }
                float u = phase / open;
                flow = u < 1f ? 6.75f * u * u * (1f - u) : 0f;
                source += flow - lastFlow;
                lastFlow = flow;
            }
            source *= Noise.Rate / Mathf.Max(60f, hz) * 0.16f * shimmer * everyOther;
            tilt += (source - tilt) * Noise.Pass(1500f + 1900f * now.press);
            float white = m.White();
            air += (white - air) * 0.55f;
            float breathing = air * now.breath * (0.45f + 0.55f * flow);
            float x = tilt * now.voice * (1f + 0.05f * d + 0.08f * shake) + breathing * 0.8f;
            for (int k = 0; k < Formants; k++) x = throat[k].Next(x);
            float through = Noise.Pass(bettered ? Mathf.Lerp(420f, 4200f, Mathf.Pow(Mathf.Clamp01(now.open), 1.1f)) : Mathf.Lerp(380f, 2900f, Mathf.Pow(Mathf.Clamp01(now.open), 1.2f)));
            lips += (x - lips) * through;
            lips2 += (lips - lips2) * Mathf.Min(1f, through * 1.5f);
            nose1 += (x - nose1) * noseK;
            nose2 += (nose1 - nose2) * noseK;
            float y = lips2 * (1f - 0.35f * now.nose) + nose2 * 1.1f * now.nose + hissed.Next(white) * now.hiss * 0.25f;
            dc = y - dcWas + 0.985f * dc;
            dcWas = y;
            data[i] = dc;
        }
        return Levelled(data, line);
    }

    static HumFrame Between(HumFrame a, HumFrame b, float u) => new()
    {
        voice = a.voice + (b.voice - a.voice) * u, breath = a.breath + (b.breath - a.breath) * u, hiss = a.hiss + (b.hiss - a.hiss) * u, pitch = a.pitch + (b.pitch - a.pitch) * u, nose = a.nose + (b.nose - a.nose) * u,
        open = a.open + (b.open - a.open) * u, f1 = a.f1 + (b.f1 - a.f1) * u, f2 = a.f2 + (b.f2 - a.f2) * u, f3 = a.f3 + (b.f3 - a.f3) * u, press = a.press + (b.press - a.press) * u, creak = a.creak + (b.creak - a.creak) * u,
    };

    public static float[] Levelled(float[] data, HumLine line)
    {
        double sum = 0.0;
        float seconds = 0f, loud = 0f;
        foreach (var n in line.notes)
        {
            for (int i = (int)(n.at * Noise.Rate), to = Mathf.Min(data.Length, (int)(n.End * Noise.Rate)); i < to; i++) sum += data[i] * (double)data[i];
            seconds += n.seconds;
            loud += n.loud * n.seconds;
        }
        float rms = (float)System.Math.Sqrt(sum / System.Math.Max(1.0, seconds * Noise.Rate)), gain = Level * Mathf.Sqrt(loud / Mathf.Max(0.01f, seconds)) / Mathf.Max(rms, 1e-6f);
        for (int i = 0; i < data.Length; i++) data[i] = Noise.Top * (float)System.Math.Tanh(data[i] * gain / Noise.Top) * Soft((data.Length - i) / (0.03f * Noise.Rate));
        return data;
    }
}
