using System;
using System.Collections.Generic;
using UnityEngine;

// The pen the cone's quarter is drawn with, over a building kit recipe: flat faces, battered blocks, walls laid in courses of many-toned stone with arched and glazed openings cut clean through them, turned shapes, flights of steps, vaults and paving, each into the recipe's grown skins, whole, plain or always, out of doors or within a room. A wall is said once and laid twice: stone by stone near, in two bands far off.
public sealed class ConeHole
{
    public float at, sill, wide, high, border = 0.17f;
    public bool round = true;
    public string trim = "cone.pumice", glass, bars = "cone.ohia";

    public float From => at - wide * 0.5f;
    public float To => at + wide * 0.5f;
    public float Top => sill + high;
    public float Spring => round ? Top - Mathf.Min(wide * 0.5f, high * 0.8f) : Top;

    public float Head(float x)
    {
        if (!round) return Top;
        float u = Mathf.Clamp((x - at) / (wide * 0.5f), -1f, 1f);
        return Spring + (Top - Spring) * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
    }
}

public sealed class ConeWallForm
{
    public Vector3 from, along = Vector3.right, face = Vector3.back;
    public float length, high, thick = 0.42f, batter = 0.3f, course = 0.4f, stone = 0.85f, cap;
    public string[] tones = ConePen.Lavas, above;
    public float aboveFrom = 99f;
    public string inner = ConePen.Plaster, innerLow;
    public bool lined = true;
    public float lineHigh, band = -1f;
    public string bandLook;
    public readonly List<ConeHole> holes = new();
    public int seed;
}

public readonly struct ConeCell
{
    public readonly float xMin, yMin, xMax, yMax;

    public ConeCell(float x, float y, float wide, float high)
    {
        xMin = x;
        yMin = y;
        xMax = x + wide;
        yMax = y + high;
    }
}

public sealed class ConePen
{
    public const string Lava = "cone.lava", Clinker = "cone.clinker", Pumice = "cone.pumice", Ohia = "cone.ohia", TreeFern = "cone.treefern", Fern = "cone.fern", Sulphur = "cone.sulphur", Obsidian = "cone.obsidian";
    public const string Sheen = CityLooks.LavaSheen, Rust = CityLooks.LavaRust, Ash = CityLooks.AshStone, Warm = CityLooks.PumiceWarm, Plaster = CityLooks.PumiceWarm;
    public const string Blue = CityLooks.GlassBlue, Green = CityLooks.GlassGreen, Amber = CityLooks.GlassAmber, Ruby = CityLooks.GlassRuby, Clear = CityLooks.GlassClear, Fire = CityLooks.HomeFlameHigh, White = CityLooks.HomeFlameLow;
    public static readonly string[] Lavas = { Lava, Lava, Sheen, Lava, Clinker, Sheen }, Clinkers = { Clinker, Rust, Clinker, Lava, Clinker }, Pumices = { Pumice, Warm, Pumice, Ash, Pumice, Warm }, Rusts = { Rust, Clinker, Rust, Lava }, Ashes = { Ash, Warm, Ash, Sheen }, Slabs = { Ash, CityLooks.Rubble, Ash, CityLooks.Rubble, CityLooks.Dulled };
    public static readonly string[] Glasses = { Blue, Green, Amber, Ruby, Clear };

    public readonly KitRecipe r;
    public GrownShown shown = GrownShown.Always;
    public bool within, far;
    public Vector3 at = Vector3.zero;
    public Quaternion turn = Quaternion.identity;

    public ConePen(KitRecipe r) => this.r = r;

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static Vector3 Way(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), 0f, Mathf.Cos(degrees * Mathf.Deg2Rad));

    public static string Pick(string[] all, int seed, int k, int salt = 8401) => all[Mathf.Min(all.Length - 1, (int)(U(seed, k, salt) * all.Length))];

    public void As(GrownShown s, Action laid)
    {
        var was = shown;
        shown = s;
        laid();
        shown = was;
    }

    public void In(Action laid)
    {
        bool was = within, into = r.Within;
        within = true;
        r.Within = true;
        laid();
        within = was;
        r.Within = into;
    }

    public void Moved(Vector3 to, float degrees, Action laid)
    {
        var (a, t) = (at, turn);
        at = a + t * to;
        turn = t * Quaternion.Euler(0f, degrees, 0f);
        laid();
        (at, turn) = (a, t);
    }

    public static bool Shines(string look) => look.StartsWith("kit.glass") || look is Fire or White;

    GrownSkin Skin(string look)
    {
        bool lit = this.within && Shines(look), within = this.within && !lit;
        var shown = lit && !far ? GrownShown.Whole : this.shown;
        foreach (var g in r.grown)
            if (g.look == look && g.shown == shown && g.within == within) return g;
        var made = new GrownSkin(look, shown, within);
        r.grown.Add(made);
        return made;
    }

    public void Poly(string look, Vector3 outward, params Vector3[] p)
    {
        var n = Vector3.zero;
        for (int i = 1; i + 1 < p.Length; i++) n += Vector3.Cross(p[i] - p[0], p[i + 1] - p[0]);
        if (n.sqrMagnitude < 1e-12f) return;
        bool turned = Vector3.Dot(n, outward) < 0f;
        n = turn * (turned ? -n : n).normalized;
        var g = Skin(look);
        int first = g.vertices.Count;
        foreach (var q in p)
        {
            g.vertices.Add(at + turn * q);
            g.normals.Add(n);
        }
        for (int i = 1; i + 1 < p.Length; i++)
        {
            g.triangles.Add(first);
            g.triangles.Add(first + (turned ? i + 1 : i));
            g.triangles.Add(first + (turned ? i : i + 1));
        }
    }

    public void Both(string look, params Vector3[] p)
    {
        var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]);
        Poly(look, n, p);
        Poly(look, -n, p);
    }

    public void Block(string look, Vector3 lo, Vector3 hi, float inX = 0f, float inZ = 0f, string top = null)
    {
        Vector3 a = lo, b = new(hi.x, lo.y, lo.z), c = new(hi.x, lo.y, hi.z), d = new(lo.x, lo.y, hi.z);
        Vector3 e = new(lo.x + inX, hi.y, lo.z + inZ), f = new(hi.x - inX, hi.y, lo.z + inZ), g = new(hi.x - inX, hi.y, hi.z - inZ), h = new(lo.x + inX, hi.y, hi.z - inZ);
        Poly(look, Vector3.back, a, b, f, e);
        Poly(look, Vector3.right, b, c, g, f);
        Poly(look, Vector3.forward, c, d, h, g);
        Poly(look, Vector3.left, d, a, e, h);
        Poly(top ?? look, Vector3.up, e, f, g, h);
        Poly(look, Vector3.down, a, b, c, d);
    }

    public void Bar(string look, Vector3 a, Vector3 b, float thick, SolidShape shape = SolidShape.Box) => StiltParts.Bar(r, look, at + turn * a, at + turn * b, thick, shape);

    public void Solid(SolidShape shape, string look, Vector3 p, Vector3 size, float degrees = 0f, float tip = 0f, float roll = 0f) => r.Add(shape, look, at + turn * p, size, turn * Quaternion.Euler(tip, degrees, roll));

    public void Lit(Vector3 p, float size, string look = CityLooks.Glow) => r.Glow(SolidShape.Round, look, at + turn * p, Vector3.one * size, Quaternion.identity);

    public void Lathe(Vector3 foot, Vector2[] line, int sides, Func<int, int, string> look, float from = 0f, float to = 360f, bool inward = false, Func<int, int, bool> open = null)
    {
        for (int i = 0; i < sides; i++)
            for (int j = 0; j + 1 < line.Length; j++)
            {
                if (open != null && open(i, j)) continue;
                float a0 = Mathf.Lerp(from, to, (float)i / sides), a1 = Mathf.Lerp(from, to, (i + 1f) / sides);
                Vector3 P(float a, int k) => foot + Way(a) * line[k].x + Vector3.up * line[k].y;
                var way = Way((a0 + a1) * 0.5f);
                var d = line[j + 1] - line[j];
                var n = way * d.y - Vector3.up * d.x;
                if (n.sqrMagnitude < 1e-9f) continue;
                Poly(look(i, j), inward ? -n : n, P(a0, j), P(a1, j), P(a1, j + 1), P(a0, j + 1));
            }
    }

    public void Turned(Vector3 foot, Vector2[] line, int sides, string look)
    {
        var grown = new Grown(r) { shown = shown, within = within, at = at, turn = turn };
        float rise = line[^1].y - line[0].y;
        grown.Sheet(sides, line.Length - 1, (i, j) => foot + Way(360f * i / sides) * Mathf.Max(0.002f, line[j].x) + Vector3.up * line[j].y, (_, _) => look, true, rise > 0f);
    }

    public void Jar(Vector3 foot, float wide, float high, string look, int sides = 10)
    {
        float w = wide * 0.5f;
        Turned(foot, new[] { new Vector2(w * 0.55f, 0f), new Vector2(w * 0.9f, high * 0.2f), new Vector2(w, high * 0.45f), new Vector2(w * 0.8f, high * 0.72f), new Vector2(w * 0.42f, high * 0.88f), new Vector2(w * 0.55f, high), new Vector2(0f, high * 0.985f) }, sides, look);
    }

    public void Bottle(Vector3 foot, float wide, float high, string look, int sides = 7)
    {
        float w = wide * 0.5f;
        Turned(foot, new[] { new Vector2(w * 0.8f, 0f), new Vector2(w, high * 0.12f), new Vector2(w, high * 0.48f), new Vector2(w * 0.35f, high * 0.7f), new Vector2(w * 0.3f, high * 0.93f), new Vector2(w * 0.42f, high), new Vector2(0f, high) }, sides, look);
    }

    public void Ball(Vector3 middle, float size, string look, int sides = 8)
    {
        float w = size * 0.5f;
        Turned(middle, new[] { new Vector2(0f, -w), new Vector2(w * 0.7f, -w * 0.7f), new Vector2(w, 0f), new Vector2(w * 0.7f, w * 0.7f), new Vector2(0f, w) }, sides, look);
    }

    public void Cloth(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, int across = 4, int along = 4, string stripe = null)
    {
        Vector3 P(int i, int j)
        {
            float u = (float)i / across, v = (float)j / along;
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) + Vector3.down * (sag * 4f * (u * (1f - u) + v * (1f - v)) * 0.5f);
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                string l = stripe != null && i % 2 == 1 ? stripe : look;
                Vector3 p = P(i, j), q = P(i + 1, j), m = P(i + 1, j + 1), o = P(i, j + 1), n = Vector3.Cross(q - p, m - p), lift = Vector3.up * 0.035f;
                if (n.y < 0f) n = -n;
                Poly(l, n, p + lift, q + lift, m + lift, o + lift);
                Poly(l, -n, p - lift, q - lift, m - lift, o - lift);
            }
    }

    public void Wall(ConeWallForm w)
    {
        var was = shown;
        if (was != GrownShown.Plain)
        {
            shown = GrownShown.Whole;
            Outer(w, w.course, w.stone);
            foreach (var h in w.holes) Framed(w, h, 9);
        }
        if (was != GrownShown.Whole)
        {
            shown = GrownShown.Plain;
            Outer(w, w.above != null ? w.high * 0.5f : 99f, 99f);
            foreach (var h in w.holes) Framed(w, h, 4);
        }
        shown = was;
        if (!w.lined) return;
        In(() => Lined(w));
        foreach (var h in w.holes)
            if (h.glass != null) r.Glow(SolidShape.Round, h.glass, at + turn * (Back(w, h.at, (h.sill + h.Top) * 0.5f) - w.face * 0.5f), Vector3.one * 0.42f, Quaternion.identity);
            else if (h.sill < 0.05f) r.Glow(SolidShape.Round, CityLooks.Linen, at + turn * (Back(w, h.at, 1.5f) - w.face * 0.9f), Vector3.one * Mathf.Min(1.5f, 0.75f + 0.25f * h.wide), Quaternion.identity);
    }

    static Vector3 On(ConeWallForm w, float x, float y, float proud) => w.from + w.along * x + Vector3.up * y + w.face * (w.batter * (1f - Mathf.Clamp01(y / Mathf.Max(0.1f, w.high))) + proud);

    static Vector3 Back(ConeWallForm w, float x, float y) => w.from + w.along * x + Vector3.up * y - w.face * w.thick;

    static List<ConeCell> Without(ConeCell cell, List<ConeHole> holes)
    {
        var left = new List<ConeCell> { cell };
        foreach (var h in holes)
        {
            float x0 = h.From - h.border, x1 = h.To + h.border, y0 = h.sill < 0.05f ? -9f : h.sill - h.border, y1 = h.Top + h.border;
            var next = new List<ConeCell>();
            foreach (var c in left)
            {
                if (c.xMax <= x0 || c.xMin >= x1 || c.yMax <= y0 || c.yMin >= y1)
                {
                    next.Add(c);
                    continue;
                }
                void Keep(float a, float b, float d, float e)
                {
                    if (b - a > 0.004f && e - d > 0.004f) next.Add(new ConeCell(a, d, b - a, e - d));
                }
                Keep(c.xMin, x0, c.yMin, c.yMax);
                Keep(x1, c.xMax, c.yMin, c.yMax);
                Keep(Mathf.Max(c.xMin, x0), Mathf.Min(c.xMax, x1), c.yMin, y0);
                Keep(Mathf.Max(c.xMin, x0), Mathf.Min(c.xMax, x1), y1, c.yMax);
            }
            left = next;
        }
        return left;
    }

    void Outer(ConeWallForm w, float course, float stone)
    {
        int rows = Mathf.Max(1, Mathf.RoundToInt(w.high / course)), n = 0;
        for (int j = 0; j < rows; j++)
        {
            float y0 = w.high * j / rows, y1 = w.high * (j + 1f) / rows, x = 0f;
            for (int k = 0; x < w.length - 0.01f; k++)
            {
                float wide = stone > 50f ? w.length : stone * (0.55f + 0.9f * U(w.seed, j * 61 + k, 8411)), to = w.length - x - wide < stone * 0.4f ? w.length : Mathf.Min(w.length, x + wide);
                bool band = w.bandLook != null && w.band >= y0 && w.band < y1;
                var tones = w.above != null && y0 >= w.aboveFrom - 0.05f ? w.above : w.tones;
                string look = band ? w.bandLook : stone > 50f ? tones[0] : Pick(tones, w.seed, j * 61 + k, 8413);
                float proud = stone > 50f ? 0f : 0.035f * U(w.seed, j * 61 + k, 8415);
                foreach (var c in Without(new ConeCell(x, y0, to - x, y1 - y0), w.holes))
                    Poly(look, w.face, On(w, c.xMin, c.yMin, proud), On(w, c.xMax, c.yMin, proud), On(w, c.xMax, c.yMax, proud), On(w, c.xMin, c.yMax, proud));
                x = to;
                n++;
            }
        }
        Poly(w.tones[0], Vector3.up, On(w, 0f, w.high, 0f), On(w, w.length, w.high, 0f), Back(w, w.length, w.high), Back(w, 0f, w.high));
        Poly(w.tones[0], -w.along, On(w, 0f, 0f, 0f), On(w, 0f, w.high, 0f), Back(w, 0f, w.high), Back(w, 0f, 0f));
        Poly(w.tones[0], w.along, On(w, w.length, 0f, 0f), On(w, w.length, w.high, 0f), Back(w, w.length, w.high), Back(w, w.length, 0f));
    }

    static List<Vector2> Outline(ConeHole h, int parts)
    {
        var line = new List<Vector2> { new(h.From, h.sill), new(h.From, h.Spring) };
        if (h.round)
            for (int k = 1; k < parts; k++)
            {
                float a = Mathf.PI * (1f - (float)k / parts), x = h.at + Mathf.Cos(a) * h.wide * 0.5f;
                line.Add(new Vector2(x, h.Head(x)));
            }
        line.Add(new Vector2(h.To, h.Spring));
        line.Add(new Vector2(h.To, h.sill));
        return line;
    }

    void Framed(ConeWallForm w, ConeHole h, int parts)
    {
        var line = Outline(h, parts);
        float x0 = h.From - h.border, x1 = h.To + h.border, y1 = h.Top + h.border, y0 = h.sill < 0.05f ? 0f : h.sill - h.border;
        const float proud = 0.055f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = line[k - 1], b = line[k];
            Vector2 Rim(Vector2 p, int i) => i == 0 ? new Vector2(x0, h.sill) : i == line.Count - 1 ? new Vector2(x1, h.sill) : i == 1 ? new Vector2(x0, h.Spring) : i == line.Count - 2 ? new Vector2(x1, h.Spring) : Out(p);
            Vector2 Out(Vector2 p)
            {
                var way = p - new Vector2(h.at, h.Spring);
                float tx = Mathf.Abs(way.x) < 1e-4f ? 99f : (way.x > 0f ? x1 - h.at : h.at - x0) / Mathf.Abs(way.x), ty = way.y < 1e-4f ? 99f : (y1 - h.Spring) / way.y;
                return new Vector2(h.at, h.Spring) + way * Mathf.Min(tx, ty);
            }
            Vector2 c = Rim(b, k), d = Rim(a, k - 1);
            string look = h.trim;
            Vector3 F(Vector2 p) => On(w, p.x, p.y, proud);
            if (Mathf.Abs(c.x - d.x) > 0.01f && Mathf.Abs(c.y - d.y) > 0.01f)
            {
                var corner = new Vector2(Mathf.Abs(d.x - h.at) > Mathf.Abs(c.x - h.at) ? d.x : c.x, Mathf.Max(c.y, d.y));
                Poly(look, w.face, F(a), F(b), F(c), F(corner), F(d));
            }
            else Poly(look, w.face, F(a), F(b), F(c), F(d));
            var middle = new Vector3(0f, 0f, 0f);
            var inward = w.from + w.along * h.at + Vector3.up * ((h.sill + h.Top) * 0.5f) - (F(a) + F(b)) * 0.5f + middle;
            Poly(look, inward, F(a), F(b), Back(w, b.x, b.y), Back(w, a.x, a.y));
        }
        if (h.sill >= 0.05f) Poly(h.trim, Vector3.up, On(w, h.From - 0.04f, h.sill, proud + 0.05f), On(w, h.To + 0.04f, h.sill, proud + 0.05f), Back(w, h.To, h.sill), Back(w, h.From, h.sill));
        if (h.sill >= 0.05f) Poly(h.trim, w.face, On(w, x0, y0, proud), On(w, x1, y0, proud), On(w, x1, h.sill, proud), On(w, x0, h.sill, proud));
        if (h.glass == null) return;
        Vector3 G(Vector2 p) => Vector3.Lerp(On(w, p.x, p.y, 0f), Back(w, p.x, p.y), 0.42f);
        var pane = new Vector3[line.Count];
        for (int k = 0; k < line.Count; k++) pane[k] = G(line[k]);
        if (parts < 6)
        {
            Both(h.glass, pane);
            return;
        }
        var heart = new Vector2(h.at, h.round ? h.Spring : (h.sill + h.Top) * 0.5f);
        var all = new List<Vector2>(line) { line[0] };
        for (int k = 1; k < all.Count; k++) Both(k % 3 == 0 ? Pick(Glasses, w.seed + Mathf.RoundToInt(h.at * 7f), k, 8417) : h.glass, G(heart), G(all[k - 1]), G(all[k]));
        Solid(SolidShape.Box, h.bars, G(new Vector2(h.at, (h.sill + h.Top) * 0.5f)), new Vector3(0.05f, h.high, 0.05f), Facing(w));
        Solid(SolidShape.Box, h.bars, G(new Vector2(h.at, h.Spring)), new Vector3(h.wide, 0.05f, 0.05f), Facing(w));
    }

    static float Facing(ConeWallForm w) => Mathf.Atan2(-w.along.z, w.along.x) * Mathf.Rad2Deg;

    void Lined(ConeWallForm w)
    {
        float top = w.lineHigh > 0f ? w.lineHigh : w.high;
        const float low = 0.55f;
        var bare = new List<ConeHole>();
        foreach (var h in w.holes) bare.Add(new ConeHole { at = h.at, sill = h.sill, wide = h.wide, high = h.high, round = false, border = 0f });
        foreach (var (y0, y1, look) in new[] { (0f, low, w.innerLow ?? Sheen), (low, top, w.inner) })
            foreach (var c in Without(new ConeCell(0.1f, y0, w.length - 0.2f, y1 - y0), bare))
                Poly(look, -w.face, Back(w, c.xMin, c.yMin), Back(w, c.xMax, c.yMin), Back(w, c.xMax, c.yMax), Back(w, c.xMin, c.yMax));
        foreach (var h in w.holes)
        {
            if (!h.round) continue;
            var line = Outline(h, 9);
            for (int k = 2; k < line.Count - 1; k++)
            {
                Vector2 a = line[k - 1], b = line[k];
                Poly(w.inner, -w.face, Back(w, a.x, a.y), Back(w, b.x, b.y), Back(w, b.x, h.Top), Back(w, a.x, h.Top));
            }
        }
    }

    public void Steps(Vector3 foot, Vector3 along, float rise, int count, float run, float wide, Func<int, string> look, float under = 0.5f, bool solid = false)
    {
        var side = Vector3.Cross(Vector3.up, along) * (wide * 0.5f);
        float each = rise / count, tread = run / count;
        for (int k = 0; k < count; k++)
        {
            Vector3 a = foot + along * (tread * k) + Vector3.up * (each * k), b = a + Vector3.up * each, c = b + along * tread;
            string l = look(k);
            Poly(l, -along, a - side, a + side, b + side, b - side);
            Poly(l, Vector3.up, b - side, b + side, c + side, c - side);
            float d0 = solid ? foot.y : a.y - under, d1 = solid ? foot.y : a.y + each - under;
            foreach (float e in new[] { -1f, 1f })
                Poly(l, side * e, Drop(b + side * e, d0), b + side * e, c + side * e, Drop(c + side * e, d1));
            if (!solid) Poly(l, Vector3.down, Drop(b - side, d0), Drop(b + side, d0), Drop(c + side, d1), Drop(c - side, d1));
        }
    }

    static Vector3 Drop(Vector3 p, float y) => new(p.x, y, p.z);

    public void OhiaTree(Vector3 foot, float high, int seed, float bloom = 0.5f)
    {
        float lean = 360f * U(seed, 1, 8421);
        var fork = foot + Vector3.up * (high * 0.42f) + Way(lean) * (high * 0.1f);
        Bar(TreeFern, foot - Vector3.up * 0.2f, fork, high * 0.07f + 0.05f, SolidShape.Round);
        int limbs = high > 8f ? 9 : high > 3f ? 5 : 4;
        for (int k = 0; k < limbs; k++)
        {
            float a = lean + 360f * (k + 0.6f * U(seed, k, 8423)) / limbs;
            var tip = fork + Way(a) * (high * (0.26f + 0.12f * U(seed, k, 8425))) + Vector3.up * (high * (0.2f + 0.24f * U(seed, k, 8427)));
            Bar(TreeFern, fork, tip, high * 0.035f + 0.03f, SolidShape.Round);
            Clump(tip, new Vector3(high * 0.27f, high * 0.17f, high * 0.27f), seed * 13 + k, bloom);
        }
        Clump(fork + Vector3.up * (high * 0.42f), new Vector3(high * 0.3f, high * 0.18f, high * 0.3f), seed * 13 + 9, bloom);
    }

    public void Clump(Vector3 middle, Vector3 size, int seed, float bloom, string leaf = CityLooks.LeafDeep, string light = CityLooks.Leaf, string flower = CityLooks.FlameDeep)
    {
        As(GrownShown.Plain, () => Turned(middle, new[] { new Vector2(0f, -size.y * 0.7f), new Vector2(size.x * 0.8f, 0f), new Vector2(0f, size.y * 0.85f) }, 5, bloom > 0.4f ? flower : leaf));
        As(GrownShown.Whole, () =>
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(80f * size.x + 45f), 45, 125);
            for (int k = 0; k < n; k++)
            {
                float a = 6.283f * U(seed, k, 8431), up = Mathf.Lerp(-0.6f, 1f, U(seed, k, 8433)), c = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up)), deep = 0.55f + 0.5f * U(seed, k, 8435);
                var way = new Vector3(Mathf.Cos(a) * c, up, Mathf.Sin(a) * c);
                var p = middle + Vector3.Scale(way, size) * deep;
                float wide = 0.095f + 0.12f * size.x;
                bool red = up > -0.1f && deep > 0.8f && U(seed, k, 8437) < bloom;
                string look = red ? (U(seed, k, 8439) < 0.65f ? flower : CityLooks.Flame) : U(seed, k, 8439) < 0.6f ? leaf : light;
                var spin = Quaternion.Euler(360f * U(seed, k, 8441), 360f * U(seed, k, 8443), 0f);
                Vector3 u = spin * Vector3.right * (wide * 0.6f), v = spin * Vector3.forward * (wide * 0.42f), nrm = (way + Vector3.up * 0.4f).normalized;
                Leafy(look, nrm, p - u, p + v, p + u, p - v);
            }
        });
    }

    void Leafy(string look, Vector3 n, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        var g = Skin(look);
        int first = g.vertices.Count;
        foreach (var q in new[] { a, b, c, d })
        {
            g.vertices.Add(at + turn * q);
            g.normals.Add(turn * n);
        }
        foreach (int i in new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }) g.triangles.Add(first + i);
    }

    public void FernPlant(Vector3 foot, float high, int seed)
    {
        As(GrownShown.Plain, () => Turned(foot, new[] { new Vector2(high * 0.2f, 0f), new Vector2(high * 0.7f, high * 0.5f), new Vector2(0f, high * 0.7f) }, 5, CityLooks.Leaf));
        As(GrownShown.Whole, () =>
        {
            for (int k = 0; k < 8; k++)
            {
                var way = Way(45f * k + 30f * U(seed, k, 8451));
                var side = new Vector3(way.z, 0f, -way.x) * (high * 0.12f);
                Vector3 mid = foot + way * (high * 0.42f) + Vector3.up * (high * (0.6f + 0.25f * U(seed, k, 8453))), tip = foot + way * (high * 0.95f) + Vector3.up * (high * 0.32f);
                string look = U(seed, k, 8455) < 0.6f ? CityLooks.Leaf : CityLooks.LeafLight;
                Leafy(look, (Vector3.up - way * 0.4f).normalized, foot, mid - side, mid + side, foot);
                Leafy(look, (Vector3.up + way * 0.5f).normalized, mid - side, tip, mid + side, mid);
            }
        });
    }

    public void Lamp(Vector3 foot, float high, int seed, string glass = null)
    {
        glass ??= Amber;
        float w = high > 1.2f ? 0.24f : 0.2f;
        Block(Lava, foot + new Vector3(-w, -0.25f, -w), foot + new Vector3(w, high, w), w * 0.42f, w * 0.42f, Clinker);
        Lantern(foot + Vector3.up * high, 0.3f, glass);
        _ = seed;
    }

    public void Lantern(Vector3 foot, float size, string glass)
    {
        float w = size * 0.5f;
        Turned(foot, new[] { new Vector2(w * 0.7f, 0f), new Vector2(w, size * 0.35f), new Vector2(w * 0.85f, size * 0.8f), new Vector2(w * 0.3f, size * 1.2f), new Vector2(w * 0.32f, size * 1.4f), new Vector2(0f, size * 1.4f) }, 8, glass);
        Lit(foot + Vector3.up * (size * 0.6f), within ? Mathf.Max(0.5f, size * 1.5f) : size * 1.15f, within ? CityLooks.HomeFlameHigh : glass == Amber ? CityLooks.Glow : glass);
    }

    public void Float(Vector3 hook, float drop, float size, string glass, bool lit = false)
    {
        Solid(SolidShape.Box, CityLooks.Rope, hook + Vector3.down * (drop * 0.5f), new Vector3(0.02f, drop, 0.02f));
        r.Handled(lit ? null : HandWords.Float, () => Ball(hook + Vector3.down * (drop + size * 0.5f), size, glass));
        if (lit) Lit(hook + Vector3.down * (drop + size * 0.5f), size * 1.3f, glass == Amber ? CityLooks.Glow : glass);
    }

    public void Floats(Vector3 a, Vector3 b, float sag, int count, int seed, float size = 0.24f, float litShare = 0.35f)
    {
        Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int k = 0; k < 6; k++) Bar(CityLooks.Rope, P(k / 6f), P((k + 1f) / 6f), 0.028f);
        for (int k = 0; k < count; k++) Float(P((k + 0.5f) / count), 0.05f + 0.35f * U(seed, k, 8461), size * (0.7f + 0.6f * U(seed, k, 8463)), Pick(Glasses, seed, k, 8465), U(seed, k, 8467) < litShare);
    }

    public void Washing(Vector3 a, Vector3 b, float sag, int count, int seed)
    {
        Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int k = 0; k < 5; k++) Bar(CityLooks.Rope, P(k / 5f), P((k + 1f) / 5f), 0.026f);
        string[] cloths = { CityLooks.Linen, CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Indigo, CityLooks.Linen, CityLooks.Madder };
        for (int k = 0; k < count; k++)
        {
            float t0 = (k + 0.12f) / count, t1 = (k + 0.4f + 0.5f * U(seed, k, 8471)) / count, drop = 0.5f + 0.65f * U(seed, k, 8473);
            Vector3 p = P(t0), q = P(t1), blown = new Vector3(0.1f, 0f, 0.06f) * U(seed, k, 8475);
            Both(Pick(cloths, seed, k, 8477), p, q, q + Vector3.down * drop + blown, p + Vector3.down * (drop * 0.96f) + blown);
        }
    }
}
