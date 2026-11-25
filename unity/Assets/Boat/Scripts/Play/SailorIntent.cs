using UnityEngine;

// What the player means to do this frame (B170), as data: the move keys, the look, each hand closed or open, a jump, the rest key, running held and its toggle pressed, and from a test a thing to take hold of and a place to look at. Made by an IIntentSource (the devices, a test's script), gated by the menu; Sailor.Update reads one and does it. Plain C#, built in the core.
public struct SailorIntent
{
    public Vector2 move, look;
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
        i.move = i.look = Vector2.zero;
        i.left = i.right = i.upLeft = i.upRight = i.jump = i.rest = i.jumpHeld = i.restHeld = i.flyToggled = false;
        return i;
    }
}
