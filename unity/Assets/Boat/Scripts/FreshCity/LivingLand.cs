using System.Collections.Generic;
using UnityEngine;

// The step between the worn land and its city (#1807, -life-first): what grew on an island before anybody came. First what the land gives a plant: water (how much of the hill drains through a place, and the streams), soil as deep as the long ages left it, sun by which way the ground faces, shelter, and salt blown in from the sea. Then where the herds find water and level grass, for on downs it is their teeth that keep the wood back. From those the best of six kinds at each place by the table of its kind of ground (LandLife: green downs, a volcano, mangroves, salt flats, a shore of whales, a bird cliff, a hide, a mushroom wood), its few specks taken into what lies round them; and the great old trees, each for a reason of its own (GreatTree). Where the herds live and tread: LivingHerds. All of it from the island and its seed.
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
    public const float SeaReach = 420f, SeaStep = 14f, SoilLies = 0.4f, SunTilt = LivingRule.SunTilt;
    public const float ReedWet = LivingRule.ReedWet, ReedSlope = LivingRule.ReedSlope, ReedTo = 15f, ReedOver = 1.1f, ReedPool = 0.97f, BareSlope = LivingRule.BareSlope, ThinSoil = LivingRule.ThinSoil, ThinSlope = LivingRule.ThinSlope, StrandHigh = 1.5f, StrandWithin = 34f;
    public const float HerdsFar = LivingRule.HerdsFar, HerdsSlope = LivingRule.HerdsSlope, DriftWide = 75f;
    public const int Even = 2, TreesOfAReason = 3;
    public const float TreesApart = 75f, SaltKills = 0.6f;

    public readonly LandRead read;
    public readonly LandLife life;
    public readonly LandField wet, soil, sun, salt, herds;
    public readonly Grows[] grows;
    public readonly List<GreatTree> trees = new();
    public readonly LivingHerds beasts;
    readonly LandField land;
    readonly int seed;

    public LivingLand(LandRead read)
    {
        this.read = read;
        life = LandLife.Of(read.Recipe.land.biome);
        land = read.land.worn;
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
            salted.v[c] = LivingRule.Salt(toSea.v[c], upwind, read.shelter.v[c]);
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
            float slope = read.slope.v[c];
            wet.v[c] = LivingRule.Wet((float)ages.water[c] * each, land.cell, slope, read.toStream.v[c], read.overStream.v[c]);
            soil.v[c] = LivingRule.Soil(slope, read.ridge.v[c], Mathf.Clamp01(ages.soil[c] / one) * SoilLies, wet.v[c]);
            sun.v[c] = Mathf.Clamp01(0.5f + land.Uphill(land.At(c), 8f).y * SunTilt);
        }
    }

    public float Drift(Vector2 p) => GrownLand.Drift(seed, p, DriftWide);

    public float WoodWorth(int c) => LivingRule.Wood(soil.v[c], wet.v[c], read.shelter.v[c], sun.v[c], salt.v[c], read.ridge.v[c], Drift(land.At(c)));

    Grows Best(int c)
    {
        if (!Dry(c)) return Grows.Nothing;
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
                if (!life.Bears(this, c, p)) continue;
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
