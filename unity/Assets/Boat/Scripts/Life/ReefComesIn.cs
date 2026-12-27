using UnityEngine;

// How much of a patch of the reef's growth is shown (Reef, Reef.shader's _ReefShown): it comes in over its own width and never in less than Seconds, however fast the eye.
public static class ReefComesIn
{
    public const float Seconds = 1f;

    public static float Shown(float shown, float away, float within, float patch, float seconds) =>
        Mathf.MoveTowards(shown, Mathf.Clamp01((within + patch * 0.5f - away) / patch), seconds / Seconds);
}
