// Where each loose rock of an island meets its ground (676): the line round its foot in short straight stretches, cut once from the rock as it is drawn, each with how far the rock leans out over the ground there; kept as whole numbers of 1/256 m, for the ground round the eye is told of them again and again (FootMap).
using System.Collections.Generic;
using UnityEngine;

public sealed class StoneFeet
{
    public const float Fine = 256f, LooksUp = 1.3f, OverMost = 0.6f, Aside = 0.15f;

    public struct Stretch
    {
        public short ax, az, bx, bz, over;
    }

    public struct Foot
    {
        public Vector2 at;
        public float high, reach;
        public int first, count;
    }

    public readonly List<Foot> feet = new();
    public readonly List<Stretch> stretches = new();

    static short Short(float metres) => (short)Mathf.Clamp(Mathf.RoundToInt(metres * Fine), short.MinValue, short.MaxValue);

    internal static StoneFeet Of(IslandRocks.Made made)
    {
        var all = new StoneFeet();
        foreach (var r in made.rocks) all.One(r, made.verts, made.lichens);
        return all;
    }

    void One(IslandRocks.Rock r, Vector3[] verts, Vector4[] known)
    {
        var at = new Vector2(r.at.x, r.at.z);
        int first = stretches.Count;
        float reach = 0f, high = 0f;
        for (int k = r.first; k < r.first + r.count; k++) high = Mathf.Max(high, known[k].w);
        for (int t = r.first; t < r.first + r.count; t += 3)
        {
            if (!Crossed(t, at, verts, known, out var a, out var b)) continue;
            reach = Mathf.Max(reach, Mathf.Max(a.magnitude, b.magnitude));
            stretches.Add(new Stretch { ax = Short(a.x), az = Short(a.y), bx = Short(b.x), bz = Short(b.y), over = Short(Over(a, b, at, r, verts, known)) });
        }
        if (stretches.Count > first) feet.Add(new Foot { at = at, high = high, reach = reach, first = first, count = stretches.Count - first });
    }

    static bool Crossed(int t, Vector2 at, Vector3[] verts, Vector4[] known, out Vector2 a, out Vector2 b)
    {
        a = b = default;
        int found = 0;
        for (int e = 0; e < 3; e++)
        {
            int i = t + e, j = t + (e + 1) % 3;
            float hi = known[i].w, hj = known[j].w;
            if (hi > 0f == hj > 0f) continue;
            var p = Vector3.Lerp(verts[i], verts[j], hi / (hi - hj));
            var q = new Vector2(p.x, p.z) - at;
            if (hi > 0f) a = q;
            else b = q;
            found++;
        }
        return found == 2 && (b - a).sqrMagnitude >= 1e-5f;
    }

    static float Over(Vector2 a, Vector2 b, Vector2 at, IslandRocks.Rock r, Vector3[] verts, Vector4[] known)
    {
        var along = (b - a).normalized;
        var out_ = new Vector2(-along.y, along.x);
        float wide = (b - a).magnitude, over = 0f;
        for (int k = r.first; k < r.first + r.count; k++)
        {
            if (known[k].w < 0f || known[k].w > LooksUp) continue;
            var p = new Vector2(verts[k].x, verts[k].z) - at - a;
            float on = Vector2.Dot(p, along);
            if (on > -Aside && on < wide + Aside) over = Mathf.Max(over, Vector2.Dot(p, out_));
        }
        return Mathf.Min(over, OverMost);
    }
}
