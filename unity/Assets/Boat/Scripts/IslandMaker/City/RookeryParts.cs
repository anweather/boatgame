using System;
using System.Collections.Generic;
using UnityEngine;

// What the rookery landing's kinds of building are made of (RookeryLandingKit), as building kit recipe parts: a front of guano-white blocks laid in courses on a bowed line, with its basalt corners, door and window holes, its basalt brow and the shaggy turf lip that hangs from it; scrub poles, lashings and rails; oil bowls, egg baskets, quilts, a hung sign.
public readonly struct FrontHole
{
    public readonly float at, low, wide, high;
    public readonly bool door;

    public FrontHole(float at, float low, float wide, float high, bool door = false)
    {
        this.at = at;
        this.low = low;
        this.wide = wide;
        this.high = high;
        this.door = door;
    }
}

public sealed class FrontForm
{
    public float from, to, rock = RookeryParts.Rock, bow = 1.25f, lean = 0.05f, high, thick = 0.34f, square = 2.6f, returns = 1.1f;
    public int seed;
    public readonly List<FrontHole> holes = new();

    public float Middle => (from + to) * 0.5f;

    public float Z(float x, float y)
    {
        float t = Mathf.Abs(2f * (x - from) / (to - from) - 1f);
        return rock + 0.12f - bow * (1f - Mathf.Pow(Mathf.Min(1f, t), square)) + lean * y;
    }

    public Vector3 At(float x, float y, float proud = 0f)
    {
        var side = Side(x, y);
        return new Vector3(x, y, Z(x, y)) + new Vector3(side.z, 0f, -side.x) * proud;
    }

    public Vector3 Side(float x, float y)
    {
        float a = Mathf.Max(from, x - 0.1f), b = Mathf.Min(to, x + 0.1f);
        return new Vector3(b - a, 0f, Z(b, y) - Z(a, y)).normalized;
    }
}

public static class RookeryParts
{
    public const string White = "rookery.guano", Black = "rookery.basalt", Burrow = "rookery.burrow", Straw = "rookery.tussock", Scrub = "rookery.scrub", Feather = "rookery.feather", Egg = "rookery.egg";
    public const string Streak = CityLooks.CliffStreak, Bare = CityLooks.CliffBare, Deep = CityLooks.CliffDeep, Turf = CityLooks.CliffTurf, Yolk = CityLooks.Yolk, Flame = CityLooks.LampFlame, Pane = CityLooks.OilPane;
    public const float Rock = 1.6f, FloorTop = 0.02f;

    public static float U(int k, int n, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, n, salt);

    static float Next(FrontForm f, float x, float y, float length)
    {
        var from = f.At(x, y);
        float to = x;
        while (to < f.to && (f.At(to, y) - from).sqrMagnitude < length * length) to += 0.012f;
        return Mathf.Min(to, f.to);
    }

    static float Back(FrontForm f, float y, float length, float least)
    {
        var end = f.At(f.to, y);
        float x = f.to;
        while (x > least + 0.03f && (f.At(x, y) - end).sqrMagnitude < length * length) x -= 0.012f;
        return x;
    }

    static bool Cut(FrontForm f, float x0, float x1, float mid, out float a, out float b)
    {
        a = x0;
        b = x1;
        foreach (var h in f.holes)
        {
            if (mid < h.low || mid > h.low + h.high) continue;
            float l = h.at - h.wide * 0.5f, r = h.at + h.wide * 0.5f;
            if (b <= l || a >= r) continue;
            if (a >= l - 0.02f && b <= r + 0.02f) return false;
            if (a < l) b = l;
            else a = r;
        }
        return b - a > 0.05f;
    }

    public static void Wall(KitRecipe r, Grown g, FrontForm f, float low, Func<float, float, string> look = null)
    {
        Skin(g, f, low, 0f, GrownShown.Always, CityLooks.WhiteBlocks, false);
        r.Begin(KitPart.Wall, White);
        int row = 0;
        for (float y = low; y < f.high - 0.05f; row++)
        {
            float next = Mathf.Min(f.high, y + 0.32f + 0.1f * U(f.seed, row, 8811)), mid = (y + next) * 0.5f;
            if (f.high - next < 0.2f) next = f.high;
            foreach (float e in new[] { f.from, f.to })
            {
                float s = e == f.from ? 1f : -1f, z = f.Z(e, mid), long_ = row % 2 == 0 ? 0.42f : 0.26f, proud = 0.03f;
                r.Box(row % 2 == 0 ? Black : U(f.seed, row, 8817) < 0.3f ? Streak : White, new Vector3(Mathf.Min(e - s * proud, e + s * long_), y + 0.008f, z - proud), new Vector3(Mathf.Max(e - s * proud, e + s * long_), next - 0.008f, z + (row % 2 == 0 ? 0.3f : 0.5f)));
            }
            y = next;
        }
        foreach (float e in new[] { f.from, f.to })
        {
            float s = e == f.from ? 1f : -1f, z = f.Z(e, (low + f.high) * 0.5f);
            r.Box(CityLooks.WhiteBlocks, new Vector3(Mathf.Min(e, e + s * f.thick), low, z + 0.05f), new Vector3(Mathf.Max(e, e + s * f.thick), f.high, z + f.returns));
        }
        foreach (var h in f.holes)
        {
            float y0 = Mathf.Max(low, h.low), y1 = Mathf.Min(f.high, h.low + h.high);
            foreach (float e in new[] { -0.5f, 0.5f })
            {
                float x = h.at + e * h.wide;
                RigShapes.Flat(g.Of(White), f.At(x, y0), f.At(x, y1), f.At(x, y1, f.thick), f.At(x, y0, f.thick), new Vector3(-e, 0f, 0f));
            }
            RigShapes.Flat(g.Of(White), f.At(h.at - h.wide * 0.5f, y1), f.At(h.at + h.wide * 0.5f, y1), f.At(h.at + h.wide * 0.5f, y1, f.thick), f.At(h.at - h.wide * 0.5f, y1, f.thick), Vector3.down);
            RigShapes.Flat(g.Of(Black), f.At(h.at - h.wide * 0.5f, y0), f.At(h.at + h.wide * 0.5f, y0), f.At(h.at + h.wide * 0.5f, y0, f.thick), f.At(h.at - h.wide * 0.5f, y0, f.thick), Vector3.up);
        }
        if (look != null) Marked(r, f, low, look);
        g.within = true;
        Skin(g, f, 0f, f.thick + 0.13f, GrownShown.Always, CityLooks.Lining, true);
        g.within = false;
    }

    static void Marked(KitRecipe r, FrontForm f, float low, Func<float, float, string> look)
    {
        const float high = 0.36f, long_ = 0.44f;
        for (int row = 0; low + (row + 1) * high < f.high; row++)
        {
            float mid = low + (row + 0.5f) * high;
            for (float x = f.from + (row % 2 == 0 ? 0f : 0.5f * long_); x < f.to - 0.1f;)
            {
                float to = Next(f, x, mid, long_);
                if (look((x + to) * 0.5f, mid) is { } own && Cut(f, x, to, mid, out float a, out float b))
                {
                    Vector3 p = f.At(a, mid), way = f.At(b, mid) - p;
                    var turn = Quaternion.LookRotation(new Vector3(-way.z, 0f, way.x).normalized, Vector3.up);
                    r.Add(SolidShape.Box, own, p + way * 0.5f + turn * new Vector3(0f, 0f, 0.03f), new Vector3(way.magnitude - 0.02f, high - 0.02f, 0.1f), turn);
                }
                x = to;
            }
        }
    }

    static void Merged(List<float> at)
    {
        at.Sort();
        for (int k = at.Count - 1; k > 0; k--)
            if (at[k] - at[k - 1] < 0.006f) at.RemoveAt(k);
    }

    static void Skin(Grown g, FrontForm f, float low, float inBy, GrownShown shown, string look, bool turned)
    {
        var xs = new List<float> { f.from, f.to };
        var ys = new List<float> { low, f.high };
        for (int k = 1; k < 26; k++) xs.Add(Mathf.Lerp(f.from, f.to, k / 26f));
        foreach (var h in f.holes)
        {
            xs.Add(h.at - h.wide * 0.5f);
            xs.Add(h.at + h.wide * 0.5f);
            ys.Add(Mathf.Clamp(h.low, low, f.high));
            ys.Add(Mathf.Clamp(h.low + h.high, low, f.high));
        }
        Merged(xs);
        Merged(ys);
        var was = g.shown;
        g.shown = shown;
        float own = 9f * U(f.seed, 7, 8818);
        for (int i = 1; i < xs.Count; i++)
            for (int j = 1; j < ys.Count; j++)
            {
                float x = (xs[i] + xs[i - 1]) * 0.5f, y = (ys[j] + ys[j - 1]) * 0.5f;
                bool open = false;
                foreach (var h in f.holes) open |= Mathf.Abs(x - h.at) < h.wide * 0.5f && y > h.low && y < h.low + h.high;
                if (open) continue;
                Vector3 a = f.At(xs[i - 1], ys[j - 1], -inBy), b = f.At(xs[i], ys[j - 1], -inBy), c = f.At(xs[i], ys[j], -inBy), d = f.At(xs[i - 1], ys[j], -inBy);
                if (turned) (b, d) = (d, b);
                if (KitPaintings.Of(look) == null)
                {
                    g.Facet(a, c, b, look);
                    g.Facet(a, d, c, look);
                    continue;
                }
                var n = (g.turn * Vector3.Cross(b - a, d - a)).normalized;
                if (n.z > 0f) n = -n;
                Vector2 Place(int i_, int j_) => new((xs[i_] + own) / RockPaint.Across, ys[j_] / RockPaint.BlocksHigh);
                g.Of(look).Painted(new[,] { { g.at + g.turn * a, g.at + g.turn * d }, { g.at + g.turn * b, g.at + g.turn * c } }, new[,] { { n, n }, { n, n } }, new[,] { { Place(i - 1, j - 1), Place(i - 1, j) }, { Place(i, j - 1), Place(i, j) } });
            }
        g.shown = was;
    }

    public static void Slabs(KitRecipe r, FrontForm f, float x0, float x1, float y, float high, float jut, int seed, string look = Black, float each = 0.95f)
    {
        r.Begin(KitPart.Footing, look);
        int n = 0;
        for (float x = x0; x < x1 - 0.05f; n++)
        {
            float to = x > f.to - 0.03f ? x1 : x < f.from ? Mathf.Min(x1, x + 0.35f) : Mathf.Min(x1, Next(f, x, y, each * (0.75f + 0.6f * U(seed, n, 8821))));
            if (x1 - to < 0.12f) to = x1;
            var p = f.At(x, y);
            var q = f.At(to, y);
            var way = q - p;
            float jog = 0.09f * (U(seed, n, 8822) - 0.5f), thick = high * (0.85f + 0.3f * U(seed, n, 8823)), deep = jut + f.thick * 0.85f;
            var turn = Quaternion.LookRotation(new Vector3(-way.z, 0f, way.x).normalized, Vector3.up);
            r.Add(SolidShape.Box, look, (p + q) * 0.5f + turn * new Vector3(0f, thick * 0.5f, deep * 0.5f - jut - jog), new Vector3(way.magnitude + 0.05f, thick, deep), turn * Quaternion.Euler(-3f, 0f, 1.5f * (U(seed, n, 8824) - 0.5f)));
            x = to;
        }
    }

    public static void Brow(KitRecipe r, Grown g, FrontForm f, float jut, float lump, int seed, float hang = 0.42f, float backBy = 0.7f)
    {
        Slabs(r, f, f.from - 0.1f, f.to + 0.1f, f.high, 0.2f, jut, seed);
        Shag(g, f, f.from - 0.2f, f.to + 0.2f, f.high + 0.2f, jut - 0.08f, lump, seed, hang, f.rock + f.lean * f.high + backBy);
    }

    public static void Shag(Grown g, FrontForm f, float x0, float x1, float y, float jut, float lump, int seed, float hang, float backTo)
    {
        const int down = 5;
        int across = Mathf.Max(6, Mathf.RoundToInt((x1 - x0) / 0.34f));
        Vector3 P(int i, int j)
        {
            float t = i / (float)across, x = Mathf.Lerp(x0, x1, t), v = j / (float)down, ends = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(2f * t - 1f), 3f)));
            var front = f.At(Mathf.Clamp(x, f.from, f.to), y, jut);
            float up = lump * ends * Mathf.Sin(Mathf.PI * Mathf.Pow(v, 0.62f) * 0.62f) * (0.8f + 0.45f * U(seed + i, j, 8831));
            return new Vector3(x + (j > 0 ? 0.1f * (U(seed + i, j, 8832) - 0.5f) : 0f), y + up, Mathf.Lerp(front.z, Mathf.Max(front.z + 0.5f, backTo), v) - 0.05f * U(seed + i, 7, 8833));
        }
        string Of(int i, int j) => U(seed + i / 2, j, 8834) < 0.34f ? Straw : Turf;
        for (int i = 0; i < across; i++)
            for (int j = 0; j < down; j++)
            {
                Vector3 a = P(i, j), b = P(i + 1, j), c = P(i + 1, j + 1), d = P(i, j + 1);
                g.Facet(a, c, b, Of(i, j));
                g.Facet(a, d, c, Of(i, j));
            }
        var was = g.shown;
        g.shown = GrownShown.Whole;
        for (int i = 0; i < across * 7; i++)
        {
            float t = (i + 0.5f * U(seed, i, 8835)) / 7f;
            var p = Vector3.Lerp(P((int)t, 0), P(Mathf.Min(across, (int)t + 1), 0), t - (int)t);
            float wide = 0.045f + 0.045f * U(seed, i, 8836), length = hang * (0.3f + 0.75f * U(seed, i, 8837));
            Tuft(g, p + new Vector3(0f, 0.06f, -0.01f), new Vector3(0.1f * (U(seed, i, 8838) - 0.5f), -length, -0.04f), wide, U(seed, i, 8839) < 0.62f ? Straw : Turf);
        }
        for (int i = 0; i < across; i++)
        {
            var p = P(i, 1 + i % 3);
            Tuft(g, p, new Vector3(0.12f * (U(seed, i, 8841) - 0.5f), 0.2f + 0.24f * U(seed, i, 8842), -0.12f), 0.07f, U(seed, i, 8843) < 0.5f ? Straw : Turf);
        }
        g.shown = was;
    }

    public static void Tuft(Grown g, Vector3 at, Vector3 to, float wide, string look)
    {
        Vector3 a = at - Vector3.right * wide, b = at + Vector3.right * wide, c = at + to;
        g.Facet(a, b, c, look);
        g.Facet(a, c, b, look);
        Vector3 d = at - Vector3.forward * wide, e = at + Vector3.forward * wide;
        g.Facet(d, e, c, look);
        g.Facet(d, c, e, look);
    }

    public static void Pole(Grown g, Vector3 a, Vector3 b, float thick, int seed = 0, string look = Scrub)
    {
        var mid = Vector3.Lerp(a, b, 0.45f + 0.1f * U(seed, 1, 8851)) + new Vector3(U(seed, 2, 8851) - 0.5f, 0.3f * (U(seed, 3, 8851) - 0.5f), U(seed, 4, 8851) - 0.5f) * Mathf.Min(0.12f, 0.03f * (b - a).magnitude);
        g.Tube(new[] { a, mid, b }, t => thick * (1.08f - 0.25f * t), thick > 0.05f ? 7 : 5, (_, _) => look);
    }

    public static void Line(Grown g, Vector3 a, Vector3 b, float sag, float thick, int parts = 6, string look = CityLooks.Rope)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts;
            path[i] = Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
        }
        g.Tube(path, _ => thick, 4, (_, _) => look, null, false);
    }

    public static void Lashed(Grown g, Vector3 at, float round) => g.Tube(new[] { at - Vector3.up * 0.06f, at + Vector3.up * 0.06f }, _ => round, 7, (_, _) => CityLooks.Rope);

    public static void Window(KitRecipe r, Grown g, FrontForm f, FrontHole h, bool lit = true)
    {
        g.within = false;
        Vector3 P(float u, float v, float inBy) => f.At(h.at + u * h.wide * 0.5f, h.low + v * h.high, -inBy);
        g.Facet(P(-1f, 0f, 0.2f), P(1f, 1f, 0.2f), P(1f, 0f, 0.2f), Pane);
        g.Facet(P(-1f, 0f, 0.2f), P(-1f, 1f, 0.2f), P(1f, 1f, 0.2f), Pane);
        var was = g.shown;
        g.shown = GrownShown.Whole;
        Pole(g, P(0f, 0f, 0.16f), P(0f, 1f, 0.16f), 0.022f);
        Pole(g, P(-1f, 0.5f, 0.16f), P(1f, 0.52f, 0.16f), 0.022f);
        g.shown = was;
        Slabs(r, f, h.at - h.wide * 0.5f - 0.16f, h.at + h.wide * 0.5f + 0.16f, h.low + h.high, 0.16f, 0.13f, f.seed + (int)(h.at * 9f), Black, 3f);
        Slabs(r, f, h.at - h.wide * 0.5f - 0.1f, h.at + h.wide * 0.5f + 0.1f, h.low - 0.1f, 0.1f, 0.1f, f.seed + (int)(h.at * 9f) + 3, Black, 3f);
        if (lit) r.Glow(SolidShape.Dome, Pane, P(0f, 0.5f, -0.35f), Vector3.one * 0.3f, Quaternion.identity);
    }

    public static void Jambs(KitRecipe r, FrontForm f, FrontHole h, float hood = 0.42f)
    {
        r.Begin(KitPart.Post, Black);
        foreach (float s in new[] { -1f, 1f })
        {
            float y = -0.1f;
            for (int k = 0; y < h.high - 0.03f; k++)
            {
                float next = Mathf.Min(h.high, y + 0.42f + 0.2f * U(f.seed, k + (s > 0f ? 9 : 0), 8861)), wide = k % 2 == 0 ? 0.3f : 0.2f;
                if (h.high - next < 0.2f) next = h.high;
                float x = h.at + s * (h.wide * 0.5f + wide * 0.5f - 0.01f);
                var side = f.Side(x, y);
                r.Add(SolidShape.Box, Black, f.At(x, h.low + (y + next) * 0.5f, 0.05f) + new Vector3(-side.z, 0f, side.x) * 0.1f, new Vector3(wide, next - y - 0.014f, 0.28f), Quaternion.LookRotation(new Vector3(-side.z, 0f, side.x), Vector3.up));
                y = next;
            }
        }
        Slabs(r, f, h.at - h.wide * 0.5f - 0.42f, h.at + h.wide * 0.5f + 0.42f, h.low + h.high, 0.24f, hood, f.seed + 17, Black, 4f);
    }

    public static void OilBowl(KitRecipe r, Grown g, Vector3 at, float stand = 0.95f, float size = 1f)
    {
        var top = at + Vector3.up * stand;
        if (stand > 0.2f)
            for (int k = 0; k < 3; k++)
            {
                float a = 2.1f * k + 0.4f;
                var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Pole(g, at + out_ * 0.2f, top + out_ * 0.08f, 0.028f, k);
            }
        g.Tube(new[] { top - Vector3.up * 0.02f, top + Vector3.up * 0.1f * size, top + Vector3.up * 0.15f * size }, t => (0.09f + 0.13f * t) * size, 9, (_, _) => Black);
        g.Tube(new[] { top + Vector3.up * 0.14f * size, top + Vector3.up * 0.24f * size, top + new Vector3(0.02f, 0.4f, 0f) * size }, t => 0.075f * (1f - 0.9f * t) * size, 6, (_, _) => Flame);
        r.Glow(SolidShape.Dome, Flame, g.at + g.turn * top + Vector3.up * 0.32f * size, Vector3.one * 0.55f * size, Quaternion.identity);
    }

    public static void Basket(Grown g, Vector3 at, float size, int seed, string full = Egg)
    {
        g.Handled(size < HandWords.CarriedMost ? HandWords.Basket : null, () =>
        {
            g.Tube(new[] { at, at + Vector3.up * size * 0.45f, at + Vector3.up * size * 0.85f }, t => size * (0.36f + 0.16f * t), 9, (i, j) => (i + j) % 2 == 0 ? Scrub : CityLooks.OldPlait);
            g.Tube(new[] { at + Vector3.up * size * 0.82f, at + Vector3.up * size * 0.92f }, _ => size * 0.56f, 9, (_, _) => Scrub, null, true);
            var was = g.shown;
            g.shown = GrownShown.Whole;
            if (full != null)
            {
                g.Tube(new[] { at + Vector3.up * size * 0.86f, at + Vector3.up * size * 0.95f }, _ => size * 0.47f, 8, (_, _) => Straw);
                for (int k = 0; k < 7; k++)
                {
                    float a = 2.4f * k + seed, out_ = k == 0 ? 0f : 0.27f * size;
                    EggAt(g, at + new Vector3(out_ * Mathf.Cos(a), size * 0.98f, out_ * Mathf.Sin(a)), 0.1f * Mathf.Sqrt(size), full);
                }
            }
            var bail = new List<Vector3>();
            for (int k = 0; k <= 6; k++) bail.Add(at + new Vector3(size * 0.52f * Mathf.Cos(Mathf.PI * k / 6f), size * (0.9f + 0.6f * Mathf.Sin(Mathf.PI * k / 6f)), 0.1f * size * Mathf.Sin(Mathf.PI * k / 6f)));
            g.Tube(bail, _ => 0.02f, 4, (_, _) => CityLooks.Rope, null, false);
            g.shown = was;
        });
    }

    public static void EggAt(Grown g, Vector3 at, float size, string look = Egg) => g.Tube(new[] { at - Vector3.up * size * 0.6f, at, at + Vector3.up * size * 0.62f, at + Vector3.up * size }, t => size * (t < 0.2f ? 0.45f : t < 0.5f ? 0.72f : t < 0.8f ? 0.52f : 0.2f), 6, (_, _) => look);

    public static void Hung(Grown g, Vector3 a, Vector3 b, float drop, string look, int seed)
    {
        const int across = 9, down = 5;
        var out_ = Vector3.Cross((b - a).normalized, Vector3.up);
        Vector3 P(int i, int j, float proud)
        {
            float t = i / (float)across, v = j / (float)down;
            return Vector3.Lerp(a, b, t) - Vector3.up * (drop * v * (1f + 0.05f * Mathf.Sin(5f * t + seed)) + 0.06f * Mathf.Sin(Mathf.PI * t)) + out_ * (0.1f * v * Mathf.Sin(7f * t + seed) + 0.1f * v * v + proud);
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < down; j++)
                foreach (float s in new[] { 0.02f, -0.02f })
                {
                    Vector3 p = P(i, j, s), q = P(i + 1, j, s), r = P(i + 1, j + 1, s), u = P(i, j + 1, s);
                    if (s > 0f) (q, u) = (u, q);
                    g.Facet(p, q, r, look);
                    g.Facet(p, r, u, look);
                }
    }

    public static void Quilt(Grown g, Vector3 a, Vector3 b, float drop, int seed)
    {
        var out_ = Vector3.Cross((b - a).normalized, Vector3.up);
        int n = Mathf.Max(3, Mathf.RoundToInt((b - a).magnitude / 0.28f)), m = Mathf.Max(3, Mathf.RoundToInt(drop / 0.28f));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                Vector3 P(float u, float v, float puff) => Vector3.Lerp(a, b, (i + u) / n) - Vector3.up * (drop * (j + v) / m) + out_ * (puff + 0.05f * Mathf.Sin((i + u) * 0.9f + seed) * (j + v) / m);
                string look = (i + j) % 4 == 0 && seed % 3 == 0 ? Yolk : (i + j) % 2 == 0 ? Feather : Streak;
                foreach (float s in new[] { 1f, -1f })
                {
                    Vector3 p = P(0f, 0f, 0f), q = P(1f, 0f, 0f), t = P(1f, 1f, 0f), u = P(0f, 1f, 0f), c = P(0.5f, 0.5f, 0.07f * s);
                    foreach (var (x, y) in new[] { (p, q), (q, t), (t, u), (u, p) })
                        if (s > 0f) g.Facet(y, x, c, look);
                        else g.Facet(x, y, c, look);
                }
            }
    }

    public static void Rail(Grown g, IReadOnlyList<Vector3> along, int seed)
    {
        for (int k = 0; k < along.Count; k++)
        {
            Pole(g, along[k] - Vector3.up * 0.35f, along[k] + Vector3.up * (1.08f + 0.14f * U(seed, k, 8871)), 0.055f, seed + k);
            if (k == 0) continue;
            g.Rail(along[k - 1], along[k]);
            Pole(g, along[k - 1] + Vector3.up * (1f + 0.05f * U(seed, k, 8872)), along[k] + Vector3.up * (0.98f + 0.06f * U(seed, k, 8873)), 0.045f, seed + k + 50);
            var was = g.shown;
            g.shown = GrownShown.Whole;
            Pole(g, along[k - 1] + Vector3.up * 0.52f, along[k] + Vector3.up * (0.46f + 0.12f * U(seed, k, 8874)), 0.03f, seed + k + 90);
            Lashed(g, along[k] + Vector3.up * 0.98f, 0.075f);
            g.shown = was;
        }
    }

    public static void Sack(Grown g, Vector3 at, float size, int seed, string look = CityLooks.Cloth, float lie = 0f) => SmallThings.Sack(g, at, size * 0.98f, size * 0.98f, size * 1.36f, look, CityLooks.Rope, 0f, seed, Quaternion.Euler(lie, 57f * seed, 0f) * Vector3.up);

    public static void Boulder(Grown g, Vector3 at, Vector3 size, int seed, string look)
    {
        const int sides = 7, rows = 4;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * (i % sides) / sides + seed, u = Mathf.PI * (j / (float)rows - 0.5f), d = 0.82f + 0.32f * U(seed * 9 + i % sides, j, 8881);
            return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(u) * size.x, Mathf.Sin(u) * size.y, Mathf.Sin(a) * Mathf.Cos(u) * size.z) * (0.5f * d);
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < rows; j++)
            {
                g.Facet(P(i, j), P(i, j + 1), P(i + 1, j + 1), look);
                g.Facet(P(i, j), P(i + 1, j + 1), P(i + 1, j), look);
            }
    }
}
