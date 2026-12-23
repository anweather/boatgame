using System.Collections.Generic;
using UnityEngine;

// A dinosaur's flesh from numbers (K44): round-ended cones and eggs of muscle melted into one another, each hung on a bone, with hollows pressed in for an eye or a nostril, so a leg grows out of a flank and a neck out of a chest with no seam. It answers how far a place is from the skin (below nothing is inside), and which bones carry the flesh there. Places are of the animal standing at rest, z ahead, y up, x to its right.
public sealed class BeastFlesh
{
    struct Part
    {
        public Vector3 a, b, size;
        public float ra, rb, melt, bound;
        public int bone, before, after;
        public bool egg, hollow;
        public Vector3 middle;
    }

    readonly List<Part> parts = new();
    public Vector3 low = new(1e9f, 1e9f, 1e9f), high = new(-1e9f, -1e9f, -1e9f);
    public float thinnest;

    void Add(Part p, Vector3 reach)
    {
        p.middle = p.egg ? p.a : (p.a + p.b) * 0.5f;
        p.bound = p.egg ? Mathf.Max(p.size.x, Mathf.Max(p.size.y, p.size.z)) : (p.a - p.b).magnitude * 0.5f + Mathf.Max(p.ra, p.rb);
        parts.Add(p);
        if (p.hollow) return;
        low = Vector3.Min(low, Vector3.Min(p.a, p.egg ? p.a : p.b) - reach);
        high = Vector3.Max(high, Vector3.Max(p.a, p.egg ? p.a : p.b) + reach);
    }

    public void Cone(Vector3 a, float ra, Vector3 b, float rb, int bone, float melt, int before = -1, int after = -1)
    {
        ra = Mathf.Max(ra, thinnest);
        rb = Mathf.Max(rb, thinnest);
        Add(new Part { a = a, b = b, ra = ra, rb = rb, bone = bone, before = before, after = after, melt = melt }, Vector3.one * Mathf.Max(ra, rb));
    }

    public void Egg(Vector3 at, Vector3 size, int bone, float melt) => Add(new Part { a = at, b = at, size = size, bone = bone, before = -1, after = -1, melt = melt, egg = true }, size);

    public void Hollow(Vector3 at, Vector3 size, float melt) => Add(new Part { a = at, b = at, size = size, bone = -1, melt = melt, egg = true, hollow = true }, size);

    static float Off(in Part p, Vector3 at, out float along)
    {
        along = 0f;
        if (p.egg)
        {
            var q = at - p.a;
            float k0 = new Vector3(q.x / p.size.x, q.y / p.size.y, q.z / p.size.z).magnitude, k1 = new Vector3(q.x / (p.size.x * p.size.x), q.y / (p.size.y * p.size.y), q.z / (p.size.z * p.size.z)).magnitude;
            return k1 > 1e-6f ? k0 * (k0 - 1f) / k1 : -Mathf.Min(p.size.x, Mathf.Min(p.size.y, p.size.z));
        }
        var ab = p.b - p.a;
        along = Mathf.Clamp01(Vector3.Dot(at - p.a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f));
        float eased = along * along * (3f - 2f * along);
        return (at - (p.a + ab * along)).magnitude - Mathf.Lerp(p.ra, p.rb, Mathf.Lerp(along, eased, 0.5f));
    }

    public int Near(Vector3 at, float within, int[] into)
    {
        int n = 0;
        for (int k = 0; k < parts.Count; k++)
            if ((parts[k].middle - at).magnitude - parts[k].bound < within + parts[k].melt) into[n++] = k;
        return n;
    }

    public int Count => parts.Count;

    public float At(Vector3 at, int[] near, int count)
    {
        float d = 1e6f;
        for (int i = 0; i < count; i++)
        {
            var p = parts[near[i]];
            float o = Off(p, at, out _);
            if (p.hollow)
            {
                float h = Mathf.Max(p.melt - Mathf.Abs(-o - d), 0f) / p.melt;
                d = Mathf.Max(d, -o) + h * h * p.melt * 0.25f;
                continue;
            }
            float u = Mathf.Max(p.melt - Mathf.Abs(o - d), 0f) / p.melt;
            d = Mathf.Min(d, o) - u * u * p.melt * 0.25f;
        }
        return d;
    }

    public void Bones(Vector3 at, float soft, float[] weights, int[] bones, float[] into, int slot)
    {
        System.Array.Clear(weights, 0, weights.Length);
        float least = 1e6f;
        foreach (var p in parts)
            if (!p.hollow) least = Mathf.Min(least, Off(p, at, out _));
        foreach (var p in parts)
        {
            if (p.hollow) continue;
            float o = Off(p, at, out float along) - least;
            if (o > soft * 6f) continue;
            float w = Mathf.Exp(-o / soft), back = p.before >= 0 ? Mathf.Clamp01(0.5f - along) : 0f, on = p.after >= 0 ? Mathf.Clamp01(along - 0.5f) : 0f;
            weights[p.bone] += w * (1f - back - on);
            if (back > 0f) weights[p.before] += w * back;
            if (on > 0f) weights[p.after] += w * on;
        }
        float sum = 0f;
        for (int k = 0; k < 4; k++)
        {
            int best = 0;
            for (int b = 1; b < weights.Length; b++)
                if (weights[b] > weights[best]) best = b;
            bones[slot * 4 + k] = best;
            into[slot * 4 + k] = weights[best];
            sum += weights[best];
            weights[best] = 0f;
        }
        for (int k = 0; k < 4; k++) into[slot * 4 + k] /= sum;
    }
}
