using UnityEngine;

// The lowest and highest ground in each block of an island's grid of heights, so a search over many small places passes by the sea and the hills where the height it wants cannot be (May), and never one where it can be: a place's height, read between the grid's points, lies between those of its block.
public sealed class HeightBlocks
{
    public const int Side = 8;
    public const float Slack = 0.01f;

    readonly int n, across;
    readonly float[] low, high;

    public HeightBlocks(float[] heights, int n)
    {
        this.n = n;
        across = (n - 1) / Side + 1;
        low = new float[across * across];
        high = new float[across * across];
        for (int bj = 0; bj < across; bj++)
            for (int bi = 0; bi < across; bi++)
            {
                float least = float.MaxValue, most = float.MinValue;
                for (int j = Mathf.Max(0, bj * Side - 1); j <= Mathf.Min(n - 1, (bj + 1) * Side + 1); j++)
                    for (int i = Mathf.Max(0, bi * Side - 1); i <= Mathf.Min(n - 1, (bi + 1) * Side + 1); i++)
                    {
                        float h = heights[j * n + i];
                        if (h < least) least = h;
                        if (h > most) most = h;
                    }
                low[bj * across + bi] = least;
                high[bj * across + bi] = most;
            }
    }

    int Block(int cell) => Mathf.Clamp(cell, 0, n - 1) / Side;

    public bool May(Vector2 from, Vector2 to, float atLeast, float atMost)
    {
        int i0 = Block(Mathf.FloorToInt(from.x)), i1 = Block(Mathf.FloorToInt(to.x));
        int j0 = Block(Mathf.FloorToInt(from.y)), j1 = Block(Mathf.FloorToInt(to.y));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (high[j * across + i] >= atLeast - Slack && low[j * across + i] <= atMost + Slack) return true;
        return false;
    }
}
