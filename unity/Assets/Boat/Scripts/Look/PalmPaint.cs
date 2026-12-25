using UnityEngine;

// A palm's own paintings (out of Paint, M01): its trunk's bark ringed with the scars its old fronds left and darkened toward its foot (PalmPlan) and its fronds (FrondPlan), painted with the material library's bark and its Make.
public static class PalmPaint
{
    public static Texture2D Bark() => Paint.Make("Palm bark", Paint.Size, Paint.Size * 5, (u, v) =>
    {
        float shade = PalmPlan.TrunkShade(v * PalmPlan.BarkLength) * PalmPlan.RingShade(u, v * PalmPlan.BarkLength);
        var c = Paint.BarkAt(u, v * 5f);
        return new Color(c.r * shade, c.g * shade, c.b * shade);
    });

    public static Texture2D Frond() => Paint.Make("Frond", Paint.Size, Paint.Size, FrondPlan.Painted);
}
