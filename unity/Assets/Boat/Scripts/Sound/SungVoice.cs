using UnityEngine;

// A voice made from numbers (#1628), humming or singing the old song's notes (OldSong): the throat's tone as harmonics of a pitch that slides, sags, wanders and trembles as an untrained voice's does, each harmonic weighed by the mouth's shape (its resonances, moving from sound to sound; a hum's closed lips with their hole in the middle) and by how softly it is sung, breath blown through the same mouth, soft consonants, and a breath drawn before each line. Every note's tuning, length and swell is its own, from the singer's seed (D2). Plain sums, compiled by Unity and the core alike.
public struct Singer
{
    public float home, size, breath, soft, tremble, trembleHz, slide, loose, words, age, push;
    public bool hum;
    public uint seed;
}

public static class SungVoice
{
    const int Block = 32, Most = 48;
    const float Step = Block / (float)Noise.Rate, TopHz = 6500f;

    struct Mouth
    {
        public float f1, f2, f3, f4, nose, voiced, blown, hiss;

        public static Mouth Lerp(in Mouth a, in Mouth b, float k) => new()
        {
            f1 = a.f1 + (b.f1 - a.f1) * k, f2 = a.f2 + (b.f2 - a.f2) * k, f3 = a.f3 + (b.f3 - a.f3) * k, f4 = a.f4 + (b.f4 - a.f4) * k,
            nose = a.nose + (b.nose - a.nose) * k, voiced = a.voiced + (b.voiced - a.voiced) * k, blown = a.blown + (b.blown - a.blown) * k, hiss = a.hiss + (b.hiss - a.hiss) * k,
        };
    }

    static Mouth Open(float f1, float f2, float f3) => new() { f1 = f1, f2 = f2, f3 = f3, f4 = 3500f, voiced = 1f, blown = 1f };

    static Mouth Vowel(string v) => v switch
    {
        "e" => Open(480f, 1850f, 2500f),
        "ee" => Open(320f, 2150f, 2850f),
        "i" => Open(410f, 1880f, 2550f),
        "a" => Open(700f, 1200f, 2500f),
        "ae" => Open(620f, 1500f, 2450f),
        "ah" => Open(610f, 1150f, 2450f),
        "aw" => Open(540f, 860f, 2450f),
        "o" => Open(450f, 820f, 2400f),
        "u" => Open(340f, 950f, 2250f),
        _ => Open(490f, 1300f, 2450f),
    };

    static readonly Mouth Closed = new() { f1 = 400f, f2 = 1000f, f3 = 2150f, f4 = 3200f, nose = 1f, voiced = 1f, blown = 0.35f };

    static (Mouth mouth, float lasts) Consonant(string c, in Mouth next)
    {
        var m = next;
        switch (c)
        {
            case "m": m = Closed; m.f2 = 950f; m.voiced = 0.75f; return (m, 0.075f);
            case "n": m = Closed; m.f2 = 1350f; m.voiced = 0.7f; return (m, 0.065f);
            case "l": m = Open(360f, 1150f, 2600f); m.voiced = 0.65f; return (m, 0.06f);
            case "w": m = Open(320f, 720f, 2200f); m.voiced = 0.65f; return (m, 0.07f);
            case "y": m = Open(300f, 2150f, 2850f); m.voiced = 0.75f; return (m, 0.06f);
            case "h": m.voiced = 0.12f; m.blown = 5f; return (m, 0.07f);
            case "s": m.voiced = 0f; m.blown = 0.5f; m.hiss = 1f; return (m, 0.1f);
            case "z": m.voiced = 0.5f; m.hiss = 0.25f; return (m, 0.06f);
            case "t": case "k": case "p": m.voiced = 0f; m.blown = 1.2f; m.hiss = c == "t" ? 0.12f : 0f; return (m, 0.055f);
            case "d": case "g": case "b": m.f1 = 280f; m.voiced = 0.25f; m.blown = 0.4f; return (m, 0.045f);
            default: return (m, 0f);
        }
    }

    static float Gauss(ref Maker m) => (m.White() + m.White() + m.White()) * 0.58f;

    public static float[] Sing(in Singer who, Sung[] notes, float seconds)
    {
        int n = (int)(seconds * Noise.Rate), blocks = n / Block + 2;
        var m = new Maker { state = who.seed * 2654435761u + 1u };
        for (int i = 0; i < 16; i++) m.White();
        var pitch = new float[blocks];
        var loud = new float[blocks];
        var mouths = new Mouth[blocks];
        var drawn = new float[blocks];
        Aim(who, notes, ref m, pitch, loud, mouths, drawn);
        return Sound(who, ref m, pitch, loud, mouths, drawn, n);
    }

    static void Aim(in Singer who, Sung[] notes, ref Maker m, float[] pitch, float[] loud, Mouth[] mouths, float[] drawn)
    {
        int blocks = pitch.Length;
        float resting = notes.Length > 0 ? notes[0].note.degree - 1.5f : 0f;
        for (int b = 0; b < blocks; b++)
        {
            pitch[b] = resting;
            mouths[b] = who.hum ? Closed : Vowel("uh");
        }
        for (int k = 0; k < notes.Length; k++)
        {
            var s = notes[k];
            bool joined = !s.first, joins = k + 1 < notes.Length && !notes[k + 1].first;
            float off = 0.07f * (1f + who.age) * Gauss(ref m), scoop = s.first ? 0.9f + 0.7f * m.Unit() : 0f, scoopLasts = 0.07f + 0.08f * m.Unit();
            float swell = 0.35f + 0.4f * m.Unit(), size = 1f + 0.13f * Gauss(ref m), sags = s.last ? 0.35f + 0.3f * m.Unit() : 0f;
            size *= 0.78f + 0.3f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.15f + 0.8f * s.arc)) + 0.012f * Mathf.Max(0, s.note.degree - 4);
            size *= 1f + who.push * (s.eighth == 0 ? 0.35f : -0.1f);
            float ends = joins ? notes[k + 1].at : s.Ends - (s.last ? 0.12f : 0.05f), fades = joins ? 0f : s.last ? 0.22f + 0.12f * m.Unit() : 0.09f;
            float leads = joined ? who.slide * 0.7f : 0f, dip = joined ? (who.hum ? 0.2f + 0.45f * m.Unit() * m.Unit() : 0.12f) : 0f;
            if (joined && who.hum && notes[k - 1].note.degree == s.note.degree) dip = 0.6f;
            int from = Mathf.Max(0, (int)((s.at - leads) / Step)), to = Mathf.Min(blocks, (int)(ends / Step) + 1), until = joins ? to : Mathf.Min(blocks, k + 1 < notes.Length ? (int)((notes[k + 1].at - 0.05f) / Step) : blocks);
            for (int b = from; b < until; b++)
            {
                float t = b * Step - s.at, left = ends - b * Step, whole = Mathf.Max(0.05f, ends - s.at), u = Mathf.Clamp01(t / whole);
                pitch[b] = s.note.degree + off - scoop * Mathf.Clamp01(1f - t / scoopLasts) - sags * Mathf.Clamp01(1f - left / 0.25f);
                if (b >= to) continue;
                float body = size * (0.74f + 0.4f * Mathf.Sin(Mathf.PI * Mathf.Pow(u, swell + 0.35f)) - 0.16f * u);
                if (!joined) body *= Mathf.Clamp01((t + 0.02f) / (0.06f + 0.05f * who.soft));
                if (fades > 0f) body *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(left / fades));
                loud[b] = body * (1f - dip * Mathf.Exp(-(t / 0.04f) * (t / 0.04f)));
            }
            if (s.first)
            {
                float before = k > 0 ? s.at - (notes[k - 1].Ends - 0.12f) : 1f, takes = Mathf.Min(0.42f, before * 0.6f), depth = 0.6f + 0.6f * m.Unit();
                for (int b = Mathf.Max(0, (int)((s.at - takes - 0.07f) / Step)); b < Mathf.Min(blocks, (int)((s.at - 0.07f) / Step)); b++)
                {
                    float u = Mathf.Clamp01((b * Step - s.at + takes + 0.07f) / takes);
                    drawn[b] = depth * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 1.4f)), 1.5f);
                }
            }
            if (!who.hum) Shape(who, s, ends, joins, mouths);
        }
        Ease(who, ref m, pitch, loud, mouths);
    }

    static void Shape(in Singer who, in Sung s, float ends, bool joins, Mouth[] mouths)
    {
        var vowel = Vowel(s.note.vowel);
        var (on, onLasts) = Consonant(s.note.onset, vowel);
        var (off, offLasts) = Consonant(s.note.coda, vowel);
        float starts = s.at - onLasts * 0.7f;
        int from = Mathf.Max(0, (int)(starts / Step)), to = Mathf.Min(mouths.Length, (int)((ends + (joins ? 0f : 0.1f)) / Step) + 1);
        var glide = s.note.vowel == "a" ? Vowel("i") : s.note.vowel == "o" ? Vowel("u") : vowel;
        for (int b = from; b < to; b++)
        {
            float t = b * Step, into = t - starts, left = ends - t, late = Mathf.Clamp01(1f - left / 0.3f);
            var now = Mouth.Lerp(vowel, glide, 0.55f * late * late);
            if (into < onLasts) now = Mouth.Lerp(now, on, who.words);
            else if (left < offLasts * 1.4f) now = Mouth.Lerp(now, off, who.words);
            mouths[b] = now;
        }
    }

    static void Ease(in Singer who, ref Maker m, float[] pitch, float[] loud, Mouth[] mouths)
    {
        float at = pitch[0], going = 0f, w = 1f / who.slide, heard = 0f, turned = 0f, drift = 0f, waver = 0f, rough = 0f, swells = 0f, faster = 0f, held = 0f;
        Vector2 slow = Slow(1.6f), mid = Slow(0.3f), quick = Slow(0.012f), pace = Slow(0.6f), breathes = Slow(0.35f);
        var mouth = mouths[0];
        for (int b = 0; b < pitch.Length; b++)
        {
            for (int sub = 0; sub < 2; sub++)
            {
                going += ((pitch[b] - at) * w * w - 1.5f * w * going) * Step * 0.5f;
                at += going * Step * 0.5f;
            }
            held = Mathf.Abs(pitch[b] - at) < 0.4f && loud[b] > 0.1f ? held + Step : 0f;
            faster = Wander(faster, ref m, pace, out float rate);
            turned += (who.trembleHz + 0.5f * rate) * Step;
            drift = Wander(drift, ref m, slow, out float wide);
            waver = Wander(waver, ref m, mid, out float near);
            rough = Wander(rough, ref m, quick, out float grain);
            swells = Wander(swells, ref m, breathes, out float swell);
            float tremble = who.tremble * Mathf.Clamp01((held - 0.25f) / 0.6f) * (1f + 0.35f * near) * Mathf.Sin(turned * Mathf.PI * 2f);
            pitch[b] = at + 0.01f * (who.loose * (16f * wide + 16f * near) + (9f + 8f * who.age) * grain + tremble);
            heard += (loud[b] - heard) * (1f - Mathf.Exp(-Step / 0.016f));
            loud[b] = heard * (1f + 0.05f * swell + (0.02f + 0.03f * who.age) * grain + 0.0025f * tremble);
            mouth = Mouth.Lerp(mouth, mouths[b], 1f - Mathf.Exp(-Step / 0.018f));
            mouths[b] = mouth;
        }
    }

    static Vector2 Slow(float seconds)
    {
        float k = Mathf.Min(1f, Step / seconds);
        return new Vector2(k, Mathf.Sqrt((2f - k) / k) * 1.732f);
    }

    static float Wander(float held, ref Maker m, Vector2 slow, out float value)
    {
        held += (m.White() - held) * slow.x;
        value = Mathf.Clamp(held * slow.y, -2.5f, 2.5f);
        return held;
    }

    static Vector2 Times(Vector2 a, Vector2 b) => new(a.x * b.x - a.y * b.y, a.x * b.y + a.y * b.x);

    static Vector2 Peak(float f, float at, float wide)
    {
        float re = 1f - f * f / (at * at), im = f * wide / (at * at), d = 1f / (re * re + im * im);
        return new Vector2(re * d, -im * d);
    }

    static Vector2 Hole(float f, float at, float wide) => new(1f - f * f / (at * at), f * wide / (at * at));

    static Vector2 Through(float f, in Mouth m, float size)
    {
        var v = Peak(f, m.f1 * size, 75f + 95f * m.nose);
        v = Times(v, Peak(f, m.f2 * size, 100f + 130f * m.nose));
        v = Times(v, Peak(f, m.f3 * size, 150f + 170f * m.nose));
        v = Times(v, Peak(f, m.f4 * size, 260f + 200f * m.nose));
        if (m.nose > 0.01f) v = Vector2.Lerp(v, Times(v, Hole(f, 1450f * size, 420f)), m.nose);
        return v / Mathf.Sqrt(1f + m.nose * f * f / (2200f * 2200f));
    }

    static float[] Sound(in Singer who, ref Maker m, float[] pitch, float[] loud, Mouth[] mouths, float[] drawn, int n)
    {
        var made = new float[n];
        float[] re = new float[Most + 1], im = new float[Most + 1], dre = new float[Most + 1], dim = new float[Most + 1], own = new float[Most + 1];
        var pipes = new float[4 * 5];
        var own2 = Slow(0.09f);
        double phase = 0.0;
        float hissLow = 0f, hissHigh = 0f, level = 0f, blow = 0f, hiss = 0f;
        for (int b = 0; b * Block < n; b++)
        {
            float hz = who.home * Mathf.Pow(2f, pitch[b] / 12f), l = loud[b], open = Mathf.Clamp(l, 0f, 1.6f);
            var mouth = mouths[b];
            float bright = Mathf.Lerp(3400f, 560f, who.soft) * (0.45f + 0.65f * open), first = 1f + 0.5f * who.soft;
            int many = Mathf.Min(Most, (int)(TopHz / hz));
            for (int k = 1; k <= Most; k++)
            {
                var want = Vector2.zero;
                own[k] += (m.White() - own[k]) * own2.x;
                if (k <= many && l > 1e-4f)
                {
                    float f = hz * k, source = (k == 1 ? first : 1f) / k / (1f + f * f / (bright * bright)) * (1f + (0.02f + 0.008f * Mathf.Min(k, 12)) * own[k] * own2.y);
                    want = Through(f, mouth, who.size) * (source * l * mouth.voiced);
                }
                dre[k] = (want.x - re[k]) / Block;
                dim[k] = (want.y - im[k]) / Block;
            }
            Tune(pipes, 0, mouth.f1 * who.size, 160f, 0.7f);
            Tune(pipes, 1, mouth.f2 * who.size, 220f, 1f - 0.4f * mouth.nose);
            Tune(pipes, 2, mouth.f3 * who.size, 320f, 1f - 0.7f * mouth.nose);
            Tune(pipes, 3, mouth.f4 * who.size, 500f, 1f - 0.8f * mouth.nose);
            float blowTo = who.breath * (0.05f * l * mouth.blown * (who.hum ? 1.6f : 1f)), drawTo = who.breath * 0.055f * drawn[b], hissTo = 0.012f * mouth.hiss * who.words * Mathf.Clamp01(l * 2f + 0.3f);
            for (int i = b * Block, end = Mathf.Min(n, i + Block); i < end; i++)
            {
                phase += hz / Noise.Rate;
                if (phase >= 1.0) phase -= 1.0;
                float turn = (float)(phase * 2.0 * System.Math.PI), c1 = Mathf.Cos(turn), s1 = Mathf.Sin(turn), c = 1f, s = 0f, sum = 0f;
                for (int k = 1; k <= many; k++)
                {
                    float cn = c * c1 - s * s1;
                    s = c * s1 + s * c1;
                    c = cn;
                    re[k] += dre[k];
                    im[k] += dim[k];
                    sum += re[k] * c - im[k] * s;
                }
                float w = m.White();
                level += (blowTo - level) * 0.01f;
                blow += (drawTo - blow) * 0.01f;
                hiss += (hissTo - hiss) * 0.01f;
                float air = w * (level * (0.35f + 0.65f * Mathf.Max(0f, c1)) + blow), through = 0f;
                for (int p = 0; p < 4; p++) through += Pipe(pipes, p, air);
                float h = m.White();
                hissLow += (h - hissLow) * 0.72f;
                hissHigh += (hissLow - hissHigh) * 0.55f;
                made[i] = sum + through + (hissLow - hissHigh) * hiss;
            }
            for (int k = many + 1; k <= Most; k++)
            {
                re[k] = 0f;
                im[k] = 0f;
            }
        }
        return made;
    }

    static void Tune(float[] s, int pipe, float hz, float wide, float share)
    {
        int k = pipe * 5;
        float r = Mathf.Exp(-Mathf.PI * wide / Noise.Rate), w = 2f * Mathf.PI * Mathf.Min(hz, Noise.Rate * 0.45f) / Noise.Rate;
        s[k + 2] = 2f * r * Mathf.Cos(w);
        s[k + 3] = r * r;
        s[k + 4] = (1f - r) * share;
    }

    static float Pipe(float[] s, int pipe, float x)
    {
        int k = pipe * 5;
        float y = s[k + 2] * s[k] - s[k + 3] * s[k + 1] + x * s[k + 4];
        s[k + 1] = s[k];
        s[k] = y;
        return y * 4f;
    }
}
