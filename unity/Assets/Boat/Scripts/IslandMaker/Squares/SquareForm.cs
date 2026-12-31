using System.Collections.Generic;
using UnityEngine;

// The shape of a square that is not round (#1794): its rim, a convex ring of points round its middle; the way it is longest (axis); how its ground lies, level, falling evenly along the axis or in broad treads each a rise lower than the next; and the water in its middle, where it has any. Everybody who asks how far a place is from a square, how high it lies there or where its edge runs in a direction asks here. Made by one of its shapes: Oblong, Wedge, Flight, Basin.
public sealed class SquareForm
{
    public const string Round = "round", OblongShape = "oblong", WedgeShape = "wedge", FlightShape = "flight", BasinShape = "basin", YardShape = "yard";
    public static readonly string[] Shapes = { Round, OblongShape, WedgeShape, FlightShape, BasinShape, YardShape };
    public const float EdgeOfATread = 0.4f, EasesRound = 1.2f;

    public readonly string shape;
    public readonly Vector2 at, axis;
    public readonly List<Vector2> rim = new();
    public float y, fall, rise, tread;
    public float poolLong, poolWide;
    [System.NonSerialized] float[] edges;

    public Vector2 Across => new(axis.y, -axis.x);

    SquareForm(string shape, Vector2 at, Vector2 axis, float y)
    {
        this.shape = shape;
        this.at = at;
        this.axis = axis.sqrMagnitude > 1e-6f ? axis.normalized : Vector2.up;
        this.y = y;
    }

    SquareForm Ringed(params Vector2[] own)
    {
        foreach (var p in own) rim.Add(at + axis * p.y + Across * p.x);
        return this;
    }

    public static SquareForm Oblong(Vector2 at, Vector2 axis, float y, float length, float wide, string shape = OblongShape)
    {
        float l = length * 0.5f, w = wide * 0.5f, cut = Mathf.Min(l, w) * (shape == YardShape ? 0.06f : 0.3f);
        return new SquareForm(shape, at, axis, y).Ringed(new(w, -l + cut), new(w, l - cut), new(w - cut, l), new(-w + cut, l), new(-w, l - cut), new(-w, -l + cut), new(-w + cut, -l), new(w - cut, -l));
    }

    public static SquareForm Wedge(Vector2 at, Vector2 axis, float y, float length, float wide, float narrow, float fall)
    {
        float l = length * 0.5f, w = wide * 0.5f, n = narrow * 0.5f, cut = 2.5f;
        var s = new SquareForm(WedgeShape, at, axis, y).Ringed(new(n, l), new(-n, l), new(-w, -l + cut), new(-w + cut, -l), new(w - cut, -l), new(w, -l + cut));
        s.fall = fall;
        return s;
    }

    public static SquareForm Flight(Vector2 at, Vector2 axis, float y, float length, float wide, float tread, float rise)
    {
        float l = length * 0.5f, w = wide * 0.5f;
        var s = new SquareForm(FlightShape, at, axis, y).Ringed(new(w, -l), new(w * 0.86f, l), new(-w * 0.86f, l), new(-w, -l));
        (s.tread, s.rise) = (tread, rise);
        return s;
    }

    public static SquareForm Basin(Vector2 at, Vector2 axis, float y, float length, float wide, float deck)
    {
        var s = Oblong(at, axis, y, length, wide, BasinShape);
        (s.poolLong, s.poolWide) = (length - deck * 2f, wide - deck * 2f);
        return s;
    }

    public float Along(Vector2 p) => Vector2.Dot(p - at, axis);

    public int TreadOf(Vector2 p) => tread > 0f ? Mathf.RoundToInt(Along(p) / tread) : 0;

    public float YAt(Vector2 p) => y + (tread > 0f ? TreadOf(p) * rise : Along(p) * fall);

    public float RoundIt(Vector2 p, float off) => tread > 0f && off > 0f ? Mathf.Lerp(YAt(p), y + Along(p) / tread * rise, Mathf.Clamp01(off / EasesRound)) : YAt(p);

    public bool OnAnEdge(Vector2 p) => tread > 0f && Mathf.Abs(Along(p) / tread - TreadOf(p)) * tread > tread * 0.5f - EdgeOfATread;

    public bool InTheWater(Vector2 p, float past = 0f) => poolLong > 0f && Mathf.Abs(Along(p)) < poolLong * 0.5f + past && Mathf.Abs(Vector2.Dot(p - at, Across)) < poolWide * 0.5f + past;

    public Vector2 Outward(int edge)
    {
        var way = (rim[(edge + 1) % rim.Count] - rim[edge]).normalized;
        var side = new Vector2(way.y, -way.x);
        return Vector2.Dot(side, rim[edge] - at) < 0f ? -side : side;
    }

    const int PerEdge = 7;

    float[] Edges()
    {
        var made = new float[rim.Count * PerEdge];
        for (int k = 0; k < rim.Count; k++)
        {
            Vector2 a = rim[k], ab = rim[(k + 1) % rim.Count] - a, n = Outward(k);
            int e = k * PerEdge;
            (made[e], made[e + 1], made[e + 2], made[e + 3], made[e + 4], made[e + 5], made[e + 6]) = (a.x, a.y, ab.x, ab.y, Mathf.Max(ab.sqrMagnitude, 1e-6f), n.x, n.y);
        }
        return made;
    }

    public float Off(Vector2 p)
    {
        var e = edges ??= Edges();
        float within = float.MinValue, near = float.MaxValue, x = p.x, y = p.y;
        for (int k = 0; k < e.Length; k += PerEdge)
        {
            float off = (x - e[k]) * e[k + 5] + (y - e[k + 1]) * e[k + 6];
            if (off > within) within = off;
        }
        if (within <= 0f) return within;
        for (int k = 0; k < e.Length; k += PerEdge)
        {
            float ax = e[k], ay = e[k + 1], bx = e[k + 2], by = e[k + 3], t = ((x - ax) * bx + (y - ay) * by) / e[k + 4];
            if (t < 0f) t = 0f;
            else if (t > 1f) t = 1f;
            float dx = ax + bx * t - x, dy = ay + by * t - y, d = dx * dx + dy * dy;
            if (d < near) near = d;
        }
        return Mathf.Sqrt(near);
    }

    public bool Holds(Vector2 p, float inset)
    {
        var e = edges ??= Edges();
        for (int k = 0; k < e.Length; k += PerEdge)
            if ((p.x - e[k]) * e[k + 5] + (p.y - e[k + 1]) * e[k + 6] >= -inset) return false;
        return true;
    }

    public float Reach(Vector2 way, float inset = 0f)
    {
        way = way.sqrMagnitude > 1e-6f ? way.normalized : axis;
        float best = float.MaxValue;
        for (int k = 0; k < rim.Count; k++)
        {
            var n = Outward(k);
            float toward = Vector2.Dot(way, n);
            if (toward > 1e-4f) best = Mathf.Min(best, Mathf.Max(0f, Vector2.Dot(rim[k] - at, n) - inset) / toward);
        }
        return best;
    }

    public float Widest
    {
        get
        {
            float most = 0f;
            foreach (var p in rim) most = Mathf.Max(most, (p - at).magnitude);
            return most;
        }
    }

    public float Within
    {
        get
        {
            float least = float.MaxValue;
            for (int k = 0; k < rim.Count; k++) least = Mathf.Min(least, Vector2.Dot(rim[k] - at, Outward(k)));
            return least;
        }
    }

    public IEnumerable<(Vector2 on, Vector2 outward, float from, float left)> AlongTheRim(float every, float inset = 0f)
    {
        for (int k = 0; k < rim.Count; k++)
        {
            Vector2 a = rim[k], b = rim[(k + 1) % rim.Count], n = Outward(k);
            float far = (b - a).magnitude;
            for (float t = 0f; t <= far; t += every) yield return (Vector2.Lerp(a, b, t / far) - n * inset, n, t, far - t);
        }
    }

    public SquareShelf Shelf()
    {
        var s = new SquareShelf { at = at, y = y, rim = Within };
        for (int k = 0; k < SquareShelf.Bearings; k++) s.widest = Mathf.Max(s.widest, s.reach[k] = Reach(SquareShelf.Way(k)));
        return s;
    }
}
