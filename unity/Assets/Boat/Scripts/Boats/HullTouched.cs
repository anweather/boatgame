using UnityEngine;

// A hull's touch, handed on to be heard (223, #1415): the boat says each contact of its body, and whoever listens hears it (Sound/HandsAndFeetHeard); with nobody listening it is nothing.
public static class HullTouched
{
    public static System.Action<Boat, Collision> Heard;

    public static void Say(Boat boat, Collision hit) => Heard?.Invoke(boat, hit);

    public static bool OnIce(Collision hit) => IceWallDrawn.IsIce(hit.collider);
}
