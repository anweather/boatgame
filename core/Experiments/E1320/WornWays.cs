// The ways feet wear in the fishing quarter (#1320): a plan pass beside FishingQuarter.Houses that walks each hill-row door down the worked ground to the road on a 1 m grid, a step's cost its length grown with its slope so a way slants along the contour, the farthest door first and every cell already worn cheaper so later ways join it; each cell counts the doors whose way crosses it, which sets the way's width and wear. No seed: the order and every cost come from the plan and the ground.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class WornWay
{
    public readonly int door;
    public readonly List<Vector2> line = new();
    public float length, steepest, stepped;

    public WornWay(int door) => this.door = door;
}

public sealed class WornWays
{
    public const float Cell = 1f, Easy = 0.12f, StepsFrom = 0.5f, StepsCost = 6f, WornShare = 0.35f, HouseRoom = 0.4f, DoorClear = 1.2f;
    public static readonly Vector2 From = new(120f, 150f);
    public const int Across = 240, Up = 140;

    public readonly float easyGrade;
    public readonly int[] carried = new int[Across * Up];
    public readonly List<WornWay> ways = new();
    readonly bool[] blocked = new bool[Across * Up], road = new bool[Across * Up], water = new bool[Across * Up];
    readonly float[] height = new float[Across * Up];

    public static Vector2 At(int i, int j) => From + new Vector2(i + 0.5f, j + 0.5f) * Cell;

    public static bool CellOf(Vector2 p, out int i, out int j)
    {
        i = Mathf.FloorToInt((p.x - From.x) / Cell);
        j = Mathf.FloorToInt((p.y - From.y) / Cell);
        return i >= 0 && j >= 0 && i < Across && j < Up;
    }

    public int Carried(Vector2 p) => CellOf(p, out int i, out int j) ? carried[j * Across + i] : 0;

    public WornWays(ISettlementGround g, QuarterPlan plan, Func<float, float, float> worked, IReadOnlyList<int> doors, float easyGrade = Easy)
    {
        this.easyGrade = easyGrade;
        for (int j = 0; j < Up; j++)
            for (int i = 0; i < Across; i++)
            {
                var p = At(i, j);
                int k = j * Across + i;
                height[k] = worked(p.x, p.y);
                water[k] = Mathf.Max(g.Water, g.WaterAt(p.x, p.y)) > height[k];
                for (int r = 1; r < plan.road.Count && !road[k]; r++)
                    if (Segment(p, plan.road[r - 1], plan.road[r]) < FishingQuarter.RoadWide * 0.5f) road[k] = true;
            }
        foreach (var h in plan.houses)
        {
            var c = Centre(h);
            var front = -h.pad.Along;
            var side = new Vector2(front.y, -front.x);
            for (int j = 0; j < Up; j++)
                for (int i = 0; i < Across; i++)
                {
                    var d = At(i, j) - c;
                    if (Mathf.Abs(Vector2.Dot(d, side)) < h.wide * 0.5f + HouseRoom && Mathf.Abs(Vector2.Dot(d, front)) < h.deep * 0.5f + HouseRoom) blocked[j * Across + i] = true;
                }
        }
        var order = new List<(int door, float far)>();
        foreach (int d in doors) order.Add((d, Far(plan.houses[d].Door, plan)));
        order.Sort((a, b) => b.far.CompareTo(a.far) != 0 ? b.far.CompareTo(a.far) : a.door.CompareTo(b.door));
        foreach (var (d, _) in order)
        {
            var way = Walk(plan.houses[d], d);
            if (way == null) continue;
            ways.Add(way);
        }
    }

    public static Vector2 Centre(QuarterHouse h) => h.pad.World(new Vector2(0f, -h.pad.deep * 0.5f + FishingQuarter.Apron + h.deep * 0.5f));

    static float Far(Vector2 p, QuarterPlan plan)
    {
        float best = float.MaxValue;
        for (int r = 1; r < plan.road.Count; r++) best = Mathf.Min(best, Segment(p, plan.road[r - 1], plan.road[r]));
        return best;
    }

    static readonly (int di, int dj, float len)[] Steps =
    {
        (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.4142f), (1, -1, 1.4142f), (-1, 1, 1.4142f), (-1, -1, 1.4142f),
        (2, 1, 2.2361f), (1, 2, 2.2361f), (-2, 1, 2.2361f), (-1, 2, 2.2361f), (2, -1, 2.2361f), (1, -2, 2.2361f), (-2, -1, 2.2361f), (-1, -2, 2.2361f),
    };

    public static float StepCost(float len, float rise, float easyGrade)
    {
        float grade = Mathf.Abs(rise) / len;
        float cost = len * (1f + (grade / easyGrade) * (grade / easyGrade));
        if (grade > StepsFrom) cost += len * StepsCost * grade;
        return cost;
    }

    WornWay Walk(QuarterHouse h, int index)
    {
        var start = h.Door - h.pad.Along * DoorClear;
        if (!CellOf(start, out int si, out int sj)) return null;
        int n = Across * Up;
        var cost = new float[n];
        var back = new int[n];
        for (int k = 0; k < n; k++)
        {
            cost[k] = float.MaxValue;
            back[k] = -1;
        }
        int s = sj * Across + si;
        cost[s] = 0f;
        var open = new PriorityQueue<int, float>();
        open.Enqueue(s, 0f);
        int end = -1;
        while (open.TryDequeue(out int k, out float c))
        {
            if (c > cost[k]) continue;
            if (road[k])
            {
                end = k;
                break;
            }
            int i = k % Across, j = k / Across;
            foreach (var (di, dj, len) in Steps)
            {
                int ni = i + di, nj = j + dj;
                if (ni < 0 || nj < 0 || ni >= Across || nj >= Up) continue;
                int m = nj * Across + ni;
                if (blocked[m] || water[m]) continue;
                if (Mathf.Abs(di) + Mathf.Abs(dj) == 3 && (blocked[(j + dj / 2) * Across + i + di / 2] || blocked[(j + (dj - dj / 2)) * Across + i + (di - di / 2)])) continue;
                float step = StepCost(len * Cell, height[m] - height[k], easyGrade);
                if (carried[m] > 0) step *= WornShare;
                float next = c + step;
                if (next < cost[m])
                {
                    cost[m] = next;
                    back[m] = k;
                    open.Enqueue(m, next);
                }
            }
        }
        if (end < 0) return null;
        var cells = new List<int>();
        for (int k = end; k >= 0; k = back[k]) cells.Add(k);
        cells.Reverse();
        var way = new WornWay(index);
        way.line.Add(h.Door);
        foreach (int k in cells)
        {
            way.line.Add(At(k % Across, k / Across));
            carried[k]++;
        }
        for (int q = 1; q < cells.Count; q++)
        {
            int a = cells[q - 1], b = cells[q];
            float len = Vector2.Distance(At(a % Across, a / Across), At(b % Across, b / Across));
            float grade = Mathf.Abs(height[b] - height[a]) / len;
            way.length += len;
            way.steepest = Mathf.Max(way.steepest, grade);
            if (grade > StepsFrom) way.stepped += len;
        }
        return way;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }
}
