using System;
using System.Collections.Generic;
using UnityEngine;

// The parts the chalk quarter is built of (docs/design/cities/chalk/architecture.md), each laid into a building kit recipe: a wall of chalk or knapped flint round its openings, its outer leaf drawn far and near and its lining only near, dressed with chequers, bands and quoins as flat faces; a fat straw thatch as one soft sheet with rolled ridge, rounded hips and eyebrows lifted over its windows; oak windows with their panes, doors on their hinges, stairs, rails, lamps, cloths and ropes. All in the plot's frame: x along the street, z back from it, y up from the floor.
public readonly struct ChalkHole
{
    public readonly float middle, y, wide, high;
    public readonly bool door;

    public ChalkHole(float middle, float y, float wide, float high, bool door = false)
    {
        this.middle = middle;
        this.y = y;
        this.wide = wide;
        this.high = high;
        this.door = door;
    }

    public float Lo => middle - wide * 0.5f;
    public float Hi => middle + wide * 0.5f;
}

public enum ChalkDress { Plain, Chequer, Bands, Flint, Diaper }

public readonly struct ChalkFace
{
    public readonly bool alongX;
    public readonly float plane;
    public readonly int outward;

    public ChalkFace(bool alongX, float plane, int outward)
    {
        this.alongX = alongX;
        this.plane = plane;
        this.outward = outward;
    }

    public Vector3 At(float along, float y, float out_) => alongX ? new Vector3(along, y, plane + outward * out_) : new Vector3(plane + outward * out_, y, along);

    public void Box(KitRecipe r, string look, float a0, float a1, float y0, float y1, float in_, float out_)
    {
        Vector3 p = At(a0, y0, in_), q = At(a1, y1, out_);
        r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
    }

    public Vector3 Normal => alongX ? new Vector3(0f, 0f, outward) : new Vector3(outward, 0f, 0f);
}

public static class ChalkParts
{
    public const string Flint = "chalk.flint", White = "chalk.chalk", Sarsen = "chalk.sarsen", Oak = "chalk.oak", Ash = "chalk.ash", Straw = "chalk.straw", Wool = "chalk.wool", Hedge = "chalk.hedge", Greens = "chalk.greens";
    public const string DarkOak = CityLooks.DarkWood, GreyOak = CityLooks.OldPlank, Worn = CityLooks.WornPlank, Lime = CityLooks.Limewash, OldLime = CityLooks.OldLimewash, OldStraw = CityLooks.HomeThatch, GreyStraw = CityLooks.HomeGrey, DeepStraw = CityLooks.OldThatch, Blue = CityLooks.Indigo, PaleBlue = CityLooks.Woad, Red = CityLooks.FlameDeep, Rose = CityLooks.Madder, Gold = CityLooks.Saffron, Linen = CityLooks.Linen, Iron = CityLooks.Tarred, Rope = CityLooks.Rope, Spring = CityLooks.Tidepool;
    public const float Leaf = 0.26f, Lining = 0.1f, Thick = Leaf + Lining;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick, SolidShape shape = SolidShape.Round) => StiltParts.Slat(r, look, a, b, thick, thick, Vector3.up, shape);

    public static void Slat(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick, Vector3 up) => StiltParts.Slat(r, look, a, b, wide, thick, up);

    public static void Quad(KitRecipe r, string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, GrownShown shown = GrownShown.Always, bool within = false)
    {
        var g = new Grown(r) { shown = shown, within = within }.Of(look);
        int at = g.vertices.Count;
        var n = normal.normalized;
        bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f;
        foreach (var p in turned ? new[] { a, d, c, b } : new[] { a, b, c, d })
        {
            g.vertices.Add(p);
            g.normals.Add(n);
        }
        foreach (int i in new[] { 0, 1, 2, 0, 2, 3 }) g.triangles.Add(at + i);
    }

    public static void Patch(KitRecipe r, ChalkFace f, string look, float a0, float a1, float y0, float y1, float out_, GrownShown shown = GrownShown.Always, bool within = false) =>
        Quad(r, look, f.At(a0, y0, out_), f.At(a1, y0, out_), f.At(a1, y1, out_), f.At(a0, y1, out_), f.Normal * (out_ < 0f && within ? -1f : 1f), shown, within);

    static bool Clear(IReadOnlyList<ChalkHole> holes, float a0, float a1, float y0, float y1, float by)
    {
        foreach (var h in holes)
            if (a1 > h.Lo - by && a0 < h.Hi + by && y1 > h.y - by && y0 < h.y + h.high + by) return false;
        return true;
    }

    static IEnumerable<(float a0, float a1, float y0, float y1)> Round(float from, float to, float y0, float y1, IReadOnlyList<ChalkHole> holes)
    {
        var cuts = new List<float> { from, to };
        foreach (var h in holes)
            if (h.y < y1 && h.y + h.high > y0)
            {
                cuts.Add(Mathf.Clamp(h.Lo, from, to));
                cuts.Add(Mathf.Clamp(h.Hi, from, to));
            }
        cuts.Sort();
        for (int i = 1; i < cuts.Count; i++)
        {
            float a0 = cuts[i - 1], a1 = cuts[i], mid = (a0 + a1) * 0.5f, y = y0;
            if (a1 - a0 < 1e-3f) continue;
            var over = new List<ChalkHole>();
            foreach (var h in holes)
                if (mid > h.Lo && mid < h.Hi && h.y < y1 && h.y + h.high > y0) over.Add(h);
            over.Sort((p, q) => p.y.CompareTo(q.y));
            foreach (var h in over)
            {
                if (h.y - y > 1e-3f) yield return (a0, a1, y, h.y);
                y = Mathf.Max(y, h.y + h.high);
            }
            if (y1 - y > 1e-3f) yield return (a0, a1, y, y1);
        }
    }

    public static void Wall(KitRecipe r, ChalkFace f, float from, float to, float y0, float y1, IReadOnlyList<ChalkHole> holes, ChalkDress dress, int seed, string lining = null, string look = null, float leaf = Leaf)
    {
        look ??= dress == ChalkDress.Flint ? Flint : White;
        r.Begin(KitPart.Wall, look);
        foreach (var (a0, a1, b0, b1) in Round(from, to, y0, y1, holes)) f.Box(r, look, a0, a1, b0, b1, -leaf, 0f);
        Dressed(r, f, from, to, y0, y1, holes, dress, seed);
        if (lining == null) return;
        bool was = r.Within;
        r.Within = true;
        r.Begin(KitPart.Wall, lining);
        foreach (var (a0, a1, b0, b1) in Round(from + Leaf, to - Leaf, Mathf.Max(y0, 0f), y1, holes)) f.Box(r, lining, a0, a1, b0, b1, -leaf - Lining, -leaf);
        r.Within = was;
    }

    public static void Dressed(KitRecipe r, ChalkFace f, float from, float to, float y0, float y1, IReadOnlyList<ChalkHole> holes, ChalkDress dress, int seed)
    {
        const float proud = 0.014f;
        float each = 0.42f;
        int across = Mathf.Max(2, Mathf.RoundToInt((to - from) / each)), up = Mathf.Max(1, Mathf.RoundToInt((y1 - y0) / each));
        float w = (to - from) / across, h = (y1 - y0) / up;
        switch (dress)
        {
            case ChalkDress.Chequer:
                for (int j = 0; j < up; j++)
                    for (int i = 0; i < across; i++)
                    {
                        if ((i + j) % 2 == 0) continue;
                        float a = from + i * w, b = y0 + j * h;
                        if (Clear(holes, a, a + w, b, b + h, 0.1f)) Patch(r, f, Flint, a + 0.015f, a + w - 0.015f, b + 0.015f, b + h - 0.015f, proud);
                    }
                break;
            case ChalkDress.Diaper:
                for (int j = 0; j < up; j++)
                    for (int i = 0; i < across; i++)
                    {
                        if (((i + j) % 6 + 6) % 6 != 0 && ((i - j) % 6 + 6) % 6 != 0) continue;
                        float a = from + i * w, b = y0 + j * h;
                        if (Clear(holes, a, a + w, b, b + h, 0.1f)) Patch(r, f, Flint, a + 0.03f, a + w - 0.03f, b + 0.03f, b + h - 0.03f, proud);
                    }
                break;
            case ChalkDress.Bands:
                for (int j = 1; j < up; j += 3)
                    foreach (var (a0, a1, b0, b1) in Round(from + 0.02f, to - 0.02f, y0 + j * h, y0 + (j + 1.15f) * h, holes)) Patch(r, f, Flint, a0, a1, b0, b1, proud);
                break;
            case ChalkDress.Flint:
                float q = 0.36f;
                int n = Mathf.Max(1, Mathf.RoundToInt((y1 - y0) / q));
                q = (y1 - y0) / n;
                for (int j = 0; j < n; j++)
                {
                    float l = j % 2 == 0 ? 0.62f : 0.36f, m = j % 2 == 0 ? 0.36f : 0.62f, b = y0 + j * q;
                    if (Clear(holes, from, from + l, b, b + q, 0f)) Patch(r, f, White, from - 0.002f, from + l, b + 0.01f, b + q - 0.01f, proud + 0.006f);
                    if (Clear(holes, to - m, to, b, b + q, 0f)) Patch(r, f, White, to - m, to + 0.002f, b + 0.01f, b + q - 0.01f, proud + 0.006f);
                }
                for (int k = 0; k < across * up / 5; k++)
                {
                    float a = Mathf.Lerp(from + 0.7f, to - 0.9f, U(seed, k, 8401)), b = Mathf.Lerp(y0, y1 - 0.2f, U(seed, k, 8402)), s = 0.12f + 0.12f * U(seed, k, 8403);
                    if (to - from > 1.8f && Clear(holes, a, a + s * 1.4f, b, b + s, 0.05f)) Patch(r, f, U(seed, k, 8404) < 0.5f ? Sarsen : OldLime, a, a + s * 1.4f, b, b + s, proud, GrownShown.Whole);
                }
                break;
        }
    }

    public static void Plinth(KitRecipe r, float x0, float z0, float x1, float z1, float foot, float top, int seed, ChalkHole? door = null)
    {
        r.Begin(KitPart.Footing, Sarsen);
        const float by = 0.09f;
        if (door is { } d)
        {
            r.Box(Sarsen, new Vector3(x0 - by, foot, z0 - by), new Vector3(d.Lo, top, z0 + 0.2f));
            r.Box(Sarsen, new Vector3(d.Hi, foot, z0 - by), new Vector3(x1 + by, top, z0 + 0.2f));
            r.Box(Sarsen, new Vector3(d.Lo, foot, z0 - by), new Vector3(d.Hi, -0.02f, z0 + 0.2f));
        }
        else r.Box(Sarsen, new Vector3(x0 - by, foot, z0 - by), new Vector3(x1 + by, top, z0 + 0.2f));
        r.Box(Sarsen, new Vector3(x0 - by, foot, z1 - 0.2f), new Vector3(x1 + by, top, z1 + by));
        foreach (float x in new[] { x0 - by, x1 - 0.2f }) r.Box(Sarsen, new Vector3(x, foot, z0 + 0.2f), new Vector3(x + 0.2f + by, top, z1 - 0.2f));
    }

    public static void Window(KitRecipe r, ChalkFace f, ChalkHole h, int seed, string shutter = null, bool lit = true, float leaf = Thick, bool sill = true)
    {
        const float bar = 0.07f;
        r.Begin(KitPart.Panel, Oak);
        f.Box(r, DarkOak, h.Lo - 0.06f, h.Hi + 0.06f, h.y + h.high - 0.02f, h.y + h.high + 0.13f, -leaf + 0.02f, 0.05f);
        if (sill) f.Box(r, Sarsen, h.Lo - 0.1f, h.Hi + 0.1f, h.y - 0.1f, h.y + 0.01f, -leaf + 0.02f, 0.1f);
        int panes = Mathf.Max(2, Mathf.RoundToInt(h.wide / 0.42f));
        for (int k = 1; k < panes; k++)
        {
            float a = Mathf.Lerp(h.Lo, h.Hi, (float)k / panes);
            f.Box(r, Oak, a - bar * 0.5f, a + bar * 0.5f, h.y, h.y + h.high, -0.17f, -0.1f);
        }
        if (h.high > 0.9f) f.Box(r, Oak, h.Lo, h.Hi, h.y + h.high * 0.58f, h.y + h.high * 0.58f + 0.05f, -0.165f, -0.105f);
        if (shutter != null)
            foreach (int s in new[] { -1, 1 })
            {
                float a = s < 0 ? h.Lo - 0.04f : h.Hi + 0.04f, b = a + s * h.wide * 0.48f;
                f.Box(r, shutter, Mathf.Min(a, b), Mathf.Max(a, b), h.y + 0.02f, h.y + h.high - 0.02f, 0.02f, 0.07f);
                f.Box(r, DarkOak, Mathf.Min(a, b) + 0.03f, Mathf.Max(a, b) - 0.03f, h.y + h.high * 0.72f, h.y + h.high * 0.72f + 0.08f, 0.07f, 0.09f);
            }
        if (!lit) return;
        var at = f.At(h.middle, h.y + h.high * 0.5f, -0.14f);
        r.Glow(SolidShape.Box, CityLooks.Glow, at, f.alongX ? new Vector3(h.wide, h.high, 0.02f) : new Vector3(0.02f, h.high, h.wide), Quaternion.identity);
    }

    public static void Doorway(KitRecipe r, ChalkFace f, ChalkHole h, string frame = White)
    {
        r.Begin(KitPart.Post, frame);
        foreach (int s in new[] { -1, 1 })
        {
            float a = s < 0 ? h.Lo - 0.2f : h.Hi;
            f.Box(r, frame, a, a + 0.2f, h.y, h.y + h.high, -0.05f, 0.06f);
        }
        f.Box(r, DarkOak, h.Lo - 0.3f, h.Hi + 0.3f, h.y + h.high, h.y + h.high + 0.2f, -0.08f, 0.1f);
        f.Box(r, Sarsen, h.Lo, h.Hi, h.y - 0.2f, h.y - 0.004f, -0.44f, 0f);
    }

    public readonly struct Eyebrow
    {
        public readonly float at, wide, high;
        public readonly int side;

        public Eyebrow(float at, int side, float wide, float high)
        {
            this.at = at;
            this.side = side;
            this.wide = wide;
            this.high = high;
        }
    }

    public sealed class Thatch
    {
        public bool alongZ = true;
        public float a0, a1, l0, l1, y, rise, over = 0.55f, before = 0.5f, after = 0.45f, thick = 0.36f, hipBefore = 0.35f, hipAfter = 0.35f, sag = 0.12f, age = 0.3f, hipRun = 0.75f;
        public readonly List<Eyebrow> brows = new();

        public float Mid => (a0 + a1) * 0.5f;
        public float Half => (a1 - a0) * 0.5f;
        float Slope => rise / Half;
        public float From => l0 - before;
        public float To => l1 + after;

        static float Least(float a, float b, float soft)
        {
            float k = Mathf.Clamp01(0.5f + 0.5f * (b - a) / soft);
            return Mathf.Lerp(b, a, k) - soft * k * (1f - k);
        }

        public float Under(float a, float l)
        {
            float d = Mathf.Abs(a - Mid), h = y + rise - Slope * (Mathf.Sqrt(d * d + 0.05f) - 0.05f);
            float lean = (Half + over - d) / (Half + over);
            if (d > Half - 0.3f) h += 0.10f * Mathf.Pow((d - Half + 0.3f) / (over + 0.3f), 2f) * Slope;
            if (hipBefore > 0f) h = Least(h, y + rise * (1f - hipBefore) + (l - From) * rise * hipBefore / hipRun, 0.5f);
            if (hipAfter > 0f) h = Least(h, y + rise * (1f - hipAfter) + (To - l) * rise * hipAfter / hipRun, 0.5f);
            float e = (l - From) / (To - From) * 2f - 1f;
            h -= sag * (1f - e * e) * Mathf.Clamp01(lean * 2f);
            foreach (var b in brows)
            {
                if (Mathf.Sign(a - Mid) != b.side) continue;
                float x = (l - b.at) / (b.wide * 0.75f), t = Mathf.Clamp01((d / (Half + over) - 0.5f) / 0.36f);
                h += b.high * Mathf.Exp(-x * x * x * x) * t * t * (3f - 2f * t);
            }
            return h;
        }

        public Vector3 At(float a, float l, float up) => alongZ ? new Vector3(a, Under(a, l) + up, l) : new Vector3(l, Under(a, l) + up, a);

        string Tone(int seed, int i, int j, int rows)
        {
            float down = Mathf.Abs(j * 2f / rows - 1f), pick = 0.7f * U(seed, i * 7 + (j * 2 < rows ? 1 : 0), 8411) + 0.3f * U(seed, i * 31 + j * 5, 8412) + (age - 0.35f) * 0.55f;
            bool course = (j * 2 < rows ? j : rows - 1 - j) % 4 == 3;
            if (course) pick += 0.22f;
            return pick < 0.5f ? Straw : pick < 0.86f + 0.1f * down ? CityLooks.HomeStraw : OldStraw;
        }

        public void Lay(KitRecipe r, int seed, bool inside = true, float every = 0.62f)
        {
            r.Begin(KitPart.Pitch, Straw);
            int n = Mathf.Max(4, Mathf.RoundToInt((To - From) / every)), m = 16;
            float reach = Half + over;
            float A(int j, float edge = 0f) => Mid + (reach + edge) * Across(j, m);
            float L(int i) => Mathf.Lerp(From, To, (float)i / n);
            float Fat(float a, float l) => thick * (1f + 0.12f * Mathf.Sin(l * 2.1f + a));
            void Lay(GrownShown shown, int cols, int rows)
            {
                var g = new Grown(r) { shown = shown };
                float AA(int j) => Mid + reach * Across(j, rows);
                float LL(int i) => Mathf.Lerp(From, To, (float)i / cols);
                g.Sheet(cols, rows, (i, j) => At(AA(j), LL(i), Fat(AA(j), LL(i)) * (1f + 0.55f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(Across(j, rows)) * 3f), 2f))), (i, j) => Tone(seed, i, j, rows), false, alongZ);
                g.Sheet(cols, rows / 2, (i, j) => At(AA(j * 2), LL(i), 0f), (_, _) => DeepStraw, false, !alongZ);
                foreach (int side in new[] { 0, rows })
                    g.Sheet(cols, 1, (i, j) => At(AA(side), LL(i), j == 0 ? 0f : Fat(AA(side), LL(i))), (i, _) => U(seed, i, 8413) < 0.5f ? OldStraw : DeepStraw, false, side == 0 == alongZ);
                foreach (int end in new[] { 0, cols })
                    g.Sheet(rows, 1, (i, j) => At(AA(i), LL(end), j == 0 ? 0f : Fat(AA(i), LL(end)) * (1f + 0.55f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Abs(Across(i, rows)) * 3f), 2f))), (i, _) => U(seed, i, 8414) < 0.5f ? OldStraw : DeepStraw, false, end == 0 != alongZ);
            }
            Lay(GrownShown.Whole, n, m);
            Lay(GrownShown.Plain, Mathf.Max(3, n / 3), 8);
            var ridge = new Grown(r) { shown = GrownShown.Whole };
            float from = From + (hipBefore > 0f ? hipRun * 0.75f : 0.05f), to = To - (hipAfter > 0f ? hipRun * 0.75f : 0.05f);
            int k = Mathf.Max(4, Mathf.RoundToInt((to - from) / 0.34f));
            foreach (int side in new[] { -1, 1 })
                ridge.Sheet(k, 2, (i, j) =>
                {
                    float l = Mathf.Lerp(from, to, (float)i / k), d = j == 0 ? 0f : j == 1 ? 0.34f : i % 2 == 0 ? 0.62f : 0.86f;
                    return At(Mid + side * d, l, Fat(Mid, l) * 1.45f + (j == 0 ? 0.1f : j == 1 ? 0.12f : 0.07f));
                }, (i, _) => i % 2 == 0 ? OldStraw : CityLooks.HomeStraw, false, side > 0 == alongZ);
            if (!inside) return;
            var g2 = new Grown(r) { shown = GrownShown.Whole, within = true };
            float in0 = l0 + 0.05f, in1 = l1 - 0.05f;
            g2.Sheet(Mathf.Max(3, n / 2), 8, (i, j) => At(Mid + (Half - 0.02f) * Across(j, 8), Mathf.Lerp(in0, in1, i / (float)Mathf.Max(3, n / 2)), -0.03f), (i, j) => (i + j) % 3 == 0 ? OldStraw : DeepStraw, false, alongZ);
        }

        static float Across(int j, int m)
        {
            float t = 2f * j / m - 1f;
            return Mathf.Sign(t) * Mathf.Pow(Mathf.Abs(t), 1.15f);
        }

        public void Rafters(KitRecipe r, float from, float to, float every, float low = 0f)
        {
            bool was = r.Within;
            r.Within = true;
            r.Begin(KitPart.Beam, Oak);
            int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / every));
            for (int i = 0; i <= n; i++)
            {
                float l = Mathf.Lerp(from, to, (float)i / n);
                foreach (int s in new[] { -1, 1 })
                {
                    float a = Mid + s * (Half - 0.12f), b = Mid + s * 0.06f;
                    var p = At(a, l, -0.14f);
                    var q = At(b, l, -0.2f);
                    if (q.y > low) Bar(r, DarkOak, p, q, 0.12f, SolidShape.Box);
                }
            }
            r.Within = was;
        }
    }

    public static void Gable(KitRecipe r, Thatch t, ChalkFace f, string look, IReadOnlyList<ChalkHole> holes = null, float leaf = Leaf, string lining = null, float down = 0f)
    {
        holes ??= Array.Empty<ChalkHole>();
        float at = f.plane - f.outward * leaf * 0.5f;
        r.Begin(KitPart.Wall, look);
        void Lay(string l, float in_, float out_)
        {
            const float step = 0.42f;
            for (float y = t.y - down; ; y += step)
            {
                float half = 0f;
                for (float h = t.Half; h > 0f; h -= 0.04f)
                    if (t.Under(t.Mid + h, at) >= y + step * 0.55f)
                    {
                        half = h;
                        break;
                    }
                if (half < 0.15f) break;
                half = Mathf.Min(half, t.Half);
                foreach (var (a0, a1, b0, b1) in Round(t.Mid - half, t.Mid + half, y, y + step + 0.005f, holes)) f.Box(r, l, a0, a1, b0, b1, in_, out_);
            }
        }
        Lay(look, -leaf, 0f);
        if (lining == null) return;
        bool was = r.Within;
        r.Within = true;
        Lay(lining, -leaf - 0.04f, -leaf);
        r.Within = was;
    }

    public static void Stack(KitRecipe r, Vector3 foot, float wide, float deep, float top, int seed, string look = White, float roof = float.NaN)
    {
        if (float.IsNaN(roof)) roof = foot.y + 0.02f;
        r.Begin(KitPart.Tower, look);
        r.Box(look, foot, new Vector3(foot.x + wide, roof, foot.z + deep));
        void Shaft(string l, float y0, float y1, float by)
        {
            Vector3 a = new(foot.x - by, y0, foot.z - by), b = new(foot.x + wide + by, y1, foot.z + deep + by);
            Quad(r, l, a, new(b.x, a.y, a.z), new(b.x, b.y, a.z), new(a.x, b.y, a.z), Vector3.back);
            Quad(r, l, new(a.x, a.y, b.z), new(b.x, a.y, b.z), b, new(a.x, b.y, b.z), Vector3.forward);
            Quad(r, l, a, new(a.x, a.y, b.z), new(a.x, b.y, b.z), new(a.x, b.y, a.z), Vector3.left);
            Quad(r, l, new(b.x, a.y, a.z), new(b.x, a.y, b.z), b, new(b.x, b.y, a.z), Vector3.right);
            Quad(r, l, new(a.x, b.y, a.z), new(b.x, b.y, a.z), b, new(a.x, b.y, b.z), Vector3.up);
        }
        Shaft(look, roof, top, 0f);
        Shaft(Flint, top - 1f, top - 0.66f, 0.03f);
        Shaft(Sarsen, top - 0.02f, top + 0.14f, 0.1f);
        foreach (float a in new[] { 0.28f, 0.72f })
        {
            var g = new Grown(r) { shown = GrownShown.Whole };
            g.Tube(new[] { new Vector3(foot.x + wide * a, top + 0.12f, foot.z + deep * 0.5f), new Vector3(foot.x + wide * a, top + 0.58f, foot.z + deep * 0.5f) }, _ => 0.15f, 8, (_, _) => CityLooks.Cob);
        }
    }

    public static Vector3 Lamp(KitRecipe r, Vector3 hook, float drop, float size = 1f)
    {
        r.Begin(KitPart.Panel, Iron);
        var at = hook + Vector3.down * drop;
        Bar(r, Iron, hook, at + Vector3.up * 0.16f * size, 0.025f);
        r.Add(SolidShape.Cone, Iron, at + Vector3.up * 0.2f * size, new Vector3(0.36f, 0.16f, 0.36f) * size, Quaternion.identity);
        r.Add(SolidShape.Round, White, at + Vector3.down * 0.16f * size, new Vector3(0.28f, 0.07f, 0.28f) * size, Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            float a = 1.571f * k + 0.785f;
            Bar(r, Iron, at + new Vector3(Mathf.Cos(a) * 0.12f, -0.14f, Mathf.Sin(a) * 0.12f) * size, at + new Vector3(Mathf.Cos(a) * 0.12f, 0.14f, Mathf.Sin(a) * 0.12f) * size, 0.022f, SolidShape.Box);
        }
        r.Glow(SolidShape.Round, CityLooks.Glow, at, new Vector3(0.2f, 0.24f, 0.2f) * size, Quaternion.identity);
        return at;
    }

    public static void Cloth(KitRecipe r, string look, Vector3 a, Vector3 b, float drop, int seed, float wind = 0.18f, int folds = 5, float sag = 0.12f)
    {
        var g = new Grown(r) { shown = GrownShown.Always };
        var along = b - a;
        var out_ = Vector3.Cross(Vector3.up, along).normalized;
        Vector3 P(int i, int j)
        {
            float s = (float)i / folds, t = j / 2f, p = 6.283f * U(seed, 1, 8421);
            return a + along * s + Vector3.down * (drop * t + sag * Mathf.Sin(Mathf.PI * s)) + out_ * (wind * t * (0.4f + Mathf.Sin(s * 7f + p + t * 1.7f)));
        }
        TwoSided(g, folds, 2, P, look);
    }

    public static void Sack(KitRecipe r, Vector3 at, float wide, float high, float deep, string look, float turn, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole, at = at, turn = Quaternion.Euler(0f, turn, 0f), within = r.Within };
        g.Sheet(8, 4, (i, j) =>
        {
            float a = 6.283f * i / 8f + 0.39f, t = j / 4f, s = j == 0 ? 0.72f : j == 4 ? 0.05f : 1f + 0.08f * Mathf.Sin(3f * a + seed);
            return new Vector3(Mathf.Cos(a) * wide * 0.62f * s, high * (j == 4 ? 1f : t * 1.12f), Mathf.Sin(a) * deep * 0.62f * s);
        }, (_, _) => look, true);
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Box, look, at + Vector3.up * high * 0.42f, new Vector3(wide * 0.8f, high * 0.8f, deep * 0.8f), Quaternion.Euler(0f, turn, 0f));
    }

    public static void Barrel(KitRecipe r, Vector3 foot, float wide, float high, string look = Oak)
    {
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * high * 0.5f, new Vector3(wide * 0.86f, high, wide * 0.86f), Quaternion.identity);
        r.Add(SolidShape.Round, look, foot + Vector3.up * high * 0.5f, new Vector3(wide, high * 0.5f, wide), Quaternion.identity);
        foreach (float t in new[] { 0.2f, 0.8f }) r.Add(SolidShape.Round, Iron, foot + Vector3.up * high * t, new Vector3(wide * 0.97f, high * 0.06f, wide * 0.97f), Quaternion.identity);
    }

    public static void Basket(KitRecipe r, Vector3 foot, float wide, float high, string full = null)
    {
        r.Handled(wide < HandWords.CarriedMost ? HandWords.Basket : null, () =>
        {
            r.Begin(KitPart.Tub, Ash);
            r.Add(SolidShape.Round, Ash, foot + Vector3.up * high * 0.5f, new Vector3(wide, high, wide), Quaternion.identity);
            r.Add(SolidShape.Round, DarkOak, foot + Vector3.up * high * 0.93f, new Vector3(wide * 1.07f, high * 0.14f, wide * 1.07f), Quaternion.identity);
            if (full != null) r.Add(SolidShape.Dome, full, foot + Vector3.up * high * 1.08f, new Vector3(wide * 0.92f, high * 0.4f, wide * 0.92f), Quaternion.identity);
        });
    }

    public static void TwoSided(Grown g, int across, int along, Func<int, int, Vector3> point, string look, float thick = 0.04f)
    {
        int i = across / 2, j = along / 2;
        var u = point(Mathf.Min(across, i + 1), j) - point(Mathf.Max(0, i - 1), j);
        var v = point(i, Mathf.Min(along, j + 1)) - point(i, Mathf.Max(0, j - 1));
        var back = Vector3.Cross(v, u).normalized * -thick;
        g.Sheet(across, along, point, (_, _) => look);
        g.Sheet(across, along, (p, q) => point(p, q) + back, (_, _) => look, false, true);
    }

    public static void Bush(KitRecipe r, Vector3 at, Vector3 size, int seed, bool flowers = false)
    {
        const int around = 7, up = 3;
        new Grown(r).Sheet(around, up, (i, j) =>
        {
            float a = 6.2832f * i / around, t = j / (float)up, ring = j == up ? 0.05f : Mathf.Cos(t * 1.4f - 0.2f) * (0.72f + 0.16f * U(seed, i * 5 + j, 8431));
            return at + new Vector3(Mathf.Cos(a) * ring * size.x * 0.5f, Mathf.Sin(t * 1.5f) * size.y * 0.78f, Mathf.Sin(a) * ring * size.z * 0.5f);
        }, (_, _) => CityLooks.LeafDeep, true);
        int leaves = Mathf.Clamp(Mathf.RoundToInt(80f * size.x * (size.y + size.z)), 40, 190);
        for (int k = 0; k < leaves; k++)
        {
            float a = 6.2832f * U(seed, k, 8433), t = U(seed, k, 8434), ring = Mathf.Cos(t * 1.4f - 0.15f), big = 0.06f + 0.07f * U(seed, k, 8435);
            var way = new Vector3(Mathf.Cos(a) * ring, Mathf.Sin(t * 1.5f), Mathf.Sin(a) * ring);
            Vector3 p = at + new Vector3(way.x * size.x * 0.5f, way.y * size.y * 0.93f, way.z * size.z * 0.5f), n = (way + new Vector3(U(seed, k, 8436) - 0.5f, U(seed, k, 8437) * 0.6f, U(seed, k, 8438) - 0.5f) * 0.9f).normalized;
            var u = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var v = Vector3.Cross(n, u);
            float spin = 6.2832f * U(seed, k, 8439);
            Vector3 e = u * Mathf.Cos(spin) + v * Mathf.Sin(spin), f = Vector3.Cross(n, e);
            bool bloom = flowers && k % 5 == 0;
            Quad(r, bloom ? k % 2 == 0 ? Linen : PaleBlue : k % 3 == 0 ? CityLooks.LeafDeep : CityLooks.Leaf, p - e * big, p + f * big * 0.6f, p + e * big, p - f * big * 0.6f, n, GrownShown.Whole);
        }
    }

    public static float Flight(KitRecipe r, Vector3 foot, Vector3 head, float wide, string tread = Oak, string side = DarkOak, bool solid = false, float thick = 0.06f)
    {
        r.Begin(KitPart.Stair, tread);
        float rise = head.y - foot.y;
        int n = Mathf.Max(2, Mathf.CeilToInt(rise / 0.205f));
        var run = new Vector3(head.x - foot.x, 0f, head.z - foot.z);
        var way = run.normalized;
        var across = new Vector3(way.z, 0f, -way.x);
        float each = run.magnitude / n;
        for (int k = 0; k < n; k++)
        {
            float y = foot.y + rise * (k + 1f) / n;
            var at = foot + way * (each * (k + 0.5f));
            float low = solid ? foot.y - 0.3f : y - thick;
            r.Add(SolidShape.Box, tread, new Vector3(at.x, (y + low) * 0.5f, at.z), new Vector3(wide, y - low, each + 0.03f), Quaternion.LookRotation(way, Vector3.up));
        }
        if (side != null)
            foreach (float s in new[] { -0.5f, 0.5f }) Slat(r, side, foot + across * (wide * s) + Vector3.up * 0.02f, head + across * (wide * s) + Vector3.down * 0.12f, 0.06f, 0.24f, across);
        r.Begin(KitPart.Beam, tread);
        return each;
    }

    public static void Rail(KitRecipe r, Vector3 a, Vector3 b, float high = 0.95f, string look = Oak, float every = 0.9f, bool balusters = true)
    {
        r.Begin(KitPart.Screen, look);
        float l = (b - a).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(l / every));
        for (int k = 0; k <= n; k++)
        {
            var p = Vector3.Lerp(a, b, (float)k / n);
            Bar(r, look, p, p + Vector3.up * high, k == 0 || k == n ? 0.1f : 0.06f, SolidShape.Box);
        }
        Bar(r, look, a + Vector3.up * high, b + Vector3.up * high, 0.09f, SolidShape.Box);
        if (balusters) Bar(r, look, a + Vector3.up * high * 0.5f, b + Vector3.up * high * 0.5f, 0.05f, SolidShape.Box);
    }

    public static void Hung(KitRecipe r, string look, ChalkHole door, float face, float leaf = Thick) => TimberParts.Hang(r, look, door.middle, face + leaf + 0.012f + TimberParts.LeafThick, door.wide, door.high, door.y, face, 1, door.wide > 1.5f);
}
