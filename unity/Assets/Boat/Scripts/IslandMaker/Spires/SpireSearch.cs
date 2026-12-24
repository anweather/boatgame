using System.Collections.Generic;
using UnityEngine;

// The search for the way up an island of spires (brief 427): the cheapest way between two places over a grid of its land, where climbing faster than SpireWay.Easy costs more the steeper it is, ground that falls away to one side costs its cutting, and a needle nearer than asked, the sea and the shore's wet edge are not walked at all. Ways of sixteen headings, so that a slope may be taken at the angle that suits it.
public sealed class SpireSearch
{
    const float Wet = 0.6f, TooSteep = 34f, Beside = 0.8f, Costs = 6f;
    static readonly (int x, int y)[] Ways = { (1, 0), (0, 1), (-1, 0), (0, -1), (1, 1), (-1, 1), (-1, -1), (1, -1), (2, 1), (1, 2), (-1, 2), (-2, 1), (-2, -1), (-1, -2), (1, -2), (2, -1) };

    readonly SpireIsle isle;
    readonly float cell, off;
    readonly int n;
    readonly float[] land;
    readonly byte[] open;

    public SpireSearch(SpireIsle isle, float off)
    {
        (this.isle, this.off) = (isle, off);
        cell = Mathf.Clamp(isle.half / 130f, 4f, 10f);
        n = Mathf.CeilToInt(isle.half * 2f / cell) + 1;
        land = new float[n * n];
        open = new byte[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) land[j * n + i] = isle.Land(At(i, j));
        });
    }

    Vector2 At(int i, int j) => new(i * cell - isle.half, j * cell - isle.half);

    Vector2 At(int c) => At(c % n, c / n);

    int CellOf(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y + isle.half) / cell), 0, n - 1) * n + Mathf.Clamp(Mathf.RoundToInt((p.x + isle.half) / cell), 0, n - 1);

    bool Open(int c)
    {
        if (open[c] == 0) open[c] = (byte)(land[c] > Wet && SpireWay.Clear(isle, At(c), off) ? 1 : 2);
        return open[c] == 1;
    }

    float Side(int c, int x, int y)
    {
        int i = c % n, j = c / n, a = Mathf.Clamp(j + x, 0, n - 1) * n + Mathf.Clamp(i - y, 0, n - 1), b = Mathf.Clamp(j - x, 0, n - 1) * n + Mathf.Clamp(i + y, 0, n - 1);
        return Mathf.Abs(land[a] - land[b]) / (2f * cell * Mathf.Sqrt(x * x + y * y));
    }

    public List<Vector2> Between(Vector2 from, Vector2 to)
    {
        int start = CellOf(from), end = CellOf(to);
        var spent = new Dictionary<int, float> { [start] = 0f };
        var came = new Dictionary<int, int> { [start] = -1 };
        var waiting = new SortedSet<(float, int)> { ((to - from).magnitude, start) };
        while (waiting.Count > 0)
        {
            var next = waiting.Min;
            waiting.Remove(next);
            int c = next.Item2;
            if (c == end) return Back(came, end, from, to);
            foreach (var (x, y) in Ways)
            {
                int i = c % n + x, j = c / n + y;
                if (i < 0 || j < 0 || i >= n || j >= n) continue;
                int o = j * n + i;
                if (o != end && !Open(o)) continue;
                float run = cell * Mathf.Sqrt(x * x + y * y), grade = Mathf.Abs(land[o] - land[c]) / run, over = Mathf.Max(0f, grade - SpireWay.Easy), side = Side(o, x, y);
                float cost = spent[c] + run * (1f + TooSteep * over * over + Costs * over + Beside * side * side);
                if (spent.TryGetValue(o, out float was) && was <= cost) continue;
                float left = (to - At(o)).magnitude;
                if (spent.ContainsKey(o)) waiting.Remove((was + left, o));
                spent[o] = cost;
                came[o] = c;
                waiting.Add((cost + left, o));
            }
        }
        return null;
    }

    List<Vector2> Back(Dictionary<int, int> came, int end, Vector2 from, Vector2 to)
    {
        var line = new List<Vector2> { to };
        for (int c = came[end]; c >= 0 && came[c] >= 0; c = came[c]) line.Add(At(c));
        line.Add(from);
        line.Reverse();
        return line;
    }
}
