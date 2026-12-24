using UnityEngine;

// What the player means to do this frame (B170), as data: the move keys, the gamepad's left stick by itself (for the oars, OarsInHand), the look, each hand closed or open and how far its trigger is pulled (boost and brake, in flight, #1530), a jump, the rest key, running held and its toggle pressed, and from a test a thing to take hold of and a place to look at. Made by an IIntentSource (the devices, a test's script), gated by the menu; Sailor.Update reads one and does it. Plain C#, built in the core.
public struct SailorIntent
{
    public Vector2 move, look, stick;
    public float boost, brake;
    public bool left, right, upLeft, upRight, jump, rest, runHeld, runToggled, jumpHeld, restHeld, flyToggled;
    public Grip? take;
    public bool lookAtSet;
    public Vector3 lookAt;

    public bool Hand(int i) => i == 0 ? left : right;
}

public interface IIntentSource
{
    SailorIntent Read();
}

public static class MenuGate
{
    public static SailorIntent Gate(SailorIntent i, bool open)
    {
        if (!open) return i;
        i.move = i.look = i.stick = Vector2.zero;
        i.boost = i.brake = 0f;
        i.left = i.right = i.upLeft = i.upRight = i.jump = i.rest = i.jumpHeld = i.restHeld = i.flyToggled = false;
        return i;
    }
}
