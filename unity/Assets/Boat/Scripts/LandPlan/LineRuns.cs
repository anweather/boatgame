using System;
using System.Collections.Generic;
using UnityEngine;

// A line of points cut into runs of segments, each with the box it lies in, so a search for the nearest place on the line leaves out the runs that lie too far off to hold it: Away gives how far off each run's box is, always a little less than the truth (Slack), so what is left out could not have changed the answer. Segment i runs from point i - 1 to point i.
public sealed class LineRuns
{
    public const int Segments = 12;
    public const float Slack = 0.05f;

    readonly int points;
    readonly Vector2[] low, high;

    public LineRuns(List<Vector2> line)
    {
        points = line.Count;
        int count = Mathf.Max(0, (points - 1 + Segments - 1) / Segments);
        low = new Vector2[count];
        high = new Vector2[count];
        for (int run = 0; run < count; run++)
        {
            var lo = line[From(run) - 1];
            var hi = lo;
            for (int i = From(run); i < To(run); i++)
            {
                lo = Vector2.Min(lo, line[i]);
                hi = Vector2.Max(hi, line[i]);
            }
            low[run] = lo;
            high[run] = hi;
        }
    }

    public static LineRuns Kept(ref LineRuns kept, List<Vector2> line)
    {
        var runs = kept;
        if (runs == null || runs.points != line.Count) kept = runs = new LineRuns(line);
        return runs;
    }

    public int Count => low.Length;

    public int From(int run) => run * Segments + 1;

    public int To(int run) => Mathf.Min(points, (run + 1) * Segments + 1);

    public int Away(Vector2 p, Span<float> away)
    {
        int nearest = 0;
        for (int run = 0; run < low.Length; run++)
        {
            float x = Mathf.Max(0f, Mathf.Max(low[run].x - p.x, p.x - high[run].x));
            float y = Mathf.Max(0f, Mathf.Max(low[run].y - p.y, p.y - high[run].y));
            away[run] = Mathf.Sqrt(x * x + y * y) * 0.999f - Slack;
            if (away[run] < away[nearest]) nearest = run;
        }
        return nearest;
    }
}
