using System.Collections.Generic;
using UnityEngine;

// The test grounds by biome (C143, the user 2026-12-08: "If we solve one, move on to a new biome"): each a 400 m square of hand-shaped ground behind one face (ITestGround: its heights, its cover as a TestLook, the colours its cover is drawn in, its water's level, what lies on it and the trees that stand on it), chosen by its key (the river valley, "valley", by default; "forest", ...), so the one scene and the one views tool draw whichever is in use. Every unevenness is a fixed hash of the place, never a seed.
public interface ITestGround
{
    string Key { get; }
    float Size { get; }
    float Water { get; }
    float WaterAt(float x, float z);
    TestPalette Palette { get; }
    float Height(float x, float z);
    TestLook Look(float x, float z, float height, float slope, float hollow);
    float Folded(float v);
    float FoldBand => BiomeGrounds.FoldBand;
    TestGroundScatter Scatter();
    bool Granite => false;
    float Ragged => 0f;
    bool Rippled => false;
    bool Littered => false;
    float MeshStep => 1f;
    KitMesh Built() => null;

    KitMesh Built(KitLevel level) => null;
}

public readonly struct TestPalette
{
    public readonly Color lush, dry, seeding, earth, wet, shingle, bed, rock, snow, sand;

    public TestPalette(Color lush, Color dry, Color seeding, Color earth, Color wet, Color shingle, Color bed)
        : this(lush, dry, seeding, earth, wet, shingle, bed, shingle, new Color(0.86f, 0.88f, 0.9f), seeding)
    {
    }

    public TestPalette(Color lush, Color dry, Color seeding, Color earth, Color wet, Color shingle, Color bed, Color rock, Color snow, Color sand)
    {
        this.lush = lush;
        this.dry = dry;
        this.seeding = seeding;
        this.earth = earth;
        this.wet = wet;
        this.shingle = shingle;
        this.bed = bed;
        this.rock = rock;
        this.snow = snow;
        this.sand = sand;
    }

    public Color Of(TestLook l)
    {
        var grass = Color.Lerp(Color.Lerp(dry, lush, l.lush), seeding, l.seeding * 0.55f);
        float g = l.Grass;
        return new Color(grass.r * g + earth.r * l.earth + wet.r * l.mud + shingle.r * l.shingle + bed.r * l.bed + rock.r * l.rock + snow.r * l.snow + sand.r * l.sand,
            grass.g * g + earth.g * l.earth + wet.g * l.mud + shingle.g * l.shingle + bed.g * l.bed + rock.g * l.rock + snow.g * l.snow + sand.g * l.sand,
            grass.b * g + earth.b * l.earth + wet.b * l.mud + shingle.b * l.shingle + bed.b * l.bed + rock.b * l.rock + snow.b * l.snow + sand.b * l.sand, g);
    }
}

public enum TestTreeKind { Conifer, Broadleaf, Snag, Log, Shrub, Mat, Hedge }

public enum TestSpecies { Spruce, Pine, Larch, Oak, Beech, Birch, Alder, Holly, Gorse, Mangrove, Palm, Breadfruit }

public readonly struct TestTree
{
    public readonly Vector3 foot;
    public readonly float height, crown, girth, lean, turn, tone, clear;
    public readonly TestTreeKind kind;
    public readonly TestSpecies species;

    public TestTree(Vector3 foot, float height, float crown, float girth, float lean, float turn, float tone, TestTreeKind kind, TestSpecies species, float clear)
    {
        this.foot = foot;
        this.height = height;
        this.crown = crown;
        this.girth = girth;
        this.lean = lean;
        this.turn = turn;
        this.tone = tone;
        this.kind = kind;
        this.species = species;
        this.clear = clear;
    }

    public bool Living => kind == TestTreeKind.Conifer || kind == TestTreeKind.Broadleaf;
}

public static class TestGrounds
{
    public const string Valley = "valley";

    static readonly Dictionary<string, ITestGround> all = new()
    {
        [Valley] = new RiverValleyGround(),
        [ForestGround.Key] = new ForestGround(),
        [TundraTestGround.Key] = new TundraTestGround(),
        [MountainTestGround.Key] = new MountainTestGround(),
        [CoastalTestGround.Key] = new CoastalTestGround(),
        [FieldGround.Key] = new FieldGround(),
        [FjordTestGround.Key] = new FjordTestGround(),
        [ValleyEarthwork.Key] = ValleyEarthwork.Make(),
        [FishingQuarter.Key] = FishingQuarterDrawn.Make(),
        [FjordVillage.Key] = VillageGround.Make(new FjordTestGround(), () => TestGroundVillages.Plan(FjordVillage.Key), FjordVillage.Key),
        [CoastalVillage.Key] = VillageGround.Make(new CoastalTestGround(), () => TestGroundVillages.Plan(CoastalVillage.Key), CoastalVillage.Key),
        [MountainVillage.Key] = VillageGround.Make(new MountainTestGround(), () => TestGroundVillages.Plan(MountainVillage.Key), MountainVillage.Key),
        [FieldVillage.Key] = VillageGround.Make(new FieldGround(), () => TestGroundVillages.Plan(FieldVillage.Key), FieldVillage.Key),
        [ForestVillage.Key] = VillageGround.Make(new ForestGround(), () => TestGroundVillages.Plan(ForestVillage.Key), ForestVillage.Key),
        [TundraVillage.Key] = VillageGround.Make(new TundraTestGround(), () => TestGroundVillages.Plan(TundraVillage.Key), TundraVillage.Key),
        [FjordTown.Key] = VillageGround.Make(new ClearedGround(new FjordTestGround(), FjordTown.GroundSize, () => TestGroundVillages.Plan(FjordTown.Key)), () => TestGroundVillages.Plan(FjordTown.Key), FjordTown.Key),
        [StiltGround.High] = new StiltGround(StiltGround.High, 0f),
        [StiltGround.Low] = new StiltGround(StiltGround.Low, -StiltGround.Range),
        [StiltQuarter.Key] = StiltGround.Laid(StiltQuarter.Key, false),
        [StiltQuarter.LowKey] = StiltGround.Laid(StiltQuarter.LowKey, true),
        [CapLanding.Key] = CapLanding.Drawn(),
        [ChalkQuarter.Key] = ChalkQuarter.Drawn(),
        [ChalkQuarter.KeyOf(1)] = ChalkQuarter.Drawn(1),
        [ChalkQuarter.KeyOf(3)] = ChalkQuarter.Drawn(3),
        [ChalkQuarter.KeyOf(4)] = ChalkQuarter.Drawn(4),
        [ChalkQuarter.KeyOf(5)] = ChalkQuarter.Drawn(5),
    };

    public static ITestGround Current { get; private set; } = all[Valley];

    public static IEnumerable<string> Keys => all.Keys;

    public static void Add(string key, ITestGround ground) => all[key] = ground;

    public static ITestGround Of(string key) => all.TryGetValue(key, out var g) ? g : null;

    public static ITestGround Use(string key)
    {
        Current = Of(key) ?? throw new KeyNotFoundException($"no test ground {key}");
        return Current;
    }

    public static float Slope(ITestGround g, float x, float z)
    {
        const float h = 1f;
        float dx = (g.Height(x + h, z) - g.Height(x - h, z)) / (2f * h);
        float dz = (g.Height(x, z + h) - g.Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Hollow(ITestGround g, float x, float z)
    {
        const float h = 6f;
        float around = (g.Height(x + h, z) + g.Height(x - h, z) + g.Height(x, z + h) + g.Height(x, z - h)) * 0.25f;
        return around - g.Height(x, z);
    }

    public const float FaceFrom = 0.9f, FaceFull = 1.4f, FootDark = 0.45f, MarkHigh = 2.5f, MarkDark = 0.5f;
    public static readonly float[] FaceReach = { 3f, 7f, 13f, 20f };

    public static float FootShade(float above, float below) => 1f - FootDark * Mathf.Pow(Mathf.Clamp01(above / (above + below + 1f)), 1.5f);

    public static float MarkShade(float x, float z, float aboveWater)
    {
        if (aboveWater < 0f) return 1f;
        float top = MarkHigh * (0.6f + 0.4f * TestGround.Noise(x / 7f, z / 7f, 2211) + 0.2f * TestGround.Noise(x / 1.5f, z / 1.5f, 2213));
        return aboveWater > top ? 1f : 1f - MarkDark * Mathf.Clamp01((top - aboveWater) / 0.4f);
    }

    public static float FaceShade(float x, float z, float slope, float height, float highest, float lowest, float water)
    {
        float face = Mathf.Clamp01((slope - FaceFrom) / (FaceFull - FaceFrom));
        if (face <= 0f) return 1f;
        float shade = FootShade(highest - height, height - lowest) * MarkShade(x, z, height - water);
        return Mathf.Lerp(1f, shade, face);
    }

    public static Vector2 Rag(float x, float z, float reach, int salt) =>
        reach * new Vector2(TestGround.Noise(x / 9f, z / 9f, salt) + 0.5f * TestGround.Noise(x / 2.5f, z / 2.5f, salt + 1),
            TestGround.Noise(x / 9f, z / 9f, salt + 2) + 0.5f * TestGround.Noise(x / 2.5f, z / 2.5f, salt + 3));

    public static TestLook LookAt(ITestGround g, float x, float z)
    {
        float h = g.Height(x, z);
        return g.Look(x, z, h, Slope(g, x, z), Hollow(g, x, z));
    }
}

public sealed class RiverValleyGround : ITestGround
{
    static TestPalette? colours;
    public static readonly Color Crag = new(0.3f, 0.3f, 0.28f);

    public static TestPalette Colours => colours ??= Made();

    static TestPalette Made()
    {
        var earth = KitPalette.SwatchOf(KitLook.Earth).colour;
        var shingle = Color.Lerp(KitPalette.SwatchOf(KitLook.Stone).colour, earth, 0.25f);
        return new TestPalette(new Color(0.17f, 0.3f, 0.08f), new Color(0.34f, 0.37f, 0.16f), new Color(0.5f, 0.46f, 0.3f), earth, new Color(earth.r * 0.5f, earth.g * 0.5f, earth.b * 0.5f), shingle, new Color(0.22f, 0.2f, 0.15f),
            Crag, new Color(0.86f, 0.88f, 0.9f), new Color(0.5f, 0.46f, 0.3f));
    }

    public string Key => TestGrounds.Valley;
    public float Size => TestGround.Size;
    public float Water => TestGround.Water;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => TestGround.Height(x, z);
    public TestLook Look(float x, float z, float height, float slope, float hollow) => TestGround.Look(x, z, height, slope, hollow);
    public float Folded(float v) => TestGround.Folded(v);
    public TestGroundScatter Scatter() => TestGroundScatter.Make();
}
