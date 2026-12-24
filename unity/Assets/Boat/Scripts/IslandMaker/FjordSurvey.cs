using System;
using System.Collections.Generic;
using UnityEngine;

// The fjord island measured (C168), for its tests and its tool: its skerries, the least water in its lanes, its inlets' widths, its skyline and the peaks in it, and how far it lies from other islands and lanes.
public static class FjordSurvey
{
    public const float LaneStep = 2f;
    public static readonly Vector2 VillageSlipHead = new(437.5f, 579.5f);

    public static List<(Vector2 at, float area, float off, float along, float across)> Skerries(this FjordIsland f, float step)
    {
        float from = -f.Reach;
        int n = Mathf.CeilToInt(2f * f.Reach / step) + 1;
        var high = new float[n * n];
        var inland = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var q = FjordIsland.SiteMiddle + new Vector2(from + i * step, from + j * step);
                high[j * n + i] = f.OwnSite(q, out float d);
                inland[j * n + i] = d;
            }
        });
        var found = new List<(Vector2, float, float, float, float)>();
        var seen = new bool[n * n];
        for (int k = 0; k < n * n; k++)
        {
            if (seen[k] || high[k] <= 0f) continue;
            var cells = Together(high, seen, n, k);
            if (cells.Exists(c => inland[c] >= 0f)) continue;
            var points = cells.ConvertAll(c => FjordIsland.SiteMiddle + new Vector2(from + c % n * step, from + c / n * step));
            var sum = Vector2.zero;
            foreach (var q in points) sum += q;
            var at = sum / points.Count;
            found.Add((at, points.Count * step * step, -f.Inland(at), Span(points, f.grain) + step, Span(points, new Vector2(f.grain.y, -f.grain.x)) + step));
        }
        return found;
    }

    static List<int> Together(float[] high, bool[] seen, int n, int from)
    {
        var cells = new List<int>();
        var stack = new Stack<int>();
        void Reach(int c)
        {
            if (seen[c] || high[c] <= 0f) return;
            seen[c] = true;
            stack.Push(c);
        }
        Reach(from);
        while (stack.Count > 0)
        {
            int c = stack.Pop(), i = c % n, j = c / n;
            cells.Add(c);
            if (i + 1 < n) Reach(c + 1);
            if (i > 0) Reach(c - 1);
            if (j + 1 < n) Reach(c + n);
            if (j > 0) Reach(c - n);
        }
        return cells;
    }

    static float Span(List<Vector2> points, Vector2 along)
    {
        float least = float.MaxValue, most = float.MinValue;
        foreach (var p in points)
        {
            least = Mathf.Min(least, Vector2.Dot(p, along));
            most = Mathf.Max(most, Vector2.Dot(p, along));
        }
        return most - least;
    }

    public static readonly Vector2 RiverMouth = new(396f, 440f);

    public static float LaneLeast(this FjordIsland f, bool fjord)
    {
        float least = float.MaxValue;
        bool inRiver = false;
        for (int k = 1; k < f.mainLane.Length; k++)
        {
            float len = Vector2.Distance(f.mainLane[k - 1], f.mainLane[k]);
            for (float t = 0f; t <= len; t += LaneStep)
            {
                var q = Vector2.Lerp(f.mainLane[k - 1], f.mainLane[k], t / len);
                if (q.y >= RiverMouth.y) inRiver = true;
                if (inRiver == fjord) continue;
                least = Mathf.Min(least, -f.Height(f.site.ToIsland(q)));
            }
        }
        return least;
    }

    public static bool LandsAtTheSlip(this FjordIsland f) => f.LandsAtTheSlip(out _);

    public static bool LandsAtTheSlip(this FjordIsland f, out Vector2 shore)
    {
        var head = f.site.ToIsland(VillageSlipHead);
        var way = f.site.IslandWay((FjordIsland.VillageSlipFoot - VillageSlipHead).normalized);
        float from = Vector2.Distance(VillageSlipHead, FjordIsland.VillageSlipFoot) + 4f;
        bool lands = IslandCheck.Landable(p => f.Height(head + p), p => FjordCovers.GroundAt(f, head + p), way, from, out var at);
        shore = f.site.ToSite(head + at);
        return lands;
    }

    public static List<(float z, float wide, float west, float east)> InletWidths(this FjordIsland f, float fromZ = -800f, float toZ = 400f, float step = 100f)
    {
        var found = new List<(float, float, float, float)>();
        for (float z = fromZ; z <= toZ; z += step)
        {
            var mid = new Vector2(FjordGround.Along(FjordGround.Axis, z), z);
            var along = new Vector2(FjordGround.Along(FjordGround.Axis, z + 5f), z + 5f) - new Vector2(FjordGround.Along(FjordGround.Axis, z - 5f), z - 5f);
            var across = new Vector2(along.y, -along.x).normalized;
            float H(float d) => f.Height(f.site.ToIsland(mid + across * d));
            float wide = 0f, west = 0f, east = 0f;
            for (float d = 0f; d < 330f && H(-d) < 0f; d += 1f) wide += 1f;
            for (float d = 1f; d < 330f && H(d) < 0f; d += 1f) wide += 1f;
            for (float d = 0f; d < 700f; d += 5f)
            {
                west = Mathf.Max(west, H(-d));
                east = Mathf.Max(east, H(d));
            }
            found.Add((z, wide, west, east));
        }
        return found;
    }

    public const float SkylineEye = 2.6f, PeakLeast = 60f;

    public static float[] Skyline(this FjordIsland f, Vector2 eye, Vector2 toward, float field, int columns, out float[] heights)
    {
        var forward = (toward - eye).normalized;
        var right = new Vector2(forward.y, -forward.x);
        float half = Mathf.Tan(0.5f * field * Mathf.Deg2Rad);
        var angles = new float[columns];
        var tops = new float[columns];
        LowWork.For(0, columns, i =>
        {
            var way = (forward + right * half * (2f * (i + 0.5f) / columns - 1f)).normalized;
            float best = 0f, top = 0f;
            for (float t = 500f; t < 8000f; t += Mathf.Max(4f, t * 0.002f))
            {
                float h = f.Height(eye + way * t);
                if (h <= 0f) continue;
                float a = Mathf.Atan2(h - SkylineEye, t) * Mathf.Rad2Deg;
                if (a > best)
                {
                    best = a;
                    top = h;
                }
            }
            angles[i] = best;
            tops[i] = top;
        });
        heights = tops;
        return angles;
    }

    public static List<(int at, float angle, float height, float stands)> Peaks(float[] angles, float[] heights, float stands)
    {
        var found = new List<(int, float, float, float)>();
        for (int i = 1; i < angles.Length - 1; i++)
        {
            if (heights[i] < PeakLeast || angles[i] < angles[i - 1] || angles[i] < angles[i + 1]) continue;
            float leftCol = angles[i], rightCol = angles[i];
            int l = i - 1;
            for (; l >= 0 && angles[l] <= angles[i]; l--) leftCol = Mathf.Min(leftCol, angles[l]);
            int r = i + 1;
            for (; r < angles.Length && angles[r] <= angles[i]; r++) rightCol = Mathf.Min(rightCol, angles[r]);
            float col = l < 0 ? (r >= angles.Length ? Mathf.Min(leftCol, rightCol) : rightCol) : r >= angles.Length ? leftCol : Mathf.Max(leftCol, rightCol);
            float rise = angles[i] - col;
            if (rise >= stands && (found.Count == 0 || i - found[found.Count - 1].Item1 > 2)) found.Add((i, angles[i], heights[i], rise));
        }
        return found;
    }

    public const float LaneClear = 1000f;

    public static float Clearance(List<PlacedIsland> placed, List<SeaLane> lanes, IEnumerable<(Vector2 centre, float half)> planned, Vector2 at, float reach, out string what)
    {
        float clear = float.MaxValue;
        what = "";
        foreach (var p in placed)
        {
            float c = World.Distance(p.centre, at) - p.recipe.LandReach - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the maker's island {p.key}";
            }
        }
        foreach (var (centre, half) in planned)
        {
            float c = World.Distance(centre, at) - half - reach - IslandLayout.Apart;
            if (c < clear)
            {
                clear = c;
                what = $"the plan's island at ({centre.x:0}, {centre.y:0})";
            }
        }
        foreach (var lane in lanes)
        {
            var a = lane.a;
            var b = World.Near(lane.b, a);
            var near = World.Near(at, a);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(near - a, ab) / Mathf.Max(1f, ab.sqrMagnitude));
            float c = Vector2.Distance(near, a + ab * t) - reach - LaneClear;
            if (c < clear)
            {
                clear = c;
                what = $"the sea lane {lane.from}-{lane.to}";
            }
        }
        return clear;
    }

    public static Vector2[] LaneInIsland(this FjordIsland f)
    {
        var into = new Vector2[f.mainLane.Length];
        for (int k = 0; k < f.mainLane.Length; k++) into[k] = f.site.ToIsland(f.mainLane[k]);
        return into;
    }
}
