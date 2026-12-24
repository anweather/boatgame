using System;
using System.Collections.Generic;
using UnityEngine;

// The ground a settlement's ways are worn on (WornNet): what each metre costs a walker, what bars the way and what may be climbed, and the doors the ways start at.
public readonly struct WayDoor
{
    public readonly Vector2 door, step;

    public WayDoor(Vector2 door, Vector2 step)
    {
        this.door = door;
        this.step = step;
    }
}

public readonly struct WayWalker
{
    public readonly float easy, straight, steepest;

    public WayWalker(float easy, float straight, float steepest = float.MaxValue)
    {
        this.easy = easy;
        this.straight = straight;
        this.steepest = steepest;
    }

    public const float StepsFrom = 0.5f, StepsCost = 6f;

    public float Cost(float length, float rise)
    {
        float grade = Mathf.Abs(rise) / length;
        float cost = length * (1f + grade / easy * (grade / easy));
        return grade > StepsFrom ? cost + length * StepsCost * grade : cost;
    }
}

public sealed class WayField
{
    public const float Cell = 1f, Closed = -1f, BarrierRoom = 0.45f;

    public readonly Vector2 from;
    public readonly int across, up;
    public readonly Func<float, float, float> height;
    public readonly float[] going;
    readonly float[] half;
    public readonly bool[] leads;
    readonly List<(Vector2 a, Vector2 b)> barriers = new(), climbs = new();
    readonly Dictionary<int, List<int>> near = new(), climbsNear = new();

    public WayField(Vector2 min, Vector2 max, Func<float, float, float> height, Func<Vector2, float> going, Func<Vector2, bool> leads, IEnumerable<(Vector2 a, Vector2 b)> barriers = null, IEnumerable<(Vector2 a, Vector2 b)> climbs = null)
    {
        from = min;
        across = Mathf.CeilToInt((max.x - min.x) / Cell);
        up = Mathf.CeilToInt((max.y - min.y) / Cell);
        this.height = height;
        this.going = new float[across * up];
        this.leads = new bool[across * up];
        half = new float[(across * 2 + 1) * (up * 2 + 1)];
        for (int k = 0; k < half.Length; k++)
        {
            var p = from + new Vector2(k % (across * 2 + 1), k / (across * 2 + 1)) * (Cell * 0.5f);
            half[k] = height(p.x, p.y);
        }
        for (int k = 0; k < this.going.Length; k++)
        {
            var p = At(k);
            this.going[k] = going(p);
            this.leads[k] = leads(p);
        }
        foreach (var (a, b) in barriers ?? Array.Empty<(Vector2, Vector2)>()) Bar(a, b, this.barriers, near, true);
        foreach (var (a, b) in climbs ?? Array.Empty<(Vector2, Vector2)>()) Bar(a, b, this.climbs, climbsNear, false);
    }

    void Bar(Vector2 a, Vector2 b, List<(Vector2 a, Vector2 b)> into, Dictionary<int, List<int>> cells, bool closes)
    {
        int n = into.Count;
        into.Add((a, b));
        const float reach = BarrierRoom + 2.5f * Cell;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach - from.x) / Cell)), i1 = Mathf.Min(across - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + reach - from.x) / Cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - reach - from.y) / Cell)), j1 = Mathf.Min(up - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + reach - from.y) / Cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int k = j * across + i;
                float d = WornNet.Segment(At(k), a, b);
                if (closes && d < BarrierRoom) going[k] = Closed;
                if (d > reach) continue;
                if (!cells.TryGetValue(k, out var list)) cells[k] = list = new List<int>();
                list.Add(n);
            }
    }

    public Vector2 At(int k) => from + new Vector2(k % across + 0.5f, k / across + 0.5f) * Cell;

    public int CellOf(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - from.x) / Cell), j = Mathf.FloorToInt((p.y - from.y) / Cell);
        return i < 0 || j < 0 || i >= across || j >= up ? -1 : j * across + i;
    }

    public bool Open(int k) => k >= 0 && going[k] > 0f;

    float Halfway(int i, int j) => half[j * (across * 2 + 1) + i];

    public (float first, float second) Rises(int k, int di, int dj)
    {
        int i = (k % across) * 2 + 1, j = (k / across) * 2 + 1;
        float middle = Halfway(i + di, j + dj);
        return (middle - Halfway(i, j), Halfway(i + di * 2, j + dj * 2) - middle);
    }

    public bool Barred(Vector2 p, Vector2 q) => Across(p, q, barriers, near);

    public bool Climbs(Vector2 p, Vector2 q) => Across(p, q, climbs, climbsNear);

    bool Across(Vector2 p, Vector2 q, List<(Vector2 a, Vector2 b)> lines, Dictionary<int, List<int>> cells)
    {
        int k = CellOf(p);
        if (k < 0 || !cells.TryGetValue(k, out var list)) return false;
        foreach (int n in list)
            if (WaysThroughWalls.Crosses(p, q, lines[n].a, lines[n].b, out _)) return true;
        return false;
    }

    static readonly (int di, int dj, float len)[] Steps =
    {
        (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.4142f), (1, -1, 1.4142f), (-1, 1, 1.4142f), (-1, -1, 1.4142f),
        (2, 1, 2.2361f), (1, 2, 2.2361f), (-2, 1, 2.2361f), (-1, 2, 2.2361f), (2, -1, 2.2361f), (1, -2, 2.2361f), (-2, -1, 2.2361f), (-1, -2, 2.2361f),
    };

    public IEnumerable<(int to, float cost)> Beside(int k, WayWalker walker)
    {
        int i = k % across, j = k / across;
        foreach (var (di, dj, len) in Steps)
        {
            int ni = i + di, nj = j + dj;
            if (ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
            int m = nj * across + ni;
            if (going[m] <= 0f) continue;
            var (first, second) = Rises(k, di, dj);
            float run = len * WayField.Cell;
            bool whole = run < 1.2f * WayField.Cell;
            float steepest = whole ? Mathf.Abs(first + second) / run : Mathf.Max(Mathf.Abs(first), Mathf.Abs(second)) / (run * 0.5f);
            if (steepest > walker.steepest && !Climbs(At(k), At(m))) continue;
            if (Mathf.Abs(di) + Mathf.Abs(dj) == 3 && !(going[(j + dj / 2) * across + i + di / 2] > 0f && going[(j + dj - dj / 2) * across + i + di - di / 2] > 0f)) continue;
            if (Barred(At(k), At(m))) continue;
            yield return (m, (whole ? walker.Cost(run, first + second) : walker.Cost(run * 0.5f, first) + walker.Cost(run * 0.5f, second)) * going[m]);
        }
    }

    public float[] Far(WayWalker walker)
    {
        var cost = new float[going.Length];
        Array.Fill(cost, float.MaxValue);
        var open = new WayFinder.Heap();
        for (int k = 0; k < cost.Length; k++)
            if (leads[k])
            {
                cost[k] = 0f;
                open.Push(k, 0f);
            }
        while (open.Count > 0)
        {
            int k = open.Pop(out float c);
            if (c > cost[k]) continue;
            foreach (var (m, step) in Beside(k, walker))
            {
                if (c + step >= cost[m]) continue;
                cost[m] = c + step;
                open.Push(m, cost[m]);
            }
        }
        return cost;
    }

    public float Grade(Vector2 p, Vector2 q) => Mathf.Abs(height(q.x, q.y) - height(p.x, p.y)) / Mathf.Max(0.01f, Vector2.Distance(p, q));
}
