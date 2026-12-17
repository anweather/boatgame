using UnityEngine;

// The sea's sounds as plain sums (B05, T179), compiled by Unity and the core alike: the recipes SeaSound plays (the wind, the wash, the hull, the rain, the motor, the mast's creak, the whirlpool and a hull's landing) and how loud and how high each is turned by the air, the sea and the boat.
public static class SeaRecipes
{
    public const float WindFloor = 0.2f, WindTop = 0.95f, WashFloor = 0.4f, AshoreShare = 0.25f;
    public const float FlyingFloor = 0.06f, FlyingTop = 0.3f, RoarTop = 0.85f;
    public const float WindFloor2 = 0.1f, WindTop2 = 1.1f, WindRise2 = 1.2f, GustShares = 2.2f, RainShare2 = 1.5f;

    public static readonly SoundRecipe Wind = new("Wind", 6f, 11u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.12f;
        m.b += (m.a - m.b) * 0.02f;
        m.c += (m.White() - m.c) * 0.0004f;
        return (m.a - m.b) * (0.75f + m.c * 9f);
    });

    public static readonly SoundRecipe Sea = new("Sea", 8f, 23u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.035f;
        m.b += (m.a - m.b) * 0.05f;
        float swell = 0.6f + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f / 4f) * Mathf.Sin(m.t * Mathf.PI * 2f / 8f + 1f);
        return m.b * swell * 3f;
    });

    public static readonly SoundRecipe Hull = new("Hull", 5f, 37u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.45f;
        m.b += (m.a - m.b) * 0.1f;
        m.c += (m.White() - m.c) * 0.004f;
        return (m.a - m.b) * 0.8f + m.c * 6f * (0.5f + 0.5f * Mathf.Sin(m.t * 31f));
    });

    public static readonly SoundRecipe Rain = new("Rain", 4f, 51u, (ref Maker m) =>
    {
        float n = m.White();
        m.a += (n - m.a) * 0.6f;
        m.b += (m.a - m.b) * 0.25f;
        return (m.a - m.b) * 1.4f;
    });

    public static readonly SoundRecipe Motor = new("Motor", 2f, 67u, (ref Maker m) =>
    {
        float beat = m.t * 60f % 1f;
        m.a += (m.White() - m.a) * 0.3f;
        float pop = Mathf.Exp(-beat * 9f) * (0.8f + 0.5f * m.a);
        return pop * Mathf.Sin(beat * 38f) * 0.8f + Mathf.Sin(m.t * Mathf.PI * 2f * 120f) * 0.12f;
    });

    public static readonly SoundRecipe Creak = new("Creak", 3.2f, 97u, (ref Maker m) =>
    {
        float groan = Mathf.Repeat(m.t, 1.6f) / 1.6f;
        float swell = Mathf.Sin(Mathf.Clamp01(groan / 0.55f) * Mathf.PI);
        float rate = 34f + 40f * groan + 5f * Mathf.Sin(m.t * 9f);
        m.c += rate / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f;
            m.a = 1f + 0.35f * m.White();
        }
        m.a *= 0.92f;
        m.b += (m.a - m.b) * 0.35f;
        return (m.a - m.b * 0.6f) * swell;
    });

    public static readonly SoundRecipe Whirlpool = new("Whirlpool", 7f, 113u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.02f;
        m.b += (m.a - m.b) * 0.03f;
        m.c += (m.White() - m.c) * 0.0006f;
        float churn = 0.7f + 0.3f * Mathf.Sin(m.t * Mathf.PI * 2f / 3.5f) * Mathf.Sin(m.t * Mathf.PI * 2f / 7f + 0.6f);
        float gulp = Mathf.Repeat(m.t * 1.7f + m.c * 40f, 1f);
        float gurgle = Mathf.Sin(gulp * Mathf.PI * 2f * (90f + 160f * gulp)) * Mathf.Exp(-gulp * 14f) * 0.25f;
        return m.b * 5f * churn + gurgle;
    });

    public static readonly SoundRecipe Landing = new("Landing", 0.9f, 83u, (ref Maker m) =>
    {
        m.a += (m.White() - m.a) * 0.5f;
        m.b += (m.a - m.b) * 0.08f;
        float knock = Mathf.Sin(m.t * Mathf.PI * 2f * (70f - 40f * m.t)) * Mathf.Exp(-m.t / 0.07f);
        float hiss = (m.a - m.b) * (1f - Mathf.Exp(-m.t / 0.02f)) * Mathf.Exp(-m.t / 0.3f);
        return knock * 0.9f + hiss * 0.8f + m.b * Mathf.Exp(-m.t / 0.12f) * 2f;
    });

    public static readonly SoundRecipe Wind2 = WindGusting(), Sea2 = SeaBreaking(), Rain2 = RainDropping();

    static SoundRecipe WindGusting()
    {
        Vector2 quick = Noise.Slow(1.4f), slow = Noise.Slow(4f);
        float floor = Noise.Pass(60f), whistle = Noise.Pass(1000f), whistleTop = Noise.Pass(4000f);
        return new("Wind", 40f, 13u, (ref Maker m) =>
        {
            var s = m.Bank(8);
            float puff = Noise.Wander(ref s[0], m.White(), quick) * 0.6f + Noise.Wander(ref s[1], m.White(), slow) * 0.8f;
            float k = 2f * Mathf.PI * Mathf.Clamp(300f * (1f + 0.35f * puff), 120f, 1400f) / Noise.Rate;
            float n = m.White();
            Noise.Low(ref s[2], n, k);
            float body = Noise.Low(ref s[3], s[2], k) - Noise.Low(ref s[4], s[2], floor);
            float high = Noise.Low(ref s[6], n, whistleTop) - Noise.Low(ref s[5], n, whistle);
            return (body * 2.2f + high * (0.06f + 0.1f * Mathf.Max(puff, 0f))) * Mathf.Exp(0.24f * puff);
        }, 0.2123f);
    }

    static SoundRecipe SeaBreaking()
    {
        Vector2 swells = Noise.Slow(3f), sets = Noise.Slow(7f), crests = Noise.Slow(0.8f);
        float low = Noise.Pass(280f), top = Noise.Pass(1800f), under = Noise.Pass(300f);
        return new("Sea", 37f, 29u, (ref Maker m) =>
        {
            var s = m.Bank(Noise.BubbleBank + 8);
            int x = Noise.BubbleBank;
            float swell = Noise.Wander(ref s[x], m.White(), swells) * 0.5f + Noise.Wander(ref s[x + 1], m.White(), sets) * 0.5f;
            float crest = Mathf.Max(0f, Noise.Wander(ref s[x + 2], m.White(), crests) - 0.1f) * 0.6f;
            float n = m.White();
            float rumble = Noise.Low(ref s[x + 4], Noise.Low(ref s[x + 3], n, low), low);
            float wash = Noise.Low(ref s[x + 7], Noise.Low(ref s[x + 5], n, top), top) - Noise.Low(ref s[x + 6], n, under);
            float bubbles = Noise.Bubbles(ref m, s, 0, 40f + 500f * crest, 300f, 2400f, 0.6f);
            return (rumble * 2f + wash * (0.6f + 1.5f * crest) + bubbles * 0.25f) * Mathf.Exp(0.35f * swell);
        }, 0.1514f);
    }

    static SoundRecipe RainDropping()
    {
        Vector2 squalls = Noise.Slow(2.5f);
        float top = Noise.Pass(4000f), under = Noise.Pass(700f), drop = Noise.Pass(3000f), dropUnder = Noise.Pass(400f), patter = Noise.Pass(300f);
        return new("Rain", 32f, 53u, (ref Maker m) =>
        {
            var s = m.Bank(9);
            float heavy = Mathf.Exp(0.2f * Noise.Wander(ref s[0], m.White(), squalls));
            float n = m.White();
            float hiss = Noise.Low(ref s[1], Noise.Low(ref s[8], n, top), top) - Noise.Low(ref s[2], n, under);
            if (m.Unit() < 260f * heavy / Noise.Rate) s[3] = (0.3f + m.Unit() * m.Unit() * 2.5f) * (m.White() > 0f ? 1f : -1f);
            s[3] *= 0.985f;
            float drops = Noise.Low(ref s[5], Noise.Low(ref s[4], s[3] * n, drop), drop) - Noise.Low(ref s[6], s[4], dropUnder);
            float low = Noise.Low(ref s[7], n, patter);
            return (hiss * 0.5f + drops * 2.5f + low * 0.6f) * heavy;
        }, 0.3065f / RainShare2);
    }

    public static SoundRecipe WindPlayed => NewSounds.On ? Wind2 : Wind;

    public static SoundRecipe SeaPlayed => NewSounds.On ? Sea2 : Sea;

    public static SoundRecipe RainPlayed => NewSounds.On ? Rain2 : Rain;

    public const float GustLead = 1.5f;

    public static float WindLoud(float air) => NewSounds.On ? WindFloor2 + Mathf.Pow(Mathf.Clamp01(air / 30f), WindRise2) * WindTop2 : WindFloor + Mathf.Pow(Mathf.Clamp01(air / 30f), 1.4f) * WindTop;

    public static float WindPitch(float air) => NewSounds.On ? 0.75f + air / 50f : 0.6f + air / 28f;

    public static float GustShare(float gust) => NewSounds.On ? Mathf.Pow(gust, GustShares) : 1f;

    public static Vector3 GustHeardAt(Vector3 ear, Vector2 drift)
    {
        if (!NewSounds.On) return ear;
        return new Vector3(ear.x - drift.x * GustLead, ear.y, ear.z - drift.y * GustLead);
    }

    public static float Breaking(float windStrength) => Mathf.Clamp01((windStrength - 1.5f) / 3.5f);

    public static float Ashore(float deep) => Mathf.Lerp(AshoreShare, 1f, Mathf.InverseLerp(0.3f, 2.5f, deep));

    public static float WashLoud(float hs, float breaking, float ashore) => Mathf.Clamp01(WashFloor + hs * 0.07f + breaking * 0.3f) * ashore;

    public static float WashPitch(float breaking) => 0.8f + breaking * 0.35f;

    public static float RainLoud(float falling) => falling * 0.65f * (NewSounds.On ? RainShare2 : 1f);

    public static float HullLoud(float through) => Mathf.Clamp01(through / 9f) * 0.6f;

    public static float HullPitch(float through) => 0.7f + through / 14f;
}
