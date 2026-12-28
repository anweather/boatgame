using System;
using UnityEngine;

// The great storm heard (#1628, #1648), behind -song: the sounds only it has, and how loud each is by the storm's hour at a place, read from its shape (StormShape) and nothing else, so it is heard before it is felt: a low note that only grows until the door shuts, a roar that leads every push, a wind whose shriek comes only near its height, rain flung in lashes, the eye with its drips, a voice and thunder all round, the hill roaring from behind before the wind comes back, rain outlasting the wind. In a hut all of it comes through the walls (Indoors) until the thatch goes at RoofGoes. Plain sums (D2), compiled by Unity and the core alike.
public static class StormHeard
{
    public const string Group = "Storm";
    public const float LowFrom = 95f, RoofGoes = 296f, RoofTakes = 5f, WallsHz = 480f, LeadsBy = 2.4f, RoofedShare = 0.52f, BareHz = 2600f, BareShare = 0.92f;

    public struct Levels
    {
        public float low, roar, hill, wind, pressed, shriek, rain, lash, surf, drips, thatch;
    }

    public static readonly SoundRecipe Low = LowNote(), Roar = Roaring(), Shriek = Shrieking(), Thatch = Rustling();
    public static readonly SoundRecipe[] Drips = SoundRecipe.Takes("Storm: drip", 911u, 5, Drip, 0.3f);
    public static readonly SoundRecipe[] Walls = SoundRecipe.Takes("Storm: wall creaks", 921u, 4, Creaks, 2.4f);
    public static readonly SoundRecipe[] Tears = SoundRecipe.Takes("Storm: thatch tears", 931u, 3, Tear, 5f);
    public static readonly SoundRecipe[] Falls = SoundRecipe.Takes("Storm: timber falls", 941u, 3, Timber, 3.2f);
    public static readonly SoundRecipe[] Palms = SoundRecipe.Takes("Storm: palm falls", 951u, 2, Palm, 3f);
    public static readonly SoundRecipe[] Booms = SoundRecipe.Takes("Storm: sea strikes", 961u, 4, Boom, 3.4f);
    public static readonly SoundRecipe Voice = Calling();

    public static readonly SoundRecipe[] Loops = { Low, Roar, Shriek, Thatch };

    public static SoundRecipe[] All
    {
        get
        {
            var all = new System.Collections.Generic.List<SoundRecipe>(Loops);
            foreach (var takes in new[] { Drips, Walls, Tears, Falls, Palms, Booms }) all.AddRange(takes);
            all.Add(Voice);
            return all.ToArray();
        }
    }

    public static SoundRecipe[] Played => NewSounds.Song ? All : Array.Empty<SoundRecipe>();

    public static Levels At(in StormShape shape, float since)
    {
        float blow = Mathf.Clamp01(shape.Blow(since)), roar = shape.Roar(since), rain = shape.Rain(since), open = shape.Open(since);
        bool back = shape.Back(since);
        float ahead = Mathf.Max(0f, roar - blow), shut = 1f - StormShape.Smooth(shape.EyeFrom - StormShape.Edge, shape.EyeFrom - StormShape.Edge * 0.35f, since);
        float grown = Mathf.Clamp01((since + LowFrom) / (LowFrom + shape.EyeFrom - StormShape.Edge)), nears = Mathf.Clamp01((since + LowFrom) / LowFrom), struck = StormShape.Smooth(shape.EyeTo, shape.EyeTo + StormShape.Edge * 0.6f, since);
        float driven = StormShape.Smooth(0f, StormShape.Edge, since) * (1f - StormShape.Smooth(shape.SecondTo, shape.SecondTo + shape.tail * 0.4f, since)), pressed = Mathf.Lerp(1f, blow * blow * blow, driven);
        return new Levels
        {
            low = back ? 0.5f * Mathf.Pow(blow, 2f) : (0.55f * Mathf.Pow(nears, 1.8f) + 0.25f * grown) * shut,
            roar = (back ? struck : 1f) * (0.85f * Mathf.Pow(blow, 5f) + Mathf.Lerp(0.4f, LeadsBy, driven) * ahead * roar),
            hill = back ? 1.15f * Mathf.Pow(roar, 1.3f) * (1f - struck) : 0f,
            wind = blow,
            pressed = 0.3f + 0.7f * pressed,
            shriek = 0.75f * Mathf.Pow(Mathf.Clamp01((blow - 0.55f) / 0.45f), 1.6f),
            rain = rain,
            lash = Mathf.Clamp01(blow * 1.2f),
            surf = 0.16f + 0.5f * Mathf.Clamp01(Mathf.Max(blow, back ? 0.55f * (1f - StormShape.Smooth(shape.SecondTo, shape.Over, since)) : 0.12f + 0.5f * nears * nears * 0.4f)) - 0.12f * open,
            drips = Mathf.Max(open * (1f - Mathf.Clamp01(blow * 3f)) * StormShape.Smooth(shape.EyeFrom - 12f, shape.EyeFrom + 8f, since), StormShape.Smooth(shape.SecondTo + shape.tail * 0.6f, shape.Over, since)),
            thatch = Mathf.Pow(blow, 1.5f),
        };
    }

    public static float Bare(float since) => StormShape.Smooth(RoofGoes, RoofGoes + RoofTakes, since);

    public static float IndoorsHz(float since) => WallsHz * Mathf.Pow(BareHz / WallsHz, Bare(since));

    public static float IndoorsShare(float since) => Mathf.Lerp(RoofedShare, BareShare, Bare(since));

    static SoundRecipe LowNote()
    {
        Vector2 slow = Noise.Slow(3.5f), mid = Noise.Slow(0.7f);
        return new("Storm: low note", 34f, 901u, (ref Maker m) =>
        {
            var s = m.Bank(16);
            if (s[2] == 0f)
            {
                Noise.Tune(s, 1, 49f, 0.16f, 1f);
                Noise.Tune(s, 2, 74f, 0.09f, 0.55f);
            }
            float swell = Mathf.Exp(0.16f * Noise.Wander(ref s[0], m.White(), slow) + 0.1f * Noise.Wander(ref s[1], m.White(), mid));
            s[2] = 1f;
            float n = m.White(), tone = 0.02f * Noise.Ring(s, 1, 2, n), bent = (float)Math.Tanh(2.4f * tone);
            Noise.Low(ref s[3], bent - tone, 0.09f);
            return (tone + 0.7f * s[3]) * swell;
        }, 0.17f);
    }

    static SoundRecipe Roaring()
    {
        Vector2 lumps = Noise.Slow(0.11f), rolls = Noise.Slow(0.8f), slow = Noise.Slow(3f);
        float under = Noise.Pass(55f), body = Noise.Pass(230f);
        return new("Storm: roar", 37f, 903u, (ref Maker m) =>
        {
            var s = m.Bank(10);
            float roll = Noise.Wander(ref s[1], m.White(), rolls), lump = Mathf.Exp(0.2f * Noise.Wander(ref s[0], m.White(), lumps) + 0.26f * roll + 0.14f * Noise.Wander(ref s[2], m.White(), slow));
            float n = m.White(), top = Noise.Pass(Mathf.Clamp(520f * Mathf.Exp(0.35f * roll), 220f, 1300f));
            float low = Noise.Low(ref s[4], Noise.Low(ref s[3], n, body), body) - Noise.Low(ref s[5], n, under);
            float mid = Noise.Low(ref s[7], Noise.Low(ref s[6], n, top), top) - Noise.Low(ref s[8], n, body);
            return (low * 1.5f + mid * 0.8f) * lump;
        }, 0.19f);
    }

    static SoundRecipe Shrieking()
    {
        Vector2 quick = Noise.Slow(0.35f), slow = Noise.Slow(1.7f), sets = Noise.Slow(4f);
        return new("Storm: shriek", 39f, 905u, (ref Maker m) =>
        {
            var s = m.Bank(12);
            float puff = 0.45f * Noise.Wander(ref s[0], m.White(), quick) + 0.75f * Noise.Wander(ref s[1], m.White(), slow) + 0.4f * Noise.Wander(ref s[2], m.White(), sets), n = m.White(), sum = 0f;
            for (int k = 0; k < 2; k++)
            {
                float at = Mathf.Clamp((k == 0 ? 640f : 1270f) * Mathf.Exp(0.22f * puff), 250f, 3200f), f = 2f * Mathf.Sin(Mathf.PI * at / Noise.Rate);
                int q = 3 + 2 * k;
                float high = n - s[q] - 0.42f * s[q + 1];
                s[q + 1] += f * high;
                s[q] += f * s[q + 1];
                sum += s[q + 1] * (k == 0 ? 1f : 0.5f);
            }
            return sum * Mathf.Exp(0.5f * puff);
        }, 0.14f);
    }

    static SoundRecipe Rustling()
    {
        Vector2 flaps = Noise.Slow(0.07f), puffs = Noise.Slow(0.9f);
        float top = Noise.Pass(2600f), under = Noise.Pass(420f), die = Mathf.Exp(-1f / (0.004f * Noise.Rate));
        return new("Storm: thatch", 31f, 907u, (ref Maker m) =>
        {
            var s = m.Bank(8);
            float puff = Noise.Wander(ref s[1], m.White(), puffs), beat = Mathf.Max(0f, 0.5f + 0.6f * Noise.Wander(ref s[0], m.White(), flaps)) * Mathf.Exp(0.45f * puff);
            if (m.Unit() < 260f * beat / Noise.Rate) s[2] += 0.4f + m.Unit();
            s[2] *= die;
            float n = m.White(), dry = Noise.Low(ref s[4], Noise.Low(ref s[3], n, top), top) - Noise.Low(ref s[5], n, under);
            return dry * (0.3f * beat + 0.28f * s[2]);
        }, 0.1f);
    }

    static float Drip(ref Maker m)
    {
        var s = m.Bank(8);
        if (s[0] == 0f)
        {
            s[0] = 1f;
            s[1] = 0.0022f + 0.002f * m.Unit();
            s[2] = 700f + 900f * m.Unit();
            s[3] = 0.05f + 0.06f * m.Unit();
            s[4] = 0.25f + 0.3f * m.Unit();
        }
        float t = m.t - 0.002f, again = t - s[3];
        Noise.Low(ref m.a, m.White(), Noise.Pass(s[2] * 1.6f));
        Noise.Low(ref m.b, m.a, Noise.Pass(s[2] * 0.35f));
        float pat = Noise.Hit(t, s[1] * 1.5f) + Noise.Decay(t - s[1], 0.011f), small = Noise.Decay(again, 0.007f) * s[4];
        return (m.a - m.b) * (pat + small) + 0.16f * Noise.Knock(t, s[2] * 0.4f, 0.009f);
    }

    static float Creaks(ref Maker m)
    {
        var s = m.Bank(4 + 3 * Noise.Mode + Noise.Mode);
        if (s[0] == 0f)
        {
            s[0] = 0.7f + 1.1f * m.Unit();
            s[1] = 16f + 16f * m.Unit();
            s[2] = 0.3f + 0.5f * m.Unit();
            Noise.Tune(s, 1, 190f * (1f + 0.2f * m.White()), 0.022f, 1f);
            Noise.Tune(s, 2, 430f * (1f + 0.2f * m.White()), 0.012f, 0.7f);
            Noise.Tune(s, 3, 980f * (1f + 0.2f * m.White()), 0.005f, 0.4f);
        }
        float u = Mathf.Clamp01((m.t - 0.05f) / s[0]), x = 0f;
        m.c += s[1] * (1f + 0.9f * u + 0.25f * Mathf.Sin(m.t * 7f)) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f - 0.3f * m.Unit();
            x = Mathf.Sin(u * Mathf.PI) * (0.6f + 0.6f * m.Unit());
        }
        float gone = m.t - 0.05f - s[0];
        Noise.Low(ref m.d, m.White(), 0.03f);
        return 0.6f * Noise.Ring(s, 1, 3, x) + s[2] * (5f * m.d * Noise.Decay(gone, 0.05f) + 0.5f * Noise.Knock(gone, 78f, 0.06f));
    }

    static float Tear(ref Maker m)
    {
        var s = m.Bank(8);
        float t = m.t, u = Mathf.Clamp01(t / 2.6f), rips = t < 2.6f ? 8f + 190f * u * u : 190f * Mathf.Exp(-(t - 2.6f) / 0.25f), away = Mathf.Clamp01((t - 2.4f) / 0.5f) * Mathf.Exp(-Mathf.Max(0f, t - 2.9f) / 0.6f);
        if (m.Unit() < rips / Noise.Rate) s[0] += 0.4f + 1.4f * m.Unit() * m.Unit();
        s[0] *= 0.9925f;
        if (m.Unit() < 2.4f * u / Noise.Rate) s[1] = 1.5f;
        s[1] *= 0.9985f;
        float n = m.White(), top = Noise.Pass(1500f + 1800f * u);
        Noise.Low(ref s[3], Noise.Low(ref s[2], n, top), top);
        Noise.Low(ref s[4], n, 0.05f);
        Noise.Low(ref s[5], s[4], 0.02f);
        return (s[3] - s[4] * 0.6f) * (s[0] + 0.25f * u * Mathf.Exp(-Mathf.Max(0f, t - 2.6f) / 0.4f)) + (s[4] - s[5]) * (2.2f * s[1] + 3f * away);
    }

    static float Timber(ref Maker m)
    {
        var s = m.Bank(6 + 5 * Noise.Mode);
        if (s[0] == 0f)
        {
            s[0] = 0.12f + 0.2f * m.Unit();
            s[1] = s[0] + 0.45f + 0.3f * m.Unit();
            for (int k = 0; k < 4; k++) Noise.Tune(s, 2 + k, new[] { 84f, 167f, 340f, 720f }[k] * (1f + 0.14f * m.White()), new[] { 0.09f, 0.05f, 0.025f, 0.012f }[k], new[] { 1f, 0.8f, 0.6f, 0.4f }[k]);
        }
        float t = m.t, x = 0.5f * m.White() * Noise.Decay(t - s[0], 0.004f) + 0.35f * m.White() * Noise.Decay(t - s[0] - 0.07f, 0.003f), falls = t - s[1];
        x += m.White() * Noise.Decay(falls, 0.016f);
        if (falls > 0.05f && m.Unit() < 16f * Mathf.Exp(-falls / 0.45f) / Noise.Rate) s[2] = 0.2f + 0.5f * m.Unit() * Mathf.Exp(-falls / 0.7f);
        s[2] *= 0.985f;
        x += s[2] * m.White();
        Noise.Low(ref s[3], m.White(), 0.06f);
        return Noise.Ring(s, 2, 4, x) * 0.3f + 0.5f * x + 2.4f * s[3] * Noise.Decay(falls, 0.13f);
    }

    static float Palm(ref Maker m)
    {
        var s = m.Bank(6);
        float t = m.t, lands = 1.55f + 0.15f * m.e, comes = Mathf.Clamp01((t - 0.35f) / (lands - 0.35f)), down = t - lands, x = 0f;
        for (int k = 0; k < 4; k++) x += m.White() * Noise.Decay(t - 0.06f - 0.085f * k * (1f + 0.3f * k), 0.005f) * (0.35f + 0.2f * k);
        float n = m.White();
        Noise.Low(ref s[0], x, 0.3f);
        Noise.Low(ref s[1], n, Noise.Pass(900f + 2200f * comes));
        Noise.Low(ref s[2], s[1], Noise.Pass(500f));
        Noise.Low(ref s[3], n, 0.02f);
        float swish = down < 0f ? 0.7f * comes * comes : 0.9f * Mathf.Exp(-down / 0.22f);
        return s[0] * 1.6f + (s[1] - s[2]) * swish + 5f * s[3] * Noise.Decay(down, 0.1f) + 0.8f * Noise.Knock(down, 52f, 0.09f);
    }

    static float Boom(ref Maker m)
    {
        var s = m.Bank(8);
        float t = m.t - 0.35f, hits = t < 0f ? Mathf.Exp(t / 0.12f) : Mathf.Exp(-t / 0.5f), spreads = t < 0f ? 0f : Mathf.Clamp01(t / 0.25f) * Mathf.Exp(-t / 0.85f), n = m.White();
        Noise.Low(ref s[0], n, 0.022f);
        Noise.Low(ref s[1], s[0], 0.022f);
        float top = Noise.Pass(1000f + 1500f * hits);
        Noise.Low(ref s[2], n, top);
        Noise.Low(ref s[3], s[2], top);
        Noise.Low(ref s[4], n, Noise.Pass(260f));
        return s[1] * 9f * hits + (s[3] - s[4]) * (0.8f * hits + 0.9f * spreads);
    }

    public static float[] SomeoneCallsDry() => SungVoice.Sing(new Singer { home = 175f, size = 1.06f, breath = 2.2f, soft = 0.3f, tremble = 26f, trembleHz = 5.4f, slide = 0.06f, loose = 2.2f, words = 0.6f, age = 1f, seed = 971u }, Calls(), 11f);

    static SoundRecipe Calling() => new("Storm: someone calls", 11f, 971u, (ref Maker m) =>
    {
        m.bank ??= Echoes.In(Echoes.Cliffs, SomeoneCallsDry());
        return m.bank[Mathf.Min(m.bank.Length - 1, Mathf.RoundToInt(m.t * Noise.Rate))];
    });

    static Sung[] Calls()
    {
        Sung One(float at, float lasts, int degree, string on, string vowel, bool first, bool last) => new() { note = new SungNote("", degree, 1, on, vowel, ""), at = at, lasts = lasts, arc = 0.4f, line = 0, eighth = 1, first = first, last = last };
        return new[]
        {
            One(0.6f, 0.34f, 4, "h", "ah", true, false), One(0.94f, 0.95f, 9, "", "o", false, true),
            One(4.6f, 0.3f, 3, "h", "ah", true, false), One(4.9f, 0.7f, 8, "", "o", false, false), One(5.6f, 0.6f, 5, "", "o", false, true),
        };
    }
}
