using UnityEngine;

// When the crew's ship has called at a great city (ShipStory.CallAt): she lies within Within metres of its quay and has all but stopped, alongside, at anchor or in its yard; sailing past is no call.
public static class ShipCalls
{
    public const float Within = 150f, Slower = 1f;

    public static bool At(Vector2 ship, Vector2 quay, Vector2 quayEnd, float speed)
    {
        if (speed > Slower) return false;
        var along = quayEnd - quay;
        float t = Mathf.Clamp01(Vector2.Dot(ship - quay, along) / Mathf.Max(along.sqrMagnitude, 1e-4f));
        return (ship - quay - along * t).sqrMagnitude < Within * Within;
    }
}
