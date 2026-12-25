// The face between falls (#1661): the old smooth face, its soft beds worn back under the hard ones, each block of it drawn a little toward a flat of its own as weather finds the cracks, and the old heap of fine stuff lying against it. What the falls, the skin and the settling all ask how far they are from the stone.
using System;
using UnityEngine;

public sealed class WornRock
{
    public float soft, flat;
    public Func<Vector3, float> heap;
    readonly RockTree tree;
    readonly Func<Vector3, float> old;
    readonly Vector4[] flats;
    readonly float[] back, held;

    public WornRock(RockTree tree, Func<Vector3, float> old, float soft, float flat, Func<Vector3, float> share = null)
    {
        this.tree = tree;
        this.old = old;
        this.soft = soft;
        this.flat = flat;
        int n = tree.leaves.Count;
        flats = new Vector4[n];
        back = new float[n];
        held = new float[n];
        System.Threading.Tasks.Parallel.For(0, n, l =>
        {
            int slab = Slab(tree, l);
            var body = tree.bodies[slab];
            body.Volume(out var c);
            float runs = Mathf.Clamp01(0.35f + 1.9f * RockNoise.At((c.x + 0.7f * c.z) / 23f, tree.Bed(l) * 3.7f, 16632));
            back[l] = runs * soft * 1.4f * Mathf.Max(0f, tree.kind.hard * 0.93f - tree.Hardness(tree.Bed(l))) * (0.5f + 1.1f * Seeded.Unit(tree.seed, 16630, tree.Bed(l)));
            const float e = 0.5f;
            var n0 = new Vector3(old(c + Vector3.right * e) - old(c - Vector3.right * e), old(c + Vector3.up * e) - old(c - Vector3.up * e), old(c + Vector3.forward * e) - old(c - Vector3.forward * e)).normalized;
            held[l] = tree.uncut[l] ? 0f : Mathf.Clamp01((0.75f - n0.y) / 0.3f) * (share == null ? 1f : share(c));
            Vector3 best = n0;
            float most = 0.55f;
            foreach (var cut in body.cuts)
            {
                float d = Vector3.Dot(cut.n, n0);
                if (d <= most) continue;
                most = d;
                best = cut.n;
            }
            var way = (n0 + best * 0.9f).normalized;
            var on = c - n0 * old(c);
            float off = tree.kind.rough * (Seeded.Unit(tree.seed, 16631, slab) - 0.5f) + 0.04f * (Seeded.Unit(tree.seed, 16633, l) - 0.5f);
            flats[l] = new Vector4(way.x, way.y, way.z, Vector3.Dot(way, on) + off);
        });
    }

    public void Flat(int leaf, out Vector4 to, out float gone, out float share)
    {
        to = flats[leaf];
        gone = back[leaf];
        share = held[leaf];
    }

    static int Slab(RockTree tree, int leaf)
    {
        int k = tree.leaves[leaf], bed = tree.nodes[k].bed;
        while (tree.nodes[k].up >= 0)
        {
            int up = tree.nodes[k].up;
            if (tree.nodes[up].bed != bed) break;
            tree.bodies[up].Bounds(out var lo, out var hi);
            if ((hi - lo).magnitude > 13f + 17f * Seeded.Unit(tree.seed, 16634, up)) break;
            k = up;
        }
        return k;
    }

    public float Wall(Vector3 p) => Wall(p, old(p));

    float Wall(Vector3 p, float f)
    {
        if (f > 6f || f < -6f || (flat <= 0f && soft <= 0f)) return f;
        int l = tree.LeafAt(p);
        var c = flats[l];
        float plane = c.x * p.x + c.y * p.y + c.z * p.z - c.w;
        return f + held[l] * (flat * Mathf.Clamp(plane - f, -1.5f, 1.5f) + back[l]);
    }

    public float Off(Vector3 p)
    {
        float o = old(p), f = Wall(p, o);
        if (heap == null || f < -3f) return f;
        return Mathf.Min(f, (p.y - heap(p)) * 0.82f);
    }

    public bool Heap(Vector3 p) => heap != null && (p.y - heap(p)) * 0.82f < Wall(p);
}
