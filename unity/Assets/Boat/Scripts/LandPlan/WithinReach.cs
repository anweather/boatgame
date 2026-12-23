using System.Collections.Generic;
using UnityEngine;

// Things that each reach so far round a place, kept in square cells by every cell their reach touches (Slack more), so whether a point lies within one's reach is asked of its own cell's few and not of them all. It only leaves out what cannot reach the point; the asker still measures each.
public sealed class WithinReach<T>
{
    public const float CellSize = 8f, Slack = 0.05f;

    static readonly List<T> none = new();

    readonly Dictionary<long, List<T>> cells = new();

    static int Cell(float x) => Mathf.FloorToInt(x / CellSize);

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    public void Add(Vector2 at, float reach, T item)
    {
        float r = Mathf.Max(0f, reach) + Slack;
        for (int z = Cell(at.y - r); z <= Cell(at.y + r); z++)
            for (int x = Cell(at.x - r); x <= Cell(at.x + r); x++)
            {
                long key = Key(x, z);
                if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<T>();
                list.Add(item);
            }
    }

    public List<T> At(Vector2 p) => cells.TryGetValue(Key(Cell(p.x), Cell(p.y)), out var list) ? list : none;
}

public static class WithinReach
{
    public static WithinReach<Vector2> Of(List<Vector2> places, float reach)
    {
        var index = new WithinReach<Vector2>();
        if (places != null)
            foreach (var at in places) index.Add(at, reach, at);
        return index;
    }
}
