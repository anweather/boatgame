using System.Collections.Generic;
using UnityEngine;
using static SaltParts;

// The white salt city's walls and vaults: a wall of cut block with its holes, a vault with its end walls, and the wind tower.
public static class SaltWalls
{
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
}
