using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ways and squares of the chalk quarter as plain lines with a level at every point: a way's rank (quay, main street, street, lane, stair, path), its half width, its line drawn as a smooth curve through its hand-laid points; a square as an ellipse on one gently tilted plane. What is near a point is asked of ChalkQuarterPlan, which keeps them in cells.
public enum ChalkRank { Quay, Main, Street, Lane, Stair, Path }

public sealed class ChalkWay
{
    public const int Steps = 6;

    public readonly string name;
    public readonly ChalkRank rank;
    public readonly float half;
    public readonly Vector2[] line;
    public readonly float[] level;
    readonly float[] walked;

    public ChalkWay(string name, ChalkRank rank, float half, params (float x, float z, float level)[] points)
    {
        this.name = name;
        this.rank = rank;
        this.half = half;
        int n = points.Length, all = (n - 1) * Steps + 1;
        line = new Vector2[all];
        level = new float[all];
        for (int k = 0; k < all; k++)
        {
            int i = Mathf.Min(k / Steps, n - 2);
            float t = (k - i * Steps) / (float)Steps;
            var (a, b, c, d) = (points[Mathf.Max(0, i - 1)], points[i], points[i + 1], points[Mathf.Min(n - 1, i + 2)]);
            float Through(float p, float q, float r, float s) => 0.5f * (2f * q + (r - p) * t + (2f * p - 5f * q + 4f * r - s) * t * t + (3f * q - p - 3f * r + s) * t * t * t);
            line[k] = new Vector2(Through(a.x, b.x, c.x, d.x), Through(a.z, b.z, c.z, d.z));
            level[k] = Mathf.Lerp(b.level, c.level, t);
        }
        walked = new float[all];
        for (int i = 1; i < all; i++) walked[i] = walked[i - 1] + Vector2.Distance(line[i - 1], line[i]);
    }

    public float Length => walked[^1];

    public (Vector2 at, Vector2 along, float level) At(float s)
    {
        s = Mathf.Clamp(s, 0f, Length);
        int i = 1;
        while (i < line.Length - 1 && walked[i] < s) i++;
        float t = (s - walked[i - 1]) / Mathf.Max(1e-4f, walked[i] - walked[i - 1]);
        return (Vector2.Lerp(line[i - 1], line[i], t), (line[Mathf.Min(line.Length - 1, i + 1)] - line[Mathf.Max(0, i - 2)]).normalized, Mathf.Lerp(level[i - 1], level[i], t));
    }

    public float Off(int i, Vector2 p, out float t)
    {
        var ab = line[i] - line[i - 1];
        t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
        return Vector2.Distance(p, line[i - 1] + ab * t);
    }

    public float Nearest(Vector2 p, out float s)
    {
        float best = float.MaxValue;
        s = 0f;
        for (int i = 1; i < line.Length; i++)
        {
            float d = Off(i, p, out float t);
            if (d >= best) continue;
            best = d;
            s = walked[i - 1] + t * (walked[i] - walked[i - 1]);
        }
        return best;
    }

    public float Steepest => Enumerable.Range(1, line.Length - 1).Max(i => Mathf.Abs(level[i] - level[i - 1]) / Mathf.Max(1e-3f, Vector2.Distance(line[i], line[i - 1])));
}

public sealed class ChalkSquare
{
    public readonly string name;
    public readonly Vector2 at, reach, grade;
    public readonly float level;

    public ChalkSquare(string name, Vector2 at, Vector2 reach, float level, Vector2 grade)
    {
        this.name = name;
        this.at = at;
        this.reach = reach;
        this.level = level;
        this.grade = grade;
    }

    public float Level(Vector2 p) => level + Vector2.Dot(p - at, grade);

    public float Off(Vector2 p)
    {
        var d = new Vector2((p.x - at.x) / reach.x, (p.y - at.y) / reach.y);
        return (d.magnitude - 1f) * Mathf.Min(reach.x, reach.y);
    }

    public Vector2 Edge(float degrees, float past = 0f)
    {
        float a = degrees * Mathf.Deg2Rad;
        var w = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        return at + w * (1f / new Vector2(w.x / reach.x, w.y / reach.y).magnitude + past);
    }

    public Vector2[] Ring(float shrink = 0f) => Enumerable.Range(0, 25).Select(i => Edge(i * 15f, -shrink)).ToArray();
}
