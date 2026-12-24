using System.Collections.Generic;
using UnityEngine;

// A piece of a city's street that runs along the water, built up to stand over it: a quay, an embankment or a boardwalk (C74), its edge and its height along it.
public enum CityEdgeKind
{
    Quay,
    Embankment,
    Boardwalk,
}

public sealed class CityEdge
{
    public CityEdgeKind kind;
    public CityStreet street;
    public float from, to, top, half;
    public bool door;
    public readonly List<Vector2> line = new(), edge = new(), moorings = new();
    public readonly List<float> alongs = new(), heights = new();

    public float HeightAt(float along)
    {
        for (int k = 1; k < alongs.Count; k++)
            if (along <= alongs[k]) return Mathf.Lerp(heights[k - 1], heights[k], Mathf.InverseLerp(alongs[k - 1], alongs[k], along));
        return heights.Count > 0 ? heights[heights.Count - 1] : float.NegativeInfinity;
    }

    public float Length => to - from;
}
