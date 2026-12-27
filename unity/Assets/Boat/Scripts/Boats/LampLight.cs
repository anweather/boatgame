using UnityEngine;

// What the lamp on the raft's pole gives on a dark night (-dark-nights; docs/design/studies/a-night-at-sea/), as plain sums: light falling by the square of the distance from a small warm flame, thrown over the deck, the hands and the foot of the sail in one wide cone from under the lamp's own copper cap, so that one shadow map holds all of it; the same light in the water round the logs; how much it dazzles, which is all for whoever looks at the flame and little for whoever has it behind (the glare falls by the square of the angle, as an eye's does); and how large and bright a point it is from afar, where the air and the dark eye end it. RaftLamp shows it.
public static class LampLight
{
    public const float Bright = 3f, Reach = 12f, ConeWide = 150f, ConeWhole = 96f, AimAhead = 1.35f, AimAcross = 0.75f, AimDown = 1.25f;
    public const float GlareWhole = 14f, FeltNear = 0.35f, Glares = 0.28f;
    public const float Candles = 3f, DarkEye = 2e-7f, PointFrom = 60f, PointWide = 0.012f, Faintest = 0.35f, BrightAt = 400f;
    public const float ShadowFrom = 0.16f, ShadowWhole = 40f, ShadowSeen = 55f;
    public const int ShadowDetail = 1;

    public static readonly Color Warm = new(1f, 0.78f, 0.51f);

    public static Vector3 Aim => new Vector3(-AimAcross, -AimDown, AimAhead).normalized;

    public static float Falls(float metres) => Falls(metres, Reach);

    public static float Falls(float metres, float reach)
    {
        float d2 = metres * metres, share = d2 / (reach * reach), edge = Mathf.Clamp01(1f - share * share);
        return edge * edge / Mathf.Max(d2, 0.01f);
    }

    public static float Flicker(float t) => 1f + 0.03f * Mathf.Sin(t * 7.1f) + 0.018f * Mathf.Sin(t * 17.3f);

    public static float Dazzles(Vector3 eye, Vector3 looks, Vector3 flame)
    {
        var to = flame - eye;
        float away = to.magnitude, angle = away < 1e-3f ? 0f : Vector3.Angle(looks, to), share = Mathf.Min(1f, GlareWhole * GlareWhole / Mathf.Max(angle * angle, 1f));
        return Glares * Bright * share / (away * away + FeltNear);
    }

    public static bool Shadowed(int detail) => detail >= ShadowDetail;

    public static float ShadowAt(float away) => Mathf.Clamp01((ShadowSeen - away) / (ShadowSeen - ShadowWhole));

    public static float AtTheEye(float metres, float airLetsThrough) => Candles * airLetsThrough / Mathf.Max(metres * metres, 1f);

    public static float Point(float metres, float airLetsThrough)
    {
        float over = AtTheEye(metres, airLetsThrough) / DarkEye;
        return over < 1f ? 0f : Mathf.Lerp(Faintest, 1f, Mathf.Clamp01(Mathf.Log10(over) / Mathf.Log10(BrightAt)));
    }

    public static float PointSize(float metres, float near) => Mathf.Max(near, metres * PointWide);
}
