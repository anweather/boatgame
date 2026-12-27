using System;

// How strong a fire's or a lamp's light is on what is close by it (LampHeld.hlsl, the same sums, for every shader): a point of light grows without end toward its middle, so a face by the fire and the floor round a hearth were burnt to white; past From its strength rises only slowly (as its own power of Gains), its colour kept, and farther off, where it is under that, is as it was.
public static class LampHeld
{
    public const float From = 1.2f, Gains = 0.12f;

    public static float Share(float strongest)
    {
        double over = strongest / From, square = Math.Min(over * over, 1.0e8);
        return (float)Math.Pow(1.0 + square * square, (Gains - 1.0) * 0.25);
    }

    public static float Of(float strongest) => strongest * Share(strongest);
}
