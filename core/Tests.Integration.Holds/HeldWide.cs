// A wide piece of the world asked twice (brief 601): once whole in coarse columns, for basins, moats and the way out of the water, and once in fine columns a block at a time wherever something stands on its ground, each block lapping over the next by more than any cleft is wide; a wide hollow the coarse look finds is looked at again in fine columns, whole, and only what holds there too is told, and what holds in columns half as wide again: a doorway across the grid is narrower to the wider ones than to a player (brief 619); nor is a place told from which one gets out, standing in that very spot, on any of four settings of the finer columns (679).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HeldWide
{
    public const float Block = 160f, Laps = 24f, CoarseCell = 0.5f;
    const int AtOnce = 3;

    public readonly HeldPlaces whole;
    public readonly List<HeldPlaces.Held> held = new();
    public readonly List<Vector3> through = new();
    public int blocks;

    public HeldWide(HeldPlaces.Asked asked, float fine)
    {
        float cell = Mathf.Max(CoarseCell, fine);
        whole = new HeldPlaces(As(asked, asked.lo, asked.hi, cell, asked.solids, asked.edgeIsFree));
        if (cell <= fine)
        {
            held = whole.Places();
            through = whole.through;
            return;
        }
        var bounds = asked.solids.Select(s => Bounds(s.triangles)).ToList();
        var some = new List<(Vector2 lo, Vector2 hi)>();
        for (float x = asked.lo.x; x < asked.hi.x; x += Block)
            for (float z = asked.lo.y; z < asked.hi.y; z += Block)
            {
                Vector2 lo = new(x - Laps, z - Laps), hi = new(x + Block + Laps, z + Block + Laps);
                if (bounds.Any(b => Meets(b, lo, hi))) some.Add((Vector2.Max(lo, asked.lo), Vector2.Min(hi, asked.hi)));
            }
        bool Sees((Vector2 lo, Vector2 hi) b, Vector3 p) => p.x > b.lo.x + 1f && p.x < b.hi.x - 1f && p.z > b.lo.y + 1f && p.z < b.hi.y - 1f;
        foreach (var h in whole.Places().Where(h => h.hi.x - h.lo.x > Laps || h.hi.z - h.lo.z > Laps || !some.Exists(b => Sees(b, h.at))))
            some.Add((Vector2.Max(new Vector2(h.lo.x, h.lo.z) - Vector2.one * Laps, asked.lo), Vector2.Min(new Vector2(h.hi.x, h.hi.z) + Vector2.one * Laps, asked.hi)));
        blocks = some.Count;
        var found = new List<HeldPlaces.Held>();
        Parallel.ForEach(some, new ParallelOptions { MaxDegreeOfParallelism = AtOnce }, b =>
        {
            var near = asked.solids.Where((_, k) => Meets(bounds[k], b.lo, b.hi)).ToList();
            var close = As(asked, b.lo, b.hi, fine, near, true);
            close.comeTo = whole.ComeTo;
            var h = new HeldPlaces(close);
            var places = h.Places();
            lock (found)
            {
                found.AddRange(places);
                through.AddRange(h.through);
            }
        });
        foreach (var h in found.OrderByDescending(h => h.area))
            if (!held.Exists(o => Meets(o, h))) held.Add(h);
        var sure = new bool[held.Count];
        Parallel.For(0, held.Count, k => sure[k] = HoldsCloserUp(asked, held[k], fine * 0.5f, bounds));
        for (int k = held.Count - 1; k >= 0; k--)
            if (!sure[k]) held.RemoveAt(k);
    }

    const float CloserRound = 6f, Least = 0.25f;
    const int Settings = 4;

    bool HoldsCloserUp(HeldPlaces.Asked asked, HeldPlaces.Held h, float cell, List<(Vector2 lo, Vector2 hi)> bounds)
    {
        Vector2 lo = new Vector2(h.lo.x, h.lo.z) - Vector2.one * CloserRound, hi = new Vector2(h.hi.x, h.hi.z) + Vector2.one * CloserRound;
        var close = As(asked, lo, hi, cell, asked.solids.Where((_, k) => Meets(bounds[k], lo, hi)).ToList(), true);
        close.comeTo = whole.ComeTo;
        if (h.enters is { } enters) close.comes.Add(enters.from);
        if (!new HeldPlaces(close).Places(Mathf.RoundToInt(Least / (cell * cell))).Exists(o => Meets(o, h))) return false;
        for (int k = 1; k < Settings; k++)
        {
            var by = new Vector2(k & 1, k >> 1) * (0.5f * cell);
            (close.lo, close.hi) = (lo - by, hi + by);
            if (new HeldPlaces(close).LetsOut(h)) return false;
        }
        return true;
    }

    static bool Meets(HeldPlaces.Held a, HeldPlaces.Held b) => a.lo.x < b.hi.x + 0.3f && b.lo.x < a.hi.x + 0.3f && a.lo.z < b.hi.z + 0.3f && b.lo.z < a.hi.z + 0.3f && a.lo.y < b.hi.y + 0.5f && b.lo.y < a.hi.y + 0.5f;

    static bool Meets((Vector2 lo, Vector2 hi) a, Vector2 lo, Vector2 hi) => a.lo.x < hi.x && lo.x < a.hi.x && a.lo.y < hi.y && lo.y < a.hi.y;

    static (Vector2 lo, Vector2 hi) Bounds(List<Vector3> v)
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        foreach (var p in v)
        {
            lo = Vector2.Min(lo, new Vector2(p.x, p.z));
            hi = Vector2.Max(hi, new Vector2(p.x, p.z));
        }
        return (lo, hi);
    }

    static HeldPlaces.Asked As(HeldPlaces.Asked a, Vector2 lo, Vector2 hi, float cell, List<HeldPlaces.Solid> solids, bool edge) => new() { name = a.name, lo = lo, hi = hi, cell = cell, ground = a.ground, water = a.water, town = a.town, roofsStop = a.roofsStop, solids = solids, climbs = a.climbs, from = a.from, free = a.free, edgeIsFree = edge };
}
