// A piece of broken wall (#1660), 64 m wide, 64 m tall and Deep deep, as the falling left it (RockTree, RockFalls): the tree of cuts with whole branches that went the same way made one, each leaf either gone (and how lately) or rock (its bed, and the flat that weather drew it to). Every place and cut is a whole number, so a place is rock or air alike on every machine.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum WallCut { Blocks, Columns, Shells }

public struct WallLeaf
{
    public bool gone, soft, worn;
    public byte young, tone;
    public sbyte nx, ny, nz;
    public short off;
    public byte back;
}

public sealed class WallPiece
{
    public const int Unit = 256, Turn = 16384;
    public const int Wide = 64, Tall = 64;
    public const float Deep = 13f;

    readonly short[] nx, ny, nz;
    readonly int[] d, over;
    int[] under;
    readonly WallLeaf[] leaves;
    public const int Hollows = 33, HollowEvery = 2, HollowUnit = 32;
    public WallCut cut;
    public byte[] hollows = new byte[Hollows * Hollows];

    public int Cuts => d.Length;
    public int Leaves => leaves.Length;

    WallPiece(short[] nx, short[] ny, short[] nz, int[] d, int[] over, WallLeaf[] leaves)
    {
        this.nx = nx;
        this.ny = ny;
        this.nz = nz;
        this.d = d;
        this.over = over;
        this.leaves = leaves;
    }

    public int LeafAt(int s, int y, int deep)
    {
        int k = d.Length == 0 ? -1 : 0;
        while (k >= 0)
        {
            long v = (long)nx[k] * s + (long)ny[k] * y + (long)nz[k] * deep;
            k = v <= (long)d[k] * Turn ? under[k] : over[k];
        }
        return ~k;
    }

    public ref readonly WallLeaf Leaf(int leaf) => ref leaves[leaf];

    public int HollowAt(int s, int y)
    {
        int u = Math.Min(Math.Max(s + Wide * Unit / 2, 0), Wide * Unit - 1), v = Math.Min(Math.Max(y, 0), Tall * Unit - 1);
        const int Each = HollowEvery * Unit;
        int i = u / Each, j = v / Each, a = u - i * Each, b = v - j * Each, o = j * Hollows + i;
        long low = hollows[o] * (Each - a) + hollows[o + 1] * a, high = hollows[o + Hollows] * (Each - a) + hollows[o + Hollows + 1] * a;
        return (int)((low * (Each - b) + high * b) / ((long)Each * Each / (Unit / HollowUnit)));
    }

    public bool Between(int s0, int y0, int d0, int s1, int y1, int d1, out Vector3 n)
    {
        int k = d.Length == 0 ? -1 : 0;
        while (k >= 0)
        {
            bool a = (long)nx[k] * s0 + (long)ny[k] * y0 + (long)nz[k] * d0 <= (long)d[k] * Turn, b = (long)nx[k] * s1 + (long)ny[k] * y1 + (long)nz[k] * d1 <= (long)d[k] * Turn;
            if (a != b)
            {
                n = new Vector3(nx[k], ny[k], nz[k]) / Turn;
                return true;
            }
            k = a ? under[k] : over[k];
        }
        n = default;
        return false;
    }

    public static WallPiece Of(RockTree tree, Func<int, bool> gone, Func<int, WallLeaf> kept, Func<int, byte> young, Func<int, bool> air)
    {
        var cuts = new List<(short x, short y, short z, int d)>();
        var links = new List<(int under, int over)>();
        var leaves = new List<WallLeaf>();
        int Leaf(WallLeaf l)
        {
            leaves.Add(l);
            return ~(leaves.Count - 1);
        }
        bool Same(int from, int to, out WallLeaf one, out bool any)
        {
            one = default;
            any = false;
            for (int l = from; l < to; l++)
            {
                if (air(l)) continue;
                var now = gone(l) ? new WallLeaf { gone = true, young = young(l) } : kept(l);
                if (!any)
                {
                    one = now;
                    any = true;
                    continue;
                }
                if (now.gone != one.gone || now.young != one.young || now.soft != one.soft || now.worn || one.worn) return false;
            }
            return true;
        }
        int Grow(int k)
        {
            var o = tree.nodes[k];
            if (Same(o.from, o.to, out var one, out bool any)) return any ? Leaf(one) : int.MinValue;
            int at = cuts.Count;
            cuts.Add(((short)Mathf.RoundToInt(o.cut.n.x * Turn), (short)Mathf.RoundToInt(o.cut.n.y * Turn), (short)Mathf.RoundToInt(o.cut.n.z * Turn), Mathf.RoundToInt(o.cut.d * Unit)));
            links.Add(default);
            int u = Grow(o.under), v = Grow(o.over);
            if (u == int.MinValue || v == int.MinValue)
            {
                int left = u == int.MinValue ? v : u;
                links[at] = (left, left);
            }
            else links[at] = (u, v);
            return at;
        }
        Grow(0);
        int n = cuts.Count;
        var p = new WallPiece(new short[n], new short[n], new short[n], new int[n], new int[n], leaves.ToArray()) { under = new int[n] };
        for (int k = 0; k < n; k++)
        {
            (p.nx[k], p.ny[k], p.nz[k], p.d[k]) = cuts[k];
            (p.under[k], p.over[k]) = links[k];
        }
        return p.Tight();
    }

    WallPiece Tight()
    {
        int n = d.Length;
        var skip = new int[n];
        for (int k = n - 1; k >= 0; k--) skip[k] = under[k] == over[k] ? under[k] >= 0 ? skip[under[k]] : under[k] : k;
        var place = new int[n];
        int kept = 0;
        for (int k = 0; k < n; k++)
            if (skip[k] == k) place[k] = kept++;
        int To(int k) => k < 0 ? k : skip[k] < 0 ? skip[k] : place[skip[k]];
        var t = new WallPiece(new short[kept], new short[kept], new short[kept], new int[kept], new int[kept], leaves) { under = new int[kept], hollows = hollows };
        for (int k = 0; k < n; k++)
        {
            if (skip[k] != k) continue;
            int at = place[k];
            (t.nx[at], t.ny[at], t.nz[at], t.d[at]) = (nx[k], ny[k], nz[k], d[k]);
            (t.under[at], t.over[at]) = (To(under[k]), To(over[k]));
        }
        return t;
    }

    public void Write(BinaryWriter w)
    {
        w.Write(d.Length);
        w.Write(leaves.Length);
        foreach (var part in new[] { nx, ny, nz })
            foreach (short v in part) w.Write(v);
        foreach (var part in new[] { d, under, over })
            foreach (int v in part) w.Write(v);
        w.Write(hollows);
        foreach (var l in leaves) w.Write((byte)((l.gone ? 1 : 0) | (l.soft ? 2 : 0) | (l.worn ? 4 : 0) | l.tone << 3));
        foreach (var l in leaves) w.Write(l.young);
        foreach (var l in leaves)
            if (l.worn)
            {
                w.Write(l.nx);
                w.Write(l.ny);
                w.Write(l.nz);
                w.Write(l.off);
                w.Write(l.back);
            }
    }

    public static WallPiece Read(BinaryReader r)
    {
        int n = r.ReadInt32(), m = r.ReadInt32();
        short[] Shorts()
        {
            var a = new short[n];
            for (int k = 0; k < n; k++) a[k] = r.ReadInt16();
            return a;
        }
        int[] Ints()
        {
            var a = new int[n];
            for (int k = 0; k < n; k++) a[k] = r.ReadInt32();
            return a;
        }
        short[] x = Shorts(), y = Shorts(), z = Shorts();
        int[] far = Ints(), low = Ints(), high = Ints();
        var hollow = r.ReadBytes(Hollows * Hollows);
        var leaves = new WallLeaf[m];
        for (int k = 0; k < m; k++)
        {
            byte b = r.ReadByte();
            leaves[k] = new WallLeaf { gone = (b & 1) != 0, soft = (b & 2) != 0, worn = (b & 4) != 0, tone = (byte)(b >> 3) };
        }
        for (int k = 0; k < m; k++) leaves[k].young = r.ReadByte();
        for (int k = 0; k < m; k++)
            if (leaves[k].worn) (leaves[k].nx, leaves[k].ny, leaves[k].nz, leaves[k].off, leaves[k].back) = (r.ReadSByte(), r.ReadSByte(), r.ReadSByte(), r.ReadInt16(), r.ReadByte());
        return new WallPiece(x, y, z, far, high, leaves) { under = low, hollows = hollow };
    }
}
