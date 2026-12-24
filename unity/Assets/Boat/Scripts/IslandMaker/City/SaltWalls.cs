using System.Collections.Generic;
using UnityEngine;
using static SaltParts;

// The white salt city's walls and vaults: a wall of cut block with its holes, a vault with its end walls, and the wind tower.
public static class SaltWalls
{
    public const float NicheDeep = 0.24f;

    public static void Wall(KitRecipe r, Vector3 a, Vector3 b, float y0, float y1, Vector3 outward, SaltWalling f) => new SaltWallLaid(r, a, b, y0, y1, outward, f).Lay();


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
