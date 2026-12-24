using System.Collections.Generic;
using UnityEngine;

// The points of ground a city's wall must stand clear of (C52), each with the room it wants, by cells so that whether a place is too near any of them is quickly told.
internal readonly struct WallPoint
{
    public readonly Vector2 at;
    public readonly float pad;

    public WallPoint(Vector2 at, float pad)
    {
        this.at = at;
        this.pad = pad;
    }
}

internal sealed class CityWallPoints
{
    public const float Cell = 8f;

    readonly Dictionary<long, List<WallPoint>> cells = new();

    public CityWallPoints(List<WallPoint> points)
    {
        foreach (var x in points) Add(x);
    }

    public void Add(WallPoint x)
    {
        long key = Key(x.at, Cell);
        if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<WallPoint>();
        l.Add(x);
    }

    public bool TooNear(Vector2 p)
    {
        int cx = Mathf.FloorToInt(p.x / Cell), cy = Mathf.FloorToInt(p.y / Cell);
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (cells.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                    foreach (var x in l)
                        if ((x.at - p).sqrMagnitude < x.pad * x.pad) return true;
        return false;
    }

    public static long Key(Vector2 p, float cell) => ((long)Mathf.FloorToInt(p.x / cell) << 32) ^ (uint)Mathf.FloorToInt(p.y / cell);
}
