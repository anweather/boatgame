using UnityEngine;

// The sea's sounds as plain sums (B05, T179), compiled by Unity and the core alike: the recipes SeaSound plays (the wind, the wash, the hull, the rain, the motor, the mast's creak, the whirlpool and a hull's landing) and how loud and how high each is turned by the air, the sea and the boat.
public static class SeaRecipes
{
    public const float WindFloor = 0.2f, WindTop = 0.95f, WashFloor = 0.4f, AshoreShare = 0.25f;
    public const float FlyingFloor = 0.06f, FlyingTop = 0.3f, RoarTop = 0.85f;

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

    public static float WindLoud(float air) => WindFloor + Mathf.Pow(Mathf.Clamp01(air / 30f), 1.4f) * WindTop;

    public static float WindPitch(float air) => 0.6f + air / 28f;

    public static float Breaking(float windStrength) => Mathf.Clamp01((windStrength - 1.5f) / 3.5f);

    public static float Ashore(float deep) => Mathf.Lerp(AshoreShare, 1f, Mathf.InverseLerp(0.3f, 2.5f, deep));

    public static float WashLoud(float hs, float breaking, float ashore) => Mathf.Clamp01(WashFloor + hs * 0.07f + breaking * 0.3f) * ashore;

    public static float WashPitch(float breaking) => 0.8f + breaking * 0.35f;

    public static float RainLoud(float falling) => falling * 0.65f;

    public static float HullLoud(float through) => Mathf.Clamp01(through / 9f) * 0.6f;

    public static float HullPitch(float through) => 0.7f + through / 14f;
}
