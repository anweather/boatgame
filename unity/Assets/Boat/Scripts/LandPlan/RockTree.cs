// The rock before anything falls (#1661), as a tree of cuts: first the great cracks that run through every bed, then the beds, all tilted together, then each bed's own steep cracks, every cut straying a little from its set and stopping where it meets an older one, as real cracks do. A leaf is a block; any branch is a slab of many blocks with flat sides of its own. Only the rock within Deep of the old face is cut. The leaves under a branch lie side by side in number, so a branch is a range.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct RockNode
{
    public RockCut cut;
    public int under, over, up, from, to, bed;
    public bool master;
}

public sealed class RockTree
{
    public const float Deep = 13f;
    const int Salt = 16610;

    public readonly RockKind kind;
    public readonly int seed;
    public readonly List<RockNode> nodes = new();
    public readonly List<ConvexRock> bodies = new();
    public readonly List<int> leaves = new();
    public readonly List<bool> uncut = new();
    public readonly List<ulong> paths = new();
    public readonly List<float> bedAt = new();
    public readonly Vector3 bedUp;
    readonly Func<Vector3, float> old;
    readonly Func<Vector3, float, bool> within;
    readonly float faceTurn;

    public RockTree(RockKind kind, int seed, Vector3 lo, Vector3 hi, float faceTurn, Func<Vector3, float> old, Func<Vector3, float, bool> within = null)
    {
        this.kind = kind;
        this.seed = seed;
        this.old = old;
        this.within = within;
        this.faceTurn = faceTurn;
        float t = kind.tilt * Mathf.Deg2Rad, a = (kind.tiltFrom + faceTurn) * Mathf.Deg2Rad;
        bedUp = new Vector3(Mathf.Sin(t) * Mathf.Cos(a), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(a));
        var whole = ConvexRock.Box(lo, hi);
        whole.Reach(bedUp, out float low, out float high);
        float at = low - 4f * U(0, 1);
        for (int k = 0; at < high; k++)
        {
            bedAt.Add(at);
            float v = U(k, 2);
            bool softBed = Soft(k);
            at += softBed ? Mathf.Lerp(kind.softLeast, kind.softMost, U(k, 3) * U(k, 5)) : Mathf.Lerp(kind.hardLeast, kind.hardMost, v);
        }
        Grow(whole, -1, 1, 0, bedAt.Count, 0f);
    }

    float U(int k, int what) => Seeded.Unit(seed, Salt + what, k);

    float N(ulong path, int what) => Seeded.Unit(seed, Salt + what, (int)(path & 0xffffff), (int)(path >> 24 & 0xffffff));

    public bool Soft(int bed) => kind.softMost > 0f && (bed & 1) == 1;

    public float Hardness(int bed) => Soft(bed) ? kind.soft : kind.hard * (0.86f + 0.14f * U(bed, 4));

    public Vector3 Way(int set, float turn, float lean)
    {
        float a = (faceTurn + kind.strikes[set] + turn) * Mathf.Deg2Rad, l = (kind.lean[set] + lean) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(a) * Mathf.Cos(l), Mathf.Sin(l), Mathf.Sin(a) * Mathf.Cos(l));
    }

    static ulong Down(ulong path, int side)
    {
        unchecked
        {
            ulong h = path * 0x9E3779B97F4A7C15ul + (ulong)(side + 1) * 0xC2B2AE3D27D4EB4Ful;
            return h ^ h >> 29;
        }
    }

    int Grow(ConvexRock body, int up, ulong path, int bedFrom, int bedTo, float slip)
    {
        int me = nodes.Count;
        nodes.Add(new RockNode { up = up, under = -1, over = -1, from = leaves.Count, bed = -1 });
        bodies.Add(body);
        body.Bounds(out var lo, out var hi);
        var middle = (lo + hi) * 0.5f;
        float round = (hi - lo).magnitude * 0.5f, f = old(middle);
        bool kept = f < round * 1.3f + 1f && f > -(round * 1.3f + Deep) && (within == null || within(middle, round));
        if (slip != 0f && bedTo - bedFrom > 1) (bedFrom, bedTo) = (Mathf.Max(0, bedFrom - 6), Mathf.Min(bedAt.Count, bedTo + 6));
        Narrow(body, slip, ref bedFrom, ref bedTo);
        if (!kept)
        {
            uncut.Add(true);
            return Leaf(me, path, bedFrom, bedTo);
        }
        if (!Choose(body, path, bedFrom, bedTo, slip, out var cut, out bool master)) return Leaf(me, path, bedFrom, bedTo);
        ConvexRock a = body.Under(cut), b = body.Under(cut.Turned);
        if (a == null || b == null || a == body || b == body)
        {
            body.Volume(out var heavy);
            cut = RockCut.Through(cut.n, heavy);
            (a, b) = (body.Under(cut), body.Under(cut.Turned));
        }
        if (a == null || b == null || a == body || b == body) return Leaf(me, path, bedFrom, bedTo);
        bool slips = master && Mathf.Abs(cut.n.y) < 0.6f && N(path, 24) < 0.55f;
        int l = Grow(a, me, Down(path, 0), bedFrom, bedTo, slip), r = Grow(b, me, Down(path, 1), bedFrom, bedTo, slips ? slip + 4.4f * (N(path, 25) - 0.5f) : slip);
        var n = nodes[me];
        n.cut = cut;
        n.under = l;
        n.over = r;
        n.to = leaves.Count;
        n.master = master;
        n.bed = bedTo - bedFrom == 1 ? bedFrom : -1;
        nodes[me] = n;
        return me;
    }

    int Leaf(int me, ulong path, int bedFrom, int bedTo)
    {
        var n = nodes[me];
        leaves.Add(me);
        paths.Add(path);
        if (uncut.Count < leaves.Count) uncut.Add(false);
        n.to = leaves.Count;
        n.bed = (bedFrom + bedTo - 1) / 2;
        nodes[me] = n;
        return me;
    }

    void Narrow(ConvexRock body, float slip, ref int from, ref int to)
    {
        body.Reach(bedUp, out float lo, out float hi);
        while (to - from > 1 && bedAt[from + 1] + slip <= lo + 0.01f) from++;
        while (to - from > 1 && bedAt[to - 1] + slip >= hi - 0.01f) to--;
    }

    bool Choose(ConvexRock body, ulong path, int bedFrom, int bedTo, float slip, out RockCut cut, out bool master)
    {
        cut = default;
        body.Reach(bedUp, out float lo, out float hi);
        bool one = bedTo - bedFrom == 1;
        float thick = one ? hi - lo : 0f;
        int set = -1;
        float most = 0f, from = 0f, to = 0f;
        for (int k = 0; k < kind.strikes.Length; k++)
        {
            body.Reach(Way(k, 0f, 0f), out float a, out float b);
            float apart = one ? kind.apart[k] * Mathf.Lerp(1f - kind.bedShare, 1f + kind.bedShare, Mathf.Clamp01(thick / kind.hardMost)) * (Soft(bedFrom) ? 1.5f : 1f) : kind.masterApart * (k == 0 ? 0.5f : k == 1 ? 1f : 1.5f);
            float r = (b - a) / apart;
            if (r <= most) continue;
            most = r;
            set = k;
            from = a;
            to = b;
        }
        master = !one;
        if (one && thick / (kind.acrossApart * (0.6f + 0.9f * N(path, 20))) > most && thick > 2f * kind.leastPiece)
        {
            var tilt = new Vector3(N(path, 21) - 0.5f, 0f, N(path, 22) - 0.5f) * (kind.stray * 0.045f);
            body.Bounds(out var b0, out var b1);
            cut = RockCut.Through((bedUp + tilt).normalized, (b0 + b1) * 0.5f + bedUp * (thick * 0.5f * (N(path, 23) - 0.5f)));
            return true;
        }
        float enough = 1.15f + kind.uneven * 1.9f * N(path, 11) * N(path, 12);
        if (!one && (hi - lo) / (kind.masterApart * (1.1f + 1.6f * N(path, 18))) > most) return Bedded(path, bedFrom, bedTo, slip, out cut);
        if (most > enough && (one || most > 1.5f))
        {
            if (one && to - from < 2f * kind.leastPiece) return false;
            float at = Mathf.Lerp(from, to, 0.5f + 0.38f * (N(path, 13) - 0.5f) * 2f * Mathf.Min(1f, 0.6f + 0.4f * most));
            var n = Way(set, kind.stray * 2f * (N(path, 14) + N(path, 15) - 1f), kind.stray * 1.6f * (N(path, 16) + N(path, 17) - 1f));
            var centre = Vector3.zero;
            body.Bounds(out var l, out var h);
            centre = (l + h) * 0.5f;
            var way = Way(set, 0f, 0f);
            cut = RockCut.Through(n, centre + way * (at - Vector3.Dot(way, centre)));
            return true;
        }
        if (one) return false;
        return Bedded(path, bedFrom, bedTo, slip, out cut);
    }

    bool Bedded(ulong path, int bedFrom, int bedTo, float slip, out RockCut cut)
    {
        int middle = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(bedFrom, bedTo, 0.3f + 0.4f * N(path, 19))), bedFrom + 1, bedTo - 1);
        cut = new RockCut(bedUp, bedAt[middle] + slip);
        return true;
    }

    public int LeafAt(Vector3 p)
    {
        int k = 0;
        while (nodes[k].under >= 0) k = nodes[k].cut.Over(p) <= 0f ? nodes[k].under : nodes[k].over;
        return nodes[k].from;
    }

    public RockCut Between(Vector3 p, Vector3 q)
    {
        int k = 0;
        while (nodes[k].under >= 0)
        {
            var n = nodes[k];
            bool a = n.cut.Over(p) <= 0f, b = n.cut.Over(q) <= 0f;
            if (a != b) return n.cut;
            k = a ? n.under : n.over;
        }
        return default;
    }

    public ConvexRock Block(int leaf) => bodies[leaves[leaf]];
    public int Bed(int leaf) => nodes[leaves[leaf]].bed;
}
