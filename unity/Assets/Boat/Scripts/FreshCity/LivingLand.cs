using System.Collections.Generic;
using UnityEngine;

// The step between the worn land and its city (#1807, -life-first): what grew on an island before anybody came. First what the land gives a plant: water (how much of the hill drains through a place, and the streams), soil as deep as the long ages left it, sun by which way the ground faces, shelter, and salt blown in from the sea. Then where the herds find water and level grass, for on downs it is their teeth that keep the wood back. From those the best of six kinds at each place, its few specks taken into what lies round them; and the great old trees, each for a reason of its own (GreatTree). Where the herds live and tread: LivingHerds. Where the water's dirt stays (#1819) what lies at a place is asked too: gravel drains and starves, mud holds water and feeds but drowns a wood, reeds take the mud of a quiet shore in patches, what a stream or the sea keeps bare stays bare, and no great tree stands on fresh gravel. All of it from the island and its seed.
public sealed class GreatTree
{
    public Vector2 at;
    public float size, crown, stem;
    public string why;
}

public sealed class LivingLand
{
    public const float SeaReach = 420f, SeaStep = 14f, SoilLies = 0.4f, SunTilt = LivingRule.SunTilt;
    public const float ReedWet = LivingRule.ReedWet, ReedSlope = LivingRule.ReedSlope, ReedTo = 15f, ReedOver = 1.1f, ReedPool = 0.97f, BareSlope = LivingRule.BareSlope, ThinSoil = LivingRule.ThinSoil, ThinSlope = LivingRule.ThinSlope, StrandHigh = 1.5f, StrandWithin = 34f;
    public const float HerdsFar = LivingRule.HerdsFar, HerdsSlope = LivingRule.HerdsSlope, DriftWide = 75f;
    public const int Even = 2, TreesOfAReason = 3;
    public const float GravelDrains = 0.3f, GravelStarves = 0.45f, MudHolds = 0.42f, MudDrowns = 0.34f, MudFeeds = 0.35f, BedFrom = 0.5f, MarshMud = 0.5f, MarshDeep = 0.4f, MarshHigh = 0.03f, MarshSlope = 0.12f, MarshOffTheSurf = 1f, MarshWide = 21f, MarshOpens = 0.47f, TreeStony = 0.35f, TreeRoots = 4f;
    public const float TreesApart = 75f, SaltKills = 0.6f;

    public readonly LandRead read;
    public readonly LandField wet, soil, sun, salt, herds;
    public readonly Grows[] grows;
    public readonly List<GreatTree> trees = new();
    public readonly LivingHerds beasts;
    readonly LandField land;
    readonly int seed;
    readonly WaterLeft left;

    public LivingLand(LandRead read)
    {
        this.read = read;
        land = read.land.worn;
        left = read.land.left;
        seed = read.land.shape.recipe.seed;
        wet = land.Like();
        soil = land.Like();
        sun = land.Like();
        salt = Salted();
        Ground();
        wet = wet.Blurred(5f);
        soil = soil.Blurred(5f);
        beasts = new LivingHerds(this);
        herds = beasts.Pressure();
        grows = Grown();
        Trees();
        beasts.Settle();
    }

    public int Seed => seed;

    public LandField Land => land;

    public Grows At(Vector2 p) => land.Holds(p) ? grows[land.CellOf(p)] : Grows.Nothing;

    bool Dry(int c) => land.v[c] > 0f;

    LandField Salted()
    {
        var starts = new List<(int, float)>();
        for (int c = 0; c < land.v.Length; c++)
            if (!Dry(c) && Beside(c)) starts.Add((c, 0f));
        toSea = land.Walked(starts, (a, b, step) => Dry(b) ? step : float.MaxValue, null, SeaReach);
        var salted = land.Like();
        var from = read.land.weatherFrom;
        for (int c = 0; c < land.v.Length; c++)
        {
            if (!Dry(c)) continue;
            var p = land.At(c);
            float upwind = SeaReach;
            for (float d = SeaStep; d < SeaReach; d += SeaStep)
                if (land[p + from * d] <= 0f)
                {
                    upwind = d;
                    break;
                }
            salted.v[c] = LivingRule.Salt(toSea.v[c], upwind, read.shelter.v[c]);
        }
        return salted;
    }

    public LandField toSea;

    bool Beside(int c)
    {
        int x = c % land.wide, y = c / land.wide;
        return x > 0 && Dry(c - 1) || x < land.wide - 1 && Dry(c + 1) || y > 0 && Dry(c - land.wide) || y < land.wide - 1 && Dry(c + land.wide);
    }

    void Ground()
    {
        var ages = read.land.ages;
        float each = land.cell * land.cell / 256f, one = WaterCuts.One;
        for (int c = 0; c < land.v.Length; c++)
        {
            if (!Dry(c)) continue;
            float slope = read.slope.v[c];
            wet.v[c] = LivingRule.Wet((float)ages.water[c] * each, land.cell, slope, read.toStream.v[c], read.overStream.v[c]);
            soil.v[c] = LivingRule.Soil(slope, read.ridge.v[c], Mathf.Clamp01(ages.soil[c] / one) * SoilLies, wet.v[c]);
            if (left != null) Lies(c);
            sun.v[c] = Mathf.Clamp01(0.5f + land.Uphill(land.At(c), 8f).y * SunTilt);
        }
    }

    void Lies(int c)
    {
        var lies = left.At(land.At(c));
        wet.v[c] = Mathf.Clamp01(wet.v[c] - lies.Stony * GravelDrains + lies.Muddy * MudHolds);
        soil.v[c] = Mathf.Clamp01(soil.v[c] - lies.Stony * GravelStarves + lies.Muddy * MudFeeds);
    }

    bool Marsh(int c, Vector2 p)
    {
        var lies = left.At(p);
        return lies.Muddy > MarshMud && lies.mud > MarshDeep && land.v[c] > MarshHigh && read.slope.v[c] < MarshSlope && toSea.v[c] > MarshOffTheSurf && read.toStream.v[c] > 1f && (land.v[c] < StrandHigh || wet.v[c] > ReedWet) && GrownLand.Drift(seed + 7, p, MarshWide) > MarshOpens;
    }

    public bool Fresh(Vector2 p)
    {
        if (left == null) return false;
        for (int k = 0; k < 9; k++)
            if (left.At(k == 8 ? p : p + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * TreeRoots).Stony > TreeStony) return true;
        return false;
    }

    public float Drift(Vector2 p) => GrownLand.Drift(seed, p, DriftWide);

    float Drowned(int c) => left == null ? 0f : left.At(land.At(c)).Muddy * MudDrowns;

    public float WoodWorth(int c) => LivingRule.Wood(soil.v[c], wet.v[c], read.shelter.v[c], sun.v[c], salt.v[c], read.ridge.v[c], Drift(land.At(c))) - Drowned(c);

    Grows Best(int c)
    {
        if (!Dry(c)) return Grows.Nothing;
        float slope = read.slope.v[c];
        if (left != null)
        {
            var p = land.At(c);
            if (Marsh(c, p)) return Grows.Reed;
            if (left.Bare(p) > BedFrom) return Grows.Bed;
            if (land.v[c] < IslandShape.BeachBelow && read.land.shape.BeachAt(p) > IslandShape.BeachFrom) return Grows.Strand;
        }
        if (land.v[c] < StrandHigh && toSea.v[c] < StrandWithin) return Grows.Strand;
        if (slope > BareSlope || soil.v[c] < ThinSoil && slope > ThinSlope) return Grows.Bare;
        bool byStream = read.toStream.v[c] < ReedTo && read.overStream.v[c] < ReedOver;
        if (slope < ReedSlope && wet.v[c] > ReedWet && (byStream || wet.v[c] > ReedPool) && salt.v[c] < 0.75f) return Grows.Reed;
        return LivingRule.Best(slope, soil.v[c], WoodWorth(c), herds.v[c]);
    }

    Grows[] Grown()
    {
        var to = new Grows[land.v.Length];
        for (int c = 0; c < to.Length; c++) to[c] = Best(c);
        var patches = new GrownPatches(land);
        for (int pass = 0; pass < Even; pass++) to = patches.Evened(to);
        patches.Unspecked(to);
        for (int c = 0; c < to.Length; c++)
            if (to[c] == Grows.Wood && salt.v[c] > SaltKills) to[c] = Grows.Scrub;
        return to;
    }

    void Trees()
    {
        var heads = new List<Vector2>(read.springs);
        var meets = new List<Vector2>();
        foreach (var s in read.land.streams.all)
            if (s.into >= 0) meets.Add(read.land.Station(s, s.many - 1));
        Oldest("where two streams meet, on ground the floods feed and never take", p => Near(meets, p, 14f, 48f));
        Oldest("by a spring, wet in the driest summer", p => Near(heads, p, 8f, 40f));
        Oldest("in the lee of the hill, on the deepest soil", p => read.shelter[p] > 0.45f && read.toStream[p] > 24f ? read.shelter[p] : 0f);
        Oldest("alone in the meadow: the herds lie in its shade and dung its roots", p => At(p) == Grows.Meadow && Round(p, 28f, Grows.Meadow) > 0.9f ? herds[p] : 0f);
        Oldest("on the bank over the stream, its roots in the water and its foot dry", p => read.toStream[p] is > 7f and < 22f && read.overStream[p] is > 1.4f and < 5f ? 0.8f : 0f);
        Oldest("the last of the first wood, on ground the water never touched", p => At(p) == Grows.Wood && Round(p, 24f, Grows.Wood) > 0.85f ? 1f - Mathf.Clamp01(Mathf.Abs(land[p] - read.land.hills[p]) / 2f) : 0f);
        trees.Sort((a, b) => a.size != b.size ? b.size.CompareTo(a.size) : a.at.x.CompareTo(b.at.x));
    }

    public GreatTree Oak(Vector2 at, float size, string why) => new() { at = at, size = size, crown = 5.4f * size, stem = 0.45f * size, why = why };

    public bool Washed => left != null;

    static float Near(List<Vector2> of, Vector2 p, float from, float to)
    {
        float best = float.MaxValue;
        foreach (var q in of) best = Mathf.Min(best, (q - p).magnitude);
        return best < from || best > to ? 0f : 1f - (best - from) / (to - from) * 0.5f;
    }

    public float Round(Vector2 p, float reach, Grows of)
    {
        int found = 0;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f, r = k % 2 == 0 ? reach : reach * 0.55f;
            if (At(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r) == of) found++;
        }
        return found / 12f;
    }

    void Oldest(string why, System.Func<Vector2, float> reason)
    {
        var places = new List<(float worth, Vector2 at)>();
        for (int y = 2; y < land.wide - 2; y += 2)
            for (int x = 2; x < land.wide - 2; x += 2)
            {
                int c = y * land.wide + x;
                var p = land.At(c) + new Vector2(Seeded.Unit(seed, x, y, 1808) - 0.5f, Seeded.Unit(seed, x, y, 1809) - 0.5f) * land.cell * 2f;
                if (land.v[c] < 2.5f || !read.Dry(p) || read.slope.v[c] > 0.24f || soil.v[c] < 0.45f || salt.v[c] > 0.45f || grows[c] is Grows.Reed or Grows.Bare or Grows.Strand or Grows.Bed || read.toStream[p] < 6f || Fresh(p)) continue;
                float by = reason(p);
                if (by <= 0f) continue;
                places.Add((by + soil.v[c] * 0.6f + read.shelter.v[c] * 0.3f - salt.v[c] * 0.6f - read.slope.v[c] * 1.5f + Seeded.Unit(seed, x, y, 1810) * 0.25f, p));
            }
        places.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        int many = 0;
        foreach (var (worth, at) in places)
        {
            if (many >= TreesOfAReason) return;
            if (trees.Exists(t => (t.at - at).magnitude < TreesApart)) continue;
            many++;
            float old = Mathf.Clamp01(worth / 2.4f), size = Mathf.Lerp(1.7f, 2.3f, old);
            trees.Add(Oak(at, size, why));
        }
    }
}
