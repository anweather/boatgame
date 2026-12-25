using System.Collections.Generic;
using UnityEngine;

// The crowns of the test ground's trees (TestGroundTrees says what each looks like): a spruce's or larch's drooping whorls, a broadleaf's or pine's cloud of lumps, a wind-cut mat, a hedge's dark body under small lumps, and the leaf sprays laid on a near crown's skin.
public static class TestGroundCrowns
{
    const float Hedge = 0.9f;
    const int Fringes = 12;
    static readonly int[] Faces =
    {
        0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
        3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
    };

    public static void Whorls(TestGroundShape into, TestGroundShape fringe, TestTree t, Vector3 up, int salt, bool near, Vector2 uv)
    {
        int tiers = near ? 20 + (int)(TestGroundTrees.U(salt, 0, 821) * 8f) : 8;
        int sides = near ? 10 : 6;
        float from = t.height * t.clear, span = t.height - from;
        float sparse = t.species == TestSpecies.Larch ? 0.8f : 1f;
        var side = Vector3.Cross(up, Vector3.forward).normalized;
        var other = Vector3.Cross(up, side);
        for (int k = 0; k < tiers; k++)
        {
            float f = (k + 0.5f) / tiers;
            float at = from + span * (f + 0.6f / tiers) + span * 0.25f / tiers * TestGroundTrees.H(salt, k, 822);
            float envelope = Mathf.Pow(1f - f, 0.95f) * (f < 0.08f ? 0.8f : 1f) * (0.78f + 0.4f * TestGroundTrees.U(salt, k, 823)) * sparse;
            float wide = Mathf.Max(0.12f, t.crown * envelope * 0.9f * (near ? 0.72f : 1f));
            float droop = Mathf.Min(wide * 0.6f, span * 1.3f / tiers + wide * 0.2f);
            var apex = t.foot + up * at;
            float spin = TestGroundTrees.U(salt, k, 824) * Mathf.PI * 2f;
            int i0 = into.v.Count;
            float height01 = f;
            into.v.Add(apex);
            into.n.Add(up);
            into.uv.Add(TestGroundTrees.Shaded(uv, 0.05f));
            for (int s = 0; s < sides; s++)
            {
                float a = spin + (s + 0.35f * TestGroundTrees.H(salt * 31 + s, k, 825)) * Mathf.PI * 2f / sides;
                var out_ = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                float reach = wide * ((s & 1) == 0 ? 0.85f + 0.35f * TestGroundTrees.U(salt * 31 + s, k, 826) : 0.5f + 0.3f * TestGroundTrees.U(salt * 31 + s, k, 826));
                float tipShade = 0.55f + 0.3f * height01 + 0.25f * TestGroundTrees.H(salt * 31 + s, k, 828) + ((s & 1) == 0 ? 0.1f : -0.1f);
                float sag = droop * (0.75f + 0.5f * TestGroundTrees.U(salt * 31 + s, k, 827));
                var normal = (out_ * 0.9f + up * 0.45f).normalized;
                if (near)
                {
                    into.v.Add(apex + out_ * reach * 0.5f - up * sag * 0.22f);
                    into.n.Add((out_ * 0.6f + up * 0.8f).normalized);
                    into.uv.Add(TestGroundTrees.Shaded(uv, tipShade * 0.55f));
                }
                into.v.Add(apex + out_ * reach - up * sag);
                into.n.Add(normal);
                into.uv.Add(TestGroundTrees.Shaded(uv, tipShade));
            }
            if (near)
                for (int s = 0; s < Fringes; s++)
                {
                    float a = spin + (s + 0.5f + 0.4f * TestGroundTrees.H(salt * 37 + s, k, 914)) * Mathf.PI * 2f / Fringes;
                    var out_ = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                    float reach = wide * (0.95f + 0.35f * TestGroundTrees.U(salt * 37 + s, k, 915));
                    var tip = apex + out_ * reach - up * droop * (0.75f + 0.3f * TestGroundTrees.U(salt * 37 + s, k, 916));
                    var along = (out_ * reach - up * droop * 0.5f).normalized;
                    float size = Mathf.Max(0.15f, wide * 0.6f);
                    Spray(fringe, tip - along * size * 0.4f, Quaternion.LookRotation(up, along), new Vector3(size * 0.55f, size, size * 0.3f), (out_ * 0.9f + up * 0.45f).normalized, uv, 0.55f + 0.3f * height01 + 0.2f * TestGroundTrees.H(salt * 37 + s, k, 917), salt * 41 + k * 13 + s, 5);
                }
            int ring = near ? 2 : 1;
            for (int s = 0; s < sides; s++)
            {
                int a = i0 + 1 + s * ring, b = i0 + 1 + (s + 1) % sides * ring;
                into.tri.Add(i0); into.tri.Add(b); into.tri.Add(a);
                if (!near) continue;
                into.tri.Add(a); into.tri.Add(b); into.tri.Add(a + 1);
                into.tri.Add(a + 1); into.tri.Add(b); into.tri.Add(b + 1);
            }
        }
    }

    public static void Crowned(TestGroundShape bark, TestGroundShape leaves, Shape lump, TestTree t, Vector3 up, int salt, bool near, bool fringe, Vector2 barkUv, Vector2 leafUv)
    {
        bool pine = t.species == TestSpecies.Pine;
        float bottom = t.height * t.clear, tall = t.height - bottom;
        float half = pine ? tall * 0.35f : tall * 0.5f;
        var middle = t.foot + up * (bottom + tall * (pine ? 0.6f : 0.52f));
        int lumps = near ? 34 + (int)(TestGroundTrees.U(salt, 0, 831) * 12f) : 9;
        if (near && t.height > 6f)
            for (int k = 0; k < 3; k++)
            {
                float a = (k / 3f + 0.2f * TestGroundTrees.H(salt, k, 832)) * Mathf.PI * 2f + t.turn;
                var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var start = t.foot + up * (bottom + tall * 0.12f * k);
                var end = middle + out_ * t.crown * 0.55f + up * half * (0.1f + 0.25f * TestGroundTrees.U(salt, k, 833));
                TestGroundTrees.Cone(bark, start, end, t.girth * 0.42f, t.girth * 0.1f, 4, barkUv);
            }
        Cloud(leaves, lump, middle, t.crown * (near ? 0.74f : 1f), half * (near ? 0.74f : 1f), lumps, salt, leafUv, pine ? 0.1f : 0.25f, near ? 0.15f : 0f);
        if (near || fringe) Sprays(leaves, middle, Quaternion.identity, new Vector3(t.crown, half, t.crown), (int)((near ? 700f : 160f) * Mathf.Clamp(t.crown / 3f, 0.6f, 1.8f)), salt, leafUv, pine ? 0.1f : 0.25f, Mathf.Max(t.crown, half) * (pine ? 0.45f : 0.7f) * (near ? 1f : 1.8f));
    }

    public static void Sprays(TestGroundShape into, Vector3 middle, Quaternion frame, Vector3 reachOf, int count, int salt, Vector2 uv, float sag, float spread)
    {
        for (int k = 0; k < count; k++)
        {
            float a = TestGroundTrees.U(salt, k, 901) * Mathf.PI * 2f;
            float y = Mathf.Clamp(TestGroundTrees.H(salt, k, 902) * 1.05f + 0.12f, -0.8f, 0.98f);
            float flat = Mathf.Sqrt(1f - y * y);
            var dir = new Vector3(Mathf.Cos(a) * flat, y, Mathf.Sin(a) * flat);
            float reach = Mathf.Lerp(0.82f, 1.15f, TestGroundTrees.U(salt, k, 903));
            var off = Vector3.Scale(dir, reachOf) * reach;
            var at = middle + frame * off - Vector3.up * sag * reachOf.y * (Mathf.Abs(off.x) + Mathf.Abs(off.z)) / Mathf.Max(0.01f, reachOf.x);
            dir = frame * dir;
            var facing = (dir + new Vector3(TestGroundTrees.H(salt, k, 904), TestGroundTrees.H(salt, k, 905) + 0.3f, TestGroundTrees.H(salt, k, 906)) * 0.9f).normalized;
            var spin = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(0f, 0f, TestGroundTrees.U(salt, k, 907) * 360f);
            float size = spread * Mathf.Lerp(0.09f, 0.17f, TestGroundTrees.U(salt, k, 908));
            var normal = (dir * 1.0f + Vector3.up * 0.25f + facing * 0.2f).normalized;
            float shade = 0.5f + 0.32f * dir.y + 0.3f * (reach - 1f) + 0.2f * TestGroundTrees.H(salt, k, 909);
            Spray(into, at, spin, Vector3.one * size, normal, uv, shade, salt * 7 + k, 7);
        }
    }

    static void Spray(TestGroundShape into, Vector3 at, Quaternion spin, Vector3 size, Vector3 normal, Vector2 uv, float shade, int seed, int lobes)
    {
        int i0 = into.v.Count;
        into.v.Add(at);
        into.n.Add(normal);
        into.uv.Add(TestGroundTrees.Shaded(uv, shade - 0.12f));
        for (int q = 0; q < lobes * 2; q++)
        {
            float ang = (q + 0.3f * TestGroundTrees.H(seed, q, 910)) / (lobes * 2) * Mathf.PI * 2f;
            float r = q % 2 == 0 ? Mathf.Lerp(0.5f, 1.1f, TestGroundTrees.U(seed, q, 911)) : Mathf.Lerp(0.2f, 0.45f, TestGroundTrees.U(seed, q, 912));
            var local = Vector3.Scale(new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 0.25f * r * TestGroundTrees.H(seed, q, 913)), size);
            into.v.Add(at + spin * local);
            into.n.Add(normal);
            into.uv.Add(TestGroundTrees.Shaded(uv, shade + 0.12f * (q % 2 == 0 ? 1f : 0f)));
        }
        for (int q = 0; q < lobes * 2; q++)
        {
            into.tri.Add(i0);
            into.tri.Add(i0 + 1 + q);
            into.tri.Add(i0 + 1 + (q + 1) % (lobes * 2));
        }
    }

    public static void Cloud(TestGroundShape into, Shape lump, Vector3 middle, float wide, float half, int lumps, int salt, Vector2 uv, float sag, float dim = 0f)
    {
        var scale = new Vector3(wide, half, wide);
        for (int k = 0; k < lumps; k++)
        {
            float a = (k / (float)lumps + 0.25f * TestGroundTrees.H(salt, k, 841)) * Mathf.PI * 2f;
            float rise = TestGroundTrees.H(salt, k, 842) * 0.75f;
            float reach = 0.55f + 0.38f * TestGroundTrees.U(salt, k, 843);
            var off = Vector3.Scale(new Vector3(Mathf.Cos(a) * reach, rise, Mathf.Sin(a) * reach), scale);
            if (k == 0) off = Vector3.up * half * 0.15f;
            float size = (k == 0 ? 0.62f : Mathf.Lerp(0.21f, 0.33f, TestGroundTrees.U(salt, k, 844))) * Mathf.Max(wide, half);
            var at = middle + off - Vector3.up * sag * half * Mathf.Abs(off.x + off.z) / Mathf.Max(0.01f, wide);
            var spin = Quaternion.Euler(0f, TestGroundTrees.H(salt, k, 845) * 180f, 0f);
            var squash = new Vector3(1f, Mathf.Lerp(0.6f, 0.9f, TestGroundTrees.U(salt, k, 846)), 1f);
            int i0 = into.v.Count;
            for (int q = 0; q < lump.points.Length; q++)
            {
                var p = spin * Vector3.Scale(lump.points[q], squash) * size;
                var w = at + p;
                var fromMiddle = Vector3.Scale(w - middle, new Vector3(1f / wide, 1f / Mathf.Max(0.01f, half), 1f / wide));
                into.v.Add(w);
                into.n.Add((p.normalized * 0.45f + fromMiddle.normalized + Vector3.up * 0.25f).normalized);
                float outer = fromMiddle.magnitude;
                into.uv.Add(TestGroundTrees.Shaded(uv, 0.45f - dim + 0.3f * fromMiddle.normalized.y + 0.35f * (outer - 0.7f) + 0.22f * TestGroundTrees.H(salt * 13 + k, q, 847)));
            }
            foreach (int f in lump.faces) into.tri.Add(i0 + f);
        }
    }

    public static void Matted(TestGroundShape into, Shape lump, TestTree t, int lumps, int salt, Vector2 uv)
    {
        float turn = t.turn * Mathf.Deg2Rad;
        var lee = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
        var side = new Vector3(-lee.z, 0f, lee.x);
        float length = t.crown * 2f, width = t.crown * 1.1f;
        for (int k = 0; k < lumps; k++)
        {
            float along = (k + 0.5f) / lumps - 0.5f + 0.3f / lumps * TestGroundTrees.H(salt, k, 871);
            float across = 0.35f * TestGroundTrees.H(salt, k, 872) * (1f - Mathf.Abs(along));
            float rise = Mathf.Lerp(0.35f, 1f, along + 0.5f) * (0.8f + 0.2f * TestGroundTrees.U(salt, k, 873));
            float r = width * Mathf.Lerp(0.45f, 0.65f, TestGroundTrees.U(salt, k, 874));
            float top = t.height * rise;
            var at = t.foot + lee * along * length + side * across * width + Vector3.up * (top * 0.45f - 0.05f);
            var squash = new Vector3(1.25f, Mathf.Clamp(top * 0.6f / r, 0.22f, 0.7f), 0.9f);
            var spin = Quaternion.LookRotation(lee) * Quaternion.Euler(0f, 90f + 25f * TestGroundTrees.H(salt, k, 875), 0f);
            int i0 = into.v.Count;
            for (int q = 0; q < lump.points.Length; q++)
            {
                var p = spin * Vector3.Scale(lump.points[q], squash) * r;
                into.v.Add(at + p);
                into.n.Add((p.normalized * 0.35f + Vector3.up * 0.9f + lee * 0.15f).normalized);
                into.uv.Add(TestGroundTrees.Shaded(uv, 0.3f + 0.5f * Mathf.Clamp01(p.y / Mathf.Max(0.01f, top * 0.5f) + 0.5f) + 0.35f * TestGroundTrees.H(salt * 17 + k, q, 876)));
            }
            foreach (int f in lump.faces) into.tri.Add(i0 + f);
        }
    }

    public static void Hedged(TestGroundShape into, Shape lump, Shape small, TestTree t, int lumps, int salt, Vector2 uv)
    {
        float turn = t.turn * Mathf.Deg2Rad;
        var runs = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
        var spin = Quaternion.Euler(0f, -t.turn, 0f);
        var centre = t.foot + Vector3.up * t.height * 0.47f;
        var reach = new Vector3(Hedge * 1.3f + t.crown * 0.3f, t.height * 0.47f, t.crown * 0.4f);
        var body = new Body { centre = centre, spin = spin, reach = reach };
        Blob(into, lump, centre - Vector3.up * t.height * 0.04f, spin, Vector3.Scale(reach, new Vector3(0.84f, 0.8f, 0.78f)), uv, 0.3f, salt, 0, body);
        for (int k = 0; k < lumps; k++)
        {
            float a = TestGroundTrees.U(salt, k, 881) * Mathf.PI * 2f, y = Mathf.Clamp(TestGroundTrees.H(salt, k, 882) * 1.2f, -0.85f, 1f);
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
            var dir = new Vector3(Mathf.Cos(a) * flat, Mathf.Sqrt(Mathf.Abs(y)) * Mathf.Sign(y), Mathf.Sin(a) * flat);
            var at = centre + spin * Vector3.Scale(dir, reach) * Mathf.Lerp(0.8f, 0.98f, TestGroundTrees.U(salt, k, 883)) + runs * Hedge * 0.15f * TestGroundTrees.H(salt, k, 884);
            float r = t.crown * Mathf.Lerp(0.18f, 0.3f, TestGroundTrees.U(salt, k, 885)) * (lumps >= 12 ? 0.6f : 1f);
            var size = new Vector3(r * Mathf.Lerp(1.1f, 1.4f, TestGroundTrees.U(salt, k, 886)), r * Mathf.Lerp(0.75f, 0.95f, TestGroundTrees.U(salt, k, 887)), r);
            float shade = (lumps >= 12 ? 0.3f : 0.42f) + 0.28f * y + 0.2f * (at.y - t.foot.y) / Mathf.Max(0.01f, t.height);
            Blob(into, small, at, spin * Quaternion.Euler(0f, 40f * TestGroundTrees.H(salt, k, 888), 0f), size, uv, shade, salt * 19 + k, 0.3f, body);
        }
        if (lumps >= 12) Sprays(into, centre, spin, reach * 0.98f, (int)(reach.x * reach.y * 420f), salt, uv, 0f, t.crown * 0.85f);
    }

    struct Body
    {
        public Vector3 centre, reach;
        public Quaternion spin;

        public Vector3 Normal(Vector3 w)
        {
            var local = Quaternion.Inverse(spin) * (w - centre);
            return (spin * new Vector3(local.x / (reach.x * reach.x), local.y / (reach.y * reach.y), local.z / (reach.z * reach.z))).normalized;
        }
    }

    static void Blob(TestGroundShape into, Shape lump, Vector3 at, Quaternion spin, Vector3 size, Vector2 uv, float shade, int salt, float speckle, Body body)
    {
        int i0 = into.v.Count;
        for (int q = 0; q < lump.points.Length; q++)
        {
            var p = spin * Vector3.Scale(lump.points[q], size);
            var w = at + p;
            var own = (spin * Vector3.Scale(lump.points[q], new Vector3(1f / size.x, 1f / size.y, 1f / size.z))).normalized;
            into.v.Add(w);
            into.n.Add((body.Normal(w) + own * 0.35f + Vector3.up * 0.25f).normalized);
            float speck = TestGroundTrees.H(salt, q, 887);
            into.uv.Add(TestGroundTrees.Shaded(uv, shade + 0.15f * lump.points[q].y + (speck > 0.6f ? -speckle : speckle * 0.5f * speck)));
        }
        foreach (int f in lump.faces) into.tri.Add(i0 + f);
    }

    public sealed class Shape
    {
        public Vector3[] points;
        public int[] faces;
    }

    public static Shape Lump(bool rounder)
    {
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var p = new List<Vector3>
        {
            new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0),
            new(0, -1, t), new(0, 1, t), new(0, -1, -t), new(0, 1, -t),
            new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1),
        };
        var faces = new List<int>(Faces);
        if (rounder)
        {
            var middles = new Dictionary<long, int>();
            int Middle(int a, int b)
            {
                long key = a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a;
                if (middles.TryGetValue(key, out int m)) return m;
                p.Add((p[a].normalized + p[b].normalized) * 0.5f);
                middles[key] = p.Count - 1;
                return p.Count - 1;
            }
            var split = new List<int>();
            for (int f = 0; f < faces.Count; f += 3)
            {
                int a = faces[f], b = faces[f + 1], c = faces[f + 2];
                int ab = Middle(a, b), bc = Middle(b, c), ca = Middle(c, a);
                split.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            faces = split;
        }
        var points = new Vector3[p.Count];
        for (int i = 0; i < p.Count; i++) points[i] = p[i].normalized * (rounder ? 0.74f + 0.52f * TestGroundTrees.U(i, 7, 861) : 0.85f + 0.3f * TestGroundTrees.U(i, 7, 861));
        return new Shape { points = points, faces = faces.ToArray() };
    }
}
