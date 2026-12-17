using UnityEngine;

// The sounds of what is done as plain sums (B05, T179), compiled by Unity and the core alike: the recipes DeedSound plays (steps on sand and boards and their creak, wading by depth, into and out of the water, a stroke, the sail filling and flapping, the halyard, the oars' dip and pull, the anchor's splash and line, the raft's logs, the hum and bubbles under water), each step's three takes a little apart (SoundRecipe.Three).
public static class DeedRecipes
{
    public const float HalyardShare = 0.5f, SandShare = 0.7f, CreakShare = 0.35f;
    public const float StepLevel = 0.24f, WaterLevel = 0.5f, StrokeLevel = 0.3f, UnderLevel = 0.2f, BubbleLevel = 0.4f, SailLevel = 0.45f, OarLevel = 0.28f, AnchorLevel = 0.55f, LogLevel = 0.6f;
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

    public static readonly SoundRecipe Line = new("Anchor: line", 1.5f, 461u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.4f;
        m.c += 28f / Noise.Rate;
        if (m.c >= 1f) { m.c -= 1f; m.d = 1f; }
        m.d *= 0.993f;
        return (m.White() - m.a) * (0.3f + m.d);
    });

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
