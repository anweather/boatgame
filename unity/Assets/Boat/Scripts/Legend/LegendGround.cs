using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// An island's ground as an animal walks it (K44, K45): a grid of its heights over the land, each cell open or shut to feet of a kind (the sea, a tarn, a stream, a slope too steep and a solid thing, a rock or a trunk, shut it), the one piece of open land with the most wooded ground, which is the only one walked, its fresh water's banks, the cheapest route between two places over open cells only, and that route eased into a line that still keeps to them. The ground is handed in (a height and a ground at a place round the island's middle), so play hands the ground it draws.
public sealed class LegendGround
{
    public const float LowestFoot = 0.5f, BankPast = 2.3f, ClimbCost = 5f, OnALine = 0.03f;

    const int PullsOver = 14;

    public readonly float cell, half, steepest;
    public readonly int n;
    public readonly System.Func<Vector2, float> height;
    public readonly System.Func<Vector2, bool> fresh;
    readonly float[] heights;
    readonly bool[] open, bank;
    readonly int[] land;
    readonly IslandGround[] grounds;
    public readonly int mainLand;
    readonly List<Vector3> solids;
    readonly System.Func<Vector2, bool> gone;

    public LegendGround(System.Func<Vector2, float> height, System.Func<Vector2, bool> fresh, System.Func<float, float> bandOf, float reach, float cell, float steepest, List<Vector3> solids = null, float girth = 0.4f, System.Func<Vector2, bool> gone = null)
    {
        this.height = height;
        this.fresh = fresh;
        this.cell = cell;
        this.steepest = steepest;
        this.solids = solids;
        this.gone = gone;
        n = Mathf.CeilToInt(reach * 2f / cell) + 1;
        half = (n - 1) * cell * 0.5f;
        heights = new float[n * n];
        open = new bool[n * n];
        bank = new bool[n * n];
        grounds = new IslandGround[n * n];
        var wet = new bool[n * n];
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var p = At(y * n + x);
                float h = height(p);
                heights[y * n + x] = h;
                wet[y * n + x] = h > 0f && (fresh(p) || cell > 3.5f && (fresh(p + new Vector2(cell * 0.5f, 0f)) || fresh(p + new Vector2(0f, cell * 0.5f))));
            }
        });
        Parallel.For(1, n - 1, y =>
        {
            for (int x = 1; x < n - 1; x++)
            {
                int c = y * n + x;
                float band = bandOf(heights[c]);
                grounds[c] = band < 0.35f ? IslandGround.Low : band < 0.7f ? IslandGround.Mid : IslandGround.High;
                open[c] = heights[c] >= LowestFoot && !wet[c] && Gentle(c) && Whole(At(c), gone, Mathf.Max(cell, girth));
            }
        });
        Shut(wet, girth);
        float within = BankPast * cell;
        int near = Mathf.CeilToInt(BankPast);
        for (int c = 0; c < wet.Length; c++)
        {
            if (!wet[c]) continue;
            int cx = c % n, cy = c / n;
            for (int y = Mathf.Max(0, cy - near); y <= Mathf.Min(n - 1, cy + near); y++)
                for (int x = Mathf.Max(0, cx - near); x <= Mathf.Min(n - 1, cx + near); x++)
                    if (open[y * n + x] && (At(y * n + x) - At(c)).magnitude <= within) bank[y * n + x] = true;
        }
        land = new int[n * n];
        mainLand = Lands();
    }

    public static LegendGround Of(IslandShape shape, float cell, float steepest, List<Vector3> solids = null, float girth = 0.4f, System.Func<Vector2, bool> gone = null) =>
        new(shape.Height, p => Fresh(shape, p), h => h / Mathf.Max(shape.recipe.peak, 1f), shape.recipe.LandReach + cell, cell, steepest, solids, girth, gone);

    static bool Whole(Vector2 p, System.Func<Vector2, bool> gone, float round)
    {
        if (gone == null) return true;
        if (gone(p)) return false;
        for (int k = 0; k < 8; k++)
            if (gone(p + new Vector2(Mathf.Cos(k * 0.7854f), Mathf.Sin(k * 0.7854f)) * round)) return false;
        return true;
    }

    public static bool Fresh(IslandShape shape, Vector2 p)
    {
        float h = shape.Height(p, out _, out bool lake);
        if (lake) return true;
        foreach (var r in shape.rivers)
            if (r.InWater(p, h)) return true;
        return false;
    }

    public bool Gone(Vector2 p) => gone != null && gone(p);

    public Vector2 At(int c) => new Vector2(c % n * cell - half, c / n * cell - half);

    public int CellAt(Vector2 p)
    {
        int x = Mathf.RoundToInt((p.x + half) / cell), y = Mathf.RoundToInt((p.y + half) / cell);
        return x < 0 || y < 0 || x >= n || y >= n ? -1 : y * n + x;
    }

    public int Cells => n * n;

    public float HeightOf(int c) => heights[c];

    public IslandGround GroundOf(int c) => grounds[c];

    public bool Open(int c) => c >= 0 && open[c] && land[c] == mainLand;

    public bool Bank(int c) => c >= 0 && bank[c] && Open(c);

    bool Gentle(int c)
    {
        float gx = (heights[c + 1] - heights[c - 1]) / (2f * cell), gy = (heights[c + n] - heights[c - n]) / (2f * cell);
        if (gx * gx + gy * gy > steepest * steepest) return false;
        foreach (int o in new[] { 1, -1, n, -n })
            if (Mathf.Abs(heights[c + o] - heights[c]) > steepest * cell * 1.3f) return false;
        return true;
    }

    public float SlopeAt(Vector2 p, float over = 1f)
    {
        float gx = height(p + new Vector2(over, 0f)) - height(p - new Vector2(over, 0f)), gy = height(p + new Vector2(0f, over)) - height(p - new Vector2(0f, over));
        return Mathf.Sqrt(gx * gx + gy * gy) / (2f * over);
    }

    public bool InASolid(Vector2 p, float girth = 0f)
    {
        if (solids == null) return false;
        foreach (var s in solids)
            if ((new Vector2(s.x, s.y) - p).sqrMagnitude < (s.z + girth) * (s.z + girth)) return true;
        return false;
    }

    void Shut(bool[] wet, float girth)
    {
        if (solids != null)
            foreach (var s in solids)
            {
                float r = s.z + girth;
                int x0 = Mathf.CeilToInt((s.x - r + half) / cell), x1 = Mathf.FloorToInt((s.x + r + half) / cell), y0 = Mathf.CeilToInt((s.y - r + half) / cell), y1 = Mathf.FloorToInt((s.y + r + half) / cell);
                for (int y = Mathf.Max(0, y0); y <= Mathf.Min(n - 1, y1); y++)
                    for (int x = Mathf.Max(0, x0); x <= Mathf.Min(n - 1, x1); x++)
                        if ((At(y * n + x) - new Vector2(s.x, s.y)).magnitude < r) open[y * n + x] = false;
            }
        for (int c = 0; c < wet.Length; c++)
        {
            if (!wet[c]) continue;
            int x = c % n, y = c / n;
            if (x > 0) open[c - 1] = false;
            if (x < n - 1) open[c + 1] = false;
            if (y > 0) open[c - n] = false;
            if (y < n - 1) open[c + n] = false;
        }
    }

    int Lands()
    {
        int best = 0, most = 0, next = 0;
        var waiting = new Stack<int>();
        for (int c = 0; c < open.Length; c++)
        {
            if (!open[c] || land[c] != 0) continue;
            next++;
            int count = 0;
            land[c] = next;
            waiting.Push(c);
            while (waiting.Count > 0)
            {
                int a = waiting.Pop();
                if (grounds[a] != IslandGround.High) count++;
                foreach (int o in new[] { a + 1, a - 1, a + n, a - n })
                    if (o >= 0 && o < open.Length && open[o] && land[o] == 0)
                    {
                        land[o] = next;
                        waiting.Push(o);
                    }
            }
            if (count > most || best == 0)
            {
                most = count;
                best = next;
            }
        }
        return best;
    }

    public int NearestOpen(Vector2 p, float within)
    {
        int c = CellAt(p);
        if (Open(c)) return c;
        int cx = Mathf.RoundToInt((p.x + half) / cell), cy = Mathf.RoundToInt((p.y + half) / cell), reach = Mathf.CeilToInt(within / cell), best = -1;
        float near = within * within;
        for (int y = Mathf.Max(0, cy - reach); y <= Mathf.Min(n - 1, cy + reach); y++)
            for (int x = Mathf.Max(0, cx - reach); x <= Mathf.Min(n - 1, cx + reach); x++)
            {
                float d = (At(y * n + x) - p).sqrMagnitude;
                if (d >= near || !Open(y * n + x)) continue;
                near = d;
                best = y * n + x;
            }
        return best;
    }

    public bool ClearLine(Vector2 a, Vector2 b)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (cell * 0.5f)));
        for (int k = 0; k <= steps; k++)
            if (!OpenAround(Vector2.Lerp(a, b, k / (float)steps))) return false;
        return true;
    }

    bool OpenAround(Vector2 p)
    {
        float fx = (p.x + half) / cell, fy = (p.y + half) / cell;
        int x = Mathf.FloorToInt(fx), y = Mathf.FloorToInt(fy);
        if (x < 0 || y < 0 || x >= n - 1 || y >= n - 1) return false;
        float u = fx - x, v = fy - y;
        int open = (Open(y * n + x) ? 1 : 0) + (Open(y * n + x + 1) ? 1 : 0) + (Open((y + 1) * n + x) ? 1 : 0) + (Open((y + 1) * n + x + 1) ? 1 : 0);
        return Open((v < 0.5f ? y : y + 1) * n + (u < 0.5f ? x : x + 1)) && (open >= 3 || u < OnALine || v < OnALine || u > 1f - OnALine || v > 1f - OnALine);
    }

    static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 }, Dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

    public List<Vector2> Route(Vector2 from, Vector2 to, float mostLength = float.MaxValue, bool byWater = false)
    {
        int start = NearestOpen(from, cell * 3f), goal = NearestOpen(to, cell * 3f);
        if (start < 0 || goal < 0) return null;
        var cost = new Dictionary<int, float> { [start] = 0f };
        var came = new Dictionary<int, int> { [start] = -1 };
        var done = new HashSet<int>();
        var heap = new WayFinder.Heap();
        heap.Push(start, 0f);
        var end = At(goal);
        while (heap.Count > 0)
        {
            int c = heap.Pop(out _);
            if (!done.Add(c)) continue;
            if (c == goal) break;
            float so = cost[c];
            int cx = c % n, cy = c / n;
            for (int k = 0; k < Dx.Length; k++)
            {
                int x = cx + Dx[k], y = cy + Dy[k];
                if (x < 0 || y < 0 || x >= n || y >= n) continue;
                int o = y * n + x;
                if (!Open(o) || done.Contains(o) || (k > 3 && (!Open(cy * n + x) || !Open(y * n + cx)))) continue;
                float len = (k > 3 ? 1.41421f : 1f) * cell;
                float next = so + len * (byWater && !bank[o] ? 4f : 1f) + ClimbCost * Mathf.Abs(heights[o] - heights[c]);
                if (next > mostLength || (cost.TryGetValue(o, out float known) && known <= next)) continue;
                cost[o] = next;
                came[o] = c;
                heap.Push(o, next + (At(o) - end).magnitude);
            }
        }
        if (!came.ContainsKey(goal)) return null;
        var line = new List<Vector2>();
        for (int c = goal; c >= 0; c = came[c]) line.Add(At(c));
        line.Reverse();
        return line;
    }

    public List<Vector2> Eased(List<Vector2> line, int passes = 24) => Smoothed(Every(Pulled(line), cell), passes);

    public List<Vector2> Smoothed(List<Vector2> line, int passes)
    {
        var p = new List<Vector2>(line);
        for (int pass = 0; pass < passes; pass++)
            for (int k = 1; k < p.Count - 1; k++)
            {
                var to = (p[k - 1] + p[k] * 2f + p[k + 1]) * 0.25f;
                if (ClearLine(p[k - 1], to) && ClearLine(to, p[k + 1])) p[k] = to;
            }
        return p;
    }

    List<Vector2> Pulled(List<Vector2> line)
    {
        var p = new List<Vector2> { line[0] };
        int at = 0;
        while (at < line.Count - 1)
        {
            int next = at + 1;
            for (int k = Mathf.Min(line.Count - 1, at + PullsOver); k > next; k--)
                if (ClearLine(line[at], line[k])) next = k;
            p.Add(line[next]);
            at = next;
        }
        return p;
    }

    static List<Vector2> Every(List<Vector2> line, float step)
    {
        var p = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.RoundToInt((line[k] - line[k - 1]).magnitude / step));
            for (int i = 1; i <= parts; i++) p.Add(i == parts ? line[k] : Vector2.Lerp(line[k - 1], line[k], i / (float)parts));
        }
        return p;
    }
}
