// A place as the light is laid into it (LaidLight): its corners, triangles and whiteness, its lamps, the holes the sky comes in by, and how it is laid; the shapes it is gathered from; and what is laid at one spot (Laid): the lamps in two groups, the share of the sky by night and by day, and what the beam throws back.
using System;
using UnityEngine;

public struct LaidLamp
{
    public Vector3 at, colour;
    public float clear;
    public int group;
}

public struct LaidHole
{
    public Vector3 at, across, along;
}

public sealed class LaidPlace
{
    public Vector3[] at, way, white;
    public int[] tris;
    public LaidLamp[] lamps = Array.Empty<LaidLamp>();
    public LaidHole[] holes = Array.Empty<LaidHole>();
    public Func<Vector3, bool> indoors;
    public SunBeam beam;
    public int rays = 96, evened, dayBounces = 5;
    public float ground = 0.12f, sunlit, reach = 200f;

    public void Open(Vector3 middle, Vector3 outward, float wide, float high)
    {
        bool lies = outward.y > 0.5f;
        var across = lies ? Vector3.right : new Vector3(-outward.z, 0f, outward.x);
        Array.Resize(ref holes, holes.Length + 1);
        holes[holes.Length - 1] = new LaidHole { at = middle, across = across * (wide * 0.5f), along = (lies ? Vector3.forward : Vector3.up) * (high * 0.5f) };
    }
}

public sealed class LaidShapes
{
    readonly System.Collections.Generic.List<Vector3> at = new(), way = new(), white = new();
    readonly System.Collections.Generic.List<int> tris = new();

    public void Add(System.Collections.Generic.List<Vector3> corners, System.Collections.Generic.List<Vector3> ways, System.Collections.Generic.List<int> triangles, Vector3 colour)
    {
        int first = at.Count;
        for (int i = 0; i < corners.Count; i++)
        {
            at.Add(corners[i]);
            way.Add(ways[i]);
            white.Add(colour);
        }
        foreach (int t in triangles) tris.Add(first + t);
    }

    public LaidPlace Place(int rays, float reach) => new() { at = at.ToArray(), way = way.ToArray(), white = white.ToArray(), tris = tris.ToArray(), rays = rays, reach = reach };
}

public struct Laid
{
    public Vector3 first, second, way;
    public int firstGroup, secondGroup;
    public float sky, day;
    public Vector4 thrown;

    public Vector3 Lamps => first + second;
}
