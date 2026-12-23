using System;
using UnityEngine;

// The ground a settlement's maker is handed, filled three ways (D56, C162): from a test ground (its own heights as its makers read them, its water, its look and its site marks: SettlementGrounds holds one for each), from the home island's plan (PlannedSettlementGround, in MadeIslands, which sees the islands' plan) and from a made island's shape (IslandShape), with a site ground stamped in or not: a plan laid in a site ground's own frame is handed the site's heights inside its kept ground and the island's blended in outside it. TestGroundVillages are the test grounds' villages and quarter laid on their own grounds, each once, and each one's settlement plan.
public sealed class TestSettlementGround : ISettlementGround
{
    public const float WetWithin = 0.02f;

    readonly ITestGround drawn;
    readonly Func<float, float, float> height, waterAt;
    readonly Func<float, float, bool> wet;

    public TestSettlementGround(ITestGround drawn, Func<float, float, float> height, SiteMarks marks, Func<float, float, float> waterAt = null, Func<float, float, bool> wet = null, int seed = 0, Vector2 weather = default)
    {
        this.drawn = drawn;
        this.height = height;
        this.waterAt = waterAt ?? drawn.WaterAt;
        this.wet = wet;
        Marks = marks ?? SiteMarks.None;
        Seed = seed;
        Weather = weather.normalized;
        Bounds = new SettlementBounds(Vector2.zero, new Vector2(drawn.Size, drawn.Size));
    }

    public int Seed { get; }
    public SettlementBounds Bounds { get; }
    public float Water => drawn.Water;
    public Vector2 Weather { get; }
    public SiteMarks Marks { get; }

    public float Height(float x, float z) => height(x, z);

    public float WaterAt(float x, float z) => waterAt(x, z);

    public bool Wet(float x, float z) => wet != null ? wet(x, z) : WaterAt(x, z) >= Height(x, z) - WetWithin || Height(x, z) < Water;

    public TestLook Look(float x, float z) => TestGrounds.LookAt(drawn, x, z);
}

public sealed class ShapedSettlementGround : ISettlementGround
{
    readonly IslandShape shape;
    readonly SiteGround site;

    public ShapedSettlementGround(IslandShape shape, int seed, SettlementBounds bounds, SiteGround site = null, SiteMarks marks = null)
    {
        this.shape = shape;
        this.site = site;
        Seed = seed;
        Weather = site == null ? WorldSites.WeatherFrom(seed) : site.SiteWay(WorldSites.WeatherFrom(seed)).normalized;
        Bounds = bounds;
        Marks = marks ?? SiteMarks.None;
    }

    public int Seed { get; }
    public SettlementBounds Bounds { get; }
    public float Water => 0f;
    public Vector2 Weather { get; }
    public SiteMarks Marks { get; }

    public Vector2 OnIsland(float x, float z) => site == null ? new Vector2(x, z) : site.ToIsland(new Vector2(x, z));

    public float Height(float x, float z)
    {
        if (site == null) return shape.Height(new Vector2(x, z));
        float w = SiteGround.WeightAt(site.Outside(new Vector2(x, z)), site.blend);
        if (w < 1f && ReferenceEquals(shape.site, site)) return shape.Height(site.ToIsland(new Vector2(x, z)));
        if (w >= 1f) return site.height(x, z);
        float own = shape.Height(site.ToIsland(new Vector2(x, z)));
        return w <= 0f ? own : w * site.height(x, z) + (1f - w) * own;
    }

    public float WaterAt(float x, float z) => Height(x, z) < Water ? Water : float.NegativeInfinity;

    public bool Wet(float x, float z) => WaterAt(x, z) >= Height(x, z) - TestSettlementGround.WetWithin;

    public TestLook Look(float x, float z) => SettlementLooks.Of(shape.GroundAt(OnIsland(x, z)));
}

public static class SettlementLooks
{
    public const float BeachTop = 1.5f;

    public static TestLook Of(IslandGround ground) => ground switch
    {
        IslandGround.Deep or IslandGround.Shallows or IslandGround.Reef or IslandGround.Lake or IslandGround.River => new TestLook(1f, 0f, 0f, 0f, 0f),
        IslandGround.Beach => new TestLook(0f, 0f, 0f, 0f, 0f, sand: 1f),
        IslandGround.Cliff => new TestLook(0f, 0f, 0f, 0f, 0f, rock: 1f),
        IslandGround.High => new TestLook(0f, 0f, 0f, 0f, 0.3f, 0.2f, 0.5f),
        IslandGround.Road => new TestLook(0f, 0f, 0f, 1f, 0f),
        IslandGround.Field => new TestLook(0f, 0f, 0f, 0.5f, 0.5f),
        _ => new TestLook(0f, 0f, 0f, 0f, 1f),
    };

    public static TestLook ByHeight(float height, float water) =>
        height < water ? new TestLook(1f, 0f, 0f, 0f, 0f) : height < water + BeachTop ? new TestLook(0f, 0f, 0f, 0f, 0f, sand: 1f) : new TestLook(0f, 0f, 0f, 0f, 1f);
}

public static class SettlementGrounds
{
    static readonly Lazy<ISettlementGround> cap = new(() => new TestSettlementGround(new CapLandingGround(), CapLandingGround.HeightAt, new SiteMarks().Point(CapLanding.KnollMark, CapLandingGround.Knoll).Point(CapLanding.PoolMark, CapLandingGround.Pool).Field(CapLanding.InlandMark, CapLandingGround.Inland)));

    public static ISettlementGround Cap => cap.Value;

    public static readonly Vector2 FjordWeather = new(0.99943f, -0.03381f);

    static readonly Lazy<ISettlementGround> fjord = new(() => new TestSettlementGround(new FjordTestGround(), FjordGround.Height, new SiteMarks().Line(FjordTown.FanStream, FjordGround.FanStream), seed: 1, weather: FjordWeather));
    static readonly Lazy<ISettlementGround> stilt = new(() => StiltGround.Handed(false)), stiltLow = new(() => StiltGround.Handed(true));
    static readonly Lazy<ISettlementGround> coastal = new(() => new TestSettlementGround(new CoastalTestGround(), CoastalGround.Height, new SiteMarks().Line("stream", CoastalGround.StreamLine), (x, z) => CoastalGround.At(x, z).water));
    static readonly Lazy<ISettlementGround> field = new(() =>
    {
        var g = (FieldGround)TestGrounds.Of(FieldGround.Key);
        return new TestSettlementGround(g, g.Height, new SiteMarks().Line(FieldVillage.LaneLine, FieldGround.Lane).Number(FieldVillage.LaneHalf, FieldGround.LaneHalf).Line(FieldVillage.Brook, FieldGround.Brook).Point(FieldVillage.Green, FieldGround.Green)
            .Number(FieldVillage.GreenReach, FieldGround.GreenReach).Point(FieldVillage.GreenOak, FieldGroundScatter.GreenOak).Point(FieldVillage.PathFrom, FieldGround.PathFrom).Point(FieldVillage.PathTo, FieldGround.PathTo));
    });
    static readonly Lazy<ISettlementGround> forest = new(() =>
    {
        var g = (ForestGround)TestGrounds.Of(ForestGround.Key);
        return new TestSettlementGround(g, g.Height, SiteMarks.None);
    });
    static readonly Lazy<ISettlementGround> mountain = new(() => new TestSettlementGround(new MountainTestGround(), MountainGround.Height, SiteMarks.None));
    static readonly Lazy<ISettlementGround> tundra = new(() => new TestSettlementGround(new TundraTestGround(), TundraGround.Height, SiteMarks.None, TundraGround.Water, (x, z) => TundraGround.Water(x, z) >= TundraGround.Ground(x, z) - TestSettlementGround.WetWithin));
    static readonly Lazy<ISettlementGround> valley = new(() =>
    {
        var g = TestGrounds.Of(TestGrounds.Valley);
        return new TestSettlementGround(g, g.Height, new SiteMarks().Line("river", TestGround.RiverLine).Field("from river", TestGround.FromRiver).Field("river half", (x, z) => TestGround.HalfAt(TestGround.RiverAt(x, z).along)));
    });

    public static ISettlementGround Fjord => fjord.Value;
    public static ISettlementGround Stilt => stilt.Value;
    public static ISettlementGround StiltLow => stiltLow.Value;
    public static ISettlementGround Coastal => coastal.Value;
    public static ISettlementGround Field => field.Value;
    public static ISettlementGround Forest => forest.Value;
    public static ISettlementGround Mountain => mountain.Value;
    public static ISettlementGround Tundra => tundra.Value;
    public static ISettlementGround Valley => valley.Value;
}

public static class TestGroundVillages
{
    static readonly Lazy<FjordVillagePlan> fjord = new(() => FjordVillage.Make(SettlementGrounds.Fjord));
    static readonly Lazy<FjordTownPlan> town = new(() => FjordTown.Make(Fjord));
    static readonly Lazy<StiltQuarterPlan> stilt = new(() => StiltQuarter.Make(SettlementGrounds.Stilt)), stiltLow = new(() => StiltQuarter.Make(SettlementGrounds.StiltLow));
    static readonly Lazy<CoastalVillagePlan> coastal = new(() => CoastalVillage.Make(SettlementGrounds.Coastal));
    static readonly Lazy<FieldVillage.Plan> field = new(() => FieldVillage.Laid(SettlementGrounds.Field));
    static readonly Lazy<System.Collections.Generic.List<ForestVillage.Pad>> forestPads = new(() => ForestVillage.PadsOn(SettlementGrounds.Forest));
    static readonly Lazy<MountainPad[]> mountainPads = new(() => MountainVillage.PadsOn(SettlementGrounds.Mountain));
    static readonly Lazy<TundraPad[]> tundraPads = new(() => TundraVillage.PadsOn(SettlementGrounds.Tundra));
    static readonly Lazy<QuarterPlan> quarter = new(() => FishingQuarter.Lay(SettlementGrounds.Valley));

    public static FjordVillagePlan Fjord => fjord.Value;
    public static FjordTownPlan Town => town.Value;
    public static StiltQuarterPlan Stilt => stilt.Value;
    public static StiltQuarterPlan StiltLow => stiltLow.Value;

    static readonly Lazy<CapLandingPlan> cap = new(() => CapLanding.Make(SettlementGrounds.Cap));

    public static CapLandingPlan Cap => cap.Value;

    public static CoastalVillagePlan Coastal => coastal.Value;
    public static FieldVillage.Plan Field => field.Value;
    public static System.Collections.Generic.IReadOnlyList<ForestVillage.Pad> ForestPads => forestPads.Value;
    public static MountainPad[] MountainPads => mountainPads.Value;
    public static TundraPad[] TundraPads => tundraPads.Value;
    public static QuarterPlan Quarter => quarter.Value;
    public static QuarterPlan QuarterIfLaid => quarter.IsValueCreated ? quarter.Value : null;

    static readonly System.Collections.Generic.Dictionary<string, Lazy<SettlementPlan>> plans = new()
    {
        [FjordVillage.Key] = new(() => FjordVillage.Settlement(Fjord)),
        [FjordTown.Key] = new(() => FjordTown.Settlement(Town)),
        [StiltQuarter.Key] = new(() => StiltQuarter.Settlement(Stilt, StiltQuarter.Key)),
        [StiltQuarter.LowKey] = new(() => StiltQuarter.Settlement(StiltLow, StiltQuarter.LowKey)),
        [CapLanding.Key] = new(() => CapLanding.Settlement(Cap)),
        [CoastalVillage.Key] = new(() => CoastalVillage.Settlement(Coastal)),
        [FieldVillage.Key] = new(() => FieldVillage.Settlement(Field)),
        [ForestVillage.Key] = new(() => ForestVillage.Settlement(ForestPads)),
        [MountainVillage.Key] = new(() => MountainVillage.Settlement(MountainPads)),
        [TundraVillage.Key] = new(() => TundraVillage.Settlement(TundraPads)),
        [FishingQuarter.Key] = new(() => FishingQuarter.Settlement(Quarter)),
    };

    public static System.Collections.Generic.IEnumerable<string> Keys => plans.Keys;

    public static void Add(string key, Func<SettlementPlan> plan) => plans[key] = new Lazy<SettlementPlan>(plan);

    public static SettlementPlan Plan(string key) => plans[key].Value;
}
