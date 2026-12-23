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

    const float NicheDeep = 0.24f;

    public static void Wall(KitRecipe r, Vector3 a, Vector3 b, float y0, float y1, Vector3 outward, SaltWalling f)
    {
        var s = new Shape(r);
        var way = b - a;
        way.y = 0f;
        float length = way.magnitude;
        way /= length;
        Vector3 Out(float u, float y) => new Vector3(a.x, 0f, a.z) + way * u + Vector3.up * y - outward * (f.batter * (y - y0));
        Vector3 In(float u, float y) => new Vector3(a.x, 0f, a.z) + way * u + Vector3.up * y - outward * f.thick;
        Vector3 Back(float u, float y) => In(u, y) + outward * NicheDeep;
        void Side(bool outer)
        {
            var cuts = new SortedSet<float> { 0f, length };
            foreach (var h in f.holes)
            {
                if (outer && h.kind == HoleKind.Niche) continue;
                int n = !h.Arched ? 1 : h.wide > 2.4f ? 12 : h.wide > 0.9f ? 8 : 4;
                for (int i = 0; i <= n; i++) cuts.Add(Mathf.Clamp(Mathf.Lerp(h.From, h.To, (float)i / n), 0f, length));
            }
            float u0 = -1f;
            foreach (float u1 in cuts)
            {
                if (u0 >= 0f && u1 - u0 > 1e-4f)
                {
                    float m = (u0 + u1) * 0.5f;
                    var over = f.holes.FindAll(h => m > h.From && m < h.To && !(outer && h.kind == HoleKind.Niche));
                    over.Sort((p, q) => p.y.CompareTo(q.y));
                    float ya = y0, yb = y0;
                    void Solid(float ta, float tb)
                    {
                        if (ta - ya < 1e-3f && tb - yb < 1e-3f) return;
                        if (outer) s.Quad(f.outside, Out(u0, ya), Out(u1, yb), Out(u1, tb), Out(u0, ta), outward);
                        else s.Quad(f.inside, In(u0, ya), In(u1, yb), In(u1, tb), In(u0, ta), -outward);
                    }
                    foreach (var h in over)
                    {
                        Solid(Mathf.Max(y0, h.y), Mathf.Max(y0, h.y));
                        ya = Mathf.Min(y1, h.Top(u0));
                        yb = Mathf.Min(y1, h.Top(u1));
                        if (!outer) Reveal(h, u0, u1);
                    }
                    Solid(y1, y1);
                }
                u0 = u1;
            }
        }
        void Reveal(Hole h, float u0, float u1)
        {
            bool niche = h.kind == HoleKind.Niche;
            Vector3 Far(float u, float y) => niche ? Back(u, y) : Out(u, y);
            float ta = h.Top(u0), tb = h.Top(u1);
            s.Quad(f.reveal, In(u0, ta), In(u1, tb), Far(u1, tb), Far(u0, ta), Vector3.down);
            if (h.y > y0 + 0.01f) s.Quad(f.reveal, In(u0, h.y), In(u1, h.y), Far(u1, h.y), Far(u0, h.y), Vector3.up);
            if (niche) s.Quad(f.reveal, Back(u0, h.y), Back(u1, h.y), Back(u1, tb), Back(u0, ta), -outward);
            if (u0 < h.From + 0.001f) s.Quad(f.reveal, In(u0, h.y), Far(u0, h.y), Far(u0, ta), In(u0, ta), way);
            if (u1 > h.To - 0.001f) s.Quad(f.reveal, In(u1, h.y), Far(u1, h.y), Far(u1, tb), In(u1, tb), -way);
            if (h.kind != HoleKind.Pane) return;
            Vector3 P(float u, float y) => In(u, y) + outward * (f.thick * 0.55f);
            s.Quad(Gypsum, P(u0, h.y), P(u1, h.y), P(u1, tb), P(u0, ta), outward);
            s.Quad(Gypsum, P(u0, h.y) - outward * 0.02f, P(u1, h.y) - outward * 0.02f, P(u1, tb) - outward * 0.02f, P(u0, ta) - outward * 0.02f, -outward);
        }
        Side(true);
        Side(false);
        if (f.capped) s.Quad(f.cap, Out(0f, y1), Out(length, y1), In(length, y1), In(0f, y1), Vector3.up);
        if (f.ends)
        {
            s.Quad(f.outside, Out(0f, y0), Out(0f, y1), In(0f, y1), In(0f, y0), -way);
            s.Quad(f.outside, Out(length, y0), Out(length, y1), In(length, y1), In(length, y0), way);
        }
        foreach (var h in f.holes)
        {
            if (h.kind != HoleKind.Pane) continue;
            var mid = In(h.mid, h.y + h.high * 0.5f) + outward * (f.thick * 0.55f);
            var half = new Vector3(Mathf.Abs(way.x) * h.wide * 0.5f + 0.03f, h.high * 0.5f, Mathf.Abs(way.z) * h.wide * 0.5f + 0.03f);
            r.Window(mid - half, mid + half);
            r.Glow(SolidShape.Box, CityLooks.Glow, mid, half * 1.84f, Quaternion.identity);
            var bars = new Shape(r, GrownShown.Whole);
            bars.Brick(GreyPalm, mid + outward * 0.02f, way, Vector3.up, outward, 0.03f, h.high, 0.02f);
            foreach (float at in new[] { -0.22f, 0.12f }) bars.Brick(GreyPalm, mid + Vector3.up * (at * h.high) + outward * 0.02f, way, Vector3.up, outward, h.wide, 0.03f, 0.02f);
        }
        bool Clear(float u, float y, float wide, float high)
        {
            foreach (var h in f.holes)
                if (h.kind != HoleKind.Niche && u + wide * 0.5f > h.From - 0.1f && u - wide * 0.5f < h.To + 0.1f && y + high * 0.5f > h.y - 0.1f && y - high * 0.5f < h.y + h.high + 0.1f) return false;
            return u - wide * 0.5f > 0.02f && u + wide * 0.5f < length - 0.02f;
        }
        var near = new Shape(r, GrownShown.Whole);
        var upward = (Vector3.up - outward * f.batter).normalized;
        int blocks = Mathf.RoundToInt(length * (y1 - y0) * f.proud * 4f);
        for (int k = 0; k < blocks; k++)
        {
            float wide = 0.42f + 0.4f * U(f.seed, k, 8101), high = 0.3f, y = y0 + 0.15f + 0.3f * Mathf.Floor(U(f.seed, k, 8103) * (y1 - y0 - 0.3f) / 0.3f), u = U(f.seed, k, 8105) * length;
            if (!Clear(u, y, wide, high)) continue;
            string look = U(f.seed, k, 8107) < 0.45f ? Old : U(f.seed, k, 8107) < 0.8f ? Pillar : f.outside;
            near.Brick(look, Out(u, y), way, upward, outward, wide, high - 0.02f, 0.015f + 0.03f * U(f.seed, k, 8109));
        }
        void Band(string look, float from, float reach, float proud, int salt, float step, GrownShown shown)
        {
            var band = new Shape(r, shown);
            float High(float u) => from + reach * (0.45f + 0.35f * TestGround.Noise(u * 1.1f + f.seed, salt, 8111) + 0.3f * TestGround.Hash(Mathf.RoundToInt(u / step), f.seed, salt));
            int n = Mathf.Max(1, Mathf.CeilToInt(length / step));
            for (int i = 0; i < n; i++)
            {
                float p = length * i / n, q = length * (i + 1f) / n, m = (p + q) * 0.5f;
                if (!Clear(m, from + 0.05f, q - p, 0.1f) && f.holes.Exists(h => h.kind != HoleKind.Niche && h.y < from + 0.3f && m > h.From - 0.05f && m < h.To + 0.05f)) continue;
                float hp = High(p), hq = High(q);
                band.Quad(look, Out(p, from) + outward * proud, Out(q, from) + outward * proud, Out(q, hq) + outward * 0.012f, Out(p, hp) + outward * 0.012f, outward);
            }
        }
        if (f.stain > 0f) Band(Rose, y0, f.stain, 0.014f, 3, 0.7f, GrownShown.Always);
        if (f.crust > 0f) Band(Pillar, y0, f.crust, 0.02f + f.crust * 0.6f, 5, 0.32f, GrownShown.Whole);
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

    public static void Vault(KitRecipe r, float x0, float x1, float z0, float z1, float spring, float crown, float thick, string outside, string inside, int seed, bool plainEnds = false)
    {
        var s = new Shape(r);
        const int n = 14;
        float mid = (x0 + x1) * 0.5f, half = (x1 - x0) * 0.5f;
        Vector3 Arc(int i, float z, float grow)
        {
            float t = -1f + 2f * i / n, bent = Mathf.Sign(t) * Mathf.Pow(Mathf.Abs(t), 0.72f);
            float y = spring + (crown - spring) * (1f - Mathf.Pow(Mathf.Abs(bent), 2.3f));
            return new Vector3(mid + bent * (half + grow), y + grow * (1f - 0.7f * Mathf.Abs(bent)), z);
        }
        int along = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 2.4f));
        for (int i = 0; i < n; i++)
        {
            for (int k = 0; k < along; k++)
            {
                float za = Mathf.Lerp(z0, z1, (float)k / along), zb = Mathf.Lerp(z0, z1, (k + 1f) / along);
                string look = U(seed, i * 31 + k, 8121) < 0.2f ? Old : outside;
                Vector3 up = Arc(i, 0f, 1f) + Arc(i + 1, 0f, 1f) - Arc(i, 0f, 0f) - Arc(i + 1, 0f, 0f);
                s.Quad(look, Arc(i, za, thick), Arc(i + 1, za, thick), Arc(i + 1, zb, thick), Arc(i, zb, thick), up);
            }
            Vector3 inward = new Vector3(mid, spring - 1f, 0f) - (Arc(i, 0f, 0f) + Arc(i + 1, 0f, 0f)) * 0.5f;
            s.Quad(inside, Arc(i, z0, 0f), Arc(i + 1, z0, 0f), Arc(i + 1, z1, 0f), Arc(i, z1, 0f), inward);
            if (plainEnds) continue;
            s.Quad(Pillar, Arc(i, z0, 0f), Arc(i + 1, z0, 0f), Arc(i + 1, z0, thick), Arc(i, z0, thick), Vector3.back);
            s.Quad(Pillar, Arc(i, z1, 0f), Arc(i + 1, z1, 0f), Arc(i + 1, z1, thick), Arc(i, z1, thick), Vector3.forward);
        }
    }

    public static float VaultHigh(float x, float x0, float x1, float spring, float crown)
    {
        float t = Mathf.Clamp01(Mathf.Abs(x - (x0 + x1) * 0.5f) / ((x1 - x0) * 0.5f));
        return spring + (crown - spring) * (1f - Mathf.Pow(t, 2.3f));
    }

    public static void EndWall(KitRecipe r, float x0, float x1, float z, float thick, float spring, float crown, bool front, string outside, string inside, float y0, params Hole[] holes)
    {
        var s = new Shape(r);
        var cuts = new SortedSet<float>();
        for (int i = 0; i <= 14; i++) cuts.Add(Mathf.Lerp(x0, x1, i / 14f));
        foreach (var h in holes)
            for (int i = 0; i <= 6; i++) cuts.Add(Mathf.Lerp(h.From, h.To, i / 6f));
        float zo = front ? z : z + thick, zi = front ? z + thick : z;
        Vector3 o = front ? Vector3.back : Vector3.forward;
        float High(float x) => VaultHigh(x, x0, x1, spring, crown);
        float a = float.NaN;
        foreach (float b in cuts)
        {
            if (!float.IsNaN(a) && b - a > 1e-4f)
            {
                float m = (a + b) * 0.5f, ya = y0, yb = y0;
                void Solid(float ta, float tb)
                {
                    if (ta - ya < 1e-3f && tb - yb < 1e-3f) return;
                    s.Quad(outside, new(a, ya, zo), new(b, yb, zo), new(b, tb, zo), new(a, ta, zo), o);
                    s.Quad(inside, new(a, ya, zi), new(b, yb, zi), new(b, tb, zi), new(a, ta, zi), -o);
                }
                foreach (var h in holes)
                {
                    if (m < h.From || m > h.To) continue;
                    Solid(h.y, h.y);
                    ya = h.Top(a);
                    yb = h.Top(b);
                    s.Quad(Pillar, new(a, ya, zo), new(b, yb, zo), new(b, yb, zi), new(a, ya, zi), Vector3.down);
                    if (h.y > y0 + 0.01f) s.Quad(Pillar, new(a, h.y, zo), new(b, h.y, zo), new(b, h.y, zi), new(a, h.y, zi), Vector3.up);
                    if (a < h.From + 1e-3f) s.Quad(Pillar, new(a, h.y, zo), new(a, ya, zo), new(a, ya, zi), new(a, h.y, zi), Vector3.right);
                    if (b > h.To - 1e-3f) s.Quad(Pillar, new(b, h.y, zo), new(b, yb, zo), new(b, yb, zi), new(b, h.y, zi), Vector3.left);
                    if (h.kind != HoleKind.Pane) continue;
                    float zm = (zo + zi) * 0.5f;
                    s.Quad(Gypsum, new(a, h.y, zm), new(b, h.y, zm), new(b, yb, zm), new(a, ya, zm), o);
                    s.Quad(Gypsum, new Vector3(a, h.y, zm) - o * 0.02f, new Vector3(b, h.y, zm) - o * 0.02f, new Vector3(b, yb, zm) - o * 0.02f, new Vector3(a, ya, zm) - o * 0.02f, -o);
                }
                Solid(High(a) + 0.02f, High(b) + 0.02f);
            }
            a = b;
        }
        foreach (var h in holes)
            if (h.kind == HoleKind.Pane) r.Glow(SolidShape.Box, CityLooks.Glow, new Vector3(h.mid, h.y + h.high * 0.5f, (zo + zi) * 0.5f), new Vector3(h.wide * 0.9f, h.high * 0.8f, 0.08f), Quaternion.identity);
    }

    public const float TowerHead = 2.7f;

    public static void WindTower(KitRecipe r, float x, float z, float wide, float y0, float y1, int seed, bool open = true)
    {
        var s = new Shape(r);
        float half = wide * 0.5f, head = Mathf.Min(TowerHead + 0.9f * U(seed, 1, 8131), (y1 - y0) * 0.6f), neck = y1 - head;
        var sides = new[] { (Vector3.back, Vector3.right), (Vector3.forward, Vector3.left), (Vector3.left, Vector3.back), (Vector3.right, Vector3.forward) };
        var c = new Vector3(x, 0f, z);
        const float lean = 0.012f;
        float at0 = half, at1 = half - lean * (neck - y0);
        foreach (var (o, a) in sides)
        {
            s.Quad(Block, c + o * at0 - a * at0 + Vector3.up * y0, c + o * at0 + a * at0 + Vector3.up * y0, c + o * at1 + a * at1 + Vector3.up * neck, c + o * at1 - a * at1 + Vector3.up * neck, o);
            const float t = 0.26f;
            if (open) s.Quad(Old, c + o * (at0 - t) - a * (at0 - t) + Vector3.up * y0, c + o * (at0 - t) + a * (at0 - t) + Vector3.up * y0, c + o * (at1 - t) + a * (at1 - t) + Vector3.up * neck, c + o * (at1 - t) - a * (at1 - t) + Vector3.up * neck, -o);
        }
        s.Quad(Pillar, c + new Vector3(-at1 - 0.1f, neck, -at1 - 0.1f), c + new Vector3(at1 + 0.1f, neck, -at1 - 0.1f), c + new Vector3(at1 + 0.1f, neck, -at1 + 0.16f), c + new Vector3(-at1 - 0.1f, neck, -at1 + 0.16f), Vector3.up);
        r.Begin(KitPart.Tower, Pillar);
        void Ring(float y, float high, float grow, string look)
        {
            float g = at1 + grow, t = 0.3f + grow;
            r.Box(look, c + new Vector3(-g, y, -g), c + new Vector3(g, y + high, -g + t));
            r.Box(look, c + new Vector3(-g, y, g - t), c + new Vector3(g, y + high, g));
            r.Box(look, c + new Vector3(-g, y, -g + t), c + new Vector3(-g + t, y + high, g - t));
            r.Box(look, c + new Vector3(g - t, y, -g + t), c + new Vector3(g, y + high, g - t));
        }
        Ring(neck - 0.05f, 0.2f, 0.09f, Pillar);
        float top = y1 - 0.42f, sill = neck + 0.55f;
        Ring(neck + 0.15f, 0.4f, 0f, Block);
        r.Box(Pillar, c + new Vector3(-at1 - 0.12f, top, -at1 - 0.12f), c + new Vector3(at1 + 0.12f, top + 0.2f, at1 + 0.12f));
        r.Box(Block, c + new Vector3(-at1 + 0.05f, top + 0.2f, -at1 + 0.05f), c + new Vector3(at1 - 0.05f, y1, at1 - 0.05f));
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -1f, 1f }) r.Box(Block, c + new Vector3(sx * at1 - (sx > 0f ? 0.34f : 0f), sill, sz * at1 - (sz > 0f ? 0.34f : 0f)), c + new Vector3(sx * at1 + (sx > 0f ? 0f : 0.34f), top, sz * at1 + (sz > 0f ? 0f : 0.34f)));
        int slots = wide > 2.3f ? 3 : 2;
        foreach (var (o, a) in sides)
        {
            float run = 2f * at1 - 0.68f;
            for (int i = 1; i < slots; i++) r.Add(SolidShape.Box, Block, c + o * (at1 - 0.12f) + a * (-run * 0.5f + run * i / slots) + Vector3.up * ((sill + top) * 0.5f), Around(a, 0.2f, top - sill, 0.24f), Quaternion.identity);
            int slats = Mathf.FloorToInt((top - sill) / 0.42f);
            for (int k = 0; k < slats; k++) r.Add(SolidShape.Box, k % 3 == 1 ? GreyPalm : Palm, c + o * (at1 - 0.2f) + Vector3.up * (sill + 0.25f + k * 0.42f), Around(a, run, 0.05f, 0.24f), Quaternion.AngleAxis(38f, a));
        }
        r.Add(SolidShape.Box, Old, c + Vector3.up * ((sill + top) * 0.5f), new Vector3(0.1f, top - sill, 2.6f * at1), Quaternion.Euler(0f, 45f, 0f));
        r.Add(SolidShape.Box, Old, c + Vector3.up * ((sill + top) * 0.5f), new Vector3(0.1f, top - sill, 2.6f * at1), Quaternion.Euler(0f, -45f, 0f));
        r.Begin(KitPart.Beam, GreyPalm);
        bool turned = U(seed, 2, 8133) < 0.5f;
        for (int k = 0; k < 2; k++)
        {
            float y = Mathf.Lerp(y0, neck, 0.62f + 0.3f * k);
            foreach (float s1 in new[] { -0.45f, 0.45f }) Bar(r, GreyPalm, c + (turned ? new Vector3(-half - 0.42f, y, s1 * half) : new Vector3(s1 * half, y, -half - 0.42f)), c + (turned ? new Vector3(half + 0.42f, y, s1 * half) : new Vector3(s1 * half, y, half + 0.42f)), 0.11f);
        }
    }

    static Vector3 Around(Vector3 a, float along, float high, float deep) => Mathf.Abs(a.x) > 0.5f ? new Vector3(along, high, deep) : new Vector3(deep, high, along);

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

    public static void Jar(KitRecipe r, Vector3 at, float wide, float high, string look, int sides = 10, string band = null, bool lid = false)
    {
        var g = new Grown(r) { shown = GrownShown.Whole, within = r.Within };
        float[] y = { 0f, 0.12f, 0.45f, 0.72f, 0.88f, 1f }, w = { 0.34f, 0.44f, 0.5f, 0.42f, 0.25f, 0.29f };
        g.Sheet(sides, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / sides;
            return at + new Vector3(Mathf.Cos(a) * w[j] * wide, y[j] * high, Mathf.Sin(a) * w[j] * wide);
        }, (_, j) => band != null && j == 2 ? band : look, true);
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Round, lid ? Palm : CityLooks.Opening, at + Vector3.up * (high * (lid ? 1.01f : 0.96f)), new Vector3(wide * (lid ? 0.58f : 0.46f), 0.03f, wide * (lid ? 0.58f : 0.46f)), Quaternion.identity);
    }

    public static void Basket(KitRecipe r, Vector3 at, float wide, float high, string full, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole, within = r.Within };
        g.Sheet(10, 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 10f, w = new[] { 0.36f, 0.48f, 0.5f }[j] * wide;
            return at + new Vector3(Mathf.Cos(a) * w, high * j * 0.5f, Mathf.Sin(a) * w);
        }, (_, _) => CityLooks.Plait, true);
        g.Sheet(10, 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 10f, w = new[] { 0.47f, 0.28f, 0f }[j] * wide;
            return at + new Vector3(Mathf.Cos(a) * w, high * 0.86f + (full == null ? -0.3f * high : j * wide * 0.13f), Mathf.Sin(a) * w);
        }, (_, _) => full ?? CityLooks.OldPlait, true);
    }

    public static void Barrel(KitRecipe r, Vector3 at, float wide, float high, bool open, string full = Block)
    {
        r.Begin(KitPart.Tub, Palm);
        r.Add(SolidShape.Smooth, Palm, at + Vector3.up * (high * 0.5f), new Vector3(wide, high, wide), Quaternion.identity);
        foreach (float y in new[] { 0.18f, 0.82f }) r.Add(SolidShape.Smooth, CityLooks.Rope, at + Vector3.up * (high * y), new Vector3(wide * 1.05f, 0.05f, wide * 1.05f), Quaternion.identity);
        r.Add(SolidShape.Smooth, open ? full : GreyPalm, at + Vector3.up * (high + 0.005f), new Vector3(wide * 0.88f, 0.02f, wide * 0.88f), Quaternion.identity);
    }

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
