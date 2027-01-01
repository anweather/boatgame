// The blocks of a heap under a broken cliff (692, -real-heaps): how many lie where and how large, by the seed: a few great ones far out, many middling ones between, small ones high up against the wall, all fewer where the heap is old and grown, and none where it would shut a ledge or a cleft to whoever walks there (Shuts); at the sea's foot they are rounded. Middling ones lie on the heap itself, on their flat side and a third sunk; none stands on what a way keeps clear.
using System.Collections.Generic;
using UnityEngine;

public static class HeapBlocks
{
    public const float Square = 0.98f, GreatFrom = 0.95f, MostGreat = 0.46f, LeastSize = 0.27f, MostSize = 0.92f, RoundUnder = 2.1f;
    const float WallSteep = 1.15f, Flush = 0.6f, WallNear = 1.2f, Apart = 0.36f, SunkLeast = 0.18f, SunkMore = 0.22f, TipsLeast = 0.1f, TipsMore = 0.6f, ShoreWide = 12f, BesideWays = 0.4f, BodyWide = 0.7f, TooHigh = 1.2f, SlopeOver = 0.5f;
    const int Salt = 16920;

    static readonly Vector2[] ways = { new(1f, 0f), new(0.7f, 0.7f), new(0f, 1f), new(-0.7f, 0.7f), new(-1f, 0f), new(-0.7f, -0.7f), new(0f, -1f), new(0.7f, -0.7f) };
    static readonly float[] looks = { 2f, 4.5f, 8f, 13f };

    public static float Outward(BrokenCliffs of, float x, float z, float y)
    {
        for (int k = 0; k < looks.Length; k++)
            foreach (var way in ways)
                if (of.PlanedTop(x + looks[k] * way.x, z + looks[k] * way.y) > y + 2f + WallSteep * looks[k]) return (float)k / looks.Length;
        return 1f;
    }

    public static float Floor(BrokenCliffs of, float x, float z) => of.InHole(x, z) && of.Heap(x, z) is var heap && heap > 0.5f * BrokenCliffs.NoHeap ? heap : of.Drawn(x, z);

    public static bool Lies(BrokenCliffs of, float x, float z, out float y, out bool fan)
    {
        y = Floor(of, x, z);
        float ground = of.Drawn(x, z);
        fan = of.InHole(x, z) && Mathf.Abs(y - ground) > 0.05f;
        if (!fan && y > 0.6f || y < -3f || of.Spare(x, z).Holds(Mathf.Max(y, ground)) > BesideWays) return false;
        return Mathf.Abs(of.TopAt(x, z, y + WallNear) - y) <= Flush;
    }

    static float Crowd(BrokenCliffs of, float x, float z)
    {
        if (of.scars.Heaped(x, z)) return 1f;
        float patch = BrokenCliffs.Noise(x / 11f, z / 11f, 61) + 0.6f * BrokenCliffs.Noise(x / 4.3f, z / 4.3f, 62);
        return Mathf.Clamp01(0.85f + 1.1f * patch) * (of.Grown(x, z) ? 0.8f : 1f);
    }

    public static bool Great(float outward, bool fan, float pick, float big, out float size)
    {
        size = GreatFrom + (0.4f + 1.35f * outward) * big * big;
        return pick < (fan ? 0.09f + (MostGreat - 0.09f) * outward * outward : 0.13f);
    }

    public static bool Small(BrokenCliffs of, float x, float z, float outward, float pick, float big, out float size)
    {
        size = 0.09f + 0.2f * big * big;
        return pick < Mathf.Lerp(0.95f, 0.5f, outward) * Mathf.Lerp(0.4f, 1f, Crowd(of, x, z));
    }

    static bool Middling(BrokenCliffs of, int i, int j, out float x, out float z, out float y, out float size)
    {
        float U(int k) => Seeded.Unit(of.seed, i, j, Salt + k);
        y = 0f;
        (x, z) = ((i + U(1)) * Square, (j + U(2)) * Square);
        size = 0f;
        if (!of.InHole(x, z) && (of.Drawn(x, z) > 0.6f || !of.HoleWithin(x - ShoreWide, z - ShoreWide, x + ShoreWide, z + ShoreWide))) return false;
        float pick = U(3), crowd = of.Drawn(x, z) < RoundUnder ? 1f : Crowd(of, x, z), big = U(4);
        if (pick > 0.95f * crowd || !Lies(of, x, z, out y, out bool fan) || !fan && pick > 0.4f * crowd) return false;
        size = Mathf.Min(MostSize, LeastSize + (0.3f + 0.42f * (fan ? Outward(of, x, z, y) : 1f)) * Mathf.Lerp(big * big * big, big, of.Tumbled(x, z) ? 0.7f : 0.45f));
        return true;
    }

    static CliffStone Laid(BrokenCliffs of, int i, int j)
    {
        if (!Middling(of, i, j, out float x, out float z, out float y, out float size)) return default;
        float Bed(float px, float pz) => Floor(of, px, pz);
        float r = SlopeOver * size, alongX = (Bed(x + r, z) - Bed(x - r, z)) / (2f * r), alongZ = (Bed(x, z + r) - Bed(x, z - r)) / (2f * r);
        return alongX * alongX + alongZ * alongZ > CliffStones.MostSlopeOfHeap * CliffStones.MostSlopeOfHeap || Shuts(of, x, z, y, size) ? default : Lying(of.seed, i, j, new Vector3(x, y, z), alongX, alongZ, size, of.scars.Heaped(x, z));
    }

    public static bool Shuts(BrokenCliffs of, float x, float z, float y, float size)
    {
        float round = 0.8f * size + BodyWide;
        int walls = 0, drops = 0;
        for (int k = 0; k < ways.Length; k++)
        {
            float top = of.TopAt(x + round * ways[k].x, z + round * ways[k].y, y + TooHigh);
            if (top > y + 0.9f * TooHigh) walls |= 1 << k;
            if (top < y - TooHigh) drops++;
        }
        return walls != 0 && drops > 0 || (walls & walls >> ways.Length / 2) != 0;
    }

    static bool Crowded(BrokenCliffs of, int i, int j, in CliffStone s)
    {
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
                if ((a != i || b != j) && At(of, a, b) is { size: > 0f } o && (o.size > s.size || o.size == s.size && (b < j || b == j && a < i)) && new Vector2(o.at.x - s.at.x, o.at.z - s.at.z).sqrMagnitude < Apart * Apart * (s.size + o.size) * (s.size + o.size)) return true;
        return false;
    }

    static CliffStone Lying(int seed, int i, int j, Vector3 at, float alongX, float alongZ, float size, bool fresh)
    {
        float U(int k) => Seeded.Unit(seed, i, j, Salt + 20 + k);
        int shape = ShapeOf(at.y, size, U(1), U(6));
        float tips = (TipsLeast + TipsMore * U(8) * U(8)) * (fresh ? 1.6f : 1f), sunk = SunkLeast + SunkMore * U(7);
        var up = new Vector3(tips * (2f * U(2) - 1f) - alongX, 1f, tips * (2f * U(3) - 1f) - alongZ).normalized;
        float a = U(4) * 2f - 1f, b = U(5) * 2f - 1f;
        var right = Vector3.Cross(up, new Vector3(a, 0f, Mathf.Abs(b) < 0.05f ? 0.05f : b)).normalized;
        float half = CliffStones.HalfHigh(shape) * size;
        return new CliffStone(at + up * (half * (1f - 2f * sunk)), right, up, Vector3.Cross(right, up), size, shape, fresh);
    }

    public static int ShapeOf(float y, float size, float pick, float round) => y < RoundUnder + 0.5f * (round - 0.5f) ? CliffStones.RoundFrom + (int)(pick * (CliffStones.Rounds - 0.001f)) : size < 0.4f ? CliffStones.ChipFrom + (int)(pick * (CliffStones.Chips - 0.001f)) : CliffStones.BlockFrom + (int)(pick * (CliffStones.Blocks - 0.001f));

    static CliffStone At(BrokenCliffs of, int i, int j) => of.stones.Has(i, 1, j, out var known) ? known : of.stones.Put(i, 1, j, Laid(of, i, j));

    public static List<CliffStone> Near(BrokenCliffs of, float x0, float z0, float x1, float z1, List<CliffStone> great)
    {
        var laid = new List<CliffStone>();
        for (int j = Mathf.FloorToInt(z0 / Square); j <= Mathf.FloorToInt(z1 / Square); j++)
            for (int i = Mathf.FloorToInt(x0 / Square); i <= Mathf.FloorToInt(x1 / Square); i++)
            {
                var s = At(of, i, j);
                if (s.size > 0f && s.at.x >= x0 && s.at.x < x1 && s.at.z >= z0 && s.at.z < z1 && !Under(s, great) && !Crowded(of, i, j, s)) laid.Add(s);
            }
        return laid;
    }

    static bool Under(in CliffStone s, List<CliffStone> great)
    {
        foreach (var g in great)
            if ((g.at - s.at).sqrMagnitude < 0.55f * (g.size + s.size) * (0.55f * (g.size + s.size))) return true;
        return false;
    }
}
