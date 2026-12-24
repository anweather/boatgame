using UnityEngine;

// The sea's sounds as plain sums (B05, T179), compiled by Unity and the core alike: the recipes SeaSound plays (the wind, the wash, the hull, the rain, the motor, the mast's creak, the whirlpool and a hull's landing) and how loud and how high each is turned by the air, the sea and the boat.
public static class SeaRecipes
{
    public const float WindFloor = 0.2f, WindTop = 0.95f, WashFloor = 0.4f, AshoreShare = 0.25f;
    public const float FlyingFloor = 0.06f, FlyingTop = 0.3f, RoarTop = 0.85f;
    public const float WindFloor2 = 0.1f, WindTop2 = 1.1f, WindRise2 = 1.2f, GustShares = 2.2f;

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

    public static readonly SoundRecipe Hull2 = new("Hull", 40f, 39u, (ref Maker m) =>
    {
        var s = m.Bank(3);
        float n = m.White();
        m.a += (n - m.a) * 0.45f;
        m.b += (m.a - m.b) * 0.1f;
        m.c += (m.White() - m.c) * 0.004f;
        s[0] += (31f + 8f * Noise.Wander(ref s[1], m.White(), Noise.Slow(2f))) / Noise.Rate;
        float lap = 0.6f + 0.4f * Mathf.Clamp(Noise.Wander(ref s[2], m.White(), Noise.Slow(3f)), -1f, 1f);
        return ((m.a - m.b) * 0.8f + m.c * 6f * (0.5f + 0.5f * Mathf.Sin(s[0]))) * lap;
    }, 0.24f);

    public static readonly SoundRecipe Creak2 = new("Creak", 20f, 99u, (ref Maker m) =>
    {
        var s = m.Bank(4);
        if (m.t >= s[0])
        {
            s[1] = m.t;
            s[2] = 0.3f + 0.7f * m.Unit();
            s[3] = 0.5f + 0.5f * m.Unit();
            s[0] = m.t + s[2] + 0.8f + 4f * m.Unit() * m.Unit();
            m.d = m.Unit() < 0.4f ? 1f : 0f;
        }
        float age = m.t - s[1], groan = Mathf.Clamp01(age / s[2]);
        float swell = age < s[2] ? Mathf.Sin(groan * Mathf.PI) * s[3] : 0f;
        float rate = 30f + 50f * groan * s[3] + 6f * Mathf.Sin(m.t * 9f);
        m.c += rate / Noise.Rate;
        if (m.c >= 1f)
        {
            m.c -= 1f;
            m.a = 1f + 0.35f * m.White();
        }
        m.a *= 0.92f;
        m.b += (m.a - m.b) * 0.35f;
        m.e += (m.White() - m.e) * 0.02f;
        float thud = m.d * 3f * m.e * Noise.Decay(age - s[2], 0.05f);
        return (m.a - m.b * 0.6f) * swell + thud;
    }, 0.067f);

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

    public static readonly SoundRecipe Wind2 = WindGusting(), Sea2 = SeaBreaking(), Rain2 = RainDropping(), RainLight2 = RainSpitting();

    public const float LowTop = 90f, LowUnder = 30f, LowShare = 8f;

    static SoundRecipe WindGusting()
    {
        Vector2 quick = Noise.Slow(1.4f), slow = Noise.Slow(4f);
        float floor = Noise.Pass(60f), whistle = Noise.Pass(1000f), whistleTop = Noise.Pass(4000f), lowTop = Noise.Pass(LowTop), lowUnder = Noise.Pass(LowUnder);
        return new("Wind", 40f, 13u, (ref Maker m) =>
        {
            var s = m.Bank(11);
            float puff = Noise.Wander(ref s[0], m.White(), quick) * 0.6f + Noise.Wander(ref s[1], m.White(), slow) * 0.8f;
            float k = 2f * Mathf.PI * Mathf.Clamp(300f * (1f + 0.35f * puff), 120f, 1400f) / Noise.Rate;
            float n = m.White();
            Noise.Low(ref s[2], n, k);
            float body = Noise.Low(ref s[3], s[2], k) - Noise.Low(ref s[4], s[2], floor);
            float high = Noise.Low(ref s[6], n, whistleTop) - Noise.Low(ref s[5], n, whistle);
            float w = m.White();
            float low = Noise.Low(ref s[9], Noise.Low(ref s[8], w, lowTop), lowTop) - Noise.Low(ref s[10], w, lowUnder);
            return (body * 2.2f + low * LowShare * Mathf.Exp(0.2f * puff) + high * (0.06f + 0.1f * Mathf.Max(puff, 0f))) * Mathf.Exp(0.24f * puff);
        }, 0.2123f);
    }

    static SoundRecipe SeaBreaking()
    {
        Vector2 swells = Noise.Slow(3f), sets = Noise.Slow(7f), crests = Noise.Slow(0.8f), shades = Noise.Slow(1.7f);
        float low = Noise.Pass(280f), under = Noise.Pass(300f), hissUnder = Noise.Pass(1200f), hissTop = Noise.Pass(5000f);
        return new("Sea", 37f, 29u, (ref Maker m) =>
        {
            var s = m.Bank(12);
            float swell = Noise.Wander(ref s[0], m.White(), swells) * 0.5f + Noise.Wander(ref s[1], m.White(), sets) * 0.5f;
            float crest = Mathf.Max(0f, Noise.Wander(ref s[2], m.White(), crests) - 0.1f) * 0.6f;
            float shade = Noise.Wander(ref s[3], m.White(), shades);
            float top = Noise.Pass(Mathf.Clamp(1100f * Mathf.Exp(0.25f * shade + 0.6f * crest), 600f, 3000f));
            float n = m.White();
            float rumble = Noise.Low(ref s[5], Noise.Low(ref s[4], n, low), low);
            float wash = Noise.Low(ref s[7], Noise.Low(ref s[6], n, top), top) - Noise.Low(ref s[8], n, under);
            float hiss = Noise.Low(ref s[10], Noise.Low(ref s[9], n, hissTop), hissTop) - Noise.Low(ref s[11], n, hissUnder);
            return (rumble * 2f + wash * (1f + 1.5f * crest) + hiss * 0.5f * crest) * Mathf.Exp(0.35f * swell);
        }, 0.1514f);
    }

    public const float HeavyFrom = 0.3f, HeavyBy = 0.85f, OldRainRms = 0.3065f, HeavyRms = 0.15f, LightRms = 0.08f;

    static SoundRecipe RainDropping() => RainFalling("Rain", 53u, 4000f, 25f, 400f, 3800f, 0.7f, 0.2f, HeavyRms);

    static SoundRecipe RainSpitting() => RainFalling("Rain: light", 57u, 800f, 3f, 14f, 4500f, 0.2f, 0.18f, LightRms);

    static SoundRecipe RainFalling(string name, uint seed, float drops, float big, float pats, float top, float roar, float squall, float rms)
    {
        Vector2 squalls = Noise.Slow(2.5f), quick = Noise.Slow(0.4f);
        float hissTop = Noise.Pass(top), hissUnder = Noise.Pass(800f), patTop = Noise.Pass(900f), patUnder = Noise.Pass(150f), patSoft = Noise.Pass(250f);
        float roarTop = Noise.Pass(600f), roarUnder = Noise.Pass(120f);
        float dropDie = Mathf.Exp(-1f / (0.001f * Noise.Rate)), bigDie = Mathf.Exp(-1f / (0.004f * Noise.Rate)), patDie = Mathf.Exp(-1f / (0.006f * Noise.Rate));
        return new(name, 32f, seed, (ref Maker m) =>
        {
            var s = m.Bank(16);
            float heavy = Mathf.Exp(squall * Noise.Wander(ref s[0], m.White(), squalls) + 0.1f * Noise.Wander(ref s[1], m.White(), quick));
            if (m.Unit() < drops * heavy / Noise.Rate) s[2] += 0.5f + m.Unit();
            s[2] *= dropDie;
            if (m.Unit() < big * heavy / Noise.Rate) s[3] += 1f + 3f * m.Unit() * m.Unit() * m.Unit();
            s[3] *= bigDie;
            if (m.Unit() < pats * heavy / Noise.Rate) s[4] += 0.4f + m.Unit();
            s[4] *= patDie;
            float pat = Noise.Low(ref s[5], s[4], patSoft);
            float n = m.White(), w = m.White();
            float hiss = Noise.Low(ref s[7], Noise.Low(ref s[6], n, hissTop), hissTop) - Noise.Low(ref s[8], n, hissUnder);
            float body = Noise.Low(ref s[10], Noise.Low(ref s[9], w, patTop), patTop) - Noise.Low(ref s[11], w, patUnder);
            float low = Noise.Low(ref s[13], Noise.Low(ref s[12], w, roarTop), roarTop) - Noise.Low(ref s[14], w, roarUnder);
            return (hiss * (0.25f + s[2] + s[3]) + body * (pat * 3f + 0.15f) + low * roar) * heavy;
        }, rms);
    }

    public static SoundRecipe WindPlayed => NewSounds.On ? Wind2 : Wind;

    public static SoundRecipe SeaPlayed => NewSounds.On ? Sea2 : Sea;

    public static SoundRecipe HullPlayed => NewSounds.On ? Hull2 : Hull;

    public static SoundRecipe CreakPlayed => NewSounds.On ? Creak2 : Creak;

    public static SoundRecipe RainPlayed => NewSounds.On ? RainLight2 : Rain;

    public static bool TwoRains => NewSounds.On || NewSounds.Recorded;

    public static float HeavyShare(float falling) => TwoRains ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(HeavyFrom, HeavyBy, falling)) : 0f;

    public const float GustLead = 1.5f;

    public static float WindLoud(float air) => NewSounds.Ears ? Truly.AtSea("wind", Truly.Wind(air)) : NewSounds.On ? WindFloor2 + Mathf.Pow(Mathf.Clamp01(air / 30f), WindRise2) * WindTop2 : WindFloor + Mathf.Pow(Mathf.Clamp01(air / 30f), 1.4f) * WindTop;

    public static float WindPitch(float air) => NewSounds.On ? 0.75f + air / 50f : 0.6f + air / 28f;

    public static float GustShare(float gust) => NewSounds.Ears ? Mathf.Pow(gust, Truly.GustShares) : NewSounds.On ? Mathf.Pow(gust, GustShares) : 1f;

    public static Vector3 GustHeardAt(Vector3 ear, Vector2 drift)
    {
        if (!NewSounds.On) return ear;
        return new Vector3(ear.x - drift.x * GustLead, ear.y, ear.z - drift.y * GustLead);
    }

    public static float Breaking(float windStrength) => Mathf.Clamp01((windStrength - 1.5f) / 3.5f);

    public static float Ashore(float deep) => Mathf.Lerp(AshoreShare, 1f, Mathf.InverseLerp(0.3f, 2.5f, deep));

    public static float WashLoud(float hs, float breaking, float ashore) => NewSounds.Ears ? Truly.AtSea("sea", Truly.Wash(hs, breaking)) * ashore : Mathf.Clamp01(WashFloor + hs * 0.07f + breaking * 0.3f) * ashore;

    public static float WashPitch(float breaking) => 0.8f + breaking * 0.35f;

    public static float RainLoud(float falling) => falling * 0.65f;

    public static float RainLightLoud(float falling) => NewSounds.Ears ? Truly.AtSea("rain-light", Truly.Rain(falling)) * Mathf.Sqrt(1f - HeavyShare(falling)) : TwoRains ? Mathf.Clamp01(falling * 0.65f * OldRainRms / LightRms * Mathf.Sqrt(Mathf.Max(0f, 1f - HeavyShare(falling)))) : RainLoud(falling);

    public static float RainHeavyLoud(float falling) => NewSounds.Ears ? Truly.AtSea("rain-heavy", Truly.Rain(falling)) * Mathf.Sqrt(HeavyShare(falling)) : TwoRains ? Mathf.Clamp01(falling * 0.65f * OldRainRms / HeavyRms * Mathf.Sqrt(HeavyShare(falling))) : 0f;

    public static float HullLoud(float through) => NewSounds.Ears ? Truly.AtSea("Hull", Truly.Hull(through)) : Mathf.Clamp01(through / 9f) * 0.6f;

    public static float HullPitch(float through) => 0.7f + through / 14f;
}
