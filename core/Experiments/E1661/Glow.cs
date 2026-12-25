// Light as three plain numbers that may be summed and pass one (#1661).
using UnityEngine;

public readonly struct Glow
{
    public readonly float r, g, b;

    public Glow(float r, float g, float b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
    }

    public static implicit operator Glow(Color c) => new(c.r, c.g, c.b);
    public static Glow operator +(Glow a, Glow b) => new(a.r + b.r, a.g + b.g, a.b + b.b);
    public static Glow operator *(Glow a, Glow b) => new(a.r * b.r, a.g * b.g, a.b * b.b);
    public static Glow operator *(Glow a, float b) => new(a.r * b, a.g * b, a.b * b);
    public static Glow Lerp(Glow a, Glow b, float t) => a + (b + a * -1f) * Mathf.Clamp01(t);
}
