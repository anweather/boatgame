using System.Collections.Generic;
using UnityEngine;

// A brought rock that holds water of its own in basins (brief 419, the islands of pools): the water's shapes for whoever draws it (Waters: a corner's depth and age, and on the sheets that run over the rims how far along and how far down it is, one piece a square of the island, the sheets apart: runs), the steam that stands over it (Steam), where its greatest sheets fall, for the ear (Roars), and its level at a place for whoever stands in it (WaterAt).
public struct PoolWaterCorner
{
    public Vector3 at;
    public float deep, old, across, fallen;
}

public sealed class PoolWaterPiece
{
    public PoolWaterCorner[] corners;
    public int[] tris;
    public Vector3 lo, hi;
    public bool runs;
}

public interface IPooledRock
{
    List<PoolWaterPiece> Waters();
    FallsShape.Piece Steam();
    Vector3[] Roars();
    bool WaterAt(Vector3 at, out float level);
}
