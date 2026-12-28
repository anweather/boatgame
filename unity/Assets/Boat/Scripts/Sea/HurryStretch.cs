using UnityEngine;

// How much longer what fades in the water and the air lasts while the game is hurried (the wake's foam, the wind's lines): stretched by half the hurry past one. A sum of the clock's, out of Play/Hurry (R19) so the sea reads it from the world.
public static class HurryStretch
{
    public const float By = 0.5f;

    public static float Of(float times) => 1f + Mathf.Max(0f, times - 1f) * By;
}
