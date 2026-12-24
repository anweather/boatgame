using UnityEngine;

// The beach and strand's new plants as shapes (F60, docs/design/studies/island-flora/ B5 to B8), a unit across and a unit high so a piece's size scales them, each with a whole level near (leaf rosettes, real branches) and a plain one far (a few lumps and the trunk, the same colours): the naupaka's mound of fleshy light leaves with white half-flowers, the morning glory's runner of two-lobed leaves and magenta trumpets (the beach vine's footprint), the tree heliotrope's gnarled limbs under silver rosettes, the tropical almond's tiers with red and orange turning leaves, and the beach mahogany's dark dome leaning out over the sand toward +z. Colours from FloraPalette, shares from PlantKit, every variation seeded; PlantStand draws them many at a time.
public static class ShoreShapes
{
    public const float MahoganyLean = 0.32f;

    public static bool Covers(FloraKind k) => k == FloraKind.Naupaka || k == FloraKind.MorningGlory || k == FloraKind.TreeHeliotrope || k == FloraKind.TropicalAlmond || k == FloraKind.BeachMahogany;

    public static int ShapesOf(FloraKind k) => k == FloraKind.MorningGlory ? 1 : 2;

    public static ForestShapes.Shape Make(FloraKind k, int shape, bool whole)
    {
        shape = Mathf.Clamp(shape, 0, ShapesOf(k) - 1);
        switch (k)
        {
            case FloraKind.Naupaka: return whole ? Naupaka(shape) : Mound(k, shape, shape == 1 ? 0.75f : 1f);
            case FloraKind.MorningGlory: return whole ? Glory() : GloryPlain();
            case FloraKind.TreeHeliotrope: return Heliotrope(shape, whole);
            case FloraKind.TropicalAlmond: return Almond(shape, whole);
            case FloraKind.BeachMahogany: return Mahogany(shape, whole);
            default: throw new System.ArgumentException("not a shore kind: " + k);
        }
    }

    sealed class Painter
    {
        readonly FloraColours c;
        readonly PlantRecipe r;
        readonly int salt;
        int n;

        public Painter(FloraKind k, int salt)
        {
            c = FloraPalette.Of(k);
            r = PlantKit.Of(k);
            this.salt = salt;
        }

        public FloraColours Colours => c;

        public float Next() => Seeded.Short(salt, n++);

        public Color Leaf(float light, float outer)
        {
            float u = Next();
            if (outer > 0.6f && u < r.newShare) return c.newLeaf;
            if (outer < 0.5f && u > 1f - r.deadShare * 1.5f) return c.deadLeaf;
            return c.Leaf(Mathf.Clamp01(light + (Next() - 0.5f) * 0.2f));
        }

        public bool Flowers(float outer) => c.Flowers && outer > 0.55f && Next() < r.flowerShare * 2.5f;

        public Color Flower() => c.Flower(Next());

        public Color Form(float share) => c.forms.Length > 0 && Next() < share ? c.Form(Next()) : Leaf(0.6f, 0.7f);
    }

    static void Leaf(ForestShapes.Shape s, Vector3 at, Vector3 way, Vector3 up, float longOf, float wide, Color col)
    {
        var side = Vector3.Cross(up, way).normalized * (wide * 0.5f);
        var normal = Vector3.Cross(way, side).normalized;
        if (normal.y < 0f) normal = -normal;
        var mid = at + way * (longOf * 0.45f);
        s.Quad(at, mid + side, at + way * longOf, mid - side, normal, col);
    }

    const float BarkFurrow = 0.55f, TwigShare = 0.42f, LeafFold = 0.55f, CrownRound = 0.65f, LeafFootDark = 0.62f, LeafTipLight = 1.12f;

    static void TwigLeaf(ForestShapes.Shape s, Vector3 at, Vector3 way, Vector3 up, Vector3 outward, float longOf, float wide, Color col)
    {
        int first = s.verts.Count;
        Leaf(s, at, way, up, longOf, wide, col);
        var tip = at + way * longOf;
        for (int k = first; k < s.verts.Count; k++)
        {
            float along = Mathf.Clamp01(Vector3.Dot(s.verts[k] - at, way) / Mathf.Max(longOf, 1e-5f));
            var across = k - first is 1 or 3 ? (s.verts[k] - at - way * Vector3.Dot(s.verts[k] - at, way)).normalized * LeafFold : Vector3.zero;
            s.normals[k] = (Vector3.Lerp(s.normals[k], outward, CrownRound).normalized + across).normalized;
            float light = Mathf.Lerp(LeafFootDark, LeafTipLight, along), a = s.colors[k].a;
            s.colors[k] = new Color(s.colors[k].r * light, s.colors[k].g * light, s.colors[k].b * light, a);
        }
        s.verts[first + 2] = tip - up * (longOf * 0.12f);
    }

    static void Rosette(ForestShapes.Shape s, Painter p, Vector3 at, Vector3 outward, int leaves, float longOf, float wide, float light, float outer, int seed)
    {
        var o = outward.sqrMagnitude > 1e-6f ? outward.normalized : Vector3.up;
        var a = Vector3.Cross(o, Mathf.Abs(o.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var b = Vector3.Cross(o, a);
        for (int i = 0; i < leaves; i++)
        {
            float t = i * 2.39996f + seed * 0.7f;
            var spoke = (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * 0.8f + o * (0.35f + 0.3f * Seeded.Short(seed, i));
            var on = at + (o * ((float)i / leaves - 0.5f) + a * (Seeded.Short(seed + 2, i) - 0.5f) + b * (Seeded.Short(seed + 3, i) - 0.5f)) * (longOf * 2f * TwigShare);
            TwigLeaf(s, on, spoke.normalized, o, o, longOf * (0.6f + 0.75f * Seeded.Short(seed + 1, i)), wide * (0.7f + 0.5f * Seeded.Short(seed + 4, i)), p.Leaf(light, outer));
        }
    }

    static void Limb(ForestShapes.Shape s, Vector3[] path, float[] round, int sides, Color bark, int salt)
    {
        var way = (path[1] - path[0]).normalized;
        var u = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var rings = new Vector3[path.Length, sides];
        for (int j = 0; j < path.Length; j++)
        {
            var here = ((j > 0 ? (path[j] - path[j - 1]).normalized : way) + (j + 1 < path.Length ? (path[j + 1] - path[j]).normalized : Vector3.zero)).normalized;
            u = (u - here * Vector3.Dot(u, here)).normalized;
            var v = Vector3.Cross(here, u);
            for (int i = 0; i < sides; i++)
            {
                float t = i * 2f * Mathf.PI / sides;
                rings[j, i] = u * Mathf.Cos(t) + v * Mathf.Sin(t);
            }
        }
        for (int j = 0; j + 1 < path.Length; j++)
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides, first = s.verts.Count;
                s.Quad(path[j] + rings[j, i] * round[j], path[j + 1] + rings[j + 1, i] * round[j + 1], path[j + 1] + rings[j + 1, n] * round[j + 1], path[j] + rings[j, n] * round[j], rings[j, i], bark);
                foreach (var (at, row, side) in new[] { (0, j, i), (1, j + 1, i), (2, j + 1, n), (3, j, n) })
                {
                    float furrow = BarkFurrow + (1f - BarkFurrow) * Seeded.Short(6051 + salt + side, row);
                    s.normals[first + at] = rings[row, side];
                    s.colors[first + at] = new Color(bark.r * furrow, bark.g * furrow, bark.b * furrow, bark.a);
                }
            }
    }

    static void Twig(ForestShapes.Shape s, Vector3 a, Vector3 b, float wide, Color bark)
    {
        var side = Vector3.Cross(b - a, Vector3.up).normalized * wide;
        var up = Vector3.Cross(side, b - a).normalized;
        s.Quad(a - side, b - side * 0.4f, b + side * 0.4f, a + side, up.y < 0f ? -up : up, bark * 0.7f);
    }

    static void Tube(ForestShapes.Shape s, Vector3 a, Vector3 b, float ra, float rb, int sides, Color bark)
    {
        var way = (b - a).normalized;
        var u = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var v = Vector3.Cross(way, u);
        for (int i = 0; i < sides; i++)
        {
            float t0 = i * 2f * Mathf.PI / sides, t1 = (i + 1) * 2f * Mathf.PI / sides;
            var d0 = u * Mathf.Cos(t0) + v * Mathf.Sin(t0);
            var d1 = u * Mathf.Cos(t1) + v * Mathf.Sin(t1);
            int first = s.verts.Count;
            s.Quad(a + d0 * ra, b + d0 * rb, b + d1 * rb, a + d1 * ra, (d0 + d1).normalized, bark * (0.85f + 0.15f * Mathf.Cos(t0)));
            s.normals[first] = s.normals[first + 1] = d0;
            s.normals[first + 2] = s.normals[first + 3] = d1;
            for (int k = first; k < first + 4; k++)
            {
                var c = s.colors[k];
                float furrow = BarkFurrow + (1f - BarkFurrow) * Seeded.Short(6051 + (k - first is 0 or 1 ? i : (i + 1) % sides), k - first is 0 or 3 ? 0 : 1);
                s.colors[k] = new Color(c.r * furrow, c.g * furrow, c.b * furrow, c.a);
            }
        }
    }

    static void Lump(ForestShapes.Shape s, Vector3 c, Vector3 r, Color top, Color under)
    {
        var x = new Vector3(r.x, 0f, 0f);
        var z = new Vector3(0f, 0f, r.z);
        var y = new Vector3(0f, r.y, 0f);
        Vector3[] ring = { c + x, c + z, c - x, c - z };
        for (int i = 0; i < 4; i++)
        {
            var p = ring[i];
            var q = ring[(i + 1) % 4];
            var side = ((p + q) * 0.5f - c).normalized;
            int first = s.verts.Count;
            s.Quad(p, c + y, q, (p + q) * 0.5f + y * 0.15f, (side + Vector3.up).normalized, top);
            s.Quad(q, c - y * 0.6f, p, (p + q) * 0.5f - y * 0.1f, (side - Vector3.up * 0.5f).normalized, under);
            for (int k = first; k < s.verts.Count; k++) s.normals[k] = Vector3.Scale(s.verts[k] - c, new Vector3(1f / r.x, 1f / r.y, 1f / r.z)).normalized;
        }
    }

    static void Sway(ForestShapes.Shape s, int leavesFrom, float trunkStiff)
    {
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            s.sway.Add(i < leavesFrom ? SwayPlan.Vertex(v.y, 1f, 0f, 0f, 0f, trunkStiff) : SwayPlan.Leaves(v.y, 1f, v));
        }
    }

    static Vector3 OnDome(int i, int count, float flat)
    {
        float t = (i + 0.5f) / count, up = 1f - t * 1.1f, around = i * 2.39996f;
        float r = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
        return new Vector3(Mathf.Cos(around) * r, Mathf.Max(up, -0.15f) * flat, Mathf.Sin(around) * r);
    }

    static ForestShapes.Shape Naupaka(int shape)
    {
        var s = new ForestShapes.Shape();
        var p = new Painter(FloraKind.Naupaka, 6100 + shape * 37);
        var bark = p.Colours.bark;
        float flat = shape == 1 ? 0.75f : 1f;
        for (int k = 0; k < 5; k++)
        {
            float a = k * 1.3f + shape;
            var foot = new Vector3(Mathf.Cos(a) * 0.12f, 0f, Mathf.Sin(a) * 0.12f);
            Tube(s, foot, foot * 2.5f + Vector3.up * 0.55f * flat, 0.025f, 0.012f, 3, bark);
        }
        int leaves = s.verts.Count;
        var c = p.Colours;
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.2566f + shape * 0.4f;
            var at = new Vector3(Mathf.Cos(a) * 0.22f, 0.3f * flat, Mathf.Sin(a) * 0.22f);
            Lump(s, at, new Vector3(0.16f, 0.1f * flat, 0.16f), c.Leaf(0f) * 0.8f, c.Leaf(0f) * 0.45f);
        }
        Lump(s, new Vector3(0f, 0.5f * flat, 0f), new Vector3(0.24f, 0.14f * flat, 0.24f), c.Leaf(0f) * 0.9f, c.Leaf(0f) * 0.45f);
        int rosettesFrom = s.verts.Count;
        const int Rosettes = 48;
        for (int i = 0; i < Rosettes; i++)
        {
            var d = OnDome(i, Rosettes, flat);
            float outer = i < Rosettes - 6 ? 0.9f : 0.3f;
            float reach = outer > 0.5f ? 0.46f : 0.24f;
            var at = new Vector3(d.x * reach, 0.42f * flat + d.y * 0.5f * flat, d.z * reach);
            at.y = Mathf.Clamp(at.y, 0.08f, 0.9f);
            float light = Mathf.Clamp01(0.35f + 0.45f * d.y + (outer - 0.5f) * 0.4f);
            Rosette(s, p, at, d + Vector3.up * 0.6f, 8, 0.12f, 0.058f, light, outer, 6200 + i + shape * 101);
            if (p.Flowers(outer))
            {
                var o = (d + Vector3.up).normalized;
                Leaf(s, at + o * 0.03f, (d + Vector3.up * 0.2f).normalized, o, 0.045f, 0.04f, p.Flower());
            }
        }
        Fit(s);
        s.UnderFrom(rosettesFrom, p.Colours.underside);
        Sway(s, leaves, 0.3f);
        return s;
    }

    static ForestShapes.Shape Mound(FloraKind k, int shape, float flat)
    {
        var s = new ForestShapes.Shape();
        var c = FloraPalette.Of(k);
        for (int i = 0; i < 4; i++)
        {
            float a = i * 1.5708f + shape * 0.4f;
            var at = new Vector3(Mathf.Cos(a) * 0.2f, 0.32f * flat, Mathf.Sin(a) * 0.2f);
            Lump(s, at, new Vector3(0.28f, 0.3f * flat, 0.28f), c.Leaf(0.7f), c.Leaf(0.2f));
        }
        Lump(s, new Vector3(0f, 0.55f * flat, 0f), new Vector3(0.3f, 0.4f * flat, 0.3f), c.Leaf(0.85f), c.Leaf(0.3f));
        Fit(s);
        s.UnderFrom(0, c.underside);
        Sway(s, 0, 0.3f);
        return s;
    }

    public const float GloryOpensAt = 5.5f, GloryClosesAt = 13f, ClosedFlare = 0.18f, ClosedFade = 0.45f;

    public static bool GloryOpen(float hour) => hour >= GloryOpensAt && hour < GloryClosesAt;

    public static ForestShapes.Shape GloryClosed() => Glory(false);

    static ForestShapes.Shape Glory(bool open = true)
    {
        var s = new ForestShapes.Shape();
        var p = new Painter(FloraKind.MorningGlory, 6300);
        var stem = p.Colours.bark;
        for (int k = 0; k < 8; k++)
        {
            float t0 = k / 8f, t1 = (k + 1) / 8f;
            var a = new Vector3(0.1f * Mathf.Sin(t0 * 9f), 0.12f, t0);
            var b = new Vector3(0.1f * Mathf.Sin(t1 * 9f), 0.12f, t1);
            s.Quad(a + Vector3.left * 0.02f, b + Vector3.left * 0.02f, b + Vector3.right * 0.02f, a + Vector3.right * 0.02f, Vector3.up, stem);
        }
        int leaves = s.verts.Count;
        int flowers = 0;
        for (int k = 0; k < 24; k++)
        {
            float t = (k + 0.5f) / 24f;
            var at = new Vector3(0.1f * Mathf.Sin(t * 9f), 0.12f, t);
            float side = k % 2 == 0 ? 1f : -1f, wide = Mathf.Lerp(0.42f, 0.2f, t) * (0.8f + 0.4f * Seeded.Short(6301, k));
            var way = new Vector3(side, 0.9f, 0.25f * (Seeded.Short(6302, k) - 0.5f)).normalized;
            var col = p.Leaf(0.45f + 0.4f * Seeded.Short(6303, k), t > 0.7f ? 0.8f : 0.6f);
            Leaf(s, at, (way + Vector3.forward * 0.35f).normalized, Vector3.up, wide, wide * 0.55f, col);
            Leaf(s, at, (way - Vector3.forward * 0.35f).normalized, Vector3.up, wide, wide * 0.55f, col * 0.92f);
            if (flowers < 10 && Seeded.Short(6304, k) < 0.45f)
            {
                flowers++;
                var f = at + new Vector3(-side * 0.12f, 0.15f, 0.04f);
                var pink = p.Flower();
                var o = Vector3.up;
                float flare = open ? 1f : ClosedFlare;
                var petalColour = open ? pink : Color.Lerp(pink, p.Colours.mid, ClosedFade);
                for (int petal = 0; petal < 3; petal++)
                {
                    float a = petal * 2.0944f;
                    var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    s.Quad(f, f + d * (0.06f * flare) + o * 0.1f, f + (d + new Vector3(Mathf.Cos(a + 2.0944f), 0f, Mathf.Sin(a + 2.0944f))) * (0.05f * flare) + o * 0.12f, f + o * 0.02f, (d + o).normalized, petalColour);
                }
            }
        }
        Fit(s, 0f, false);
        s.UnderFrom(leaves, p.Colours.underside);
        Sway(s, leaves, 0.2f);
        return s;
    }

    static ForestShapes.Shape GloryPlain()
    {
        var s = new ForestShapes.Shape();
        var c = FloraPalette.Of(FloraKind.MorningGlory);
        for (int k = 0; k < 3; k++)
        {
            float t0 = k / 3f, t1 = (k + 1) / 3f, w0 = Mathf.Lerp(0.4f, 0.2f, t0), w1 = Mathf.Lerp(0.4f, 0.2f, t1);
            s.Quad(new Vector3(-w0, 0.2f, t0), new Vector3(-w1, 0.2f, t1), new Vector3(w1, 0.25f, t1), new Vector3(w0, 0.25f, t0), Vector3.up, c.Leaf(0.5f + 0.15f * k));
        }
        var pink = c.Flower(0f);
        s.Quad(new Vector3(-0.08f, 0.3f, 0.3f), new Vector3(-0.08f, 0.3f, 0.4f), new Vector3(0.02f, 0.3f, 0.4f), new Vector3(0.02f, 0.3f, 0.3f), Vector3.up, pink);
        Fit(s, 0f, false);
        s.UnderFrom(0, c.underside);
        Sway(s, 0, 0.2f);
        return s;
    }

    static ForestShapes.Shape Heliotrope(int shape, bool whole)
    {
        var s = new ForestShapes.Shape();
        var p = new Painter(FloraKind.TreeHeliotrope, 6400 + shape * 41);
        var bark = p.Colours.bark;
        var fork = new Vector3(0.04f * (shape == 0 ? 1f : -1f), 0.3f, 0f);
        Limb(s, new[] { Vector3.zero, new Vector3(fork.x * 0.6f, 0.05f, 0f), fork, fork + Vector3.up * 0.03f }, new[] { 0.062f, 0.046f, 0.041f, 0.012f }, whole ? 6 : 4, bark, 0);
        int limbs = whole ? 4 : 2;
        Vector3[] ends = new Vector3[4], mids = new Vector3[4];
        for (int b = 0; b < 4; b++)
        {
            float a = b * 1.5708f + 0.5f + shape * 0.6f + (Seeded.Short(6401 + shape, b) - 0.5f) * 0.6f;
            var mid = fork + new Vector3(Mathf.Cos(a) * 0.15f, 0.15f, Mathf.Sin(a) * 0.15f);
            ends[b] = mid + new Vector3(Mathf.Cos(a + 0.3f) * 0.16f, 0.2f + 0.08f * Seeded.Short(6402, b), Mathf.Sin(a + 0.3f) * 0.16f);
            mids[b] = mid;
            if (b < limbs)
            {
                Limb(s, new[] { fork + Vector3.down * 0.035f, mid, ends[b] }, new[] { 0.034f, 0.023f, 0.006f }, whole ? 5 : 3, bark, 40 + b * 9);
            }
        }
        int leaves = s.verts.Count;
        if (whole)
        {
            for (int b = 0; b < 4; b++)
                for (int i = 0; i < 16; i++)
                {
                    var d = OnDome(i, 16, 0.6f);
                    var at = ends[b] + new Vector3(d.x * 0.17f, d.y * 0.12f + 0.04f, d.z * 0.17f);
                    float outer = i < 12 ? 0.85f : 0.35f;
                    Twig(s, Vector3.Lerp(ends[b], mids[b], 0.35f * Seeded.Short(6403, b * 16 + i)), at, 0.0035f, bark);
                    Rosette(s, p, at, d + Vector3.up, 9, 0.078f, 0.026f, Mathf.Clamp01(0.1f + 0.9f * d.y), outer, 6500 + b * 31 + i + shape * 977);
                    if (p.Flowers(outer)) Leaf(s, at + Vector3.up * 0.03f, Vector3.up, Vector3.forward, 0.04f, 0.04f, p.Flower());
                }
        }
        else
            for (int b = 0; b < 4; b++) Lump(s, ends[b] + Vector3.up * 0.03f, new Vector3(0.2f, 0.12f, 0.2f), p.Colours.Leaf(0.75f), p.Colours.Leaf(0.25f));
        Fit(s);
        s.UnderFrom(leaves, p.Colours.underside);
        Sway(s, leaves, SwayPlan.ForestStiff);
        return s;
    }

    static ForestShapes.Shape Almond(int shape, bool whole)
    {
        var s = new ForestShapes.Shape();
        var p = new Painter(FloraKind.TropicalAlmond, 6600 + shape * 43);
        var bark = p.Colours.bark;
        float turning = shape == 1 ? 0.3f : 0.08f;
        Tube(s, Vector3.zero, new Vector3(0f, 0.92f, 0f), 0.035f, 0.012f, whole ? 7 : 4, bark);
        int leaves = 0;
        var tips = new System.Collections.Generic.List<Vector3>();
        float[] tiers = { 0.38f, 0.55f, 0.7f, 0.84f };
        for (int t = 0; t < tiers.Length; t++)
        {
            float reach = Mathf.Lerp(0.48f, 0.22f, t / 3f);
            for (int b = 0; b < 5; b++)
            {
                float a = b * 1.2566f + t * 0.63f + shape * 0.3f;
                var from = new Vector3(0f, tiers[t], 0f);
                var to = from + new Vector3(Mathf.Cos(a) * reach, 0.03f, Mathf.Sin(a) * reach);
                if (whole || b % 2 == 0) Tube(s, from, to, 0.012f, 0.005f, whole ? 4 : 3, bark);
                tips.Add(to);
            }
        }
        leaves = s.verts.Count;
        if (whole)
        {
            for (int i = 0; i < tips.Count; i++)
            {
                var tip = tips[i];
                var outward = new Vector3(tip.x, 0f, tip.z);
                float reach = outward.magnitude;
                var flat = outward / Mathf.Max(reach, 1e-4f);
                for (int r = 0; r < 4; r++)
                {
                    var at = Vector3.Lerp(new Vector3(0f, tip.y, 0f), tip, 0.4f + 0.2f * r) + Vector3.up * 0.015f;
                    float outer = r >= 2 ? 0.85f : 0.4f;
                    int seed = 6700 + i * 7 + r + shape * 991;
                    var side = Vector3.Cross(Vector3.up, flat);
                    for (int l = 0; l < 10; l++)
                    {
                        float ang = l * 2.39996f;
                        var way = (flat * Mathf.Cos(ang) + side * Mathf.Sin(ang) + Vector3.up * 0.25f).normalized;
                        var col = p.Next() < turning ? p.Form(1f) : p.Leaf(Mathf.Clamp01(0.45f + 0.35f * (at.y - 0.4f) / 0.45f + (outer - 0.5f) * 0.3f), outer);
                        Leaf(s, at, way, Vector3.up, 0.09f * (0.8f + 0.4f * Seeded.Short(seed, l)), 0.05f, col);
                    }
                }
            }
        }
        else
            for (int t = 0; t < tiers.Length; t++)
            {
                float reach = Mathf.Lerp(0.48f, 0.22f, t / 3f);
                Lump(s, new Vector3(0f, tiers[t] + 0.04f, 0f), new Vector3(reach, 0.05f, reach), p.Colours.Leaf(0.7f), p.Colours.Leaf(0.25f));
            }
        Fit(s);
        s.UnderFrom(leaves, p.Colours.underside);
        Sway(s, leaves, SwayPlan.ForestStiff);
        return s;
    }

    static ForestShapes.Shape Mahogany(int shape, bool whole)
    {
        var s = new ForestShapes.Shape();
        var p = new Painter(FloraKind.BeachMahogany, 6800 + shape * 47);
        var bark = p.Colours.bark;
        var crown = new Vector3(0f, 0.62f, MahoganyLean * (shape == 1 ? 1.15f : 1f));
        var bend = new Vector3(0.03f * (shape == 0 ? 1f : -1f), 0.3f, crown.z * 0.35f);
        Tube(s, Vector3.zero, bend, 0.05f, 0.04f, whole ? 7 : 4, bark);
        Tube(s, bend, crown, 0.04f, 0.022f, whole ? 6 : 4, bark);
        var lobes = new Vector3[5];
        for (int b = 0; b < 5; b++)
        {
            float a = b * 1.2566f + shape * 0.5f;
            lobes[b] = crown + new Vector3(Mathf.Cos(a) * 0.26f, 0.08f + 0.06f * Seeded.Short(6801, b), Mathf.Sin(a) * 0.26f);
            if (whole || b < 2) Tube(s, crown, lobes[b], 0.02f, 0.008f, whole ? 4 : 3, bark);
        }
        int leaves = s.verts.Count;
        if (whole)
        {
            const int Rosettes = 96;
            for (int i = 0; i < Rosettes; i++)
            {
                var d = OnDome(i, Rosettes, 0.6f);
                var at = crown + new Vector3(d.x * 0.45f, 0.1f + d.y * 0.3f, d.z * 0.45f);
                float outer = i < Rosettes - 16 ? 0.85f : 0.3f;
                if (outer < 0.5f) at = crown + (at - crown) * 0.55f;
                Rosette(s, p, at, d + Vector3.up * 0.5f, 8, 0.08f, 0.04f, Mathf.Clamp01(0.3f + 0.5f * d.y + (outer - 0.5f) * 0.3f), outer, 6900 + i + shape * 983);
                if (p.Flowers(outer)) Leaf(s, at + d * 0.03f, (d + Vector3.up).normalized, Vector3.up, 0.04f, 0.035f, p.Flower());
            }
        }
        else
        {
            Lump(s, crown + Vector3.up * 0.12f, new Vector3(0.42f, 0.26f, 0.42f), p.Colours.Leaf(0.65f), p.Colours.Leaf(0.15f));
            for (int b = 0; b < 3; b++) Lump(s, Vector3.Lerp(crown, lobes[b], 0.8f) + Vector3.up * 0.05f, new Vector3(0.2f, 0.15f, 0.2f), p.Colours.Leaf(0.6f), p.Colours.Leaf(0.2f));
        }
        Fit(s, crown.z);
        s.UnderFrom(leaves, p.Colours.underside);
        Sway(s, leaves, SwayPlan.ForestStiff);
        return s;
    }

    static void Fit(ForestShapes.Shape s, float zFrom = 0f, bool across = true)
    {
        float top = 1e-4f, wide = 1e-4f;
        foreach (var v in s.verts)
        {
            top = Mathf.Max(top, v.y);
            wide = Mathf.Max(wide, Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z - zFrom)));
        }
        float sideways = across ? 0.5f / wide : 1f, up = 1f / top;
        for (int i = 0; i < s.verts.Count; i++)
        {
            var v = s.verts[i];
            s.verts[i] = new Vector3(v.x * sideways, Mathf.Max(0f, v.y * up), v.z * sideways);
        }
    }
}
