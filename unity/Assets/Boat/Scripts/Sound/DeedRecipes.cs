using UnityEngine;

// The sounds of what is done as plain sums (B05, T179), compiled by Unity and the core alike: the recipes DeedSound plays (steps on sand and boards and their creak, wading by depth, into and out of the water, a stroke, the sail filling and flapping, the halyard, the oars' dip and pull, the anchor's splash and line, the raft's logs, the hum and bubbles under water), each step's three takes a little apart (SoundRecipe.Three).
public static class DeedRecipes
{
    public const float HalyardShare = 0.5f, SandShare = 0.7f, CreakShare = 0.35f;
    public const float StepLevel = 0.24f, WaterLevel = 0.5f, StrokeLevel = 0.3f, UnderLevel = 0.2f, BubbleLevel = 0.4f, SailLevel = 0.45f, OarLevel = 0.28f, AnchorLevel = 0.55f, DragLevel = 0.8f, LogLevel = 0.6f;
    public const float WadeShallow = 0.32f, WadeDeep = 0.6f, WadeKnee = 0.3f, WadeWaist = 0.7f, WadeAgain = 1.5f;
    public const float Stride = 0.75f, RunStride = 1f, SwimStroke = 1.1f;
    public const float HumShare = 0.03f;

    static readonly (float seconds, float body, uint seed)[] wades = { (0.45f, 0.11f, 321u), (0.6f, 0.075f, 324u), (0.8f, 0.05f, 327u) };

    public static readonly SoundRecipe[] Sand = SoundRecipe.Three("Step: sand", 301u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.35f;
        if (m.Unit() < 0.02f) m.b = m.White();
        m.b *= 0.9f;
        float shape = (1f - Noise.Decay(m.t, 0.004f)) * Noise.Decay(m.t - 0.01f, 0.05f) + 0.5f * Noise.Decay(m.t - 0.08f, 0.04f) * (m.t > 0.08f ? 1f : 0f);
        return (m.a * 0.6f + m.b) * shape;
    });

    public static readonly SoundRecipe[] Boards = SoundRecipe.Three("Step: boards", 311u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.12f;
        float soft = 1f - Noise.Decay(m.t, 0.004f);
        float thump = Mathf.Sin(m.t * Mathf.PI * 2f * (95f + 12f * m.e)) * Noise.Decay(m.t, 0.05f) + 0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * (240f + 15f * m.e)) * Noise.Decay(m.t, 0.025f);
        return soft * thump + m.a * 0.6f * (1f - Noise.Decay(m.t, 0.002f)) * Noise.Decay(m.t, 0.02f);
    });

    public static readonly SoundRecipe[] Creak = SoundRecipe.Three("Step: creak", 315u, (ref Maker m) =>
    {
        m.c += (32f + 8f * m.e + 10f * Mathf.Sin(m.t * 9f)) / Noise.Rate;
        if (m.c >= 1f) { m.c -= 1f; m.d = 0.6f + 0.4f * m.Unit(); }
        m.d *= 1f - 1f / (0.012f * Noise.Rate);
        float along = Mathf.Clamp01(m.t / 0.35f), swell = Mathf.Pow(Mathf.Sin(along * Mathf.PI), 1.5f);
        return m.d * Mathf.Sin(m.t * Mathf.PI * 2f * (520f + 60f * m.e)) * swell;
    }, 0.35f);

    public static readonly SoundRecipe Into = new("Into the water", 1.2f, 331u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.4f;
        m.b += (m.a - m.b) * 0.03f;
        float burst = (1f - Noise.Decay(m.t, 0.008f)) * Noise.Decay(m.t, 0.18f);
        if (m.Unit() < 0.003f * Noise.Decay(m.t - 0.1f, 0.4f)) { m.c = 0.6f; m.d = 400f + 900f * m.Unit(); m.e = 0f; }
        m.e += m.d / Noise.Rate;
        m.c *= 0.9975f;
        return m.a * burst + m.b * 4f * Noise.Decay(m.t, 0.3f) + m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
    });

    public static readonly SoundRecipe OutOf = new("Out of the water", 1.4f, 341u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.3f;
        if (m.Unit() < 0.0012f) { m.c = 0.5f + 0.5f * m.Unit(); m.d = 1200f + 1800f * m.Unit(); m.e = 0f; }
        m.e += m.d / Noise.Rate;
        m.c *= 0.997f;
        return m.a * 0.5f * Noise.Decay(m.t, 0.25f) + m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
    });

    public static readonly SoundRecipe Stroke = new("Stroke", 0.7f, 351u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.15f;
        m.b += (m.a - m.b) * 0.05f;
        float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.7f) * Mathf.PI);
        return (m.a - m.b) * swell * swell;
    });

    public static readonly SoundRecipe Fill = new("Sail: fill", 0.6f, 361u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.04f;
        m.b += (m.White() - m.b) * 0.2f;
        return m.a * 3f * (1f - Noise.Decay(m.t, 0.03f)) * Noise.Decay(m.t, 0.12f) + m.b * 0.15f * (1f - Noise.Decay(m.t, 0.02f)) * Noise.Decay(m.t, 0.25f);
    });

    public static readonly SoundRecipe Dip = new("Oar: dip", 0.4f, 371u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.25f;
        m.b += (m.a - m.b) * 0.08f;
        if (m.Unit() < 0.0015f * Noise.Decay(m.t - 0.05f, 0.15f)) { m.c = 0.25f; m.d = 900f + 900f * m.Unit(); }
        m.e += m.d / Noise.Rate;
        m.c *= 0.996f;
        float body = (m.a * 0.5f + m.b * 2f) * (1f - Noise.Decay(m.t, 0.012f)) * Noise.Decay(m.t, 0.09f);
        return body + 0.5f * m.c * Mathf.Sin(m.e * Mathf.PI * 2f);
    });

    public static readonly SoundRecipe Pull = new("Oar: pull", 0.9f, 381u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.12f;
        m.b += (m.a - m.b) * 0.02f;
        float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.9f) * Mathf.PI);
        return (m.a - m.b) * swell * swell * (0.8f + 0.2f * Mathf.Sin(m.t * Mathf.PI * 2f * 3f));
    });

    public static readonly SoundRecipe Plunge = new("Anchor: splash", 1.2f, 391u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.3f;
        m.b += (m.a - m.b) * 0.02f;
        float knock = Mathf.Sin(m.t * Mathf.PI * 2f * (160f + 300f * Noise.Decay(m.t, 0.05f))) * Noise.Decay(m.t, 0.08f);
        return knock + m.a * (1f - Noise.Decay(m.t, 0.005f)) * Noise.Decay(m.t, 0.2f) + m.b * 3f * Noise.Decay(m.t, 0.4f);
    });

    public static readonly SoundRecipe Thud = new("Log: thud", 0.4f, 401u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.1f;
        return Noise.Knock(m.t, 75f, 0.06f) + m.a * 1.5f * Noise.Decay(m.t, 0.03f);
    });

    public static readonly SoundRecipe Knock = new("Log: knock", 0.5f, 411u, (ref Maker m) =>
        Noise.Knock(m.t, 230f, 0.07f) + 0.7f * Noise.Knock(m.t, 355f, 0.05f) + 0.4f * Noise.Knock(m.t, 610f, 0.02f) + 0.2f * m.White() * Noise.Decay(m.t, 0.003f));

    public static readonly SoundRecipe Splash = new("Log: splash", 0.8f, 421u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.45f;
        m.b += (m.a - m.b) * 0.04f;
        return m.a * (1f - Noise.Decay(m.t, 0.006f)) * Noise.Decay(m.t, 0.12f) + m.b * 3f * Noise.Decay(m.t, 0.25f);
    });

    public static readonly SoundRecipe Under = new("Under", 6f, 431u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.01f;
        m.b += (m.a - m.b) * 0.01f;
        float hum = Mathf.Sin(m.t * Mathf.PI * 2f * 70f) + 0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * 140f + 0.6f);
        return m.b * (0.8f + 0.2f * Mathf.Sin(m.t * 1.3f)) + HumShare * hum * (0.85f + 0.15f * Mathf.Sin(m.t * Mathf.PI * 2f / 3f));
    });

    public static readonly SoundRecipe[] Bubbles = SoundRecipe.Three("Bubbles", 471u, (ref Maker m) =>
    {
        if (m.t >= m.c)
        {
            m.d = m.t;
            m.b = (240f + 380f * m.Unit()) * (1f + 0.08f * m.e);
            m.c = m.t + 0.025f + 0.1f * m.Unit() * m.Unit();
        }
        float age = m.t - m.d;
        m.a += m.b * (1f + 2.2f * age) / Noise.Rate;
        if (m.a >= 1f) m.a -= 1f;
        float trail = Mathf.Clamp01(1.15f - m.t / 0.8f);
        return Mathf.Sin(m.a * Mathf.PI * 2f) * (1f - Noise.Decay(age, 0.002f)) * Noise.Decay(age, 0.03f) * trail;
    }, 0.9f);

    public static readonly SoundRecipe Flap = new("Sail: flap", 3f, 441u, (ref Maker m) =>
    {
        m.c += (5.5f + 1.5f * Mathf.Sin(m.t * 2.1f)) / Noise.Rate;
        if (m.c >= 1f) { m.c -= 1f; m.d = 0.6f + 0.4f * m.Unit(); }
        m.d *= 0.9993f;
        m.a += (m.White() - m.a) * 0.25f;
        float snap = m.d * m.d * m.d;
        return m.a * (0.15f + snap);
    });

    public static readonly SoundRecipe Flap2 = new("Sail: flap", 12f, 443u, (ref Maker m) =>
    {
        var s = m.Bank(5);
        float gust = 0.5f + 0.5f * Mathf.Clamp(Noise.Wander(ref s[0], m.White(), Noise.Slow(1.5f)), -1f, 1f);
        if (m.t >= s[1])
        {
            s[2] = m.t;
            s[3] = 0.4f + 0.6f * m.Unit();
            s[1] = m.t + (0.04f + 0.3f * m.Unit() * m.Unit()) * (1.4f - gust);
        }
        float age = m.t - s[2];
        m.a += (m.White() - m.a) * 0.25f;
        m.b += (m.White() - m.b) * 0.015f;
        Noise.Low(ref s[4], m.b, 0.02f);
        float crack = m.White() * Noise.Decay(age, 0.004f) * s[3] * s[3];
        float thump = (m.b - s[4]) * 14f * Noise.Decay(age, 0.035f) * s[3];
        return crack + thump + m.a * 0.15f * (0.5f + gust);
    }, 0.1f);

    public static SoundRecipe FlapPlayed => NewSounds.On ? Flap2 : Flap;

    public static readonly SoundRecipe Halyard = new("Sail: halyard", 2f, 451u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.35f;
        m.b += (m.a - m.b) * 0.08f;
        m.c += (m.White() - m.c) * 0.03f;
        float hand = Mathf.Repeat(m.t, 1f);
        float slide = hand < 0.6f ? Mathf.Pow(Mathf.Sin(hand / 0.6f * Mathf.PI), 0.7f) : 0f;
        float grain = 0.7f + 0.3f * Mathf.Sin(m.t * Mathf.PI * 2f * 55f);
        float grab = hand >= 0.65f ? Noise.Knock(hand - 0.65f, 180f, 0.02f) * 0.3f : 0f;
        float cloth = m.c * 2.5f * (0.5f + 0.5f * Mathf.Sin(m.t * Mathf.PI * 2f * 1.3f + 0.7f));
        return (m.a - m.b) * slide * grain + grab + cloth;
    });

    public static readonly SoundRecipe StoneDrags = new("Anchor: stone drags", 4f, 463u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.09f;
        m.b += (m.a - m.b) * 0.015f;
        float catches = Mathf.Repeat(m.t * 3.25f + 0.3f * Mathf.Sin(m.t * Mathf.PI), 1f);
        float grinds = (m.a - m.b) * (0.35f + 0.65f * catches);
        float post = Mathf.Repeat(m.t, 2f) / 2f, groans = Mathf.Sin(Mathf.Clamp01(post / 0.6f) * Mathf.PI);
        m.c += (52f + 26f * post) / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f;
            m.d = 1f;
        }
        m.d *= 0.95f;
        return 1.6f * grinds + 3f * m.b + 0.5f * m.d * groans + 0.5f * Noise.Knock(Mathf.Repeat(m.t, 1.3333f), 88f, 0.07f);
    });

    public static readonly SoundRecipe Line = new("Anchor: line", 1.5f, 461u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.4f;
        m.c += 28f / Noise.Rate;
        if (m.c >= 1f) { m.c -= 1f; m.d = 1f; }
        m.d *= 0.993f;
        return (m.White() - m.a) * (0.3f + m.d);
    });

    public const int StepSeed = 1338, OarSeed = 1340;

    static readonly float[] deckHz = { 150f, 245f, 395f, 630f, 1000f, 1650f, 2700f }, deckSeconds = { 0.03f, 0.024f, 0.018f, 0.012f, 0.008f, 0.005f, 0.003f }, deckGain = { 1f, 0.85f, 0.75f, 0.6f, 0.5f, 0.4f, 0.3f };
    static readonly float[] pinHz = { 700f, 1150f, 1800f, 2900f, 4200f }, pinSeconds = { 0.015f, 0.01f, 0.007f, 0.005f, 0.003f }, pinGain = { 1f, 0.8f, 0.6f, 0.4f, 0.25f };

    public static readonly SoundRecipe[] Boards2 = SoundRecipe.Three("Step: boards", 611u, (ref Maker m) =>
    {
        if (m.bank == null)
        {
            m.Bank(7 * Noise.Mode);
            Noise.Tune(ref m, 0, deckHz, deckSeconds, deckGain, 0.07f);
            m.c = 0.045f + 0.03f * m.Unit();
            m.d = 0.6f + 0.3f * m.Unit();
        }
        float u = m.t - 1f / Noise.Rate, toe = u - m.c;
        float slap = toe - 0.6f * m.c, grit = u < m.c + 0.1f && m.Unit() < 0.004f ? m.White() * 0.4f : 0f;
        float x = Noise.Hit(u, 0.0005f) + m.d * Noise.Hit(toe, 0.0004f) + 0.3f * Noise.Hit(slap, 0.0006f) + grit + m.White() * (0.6f * Noise.Decay(u, 0.002f) + 0.4f * m.d * Noise.Decay(toe, 0.0015f));
        m.a += (m.White() - m.a) * 0.25f;
        m.b += (m.a - m.b) * 0.04f;
        return Noise.Ring(m.bank, 0, 7, x) + (m.a - m.b) * (0.1f * Noise.Hit(toe, 0.14f) + 0.6f * Noise.Decay(u, 0.006f) + 0.4f * Noise.Decay(toe, 0.005f));
    });

    public static readonly SoundRecipe[] Sand2 = SoundRecipe.Three("Step: sand", 621u, (ref Maker m) =>
    {
        if (m.bank == null)
        {
            m.Bank(6);
            m.c = 0.1f + 0.07f * m.Unit();
            m.bank[2] = 1900f + 1400f * m.Unit();
            m.bank[3] = Noise.Pass(450f + 550f * m.Unit());
            m.bank[4] = 0.45f + 0.6f * m.Unit();
            m.bank[5] = 0.02f + 0.06f * m.Unit();
        }
        var s = m.bank;
        float u = m.t - 1f / Noise.Rate, toe = u - m.c;
        float heel = (1f - Noise.Decay(u, 0.01f)) * Noise.Decay(u, 0.05f), push = s[4] * (1f - Noise.Decay(toe, 0.012f)) * Noise.Decay(toe, s[5] + 0.03f), crunch = heel + push;
        m.d = m.Unit() < s[2] * crunch / Noise.Rate ? m.White() * crunch : m.d * 0.3f;
        float k = s[3];
        m.a += (m.d - m.a) * k;
        m.b += (m.a - m.b) * k;
        Noise.Low(ref s[0], m.b, Noise.Pass(120f));
        Noise.Low(ref s[1], m.White(), Noise.Pass(200f));
        return m.b - s[0] + 0.6f * s[1] * crunch;
    }, 0.4f);

    static readonly (float seconds, float deep, uint seed)[] wades2 = { (0.5f, 0f, 631u), (0.6f, 0.5f, 634u), (0.75f, 1f, 637u) };

    public static SoundRecipe[] Wade2(int depth)
    {
        var (seconds, deep, seed) = wades2[depth];
        return SoundRecipe.Three("Wade", seed, (ref Maker m) =>
        {
            const int f = Noise.BubbleBank;
            if (m.bank == null)
            {
                m.Bank(f + 4);
                m.c = 0.14f + 0.06f * m.Unit() + 0.05f * deep;
            }
            var s = m.bank;
            float u = m.t - 1f / Noise.Rate, lift = u - m.c;
            float splash = (1f - Noise.Decay(u, 0.005f)) * Noise.Decay(u, 0.035f + 0.025f * deep) + 0.6f * (1f - Noise.Decay(lift, 0.008f)) * Noise.Decay(lift, 0.045f + 0.025f * deep);
            float swirl = (1f - Noise.Decay(u, 0.03f)) * Noise.Decay(u, 0.1f);
            float w = m.White();
            Noise.Low(ref s[f], w, Noise.Pass(500f));
            Noise.Low(ref s[f + 1], w - s[f], Noise.Pass(2000f));
            Noise.Low(ref s[f + 2], m.White(), Noise.Pass(400f));
            float bubbles = Noise.Bubbles(ref m, s, 0, 200f * splash, 500f, 2500f, 0.3f);
            return s[f + 1] * splash + 0.5f * bubbles + 0.5f * deep * s[f + 2] * swirl;
        }, seconds);
    }

    public static readonly SoundRecipe[] Oar2 = SoundRecipe.Takes("Oar: stroke", 641u, 5, (ref Maker m) =>
    {
        const int b = 5 * Noise.Mode, f = b + Noise.BubbleBank;
        if (m.bank == null)
        {
            m.Bank(f + 6);
            Noise.Tune(ref m, 0, pinHz, pinSeconds, pinGain, 0.08f);
            m.c = 0.6f + 0.2f * m.Unit();
            m.d = 0.7f + 0.3f * m.Unit();
        }
        var s = m.bank;
        float u = m.t - 1f / Noise.Rate, off = u - m.c;
        float w = m.White();
        Noise.Low(ref s[f], w, Noise.Pass(700f));
        Noise.Low(ref s[f + 1], w - s[f], Noise.Pass(5000f));
        Noise.Low(ref s[f + 2], m.White(), Noise.Pass(900f));
        Noise.Low(ref s[f + 3], s[f + 2], Noise.Pass(100f));
        float catching = (1f - Noise.Decay(u, 0.003f)) * Noise.Decay(u, 0.03f);
        float along = Mathf.Clamp01((u - 0.03f) / Mathf.Max(m.c - 0.03f, 0.1f)), pull = u > 0.03f && u < m.c ? Mathf.Pow(Mathf.Sin(along * Mathf.PI), 2f) : 0f;
        float running = (1f - Noise.Decay(off, 0.02f)) * Noise.Decay(off, 0.25f), drips = Noise.Decay(off - 0.1f, 0.5f);
        float knock = Noise.Ring(s, 0, 5, 0.6f * Noise.Hit(u, 0.001f) + 0.4f * m.d * Noise.Hit(off, 0.001f));
        float bubbles = Noise.Bubbles(ref m, s, b, 500f * catching + 300f * running + 10f * drips, 1000f, 3500f, 0.3f);
        return s[f + 1] * (0.6f * catching + 0.4f * running) + 0.6f * m.d * (s[f + 2] - s[f + 3]) * pull + 0.5f * bubbles + 0.3f * knock;
    }, 1.5f);

    static readonly float[] logHz = { 230f, 355f, 610f, 980f, 1550f }, logSeconds = { 0.07f, 0.05f, 0.025f, 0.012f, 0.006f }, logGain = { 1f, 0.8f, 0.6f, 0.4f, 0.25f };

    public static readonly SoundRecipe Knock2 = new("Log: knock", 0.5f, 411u, (ref Maker m) =>
    {
        if (m.bank == null)
        {
            m.Bank(5 * Noise.Mode);
            Noise.Tune(ref m, 0, logHz, logSeconds, logGain, 0.03f);
        }
        float u = m.t - 1f / Noise.Rate;
        return Noise.Ring(m.bank, 0, 5, Noise.Hit(u, 0.0005f) + 0.3f * m.White() * Noise.Decay(u, 0.002f));
    });

    public static SoundRecipe[] SandPlayed => NewSounds.On ? Sand2 : Sand;

    public static SoundRecipe[] BoardsPlayed => NewSounds.On ? Boards2 : Boards;

    public static SoundRecipe[] WadePlayed(int depth) => NewSounds.On ? Wade2(depth) : Wade(depth);

    public static SoundRecipe KnockPlayed => NewSounds.On ? Knock2 : Knock;

    public static int StepTake(int step) => NewSounds.On ? Mathf.Min((int)(Seeded.Unit(StepSeed, step, 0) * 3f), 2) : step % 3;

    public static float StepPitch(int step) => NewSounds.On ? 0.93f + 0.14f * Seeded.Unit(StepSeed, step, 1) : 0.95f + 0.05f * ((step + 1) % 2);

    public static int OarTake(int stroke, int side) => Mathf.Min((int)(Seeded.Unit(OarSeed, stroke, side) * Oar2.Length), Oar2.Length - 1);

    public static float OarPitch(int stroke, int side) => 0.93f + 0.14f * Seeded.Unit(OarSeed, stroke, side + 2);

    public static float OarLoud(int stroke, int side) => 1.3f + 0.3f * Seeded.Unit(OarSeed, stroke, side + 4);

    public static bool Creaks(int step) => step % 4 == 2;

    public static SoundRecipe[] Wade(int depth)
    {
        var (seconds, body, seed) = wades[depth];
        return SoundRecipe.Three("Wade", seed, (ref Maker m) =>
        {
            float along = Mathf.Clamp01(m.t / seconds);
            m.a += (m.White() - m.a) * body;
            m.d += (m.a - m.d) * body;
            m.b += (m.d - m.b) * 0.012f;
            m.c += (m.White() - m.c) * body * 0.5f;
            float swish = Mathf.Pow(Mathf.Sin(Mathf.Pow(along, 0.7f) * Mathf.PI), 1.5f);
            float settle = along < 0.45f ? 0f : Mathf.Sin((along - 0.45f) / 0.55f * Mathf.PI);
            float wobble = 0.6f + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f * (6f + m.e));
            return (m.d - m.b) * swish + m.c * 1.2f * settle * settle * wobble;
        }, seconds);
    }
}
