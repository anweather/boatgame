using System.Collections.Generic;
using UnityEngine;

// A place in a great city's hinterland (C95): a village, a farmstead or a hamlet, with the road to it; and a village as it is laid there, its parts and its ways.
public enum HinterlandPlaceKind
{
    Village,
    Farmstead,
    Hamlet,
}

public sealed class HinterlandPlace
{
    public HinterlandPlaceKind kind;
    public Vector2 at;
    public Way road;
}

public sealed class VillageLaid
{
    public Vector2 at, along, middle;
    public float reach;
    public int layout, seed, unfirm, onRoads;
    public bool mirrored;
    public readonly List<VillageThing> parts = new();
    public readonly List<Way> ways = new();
}
