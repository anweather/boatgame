using System.Collections.Generic;
using UnityEngine;

// The step between the worn land and its city (#1807, -life-first): what grew on an island before anybody came. First what the land gives a plant: water (how much of the hill drains through a place, and the streams), soil as deep as the long ages left it, sun by which way the ground faces, shelter, and salt blown in from the sea. Then where the herds find water and level grass, for on downs it is their teeth that keep the wood back. From those the best of six kinds at each place by the table of its kind of ground (LandLife: green downs, a volcano, mangroves, salt flats, a shore of whales, a bird cliff, a hide, a mushroom wood), its few specks taken into what lies round them; and the great old trees, each for a reason of its own (GreatTree). Where the herds live and tread: LivingHerds. Where the water's dirt stays (#1819) what lies at a place is asked too: gravel drains and starves, mud holds water and feeds but drowns a wood, reeds take the mud of a quiet shore in patches, what a stream or the sea keeps bare stays bare, and no great tree stands on fresh gravel. All of it from the island and its seed.
public sealed class GreatTree
{
    public Vector2 at;
    public float size, crown, stem;
    public IslandPlant kind = IslandPlant.Oak;
    public byte shapes = 3;
    public bool stoodAlready;
    public string why;
}

public sealed class LivingLand
{
    public const float SeaReach = 420f, SaltFades = 95f, BySurf = 26f, SeaStep = 14f, DrainsFrom = 3.4f, DrainsTo = 8.6f, StreamWets = 16f, SoilOnLevel = 0.62f, SoilSlides = 1.7f, SoilLies = 0.4f, SunTilt = 1.5f;
    public const float ReedWet = 0.72f, ReedSlope = 0.085f, ReedTo = 15f, ReedOver = 1.1f, ReedPool = 0.97f, BareSlope = 0.6f, ThinSoil = 0.22f, ThinSlope = 0.42f, StrandHigh = 1.5f, StrandWithin = 34f;
    public const float WoodFrom = 0.44f, ScrubFrom = 0.33f, HerdsKeep = 0.62f, HerdsFar = 330f, HerdsSlope = 0.2f, DriftWide = 75f, DriftShare = 0.3f;
    public const int Even = 2, TreesOfAReason = 3;
    public const float GravelDrains = 0.3f, GravelStarves = 0.45f, MudHolds = 0.42f, MudDrowns = 0.34f, MudFeeds = 0.35f, BedFrom = 0.5f, MarshMud = 0.5f, MarshDeep = 0.4f, MarshHigh = 0.03f, MarshSlope = 0.12f, MarshOffTheSurf = 1f, MarshWide = 21f, MarshOpens = 0.47f, TreeStony = 0.35f, TreeRoots = 4f;
    public const float TreesApart = 75f, SaltKills = 0.6f;

    public readonly LandRead read;
    public readonly LandLife life;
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
        life = LandLife.Of(read.Recipe.land.biome);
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
        life.Readied(this);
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
            salted.v[c] = Mathf.Max(Mathf.Exp(-toSea.v[c] / BySurf), Mathf.Exp(-upwind / SaltFades) * (1f - 0.75f * read.shelter.v[c]));
        }
        return salted;
    }

    public LandField toSea, own;

    public readonly List<Vector2> wells = new();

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
            float slope = read.slope.v[c], drains = Mathf.Log(((float)ages.water[c] * each + 16f) / land.cell / (slope + 0.04f));
            float byStream = Mathf.Exp(-read.toStream.v[c] / StreamWets) * Mathf.Clamp01(1.2f - read.overStream.v[c] / 3.5f);
            wet.v[c] = Mathf.Max(Mathf.Clamp01((drains - DrainsFrom) / (DrainsTo - DrainsFrom)), byStream);
            soil.v[c] = Mathf.Clamp01(SoilOnLevel - slope * SoilSlides - Mathf.Clamp(read.ridge.v[c], -4f, 8f) * 0.035f + Mathf.Clamp01(ages.soil[c] / one) * SoilLies + wet.v[c] * 0.22f);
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

    public float WoodWorth(int c)
    {
        float water = 1f - Mathf.Abs(wet.v[c] - 0.45f) * 0.9f;
        return soil.v[c] * 0.62f + water * 0.3f + read.shelter.v[c] * 0.24f + (sun.v[c] - 0.5f) * 0.12f - salt.v[c] * 0.95f - Mathf.Max(0f, read.ridge.v[c]) * 0.022f + (Drift(land.At(c)) - 0.5f) * DriftShare - Drowned(c);
    }

    Grows Best(int c)
    {
        if (!Dry(c)) return Grows.Nothing;
        if (left != null)
        {
            var p = land.At(c);
            if (life.Marshes && Marsh(c, p)) return Grows.Reed;
            if (left.Bare(p) > BedFrom) return Grows.Bed;
            if (land.v[c] < IslandShape.BeachBelow && read.land.shape.BeachAt(p) > IslandShape.BeachFrom) return Grows.Strand;
        }
        if (life.Strand(this, c)) return Grows.Strand;
        return life.Best(this, c);
    }

    Grows[] Grown()
    {
        var to = new Grows[land.v.Length];
        for (int c = 0; c < to.Length; c++) to[c] = Best(c);
        var patches = new GrownPatches(land);
        for (int pass = 0; pass < Even; pass++) to = patches.Evened(to);
        patches.Unspecked(to);
        for (int c = 0; c < to.Length; c++)
            if (to[c] == Grows.Wood && salt.v[c] > life.SaltKills) to[c] = Grows.Scrub;
        return to;
    }

    void Trees()
    {
        life.Oldest(this, Oldest);
        trees.Sort((a, b) => a.size != b.size ? b.size.CompareTo(a.size) : a.at.x.CompareTo(b.at.x));
    }

    public bool Washed => left != null;

    public static float Near(List<Vector2> of, Vector2 p, float from, float to)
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
                if (!life.Bears(this, c, p) || Fresh(p)) continue;
                float by = reason(p);
                if (by <= 0f) continue;
                places.Add((by + soil.v[c] * 0.6f + read.shelter.v[c] * 0.3f - salt.v[c] * 0.6f - read.slope.v[c] * 1.5f + Seeded.Unit(seed, x, y, 1810) * 0.25f, p));
            }
        places.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        int many = 0;
        foreach (var (worth, at) in places)
        {
            if (many >= life.OfAReason) return;
            if (trees.Exists(t => (t.at - at).magnitude < life.OldApart)) continue;
            many++;
            float old = Mathf.Clamp01(worth / 2.4f), size = Mathf.Lerp(1.7f, 2.3f, old);
            trees.Add(life.Great(at, size, why));
        }
    }
}
