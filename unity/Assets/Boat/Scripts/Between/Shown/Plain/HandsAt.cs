// Where a player's chest and palms are for the things between two (-between-two), from the eyes and which way the body faces: the same sum for one's own body and a friend's, so both machines hold a thing in the same place.
using UnityEngine;

public static class HandsAt
{
    public const float Aside = 0.21f, Below = 0.36f, Before = 0.5f, ChestBelow = 0.5f, OnMast = 0.28f;

    public static HandsOfOne Of(int who, Vector3 eyes, float yaw)
    {
        var body = Quaternion.Euler(0f, yaw, 0f);
        return new HandsOfOne { who = who, chest = eyes + Vector3.down * ChestBelow, left = eyes + body * new Vector3(-Aside, -Below, Before), right = eyes + body * new Vector3(Aside, -Below, Before) };
    }

    public static (Vector3 on, Vector3 along) On(SharedThing x, int end, int hand, float yaw)
    {
        if (x.kind.Ends == 1) return (x.a, Quaternion.Euler(0f, yaw, 0f) * Vector3.right);
        var at = x.End(end);
        var inward = (x.End(1 - end) - at).normalized;
        bool nearer = Vector3.Dot(Quaternion.Euler(0f, yaw, 0f) * Vector3.right, inward) > 0f == (hand == ThingGrip.Right);
        return (at + inward * (nearer ? OnMast : 0.02f), inward);
    }
}
