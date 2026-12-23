using UnityEngine;

// A whale's sounds from numbers (#1502), asked for by name (Sounds): the blow, a great soft door let go in a stone hall, a rush of air that darkens as it empties and a low body under it that rings on; the breath drawn, hollow and rising; the water running off her tail; and the old one's song, one phrase of slow moans, creaks and a climbing cry, clear for an ear under water, and the same phrase as the raft's logs give it back at night, the low notes only and the wood humming with them. Their names and how loud they are is WhaleHeard.
public static class WhaleRecipes
{
    static readonly (float from, float seconds, float low, float high, float loud, float rasp)[] phrase =
    {
        (0.2f, 2.6f, 146f, 118f, 0.9f, 0.1f), (3.4f, 1.9f, 122f, 171f, 0.8f, 0.15f), (5.9f, 0.9f, 74f, 66f, 0.7f, 0.9f), (7.2f, 0.9f, 70f, 63f, 0.6f, 0.9f), (8.6f, 2.3f, 210f, 392f, 0.75f, 0.05f), (11.3f, 2.9f, 158f, 98f, 1f, 0.12f),
    };

    public static readonly SoundRecipe Blow = MakeBlow(), Draw = MakeDraw(), Drip = MakeDrip(), Song = MakeSong(), Hum = MakeHum();

    public static readonly SoundRecipe[] All = { Blow, Draw, Drip, Song, Hum };

    static SoundRecipe MakeBlow()
    {
        float under = Noise.Pass(140f);
        return new SoundRecipe(WhaleHeard.BlowName, 3.6f, 1502u, (ref Maker m) =>
        {
            var s = m.Bank(5);
            float t = m.t, open = Mathf.Clamp01(t / 0.05f), empties = t < 0.75f ? 1f - 0.35f * t : 0.74f * Noise.Decay(t - 0.75f, 0.24f);
            float top = Noise.Pass(Mathf.Lerp(2600f, 480f, Mathf.Clamp01(t / 1.3f))), n = m.White();
            float air = Noise.Low(ref s[1], Noise.Low(ref s[0], n, top), top) - Noise.Low(ref s[2], n, under);
            s[3] += (m.White() - s[3]) * 0.004f;
            float flutter = 1f + 6f * s[3];
            float hall = Noise.Low(ref s[4], n, Noise.Pass(230f)) * (Noise.Decay(t - 0.06f, 0.95f) * Mathf.Clamp01(t / 0.12f));
            float body = 0.22f * Noise.Knock(t, 83f, 0.34f) + 0.13f * Noise.Knock(t, 131f, 0.24f) + 0.07f * Noise.Knock(t - 0.03f, 207f, 0.16f);
            return open * empties * flutter * air + 1.5f * hall + body;
        });
    }

    static SoundRecipe MakeDraw()
    {
        return new SoundRecipe(WhaleHeard.DrawName, 1.3f, 1503u, (ref Maker m) =>
        {
            var s = m.Bank(4);
            float t = m.t / 1.0f, swell = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI), at = Mathf.Lerp(260f, 520f, Mathf.Clamp01(t)), n = m.White();
            float k = Noise.Pass(at * 1.7f), under = Noise.Pass(at * 0.55f);
            float hollow = Noise.Low(ref s[1], Noise.Low(ref s[0], n, k), k) - Noise.Low(ref s[2], s[1], under);
            return swell * swell * hollow * (1f + 0.4f * Mathf.Sin(m.t * 6.2831853f * 23f));
        });
    }

    static SoundRecipe MakeDrip()
    {
        return new SoundRecipe(WhaleHeard.DripName, 6f, 1504u, (ref Maker m) =>
        {
            var s = m.Bank(Noise.BubbleBank + 4);
            int end = Noise.BubbleBank;
            float pours = Mathf.Clamp01(m.t / 0.5f) * (m.t < 2.4f ? 1f : Noise.Decay(m.t - 2.4f, 1.1f)), n = m.White();
            float sheet = Noise.Low(ref s[end], n, Noise.Pass(3400f)) - Noise.Low(ref s[end + 1], n, Noise.Pass(700f));
            float drops = Noise.Bubbles(ref m, s, 0, 12f + 130f * pours, 500f, 2600f, 0.0006f);
            return 0.55f * sheet * pours + 0.3f * drops * (0.25f + 0.75f * pours);
        });
    }

    static float Sung(ref Maker m, int notes, float cut)
    {
        var s = m.Bank(4);
        float sum = 0f;
        for (int i = 0; i < notes; i++)
        {
            var (from, seconds, low, high, loud, rasp) = phrase[i];
            float t = (m.t - from) / seconds;
            if (t < 0f || t > 1f) continue;
            float glides = Mathf.SmoothStep(0f, 1f, t), hz = low * Mathf.Pow(high / low, glides) * (1f + 0.012f * Mathf.Sin(m.t * 6.2831853f * 4.3f));
            if (hz > cut) loud *= cut / hz * cut / hz;
            s[0] += hz / Noise.Rate;
            s[0] -= Mathf.Floor(s[0]);
            float a = s[0] * 6.2831853f, swell = Mathf.Clamp01(t * 7f) * Mathf.Clamp01((1f - t) * 4f);
            float voice = Mathf.Sin(a) + 0.42f * Mathf.Sin(2f * a + 0.4f) + 0.2f * Mathf.Sin(3f * a + 1.1f) + 0.09f * Mathf.Sin(5f * a);
            float creaks = Mathf.Max(0f, Mathf.Sin(m.t * 6.2831853f * (19f + 6f * t)));
            sum += loud * swell * voice * Mathf.Lerp(1f, creaks * creaks * 1.7f, rasp);
        }
        return sum;
    }

    static float Echoed(ref Maker m, float dry, float share, int from)
    {
        const int far = 9200, further = 14900;
        int at = (int)m.b % 16384;
        float wet = m.bank[from + (at + 16384 - far) % 16384] * 0.6f + m.bank[from + (at + 16384 - further) % 16384] * 0.45f;
        Noise.Low(ref m.c, wet, 0.18f);
        m.bank[from + at] = dry + m.c * 0.55f;
        m.b = at + 1;
        return dry + share * m.c;
    }

    static SoundRecipe MakeSong() => new(WhaleHeard.SongName, WhaleHeard.PhraseSeconds + 2.5f, 1505u, (ref Maker m) =>
    {
        m.Bank(4 + 16384);
        return Echoed(ref m, Sung(ref m, phrase.Length, 900f), 0.7f, 4) * Mathf.Clamp01((WhaleHeard.PhraseSeconds + 2.5f - m.t) / 0.6f);
    });

    static SoundRecipe MakeHum() => new(WhaleHeard.HumName, WhaleHeard.PhraseSeconds + 2.5f, 1507u, (ref Maker m) =>
    {
        m.Bank(4 + 16384);
        float sung = Echoed(ref m, Sung(ref m, phrase.Length, 130f), 0.8f, 4);
        Noise.Low(ref m.d, sung, Noise.Pass(190f));
        Noise.Low(ref m.e, m.d, Noise.Pass(260f));
        return (m.e + 0.02f * (m.White() * Mathf.Abs(m.e))) * Mathf.Clamp01((WhaleHeard.PhraseSeconds + 2.5f - m.t) / 0.6f);
    });
}
