using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A made island as a ground a settlement is laid on (ISettlementGround) and drawn on (ITestGround), the whole island shifted so that it all lies at positive places (Corner): its own heights, read once in tiles a metre fine, or as the game draws them on its grid where they are handed in (drawn), its own beaches, fields, ways and cliffs as the island maker says them, its woods and stones a stand-in for what the game grows there, kept off what is laid (Kept).
public sealed class IslandHomeGround : ITestGround, ISettlementGround
{
    const int Tile = 32;
    public const float Margin = 40f, BladeSpan = 260f, BrightMost = 0.7f;

    readonly IslandHome home;
    readonly IslandShape shape;
    readonly float span, peak;
    readonly TestPalette palette;
    readonly ConcurrentDictionary<long, float[]> tiles = new();
    readonly Func<Vector2, float> drawn;
    public Func<Vector2, float> kept = _ => 0f;

    public IslandHomeGround(IslandHome home, string key, Func<Vector2, float> drawn = null)
    {
        this.drawn = drawn;
        this.home = home;
        shape = home.shape;
        Key = key;
        span = SpanOf(shape);
        peak = Mathf.Max(shape.recipe.peak, 1f);
        Corner = CornerOf(shape);
        Weather = WorldSites.WeatherFrom(home.worldSeed);
        var b = home.island.recipe.biome;
        static Color Worn(Color c, float by) => new(c.r * by, c.g * by, c.b * by);
        static Color Dulled(Color c) => Worn(c, Mathf.Min(1f, BrightMost / Mathf.Max(c.r, Mathf.Max(c.g, c.b))));
        static Color Quieted(Color c)
        {
            c = Dulled(c);
            float grey = (c.r + c.g + c.b) / 3f;
            return Worn(Color.Lerp(c, new Color(grey, grey, grey * 0.85f), 0.24f), 0.8f);
        }
        Color low = Quieted(b.low.colour), mid = Quieted((b.mid ?? b.low).colour), high = Quieted((b.high ?? b.mid ?? b.low).colour), road = Worn(Dulled((b.road ?? Biomes.PackedEarth).colour), 0.72f), cliff = Dulled((b.cliff ?? b.high ?? b.low).colour), sand = Worn(Dulled(b.beach.colour), 0.84f);
        if (b.id == "whalefall")
        {
            mid = Color.Lerp(low, mid, 0.4f);
            high = Color.Lerp(low, high, 0.6f);
        }
        palette = new TestPalette(low, mid, high, Color.Lerp(Color.Lerp(road, Worn(sand, 0.8f), 0.4f), new Color(0.4f, 0.33f, 0.25f), 0.4f), Worn(sand, 0.62f), Color.Lerp(sand, cliff, 0.45f), Worn(Color.Lerp(sand, new Color(0.3f, 0.4f, 0.38f), 0.4f), 0.8f), cliff, new Color(0.86f, 0.88f, 0.9f), sand);
    }

    static float SpanOf(IslandShape shape) => Mathf.Ceil(shape.recipe.Reach + Margin) * 2f;

    public static Vector2 CornerOf(IslandShape shape) => -Vector2.one * (SpanOf(shape) * 0.5f);

    public Vector2 Corner { get; }
    public string Key { get; }
    public float Size => span;
    public float Water => 0f;
    public int Seed => home.Seed;
    public Vector2 Weather { get; }
    public SettlementBounds Bounds => new(Vector2.zero, Vector2.one * span);
    public SiteMarks Marks => SiteMarks.None;
    public TestPalette Palette => palette;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => Mathf.Clamp(v, 0f, span);
    public float MeshStep => 0.5f;

    public Vector2 Here(Vector2 onIsland) => onIsland - Corner;

    public Vector2 OnIsland(Vector2 here) => here + Corner;

    float[] TileAt(int i, int j) => tiles.GetOrAdd(((long)i << 32) ^ (uint)j, _ =>
    {
        var t = new float[(Tile + 1) * (Tile + 1)];
        for (int b = 0; b <= Tile; b++)
            for (int a = 0; a <= Tile; a++) t[b * (Tile + 1) + a] = shape.Height(OnIsland(new Vector2(i * Tile + a, j * Tile + b)));
        return t;
    });

    public float Height(float x, float z)
    {
        if (drawn != null) return drawn(OnIsland(new Vector2(x, z)));
        x = Mathf.Clamp(x, 0f, span - 0.001f);
        z = Mathf.Clamp(z, 0f, span - 0.001f);
        int i = (int)x / Tile, j = (int)z / Tile;
        float u = x - i * Tile, v = z - j * Tile;
        int a = (int)u, b = (int)v, k = b * (Tile + 1) + a;
        var t = TileAt(i, j);
        return Mathf.Lerp(Mathf.Lerp(t[k], t[k + 1], u - a), Mathf.Lerp(t[k + Tile + 1], t[k + Tile + 2], u - a), v - b);
    }

    public bool Wet(float x, float z)
    {
        float h = Height(x, z);
        if (h < Water + TestSettlementGround.WetWithin) return true;
        var p = OnIsland(new Vector2(x, z));
        if (shape.LakeOn(p) != null) return true;
        foreach (var r in shape.rivers)
            if (r.InWater(p, h)) return true;
        return false;
    }

    public TestLook Look(float x, float z) => TestGrounds.LookAt(this, x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.15f) return new TestLook(0.45f, 0f, 0f, 0f, 0f, sand: 0.55f);
        float broad = TestGround.Noise(x / 19f, z / 19f, 9711), broken = TestGround.Noise(x / 5f, z / 5f, 9713), fine = TestGround.Noise(x / 1.3f, z / 1.3f, 9715);
        var p = OnIsland(new Vector2(x, z));
        if (height > 0.3f && shape.LakeOn(p) != null) return new TestLook(1f, 0f, 0f, 0f, 0f);
        float beach = height < IslandShape.BeachBelow + 0.6f ? shape.BeachAt(p) : 0f;
        float sand = Mathf.Max(Mathf.Clamp01((beach - IslandShape.BeachFrom) * 4f) * Mathf.Clamp01((IslandShape.BeachBelow - height + 0.5f * broken) / 0.6f), Mathf.Clamp01((0.85f - height + 0.3f * broken + 0.15f * fine) / 0.45f));
        float rock = Mathf.Clamp01((slope - 0.78f + 0.2f * broken) / 0.3f) * (1f - 0.6f * sand);
        sand *= 1f - rock;
        float wrack = sand * Mathf.Clamp01(1f - Mathf.Abs(height - 0.55f - 0.2f * broken) / 0.13f) * Mathf.Clamp01(0.6f + fine) * 0.6f;
        float left = Mathf.Max(0f, 1f - sand - rock);
        float road = 0f;
        foreach (var w in shape.ways)
            if (w.kind != WayKind.Bridge && w.On(p)) road = Mathf.Clamp01(0.8f + 0.5f * fine);
        float up = Mathf.Clamp01(height / peak), lush = Mathf.Clamp01(1.25f - up * 2.6f + 0.35f * broad + 0.25f * broken), seeding = Mathf.Clamp01((up - 0.55f) * 3f + 0.3f * broad);
        if (road <= 0f && slope < FieldPatch.SteepestField && height > 1.5f && sand < 0.4f)
            foreach (var f in shape.fields)
                if (f.Plot(p, out int crop, out bool hedge))
                {
                    if (hedge) return new TestLook(0f, 0f, 0f, 0f, 1f, 0f);
                    float furrow = 0.5f + 0.5f * Mathf.Sin((x * Mathf.Cos(f.turn) + z * Mathf.Sin(f.turn)) * 2.6f);
                    return (crop % 4) switch
                    {
                        0 => new TestLook(0f, 0f, 0f, (0.62f + 0.3f * furrow) * left, 0.5f, 0f, rock, 0f, sand),
                        1 => new TestLook(0f, 0f, 0f, 0.12f * furrow * left, 0.1f, 1f, rock, 0f, sand),
                        2 => new TestLook(0f, 0f, 0f, 0.3f * furrow * left, 0.8f, 0f, rock, 0f, sand),
                        _ => new TestLook(0f, 0f, 0f, 0.04f * left, 0.35f, 0.4f, rock, 0f, sand),
                    };
                }
        float earth = left * road, shingle = left * 0.12f * Mathf.Clamp01(broken * 2f) + 0.3f * sand * Mathf.Clamp01(fine * 1.5f);
        sand -= Mathf.Min(sand, 0.3f * sand * Mathf.Clamp01(fine * 1.5f)) + wrack;
        return new TestLook(0f, wrack, Mathf.Min(shingle, Mathf.Max(0f, 1f - sand - rock - earth - wrack)), earth, lush, seeding, rock, 0f, sand);
    }

    readonly struct Wood
    {
        public readonly TestTreeKind kind;
        public readonly TestSpecies species;
        public readonly float share, low, high, crown;

        public Wood(TestTreeKind kind, TestSpecies species, float share, float low, float high, float crown)
        {
            this.kind = kind;
            this.species = species;
            this.share = share;
            this.low = low;
            this.high = high;
            this.crown = crown;
        }
    }

    static Wood[] WoodsOf(string biome) => biome switch
    {
        "pines" => new[] { new Wood(TestTreeKind.Conifer, TestSpecies.Pine, 0.5f, 7f, 15f, 0.34f), new Wood(TestTreeKind.Broadleaf, TestSpecies.Birch, 0.08f, 5f, 9f, 0.5f) },
        "downs" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Oak, 0.1f, 6f, 11f, 0.85f), new Wood(TestTreeKind.Shrub, TestSpecies.Gorse, 0.05f, 1.2f, 2.2f, 1.1f) },
        "palms" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Palm, 0.4f, 7f, 13f, 0.55f) },
        "bamboo" or "jungle" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Alder, 0.45f, 7f, 13f, 0.4f) },
        "cone" or "ashgarden" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Alder, 0.2f, 3f, 6f, 0.8f) },
        "moor" => new[] { new Wood(TestTreeKind.Shrub, TestSpecies.Gorse, 0.25f, 0.6f, 1.5f, 1.2f) },
        "thorn" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Holly, 0.06f, 3f, 5f, 1.1f), new Wood(TestTreeKind.Shrub, TestSpecies.Gorse, 0.14f, 0.8f, 1.8f, 1.1f) },
        "mangrove" => new[] { new Wood(TestTreeKind.Broadleaf, TestSpecies.Mangrove, 0.35f, 4f, 7f, 0.9f) },
        _ => new[] { new Wood(TestTreeKind.Shrub, TestSpecies.Gorse, 0.05f, 0.5f, 1.4f, 1.1f) },
    };

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        var woods = WoodsOf(home.island.recipe.biome.id);
        const float cell = 6.5f;
        int n = Mathf.FloorToInt(span / cell);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f + 0.42f * TestGround.Hash(i, j, 9721)) * cell, z = (j + 0.5f + 0.42f * TestGround.Hash(i, j, 9723)) * cell, h = Height(x, z);
                if (h < 1.1f) continue;
                float roll = 0.5f + 0.5f * TestGround.Hash(i, j, 9725), pick = 0.5f + 0.5f * TestGround.Hash(i, j, 9727), clump = Mathf.Clamp01(0.45f + 1.5f * TestGround.Noise(x / 38f, z / 38f, 9729));
                foreach (var w in woods)
                {
                    float share = w.share * clump * Mathf.Clamp01(1.4f - h / peak);
                    if (roll >= share)
                    {
                        roll -= share;
                        continue;
                    }
                    var at = new Vector2(x, z);
                    if (kept(at) > 0f || TestGrounds.Slope(this, x, z) > 0.75f) break;
                    var look = TestGrounds.LookAt(this, x, z);
                    if (look.sand + look.rock + look.earth + look.bed > 0.35f || InAField(at)) break;
                    float high = Mathf.Lerp(w.low, w.high, pick);
                    s.trees.Add(new TestTree(new Vector3(x, h - 0.15f, z), high, high * w.crown, high * 0.022f + 0.06f, 4f * TestGround.Hash(i, j, 9731), 360f * pick, 0.5f + 0.5f * TestGround.Hash(i, j, 9733), w.kind, w.species, w.kind == TestTreeKind.Conifer ? 0.12f : 0.3f));
                    break;
                }
            }
        const float fine = 1.9f;
        var middle = Here(home.site.at);
        int half = Mathf.CeilToInt(BladeSpan * 0.5f / fine);
        for (int j = -half; j <= half; j++)
            for (int i = -half; i <= half; i++)
            {
                float x = middle.x + (i + 0.45f * TestGround.Hash(i, j, 9741)) * fine, z = middle.y + (j + 0.45f * TestGround.Hash(i, j, 9743)) * fine, h = Height(x, z);
                if (h < 0.15f || kept(new Vector2(x, z)) > 0.3f) continue;
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 9745), v = 0.5f + 0.5f * TestGround.Hash(i, j, 9747), slope = TestGrounds.Slope(this, x, z);
                if (u < 0.025f + 0.3f * Mathf.Clamp01(slope - 0.35f) + (h < 1.4f ? 0.05f : 0f)) s.stones.Add(BiomeGrounds.Stone(new Vector3(x, h, z), Mathf.Lerp(0.1f, 0.9f, v * v * v), 0.62f, 360f * u, 0.55f + 0.4f * v, i + j));
                else if (u > 0.72f && h > 1f && slope < 0.7f && TestGrounds.LookAt(this, x, z) is var l && l.sand + l.earth + l.rock < 0.4f) s.tufts.Add(new TestTuft(new Vector3(x, h, z), 0.3f + 0.4f * v, 0.3f + 0.45f * v, 360f * v, 0.3f + 0.5f * u, TestTuftKind.Tussock));
            }
        return s;
    }

    bool InAField(Vector2 at)
    {
        var p = OnIsland(at);
        foreach (var f in shape.fields)
            if (f.Holds(p)) return true;
        return false;
    }
}
