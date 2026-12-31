using UnityEngine;

// The steering oar under a thumb that has hold of it: where the thumb is, there the oar is, and let go it trails back amidships by itself, meeting her swing on the way so that she goes on as she was pointing. The other way, where a thumb only pushes and the oar stays where it is left, is the game's own; which of the two is understood sooner was tried with strangers.
public static class OarInHand
{
    public const float Whole = 35f, Least = 0.06f, Eases = 7f, Meets = 55f, Grip = 1.52f, GripHigh = 0.56f, From = -1.95f, ToTheSeat = 0.24f, Swings = 0.42f;

    public static float Wanted(float thumb) => Mathf.Abs(thumb) < Least ? 0f : Mathf.Clamp(thumb, -1f, 1f) * Whole;

    public static float Push(float thumb, float oar) => Mathf.Clamp((Wanted(thumb) - oar) / Eases, -1f, 1f);

    public static float Trails(float oar, float spin) => Mathf.Clamp((Mathf.Clamp(-spin * Meets, -Whole * 0.6f, Whole * 0.6f) - oar) / Eases, -1f, 1f);

    public static Vector2 GripAt(float oar) => new Vector2(ToTheSeat + Mathf.Sin(oar * Mathf.Deg2Rad) * Swings / Mathf.Sin(Whole * Mathf.Deg2Rad), From + Mathf.Cos(oar * Mathf.Deg2Rad) * Grip);
}
