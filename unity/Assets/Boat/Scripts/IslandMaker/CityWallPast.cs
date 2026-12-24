using System.Collections.Generic;
using UnityEngine;

// A wall's end carried round the outlying homes in its way (C56): the cheapest way over the ground to the water, pulled straight, and the plots it rings taken back inside.
public static class CityWallPast
{
    public const float PastNear = 60f, PastReach = 150f, PastLongest = 400f, PastFromEnd = 8f, PastRunClear = 1.5f, PastShoreCost = 8f;
    public const int PastTakeMost = 4;

    internal static bool NearOutlying(CityWall wall, Vector2 end)
    {
        foreach (var q in wall.outside)
            if ((q.at - end).sqrMagnitude < PastNear * PastNear) return true;
        return false;
    }

    internal static bool PastTheOutlying(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun self, Vector2 end, CityWallPoints hash, float sea, out List<Vector2> way, out List<object> ringed, out List<Vector2> ring)
    {
        var taken = new List<object>();
        way = null;
        ringed = null;
        ring = null;
        for (int pass = 0; pass <= CityWalls.RootPasses; pass++)
        {
            if (!PastOnce(shape, plan, wall, self, end, hash, sea, taken, out way, out ringed, out ring)) return false;
            bool more = false;
            foreach (var t in ringed)
                if (!taken.Contains(t))
                {
                    taken.Add(t);
                    more = true;
                }
            if (!more) return true;
            if (taken.Count > PastTakeMost) return false;
        }
        return false;
    }

    static bool PastOnce(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun self, Vector2 end, CityWallPoints hash, float sea, List<object> taken, out List<Vector2> way, out List<object> ringed, out List<Vector2> ring)
    {
        way = null;
        ringed = new List<object>();
        ring = null;
        var keep = new List<WallPoint>();
        foreach (var t in taken)
            foreach (var p in t is CityPlot q ? q.Points(CityWalls.Step) : CityWallOutside.AreaPoints((CityArea)t)) keep.Add(new WallPoint(p, wall.style.Inner + wall.style.clear));
        var kept = new CityWallPoints(keep);
        var front = new List<WallPoint>();
        foreach (var e in plan.waterfront)
        {
            foreach (var q in e.line) front.Add(new WallPoint(q, CityWallWater.WaterfrontClear));
            foreach (var q in e.edge) front.Add(new WallPoint(q, CityWallWater.WaterfrontClear));
        }
        front.Add(new WallPoint(plan.quay, CityWallWater.WaterfrontClear));
        var fronts = new CityWallPoints(front);
        var lines = new List<WallPoint>();
        foreach (var r in wall.runs)
            foreach (var (a, b) in r.Segments())
            {
                float len = (b - a).magnitude;
                for (float t = 0f; t <= len; t += 1f)
                {
                    var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
                    if (r != self || (p - end).sqrMagnitude > PastFromEnd * PastFromEnd) lines.Add(new WallPoint(p, PastRunClear));
                }
            }
        var runs = new CityWallPoints(lines);
        int Ground(Vector2 p)
        {
            float h = shape.Height(p, out _, out bool lake);
            if (lake) return 1;
            if (h < sea) return 2;
            var g = shape.GroundAt(p);
            if (g == IslandGround.River || g == IslandGround.Cliff) return 1;
            if (hash.TooNear(p) || kept.TooNear(p) || fronts.TooNear(p) || runs.TooNear(p)) return 1;
            if (plan.shipyard != null && CityWallOutside.FromPlot(plan.shipyard, p) < CityWallWater.WaterfrontClear) return 1;
            return 0;
        }
        int n = Mathf.CeilToInt(PastReach * 2f / CityWalls.Step) + 1, centre = n / 2;
        var origin = end - Vector2.one * (centre * CityWalls.Step);
        Vector2 At(int c) => origin + new Vector2(c % n, c / n) * CityWalls.Step;
        var kind = new int[n * n];
        for (int c = 0; c < kind.Length; c++) kind[c] = Ground(At(c));
        var water = new float[n * n];
        for (int c = 0; c < water.Length; c++) water[c] = kind[c] == 2 ? 0f : float.MaxValue;
        for (int pass = 0; pass < 2; pass++)
            for (int k = 0; k < n * n; k++)
            {
                int c = pass == 0 ? k : n * n - 1 - k, i = c % n, j = c / n, d = pass == 0 ? -1 : 1;
                foreach (var (di, dj, len) in new[] { (d, 0, 1f), (0, d, 1f), (d, d, 1.4142f), (-d, d, 1.4142f) })
                {
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n || water[b * n + a] == float.MaxValue) continue;
                    water[c] = Mathf.Min(water[c], water[b * n + a] + len * CityWalls.Step);
                }
            }
        var cost = new float[n * n];
        var from = new int[n * n];
        for (int c = 0; c < cost.Length; c++)
        {
            cost[c] = float.MaxValue;
            from[c] = -1;
        }
        int start = centre * n + centre, goal = -1;
        cost[start] = 0f;
        var open = new List<(float cost, int cell)> { (0f, start) };
        while (open.Count > 0)
        {
            var (here, c) = Pop(open);
            if (here > cost[c]) continue;
            if (kind[c] == 2)
            {
                goal = c;
                break;
            }
            if (here > PastLongest) break;
            int i = c % n, j = c / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int o = b * n + a;
                    if (kind[o] == 1) continue;
                    float step = CityWalls.Step * (di != 0 && dj != 0 ? 1.4142f : 1f) * (water[o] < CityWallWater.ShoreClear ? PastShoreCost : 1f);
                    if (here + step < cost[o])
                    {
                        cost[o] = here + step;
                        from[o] = c;
                        Push(open, (cost[o], o));
                    }
                }
        }
        if (goal < 0) return false;
        var cells = new List<Vector2>();
        for (int c = from[goal]; c >= 0 && c != start; c = from[c]) cells.Add(At(c));
        cells.Reverse();
        if (cells.Count == 0) return false;
        bool Free(Vector2 a, Vector2 b)
        {
            float len = (b - a).magnitude;
            for (float t = 0f; t <= len; t += CityWallWater.ShoreStep)
                if (Ground(Vector2.Lerp(a, b, len > 0f ? t / len : 0f)) != 0) return false;
            return true;
        }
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
        int bendAt = pulled.FindIndex(p => CityWallWater.FromWater(shape, p, sea, CityWallShore.ApproachBack * 2f) < CityWallShore.ApproachBack * 2f);
        if (bendAt >= 0)
        {
            var bend = pulled[bendAt];
            float toWater = CityWallWater.NearestWater(shape, bend, sea, out var head, CityWallShore.ApproachBack * 2f);
            var straight = bend + head * Mathf.Max(0f, toWater - CityWallWater.ShoreStep);
            if (Free(bend, straight))
            {
                pulled.RemoveRange(bendAt + 1, pulled.Count - bendAt - 1);
                if ((straight - bend).magnitude > CityWallWater.ShoreStep) pulled.Add(straight);
            }
        }
        var last = pulled[pulled.Count - 1];
        var dir = (last - (pulled.Count > 1 ? pulled[pulled.Count - 2] : end)).normalized;
        while (!CityWallWater.Wet(shape, last + dir * CityWallWater.ShoreStep, sea) && CityWallWater.FromWater(shape, last, sea, 3f) >= CityWallWater.ShoreStep && Ground(last + dir * CityWallWater.ShoreStep) == 0) last += dir * CityWallWater.ShoreStep;
        pulled[pulled.Count - 1] = last;
        ring = new List<Vector2> { end };
        ring.AddRange(pulled);
        foreach (var q in wall.outside)
            if (InRing(ring, q.at)) ringed.Add(q);
        foreach (var a in wall.outsideAreas)
            if (InRing(ring, a.at)) ringed.Add(a);
        way = pulled;
        return true;
    }

    static bool InRing(List<Vector2> l, Vector2 p)
    {
        bool odd = false;
        for (int i = 0, j = l.Count - 1; i < l.Count; j = i++)
            if ((l[i].y > p.y) != (l[j].y > p.y) && p.x < (l[j].x - l[i].x) * (p.y - l[i].y) / (l[j].y - l[i].y) + l[i].x) odd = !odd;
        return odd;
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
