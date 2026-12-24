using UnityEngine;

// The whirlpool's sign on the chart (ChartFarSigns): a line wound outward from its middle, a little flattened as the chart's other signs are, in Parts straight pieces.
public static class ChartWhirl
{
    public const int Parts = 40;
    public const float Turns = 0.36f, From = 0.25f, Grows = 0.055f, Flat = 0.8f;

    public static Vector2 At(int part, float glyph)
    {
        float turned = part * Turns;
        float out_ = glyph * (From + Grows * part);
        float x = out_ * Mathf.Cos(turned);
        float y = out_ * Mathf.Sin(turned) * Flat;
        return new Vector2(x, y);
    }
}
