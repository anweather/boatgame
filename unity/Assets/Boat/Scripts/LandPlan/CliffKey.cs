// A chunk of an island's broken cliffs (#1660): one of four finenesses (level 0 at 4 m, then 2, 1 and 0.5 m a cell), 32 cells a side in the island's own metres, so a chunk holds eight of the next finer level's and belongs to one of the next coarser's.
using System;
using UnityEngine;

public readonly struct CliffKey : IEquatable<CliffKey>
{
    public const int Levels = 4, Coarsest = 0, Feet = 1, Near = 2, Finest = 3;

    public readonly int level, x, y, z;

    public CliffKey(int level, int x, int y, int z)
    {
        this.level = level;
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static float CellOf(int level) => 4f / (1 << level);

    public float Cell => CellOf(level);

    public float Size => BrokenSkin.Size(Cell);

    public Vector3 Lo => new Vector3(x, y, z) * Size;

    public Vector3 Middle => Lo + Vector3.one * (Size * 0.5f);

    public static CliffKey Holding(int level, Vector3 at)
    {
        float size = BrokenSkin.Size(CellOf(level));
        return new(level, Mathf.FloorToInt(at.x / size), Mathf.FloorToInt(at.y / size), Mathf.FloorToInt(at.z / size));
    }

    public CliffKey Coarser => new(level - 1, x >> 1, y >> 1, z >> 1);

    public CliffKey Finer(int k) => new(level + 1, 2 * x + (k & 1), 2 * y + (k >> 1 & 1), 2 * z + (k >> 2));

    public float Away(Vector3 eye)
    {
        Vector3 lo = Lo, hi = lo + Vector3.one * Size;
        return (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;
    }

    public bool Equals(CliffKey o) => level == o.level && x == o.x && y == o.y && z == o.z;

    public override bool Equals(object o) => o is CliffKey k && Equals(k);

    public override int GetHashCode() => ((x * 73856093) ^ (y * 19349663) ^ (z * 83492791)) * 4 + level;

    public override string ToString() => $"{Cell} m {x} {y} {z}";
}
