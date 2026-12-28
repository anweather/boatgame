using System;

// Birds and trees as large as they are, however far (#1745, -true-size, off). What one measures a height by is a bird, a tree, a person, a boat, so none of them grows with distance. A bird under WingsFrom dots from wing tip to wing tip is one dot, darkened by the share of it the bird truly covers (Share: a flying bird hides about a tenth of the square of its span), and one whose share is under Nothing is not drawn at all (Past). Reads is the share from which one bird by itself is made out against the sky. Lens turns a camera's height in dots and its angle into dots a radian. Dead: which of a wood's tall trees stand as bare trunks, by the place of their tops, so that near and far agree.
public static class TrueSize
{
    public const string Flag = "-true-size";
    public static bool On = CommandLine.Has(Flag);

    public const float WingsFrom = 4f, Body = 0.1f, Nothing = 0.02f, Reads = 0.15f, DotRadius = 0.2523f;
    public const float Gull = 1.35f, Noddy = 0.82f, Puffin = 0.58f, HomingBird = 1.4f;

    public const float DeadShare = 0.055f;

    public static bool Dead(float x, float z) => Seeded.Unit((int)Math.Round(x * 4f), (int)Math.Round(z * 4f), 1745) < DeadShare;

    public static float Lens(float highInDots, float fovDegrees) => highInDots * 0.5f / (float)Math.Tan(fovDegrees * Math.PI / 360.0);

    public static float Across(float span, float away, float lens) => span * lens / Math.Max(away, 0.1f);

    public static float Share(float span, float away, float lens)
    {
        float across = Across(span, away, lens);
        return Math.Min(1f, Body * across * across);
    }

    public static float Past(float span, float lens) => span * lens * (float)Math.Sqrt(Body / Nothing);

    public static float ReadTo(float span, float lens) => span * lens * (float)Math.Sqrt(Body / Reads);
}
