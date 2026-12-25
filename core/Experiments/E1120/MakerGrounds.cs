// The grounds the village maker experiment hands its maker (#1120): the fjord test ground as the game hands it with the weather's way as a site mark, and a made fjord island's second inlet head read through a cached height and cover grid in the island's site frame, each with the cover the pictures tint it by.
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class MakerGround
{
    public readonly string name;
    public readonly ISettlementGround ground;
    public readonly Func<float, float, FjordCover> cover;

    public MakerGround(string name, ISettlementGround ground, Func<float, float, FjordCover> cover)
    {
        this.name = name;
        this.ground = ground;
        this.cover = cover;
    }

    public const string Weather = "weather";

    public static MakerGround TestFjord()
    {
        var marks = new SiteMarks().Point(Weather, FjordIsland.For(1).weather);
        var g = new TestSettlementGround(new FjordTestGround(), FjordGround.Height, marks, seed: 1);
        return new MakerGround("the fjord test ground", g, FjordGround.Cover);
    }

    public static MakerGround Island(int seed)
    {
        var island = FjordIsland.For(seed);
        var g = new IslandSecondHead(island);
        return new MakerGround($"fjord island {seed}, second inlet", g, g.CoverAt);
    }
}

public sealed class IslandSecondHead : ISettlementGround
{
    public const float Half = 320f, HeightStep = 1f, CoverStep = 2f;

    readonly FjordIsland island;
    readonly Vector2 from;
    readonly int heightsAcross, coversAcross;
    readonly float[] heights;
    readonly FjordCover[] covers;

    public IslandSecondHead(FjordIsland island)
    {
        this.island = island;
        var middle = Vector2.Lerp(island.secondApex, island.SecondEnd, 0.35f);
        from = middle - new Vector2(Half, Half);
        Bounds = new SettlementBounds(from, middle + new Vector2(Half, Half));
        Seed = island.seed;
        Marks = new SiteMarks().Point(MakerGround.Weather, island.weather);
        heightsAcross = Mathf.RoundToInt(2f * Half / HeightStep) + 2;
        coversAcross = Mathf.RoundToInt(2f * Half / CoverStep) + 2;
        heights = new float[heightsAcross * heightsAcross];
        covers = new FjordCover[coversAcross * coversAcross];
        Parallel.For(0, heightsAcross, j =>
        {
            for (int i = 0; i < heightsAcross; i++) heights[j * heightsAcross + i] = island.Height(island.site.ToIsland(from + new Vector2(i, j) * HeightStep));
        });
        Parallel.For(0, coversAcross, j =>
        {
            for (int i = 0; i < coversAcross; i++) covers[j * coversAcross + i] = FjordCovers.Cover(island, island.site.ToIsland(from + new Vector2(i, j) * CoverStep));
        });
    }

    public int Seed { get; }
    public SettlementBounds Bounds { get; }
    public float Water => 0f;
    public Vector2 Weather => island.weather;
    public SiteMarks Marks { get; }

    public float Height(float x, float z)
    {
        float u = Mathf.Clamp((x - from.x) / HeightStep, 0f, heightsAcross - 1.001f), v = Mathf.Clamp((z - from.y) / HeightStep, 0f, heightsAcross - 1.001f);
        int i = (int)u, j = (int)v;
        float fu = u - i, fv = v - j;
        int k = j * heightsAcross + i;
        float a = heights[k] + (heights[k + 1] - heights[k]) * fu;
        float b = heights[k + heightsAcross] + (heights[k + heightsAcross + 1] - heights[k + heightsAcross]) * fu;
        return a + (b - a) * fv;
    }

    public FjordCover CoverAt(float x, float z)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((x - from.x) / CoverStep), 0, coversAcross - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - from.y) / CoverStep), 0, coversAcross - 1);
        return covers[j * coversAcross + i];
    }

    public float WaterAt(float x, float z)
    {
        float h = Height(x, z);
        if (h < Water) return Water;
        return CoverAt(x, z) == FjordCover.Water ? h + 0.3f : float.NegativeInfinity;
    }

    public bool Wet(float x, float z) => WaterAt(x, z) >= Height(x, z) - TestSettlementGround.WetWithin;

    public TestLook Look(float x, float z) => CoverAt(x, z) switch
    {
        FjordCover.Water => new TestLook(1f, 0f, 0f, 0f, 0f),
        FjordCover.Mud => new TestLook(0f, 1f, 0f, 0f, 0f),
        FjordCover.Sand => new TestLook(0f, 0f, 0f, 0f, 0f, sand: 1f),
        FjordCover.Shingle => new TestLook(0f, 0f, 1f, 0f, 0f),
        FjordCover.Scree => new TestLook(0f, 0f, 0.4f, 0f, 0f, rock: 0.6f),
        FjordCover.Rock or FjordCover.Slab => new TestLook(0f, 0f, 0f, 0f, 0f, rock: 1f),
        FjordCover.Snow => new TestLook(0f, 0f, 0f, 0f, 0f, snow: 1f),
        _ => new TestLook(0f, 0f, 0f, 0.2f, 0.8f),
    };
}
