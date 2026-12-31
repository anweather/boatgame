using UnityEngine;

// What somebody seated in a dugout does at a moment (FisherBody lays it on their body): which way they watch and how far up, how much they mind who is there, how high the staff with the lamp is lifted and how far the left hand is on it, where the water is; and where they and the staff are in the boat's own metres (SeatedAt), with the mark of a corner painted in its own colour.
public struct SeatedNow
{
    public float t, watches, up, minds, lifted, grips, water;
}

public static class SeatedAt
{
    public const float LiftsBy = 0.4f, StaffFoot = -0.08f;
    public const byte OwnColour = 200;
    public static readonly Vector3 LampAt = new(-0.02f, 1.28f, 1.02f), Sits = new(0f, -0.1f, 0.5f);
}
