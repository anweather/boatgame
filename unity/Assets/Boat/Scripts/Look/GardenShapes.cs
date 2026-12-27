using System.Collections.Generic;
using UnityEngine;

// The village gardens' plants as shapes (F60, docs/design/studies/island-flora/ B9 to B12): breadfruit (a tall dome of huge lobed leaves clustered at the twigs' ends on pale grey bark), ti (canes topped by tufts of long arching strap leaves, red or green with red tips), croton (a dense mound of mottled yellow, orange, red and maroon oval leaves), red hibiscus (a rounded shrub of dark leaves and big five-petalled flowers), frangipani (grey candelabra branches with leaf tufts and flowers at their tips, fallen flowers under it) and banana (a clump of false stems with long paddle leaves, some torn into strips, brown dead leaves hanging, a purple bud). Each a unit across and a unit high, in a whole level and a plain one under a fifth of its triangles; colours from FloraPalette in the vertices, a leaf's underside beside them, the wind's share in uv3.
public static class GardenShapes
{
    public static readonly FloraKind[] Kinds = { FloraKind.Breadfruit, FloraKind.Ti, FloraKind.Croton, FloraKind.RedHibiscus, FloraKind.Frangipani, FloraKind.Banana };

    static readonly Dictionary<long, float> wides = new();

    public static bool Grows(FloraKind k) => System.Array.IndexOf(Kinds, k) >= 0;

    public static int ShapesOf(FloraKind k) => k == FloraKind.Ti || k == FloraKind.Croton || k == FloraKind.RedHibiscus || k == FloraKind.Frangipani || k == FloraKind.Banana ? 2 : 1;

    public static bool IsTree(FloraKind k) => k == FloraKind.Breadfruit || k == FloraKind.Frangipani;

    public static float Wide(FloraKind k)
    {
        lock (wides)
        {
            if (wides.TryGetValue((long)k, out float w)) return w;
            var s = Build(k, 0, true);
            float r = 0f, top = 0f;
            foreach (var v in s.verts)
            {
                r = Mathf.Max(r, Mathf.Abs(v.x), Mathf.Abs(v.z));
                top = Mathf.Max(top, v.y);
            }
            return wides[(long)k] = top > 0f ? 2f * r / top : 1f;
        }
    }

    public static ForestShapes.Shape Make(FloraKind k, int shape, bool whole)
    {
        var s = Build(k, Mathf.Clamp(shape, 0, ShapesOf(k) - 1), whole);
        Unit(s);
        return s;
    }

    static ForestShapes.Shape Build(FloraKind k, int shape, bool whole) => k switch
    {
        FloraKind.Breadfruit => whole ? Breadfruit() : BreadfruitPlain(),
        FloraKind.Ti => whole ? Ti(shape) : TiPlain(shape),
        FloraKind.Croton => whole ? Croton(shape) : CrotonPlain(shape),
        FloraKind.RedHibiscus => whole ? Hibiscus(shape) : HibiscusPlain(shape),
        FloraKind.Frangipani => whole ? Frangipani(shape) : FrangipaniPlain(shape),
        FloraKind.Banana => whole ? Banana(shape) : BananaPlain(shape),
        _ => throw new System.ArgumentException(k + " is not a garden plant"),
    };

    static FloraColours P(FloraKind k) => FloraPalette.Of(k);

    static Color C(Color c) => new Color(c.r, c.g, c.b, 0f);

    static float S(int seed, int i) => Seeded.Short(seed, i);

    static Color LeafOf(FloraKind k, float light, float pick, bool outer)
    {
        var p = P(k);
        var r = PlantKit.Of(k);
        if (outer && pick < r.newShare) return C(p.newLeaf);
        if (!outer && pick > 1f - r.deadShare) return C(p.deadLeaf);
        return C(p.Leaf(Mathf.Clamp01(light)));
    }

    const float Top = 1f;

    static float Tall(ForestShapes.Shape s)
    {
        float top = 0f;
        foreach (var v in s.verts) top = Mathf.Max(top, v.y);
        return top;
    }

    static void Unit(ForestShapes.Shape s)
    {
        float r = 1e-4f, top = Mathf.Max(1e-4f, Tall(s));
        foreach (var v in s.verts) r = Mathf.Max(r, Mathf.Abs(v.x), Mathf.Abs(v.z));
        float across = 0.5f / r;
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            s.verts[i] = new Vector3(v.x * across, Mathf.Clamp(v.y / top, 0f, 1f), v.z * across);
        }
    }

    static void Sway(ForestShapes.Shape s, int leaves)
    {
        float top = Mathf.Max(1e-4f, Tall(s));
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++)
        {
            var p = s.verts[i] / top;
            s.sway.Add(i < leaves ? SwayPlan.Vertex(p.y, Top, 0f, 0f, 0f, SwayPlan.ForestStiff) : SwayPlan.Leaves(p.y, Top, p));
        }
    }

    static void Stick(ForestShapes.Shape s, Vector3 from, Vector3 to, float r0, float r1, Color col, int sides = 4)
    {
        var up = (to - from).normalized;
        var a = Vector3.Cross(up, Vector3.forward).sqrMagnitude > 1e-4f ? Vector3.Cross(up, Vector3.forward).normalized : Vector3.right;
        var b = Vector3.Cross(up, a);
        for (int i = 0; i < sides; i++)
        {
            float t0 = i * Mathf.PI * 2f / sides, t1 = (i + 1) * Mathf.PI * 2f / sides;
            var d0 = a * Mathf.Cos(t0) + b * Mathf.Sin(t0);
            var d1 = a * Mathf.Cos(t1) + b * Mathf.Sin(t1);
            s.Quad(from + d0 * r0, to + d0 * r1, to + d1 * r1, from + d1 * r0, (d0 + d1).normalized, i % 2 == 0 ? col : col * 0.9f);
        }
    }

    static void Fan(ForestShapes.Shape s, Vector3 centre, List<Vector3> ring, Vector3 n, Color col)
    {
        int k = s.verts.Count;
        s.verts.Add(centre);
        s.normals.Add(n);
        s.colors.Add(col);
        foreach (var r in ring)
        {
            s.verts.Add(r);
            s.normals.Add(n);
            s.colors.Add(col);
        }
        for (int i = 0; i < ring.Count - 1; i++)
        {
            s.tris.Add(k);
            s.tris.Add(k + 1 + i);
            s.tris.Add(k + 2 + i);
        }
    }

    internal static void Lump(ForestShapes.Shape s, Vector3 at, Vector3 r, Color top, Color low, int round = 10)
    {
        int k = s.verts.Count, seed = Mathf.RoundToInt((at.x + 3f * at.y + 7f * at.z) * 40f + r.x * 90f);
        void Put(Vector3 p, Color c)
        {
            s.verts.Add(at + Vector3.Scale(p, r));
            s.normals.Add((new Vector3(p.x / r.x, p.y / r.y, p.z / r.z).normalized + Vector3.up * 0.35f).normalized);
            s.colors.Add(c);
        }
        Put(new Vector3(0.1f, 0.96f, -0.08f), top);
        Put(new Vector3(0f, -0.75f, 0f), low);
        for (int i = 0; i < round; i++)
        {
            if (round < 8)
            {
                Put(new Vector3(Mathf.Cos(i * 2f * Mathf.PI / round), 0.1f, Mathf.Sin(i * 2f * Mathf.PI / round)), Color.Lerp(low, top, 0.5f));
                continue;
            }
            float a = i * 2f * Mathf.PI / round + 0.4f * (S(1461, seed + i) - 0.5f), out_ = i % 2 == 0 ? 1.06f + 0.16f * S(1462, seed + i) : 0.66f + 0.14f * S(1463, seed + i), up = i % 2 == 0 ? 0.62f * (S(1464, seed + i) - 0.45f) : 0.42f * S(1465, seed + i);
            Put(new Vector3(Mathf.Cos(a) * out_, up, Mathf.Sin(a) * out_), Color.Lerp(low, top, i % 2 == 0 ? 0.75f : 0.3f));
        }
        for (int i = 0; i < round; i++)
        {
            int p = k + 2 + i, q = k + 2 + (i + 1) % round;
            foreach (int v in new[] { k, q, p, k + 1, p, q }) s.tris.Add(v);
        }
    }

    static void Cards(ForestShapes.Shape s, Vector3 foot, float wide, float low, float high, int cards, Color top, Color bottom, float turn)
    {
        int leaves = cards * 2 - 1;
        for (int c = 0; c < leaves; c++)
        {
            float a = turn + c * 2f * Mathf.PI / leaves, rise = 0.72f + 0.4f * S(1466, c);
            Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new Vector3(-way.z, 0f, way.x) * (wide * 0.24f);
            Vector3 root = foot + Vector3.up * low, broad = foot + way * (wide * 0.5f) + Vector3.up * Mathf.Lerp(low, high, 0.8f * rise), tip = foot + way * (wide * 1.05f) + Vector3.up * Mathf.Lerp(low, high, 0.66f * rise);
            int k = s.verts.Count;
            foreach (var p in new[] { root, broad - side, tip, broad + side }) s.verts.Add(p);
            for (int i = 0; i < 4; i++) s.normals.Add((Vector3.up + way * 0.3f + side.normalized * (i == 1 ? -0.4f : i == 3 ? 0.4f : 0f)).normalized);
            s.colors.Add(bottom); s.colors.Add(top); s.colors.Add(top); s.colors.Add(Color.Lerp(top, bottom, 0.5f));
            foreach (int i in new[] { 0, 2, 1, 0, 3, 2 }) s.tris.Add(k + i);
        }
    }

    static void Oval(ForestShapes.Shape s, Vector3 at, Vector3 way, Vector3 n, float length, float wide, Color col, Color tip)
    {
        var side = Vector3.Cross(way, n);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
        var q1 = at + way * (length * 0.33f);
        var q2 = at + way * (length * 0.7f);
        var end = at + way * length;
        int k = s.verts.Count;
        s.verts.Add(at); s.verts.Add(q1 + side * wide); s.verts.Add(q2 + side * wide * 0.8f); s.verts.Add(end); s.verts.Add(q2 - side * wide * 0.8f); s.verts.Add(q1 - side * wide);
        for (int i = 0; i < 6; i++) s.normals.Add(n);
        s.colors.Add(col); s.colors.Add(col); s.colors.Add(tip); s.colors.Add(tip); s.colors.Add(tip); s.colors.Add(col);
        s.tris.Add(k); s.tris.Add(k + 1); s.tris.Add(k + 5);
        s.tris.Add(k + 1); s.tris.Add(k + 2); s.tris.Add(k + 5);
        s.tris.Add(k + 5); s.tris.Add(k + 2); s.tris.Add(k + 4);
        s.tris.Add(k + 2); s.tris.Add(k + 3); s.tris.Add(k + 4);
    }

    static void Flower(ForestShapes.Shape s, Vector3 at, Vector3 n, float r, Color petal, Color heart, int seed)
    {
        var a = Vector3.Cross(n, Vector3.forward).sqrMagnitude > 1e-4f ? Vector3.Cross(n, Vector3.forward).normalized : Vector3.right;
        var b = Vector3.Cross(n, a);
        float spin = S(seed, 0) * Mathf.PI * 2f;
        for (int p = 0; p < 5; p++)
        {
            float t = spin + p * Mathf.PI * 0.4f;
            var way = a * Mathf.Cos(t) + b * Mathf.Sin(t);
            var side = a * Mathf.Cos(t + Mathf.PI * 0.5f) + b * Mathf.Sin(t + Mathf.PI * 0.5f);
            var cup = n * (r * 0.25f);
            s.Quad(at, at + way * (r * 0.55f) + side * (r * 0.35f) + cup, at + way * r + cup * 1.6f, at + way * (r * 0.55f) - side * (r * 0.35f) + cup, n, petal);
        }
        var stamen = at + n * (r * 0.9f);
        s.Quad(at - a * (r * 0.06f), stamen - a * (r * 0.03f), stamen + a * (r * 0.03f), at + a * (r * 0.06f), b, heart);
    }

    static ForestShapes.Shape Breadfruit()
    {
        const float Crown = 5.5f, Mid = 9f;
        var k = FloraKind.Breadfruit;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        var crown = new Vector3(0f, Mid, 0f);
        float[] rings = { 0f, 0.5f, 2f, 4.5f, 6.5f };
        for (int i = 0; i + 1 < rings.Length; i++)
        {
            float r0 = 0.32f * (1f - rings[i] / 9f) + (i == 0 ? 0.1f : 0f), r1 = 0.32f * (1f - rings[i + 1] / 9f);
            Stick(s, new Vector3(0f, rings[i], 0f), new Vector3(0f, rings[i + 1], 0f), r0, r1, bark * (0.85f + 0.05f * i), 8);
        }
        const int Limbs = 6;
        var tips = new List<Vector3>();
        for (int b = 0; b < Limbs; b++)
        {
            float a = b * 2.39996f + 0.3f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var from = new Vector3(0f, Mathf.Lerp(5f, 6.5f, S(1101, b)), 0f);
            var to = from + way * Mathf.Lerp(2.6f, 3.6f, S(1102, b)) + Vector3.up * Mathf.Lerp(2.2f, 3.6f, S(1103, b));
            Stick(s, from, to, 0.16f, 0.08f, bark * 0.9f, 5);
            tips.Add(to);
        }
        int leaves = s.verts.Count;
        const int Clusters = 46, OnACluster = 5;
        for (int c = 0; c < Clusters; c++)
        {
            float a = c * 2.39996f, up = Mathf.Lerp(-0.35f, 0.95f, (c + 0.5f) / Clusters);
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
            var outward = new Vector3(Mathf.Cos(a) * flat, up * 0.75f, Mathf.Sin(a) * flat).normalized;
            var at = crown + new Vector3(outward.x * Crown, outward.y * 4.2f, outward.z * Crown) * Mathf.Lerp(0.8f, 1f, S(1104, c));
            for (int l = 0; l < OnACluster; l++)
            {
                int q = c * OnACluster + l;
                float spin = l * Mathf.PI * 2f / OnACluster + S(1105, q);
                var way = (outward * 0.6f + new Vector3(Mathf.Cos(spin), 0.25f, Mathf.Sin(spin))).normalized;
                var n = (outward + Vector3.up * 0.5f + way * -0.2f).normalized;
                var side = Vector3.Cross(way, n).normalized;
                float length = Mathf.Lerp(0.8f, 1.15f, S(1106, q)), wide = length * 0.42f;
                float light = 0.35f + 0.5f * (up * 0.5f + 0.5f) + 0.25f * (S(1107, q) - 0.5f);
                var col = LeafOf(k, light, S(1108, q), l < 2);
                var ring = new List<Vector3> { at };
                float[] lobe = { 0.15f, 0.32f, 0.48f, 0.66f, 0.84f };
                for (int e = 0; e < lobe.Length; e++) ring.Add(at + way * (length * lobe[e]) + side * (wide * (e % 2 == 0 ? 1f : 0.45f)));
                ring.Add(at + way * length);
                for (int e = lobe.Length - 1; e >= 0; e--) ring.Add(at + way * (length * lobe[e]) - side * (wide * (e % 2 == 0 ? 1f : 0.45f)));
                ring.Add(at);
                Fan(s, at + way * (length * 0.45f), ring, n, col);
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int f = 0; f < 10; f++)
        {
            var tip = tips[f % tips.Count] + new Vector3(S(1109, f) - 0.5f, -0.6f - S(1110, f) * 0.6f, S(1111, f) - 0.5f) * 1.2f;
            Lump(s, tip, new Vector3(0.18f, 0.2f, 0.18f), C(p.Fruit(0f)), C(p.Fruit(0f)) * 0.75f, 5);
        }
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape BreadfruitPlain()
    {
        var k = FloraKind.Breadfruit;
        var p = P(k);
        var s = new ForestShapes.Shape();
        Stick(s, Vector3.zero, new Vector3(0f, 7f, 0f), 0.36f, 0.22f, C(p.bark), 4);
        int leaves = s.verts.Count;
        Lump(s, new Vector3(0f, 10.5f, 0f), new Vector3(4.6f, 3.6f, 4.6f), C(p.sunlit), C(p.shade));
        for (int b = 0; b < 5; b++)
        {
            float a = b * 1.2566f;
            Lump(s, new Vector3(Mathf.Cos(a) * 3.4f, 9f, Mathf.Sin(a) * 3.4f), new Vector3(2.4f, 2.2f, 2.4f), C(p.mid), C(p.shade));
        }
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape Ti(int shape)
    {
        const float H = 3f;
        var k = FloraKind.Ti;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var cane = C(p.bark);
        const int Canes = 3, Straps = 15;
        var tops = new List<Vector3>();
        for (int c = 0; c < Canes; c++)
        {
            float a = c * 2.1f + 0.5f, tall = H * Mathf.Lerp(0.62f, 0.82f, S(1201, c + shape * 7));
            var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.06f;
            var bend = foot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f + Vector3.up * (tall * 0.5f);
            var top = bend + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.08f + Vector3.up * (tall * 0.5f);
            Stick(s, foot, bend, 0.03f, 0.025f, cane);
            Stick(s, bend, top, 0.025f, 0.02f, cane * 1.1f);
            tops.Add(top);
        }
        int leaves = s.verts.Count;
        for (int c = 0; c < Canes; c++)
            for (int l = 0; l < Straps; l++)
            {
                int q = (c * Straps + l) + shape * 101;
                float a = l * 2.39996f + c, rise = Mathf.Lerp(1.1f, -0.5f, (float)l / Straps) + 0.2f * (S(1202, q) - 0.5f);
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float length = Mathf.Lerp(0.5f, 0.75f, S(1203, q)), wide = 0.05f;
                Color baseCol, tipCol;
                if (shape == 0)
                {
                    baseCol = C(p.Form(S(1204, q) * 0.75f));
                    tipCol = baseCol * 1.1f;
                    if (S(1205, q) < 0.12f) baseCol = tipCol = C(p.mid);
                }
                else
                {
                    baseCol = C(p.Leaf(0.4f + 0.5f * S(1206, q)));
                    tipCol = C(p.Form(0f));
                }
                if (l > Straps - 3 && S(1207, q) < PlantKit.Of(k).deadShare * 3f) baseCol = tipCol = C(p.deadLeaf);
                var at = tops[c];
                var dir = (way + Vector3.up * rise).normalized;
                var side = Vector3.Cross(dir, Vector3.up).normalized * wide;
                var mid = at + dir * (length * 0.5f);
                var droop = (way * 0.9f + Vector3.up * (rise - 0.9f)).normalized;
                var end = mid + droop * (length * 0.5f);
                var n = Vector3.Cross(side, dir).normalized;
                if (n.y < 0f) n = -n;
                s.Quad(at - side * 0.6f, mid - side, mid + side, at + side * 0.6f, n, baseCol);
                s.Quad(mid - side, end, end, mid + side, n, tipCol);
            }
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape TiPlain(int shape)
    {
        var k = FloraKind.Ti;
        var p = P(k);
        var s = new ForestShapes.Shape();
        Stick(s, Vector3.zero, new Vector3(0f, 2.1f, 0f), 0.04f, 0.03f, C(p.bark));
        int leaves = s.verts.Count;
        var top = shape == 0 ? C(p.Form(0.2f)) : C(p.mid);
        var low = shape == 0 ? C(p.Form(0.4f)) : C(p.Form(0f));
        Cards(s, new Vector3(0f, 0f, 0f), 0.6f, 1.6f, 3f, 3, top, low, 0.3f);
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape Croton(int shape)
    {
        const float H = 1.5f, R = 0.75f;
        var k = FloraKind.Croton;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        var centre = new Vector3(0f, H * 0.55f, 0f);
        for (int e = 0; e < 4; e++)
        {
            float a = e * 1.5708f + 0.3f;
            Stick(s, Vector3.zero, new Vector3(Mathf.Cos(a) * 0.3f, H * 0.7f, Mathf.Sin(a) * 0.3f), 0.025f, 0.015f, bark);
        }
        int leaves = s.verts.Count;
        const int Leaves = 140;
        for (int l = 0; l < Leaves; l++)
        {
            int q = l + shape * 1000;
            float a = l * 2.39996f, up = Mathf.Lerp(-0.2f, 1f, Mathf.Sqrt((l + 0.5f) / Leaves));
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
            var outward = new Vector3(Mathf.Cos(a) * flat, up, Mathf.Sin(a) * flat).normalized;
            var at = centre + new Vector3(outward.x * R, outward.y * H * 0.45f, outward.z * R) * Mathf.Lerp(0.75f, 1f, S(1301, q));
            var way = (outward + Vector3.up * 0.3f + new Vector3(S(1302, q) - 0.5f, 0f, S(1303, q) - 0.5f)).normalized;
            var n = (outward + Vector3.up * 0.8f).normalized;
            float pick = S(1304, q);
            float u = shape == 0 ? pick * 0.6f : 0.4f + pick * 0.6f;
            var body = S(1305, q) < 0.3f ? C(p.Leaf(0.3f + 0.5f * pick)) : C(p.Form(u));
            var tip = C(p.Form(Mathf.Repeat(u + 0.35f, 1f)));
            if (S(1306, q) < 0.4f) tip = body;
            if (up < 0.1f && S(1307, q) < PlantKit.Of(k).deadShare * 2f) body = tip = C(p.deadLeaf);
            Oval(s, at, way, n, Mathf.Lerp(0.16f, 0.24f, S(1308, q)), 0.05f, body, tip);
        }
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape CrotonPlain(int shape)
    {
        var k = FloraKind.Croton;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int leaves = s.verts.Count;
        Lump(s, new Vector3(0f, 0.8f, 0f), new Vector3(0.75f, 0.7f, 0.75f), shape == 0 ? C(p.Form(0.1f)) : C(p.Form(0.6f)), shape == 0 ? C(p.Form(0.45f)) : C(p.Form(0.75f)));
        Lump(s, new Vector3(0.25f, 0.55f, 0.1f), new Vector3(0.5f, 0.5f, 0.5f), C(p.mid), C(p.shade));
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape Hibiscus(int shape)
    {
        const float H = 3f, R = 1.4f;
        var k = FloraKind.RedHibiscus;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        var centre = new Vector3(0f, H * 0.55f, 0f);
        for (int e = 0; e < 5; e++)
        {
            float a = e * 1.2566f + 0.2f;
            var mid = new Vector3(Mathf.Cos(a) * 0.35f, H * 0.4f, Mathf.Sin(a) * 0.35f);
            Stick(s, new Vector3(Mathf.Cos(a) * 0.05f, 0f, Mathf.Sin(a) * 0.05f), mid, 0.04f, 0.03f, bark);
            Stick(s, mid, mid + new Vector3(Mathf.Cos(a) * 0.4f, H * 0.35f, Mathf.Sin(a) * 0.4f), 0.03f, 0.015f, bark);
        }
        int leaves = s.verts.Count;
        const int Leaves = 120;
        for (int l = 0; l < Leaves; l++)
        {
            int q = l + shape * 1000;
            float a = l * 2.39996f, up = Mathf.Lerp(-0.4f, 1f, Mathf.Sqrt((l + 0.5f) / Leaves));
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
            var outward = new Vector3(Mathf.Cos(a) * flat, up, Mathf.Sin(a) * flat).normalized;
            var at = centre + new Vector3(outward.x * R, outward.y * H * 0.42f, outward.z * R) * Mathf.Lerp(0.72f, 1f, S(1401, q));
            var way = (outward + new Vector3(S(1402, q) - 0.5f, 0.2f, S(1403, q) - 0.5f)).normalized;
            var n = (outward + Vector3.up * 0.7f).normalized;
            float light = 0.25f + 0.55f * (up * 0.5f + 0.5f) + 0.3f * (S(1404, q) - 0.5f);
            var col = LeafOf(k, light, S(1405, q), up > 0.4f);
            Oval(s, at, way, n, Mathf.Lerp(0.2f, 0.28f, S(1406, q)), 0.08f, col, col);
        }
        s.UnderFrom(leaves, C(p.underside));
        const int Flowers = 12;
        for (int f = 0; f < Flowers; f++)
        {
            int q = f + shape * 100;
            float a = f * 2.39996f + 1f, up = Mathf.Lerp(-0.1f, 0.85f, S(1407, q));
            float flat = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
            var outward = new Vector3(Mathf.Cos(a) * flat, up, Mathf.Sin(a) * flat).normalized;
            var at = centre + new Vector3(outward.x * R * 1.02f, outward.y * H * 0.43f, outward.z * R * 1.02f);
            var petal = shape == 0 ? C(p.Flower(0f)) : C(p.Flower(S(1408, q) < 0.5f ? 0.3f : 0.55f));
            Flower(s, at, (outward + Vector3.up * 0.3f).normalized, 0.17f, petal, C(p.Flower(0.8f)), 1409 + q);
        }
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape HibiscusPlain(int shape)
    {
        var k = FloraKind.RedHibiscus;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int leaves = s.verts.Count;
        Lump(s, new Vector3(0f, 1.6f, 0f), new Vector3(1.4f, 1.3f, 1.4f), C(p.mid), C(p.shade));
        s.UnderFrom(leaves, C(p.underside));
        var petal = shape == 0 ? C(p.Flower(0f)) : C(p.Flower(0.3f));
        for (int f = 0; f < 6; f++)
        {
            float a = f * 1.0472f + 0.4f;
            var at = new Vector3(Mathf.Cos(a) * 1.05f, 1.6f + 0.6f * S(1410, f), Mathf.Sin(a) * 1.05f);
            var n = new Vector3(Mathf.Cos(a), 0.3f, Mathf.Sin(a)).normalized;
            var side = Vector3.Cross(n, Vector3.up).normalized * 0.16f;
            s.Quad(at - side, at + Vector3.up * 0.16f, at + side, at - Vector3.up * 0.16f, n, petal);
        }
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape Frangipani(int shape)
    {
        var k = FloraKind.Frangipani;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        var tips = new List<(Vector3 at, Vector3 way)>();
        var foot = Vector3.zero;
        var fork = new Vector3(0f, 1.6f, 0f);
        Stick(s, foot, fork, 0.17f, 0.14f, bark, 6);
        void Branch(Vector3 from, Vector3 way, float length, float r, int depth, int seed)
        {
            var to = from + way * length;
            Stick(s, from, to, r, r * 0.85f, bark * (0.95f + 0.05f * depth), 5);
            if (depth == 0)
            {
                tips.Add((to, way));
                return;
            }
            for (int c = 0; c < 2; c++)
            {
                float turn = (c == 0 ? -1f : 1f) * Mathf.Lerp(0.35f, 0.6f, S(1501, seed * 2 + c));
                var flat = new Vector3(way.x, 0f, way.z);
                flat = flat.sqrMagnitude > 1e-4f ? flat.normalized : new Vector3(Mathf.Cos(seed), 0f, Mathf.Sin(seed));
                var turned = new Vector3(flat.x * Mathf.Cos(turn) - flat.z * Mathf.Sin(turn), 0f, flat.x * Mathf.Sin(turn) + flat.z * Mathf.Cos(turn));
                var next = (turned * 0.55f + Vector3.up * 0.85f).normalized;
                Branch(to, next, length * 0.8f, r * 0.75f, depth - 1, seed * 2 + c + 1);
            }
        }
        for (int b = 0; b < 3; b++)
        {
            float a = b * 2.0944f + 0.4f + shape;
            var way = (new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.8f + Vector3.up * 0.6f).normalized;
            Branch(fork, way, 1.5f, 0.12f, 2, b + 1 + shape * 10);
        }
        int leaves = s.verts.Count;
        for (int t = 0; t < tips.Count; t++)
        {
            var (at, way) = tips[t];
            for (int l = 0; l < 9; l++)
            {
                int q = t * 9 + l + shape * 1000;
                float a = l * 0.698f + S(1502, q);
                var leafWay = (new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.8f + Vector3.up * 0.75f).normalized;
                var n = (new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * -0.3f + Vector3.up).normalized;
                n = Vector3.Cross(Vector3.Cross(leafWay, n), leafWay).normalized;
                if (n.y < 0f) n = -n;
                var col = LeafOf(k, 0.4f + 0.5f * S(1503, q), S(1504, q), l < 3);
                Oval(s, at, leafWay, n, Mathf.Lerp(0.38f, 0.5f, S(1505, q)), 0.08f, col, col);
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        var petal = shape == 0 ? C(p.Flower(0f)) : C(p.Flower(0.5f));
        var heart = shape == 0 ? C(p.Flower(0.3f)) : C(p.Flower(0.8f));
        for (int t = 0; t < tips.Count; t++)
        {
            var (at, _) = tips[t];
            for (int f = 0; f < 5; f++)
            {
                int q = t * 5 + f + shape * 100;
                float a = f * 1.2566f + S(1506, q);
                var o = at + new Vector3(Mathf.Cos(a) * 0.12f, 0.1f + 0.08f * S(1507, q), Mathf.Sin(a) * 0.12f);
                Flower(s, o, (new Vector3(Mathf.Cos(a), 1.5f, Mathf.Sin(a))).normalized, 0.07f, petal, heart, 1508 + q);
            }
        }
        for (int f = 0; f < 14; f++)
        {
            int q = f + shape * 100;
            float a = S(1509, q) * Mathf.PI * 2f, r = Mathf.Lerp(0.4f, 2.4f, S(1510, q));
            var at = new Vector3(Mathf.Cos(a) * r, 0.01f, Mathf.Sin(a) * r);
            float spin = S(1511, q) * Mathf.PI;
            var u = new Vector3(Mathf.Cos(spin), 0f, Mathf.Sin(spin)) * 0.06f;
            var v = new Vector3(-u.z, 0f, u.x);
            s.Quad(at - u, at + v, at + u, at - v, Vector3.up, petal * 0.9f);
        }
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape FrangipaniPlain(int shape)
    {
        var k = FloraKind.Frangipani;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        Stick(s, Vector3.zero, new Vector3(0f, 1.6f, 0f), 0.17f, 0.14f, bark);
        var tips = new List<Vector3>();
        for (int b = 0; b < 3; b++)
        {
            float a = b * 2.0944f + 0.4f + shape;
            var to = new Vector3(Mathf.Cos(a) * 1.9f, 4.1f, Mathf.Sin(a) * 1.9f);
            Stick(s, new Vector3(0f, 1.6f, 0f), to, 0.12f, 0.08f, bark);
            tips.Add(to);
        }
        int leaves = s.verts.Count;
        foreach (var t in tips) Lump(s, t + Vector3.up * 0.45f, new Vector3(0.75f, 0.55f, 0.75f), C(p.sunlit), C(p.mid));
        s.UnderFrom(leaves, C(p.underside));
        var petal = shape == 0 ? C(p.Flower(0f)) : C(p.Flower(0.5f));
        foreach (var t in tips)
        {
            var at = t + Vector3.up * 1.0f;
            s.Quad(at + new Vector3(-0.25f, 0f, 0f), at + new Vector3(0f, 0f, 0.25f), at + new Vector3(0.25f, 0f, 0f), at + new Vector3(0f, 0f, -0.25f), Vector3.up, petal);
        }
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape Banana(int shape)
    {
        const float H = 4f;
        var k = FloraKind.Banana;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int stems = shape == 0 ? 4 : 3;
        var stemCol = C(p.bark);
        var tops = new List<(Vector3 at, float tall)>();
        for (int c = 0; c < stems; c++)
        {
            float a = c * 2.39996f + shape, tall = H * Mathf.Lerp(0.5f, 0.72f, S(1601, c + shape * 10)) * (c == 0 ? 1.1f : 1f);
            var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (c == 0 ? 0f : 0.35f);
            var top = foot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f + Vector3.up * tall;
            Stick(s, foot, top, 0.11f, 0.08f, stemCol, 5);
            tops.Add((top, tall));
        }
        int leaves = s.verts.Count;
        for (int c = 0; c < stems; c++)
        {
            var (top, tall) = tops[c];
            for (int l = 0; l < 6; l++)
            {
                int q = c * 6 + l + shape * 100;
                float a = l * 2.39996f + c * 0.9f;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float length = Mathf.Lerp(1.5f, 2.1f, S(1602, q)), wide = 0.3f, rise = Mathf.Lerp(0.9f, 0.2f, l / 5f);
                bool torn = S(1603, q) < 0.45f;
                var col = LeafOf(k, 0.45f + 0.4f * S(1604, q), S(1605, q), l < 2);
                var side = Vector3.Cross(way, Vector3.up).normalized;
                const int Segments = 5;
                var prev = top;
                for (int g = 1; g <= Segments; g++)
                {
                    float t = (float)g / Segments;
                    var dir = (way + Vector3.up * (rise - 1.6f * t * t)).normalized;
                    var next = prev + dir * (length / Segments);
                    float w0 = wide * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.08f, 0.92f, (g - 1f) / Segments)), w1 = wide * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.08f, 0.92f, t));
                    float gap = torn && g % 2 == 0 ? 0.55f : 1f;
                    var n = Vector3.Cross(dir, side).normalized;
                    if (n.y < 0f) n = -n;
                    var droop = Vector3.down * (0.05f * g);
                    s.Quad(prev, prev + side * w0 * gap + droop, next + side * w1 * gap + droop, next, n, col);
                    s.Quad(next, next - side * w1 + droop, prev - side * w0 + droop, prev, n, col * 0.92f);
                    prev = next;
                }
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int c = 0; c < stems; c++)
        {
            var (top, tall) = tops[c];
            for (int d = 0; d < 2; d++)
            {
                int q = c * 2 + d + shape * 100;
                float a = S(1606, q) * Mathf.PI * 2f;
                var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var from = top - Vector3.up * 0.3f + out_ * 0.1f;
                var to = from + out_ * 0.25f - Vector3.up * Mathf.Lerp(1.2f, 1.8f, S(1607, q));
                var side = Vector3.Cross(out_, Vector3.up).normalized * 0.12f;
                s.Quad(from - side, to - side * 0.5f, to + side * 0.5f, from + side, out_, C(p.deadLeaf) * Mathf.Lerp(0.8f, 1f, S(1608, q)));
            }
        }
        var lead = tops[0].at;
        var hang = lead + new Vector3(0.45f, -0.4f, 0.1f);
        var bud = hang + new Vector3(0.2f, -0.9f, 0f);
        Stick(s, lead, hang, 0.03f, 0.03f, C(p.mid) * 0.8f);
        Stick(s, hang, bud, 0.03f, 0.025f, C(p.mid) * 0.8f);
        Lump(s, bud + Vector3.down * 0.15f, new Vector3(0.1f, 0.2f, 0.1f), C(p.Flower(0f)), C(p.Flower(0f)) * 0.7f, 5);
        for (int f = 0; f < 6; f++)
            Lump(s, Vector3.Lerp(hang, bud, (f + 0.5f) / 6f) + new Vector3(0.08f * Mathf.Cos(f * 2f), 0f, 0.08f * Mathf.Sin(f * 2f)), new Vector3(0.06f, 0.09f, 0.06f), C(p.Fruit(0f)), C(p.Fruit(0f)) * 0.8f, 5);
        Sway(s, leaves);
        return s;
    }

    static ForestShapes.Shape BananaPlain(int shape)
    {
        var k = FloraKind.Banana;
        var p = P(k);
        var s = new ForestShapes.Shape();
        Stick(s, Vector3.zero, new Vector3(0f, 2.6f, 0f), 0.14f, 0.1f, C(p.bark));
        int leaves = s.verts.Count;
        Cards(s, new Vector3(0f, 0f, 0f), 1.6f, 1.6f, 3.6f, 3, C(p.sunlit), C(p.mid), 0.2f + shape);
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves);
        return s;
    }
}
