using System;
using System.Collections.Generic;
using UnityEngine;

// What the home village is made of beside its roofs, laid into building kit recipes: poles, lashings, a gourd lamp and a string of them, a jar, a basket, a heap, an old sail strung overhead, a net hung to dry with its floats, a row of split fish, an outrigger canoe, a fire on its stones, a coral boulder and a ring of them, planks, a carved seat; and the plants of its gardens and wall feet (banana, taro, fern, a flowering bush, ti), each a few leaves of the kit's grown skins, both faces drawn.
public static class HomeParts
{
    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static Vector3 Way(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), 0f, Mathf.Cos(degrees * Mathf.Deg2Rad));

    public static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick, SolidShape shape = SolidShape.Round) => StiltParts.Bar(r, look, a, b, thick, shape);

    public static void Slat(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick, Vector3 up) => StiltParts.Slat(r, look, a, b, wide, thick, up);

    public static void Ring(KitRecipe r, string look, HomeRim rim, float y, float thick)
    {
        int n = Mathf.Max(14, Mathf.RoundToInt(rim.length / 0.9f));
        for (int k = 0; k < n; k++) Bar(r, look, rim.At(rim.length * k / n, y), rim.At(rim.length * (k + 1) / n, y), thick);
    }

    public static void Face(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f) (b, c) = (c, b);
        int at = g.vertices.Count;
        foreach (var p in new[] { a, b, c })
        {
            g.vertices.Add(p);
            g.normals.Add(n);
        }
        foreach (int i in new[] { 0, 1, 2, 0, 2, 1 }) g.triangles.Add(at + i);
    }

    public static void Blade(Grown g, string look, Vector3 root, Vector3 way, float length, float wide, float bend, int parts = 2)
    {
        var skin = g.Of(look);
        way = way.normalized;
        var side = Vector3.Cross(Vector3.up, way);
        side = side.sqrMagnitude < 1e-4f ? Vector3.right : side.normalized;
        Vector3 At(float t) => root + way * (length * t) + Vector3.down * (bend * length * t * t);
        for (int i = 0; i < parts; i++)
        {
            float t0 = (float)i / parts, t1 = (i + 1f) / parts;
            Vector3 a = At(t0), b = At(t1), n = Vector3.Cross(b - a, side).normalized;
            if (n.y < 0f) n = -n;
            n = (n + Vector3.up * 0.5f).normalized;
            float w0 = wide * Mathf.Sin(Mathf.PI * Mathf.Pow(t0 * 0.94f + 0.05f, 0.75f)), w1 = i == parts - 1 ? 0.01f : wide * Mathf.Sin(Mathf.PI * Mathf.Pow(t1 * 0.94f + 0.05f, 0.75f));
            var fold = Vector3.up * (wide * 0.22f);
            foreach (float s in new[] { -0.5f, 0.5f })
            {
                Face(skin, a, a + side * (s * w0) + fold * (w0 / wide), b, n);
                Face(skin, b, a + side * (s * w0) + fold * (w0 / wide), b + side * (s * w1) + fold * (w1 / wide), n);
            }
        }
    }

    public static void Puff(KitRecipe r, Vector3 at, Vector3 size, string look, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Plain };
        g.Sheet(6, 3, (i, j) =>
        {
            float a = 6.283f * i / 6f, up = Mathf.Lerp(-1.2f, 1.5708f, j / 3f);
            return at + Vector3.Scale(new Vector3(Mathf.Cos(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(a) * Mathf.Cos(up)), size) * (0.42f + 0.12f * U(seed, i % 6 + j * 7, 7695));
        }, (_, _) => look, true);
    }

    public static void Ball(KitRecipe r, string look, Vector3 at, Vector3 size)
    {
        r.Add(SolidShape.Dome, look, at + Vector3.up * (size.y * 0.25f), new Vector3(size.x, size.y * 0.5f, size.z), Quaternion.identity);
        r.Add(SolidShape.Dome, look, at + Vector3.down * (size.y * 0.25f), new Vector3(size.x, size.y * 0.5f, size.z), Quaternion.Euler(180f, 0f, 0f));
    }

    static void Boulder(KitRecipe r, Vector3 at, Vector3 size, float turn, int number, string look)
    {
        CapGrowth.Boulder(new Grown(r) { shown = GrownShown.Whole }, at, size, turn, number, look, 8, 4);
        Puff(r, at, size * 2f, look, number);
    }

    public static void Stone(KitRecipe r, Vector3 at, Vector3 size, float turn, int number, string look) => Boulder(r, at, size, turn, number, look);

    public static void Banana(KitRecipe r, Vector3 foot, float high, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.LeafLight);
        var g = new Grown(r);
        var lean = Way(360f * U(seed, 1, 7701)) * (0.12f * high);
        g.Tube(new[] { foot - Vector3.up * 0.1f, foot + lean * 0.3f + Vector3.up * (high * 0.35f), foot + lean + Vector3.up * (high * 0.72f) }, t => Mathf.Lerp(0.15f, 0.08f, t), 7, (_, j) => j % 2 == 0 ? CityLooks.LeafLight : CityLooks.OldPlait);
        var top = foot + lean + Vector3.up * (high * 0.7f);
        int n = 8;
        for (int k = 0; k < n; k++)
        {
            float a = 360f * (k + 0.5f * U(seed, k, 7703)) / n, up = 0.5f + 0.95f * U(seed, k, 7705);
            if (CutLeaves.On)
            {
                HomeSprays.Banana(r, top, Way(a) + Vector3.up * up, high * (0.55f + 0.22f * U(seed, k, 7709)), high * 0.19f, 0.42f + 0.3f * U(seed, k, 7711), seed * 16 + k);
                continue;
            }
            Blade(g, U(seed, k, 7707) < 0.5f ? CityLooks.LeafLight : CityLooks.Leaf, top, Way(a) + Vector3.up * up, high * (0.5f + 0.22f * U(seed, k, 7709)), high * 0.15f, 0.42f + 0.3f * U(seed, k, 7711), 6);
        }
        if (U(seed, 2, 7701) < 0.55f)
        {
            var hang = top + Way(360f * U(seed, 3, 7701)) * 0.28f;
            Bar(r, CityLooks.LeafLight, top, hang + Vector3.down * 0.15f, 0.06f);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Cone, k == 2 ? CityLooks.LeafLight : CityLooks.Saffron, hang + Vector3.down * (0.25f + 0.2f * k), new Vector3(0.36f - 0.05f * k, 0.24f, 0.36f - 0.05f * k), Quaternion.Euler(180f, 40f * k, 0f));
        }
    }

    public static void Taro(KitRecipe r, Vector3 foot, float high, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole };
        var cut = CutLeaves.On ? new Grown(r).Of(CityLooks.CutSpray) : null;
        if (cut == null) Puff(r, foot + Vector3.up * (high * 0.5f), new Vector3(1.3f, 1f, 1.3f) * high, CityLooks.Leaf, seed);
        r.Begin(KitPart.Post, CityLooks.LeafLight);
        for (int k = 0; k < 6; k++)
        {
            var way = Way(60f * k + 40f * U(seed, k, 7721));
            float h = high * (0.6f + 0.4f * U(seed, k, 7723));
            var top = foot + way * (0.24f * high + 0.12f) + Vector3.up * h;
            Bar(r, CityLooks.LeafLight, foot, top, 0.03f, SolidShape.Box);
            if (cut != null)
            {
                HomeSprays.Taro(cut, top, way + Vector3.down * (0.25f + 0.75f * U(seed, k, 7729)), high * (0.56f + 0.16f * U(seed, k, 7731)), 0.7f * (U(seed, k, 7727) - 0.5f), seed + k);
                continue;
            }
            Blade(g, U(seed, k, 7725) < 0.35f ? CityLooks.LeafLight : U(seed, k, 7725) < 0.8f ? CityLooks.Leaf : CityLooks.LeafDeep, top - way * (0.16f * high), way + Vector3.down * 0.55f, high * 0.72f, high * 0.52f, 0.2f, 4);
        }
    }

    public static void Fern(KitRecipe r, Vector3 foot, float high, int seed, string look = null)
    {
        if (CutLeaves.On && (look == null || look == CityLooks.LeafLight))
        {
            HomeSprays.Fern(r, foot, high, seed);
            return;
        }
        var g = new Grown(r) { shown = GrownShown.Whole };
        Puff(r, foot + Vector3.up * (high * 0.3f), new Vector3(1.6f, 0.8f, 1.6f) * high, look ?? CityLooks.Leaf, seed);
        for (int k = 0; k < 9; k++)
            Blade(g, look ?? (U(seed, k, 7731) < 0.5f ? CityLooks.Leaf : CityLooks.LeafDeep), foot, Way(40f * k + 30f * U(seed, k, 7733)) + Vector3.up * (0.7f + 0.9f * U(seed, k, 7735)), high * (0.9f + 0.4f * U(seed, k, 7737)), high * 0.24f, 0.55f, 3);
    }

    public static void Ti(KitRecipe r, Vector3 foot, float high, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        var top = foot + Vector3.up * (high * 0.5f) + Way(360f * U(seed, 1, 7741)) * 0.08f;
        Bar(r, CityLooks.TreeBark, foot, top, 0.05f);
        if (CutLeaves.On)
        {
            HomeSprays.Ti(r, top, high, seed);
            return;
        }
        var g = new Grown(r) { shown = GrownShown.Whole };
        Puff(r, top, new Vector3(0.9f, 0.7f, 0.9f) * high, CityLooks.FlameDeep, seed);
        for (int k = 0; k < 11; k++)
            Blade(g, U(seed, k, 7743) < 0.55f ? CityLooks.FlameDeep : U(seed, k, 7743) < 0.8f ? CityLooks.LeafDeep : CityLooks.Flame, top, Way(33f * k * 1.7f) + Vector3.up * (0.4f + 1.2f * U(seed, k, 7745)), high * 0.55f, high * 0.12f, 0.35f, 3);
    }

    public static void Bush(KitRecipe r, Vector3 foot, Vector3 size, string flower, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole };
        bool cut = CutLeaves.On;
        if (cut && HomeSprays.Bush(r, foot, size, flower, seed)) return;
        if (!cut) Puff(r, foot + Vector3.up * (size.y * 0.42f), size * 1.1f, CityLooks.Leaf, seed);
        if (!cut) VillageLayer.Stems(r, foot, size, seed);
        int n = Mathf.RoundToInt(112f * Mathf.Max(0.6f, size.x * size.y));
        for (int k = 0; k < n; k++)
        {
            float a = 6.283f * U(seed, k, 7751), up = Mathf.Lerp(-0.75f, 1f, U(seed, k, 7753)), c = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up)), deep = 0.7f + 0.35f * U(seed, k, 7755);
            var way = new Vector3(Mathf.Cos(a) * c, up, Mathf.Sin(a) * c);
            var at = foot + Vector3.up * (size.y * 0.42f) + Vector3.Scale(way, new Vector3(size.x * 0.5f, size.y * 0.55f, size.z * 0.5f)) * deep;
            at.y = Mathf.Max(at.y, foot.y + 0.05f);
            float leaf = 0.17f + 0.09f * U(seed, k, 7757);
            bool blooms = flower != null && deep > 0.92f && U(seed, k, 7759) < 0.55f;
            if (cut && !blooms) continue;
            string look = blooms ? flower : U(seed, k, 7761) < 0.45f ? CityLooks.LeafDeep : U(seed, k, 7761) < 0.85f ? CityLooks.Leaf : CityLooks.LeafLight;
            Card(g.Of(look), at, (way + Vector3.up * 0.35f).normalized, look == flower ? leaf * 0.75f : leaf, seed * 31 + k);
        }
    }

    public static void Card(GrownSkin s, Vector3 at, Vector3 n, float size, int k)
    {
        var turn = Quaternion.Euler(360f * U(k, 1, 7771), 360f * U(k, 2, 7771), 360f * U(k, 3, 7771));
        Vector3 u = turn * Vector3.right * (size * 0.6f), v = turn * Vector3.forward * (size * 0.3f), out_ = u * -0.12f, fold = Vector3.Cross(v, u).normalized * (size * 0.07f), lean = v.normalized * 0.42f;
        if (Vector3.Dot(fold, n) < 0f) fold = -fold;
        Face(s, at - u, at + out_ + v + fold, at + u, (n - lean).normalized);
        Face(s, at - u, at + u, at + out_ - v + fold, (n + lean).normalized);
    }

    public static void Lamp(KitRecipe r, Vector3 hook, float drop, int seed, float size = 1f)
    {
        var at = hook + Vector3.down * drop;
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        if (drop > 0.3f * size) Bar(r, CityLooks.Rope, hook, at + Vector3.up * (0.3f * size), 0.022f, SolidShape.Box);
        var g = new Grown(r);
        Lathe(g, at, new[] { new Vector2(0.01f, 0.34f), new Vector2(0.035f, 0.3f), new Vector2(0.05f, 0.24f), new Vector2(0.115f, 0.17f), new Vector2(0.15f, 0.1f) }, size, 12, CityLooks.GourdSkin);
        Lathe(g, at, new[] { new Vector2(0.182f, -0.02f), new Vector2(0.17f, -0.1f), new Vector2(0.11f, -0.17f), new Vector2(0.01f, -0.19f) }, size, 12, CityLooks.GourdSkin);
        g.Sheet(12, 1, (i, j) => at + Way(30f * i) * ((j == 0 ? 0.182f : 0.15f) * size) + Vector3.up * ((j == 0 ? -0.02f : 0.1f) * size), (_, _) => CityLooks.GourdSkin, true, true, (i, _) => i % 3 != 0);
        r.Glow(SolidShape.Round, CityLooks.Glow, at + Vector3.up * (0.03f * size), new Vector3(0.2f, 0.2f, 0.2f) * size, Quaternion.identity);
    }

    public static void Lathe(Grown g, Vector3 at, Vector2[] line, float size, int sides, string look) =>
        g.Sheet(sides, line.Length - 1, (i, j) => at + Way(360f * i / sides) * (line[j].x * size) + Vector3.up * (line[j].y * size), (_, _) => look, true, line[0].y < line[^1].y);

    public static void Lamps(KitRecipe r, Vector3 a, Vector3 b, float sag, int count, int seed, bool floats = true)
    {
        StiltParts.Line(r, a, b, sag, 0.03f, 8);
        Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int k = 0; k < count; k++) Lamp(r, P((k + 0.5f) / count), 0.3f + 0.25f * U(seed, k, 7791), seed + k, 0.9f);
        if (!floats) return;
        int n = count * 3;
        for (int k = 0; k < n; k++)
            if (k % 3 != 1) r.Add(SolidShape.Round, U(seed, k, 7793) < 0.4f ? CityLooks.Coral : U(seed, k, 7793) < 0.7f ? CityLooks.Drift : CityLooks.Saffron, P((k + 0.5f) / n) + Vector3.down * 0.08f, new Vector3(0.13f, 0.13f, 0.13f), Quaternion.identity);
    }

    public static void Jar(KitRecipe r, Vector3 foot, float wide, float high, string look, int seed) => StiltParts.Jar(r, foot, wide, high, look, CityLooks.DarkWood, seed);

    public static void Basket(KitRecipe r, Vector3 foot, float wide, float high, string with, int seed)
    {
        r.Handled(wide < HandWords.CarriedMost ? HandWords.Basket : null, () =>
        {
            SmallThings.Basket(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, foot, wide, high, CityLooks.Pandanus, CityLooks.DarkWood, with, CityLooks.Plait);
            if (with == null) return;
            for (int k = 0; k < 7; k++)
            {
                var o = Way(51f * k) * (k == 0 ? 0f : wide * 0.27f);
                r.Add(SolidShape.Dome, with, foot + o + Vector3.up * (high + (k == 0 ? wide * 0.22f : wide * 0.08f)), new Vector3(wide * 0.42f, wide * 0.36f, wide * 0.42f), Quaternion.Euler(12f * (k - 3), 50f * k, 0f));
            }
        });
    }

    public static void Coconuts(KitRecipe r, Vector3 foot, int count, int seed)
    {
        for (int k = 0; k < count; k++)
        {
            float a = 360f * U(seed, k, 7811), ring = k < count * 0.6f ? 0.42f * Mathf.Sqrt(U(seed, k, 7813)) : 0.18f * U(seed, k, 7813);
            r.Handled(HandWords.Coconut, () => r.Add(SolidShape.Round, U(seed, k, 7815) < 0.3f ? CityLooks.LeafLight : CityLooks.TreeBark, foot + Way(a) * ring + Vector3.up * (k < count * 0.6f ? 0.11f : 0.29f), new Vector3(0.24f, 0.22f, 0.27f), Quaternion.Euler(0f, a, 0f)));
        }
    }

    public static void Sail(KitRecipe r, Vector3 a, Vector3 b, Vector3 c, float sag, string look, string stripe, int seed)
    {
        var g = new Grown(r);
        const int n = 7;
        var middle = (a + b + c) / 3f;
        float wide = (b - a).magnitude;
        Vector3 P(int i, int j)
        {
            float v = (float)j / n, u = (float)i / n;
            var p = Vector3.Lerp(Vector3.Lerp(a, b, u), c, v);
            float in_ = 27f * u * (1f - u) * (1f - v) * (1f - v) * (v + 0.12f), flap = 0.05f * wide * KitNoise.Noise(u * 3f + seed, v * 3f, 7821);
            return p + Vector3.down * (sag * Mathf.Min(1.2f, in_) + flap * (1f - v));
        }
        g.Leaf(n, n, P, look);
        if (stripe != null)
        {
            Vector3 Q(int i, float v) => P(i, 0) + (P(i, 1) - P(i, 0)) * (v * n) + Vector3.down * 0.025f;
            g.Leaf(n, 1, (i, j) => Q(i, j == 0 ? 0.02f : 0.13f), stripe);
            g.Leaf(1, n - 1, (i, j) => Vector3.Lerp(P(3, j), P(4, j), i == 0 ? 0.25f : 0.75f) + Vector3.down * 0.025f, stripe);
        }
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        for (int i = 0; i < n; i++) Bar(r, CityLooks.Rope, P(i, 0), P(i + 1, 0), 0.035f, SolidShape.Box);
        for (int j = 0; j < n; j++) foreach (int e in new[] { 0, n }) Bar(r, CityLooks.Rope, P(e, j), P(e, j + 1), 0.03f, SolidShape.Box);
        _ = middle;
    }

    public static void Net(KitRecipe r, Vector3 a, Vector3 b, float drop, float sag, int seed, float mesh = 0.3f)
    {
        var g = new Grown(r);
        Vector3 P(float t, float h) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t) + h * drop * (0.85f + 0.15f * Mathf.Sin(t * 11f + seed)));
        float l = Vector3.Distance(a, b);
        int n = Mathf.Max(3, Mathf.RoundToInt(l / mesh)), m = Mathf.Max(2, Mathf.RoundToInt(drop / mesh));
        SmallThings.Net(g, P, n, m, 0.011f, CityLooks.OldPlait);
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        for (int i = 0; i < n; i++) Bar(r, CityLooks.Rope, P((float)i / n, 0f), P((i + 1f) / n, 0f), 0.035f, SolidShape.Box);
        for (int i = 0; i <= n; i += 2) r.Add(SolidShape.Round, U(seed, i, 7831) < 0.3f ? CityLooks.Saffron : CityLooks.Drift, P((float)i / n, 0f), new Vector3(0.11f, 0.17f, 0.11f), Quaternion.FromToRotation(Vector3.up, (b - a).normalized));
        for (int i = 1; i <= n; i += 3) r.Add(SolidShape.Dome, CityLooks.OldCoral, P((float)i / n, 1f), new Vector3(0.12f, 0.1f, 0.12f), Quaternion.identity);
    }

    public static void Fish(KitRecipe r, Vector3 hang, float size, float turn, string look)
    {
        r.Handled(HandWords.Caught, () =>
        {
            r.Begin(KitPart.Panel, look);
            var by = Quaternion.Euler(0f, turn, 0f);
            int own = Mathf.RoundToInt(hang.x * 211f + hang.z * 97f);
            float open = 0.75f + 0.5f * U(own, 1, 5215), bow = 0.05f * (U(own, 2, 5215) - 0.5f), sway = 0.12f * (U(own, 3, 5215) - 0.5f);
            Vector3 At(float across, float down, float back) => hang + by * new Vector3(size * (across + sway * down), -size * down, size * (back + bow * Mathf.Sin(Mathf.PI * down)));
            var g = new Grown(r);
            g.Leaf(4, FishDown.Length - 1, (i, j) =>
            {
                float side = i / 2f - 1f, wide = FishWide[j] * open;
                return At(side * wide, FishDown[j], -0.32f * wide * Mathf.Abs(side) + (i is 1 or 3 ? 0.012f : 0f));
            }, look);
            g.Leaf(1, 3, (i, j) => At((i - 0.5f) * 0.045f, Mathf.Lerp(0.24f, 0.86f, j / 3f), 0.022f), CityLooks.Smoked);
            foreach (float side in new[] { -1f, 1f })
            {
                g.Leaf(1, 1, (i, j) => At(side * (j == 0 ? 0.018f : i == 0 ? 0.04f : 0.15f), j == 0 ? (i == 0 ? 0.17f : 0.15f) : i == 0 ? 0.035f : -0.03f, 0f), look);
                g.Leaf(1, 1, (i, j) => At(side * (FishWide[3] * open * 0.97f + (j == 0 ? 0f : 0.035f)), 0.46f + 0.1f * i + 0.05f * j, -0.32f * FishWide[3] * open - 0.012f * j), look);
            }
            r.Add(SolidShape.Round, CityLooks.Rope, At(0f, 0.12f, 0f), new Vector3(size * 0.07f, size * 0.035f, size * 0.07f), by);
            Bar(r, CityLooks.Rope, hang + Vector3.up * 0.01f, At(0f, 0.13f, 0f), 0.012f, SolidShape.Box);
        });
    }

    static readonly float[] FishDown = { 0.14f, 0.24f, 0.36f, 0.5f, 0.64f, 0.78f, 0.9f, 0.98f }, FishWide = { 0.022f, 0.045f, 0.1f, 0.155f, 0.18f, 0.165f, 0.12f, 0.05f };

    static readonly float[] FishLong = { 0.34f, 0.46f, 0.62f };

    public static void Fishes(KitRecipe r, Vector3 a, Vector3 b, int count, int seed)
    {
        StiltParts.Line(r, a, b, 0.05f, 0.028f, 4);
        float turn = Mathf.Atan2((b - a).x, (b - a).z) * Mathf.Rad2Deg + 90f;
        for (int k = 0; k < count; k++)
        {
            float t = (k + 0.5f) / count;
            Fish(r, Vector3.Lerp(a, b, t) + Vector3.down * (0.05f * 4f * t * (1f - t)), FishLong[(int)(2.99f * U(seed, k, 7841))] * (0.92f + 0.16f * U(seed, k, 7847)), turn + 24f * (U(seed, k, 7843) - 0.5f), U(seed, k, 7845) < 0.6f ? CityLooks.Stockfish : CityLooks.Coral);
        }
    }

    public static void Canoe(KitRecipe r, Vector3 at, float turn, float length, int seed, string band, bool rigged = false, bool float_ = true, float roll = 0f)
    {
        StiltParts.Canoe(r, at, turn, length, seed, false, U(seed, 1, 7851) < 0.5f ? CityLooks.TreeBark : CityLooks.DarkWood, true, roll, 0.85f);
        var by = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(0f, 0f, roll);
        Vector3 P(float x, float y, float z) => at + by * new Vector3(x, y, z);
        float half = length * 0.5f;
        if (band != null)
            foreach (float e in new[] { -1f, 1f })
            {
                Bar(r, band, P(0f, 0.72f, e * (half - 0.32f)), P(0f, 1.04f, e * (half + 0.12f)), 0.15f);
                r.Add(SolidShape.Dome, CityLooks.Coral, P(0f, 1.08f, e * (half + 0.12f)), new Vector3(0.16f, 0.14f, 0.16f), by);
            }
        if (float_ && Mathf.Abs(roll) < 20f)
        {
            foreach (float z in new[] { -0.2f, 0.2f }) Bar(r, CityLooks.Drift, P(-0.55f, 0.48f, z * length), P(1.75f, 0.42f, z * length), 0.08f);
            Bar(r, CityLooks.Drift, P(1.62f, 0.12f, -0.36f * length), P(1.62f, 0.12f, 0.34f * length), 0.2f, SolidShape.Smooth);
            Bar(r, CityLooks.Drift, P(1.62f, 0.12f, 0.34f * length), P(1.62f, 0.34f, 0.42f * length), 0.13f);
            foreach (float z in new[] { -0.2f, 0.2f }) foreach (float s in new[] { -0.09f, 0.09f }) Bar(r, CityLooks.Rope, P(1.62f + s, 0.15f, z * length), P(1.62f, 0.46f, z * length), 0.03f, SolidShape.Box);
        }
        if (!rigged) return;
        var tack = P(0f, 0.8f, half * 0.62f);
        Vector3 up = P(0.1f, length * 0.86f, -half * 0.12f), clew = P(0.5f, length * 0.3f, -half * 1.02f);
        Bar(r, CityLooks.Drift, P(0f, 0.3f, half * 0.12f), P(0.05f, length * 0.62f, half * 0.2f), 0.09f);
        Bar(r, CityLooks.Drift, tack, up, 0.08f);
        Bar(r, CityLooks.Drift, tack, clew, 0.07f);
        Sail(r, up, clew, tack, 0.18f, CityLooks.Pandanus, band, seed);
    }

    public static void Mat(KitRecipe r, Func<Vector2, Vector3> on, Vector2 at, float turn, float lng, float wide, string look, string stripe, int seed)
    {
        const int along = 12, across = 6;
        var by = Way(turn);
        var g = new Grown(r);
        Vector3 P(float u, float w, float up) => on(at + new Vector2(by.x, by.z) * (u * lng * 0.5f) + new Vector2(by.z, -by.x) * (w * wide * 0.5f)) + Vector3.up * up;
        float Rucked(float u, float w) => 0.05f + 0.014f * KitNoise.Noise(u * 2.3f + seed, w * 1.7f, 7899);
        g.Leaf(along, across, (i, j) => P(2f * i / along - 1f, 2f * j / across - 1f, Rucked(2f * i / along - 1f, 2f * j / across - 1f)), look);
        foreach (float e in new[] { -0.8f, 0.68f }) g.Leaf(1, across, (i, j) => P(e + 0.12f * i, 2f * j / across - 1f, Rucked(e + 0.12f * i, 2f * j / across - 1f) + 0.006f), stripe);
        foreach (float e in new[] { -1f, 1f })
            for (int k = 0; k < 16; k++)
            {
                float w = 2f * (k + 0.5f) / 16f - 1f;
                float end = e * (1.04f + 0.03f * U(seed, k, 7901));
                g.Leaf(1, 1, (i, j) => P(i == 0 ? e * 0.99f : end, w + (j - 0.5f) * 0.07f, i == 0 ? Rucked(e, w) : 0.02f), look);
            }
    }

    const float Sunk = 0.12f;

    public static void Boulders(KitRecipe r, Func<float, Vector3> at, float length, float size, int seed, string look = null)
    {
        r.Begin(KitPart.Footing, CityLooks.Coral);
        foreach (var (along, wide, k) in BouldersAlong(length, size, seed))
            Boulder(r, at(along) + Vector3.down * (size * Sunk), new Vector3(wide * BoulderWide, size * (0.42f + 0.25f * U(seed, k, 7863)), size * 0.42f), 360f * U(seed, k, 7865), seed * 17 + k, look ?? (U(seed, k, 7867) < 0.6f ? CityLooks.Coral : CityLooks.OldCoral));
    }

    public const float BoulderWide = 0.56f;

    public static IEnumerable<(float along, float wide, int k)> BouldersAlong(float length, float size, int seed)
    {
        int k = 0;
        for (float s = 0f; s < length; k++)
        {
            float wide = size * (0.7f + 0.6f * U(seed, k, 7861));
            yield return (s + wide * 0.5f, wide, k);
            s += wide;
        }
    }

    const int Tongues = 20;

    public static void Fire(KitRecipe r, Vector3 at, float wide, int seed, bool burning = true, float flames = 1f, bool logs = true)
    {
        Boulders(r, s => at + Way(s / (wide * 0.5f) * Mathf.Rad2Deg) * (wide * 0.5f), Mathf.PI * wide * 0.98f, wide * 0.24f, seed, CityLooks.OldCoral);
        r.Begin(KitPart.Floor, CityLooks.Soot);
        r.Add(SolidShape.Dome, CityLooks.Soot, at + Vector3.up * 0.02f, new Vector3(wide * 0.86f, wide * 0.16f, wide * 0.86f), Quaternion.identity);
        for (int k = 0; k < 6 && logs; k++)
        {
            var way = Way(60f * k + 30f * U(seed, k, 7871));
            Bar(r, k % 2 == 0 ? CityLooks.Soot : CityLooks.TreeBark, at + way * (wide * 0.44f) + Vector3.up * 0.1f, at + way * 0.04f + Vector3.up * (wide * 0.34f), wide * 0.09f);
        }
        if (!burning) return;
        if (HearthFlames.On)
        {
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, at + Vector3.up * (wide * 0.6f + 0.55f), Vector3.one * (wide * 1.5f), Quaternion.identity);
            return;
        }
        var g = new Grown(r);
        for (int k = 0; k < Tongues; k++)
        {
            float a = 137f * k, out_ = wide * 0.058f * Mathf.Sqrt(k), high = flames * wide * (0.5f + 0.6f * U(seed, k, 7873)) * (1.25f - 0.038f * k), fat = wide * (0.055f + 0.025f * U(seed, k, 7875));
            var foot = at + Way(a) * out_ + Vector3.up * 0.06f;
            var bend = Way(a + 70f + 60f * U(seed, k, 7877)) * (wide * 0.13f);
            var path = new Vector3[6];
            for (int j = 0; j < 6; j++)
            {
                float t = j / 5f;
                path[j] = foot + Vector3.up * (high * t) - Way(a) * (out_ * 0.7f * t) + bend * (t * Mathf.Sin(4.4f * t + 2f * k));
            }
            g.painted = (i, j) => new Vector2(i / 5f + 0.21f * k, Mathf.Clamp(j - 1, 0, 5) / 5f * 0.97f + 0.015f);
            g.Tube(path, t => fat * Mathf.Pow(1f - t, 0.75f) * (0.55f + 1.5f * t * (1f - t) * 1.6f) + 0.002f, 5, (_, _) => CityLooks.HomeFire);
            g.painted = null;
        }
        r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, at + Vector3.up * (wide * 0.6f + 0.55f), Vector3.one * (wide * 1.5f), Quaternion.identity);
    }

    public static void Wakes(KitRecipe r, Vector3 at, float wide, int seed, FireTold fire)
    {
        bool logs = fire.step >= FireStep.Logs;
        Fire(r, at, wide, seed, false, logs: logs);
        at += Vector3.up * (logs ? wide * 0.1f : wide * 0.16f - 0.06f);
        r.Begin(KitPart.Beam, CityLooks.Drift);
        for (int k = 0; k < 11; k++)
        {
            var way = Way(33f * k + 20f * U(seed, k, 7879));
            float out_ = 0.13f + 0.05f * U(seed, k, 7880), high = 0.16f + 0.09f * U(seed, k, 7882);
            Bar(r, k % 3 == 0 ? CityLooks.TreeBark : CityLooks.Drift, at + way * out_ + Vector3.up * 0.07f, at - way * 0.03f + Vector3.up * (0.09f + high), 0.013f);
        }
        if (fire.step < FireStep.Finger) r.Add(SolidShape.Dome, CityLooks.HomeStraw, at + Vector3.up * 0.08f, new Vector3(0.2f, 0.07f, 0.2f), Quaternion.identity);
        if (fire.glow > 0f) r.Add(SolidShape.Dome, CityLooks.Ember, at + Vector3.up * 0.1f, new Vector3(0.09f + 0.3f * fire.burns, 0.05f + 0.05f * fire.glow, 0.09f + 0.3f * fire.burns), Quaternion.identity);
        var g = new Grown(r);
        int tongues = fire.flame <= 0f ? 0 : Mathf.Clamp(Mathf.RoundToInt(Tongues * fire.burns) + 3, 3, Tongues);
        for (int k = 0; k < tongues; k++)
        {
            float a = 137f * k, out_ = Mathf.Min(wide * 0.058f, 0.03f + 0.1f * fire.burns) * Mathf.Sqrt(k), high = fire.flame * (0.55f + 0.45f * U(seed, k, 7873)) * (1.05f - 0.03f * k), fat = Mathf.Clamp(high * 0.13f, 0.008f, 0.08f);
            var foot = at + Way(a) * out_ + Vector3.up * 0.09f;
            var bend = Way(a + 70f + 60f * U(seed, k, 7877)) * (high * 0.12f);
            var path = new Vector3[6];
            for (int j = 0; j < 6; j++) path[j] = foot + Vector3.up * (high * j / 5f) - Way(a) * (out_ * 0.7f * j / 5f) + bend * (j / 5f * Mathf.Sin(0.88f * j + 2f * k));
            g.painted = (i, j) => new Vector2(i / 5f + 0.21f * k, Mathf.Clamp(j - 1, 0, 5) / 5f * 0.97f + 0.015f);
            g.Tube(path, t => fat * Mathf.Pow(1f - t, 0.75f) * (0.55f + 2.4f * t * (1f - t)) + 0.002f, 5, (_, _) => CityLooks.HomeFire);
            g.painted = null;
        }
        if (fire.Light > 0f) r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, at + Vector3.up * (0.12f + 0.75f * fire.burns), Vector3.one * (wide * 1.5f * fire.Light), Quaternion.identity);
    }

    public static void Seat(KitRecipe r, Vector3 at, float turn, float half, float thick, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Plank, CityLooks.Drift);
        r.Rest(at + Vector3.up * thick, turn + 90f, RestPose.Seat, 2);
        r.Add(SolidShape.Smooth, CityLooks.Drift, at + Vector3.up * (thick * 0.5f), new Vector3(thick, half * 2f, thick), by * Quaternion.Euler(90f, 0f, 0f));
        foreach (float e in new[] { -1f, 1f })
        {
            r.Add(SolidShape.Smooth, CityLooks.HomeStraw, at + by * new Vector3(0f, thick * 0.5f, e * half), new Vector3(thick * 0.86f, 0.04f, thick * 0.86f), by * Quaternion.Euler(90f, 0f, 0f));
            r.Add(SolidShape.Dome, CityLooks.OldCoral, at + by * new Vector3(0f, 0.02f, e * half * 0.6f), new Vector3(thick * 1.5f, thick * 0.5f, thick * 0.8f), by);
        }
        if (U(seed, 1, 7881) < 0.7f) r.Add(SolidShape.Box, U(seed, 2, 7881) < 0.5f ? CityLooks.Pandanus : CityLooks.Saffron, at + by * new Vector3(0f, thick + 0.005f, half * 0.3f * (U(seed, 3, 7881) - 0.5f)), new Vector3(thick * 1.15f, 0.025f, half * 0.8f), by);
    }

    public static void Deck(KitRecipe r, Vector3 from, Vector3 to, float wide, float thick, int seed)
    {
        r.Begin(KitPart.Decking, CityLooks.Drift);
        var way = to - from;
        float l = way.magnitude;
        way /= l;
        var side = Vector3.Cross(Vector3.up, way);
        r.Add(SolidShape.Box, CityLooks.DriftBoards, (from + to) * 0.5f + Vector3.down * (thick * 0.5f), new Vector3(wide + 0.1f, thick, l), Quaternion.LookRotation(way, Vector3.up));
        for (float a = 0.3f + 0.9f * U(seed, 0, 7891); a < l - 0.3f; a += 0.8f + 1.4f * U(seed, (int)(a * 10f), 7893))
            StiltParts.Slat(r, CityLooks.Drift, from + way * a + Vector3.down * (thick * 0.5f + 0.02f) - side * (wide * 0.5f + 0.04f + 0.09f * U(seed, (int)(a * 10f), 7895)), from + way * a + Vector3.down * (thick * 0.5f + 0.02f) + side * (wide * 0.5f + 0.04f + 0.09f * U(seed, (int)(a * 10f), 7897)), 0.25f, thick, Vector3.up);
    }
}
