// A plant's tint two ways: today's (ForestTree.shader with FloraPalette.ShaderTint, the hue and brightness turned within the kind's range by a hash of the place) and the trial's (the same range read from the ground: wet bluer and darker, dry olive and lighter, the salt edge greyed and paler, with a small place hash left for grain).
using UnityEngine;

public readonly struct GroundHere
{
    public readonly float wet, salt, grainHue, grainTone;

    public GroundHere(float wet, float salt, float grainHue, float grainTone)
    {
        this.wet = wet;
        this.salt = salt;
        this.grainHue = grainHue;
        this.grainTone = grainTone;
    }
}

public readonly struct TintShares
{
    public readonly float hue, tone, grey;
    public readonly bool clamped;

    public TintShares(float hue, float tone, float grey, bool clamped)
    {
        this.hue = hue;
        this.tone = tone;
        this.grey = grey;
        this.clamped = clamped;
    }
}

public static class FloraTintTrial
{
    public const float WetMiddle = 0.5f, WetSpan = 0.25f, HueByWet = 0.38f, ToneByWet = 0.3f, Grain = 0.12f, ToneBySalt = 0.25f, GreyBySalt = 0.3f, GreyByDry = 0.15f;
    public const float SaltReach = 60f;

    public static float SaltAt(float shoreMetres) => 1f - Smooth(0f, SaltReach, shoreMetres);

    public static float WetSide(float wet) => Mathf.Clamp((wet - WetMiddle) / WetSpan, -1f, 1f);

    public static TintShares Today(GroundHere g) => new TintShares(g.grainHue, g.grainTone, 0f, false);

    public static TintShares Trial(GroundHere g)
    {
        float d = WetSide(g.wet);
        float hue = 0.5f + HueByWet * d + Grain * (2f * g.grainHue - 1f);
        float tone = 0.5f - ToneByWet * d + Grain * (2f * g.grainTone - 1f) + ToneBySalt * g.salt;
        float grey = Mathf.Clamp01(GreyBySalt * g.salt + GreyByDry * Mathf.Max(-d, 0f));
        bool clamped = hue < 0f || hue > 1f || tone < 0f || tone > 1f;
        return new TintShares(Mathf.Clamp01(hue), Mathf.Clamp01(tone), grey, clamped);
    }

    public static Color Apply(Color linear, FloraKind kind, TintShares s)
    {
        var t = FloraPalette.Of(kind).tint;
        float turn = Mathf.Lerp(t.hueFrom, t.hueTo, s.hue);
        float bright = Mathf.Lerp(t.brightFrom, t.brightTo, s.tone);
        var c = HueTurned(linear, turn);
        c = new Color(Mathf.Max(c.r, 0f) * bright, Mathf.Max(c.g, 0f) * bright, Mathf.Max(c.b, 0f) * bright, 1f);
        if (s.grey <= 0f) return c;
        float y = FloraPalette.Luminance(c);
        return Color.Lerp(c, new Color(y, y, y, 1f), s.grey);
    }

    public static Color HueTurned(Color c, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
        var v = new Vector3(c.r, c.g, c.b);
        var k = new Vector3(0.57735f, 0.57735f, 0.57735f);
        var r = v * ca + Vector3.Cross(k, v) * sa + k * Vector3.Dot(k, v) * (1f - ca);
        return new Color(r.x, r.y, r.z, 1f);
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
