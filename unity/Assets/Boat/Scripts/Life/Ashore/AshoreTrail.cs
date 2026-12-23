using System.Collections.Generic;
using UnityEngine;

// The line a herd walks (#246), by distance along it, and its day upon it: where it stops, from what hour till when, and the walks between at its own pace, however long the day is.
public sealed class AshoreTrail
{
    public struct Stop
    {
        public float at, from, till;
    }

    public readonly List<Vector2> points = new();
    readonly List<float> along = new();
    public readonly List<Stop> stops = new();
    public float length;

    public AshoreTrail(List<Vector2> line)
    {
        for (int round = 0; round < 2 && line.Count > 2; round++)
        {
            var cut = new List<Vector2> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                cut.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
                cut.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
            }
            cut.Add(line[line.Count - 1]);
            line = cut;
        }
        foreach (var p in line)
        {
            if (points.Count > 0)
            {
                float step = (p - points[points.Count - 1]).magnitude;
                if (step < 1e-3f) continue;
                length += step;
            }
            points.Add(p);
            along.Add(length);
        }
    }

    public Vector2 At(float s)
    {
        if (points.Count == 1) return points[0];
        s = Mathf.Clamp(s, 0f, length);
        int lo = 0, hi = along.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (along[mid] <= s) lo = mid;
            else hi = mid;
        }
        return Vector2.Lerp(points[lo], points[hi], (s - along[lo]) / Mathf.Max(along[hi] - along[lo], 1e-4f));
    }

    public Vector2 Way(float s) => (At(s + 0.6f) - At(s - 0.6f)).normalized;

    public void Day(float begins, float pace, float hourSeconds, params (float at, float till)[] plan)
    {
        stops.Clear();
        float hour = begins, at = plan[plan.Length - 1].at;
        foreach (var (next, till) in plan)
        {
            float walked = Mathf.Abs(next - at) / (pace * hourSeconds);
            stops.Add(new Stop { at = next, from = hour + walked, till = Mathf.Max(hour + walked, till) });
            hour = stops[stops.Count - 1].till;
            at = next;
        }
    }

    public float On(float hour, out float stopped)
    {
        var last = stops[stops.Count - 1];
        if (hour >= last.from || hour + 24f < last.till)
        {
            float now = hour >= last.from ? hour : hour + 24f;
            stopped = Mathf.Min(now - last.from, last.till - now);
            return last.at;
        }
        float before = last.at, left = last.till - 24f;
        foreach (var s in stops)
        {
            if (hour < s.from)
            {
                stopped = 0f;
                return hour <= left ? before : Mathf.Lerp(before, s.at, Mathf.Clamp01((hour - left) / Mathf.Max(s.from - left, 1e-4f)));
            }
            if (hour <= s.till)
            {
                stopped = Mathf.Min(hour - s.from, s.till - hour);
                return s.at;
            }
            before = s.at;
            left = s.till;
        }
        stopped = 0f;
        return before;
    }
}
