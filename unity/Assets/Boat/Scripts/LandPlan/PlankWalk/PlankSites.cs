// Which cliffs a plank walk can lie on (brief 700), asked of the land's heights alone: the line where the ground stands at the walk's height is followed round an island, and a stretch of it serves where the rock goes on up behind, where deep water lies so close under it that whoever falls clears the rock, and where it runs on without a break for the walk's whole length. How close the water must lie is handed in, so that one can also ask what an island nearly has.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlankSite
{
    public List<Vector2> line;
    public float length, high, reach, rises;
}

public static class PlankSites
{
    public const float Every = 2f, Rises = 6f, Behind = 14f, Deep = -3f, Least = 60f, Runs = 16f, TurnsMost = 24f;

    static float Far(Func<Vector2, float> height, Vector2 at, Vector2 out_, float most)
    {
        for (float d = 1f; d <= most; d += 1f)
            if (height(at + out_ * d) < Deep) return d;
        return float.MaxValue;
    }

    static Vector2 Downhill(Func<Vector2, float> height, Vector2 p)
    {
        const float e = 1.5f;
        var g = new Vector2(height(p - new Vector2(e, 0f)) - height(p + new Vector2(e, 0f)), height(p - new Vector2(0f, e)) - height(p + new Vector2(0f, e)));
        return g.magnitude < 1e-4f ? Vector2.zero : g.normalized;
    }

    static bool OnTo(Func<Vector2, float> height, ref Vector2 p, float high)
    {
        var way = Downhill(height, p);
        if (way == Vector2.zero) return false;
        float at = height(p), step = at > high ? 1f : -1f;
        for (int k = 0; k < 8 && (height(p) - high) * step > 0f; k++) p += way * step;
        Vector2 a = p - way * step, b = p;
        for (int k = 0; k < 6; k++)
        {
            var m = (a + b) * 0.5f;
            if ((height(m) - high) * step > 0f) a = m;
            else b = m;
        }
        p = (a + b) * 0.5f;
        return (height(a) - high) * step > 0f && (height(b) - high) * step <= 0f;
    }

    static bool Serves(Func<Vector2, float> height, Vector2 p, float high, float reach, out float far)
    {
        var way = Downhill(height, p);
        far = Far(height, p, way, reach);
        return far <= reach && height(p - way * Behind) > high + Rises;
    }

    public static List<PlankSite> Of(Func<Vector2, float> height, float half, float high, float reach, float least = Least)
    {
        var found = new List<PlankSite>();
        var been = new HashSet<(int, int)>();
        for (float z = -half; z < half; z += 6f)
            for (float x = -half; x < half; x += 6f)
            {
                var p = new Vector2(x, z);
                float here = height(p);
                if (here < high || height(p + new Vector2(6f, 0f)) >= high && height(p - new Vector2(6f, 0f)) >= high && height(p + new Vector2(0f, 6f)) >= high && height(p - new Vector2(0f, 6f)) >= high) continue;
                if (!OnTo(height, ref p, high) || !been.Add(Key(p)) || !Serves(height, p, high, reach, out _)) continue;
                var line = Followed(height, p, high, reach, been, 1f);
                line.Reverse();
                line.Add(p);
                line.AddRange(Followed(height, p, high, reach, been, -1f));
                float length = (line.Count - 1) * Every;
                if (length >= least) found.Add(Told(height, line, high, reach, length));
            }
        found.Sort((a, b) => b.length.CompareTo(a.length));
        return found;
    }

    static (int, int) Key(Vector2 p) => (Mathf.FloorToInt(p.x / 4f), Mathf.FloorToInt(p.y / 4f));

    static List<Vector2> Followed(Func<Vector2, float> height, Vector2 p, float high, float reach, HashSet<(int, int)> been, float side)
    {
        var all = new List<Vector2>();
        var before = Vector2.zero;
        for (int k = 0; k < 400; k++)
        {
            var way = Downhill(height, p);
            var on = new Vector2(-way.y, way.x) * side;
            if (before != Vector2.zero && Vector2.Dot(on, before) < 0.2f) return all;
            before = on;
            p += on * Every;
            if (!OnTo(height, ref p, high) || !Serves(height, p, high, reach, out _)) return all;
            if (!been.Add(Key(p)) && all.Count > 8 && k > 12 && been.Contains(Key(p + on * 4f))) return all;
            all.Add(p);
        }
        return all;
    }

    static PlankSite Told(Func<Vector2, float> height, List<Vector2> line, float high, float reach, float length)
    {
        float sum = 0f, rises = float.MaxValue;
        foreach (var p in line)
        {
            var way = Downhill(height, p);
            sum += Far(height, p, way, reach);
            rises = Mathf.Min(rises, height(p - way * Behind) - high);
        }
        return new PlankSite { line = line, length = length, high = high, reach = sum / line.Count, rises = rises };
    }

    static List<Vector2> Smoothed(List<Vector2> line, int wide)
    {
        var all = new List<Vector2>();
        for (int k = 0; k < line.Count; k++)
        {
            int w = Mathf.Min(wide, Mathf.Min(k, line.Count - 1 - k));
            var sum = Vector2.zero;
            for (int j = -w; j <= w; j++) sum += line[k + j];
            all.Add(sum / (2 * w + 1));
        }
        return all;
    }

    public static List<List<Vector2>> Stretches(PlankSite site, float length, int apart = 0)
    {
        var line = Smoothed(Smoothed(site.line, 3), 2);
        int n = Mathf.CeilToInt((length + 2f * Runs) / Every);
        var all = new List<(float worth, int from)>();
        for (int from = 0; from + n < line.Count; from += 2)
            if (Worth(line, from, n, out float worth)) all.Add((worth, from));
        all.Sort((a, b) => a.worth.CompareTo(b.worth));
        var taken = new List<int>();
        var best = new List<List<Vector2>>();
        foreach (var (_, from) in all)
        {
            if (taken.Exists(k => Mathf.Abs(k - from) < (apart > 0 ? apart : n / 2))) continue;
            taken.Add(from);
            best.Add(line.GetRange(from, n + 1));
        }
        return best;
    }

    static bool Worth(List<Vector2> line, int from, int n, out float worth)
    {
        float sharpest = 0f, whole = 0f;
        for (int k = from + 1; k < from + n; k++)
        {
            float turn = Vector2.Angle(line[k + 1] - line[k], line[k] - line[k - 1]);
            sharpest = Mathf.Max(sharpest, turn);
            whole += turn;
        }
        float corner = Vector2.Angle(line[from + n] - line[from + n - 4], line[from + 4] - line[from]);
        worth = sharpest + 0.05f * whole - 0.15f * Mathf.Min(corner, 80f);
        return sharpest <= TurnsMost;
    }

    public static List<Vector2> Onto(List<Vector2> points, bool seaOnTheLeft, Func<PlankLine, IPlankRock> rock, float high)
    {
        var line = new PlankLine(0f, points, seaOnTheLeft);
        var stone = rock(line);
        int n = Mathf.FloorToInt(line.To / Every);
        var off = new float[n + 1];
        for (int k = 0; k <= n; k++) off[k] = Mathf.Max(stone.Face(k * Every, high + 0.3f), stone.Face(k * Every, high + 1.4f));
        var all = new List<Vector2>();
        for (int k = 0; k <= n; k++)
        {
            float sum = 0f, share = 0f;
            for (int j = -3; j <= 3; j++)
            {
                sum += (4 - Mathf.Abs(j)) * off[Mathf.Clamp(k + j, 0, n)];
                share += 4 - Mathf.Abs(j);
            }
            all.Add(line.At(k * Every) + line.Seaward(k * Every) * (sum / share));
        }
        return Smoothed(all, 2);
    }
}

public sealed class PlankHeightRock : IPlankRock
{
    public const float Looks = 14f, Fine = 0.5f;

    readonly PlankLine line;
    readonly Func<Vector2, float> height;

    public PlankHeightRock(PlankLine line, Func<Vector2, float> height) => (this.line, this.height) = (line, height);

    public float Face(float along, float up)
    {
        Vector2 at = line.At(along), way = line.Seaward(along);
        float off = Looks;
        while (off > -Looks && height(at + way * off) < up) off -= Fine;
        float a = height(at + way * off), b = height(at + way * (off + Fine));
        return off + Fine * Mathf.Clamp01((a - up) / Mathf.Max(a - b, 0.001f));
    }
}
