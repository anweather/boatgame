using UnityEngine;

// What a hollow gives back (CaveEcho) made into samples that any dry sound can be sent through, a side at a time: the first tenth of a second as single returns, the rest a rough grain whose strength follows the rays, low, middle and high each on its own, with the hum of two near walls laid in where they sing. In a hollow as large as a great hall the far returns are lifted by one stated share, for an ear strains in the dark and headphones do not; nothing else is chosen by hand. The same rock, the same samples.
public static class CaveAnswer
{
    public const float LowUnder = 420f, HighOver = 2600f, Lifts = 0.65f, LiftsPast = 12f, LiftsFrom = 0.04f, LiftsWhole = 0.16f, Early = 0.09f, SingsLoud = 0.05f, Ends = 0.12f;

    public static float Large(CaveHeard heard) => Mathf.Clamp01((heard.open - heard.lost - LiftsFrom) / (LiftsWhole - LiftsFrom));

    public static float Lift(float metres, float large) => Mathf.Pow(Mathf.Max(1f, metres / LiftsPast), 2f * Lifts * large);

    public static float[] Samples(CaveHeard heard, bool rightSide, int rate)
    {
        int bins = heard.Bins, each = (int)(CaveEcho.Bin * rate), n = bins * each;
        var made = new float[n];
        float low = 1f - Mathf.Exp(-2f * Mathf.PI * LowUnder / rate), high = 1f - Mathf.Exp(-2f * Mathf.PI * HighOver / rate);
        float large = Large(heard), metres = CaveEcho.Bin * CaveEcho.Speed;
        for (int band = 0; band < CaveEcho.Bands; band++)
        {
            var side = rightSide ? heard.right[band] : heard.left[band];
            float a = 0f, b = 0f, c = 0f;
            for (int k = 0; k < bins; k++)
            {
                float here = side[k] * Lift((k + 0.5f) * metres, large), next = k + 1 < bins ? side[k + 1] * Lift((k + 1.5f) * metres, large) : 0f;
                bool early = k * CaveEcho.Bin < Early;
                float from = Mathf.Sqrt(2f * here / each), to = Mathf.Sqrt(2f * next / each);
                for (int i = 0; i < each; i++)
                {
                    int at = k * each + i;
                    float luck = CaveEcho.Luck(at, band, rightSide ? 12 : 11), x;
                    if (early)
                    {
                        x = i % 11 == (int)(CaveEcho.Luck(at / 11, 7, 13) * 11f) ? (luck < 0.5f ? -1f : 1f) * Mathf.Sqrt(11f * 2f * here / each) : 0f;
                    }
                    else x = (luck * 2f - 1f) * 1.732f * Mathf.Lerp(from, to, i / (float)each);
                    if (band == 0)
                    {
                        a += (x - a) * low;
                        b += (a - b) * low;
                        made[at] += b;
                    }
                    else if (band == 1)
                    {
                        a += (x - a) * low;
                        b += (x - b) * high;
                        c += (b - a - c) * high;
                        made[at] += c;
                    }
                    else
                    {
                        a += (x - a) * high;
                        made[at] += x - a;
                    }
                }
            }
        }
        Sing(heard, made, rate);
        int ends = Mathf.Min(n, (int)(Ends * rate));
        for (int i = 0; i < ends; i++) made[n - 1 - i] *= i / (float)ends;
        return made;
    }

    static void Sing(CaveHeard heard, float[] made, int rate)
    {
        if (heard.singsHz <= 0f) return;
        for (int part = 1; part <= 3; part++)
        {
            float hz = heard.singsHz * part, dies = 6.9f / (heard.singsSeconds / part * rate), w = 2f * Mathf.PI * hz / rate, loud = SingsLoud * Mathf.Sqrt(heard.Close * hz / rate) / part;
            for (int i = 0; i < made.Length; i++)
            {
                float fades = Mathf.Exp(-dies * i);
                if (fades < 1e-4f) break;
                made[i] += loud * fades * Mathf.Sin(w * i) * Mathf.Min(1f, i / (0.004f * rate));
            }
        }
    }
}
