// The heap under a broken cliff come to rest (692, -real-heaps), the other half of BrokenCliffs: where a fan ends beside the floor behind it the two met in a step no loose stone could hold. A metre grid of the whole heap, a tile at a time as it is asked for: the stone above such a step has spilled forward and filled its foot until it lies as stones do. It is only ever raised, never over the ground beside the rock nor over what a way keeps clear, and a drop too tall for a heap stays a drop.
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const int RestWide = 32, RestPasses = 10;
    const float RestSteep = 0.72f, SpillsMost = 6f, UnderTurf = 0.05f;

    KnownTiles<float[]> rested;

    public bool Tumbled(float x, float z) => stoned && !Faced && scars.Heaped(x, z);

    void GiveWay(float[] floors) => LowWork.For(0, n, j =>
    {
        for (int k = j * n; k < (j + 1) * n; k++)
            if (floors[k] > NoHeap && floors[k] <= heights[k] - 0.5f) floors[k] = Clear(k % n * step - half, j * step - half, floors[k], SlumpSteep);
    });

    float Rested(float x, float z)
    {
        if (rested == null) return Poured(x, z);
        int a = Mathf.FloorToInt(x), b = Mathf.FloorToInt(z), i = Mathf.FloorToInt((float)a / RestWide), j = Mathf.FloorToInt((float)b / RestWide);
        var tile = rested.Has(i, 0, j, out var known) ? known : rested.Put(i, 0, j, Spilled(i * RestWide, j * RestWide));
        int at = (b - j * RestWide) * (RestWide + 1) + a - i * RestWide;
        float p = tile[at], q = tile[at + 1], r = tile[at + RestWide + 1], s = tile[at + RestWide + 2];
        if (Mathf.Min(Mathf.Min(p, q), Mathf.Min(r, s)) <= NoHeap) return Poured(x, z);
        float u = x - a, v = z - b, low = p + (q - p) * u, high = r + (s - r) * u;
        return low + (high - low) * v;
    }

    const int RestAcross = RestWide + 1 + 2 * RestPasses;

    static int NextTo(int c) => c == 0 ? 1 : c == 1 ? -1 : c == 2 ? RestAcross : -RestAcross;

    static void Passed(float[] now, System.Func<int, float, float, float> meets)
    {
        const int W = RestAcross;
        var before = new float[W * W];
        for (int pass = 0; pass < RestPasses; pass++)
        {
            System.Array.Copy(now, before, now.Length);
            for (int k = W + 1; k < W * W - W - 1; k++)
                for (int c = 0; c < 4; c++) now[k] = meets(k, now[k], before[k + NextTo(c)]);
        }
    }

    float[] Spilled(int x0, int z0)
    {
        const int S = RestWide + 1, W = RestAcross;
        float[] was = new float[W * W], edge = new float[W * W];
        for (int k = 0; k < was.Length; k++)
        {
            float x = x0 - RestPasses + k % W, z = z0 - RestPasses + k / W;
            was[k] = Poured(x, z);
            edge[k] = InHole(x, z) && (Wall(x, z) || was[k] > Drawn(x, z)) ? float.MaxValue : Drawn(x, z) - UnderTurf;
        }
        var now = (float[])was.Clone();
        Passed(now, (k, mine, beside) => was[k] > NoHeap && beside > NoHeap && beside - was[k] < SpillsMost ? Mathf.Max(mine, beside - RestSteep) : mine);
        Passed(edge, (_, mine, beside) => Mathf.Min(mine, beside + RestSteep));
        var all = new float[S * S];
        for (int k = 0; k < all.Length; k++)
        {
            int o = (k / S + RestPasses) * W + k % S + RestPasses;
            all[k] = now[o] <= was[o] ? was[o] : Mathf.Max(was[o], Clear(x0 + k % S, z0 + k / S, Mathf.Min(now[o], edge[o]), RestSteep));
        }
        return all;
    }
}
