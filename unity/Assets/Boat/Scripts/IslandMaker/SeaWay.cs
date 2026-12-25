using System.Collections.Generic;
using UnityEngine;

// The way a sea lane's ships sail (#1558, D29): straight legs and the arcs between them, each arc round an island's circle, the heading the same where two legs meet; laid by SeaWays from off one city's island to off the other's. A place on it is asked by the metres sailed from its first end, in the world's coordinates run on past the seam (WorldSites wraps what it hands out). Within gives the stretch of it that can lie within a distance of a point.
public readonly struct SeaLeg
{
    public readonly Vector2 from, centre;
    public readonly float bearing, radius, length;
    public readonly int side;

    SeaLeg(Vector2 from, Vector2 centre, float bearing, float radius, float length, int side)
    {
        this.from = from;
        this.centre = centre;
        this.bearing = bearing;
        this.radius = radius;
        this.length = length;
        this.side = side;
    }

    public static SeaLeg Straight(Vector2 from, float bearing, float length) => new SeaLeg(from, from, bearing, 0f, length, 0);

    public static SeaLeg Arc(Vector2 centre, float radius, float fromAngle, float sweep, int side) =>
        new SeaLeg(centre + radius * Toward(fromAngle), centre, fromAngle, radius, radius * sweep, side);

    public bool Turns => side != 0;

    public float Sweep => Turns ? length / radius : 0f;

    public static Vector2 Toward(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

    public Vector2 At(float metres, out Vector2 heading)
    {
        if (!Turns)
        {
            heading = Toward(bearing);
            return from + heading * metres;
        }
        var spoke = Toward(bearing + side * metres / radius);
        heading = side * new Vector2(-spoke.y, spoke.x);
        return centre + spoke * radius;
    }

    public SeaLeg Cut(float start, float end) => Turns
        ? Arc(centre, radius, bearing + side * start / radius, (end - start) / radius, side)
        : Straight(from + Toward(bearing) * start, bearing, end - start);

    public bool Within(Vector2 at, float range, out float first, out float last)
    {
        first = 0f;
        last = length;
        if (Turns) return Mathf.Abs((at - centre).magnitude - radius) <= range;
        var ahead = Toward(bearing);
        var off = at - from;
        float along = Vector2.Dot(off, ahead), across = off.x * ahead.y - off.y * ahead.x, half = range * range - across * across;
        if (half < 0f) return false;
        half = Mathf.Sqrt(half);
        first = Mathf.Max(0f, along - half);
        last = Mathf.Min(length, along + half);
        return first <= last;
    }
}

public sealed class SeaWay
{
    readonly SeaLeg[] legs;
    readonly float[] starts;
    readonly Vector2 origin, low, high;

    public readonly float length, clear;

    public SeaWay(Vector2 origin, List<SeaLeg> legs, float clear)
    {
        this.origin = origin;
        this.clear = clear;
        this.legs = legs.ToArray();
        starts = new float[this.legs.Length];
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = -low;
        for (int i = 0; i < this.legs.Length; i++)
        {
            var leg = this.legs[i];
            starts[i] = length;
            length += leg.length;
            var round = new Vector2(leg.radius, leg.radius);
            low = Vector2.Min(low, leg.centre - round);
            high = Vector2.Max(high, leg.centre + round);
            var end = leg.At(leg.length, out _);
            low = Vector2.Min(low, end);
            high = Vector2.Max(high, end);
        }
    }

    public IReadOnlyList<SeaLeg> Legs => legs;

    public Vector2 Origin => origin;

    public Vector2 Middle => origin + 0.5f * (low + high);

    public int Turns
    {
        get
        {
            int turns = 0;
            foreach (var leg in legs)
                if (leg.Turns) turns++;
            return turns;
        }
    }

    public float TightestTurn
    {
        get
        {
            float tightest = float.PositiveInfinity;
            foreach (var leg in legs)
                if (leg.Turns) tightest = Mathf.Min(tightest, leg.radius);
            return tightest;
        }
    }

    public Vector2 At(float metres, out Vector2 heading)
    {
        metres = Mathf.Clamp(metres, 0f, length);
        int first = 0, last = legs.Length - 1;
        while (first < last)
        {
            int middle = (first + last + 1) / 2;
            if (starts[middle] <= metres) first = middle;
            else last = middle - 1;
        }
        return origin + legs[first].At(Mathf.Min(metres - starts[first], legs[first].length), out heading);
    }

    public bool Within(Vector2 at, float range, out float first, out float last)
    {
        first = float.PositiveInfinity;
        last = float.NegativeInfinity;
        at = World.Near(at, Middle) - origin;
        if (at.x < low.x - range || at.y < low.y - range || at.x > high.x + range || at.y > high.y + range) return false;
        for (int i = 0; i < legs.Length; i++)
        {
            if (!legs[i].Within(at, range, out float from, out float to)) continue;
            first = Mathf.Min(first, starts[i] + from);
            last = Mathf.Max(last, starts[i] + to);
        }
        return first <= last;
    }

    public List<Vector2> Points(float every)
    {
        var points = new List<Vector2>();
        foreach (var leg in legs)
        {
            int parts = leg.Turns ? Mathf.Max(1, Mathf.CeilToInt(leg.length / every)) : 1;
            for (int k = 0; k < parts; k++) points.Add(origin + leg.At(leg.length * k / parts, out _));
        }
        points.Add(At(length, out _));
        return points;
    }
}
