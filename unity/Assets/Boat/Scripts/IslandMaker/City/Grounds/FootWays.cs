using System;
using System.Collections.Generic;
using UnityEngine;

// Ways on foot over any floor a place has (#595): asked of whoever knows it (IUnderfoot: a village's StandingRoom, or a kept town's own solid parts) cell by cell, Cell wide, from where somebody stands outward in the order of the way walked (Reach), so that who asks stops as soon as they have what they look for; and the way there (Way), pulled straight where the floor allows it and laid on the floor every metre. The same for every machine, since cells are taken in one order.
public interface IUnderfoot
{
    float? Stands(Vector2 at, float near);
    bool Dry(Vector2 at, float floor);
}

public sealed class FootWays
{
    public const float Cell = 0.4f, StepUp = 0.42f;
    const float Levels = 1.2f, Unit = Cell / 5f, Laid = 1f;

    readonly struct Node
    {
        public readonly (int x, int z, int y) from;
        public readonly float floor;
        public readonly int cost;

        public Node((int x, int z, int y) from, float floor, int cost) => (this.from, this.floor, this.cost) = (from, floor, cost);
    }

    public readonly struct Come
    {
        public readonly Vector3 at;
        public readonly float metres;
        public readonly (int x, int z, int y) cell;

        public Come(Vector3 at, float metres, (int x, int z, int y) cell) => (this.at, this.metres, this.cell) = (at, metres, cell);
    }

    readonly IUnderfoot under;
    readonly Dictionary<(int, int, int), float?> stood = new();
    Dictionary<(int x, int z, int y), Node> nodes;
    Vector3 begun;

    public FootWays(IUnderfoot under) => this.under = under;

    static Vector2 Middle(int x, int z) => new((x + 0.5f) * Cell, (z + 0.5f) * Cell);

    static (int, int, int) Key(int x, int z, float floor) => (x, z, Mathf.FloorToInt(floor / Levels));

    float? Stands(int x, int z, float near)
    {
        var key = (x, z, Mathf.RoundToInt(near / (StepUp * 0.5f)));
        if (!stood.TryGetValue(key, out var y)) stood[key] = y = under.Stands(Middle(x, z), near);
        return y;
    }

    static readonly (int x, int z, int cost)[] round = { (1, 0, 5), (-1, 0, 5), (0, 1, 5), (0, -1, 5), (1, 1, 7), (1, -1, 7), (-1, 1, 7), (-1, -1, 7) };

    public IEnumerable<Come> Reach(Vector3 from, float most)
    {
        nodes = new Dictionary<(int x, int z, int y), Node>();
        begun = from;
        var open = new List<(int x, int z, int y)>[8];
        for (int i = 0; i < open.Length; i++) open[i] = new List<(int, int, int)>();
        int cx = Mathf.FloorToInt(from.x / Cell), cz = Mathf.FloorToInt(from.z / Cell), waiting = 0;
        for (int k = 0; k < 9; k++)
        {
            int x = cx + k % 3 - 1, z = cz + k / 3 - 1;
            if (Stands(x, z, from.y) is not { } y || Mathf.Abs(y - from.y) > StepUp || k != 4 && (Middle(x, z) - new Vector2(from.x, from.z)).magnitude > Cell * 1.3f) continue;
            var key = Key(x, z, y);
            nodes[key] = new Node(key, y, k == 4 ? 0 : 5);
            open[k == 4 ? 0 : 5].Add(key);
            waiting++;
        }
        for (int cost = 0; waiting > 0 && cost * Unit <= most; cost++)
        {
            var now = open[cost % open.Length];
            for (int i = 0; i < now.Count; i++)
            {
                var key = now[i];
                waiting--;
                var here = nodes[key];
                if (here.cost != cost) continue;
                var at = Middle(key.x, key.z);
                yield return new Come(new Vector3(at.x, here.floor, at.y), cost * Unit, key);
                waiting += Spread(open, key, here.floor, cost);
            }
            now.Clear();
        }
    }

    int Spread(List<(int x, int z, int y)>[] open, (int x, int z, int y) key, float floor, int cost)
    {
        int added = 0;
        foreach (var (dx, dz, more) in round)
        {
            if (Stands(key.x + dx, key.z + dz, floor) is not { } y || Mathf.Abs(y - floor) > StepUp) continue;
            if (more == 7 && (Stands(key.x + dx, key.z, floor) == null || Stands(key.x, key.z + dz, floor) == null)) continue;
            var next = Key(key.x + dx, key.z + dz, y);
            if (nodes.TryGetValue(next, out var had) && had.cost <= cost + more) continue;
            nodes[next] = new Node(key, y, cost + more);
            open[(cost + more) % open.Length].Add(next);
            added++;
        }
        return added;
    }

    bool Clear(Vector3 a, Vector3 b)
    {
        float m = new Vector2(b.x - a.x, b.z - a.z).magnitude, floor = a.y;
        int n = Mathf.Max(1, Mathf.CeilToInt(m / (Cell * 0.6f)));
        for (int i = 1; i <= n; i++)
        {
            var p = Vector3.Lerp(a, b, i / (float)n);
            if (Stands(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell), floor) is not { } y || Mathf.Abs(y - floor) > StepUp) return false;
            floor = y;
        }
        return Mathf.Abs(floor - b.y) <= StepUp;
    }

    public Vector3[] Way(Come to, Vector3? last = null)
    {
        var cells = new List<Vector3>();
        for (var key = to.cell; ; key = nodes[key].from)
        {
            var at = Middle(key.x, key.z);
            cells.Add(new Vector3(at.x, nodes[key].floor, at.y));
            if (nodes[key].from == key) break;
        }
        cells.Reverse();
        cells[0] = begun;
        if (last is { } end) cells[cells.Count - 1] = end;
        else if (cells.Count == 1) cells.Add(to.at);
        var way = new List<Vector3> { cells[0] };
        for (int i = 0; i < cells.Count - 1;)
        {
            int far = i + 1;
            for (int k = Mathf.Min(cells.Count - 1, i + 24); k > i + 1; k--)
                if (Clear(cells[i], cells[k]))
                {
                    far = k;
                    break;
                }
            Lay(way, cells[i], cells[far]);
            i = far;
        }
        return way.ToArray();
    }

    void Lay(List<Vector3> way, Vector3 a, Vector3 b)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(new Vector2(b.x - a.x, b.z - a.z).magnitude / Laid));
        for (int i = 1; i < n; i++)
        {
            var p = Vector3.Lerp(a, b, i / (float)n);
            way.Add(new Vector3(p.x, under.Stands(new Vector2(p.x, p.z), way[^1].y) ?? p.y, p.z));
        }
        way.Add(b);
    }

    public static float Metres(IReadOnlyList<Vector3> way)
    {
        float m = 0f;
        for (int i = 1; i < way.Count; i++) m += (way[i] - way[i - 1]).magnitude;
        return m;
    }
}
