using UnityEngine;

// The world's sounds as plain sums (B05, T179), compiled by Unity and the core alike: the recipes WorldSound plays (the surf, the waterfall and its stream, a village fire, and the cries of the tern, the booby and the frigatebird).
public static class WorldRecipes
{
    public const float FireLevel = 0.55f, BankedShare = 0.3f, SurfLevel = 1f, CryLevel = 0.35f, CriesWithin = 260f, ColoniesWithin = 2500f;
    public const float FallsLevel = 1f, FallsNear = 30f, FallsFar = 1400f, FallsSteep = 0.8f, StreamLevel = 0.3f, StreamNear = 3f, StreamFar = 90f;

    public static readonly SoundRecipe Surf = new("Surf", 8f, 211u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.3f;
        m.b += (n - m.b) * 0.02f;
        m.c += (m.b - m.c) * 0.05f;
        m.d += (m.White() - m.d) * 0.0008f;
        return (n - m.a) * 0.5f * (1f + m.d * 12f) + m.c * 3f;
    });

    public static readonly SoundRecipe Falls = new("Falls", 9f, 241u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.45f;
        m.b += (n - m.b) * 0.03f;
        m.c += (m.b - m.c) * 0.04f;
        m.d += (m.White() - m.d) * 0.002f;
        return (n - m.a * 0.6f) * 0.35f * (1f + m.d * 6f) + m.b * 2.2f + m.c * 3.5f;
    });

    public static readonly SoundRecipe Stream = new("Stream", 7f, 251u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.6f;
        m.b += ((m.Unit() < 0.004f ? 1f : 0f) - m.b) * 0.01f;
        m.c += (m.b - m.c) * 0.08f;
        return (n - m.a) * (0.35f + 2.5f * m.c);
    });

    public static readonly SoundRecipe Tern = new("Cry: tern", 0.45f, 223u, (ref Maker m) =>
    {
        float hz = Mathf.Lerp(3100f, 2100f, m.t / 0.45f);
        m.a += hz / Noise.Rate;
        float body = Mathf.Sin(m.a * Mathf.PI * 2f) + 0.4f * Mathf.Sin(m.a * Mathf.PI * 4f) + 0.15f * m.White();
        float shape = Mathf.Sin(Mathf.Clamp01(m.t / 0.45f) * Mathf.PI) * (0.6f + 0.4f * Mathf.Sin(m.t * 60f));
        return body * shape;
    });

    public static readonly SoundRecipe Booby = new("Cry: booby", 0.5f, 227u, (ref Maker m) =>
    {
        m.a += 620f / Noise.Rate;
        m.b += (m.White() - m.b) * 0.25f;
        float body = Mathf.Sin(m.a * Mathf.PI * 2f) * (0.6f + m.b * 1.4f);
        float shape = Mathf.Sin(Mathf.Clamp01(m.t / 0.5f) * Mathf.PI) * (m.t % 0.25f < 0.18f ? 1f : 0.15f);
        return body * shape;
    });

    public static readonly SoundRecipe Frigatebird = new("Cry: frigatebird", 0.6f, 229u, (ref Maker m) =>
    {
        float pulse = Mathf.Exp(-(m.t * 22f % 1f) * 6f);
        m.a += 300f / Noise.Rate;
        return (Mathf.Sin(m.a * Mathf.PI * 2f) * 0.7f + m.White() * 0.3f) * pulse * Mathf.Sin(Mathf.Clamp01(m.t / 0.6f) * Mathf.PI);
    });

    public static readonly SoundRecipe Surf2 = SurfBreaking(), Falls2 = FallsRoaring(), Stream2 = StreamBabbling(), Fire2 = FireBurning();

    static SoundRecipe SurfBreaking()
    {
        Vector2 churns = Noise.Slow(1.2f);
        float low = Noise.Pass(250f), top = Noise.Pass(500f), under = Noise.Pass(110f), hissing = Noise.Pass(3500f);
        return new("Surf", 34f, 213u, (ref Maker m) =>
        {
            var s = m.Bank(Noise.BubbleBank + 8);
            int x = Noise.BubbleBank;
            float churn = Noise.Wander(ref s[x], m.White(), churns);
            float n = m.White();
            float rumble = Noise.Low(ref s[x + 2], Noise.Low(ref s[x + 1], n, low), low);
            float roar = Noise.Low(ref s[x + 6], Noise.Low(ref s[x + 3], n, top), top) - Noise.Low(ref s[x + 4], n, under);
            float hiss = n - Noise.Low(ref s[x + 5], n, hissing);
            float bubbles = Noise.Bubbles(ref m, s, 0, 350f * Mathf.Exp(0.5f * churn), 700f, 3000f, 0.6f);
            return (rumble * 2f + roar * 1.4f + hiss * 0.15f + bubbles * 0.3f) * Mathf.Exp(0.2f * churn);
        }, 0.2119f);
    }

    static SoundRecipe FallsRoaring()
    {
        Vector2 churns = Noise.Slow(0.7f);
        float low = Noise.Pass(260f), top = Noise.Pass(5500f), under = Noise.Pass(600f);
        return new("Falls", 32f, 243u, (ref Maker m) =>
        {
            var s = m.Bank(Noise.BubbleBank + 8);
            int x = Noise.BubbleBank;
            float churn = Noise.Wander(ref s[x], m.White(), churns);
            float n = m.White();
            float rumble = Noise.Low(ref s[x + 2], Noise.Low(ref s[x + 1], n, low), low);
            float roar = Noise.Low(ref s[x + 5], Noise.Low(ref s[x + 3], n, top), top) - Noise.Low(ref s[x + 4], n, under);
            float bubbles = Noise.Bubbles(ref m, s, 0, 500f, 600f, 3000f, 0.5f);
            return rumble * 0.9f + roar * 0.45f * Mathf.Exp(0.15f * churn) + bubbles * 0.18f;
        }, 0.2150f);
    }

    static SoundRecipe StreamBabbling()
    {
        Vector2 runs = Noise.Slow(0.25f);
        float top = Noise.Pass(3000f), under = Noise.Pass(1000f);
        return new("Stream", 32f, 253u, (ref Maker m) =>
        {
            var s = m.Bank(2 * Noise.BubbleBank + 8);
            int x = 2 * Noise.BubbleBank;
            float run = Mathf.Exp(0.15f * Noise.Wander(ref s[x], m.White(), runs));
            float n = m.White();
            float babble = Noise.Low(ref s[x + 3], Noise.Low(ref s[x + 1], n, top), top) - Noise.Low(ref s[x + 2], n, under);
            float bubbles = Noise.Bubbles(ref m, s, 0, 260f * run, 550f, 3200f, 0.8f);
            float gurgles = Noise.Bubbles(ref m, s, Noise.BubbleBank, 14f * run, 280f, 700f, 0.5f);
            return babble * 0.55f + bubbles * 0.2f + gurgles * 0.2f;
        }, 0.3128f);
    }

    static SoundRecipe FireBurning()
    {
        Vector2 flames = Noise.Slow(1.5f), spits = Noise.Slow(2f);
        return new("Fire", 31f, 131u, (ref Maker m) =>
        {
            var s = m.Bank(2);
            m.a += (m.White() - m.a) * 0.02f;
            m.b += (m.a - m.b) * 0.05f;
            float roar = m.b * 4f * Mathf.Exp(0.15f * Noise.Wander(ref s[0], m.White(), flames));
            if (m.Unit() < 0.0007f * Mathf.Exp(0.6f * Noise.Wander(ref s[1], m.White(), spits))) m.c = 0.5f + 0.9f * m.Unit();
            m.c *= 0.989f;
            if (m.Unit() < 0.00008f) m.d = 1.2f;
            m.d *= 0.996f;
            return roar + (m.c + m.d) * m.White();
        });
    }

    public static SoundRecipe SurfPlayed => NewSounds.On ? Surf2 : Surf;

    public static SoundRecipe FallsPlayed => NewSounds.On ? Falls2 : Falls;

    public static SoundRecipe StreamPlayed => NewSounds.On ? Stream2 : Stream;

    public static float FireStart(int i) => i * 0.618034f % 1f;

    public static SoundRecipe Fire(int i) => new("Fire", 6f, 131u + (uint)i, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.02f;
        m.b += (m.a - m.b) * 0.05f;
        float roar = m.b * 4f * (0.75f + 0.25f * Mathf.Sin(m.t * Mathf.PI * 2f * 0.7f));
        if (m.Unit() < 0.0007f) m.c = 0.5f + 0.9f * m.Unit();
        m.c *= 0.989f;
        if (m.Unit() < 0.00008f) m.d = 1.2f;
        m.d *= 0.996f;
        return roar + (m.c + m.d) * m.White();
    });
}
