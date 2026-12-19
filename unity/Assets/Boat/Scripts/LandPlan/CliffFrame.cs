using System.Collections.Generic;
using UnityEngine;

// A cliff's own frame (C184): a line along the cliff's foot, every half metre a point and the way out to sea from it, so a place is s along the cliff, n out from it (negative into the rock) and its height; a curve round an island's shore or a straight line across a waterfall's step.
public sealed class CliffFrame
{
    public const float Step = 0.5f, Smooth = 6f, Miss = 1f, Far = 1e6f;

    public readonly Vector2[] at, outward;
    public readonly float length;
    readonly Vector2 centre;
    readonly float[] angle;
    readonly bool straight;

    CliffFrame(Vector2[] at, Vector2[] outward, Vector2 centre, bool straight)
    {
        this.at = at;
        this.outward = outward;
        this.centre = centre;
        this.straight = straight;
        length = (at.Length - 1) * Step;
        angle = new float[at.Length];
        if (straight) return;
        float last = 0f;
        for (int i = 0; i < at.Length; i++)
        {
            var d = at[i] - centre;
            float a = Mathf.Atan2(d.y, d.x);
            if (i > 0)
            {
                while (a < last - Mathf.PI) a += 2f * Mathf.PI;
                while (a > last + Mathf.PI) a -= 2f * Mathf.PI;
            }
            angle[i] = a;
            last = a;
        }
    }

    public static CliffFrame Straight(Vector2 from, Vector2 along, Vector2 outward, float length)
    {
        int n = Mathf.CeilToInt(length / Step) + 1;
        var at = new Vector2[n];
        var o = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            at[i] = from + along * (i * Step);
            o[i] = outward;
        }
        return new CliffFrame(at, o, from, true);
    }

    public static CliffFrame Curve(IReadOnlyList<Vector2> line, Vector2 centre)
    {
        var run = new List<float> { 0f };
        for (int i = 1; i < line.Count; i++) run.Add(run[i - 1] + (line[i] - line[i - 1]).magnitude);
        float total = run[run.Count - 1];
        int n = Mathf.FloorToInt(total / Step) + 1;
        var at = new Vector2[n];
        int k = 0;
        for (int i = 0; i < n; i++)
        {
            float s = i * Step;
            while (k < line.Count - 2 && run[k + 1] < s) k++;
            float t = Mathf.Clamp01((s - run[k]) / Mathf.Max(run[k + 1] - run[k], 1e-6f));
            at[i] = Vector2.Lerp(line[k], line[k + 1], t);
        }
        int reach = Mathf.RoundToInt(Smooth / Step);
        var o = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            int r = Mathf.Max(1, Mathf.Min(reach, Mathf.Min(i, n - 1 - i)));
            var tangent = at[Mathf.Min(n - 1, i + r)] - at[Mathf.Max(0, i - r)];
            var normal = new Vector2(tangent.y, -tangent.x).normalized;
            if (Vector2.Dot(normal, at[i] - centre) < 0f) normal = -normal;
            o[i] = normal;
        }
        return new CliffFrame(at, o, centre, false);
    }

    public Vector2 Point(float s)
    {
        float f = s / Step;
        int i = Mathf.Clamp(Mathf.FloorToInt(f), 0, at.Length - 2);
        float t = f - i;
        return at[i] + (at[i + 1] - at[i]) * t;
    }

    public Vector2 Out(float s)
    {
        float f = Mathf.Clamp(s / Step, 0f, at.Length - 1.001f);
        int i = Mathf.FloorToInt(f);
        return Vector2.Lerp(outward[i], outward[i + 1], f - i).normalized;
    }

    public Vector2 Along(float s)
    {
        float a = Mathf.Clamp(s - Step, 0f, length), b = Mathf.Clamp(s + Step, 0f, length);
        return (Point(b) - Point(a)).normalized;
    }

    public Vector2 World(float s, float n) => Point(s) + Out(s) * n;

    public void Frame(Vector2 xz, out float s, out float n)
    {
        if (straight)
        {
            var along = (at[at.Length - 1] - at[0]) / Mathf.Max(length, 1e-6f);
            s = Vector2.Dot(xz - at[0], along);
            n = Vector2.Dot(xz - at[0], outward[0]);
            return;
        }
        var d = xz - centre;
        float a = Mathf.Atan2(d.y, d.x);
        while (a < angle[0] - Mathf.PI) a += 2f * Mathf.PI;
        while (a > angle[0] + Mathf.PI) a -= 2f * Mathf.PI;
        bool rising = angle[angle.Length - 1] > angle[0];
        int lo = 0, hi = angle.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if ((angle[mid] < a) == rising) lo = mid;
            else hi = mid;
        }
        s = lo * Step;
        for (int it = 0; it < 4; it++)
        {
            var p = Point(Mathf.Clamp(s, 0f, length));
            var t = Along(Mathf.Clamp(s, 0f, length));
            float ds = Vector2.Dot(xz - p, t);
            s = Mathf.Clamp(s, 0f, length) + ds;
            if (Mathf.Abs(ds) < 0.01f) break;
        }
        float sc = Mathf.Clamp(s, 0f, length);
        n = Vector2.Dot(xz - Point(sc), Out(sc));
        if ((World(sc, n) - xz).sqrMagnitude > Miss * Miss) s = -Far;
    }
}
