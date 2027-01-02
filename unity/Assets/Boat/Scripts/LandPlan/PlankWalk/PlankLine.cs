// The line a plank walk follows (brief 700): a smooth line along a cliff on the map, the sea always on the same side of it, and the rock told by how far it stands out from that line at each metre along and each height. Everything of the walk is laid in those three numbers, along, up and out, so that it can go round a corner and lie on any cliff.
using System.Collections.Generic;
using UnityEngine;

public interface IPlankRock
{
    float Face(float along, float up);
}

public interface IWholeRock : IPlankRock
{
    float Gone(float along, float up, float half, float high, float deep);
}

public sealed class PlankLine
{
    public const float Every = 0.5f;

    public readonly float from;
    public readonly Vector2[] at, seaward;

    public PlankLine(float from, List<Vector2> points, bool seaOnTheLeft = true)
    {
        this.from = from;
        at = Even(points);
        seaward = new Vector2[at.Length];
        for (int k = 0; k < at.Length; k++)
        {
            var way = (at[Mathf.Min(k + 1, at.Length - 1)] - at[Mathf.Max(k - 1, 0)]).normalized;
            seaward[k] = seaOnTheLeft ? new Vector2(-way.y, way.x) : new Vector2(way.y, -way.x);
        }
    }

    public float To => from + (at.Length - 1) * Every;

    static Vector2[] Even(List<Vector2> points)
    {
        var all = new List<Vector2> { points[0] };
        float left = Every;
        for (int k = 1; k < points.Count; k++)
        {
            Vector2 a = points[k - 1], b = points[k];
            float far = (b - a).magnitude, gone = 0f;
            while (far - gone >= left)
            {
                gone += left;
                all.Add(Vector2.Lerp(a, b, gone / far));
                left = Every;
            }
            left -= far - gone;
        }
        return all.ToArray();
    }

    int Before(float along, out float share)
    {
        float k = Mathf.Clamp((along - from) / Every, 0f, at.Length - 1.001f);
        int i = Mathf.FloorToInt(k);
        share = k - i;
        return i;
    }

    public Vector2 At(float along)
    {
        int i = Before(along, out float share);
        return Vector2.Lerp(at[i], at[i + 1], share);
    }

    public Vector2 Seaward(float along)
    {
        int i = Before(along, out float share);
        return Vector2.Lerp(seaward[i], seaward[i + 1], share).normalized;
    }

    public Vector3 Place(float along, float up, float off)
    {
        Vector2 p = At(along) + Seaward(along) * off;
        return new Vector3(p.x, up, p.y);
    }

    public Vector3 Out(float along)
    {
        var o = Seaward(along);
        return new Vector3(o.x, 0f, o.y);
    }

    public Vector3 Onward(float along) => (Place(along + 0.25f, 0f, 0f) - Place(along - 0.25f, 0f, 0f)).normalized;

    public float Turns(float along, float over)
    {
        Vector2 a = Seaward(along - over * 0.5f), b = Seaward(along + over * 0.5f), way = At(along + 0.5f) - At(along - 0.5f);
        return Mathf.Asin(Mathf.Clamp(a.x * b.y - a.y * b.x, -1f, 1f)) * (a.x * way.y - a.y * way.x > 0f ? 1f : -1f);
    }

    public Vector2 Near(Vector3 p)
    {
        var q = new Vector2(p.x, p.z);
        int best = 0;
        float least = float.MaxValue;
        for (int k = 0; k < at.Length; k++)
        {
            float d = (at[k] - q).sqrMagnitude;
            if (d < least) (least, best) = (d, k);
        }
        int a = Mathf.Clamp(best - 1, 0, at.Length - 3);
        float along = from + best * Every;
        least = float.MaxValue;
        for (int k = a; k < a + 2; k++)
        {
            Vector2 way = at[k + 1] - at[k];
            float t = Mathf.Clamp01(Vector2.Dot(q - at[k], way) / way.sqrMagnitude), d = (at[k] + way * t - q).sqrMagnitude;
            if (d < least) (least, along) = (d, from + (k + t) * Every);
        }
        return new Vector2(along, Vector2.Dot(q - At(along), Seaward(along)));
    }
}
