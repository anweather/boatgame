// What a river's land is told besides its course (#1756): its still waters (a spring, a pool under a fall, a lake), each a round with its own shelf and shore; its walls of rock; where it has filled its valley from; and what is told back of a place.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverStill
{
    public enum Kind { Spring, UnderAFall, Lake }

    public string name;
    public Kind kind;
    public Vector2 at, half, lip, falls;
    public float level, deep, shelf, ragged, brim;
    public int seed;

    public float Out(Vector2 p)
    {
        var d = p - at;
        float u = d.x / half.x, v = d.y / half.y, r = Mathf.Sqrt(u * u + v * v), least = Mathf.Min(half.x, half.y);
        float wide = r > 1e-4f ? d.magnitude / r : least;
        return (r - 1f) * wide + ragged * (RiverNoise.At(seed, p.x / (least * 0.42f), p.y / (least * 0.42f)) + 0.5f * RiverNoise.At(seed + 1, p.x / (least * 0.17f), p.y / (least * 0.17f)));
    }

    public bool Behind(Vector2 p)
    {
        if (kind != Kind.UnderAFall) return false;
        var off = p - lip;
        return Vector2.Dot(off, falls) < 0.1f && Mathf.Abs(off.x * falls.y - off.y * falls.x) < brim;
    }

    public float Deep(float outside)
    {
        float into = Mathf.Max(-outside, 0f), all = Mathf.Min(half.x, half.y) * 0.85f;
        return into * shelf + Mathf.Max(deep - all * shelf, 0f) * RiverNoise.Ease(0.12f, 0.95f, into / all);
    }

    public float Rise(float outside) => kind == Kind.Lake ? outside * 0.09f + Mathf.Max(outside - 5f, 0f) * 0.25f : kind == Kind.Spring ? outside * 0.22f + Mathf.Max(outside - 2.5f, 0f) * 0.5f : Mathf.Min(outside, 1.9f) * 0.28f + Mathf.Max(outside - 1.9f, 0f) * 3.2f;
}

public sealed class RiverWall
{
    public readonly List<Vector2> line = new();
    public float foot, blocks = 1f, leans = 1f, hollowWide = 0.1f, hollowHigh = 0.1f, hollowDeep;
    public Func<Vector2, float> top, under, footAt;
    public Vector2 hollow, sprayFrom;
    public float sprayTo, sprayWide, gateHalf;
    public Vector2 gateWay;
    public int seed;
    public GreatFall great;
    public bool crag, inTheCliffs, broken, ledge;
    public Vector3 stone;
    public RiverStrike strike;
}

public enum RiverClad { North, Warm, Bare, Caps, Iron, Crystal, Ash }

public struct RiverSource
{
    public Vector2 at;
    public float high, slope;
}

public struct RiverSpot
{
    public int course;
    public float along, aside;
    public RiverStep step;
}

public struct RiverHere
{
    public float ground, level, gravel, coarse, mud, sand, quick, still, bare, along, aside, face, beyond, stepped;
    public Vector2 way;
    public bool near;

    public float Deep => level - ground;
}
