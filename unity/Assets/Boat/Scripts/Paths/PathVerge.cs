using UnityEngine;

// The path kit's verge (C172) as the ground's and the grass's shaders draw it (PathKit.hlsl's PathVerge, F63's round 6
// and 7 on the hill path), the same sums in plain C# so its rules are tested: the edge breathes along the path and is
// ragged at two scales; the grass comes to it whole (cover), a fringe of tufts reaches a little over it, and a few
// blades stand just inside it, never out on the trodden earth; the earth is where the cover is under EarthBelow.
public static class PathVerge
{
    public const float Breathes = 0.6f, Ragged = 0.45f, Fine = 0.14f, CoverOver = 0.3f, StraysFrom = -0.16f, FringeFrom = -0.2f;

    public struct Here
    {
        public float edge, cover, grows;
        public float Earth => 1f - Smooth(0.55f, 0.7f, cover);
    }

    public static Here At(Vector2 q, float fromMiddle, float halfWide)
    {
        float breathe = halfWide * (1f + (Noise(q * 0.12f + V(6.6f)) - 0.5f) * Breathes);
        float edge = fromMiddle - breathe - (Noise(q * 0.7f + V(2.9f)) - 0.5f) * Ragged - (Noise(q * 5f + V(8.1f)) - 0.5f) * Fine;
        float cover = Smooth(0f, CoverOver, edge + (Noise(q * 6f + V(5.5f)) - 0.5f) * 0.2f);
        float fringe = Smooth(0.4f, 0.8f, Noise(q * 4.5f + V(1.1f))) * Smooth(FringeFrom, -0.02f, edge);
        float stray = Step(0.9f, Noise(q * 7.3f + V(9.3f))) * Smooth(StraysFrom, -0.08f, edge) * Step(edge, 0f);
        return new Here { edge = edge, cover = cover, grows = Mathf.Max(cover, Mathf.Max(fringe, stray) * 0.7f) };
    }

    static Vector2 V(float v) => new(v, v);

    public static float Hash(Vector2 p)
    {
        p = new Vector2(Frac(p.x * 0.1031f), Frac(p.y * 0.1030f));
        float d = p.x * (p.y + 33.33f) + p.y * (p.x + 33.33f);
        p += new Vector2(d, d);
        return Frac((p.x + p.y) * p.y);
    }

    public static float Noise(Vector2 p)
    {
        var i = new Vector2(Mathf.Floor(p.x), Mathf.Floor(p.y));
        var f = p - i;
        var u = new Vector2(f.x * f.x * (3f - 2f * f.x), f.y * f.y * (3f - 2f * f.y));
        float a = Mathf.Lerp(Hash(i), Hash(i + new Vector2(1f, 0f)), u.x);
        float b = Mathf.Lerp(Hash(i + new Vector2(0f, 1f)), Hash(i + new Vector2(1f, 1f)), u.x);
        return Mathf.Lerp(a, b, u.y);
    }

    public static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Step(float edge, float x) => x >= edge ? 1f : 0f;

    static float Frac(float x) => x - Mathf.Floor(x);
}
