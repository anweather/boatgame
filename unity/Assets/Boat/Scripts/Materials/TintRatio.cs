using UnityEngine;

// A ratio over a colour (the material library, M01): what a kind, a form, a variant or a theme does to its substance's colour, never a colour of its own, so a change to the substance moves everything laid over it. Its sums are in doubles, so a ratio can land a colour on a float exactly.
public readonly struct TintRatio
{
    public readonly double r, g, b;

    public TintRatio(double r, double g, double b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
    }

    public static readonly TintRatio Same = new(1, 1, 1);

    public bool IsSame => r == 1 && g == 1 && b == 1;

    public Color Over(Color c) => new((float)(c.r * r), (float)(c.g * g), (float)(c.b * b), c.a);
}
