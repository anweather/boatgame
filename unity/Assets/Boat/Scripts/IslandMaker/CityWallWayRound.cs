using System.Collections.Generic;
using UnityEngine;

// The cheapest way for a wall over the ground from one of its ends to the water (C58): searched on a grid of the wall's step that keeps the room of the built ground, the waterfront and the wall's other runs, dear close by the shore, then pulled straight and its last metres turned square onto the water.
internal sealed class CityWallWayRound
{
    public const float PastReach = 150f, PastLongest = 400f, PastFromEnd = 8f, PastRunClear = 1.5f, PastShoreCost = 8f;
    const float Step = CityWalls.Step, Slant = 1.4142f;

    enum Ground
    {
        Free,
        Barred,
        Water,
    }

    readonly CityWallSite site;
    readonly Vector2 end, origin;
    readonly CityWallPoints kept, fronts, runs;
    readonly int n, start;

    public CityWallWayRound(CityWallSite site, CityWallRun run, Vector2 end, List<object> taken)
    {
        this.site = site;
        this.end = end;
        kept = Kept(taken);
        fronts = Fronts();
        runs = Runs(run);
        n = Mathf.CeilToInt(PastReach * 2f / Step) + 1;
        int centre = n / 2;
        start = centre * n + centre;
        origin = end - Vector2.one * (centre * Step);
    }

    public List<Vector2> ToTheWater()
    {
        var ground = new Ground[n * n];
        for (int c = 0; c < ground.Length; c++) ground[c] = GroundAt(At(c));
        var cells = Cheapest(ground, FromWater(ground));
        if (cells == null || cells.Count == 0) return null;
        var way = Pulled(cells);
        TurnedToTheWater(way);
        ToTheEdge(way);
        return way;
    }

    Vector2 At(int c) => origin + new Vector2(c % n, c / n) * Step;

    CityWallPoints Kept(List<object> taken)
    {
        var points = new CityWallPoints();
        foreach (var t in taken)
            foreach (var p in t is CityPlot q ? q.Points(Step) : CityWallOutside.AreaPoints((CityArea)t)) points.Add(new WallPoint(p, site.wall.style.Inner + site.wall.style.clear));
        return points;
    }

    CityWallPoints Fronts()
    {
        var points = new CityWallPoints();
        foreach (var e in site.plan.waterfront)
        {
            foreach (var q in e.line) points.Add(new WallPoint(q, CityWallWater.WaterfrontClear));
            foreach (var q in e.edge) points.Add(new WallPoint(q, CityWallWater.WaterfrontClear));
        }
        points.Add(new WallPoint(site.plan.quay, CityWallWater.WaterfrontClear));
        return points;
    }

    CityWallPoints Runs(CityWallRun self)
    {
        var points = new CityWallPoints();
        foreach (var r in site.wall.runs)
            foreach (var (a, b) in r.Segments())
            {
                float len = (b - a).magnitude;
                for (float t = 0f; t <= len; t += 1f)
                {
                    var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
                    if (r != self || (p - end).sqrMagnitude > PastFromEnd * PastFromEnd) points.Add(new WallPoint(p, PastRunClear));
                }
            }
        return points;
    }

    Ground GroundAt(Vector2 p)
    {
        float h = site.shape.Height(p, out _, out bool lake);
        if (lake) return Ground.Barred;
        if (h < site.sea) return Ground.Water;
        if (site.shape.GroundAt(p) is IslandGround.River or IslandGround.Cliff) return Ground.Barred;
        if (site.built.TooNear(p) || kept.TooNear(p) || fronts.TooNear(p) || runs.TooNear(p)) return Ground.Barred;
        var yard = site.plan.shipyard;
        return yard != null && CityWallOutside.FromPlot(yard, p) < CityWallWater.WaterfrontClear ? Ground.Barred : Ground.Free;
    }

    float[] FromWater(Ground[] ground)
    {
        var water = new float[n * n];
        for (int c = 0; c < water.Length; c++) water[c] = ground[c] == Ground.Water ? 0f : float.MaxValue;
        for (int pass = 0; pass < 2; pass++)
            for (int k = 0; k < n * n; k++)
            {
                int c = pass == 0 ? k : n * n - 1 - k, i = c % n, j = c / n, d = pass == 0 ? -1 : 1;
                foreach (var (di, dj, len) in new[] { (d, 0, 1f), (0, d, 1f), (d, d, Slant), (-d, d, Slant) })
                {
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n || water[b * n + a] == float.MaxValue) continue;
                    water[c] = Mathf.Min(water[c], water[b * n + a] + len * Step);
                }
            }
        return water;
    }

    List<Vector2> Cheapest(Ground[] ground, float[] water)
    {
        var cost = new float[n * n];
        var from = new int[n * n];
        for (int c = 0; c < cost.Length; c++)
        {
            cost[c] = float.MaxValue;
            from[c] = -1;
        }
        cost[start] = 0f;
        var open = new List<(float cost, int cell)> { (0f, start) };
        while (open.Count > 0)
        {
            var (here, c) = Pop(open);
            if (here > cost[c]) continue;
            if (ground[c] == Ground.Water) return Back(from, c);
            if (here > PastLongest) return null;
            foreach (int o in Round(c))
            {
                if (ground[o] == Ground.Barred) continue;
                float step = Step * (o % n != c % n && o / n != c / n ? Slant : 1f) * (water[o] < CityWallWater.ShoreClear ? PastShoreCost : 1f);
                if (here + step >= cost[o]) continue;
                cost[o] = here + step;
                from[o] = c;
                Push(open, (cost[o], o));
            }
        }
        return null;
    }

    IEnumerable<int> Round(int c)
    {
        int i = c % n, j = c / n;
        for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(n - 1, j + 1); b++)
            for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(n - 1, i + 1); a++)
                if (a != i || b != j) yield return b * n + a;
    }

    List<Vector2> Back(int[] from, int goal)
    {
        var cells = new List<Vector2>();
        for (int c = from[goal]; c >= 0 && c != start; c = from[c]) cells.Add(At(c));
        cells.Reverse();
        return cells;
    }

    List<Vector2> Pulled(List<Vector2> cells)
    {
        var pulled = new List<Vector2>();
        var at = end;
        int next = 0;
        while (next < cells.Count)
        {
            int far = next;
            for (int k = cells.Count - 1; k > next; k--)
                if (Free(at, cells[k]))
                {
                    far = k;
                    break;
                }
            at = cells[far];
            pulled.Add(at);
            next = far + 1;
        }
        return pulled;
    }

    bool Free(Vector2 a, Vector2 b)
    {
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += CityWallWater.ShoreStep)
            if (GroundAt(Vector2.Lerp(a, b, len > 0f ? t / len : 0f)) != Ground.Free) return false;
        return true;
    }

    void TurnedToTheWater(List<Vector2> way)
    {
        float near = CityWallShore.ApproachBack * 2f;
        int at = way.FindIndex(p => site.FromWater(p, near) < near);
        if (at < 0) return;
        var bend = way[at];
        float toWater = site.NearestWater(bend, out var head, near);
        var straight = bend + head * Mathf.Max(0f, toWater - CityWallWater.ShoreStep);
        if (!Free(bend, straight)) return;
        way.RemoveRange(at + 1, way.Count - at - 1);
        if ((straight - bend).magnitude > CityWallWater.ShoreStep) way.Add(straight);
    }

    void ToTheEdge(List<Vector2> way)
    {
        var last = way[way.Count - 1];
        var dir = (last - (way.Count > 1 ? way[way.Count - 2] : end)).normalized;
        while (!site.Wet(last + dir * CityWallWater.ShoreStep) && site.FromWater(last, 3f) >= CityWallWater.ShoreStep && GroundAt(last + dir * CityWallWater.ShoreStep) == Ground.Free) last += dir * CityWallWater.ShoreStep;
        way[way.Count - 1] = last;
    }

    static void Push(List<(float cost, int cell)> heap, (float cost, int cell) x)
    {
        heap.Add(x);
        int i = heap.Count - 1;
        while (i > 0)
        {
            int up = (i - 1) / 2;
            if (heap[up].cost <= heap[i].cost) break;
            (heap[up], heap[i]) = (heap[i], heap[up]);
            i = up;
        }
    }

    static (float cost, int cell) Pop(List<(float cost, int cell)> heap)
    {
        var top = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        int i = 0;
        while (true)
        {
            int l = i * 2 + 1, r = l + 1, least = i;
            if (l < heap.Count && heap[l].cost < heap[least].cost) least = l;
            if (r < heap.Count && heap[r].cost < heap[least].cost) least = r;
            if (least == i) break;
            (heap[least], heap[i]) = (heap[i], heap[least]);
            i = least;
        }
        return top;
    }
}
