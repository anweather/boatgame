// Makes a piece of broken wall (#1660) by the falling itself: a bare upright face 64 m square, given gullies and hollows, cut into beds and cracks, worn, and let fall for centuries. The same for the pieces made beforehand (fine blocks) and for a piece made as an island is raised (coarse ones); it runs on the threads it is given.
using System;
using UnityEngine;

public static class WallMaking
{
    public const float Soft = 2.6f, Flat = 0.85f, Shares = 0.3f, ThinBed = 1.2f;
    public const int Winters = 40;

    static float Shape(float s, float y, int seed)
    {
        float lean = s + 0.16f * y + 40f * Seeded.Unit(seed, 16601, 1);
        float cut = Mathf.Clamp01(1f - Mathf.Abs(RockNoise.At(lean / 34f, y / 190f + seed, 16602)) * 2.6f);
        float broad = Mathf.Clamp01(0.4f + RockNoise.At(s / 40f + 7f, y / 50f + seed, 16603));
        return 5f * cut * cut + 2.4f * broad;
    }

    public static WallPiece Made(RockKind kind, int seed) => Made(kind, seed, out _, out _);

    public static WallPiece Made(RockKind kind, int seed, out int blocks, out float took)
    {
        const float half = WallPiece.Wide * 0.5f;
        Vector3 lo = new(-half, 0f, -2f), hi = new(half, WallPiece.Tall, WallPiece.Deep + 9f);
        float Old(Vector3 p) => Shape(p.x, p.y, seed) - p.z;
        bool Spared(Vector3 p) => p.z > WallPiece.Deep - 1.5f;
        var tree = new RockTree(kind, seed, lo, hi, -90f, Old);
        var worn = new WornRock(tree, Old, Soft, Flat, p => Mathf.Clamp01(0.45f + 1.7f * RockNoise.Rough(p.x, p.y * 1.3f, 46f, 2, 16604 + seed)));
        var falls = new RockFalls(tree, Old, Spared, p => p.y + 30f, -30f);
        float whole = 0f;
        for (int l = 0; l < falls.rock.Length; l++) whole += falls.rock[l];
        falls.Winters(1, Winters, w => 0.024f * w, Shares, whole);
        took = 0f;
        foreach (var f in falls.falls) took += f.volume;
        blocks = tree.leaves.Count;
        int Over(int l)
        {
            int bed = tree.Bed(l);
            if (tree.uncut[l] || !tree.Soft(bed) || bed + 1 >= tree.bedAt.Count || tree.bedAt[bed + 1] - tree.bedAt[bed] >= ThinBed) return l;
            tree.Block(l).Volume(out var middle);
            return tree.LeafAt(middle + tree.bedUp * (0.6f * ThinBed + 0.5f * (tree.bedAt[bed + 1] - tree.bedAt[bed])));
        }
        byte Young(int l) => (byte)Mathf.RoundToInt(4f * Mathf.Clamp01((falls.wentAt[Over(l)] - Winters * 0.72f) / (Winters * 0.28f)));
        bool Air(int l)
        {
            tree.Block(l).Volume(out var c);
            tree.Block(l).Bounds(out var a, out var b);
            return Old(c) > (b - a).magnitude * 0.5f + 2.5f;
        }
        WallLeaf Kept(int l)
        {
            int bed = tree.Bed(l);
            var leaf = new WallLeaf { soft = tree.Soft(bed), tone = (byte)(Seeded.Unit(seed, 16605, bed) * 31.9f) };
            tree.Block(l).Bounds(out var a, out var b);
            l = Over(l);
            if (tree.uncut[l] || Old((a + b) * 0.5f) < -(b - a).magnitude * 0.5f - 5f) return leaf;
            worn.Flat(l, out var flat, out float back, out float held);
            leaf.worn = true;
            leaf.nx = (sbyte)Mathf.RoundToInt(flat.x * 127f);
            leaf.ny = (sbyte)Mathf.RoundToInt(flat.y * 127f);
            leaf.nz = (sbyte)Mathf.RoundToInt(flat.z * 127f);
            var on = (a + b) * 0.5f;
            var way = new Vector3(leaf.nx, leaf.ny, leaf.nz) / 127f;
            leaf.off = (short)Mathf.RoundToInt((Vector3.Dot(way, on) - (flat.x * on.x + flat.y * on.y + flat.z * on.z - flat.w)) * 100f);
            leaf.tone = (byte)(leaf.tone & 28 | Mathf.RoundToInt(held * 3f));
            leaf.back = (byte)Mathf.RoundToInt(Mathf.Clamp(back * 60f, 0f, 255f));
            return leaf;
        }
        var piece = WallPiece.Of(tree, l => falls.gone[Over(l)], Kept, Young, Air);
        for (int j = 0; j < WallPiece.Hollows; j++)
            for (int i = 0; i < WallPiece.Hollows; i++) piece.hollows[j * WallPiece.Hollows + i] = (byte)Mathf.RoundToInt(Mathf.Clamp(Shape(i * WallPiece.HollowEvery - half, j * WallPiece.HollowEvery, seed) * WallPiece.HollowUnit, 0f, 255f));
        return piece;
    }
}
