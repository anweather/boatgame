using System.Collections.Generic;
using UnityEngine;

// One floor of a chalk quarter's house as its things are set on it: its clear room and the walls that are free.
public sealed class ChalkFloor
{
    public float y, x0, x1, z0, z1, high;
    public bool under, loft;
    public ChalkHole? door;
    public (float x0, float z0, float x1, float z1)? gap, stair;
    public (float x0, float z0, float x1, float z1) hearth;
    public Vector2 stairFoot;
    public Vector2? nextFoot;
    public KitStorey lit;
    public readonly List<(int wall, float lo, float hi)> walls = new();
}
