// The Evening Door's stone in one piece of the ring (#1660), as the skin and the falling stones ask it: broken blocks everywhere but round the arch, where the drums of basalt columns are whole or gone; the slope of old broken stone at the foot over both; and where the rock ends, the stone dips under the ground so the two meet in a plain line.
using System.Collections.Concurrent;
using UnityEngine;

public sealed class DoorBody : IRockBody
{
    public const float Reach = 112f, Wide = 2.7f;

    readonly DoorField field;
    readonly BrokenBody blocks;
    readonly RockTree tree;
    readonly WornRock worn;
    readonly bool[] gone;
    readonly int[] went;
    readonly DoorHeaps heaps;
    readonly DoorHold hold;
    public readonly RockColumns columns;
    readonly ConcurrentDictionary<(int, int, int), bool> drums = new();

    public DoorBody(DoorField field, RockTree tree, WornRock worn, bool[] gone, int[] went, DoorHeaps heaps, ColumnStand? stand, DoorHold hold = null)
    {
        this.hold = hold;
        this.field = field;
        this.tree = tree;
        this.worn = worn;
        this.gone = gone;
        this.went = went;
        this.heaps = heaps;
        blocks = new BrokenBody(tree, gone, Wall);
        columns = stand == null ? null : Columns(stand.Value);
    }

    public static RockColumns Columns(ColumnStand stand) => new(stand, Wide, 1660) { middle = DoorIsland.DoorNorth };

    static float Ceiling(float x, float z) => 126f + 9f * Shaping.Noise(z / 34f, x / 50f, 1690) - 0.0011f * (z - DoorIsland.DoorNorth) * (z - DoorIsland.DoorNorth);

    public bool Zone(Vector3 p, out Drum drum)
    {
        drum = default;
        if (columns == null || p.x < -432f || p.x > -196f || Mathf.Abs(p.z - DoorIsland.DoorNorth) > 176f || p.y > 150f || p.y > Ceiling(p.x, p.z) + 18f) return false;
        drum = columns.At(p);
        if (p.y > 80f && columns.Middle(drum) is var m && m.y > Ceiling(m.x, m.z) + 13f * (columns.Own(drum, 6) - 0.5f) + 12f * Shaping.Noise(m.x / 19f, m.z / 14f, 1693)) return false;
        var foot = columns.Foot(drum, columns.stand == ColumnStand.Rays ? 90f : 30f);
        return Mathf.Abs(foot.z - DoorIsland.DoorNorth) < Reach + 16f * Shaping.Noise(foot.x / 23f, foot.y / 40f, 1691);
    }

    static bool Open(Vector3 p, float more)
    {
        float x = Mathf.Clamp(p.x, -519f, -216f);
        return DoorIsland.Opening(new Vector2(x, p.z), out float under, out float aside) && Mathf.Abs(aside) < 1f + more / DoorIsland.HalfWide && (p.x < -400f || p.x > -230f || p.y < under + more);
    }

    bool Whole(Drum d)
    {
        if (hold != null && hold.drums.Contains((d.i, d.j, d.k))) return false;
        if (drums.TryGetValue((d.i, d.j, d.k), out bool had)) return had;
        return drums[(d.i, d.j, d.k)] = Asked(d);
    }

    bool Asked(Drum d)
    {
        var m = columns.Middle(d);
        if (Open(m, 0.62f * Wide)) return false;
        if (Mathf.Abs(m.z - DoorIsland.DoorNorth) < 58f && m.y < 108f)
            for (int k = 0; k < 18; k++)
                if (Open(columns.Rim(d, k % 6, k / 6), 0.1f)) return false;
        float f = field.Old(m);
        if (f < -9f) return true;
        var n = field.Out(m);
        var foot = columns.Foot(d, 0f);
        float clump = Shaping.Rough(new Vector2(foot.x + 0.3f * foot.y, foot.z), 26f, 2, 1692), own = columns.Own(d, 0);
        if (n.y < -0.35f) return f < -0.4f - 5.5f * columns.Own(d, 1) * columns.Own(d, 2) - 2.4f * Mathf.Max(0f, clump);
        float stands = 16f + 62f * Mathf.Clamp01(0.5f + 1.5f * clump) + 20f * (own - 0.5f);
        float needs = Mathf.Clamp01((m.y - stands) / 9f) * (1.2f + 3.6f * columns.Own(d, 3)) + Mathf.Clamp01((m.y - stands - 38f) / 9f) * 2.4f * columns.Own(d, 4) - 0.3f;
        if (f < -needs) return true;
        if (f > 21f || m.y > 13f) return false;
        float steps = (12.5f + 12f * clump) * (1f - f / (22f + 12f * clump)) * (0.6f + 0.6f * own) - 0.4f;
        return m.y < steps;
    }

    public (ulong path, int i, int j, int k) BlockAt(Vector3 p)
    {
        if (Trodden(p, out _) || !Stone(p)) return default;
        if (Zone(p, out var d)) return (0UL, d.i, d.j, d.k);
        int leaf = tree.LeafAt(p);
        return tree.uncut[leaf] ? default : (tree.paths[leaf], 0, 0, 0);
    }

    float Dips(Vector3 p)
    {
        float r = field.big.Rocky(p.x, p.z);
        return r > 3f ? 0f : Mathf.Max(0f, -r) * 0.42f - 0.3f * Mathf.Clamp01((3f - r) * 0.5f);
    }

    float Wall(Vector3 p) => worn.Off(p) + Dips(p);

    float Heap(Vector3 p) => heaps == null ? 99f : (p.y - heaps.Level(p)) * 0.82f + Dips(p);

    public bool Heaped(Vector3 p) => Heap(p) < 0.05f && !Stone(p);

    bool Stone(Vector3 p) => Zone(p, out var d) ? Whole(d) : blocks.Solid(p);

    bool Trodden(Vector3 p, out float level)
    {
        level = 0f;
        if (p.y < 20f || field.big.Kept(p.x, p.z) > -1.5f) return false;
        level = field.big.Height(p.x, p.z);
        return p.y > level - 9f;
    }

    public bool Solid(Vector3 p) => (hold == null || !hold.Gone(p)) && Whole(p);

    bool Whole(Vector3 p) => Trodden(p, out float level) ? p.y + Dips(p) < level : p.y < Heap0(p) || Stone(p);

    float Heap0(Vector3 p) => Heap(p) < 0f ? float.MaxValue : float.MinValue;

    public void Grid(float step) => blocks.Grid(step);

    public Vector3 Slope(Vector3 p)
    {
        if (Heap(p) < 0.6f && !Stone(p - Vector3.up * 0.3f)) return HeapSlope(p);
        return Zone(p, out _) ? field.Out(p) : blocks.Slope(p);
    }

    Vector3 HeapSlope(Vector3 p)
    {
        const float e = 0.5f;
        return new Vector3(Heap(p + Vector3.right * e) - Heap(p - Vector3.right * e), Heap(p + Vector3.up * e) - Heap(p - Vector3.up * e), Heap(p + Vector3.forward * e) - Heap(p - Vector3.forward * e)).normalized;
    }

    Vector3 Cracked(Vector3 n)
    {
        var best = Vector3.zero;
        float most = 0f;
        for (int s = 0; s <= tree.kind.strikes.Length; s++)
        {
            var way = s < tree.kind.strikes.Length ? tree.Way(s, 0f, 0f) : tree.bedUp;
            float along = Vector3.Dot(way, n);
            if (Mathf.Abs(along) <= most) continue;
            most = Mathf.Abs(along);
            best = along < 0f ? -way : way;
        }
        return best;
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at)
    {
        if (hold != null && hold.Gone(air)) return Cracked(hold.Broken(at));
        if (Trodden(at, out _) && Trodden(rock, out _)) return new Vector3(field.big.Height(at.x - 1f, at.z) - field.big.Height(at.x + 1f, at.z), 2f, field.big.Height(at.x, at.z - 1f) - field.big.Height(at.x, at.z + 1f)).normalized;
        if (!Stone(rock)) return HeapSlope(at);
        bool a = Zone(rock, out var from), b = Zone(air, out var to);
        if (a && b) return from.Same(to) ? field.Out(at) : columns.Between(from, to, at);
        if (a != b) return field.Out(at);
        return blocks.Side(rock, air, at);
    }

    public bool Near(Vector3 middle, float reach)
    {
        float f = field.Old(middle), far = reach * 1.6f + 1.4f;
        if (heaps != null && Mathf.Abs(Heap(middle)) < far) return true;
        if (columns != null && middle.x < -190f && Mathf.Abs(middle.z - DoorIsland.DoorNorth) < 180f && f > -far - 9f && f < (middle.y < 18f ? 26f : far)) return true;
        return f < far + 0.5f && blocks.Near(middle, reach);
    }

    public byte Look(Vector3 at, Vector3 n)
    {
        var into = at - n * 0.16f;
        if (Heap(into) < 0.1f && !Stone(into)) return 128 | 3 << 2;
        if (Zone(into, out var drum))
        {
            float broken = columns.Own(drum, 0) * columns.Own(drum, 5);
            return (byte)(64 | Mathf.Clamp((int)(columns.Tone(drum) * 8f), 0, 7) << 2 | (n.y > 0.6f && at.y > 8f && broken > 0.45f ? 2 : 0));
        }
        int leaf = tree.LeafAt(into), air = tree.LeafAt(at + n * 0.2f);
        int fresh = hold != null && hold.Gone(at + n * 0.6f) ? 2 : !gone[air] || leaf == air ? 0 : went[air] > 243 ? 3 : went[air] > 229 ? 2 : went[air] > 200 ? 1 : 0;
        bool soft = !tree.uncut[leaf] && tree.Soft(tree.Bed(leaf));
        float tone = tree.uncut[leaf] ? 0.45f : 0.5f * Seeded.Unit(tree.seed, 16692, tree.Bed(leaf)) + 0.5f * Seeded.Unit(tree.seed, 16693, (int)(tree.paths[leaf] & 0xffffff));
        return (byte)((soft ? 32 : 0) | Mathf.Clamp((int)(tone * 8f), 0, 7) << 2 | fresh);
    }
}
