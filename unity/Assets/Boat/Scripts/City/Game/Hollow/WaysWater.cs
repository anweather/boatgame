using UnityEngine;

// The water of the two ways as the game draws it (-hollow-ways, City/Game/Shaders/BlackWater.shader): sheets of it a tile at a time, a corner every half metre: how far across and along its arm it is, how deep and how near a wall; which way and how fast it runs, how white, and whether it stands still.
public struct WaterCorner
{
    public Vector3 at;
    public Vector4 uv, more;
}

public sealed class WaysWater
{
    public Vector3 foot;
    public WaterCorner[] corners = System.Array.Empty<WaterCorner>();
    public int[] tris = System.Array.Empty<int>();
}
