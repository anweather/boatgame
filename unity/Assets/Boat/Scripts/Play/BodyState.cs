using UnityEngine;

// What one's own body is doing, kept from step to step: where it is and which way it faces, how it moves over the ground and up and down, whether it is in the air or swims. The rules (OwnWalk and its kin) change it, the game's Sailor and the walking page show it.
public sealed class BodyState
{
    public Vector3 at, fly, jumpedFrom;
    public float yaw, rise, jumpTop, stroke, moving;
    public bool inAir, swimming;
    public Vector3 pace;
    public float offGround, askedJump = Long, climbedTo;
    public float floatAt, under, breath = 1f, settledWater;
    public bool leapt;

    public const float Long = 1000f;
}
