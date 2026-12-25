using System.Collections.Generic;
using UnityEngine;

// A side section of an island for its flora (F60; docs/design/studies/island-flora/): a walk from beyond the reef in to the village's shore, through the village, to the deepest hollow on the way up and on to the summit, a point a metre with its ground's height and zone and how far across its run of that zone it lies (0 at the seaward edge, 1 inland); and the plants that stand on it, each kind in its zone and band from the plant kit, chosen and spaced by the seed (Seeded), young at a band's edge and old in its middle, wind-combed where it is exposed.
public sealed class SectionPoint
{
    public Vector2 xz;
    public float along, height, across;
    public FloraZone zone;
}

public sealed class SectionPlant
{
    public FloraKind kind;
    public PlantVariation variation;
    public float along, ground;
    public int row;
    public float tintU, tintV, pick;
}

public sealed class FloraSection
{
    public const float Step = 1f, PastReef = 25f, Search = 3f;
    public readonly List<SectionPoint> points = new();
    public readonly List<SectionPlant> plants = new();
    public Vector2 start, shore, hollow, summit;

    public float Length => points.Count > 0 ? points[points.Count - 1].along : 0f;

    public float HeightAt(float along)
    {
        float f = Mathf.Clamp(along / Step, 0f, points.Count - 1);
        int i = Mathf.Min(points.Count - 2, (int)f);
        return Mathf.Lerp(points[i].height, points[i + 1].height, f - i);
    }

    public SectionPoint At(float along) => points[Mathf.Clamp(Mathf.RoundToInt(along / Step), 0, points.Count - 1)];

    public static FloraSection Of(IslandPlan plan)
    {
        var s = new FloraSection();
        s.summit = Summit(plan);
        s.shore = plan.village;
        var way = plan.villageWay.sqrMagnitude > 0f ? plan.villageWay.normalized : (plan.village - s.summit).normalized;
        float out_ = 0f;
        var reefFrom = plan.Grown != null ? plan.Grown.origin : plan.centre;
        float reefAt = plan.Grown != null ? plan.Grown.old.reefAt : plan.reefAt;
        while ((s.shore + way * out_ - reefFrom).magnitude < reefAt + plan.reefWidth + PastReef && out_ < 2000f) out_ += Step;
        s.start = s.shore + way * out_;
        s.hollow = Hollowest(plan, s.shore, s.summit);
        float along = 0f;
        foreach (var (a, b) in new[] { (s.start, s.shore), (s.shore, s.hollow), (s.hollow, s.summit) })
        {
            float leg = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.RoundToInt(leg / Step));
            for (int i = s.points.Count == 0 ? 0 : 1; i <= n; i++)
            {
                var p = Vector2.Lerp(a, b, i / (float)n);
                s.points.Add(new SectionPoint { xz = p, along = along + leg * i / n, height = plan.Height(p), zone = FloraZones.At(plan, p) });
            }
            along += leg;
        }
        Across(s.points);
        s.Plant(plan.seed);
        return s;
    }

    public const float ShortestRun = 5f;

    static void Merge(List<SectionPoint> points)
    {
        int i = 0;
        while (i < points.Count)
        {
            int j = i;
            while (j + 1 < points.Count && points[j + 1].zone == points[i].zone) j++;
            bool water = points[i].zone == FloraZone.Deep || points[i].zone == FloraZone.ReefFlat || points[i].zone == FloraZone.Beach;
            if (i > 0 && !water && (j - i + 1) * Step < ShortestRun)
                for (int k = i; k <= j; k++) points[k].zone = points[i - 1].zone;
            i = j + 1;
        }
    }

    static void Across(List<SectionPoint> points)
    {
        Merge(points);
        int i = 0;
        while (i < points.Count)
        {
            int j = i;
            while (j + 1 < points.Count && points[j + 1].zone == points[i].zone) j++;
            for (int k = i; k <= j; k++) points[k].across = j > i ? (k - i) / (float)(j - i) : 0.5f;
            i = j + 1;
        }
    }

    static Vector2 Summit(IslandPlan plan)
    {
        if (plan.Grown != null) return plan.Grown.HighestAt;
        var best = plan.centre;
        float top = float.MinValue, reach = plan.radius * 1.2f;
        for (float x = -reach; x <= reach; x += Search)
            for (float z = -reach; z <= reach; z += Search)
            {
                var p = plan.centre + new Vector2(x, z);
                float h = plan.Height(p);
                if (h > top)
                {
                    top = h;
                    best = p;
                }
            }
        return best;
    }

    static Vector2 Hollowest(IslandPlan plan, Vector2 shore, Vector2 summit)
    {
        var best = Vector2.Lerp(shore, summit, 0.5f);
        float score = float.MinValue, reach = (summit - shore).magnitude * 0.5f;
        var middle = Vector2.Lerp(shore, summit, 0.5f);
        for (float x = -reach; x <= reach; x += Search)
            for (float z = -reach; z <= reach; z += Search)
            {
                var p = middle + new Vector2(x, z);
                if (FloraZones.At(plan, p) != FloraZone.StreamBank) continue;
                float h = plan.Height(p);
                float off = DistanceToSegment(p, shore, summit);
                float sc = FloraZones.Hollow(plan, p, h) - off * 0.04f;
                if (sc > score)
                {
                    score = sc;
                    best = p;
                }
            }
        return best;
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return (p - (a + ab * t)).magnitude;
    }

    public static float Spacing(FloraHabit h) => h switch
    {
        FloraHabit.Hedge => 1.3f,
        FloraHabit.Mat => 2f,
        FloraHabit.Meadow => 1.2f,
        FloraHabit.Clump => 4.5f,
        FloraHabit.Row => 7f,
        FloraHabit.Grove => 8f,
        FloraHabit.Lone => 16f,
        FloraHabit.Perched => 9f,
        _ => 3.5f,
    };

    public static float Density(FloraHabit h) => h switch
    {
        FloraHabit.Hedge => 0.95f,
        FloraHabit.Mat => 0.8f,
        FloraHabit.Meadow => 0.9f,
        FloraHabit.Clump => 0.55f,
        FloraHabit.Row => 0.7f,
        FloraHabit.Grove => 0.75f,
        FloraHabit.Lone => 0.45f,
        FloraHabit.Perched => 0.35f,
        _ => 0.5f,
    };

    public const float AlsoShare = 0.4f;

    void Plant(int seed)
    {
        foreach (var r in PlantKit.All())
        {
            if (!r.onHome) continue;
            int before = plants.Count;
            Sow(r, seed);
            if (plants.Count == before) Least(r, seed);
        }
    }

    void Least(PlantRecipe r, int seed)
    {
        int k = (int)r.kind;
        SectionPoint best = null;
        float bestU = 2f;
        foreach (var p in points)
        {
            if (p.zone != r.zone || p.across < r.bandFrom || p.across > r.bandTo) continue;
            float u = Seeded.Unit(seed, k * 4096 + Mathf.RoundToInt(p.along), 78);
            if (u < bestU)
            {
                bestU = u;
                best = p;
            }
        }
        if (best == null) return;
        int i = Mathf.RoundToInt(best.along);
        plants.Add(new SectionPlant
        {
            kind = r.kind,
            variation = VariationAt(r, best, Seeded.Unit(seed, k * 4096 + i, 73)),
            along = best.along,
            ground = best.height,
            row = 1,
            tintU = Seeded.Unit(seed, k * 4096 + i, 75),
            tintV = Seeded.Unit(seed, k * 4096 + i, 76),
            pick = Seeded.Unit(seed, k * 4096 + i, 77),
        });
    }

    void Sow(PlantRecipe r, int seed)
    {
        int k = (int)r.kind;
        float step = Spacing(r.habit);
        int n = Mathf.FloorToInt(Length / step);
        for (int i = 0; i < n; i++)
        {
            float along = (i + 0.2f + 0.6f * Seeded.Unit(seed, k * 4096 + i, 71)) * step;
            var p = At(along);
            if (!r.InBand(p.zone, p.across)) continue;
            float keep = Density(r.habit) * (p.zone == r.zone ? 1f : AlsoShare);
            if (Seeded.Unit(seed, k * 4096 + i, 72) >= keep) continue;
            plants.Add(new SectionPlant
            {
                kind = r.kind,
                variation = VariationAt(r, p, Seeded.Unit(seed, k * 4096 + i, 73)),
                along = along,
                ground = HeightAt(along),
                row = r.heightTo > 3f && Seeded.Unit(seed, k * 4096 + i, 74) < 0.7f ? 0 : 1,
                tintU = Seeded.Unit(seed, k * 4096 + i, 75),
                tintV = Seeded.Unit(seed, k * 4096 + i, 76),
                pick = Seeded.Unit(seed, k * 4096 + i, 77),
            });
        }
    }

    public const float EdgeYoung = 0.15f, Exposed = 0.3f;

    public static PlantVariation VariationAt(PlantRecipe r, SectionPoint p, float u)
    {
        bool exposed = p.zone == FloraZone.Hilltop || (p.zone == FloraZone.SaltScrub || p.zone == FloraZone.Strand) && p.across < Exposed;
        if (exposed && r.crown != PlantCrown.Ribbons && r.crown != PlantCrown.Crust) return PlantVariation.WindCombed;
        float inBand = p.zone == r.zone && r.bandTo > r.bandFrom ? (p.across - r.bandFrom) / (r.bandTo - r.bandFrom) : 0.5f;
        if (inBand < EdgeYoung || inBand > 1f - EdgeYoung) return PlantVariation.Young;
        if (r.Blooms && u < 0.45f) return PlantVariation.Flowering;
        return u < 0.75f ? PlantVariation.Old : PlantVariation.Young;
    }
}
