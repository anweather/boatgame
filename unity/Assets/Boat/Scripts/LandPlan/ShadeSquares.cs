using System.Collections.Generic;
using UnityEngine;

// What stands many at a time and throws a shade, kept apart from what is seen of it (#1647, ForestStand): each kind in squares of its own with a box round them, so that the sun's four squares of shadow are each handed only what reaches them, and a tree behind the eye is not drawn for its shadow's sake. Handed as one list with the whole island for its box, every tree within reach went into all four, and into the picture. The squares near the eye are looked for again only once it has gone LooksPast.
public sealed class ShadeSquares
{
    public const float Across = 24f, LooksPast = 2f;

    public sealed class One
    {
        public int kind;
        public Vector3 lo, hi;
        public readonly List<Matrix4x4> places = new();
    }

    readonly Dictionary<(int, int, int), One> known = new();
    Vector3 looked;
    float reached = -1f;

    public List<One> All { get; } = new();
    public List<One> Near { get; } = new();

    public void Add(int kind, Matrix4x4 place, Vector3 lo, Vector3 hi)
    {
        var key = (Mathf.FloorToInt(place.m03 / Across), Mathf.FloorToInt(place.m23 / Across), kind);
        if (!known.TryGetValue(key, out var one))
        {
            known[key] = one = new One { kind = kind, lo = lo, hi = hi };
            All.Add(one);
        }
        one.places.Add(place);
        one.lo = Vector3.Min(one.lo, lo);
        one.hi = Vector3.Max(one.hi, hi);
    }

    public void Look(Vector3 eye, float reach)
    {
        if (reach == reached && (eye - looked).sqrMagnitude < LooksPast * LooksPast) return;
        (looked, reached) = (eye, reach);
        Near.Clear();
        float within = reach + LooksPast;
        foreach (var one in All)
            if ((Vector3.Max(one.lo, Vector3.Min(one.hi, eye)) - eye).sqrMagnitude < within * within) Near.Add(one);
    }
}
