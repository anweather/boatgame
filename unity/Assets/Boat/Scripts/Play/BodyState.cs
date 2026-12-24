using UnityEngine;

// What one's own body is doing, kept from step to step: where it is and which way it faces, how it moves over the ground and up and down, whether it is in the air or swims. The rules (OwnWalk and its kin) change it, the game's Sailor and the walking page show it.
public sealed class BodyState
{
    public Vector3 at, feet, fly, jumpedFrom, diveSpeed;
    public float yaw, pitch, rise, jumpTop, stroke, moving;
    public bool inAir, swimming, diving, diveWet;
    public Vector3 stagger;
    public double staggeredAt = double.NegativeInfinity;
    public Rest.Pose pose;
    public bool onEdge;
    public int restingAt = -1;
    public float bodyYaw, lowered, backBy, restLowered;
    public float dip, dipSpeed, footfall, eyesOff, eyeWas, diveLook, tilts;
    public Vector3 pace;
    public float offGround, askedJump = Long, climbedTo, haul;
    public float floatAt, under, breath = 1f, settledWater;
    public bool leapt;

    public const float Long = 1000f;
}
