// The Evening Door's stone in one piece of the ring (#1660), as the skin and the falling stones ask it: basalt laid down flow on flow (LavaFlows). A flow's columns (RockColumns) lie flush like cloth but for the bundles that have dropped out of them whole; every end tilted, cupped or domed; stubs along the water; caves the sea has eaten between them (DoorCaves); over them its mass stands in ribs that turn every way, then its rubbly top, worn round; and the red soil under the next flow is eaten back beneath it. A ledge is left plain, for grass. The slope of old broken stone lies at the foot; and where the rock ends, the stone dips under the ground so the two meet in a plain line.
using UnityEngine;

public sealed class DoorBody : IRockBody
{
    public const float Reach = 134f, WestTo = -432f, EastTo = -196f, SmallLump = 1.6f, StubsReach = 14f, StubsUnder = 14f, DeepestCut = 5.6f, ProudestLean = 2.6f, SolidWithin = 5.4f, BuriesGround = 6f, StubsFootUnder = -2f;

    struct Cast
    {
        public ColumnFrame frame;
        public RockColumn column;
        public Vector2 at;
        public Vector3 along;
        public float endOn, facesOut, facesUp;
        public bool plain, fat;
        public FlowHere flow;
        public int bi, bj;
    }

    readonly DoorField field;
    readonly DoorHeaps heaps;
    readonly DoorCaves caves;
    readonly HeldSum shore, arch, steep;
    readonly bool plain, broad;
    readonly DoorHold hold;
    readonly DoorScars scars;

    public DoorBody(DoorField field, DoorHeaps heaps, DoorCaves caves, Vector2 from, bool plain = false, DoorHold hold = null, DoorScars scars = null, bool broad = false)
    {
        this.scars = scars;
        this.broad = broad;
        var corner = new Vector3(from.x - 33f, -18f, from.y - 33f);
        shore = new HeldSum(Shaped, corner);
        arch = new HeldSum(Archway, corner);
        steep = new HeldSum(Steep, corner);
        this.hold = hold;
        this.field = field;
        this.heaps = heaps;
        this.caves = caves;
        this.plain = plain;
    }

    public static bool Touches(float x0, float z0, float x1, float z1) => x1 > WestTo && x0 < EastTo && z1 > DoorIsland.DoorNorth - Reach - 20f && z0 < DoorIsland.DoorNorth + Reach + 20f;

    static Vector3 Low(Vector3 p) => new(p.x, p.y, p.z - RockColumns.North);

    static float Coast(Vector3 p) => Mathf.Max(Mathf.Clamp01((Mathf.Abs(p.z - DoorIsland.DoorNorth) - 92f) / 26f), Mathf.Clamp01((p.x + 200f) / 16f));

    float Rocky(Vector3 p) => field.big.Rocky(p.x, p.z) is var r && r < 9f && p.y > DoorFall.Floor ? r + (9f - r) * DoorFallCarved.InWall(p) : r;

    float Free(Vector3 p) => Mathf.Clamp01(Rocky(p) / 9f) * Mathf.Clamp01((field.big.Kept(p.x, p.z) - 1f) / 10f + (p.y < field.big.Height(p.x, p.z) - 14f ? 1f : 0f));

    float Steep(Vector3 p) => Mathf.Abs(field.Old(p)) > 24f ? 0f : Mathf.Clamp01((0.78f - Mathf.Abs(field.Out(p).y)) / 0.4f);

    const float LeastInArch = 0.15f;

    float Weathered(Vector3 p)
    {
        float back = LavaFlows.Back(LavaFlows.At(Low(p), 0f));
        if (back <= 0f) return 0f;
        float inside = p.x < -205f && p.x > -430f ? Mathf.Clamp01((Opened(p) + 14f) / 8f) : 0f;
        return back * steep.At(p) * Free(p) * Mathf.Lerp(1f, LeastInArch, inside);
    }

    static float HalfOpen(float h) => DoorIsland.HalfWide * Mathf.Pow(1f - Mathf.Pow(Mathf.Max(0f, h + 14f) / 109f, 1.818f), 0.3846f);

    static float Hollow(Vector3 p, float y, float s, float round, float deep)
    {
        float a = (p.y - y) / round, b = (p.z - DoorIsland.DoorNorth - s) / round, d = 1f - a * a - b * b;
        return d <= 0f ? 0f : deep * d * d;
    }

    float Shaped(Vector3 p)
    {
        var low = Low(p);
        uint own = RockColumns.Bay(low, out _, out float edge);
        float f = 0f, gullied = 1f - Mathf.Abs(Shaping.Noise(p.x / 34f + p.y / 300f, p.z / 34f, 1704));
        f += 2.6f * Shaping.Noise(p.x / 23f, p.z / 23f + p.y / 260f, 1701) + 1.3f * Shaping.Noise(p.x / 9.5f + p.y / 90f, p.z / 9.5f, 1702) + 3f * Mathf.Clamp01((gullied - 0.8f) * 5f);
        f += (1.2f + 1.6f * RockColumns.High(own)) * Mathf.Clamp01(1f - edge / 1.7f);
        return Mathf.Max(f, -2f);
    }

    float Cloth(Vector3 p)
    {
        float c = Coast(p);
        if (c <= 0f) return Arched(p) is var a && Mathf.Abs(a) < 24f ? a + Weathered(p) : a;
        float f = field.Old(p), bare = f;
        if (f > 24f || f < -24f) return f;
        float free = Free(p);
        f = free > 0f ? bare + free * shore.At(p) : bare;
        if (c < 1f) f = Mathf.Lerp(Arched(p), f, c);
        f += Weathered(p);
        f = Mathf.Max(f, caves.Hollow(p));
        return scars == null ? f : Mathf.Max(f, scars.Hollow(p, bare));
    }

    float Arched(Vector3 p) => field.Old(p) is var f && (f > 24f || f < -24f) ? f : f + arch.At(p);

    float Archway(Vector3 p) => Drawn(p) - field.Old(p);

    float Drawn(Vector3 p)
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

    const float FatWide = 2.7f;

    static Vector2 Heart(int i, int j)
    {
        uint h = RockColumns.Hash(i, j, 77);
        return new Vector2(i + 0.1f + 0.8f * RockColumns.Low(h), j + 0.1f + 0.8f * RockColumns.High(h));
    }

    static (int i, int j, float edge) Bundle(Vector2 at, float across)
    {
        at /= across;
        int x = Mathf.FloorToInt(at.x), y = Mathf.FloorToInt(at.y), bi = 0, bj = 0;
        float best = 9f, next = 9f;
        for (int j = y - 1; j <= y + 1; j++)
            for (int i = x - 1; i <= x + 1; i++)
            {
                float d = (Heart(i, j) - at).magnitude;
                if (d < best) (next, best, bi, bj) = (best, d, i, j);
                else next = Mathf.Min(next, d);
            }
        return (bi, bj, next - best);
    }

    static float Of(int i, int j, int what) => RockColumns.Low(RockColumns.Hash(i, j, 900 + what));

    static bool InFine(Vector3 p) => Touches(p.x - 60f, p.z - 60f, p.x + 60f, p.z + 60f);

    Cast Thrown(Vector3 p)
    {
        var c = new Cast { frame = RockColumns.FrameAt(p) };
        c.flow = RockColumns.FlowAt(Low(p));
        c.fat = c.frame.set == ColumnSet.Coast && plain || c.frame.set != ColumnSet.Leg && !plain && !InFine(p);
        c.plain = plain && !c.fat;
        var q = RockColumns.Laid(c.frame, p);
        c.column = c.plain ? new RockColumn(c.frame.set, c.frame.clump, 0, 0) : RockColumns.At(c.frame, q);
        c.at = c.plain ? new Vector2(q.x, q.z) : RockColumns.Place(c.column);
        if (c.fat)
        {
            (c.bi, c.bj, _) = Bundle(c.at, FatWide);
            c.at = Heart(c.bi, c.bj) * FatWide;
        }
        var n = field.Out(p, 2.5f);
        c.along = (RockColumns.Back(c.frame, q + Vector3.up * 0.5f) - RockColumns.Back(c.frame, q - Vector3.up * 0.5f)).normalized;
        float e = Mathf.Clamp01((Mathf.Abs(Vector3.Dot(n, c.along)) - 0.3f) / 0.4f);
        c.endOn = e * e * (3f - 2f * e);
        c.facesUp = Mathf.Clamp01((n.y - 0.42f) / 0.3f) * Mathf.Clamp01((p.y - 9f) / 6f);
        c.facesOut = Mathf.Clamp01(1.6f * Mathf.Abs(n.x) - 0.5f);
        return c;
    }

    float Broken(in Cast c, Vector3 p)
    {
        float inside = Opened(p);
        if (inside > 0f) return inside;
        if (broad && c.frame.set != ColumnSet.Leg && p.y > StubsUnder) return Cloth(p);
        var q = RockColumns.Laid(c.frame, p);
        var k = c.column;
        Vector2 off = c.plain ? Vector2.zero : new Vector2(q.x - c.at.x, q.z - c.at.y);
        float wide = RockColumns.WideOf(k.set), r = off.magnitude / (0.5f * wide), u = c.plain ? 0.5f : RockColumns.Own(k, 0), v = c.plain ? 0.5f : RockColumns.Own(k, 1), w = c.plain ? 0.5f : RockColumns.Own(k, 2);
        if (c.fat) (u, v, w, r) = (Of(c.bi, c.bj, 10), 0.5f * Of(c.bi, c.bj, 11), Of(c.bi, c.bj, 12), 0.5f);
        float slant = Mathf.Lerp(0.05f, 0.26f, v * v), way = 6.2832f * w, end = slant * (off.x * Mathf.Cos(way) + off.y * Mathf.Sin(way)) + 0.05f * (u < 0.35f ? -1f : 1f) * r * r;
        var axis = c.plain ? p : RockColumns.Back(c.frame, new Vector3(c.at.x, q.y, c.at.y));
        float middle = Cloth(axis), here = c.plain ? middle : Cloth(p);
        var bundle = Bundle(c.at, k.set == ColumnSet.Coast ? 4.4f : k.set == ColumnSet.Tangle ? 3.1f : 5.6f);
        int bi = bundle.i + 131 * k.clump, bj = bundle.j + 1000 * (int)k.set + (c.frame.side > 0f ? 500 : 0);
        float drops = Of(bi, bj, 0), deep = 0f;
        float side = c.plain ? here + 0.1f : Mathf.Max(Lengths(c, q.y + end, v, w, axis), here - (c.fat ? 1.3f : 0.55f)), ends = middle + end + 1.05f * u * u;
        if (k.set == ColumnSet.Coast)
        {
            float free = Free(p);
            if (drops < 0.34f) side += free * Hanging(bi, bj, p, end, u, v, (c.fat ? 0.45f : 1f) * (0.5f + 3.1f * Of(bi, bj, 1) * Of(bi, bj, 8)));
            side += 0.35f * free * (drops - 0.5f);
        }
        else if (k.set == ColumnSet.Leg)
        {
            side += 0.35f * Mathf.Clamp01((c.flow.columns - c.flow.up) / 4f) * c.facesOut;
            if (drops < 0.3f)
            {
                deep = 0.7f + 2.2f * Of(bi, bj, 1);
                float from = 5f + 24f * Of(bi, bj, 2) * Of(bi, bj, 3), to = Of(bi, bj, 4) < 0.75f ? 99f : from + 14f + 24f * Of(bi, bj, 5);
                float cut = Mathf.Min(p.y - from - 2.6f * (u - 0.5f) - end, to + 2f * (v - 0.5f) + end - p.y);
                side = Mathf.Max(side, Mathf.Min(side + deep, cut));
            }
        }
        else
        {
            deep = (c.plain ? 0.3f : 0.75f) * drops * drops + 0.3f * u * v;
            side += deep;
            ends += deep;
        }
        float f = Mathf.Lerp(side, ends, c.endOn);
        if (!plain && c.flow.up > c.flow.rubble) f = Mathf.Lerp(f, here + 0.9f * (Lump.At(p, SmallLump).Own(1) - 0.4f), Mathf.Clamp01((c.flow.up - c.flow.rubble) / 0.8f));
        if (!plain && c.flow.up < c.flow.soil) f = here + 0.35f * (Lump.At(p, 0.7f * SmallLump).Own(2) - 0.5f);
        if (c.facesUp > 0f) f = Mathf.Lerp(f, here + 0.2f * u * v, c.facesUp);
        if (k.set == ColumnSet.Coast && Rocky(p) is var r0 && r0 < 7f) f = Mathf.Lerp(field.Old(p), f, Mathf.Clamp01((r0 - 1f) / 6f));
        if (p.y < StubsUnder && k.set == ColumnSet.Coast && middle < StubsReach && middle > -1f) f = Mathf.Min(f, Shelf(c, p, axis, middle, end));
        if (p.y < StubsUnder && k.set == ColumnSet.Leg && middle < StubsReach + 2f)
        {
            if (c.plain) u = RockColumns.Own(RockColumns.At(c.frame, q), 0);
            f = Mathf.Min(f, Stub(c, p, axis, middle, end, bi, bj, u));
        }
        if (p.y < StubsFootUnder && k.set == ColumnSet.Tangle && here < StubsReach && RockColumns.AtArch(Low(p))) f = Mathf.Min(f, Stub(c, p, axis, here, end, bi, bj, u));
        return Mathf.Max(f, caves.Hollow(p));
    }

    public bool Columned(Vector3 p) => RockColumns.FrameAt(p).set != ColumnSet.Tangle;

    const float Missing = 0.09f, MissingDeep = 0.75f;

    float Lengths(in Cast c, float along, float v, float w, Vector3 axis)
    {
        float tall = c.column.set == ColumnSet.Tangle ? 2.4f + 3f * v : 3.5f + 5f * v, t = along / tall + 9f * w, piece = Mathf.Floor(t), own = RockColumns.Low(RockColumns.Hash(c.fat ? c.bi : c.column.i, c.fat ? c.bj : c.column.j, c.column.Salt + 0x100000 * 9 + (int)piece));
        return Cloth(RockColumns.Back(c.frame, new Vector3(c.at.x, (piece + 0.5f - 9f * w) * tall, c.at.y))) + (c.column.set != ColumnSet.Tangle && own < Missing ? MissingDeep : 0.12f * own);
    }

    float Stub(in Cast c, Vector3 p, Vector3 axis, float out0, float end, int bi, int bj, float u)
    {
        float reach = 10f + 5f * Shaping.Noise(axis.x / 17f, axis.z / 17f, 1697), t = Mathf.Clamp01(out0 / reach);
        float top = Mathf.Lerp(6.4f, -2.6f, Mathf.Pow(t, 0.8f)) + 3.2f * (Of(bi, bj, 6) - 0.5f) + 1.5f * (u - 0.5f);
        return Mathf.Max(p.y - top - end, out0 - StubsReach);
    }

    static float Hanging(int bi, int bj, Vector3 p, float end, float u, float v, float deep)
    {
        float from = 3f + 40f * Of(bi, bj, 2) * Of(bi, bj, 3), to = Of(bi, bj, 4) < 0.6f ? 99f : from + 8f + 24f * Of(bi, bj, 5);
        return Mathf.Max(0f, Mathf.Min(deep, 2f * Mathf.Min(p.y - from - 2.6f * (u - 0.5f) - end, to + 2f * (v - 0.5f) + end - p.y)));
    }

    float Shelf(in Cast c, Vector3 p, Vector3 axis, float out0, float end)
    {
        if (field.big.Height(axis.x, axis.z) > 3f && out0 > 0.5f || field.big.Kept(p.x, p.z) < 12f) return 99f;
        float reach = 7.5f + 11f * Shaping.Noise(axis.x / 37f, axis.z / 37f, 1705);
        if (reach < 1f) return 99f;
        var small = Bundle(c.at, c.fat ? 1.2f : 2.7f);
        float top = Mathf.Lerp(7.5f, -2.5f, Mathf.Sqrt(Mathf.Clamp01(out0 / reach))) + 4.4f * (Of(small.i + 900, small.j + c.column.clump, 6) - 0.5f);
        return Mathf.Max(p.y - top - end, out0 - reach);
    }

    const float Piece = 5f;

    static (int, int, int) BlockOf(in Cast c, Vector3 p)
    {
        if (c.plain || c.fat) return default;
        return (c.column.i, c.column.j * 8 + (int)c.column.set, c.column.clump * 256 + Mathf.FloorToInt(RockColumns.Laid(c.frame, p).y / Piece) + 100);
    }

    public (int, int, int) BlockAt(Vector3 p) => Trodden(p, out _) || !Stone(p) ? default : BlockOf(Thrown(p), p);

    float Dips(Vector3 p)
    {
        float r = Rocky(p);
        return r > 3f ? 0f : Mathf.Max(0f, -r) * 0.42f - 0.3f * Mathf.Clamp01((3f - r) * 0.5f);
    }

    float Heap(Vector3 p) => heaps == null ? 99f : Mathf.Max((p.y - Mathf.Max(heaps.Level(p), scars == null ? -99f : scars.Heap(p.x, p.z))) * 0.82f + Dips(p), p.y > 1f ? caves.Hollow(p) : -9f);

    public bool Heaped(Vector3 p) => Heap(p) < 0.05f && !Stone(p);

    bool Stone(Vector3 p)
    {
        float f = field.Old(p);
        if (f < -13f) return true;
        if (f > StubsReach + 11f || f > DeepestCut && p.y > StubsUnder) return false;
        float cloth = Cloth(p);
        if (cloth < -SolidWithin) return true;
        if (cloth > ProudestLean && p.y > StubsUnder) return false;
        if (Rocky(p) < BuriesGround && p.y < field.big.Height(p.x, p.z) - 0.3f && Opened(p) < -2f && caves.Hollow(p) < 0f) return true;
        var c = Thrown(p);
        if (hold != null && hold.drums.Count > 0 && hold.drums.Contains(BlockOf(c, p))) return false;
        return Broken(c, p) + Dips(p) < 0f;
    }

    bool Trodden(Vector3 p, out float level)
    {
        level = 0f;
        if (p.y < 20f || field.big.Kept(p.x, p.z) > -1.5f) return false;
        level = field.big.Height(p.x, p.z);
        return p.y > level - 9f;
    }

    public bool Solid(Vector3 p) => (hold == null || !hold.Gone(p)) && Whole(p);

    bool Whole(Vector3 p) => Trodden(p, out float level) ? p.y + Dips(p) < level : Heap(p) < 0f || Stone(p);

    public void Grid(float step)
    {
    }

    Vector3 Cut(in Cast c, Vector3 p)
    {
        const float e = 0.04f;
        return new Vector3(Broken(c, p + Vector3.right * e) - Broken(c, p - Vector3.right * e), Broken(c, p + Vector3.up * e) - Broken(c, p - Vector3.up * e), Broken(c, p + Vector3.forward * e) - Broken(c, p - Vector3.forward * e)).normalized;
    }

    public Vector3 Slope(Vector3 p)
    {
        if (Heap(p) < 0.6f && !Stone(p - Vector3.up * 0.3f)) return HeapSlope(p);
        return field.Out(p);
    }

    Vector3 HeapSlope(Vector3 p)
    {
        const float e = 0.5f;
        return new Vector3(Heap(p + Vector3.right * e) - Heap(p - Vector3.right * e), Heap(p + Vector3.up * e) - Heap(p - Vector3.up * e), Heap(p + Vector3.forward * e) - Heap(p - Vector3.forward * e)).normalized;
    }

    Vector3 Between(in Cast a, in Cast b, Vector3 rock, Vector3 at)
    {
        bool one = a.fat && b.fat ? a.bi == b.bi && a.bj == b.bj : a.column.Same(b.column);
        if (!one && a.column.set == b.column.set && a.column.clump == b.column.clump && Broken(a, at) < -0.02f)
        {
            var q = RockColumns.Laid(a.frame, at);
            var to = (b.at - a.at).normalized;
            var way = RockColumns.Back(a.frame, q + new Vector3(to.x, 0f, to.y) * 0.2f) - RockColumns.Back(a.frame, q - new Vector3(to.x, 0f, to.y) * 0.2f);
            return way.normalized;
        }
        return Cut(a, rock);
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at)
    {
        if (hold != null && hold.Gone(air)) return hold.Broken(at);
        if (Trodden(at, out _) && Trodden(rock, out _)) return new Vector3(field.big.Height(at.x - 1f, at.z) - field.big.Height(at.x + 1f, at.z), 2f, field.big.Height(at.x, at.z - 1f) - field.big.Height(at.x, at.z + 1f)).normalized;
        if (!Stone(rock)) return HeapSlope(at);
        return Between(Thrown(rock), Thrown(air), rock, at);
    }

    public bool Near(Vector3 middle, float reach)
    {
        float f = field.Old(middle), far = reach * 1.6f + 1.4f;
        if (heaps != null && Mathf.Abs(Heap(middle)) < far) return true;
        return f > -far - (caves.Within(middle, reach) ? 13f : 11f) && f < (middle.y < StubsUnder ? StubsReach + 3f : far);
    }

    public byte Look(Vector3 at, Vector3 n)
    {
        var into = at - n * 0.16f;
        if (Heap(into) < 0.1f && !Stone(into)) return (byte)(128 | 3 << 2 | (scars != null && scars.Heaped(into) ? 3 : 0));
        return (byte)(64 | 4 << 2 | (scars != null && scars.Fresh(at + n * 0.2f) ? 3 : 0));
    }

    public IRockBody Rough => new RoughBody(this);

    sealed class RoughBody : IRockBody
    {
        readonly DoorBody of;

        public RoughBody(DoorBody of) => this.of = of;

        public bool Solid(Vector3 p) => of.field.Old(p) < 0f || of.Heap(p) < 0f;

        public Vector3 Slope(Vector3 p) => of.Heap(p) < 0.6f && of.field.Old(p) > 0.6f ? of.HeapSlope(p) : of.field.Out(p);

        public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at) => Slope(at);

        public bool Near(Vector3 middle, float reach) => true;

        public void Grid(float step)
        {
        }
    }
}
