using System;
using System.Collections.Generic;
using UnityEngine;

// The high forest island's trees near the eye with a drawn edge (-cut-leaves), each for the ForestShapes tree it stands for, as tall, as wide and with its trunk in the same place, out of the island's own leaf sheet (LeafSheet.Forest): the spruce's boughs in drooping tiers round a trunk one sees between them, the timber and resin trees' and the aspen's sprays where their clumps were, the pine's flat crown, every trunk in bark with moss at its foot, the bush, the fern, the young spruce and the windfall. Only the near level: the far shapes, and every rule, stay ForestShapes'.
public static class ForestLeafed
{
    const LeafSheet Sheet = LeafSheet.Forest;
    static readonly (float from, float to) Tall = (0f, 0.49f), Fir = (0.51f, 0.74f), Pale = (0.76f, 1f);
    static readonly Color Mossy = new(0.58f, 0.95f, 0.36f, 1f), Brown = new(1f, 0.74f, 0.55f, 1f);

    public static ForestShapes.Shape Of(ForestTrees.Kind kind) => PlantBrush.Drawn(false, () => kind switch
    {
        ForestTrees.Kind.Spruce => Spruce(),
        ForestTrees.Kind.Sapling => Sapling(),
        ForestTrees.Kind.Pine => Pine(),
        ForestTrees.Kind.Resin => Resin(),
        ForestTrees.Kind.Aspen => Aspen(),
        ForestTrees.Kind.Bush => Bush(),
        ForestTrees.Kind.Fern => Fern(),
        ForestTrees.Kind.Windfall => Log(),
        _ => Timber(),
    });

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static Vector3 Round(float a) => new(Mathf.Sin(a), 0f, Mathf.Cos(a));

    static ForestShapes.Shape Done(LeafBrush l, float height, bool fitted)
    {
        var s = l.b.shape;
        if (fitted) ForestShapes.Fit(s, height);
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++)
            s.sway.Add(Mathf.Floor(s.cut[i].y) <= 0f ? SwayPlan.Vertex(s.verts[i].y, height, 0f, 0f, 0f, SwayPlan.ForestStiff) : SwayPlan.Leaves(s.verts[i].y, height, s.verts[i]));
        return s;
    }

    static void Trunk(LeafBrush l, (float from, float to) bark, float[] tiles, float[] between, int sides, int times, Func<float, float, float> radius, Func<float, Vector2> bend, Func<float, float, Color> tint, Func<float, float> open)
    {
        var rings = new List<(float y, float v)>();
        for (int k = 0; k < tiles.Length; k++)
        {
            rings.Add((tiles[k], k % 2));
            foreach (float y in between)
                if (k + 1 < tiles.Length && y > tiles[k] && y < tiles[k + 1])
                {
                    float t = (y - tiles[k]) / (tiles[k + 1] - tiles[k]);
                    rings.Add((y, k % 2 == 0 ? t : 1f - t));
                }
        }
        int each = sides / times, first = l.b.shape.verts.Count, wide = (each + 1) * times;
        foreach (var (y, v) in rings)
        {
            var o = bend(y);
            for (int m = 0; m < times; m++)
                for (int i = 0; i <= each; i++)
                {
                    float a = 2f * Mathf.PI * ((m * each + i) % sides) / sides, step = 0.12f, r = radius(y, a);
                    var n = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    float turn = (radius(y, a + step) - radius(y, a - step)) / (2f * step * r), rise = (radius(y + 0.12f, a) - radius(y - 0.12f, a)) / 0.24f;
                    l.tint = tint(y, a);
                    l.Corner(LeafPicture.ForestBark, V(o.x, y, o.y) + n * r, Mathf.Lerp(bark.from + 0.006f, bark.to - 0.006f, i / (float)each), v, 0f, 0f, (n - V(-n.z, 0f, n.x) * turn - Vector3.up * rise).normalized, open(y));
                }
        }
        for (int k = 0; k + 1 < rings.Count; k++)
            for (int m = 0; m < times; m++)
                for (int i = 0; i < each; i++)
                {
                    int p = first + k * wide + m * (each + 1) + i;
                    l.b.Tri(p, p + wide, p + 1);
                    l.b.Tri(p + 1, p + wide, p + wide + 1);
                }
        l.tint = Color.white;
    }

    static Color Moss(Color bark, float y, float a, float high, int seed)
    {
        float up = high * (0.45f + 0.75f * Mathf.Max(0f, Mathf.Cos(a - 1.9f)) + 0.5f * Seeded.Short(seed, Mathf.RoundToInt(a * 4f)));
        return Color.Lerp(bark, Mossy, 0.88f * Mathf.Clamp01(1.1f * (1f - y / up)));
    }

    static float Knees(float y, float a, float high, float most, int seed)
    {
        float t = Mathf.Clamp01(1f - y / high);
        return t * t * most * (0.45f + 0.55f * Mathf.Max(0f, Mathf.Cos(a * 4f + 1.3f * Mathf.Sin(a + seed))));
    }

    static LeafBrush.Lit Conical(float height, float reach, float least) => p =>
    {
        float t = Mathf.Clamp01(p.y / height), here = Mathf.Max(0.2f, reach * (1.05f - t)), out_ = Mathf.Clamp01(new Vector2(p.x, p.z).magnitude / here);
        return (V(p.x / here, 0.75f, p.z / here).normalized, Mathf.Lerp(least, 1f, out_ * out_) * Mathf.Lerp(0.72f, 1f, t));
    };

    static void Tiers(LeafBrush l, float height, float reach, float from, int whorls, int most, int fewest, int bentTo, float wide, LeafBrush.Lit lit)
    {
        var b = l.b;
        float turn = 0f;
        for (int k = 0; k < whorls; k++)
        {
            float t = k / (whorls - 1f), y = Mathf.Lerp(from, height * 0.945f, Mathf.Pow(t, 0.93f));
            int boughs = Mathf.RoundToInt(Mathf.Lerp(most, fewest, t));
            turn += 1.1f;
            for (int i = 0; i < boughs; i++)
            {
                float a = turn + (i + b.U(-0.24f, 0.24f)) * 2f * Mathf.PI / boughs, length = reach * Mathf.Lerp(1f, 0.24f, Mathf.Pow(t, 1.35f)) * b.U(0.76f, 1.1f), droop = Mathf.Lerp(0.42f, -0.35f, t) + b.U(-0.09f, 0.09f), root = y + b.U(-0.022f, 0.022f) * height;
                var w = Round(a);
                Vector3 On(float s) => w * (length * s * (1f - 0.06f * s)) + V(0f, root + length * (0.1f * s - droop * s * s), 0f);
                float tone = b.U(0.8f, 1.16f);
                l.tint = new Color(tone * b.U(0.92f, 1.1f), tone, tone * b.U(0.88f, 1.08f), 1f);
                l.Ridged(LeafPicture.SpruceBough, k < bentTo ? new[] { On(0.03f), On(0.52f), On(1f) } : new[] { On(0.03f), On(1f) }, length * wide * Mathf.Lerp(1f, 1.35f, t) * b.U(0.9f, 1.12f), Mathf.Lerp(0.62f, 0.4f, t), lit, 0.35f);
            }
        }
        l.tint = Color.white;
        for (int k = 0; k < 2; k++) l.Card(LeafPicture.SpruceBough, V(0f, height * 0.88f, 0f), Vector3.up, Round(k * 1.57f), height * 0.12f, reach * 0.36f, lit, 0f, 0.3f, false);
    }

    static ForestShapes.Shape Spruce()
    {
        var l = new LeafBrush(61001, Sheet);
        float r = ForestShapes.SpruceGirth / (2f * Mathf.PI), high = ForestShapes.SpruceHeight;
        Trunk(l, Fir, new[] { -0.8f, 0.8f, 2.4f, 4f, 5.6f, 8f, 11f, 15f, high * 0.97f }, new[] { 0f, 0.35f }, 8, 2, (y, a) => r * (1.06f - 0.98f * Mathf.Max(0f, y) / high) + Knees(Mathf.Max(0f, y), a, 0.9f, 0.2f, 3), y => Vector2.zero, (y, a) => Moss(Color.white, y, a, 1.5f, 611), y => Mathf.Lerp(0.6f, 0.4f, y / 6f));
        for (int k = 0; k < 9; k++)
        {
            float a = k * 2.39996f, y = l.b.U(1.1f, 3.6f), lng = l.b.U(0.5f, 1.4f);
            l.Bough(LeafPicture.ForestBark, V(0f, y, 0f) + Round(a) * (r * 0.7f), Round(a) * lng + V(0f, y - lng * l.b.U(0.05f, 0.4f), 0f), 0.022f, 0.005f, 3, 0f, Fir.from, Fir.to, 0.4f);
        }
        Tiers(l, high, 3.4f, 2.5f, 20, 6, 5, 8, 0.74f, Conical(high, 3.3f, 0.32f));
        return Done(l, high, false);
    }

    static ForestShapes.Shape Sapling()
    {
        var l = new LeafBrush(61301, Sheet);
        float high = ForestShapes.SaplingHeight;
        l.Bough(LeafPicture.ForestBark, V(0f, -0.2f, 0f), V(0f, high * 0.95f, 0f), 0.055f, 0.012f, 4, 0f, Fir.from, Fir.to, 0.5f);
        Tiers(l, high, 0.98f, 0.45f, 7, 5, 3, 0, 0.72f, Conical(high, 0.95f, 0.35f));
        return Done(l, high, false);
    }

    struct Heap
    {
        public Vector3 at, from;
        public float r, thick;
        public bool limbed;
    }

    static List<Heap> Heaps(int seed, float from, float to, int heaps, float size, float spread, float flat, float limb)
    {
        var all = new List<Heap>();
        float mid = (from + to) * 0.5f;
        for (int h = 0; h < heaps; h++)
        {
            float a = h * 2.39996f + Seeded.Short(seed, h), outward = h == 0 ? 0f : spread * Mathf.Lerp(0.75f, 1.2f, Mathf.Sqrt(Seeded.Short(seed + 1, h))), r = size * (h == 0 ? 0.75f : Mathf.Lerp(0.5f, 0.65f, Seeded.Short(seed + 2, h)));
            float low = from + r * 0.5f, high = to - r * flat, y = Mathf.Lerp(low, high, Mathf.Clamp01(0.25f + 0.75f * Seeded.Short(seed + 3, h) * (1f - 0.5f * outward / Mathf.Max(spread, 0.01f)) + (h == 0 ? 0.6f : 0f)));
            all.Add(new Heap { at = V(Mathf.Cos(a) * outward, y, Mathf.Sin(a) * outward), r = r, limbed = h > 0 && h % 3 != 2, from = V(0f, Mathf.Lerp(from - 2f, mid, Seeded.Short(seed + 5, h)), 0f), thick = limb * Mathf.Lerp(0.6f, 1f, Seeded.Short(seed + 6, h)) });
        }
        return all;
    }

    static void Limbs(LeafBrush l, List<Heap> heaps, (float from, float to) bark, Color tint, Func<float, Vector2> bend)
    {
        l.tint = tint;
        foreach (var h in heaps)
            if (h.limbed) l.Bough(LeafPicture.ForestBark, h.from + V(bend(h.from.y).x, 0f, bend(h.from.y).y), h.at - Vector3.up * (h.r * 0.25f), h.thick, h.thick * 0.25f, 4, -0.06f * h.r, bark.from, bark.to, 0.45f);
        l.tint = Color.white;
    }

    static void Crown(LeafBrush l, List<Heap> heaps, float from, float to, float spread, float flat, int cards, float length, LeafPicture outer, LeafPicture inner)
    {
        var whole = LeafBrush.Under(V(0f, (from + to) * 0.5f, 0f), V(spread * 1.6f, (to - from) * 0.6f, spread * 1.6f), 0.18f, 0.35f);
        foreach (var h in heaps)
        {
            var size = V(h.r, h.r * flat, h.r);
            l.Clump(outer, inner, h.at, size, cards, h.r * length, true, h.at.x + h.at.z, LeafBrush.Both(whole, LeafBrush.Under(h.at, size, 0.25f, 0.45f)), 0.5f);
        }
    }

    static ForestShapes.Shape Timber()
    {
        var l = new LeafBrush(62001, Sheet);
        float high = ForestShapes.TimberHeight, crown = high * ForestShapes.CrownFrom, r = ForestShapes.TimberGirth / (2f * Mathf.PI);
        float Plain(float y) => r * (1f - 0.4f * y / high) * (y < 2.5f ? 1f + 0.5f * Mathf.Pow(Mathf.Clamp01(1f - y / 2.5f), 2f) : 1f);
        Trunk(l, Tall, new[] { -1.8f, 0f, 1.8f, 3.6f, 5.6f, 8f, 11f, 14.5f, crown + 1f, crown + 4f }, new[] { -0.6f, 0.25f, 0.6f, 1.1f, 2.6f }, 24, 3, (y, a) => Plain(Mathf.Max(0f, y)) + ForestShapes.RootFlare(y, a, r), y => Vector2.zero, (y, a) => Moss(Shaded(y, a, 621), y, a, 2.1f, 622), y => 0.75f - 0.3f * Mathf.Clamp01(y / crown));
        var heaps = Heaps(21, crown, high, 18, 5.6f, 5.1f, 0.62f, 0.28f);
        Limbs(l, heaps, Tall, Color.white, y => Vector2.zero);
        Crown(l, heaps, crown, high, 5.1f, 0.62f, 5, 1.12f, LeafPicture.TallLeaf, LeafPicture.TallLeafDeep);
        return Done(l, high, true);
    }

    static Color Shaded(float y, float a, int seed)
    {
        float tone = 0.86f + 0.3f * Seeded.Short(seed, Mathf.RoundToInt(y / 2f) * 31 + Mathf.RoundToInt(a * 2f));
        return new Color(tone, tone, tone * 0.98f, 1f);
    }

    static float ResinAcross(float y) => ForestShapes.ResinGirth / (2f * Mathf.PI) * (1f - 0.25f * y / ForestShapes.ResinHeight) * (1f + 0.25f * Mathf.Sin(y * 1.3f));

    static Vector2 ResinBend(float y) => new(0.7f * Mathf.Sin(y * 0.33f), 0.5f * Mathf.Sin(y * 0.27f + 1f));

    static ForestShapes.Shape Resin()
    {
        var l = new LeafBrush(63001, Sheet);
        float high = ForestShapes.ResinHeight, crown = high * ForestShapes.ResinCrownFrom;
        float Gnarled(float y, float a) => ResinAcross(y) * (1f + 0.07f * Mathf.Sin(a * 3f + y * 0.9f) + 0.045f * Mathf.Sin(a * 5f - y * 1.7f)) + Knees(Mathf.Max(0f, y), a, 1.3f, 0.45f, 5);
        Trunk(l, Tall, new[] { -1.4f, 0f, 1.4f, 2.8f, 4.2f, 5.6f, 7f, 9f, crown + 2f }, new[] { -0.6f, 0.4f, 0.8f, 2.1f, 3.5f, 4.9f }, 16, 2, Gnarled, ResinBend, (y, a) => Moss(Brown * Shaded(y, a, 631), y, a, 1.9f, 632), y => 0.7f - 0.3f * Mathf.Clamp01(y / crown));
        Amber(l, 2f / 9f * 2f * Mathf.PI, Gnarled);
        Amber(l, 6f / 9f * 2f * Mathf.PI, Gnarled);
        var heaps = Heaps(37, crown, high, 16, 5.4f, 6f, 0.62f, 0.32f);
        Limbs(l, heaps, Tall, Brown, ResinBend);
        Crown(l, heaps, crown, high, 6f, 0.62f, 5, 1.12f, LeafPicture.TallLeaf, LeafPicture.TallLeafDeep);
        var s = Done(l, high, true);
        s.CutLast();
        return s;
    }

    static void Amber(LeafBrush l, float at, Func<float, float, float> radius)
    {
        const int Parts = 14;
        int first = l.b.shape.verts.Count;
        for (int k = 0; k <= Parts; k++)
        {
            float t = k / (float)Parts, y = Mathf.Lerp(0.8f, 8f, t), a = at + 0.16f * Mathf.Sin(y * 1.1f + at), half = (0.06f + 0.24f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.15f + 0.05f))) * (0.45f + 0.75f * Seeded.Short(641, k + Mathf.RoundToInt(at * 10f)));
            if (k == 0 || k == Parts) half = 0.02f;
            var o = ResinBend(y);
            for (int s = -1; s <= 1; s++)
            {
                float b = a + s * half;
                var n = V(Mathf.Cos(b), 0f, Mathf.Sin(b));
                float glow = 0.75f + 0.5f * Seeded.Short(642, k * 3 + s);
                l.b.Corner(V(o.x, y, o.y) + n * (radius(y, b) + (s == 0 ? 0.075f : -0.03f)), (n + V(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.2f).normalized, new Color(ForestShapes.Amber.r * glow, ForestShapes.Amber.g * glow, ForestShapes.Amber.b * glow, ForestShapes.Amber.a));
                l.b.shape.cut.Add(Vector2.zero);
            }
        }
        for (int k = 0; k < Parts; k++)
            for (int s = 0; s < 2; s++)
            {
                int p = first + k * 3 + s;
                l.b.Tri(p, p + 3, p + 1);
                l.b.Tri(p + 1, p + 3, p + 4);
            }
    }

    static ForestShapes.Shape Pine()
    {
        var l = new LeafBrush(65001, Sheet);
        float high = ForestShapes.PineHeight, crown = high * ForestShapes.PineCrownFrom, r = ForestShapes.PineGirth / (2f * Mathf.PI);
        Vector2 Bend(float y) => new(0.25f * Mathf.Sin(y * 0.2f), 0f);
        Trunk(l, Fir, new[] { -1.1f, 1.1f, 3.3f, 5.5f, 8f, 11f, 14.5f, crown, crown + 5.5f }, new[] { -0.5f, 0f, 0.4f }, 9, 3, (y, a) => r * (1f - 0.62f * Mathf.Max(0f, y) / high) + Knees(Mathf.Max(0f, y), a, 1f, 0.22f, 7), Bend, (y, a) => Moss(Shaded(y, a, 651) * Mathf.Lerp(0.95f, 1.35f, y / crown), y, a, 1.2f, 652), y => 0.8f);
        const int Pads = 9;
        var pads = new List<Heap>();
        for (int k = 0; k < Pads; k++)
        {
            float t = k / (Pads - 1f), a = k * 2.39996f + 0.6f, out_ = k == Pads - 1 ? 0.2f : Mathf.Lerp(3.7f, 1.7f, t) * l.b.U(0.75f, 1.1f), y = Mathf.Lerp(crown + 1.1f, high - 1.3f, t);
            pads.Add(new Heap { at = Round(a) * out_ + V(0f, y, 0f), r = Mathf.Lerp(2.6f, 2.1f, t) * l.b.U(0.88f, 1.1f), limbed = k < Pads - 1, from = V(0f, y - 1.2f, 0f), thick = 0.11f });
        }
        Limbs(l, pads, Fir, new Color(1.2f, 1.1f, 1.05f, 1f), Bend);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 2.2f, y = l.b.U(crown * 0.5f, crown * 0.96f), lng = l.b.U(0.6f, 1.8f);
            l.Bough(LeafPicture.ForestBark, V(Bend(y).x, y, 0f), Round(a) * lng + V(Bend(y).x, y - lng * l.b.U(-0.1f, 0.3f), 0f), 0.04f, 0.008f, 3, 0f, Fir.from, Fir.to, 0.6f);
        }
        Crown(l, pads, crown, high, 3f, 0.42f, 6, 0.95f, LeafPicture.ForestPine, LeafPicture.ForestPine);
        return Done(l, high, true);
    }

    static ForestShapes.Shape Aspen()
    {
        var l = new LeafBrush(67001, Sheet);
        float high = ForestShapes.AspenHeight, crown = high * ForestShapes.AspenCrownFrom, r = ForestShapes.AspenGirth / (2f * Mathf.PI);
        Vector2 Bend(float y) => new(0.15f * Mathf.Sin(y * 0.4f), 0.1f * Mathf.Sin(y * 0.3f));
        Trunk(l, Pale, new[] { -1.2f, 1.2f, 3.6f, 6f, 9f, crown + 5.6f }, new[] { 0f, 0.35f, 2.4f, 4.8f }, 8, 1, (y, a) => r * (1f - 0.62f * Mathf.Max(0f, y) / high) + Knees(Mathf.Max(0f, y), a, 0.6f, 0.1f, 9), Bend, (y, a) => Moss(Color.Lerp(new Color(0.4f, 0.4f, 0.36f, 1f), Color.white, Mathf.Clamp01(0.3f + y)), y, a, 0.7f, 672), y => 0.85f);
        var heaps = Heaps(71, crown, high, 12, 2.4f, 2.1f, 0.62f, 0.05f);
        Limbs(l, heaps, Pale, new Color(0.8f, 0.8f, 0.74f, 1f), Bend);
        Crown(l, heaps, crown, high, 2.1f, 0.62f, 5, 1.2f, LeafPicture.Aspen, LeafPicture.Aspen);
        return Done(l, high, true);
    }

    static ForestShapes.Shape Bush()
    {
        var l = new LeafBrush(68001, Sheet);
        float high = ForestShapes.BushHeight, reach = ForestShapes.ShrubWide * 0.5f;
        var lit = LeafBrush.Under(V(0f, high * 0.25f, 0f), V(reach, high, reach), 0.25f, 0.8f);
        const int Sprays = 8;
        for (int k = 0; k < Sprays; k++)
        {
            float a = k * 2.39996f, out_ = reach * 0.45f * Mathf.Sqrt((k + 0.2f) / Sprays), tone = l.b.U(0.82f, 1.14f);
            l.tint = new Color(tone, tone, tone, 1f);
            l.Card(LeafPicture.Underwood, Round(a) * out_ - V(0f, 0.06f, 0f), Vector3.up + Round(a) * (0.2f + 0.65f * out_ / reach), Round(a) + V(l.b.U(-0.6f, 0.6f), 0.2f, l.b.U(-0.6f, 0.6f)), high * l.b.U(0.68f, 0.92f), reach * l.b.U(1f, 1.2f), lit, 0.1f, 0.35f);
        }
        return Done(l, high, false);
    }

    static ForestShapes.Shape Fern()
    {
        var l = new LeafBrush(69001, Sheet);
        float high = ForestShapes.FernHeight;
        var lit = LeafBrush.Under(V(0f, 0f, 0f), V(1.1f, high, 1.1f), 0.35f, 0.9f);
        const int Fronds = 9;
        for (int k = 0; k < Fronds; k++)
        {
            float a = k * 2.39996f, length = l.b.U(0.85f, 1.18f), up = high * l.b.U(0.68f, 0.9f), tone = l.b.U(0.55f, 0.8f);
            l.tint = new Color(tone * 0.8f, tone, tone * 0.8f, 1f);
            l.Ridged(LeafPicture.Bracken, new[] { V(0f, -0.04f, 0f), Round(a) * (length * 0.45f) + V(0f, up, 0f), Round(a) * length + V(0f, up * 0.55f, 0f) }, length * 0.62f, 0.2f, lit, 0.4f);
        }
        return Done(l, high, false);
    }

    static ForestShapes.Shape Log()
    {
        var l = new LeafBrush(70001, Sheet);
        const int Sides = 12, Times = 2, Parts = 12;
        int each = Sides / Times, wide = Sides + Times;
        for (int k = 0; k <= Parts; k++)
            for (int m = 0; m < Times; m++)
                for (int i = 0; i <= each; i++)
                {
                    int s = (m * each + i) % Sides;
                    float a = 2f * Mathf.PI * s / Sides, r = 1f + 0.12f * (Seeded.Short(701, k * Sides + s) - 0.5f);
                    var n = V(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    float moss = Mathf.Clamp01(1.6f * (n.y - 0.1f) + 0.7f * (Seeded.Short(702, k * Sides + s) - 0.5f));
                    l.tint = Color.Lerp(Shaded(k * 2f, a, 703) * 0.85f, Mossy * 1.1f, moss * 0.9f);
                    l.Corner(LeafPicture.ForestBark, n * r + Vector3.forward * (k / (float)Parts), Mathf.Lerp(Tall.from + 0.006f, Tall.to - 0.006f, i / (float)each), k % 2, 0f, 0f, n, 0.55f + 0.35f * n.y);
                }
        for (int k = 0; k < Parts; k++)
            for (int m = 0; m < Times; m++)
                for (int i = 0; i < each; i++)
                {
                    int p = k * wide + m * (each + 1) + i;
                    l.b.Tri(p, p + 1, p + wide);
                    l.b.Tri(p + 1, p + wide + 1, p + wide);
                }
        l.tint = Color.white;
        void Disc(float z, Vector3 n, Func<int, float> radius, Color middle, Color rim)
        {
            const int Round = 14;
            int first = l.b.shape.verts.Count;
            void Put(Vector3 at, Color c)
            {
                l.b.Corner(at, n, c);
                l.b.shape.cut.Add(Vector2.zero);
            }
            Put(V(0f, 0f, z), middle);
            for (int i = 0; i < Round; i++) Put(V(Mathf.Cos(2f * Mathf.PI * i / Round), Mathf.Sin(2f * Mathf.PI * i / Round), 0f) * radius(i) + V(0f, 0f, z), rim);
            for (int i = 0; i < Round; i++) l.b.Tri(first, first + 1 + i, first + 1 + (i + 1) % Round);
        }
        Disc(0f, Vector3.back, i => ForestShapes.RootPlate * Mathf.Lerp(0.62f, 1.18f, Seeded.Short(704, i)), ForestShapes.Earth, ForestShapes.Earth * 0.6f);
        Disc(1f, Vector3.forward, i => 0.97f, ForestShapes.ResinBark * 1.5f, ForestShapes.ResinBark);
        var shape = l.b.shape;
        for (int i = 0; i < shape.verts.Count; i++) shape.sway.Add(Vector4.zero);
        shape.CutLast();
        return shape;
    }
}
