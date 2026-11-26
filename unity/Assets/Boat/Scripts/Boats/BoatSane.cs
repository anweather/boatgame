// Whether a boat is where a boat can be (B332): her place, way and spin all numbers, her place inside the world (World's edges, with its seam's band east and west), and no faster than any boat goes; the anchor and sane guards hold every boat to it through their runs.
using UnityEngine;

public static class BoatSane
{
    public const float Fastest = 60f, Highest = 300f, Deepest = -300f;

    static bool Finite(Vector3 v) => !float.IsNaN(v.x) && !float.IsNaN(v.y) && !float.IsNaN(v.z) && !float.IsInfinity(v.x) && !float.IsInfinity(v.y) && !float.IsInfinity(v.z);

    public static string Why(Vector3 at, Vector3 velocity, Vector3 spin)
    {
        if (!Finite(at) || !Finite(velocity) || !Finite(spin)) return "not a number";
        if (at.x < World.West - World.SeamBand || at.x > World.East + World.SeamBand || at.z < World.South || at.z > World.North || at.y > Highest || at.y < Deepest) return "out of the world";
        if (velocity.magnitude > Fastest) return "faster than any boat";
        return null;
    }
}
