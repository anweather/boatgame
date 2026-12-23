using System.Collections.Generic;
using UnityEngine;

// A made high island with one flank slid into the sea (experiment #1300, off by default; -slid-flank), the slide in its past and fixed by its seed: past the cut the ground is sea, behind it a narrow strand, an apron of fallen rock and a wall up to the old slope's height, with two to four short valleys notched into its foot and a pocket beach at each mouth; the rest of the island is as it was. IslandShape cuts its own ground by it when its recipe is slid.
public sealed class SlidFlank
{
    public const string Flag = "-slid-flank";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float LeastPeak = 60f, Strand = 5f, StrandHigh = 0.45f, StrandRise = 0.05f, Apron = 16f, ApronSlope = 0.65f, WallSlope = 2.75f, ScarDeep = 2f, ScarDeepen = 0.6f;
    public const float ValleyFloor = 0.6f, ValleyRise = 0.07f, ValleySide = 1.4f, BeachInto = 22f, CutZone = 90f;
    const int Salt = 13000;
    static readonly string[] HighBiomes = { "cone", "jungle", "palms", "pines" };

    public readonly Vector2 dir, side;
    public readonly float bearing, across, cut, bend, deep;
    public readonly List<Vector3> valleys = new();

    public static bool Suits(IslandRecipe r) => !r.Grown && (r.form == Landform.Dome || r.form == Landform.Ridge) && r.peak >= LeastPeak && System.Array.IndexOf(HighBiomes, r.biome.id) >= 0;

    public SlidFlank(IslandShape shape)
    {
        int seed = shape.recipe.seed;
        deep = shape.recipe.deep;
        bearing = Seeded.Unit(seed, Salt) * 360f;
        dir = IslandShape.Compass(bearing);
        side = new Vector2(dir.y, -dir.x);
        while (across < shape.recipe.Reach && shape.Inland(dir * across, out _) > 0f) across += 2f;
        cut = Mathf.Lerp(0.08f, 0.32f, Seeded.Unit(seed, Salt + 1)) * across;
        bend = Mathf.Lerp(0.25f, 0.5f, Seeded.Unit(seed, Salt + 2));
        int count = 2 + (int)(Seeded.Unit(seed, Salt + 3) * 3f);
        for (int k = 0; k < count; k++)
        {
            float at = Mathf.Lerp(-0.6f, 0.6f, (k + 0.5f) / count + (Seeded.Unit(seed, Salt + 10 + k) - 0.5f) * 0.25f / count) * across;
            valleys.Add(new Vector3(at, Mathf.Lerp(9f, 16f, Seeded.Unit(seed, Salt + 20 + k)), Mathf.Lerp(25f, 60f, Seeded.Unit(seed, Salt + 30 + k))));
        }
    }

    public float Behind(Vector2 p)
    {
        float lateral = Vector2.Dot(p, side) / Mathf.Max(across, 1f);
        return cut + bend * across * lateral * lateral - Vector2.Dot(p, dir);
    }

    public bool Gone(Vector2 p) => Behind(p) < 0f;

    public bool InTheScar(Vector2 p) => Behind(p) < CutZone;

    public static float Profile(float t)
    {
        if (t < Strand) return StrandHigh + StrandRise * t;
        float h = StrandHigh + StrandRise * Strand;
        if (t < Strand + Apron) return h + (t - Strand) * ApronSlope;
        return h + Apron * ApronSlope + (t - Strand - Apron) * WallSlope;
    }

    public float Cut(Vector2 p, float own, ref float inland, ref bool lake)
    {
        float t = Behind(p);
        if (t < 0f)
        {
            inland = Mathf.Min(inland, -1f);
            lake = false;
            return Mathf.Min(own, -Mathf.Min(deep, ScarDeep - ScarDeepen * t));
        }
        float h = Mathf.Min(own, Profile(t)), lateral = Vector2.Dot(p, side);
        foreach (var v in valleys)
        {
            float off = Mathf.Abs(lateral - v.x);
            if (off > v.y * 6f || t > v.z) continue;
            float floor = ValleyFloor + ValleyRise * t + Mathf.Max(0f, off - v.y * 0.4f) * ValleySide;
            h = Mathf.Lerp(h, Mathf.Min(h, floor), 1f - IslandShape.Edge(v.z * 0.6f, v.z, t));
        }
        if (inland > 0f) inland = Mathf.Min(inland, t);
        if (h < own) lake = false;
        return h;
    }

    public float Beach(Vector2 p, float own)
    {
        float t = Behind(p);
        if (t > CutZone) return own;
        if (t < 0f || t >= BeachInto) return 0f;
        float lateral = Vector2.Dot(p, side);
        foreach (var v in valleys)
            if (Mathf.Abs(lateral - v.x) < v.y) return 1f;
        return 0f;
    }

    public float Cliff(Vector2 p, float own, float beach)
    {
        float t = Behind(p);
        return t > CutZone ? own : t < 0f ? 0f : 1f - beach;
    }
}
