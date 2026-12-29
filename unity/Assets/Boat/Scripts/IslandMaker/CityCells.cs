using System.Collections.Generic;
using UnityEngine;

// The ground a city is laid on, in cells of CityPlans.Cell (C30): how high each stands and whether a lake covers it, asked of the island once; and what has it, a road, a plot or what is kept clear, the higher of two marks winning.
public sealed class CityCells
{
    public const byte Free = 0, Road = 1, Plot = 2, Kept = 3;

    readonly IslandShape shape;
    readonly Vector2 origin;
    readonly int n;
    readonly byte[] cells;
    readonly float[] heights;
    readonly bool[] lakes, known;
    readonly Dictionary<CityPlot, List<int>> marked = new();
    readonly HashSet<int> rowCells = new();

    public CityCells(IslandShape shape, Vector2 centre, float reach)
    {
        this.shape = shape;
        origin = centre - new Vector2(reach, reach);
        n = Mathf.CeilToInt(2f * reach / CityPlans.Cell) + 1;
        cells = new byte[n * n];
        heights = new float[n * n];
        lakes = new bool[n * n];
        known = new bool[n * n];
    }

    int Index(Vector2 p)
    {
        int i = LandField.Nearest((p.x - origin.x) / CityPlans.Cell), j = LandField.Nearest((p.y - origin.y) / CityPlans.Cell);
        return i < 0 || j < 0 || i >= n || j >= n ? -1 : j * n + i;
    }

    Vector2 At(int c) => origin + new Vector2(c % n, c / n) * CityPlans.Cell;

    public float H(Vector2 p, out bool lake)
    {
        int c = Index(p);
        if (c < 0) return shape.Height(p, out _, out lake);
        if (!known[c])
        {
            heights[c] = shape.Height(At(c), out _, out lakes[c]);
            known[c] = true;
        }
        lake = lakes[c];
        return heights[c];
    }

    byte[] even;
    float evenTo = -1f;

    public bool Even(Vector2 p, Vector2[] ways, float most)
    {
        int c = Index(p);
        if (c < 0 || !At(c).Equals(p)) return Falls(p, ways) <= most;
        if (evenTo != most) (even, evenTo) = (new byte[n * n], most);
        if (even[c] == 0) even[c] = (byte)(Falls(p, ways) <= most ? 1 : 2);
        return even[c] == 1;
    }

    float Falls(Vector2 p, Vector2[] ways)
    {
        float worst = 0f;
        foreach (var d in ways) worst = Mathf.Max(worst, Mathf.Abs(H(p + d * CityPlans.Cell, out _) - H(p - d * CityPlans.Cell, out _)));
        return worst;
    }

    public byte State(Vector2 p)
    {
        int c = Index(p);
        return c < 0 ? Kept : cells[c];
    }

    public bool Holds(Vector2 p, bool inARow)
    {
        int c = Index(p);
        return c >= 0 && (cells[c] == Free || inARow && cells[c] == Plot && rowCells.Contains(c));
    }

    public void Mark(Vector2 a, Vector2 b, float half, byte state, int only = -1)
    {
        var lo = Vector2.Min(a, b) - Vector2.one * (half + CityPlans.Cell);
        var hi = Vector2.Max(a, b) + Vector2.one * (half + CityPlans.Cell);
        var ab = b - a;
        float len2 = Mathf.Max(ab.sqrMagnitude, 1e-4f);
        for (float y = lo.y; y <= hi.y; y += CityPlans.Cell)
            for (float x = lo.x; x <= hi.x; x += CityPlans.Cell)
            {
                int c = Index(new Vector2(x, y));
                if (c < 0 || (only < 0 ? cells[c] > state : cells[c] != only)) continue;
                var q = At(c);
                float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / len2);
                if ((a + ab * t - q).magnitude <= half) cells[c] = state;
            }
    }

    public void MarkCircle(Vector2 at, float radius, byte state)
    {
        for (float y = -radius; y <= radius; y += CityPlans.Cell)
            for (float x = -radius; x <= radius; x += CityPlans.Cell)
            {
                if (x * x + y * y > radius * radius) continue;
                int c = Index(at + new Vector2(x, y));
                if (c >= 0 && cells[c] == Free) cells[c] = state;
            }
    }

    public void Mark(CityPlot p)
    {
        var mine = new List<int>();
        foreach (var q in p.Points(CityPlans.Cell * 0.5f))
        {
            int c = Index(q);
            if (c < 0 || cells[c] != Free) continue;
            cells[c] = Plot;
            mine.Add(c);
        }
        marked[p] = mine;
        if (p.row) rowCells.UnionWith(mine);
    }

    public bool Has(CityPlot p) => marked.ContainsKey(p);

    public void Unmark(CityPlot p)
    {
        if (!marked.TryGetValue(p, out var mine)) return;
        foreach (int c in mine) cells[c] = Free;
        marked.Remove(p);
    }

    public int Count(System.Func<Vector2, bool> which)
    {
        int count = 0;
        for (int c = 0; c < cells.Length; c++)
            if (cells[c] == Free && which(At(c))) count++;
        return count;
    }

    public List<Vector2> Route(List<Vector2> from, System.Func<Vector2, bool> goal, System.Func<Vector2, bool> pass, int most)
    {
        var prev = new Dictionary<int, int>();
        var queue = new Queue<int>();
        foreach (var f in from)
        {
            int c = Index(f);
            if (c < 0 || prev.ContainsKey(c)) continue;
            prev[c] = -1;
            queue.Enqueue(c);
        }
        int found = -1;
        while (queue.Count > 0 && found < 0 && prev.Count < most)
        {
            int c = queue.Dequeue();
            int i = c % n, j = c / n;
            for (int dj = -1; dj <= 1 && found < 0; dj++)
                for (int di = -1; di <= 1 && found < 0; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int m = b * n + a;
                    if (prev.ContainsKey(m)) continue;
                    var p = At(m);
                    if (!pass(p)) continue;
                    prev[m] = c;
                    if (goal(p)) found = m;
                    else queue.Enqueue(m);
                }
        }
        if (found < 0) return null;
        var path = new List<Vector2>();
        for (int c = found; c >= 0; c = prev[c]) path.Add(At(c));
        path.Reverse();
        return path;
    }
}
