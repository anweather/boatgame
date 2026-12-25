// The ground the grown village experiment (#1495) fits a grown plan to: a made fjord island's second inlet head (FjordIsland, C168), heights on a cached 1 m grid and its water on a 2 m grid in the island's site frame, with each point's distance to the water.
using System.Threading.Tasks;
using UnityEngine;

public sealed class InletGround : ISettlementGround
{
    public const float Half = 320f, HeightStep = 1f, WaterStep = 2f;

    public readonly FjordIsland island;
    public readonly Vector2 from, to;
    readonly int heightsAcross, watersAcross;
    readonly float[] heights;
    readonly bool[] water;
    readonly float[] toWater;

    public InletGround(int seed)
    {
        island = FjordIsland.For(seed);
        var middle = Vector2.Lerp(island.secondApex, island.SecondEnd, 0.35f);
        from = middle - new Vector2(Half, Half);
        to = middle + new Vector2(Half, Half);
        heightsAcross = Mathf.RoundToInt(2f * Half / HeightStep) + 2;
        watersAcross = Mathf.RoundToInt(2f * Half / WaterStep) + 2;
        heights = new float[heightsAcross * heightsAcross];
        water = new bool[watersAcross * watersAcross];
        toWater = new float[watersAcross * watersAcross];
        Parallel.For(0, heightsAcross, j =>
        {
            for (int i = 0; i < heightsAcross; i++) heights[j * heightsAcross + i] = island.Height(island.site.ToIsland(from + new Vector2(i, j) * HeightStep));
        });
        Parallel.For(0, watersAcross, j =>
        {
            for (int i = 0; i < watersAcross; i++)
            {
                var p = from + new Vector2(i, j) * WaterStep;
                water[j * watersAcross + i] = Height(p.x, p.y) < 0f || FjordCovers.Cover(island, island.site.ToIsland(p)) == FjordCover.Water;
            }
        });
        Chamfer();
    }

    void Chamfer()
    {
        int n = watersAcross;
        for (int k = 0; k < toWater.Length; k++) toWater[k] = water[k] ? 0f : 1e6f;
        float s = WaterStep, d = WaterStep * 1.4142f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (i > 0) toWater[k] = Mathf.Min(toWater[k], toWater[k - 1] + s);
                if (j > 0) toWater[k] = Mathf.Min(toWater[k], toWater[k - n] + s);
                if (i > 0 && j > 0) toWater[k] = Mathf.Min(toWater[k], toWater[k - n - 1] + d);
                if (i < n - 1 && j > 0) toWater[k] = Mathf.Min(toWater[k], toWater[k - n + 1] + d);
            }
        for (int j = n - 1; j >= 0; j--)
            for (int i = n - 1; i >= 0; i--)
            {
                int k = j * n + i;
                if (i < n - 1) toWater[k] = Mathf.Min(toWater[k], toWater[k + 1] + s);
                if (j < n - 1) toWater[k] = Mathf.Min(toWater[k], toWater[k + n] + s);
                if (i < n - 1 && j < n - 1) toWater[k] = Mathf.Min(toWater[k], toWater[k + n + 1] + d);
                if (i > 0 && j < n - 1) toWater[k] = Mathf.Min(toWater[k], toWater[k + n - 1] + d);
            }
    }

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

    int WaterCell(float x, float z)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((x - from.x) / WaterStep), 0, watersAcross - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - from.y) / WaterStep), 0, watersAcross - 1);
        return j * watersAcross + i;
    }

    public bool Water(float x, float z) => water[WaterCell(x, z)];

    public float ToWater(float x, float z) => toWater[WaterCell(x, z)];

    public int Seed => island.seed;
    public SettlementBounds Bounds => new(from, to);
    float ISettlementGround.Water => 0f;
    public Vector2 Weather => island.weather;
    public float WaterAt(float x, float z) => Water(x, z) ? Mathf.Max(0f, Height(x, z) + 0.3f) : float.NegativeInfinity;
    public bool Wet(float x, float z) => Water(x, z);
    public TestLook Look(float x, float z) => default;
    public SiteMarks Marks => SiteMarks.None;

    public bool Inside(Vector2 p, float margin) => p.x > from.x + margin && p.y > from.y + margin && p.x < to.x - margin && p.y < to.y - margin;
}
