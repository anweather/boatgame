using System.Collections.Generic;
using UnityEngine;

// Things at places of the world, kept in squares of the sea so that those near a place are found without asking all of them; the world goes round, so a thing over the seam is near too. In the order they were put in, square by square.
public sealed class SeaSquares<T>
{
    readonly float cell;
    readonly int around;
    readonly Dictionary<(int, int), List<(Vector2 at, T thing)>> squares = new();

    public SeaSquares(float cell)
    {
        around = Mathf.Max(1, Mathf.FloorToInt(World.Around / cell));
        this.cell = World.Around / around;
    }

    (int, int) Of(Vector2 at) => (Mathf.FloorToInt((at.x - World.West) / cell), Mathf.FloorToInt(at.y / cell));

    public void Add(Vector2 at, T thing)
    {
        at = World.Wrap(at);
        var key = Of(at);
        if (!squares.TryGetValue(key, out var list)) squares[key] = list = new List<(Vector2, T)>();
        list.Add((at, thing));
    }

    public void Near(Vector2 at, float within, List<T> into)
    {
        into.Clear();
        at = World.Wrap(at);
        var (i, j) = Of(at);
        int reach = Mathf.Min(Mathf.CeilToInt(within / cell), (around - 1) / 2);
        for (int x = i - reach; x <= i + reach; x++)
            for (int y = j - reach; y <= j + reach; y++)
                Gather(((x % around + around) % around, y), at, within, into);
    }

    void Gather((int, int) square, Vector2 at, float within, List<T> into)
    {
        if (!squares.TryGetValue(square, out var list)) return;
        foreach (var one in list)
            if (World.Distance(one.at, at) <= within) into.Add(one.thing);
    }

    readonly List<T> asked = new();

    public bool Any(Vector2 at, float within)
    {
        Near(at, within, asked);
        return asked.Count > 0;
    }
}
