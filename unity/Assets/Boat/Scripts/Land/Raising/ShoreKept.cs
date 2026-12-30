using Unity.Mathematics;

// What the surf knows of an island's water (ShoreField), kept with the island's land (brief 572, LandKept): how long a wave takes to the shore, how shallow the way in is, how far the shore lies and how much of the open sea comes in, for each point; which way the shore is, is worked out from those again. Half a second of one core as it is made, a hundredth of that read back.
public static class ShoreKept
{
    static readonly string[] parts = { "shore travel", "shore way in", "shore offshore", "shore shelter" };

    public static (float4[] cells, float4[] ways) Of(LandKept land, float[] heights, int n, float step, bool reef)
    {
        var read = new float[parts.Length][];
        LowWork.For(0, parts.Length, p => land.Read(parts[p], r => read[p] = r.TakeNear()));
        if (System.Array.TrueForAll(read, all => all?.Length == n * n)) return Again(read, heights, n);
        var (cells, ways) = ShoreField.Make(heights, n, step, reef);
        for (int p = 0; p < parts.Length; p++)
        {
            var told = new float[n * n];
            for (int k = 0; k < told.Length; k++) told[k] = p == 0 ? cells[k].y : p == 1 ? cells[k].z : p == 2 ? cells[k].w : ways[k].z;
            land.Keep(parts[p], w => w.PutNear(told, n));
        }
        return (cells, ways);
    }

    static (float4[] cells, float4[] ways) Again(float[][] read, float[] heights, int n)
    {
        var (cells, ways) = (new float4[n * n], new float4[n * n]);
        for (int k = 0; k < cells.Length; k++) cells[k] = new float4(heights[k], read[0][k], read[1][k], read[2][k]);
        var towards = ShoreField.Ways(cells, n);
        for (int k = 0; k < ways.Length; k++) ways[k] = new float4(towards[k], read[3][k], 0f);
        return (cells, ways);
    }
}
