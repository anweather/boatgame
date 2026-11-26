using System.Collections.Generic;
using UnityEngine;

// Streets, ramps and paths cut into an island (D30). A way is found across the ground by the cheapest route, where cost grows hard with any grade steeper than the way allows, so a way up a steep hill winds and switches back the way a path walked for centuries does, and every turn costs, so its switchbacks are long legs and not a saw; the route is rounded into curves, its levels kept to its grade, and it is cut into the ground and banked up where it runs above it, the banks the wider the deeper the cut or the higher the fill. No cut is deeper than 3 m nor fill higher than 2.5 m: where the grade can't be kept the way climbs as steps (counted in `steps`). The sea is never filled.
public enum WayKind
{
    Path,
    Street,
    MainStreet,
    Ramp,
    Bridge,
    Track,
}

public sealed class Way
{
    public const float BankBase = 1.5f, BankPerMetre = 1.2f, WidestBank = 8f;

    public WayKind kind;
    public float halfWidth, grade;
    public int steps;
    public bool laid;
    public readonly List<Vector3> points = new();
    Vector2 min, max;

    public static float HalfWidthOf(WayKind kind) => kind == WayKind.Track ? 0.6f : kind == WayKind.Bridge ? 0.9f : kind == WayKind.MainStreet ? 5f : kind == WayKind.Street ? 3f : kind == WayKind.Ramp ? 2.5f : 1.2f;

    public static float GradeOf(WayKind kind) => kind == WayKind.Track ? 0.4f : kind == WayKind.MainStreet ? 0.08f : kind == WayKind.Street ? 0.12f : kind == WayKind.Ramp ? 0.14f : 0.2f;

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int k = 1; k < points.Count; k++) sum += Flat(points[k] - points[k - 1]).magnitude;
            return sum;
        }
    }

    static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);

    public void Seal()
    {
        min = new Vector2(float.MaxValue, float.MaxValue);
        max = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in points)
        {
            min = Vector2.Min(min, Flat(p));
            max = Vector2.Max(max, Flat(p));
        }
        float margin = halfWidth + 40f;
        min -= new Vector2(margin, margin);
        max += new Vector2(margin, margin);
    }

    public float Nearest(Vector2 p, out float target)
    {
        target = 0f;
        float best = float.MaxValue;
        for (int k = 1; k < points.Count; k++)
        {
            var a = Flat(points[k - 1]);
            var ab = Flat(points[k]) - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            float d = (a + ab * t - p).sqrMagnitude;
            if (d < best)
            {
                best = d;
                target = Mathf.Lerp(points[k - 1].y, points[k].y, t);
            }
        }
        return Mathf.Sqrt(best);
    }

    public bool Near(Vector2 p) => p.x >= min.x && p.y >= min.y && p.x <= max.x && p.y <= max.y;

    public float Apply(Vector2 p, float h)
    {
        if (laid || kind == WayKind.Bridge || h <= 0f || !Near(p)) return h;
        float d = Nearest(p, out float target);
        float bank = Mathf.Min(BankBase + Mathf.Abs(h - target) * BankPerMetre, WidestBank);
        float w = 1f - IslandShape.Edge(halfWidth, halfWidth + bank, d);
        if (w <= 0f) return h;
        float cut = kind == WayKind.Track ? WayFinder.TrackCut : WayFinder.MostCut, fill = kind == WayKind.Track ? WayFinder.TrackCut : WayFinder.MostFill;
        float level = Mathf.Clamp(Mathf.Max(target, IslandShape.LandFloor), h - cut, h + fill);
        return Mathf.Lerp(h, level, w);
    }

    public bool On(Vector2 p) => Near(p) && Nearest(p, out _) <= halfWidth;
}

public static class WayFinder
{
    static float GradeOf(WayKind kind) => Way.GradeOf(kind);

    public const int MostCells = 170;
    public const float MostCut = 3f, MostFill = 2.5f, TrackCut = 0.3f, Wander = 0.6f, MeanderScale = 40f, TurnCost = 30f;
    public const float Lowest = 0.2f, SteepCost = 900f, ClimbCost = 6f;

    static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1, 2, 2, -2, -2, 1, 1, -1, -1 };
    static readonly int[] Dy = { 0, 0, 1, -1, 1, -1, 1, -1, 1, -1, 1, -1, 2, -2, 2, -2 };

    public static Way Find(System.Func<Vector2, float> height, Vector2 from, Vector2 to, WayKind kind, float leastStep = 4f)
    {
        int seed = (int)(from.x * 13f) ^ (int)(to.y * 7f);
        float span = (to - from).magnitude;
        float climb = Mathf.Abs(height(to) - height(from)) / GradeOf(kind);
        float margin = Mathf.Max(Mathf.Max(60f, span * 0.45f), Mathf.Min(climb * 0.35f, 400f));
        var lo = Vector2.Min(from, to) - new Vector2(margin, margin);
        var hi = Vector2.Max(from, to) + new Vector2(margin, margin);
        float step = Mathf.Max(leastStep, Mathf.Max(hi.x - lo.x, hi.y - lo.y) / MostCells);
        int nx = Mathf.CeilToInt((hi.x - lo.x) / step) + 1, ny = Mathf.CeilToInt((hi.y - lo.y) / step) + 1;
        var h = new float[nx * ny];
        for (int j = 0; j < ny; j++)
            for (int i = 0; i < nx; i++) h[j * nx + i] = height(lo + new Vector2(i * step, j * step));
        int Cell(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y - lo.y) / step), 0, ny - 1) * nx + Mathf.Clamp(Mathf.RoundToInt((p.x - lo.x) / step), 0, nx - 1);
        int start = Cell(from), goal = Cell(to);
        float limit = GradeOf(kind);
        var cost = new float[nx * ny];
        var came = new int[nx * ny];
        for (int c = 0; c < cost.Length; c++)
        {
            cost[c] = float.MaxValue;
            came[c] = -1;
        }
        var open = new Heap();
        cost[start] = 0f;
        open.Push(start, 0f);
        int gx = goal % nx, gy = goal / nx;
        while (open.Count > 0)
        {
            int c = open.Pop(out float f);
            if (c == goal) break;
            int cx = c % nx, cy = c / nx;
            if (f - Mathf.Sqrt((cx - gx) * (cx - gx) + (cy - gy) * (cy - gy)) * step > cost[c] + 1e-3f) continue;
            for (int k = 0; k < Dx.Length; k++)
            {
                int x = cx + Dx[k], y = cy + Dy[k];
                if (x < 0 || y < 0 || x >= nx || y >= ny) continue;
                int o = y * nx + x;
                if (h[o] < Lowest && o != goal) continue;
                float len = Mathf.Sqrt(Dx[k] * Dx[k] + Dy[k] * Dy[k]) * step;
                float g = Mathf.Abs(h[o] - h[c]) / len;
                float over = Mathf.Max(0f, g - limit);
                float turn = 0f;
                if (came[c] >= 0)
                {
                    int px = cx - came[c] % nx, py = cy - came[c] / nx;
                    turn = 1f - (px * Dx[k] + py * Dy[k]) / (Mathf.Sqrt(px * px + py * py) * Mathf.Sqrt(Dx[k] * Dx[k] + Dy[k] * Dy[k]));
                }
                float next = cost[c] + len * (1f + ClimbCost * g + SteepCost * over * over + Wander * Meander(seed, (lo.x + x * step) / MeanderScale, (lo.y + y * step) / MeanderScale)) + TurnCost * turn * turn;
                if (next >= cost[o]) continue;
                cost[o] = next;
                came[o] = c;
                open.Push(o, next + Mathf.Sqrt((x - gx) * (x - gx) + (y - gy) * (y - gy)) * step);
            }
        }
        if (came[goal] < 0 && goal != start) return null;
        var route = new List<Vector2>();
        for (int c = goal; c >= 0; c = came[c]) route.Add(lo + new Vector2(c % nx * step, c / nx * step));
        route.Reverse();
        route[0] = from;
        route[route.Count - 1] = to;
        route = Round(Round(route));
        var way = new Way { kind = kind, halfWidth = Way.HalfWidthOf(kind), grade = limit };
        foreach (var p in Resample(route, Mathf.Max(3f, step * 0.75f))) way.points.Add(new Vector3(p.x, height(p), p.y));
        Grade(way);
        way.Seal();
        return way;
    }

    static float Meander(int seed, float x, float y)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float tx = x - ix, ty = y - iy;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        return Mathf.Lerp(Mathf.Lerp(Seeded.Grain(seed, ix, iy), Seeded.Grain(seed, ix + 1, iy), tx), Mathf.Lerp(Seeded.Grain(seed, ix, iy + 1), Seeded.Grain(seed, ix + 1, iy + 1), tx), ty);
    }

    public static Way Along(System.Func<Vector2, float> height, List<Vector2> line, WayKind kind)
    {
        var way = new Way { kind = kind, halfWidth = Way.HalfWidthOf(kind), grade = GradeOf(kind) };
        foreach (var p in Resample(Round(line), 3f)) way.points.Add(new Vector3(p.x, height(p), p.y));
        Grade(way);
        way.Seal();
        return way;
    }

    public static Way Span(Vector2 a, float aHeight, Vector2 b, float bHeight, float sag)
    {
        var way = new Way { kind = WayKind.Bridge, halfWidth = Way.HalfWidthOf(WayKind.Bridge), grade = 1f };
        int n = Mathf.Max(2, Mathf.CeilToInt((b - a).magnitude / 2f));
        for (int k = 0; k <= n; k++)
        {
            float t = k / (float)n;
            var p = Vector2.Lerp(a, b, t);
            way.points.Add(new Vector3(p.x, Mathf.Lerp(aHeight, bHeight, t) - sag * 4f * t * (1f - t), p.y));
        }
        way.Seal();
        return way;
    }

    static List<Vector2> Round(List<Vector2> line)
    {
        if (line.Count < 3) return line;
        var r = new List<Vector2> { line[0] };
        for (int k = 0; k < line.Count - 1; k++)
        {
            r.Add(Vector2.Lerp(line[k], line[k + 1], 0.25f));
            r.Add(Vector2.Lerp(line[k], line[k + 1], 0.75f));
        }
        r.Add(line[line.Count - 1]);
        return r;
    }

    static List<Vector2> Resample(List<Vector2> line, float every)
    {
        var r = new List<Vector2> { line[0] };
        float carry = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            var ab = line[k] - a;
            float len = ab.magnitude;
            float t = every - carry;
            while (t < len)
            {
                r.Add(a + ab * (t / len));
                t += every;
            }
            carry = len - (t - every);
        }
        if ((r[r.Count - 1] - line[line.Count - 1]).magnitude > every * 0.3f) r.Add(line[line.Count - 1]);
        return r;
    }

    static void Grade(Way way)
    {
        var p = way.points;
        int n = p.Count;
        var y = new float[n];
        for (int k = 0; k < n; k++) y[k] = p[k].y;
        for (int pass = 0; pass < 4; pass++)
        {
            var s = (float[])y.Clone();
            for (int k = 1; k < n - 1; k++) s[k] = (y[k - 1] + 2f * y[k] + y[k + 1]) * 0.25f;
            y = s;
            y[0] = p[0].y;
            y[n - 1] = p[n - 1].y;
            for (int k = 1; k < n - 1; k++)
            {
                float most = way.grade * Mathf.Sqrt((p[k].x - p[k - 1].x) * (p[k].x - p[k - 1].x) + (p[k].z - p[k - 1].z) * (p[k].z - p[k - 1].z));
                y[k] = Mathf.Clamp(y[k], y[k - 1] - most, y[k - 1] + most);
            }
            for (int k = n - 2; k >= 1; k--)
            {
                float most = way.grade * Mathf.Sqrt((p[k].x - p[k + 1].x) * (p[k].x - p[k + 1].x) + (p[k].z - p[k + 1].z) * (p[k].z - p[k + 1].z));
                y[k] = Mathf.Clamp(y[k], y[k + 1] - most, y[k + 1] + most);
            }
        }
        way.steps = 0;
        for (int k = 0; k < n; k++)
        {
            float ground = p[k].y, kept = Mathf.Clamp(y[k], ground - MostCut, ground + MostFill);
            if (kept != y[k]) way.steps++;
            p[k] = new Vector3(p[k].x, Mathf.Max(kept, IslandShape.LandFloor), p[k].z);
        }
    }

    public sealed class Heap
    {
        readonly List<(int c, float f)> items = new();

        public int Count => items.Count;

        public void Push(int c, float f)
        {
            items.Add((c, f));
            int k = items.Count - 1;
            while (k > 0)
            {
                int up = (k - 1) / 2;
                if (items[up].f <= items[k].f) break;
                (items[up], items[k]) = (items[k], items[up]);
                k = up;
            }
        }

        public int Pop(out float f)
        {
            var top = items[0];
            f = top.f;
            items[0] = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);
            int k = 0;
            while (true)
            {
                int l = k * 2 + 1, r = l + 1, m = k;
                if (l < items.Count && items[l].f < items[m].f) m = l;
                if (r < items.Count && items[r].f < items[m].f) m = r;
                if (m == k) break;
                (items[m], items[k]) = (items[k], items[m]);
                k = m;
            }
            return top.c;
        }
    }
}
