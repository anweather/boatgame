// The stones that lie on the fans under an island's broken cliffs and in the shallows before them (#1660): a few shapes cut from a box by cracks, laid by the seed one a square at most, the biggest farthest out. Each lies the way the ground slopes and sinks into it until its middle stands between the corners that touch; a big one is asked of the ground itself, so it lies the same at every fineness, a small one of the skin it is drawn on. None stands a hand deep in another, and two big ones either touch or leave room to walk between, so nobody is caught.
using System.Collections.Generic;
using UnityEngine;

public readonly struct CliffStone
{
    public readonly Vector3 at, right, up, ahead;
    public readonly float size;
    public readonly int shape;
    public readonly bool fresh;

    public CliffStone(Vector3 at, Vector3 right, Vector3 up, Vector3 ahead, float size, int shape, bool fresh = false)
    {
        this.fresh = fresh;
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
    public const float Square = 3.4f, Small = 0.68f, Room = 1.1f, Solid = 0.45f, Out = 20f, Inside = 0.07f, Buried = 0.95f, Bedded = 0.13f, Lattice = 0.5f, Step = 0.7f, Sinks = 0.09f, SinksSmall = 0.04f, SinksInLayers = 0.18f, SinksInFeet = 0.16f, HalfSunk = 0.6f, SinksInHeap = 0.16f, LiesFlat = 0.84f, SinksOnASlope = 0.9f, AngularFrom = 0.24f, Between = 0.3f, BetweenColumns = 0.36f, BetweenSmall = 0.18f, NoBed = 100f, MostSlope = 1.1f, MostSlopeOfHeap = 1.4f;
    const int Tries = 8, MostGravel = 85, FeetGravel = 170, MostGravelOnHeaps = 90;
    public const int PlainFrom = Shapes + Drums, BlockFrom = PlainFrom + Plain, Blocks = 10, ChipFrom = BlockFrom + Blocks, Chips = 6, RoundFrom = ChipFrom + Chips, Rounds = 6;
    const int Salt = 16650, Shapes = 14, Drums = 4, Plain = 8, PlainCuts = 2;

    public static readonly ConvexRock[] Cut = Made();

    static ConvexRock[] Made()
    {
        var all = new ConvexRock[RoundFrom + Rounds];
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
        for (int k = BlockFrom; k < all.Length; k++) all[k] = k < ChipFrom ? Broken(k, 3) : k < RoundFrom ? Broken(k, 1) : Boulder(k);
        return all;
    }

    static ConvexRock Broken(int k, int cuts)
    {
        float U(int j) => Seeded.Unit(Salt, k, j);
        var half = new Vector3(0.78f + 0.22f * U(1), 0.24f + 0.48f * U(2) * U(3), 0.4f + 0.45f * U(4));
        var rock = ConvexRock.Box(-half, half);
        float leans = 0.5f * U(5) - 0.25f, side = U(6) < 0.5f ? 1f : -1f;
        rock = rock.Under(RockCut.Through(new Vector3(side, 0.35f + 0.5f * U(7), leans).normalized, new Vector3(side * half.x * (0.55f + 0.2f * U(8)), half.y, 0f))) ?? rock;
        for (int c = 1; c < cuts; c++)
        {
            float x = (c + k & 1) == 0 ? 1f : -1f, z = (c & 2) == 0 ? 1f : -1f;
            var n = new Vector3(x * (0.4f + 0.6f * U(9 + 4 * c)), (0.9f * U(10 + 4 * c) - 0.2f) * 0.8f, z * (0.4f + 0.6f * U(11 + 4 * c))).normalized;
            float far = Mathf.Abs(n.x) * half.x + Mathf.Abs(n.y) * half.y + Mathf.Abs(n.z) * half.z;
            rock = rock.Under(new RockCut(n, far * (0.66f + 0.2f * U(12 + 4 * c)))) ?? rock;
        }
        return rock;
    }

    static ConvexRock Boulder(int k)
    {
        float U(int j) => Seeded.Unit(Salt, k, j);
        var half = new Vector3(0.8f + 0.2f * U(1), 0.32f + 0.22f * U(2), 0.5f + 0.3f * U(3));
        var rock = ConvexRock.Box(-half, half);
        for (int c = 0; c < 8; c++)
        {
            var n = new Vector3((c & 1) == 0 ? 1f : -1f, ((c & 2) == 0 ? 1f : -1f) * (0.7f + 0.4f * U(4 + c)), (c & 4) == 0 ? 1f : -1f);
            n = new Vector3(n.x / half.x, n.y / half.y, n.z / half.z).normalized;
            float far = Mathf.Abs(n.x) * half.x + Mathf.Abs(n.y) * half.y + Mathf.Abs(n.z) * half.z;
            rock = rock.Under(new RockCut(n, far * (0.6f + 0.08f * U(14 + c)))) ?? rock;
        }
        return rock;
    }

    static readonly float[] halfHigh = System.Array.ConvertAll(Cut, rock => HalfHigh(rock));

    internal static float HalfHigh(ConvexRock rock)
    {
        rock.Reach(Vector3.up, out float lo, out float hi);
        return 0.5f * (hi - lo);
    }

    public static float HalfHigh(int shape) => halfHigh[shape];

    static readonly Vector3[][] corners = System.Array.ConvertAll(Cut, rock => rock.Corners().ToArray());

    public static List<CliffStone> Near(BrokenCliffs of, float x0, float z0, float x1, float z1, float least = 0f)
    {
        var laid = new List<CliffStone>();
        for (int j = Mathf.FloorToInt(z0 / Square) - 1; j <= Mathf.FloorToInt(z1 / Square) + 1; j++)
            for (int i = Mathf.FloorToInt(x0 / Square) - 1; i <= Mathf.FloorToInt(x1 / Square) + 1; i++)
                if ((least <= 0f || Lies(of, i, j, false, out _, out float size) && size >= least) && Big(of, i, j) is { size: > 0f } s && s.at.x >= x0 && s.at.x < x1 && s.at.z >= z0 && s.at.z < z1) laid.Add(s);
        return laid;
    }

    public static List<CliffStone> Gravel(BrokenCliffs of, float x0, float z0, float x1, float z1, float y0, float y1, SkinBed skin)
    {
        int i0 = Mathf.FloorToInt(x0 / Small), j0 = Mathf.FloorToInt(z0 / Small), wide = Mathf.FloorToInt(x1 / Small) - i0 + 1, deep = Mathf.FloorToInt(z1 / Small) - j0 + 1;
        var all = new CliffStone[wide * deep];
        var laid = new List<CliffStone>();
        var big = Near(of, x0 - Square, z0 - Square, x1 + Square, z1 + Square);
        for (int k = 0; k < all.Length; k++)
        {
            int i = i0 + k % wide, j = j0 + k / wide;
            if (!Lies(of, i, j, true, out var at, out float size) || at.x < x0 || at.x >= x1 || at.z < z0 || at.z >= z1 || at.y < y0 || at.y >= y1) continue;
            if (Mathf.Min(Mathf.Min(at.x - x0, x1 - at.x), Mathf.Min(at.z - z0, z1 - at.z)) < 1.25f * size) continue;
            float Bed(float x, float z) => skin.Under(x, z, at.y + 2f * size);
            if (!Tried(of, i, j, true, at, size, Bed, out var s) || of.Faced && !of.stoned && s.up.y < LiesFlat) continue;
            if (s.at.x < x0 || s.at.x >= x1 || s.at.z < z0 || s.at.z >= z1 || s.at.y < y0 + 1.25f * size || s.at.y >= y1 - 1.25f * size) continue;
            bool clear = true;
            for (int b = 0; b < big.Count && clear; b++) clear = !Meet(s, big[b]);
            for (int c = 0; c < 49 && clear; c++)
            {
                int a = k % wide + c % 7 - 3, b = k / wide + c / 7 - 3;
                if (a >= 0 && b >= 0 && a < wide && b < deep && all[b * wide + a].size > 0f) clear = !Meet(s, all[b * wide + a]);
            }
            if (!clear) continue;
            all[k] = s;
            laid.Add(s);
        }
        int most = of.stoned ? MostGravelOnHeaps : of.feet ? FeetGravel : MostGravel;
        if (laid.Count <= most) return laid;
        laid.Sort((p, q) => q.size != p.size ? q.size.CompareTo(p.size) : p.at.x.CompareTo(q.at.x));
        laid.RemoveRange(most, laid.Count - most);
        return laid;
    }

    internal static CliffStone Big(BrokenCliffs of, int i, int j)
    {
        return of.stones.Has(i, 0, j, out var known) ? known : of.stones.Put(i, 0, j, Laid(of, i, j));
    }

    static CliffStone Laid(BrokenCliffs of, int i, int j)
    {
        if (!Lies(of, i, j, false, out var at, out float size) || Crowded(of, i, j, at, size) || of.stoned && HeapBlocks.Shuts(of, at.x, at.z, at.y - 0.1f * size, size)) return default;
        var tops = new Dictionary<(int, int), float>();
        float from = at.y + size;
        float Top(int x, int z)
        {
            if (tops.TryGetValue((x, z), out float y)) return y;
            y = of.TopAt(x * Lattice, z * Lattice, from);
            return tops[(x, z)] = of.BearsAt(x * Lattice, y, z * Lattice) ? y : SkinBed.Nothing;
        }
        float Bed(float x, float z)
        {
            float u = x / Lattice, v = z / Lattice;
            int a = Mathf.FloorToInt(u), b = Mathf.FloorToInt(v);
            float p = Top(a, b), q = Top(a + 1, b), r = Top(a, b + 1), t = Top(a + 1, b + 1), low = Mathf.Min(Mathf.Min(p, q), Mathf.Min(r, t));
            return Mathf.Min(of.TopAt(x, z, from), Mathf.Max(Mathf.Max(p, q), Mathf.Max(r, t)) - low > Step ? low : IslandPlan.Between(p, q, r, t, u - a, v - b));
        }
        if (!Tried(of, i, j, false, at, size, Bed, out var s)) return default;
        for (int b = j - 2; b <= j + 2; b++)
            for (int a = i - 2; a <= i + 2; a++)
            {
                if (a == i && b == j || !Lies(of, a, b, false, out _, out float wide) || !First(a, b, wide, i, j, size)) continue;
                var o = Big(of, a, b);
                if (o.size > 0f && (Meet(s, o) || Gap(s.at, s.size, o.at, o.size) is > 0f and < Room)) return default;
            }
        return s;
    }

    static bool First(int a, int b, float wide, int i, int j, float size) => wide > size || wide == size && (b < j || b == j && a < i);

    static float Gap(Vector3 a, float size, Vector3 b, float wide) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z)) - (size + wide) * 0.8f;

    static bool Tried(BrokenCliffs of, int i, int j, bool small, Vector3 at, float size, System.Func<float, float, float> bed, out CliffStone s)
    {
        for (int turn = 0; turn < Tries; turn++)
        {
            float U(int k) => Seeded.Unit(of.seed, i, j, Salt + 80 + 40 * turn + k + (small ? 20 : 0));
            var near = turn == 0 ? at : at + new Vector3(U(1) - 0.5f, 0f, U(2) - 0.5f) * (small ? 0.6f * Small : 1.2f * size);
            if (turn > 0) near.y = bed(near.x, near.z) + 0.1f * size;
            var turned = Turned(of, i, j, small, near, size, bed, turn);
            if (Mathf.Abs(near.y - at.y) < size && Seated(turned, bed, of.feet ? (SinksInFeet + SinksOnASlope * (1f - turned.up.y)) * size : small ? SinksSmall : of.stoned ? SinksInHeap * size : of.Faced ? HalfSunk * size : of.layers != null ? SinksInLayers : Sinks, of.Columned ? BetweenColumns : small ? BetweenSmall : Between, out s)) return true;
        }
        s = default;
        return false;
    }

    static CliffStone Turned(BrokenCliffs of, int i, int j, bool small, Vector3 at, float size, System.Func<float, float, float> bed, int turn)
    {
        float U(int k) => Seeded.Unit(of.seed, i, j, Salt + k + (small ? 40 : 0) + 1000 * turn);
        float a = U(11) * 2f - 1f, b = U(12) * 2f - 1f, tip = of.stoned ? 0.18f : 0.32f, r = 0.6f * size;
        float alongX = (bed(at.x + r, at.z) - bed(at.x - r, at.z)) / (2f * r), alongZ = (bed(at.x, at.z + r) - bed(at.x, at.z - r)) / (2f * r), steep = Mathf.Sqrt(alongX * alongX + alongZ * alongZ);
        if (steep > MostSlope) (alongX, alongZ) = (alongX * MostSlope / steep, alongZ * MostSlope / steep);
        var up = new Vector3(tip * (U(14) - 0.5f) - alongX, 1f, tip * (U(15) - 0.5f) - alongZ).normalized;
        var right = Vector3.Cross(up, new Vector3(a, tip * (U(13) - 0.5f), Mathf.Abs(b) < 0.05f ? 0.05f : b)).normalized;
        if (of.stoned) return new CliffStone(at, right, up, Vector3.Cross(right, up), size, HeapBlocks.ShapeOf(at.y, size, U(16), U(17)), of.scars.Heaped(at.x, at.z) || !small && of.scars.StrewnBy(at.x, at.z, out _) != null);
        return new CliffStone(at, right, up, Vector3.Cross(right, up), size, of.Columned && U(17) < (small ? 0.2f : 0.6f) ? Shapes + (int)(U(16) * Drums) : small && !(of.feet && size > AngularFrom) ? PlainFrom + (int)(U(16) * Plain) : (int)(U(16) * Shapes), of.scars.Heaped(at.x, at.z) || !small && of.scars.StrewnBy(at.x, at.z, out _) != null);
    }

    [System.ThreadStatic] static List<Vector3> feet;

    static bool Seated(in CliffStone s, System.Func<float, float, float> bed, float sinks, float between, out CliffStone seated)
    {
        seated = default;
        var some = feet ??= new List<Vector3>();
        some.Clear();
        float low = float.MaxValue;
        foreach (var c in corners[s.shape])
        {
            var p = s.Place(c) - s.at;
            if (p.y > 0.25f * s.size) continue;
            float gap = s.at.y + p.y - bed(s.at.x + p.x, s.at.z + p.z);
            low = Mathf.Min(low, gap);
            some.Add(new Vector3(p.x, gap, p.z));
        }
        some.Sort((a, b) => a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
        int count = 3;
        while (count <= some.Count && !Round(some, count, between * s.size)) count++;
        if (count > some.Count || some[count - 1].y > NoBed || some[count - 1].y - low > Buried * s.size) return false;
        seated = new CliffStone(s.at - Vector3.up * (some[count - 1].y + sinks + Bedded * s.size), s.right, s.up, s.ahead, s.size, s.shape, s.fresh);
        return true;
    }

    static readonly Vector2[] ways = { new(1f, 0f), new(0.707f, 0.707f), new(0f, 1f), new(-0.707f, 0.707f), new(-1f, 0f), new(-0.707f, -0.707f), new(0f, -1f), new(0.707f, -0.707f), new(0.924f, 0.383f), new(0.383f, 0.924f), new(-0.383f, 0.924f), new(-0.924f, 0.383f), new(-0.924f, -0.383f), new(-0.383f, -0.924f), new(0.383f, -0.924f), new(0.924f, -0.383f) };

    static bool Round(List<Vector3> some, int count, float by)
    {
        foreach (var way in ways)
        {
            bool any = false;
            for (int k = 0; k < count && !any; k++) any = some[k].x * way.x + some[k].z * way.y >= by;
            if (!any) return false;
        }
        return true;
    }

    static bool Meet(in CliffStone a, in CliffStone b)
    {
        float reach = 1.6f * (a.size + b.size);
        return (a.at - b.at).sqrMagnitude < reach * reach && (Holds(a, b) || Holds(b, a));
    }

    static bool Holds(in CliffStone a, in CliffStone b)
    {
        var cuts = Cut[a.shape].cuts;
        foreach (var c in corners[b.shape])
        {
            var p = b.Place(c) - a.at;
            var own = new Vector3(Vector3.Dot(p, a.right), Vector3.Dot(p, a.up), Vector3.Dot(p, a.ahead));
            bool deep = true;
            for (int f = 0; f < cuts.Count && deep; f++) deep = cuts[f].d * a.size - Vector3.Dot(cuts[f].n, own) > Inside;
            if (deep) return true;
        }
        return false;
    }

    static bool Lies(BrokenCliffs of, int i, int j, bool small, out Vector3 at, out float size)
    {
        float square = small ? Small : Square;
        float U(int k) => Seeded.Unit(of.seed, i, j, Salt + k + (small ? 40 : 0));
        float x = (i + U(1)) * square, z = (j + U(2)) * square;
        at = default;
        size = 0f;
        if (of.stoned) return HeapLies(of, x, z, small, U(3), U(4), out at, out size);
        float ground = of.Drawn(x, z), heap = of.Heap(x, z), over = heap - ground;
        if (heap < BrokenCliffs.NoHeap * 0.5f && (small || of.scars.By(x, z).Length == 0) || of.Spare(x, z).Holds(Mathf.Max(ground, heap)) > 0f) return false;
        bool fan = over > 0.05f;
        var from = small ? null : of.scars.StrewnBy(x, z, out _);
        bool rolled = of.feet && !small && !fan && over > -Rolled && ground > 0.6f;
        if (!fan && !rolled && (small || ground > (from != null ? 5f : 0.6f) || ground < -3f)) return false;
        if (of.Wall(x, z) && !(of.feet && over > Thick)) return false;
        float outward = fan ? 1f - Mathf.Clamp01(over / 5f) : 1f;
        if (of.feet && !small) return Block(U(3), U(4), x, z, Mathf.Max(ground, heap), over, fan, rolled, outward, out at, out size);
        if (U(3) > (small ? 0.95f : fan ? (of.Faced ? 0.6f : 0.38f) + 0.45f * outward : from != null ? 0.34f : 0.22f)) return false;
        float big = U(4);
        size = small ? (of.feet ? 0.1f + 0.36f * big * big * (1f - 0.55f * Mathf.Clamp01(over / 4.5f)) : 0.12f + 0.34f * big * big) : of.Faced ? 0.42f + (0.9f + 2.3f * outward) * big * big * big : 0.45f + (0.5f + 1.75f * outward) * big * big;
        at = new Vector3(x, Mathf.Max(ground, heap) + 0.1f * size, z);
        return true;
    }

    const float Rolled = 4.5f, Thick = 0.8f;

    static bool Block(float lies, float large, float x, float z, float ground, float over, bool fan, bool rolled, float outward, out Vector3 at, out float size)
    {
        float surf = Mathf.Clamp01(1.4f - Mathf.Abs(ground - 0.3f) / 2.2f);
        outward = Mathf.Max(outward, surf);
        float far = rolled ? 1f - Mathf.Clamp01(-over / Rolled) : outward;
        size = 0.42f + (0.25f + 2.35f * (fan ? outward * outward : 0.9f)) * large * large;
        at = new Vector3(x, ground + 0.1f * size, z);
        return lies <= (fan ? 0.55f + 0.4f * outward : rolled ? 0.3f * far : 0.42f);
    }

    static bool HeapLies(BrokenCliffs of, float x, float z, bool small, float pick, float big, out Vector3 at, out float size)
    {
        (at, size) = (default, 0f);
        if (!small && pick > HeapBlocks.MostGreat || !HeapBlocks.Lies(of, x, z, out float y, out bool fan)) return false;
        float outward = fan ? HeapBlocks.Outward(of, x, z, y) : 1f;
        if (!small && (of.Tumbled(x, z) || of.scars.StrewnBy(x, z, out _) != null)) pick *= 0.4f;
        if (small ? !fan || !HeapBlocks.Small(of, x, z, outward, pick, big, out size) : !HeapBlocks.Great(outward, fan, pick, big, out size)) return false;
        at = new Vector3(x, y + 0.1f * size, z);
        return true;
    }

    static bool Crowded(BrokenCliffs of, int i, int j, Vector3 at, float size)
    {
        for (int b = j - 2; b <= j + 2; b++)
            for (int a = i - 2; a <= i + 2; a++)
            {
                if ((a == i && b == j) || !Lies(of, a, b, false, out var other, out float wide)) continue;
                if (First(a, b, wide, i, j, size) && Gap(at, size, other, wide) is var gap && gap > -0.15f * size && gap < Room) return true;
            }
        return false;
    }
}
