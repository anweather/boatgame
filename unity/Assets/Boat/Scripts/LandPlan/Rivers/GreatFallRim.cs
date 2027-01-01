// The rim a great fall comes over (634), seen from above: a bent lip in the middle and the two walls of the gorge the water has left behind it as it went back, one line in the fall's own metres (x across, to the river's left; z the way the water goes, nought at the lip). Every place near it is told by how far along the line it lies and how far out from it. How deep the soft rock is eaten out under each part of it is told here too. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class GreatFallRim
{
    public const float Every = 0.5f, Reach = 14f, DeepUnder = 5.4f, LeastUnder = 0.5f, Ends = 3f;

    static readonly Vector2[] Right = { new(-18.2f, 24f), new(-18.9f, 17f), new(-17.8f, 11f), new(-15.6f, 5f), new(-11.6f, 1.2f) };
    static readonly Vector2[] Left = { new(11.4f, -3.4f), new(15.8f, -0.4f), new(18.4f, 6f), new(18.6f, 14f), new(17f, 23f), new(18.4f, 31f) };

    public readonly List<Vector2> at = new(), outs = new();
    public readonly float[] under;
    readonly float half;

    public const float Before = 16f;

    public readonly float wide, tallRight, tallLeft;

    public bool Inside(float along) => along > Ends && along < Long - Ends;

    public static Vector2 EndOf(float side, out Vector2 on)
    {
        var (last, before) = side < 0f ? (Right[0], Right[1]) : (Left[^1], Left[^2]);
        on = (last - before).normalized;
        return last;
    }

    public float Long => (at.Count - 1) * Every;

    public static float Bow(float x)
    {
        float right = Mathf.Max(x + 1.5f, 0f), left = Mathf.Max(-x - 1.5f, 0f);
        return 1.3f - 0.052f * right * right - 0.03f * left * left + 0.28f * RiverNoise.Along(3301, x / 2.3f);
    }

    public GreatFallRim(float half, IReadOnlyList<Vector2> onRight, IReadOnlyList<Vector2> onLeft, bool shortLeft)
    {
        this.half = half;
        var line = new List<Vector2>(onRight);
        line.Reverse();
        line.AddRange(Right);
        for (float x = -half; x <= half + 0.01f; x += half / 8f) line.Add(new Vector2(x, Bow(x)));
        line.AddRange(Left);
        line.AddRange(onLeft);
        for (int round = 0; round < 2; round++) line = Rounded(line);
        Evened(line);
        foreach (var p in at) wide = Mathf.Max(wide, Mathf.Abs(p.x) + 14f);
        foreach (var p in onRight) tallRight = Mathf.Max(tallRight, p.y + Before);
        foreach (var p in onLeft) tallLeft = Mathf.Max(tallLeft, p.y + (shortLeft ? Before : 2f));
        for (int k = 0; k < at.Count; k++)
        {
            var way = (at[Mathf.Min(k + 2, at.Count - 1)] - at[Mathf.Max(k - 2, 0)]).normalized;
            outs.Add(new Vector2(-way.y, way.x));
        }
        under = new float[at.Count];
        for (int k = 0; k < at.Count; k++)
        {
            float off = Mathf.Max(Mathf.Abs(at[k].x) - half, 0f) + Mathf.Max(at[k].y - 2f, 0f) * 0.8f;
            under[k] = Mathf.Lerp(LeastUnder, DeepUnder + 0.7f * RiverNoise.Along(3302, at[k].x / 4.1f), RiverNoise.Ease(15f, 3.5f, off));
        }
    }

    static List<Vector2> Rounded(List<Vector2> line)
    {
        var next = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            next.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
            next.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
        }
        next.Add(line[line.Count - 1]);
        return next;
    }

    void Evened(List<Vector2> line)
    {
        at.Add(line[0]);
        float left = Every;
        for (int k = 1; k < line.Count; k++)
        {
            float length = (line[k] - line[k - 1]).magnitude, on = 0f;
            while (length - on >= left)
            {
                on += left;
                at.Add(Vector2.Lerp(line[k - 1], line[k], on / length));
                left = Every;
            }
            left -= length - on;
        }
    }

    public bool Near(Vector2 local, out float along, out float beyond)
    {
        (along, beyond) = (0f, 1000f);
        if (Mathf.Abs(local.x) > wide || local.y < -Reach || local.y > (local.x < 0f ? tallRight : tallLeft)) return false;
        float best = float.MaxValue;
        int found = 0;
        for (int k = 0; k < at.Count; k++)
        {
            float d = (at[k] - local).sqrMagnitude;
            if (d < best) (best, found) = (d, k);
        }
        for (int k = Mathf.Max(found - 1, 0); k <= Mathf.Min(found, at.Count - 2); k++)
        {
            Vector2 a = at[k], ab = at[k + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(local - a, ab) / ab.sqrMagnitude), d = (a + ab * t - local).sqrMagnitude;
            if (d > best + 1e-6f) continue;
            (best, along) = (d, (k + t) * Every);
        }
        if (along <= 0f || along >= Long - 1e-3f) return false;
        beyond = Mathf.Sqrt(best) * (Vector2.Dot(local - Point(along), Out(along)) < 0f ? -1f : 1f);
        return true;
    }

    float On(float along, out int k)
    {
        float f = Mathf.Clamp(along / Every, 0f, at.Count - 1.001f);
        k = (int)f;
        return f - k;
    }

    public Vector2 Point(float along)
    {
        float t = On(along, out int k);
        return Vector2.Lerp(at[k], at[k + 1], t);
    }

    public Vector2 Out(float along)
    {
        float t = On(along, out int k);
        return Vector2.Lerp(outs[k], outs[k + 1], t).normalized;
    }

    public float Under(float along)
    {
        float t = On(along, out int k);
        return Mathf.Lerp(under[k], under[k + 1], t);
    }

    public float Wet(float along) => RiverNoise.Ease(half + 7f, half, Mathf.Abs(Point(along).x)) * RiverNoise.Ease(24f, 14f, Point(along).y);
}
