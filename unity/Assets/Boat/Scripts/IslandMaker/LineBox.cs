using System;
using System.Collections.Generic;
using UnityEngine;

// A line's own box, and quick answers from boxes that leave out work without changing any answer: whether a point surely lies further than a reach from the line (Beyond), and, for two lines cut into short runs (CrossingRuns), whether a run surely has no segment that crosses one of the other's, by the least and most each of the crossing's own sums can come to over the run.
public readonly struct LineBox
{
    public const float Slack = 0.05f;

    public readonly Vector2 low, high;

    public LineBox(List<Vector2> line)
    {
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = new Vector2(float.MinValue, float.MinValue);
        for (int i = 0; i < line.Count; i++)
        {
            low = Vector2.Min(low, line[i]);
            high = Vector2.Max(high, line[i]);
        }
    }

    public LineBox(List<Vector3> line)
    {
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = new Vector2(float.MinValue, float.MinValue);
        for (int i = 0; i < line.Count; i++)
        {
            var at = new Vector2(line[i].x, line[i].z);
            low = Vector2.Min(low, at);
            high = Vector2.Max(high, at);
        }
    }

    public bool Beyond(Vector2 p, float reach)
    {
        float r = reach + Slack;
        return p.x < low.x - r || p.y < low.y - r || p.x > high.x + r || p.y > high.y + r;
    }
}

public sealed class CrossingRuns
{
    public const int Segments = 12;
    public const float Slack = 0.05f;

    public readonly Vector2[] line;
    readonly Vector2[] lowAt, highAt, lowWay, highWay;

    public CrossingRuns(List<Vector2> of)
    {
        line = of.ToArray();
        int count = Math.Max(0, (line.Length - 1 + Segments - 1) / Segments);
        lowAt = new Vector2[count];
        highAt = new Vector2[count];
        lowWay = new Vector2[count];
        highWay = new Vector2[count];
        for (int run = 0; run < count; run++)
        {
            lowAt[run] = lowWay[run] = new Vector2(float.MaxValue, float.MaxValue);
            highAt[run] = highWay[run] = new Vector2(float.MinValue, float.MinValue);
            for (int j = From(run); j < To(run); j++)
            {
                var way = line[j] - line[j - 1];
                lowAt[run] = Vector2.Min(lowAt[run], line[j - 1]);
                highAt[run] = Vector2.Max(highAt[run], line[j - 1]);
                lowWay[run] = Vector2.Min(lowWay[run], way);
                highWay[run] = Vector2.Max(highWay[run], way);
            }
        }
    }

    public int Count => lowAt.Length;

    public int From(int run) => run * Segments + 1;

    public int To(int run) => Math.Min(line.Length, (run + 1) * Segments + 1);

    public bool Misses(int run, Vector2 p, Vector2 r)
    {
        Cross(r, r, lowWay[run], highWay[run], out float least, out float most);
        float widest = Math.Max(Math.Abs(least), Math.Abs(most)) + Slack;
        Vector2 low = lowAt[run] - p, high = highAt[run] - p;
        Cross(low, high, r, r, out least, out most);
        if (least > widest || most < -widest) return true;
        Cross(low, high, lowWay[run], highWay[run], out least, out most);
        return least > widest || most < -widest;
    }

    static void Cross(Vector2 lowA, Vector2 highA, Vector2 lowB, Vector2 highB, out float least, out float most)
    {
        Times(lowA.x, highA.x, lowB.y, highB.y, out float leastXy, out float mostXy);
        Times(lowA.y, highA.y, lowB.x, highB.x, out float leastYx, out float mostYx);
        least = leastXy - mostYx;
        most = mostXy - leastYx;
    }

    static void Times(float lowA, float highA, float lowB, float highB, out float least, out float most)
    {
        float a = lowA * lowB, b = lowA * highB, c = highA * lowB, d = highA * highB;
        least = Math.Min(Math.Min(a, b), Math.Min(c, d));
        most = Math.Max(Math.Max(a, b), Math.Max(c, d));
    }
}
