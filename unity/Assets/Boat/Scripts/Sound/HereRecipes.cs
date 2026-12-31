using System.Collections.Generic;
using UnityEngine;

// The voices of the things that were new and silent (what one hears), as plain sums: four takes of each, so none comes twice alike (AskedRecipes.TakeOf). A heavy tread as the ground hands it on, before its sound; the rain in a footprint shivering; ferns drawn aside; seals; a canoe knocked by its own paddle; a cask in the water; a mast groaning in its step; roofs lifting, tearing, going down, heard over a distance; an eave dripping and a timber settling on the morning after; a plank under a foot, the shallows round one; a child asleep; a ship's cable; a mallet on a post; coins let into a palm, a skin under them and not a table; a frog. And one loop, the murmur of a bird mountain. How loud and how far each is: HeardHere, BirdsMurmur. Nobody has judged them by ear.
public static class HereRecipes
{
    const float Turn = Mathf.PI * 2f;

    static float S(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, x));

    static float Swell(float t, float from, float seconds) => t <= from || t >= from + seconds ? 0f : Mathf.Sin((t - from) / seconds * Mathf.PI);

    static float Band(ref Maker m, float[] s, int at, float low, float high)
    {
        float k = Noise.Pass(high), n = m.White();
        float top = Noise.Low(ref s[at + 1], Noise.Low(ref s[at], n, k), k);
        return top - Noise.Low(ref s[at + 2], top, Noise.Pass(low));
    }

    static SoundRecipe[] Four(string name, uint seed, Sample make, float seconds) => SoundRecipe.Takes(name, seed, HeardHere.AFew, make, seconds);

    static void Wood(ref Maker m, int from, float hz, float rings, float hard)
    {
        var tuned = new float[Partials.Length];
        var decays = new float[Partials.Length];
        var gains = new float[Partials.Length];
        for (int i = 0; i < tuned.Length; i++)
        {
            tuned[i] = hz * Partials[i];
            decays[i] = rings / Mathf.Pow(Partials[i], 0.8f);
            gains[i] = Mathf.Pow(hard, i) * (0.75f + 0.5f * m.Unit());
        }
        Noise.Tune(ref m, from, tuned, decays, gains, 0.05f);
    }

    static readonly float[] Partials = { 1f, 1.83f, 2.71f, 4.2f, 6.1f };
    const int Body = 5 * Noise.Mode;

    static readonly SoundRecipe[] Tread = Four(HeardHere.Tread, 7301u, (ref Maker m) =>
    {
        var s = m.Bank(6);
        if (s[5] == 0f) s[5] = 1f + 0.1f * m.White();
        float t = m.t, comes = S(0f, 0.09f, t), dies = Noise.Decay(t - 0.09f, 0.34f), sinks = 41f * t + 0.8f * (1f - Mathf.Exp(-t / 0.12f));
        float n = Noise.Low(ref s[1], Noise.Low(ref s[0], m.White(), Noise.Pass(70f)), Noise.Pass(70f));
        return comes * dies * (Mathf.Sin(Turn * sinks * s[5]) + 0.4f * Mathf.Sin(Turn * 2.02f * sinks * s[5] + 0.6f) + 0.14f * Mathf.Sin(Turn * 3.1f * sinks * s[5]) + 5f * n);
    }, 1.9f);

    static readonly SoundRecipe[] Pool = Four(HeardHere.Pool, 7311u, (ref Maker m) =>
    {
        var s = m.Bank(Noise.BubbleBank + 6);
        const int f = Noise.BubbleBank;
        float t = m.t, shivers = S(0f, 0.05f, t) * Noise.Decay(t - 0.05f, 0.26f), rings = 0.5f + 0.5f * Mathf.Sin(Turn * (23f - 9f * t) * t);
        float drops = Noise.Bubbles(ref m, s, 0, 150f * shivers, 900f, 2900f, 0.0004f, 8f, 22f);
        return shivers * 0.55f * rings * Band(ref m, s, f, 700f, 2300f) + 0.22f * drops;
    }, 1.2f);

    static readonly SoundRecipe[] Ferns = Four(HeardHere.Ferns, 7321u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        if (s[7] == 0f)
        {
            s[7] = 0.5f + 0.25f * m.Unit();
            s[6] = 0.6f + 0.5f * m.Unit();
        }
        float t = m.t, passes = Swell(t, 0.02f, s[7]) + s[6] * Swell(t, 0.3f + s[7], 0.42f);
        s[4] *= 0.994f;
        if (m.Unit() < 210f * passes / Noise.Rate) s[4] += 0.25f + 0.75f * m.Unit() * m.Unit();
        float dry = Band(ref m, s, 0, 1300f, 4700f), stem = 0.3f * Noise.Knock(t - 0.11f - 0.2f * s[7], 310f, 0.014f);
        return dry * (0.28f * passes * passes + 0.8f * s[4] * passes) + stem;
    }, 1.6f);

    static readonly SoundRecipe[] SealBreath = Four(HeardHere.SealBreath, 7331u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        if (s[7] == 0f) s[7] = 0.85f + 0.3f * m.Unit();
        float t = m.t * s[7], puff = S(0f, 0.03f, t) * Noise.Decay(t - 0.09f, 0.13f), draws = Swell(t, 0.5f, 0.55f), wet = 1f + 0.5f * Mathf.Sin(Turn * 31f * t) * puff;
        return puff * wet * Band(ref m, s, 0, 260f, 1500f) + 0.32f * draws * Band(ref m, s, 3, 520f, 1150f);
    }, 1.5f);

    static readonly SoundRecipe[] SealMoan = Four(HeardHere.SealMoan, 7341u, (ref Maker m) =>
    {
        var s = m.Bank(5 * Noise.Mode + 6);
        const int b = 3 * Noise.Mode;
        if (s[b] == 0f)
        {
            s[b] = 1f;
            s[b + 1] = 1.5f + 0.8f * m.Unit();
            s[b + 2] = 150f + 34f * m.White();
            Noise.Tune(s, 0, 330f * (1f + 0.06f * m.White()), 0.0065f, 1f);
            Noise.Tune(s, 1, 720f * (1f + 0.06f * m.White()), 0.0045f, 0.55f);
            Noise.Tune(s, 2, 1500f, 0.002f, 0.14f);
        }
        float u = (m.t - 0.05f) / s[b + 1];
        if (u < 0f || u > 1f) return Noise.Ring(s, 0, 3, 0f);
        float bend = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.6f)), hz = s[b + 2] * (0.72f + 0.42f * bend) * (1f + 0.022f * Mathf.Sin(Turn * 5.1f * m.t));
        float fold = Noise.Voiced(ref m, s, b + 3, hz, 0.02f, 0.12f), loud = S(0f, 0.16f, u) * (1f - S(0.55f, 1f, u));
        return Noise.Ring(s, 0, 3, loud * (fold + 0.05f * m.White()));
    }, 2.7f);

    static readonly SoundRecipe[] SeaLionBark = Four(HeardHere.SeaLionBark, 17821u, (ref Maker m) =>
    {
        var s = m.Bank(5 * Noise.Mode + 6);
        const int b = 4 * Noise.Mode;
        if (s[b] == 0f)
        {
            s[b] = 1f;
            s[b + 1] = 0.27f + 0.07f * m.Unit();
            s[b + 2] = 235f + 22f * m.White();
            Noise.Tune(s, 0, 520f * (1f + 0.05f * m.White()), 0.0042f, 1f);
            Noise.Tune(s, 1, 1020f * (1f + 0.05f * m.White()), 0.0032f, 0.8f);
            Noise.Tune(s, 2, 1750f, 0.0021f, 0.4f);
            Noise.Tune(s, 3, 2700f, 0.0014f, 0.16f);
        }
        float u = (m.t - 0.02f) / s[b + 1];
        if (u < 0f || u > 1f) return Noise.Ring(s, 0, 4, 0f);
        float hz = s[b + 2] * (0.8f + 0.5f * Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.55f))), rough = 1f + 0.55f * Mathf.Sin(Turn * hz * 0.5f * m.t) + 0.25f * Mathf.Sin(Turn * 47f * m.t);
        float fold = Noise.Voiced(ref m, s, b + 3, hz, 0.05f, 0.1f), loud = S(0f, 0.09f, u) * (1f - S(0.5f, 1f, u));
        return Noise.Ring(s, 0, 4, loud * rough * (fold + 0.22f * m.White()));
    }, 0.7f);

    static readonly SoundRecipe[] Canoe = Four(HeardHere.Canoe, 7351u, (ref Maker m) =>
    {
        var s = m.Bank(Body + 8);
        if (s[Body] == 0f)
        {
            s[Body] = 1f;
            Wood(ref m, 0, 186f, 0.085f, 0.62f);
            s[Body + 1] = 0.13f + 0.16f * m.Unit();
            s[Body + 2] = 0.25f + 0.45f * m.Unit();
            s[Body + 3] = m.Unit() < 0.5f ? 0f : 0.3f;
        }
        float t = m.t - 0.01f, x = Noise.Hit(t, 0.0022f) + s[Body + 2] * Noise.Hit(t - s[Body + 1], 0.0018f) + s[Body + 3] * Noise.Hit(t - 2.2f * s[Body + 1], 0.0016f);
        float laps = Swell(t, 0.12f, 0.7f) * Band(ref m, s, Body + 4, 330f, 900f);
        return Noise.Ring(s, 0, 5, x) + 1.1f * laps;
    }, 1.1f);

    static readonly SoundRecipe[] CaskBumps = Four(HeardHere.CaskBumps, 7361u, (ref Maker m) =>
    {
        var s = m.Bank(Body + 8);
        if (s[Body] == 0f)
        {
            s[Body] = 1f;
            Wood(ref m, 0, 112f, 0.12f, 0.5f);
            s[Body + 1] = 0.22f + 0.22f * m.Unit();
            s[Body + 2] = 0.2f + 0.3f * m.Unit();
        }
        float t = m.t - 0.01f, x = Noise.Hit(t, 0.005f) + s[Body + 2] * Noise.Hit(t - s[Body + 1], 0.004f), slops = Noise.Knock(t - 0.03f, 71f, 0.16f);
        float rubs = Swell(t, 0.06f, 0.35f) * Band(ref m, s, Body + 4, 200f, 620f);
        return Noise.Ring(s, 0, 5, x) + 0.24f * slops + 0.8f * rubs;
    }, 1.2f);

    static readonly SoundRecipe[] CaskRolls = Four(HeardHere.CaskRolls, 7371u, (ref Maker m) =>
    {
        var s = m.Bank(Noise.BubbleBank + 8);
        const int f = Noise.BubbleBank;
        if (s[f + 7] == 0f) s[f + 7] = 0.8f + 0.4f * m.Unit();
        float t = m.t * s[f + 7], over = Swell(t, 0.05f, 0.9f), falls = Swell(t, 0.7f, 0.9f);
        return 0.8f * over * over * Band(ref m, s, f, 280f, 900f) + 0.3f * falls * Band(ref m, s, f + 3, 700f, 2300f) + 0.35f * Noise.Bubbles(ref m, s, 0, 26f * falls, 380f, 1100f, 0.0005f);
    }, 2.1f);

    static readonly SoundRecipe[] Mast = Four(HeardHere.Mast, 7381u, (ref Maker m) =>
    {
        const int b = 4 * Noise.Mode;
        var s = m.Bank(b + 8);
        if (s[b] == 0f)
        {
            s[b] = 1f;
            Noise.Tune(s, 0, 92f * (1f + 0.07f * m.White()), 0.055f, 1f);
            Noise.Tune(s, 1, 171f * (1f + 0.07f * m.White()), 0.035f, 0.8f);
            Noise.Tune(s, 2, 336f * (1f + 0.07f * m.White()), 0.016f, 0.45f);
            Noise.Tune(s, 3, 690f * (1f + 0.07f * m.White()), 0.006f, 0.16f);
            s[b + 1] = 1.5f + 0.7f * m.Unit();
            s[b + 2] = 0.55f + 0.35f * m.Unit();
        }
        float t = m.t, leans = Swell(t, 0.05f, s[b + 1]) + s[b + 2] * Swell(t, s[b + 1] + 0.45f, 1.1f), x = 0f;
        m.c += (23f + 21f * leans) * (1f + 0.12f * m.White()) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.35f * m.White() * 0.5f;
            x = leans * (0.7f + 0.5f * m.Unit());
        }
        return Noise.Ring(s, 0, 4, x) + 0.5f * Noise.Knock(t - s[b + 1] - 0.3f, 58f, 0.12f);
    }, 4.2f);

    static readonly SoundRecipe[] RockSurf = Four(HeardHere.RockSurf, 7701u, (ref Maker m) =>
    {
        var s = m.Bank(12);
        if (s[10] == 0f) (s[10], s[11]) = (0.75f + 0.3f * m.Unit(), 0.8f + 0.4f * m.Unit());
        float t = m.t, comes = S(0f, s[10], t), strikes = comes * Noise.Decay(t - s[10], 0.5f), falls = S(s[10] * 0.7f, s[10] + 0.5f, t) * Noise.Decay(t - s[10] - 0.5f, 0.9f * s[11]);
        float body = Band(ref m, s, 0, 55f, 170f), wash = Band(ref m, s, 3, 240f, 900f), spray = Band(ref m, s, 6, 1200f, 4200f), ends = 1f - S(3.5f, 4.3f, t);
        return ends * (2.6f * strikes * body + 1.1f * (0.7f * strikes + 0.6f * falls) * wash + 0.5f * falls * spray + 0.5f * strikes * Noise.Knock(Mathf.Max(0f, t - s[10] * 0.8f), 46f, 0.3f));
    }, 4.4f);

    static readonly SoundRecipe[] RockBird = Four(HeardHere.RockBird, 7711u, (ref Maker m) =>
    {
        var s = m.Bank(4);
        if (s[0] == 0f) (s[0], s[1], s[2]) = (820f + 260f * m.Unit(), 2.6f + 1.4f * m.Unit(), 0.36f + 0.1f * m.Unit());
        float cry = 0f, each = s[2];
        for (int k = 0; k < (int)s[1]; k++)
        {
            float t = m.t - 0.02f - (each + 0.09f) * k, long_ = each * (k == 0 ? 1.15f : 0.85f);
            if (t < 0f || t > long_) continue;
            float u = t / long_, turns = s[0] * (t * 1.12f - 0.3f * t * t / long_ + 0.02f * Mathf.Sin(3.14159f * u));
            float loud = Mathf.Sin(3.14159f * Mathf.Pow(u, 0.6f)) * (1f - 0.12f * k);
            cry += loud * (0.42f * Mathf.Sin(Turn * turns) + 0.34f * Mathf.Sin(Turn * 2f * turns + 0.4f) + 0.2f * Mathf.Sin(Turn * 3f * turns) + 0.1f * Mathf.Sin(Turn * 4f * turns) + 0.05f * m.White());
        }
        return 0.75f * cry;
    }, 2.2f);

    static readonly SoundRecipe[] FisherCalls = Four(HeardHere.FisherCalls, 7721u, (ref Maker m) =>
    {
        const int b = 3 * Noise.Mode;
        var s = m.Bank(b + 4);
        if (s[b] == 0f)
        {
            s[b] = 122f + 34f * m.Unit();
            s[b + 1] = 0.95f + 0.2f * m.Unit();
            Noise.Tune(s, 0, 470f, 0.006f, 1f);
            Noise.Tune(s, 1, 830f, 0.004f, 0.8f);
            Noise.Tune(s, 2, 2500f, 0.002f, 0.25f);
        }
        float t = m.t, one = Swell(t, 0.04f, 0.34f), two = Swell(t, 0.42f, s[b + 1]), loud = one + two;
        m.c += s[b] * (1f + 0.3f * two + 0.14f * one) / Noise.Rate;
        float x = 0f;
        if (m.c >= 1f)
        {
            m.c -= 1f;
            x = loud;
        }
        return 0.8f * Noise.Ring(s, 0, 3, x + 0.02f * loud * m.White());
    }, 1.8f);

    static readonly SoundRecipe[] RoofLifts = Four(HeardHere.RoofLifts, 7391u, (ref Maker m) =>
    {
        var s = m.Bank(10);
        float t = m.t, worries = S(0f, 1.7f, t) * (1f - S(2.5f, 3.4f, t)), flaps = Mathf.Max(0f, Mathf.Sin(Turn * (4.2f * t + 0.95f * t * t))), goes = S(2f, 2.5f, t) * Noise.Decay(t - 2.5f, 0.5f);
        s[8] *= 0.996f;
        if (m.Unit() < (18f + 130f * goes) * worries / Noise.Rate) s[8] = Mathf.Min(1.6f, s[8] + 0.5f + 0.6f * m.Unit());
        float thatch = Band(ref m, s, 0, 420f, 1900f), low = Band(ref m, s, 3, 80f, 300f);
        return thatch * worries * (0.35f + 0.9f * Mathf.Pow(flaps, 3f) + 0.8f * s[8]) + 1.7f * low * (goes + 0.5f * worries * Mathf.Pow(flaps, 4f)) + 1.3f * thatch * goes;
    }, 4f);

    static readonly SoundRecipe[] RoofTears = Four(HeardHere.RoofTears, 7401u, (ref Maker m) =>
    {
        const int b = 4 * Noise.Mode;
        var s = m.Bank(b + 14);
        if (s[b] == 0f)
        {
            s[b] = 1f;
            for (int k = 0; k < 4; k++) Noise.Tune(s, k, new[] { 118f, 247f, 480f, 960f }[k] * (1f + 0.12f * m.White()), new[] { 0.08f, 0.045f, 0.022f, 0.009f }[k], new[] { 1f, 0.9f, 0.6f, 0.3f }[k]);
            for (int k = 0; k < 5; k++) s[b + 1 + k] = 0.15f + 0.36f * k + 0.3f * m.Unit();
        }
        float t = m.t, x = 0f, pulls = S(0f, 0.5f, t) * (1f - S(2.1f, 3f, t));
        for (int k = 0; k < 5; k++) x += (0.5f + 0.13f * k) * (Noise.Hit(t - s[b + 1 + k], 0.0018f) + 0.35f * m.White() * Noise.Decay(t - s[b + 1 + k], 0.011f));
        m.c += (30f + 55f * t) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.4f * m.White();
            x += 0.2f * pulls * m.Unit();
        }
        return Noise.Ring(s, 0, 4, x) + 0.75f * pulls * Band(ref m, s, b + 6, 350f, 1700f) + 1.1f * Swell(t, 1.6f, 1.7f) * Band(ref m, s, b + 9, 90f, 420f);
    }, 3.9f);

    static readonly SoundRecipe[] HouseFalls = Four(HeardHere.HouseFalls, 7411u, (ref Maker m) =>
    {
        const int b = 4 * Noise.Mode;
        var s = m.Bank(b + 14);
        if (s[b] == 0f)
        {
            s[b] = 1f;
            for (int k = 0; k < 4; k++) Noise.Tune(s, k, new[] { 74f, 152f, 311f, 640f }[k] * (1f + 0.12f * m.White()), new[] { 0.13f, 0.07f, 0.035f, 0.013f }[k], new[] { 1f, 0.85f, 0.55f, 0.28f }[k]);
            for (int k = 0; k < 6; k++) s[b + 1 + k] = 0.85f + 0.22f * k * k * 0.42f + 0.2f * m.Unit();
        }
        float t = m.t, x = 0f, leans = Swell(t, 0f, 1.1f), down = t - 1.05f;
        m.c += (17f + 40f * t) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.4f * m.White();
            x += 0.4f * leans;
        }
        for (int k = 0; k < 6; k++) x += (1f - 0.12f * k) * (Noise.Hit(t - s[b + 1 + k], 0.004f) + 0.3f * m.White() * Noise.Decay(t - s[b + 1 + k], 0.014f));
        float rush = down < 0f ? Mathf.Exp(down / 0.2f) : Noise.Decay(down, 0.7f);
        return Noise.Ring(s, 0, 4, x) + 0.8f * rush * Band(ref m, s, b + 8, 180f, 1200f) + 0.8f * Noise.Knock(down, 47f, 0.24f) + 0.5f * Noise.Knock(down - 0.35f, 53f, 0.2f);
    }, 4.4f);

    static readonly SoundRecipe[] Drips = Four(HeardHere.Drips, 7421u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        if (s[7] == 0f)
        {
            s[7] = 620f + 420f * m.Unit();
            s[6] = 0.07f + 0.06f * m.Unit();
            s[5] = 0.2f + 0.4f * m.Unit();
        }
        float t = m.t - 0.004f, u = t - s[6];
        m.a = (m.a + s[7] * (1f + 0.7f * Mathf.Clamp01(t / 0.03f)) / Noise.Rate) % 1f;
        m.b = (m.b + s[7] * 1.4f * (1f + 0.5f * Mathf.Clamp01(u / 0.03f)) / Noise.Rate) % 1f;
        return Mathf.Clamp01(t * 500f) * Noise.Decay(t, 0.022f) * Mathf.Sin(m.a * Turn) + s[5] * Mathf.Clamp01(u * 500f) * Noise.Decay(u, 0.018f) * Mathf.Sin(m.b * Turn) + 0.7f * Band(ref m, s, 0, 500f, 2100f) * Noise.Decay(t, 0.012f);
    }, 0.4f);

    static readonly SoundRecipe[] Settles = Four(HeardHere.Settles, 7431u, (ref Maker m) =>
    {
        var s = m.Bank(Body + 8);
        if (s[Body] == 0f)
        {
            s[Body] = 1f;
            Wood(ref m, 0, 143f, 0.07f, 0.55f);
            s[Body + 1] = 0.5f + 0.3f * m.Unit();
        }
        float t = m.t, slips = Swell(t, 0.02f, s[Body + 1]), x = 0f;
        m.c += (19f + 14f * t) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.3f * m.White();
            x = 0.16f * slips;
        }
        x += Noise.Hit(t - s[Body + 1] - 0.05f, 0.004f) + 0.3f * Noise.Hit(t - s[Body + 1] - 0.21f, 0.003f);
        return Noise.Ring(s, 0, 5, x) + 0.5f * Swell(t, s[Body + 1], 0.6f) * Band(ref m, s, Body + 4, 700f, 2600f);
    }, 1.8f);

    static readonly SoundRecipe[] Plank = Four(HeardHere.Plank, 7441u, (ref Maker m) =>
    {
        var s = m.Bank(Body + 8);
        if (s[Body] == 0f)
        {
            s[Body] = 1f;
            Wood(ref m, 0, 97f, 0.075f, 0.6f);
            s[Body + 1] = 0.05f + 0.035f * m.Unit();
            s[Body + 2] = m.Unit();
        }
        float t = m.t - 0.004f, x = Noise.Hit(t, 0.006f) + 0.6f * Noise.Hit(t - s[Body + 1], 0.0045f), gives = Swell(t, 0.05f, 0.3f);
        m.c += (47f + 26f * t) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.3f * m.White();
            x += 0.17f * s[Body + 2] * gives;
        }
        return Noise.Ring(s, 0, 5, x) + 0.35f * Noise.Decay(t, 0.02f) * Mathf.Clamp01(t * 500f) * Band(ref m, s, Body + 4, 250f, 1100f);
    }, 0.65f);

    static readonly SoundRecipe[] Shallows = Four(HeardHere.Shallows, 7446u, (ref Maker m) =>
    {
        var s = m.Bank(Noise.BubbleBank + 8);
        const int f = Noise.BubbleBank;
        if (s[f + 7] == 0f)
        {
            s[f + 7] = 0.8f + 0.4f * m.Unit();
            s[f + 6] = 0.4f + 0.5f * m.Unit();
        }
        float t = m.t * s[f + 7], goesIn = S(0f, 0.035f, t) * Noise.Decay(t - 0.05f, 0.1f), lifts = Swell(t, 0.26f, 0.34f);
        return 0.9f * goesIn * Band(ref m, s, f, 260f, 1250f) + 0.6f * s[f + 6] * lifts * Band(ref m, s, f + 3, 500f, 1900f) + 0.24f * Noise.Bubbles(ref m, s, 0, 60f * goesIn + 34f * lifts, 480f, 1700f, 0.0005f);
    }, 0.8f);

    static readonly SoundRecipe[] Asleep = Four(HeardHere.Asleep, 7451u, (ref Maker m) =>
    {
        var s = m.Bank(8);
        if (s[7] == 0f)
        {
            s[7] = 1.05f + 0.15f * m.Unit();
            s[6] = 0.12f * m.Unit();
        }
        float t = m.t, draws = Swell(t, 0.05f, s[7]), lets = Mathf.Pow(Swell(t, s[7] + 0.25f, 1.5f), 1.2f) * (1f + s[6] * Mathf.Sin(Turn * 21f * t));
        return 0.55f * draws * draws * Band(ref m, s, 0, 750f, 1900f) + lets * Band(ref m, s, 3, 330f, 1150f);
    }, 3.1f);

    static readonly SoundRecipe[] Cable = Four(HeardHere.Cable, 7461u, (ref Maker m) =>
    {
        const int b = 3 * Noise.Mode;
        var s = m.Bank(b + 8);
        if (s[b] == 0f)
        {
            s[b] = 1f;
            Noise.Tune(s, 0, 214f * (1f + 0.08f * m.White()), 0.018f, 1f);
            Noise.Tune(s, 1, 467f * (1f + 0.08f * m.White()), 0.01f, 0.7f);
            Noise.Tune(s, 2, 1040f * (1f + 0.08f * m.White()), 0.004f, 0.3f);
            s[b + 1] = 1.1f + 0.5f * m.Unit();
        }
        float t = m.t, takes = Swell(t, 0.05f, s[b + 1]), x = 0f;
        m.c += (13f + 34f * takes) * (1f + 0.2f * m.White()) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f + 0.4f * m.White();
            x = takes * (0.6f + 0.6f * m.Unit());
        }
        return Noise.Ring(s, 0, 3, x) + 0.35f * Swell(t, s[b + 1], 0.9f) * Band(ref m, s, b + 3, 400f, 1300f);
    }, 2.8f);

    static readonly SoundRecipe[] Mallet = Four(HeardHere.Mallet, 7471u, (ref Maker m) =>
    {
        var s = m.Bank(Body + 8);
        if (s[Body] == 0f)
        {
            s[Body] = 1f;
            Wood(ref m, 0, 262f, 0.05f, 0.66f);
            s[Body + 1] = 0.045f + 0.02f * m.Unit();
        }
        float t = m.t - 0.003f, x = Noise.Hit(t, 0.0019f) + 0.16f * Noise.Hit(t - s[Body + 1], 0.0014f);
        return Noise.Ring(s, 0, 5, x) + 0.45f * Noise.Knock(t, 88f, 0.05f) + 0.3f * Mathf.Clamp01(t * 900f) * Noise.Decay(t, 0.004f) * Band(ref m, s, Body + 4, 500f, 2400f);
    }, 0.5f);

    static float Chinks(ref Maker m, int coins, float apart)
    {
        var s = m.Bank(coins * 3 + 6);
        int b = coins * 3;
        if (s[b] == 0f)
        {
            s[b] = 1f;
            float at = 0.02f;
            for (int k = 0; k < coins; k++)
            {
                s[k * 3] = at;
                s[k * 3 + 1] = 2300f + 1500f * m.Unit();
                s[k * 3 + 2] = 0.6f + 0.4f * m.Unit();
                at += apart * (0.45f + 1.1f * m.Unit());
            }
        }
        float sum = 0f, skin = 0f;
        for (int k = 0; k < coins; k++)
        {
            float t = m.t - s[k * 3], hz = s[k * 3 + 1], rings = k == 0 ? 0.009f : 0.026f;
            if (t < 0f || t > 0.25f) continue;
            sum += s[k * 3 + 2] * (k == 0 ? 0.3f : 0.5f) * Mathf.Clamp01(t * 2500f) * (Noise.Knock(t, hz, rings) + 0.5f * Noise.Knock(t, hz * 1.59f, rings * 0.6f) + 0.22f * Noise.Knock(t, hz * 2.31f, rings * 0.35f));
            skin += s[k * 3 + 2] * Mathf.Clamp01(t * 700f) * Noise.Decay(t, 0.013f);
        }
        return sum + 0.9f * skin * Band(ref m, s, b + 1, 180f, 800f);
    }

    static readonly SoundRecipe[] Coin = Four(HeardHere.OneCoin, 7481u, (ref Maker m) => Chinks(ref m, 2, 0.1f), 0.5f);

    static readonly SoundRecipe[] Coins = Four(HeardHere.FewCoins, 7491u, (ref Maker m) => Chinks(ref m, 7, 0.062f), 0.9f);

    static readonly SoundRecipe[] Frog = Four(HeardHere.Frog, 7501u, (ref Maker m) =>
    {
        const int b = 2 * Noise.Mode;
        var s = m.Bank(b + 6);
        if (s[b] == 0f)
        {
            s[b] = 1f;
            s[b + 1] = 0.16f + 0.08f * m.Unit();
            s[b + 2] = 96f + 22f * m.White();
            Noise.Tune(s, 0, 860f * (1f + 0.05f * m.White()), 0.0058f, 1f);
            Noise.Tune(s, 1, 1720f * (1f + 0.05f * m.White()), 0.003f, 0.4f);
        }
        float u = (m.t - 0.01f) / s[b + 1], loud = u < 0f || u > 1f ? 0f : S(0f, 0.3f, u) * (1f - S(0.6f, 1f, u));
        float fold = Noise.Voiced(ref m, s, b + 3, s[b + 2] * (0.9f + 0.25f * Mathf.Clamp01(u)), 0.03f, 0.1f);
        return Noise.Ring(s, 0, 2, loud * fold);
    }, 0.4f);

    public static readonly SoundRecipe Rookery = MakeRookery();

    static SoundRecipe MakeRookery()
    {
        const int birds = 46, each = 5;
        Vector2 slow = Noise.Slow(1.9f), breath = Noise.Slow(0.32f);
        return new SoundRecipe("Birds: a mountain of them", 31f, 7511u, (ref Maker m) =>
        {
            var s = m.Bank(birds * each + 8);
            const int f = birds * each;
            float sum = 0f;
            for (int k = 0; k < birds; k++)
            {
                int i = k * each;
                if (s[i + 1] <= 0f)
                {
                    s[i + 1] = 0.09f + 0.24f * m.Unit();
                    s[i + 2] = -(0.05f + 0.9f * m.Unit() * m.Unit()) - (m.t <= 0f ? 0.6f * m.Unit() : 0f);
                    s[i + 3] = 620f + 1150f * m.Unit() * m.Unit();
                    s[i + 4] = 0.25f + 0.75f * m.Unit() * m.Unit();
                }
                s[i + 2] += 1f / Noise.Rate;
                if (s[i + 2] < 0f) continue;
                float u = s[i + 2] / s[i + 1];
                if (u >= 1f)
                {
                    s[i + 1] = 0f;
                    continue;
                }
                s[i] += s[i + 3] * (1.14f - 0.3f * u) / Noise.Rate;
                s[i] -= Mathf.Floor(s[i]);
                float a = s[i] * Turn, open = Mathf.Sin(Mathf.PI * u);
                sum += s[i + 4] * open * open * (Mathf.Sin(a) + 0.6f * Mathf.Sin(2f * a) + 0.35f * Mathf.Sin(3f * a));
            }
            float swell = Mathf.Exp(0.16f * Noise.Wander(ref s[f], m.White(), slow) + 0.1f * Noise.Wander(ref s[f + 1], m.White(), breath));
            Noise.Low(ref s[f + 5], sum, Noise.Pass(2300f));
            return swell * (0.16f * s[f + 5] + 0.75f * Band(ref m, s, f + 2, 650f, 1900f));
        }, 0.11f);
    }

    public static readonly SoundRecipe[][] Takes = { Tread, Pool, Ferns, SealBreath, SealMoan, SeaLionBark, Canoe, CaskBumps, CaskRolls, Mast, RockSurf, RockBird, FisherCalls, RoofLifts, RoofTears, HouseFalls, Drips, Settles, Plank, Shallows, Asleep, Cable, Mallet, Coin, Coins, Frog };

    static readonly Dictionary<string, SoundRecipe[]> byName = Read();

    static Dictionary<string, SoundRecipe[]> Read()
    {
        var all = new Dictionary<string, SoundRecipe[]>();
        foreach (var t in Takes) all[t[0].name] = t;
        return all;
    }

    public static SoundRecipe[] TakesOf(string name) => byName.TryGetValue(name, out var t) ? t : null;

    public static (string group, SoundRecipe recipe)[] All => System.Array.ConvertAll(Takes, t => (HeardHere.Of(t[0].name).group, t[0]));
}
