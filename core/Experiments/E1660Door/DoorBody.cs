// The Evening Door's stone in one piece of the ring (#1660), as the skin and the falling stones ask it: broken blocks everywhere but round the arch, where the stone stands in columns (RockColumns) and lies flush like cloth but for the bundles that have dropped out of it whole; stubs along the water on both legs; every end tilted, cupped or domed; a tangled mass over all, leaning out a little; the slope of old broken stone at the foot of the rest; and where the rock ends, the stone dips under the ground so the two meet in a plain line.
using UnityEngine;

public sealed class DoorBody : IRockBody
{
    public const float Reach = 134f, WestTo = -432f, EastTo = -196f, StubsReach = 14f, StubsUnder = 14f, DeepestCut = 5.6f, ProudestLean = 2.6f, BuriesGround = 6f, PlainFrom = 82f;

    struct Cast
    {
        public ColumnFrame frame;
        public RockColumn column;
        public Vector2 at;
        public Vector3 along;
        public float endOn, facesOut;
        public bool plain;
    }

    readonly DoorField field;
    readonly BrokenBody blocks;
    readonly RockTree tree;
    readonly WornRock worn;
    readonly bool[] gone;
    readonly int[] went;
    readonly DoorHeaps heaps;
    readonly bool columns, plain;

    public DoorBody(DoorField field, RockTree tree, WornRock worn, bool[] gone, int[] went, DoorHeaps heaps, bool columns, bool plain = false)
    {
        this.field = field;
        this.tree = tree;
        this.worn = worn;
        this.gone = gone;
        this.went = went;
        this.heaps = heaps;
        this.columns = columns;
        this.plain = plain;
        blocks = new BrokenBody(tree, gone, Wall);
    }

    public static bool Touches(float x0, float z0, float x1, float z1) => x1 > WestTo && x0 < EastTo && z1 > DoorIsland.DoorNorth - Reach - 20f && z0 < DoorIsland.DoorNorth + Reach + 20f;

    public bool Zone(Vector3 p)
    {
        if (!columns || p.x < WestTo || p.x > EastTo) return false;
        float off = Mathf.Abs(p.z - DoorIsland.DoorNorth);
        if (DoorBig.ByAStack(new Vector2(p.x, p.z)) || off > Reach + 30f || p.y > 190f - 0.5f * Mathf.Max(0f, off - 60f)) return false;
        return off < Reach - 12f + 0.3f * (50f - Mathf.Min(p.y, 110f)) + 21f * Shaping.Noise(p.x / 41f + (p.z > 0f ? 7f : 0f), p.y / 37f, 1691) + 6f * Shaping.Noise(p.x / 9f, p.y / 11f, 1692);
    }

    static float HalfOpen(float h) => DoorIsland.HalfWide * Mathf.Pow(1f - Mathf.Pow(Mathf.Max(0f, h + 14f) / 109f, 1.818f), 0.3846f);

    static float Hollow(Vector3 p, float y, float s, float round, float deep)
    {
        float a = (p.y - y) / round, b = (p.z - DoorIsland.DoorNorth - s) / round, d = 1f - a * a - b * b;
        return d <= 0f ? 0f : deep * d * d;
    }

    float Cloth(Vector3 p)
    {
        float f = field.Old(p);
        if (f > 24f || f < -24f) return f;
        f += 0.9f * Shaping.Noise(p.x / 15f + 0.4f * p.y / 15f, p.z / 15f + p.y / 21f, 1693);
        f += 1.7f * Shaping.Noise(p.z / 10f, p.y / 55f + p.x / 40f, 1698) * Mathf.Clamp01((Mathf.Abs(p.z - DoorIsland.DoorNorth) - 50f) / 10f);
        if (p.x > -215f || p.x < -520f) return f;
        f += 1.1f * Shaping.Noise(p.x / 6.5f, p.z / 6.5f + p.y / 9f, 1699) * Mathf.Clamp01((p.y - 45f) / 20f);
        f += Hollow(p, 90f, 23f, 21f, 4.6f * Mathf.Clamp01(0.6f + Shaping.Noise(p.x / 19f, 0.3f, 1694))) + Hollow(p, 68f, -37f, 17f, 4f * Mathf.Clamp01(0.5f + Shaping.Noise(p.x / 23f, 4.3f, 1695)));
        if (p.y > 50f) return f;
        float s = p.z - DoorIsland.DoorNorth, up = Mathf.Clamp01(1f - p.y / 50f), back = (s > 0f ? 5.6f : 8.4f) + 3f * Shaping.Noise(p.x / 13f, s > 0f ? 1.5f : 8.5f, 1696);
        return Mathf.Max(f, 0.95f * (HalfOpen(Mathf.Max(p.y, 0f)) + back * up - Mathf.Abs(s)));
    }

    static float Opened(Vector3 p)
    {
        if (p.x < -519f || p.x > -216f || !DoorIsland.Opening(new Vector2(p.x, p.z), out float under, out float aside)) return -99f;
        return Mathf.Min((under - p.y) * 0.6f, (1f - Mathf.Abs(aside)) * 44f) + 0.12f;
    }

    static (int i, int j, float edge) Bundle(Vector2 at, float across)
    {
        at /= across;
        int x = Mathf.FloorToInt(at.x), y = Mathf.FloorToInt(at.y), bi = 0, bj = 0;
        float best = 9f, next = 9f;
        for (int j = y - 1; j <= y + 1; j++)
            for (int i = x - 1; i <= x + 1; i++)
            {
                uint h = RockColumns.Hash(i, j, 77);
                float d = (new Vector2(i + 0.1f + 0.8f * RockColumns.Low(h), j + 0.1f + 0.8f * RockColumns.High(h)) - at).magnitude;
                if (d < best) (next, best, bi, bj) = (best, d, i, j);
                else next = Mathf.Min(next, d);
            }
        return (bi, bj, next - best);
    }

    static float Of(int i, int j, int what) => RockColumns.Low(RockColumns.Hash(i, j, 900 + what));

    Cast Thrown(Vector3 p)
    {
        var c = new Cast { frame = RockColumns.FrameAt(p) };
        c.plain = plain || c.frame.set == ColumnSet.Tangle && p.y > PlainFrom + 14f * Of(c.frame.clump, 3, 7);
        var q = RockColumns.Laid(c.frame, p);
        c.column = c.plain ? new RockColumn(c.frame.set, c.frame.clump, 0, 0) : RockColumns.At(c.frame, q);
        c.at = c.plain ? new Vector2(q.x, q.z) : RockColumns.Place(c.column);
        var n = field.Out(p, 2.5f);
        c.along = (RockColumns.Back(c.frame, q + Vector3.up * 0.5f) - RockColumns.Back(c.frame, q - Vector3.up * 0.5f)).normalized;
        float e = Mathf.Clamp01((Mathf.Abs(Vector3.Dot(n, c.along)) - 0.3f) / 0.4f);
        c.endOn = e * e * (3f - 2f * e);
        c.facesOut = Mathf.Clamp01(1.6f * Mathf.Abs(n.x) - 0.5f);
        return c;
    }

    float Broken(in Cast c, Vector3 p)
    {
        float inside = Opened(p);
        if (inside > 0f) return inside;
        var q = RockColumns.Laid(c.frame, p);
        var k = c.column;
        Vector2 off = c.plain ? Vector2.zero : new Vector2(q.x - c.at.x, q.z - c.at.y);
        float wide = RockColumns.WideOf(k.set), r = off.magnitude / (0.5f * wide), u = c.plain ? 0.5f : RockColumns.Own(k, 0), v = c.plain ? 0.5f : RockColumns.Own(k, 1), w = c.plain ? 0.5f : RockColumns.Own(k, 2);
        float slant = Mathf.Lerp(0.09f, 0.55f, v * v), way = 6.2832f * w, end = slant * (off.x * Mathf.Cos(way) + off.y * Mathf.Sin(way)) + 0.05f * (u < 0.35f ? -1f : 1f) * r * r;
        var axis = c.plain ? p : RockColumns.Back(c.frame, new Vector3(c.at.x, q.y, c.at.y));
        float middle = Cloth(axis), here = c.plain ? middle : Cloth(p);
        var bundle = Bundle(c.at, k.set == ColumnSet.Tangle ? 3.1f : k.set == ColumnSet.Vault ? 7.5f : 5.6f);
        int bi = bundle.i + 131 * k.clump, bj = bundle.j + 1000 * (int)k.set + (c.frame.side > 0f ? 500 : 0);
        float drops = Of(bi, bj, 0), deep = 0f;
        float side = c.plain ? here + 0.1f : Mathf.Max(Lengths(c, q.y + end, v, w, axis), here - 0.55f), ends = middle + end + 1.05f * u * u;
        if (k.set == ColumnSet.Leg)
        {
            side += 0.35f * Mathf.Clamp01((RockColumns.LegTop(axis.x, axis.z - DoorIsland.DoorNorth) - p.y) / 4f) * c.facesOut;
            if (drops < 0.3f)
            {
                deep = 0.7f + 2.2f * Of(bi, bj, 1);
                float from = 5f + 24f * Of(bi, bj, 2) * Of(bi, bj, 3), to = Of(bi, bj, 4) < 0.75f ? 99f : from + 14f + 24f * Of(bi, bj, 5);
                float cut = Mathf.Min(p.y - from - 2.6f * (u - 0.5f) - end, to + 2f * (v - 0.5f) + end - p.y);
                side = Mathf.Max(side, Mathf.Min(side + deep, cut));
            }
        }
        else if (k.set == ColumnSet.Vault)
        {
            if (drops < 0.24f) deep = 0.4f + 1.6f * Of(bi, bj, 1);
            side += 0.6f * deep;
            ends += deep;
        }
        else
        {
            deep = (c.plain ? 0.8f : 1.5f) * drops * drops + 0.4f * u * v;
            float hangs = 1.5f * c.facesOut * Mathf.Clamp01((p.y - RockColumns.LegTop(p.x, p.z - DoorIsland.DoorNorth)) / 5f);
            side += deep - hangs;
            ends += deep - hangs;
        }
        float f = Mathf.Lerp(side, ends, c.endOn);
        if (p.y < StubsUnder && k.set == ColumnSet.Leg && middle < StubsReach + 2f)
        {
            if (c.plain) u = RockColumns.Own(RockColumns.At(c.frame, q), 0);
            f = Mathf.Min(f, Stub(c, p, axis, middle, end, bi, bj, u));
        }
        return f;
    }

    float Lengths(in Cast c, float along, float v, float w, Vector3 axis)
    {
        float tall = c.column.set == ColumnSet.Tangle ? 2.4f + 3f * v : 3.5f + 5f * v, t = along / tall + 9f * w, piece = Mathf.Floor(t), own = RockColumns.Low(RockColumns.Hash(c.column.i, c.column.j, c.column.Salt + 0x100000 * 9 + (int)piece));
        return Cloth(RockColumns.Back(c.frame, new Vector3(c.at.x, (piece + 0.5f - 9f * w) * tall, c.at.y))) + 0.12f * own;
    }

    float Stub(in Cast c, Vector3 p, Vector3 axis, float out0, float end, int bi, int bj, float u)
    {
        float reach = 10f + 5f * Shaping.Noise(axis.x / 17f, axis.z / 17f, 1697), t = Mathf.Clamp01(out0 / reach);
        float top = Mathf.Lerp(6.4f, -2.6f, Mathf.Pow(t, 0.8f)) + 3.2f * (Of(bi, bj, 6) - 0.5f) + 1.5f * (u - 0.5f);
        return Mathf.Max(p.y - top - end, out0 - StubsReach);
    }

    float Dips(Vector3 p)
    {
        float r = field.big.Rocky(p.x, p.z);
        return r > 3f ? 0f : Mathf.Max(0f, -r) * 0.42f - 0.3f * Mathf.Clamp01((3f - r) * 0.5f);
    }

    float Wall(Vector3 p) => worn.Off(p) + Dips(p);

    float Heap(Vector3 p) => heaps == null ? 99f : (p.y - heaps.Level(p)) * 0.82f + Dips(p);

    public bool Heaped(Vector3 p) => Heap(p) < 0.05f && !Stone(p);

    bool Stone(Vector3 p)
    {
        if (!Zone(p)) return blocks.Solid(p);
        float f = field.Old(p);
        if (f < -13f) return true;
        if (f > StubsReach + 11f || f > DeepestCut && p.y > StubsUnder) return false;
        float cloth = Cloth(p);
        if (cloth < -DeepestCut) return true;
        if (cloth > ProudestLean && p.y > StubsUnder) return false;
        if (field.big.Rocky(p.x, p.z) < BuriesGround && p.y < field.big.Height(p.x, p.z) - 0.3f && Opened(p) < -2f) return true;
        return Broken(Thrown(p), p) + Dips(p) < 0f;
    }

    bool Trodden(Vector3 p, out float level)
    {
        level = 0f;
        if (p.y < 20f || field.big.Kept(p.x, p.z) > -1.5f) return false;
        level = field.big.Height(p.x, p.z);
        return p.y > level - 9f;
    }

    public bool Solid(Vector3 p) => Trodden(p, out float level) ? p.y + Dips(p) < level : Heap(p) < 0f || Stone(p);

    public void Grid(float step) => blocks.Grid(step);

    Vector3 Cut(Vector3 p)
    {
        const float e = 0.04f;
        var c = Thrown(p);
        return new Vector3(Broken(c, p + Vector3.right * e) - Broken(c, p - Vector3.right * e), Broken(c, p + Vector3.up * e) - Broken(c, p - Vector3.up * e), Broken(c, p + Vector3.forward * e) - Broken(c, p - Vector3.forward * e)).normalized;
    }

    public Vector3 Slope(Vector3 p)
    {
        if (Heap(p) < 0.6f && !Stone(p - Vector3.up * 0.3f)) return HeapSlope(p);
        return Zone(p) ? field.Out(p) : blocks.Slope(p);
    }

    Vector3 HeapSlope(Vector3 p)
    {
        const float e = 0.5f;
        return new Vector3(Heap(p + Vector3.right * e) - Heap(p - Vector3.right * e), Heap(p + Vector3.up * e) - Heap(p - Vector3.up * e), Heap(p + Vector3.forward * e) - Heap(p - Vector3.forward * e)).normalized;
    }

    Vector3 Between(Vector3 rock, Vector3 air, Vector3 at)
    {
        Cast a = Thrown(rock), b = Thrown(air);
        if (!a.column.Same(b.column) && a.column.set == b.column.set && a.column.clump == b.column.clump && Broken(a, at) < -0.02f)
        {
            var q = RockColumns.Laid(a.frame, at);
            var to = (b.at - a.at).normalized;
            var way = RockColumns.Back(a.frame, q + new Vector3(to.x, 0f, to.y) * 0.2f) - RockColumns.Back(a.frame, q - new Vector3(to.x, 0f, to.y) * 0.2f);
            return way.normalized;
        }
        return Cut(rock);
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at)
    {
        if (Trodden(at, out _) && Trodden(rock, out _)) return new Vector3(field.big.Height(at.x - 1f, at.z) - field.big.Height(at.x + 1f, at.z), 2f, field.big.Height(at.x, at.z - 1f) - field.big.Height(at.x, at.z + 1f)).normalized;
        if (!Stone(rock)) return HeapSlope(at);
        bool a = Zone(rock), b = Zone(air);
        if (a && b) return Between(rock, air, at);
        if (a != b) return field.Out(at);
        return blocks.Side(rock, air, at);
    }

    public bool Near(Vector3 middle, float reach)
    {
        float f = field.Old(middle), far = reach * 1.6f + 1.4f;
        if (heaps != null && Mathf.Abs(Heap(middle)) < far) return true;
        if (columns && middle.x < EastTo + 6f && middle.x > WestTo - 6f && Mathf.Abs(middle.z - DoorIsland.DoorNorth) < Reach + 26f && f > -far - 11f && f < (middle.y < StubsUnder ? StubsReach + 3f : far)) return true;
        return f < far + 0.5f && blocks.Near(middle, reach);
    }

    public byte Look(Vector3 at, Vector3 n)
    {
        var into = at - n * 0.16f;
        if (Heap(into) < 0.1f && !Stone(into)) return 128 | 3 << 2;
        if (Zone(into)) return 64 | 4 << 2;
        int leaf = tree.LeafAt(into), air = tree.LeafAt(at + n * 0.2f);
        int fresh = !gone[air] || leaf == air ? 0 : went[air] > 243 ? 3 : went[air] > 229 ? 2 : went[air] > 200 ? 1 : 0;
        bool soft = !tree.uncut[leaf] && tree.Soft(tree.Bed(leaf));
        float tone = tree.uncut[leaf] ? 0.45f : 0.5f * Seeded.Unit(tree.seed, 16692, tree.Bed(leaf)) + 0.5f * Seeded.Unit(tree.seed, 16693, (int)(tree.paths[leaf] & 0xffffff));
        return (byte)((soft ? 32 : 0) | Mathf.Clamp((int)(tone * 8f), 0, 7) << 2 | fresh);
    }
}
