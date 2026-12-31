using UnityEngine;

// An island's recipe (D26): the handful of numbers the island maker shapes one island from: its biome, landform, size, how long and ragged, how high, how many beaches (one at least) and how wide, how much of the rest of its shore is cliff, its reef (reefFlat the share of its width that is a level top, 0 a ridge). Rolled from the world's seed and the island's square: warmer to the south (the sand coast), colder to the north (the ice wall), stranger the farther from home.
public enum ReefKind
{
    None,
    Fringing,
    Barrier,
}

public enum IslandScale
{
    Unset,
    Islet,
    Small,
    Medium,
    Large,
    Huge,
    Broad,
    Vast,
}

public sealed class IslandRecipe
{
    public const float GrownValleysFrom = 700f, GrownValleysPeak = 25f, GrownBays = 0.25f;
    public const float MostLandReach = Square * 0.5f - 150f, LeastBigPeak = 60f, BigArcMetresFrom = 260f, BigArcMetresTo = 620f;
    public const int FewestBigBeaches = 4, MostBigBeaches = 8;
    public const float HomeCalm = 0.08f, HomeWarmth = 0.8f, StrangeFarKm = 130f, MostBeaches = 4, Square = World.Around / World.SquaresAround;

    public int seed;
    public IslandScale scale;
    public Biome biome;
    public Landform form;
    public float radius = 150f, stretch = 1.2f, turn, rough = 0.3f;
    public float peak = 40f;
    public int beaches = 1;
    public float beachArc = 50f, beachBearing;
    public float cliffs = 0.2f;
    public ReefKind reef = ReefKind.None;
    public float reefOut = 60f, reefWidth = 18f, reefTop = 0.4f, reefFlat, lagoon = 3f, deep = 30f;
    public float warmth, wetness, strangeness;
    public float grownX, grownY, grownRadius, grownPeak, grownTurn, grownStretch, grownRough, grownLand, awayX, awayY, keepFrom;
    public int grownSeed;
    public bool beachesInBays;
    public float face, brow, foot;
    public bool body;
    public float bays = 1f;
    public int Years { get; set; }
    public float coast { get; set; }
    public bool aged { get; set; }
    public bool brooks { get; set; }
    public SiteGrant Granted { get; set; }
    [System.NonSerialized] OldLand old;
    [System.NonSerialized] YoungLand first;
    [System.NonSerialized] OldShore oldShore;

    public OldShore OldShore()
    {
        if (!aged) return null;
        lock (this) return oldShore ??= new OldShore(this);
    }

    public YoungLand First
    {
        get => first;
        set => first = value;
    }

    public OldLand Old()
    {
        if (Years == 0) return null;
        if (first == null) throw new System.InvalidOperationException("an old island is made by IslandMaker.Fitted, which first looks at its young land (YoungLand.Know)");
        lock (this) return old ??= new OldLand(this, first);
    }

    public void LetOldGo() => old = null;

    public void Aged()
    {
        Years = OldLandKind.YearsOf(this);
        coast = Years > 0 && form != Landform.Valleys ? OldLandKind.Of(biome).coast : 0f;
        aged = Years > 0;
        brooks = aged && IslandWorld.Current.RiversToFollow;
    }

    public void NeverAged()
    {
        aged = brooks = false;
        Years = 0;
        coast = 0f;
    }

    public const float HeadlandDeep = 220f, HeadlandDeepOfSize = 0.5f, HeadlandLevel = 0.35f, HeadlandFace = 26f, HeadlandSpread = 9f, CoveAcrossOfRadius = 0.42f, CoveAcrossLeast = 55f, CoveAcrossMost = 230f, CoveOut = 0.5f, CoveFrom = 0.08f, CoveWhole = 0.7f;

    public const int HeadlandTaps = 4;

    public float CoveAcross => Mathf.Clamp(radius * CoveAcrossOfRadius, CoveAcrossLeast, CoveAcrossMost);

    public bool Folded => body && foot > 0f;

    public void Fold(bool folds)
    {
        if (body) foot = folds ? 1f : 0f;
    }

    public static IslandRecipe Of(Biome biome, int seed, IslandScale scale = IslandScale.Unset)
    {
        var r = new IslandRecipe { seed = seed, biome = biome, warmth = biome.warmth, wetness = biome.wetness, strangeness = biome.strangeness, scale = scale };
        r.Fill();
        return r;
    }

    public static IslandRecipe Roll(int worldSeed, int i, int j) => Roll(worldSeed, i, j, 0, IslandScale.Unset, -1f);

    public static IslandRecipe Roll(int worldSeed, int i, int j, int island, IslandScale scale, float biomeRoll)
    {
        int square = Key(i, j);
        int own = island == 0 ? square : square * 16 + island;
        float U(int k) => Seeded.Unit(worldSeed, own, 40 + k);
        var climate = ClimateOf(worldSeed, i, j);
        float warm = climate.x, wet = climate.y, strange = climate.z;
        var best = BiomeChoice.Draw(worldSeed, warm, wet, strange, biomeRoll >= 0f ? biomeRoll : U(10));
        var r = new IslandRecipe { seed = (int)(float)(U(3) * 1e9f), biome = best, warmth = warm, wetness = wet, strangeness = strange, scale = scale };
        r.Fill();
        return r;
    }

    public float OwnLandReach => radius * (form == Landform.Twins ? 1.4f : stretch) * (1f + rough * 1.6f);

    public float LandReach => Grown ? Mathf.Max(OwnLandReach, GrownAt.magnitude + GrownLandReach) : OwnLandReach;

    public bool Grown => grownRadius > 0f;

    public Vector2 GrownAt => new Vector2(grownX, grownY);

    public Vector2 Away => new Vector2(awayX, awayY);

    public float GrownLandReach => GrownReachOf(grownRadius);

    public float GrownReachOf(float r) => r * grownStretch * (1f + grownRough * 1.6f);

    public static Vector3 ClimateOf(int worldSeed, int i, int j)
    {
        int square = Key(i, j);
        float U(int k) => Seeded.Unit(worldSeed, square, 40 + k);
        float z = j * Square, x = i * Square;
        float warm = Mathf.Clamp01(WarmthAt(z) + (U(0) - 0.5f) * 0.15f);
        float wet = Mathf.Clamp01(0.5f + 0.4f * Broad(worldSeed, x, z, 3) + (U(1) - 0.5f) * 0.2f);
        float strange = Mathf.Clamp01(StrangenessAt(x, z) + (U(2) - 0.5f) * 0.4f);
        return new Vector3(warm, wet, strange);
    }

    public static float WarmthAt(float z) => Mathf.Clamp01(z > 0f ? HomeWarmth * (1f - z / World.North) : HomeWarmth + (1f - HomeWarmth) * z / World.South);

    public static float StrangenessAt(float x, float z) => Mathf.Clamp01(HomeCalm + 0.7f * Mathf.Pow(new Vector2(World.Toward(0f, x), z).magnitude / 1000f / StrangeFarKm, 0.8f));

    public static int Key(int i, int j) => (i + 4096) * 8192 + (j + 4096);

    public static float Broad(int worldSeed, float x, float z, int salt, float cell = 30000f)
    {
        float fx = x / cell, fz = z / cell;
        int ix = Mathf.FloorToInt(fx), iz = Mathf.FloorToInt(fz);
        float tx = fx - ix, tz = fz - iz;
        tx = tx * tx * (3f - 2f * tx);
        tz = tz * tz * (3f - 2f * tz);
        float V(int a, int b) => Seeded.Unit(worldSeed, Key(a, b), 7 + salt) * 2f - 1f;
        return Mathf.Lerp(Mathf.Lerp(V(ix, iz), V(ix + 1, iz), tx), Mathf.Lerp(V(ix, iz + 1), V(ix + 1, iz + 1), tx), tz);
    }

    float P(int k) => Seeded.Plan(seed, k);

    void Fill()
    {
        var b = biome;
        form = b.forms[Mathf.Min(b.forms.Length - 1, (int)(P(1) * b.forms.Length))];
        float size = P(2);
        if (scale == IslandScale.Unset) scale = ScaleOf(P(20));
        var range = Radii(scale);
        float leaning = Mathf.Lerp(0.8f, 1.25f, Mathf.InverseLerp(100f, 500f, (b.radius.x + b.radius.y) * 0.5f));
        radius = Mathf.Lerp(range.x, range.y, size) * leaning;
        stretch = form == Landform.Twins ? Mathf.Lerp(1.6f, 2.2f, P(3)) : Mathf.Lerp(1f, scale == IslandScale.Huge ? 1.5f : 1.8f, P(3));
        turn = P(4) * Mathf.PI;
        rough = Mathf.Lerp(0.15f, 0.42f, P(5));
        peak = Mathf.Lerp(b.peak.x, b.peak.y, Mathf.Lerp(size, P(6), 0.5f)) * Mathf.Lerp(0.35f, 1.7f, Mathf.InverseLerp(25f, 950f, radius));
        if (scale == IslandScale.Islet) peak = Mathf.Min(peak, radius * 0.6f);
        if (form == Landform.Shelf) peak = Mathf.Min(peak, 12f);
        beaches = 1 + (int)(P(7) * P(7) * MostBeaches);
        beachArc = Mathf.Lerp(28f, 80f, P(8));
        beachBearing = P(9) * 360f;
        cliffs = Mathf.Clamp01(b.cliffShare + (P(10) - 0.5f) * 0.4f);
        float reefRoll = P(11);
        reef = reefRoll >= b.reefShare ? ReefKind.None : reefRoll < b.reefShare * 0.55f ? ReefKind.Barrier : ReefKind.Fringing;
        reefOut = reef == ReefKind.Barrier ? Mathf.Lerp(60f, 160f, P(12)) : Mathf.Lerp(18f, 36f, P(12));
        reefWidth = Mathf.Lerp(12f, 30f, P(13));
        lagoon = Mathf.Lerp(1.8f, 6f, P(14));
        if (Big(scale)) FillBig(size, range);
    }

    public static bool Big(IslandScale scale) => scale >= IslandScale.Broad;

    void FillBig(float size, Vector2 range)
    {
        form = Landform.Valleys;
        stretch = Mathf.Lerp(1f, 1.25f, P(3));
        rough = Mathf.Lerp(0.12f, 0.26f, P(5));
        radius = Mathf.Min(Mathf.Lerp(range.x, range.y, size), MostLandReach / (stretch * (1f + rough * 1.6f)));
        peak = Mathf.Clamp(Mathf.Lerp(biome.peak.x, biome.peak.y, Mathf.Lerp(0.4f, 1f, P(6))) * 1.7f, LeastBigPeak + 20f * size, IslandValleys.MostPeak);
        beaches = FewestBigBeaches + (int)(float)(P(7) * (MostBigBeaches - FewestBigBeaches + 1));
        beachArc = Mathf.Lerp(BigArcMetresFrom, BigArcMetresTo, P(8)) / radius * Mathf.Rad2Deg;
    }

    public IslandRecipe Resized(IslandScale to)
    {
        var r = Of(biome, seed, to);
        r.warmth = warmth;
        r.wetness = wetness;
        r.strangeness = strangeness;
        return r;
    }

    public static IslandScale ScaleOf(float roll) => roll < 0.14f ? IslandScale.Islet : roll < 0.44f ? IslandScale.Small : roll < 0.76f ? IslandScale.Medium : roll < 0.94f ? IslandScale.Large : IslandScale.Huge;

    public static Vector2 Radii(IslandScale scale)
    {
        switch (scale)
        {
            case IslandScale.Islet: return new Vector2(25f, 60f);
            case IslandScale.Small: return new Vector2(60f, 150f);
            case IslandScale.Medium: return new Vector2(150f, 300f);
            case IslandScale.Large: return new Vector2(300f, 560f);
            case IslandScale.Broad: return new Vector2(950f, 1350f);
            case IslandScale.Vast: return new Vector2(1450f, 1850f);
            default: return new Vector2(560f, 900f);
        }
    }

    public static float PeakForRadius(float radius) => Mathf.Lerp(0.35f, 1.7f, Mathf.InverseLerp(25f, 950f, radius));

    public IslandRecipe Bare()
    {
        var r = (IslandRecipe)MemberwiseClone();
        r.grownX = r.grownY = r.grownRadius = r.grownPeak = r.grownTurn = r.grownStretch = r.grownRough = r.grownLand = r.awayX = r.awayY = r.keepFrom = 0f;
        r.grownSeed = 0;
        return r;
    }

    public IslandRecipe Copied()
    {
        var r = (IslandRecipe)MemberwiseClone();
        (r.old, r.first, r.oldShore) = (null, null, null);
        return r;
    }

    public IslandRecipe Young()
    {
        if (Years == 0) return this;
        var r = Copied();
        r.oldShore = OldShore();
        r.Years = 0;
        return r;
    }

    public IslandRecipe NeverWorn()
    {
        if (!aged) return this;
        var r = Copied();
        r.NeverAged();
        return r;
    }

    public IslandRecipe WithBeachesInBays()
    {
        var r = (IslandRecipe)MemberwiseClone();
        r.beachesInBays = true;
        return r;
    }

    public IslandRecipe GrownLand()
    {
        var r = Bare();
        r.seed = grownSeed;
        r.radius = grownRadius;
        r.peak = grownPeak;
        r.turn = grownTurn;
        r.stretch = grownStretch;
        r.rough = grownRough;
        r.form = form == Landform.Shelf || biome?.id == WorldSites.GiantBiome ? form : grownRadius >= GrownValleysFrom && grownPeak >= GrownValleysPeak ? Landform.Valleys : Landform.Rolling;
        r.reef = ReefKind.None;
        r.bays = GrownBays;
        r.beachBearing = Seeded.Plan(grownSeed, 951) * 360f;
        r.scale = grownRadius > Radii(IslandScale.Large).y ? IslandScale.Huge : grownRadius > Radii(IslandScale.Medium).y ? IslandScale.Large : IslandScale.Medium;
        return r;
    }

    public float EstimatedLand => Grown ? grownLand : OwnEstimatedLand;

    public float OwnEstimatedLand => Mathf.PI * radius * radius * stretch * (form == Landform.Twins ? 0.62f : form == Landform.Crescent ? 0.55f : 0.8f);

    public float OwnReach => radius * stretch * (1f + rough * 1.6f) + (reef != ReefKind.None ? reefOut + reefWidth : 0f) + 140f;

    public float Reach => Grown ? Mathf.Max(OwnReach, GrownAt.magnitude + GrownLandReach + 140f) : OwnReach;

    public string Line() => $"{biome.name} ({biome.id}), {scale} {form}, {radius:0} m x{stretch:0.0}, peak {peak:0} m, {beaches} beach{(beaches == 1 ? "" : "es")}, cliffs {cliffs:0.00}, reef {reef}";
}
