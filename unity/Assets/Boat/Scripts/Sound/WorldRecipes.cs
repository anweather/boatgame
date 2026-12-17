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
