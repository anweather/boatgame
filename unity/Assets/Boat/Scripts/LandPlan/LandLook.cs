using UnityEngine;

// Where an island's ground is sand, grass or bare, and how high its line of weed and shell lies, as plain sums of a place on it: for the plants, the strewn things and the footprints to agree with the land as drawn.
public static class LandLook
{
    static float Frac(float x) => x - Mathf.Floor(x);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Hash(Vector2 p)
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
        return Mathf.Lerp(Mathf.Lerp(Hash(i), Hash(i + new Vector2(1f, 0f)), u.x), Mathf.Lerp(Hash(i + new Vector2(0f, 1f)), Hash(i + new Vector2(1f, 1f)), u.x), u.y);
    }

    static float Rough(Vector2 local) => Noise(local * 0.35f) * 0.6f + Noise(local * 1.7f) * 0.4f;

    public const float NeverGreenUnder = 0.15f, AlwaysGreenOver = 5.15f, NeverBareFrom = 0.65f, HighWaterLowest = 0.74f, HighWaterHighest = 1.01f;

    public static float GreenAt(Vector2 local, float y, float upright)
    {
        float standing = Smooth(0.45f, 0.62f, upright);
        if (y <= NeverGreenUnder || standing <= 0f) return 0f;
        if (y >= AlwaysGreenOver) return standing;
        return Smooth(1.7f, 3.6f, y + (Noise(local * 0.06f) - 0.5f) * 2.2f + (Rough(local) - 0.5f) * 0.8f) * standing;
    }

    public static float BareAt(Vector2 local, float y, float upright)
    {
        if (upright >= NeverBareFrom || y <= 0.3f) return 0f;
        return (1f - Smooth(0.42f, 0.58f, upright + (Rough(local) - 0.5f) * 0.12f)) * Smooth(0.3f, 1.2f, y);
    }

    public static float HighWaterAt(Vector2 local) => 0.75f + 0.25f * Noise(local * 0.06f);

    public static bool SurelyOutside(float y, float overHighWater, float underHighWater) => y < HighWaterLowest + overHighWater || y > HighWaterHighest + underHighWater;

    public static float SandAt(Vector2 local, float y, float upright) => (1f - GreenAt(local, y, upright)) * (1f - BareAt(local, y, upright));

    public static float SandAt(Vector4 grown, Vector2 local, float y, float upright)
    {
        var q = local - new Vector2(grown.z, grown.w);
        float steeper = GrownGroundLook.SteeperAt(grown, y);
        float green = GreenAt(q, y, upright + steeper);
        float bare = BareAt(q, y, upright + steeper);
        return (1f - green) * (1f - bare) * (1f - grown.y * Smooth(4f, 9f, y));
    }

    public static float SandOn(IslandPlan plan, Vector2 local, float y, float upright) => plan == null ? SandAt(local, y, upright) : SandAt(GrownGroundLook.Of(plan), local, y, upright);
}
