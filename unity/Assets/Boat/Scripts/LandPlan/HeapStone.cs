// The loose stones a heap under a broken cliff is made of (#1660), as a height added to it: the ground is shared among stones, each with a flat top tipped its own way and standing higher or lower than its neighbours, now and then a big one; at the toe they are larger. The same stones give the skin its colours, one a stone.
using UnityEngine;

public struct HeapStone
{
    public const float Fine = 0.95f, Coarse = 2.3f, Highest = 1.5f;
    const int Salt = 16670;

    public float up, tipX, tipZ;
    public int stone;
    public byte tone;

    public static HeapStone At(float x, float z, float toe)
    {
        var small = Of(x, z, Fine, 1);
        small.up *= 0.7f + 0.5f * toe;
        var big = Of(x, z, Coarse, 2);
        float share = (big.stone & 1023) / 1024f;
        if (share > 0.12f + 0.5f * toe) return small;
        big.up += 0.3f;
        return big.up > small.up ? big : small;
    }

    const float Domed = 0.62f, FewStand = 0.62f, StandsUp = 0.62f, LiesUp = 0.12f, TipsLess = 0.3f;

    public static HeapStone Blunt(float x, float z)
    {
        int i = Mathf.FloorToInt(x / Coarse), j = Mathf.FloorToInt(z / Coarse), bi = 0, bj = 0;
        float best = float.MaxValue, next = float.MaxValue;
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
            {
                ref var s = ref Known(a, b, 2);
                float d = Mathf.Sqrt((s.x - x) * (s.x - x) + (s.z - z) * (s.z - z));
                if (d < best) (next, best, bi, bj) = (best, d, a, b);
                else next = Mathf.Min(next, d);
            }
        ref var on = ref Known(bi, bj, 2);
        float within = Mathf.Clamp01((next - best) / (Domed * Coarse)), dome = within * (2f - within), stands = Mathf.Max(0f, on.up - FewStand) / (1f - FewStand);
        return new HeapStone { tone = (byte)(on.up * 7.99f), stone = (bi * 7919 + bj * 104729) * 2048 + 1024 + on.share, up = dome * (LiesUp + StandsUp * stands + TipsLess * (on.tipX * (x - on.x) + on.tipZ * (z - on.z))) };
    }

    struct Stone
    {
        public int i, j, size, share;
        public float x, z, tipX, tipZ, up;
    }

    [System.ThreadStatic] static Stone[] known;

    static ref Stone Known(int i, int j, int size)
    {
        known ??= new Stone[2048];
        ref var s = ref known[(size - 1) * 1024 + (j & 31) * 32 + (i & 31)];
        if (s.size == size && s.i == i && s.j == j) return ref s;
        float wide = size == 1 ? Fine : Coarse;
        float U(int what) => Seeded.Unit(Salt, i, j, size + 4 * what);
        s = new Stone { i = i, j = j, size = size, x = (i + 0.1f + 0.8f * U(0)) * wide, z = (j + 0.1f + 0.8f * U(1)) * wide, up = U(2), tipX = (U(3) - 0.5f) * 1.1f, tipZ = (U(4) - 0.5f) * 1.1f, share = (int)(U(5) * 1023.9f) };
        return ref s;
    }

    static HeapStone Of(float x, float z, float wide, int size)
    {
        int i = Mathf.FloorToInt(x / wide), j = Mathf.FloorToInt(z / wide), bi = 0, bj = 0;
        float best = float.MaxValue;
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
            {
                ref var s = ref Known(a, b, size);
                float d = (s.x - x) * (s.x - x) + (s.z - z) * (s.z - z);
                if (d >= best) continue;
                best = d;
                (bi, bj) = (a, b);
            }
        ref var on = ref Known(bi, bj, size);
        return new HeapStone
        {
            tipX = on.tipX, tipZ = on.tipZ, tone = (byte)(on.up * 7.99f), stone = (bi * 7919 + bj * 104729) * 2048 + (size == 2 ? 1024 : 0) + on.share,
            up = 0.42f * wide * (on.up - 0.5f) + on.tipX * (x - on.x) + on.tipZ * (z - on.z),
        };
    }
}
