using UnityEngine;

// A share eased at both its ends: nothing below nought, whole from one, and level where it meets either.
public static class EasedShare
{
    public static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }
}
