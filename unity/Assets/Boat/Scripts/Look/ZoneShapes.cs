using System.Collections.Generic;
using UnityEngine;

// The island flora's lowland, stream-bank and hilltop kinds as shapes (F60, docs/design/studies/island-flora/ sections 4, 5 and 8, B13 to B19): the bird's-nest fern (a rosette of broad bright strap fronds; shape 1 a smaller, more upright one for a fork), ginger (a clump of leafy canes, red cones at some feet), heliconia (paddle leaves on stalks, scarlet and yellow bracts upright or hanging), the beach hibiscus or hau (a low sprawling tree of heart-shaped leaves, pale beneath, yellow flowers), the dwarf ohia (a wind-shorn shrub leaning one way with red pom-poms), the amau fern (stiff fronds, the new ones red) and lichen (flat grey-green and orange crusts). Each a unit across and a unit high, in a whole level and a plain one under a fifth of its triangles (ginger's and heliconia's a fan of pointed leaves, which no distance shows as a square); colours from FloraPalette in the vertices with no gloss, a leaf's underside beside them, the wind's share in uv3.
public static class ZoneShapes
{
    public static readonly FloraKind[] Kinds = { FloraKind.BirdsNestFern, FloraKind.Ginger, FloraKind.Heliconia, FloraKind.BeachHibiscus, FloraKind.DwarfOhia, FloraKind.Amau, FloraKind.Lichen };

    public const float OhiaLean = 0.35f;

    public static bool Covers(FloraKind k) => System.Array.IndexOf(Kinds, k) >= 0;

    public static int ShapesOf(FloraKind k) => k == FloraKind.BirdsNestFern || k == FloraKind.Heliconia || k == FloraKind.Lichen ? 2 : 1;

    public static bool IsTree(FloraKind k) => k == FloraKind.BeachHibiscus;

    public static bool Still(FloraKind k) => k == FloraKind.Lichen;

    public static ForestShapes.Shape Make(FloraKind k, int shape, bool whole)
    {
        shape = Mathf.Clamp(shape, 0, ShapesOf(k) - 1);
        var s = k switch
        {
            FloraKind.BirdsNestFern => NestFern(shape, whole),
            FloraKind.Ginger => whole ? Ginger() : Fan(k, 9),
            FloraKind.Heliconia => whole ? Heliconia(shape) : Fan(k, 9),
            FloraKind.BeachHibiscus => whole ? Hau() : HauPlain(),
            FloraKind.DwarfOhia => whole ? Ohia() : OhiaPlain(),
            FloraKind.Amau => Amau(whole),
            FloraKind.Lichen => Lichen(shape, whole),
            _ => throw new System.ArgumentException(k + " is not a zone plant"),
        };
        Unit(s);
        return s;
    }

    static FloraColours P(FloraKind k) => FloraPalette.Of(k);

    static Color C(Color c) => new Color(c.r, c.g, c.b, 0f);

    static float S(int seed, int i) => Seeded.Short(seed, i);

    static float Tall(ForestShapes.Shape s)
    {
        float top = 1e-4f;
        foreach (var v in s.verts) top = Mathf.Max(top, v.y);
        return top;
    }

    static void Unit(ForestShapes.Shape s)
    {
        float r = 1e-4f, top = Tall(s);
        foreach (var v in s.verts) r = Mathf.Max(r, Mathf.Abs(v.x), Mathf.Abs(v.z));
        float across = 0.5f / r;
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            s.verts[i] = new Vector3(v.x * across, Mathf.Clamp(v.y / top, 0f, 1f), v.z * across);
        }
    }

    static void Sway(ForestShapes.Shape s, int leaves, float stiff)
    {
        float top = Tall(s);
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++)
        {
            var p = s.verts[i] / top;
            s.sway.Add(i < leaves ? SwayPlan.Vertex(p.y, 1f, 0f, 0f, 0f, stiff) : SwayPlan.Leaves(p.y, 1f, p));
        }
    }

    static void NoSway(ForestShapes.Shape s)
    {
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(Vector4.zero);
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

    static void Fan(ForestShapes.Shape s, Vector3 centre, List<Vector3> ring, Vector3 n, Color mid, Color edge)
    {
        int k = s.verts.Count;
        s.verts.Add(centre);
        s.normals.Add(n);
        s.colors.Add(mid);
        foreach (var r in ring)
        {
            s.verts.Add(r);
            s.normals.Add(n);
            s.colors.Add(edge);
        }
        for (int i = 0; i < ring.Count - 1; i++)
        {
            s.tris.Add(k);
            s.tris.Add(k + 1 + i);
            s.tris.Add(k + 2 + i);
        }
    }

    static Vector3 Side(Vector3 way, Vector3 n)
    {
        var side = Vector3.Cross(way, n);
        return side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
    }

    static void Blade(ForestShapes.Shape s, Vector3 from, Vector3 way, Vector3 n, float length, float wide, Color col)
    {
        var side = Side(way, n);
        var mid = from + way * (length * 0.45f);
        s.Quad(from, mid + side * wide, from + way * length, mid - side * wide, n, col);
    }

    static void Heart(ForestShapes.Shape s, Vector3 at, Vector3 way, Vector3 n, float size, Color col)
    {
        var side = Side(way, n);
        var ring = new List<Vector3>
        {
            at + side * (size * 0.1f) + way * (size * 0.05f),
            at + side * (size * 0.5f) + way * (size * 0.3f),
            at + side * (size * 0.4f) + way * (size * 0.75f),
            at + way * size,
            at - side * (size * 0.4f) + way * (size * 0.75f),
            at - side * (size * 0.5f) + way * (size * 0.3f),
            at - side * (size * 0.1f) + way * (size * 0.05f),
        };
        Fan(s, at + way * (size * 0.4f), ring, n, col, col * 0.9f);
    }

    static void Puff(ForestShapes.Shape s, Vector3 at, float r, Color col)
    {
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.PI / 3f;
            var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
            s.Quad(at - d - Vector3.up * r, at - d + Vector3.up * r, at + d + Vector3.up * r, at + d - Vector3.up * r, new Vector3(-d.z, 0f, d.x).normalized, col);
        }
    }

    static void Strap(ForestShapes.Shape s, Vector3 foot, Vector3 way, float length, float wide, float rise, float droop, int segs, Color col, Color tip)
    {
        var flat = new Vector3(way.x, 0f, way.z).normalized;
        Vector3 At(float t) => foot + flat * (length * t) + Vector3.up * (length * (rise * t - droop * t * t));
        var side = Vector3.Cross(Vector3.up, flat).normalized;
        for (int k = 0; k < segs; k++)
        {
            float t0 = (float)k / segs, t1 = (k + 1f) / segs;
            float w0 = wide * Mathf.Sin(Mathf.Lerp(0.2f, 1f, t0) * Mathf.PI * 0.95f), w1 = wide * Mathf.Sin(Mathf.Lerp(0.2f, 1f, t1) * Mathf.PI * 0.95f);
            var n = Vector3.Cross(At(t1) - At(t0), side).normalized;
            if (n.y < 0f) n = -n;
            var c = Color.Lerp(col, tip, t1);
            s.Quad(At(t0) - side * w0, At(t0) + side * w0, At(t1) + side * w1, At(t1) - side * w1, n, c);
        }
    }

    static ForestShapes.Shape NestFern(int shape, bool whole)
    {
        var k = FloraKind.BirdsNestFern;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int fronds = whole ? (shape == 0 ? 14 : 10) : (shape == 0 ? 5 : 4);
        int segs = whole ? 4 : 1;
        float rise = shape == 0 ? 1.1f : 1.8f;
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            bool inner = f < fronds / 3, dead = whole && f == fronds - 1 && S(5101, shape) < 0.7f;
            float length = Mathf.Lerp(0.85f, 1.1f, S(5102, f + shape * 31)) * (inner ? 0.75f : 1f);
            var col = dead ? C(p.deadLeaf) : inner ? C(p.newLeaf) : C(p.Leaf(Mathf.Lerp(0.45f, 0.9f, S(5103, f))));
            var tip = dead ? C(p.deadLeaf * 0.8f) : C(p.Leaf(0.95f));
            Strap(s, Vector3.up * 0.05f, way, length, 0.13f, dead ? 0.2f : rise * (inner ? 1.3f : 1f), dead ? 0.6f : 0.75f, segs, col, tip);
        }
        s.UnderFrom(0, C(p.underside));
        Sway(s, 0, 0.3f);
        return s;
    }

    static void Diamond(ForestShapes.Shape s, Vector3 from, Vector3 way, Vector3 n, float length, float wide, Color col)
    {
        var side = Side(way, n);
        var mid = from + way * (length * 0.4f);
        s.Quad(from, mid + side * wide, from + way * length, mid - side * wide, n, col);
    }

    static ForestShapes.Shape Ginger()
    {
        var k = FloraKind.Ginger;
        var p = P(k);
        var s = new ForestShapes.Shape();
        const int Canes = 9, LeavesOnACane = 6;
        var stem = C(p.bark);
        var tops = new List<(Vector3 foot, Vector3 top)>();
        for (int c = 0; c < Canes; c++)
        {
            float a = c * 2.39996f, r = 0.12f * Mathf.Sqrt((c + 0.5f) / Canes);
            var foot = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            float high = Mathf.Lerp(1.6f, 2.6f, S(5201, c));
            var top = foot * 2.2f + Vector3.up * high;
            Stick(s, foot, top, 0.018f, 0.01f, stem, 3);
            tops.Add((foot, top));
        }
        int leaves = s.verts.Count;
        for (int c = 0; c < Canes; c++)
        {
            var (foot, top) = tops[c];
            for (int l = 0; l < LeavesOnACane; l++)
            {
                float t = Mathf.Lerp(0.35f, 0.95f, (l + 0.5f) / LeavesOnACane);
                var at = Vector3.Lerp(foot, top, t);
                float a = c * 1.7f + (l % 2 == 0 ? 0f : Mathf.PI);
                var way = new Vector3(Mathf.Cos(a), Mathf.Lerp(0.5f, 0.15f, t), Mathf.Sin(a)).normalized;
                var n = (Vector3.up - way * way.y).normalized;
                float pick = S(5202, c * 11 + l);
                var col = pick < 0.08f ? C(p.deadLeaf) : C(p.Leaf(Mathf.Lerp(0.35f, 0.95f, t) + 0.15f * (pick - 0.5f)));
                Diamond(s, at, way, n, Mathf.Lerp(0.45f, 0.6f, S(5203, c * 11 + l)), 0.07f, col);
            }
        }
        int flowersFrom = s.verts.Count;
        for (int c = 0; c < Canes; c += 3)
        {
            var at = tops[c].foot * 1.6f + new Vector3(0.08f, 0f, 0.05f);
            var red = C(p.Flower(0f));
            var tip = at + Vector3.up * 0.28f;
            for (int i = 0; i < 3; i++)
            {
                float a0 = i * 2.0944f, a1 = (i + 1) * 2.0944f;
                var d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * 0.06f;
                var d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * 0.06f;
                s.Quad(at + d0, tip, tip, at + d1, (d0 + d1).normalized, red);
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int i = flowersFrom; i < s.verts.Count; i++) s.unders[i] = s.colors[i];
        Sway(s, leaves, 0.6f);
        return s;
    }

    static ForestShapes.Shape Heliconia(int shape)
    {
        var k = FloraKind.Heliconia;
        var p = P(k);
        var s = new ForestShapes.Shape();
        const int Stalks = 8;
        var stem = C(p.bark);
        var tops = new List<Vector3>();
        for (int c = 0; c < Stalks; c++)
        {
            float a = c * 2.39996f, r = 0.15f * Mathf.Sqrt((c + 0.5f) / Stalks);
            var foot = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            var top = foot * 1.8f + Vector3.up * Mathf.Lerp(1.4f, 2.4f, S(5301, c));
            Stick(s, foot, top, 0.02f, 0.012f, stem, 3);
            tops.Add(top);
        }
        int leaves = s.verts.Count;
        for (int c = 0; c < Stalks; c++)
        {
            float a = c * 2.39996f + 0.6f;
            var way = new Vector3(Mathf.Cos(a), 1.1f, Mathf.Sin(a)).normalized;
            var n = (new Vector3(-way.x, 0.6f, -way.z)).normalized;
            float pick = S(5302, c);
            var col = pick < 0.12f ? C(p.deadLeaf) : C(p.Leaf(Mathf.Lerp(0.4f, 0.95f, S(5303, c))));
            var side = Side(way, n);
            float length = Mathf.Lerp(0.9f, 1.25f, S(5304, c)), wide = length * 0.2f;
            var ring = new List<Vector3>();
            for (int e = 0; e <= 6; e++)
            {
                float t = e / 6f;
                ring.Add(tops[c] + way * (length * t) + side * (wide * Mathf.Sin(t * Mathf.PI)));
            }
            for (int e = 5; e >= 1; e--)
            {
                float t = e / 6f;
                ring.Add(tops[c] + way * (length * t) - side * (wide * Mathf.Sin(t * Mathf.PI) * (pick > 0.7f ? 0.55f : 1f)));
            }
            ring.Add(tops[c]);
            Fan(s, tops[c] + way * (length * 0.5f), ring, n, col, col * 0.92f);
        }
        int bractsFrom = s.verts.Count;
        for (int c = 0; c < Stalks; c += 2)
        {
            var at = tops[c] + Vector3.down * 0.25f;
            var hang = shape == 1;
            var stalkWay = hang ? Vector3.down : Vector3.up;
            for (int b = 0; b < 5; b++)
            {
                var col = C(b % 2 == 0 ? p.Flower(0f) : p.Flower(b < 3 ? 0.5f : 1f));
                var on = at + stalkWay * (0.11f * b);
                float side = b % 2 == 0 ? 1f : -1f;
                var outWay = new Vector3(side * 0.16f, hang ? -0.02f : 0.06f, 0.02f);
                s.Quad(on, on + outWay + stalkWay * 0.04f, on + outWay * 0.6f + stalkWay * 0.09f, on + stalkWay * 0.08f, Vector3.forward, col);
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int i = bractsFrom; i < s.verts.Count; i++) s.unders[i] = s.colors[i];
        Sway(s, leaves, 0.6f);
        return s;
    }

    static ForestShapes.Shape Fan(FloraKind k, int leaves)
    {
        var p = P(k);
        var s = new ForestShapes.Shape();
        for (int c = 0; c < leaves; c++)
        {
            float a = c * 2.39996f, high = Mathf.Lerp(0.55f, 1f, S(5211, c)), out_ = Mathf.Lerp(0.18f, 0.5f, 1f - high * 0.6f);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-way.z, 0f, way.x) * 0.085f;
            Vector3 middle = way * (out_ * 0.45f) + Vector3.up * (high * 0.62f), tip = way * out_ + Vector3.up * high;
            s.Quad(way * 0.03f, middle - side, tip, middle + side, (Vector3.up - way * 0.4f).normalized, C(p.Leaf(Mathf.Lerp(0.35f, 0.75f, S(5212, c)))));
        }
        if (p.Flowers)
        {
            var at = new Vector3(0.1f, 0.25f, 0.05f);
            s.Quad(at, at + new Vector3(0.05f, 0.12f, 0f), at + new Vector3(0f, 0.24f, 0f), at + new Vector3(-0.05f, 0.12f, 0f), Vector3.forward, C(p.Flower(0f)));
        }
        s.UnderFrom(0, C(p.underside));
        Sway(s, 0, 0.5f);
        return s;
    }

    static ForestShapes.Shape Hau()
    {
        var k = FloraKind.BeachHibiscus;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        Stick(s, Vector3.zero, new Vector3(0.3f, 1.2f, 0.1f), 0.22f, 0.17f, bark, 6);
        const int Limbs = 6;
        var tips = new List<Vector3>();
        for (int b = 0; b < Limbs; b++)
        {
            float a = b * 2.39996f + 0.4f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var from = new Vector3(0.3f, 1.2f, 0.1f);
            var elbow = from + way * Mathf.Lerp(1.6f, 2.4f, S(5401, b)) + Vector3.up * Mathf.Lerp(0.2f, 0.9f, S(5402, b));
            var to = elbow + way * Mathf.Lerp(1.4f, 2.2f, S(5403, b)) + Vector3.up * Mathf.Lerp(0.6f, 1.6f, S(5404, b));
            Stick(s, from, elbow, 0.13f, 0.09f, bark * 0.95f, 4);
            Stick(s, elbow, to, 0.09f, 0.05f, bark * 0.9f, 4);
            tips.Add(elbow);
            tips.Add(to);
        }
        int leaves = s.verts.Count;
        const int Clusters = 64, OnACluster = 6;
        var hub = new Vector3(0.3f, 1.2f, 0.1f);
        for (int c = 0; c < Clusters; c++)
        {
            var tip = tips[c % tips.Count];
            var root = Vector3.Lerp(c % 2 == 0 ? hub : tips[(c % tips.Count) & ~1], tip, Mathf.Lerp(0.35f, 1f, S(5413, c)));
            float a = c * 2.39996f, up = Mathf.Lerp(-0.2f, 1f, S(5405, c));
            var outward = new Vector3(Mathf.Cos(a), up * 0.6f, Mathf.Sin(a)).normalized;
            var at = root + outward * Mathf.Lerp(0.15f, 0.6f, S(5406, c)) + Vector3.up * 0.25f;
            for (int l = 0; l < OnACluster; l++)
            {
                int q = c * OnACluster + l;
                float spin = l * Mathf.PI * 2f / OnACluster + S(5407, q);
                var way = (outward * 0.5f + new Vector3(Mathf.Cos(spin), -0.15f, Mathf.Sin(spin))).normalized;
                var n = (Vector3.up * 0.9f + outward * 0.4f).normalized;
                float light = 0.3f + 0.6f * Mathf.Clamp01(at.y / 5f) + 0.2f * (S(5408, q) - 0.5f);
                float pick = S(5409, q);
                var col = pick < PlantKit.Of(k).newShare * 0.6f ? C(p.newLeaf) : pick > 1f - PlantKit.Of(k).deadShare * 0.6f ? C(p.deadLeaf) : C(p.Leaf(light));
                Heart(s, at, way, n, Mathf.Lerp(0.6f, 0.85f, S(5410, q)), col);
            }
        }
        int flowersFrom = s.verts.Count;
        for (int c = 0; c < Clusters; c += 3)
        {
            var root = tips[c % tips.Count];
            float a = c * 2.39996f + 1f;
            var at = root + new Vector3(Mathf.Cos(a), 0.4f, Mathf.Sin(a)) * 0.9f + Vector3.up * 0.45f;
            var col = C(p.Flower(S(5411, c) < 0.8f ? 0f : 0.5f));
            Puff(s, at, 0.07f, col);
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int i = flowersFrom; i < s.verts.Count; i++) s.unders[i] = s.colors[i];
        Sway(s, leaves, SwayPlan.ForestStiff);
        return s;
    }

    static ForestShapes.Shape HauPlain()
    {
        var k = FloraKind.BeachHibiscus;
        var p = P(k);
        var s = new ForestShapes.Shape();
        Stick(s, Vector3.zero, new Vector3(0.3f, 1.4f, 0.1f), 0.22f, 0.15f, C(p.bark), 4);
        int leaves = s.verts.Count;
        for (int c = 0; c < 7; c++)
        {
            float a = c * 2.39996f, r = c == 0 ? 0f : 2.6f;
            var at = new Vector3(Mathf.Cos(a) * r, 2.6f + 0.6f * S(5412, c), Mathf.Sin(a) * r);
            for (int x = 0; x < 2; x++)
            {
                float b = a + x * Mathf.PI * 0.5f;
                var d = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 1.9f;
                s.Quad(at - d - Vector3.up * 1.3f, at - d + Vector3.up * 1.3f, at + d + Vector3.up * 1.3f, at + d - Vector3.up * 1.3f, new Vector3(-d.z, 0.4f, d.x).normalized, C(p.Leaf(0.35f + 0.1f * c)));
            }
        }
        s.UnderFrom(leaves, C(p.underside));
        Sway(s, leaves, SwayPlan.ForestStiff);
        return s;
    }

    static void Leaned(ForestShapes.Shape s, float lean)
    {
        float top = Tall(s);
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            s.verts[i] = v + Vector3.forward * (lean * v.y * v.y / top);
        }
    }

    static ForestShapes.Shape Ohia()
    {
        var k = FloraKind.DwarfOhia;
        var p = P(k);
        var s = new ForestShapes.Shape();
        var bark = C(p.bark);
        const int Stems = 4;
        var tips = new List<Vector3>();
        for (int e = 0; e < Stems; e++)
        {
            float a = e * 2.39996f + 0.2f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var knee = way * Mathf.Lerp(0.12f, 0.22f, S(5501, e)) + Vector3.up * Mathf.Lerp(0.35f, 0.5f, S(5502, e));
            var top = knee + way * Mathf.Lerp(0.15f, 0.3f, S(5503, e)) + Vector3.up * Mathf.Lerp(0.3f, 0.5f, S(5504, e));
            Stick(s, Vector3.zero, knee, 0.035f, 0.025f, bark, 3);
            Stick(s, knee, top, 0.025f, 0.012f, bark * 0.9f, 3);
            tips.Add(knee);
            tips.Add(top);
        }
        int leaves = s.verts.Count;
        const int Clusters = 30, OnACluster = 6;
        for (int c = 0; c < Clusters; c++)
        {
            var tip = tips[c % tips.Count];
            var root = Vector3.Lerp(tip * 0.5f, tip, Mathf.Lerp(0.2f, 1f, S(5507, c)));
            float a = c * 2.39996f;
            var outward = new Vector3(Mathf.Cos(a), 0.5f, Mathf.Sin(a)).normalized;
            var at = root + outward * Mathf.Lerp(0.08f, 0.2f, S(5508, c));
            for (int l = 0; l < OnACluster; l++)
            {
                int q = c * OnACluster + l;
                float spin = l * Mathf.PI * 2f / OnACluster + S(5505, q);
                var way = (outward * 0.4f + new Vector3(Mathf.Cos(spin), 0.3f, Mathf.Sin(spin))).normalized;
                var n = (Vector3.up + outward * 0.5f).normalized;
                float pick = S(5506, q);
                var col = pick < 0.15f ? C(p.newLeaf) : C(p.Leaf(0.3f + 0.6f * Mathf.Clamp01(at.y)));
                Diamond(s, at, way, n, 0.17f, 0.075f, col);
            }
        }
        int flowersFrom = s.verts.Count;
        for (int f = 0; f < 10; f++)
        {
            var at = tips[(f * 3 + 1) % tips.Count] + new Vector3(Mathf.Cos(f * 2.1f), 0.9f, Mathf.Sin(f * 2.1f)) * 0.12f;
            Puff(s, at, 0.08f, C(p.Flower(f % 4 == 3 ? 1f : 0f)));
        }
        s.UnderFrom(leaves, C(p.underside));
        for (int i = flowersFrom; i < s.verts.Count; i++) s.unders[i] = s.colors[i];
        Leaned(s, OhiaLean);
        Sway(s, leaves, 0.4f);
        return s;
    }

    static ForestShapes.Shape OhiaPlain()
    {
        var k = FloraKind.DwarfOhia;
        var p = P(k);
        var s = new ForestShapes.Shape();
        for (int c = 0; c < 2; c++)
        {
            float a = c * Mathf.PI * 0.5f;
            var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.45f;
            s.Quad(-d, -d * 0.8f + Vector3.up * 0.9f, d * 0.8f + Vector3.up * 0.9f, d, new Vector3(-d.z, 0f, d.x).normalized, C(p.Leaf(0.5f)));
        }
        var at = new Vector3(0f, 0.8f, 0.1f);
        s.Quad(at, at + new Vector3(0.08f, 0.08f, 0f), at + new Vector3(0f, 0.16f, 0f), at + new Vector3(-0.08f, 0.08f, 0f), Vector3.forward, C(p.Flower(0f)));
        s.UnderFrom(0, C(p.underside));
        Leaned(s, OhiaLean);
        Sway(s, 0, 0.4f);
        return s;
    }

    static ForestShapes.Shape Amau(bool whole)
    {
        var k = FloraKind.Amau;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int fronds = whole ? 11 : 4, segs = whole ? 5 : 1;
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            bool young = f < 3, dead = whole && f >= fronds - 2;
            var col = dead ? C(p.deadLeaf) : young ? C(p.newLeaf) : C(p.Leaf(Mathf.Lerp(0.35f, 0.85f, S(5601, f))));
            var tip = dead ? C(p.deadLeaf * 0.8f) : young ? C(p.newLeaf) : C(p.Leaf(0.9f));
            float length = Mathf.Lerp(0.85f, 1.1f, S(5602, f)) * (young ? 0.8f : 1f);
            Strap(s, Vector3.up * 0.04f, way, length, 0.1f, dead ? 0.4f : young ? 2.2f : 1.5f, dead ? 1.2f : young ? 0.5f : 0.8f, segs, col, tip);
        }
        s.UnderFrom(0, C(p.underside));
        Sway(s, 0, 0.4f);
        return s;
    }

    static ForestShapes.Shape Lichen(int shape, bool whole)
    {
        var k = FloraKind.Lichen;
        var p = P(k);
        var s = new ForestShapes.Shape();
        int blobs = whole ? 6 : 1, edges = whole ? 7 : 6;
        for (int b = 0; b < blobs; b++)
        {
            float a = b * 2.39996f + shape, r = b == 0 ? 0f : Mathf.Lerp(0.18f, 0.32f, S(5701, b + shape * 17));
            var at = new Vector3(Mathf.Cos(a) * r, 0.01f + 0.004f * b, Mathf.Sin(a) * r);
            float size = b == 0 ? 0.2f : Mathf.Lerp(0.08f, 0.16f, S(5702, b + shape * 17));
            bool orange = p.forms.Length > 0 && S(5703, b + shape * 17) < (shape == 1 ? 0.5f : 0.2f);
            var col = orange ? C(p.Form(0f)) : C(p.Leaf(Mathf.Lerp(0.3f, 0.9f, S(5704, b))));
            var ring = new List<Vector3>();
            for (int e = 0; e <= edges; e++)
            {
                float t = e * Mathf.PI * 2f / edges;
                float wobble = Mathf.Lerp(0.7f, 1.15f, S(5705, b * 13 + e % edges));
                ring.Add(at + new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t)) * (size * wobble));
            }
            Fan(s, at + Vector3.up * 0.008f, ring, Vector3.up, col, col * 0.85f);
        }
        s.UnderFrom(0, Color.clear);
        for (int i = 0; i < s.verts.Count; i++) s.unders[i] = s.colors[i];
        NoSway(s);
        return s;
    }
}
