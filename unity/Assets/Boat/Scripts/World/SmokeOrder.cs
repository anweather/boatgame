using UnityEngine;

// The numbers a village's near and far smoke share: how high over its hearth it begins, and the distances from the eye the fire's own smoke hands over to the far one between.
public static class SmokeOrder
{
    public const float HandsOverFrom = 120f, HandsOverTill = 300f, FireTips = 1.9f;

    public static float FarShare(float away) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(HandsOverFrom, HandsOverTill, away));
}
