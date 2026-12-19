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
        Vector2 churns = Noise.Slow(1.2f), shades = Noise.Slow(2.3f);
        float low = Noise.Pass(250f), under = Noise.Pass(110f), middleUnder = Noise.Pass(350f), hissing = Noise.Pass(3000f);
        return new("Surf", 34f, 213u, (ref Maker m) =>
        {
            var s = m.Bank(12);
            float churn = Noise.Wander(ref s[0], m.White(), churns), shade = Noise.Wander(ref s[1], m.White(), shades);
            float top = Noise.Pass(Mathf.Clamp(500f * Mathf.Exp(0.3f * churn), 300f, 900f)), middle = Noise.Pass(Mathf.Clamp(1600f * Mathf.Exp(0.3f * shade), 900f, 3000f));
            float n = m.White();
            float rumble = Noise.Low(ref s[3], Noise.Low(ref s[2], n, low), low);
            float roar = Noise.Low(ref s[5], Noise.Low(ref s[4], n, top), top) - Noise.Low(ref s[6], n, under);
            float wash = Noise.Low(ref s[8], Noise.Low(ref s[7], n, middle), middle) - Noise.Low(ref s[9], n, middleUnder);
            float hiss = n - Noise.Low(ref s[10], n, hissing);
            return (rumble * 2f + roar * 1.4f + wash * (0.45f + 0.15f * Mathf.Max(shade, 0f)) + hiss * 0.12f) * Mathf.Exp(0.2f * churn);
        }, 0.2119f);
    }

    static SoundRecipe FallsRoaring()
    {
        Vector2 churns = Noise.Slow(0.7f), swells = Noise.Slow(3.5f);
        float low = Noise.Pass(260f), top = Noise.Pass(5500f), under = Noise.Pass(600f), body = Noise.Pass(1200f), bodyUnder = Noise.Pass(250f);
        return new("Falls", 32f, 243u, (ref Maker m) =>
        {
            var s = m.Bank(10);
            float churn = Noise.Wander(ref s[0], m.White(), churns), swell = Noise.Wander(ref s[1], m.White(), swells);
            float n = m.White();
            float rumble = Noise.Low(ref s[3], Noise.Low(ref s[2], n, low), low);
            float roar = Noise.Low(ref s[5], Noise.Low(ref s[4], n, top), top) - Noise.Low(ref s[6], n, under);
            float middle = Noise.Low(ref s[8], Noise.Low(ref s[7], n, body), body) - Noise.Low(ref s[9], n, bodyUnder);
            return (rumble * 0.9f + roar * 0.45f * Mathf.Exp(0.15f * churn) + middle * 0.3f) * Mathf.Exp(0.12f * swell);
        }, 0.2150f);
    }

    public const float StreamGrains = 600f, StreamRingsAtMost = 6f;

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
            float grains = Noise.Bubbles(ref m, s, 0, StreamGrains * run, 500f, 3500f, 0f, 2f, StreamRingsAtMost);
            float low = Noise.Bubbles(ref m, s, Noise.BubbleBank, StreamGrains * 0.25f * run, 280f, 800f, 0f, 2f, 5f);
            return babble * 0.55f + grains * 0.1f + low * 0.1f;
        }, 0.3128f);
    }

    public static readonly SoundRecipe Tern2 = new("Cry: tern", 0.8f, 225u, (ref Maker m) =>
    {
        var s = m.Bank(3 * Noise.Mode + 2);
        float along = m.t / 0.8f, kee = Mathf.Clamp01(along / 0.18f);
        float f1 = along < 0.18f ? Mathf.Lerp(3200f, 2500f, kee) : Mathf.Lerp(2500f, 1800f, (along - 0.18f) / 0.82f);
        Noise.Retune(s, 0, f1, 0.0008f, 1f);
        Noise.Retune(s, 1, f1 * 1.7f, 0.0006f, 0.6f);
        Noise.Retune(s, 2, 1000f, 0.0007f, 0.3f);
        float x = Noise.Voiced(ref m, s, 3 * Noise.Mode, Mathf.Lerp(520f, 380f, along), 0.22f, 0.6f) + 0.35f * m.White();
        float shape = Mathf.Clamp01(m.t / 0.025f) * Mathf.Clamp01((0.8f - m.t) / 0.25f) * (0.75f + 0.25f * Mathf.Sin(m.t * 47f));
        return Noise.Ring(s, 0, 3, x) * shape;
    });

    public static readonly SoundRecipe Booby2 = new("Cry: booby", 0.6f, 227u, (ref Maker m) =>
    {
        var s = m.Bank(3 * Noise.Mode + 2);
        float note = m.t % 0.19f, which = Mathf.Floor(m.t / 0.19f);
        Noise.Retune(s, 0, 850f - 60f * which, 0.0012f, 1f);
        Noise.Retune(s, 1, 1700f - 80f * which, 0.0009f, 0.6f);
        Noise.Retune(s, 2, 2700f, 0.0006f, 0.3f);
        float x = Noise.Voiced(ref m, s, 3 * Noise.Mode, 290f - 25f * which - 60f * note, 0.12f, 0.5f) + 0.15f * m.White();
        float shape = note < 0.13f && which < 3f ? Mathf.Clamp01(note / 0.015f) * Mathf.Clamp01((0.13f - note) / 0.04f) : 0f;
        return Noise.Ring(s, 0, 3, x) * shape * (1f - 0.25f * which);
    });

    public static readonly SoundRecipe Frigatebird2 = new("Cry: frigatebird", 1f, 229u, (ref Maker m) =>
    {
        var s = m.Bank(3 * Noise.Mode + 3);
        if (s[3 * Noise.Mode + 2] == 0f)
        {
            s[3 * Noise.Mode + 2] = 1f;
            Noise.Tune(s, 0, 330f, 0.018f, 1f);
            Noise.Tune(s, 1, 760f, 0.007f, 0.6f);
            Noise.Tune(s, 2, 1500f, 0.003f, 0.3f);
        }
        float swell = Mathf.Sin(Mathf.Clamp01(m.t / 1f) * Mathf.PI);
        float x = Noise.Voiced(ref m, s, 3 * Noise.Mode, 16f + 4f * swell, 0.25f, 0.4f);
        return Noise.Ring(s, 0, 3, (x * Mathf.Sqrt(swell) + 0.02f * m.White() * swell) * Mathf.Clamp01((0.92f - m.t) / 0.1f));
    });

    public static readonly SoundRecipe StreamPlain = StreamFluttering(), SurfRun = SurfRunning();

    static SoundRecipe StreamFluttering()
    {
        Vector2 quick = Noise.Slow(0.035f), uneven = Noise.Slow(0.11f), runs = Noise.Slow(0.6f);
        float under = Noise.Pass(450f), low = Noise.Pass(700f), lowUnder = Noise.Pass(220f);
        return new("Stream", 32f, 257u, (ref Maker m) =>
        {
            var s = m.Bank(10);
            float q = Noise.Wander(ref s[0], m.White(), quick), u = Noise.Wander(ref s[1], m.White(), uneven), r = Noise.Wander(ref s[2], m.White(), runs);
            float g = Noise.Wander(ref s[9], m.White(), uneven);
            float top = Noise.Pass(Mathf.Clamp(2000f * Mathf.Exp(0.25f * u + 0.12f * q), 1000f, 4000f));
            float n = m.White();
            float babble = Noise.Low(ref s[4], Noise.Low(ref s[3], n, top), top) - Noise.Low(ref s[5], n, under);
            float gurgle = Noise.Low(ref s[7], Noise.Low(ref s[6], n, low), low) - Noise.Low(ref s[8], n, lowUnder);
            return (babble * Mathf.Exp(0.16f * q + 0.12f * u) + gurgle * 0.8f * Mathf.Exp(0.18f * g)) * Mathf.Exp(0.12f * r);
        }, 0.3128f);
    }

    static SoundRecipe SurfRunning()
    {
        Vector2 fizz = Noise.Slow(0.05f), shades = Noise.Slow(0.9f);
        float under = Noise.Pass(900f), grainUnder = Noise.Pass(350f), grainTop = Noise.Pass(1400f);
        return new("Surf: run", 33f, 217u, (ref Maker m) =>
        {
            var s = m.Bank(8);
            float f = Noise.Wander(ref s[0], m.White(), fizz), shade = Noise.Wander(ref s[1], m.White(), shades);
            float top = Noise.Pass(Mathf.Clamp(5000f * Mathf.Exp(0.2f * shade), 3000f, 8000f));
            float n = m.White();
            float hiss = Noise.Low(ref s[3], Noise.Low(ref s[2], n, top), top) - Noise.Low(ref s[4], n, under);
            float grain = Noise.Low(ref s[6], Noise.Low(ref s[5], n, grainTop), grainTop) - Noise.Low(ref s[7], n, grainUnder);
            return (hiss + 0.35f * grain) * Mathf.Exp(0.15f * f);
        }, 0.2f);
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

    public static SoundRecipe[] CriesPlayed => NewSounds.On ? new[] { Tern2, Booby2, Frigatebird2 } : new[] { Tern, Booby, Frigatebird };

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
