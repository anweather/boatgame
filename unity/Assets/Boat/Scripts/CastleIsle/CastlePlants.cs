using System;
using System.Collections.Generic;
using UnityEngine;
using static CastlePlant;

// The castle island's plants (#1823), each kind at five levels (0 near, 1 some way off, 2 across the valley, 3 far, 4 over a kilometre): black pine leaning from the sea wind, red pine on the ridges, the dark glossy trees of the warm coast, the light woods cut every twenty years, the wild cherry, the planted cherry in flower, at its height and in bud, the old one on the pond's island, bamboo, and clipped azalea. As tall and as wide at every level, so nothing jumps as one walks.
public enum CastleTree { BlackPine, RedPine, Glossy, Oak, WildCherry, Cherry, CherryTall, CherryBud, OldCherry, Bamboo, Azalea, Reed }

public static class CastlePlants
{
    public const int Shapes = 2;
    static readonly Color bark = new(1f, 1f, 1f), dark = new(0.95f, 0.92f, 0.92f), leaf = new(1f, 1f, 1f), fresh = new(1.16f, 1.14f, 1.05f);

    public static readonly float[][] Upto =
    {
        new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 19f, 64f, 200f, 900f, 9000f }, new[] { 32f, 90f, 240f, 900f, 9000f }, new[] { 14f, 46f, 150f, 900f, 9000f }, new[] { 12f, 40f, 420f }, new[] { 14f, 45f, 260f },
    };

    public static float High(CastleTree t) => t switch { CastleTree.BlackPine => 10f, CastleTree.RedPine => 12f, CastleTree.Glossy => 11f, CastleTree.Oak => 10f, CastleTree.WildCherry => 11f, CastleTree.Cherry => 6.8f, CastleTree.CherryTall => 7.4f, CastleTree.CherryBud => 7f, CastleTree.OldCherry => 8.4f, CastleTree.Bamboo => 11f, CastleTree.Azalea => 0.9f, _ => 1.6f };

    public static float Wide(CastleTree t) => t switch { CastleTree.BlackPine => 4.2f, CastleTree.RedPine => 3.2f, CastleTree.Glossy => 4.4f, CastleTree.Oak => 3.7f, CastleTree.WildCherry => 4f, CastleTree.Cherry => 4.6f, CastleTree.CherryTall => 4.4f, CastleTree.CherryBud => 4.3f, CastleTree.OldCherry => 6.2f, CastleTree.Bamboo => 2.4f, CastleTree.Azalea => 0.9f, _ => 0.8f };

    public static float Stem(CastleTree t) => t switch { CastleTree.OldCherry => 0.5f, CastleTree.Bamboo or CastleTree.Azalea or CastleTree.Reed => 0f, _ => 0.24f };

    static int By(int level, int near, int mid, int far) => level == 0 ? near : level == 1 ? mid : level == 2 ? far : level == 3 ? far : Mathf.Max(1, (far + 1) / 2);

    public static CastlePlant Make(CastleTree t, int shape, int level)
    {
        var p = new CastlePlant(4000 + (int)t * 101 + shape * 17);
        switch (t)
        {
            case CastleTree.BlackPine: Pine(p, level, High(t), Wide(t), shape == 0 ? 2.6f : 1.7f, 9, dark, new Color(0.92f, 1f, 0.95f)); break;
            case CastleTree.RedPine: Pine(p, level, High(t), Wide(t), shape == 0 ? 0.7f : -0.5f, 8, new Color(1.5f, 0.98f, 0.8f), new Color(1.25f, 1.25f, 1f)); break;
            case CastleTree.Glossy: Dome(p, level, Cell.Glossy, High(t), Wide(t), 0.30f, 15, leaf, dark, 2.5f); break;
            case CastleTree.Oak: Dome(p, level, Cell.Glossy, High(t), Wide(t), 0.36f, 12, fresh, bark, 2.2f); break;
            case CastleTree.WildCherry: Dome(p, level, Cell.Wild, High(t), Wide(t), 0.34f, 12, leaf, dark, 2.1f); break;
            case CastleTree.Cherry: Spreading(p, level, Cell.Blossom, High(t), Wide(t), leaf); break;
            case CastleTree.CherryTall: Spreading(p, level, Cell.Blossom, High(t), Wide(t), new Color(1.02f, 0.94f, 0.96f)); break;
            case CastleTree.CherryBud: Spreading(p, level, Cell.Bud, High(t), Wide(t), leaf); break;
            case CastleTree.OldCherry: Weeping(p, level, High(t), Wide(t)); break;
            case CastleTree.Bamboo: Canes(p, level, High(t), Wide(t)); break;
            case CastleTree.Azalea: Clipped(p, level, shape == 0 ? new Color(1.15f, 1.2f, 1f) : new Color(1.5f, 1.3f, 1f)); break;
            default: Reeds(p, level); break;
        }
        return p;
    }

    static void Pine(CastlePlant p, int level, float high, float wide, float lean, int pads, Color wood, Color needles)
    {
        var line = new[] { V(0f, -0.7f, 0f), V(lean * 0.12f, high * 0.14f, 0.06f), V(lean * 0.55f, high * 0.36f, 0.25f), V(lean * 0.72f, high * 0.58f, -0.12f), V(lean * 1.05f, high * 0.8f, -0.2f), V(lean * 1.15f, high * 0.95f, 0f) };
        Vector3 crown = On(line, 0.78f), whole = V(wide * 1.15f, high * 0.34f, wide * 1.15f);
        if (level < 2) p.Trunk(line, 0.3f, 0.05f, By(level, 10, 5, 2), By(level, 8, 5, 3), true, wood);
        else if (level < 4) p.Trunk(line, 0.3f, 0.08f, 2, 3, true, wood, 0f);
        pads = By(level, pads, pads - 1, 4);
        for (int k = 0; k < pads; k++)
        {
            float t = pads > 1 ? k / (pads - 1f) : 0f, a = k * 2.39996f + 0.7f, on = Mathf.Lerp(0.54f, 0.97f, Mathf.Pow(t, 0.8f)), reach = Mathf.Lerp(wide * 0.66f, 0.2f, t * t) * p.U(0.8f, 1.12f), r = Mathf.Lerp(wide * 0.52f, wide * 0.36f, t) * By(level, 100, 108, 150) * 0.01f;
            var mid = On(line, on) + Round(a) * reach + V(0f, 0.35f + 0.35f * t, 0f);
            if (level < 2 && k < pads - 1) p.Trunk(new[] { On(line, on - 0.06f), Vector3.Lerp(On(line, on), mid, 0.5f) + V(0f, 0.12f, 0f), mid - V(0f, 0.18f, 0f) }, 0.09f, 0.03f, 2, By(level, 5, 3, 3), true, wood * 0.9f, 0f, 0.5f);
            int cards = By(level, 7, 4, 2);
            for (int i = 0; i < cards; i++)
            {
                float b = a + i * 2f * Mathf.PI / cards + p.U(-0.25f, 0.25f);
                bool standing = level >= 2 ? i == 0 : i % 7 >= 4 || (level == 1 && i == 3);
                if (standing) p.Card(Cell.Pine, mid - V(0f, r * 0.42f, 0f), Vector3.up + Round(b) * 0.12f, Round(b), r * 0.95f, r * 2.1f, crown, whole, needles, false, 0.25f);
                else p.Card(level == 0 ? Cell.PineBough : Cell.Pine, mid - Round(b) * (r * 0.2f), Round(b) + V(0f, p.U(0.02f, 0.3f), 0f), Vector3.up, r * 1.25f, r * 1.3f, crown, whole, needles, level == 0, 0.25f);
            }
        }
    }

    static void Dome(CastlePlant p, int level, Cell cell, float high, float wide, float bare, int clumps, Color c, Color wood, float leaves)
    {
        var line = new[] { V(0f, -0.7f, 0f), V(p.U(-0.2f, 0.2f), high * 0.22f, 0.1f), V(p.U(-0.4f, 0.4f), high * 0.45f, 0f), V(0f, high * 0.8f, 0.1f) };
        Vector3 crown = V(0f, high * (bare + (1f - bare) * 0.42f), 0f), whole = V(wide, high * (1f - bare) * 0.56f, wide);
        if (level < 2)
        {
            p.Trunk(line, 0.27f, 0.07f, By(level, 7, 4, 2), By(level, 8, 5, 3), false, wood);
            for (int k = 0; k < By(level, 7, 4, 0); k++)
            {
                float a = k * 2.39996f, on = 0.36f + 0.07f * k;
                Vector3 from = On(line, on), to = crown + Round(a) * (wide * 0.62f) + V(0f, whole.y * (k * 0.16f - 0.35f), 0f);
                p.Trunk(new[] { from, Vector3.Lerp(from, to, 0.45f) - V(0f, 0.1f, 0f), to }, 0.11f, 0.03f, 3, By(level, 5, 3, 3), false, wood * 0.85f, 0f, 0.45f);
            }
        }
        int n = level == 2 ? 6 : By(level, clumps, clumps - 3, 1), each = level == 2 ? 3 : By(level, 9, 5, 8);
        if (level == 2) p.Trunk(line, 0.27f, 0.1f, 1, 3, false, wood, 0f);
        for (int k = 0; k < n; k++)
        {
            float a = k * 2.39996f + 1f, up = n == 1 ? 0f : Mathf.Lerp(-0.72f, 0.86f, (k + 0.5f) / n), out_ = n == 1 ? 0f : Mathf.Sqrt(1f - up * up) * p.U(0.55f, 0.72f);
            var mid = crown + V(Round(a).x * out_ * whole.x, up * whole.y * 0.82f, Round(a).z * out_ * whole.z);
            float r = n == 1 ? wide : wide * p.U(0.4f, 0.52f) * (level == 2 ? 1.12f : 1f);
            p.Clump(cell, mid, n == 1 ? whole * 0.95f : V(r, r * 0.75f, r), each, n == 1 ? wide * 1.42f : (level == 2 ? 1.85f : By(level, 100, 138, 0) * 0.01f) * leaves, crown, whole, c, level == 0, n == 1 ? 0.5f : 0.35f);
        }
    }

    static void Spreading(CastlePlant p, int level, Cell cell, float high, float wide, Color c)
    {
        float fork = high * 0.24f;
        Vector3 crown = V(0f, high * 0.60f, 0f), whole = V(wide, high * 0.36f, wide);
        float lean = p.U(-0.3f, 0.3f);
        if (level < 2) p.Trunk(new[] { V(0f, -0.6f, 0f), V(lean * 0.4f, fork * 0.5f, 0.05f), V(lean, fork, 0f), V(lean, fork + 0.35f, 0f) }, 0.27f, 0.2f, By(level, 5, 3, 2), By(level, 9, 5, 3), false, dark, 0.45f);
        else if (level < 4) p.Trunk(new[] { V(0f, -0.6f, 0f), V(lean, high * 0.5f, 0f) }, 0.26f, 0.12f, 1, 3, false, dark, 0f);
        int boughs = 7;
        var tips = new List<Vector3> { V(lean, high * 0.86f, 0f), V(lean + 0.5f, high * 0.72f, 0.5f) };
        for (int k = 0; k < boughs; k++)
        {
            float a = k * 2f * Mathf.PI / boughs + p.U(-0.25f, 0.25f), far = wide * p.U(0.62f, 0.78f), rise = high * p.U(0.46f, 0.62f);
            Vector3 from = V(lean, fork + 0.12f, 0f), knee = from + Round(a) * (far * 0.45f) + V(0f, rise - fork - 0.35f, 0f), tip = V(lean, rise, 0f) + Round(a) * far;
            if (level < 2)
            {
                p.Trunk(new[] { from, Vector3.Lerp(from, knee, 0.55f) + V(0f, 0.12f, 0f), knee, tip }, 0.135f, 0.03f, By(level, 5, 3, 2), By(level, 6, 3, 3), false, dark, 0.2f, 0.55f);
                if (level == 0) p.Trunk(new[] { knee, knee + Round(a + 0.8f) * (far * 0.3f) + V(0f, 0.55f, 0f), knee + Round(a + 0.9f) * (far * 0.5f) + V(0f, 0.8f, 0f) }, 0.06f, 0.02f, 2, 4, false, dark, 0f, 0.55f);
            }
            tips.Add(tip + V(0f, 0.12f, 0f));
            tips.Add(knee + Round(a + 0.85f) * (far * 0.42f) + V(0f, 0.75f, 0f));
            if (k % 2 == 0) tips.Add(knee + V(0f, 0.95f, 0f));
        }
        if (level >= 2)
        {
            if (level == 2)
                for (int k = 0; k < 5; k++) p.Clump(cell, crown + V(Round(k * 1.257f).x * wide * 0.5f, high * (k == 4 ? 0.16f : 0.02f), Round(k * 1.257f).z * wide * 0.5f) * (k == 4 ? 0.98f : 1f), V(wide * 0.5f, high * 0.14f, wide * 0.5f), 4, wide * 0.82f, crown, whole, c, false, 0.25f, 0.4f);
            else p.Clump(cell, crown, whole * 0.92f, level == 3 ? 9 : 4, wide * 1.3f, crown, whole, c, false, 0.4f, 0.4f);
            return;
        }
        foreach (var t in tips) p.Clump(cell, t, V(1.35f, 0.75f, 1.35f), By(level, 8, 4, 0), By(level, 165, 235, 0) * 0.01f, crown, whole, c, level == 0, 0.12f, 0.5f);
    }

    static void Weeping(CastlePlant p, int level, float high, float wide)
    {
        Vector3 crown = V(0f, high * 0.52f, 0f), whole = V(wide, high * 0.5f, wide);
        p.Trunk(new[] { V(-0.5f, -0.6f, 0f), V(-0.35f, high * 0.16f, 0.1f), V(0.25f, high * 0.36f, 0f), V(0.1f, high * 0.6f, -0.15f), V(0.3f, high * 0.86f, 0f) }, 0.55f, 0.1f, By(level, 9, 5, 2), By(level, 10, 6, 3), false, dark, 0.5f);
        p.Clump(Cell.Blossom, V(0.2f, high * 0.9f, 0f), V(1.8f, 0.9f, 1.8f), By(level, 14, 8, 5), By(level, 180, 240, 340) * 0.01f, crown, whole, leaf, level == 0, 0.1f);
        int boughs = By(level, 14, 12, 7);
        for (int k = 0; k < boughs; k++)
        {
            float a = k * 2.39996f, t = k / (boughs - 1f), far = wide * Mathf.Lerp(0.95f, 0.5f, t) * p.U(0.85f, 1.05f), from = Mathf.Lerp(0.36f, 0.82f, t);
            Vector3 start = V(0.2f, high * from, 0f), top = start + Round(a) * (far * 0.55f) + V(0f, high * 0.13f, 0f), end = start + Round(a) * far - V(0f, high * 0.02f, 0f);
            if (level < 2) p.Trunk(new[] { start, top, end }, 0.13f, 0.03f, By(level, 5, 3, 2), By(level, 6, 3, 3), false, dark, 0f, 0.5f);
            int falls = By(level, 5, 3, 1);
            for (int i = 0; i < falls; i++)
            {
                var at = On(new[] { start, top, end }, Mathf.Lerp(0.42f, 1f, (i + 1f) / falls)) + Round(a + 1.57f) * p.U(-0.7f, 0.7f);
                float down = Mathf.Min(at.y - 1.7f, high * p.U(0.24f, 0.42f)) + 0.2f;
                for (int s = 0; s < By(level, 3, 2, 2); s++) p.Card(Cell.Blossom, at + V(0f, 0.25f, 0f), V(Round(a).x * 0.16f, -1f, Round(a).z * 0.16f), Round(a + s * 1.05f), down, Mathf.Max(1.1f, down * 0.62f) * By(level, 100, 125, 190) * 0.01f, crown, whole, leaf, level == 0, 1f);
                p.Clump(Cell.Blossom, at, V(0.9f, 0.5f, 0.9f), By(level, 4, 2, 1), By(level, 130, 180, 300) * 0.01f, crown, whole, leaf, level == 0, 0.1f);
            }
        }
    }

    static void Canes(CastlePlant p, int level, float high, float wide)
    {
        Vector3 crown = V(0f, high * 0.66f, 0f), whole = V(wide, high * 0.42f, wide);
        int canes = By(level, 9, 7, 0);
        for (int k = 0; k < canes; k++)
        {
            float a = k * 2.39996f, foot = wide * 0.62f * Mathf.Sqrt((k + 0.5f) / canes), tall = high * p.U(0.74f, 1f), bend = tall * p.U(0.06f, 0.2f);
            var c = Color.Lerp(new Color(0.24f, 0.33f, 0.09f), new Color(0.44f, 0.47f, 0.16f), p.U());
            Vector3 Up(float t) => Round(a) * (foot + bend * t * t * t) + V(0f, tall * t - 0.3f, 0f);
            p.Cane(new[] { Up(0f), Up(0.35f), Up(0.7f), Up(1f) }, 0.05f, 0.012f, By(level, 8, 3, 2), By(level, 6, 3, 3), c);
            for (int i = 0; i < By(level, 6, 4, 0); i++)
            {
                float t = Mathf.Lerp(0.42f, 0.98f, (i + p.U()) / By(level, 6, 4, 1)), w = a + p.U(-2.2f, 2.2f);
                p.Card(Cell.Bamboo, Up(t), Round(w) + V(0f, p.U(-0.35f, 0.35f), 0f), Vector3.up + Round(w + 1f) * p.U(-0.6f, 0.6f), By(level, 155, 215, 0) * 0.01f, By(level, 150, 210, 0) * 0.01f, crown, whole, leaf, level == 0, 0.9f);
            }
        }
        if (level >= 2) p.Clump(Cell.Bamboo, crown, whole, level < 4 ? 7 : 3, wide * 1.8f, crown, whole, leaf, false, 0.6f, 0.6f);
    }

    static void Clipped(CastlePlant p, int level, Color c)
    {
        int n = By(level, 34, 16, 6);
        for (int k = 0; k < n; k++)
        {
            float up = Mathf.Lerp(0.02f, 0.97f, (k + 0.5f) / n), out_ = Mathf.Sqrt(1f - up * up), l = By(level, 52, 72, 110) * 0.01f, tone = p.U(0.88f, 1.1f);
            var n1 = V(Round(k * 2.39996f).x * out_, up, Round(k * 2.39996f).z * out_);
            var at = V(n1.x * 0.7f, n1.y * 0.56f, n1.z * 0.7f);
            var way = Vector3.Cross(n1, V(p.U(-1f, 1f), p.U(-0.2f, 1f), p.U(-1f, 1f)));
            p.Card(Cell.Glossy, at - way.normalized * (l * 0.5f), way, n1, l, l, V(0f, 0.1f, 0f), V(0.8f, 0.62f, 0.8f), new Color(c.r * tone, c.g * tone, c.b * tone, 1f), false, 0.08f);
        }
    }

    static void Reeds(CastlePlant p, int level)
    {
        for (int k = 0; k < By(level, 9, 5, 2); k++) p.Card(Cell.Bamboo, Round(k * 2.4f) * 0.18f - V(0f, 0.1f, 0f), Vector3.up + Round(k * 2.4f) * p.U(0.1f, 0.5f), Round(k * 2.4f + 1.57f), p.U(1f, 1.5f), By(level, 80, 110, 150) * 0.01f, V(0f, 0.6f, 0f), V(1f, 1f, 1f), new Color(1.25f, 1.15f, 0.8f), level == 0, 0.8f);
    }
}
