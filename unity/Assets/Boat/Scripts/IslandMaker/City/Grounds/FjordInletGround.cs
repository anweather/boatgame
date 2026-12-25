using System;
using System.Threading.Tasks;
using UnityEngine;

// The head of a fjord island's second inlet (FjordIsland, C168) as a ground a settlement's maker is handed (#1595): ground no hand ever placed a village on, a square of it round the inlet's delta in the island's site frame, its heights held on a one-metre grid and its cover on a two-metre one, with the island's own prevailing weather. DrawnSettlementGround is any ground a maker is handed as the ground worked under a plan (WorkedGround), so a plan laid on a made island is cut, walled and stepped as one on a test ground is.
public sealed class FjordInletGround : ISettlementGround
{
    public const float Half = 320f, HeightStep = 1f, CoverStep = 2f;

    readonly FjordIsland island;
    readonly Vector2 from;
    readonly int heightsAcross, coversAcross;
    readonly float[] heights;
    readonly FjordCover[] covers;

    public FjordInletGround(FjordIsland island)
    {
        this.island = island;
        var middle = Vector2.Lerp(island.secondApex, island.SecondEnd, 0.35f);
        from = middle - new Vector2(Half, Half);
        Bounds = new SettlementBounds(from, middle + new Vector2(Half, Half));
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
            for (int i = 0; i < coversAcross; i++) covers[j * coversAcross + i] = island.Cover(island.site.ToIsland(from + new Vector2(i, j) * CoverStep));
        });
    }

    public int Seed => island.seed;
    public SettlementBounds Bounds { get; }
    public float Water => 0f;
    public Vector2 Weather => island.weather;
    public SiteMarks Marks => SiteMarks.None;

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

    public const float StreamDeep = 0.3f;

    public float WaterAt(float x, float z)
    {
        float h = Height(x, z);
        if (h < Water) return Water;
        return CoverAt(x, z) == FjordCover.Water ? h + StreamDeep : float.NegativeInfinity;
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

public sealed class DrawnSettlementGround : ITestGround
{
    readonly ISettlementGround ground;

    public DrawnSettlementGround(ISettlementGround ground, string key, TestPalette palette)
    {
        this.ground = ground;
        Key = key;
        Palette = palette;
    }

    public string Key { get; }
    public float Size => Mathf.Max(ground.Bounds.Size.x, ground.Bounds.Size.y);
    public float Water => ground.Water;
    public TestPalette Palette { get; }

    public float WaterAt(float x, float z) => ground.WaterAt(x, z);

    public float Height(float x, float z) => ground.Height(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow) => ground.Look(x, z);

    public float Folded(float v) => v;

    public TestGroundScatter Scatter() => new();
}
