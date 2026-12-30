// Flows of lava of very unlike thickness (#1770, LayerPage.flows): eight told by their own metres, laid over and over; each edge between two rises and sinks on its own way across the island, so a thin flow pinches out where the edge under it meets the one over it. Beside them what the page's plain layers have no word for: how far a front may stand upright of the slope, from what thickness a flow breaks into columns, how much of its front has fallen, and how many of its ledges are green. StoneLayers asks it; Shaders/RockLayers.hlsl counts the same.
using UnityEngine;

public sealed class LayerFlows
{
    public const int Many = 8, LooksUnder = 3, LooksOver = 4;
    public const int WanderSalt = 517, FallenSalt = 518, ChunkSalt = 520, PierSalt = 521, WholeSalt = 522, PierMark = 1 << 24;
    public const float FallenWide = 29f, SoftShare = 0.45f, ChunkLeast = 2.2f, ChunkMore = 3f, ChunkKeeps = 0.5f, LengthLeast = 7f, LengthMore = 9f, PierWide = 2.3f, PierTall = 7f, PierDeep = 2.6f, WholeWide = 34f, CrumblesLess = 0.45f, CrumbledBack = 1.3f, PierKeeps = 0.75f, BreaksFrom = 1.1f, BreaksBy = 1.9f, ChunkWide = 1.9f;

    public readonly float from, whole;
    public readonly float[] tall, under;
    public float wanders, wandersWide, uprightMost, columnsFrom, fallen, fallenDeep, green;

    public LayerFlows(float from, params float[] tall)
    {
        this.from = from;
        this.tall = tall;
        under = new float[Many];
        for (int k = 0; k < Many; k++)
        {
            under[k] = whole;
            whole += tall[k];
        }
    }

    public Vector4 Lower => new(tall[0], tall[1], tall[2], tall[3]);
    public Vector4 Upper => new(tall[4], tall[5], tall[6], tall[7]);
    public Vector4 Way => new(from, wanders, 1f / wandersWide, columnsFrom);
    public Vector4 Worn => new(fallen, green, whole, 0f);

    public float Tall(int k) => tall[k & (Many - 1)];

    public float Bare(int k) => from + (k >> 3) * whole + under[k & (Many - 1)];

    public float Edge(int k, float x, float z) => Bare(k) + wanders * StoneLayers.Noise(x / wandersWide + 0.37f * k, z / wandersWide, WanderSalt + 8 * (k & 63));

    int Plain(float level)
    {
        int turns = Mathf.FloorToInt((level - from) / whole), k = 8 * turns;
        while (k < 8 * turns + Many - 1 && Bare(k + 1) <= level) k++;
        return k;
    }

    public int At(float level, float x, float z, out float low, out float high)
    {
        int k = Plain(level) - LooksUnder;
        low = Edge(k, x, z);
        high = Edge(k + 1, x, z);
        for (int look = 0; look < LooksUnder + LooksOver && high <= level; look++)
        {
            low = Mathf.Max(low, high);
            high = Edge(++k + 1, x, z);
        }
        return k;
    }

    public float FallenAt(int k, float x, float z) => Mathf.Clamp01(4f * (StoneLayers.Noise(x / FallenWide + 3.7f * (k & 63), z / FallenWide, FallenSalt) - 1f + 2.6f * fallen));
}
