// A made high island with one flank gone (#1300): a slide's bearing, cut and valleys from the seed, the land beyond the cut taken into the sea, a wall up to the old slope's height behind it on a talus apron and a narrow strand, short valleys notched into its foot with a pocket beach at each mouth; the rest of the island as the game makes it.
using System.Collections.Generic;
using UnityEngine;

public sealed class Slide
{
    public const float Strand = 5f, StrandRise = 0.05f, Apron = 16f, ApronSlope = 0.65f, WallSlope = 2.75f, ScarDeepen = 0.6f;
    public const float ValleyFloor = 0.6f, ValleyRise = 0.07f, ValleySide = 1.4f, BeachInto = 22f, CutZone = 90f;
    const int Salt = 13000;

    public readonly IslandShape shape;
    public readonly Vector2 dir, side;
    public readonly float bearing, reachThatWay, cut, bend;
    public readonly List<(float at, float half, float length)> valleys = new();

    public Slide(IslandShape shape)
    {
        this.shape = shape;
        int seed = shape.recipe.seed;
        bearing = Seeded.Unit(seed, Salt) * 360f;
        dir = IslandShape.Compass(bearing);
        side = new Vector2(dir.y, -dir.x);
        float r = 0f;
        while (r < shape.recipe.Reach && shape.Inland(dir * r, out _) > 0f) r += 2f;
        reachThatWay = r;
        cut = Mathf.Lerp(0.08f, 0.32f, Seeded.Unit(seed, Salt + 1)) * r;
        bend = Mathf.Lerp(0.25f, 0.5f, Seeded.Unit(seed, Salt + 2));
        int count = 2 + (int)(Seeded.Unit(seed, Salt + 3) * 3f);
        for (int k = 0; k < count; k++)
        {
            float at = Mathf.Lerp(-0.6f, 0.6f, (k + 0.5f) / count + (Seeded.Unit(seed, Salt + 10 + k) - 0.5f) * 0.25f / count) * r;
            valleys.Add((at, Mathf.Lerp(9f, 16f, Seeded.Unit(seed, Salt + 20 + k)), Mathf.Lerp(25f, 60f, Seeded.Unit(seed, Salt + 30 + k))));
        }
    }

    public float Inside(Vector2 p)
    {
        float lat = Vector2.Dot(p, side) / Mathf.Max(reachThatWay, 1f);
        return cut + bend * reachThatWay * lat * lat - Vector2.Dot(p, dir);
    }

    public static float Profile(float t)
    {
        if (t < Strand) return 0.45f + StrandRise * t;
        float h = 0.45f + StrandRise * Strand;
        if (t < Strand + Apron) return h + (t - Strand) * ApronSlope;
        return h + Apron * ApronSlope + (t - Strand - Apron) * WallSlope;
    }

    public float Height(Vector2 p)
    {
        float h0 = shape.Natural(p);
        float t = Inside(p);
        if (t < 0f) return Mathf.Min(h0, -Mathf.Min(shape.recipe.deep, 2f + ScarDeepen * -t));
        float h = Mathf.Min(h0, Profile(t));
        float lat = Vector2.Dot(p, side);
        foreach (var v in valleys)
        {
            float off = Mathf.Abs(lat - v.at);
            if (off > v.half * 6f || t > v.length) continue;
            float reach = 1f - IslandShape.Edge(v.length * 0.6f, v.length, t);
            float floor = ValleyFloor + ValleyRise * t + Mathf.Max(0f, off - v.half * 0.4f) * ValleySide;
            h = Mathf.Lerp(h, Mathf.Min(h, floor), reach);
        }
        return h;
    }

    public float Beach(Vector2 p)
    {
        float t = Inside(p);
        if (t < 0f) return 0f;
        if (t > CutZone) return shape.BeachAt(p);
        float lat = Vector2.Dot(p, side);
        foreach (var v in valleys)
            if (Mathf.Abs(lat - v.at) < v.half && t < BeachInto) return 1f;
        return 0f;
    }

    public bool InScar(Vector2 p) => Inside(p) < CutZone;
}
