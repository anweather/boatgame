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

    public CityWallPoints() { }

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
                if (cells.TryGetValue(Key(cx + dx, cy + dy), out var l))
                    foreach (var x in l)
                        if ((x.at - p).sqrMagnitude < x.pad * x.pad) return true;
        return false;
    }

    public static IEnumerable<List<T>> Round<T>(Dictionary<long, List<T>> cells, Vector2 p, float cell, int reach)
    {
        int cx = Mathf.FloorToInt(p.x / cell), cy = Mathf.FloorToInt(p.y / cell);
        for (int dy = -reach; dy <= reach; dy++)
            for (int dx = -reach; dx <= reach; dx++)
                if (cells.TryGetValue(Key(cx + dx, cy + dy), out var l)) yield return l;
    }

    public static long Key(Vector2 p, float cell) => Key(Mathf.FloorToInt(p.x / cell), Mathf.FloorToInt(p.y / cell));

    static long Key(int x, int y) => ((long)x << 32) ^ (uint)y;
}
