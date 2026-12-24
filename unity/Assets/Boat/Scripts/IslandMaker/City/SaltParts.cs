using System;
using System.Collections.Generic;
using UnityEngine;

// The white salt city's own parts (docs/design/studies/city-from-ground/quarters/salt/kinds.md), laid into a building kit recipe: salt bears weight and never bends, so every opening is a hung chain's curve stood on its head (Hole), every long roof a vault of that curve, every wall thick, leaning in as it rises (Wall), proud here and there with a block and grown over at its foot with crust; the wind tower that is the city's mark; the lantern of gypsum on a salt post; the ladder; ropes, mats and cloth. Pink is brine and what brine gives; deep blue is sweet water and nothing else.
public static class SaltParts
{
    public const string Id = "salt", Block = "salt.saltblock", Pillar = "salt.pillar", Gypsum = "salt.gypsum", Sand = "salt.saltsand", Palm = "salt.datepalm", Bush = "salt.saltbush", Pink = "salt.pink";
    public const string Old = "salt.oldblock", Rose = "salt.roseblock", Blue = "salt.blueglaze", GreyPalm = "salt.greypalm", Frond = "salt.dryfrond", Deep = "salt.deeppink", Glass = "salt.glass", Brine = "salt.brine", Sweet = "salt.sweetwater";
    public static readonly string[] Pans = { "salt.brinepale", "salt.brinerose", "salt.brinepink", "salt.brinedeep" };

    public static readonly PlacePool[] Waters =
    {
        new(Pans[0], new Color(0.93f, 0.68f, 0.67f), 0.13f), new(Pans[1], new Color(0.91f, 0.56f, 0.59f), 0.13f), new(Pans[2], new Color(0.89f, 0.44f, 0.53f), 0.13f), new(Pans[3], new Color(0.86f, 0.26f, 0.42f), 0.13f),
        new(Sweet, new Color(0.042f, 0.25f, 0.52f), 0.35f),
    };

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * TestGround.Hash(seed * 7 + k * 13, seed - k * 5, salt);

    public enum HoleKind { Open, Pane, Niche }

    public readonly struct Hole
    {
        public readonly float mid, y, wide, high, spring;
        public readonly HoleKind kind;

        public Hole(float mid, float y, float wide, float high, float spring = -1f, HoleKind kind = HoleKind.Open)
        {
            this.mid = mid;
            this.y = y;
            this.wide = wide;
            this.high = high;
            this.spring = spring;
            this.kind = kind;
        }

        public bool Arched => spring >= 0f;
        public float From => mid - wide * 0.5f;
        public float To => mid + wide * 0.5f;

        public float Top(float u)
        {
            if (!Arched) return y + high;
            float t = Mathf.Clamp01(Mathf.Abs(u - mid) / (wide * 0.5f));
            return y + spring + (high - spring) * (1f - Mathf.Pow(t, 2.3f));
        }
    }

    public sealed class Shape
    {
        readonly Grown g;

        public Shape(KitRecipe r, GrownShown shown = GrownShown.Always, bool within = false) => g = new Grown(r) { shown = shown, within = within };

        public void Face(string look, Vector3 n, params Vector3[] p)
        {
            var skin = g.Of(look);
            int at = skin.vertices.Count;
            var normal = n.normalized;
            foreach (var v in p)
            {
                skin.vertices.Add(v);
                skin.normals.Add(normal);
            }
            for (int i = 2; i < p.Length; i++)
            {
                var cross = Vector3.Cross(p[i - 1] - p[0], p[i] - p[0]);
                if (cross.sqrMagnitude < 1e-10f) continue;
                bool turned = Vector3.Dot(cross, normal) < 0f;
                skin.triangles.Add(at);
                skin.triangles.Add(at + (turned ? i : i - 1));
                skin.triangles.Add(at + (turned ? i - 1 : i));
            }
        }

        public void Quad(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a);
            if (Vector3.Dot(n, toward) < 0f) n = -n;
            Face(look, n, a, b, c, d);
        }

        public void Brick(string look, Vector3 centre, Vector3 along, Vector3 up, Vector3 outward, float wide, float high, float proud)
        {
            Vector3 u = along * (wide * 0.5f), v = up * (high * 0.5f), o = outward * proud, f = 0.86f * u, k = 0.8f * v;
            Quad(look, centre - f - k + o, centre + f - k + o, centre + f + k + o, centre - f + k + o, outward);
            Quad(look, centre - u + v, centre + u + v, centre + f + k + o, centre - f + k + o, up + outward);
            Quad(look, centre - u - v, centre + u - v, centre + f - k + o, centre - f - k + o, outward - up);
            Quad(look, centre - u - v, centre - u + v, centre - f + k + o, centre - f - k + o, outward - along);
            Quad(look, centre + u - v, centre + u + v, centre + f + k + o, centre + f - k + o, outward + along);
        }

        public Grown Grown => g;
    }

    public static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick, SolidShape shape = SolidShape.Round)
    {
        var d = b - a;
        if (d.magnitude < 1e-3f) return;
        r.Add(shape, look, (a + b) * 0.5f, new Vector3(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d.normalized));
    }

    public static void Slat(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick, Vector3 facing)
    {
        var d = b - a;
        r.Add(SolidShape.Box, look, (a + b) * 0.5f, new Vector3(wide, d.magnitude, thick), Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(d, facing), d).normalized, d.normalized));
    }

    public static Vector3 Around(Vector3 a, float along, float high, float deep) => Mathf.Abs(a.x) > 0.5f ? new Vector3(along, high, deep) : new Vector3(deep, high, along);

    public static void Domed(KitRecipe r, Vector3 at, float reach, float high, string look, string inside, int sides, float open = 0f, float thick = 0.25f, Func<int, int, string> tiled = null)
    {
        var g = new Grown(r);
        const int rings = 9;
        Vector3 P(int i, int j, float grow)
        {
            float a = 2f * Mathf.PI * i / sides, t = Mathf.Lerp(0f, 1f - open, (float)j / rings), out_ = Mathf.Pow(1f - Mathf.Pow(t, 2.1f), 0.62f);
            return at + new Vector3(Mathf.Cos(a) * out_ * (reach + grow), t * (high + grow), Mathf.Sin(a) * out_ * (reach + grow));
        }
        g.Sheet(sides, rings, (i, j) => P(i, j, 0f), tiled ?? ((_, _) => look), true);
        if (inside != null) g.Sheet(sides, rings, (i, j) => P(i, j, -thick), (_, _) => inside, true, true);
    }

    public static void Drum(KitRecipe r, Vector3 at, float reach, float y0, float y1, float thick, string look, string inside, int sides, params (float angle, float wide, float high, float spring, float sill)[] doors)
    {
        var s = new Shape(r);
        Vector3 Way(float a) => new(Mathf.Sin(a), 0f, -Mathf.Cos(a));
        var cuts = new SortedSet<float>();
        foreach (var (angle, wide, _, _, _) in doors)
            for (int i = 0; i <= 8; i++) cuts.Add(Mathf.Repeat(angle * Mathf.Deg2Rad + (i / 4f - 1f) * wide * 0.5f / reach, 2f * Mathf.PI));
        for (int i = 0; i < sides * 4; i++)
        {
            float at_ = 2f * Mathf.PI * i / (sides * 4);
            if (Array.Exists(doors, d => Mathf.Abs(Mathf.DeltaAngle(d.angle, at_ * Mathf.Rad2Deg)) * Mathf.Deg2Rad < d.wide * 0.5f / reach + 0.02f)) continue;
            cuts.Add(at_);
        }
        var turns = new List<float>(cuts);
        int n = turns.Count;
        for (int i = 0; i < n; i++)
        {
            float a = turns[i], b = i + 1 < n ? turns[i + 1] : turns[0] + 2f * Mathf.PI, m = (a + b) * 0.5f;
            float ya = y0, yb = y0;
            void Solid(float ta, float tb)
            {
                if (ta - ya < 1e-3f && tb - yb < 1e-3f) return;
                s.Quad(look, at + Way(a) * reach + Vector3.up * ya, at + Way(b) * reach + Vector3.up * yb, at + Way(b) * reach + Vector3.up * tb, at + Way(a) * reach + Vector3.up * ta, Way(m));
                s.Quad(inside, at + Way(a) * (reach - thick) + Vector3.up * ya, at + Way(b) * (reach - thick) + Vector3.up * yb, at + Way(b) * (reach - thick) + Vector3.up * tb, at + Way(a) * (reach - thick) + Vector3.up * ta, -Way(m));
            }
            foreach (var (angle, wide, high, spring, sill) in doors)
            {
                float half = wide * 0.5f / reach, dm = Mathf.DeltaAngle(angle, m * Mathf.Rad2Deg) * Mathf.Deg2Rad, da = dm - (b - a) * 0.5f, db = dm + (b - a) * 0.5f;
                if (Mathf.Abs(dm) > half) continue;
                var h = new Hole(0f, y0 + sill, wide, high, spring);
                Solid(y0 + sill, y0 + sill);
                ya = h.Top(da * reach);
                yb = h.Top(db * reach);
                s.Quad(Pillar, at + Way(a) * reach + Vector3.up * ya, at + Way(b) * reach + Vector3.up * yb, at + Way(b) * (reach - thick) + Vector3.up * yb, at + Way(a) * (reach - thick) + Vector3.up * ya, Vector3.down);
                if (sill > 0.01f) s.Quad(Pillar, at + Way(a) * reach + Vector3.up * (y0 + sill), at + Way(b) * reach + Vector3.up * (y0 + sill), at + Way(b) * (reach - thick) + Vector3.up * (y0 + sill), at + Way(a) * (reach - thick) + Vector3.up * (y0 + sill), Vector3.up);
                if (da < -half + 0.002f) s.Quad(Pillar, at + Way(a) * reach + Vector3.up * (y0 + sill), at + Way(a) * (reach - thick) + Vector3.up * (y0 + sill), at + Way(a) * (reach - thick) + Vector3.up * ya, at + Way(a) * reach + Vector3.up * ya, Way(m + 1.57f));
                if (db > half - 0.002f) s.Quad(Pillar, at + Way(b) * reach + Vector3.up * (y0 + sill), at + Way(b) * (reach - thick) + Vector3.up * (y0 + sill), at + Way(b) * (reach - thick) + Vector3.up * yb, at + Way(b) * reach + Vector3.up * yb, Way(m - 1.57f));
            }
            Solid(y1, y1);
            s.Quad(Pillar, at + Way(a) * reach + Vector3.up * y1, at + Way(b) * reach + Vector3.up * y1, at + Way(b) * (reach - thick) + Vector3.up * y1, at + Way(a) * (reach - thick) + Vector3.up * y1, Vector3.up);
        }
    }

    public static void Stairs(KitRecipe r, Vector3 foot, Vector3 way, float wide, float rise, float run, string look = Block, bool solid = true, float under = 0f)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(rise / 0.2f));
        r.Begin(KitPart.Stair, look);
        for (int k = 0; k < n; k++)
        {
            float top = rise * (k + 1f) / n, a = run * k / n, b = run * (k + 1f) / n, low = solid ? -under : Mathf.Max(-under, top - 0.55f);
            var p = foot + way * ((a + b) * 0.5f) + Vector3.up * ((low + top) * 0.5f);
            r.Add(SolidShape.Box, k % 5 == 3 ? Old : look, p, Around(way, b - a + 0.001f, top - low, wide), Quaternion.identity);
        }
    }

    public static void Ladder(KitRecipe r, Vector3 foot, Vector3 head, float wide = 0.56f, float past = 0.9f)
    {
        r.Begin(KitPart.Beam, Palm);
        var up = (head - foot).normalized;
        var side = Vector3.Cross(up, Vector3.up).normalized * (wide * 0.5f);
        foreach (float s in new[] { -1f, 1f }) Bar(r, GreyPalm, foot + side * s - up * 0.05f, head + side * s + up * past, 0.085f);
        int rungs = Mathf.FloorToInt((head - foot).magnitude / 0.3f);
        for (int k = 1; k <= rungs; k++) Bar(r, Palm, foot + up * (k * 0.3f) - side * 1.1f, foot + up * (k * 0.3f) + side * 1.1f, 0.055f);
    }

    public static void Lantern(KitRecipe r, Vector3 at, float size, bool hung)
    {
        r.Begin(KitPart.Screen, Gypsum);
        float h = size * 0.5f;
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f }) r.Box(GreyPalm, at + new Vector3(x * h * 0.62f - 0.015f, -h, z * h * 0.62f - 0.015f), at + new Vector3(x * h * 0.62f + 0.015f, h, z * h * 0.62f + 0.015f));
        r.Box(Gypsum, at - new Vector3(h * 0.5f, h * 0.9f, h * 0.5f), at + new Vector3(h * 0.5f, h * 0.9f, h * 0.5f));
        r.Add(SolidShape.Pyramid, Palm, at + Vector3.up * (h + size * 0.16f), new Vector3(size * 0.95f, size * 0.34f, size * 0.95f), Quaternion.identity);
        r.Box(Palm, at + new Vector3(-h * 0.72f, -h - 0.04f, -h * 0.72f), at + new Vector3(h * 0.72f, -h, h * 0.72f));
        if (hung) Bar(r, CityLooks.Rope, at + Vector3.up * (h + size * 0.3f), at + Vector3.up * (h + size * 0.3f + 0.35f), 0.02f);
        r.Glow(SolidShape.Box, CityLooks.Glow, at, new Vector3(h * 1.2f, h * 1.7f, h * 1.2f), Quaternion.identity);
    }

    public static void LampPost(KitRecipe r, Vector3 foot, int seed)
    {
        r.Begin(KitPart.Post, Pillar);
        r.Box(Old, foot + new Vector3(-0.24f, -0.1f, -0.24f), foot + new Vector3(0.24f, 0.28f, 0.24f));
        r.Add(SolidShape.Pyramid, Pillar, foot + Vector3.up * 1.9f, new Vector3(0.36f, 3.4f, 0.36f), Quaternion.identity);
        r.Box(Pillar, foot + new Vector3(-0.17f, 2.26f, -0.17f), foot + new Vector3(0.17f, 2.36f, 0.17f));
        Lantern(r, foot + Vector3.up * 2.68f, 0.42f, false);
    }

    public static void Awning(KitRecipe r, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look, float sag, int seed, string stripe = null, GrownShown shown = GrownShown.Always)
    {
        var g = new Grown(r) { shown = shown };
        Vector3 P(int i, int j)
        {
            float u = i / 8f, v = j / 6f;
            var p = Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v);
            float s = 4f * u * (1f - u), t = 4f * v * (1f - v);
            return p + Vector3.down * (sag * Mathf.Max(s * 0.6f + t * 0.4f, s * t * 1.1f)) + Vector3.up * (0.03f * TestGround.Hash(i, j + seed, 8141) * s);
        }
        string L(int i, int j) => stripe != null && i % 2 == 1 ? stripe : look;
        g.Sheet(8, 6, P, L);
        g.Sheet(8, 6, P, L, false, true);
    }

    public static void Matting(KitRecipe r, Vector3 lo, float wide, float deep, bool alongX, int seed, string look = Bush, float gone = 0.12f)
    {
        r.Begin(KitPart.Panel, look);
        float run = alongX ? wide : deep;
        int n = Mathf.Max(2, Mathf.RoundToInt(run / 0.62f));
        for (int k = 0; k < n; k++)
        {
            if (U(seed, k, 8151) < gone) continue;
            float a = run * k / n, b = run * (k + 1f) / n - 0.03f, tip = 0.12f * TestGround.Hash(k, seed, 8153), y = 0.03f * TestGround.Hash(k, seed, 8155);
            string l = U(seed, k, 8157) < 0.35f ? Frond : look;
            r.Add(SolidShape.Box, l, lo + (alongX ? new Vector3((a + b) * 0.5f, y, deep * 0.5f + tip) : new Vector3(wide * 0.5f + tip, y, (a + b) * 0.5f)), alongX ? new Vector3(b - a, 0.035f, deep + 0.3f) : new Vector3(wide + 0.3f, 0.035f, b - a), Quaternion.Euler(alongX ? 0f : 1.5f * TestGround.Hash(k, seed, 8159), 0f, alongX ? 1.5f * TestGround.Hash(k, seed, 8159) : 0f));
        }
    }

    public static void Washing(KitRecipe r, Vector3 a, Vector3 b, int seed, params string[] cloths)
    {
        Bar(r, CityLooks.Rope, a, b, 0.02f);
        float length = (b - a).magnitude, u = 0.3f;
        var way = (b - a) / length;
        var s = new Shape(r, GrownShown.Whole);
        for (int k = 0; u < length - 0.5f; k++)
        {
            float wide = 0.45f + 0.6f * U(seed, k, 8161), high = 0.5f + 0.7f * U(seed, k, 8163);
            if (u + wide > length - 0.15f) break;
            string look = cloths[k % cloths.Length];
            var o = Vector3.Cross(way, Vector3.up) * (0.07f * TestGround.Hash(k, seed, 8165) + 0.05f);
            Vector3 p = a + way * u, q = a + way * (u + wide), m = (p + q) * 0.5f;
            foreach (int side in new[] { -1, 1 })
            {
                var n = Vector3.Cross(way, Vector3.up) * side;
                s.Quad(look, p, m, m + Vector3.down * high + o * 1.6f, p + Vector3.down * high * 0.97f + o, n);
                s.Quad(look, m, q, q + Vector3.down * high + o * 0.6f, m + Vector3.down * high + o * 1.6f, n);
            }
            u += wide + 0.12f + 0.3f * U(seed, k, 8167);
        }
    }

    public static void Heap(KitRecipe r, Vector3 at, float reach, float high, string look, int seed, bool whole = false, int sides = 12)
    {
        var g = new Grown(r) { shown = whole ? GrownShown.Whole : GrownShown.Always };
        g.Sheet(sides, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / sides, t = j / 5f, out_ = reach * (1f - t) * (1f + 0.13f * TestGround.Hash(i, seed, 8171) * (1f - t));
            return at + new Vector3(Mathf.Cos(a) * out_, high * (1f - Mathf.Pow(1f - t, 1.12f)) * (j == 5 ? 0.97f : 1f), Mathf.Sin(a) * out_);
        }, (_, _) => look, true);
    }

    public static void Jar(KitRecipe r, Vector3 at, float wide, float high, string look, int sides = 10, string band = null, bool lid = false) => SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, at, wide, high, look, lid ? Palm : null, band, sides);

    public static void Basket(KitRecipe r, Vector3 at, float wide, float high, string full, int seed) => SmallThings.Basket(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, at, wide, high, CityLooks.Plait, CityLooks.OldPlait, full);

    public static void Barrel(KitRecipe r, Vector3 at, float wide, float high, bool open, string full = Block) => SmallThings.Barrel(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, at, wide, high, Palm, CityLooks.Rope, open ? full : GreyPalm);

    public static void Cone(KitRecipe r, Vector3 at, float wide, float high) => r.Add(SolidShape.Cone, Pillar, at + Vector3.up * (high * 0.5f), new Vector3(wide, high, wide), Quaternion.identity);

    public static void BlueTile(KitRecipe r, Vector3 at, Vector3 outward, float size)
    {
        var s = new Shape(r);
        var a = Vector3.Cross(Vector3.up, outward);
        s.Brick(Blue, at, a, Vector3.up, outward, size, size * 1.25f, 0.03f);
        s.Brick(Blue, at + Vector3.up * (size * 0.8f), a, Vector3.up, outward, size * 0.55f, size * 0.34f, 0.028f);
        s.Brick(Pillar, at + outward * 0.028f + Vector3.down * (size * 0.2f), a, Vector3.up, outward, size * 0.34f, size * 0.4f, 0.01f);
        s.Brick(Pillar, at + outward * 0.028f + Vector3.up * (size * 0.18f), a, Vector3.up, outward, size * 0.13f, size * 0.36f, 0.01f);
    }

    public static void Wall(KitRecipe r, Vector3 a, Vector3 b, float y0, float y1, Vector3 outward, SaltWalling f) => SaltWalls.Wall(r, a, b, y0, y1, outward, f);

    public static void WindTower(KitRecipe r, float x, float z, float wide, float y0, float y1, int seed, bool open = true) => SaltWalls.WindTower(r, x, z, wide, y0, y1, seed, open);
}

public sealed class SaltWalling
{
    public string outside = SaltParts.Block, inside = SaltParts.Block, reveal = SaltParts.Pillar, cap = SaltParts.Pillar;
    public float thick = 0.42f, batter = 0.03f, proud = 0.05f, crust = 0.22f, stain;
    public int seed;
    public bool capped = true, ends = true;
    public readonly List<SaltParts.Hole> holes = new();

    public SaltWalling With(params SaltParts.Hole[] more)
    {
        holes.AddRange(more);
        return this;
    }
}
