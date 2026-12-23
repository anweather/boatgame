// How a slab that falls breaks up (#1661): along the cracks it already had, then along new ones that run the same ways, each part either holding together or breaking again, more readily the softer the rock, the higher the drop and the bigger the part, so there are a few great pieces and very many small ones. What would be smaller than Least goes to the fine stuff that fills the heap. A piece keeps the old face it had on its outer side, and loses a corner or two.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RockBreaking
{
    public const float Least = 0.22f, Greatest = 220f;

    readonly RockTree tree;
    readonly Func<Vector3, float> old;
    readonly bool[] was;
    readonly float foot;
    public readonly List<RockPiece> pieces = new();
    public float fine;
    int fallen;

    public RockBreaking(RockTree tree, Func<Vector3, float> old, bool[] was, float foot)
    {
        this.tree = tree;
        this.old = old;
        this.was = was;
        this.foot = foot;
    }

    float U(int a, int b, int c) => Seeded.Unit(tree.seed, 16650 + c, a, b);

    public void Fall(RockFall f)
    {
        int from = pieces.Count;
        Down(f.node, f.winter);
        for (int k = from; k < pieces.Count; k++) pieces[k].fall = fallen;
        fallen++;
    }

    void Down(int node, int winter)
    {
        var n = tree.nodes[node];
        bool whole = true, any = false;
        for (int l = n.from; l < n.to; l++)
        {
            if (was[l]) whole = false;
            else any = true;
        }
        if (!any) return;
        var body = tree.bodies[node];
        float volume = body.Volume(out var middle);
        if (n.under >= 0 && (!whole || !Holds(volume, middle, node, 0)))
        {
            Down(n.under, winter);
            Down(n.over, winter);
            return;
        }
        body = Faced(body);
        if (body != null) Break(body, node, 1, n.from, winter);
    }

    bool Holds(float volume, Vector3 middle, int a, int b)
    {
        if (volume > Greatest) return false;
        float hard = Mathf.Clamp01(1f - tree.kind.breaks), drop = Mathf.Clamp01((middle.y - foot) / 90f);
        float hold = (0.42f + 0.3f * hard) * (1f - 0.35f * drop) * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(Mathf.Log(Mathf.Max(volume, 1f)) / 5.4f));
        return U(a, b, 0) < hold;
    }

    ConvexRock Faced(ConvexRock body)
    {
        for (int k = 0; k < 2; k++)
        {
            body.Volume(out var c);
            float f = old(c);
            if (Mathf.Abs(f) > 9f) return f > 0f ? null : body;
            const float e = 0.7f;
            var n = new Vector3(old(c + Vector3.right * e) - old(c - Vector3.right * e), old(c + Vector3.up * e) - old(c - Vector3.up * e), old(c + Vector3.forward * e) - old(c - Vector3.forward * e)).normalized;
            body = body.Under(RockCut.Through(n, c - n * f));
            if (body == null) return null;
        }
        return body;
    }

    void Break(ConvexRock body, int a, int path, int leaf, int winter)
    {
        float volume = body.Volume(out var middle);
        if (volume < Least)
        {
            fine += volume;
            return;
        }
        if (path > 1 << 20 || Holds(volume, middle, a, path))
        {
            int chips = volume > 6f ? 7 : volume > 1f ? 5 : 3;
            for (int k = 0; k < chips; k++)
            {
                var way = new Vector3(U(a, path * 8 + k, 5) - 0.5f, U(a, path * 8 + k, 6) - 0.5f, U(a, path * 8 + k, 7) - 0.5f).normalized;
                body.Reach(way, out float lo, out float hi);
                var cut = body.Under(new RockCut(way, Mathf.Lerp(hi, lo, 0.03f + 0.12f * U(a, path * 8 + k, 8))));
                if (cut != null) body = cut;
            }
            float left = body.Volume(out _);
            fine += volume - left;
            pieces.Add(RockPiece.Of(body, leaf, winter));
            return;
        }
        float most = 0f;
        Vector3 best = Vector3.up;
        for (int s = 0; s <= tree.kind.strikes.Length; s++)
        {
            var way = s < tree.kind.strikes.Length ? tree.Way(s, 24f * (U(a, path, 10 + s) - 0.5f), 24f * (U(a, path, 14 + s) - 0.5f)) : (tree.bedUp + new Vector3(U(a, path, 20) - 0.5f, 0f, U(a, path, 21) - 0.5f) * 0.4f).normalized;
            body.Reach(way, out float lo, out float hi);
            if (hi - lo <= most) continue;
            most = hi - lo;
            best = way;
        }
        body.Reach(best, out float l, out float h);
        var c = new RockCut(best, Mathf.Lerp(l, h, 0.28f + 0.44f * U(a, path, 3)));
        ConvexRock under = body.Under(c), over = body.Under(c.Turned);
        if (under != null) Break(under, a, path * 2, leaf, winter);
        if (over != null) Break(over, a, path * 2 + 1, leaf, winter);
    }
}
