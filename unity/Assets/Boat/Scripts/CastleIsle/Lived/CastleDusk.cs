using UnityEngine;

// When the castle island's lamps burn (#1823): how dark the hour is to those who light them, nought by day and one by night, dusk and dawn an hour each.
public static class CastleDusk
{
    public const float DarkFrom = 17.3f, DarkBy = 18.3f, LightFrom = 5.8f, LightBy = 6.8f, Lit = 0.3f;

    public static float Dark(float hour) => hour > 12f ? Mathf.SmoothStep(0f, 1f, (hour - DarkFrom) / (DarkBy - DarkFrom)) : Mathf.SmoothStep(1f, 0f, (hour - LightFrom) / (LightBy - LightFrom));
}
