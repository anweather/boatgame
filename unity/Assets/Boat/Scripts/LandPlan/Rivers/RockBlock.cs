// The pieces a wall of rock by a river is broken into (#1770, RiverRock): a block, a flat piece of the wall told by its outline along and up it and by how far its face stands out and tips, cut in two by a crack; a mass lying in the turf or the pool; and where a fall strikes a slab and how far it is thrown out from it.
using System.Collections.Generic;
using UnityEngine;

public sealed class RockBlock
{
    public readonly List<Vector2> ring = new();
    public readonly List<bool> open = new();
    public Vector2 middle;
    public float depth, across, up, size;
    public int id;
    public bool atTheTop;

    public float Front(Vector2 p) => depth + across * (p.x - middle.x) + up * (p.y - middle.y);

    public void Measured()
    {
        float area = 0f;
        var sum = Vector2.zero;
        for (int k = 0; k < ring.Count; k++)
        {
            Vector2 a = ring[k] - ring[0], b = ring[(k + 1) % ring.Count] - ring[0];
            float part = 0.5f * (a.x * b.y - a.y * b.x);
            area += part;
            sum += (a + b) * (part / 3f);
        }
        size = Mathf.Sqrt(Mathf.Abs(area));
        middle = ring[0] + (Mathf.Abs(area) > 1e-6f ? sum / area : Vector2.zero);
    }

    public (float wide, float high) Spans()
    {
        Vector2 lo = ring[0], hi = ring[0];
        foreach (var p in ring) (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        return (hi.x - lo.x, hi.y - lo.y);
    }

    public RockBlock Cut(Vector2 on, Vector2 way, bool opens)
    {
        var part = new RockBlock { depth = depth, across = across, up = up, middle = middle, atTheTop = atTheTop };
        for (int k = 0; k < ring.Count; k++)
        {
            Vector2 a = ring[k], b = ring[(k + 1) % ring.Count];
            float u = (a.x - on.x) * way.y - (a.y - on.y) * way.x, v = (b.x - on.x) * way.y - (b.y - on.y) * way.x;
            if (u <= 0f)
            {
                part.ring.Add(a);
                part.open.Add(open[k]);
            }
            if (u <= 0f == v <= 0f) continue;
            part.ring.Add(Vector2.Lerp(a, b, u / (u - v)));
            part.open.Add(u <= 0f ? opens : open[k]);
        }
        for (int k = part.ring.Count - 1; k >= 0 && part.ring.Count > 2; k--)
            if ((part.ring[k] - part.ring[(k + 1) % part.ring.Count]).sqrMagnitude < 0.0016f)
            {
                part.ring.RemoveAt(k);
                part.open.RemoveAt(k);
            }
        if (part.ring.Count < 3) return null;
        part.Measured();
        part.depth = Front(part.middle);
        return part;
    }
}

public struct RockMass
{
    public Vector3 at, half;
    public Quaternion turned;
    public int salt;
}

public struct RiverStrike
{
    public Vector2 at, way;
    public float side, wide, high, out_;

    public float Pushes(float aside, float up, float parabola)
    {
        float under = high - up, within = RiverNoise.Ease(wide + 0.6f, wide + 0.15f, Mathf.Abs(aside - side));
        if (under < 0f || within <= 0f) return parabola;
        return Mathf.Lerp(parabola, Mathf.Max(parabola, out_ + 0.42f * Mathf.Sqrt(under)), within * RiverNoise.Ease(0f, 0.12f, under));
    }
}
