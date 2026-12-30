using System.Collections.Generic;
using UnityEngine;
using static CastlePlant;

// The castle island's plants (#1823), each kind in several forms, each form at five levels (0 near, 1 some way off, 2 across the valley, 3 far, 4 over a kilometre): black pine in seven forms as the sea wind made them, red pine on the ridges, two dark evergreens of the warm coast, the light oak cut every twenty years, the wild cherry, the planted cherry in flower, at its height and in bud, the old weeping one on the pond's island, bamboo, clipped azalea, scrub, grass on the walls and rice just planted. A tree is its boughs with round clouds of leaves at their ends (CastlePlantForms says where); the clouds are the same at every level, so nothing jumps as one walks.
public enum CastleIsleTree { BlackPine, RedPine, Glossy, Camphor, Oak, WildCherry, Cherry, CherryTall, CherryBud, OldCherry, Bamboo, Azalea, Reed, Scrub, Rice, Tuft, Hanging, Stone }

public static class CastlePlants
{
    readonly struct Kind
    {
        public readonly float high, wide, stem;
        public readonly int forms;
        public readonly float[] upto;
        public Kind(float high, float wide, float stem, int forms, params float[] upto) => (this.high, this.wide, this.stem, this.forms, this.upto) = (high, wide, stem, forms, upto);
    }

    static Kind Tree(float high, float wide, int forms) => new(high, wide, 0.24f, forms, 15f, 50f, 160f, 900f, 9000f);

    static readonly Kind[] kinds =
    {
        Tree(10f, 5.2f, 7), Tree(12f, 3.8f, 4), Tree(10.5f, 4.6f, 3), Tree(12.5f, 5f, 3), Tree(9.5f, 4f, 3), Tree(10.5f, 4.2f, 3), Tree(6.8f, 4.6f, 3), Tree(7.4f, 4.4f, 3), Tree(7f, 4.3f, 2), new(8.4f, 6.2f, 0.5f, 1, 34f, 90f, 240f, 900f, 9000f),
        new(11f, 2.6f, 0f, 2, 15f, 48f, 150f, 900f, 9000f), new(0.9f, 0.9f, 0f, 2, 12f, 40f, 420f), new(1.6f, 0.8f, 0f, 1, 14f, 45f, 260f), new(1.5f, 1.5f, 0f, 3, 12f, 34f, 260f), new(0.5f, 0.8f, 0f, 2, 11f, 30f, 95f), new(0.45f, 0.4f, 0f, 2, 9f, 45f), new(0.7f, 0.6f, 0f, 1, 45f), new(0.8f, 0.8f, 0f, 3, 12f, 50f, 160f),
    };

    public static float[] Upto(CastleIsleTree t) => kinds[(int)t].upto;

    public static int Forms(CastleIsleTree t) => kinds[(int)t].forms;

    public static float High(CastleIsleTree t) => kinds[(int)t].high;

    public static float Wide(CastleIsleTree t) => kinds[(int)t].wide;

    public static float Stem(CastleIsleTree t) => kinds[(int)t].stem;

    public static int By(int level, int a, int b, int c, int d, int e) => level switch { 0 => a, 1 => b, 2 => c, 3 => d, _ => e };

    public static CastlePlant Make(CastleIsleTree t, int form, int level)
    {
        var p = new CastlePlant(4000 + (int)t * 101 + form * 17);
        float high = High(t), wide = Wide(t);
        switch (t)
        {
            case CastleIsleTree.BlackPine: CastlePlantForms.Pine(p, form, level, high, wide, Cell.Pine, new Color(0.80f, 0.76f, 0.78f), new Color(0.95f, 1f, 0.94f)); break;
            case CastleIsleTree.RedPine: CastlePlantForms.Pine(p, 7 + form, level, high, wide, Cell.RedPine, new Color(1.6f, 0.95f, 0.72f), new Color(1.05f, 1.04f, 0.9f)); break;
            case CastleIsleTree.Glossy: Round(p, form, level, Cell.Glossy, high, wide, 0.20f, 14, new Color(1.05f, 1.05f, 1f)); break;
            case CastleIsleTree.Camphor: Round(p, form, level, Cell.Camphor, high, wide, 0.22f, 16, new Color(1f, 0.98f, 0.95f)); break;
            case CastleIsleTree.Oak: Round(p, form, level, Cell.Oak, high, wide, 0.30f, 12, new Color(0.95f, 0.95f, 0.95f)); break;
            case CastleIsleTree.WildCherry: Round(p, form, level, Cell.Wild, high, wide, 0.32f, 12, new Color(0.88f, 0.86f, 0.85f)); break;
            case CastleIsleTree.Cherry: Spreading(p, level, Cell.Blossom, high, wide, new Color(0.92f, 0.89f, 0.90f)); break;
            case CastleIsleTree.CherryTall: Spreading(p, level, Cell.Blossom, high, wide, new Color(0.93f, 0.86f, 0.88f)); break;
            case CastleIsleTree.CherryBud: Spreading(p, level, Cell.Bud, high, wide, Color.white); break;
            case CastleIsleTree.OldCherry: Weeping(p, level, high, wide); break;
            case CastleIsleTree.Bamboo: Canes(p, level, high, wide); break;
            case CastleIsleTree.Azalea: Low(p, level, form == 0 ? Cell.Azalea : Cell.Scrub, 1, 0.72f, By(level, 58, 22, 8, 0, 0), By(level, 46, 72, 105, 0, 0) * 0.01f); break;
            case CastleIsleTree.Scrub: Low(p, level, form == 1 ? Cell.Oak : Cell.Scrub, 3 + form, 0.8f, By(level, 17, 7, 2, 0, 0), By(level, 78, 115, 190, 0, 0) * 0.01f); break;
            case CastleIsleTree.Reed: Standing(p, Cell.Grass, By(level, 9, 5, 2, 0, 0), 1.5f, 0.24f, new Color(1.2f, 1.12f, 0.8f), level == 0); break;
            case CastleIsleTree.Rice: Rows(p, level); break;
            case CastleIsleTree.Tuft: Standing(p, Cell.Grass, By(level, 4, 2, 0, 0, 0), 0.42f, 0.12f, form == 0 ? new Color(0.74f, 0.78f, 0.72f) : new Color(0.92f, 0.80f, 0.62f), level == 0); break;
            case CastleIsleTree.Stone: Boulder(p, form, level); break;
            default: Over(p); break;
        }
        return p;
    }

    static void Round(CastlePlant p, int form, int level, Cell cell, float high, float wide, float bare, int many, Color c)
    {
        var line = new[] { V(0f, -0.7f, 0f), V(p.U(-0.25f, 0.25f), high * 0.2f, p.U(-0.2f, 0.2f)), V(p.U(-0.5f, 0.5f), high * 0.42f, p.U(-0.4f, 0.4f)), V(0f, high * 0.8f, 0.1f) };
        var whole = new Cloud(V(0f, high * (bare + (1f - bare) * 0.46f), 0f), V(wide, high * (1f - bare) * 0.56f, wide));
        var clouds = CastlePlantForms.Heaped(p, whole, many, form);
        var wood = new Color(0.86f, 0.82f, 0.8f);
        Boughs(p, level, line, clouds, whole, wood, 0.28f, false);
        if (level == 4) clouds = new List<Cloud> { whole };
        p.Puffs(cell, clouds, By(level, 44, 15, 3, 1, 5), wide * By(level, 20, 33, 72, 124, 145) * 0.01f, level == 4 ? -0.1f : -0.42f, whole, c, 0.4f, level < 2 ? 0.5f : 0.35f);
    }

    static void Boughs(CastlePlant p, int level, Vector3[] line, List<Cloud> clouds, Cloud whole, Color wood, float thick, bool pine)
    {
        if (level > 2) return;
        p.Trunk(line, thick, thick * 0.28f, By(level, 8, 4, 2, 1, 1), By(level, 8, 5, 3, 3, 3), pine, wood, level < 2 ? 0.5f : 0f);
        for (int k = 0; k < clouds.Count && level < 2; k++)
        {
            var c = clouds[k];
            float t = Mathf.Clamp(0.42f + 0.42f * (c.at.y - whole.at.y + whole.size.y) / (2f * whole.size.y), 0.36f, 0.92f);
            Vector3 from = On(line, t), to = c.at - V(0f, c.size.y * 0.25f, 0f), knee = Vector3.Lerp(from, to, 0.5f) + V(0f, pine ? 0.2f : -0.12f, 0f);
            p.Trunk(new[] { from, knee, to }, thick * 0.4f, 0.035f, level == 0 ? 3 : 1, By(level, 5, 3, 3, 3, 3), pine, wood * 0.9f, 0f, 0.5f);
            for (int i = 0; i < 4 && level == 0; i++) p.Trunk(new[] { Vector3.Lerp(knee, to, 0.4f + 0.15f * i), to + CastlePlant.Round(i * 1.7f + k) * (c.size.x * 0.62f) + V(0f, c.size.y * p.U(0f, 0.6f), 0f) }, 0.035f, 0.012f, 1, 3, pine, wood * 0.8f, 0f, 0.45f);
        }
    }

    static void Spreading(CastlePlant p, int level, Cell cell, float high, float wide, Color c)
    {
        float fork = high * 0.23f, lean = p.U(-0.35f, 0.35f);
        var dark = new Color(0.95f, 0.88f, 0.88f);
        var whole = new Cloud(V(0f, high * 0.52f, 0f), V(wide, high * 0.5f, wide));
        if (level < 4) p.Trunk(new[] { V(0f, -0.6f, 0f), V(lean * 0.4f, fork * 0.5f, 0.05f), V(lean, fork, 0f), V(lean, fork + 0.4f, 0f) }, 0.28f, 0.2f, By(level, 5, 3, 1, 1, 1), By(level, 9, 5, 3, 3, 3), false, dark, 0.45f);
        const int Many = 8;
        var clouds = new List<Cloud> { new(V(lean, high * 0.84f, 0f), V(1.5f, 0.95f, 1.5f)) };
        for (int k = 0; k < Many; k++)
        {
            float a = k * 2f * Mathf.PI / Many + p.U(-0.25f, 0.25f), far = wide * p.U(0.66f, 0.84f), rise = high * p.U(0.46f, 0.62f);
            Vector3 from = V(lean, fork + 0.12f, 0f), knee = from + CastlePlant.Round(a) * (far * 0.45f) + V(0f, rise - fork - 0.3f, 0f), tip = V(lean, rise, 0f) + CastlePlant.Round(a) * far, up = knee + CastlePlant.Round(a + 0.8f) * (far * 0.2f) + V(0f, high * 0.18f, 0f);
            clouds.Add(new(tip, V(1.45f, 0.8f, 1.45f) * p.U(0.85f, 1.15f)));
            clouds.Add(new(up, V(1.35f, 0.9f, 1.35f) * p.U(0.85f, 1.1f)));
            if (level > 1) continue;
            p.Trunk(new[] { from, Vector3.Lerp(from, knee, 0.55f) + V(0f, 0.12f, 0f), knee, tip }, 0.13f, 0.028f, By(level, 6, 3, 2, 1, 1), By(level, 6, 3, 3, 3, 3), false, dark, 0.2f, 0.55f);
            p.Trunk(new[] { Vector3.Lerp(from, knee, 0.75f), Vector3.Lerp(knee, up, 0.45f) + CastlePlant.Round(a) * (far * 0.05f), up }, 0.07f, 0.02f, By(level, 3, 1, 1, 1, 1), By(level, 4, 3, 3, 3, 3), false, dark, 0f, 0.5f);
            for (int i = 0; i < 6 && level == 0; i++)
            {
                var root = i < 4 ? Vector3.Lerp(knee, tip, 0.25f + 0.22f * i) : up;
                p.Trunk(new[] { root, root + CastlePlant.Round(a + (i % 2 == 0 ? 0.9f : -0.9f)) * p.U(0.5f, 1.1f) + V(0f, p.U(0f, 0.55f), 0f) }, 0.024f, 0.008f, 1, 3, false, dark * 0.9f, 0f, 0.45f);
            }
        }
        if (level == 4) clouds = new List<Cloud> { whole };
        p.Puffs(cell, clouds, By(level, 40, 11, 3, 1, 4), By(level, 80, 150, 270, 500, 720) * 0.01f, -0.45f, whole, c, 0.5f, level < 2 ? 0.55f : 0.35f);
    }

    static void Weeping(CastlePlant p, int level, float high, float wide)
    {
        var dark = new Color(0.92f, 0.86f, 0.86f);
        var whole = new Cloud(V(0.2f, high * 0.5f, 0f), V(wide, high * 0.54f, wide));
        p.Trunk(new[] { V(-0.5f, -0.6f, 0f), V(-0.35f, high * 0.16f, 0.1f), V(0.25f, high * 0.36f, 0f), V(0.1f, high * 0.6f, -0.15f), V(0.3f, high * 0.86f, 0f) }, 0.55f, 0.1f, By(level, 9, 5, 2, 1, 1), By(level, 10, 6, 3, 3, 3), false, dark, 0.5f);
        var clouds = new List<Cloud> { new(V(0.2f, high * 0.9f, 0f), V(1.7f, 0.85f, 1.7f)) };
        int boughs = By(level, 15, 13, 9, 6, 5);
        for (int k = 0; k < boughs; k++)
        {
            float a = k * 2.39996f, t = k / (boughs - 1f), far = wide * Mathf.Lerp(0.92f, 0.5f, t) * p.U(0.85f, 1.05f), from = Mathf.Lerp(0.36f, 0.82f, t);
            Vector3 start = V(0.2f, high * from, 0f), top = start + CastlePlant.Round(a) * (far * 0.55f) + V(0f, high * 0.14f, 0f), end = start + CastlePlant.Round(a) * far;
            if (level < 2) p.Trunk(new[] { start, top, end }, 0.13f, 0.03f, By(level, 5, 3, 2, 1, 1), By(level, 6, 3, 3, 3, 3), false, dark, 0f, 0.5f);
            clouds.Add(new(top + V(0f, 0.1f, 0f), V(1.25f, 0.6f, 1.25f)));
            clouds.Add(new(end, V(1.15f, 0.55f, 1.15f)));
            int falls = By(level, 9, 5, 2, 1, 1);
            for (int i = 0; i < falls; i++)
            {
                var at = On(new[] { start, top, end }, Mathf.Lerp(0.4f, 1f, (i + 1f) / falls)) + CastlePlant.Round(a + 1.57f) * p.U(-0.9f, 0.9f);
                float down = Mathf.Min(at.y - 1.2f, high * p.U(0.24f, 0.46f)) + 0.2f, sideways = a + p.U(-0.9f, 0.9f), broad = By(level, 105, 150, 240, 360, 420) * 0.01f;
                p.Card(Cell.Weeping, at - V(0f, down - 0.15f, 0f), V(0f, 1f, 0f), CastlePlant.Round(sideways), down, broad, 0.75f, new Color(0.9f, 0.85f, 0.87f), 0.9f, level == 0);
            }
        }
        p.Puffs(Cell.Blossom, clouds, By(level, 24, 8, 2, 1, 1), By(level, 80, 150, 280, 420, 560) * 0.01f, -0.2f, whole, new Color(0.9f, 0.86f, 0.88f), 0.5f);
    }

    static void Canes(CastlePlant p, int level, float high, float wide)
    {
        var whole = new Cloud(V(0f, high * 0.68f, 0f), V(wide, high * 0.36f, wide));
        int canes = By(level, 10, 7, 0, 0, 0);
        var clouds = new List<Cloud>();
        for (int k = 0; k < 7; k++) clouds.Add(new(V(0f, high * p.U(0.5f, 0.84f), 0f) + CastlePlant.Round(k * 2.39996f) * (wide * p.U(0.3f, 0.75f)), V(1.1f, 1.5f, 1.1f)));
        for (int k = 0; k < canes; k++)
        {
            float a = k * 2.39996f, foot = wide * 0.62f * Mathf.Sqrt((k + 0.5f) / canes), tall = high * p.U(0.76f, 1f), bend = tall * p.U(0.05f, 0.17f);
            var c = Color.Lerp(new Color(0.17f, 0.23f, 0.08f), new Color(0.34f, 0.36f, 0.15f), p.U());
            Vector3 Up(float t) => CastlePlant.Round(a) * (foot + bend * t * t * t) + V(0f, tall * t - 0.3f, 0f);
            p.Cane(new[] { Up(0f), Up(0.35f), Up(0.7f), Up(1f) }, 0.05f, 0.012f, By(level, 8, 3, 2, 1, 1), By(level, 6, 3, 3, 3, 3), c);
            for (int i = 0; i < By(level, 14, 5, 0, 0, 0); i++)
            {
                float t = Mathf.Lerp(0.36f, 1f, (i + p.U()) / By(level, 14, 5, 1, 1, 1));
                var at = Up(t) + CastlePlant.Round(p.U(0f, 6.28f)) * p.U(0.2f, 0.75f);
                p.Puff(Cell.Bamboo, at, CastlePlant.Round(p.U(0f, 6.28f)) + V(0f, p.U(-0.2f, 0.7f), 0f), By(level, 118, 185, 0, 0, 0) * 0.01f, p.U(-0.5f, 0.5f), new Cloud(at - V(0f, 0.3f, 0f), Vector3.one), whole, Color.white * p.U(0.85f, 1.1f), 0.9f);
            }
        }
        if (level >= 2) p.Puffs(Cell.Bamboo, clouds, By(level, 0, 0, 4, 1, 1), By(level, 0, 0, 230, 340, 420) * 0.01f, -0.6f, whole, Color.white, 0.6f);
    }

    static void Low(CastlePlant p, int level, Cell cell, int many, float wide, int each, float card)
    {
        var whole = new Cloud(V(0f, 0.1f, 0f), V(wide, 0.62f, wide) * (many > 1 ? 1.5f : 1f));
        var clouds = new List<Cloud>();
        for (int k = 0; k < many; k++) clouds.Add(many == 1 ? new(V(0f, 0.05f, 0f), V(0.72f, 0.6f, 0.72f)) : new(CastlePlant.Round(k * 2.39996f + 0.4f) * (wide * p.U(0.3f, 0.95f)) + V(0f, p.U(0.05f, 0.3f), 0f), V(0.7f, 0.62f, 0.7f) * p.U(0.75f, 1.2f)));
        p.Puffs(cell, clouds, each, card, 0.02f, whole, new Color(1.05f, 1.05f, 1f), 0.15f, many == 1 ? 0.25f : 0.5f);
    }

    static void Standing(CastlePlant p, Cell cell, int many, float high, float apart, Color c, bool bent)
    {
        for (int k = 0; k < many; k++)
        {
            float a = k * 2.39996f + 0.4f;
            p.Card(cell, CastlePlant.Round(a) * apart - V(0f, 0.04f * high, 0f), Vector3.up + CastlePlant.Round(a) * p.U(0.05f, 0.4f), CastlePlant.Round(a + p.U(-0.4f, 0.4f)), high * p.U(0.75f, 1f), high * p.U(0.8f, 1.05f), 0.9f, c, 0.6f, bent);
        }
    }

    static void Over(CastlePlant p) => p.Card(Cell.Hanging, V(0f, -0.62f, 0.12f), V(0f, 1f, -0.12f), V(p.U(-0.2f, 0.2f), 0f, 1f), 0.72f, 0.9f, 0.9f, new Color(0.76f, 0.78f, 0.7f), 0f, false);

    static void Rows(CastlePlant p, int level)
    {
        int rows = By(level, 4, 3, 2, 0, 0), each = By(level, 4, 1, 1, 0, 0);
        for (int k = 0; k < rows * each; k++)
        {
            float x = (k % each + 0.5f) / each - 0.5f, z = (k / each + 0.5f) / rows - 0.5f;
            if (level == 0) p.Card(Cell.Seedling, V(x * 1.15f + p.U(-0.03f, 0.03f), 0f, z * 1.15f + p.U(-0.03f, 0.03f)), V(p.U(-0.15f, 0.15f), 1f, p.U(-0.15f, 0.15f)), CastlePlant.Round(p.U(0f, 6.28f)), p.U(0.24f, 0.34f), 0.26f, 1f, Color.white, 0.5f, false);
            else p.Card(Cell.Seedling, V(0f, -0.02f, z * 1.15f), V(0f, 1f, 0.05f), V(0f, 0f, 1f), 0.3f, 1.15f, 1f, Color.white, 0.4f, false);
        }
    }

    static void Boulder(CastlePlant p, int form, int level)
    {
        int around = By(level, 9, 6, 4, 0, 0), up = By(level, 4, 3, 2, 0, 0), first = p.at.Count;
        var c = form == 0 ? new Color(0.13f, 0.122f, 0.108f) : form == 1 ? new Color(0.155f, 0.138f, 0.112f) : new Color(0.10f, 0.10f, 0.095f);
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= around; i++)
            {
                float a = i % around * 2f * Mathf.PI / around, t = Mathf.Lerp(-0.5f, 1.57f, j / (float)up), r = 0.5f + 0.1f * Mathf.Sin(a * 2f + form * 2f) + 0.07f * Mathf.Sin(a * 3f + 1.3f * form + t * 2f);
                var n = V(Mathf.Cos(a) * Mathf.Cos(t), Mathf.Sin(t), Mathf.Sin(a) * Mathf.Cos(t));
                p.Rock(V(n.x * r * (form == 1 ? 1.35f : 1.05f), n.y * (0.36f + 0.05f * Mathf.Sin(a * 2f + form)), n.z * r), n + V(0.25f * Mathf.Sin(a * 5f + form), 0f, 0.25f * Mathf.Cos(a * 4f)), c * (j == 0 ? 0.55f : 1f), 0.45f + 0.55f * Mathf.Clamp01(n.y + 0.5f));
            }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < around; i++) p.Join(first + j * (around + 1) + i, first + (j + 1) * (around + 1) + i, first + j * (around + 1) + i + 1, first + (j + 1) * (around + 1) + i + 1);
    }
}
