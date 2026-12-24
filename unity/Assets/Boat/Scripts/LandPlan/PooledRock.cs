using System.Collections.Generic;
using UnityEngine;

// A brought rock that holds water of its own in basins (brief 419, the islands of pools): the water's shapes for whoever draws it (Waters: a face a corner's depth and age, one piece a square of the island), and its level at a place for whoever stands in it (WaterAt).
public struct PoolWaterCorner
{
    public Vector3 at;
    public float deep, old;
}

public sealed class PoolWaterPiece
{
    public PoolWaterCorner[] corners;
    public int[] tris;
    public Vector3 lo, hi;
}

public interface IPooledRock
{
    List<PoolWaterPiece> Waters();
    bool WaterAt(Vector3 at, out float level);
}
