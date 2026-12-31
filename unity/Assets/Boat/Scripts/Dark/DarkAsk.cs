using System;
using UnityEngine;

// What a dark place's box of light is laid from (DarkBox): its solid, the box, how fine, what lies within. Whoever has a file of it reads that (LandPlan/LightKept); whoever has none lays it.
public sealed class DarkAsk
{
    public LaidPlace place;
    public Vector3 low, high;
    public float cell;
    public int most;
    public Func<Vector3, bool> indoors;

    public DarkBox Lay() => new(low, high, cell, most, new LaidLight(place), null, indoors);
}
