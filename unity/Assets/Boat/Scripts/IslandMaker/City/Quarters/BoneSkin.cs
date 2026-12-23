using System;
using System.Collections.Generic;
using UnityEngine;

// The grown shapes the bone town is made of (docs/design/studies/city-from-ground/quarters/bone/), each drawn whole and again far plainer for the distance: a whale's rib along a line, thick and mossed at its foot; a vertebra laid flat in a street with its two wings; a house's shell, the pointed barrel its ribs make, its face leaning out over the lane, thatched in ragged courses of kelp with turf on its back; a hide or an old sail strung overhead; a wall of whole vertebrae; a stair with its sides and treads; a pane of stretched gut and a whale-oil lamp, both lit after dark.
public readonly struct BoneShell
{
    public readonly float half, high, front, back, jut, leanFrom;

    public BoneShell(float half, float high, float front, float back, float jut, float leanFrom = 2f)
    {
        this.half = half;
        this.high = high;
        this.front = front;
        this.back = back;
        this.jut = jut;
        this.leanFrom = leanFrom;
    }

    public float HalfAt(float y) => y >= high ? 0f : half * Mathf.Pow(1f - Mathf.Pow(Mathf.Max(0f, y) / high, 2.2f), 0.72f);

    public float HighAt(float x)
    {
        float s = Mathf.Abs(x) / half;
        return s >= 1f ? 0f : high * Mathf.Pow(1f - Mathf.Pow(s, 1f / 0.72f), 1f / 2.2f);
    }

    public Vector2 At(float t)
    {
        float y = high * Mathf.Sin(Mathf.PI * 0.5f * t);
        return new Vector2(HalfAt(y), y);
    }

    public Vector2 Out(float t)
    {
        Vector2 a = At(Mathf.Max(0f, t - 0.02f)), b = At(Mathf.Min(1f, t + 0.02f)), d = b - a;
        return new Vector2(d.y, -d.x).normalized;
    }

    public float Face(float y)
    {
        float s = Mathf.Clamp01((y - leanFrom) / Mathf.Max(0.1f, high - leanFrom));
        return front - jut * Mathf.Pow(s, 1.25f);
    }

    public BoneShell In(float by) => new(half - by, high - by, front + by, back - by, jut, leanFrom);
}

public static class BoneSkin
{
    public const string Ivory = CityLooks.BoneIvory, Honey = CityLooks.BoneHoney, Grey = CityLooks.BoneGrey, Moss = CityLooks.BoneMoss, Ochre = CityLooks.Ochre, Hide = CityLooks.BoneHide, DarkHide = CityLooks.DarkHide, PaleHide = CityLooks.PaleHide, Turf = CityLooks.BoneTurf, Kelp = CityLooks.KelpThatch, DarkKelp = CityLooks.DarkKelp;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static float Between(float a, float b, float u) => a + (b - a) * u;

    static Grown Of(KitRecipe r, GrownShown shown, bool within = false) => new(r) { shown = shown, within = within };

    public static Vector3 On(IReadOnlyList<Vector3> line, float t)
    {
        float at = Mathf.Clamp01(t) * (line.Count - 1);
        int i = Mathf.Min((int)at, line.Count - 2);
        float u = at - i;
        Vector3 a = line[Mathf.Max(0, i - 1)], b = line[i], c = line[i + 1], d = line[Mathf.Min(line.Count - 1, i + 2)];
        return 0.5f * (2f * b + (c - a) * u + (2f * a - 5f * b + 4f * c - d) * (u * u) + (3f * b - a - 3f * c + d) * (u * u * u));
    }

    public static string BoneOf(int seed, float worn = 0.3f)
    {
        float u = U(seed, 1, 8801);
        return u < worn ? Grey : u < worn + 0.22f ? Honey : Ivory;
    }

    public static void Rib(KitRecipe r, IReadOnlyList<Vector3> line, float from, float to, int seed, string look = null, float mossed = 0f, int sides = 7, int steps = 0, bool within = false, bool far = true)
    {
        look ??= BoneOf(seed);
        if (steps == 0) steps = Mathf.Max(3, (line.Count - 1) * 2);
        if (from > 0.45f)
        {
            sides += 3;
            steps = steps * 3 / 2;
        }
        float Round(float t) => Mathf.Lerp(from, to, Mathf.Pow(t, 0.85f)) * (1f + 0.22f * Mathf.Clamp01(1f - t * 9f));
        List<Vector3> Path(int n)
        {
            var p = new List<Vector3>();
            for (int i = 0; i <= n; i++) p.Add(On(line, i / (float)n));
            return p;
        }
        Of(r, GrownShown.Whole, within).Tube(Path(steps), Round, sides, (i, j) => j / (float)(steps + 2) < mossed * (0.55f + 0.5f * U(seed, i, 8803)) ? Moss : j / (float)(steps + 2) < mossed * (0.95f + 0.4f * U(seed, i, 8804)) ? Grey : look);
        if (!far || from < 0.075f) return;
        int few = Mathf.Clamp((line.Count + 1) / 2 + (from > 0.3f ? 2 : 0), 2, 6);
        Of(r, GrownShown.Plain, within).Tube(Path(few), Round, from > 0.3f ? 5 : 3, (_, j) => j == 1 && mossed > 0.1f ? Moss : look, null, false);
    }

    public static void Rod(KitRecipe r, string look, Vector3 a, Vector3 b, float thick, float tip = 0f, bool within = false) => Rib(r, new[] { a, b }, thick, tip > 0f ? tip : thick * 0.8f, 1, look, 0f, 5, 1, within, thick >= 0.075f);

    public static void Paver(KitRecipe r, Vector3 at, float turn, float along, float wide, float wings, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        string look = U(seed, 3, 8811) < 0.3f ? Grey : U(seed, 4, 8811) < 0.3f ? Honey : Ivory, side = U(seed, 5, 8811) < 0.55f ? Moss : Grey;
        var g = Of(r, GrownShown.Whole);
        const int n = 10;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * (i + 0.5f) / n, c = Mathf.Cos(a), s = Mathf.Sin(a);
            float x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.62f) * wide * 0.5f, z = Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 0.62f) * along * 0.5f, k = j == 0 ? 1.03f : j == 1 ? 1f : j == 2 ? 0.9f : j == 3 ? 0.5f : 0f, y = j == 0 ? -0.2f : j == 1 ? 0.0f : j == 2 ? 0.05f : j == 3 ? 0.035f : 0.03f;
            return at + by * new Vector3(x * k, y, z * k);
        }
        g.Sheet(n, 4, P, (_, j) => j == 0 ? side : look, true);
        Of(r, GrownShown.Plain).Sheet(4, 1, (i, j) => at + by * new Vector3((i is 0 or 3 ? -0.5f : 0.5f) * wide * (j == 0 ? 1f : 0f), 0.04f, (i < 2 ? -0.5f : 0.5f) * along * (j == 0 ? 0.95f : 0f)), (_, _) => look, true);
        if (wings <= 0.15f) return;
        foreach (float e in new[] { -1f, 1f })
        {
            float back = (U(seed, 6, 8813) - 0.5f) * 0.2f, end = wings * (0.8f + 0.3f * U(seed, e < 0f ? 7 : 8, 8813));
            g.Sheet(4, 3, (i, j) =>
            {
                float t = j / 3f, half = along * Mathf.Lerp(0.3f, 0.17f, t) * (i is 0 or 3 ? 1f : -1f);
                bool top = i < 2;
                return at + by * new Vector3(e * (wide * 0.44f + end * t), top ? Mathf.Lerp(0.045f, 0.015f, t) : -0.12f, back * t + (i is 0 or 3 ? half : half));
            }, (_, _) => U(seed, 9, 8813) < 0.35f ? Moss : Grey, true, e < 0f);
        }
    }

    public static void Drum(KitRecipe r, Vector3 foot, float wide, float high, int seed, string look = null, bool within = false, float waist = 0.8f)
    {
        look ??= BoneOf(seed, 0.35f);
        float turn = 6.28f * U(seed, 2, 8815);
        bool big = wide > 0.75f;
        var g = Of(r, big ? GrownShown.Whole : GrownShown.Always, within);
        float[] ys = { 0f, 0.16f, 0.5f, 0.84f, 1f, 1f }, ws = { 0.95f, 1f, waist, 1f, 0.94f, 0f };
        if (!within && !big) g = Of(r, GrownShown.Whole);
        g.Sheet(9, 5, (i, j) =>
        {
            float a = turn + 2f * Mathf.PI * i / 9f, k = wide * 0.5f * ws[j] * (1f + 0.06f * KitNoise.Hash(seed, i, 8817));
            return foot + new Vector3(Mathf.Cos(a) * k, high * ys[j], Mathf.Sin(a) * k);
        }, (_, _) => look, true);
        if (big) Of(r, GrownShown.Plain, within).Sheet(5, 2, (i, j) => foot + new Vector3(Mathf.Cos(turn + 1.2566f * i) * wide * (j == 2 ? 0f : 0.46f), high * (j > 0 ? 1f : 0f), Mathf.Sin(turn + 1.2566f * i) * wide * (j == 2 ? 0f : 0.46f)), (_, _) => look, true);
    }

    public static void Wall(KitRecipe r, Vector3 a, Vector3 b, float foot, float top, int seed, float bone = 0.44f, float thick = 0.42f, bool bothSides = false)
    {
        var d = new Vector3(b.x - a.x, 0f, b.z - a.z);
        float length = d.magnitude;
        if (length < 0.2f || top - foot < 0.15f) return;
        d /= length;
        var turn = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up), Vector3.up);
        var mid = new Vector3((a.x + b.x) * 0.5f, (foot + top) * 0.5f, (a.z + b.z) * 0.5f);
        BoneParts.Slab(r, DarkHide, mid, new Vector3(length, top - foot - 0.06f, thick * 0.7f), turn, KitPart.Wall);
        int rows = Mathf.Max(1, Mathf.RoundToInt((top - foot) / (bone * 0.86f)));
        var g = Of(r, GrownShown.Whole);
        for (int j = 0; j < rows; j++)
        {
            int each = Mathf.Max(1, Mathf.RoundToInt(length / (bone * 0.96f))), n = Mathf.Max(1, each - j % 2);
            float first = n < each ? 1f : 0.5f;
            for (int i = 0; i < n; i++)
            {
                int k = seed + j * 131 + i;
                if (j == rows - 1 && U(k, 3, 8823) < 0.06f) continue;
                float size = bone * (0.47f + 0.07f * U(k, 4, 8823));
                var at = new Vector3(a.x, foot + (j + 0.5f) * (top - foot) / rows, a.z) + d * (length * (i + first) / each);
                foreach (float s in bothSides ? new[] { 1f, -1f } : new[] { 1f })
                {
                    var out_ = turn * Vector3.forward * s;
                    string look = U(k, 5, 8823) < (j == 0 ? 0.4f : 0.08f) ? Moss : BoneOf(k, 0.34f);
                    g.Sheet(8, 3, (u, v) =>
                    {
                        float ang = 2f * Mathf.PI * u / 8f, w = size * (v == 0 ? 0.96f : v == 1 ? 1f : v == 2 ? 0.72f : 0f), o = thick * (v == 0 ? 0.3f : v == 1 ? 0.5f : v == 2 ? 0.5f : 0.42f);
                        return at + d * (Mathf.Cos(ang) * w) + Vector3.up * (Mathf.Sin(ang) * w) + out_ * o;
                    }, (_, _) => look, true, s > 0f);
                }
            }
        }
    }

    public static void Sail(KitRecipe r, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, string look, string under, int seed, string patch = null, bool shade = true)
    {
        Vector3 P(float u, float v)
        {
            var p = Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v);
            float belly = 4f * (u * (1f - u) * 0.75f + v * (1f - v) * 0.25f), pull = 0.1f * Mathf.Sin(Mathf.PI * u) * (v - 0.5f);
            return p + Vector3.down * (sag * belly + 0.05f * Mathf.Sin(u * 11f + seed + v * 5f)) - (d - a) * pull;
        }
        int pi = 1 + (int)(4f * U(seed, 1, 8831)), pj = 1 + (int)(2f * U(seed, 2, 8831));
        var g = Of(r, GrownShown.Whole);
        string Look(int i, int j) => patch != null && i >= pi && i < pi + 2 && j >= pj && j < pj + 2 ? patch : look;
        g.Sheet(8, 5, (i, j) => P(i / 8f, j / 5f), Look);
        g.Sheet(8, 5, (i, j) => P(i / 8f, j / 5f) + Vector3.down * 0.07f, (i, j) => Look(i, j) == look ? under : patch, false, true);
        var f = Of(r, GrownShown.Plain);
        f.Sheet(3, 1, (i, j) => P(i / 3f, j), (_, _) => look);
        f.Sheet(3, 1, (i, j) => P(i / 3f, j), (_, _) => under, false, true);
        if (shade) r.canopies.Add(new KitCanopy(P(0.5f, 0.5f), 0.5f * Mathf.Min((b - a).magnitude + 0.5f, (d - a).magnitude + 0.8f)));
    }

    public static void Pane(KitRecipe r, Vector3 at, Quaternion turn, float wide, float high, int seed, bool lit = true, bool ribbed = true)
    {
        var g = Of(r, GrownShown.Always);
        foreach (bool back in new[] { false, true })
            g.Sheet(2, 2, (i, j) => at + turn * new Vector3((i - 1f) * wide * 0.5f, (j - 1f) * high * 0.5f, back ? 0.012f : -0.012f - (i == 1 && j == 1 ? 0.03f : 0f)), (_, _) => CityLooks.GutPane, false, back);
        if (lit) r.Glow(SolidShape.Round, CityLooks.GutPane, at + turn * new Vector3(0.05f, 0.05f, 0f), Vector3.one * Mathf.Min(wide, high), turn);
        foreach (float s in new[] { -1f, 1f })
            Rib(r, new[] { at + turn * new Vector3(s * (wide * 0.5f + 0.05f), -high * 0.5f - 0.12f, -0.05f), at + turn * new Vector3(s * (wide * 0.5f + 0.09f), 0f, -0.06f), at + turn * new Vector3(s * wide * 0.32f, high * 0.5f + 0.16f, -0.05f) }, 0.055f, 0.035f, seed, Ivory, 0f, 5, 4, false, false);
        Rod(r, Ivory, at + turn * new Vector3(-wide * 0.5f - 0.14f, -high * 0.5f - 0.05f, -0.07f), at + turn * new Vector3(wide * 0.5f + 0.14f, -high * 0.5f - 0.05f, -0.07f), 0.05f);
        if (!ribbed) return;
        Rod(r, DarkHide, at + turn * new Vector3(0f, -high * 0.5f, -0.05f), at + turn * new Vector3(0f, high * 0.5f, -0.05f), 0.02f);
        Rod(r, DarkHide, at + turn * new Vector3(-wide * 0.5f, 0.02f, -0.05f), at + turn * new Vector3(wide * 0.5f, 0.02f, -0.05f), 0.02f);
    }

    public static void Fish(KitRecipe r, Vector3 hang, float size, float turn, int seed)
    {
        var by = Quaternion.Euler(0f, turn + 20f * KitNoise.Hash(seed, 1, 8885), 0f);
        float[] wide = { 0.05f, 0.13f, 0.17f, 0.14f, 0.06f, 0.16f }, down = { 0f, 0.14f, 0.38f, 0.64f, 0.86f, 1f };
        foreach (bool back in new[] { false, true })
            Of(r, GrownShown.Whole).Sheet(2, 5, (i, j) => hang + by * new Vector3((i - 1f) * wide[j] * size, -down[j] * size, i == 1 && j is > 0 and < 5 ? (back ? 0.045f : -0.02f) * size : 0f), (_, j) => j == 4 ? CityLooks.Slate : j == 0 ? Honey : BoneParts.SplitFish, false, back);
    }

    public static void Blade(KitRecipe r, Vector3 at, Quaternion turn, float wide, float high, string look)
    {
        foreach (bool back in new[] { false, true })
            Of(r, back ? GrownShown.Whole : GrownShown.Always).Sheet(8, 2, (i, j) =>
            {
                float u = i / 4f - 1f, arc = Mathf.Sqrt(Mathf.Max(0f, 1f - 0.8f * u * u)), v = j / 2f;
                return at + turn * new Vector3(u * wide * 0.5f * Mathf.Lerp(0.9f, 1f, v), high * arc * v - 0.05f * (1f - arc), (back ? 0.05f : 0f) - 0.07f * v * v - (i == 4 && !back ? 0.05f : 0f));
            }, (_, _) => look, false, back);
        Rib(r, new[] { at + turn * new Vector3(-wide * 0.52f, -0.04f, -0.02f), at + turn * new Vector3(0f, 0.02f, -0.05f), at + turn * new Vector3(wide * 0.52f, -0.04f, -0.02f) }, 0.055f, 0.05f, 3, Ivory, 0f, 6, 5, false, false);
    }

    public static void Inside(KitRecipe r, Vector3 at, Quaternion turn, float wide, float high)
    {
        Of(r, GrownShown.Whole, true).Sheet(1, 1, (i, j) => at + turn * new Vector3((i - 0.5f) * wide, (j - 0.5f) * high, 0f), (_, _) => CityLooks.GutPane, false, true);
        foreach (float s in new[] { -1f, 1f })
        {
            Rod(r, Ivory, at + turn * new Vector3(s * wide * 0.55f, -high * 0.6f, 0.03f), at + turn * new Vector3(s * wide * 0.5f, high * 0.62f, 0.03f), 0.05f, 0.04f, true);
            Rod(r, Ivory, at + turn * new Vector3(-wide * 0.62f, s * high * 0.54f, 0.04f), at + turn * new Vector3(wide * 0.62f, s * high * 0.54f, 0.04f), 0.045f, 0.04f, true);
        }
        Rod(r, DarkHide, at + turn * new Vector3(0f, -high * 0.5f, 0.02f), at + turn * new Vector3(0f, high * 0.5f, 0.02f), 0.02f, 0.02f, true);
        Rod(r, DarkHide, at + turn * new Vector3(-wide * 0.5f, 0f, 0.02f), at + turn * new Vector3(wide * 0.5f, 0f, 0.02f), 0.02f, 0.02f, true);
    }

    public static void Lamp(KitRecipe r, Vector3 from, float drop, int seed, float size = 1f, bool within = false, float glow = 0.5f)
    {
        var at = from - Vector3.up * drop;
        bool was = r.Within;
        r.Within = within;
        if (drop > 0.05f)
        {
            r.Begin(KitPart.Lashing, CityLooks.Rope);
            r.Add(SolidShape.Box, CityLooks.Rope, from - Vector3.up * (drop * 0.5f), new Vector3(0.018f, drop, 0.018f), Quaternion.identity);
        }
        var g = Of(r, GrownShown.Always, within);
        float[] ws = { 0f, 0.07f, 0.11f, 0.17f, 0.16f, 0.1f }, ys = { -0.13f, -0.13f, -0.06f, -0.03f, 0.035f, 0.02f };
        g.Sheet(8, 5, (i, j) => at + new Vector3(Mathf.Cos(0.7854f * i) * ws[j], ys[j], Mathf.Sin(0.7854f * i) * ws[j]) * size, (_, j) => j == 4 ? CityLooks.Soot : j == 2 ? Grey : Honey, true);
        Tongue(g, at + Vector3.up * (0.01f * size), 0.15f * size, 0.27f * size, seed, CityLooks.OilFlame);
        r.Within = was;
        if (glow > 0.15f) r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, at + Vector3.up * (0.12f * size), Vector3.one * (glow * size), Quaternion.identity);
        r.Glow(SolidShape.Dome, CityLooks.Glow, at + Vector3.up * (0.12f * size), new Vector3(0.2f, 0.25f, 0.2f) * size, Quaternion.identity);
    }

    public static void Tongue(Grown g, Vector3 at, float wide, float high, int seed, string look)
    {
        float lean = 0.12f * KitNoise.Hash(seed, 4, 8839);
        g.Sheet(7, 6, (i, j) =>
        {
            float a = 0.8976f * i, v = j / 6f, w = wide * 0.5f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Min(1f, v * 0.96f + 0.04f), 0.62f))), 0.9f) * (1f + 0.12f * Mathf.Sin(a * 2f + v * 4f + seed));
            return at + new Vector3(Mathf.Cos(a) * w + lean * high * v * v, high * v, Mathf.Sin(a) * w);
        }, (_, _) => look, true);
    }

    public static string KelpOf(int seed, int k, bool poor)
    {
        float u = 0.6f * U(seed, k, 8841) + 0.4f * U(seed, k / 2, 8842);
        return u < (poor ? 0.32f : 0.2f) ? CityLooks.OldThatch : u > 0.6f ? DarkKelp : Kelp;
    }

    public static void Thatch(KitRecipe r, BoneShell s, float mid, int seed, float turfFrom, bool poor, Func<int, float, float, bool> open = null)
    {
        int courses = Mathf.Max(7, Mathf.RoundToInt(s.high * 2f)), across = Mathf.Max(10, Mathf.RoundToInt((s.back - s.front) / 0.24f));
        var g = Of(r, GrownShown.Whole);
        float Z(float y, float u) => Mathf.Lerp(s.Face(y) - 0.16f, s.back + 0.1f, u);
        Vector3 Pt(int side, float t, float u, float off)
        {
            Vector2 p = s.At(t), o = s.Out(t);
            return new Vector3(mid + side * (p.x + o.x * off), p.y + o.y * off, Z(p.y, u));
        }
        foreach (int side in new[] { -1, 1 })
        {
            for (int c = 0; c < courses; c++)
            {
                float t0 = c / (float)courses, t1 = (c + 1f) / courses;
                int row = c;
                Vector3 P(int i, int j)
                {
                    float u = i / (float)across, rag = c == 0 ? 0f : (0.15f + 1.15f * U(seed + side * 57, row * 41 + i, 8843) * U(seed, row * 43 + i, 8844)) / courses, t = j == 0 ? t0 - rag : Mathf.Lerp(t0, t1 + 0.02f, j / 2f);
                    return Pt(side, Mathf.Clamp01(t), u, j == 0 ? 0.15f + 0.07f * U(seed, row * 37 + i, 8845) : j == 1 ? 0.13f + 0.03f * U(seed, row * 39 + i, 8846) : 0.04f);
                }
                g.Sheet(across, 2, P, (i, _) => t0 >= turfFrom - 0.12f * U(seed, row * 7 + i / 2, 8847) ? Turf : KelpOf(seed + side, row * 29 + i, poor), false, side < 0, open == null ? null : (i, _) => open(side, s.At(t0).y, Z(s.At(t0).y, (i + 0.5f) / across)));
            }
            Of(r, GrownShown.Plain).Sheet(1, 5, (i, j) => Pt(side, j / 5f, i, 0.12f), (_, j) => (j + 0.5f) / 5f >= turfFrom ? Turf : Kelp, false, side < 0);
        }
        r.Begin(KitPart.Panel, Kelp);
        int fronds = Mathf.RoundToInt((s.back - s.front) * s.high * 6f);
        for (int i = 0; i < fronds; i++)
        {
            int side = i % 2 == 0 ? 1 : -1;
            float t = Mathf.Lerp(0.12f, Mathf.Min(0.95f, turfFrom + 0.05f), U(seed, i, 8871)), u = U(seed, i, 8873), long_ = 0.35f + 0.5f * U(seed, i, 8875);
            Vector3 high = Pt(side, t, u, 0.09f), low = Pt(side, Mathf.Max(0.01f, t - long_ / (s.high * 1.45f)), Mathf.Clamp01(u + 0.03f * KitNoise.Hash(seed, i, 8877)), 0.23f), d = high - low;
            if (open != null && open(side, low.y, low.z)) continue;
            r.near.Add(new KitSolid(SolidShape.Pyramid, KelpOf(seed + 5, i * 3, poor), r.parts.Count - 1, (high + low) * 0.5f, new Vector3(0.05f, d.magnitude, 0.09f + 0.08f * U(seed, i, 8879)), Quaternion.FromToRotation(Vector3.up, -d.normalized), 6));
        }
        g.Sheet(across, 4, (i, j) =>
        {
            float u = i / (float)across, a = Mathf.PI * j / 4f, w = 0.24f + 0.05f * U(seed, i, 8849);
            return new Vector3(mid + Mathf.Cos(a) * w, s.high + 0.02f + Mathf.Sin(a) * (0.17f + 0.07f * U(seed, i, 8851)), Z(s.high, u));
        }, (_, _) => turfFrom < 1f ? Turf : DarkKelp, false, true);
        if (turfFrom >= 1f) return;
        r.Begin(KitPart.Panel, Turf);
        int blades = Mathf.RoundToInt((s.back - s.front) * 7f);
        for (int i = 0; i < blades; i++)
        {
            float t = Mathf.Lerp(turfFrom, 1f, Mathf.Pow(U(seed, i, 8853), 0.6f)), tall = 0.16f + 0.2f * U(seed, i, 8855);
            var at = Pt(i % 2 == 0 ? 1 : -1, t, U(seed, i, 8857), 0.14f);
            r.near.Add(new KitSolid(SolidShape.Pyramid, i % 3 == 0 ? BoneParts.Rye : Turf, r.parts.Count - 1, at + Vector3.up * (tall * 0.45f), new Vector3(0.05f, tall, 0.03f), Quaternion.Euler(18f * KitNoise.Hash(seed, i, 8859), 77f * i, 18f * KitNoise.Hash(seed, i, 8861)), 6));
        }
    }

    public static void Lining(KitRecipe r, BoneShell s, float mid, string low, string high, bool closed = true)
    {
        var i_ = s.In(0.13f);
        var g = Of(r, GrownShown.Whole, true);
        int along = Mathf.Max(3, Mathf.RoundToInt((s.back - s.front) / 0.9f));
        const int up = 9;
        foreach (int side in new[] { -1, 1 })
            g.Sheet(along, up, (i, j) =>
            {
                var p = i_.At(j / (float)up);
                return new Vector3(mid + side * p.x, p.y, Mathf.Lerp(i_.Face(p.y) + 0.02f, i_.back, i / (float)along));
            }, (_, j) => j < 4 ? low : high, false, side > 0);
        if (!closed) return;
        Of(r, GrownShown.Whole, true).Sheet(8, up, (i, j) =>
        {
            float y = i_.At(j / (float)up).y;
            return new Vector3(mid + i_.HalfAt(y) * (i / 4f - 1f), y, i_.back);
        }, (_, _) => low);
    }

    public static void End(KitRecipe r, BoneShell s, float mid, float z, string look, bool ahead)
    {
        Vector3 P(int i, int j, int across, int up)
        {
            float y = s.At(j / (float)up).y;
            return new Vector3(mid + s.HalfAt(y) * (2f * i / across - 1f), y, z);
        }
        Of(r, GrownShown.Whole).Sheet(8, 8, (i, j) => P(i, j, 8, 8) + Vector3.forward * (0.12f * KitNoise.Hash(i + 9 * j, (int)(mid * 13f), 8881)), (i, j) => U(i * 7 + j, (int)(mid * 9f), 8883) < 0.35f ? CityLooks.OldThatch : look, false, !ahead);
        Of(r, GrownShown.Plain).Sheet(2, 4, (i, j) => P(i, j, 2, 4), (_, _) => look, false, !ahead);
    }

    public static void Stair(KitRecipe r, Vector3 foot, Vector3 head, float wide, bool within = true, string look = null)
    {
        var run = new Vector3(head.x - foot.x, 0f, head.z - foot.z);
        float rise = head.y - foot.y, length = run.magnitude;
        var by = Quaternion.LookRotation(run / length, Vector3.up);
        int n = Mathf.CeilToInt(rise / 0.21f);
        bool was = r.Within;
        r.Within = within;
        r.Begin(KitPart.Stair, look ?? Grey);
        for (int i = 1; i < n; i++)
        {
            float t = i / (float)n;
            BoneSolid(r, i % 3 == 0 ? Honey : look ?? Grey, foot + run * ((i - 0.5f) / (n - 0.5f)) + Vector3.up * (rise * t - 0.03f), new Vector3(wide, 0.06f, length / n + 0.05f), by);
        }
        r.Within = was;
        foreach (float s in new[] { -1f, 1f })
        {
            var off = by * Vector3.right * (s * (wide * 0.5f + 0.03f));
            Rib(r, new[] { foot + off + Vector3.up * 0.02f, Vector3.Lerp(foot, head, 0.5f) + off - Vector3.up * 0.1f, head + off - Vector3.up * 0.12f }, 0.06f, 0.05f, 3, Ivory, 0f, 5, 4, within, false);
        }
    }

    public static void BoneSolid(KitRecipe r, string look, Vector3 at, Vector3 size, Quaternion turn)
    {
        var s = new KitSolid(SolidShape.Box, look, r.parts.Count - 1, at, size, turn, 12, 0f, BoneForm.Plain);
        if (r.Within) r.within.Add(s);
        else r.near.Add(s);
    }

    public static void Smoke(KitRecipe r, Vector3 at, float strong = 1f) => r.Glow(SolidShape.Cone, CityLooks.SmokeHole, at, Vector3.one * strong, Quaternion.identity);
}
