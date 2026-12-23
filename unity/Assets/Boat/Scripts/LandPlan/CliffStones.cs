// The stones that lie on the fans under an island's broken cliffs and in the shallows before them (#1660): a few shapes cut from a box by cracks, laid by the seed one a square at most, bedded a third deep, the biggest farthest out. Two big stones either touch or leave room to walk between, so nobody is caught.
using System.Collections.Generic;
using UnityEngine;

public readonly struct CliffStone
{
    public readonly Vector3 at, right, up, ahead;
    public readonly float size;
    public readonly int shape;

    public CliffStone(Vector3 at, Vector3 right, Vector3 up, Vector3 ahead, float size, int shape)
    {
        this.at = at;
        this.right = right;
        this.up = up;
        this.ahead = ahead;
        this.size = size;
        this.shape = shape;
    }

    public Vector3 Place(Vector3 p) => at + (right * p.x + up * p.y + ahead * p.z) * size;
}

public static class CliffStones
{
    public const float Square = 3.4f, Small = 0.85f, Room = 1.1f, Solid = 0.45f, Bedded = 0.34f, Out = 20f;
    public const int PlainFrom = Shapes + Drums;
    const int Salt = 16650, Shapes = 14, Drums = 4, Plain = 8, PlainCuts = 3;

    public static readonly ConvexRock[] Cut = Made();

    static ConvexRock[] Made()
    {
        var all = new ConvexRock[Shapes + Drums + Plain];
        for (int s = 0; s < Shapes + Plain; s++)
        {
            bool plain = s >= Shapes;
            int k = plain ? s + Drums : s;
            float U(int j) => Seeded.Unit(Salt, k, j);
            var half = new Vector3(0.72f + 0.28f * U(1), 0.42f + 0.34f * U(2), 0.55f + 0.35f * U(3));
            var rock = ConvexRock.Box(-half, half);
            for (int c = 0; c < (plain ? PlainCuts : 7); c++)
            {
                var n = new Vector3(U(10 + 4 * c) - 0.5f, U(11 + 4 * c) - 0.5f, U(12 + 4 * c) - 0.5f).normalized;
                float far = Mathf.Abs(n.x) * half.x + Mathf.Abs(n.y) * half.y + Mathf.Abs(n.z) * half.z;
                rock = rock.Under(new RockCut(n, far * ((plain ? 0.5f : 0.62f) + 0.2f * U(13 + 4 * c)))) ?? rock;
            }
            all[k] = rock;
        }
        for (int k = 0; k < Drums; k++)
        {
            const float Round = 0.62f;
            float half = 0.85f + 0.2f * k;
            var rock = ConvexRock.Box(new Vector3(-Round, -Round, -half), new Vector3(Round, Round, half));
            foreach (var n in new[] { new Vector3(0.5f, 0.866f, 0f), new Vector3(-0.5f, 0.866f, 0f), new Vector3(0.5f, -0.866f, 0f), new Vector3(-0.5f, -0.866f, 0f), new Vector3(0.2f * (k - 1.5f), 0.25f, 0.95f).normalized })
                rock = rock.Under(new RockCut(n, n.z > 0.5f ? half * 0.86f : Round * (0.88f + 0.03f * k))) ?? rock;
            all[Shapes + k] = rock;
        }
        return all;
    }

    public static List<CliffStone> Near(BrokenCliffs of, float x0, float z0, float x1, float z1, bool small)
    {
        var laid = new List<CliffStone>();
        float square = small ? Small : Square;
        for (int j = Mathf.FloorToInt(z0 / square); j <= Mathf.FloorToInt(z1 / square); j++)
            for (int i = Mathf.FloorToInt(x0 / square); i <= Mathf.FloorToInt(x1 / square); i++)
            {
                if (!Lies(of, i, j, small, out var at, out float size) || at.x < x0 || at.x >= x1 || at.z < z0 || at.z >= z1) continue;
                if (!small && Crowded(of, i, j, at, size)) continue;
                float U(int k) => Seeded.Unit(of.seed, i, j, Salt + k + (small ? 40 : 0));
                float a = U(11) * 2f - 1f, b = U(12) * 2f - 1f, tip = 0.32f;
                var ahead = new Vector3(a, tip * (U(13) - 0.5f), Mathf.Abs(b) < 0.05f ? 0.05f : b).normalized;
                var up = new Vector3(tip * (U(14) - 0.5f), 1f, tip * (U(15) - 0.5f));
                var right = Vector3.Cross(up, ahead).normalized;
                laid.Add(new CliffStone(at, right, Vector3.Cross(ahead, right), ahead, size, of.Columned && U(17) < (small ? 0.2f : 0.6f) ? Shapes + (int)(U(16) * Drums) : small ? PlainFrom + (int)(U(16) * Plain) : (int)(U(16) * Shapes)));
            }
        return laid;
    }

    static bool Lies(BrokenCliffs of, int i, int j, bool small, out Vector3 at, out float size)
    {
        float square = small ? Small : Square;
        float U(int k) => Seeded.Unit(of.seed, i, j, Salt + k + (small ? 40 : 0));
        float x = (i + U(1)) * square, z = (j + U(2)) * square;
        at = default;
        size = 0f;
        float ground = of.Drawn(x, z), heap = of.Heap(x, z), over = heap - ground;
        if (heap < BrokenCliffs.NoHeap * 0.5f || of.Spare(x, z).Holds(Mathf.Max(ground, heap)) > 0f) return false;
        bool fan = over > 0.05f;
        if (!fan && (small || ground > 0.6f || ground < -3f)) return false;
        if (of.Wall(x, z)) return false;
        float outward = fan ? 1f - Mathf.Clamp01(over / 5f) : 1f;
        if (U(3) > (small ? 0.92f : fan ? 0.38f + 0.45f * outward : 0.22f)) return false;
        float big = U(4);
        size = small ? 0.12f + 0.34f * big * big : 0.45f + (0.5f + 1.75f * outward) * big * big;
        at = new Vector3(x, Mathf.Max(ground, heap) + size * (0.5f - Bedded * 1.2f), z);
        return true;
    }

    static bool Crowded(BrokenCliffs of, int i, int j, Vector3 at, float size)
    {
        for (int b = j - 2; b <= j + 2; b++)
            for (int a = i - 2; a <= i + 2; a++)
            {
                if ((a == i && b == j) || !Lies(of, a, b, false, out var other, out float wide)) continue;
                if (wide < size || (wide == size && (b < j || b == j && a < i))) continue;
                float dx = at.x - other.x, dz = at.z - other.z, gap = Mathf.Sqrt(dx * dx + dz * dz) - (size + wide) * 0.8f;
                if (gap > -0.15f * size && gap < Room) return true;
            }
        return false;
    }
}
