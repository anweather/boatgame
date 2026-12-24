using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The trees and bushes that stand round a place, for the walk page: a few shapes a kind, each laid many times at its own turn and height, so a wood of five thousand costs little to send. Near, a trunk, limbs or prop roots, and clouds of folded leaves round a dark heart; plain, the clouds alone, and a palm with its fronds cut in four; far off, a lump or two. Stand-ins as the kit bench's trees are, no game code.
public static class Trees
{
    const int Forms = 5;
    const float High = 10f;

    public sealed class Tree
    {
        public Soup[] levels;
        public Vector3 foot;
        public float turn, size;
    }

    static float U(int a, int b) => 0.5f + 0.5f * TestGround.Hash(a, b, 9907);

    static int Look(string what, Color c) => Program.Look($"tree {what} {c.r:0.00} {c.g:0.00} {c.b:0.00}", c);

    public static IEnumerable<Tree> Of(ITestGround ground, Vector2 middle, float reach)
    {
        var made = new Dictionary<(TestSpecies, TestTreeKind, int), Soup[]>();
        foreach (var t in ground.Scatter().trees)
        {
            if (CutLeaves.On && Grows.Palm(t)) continue;
            if (t.kind is TestTreeKind.Log or TestTreeKind.Mat || t.height < 0.5f || Vector2.Distance(new Vector2(t.foot.x, t.foot.z), middle) > reach) continue;
            int form = Mathf.Abs(Mathf.RoundToInt(t.foot.x * 7f + t.foot.z * 13f)) % Forms;
            var key = (t.species, t.kind, form);
            if (!made.TryGetValue(key, out var levels)) made[key] = levels = Shaped(t, form);
            yield return new Tree { levels = levels, foot = t.foot, turn = t.turn * (t.turn > 7f ? 1f : Mathf.Rad2Deg), size = t.height / High };
        }
    }

    static Soup[] Shaped(TestTree t, int form)
    {
        var levels = new[] { new Soup(), new Soup(), new Soup() };
        float wide = Mathf.Clamp(t.crown / t.height, 0.25f, 1.6f) * High, girth = Mathf.Max(0.05f, t.girth / t.height) * High, shade = 0.85f + 0.09f * form;
        if (t.species == TestSpecies.Palm)
        {
            Palm(levels, wide, girth, t.lean / t.height * High, form);
            return levels;
        }
        bool mangrove = t.species == TestSpecies.Mangrove, conifer = t.kind == TestTreeKind.Conifer, shrub = t.kind is TestTreeKind.Shrub or TestTreeKind.Hedge, snag = t.kind == TestTreeKind.Snag;
        var green = mangrove ? new Color(0.21f * shade, 0.31f * shade, 0.13f * shade) : conifer ? new Color(0.14f * shade, 0.22f * shade, 0.11f * shade) : t.species == TestSpecies.Breadfruit ? new Color(0.18f * shade, 0.34f * shade, 0.1f * shade) : new Color(0.27f * shade, 0.37f * shade, 0.14f * shade);
        int leaf = Look("leaf", green), pale = Look("leaf", new Color(green.r * 1.25f, green.g * 1.2f, green.b * 1.1f)), heart = Look("heart", new Color(green.r * 0.55f, green.g * 0.55f, green.b * 0.55f)), wood = Look("wood", mangrove ? new Color(0.36f, 0.3f, 0.26f) : new Color(0.44f, 0.4f, 0.35f));
        if (!shrub)
            for (int l = 0; l < 2; l++)
            {
                Limb(levels[l], new Vector3(0f, mangrove ? High * 0.12f : -0.4f, 0f), new Vector3(0.05f * wide * (U(form, 1) - 0.5f), High * (conifer ? 0.85f : 0.55f), 0.05f * wide * (U(form, 2) - 0.5f)), girth * (mangrove ? 0.6f : 0.55f), girth * 0.25f, l == 0 ? 6 : 3, wood);
                if (mangrove)
                    for (int k = 0; k < (l == 0 ? 8 : 4); k++)
                    {
                        float a = 6.283f * (k + 0.7f * U(k, form)) / (l == 0 ? 8 : 4), out_ = High * (0.14f + 0.14f * U(k, form + 20)), from = High * (0.13f + 0.13f * U(k, form + 40));
                        var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                        Limb(levels[l], Vector3.up * from, way * (out_ * 0.6f) + Vector3.up * (from * 0.8f), girth * 0.2f, girth * 0.18f, 3, wood);
                        Limb(levels[l], way * (out_ * 0.6f) + Vector3.up * (from * 0.8f), way * out_ + Vector3.down * 0.8f, girth * 0.18f, girth * 0.14f, 3, wood);
                    }
            }
        if (snag)
        {
            levels[2].Add(levels[1]);
            return levels;
        }
        int clouds = shrub ? 2 : conifer ? 4 : 6;
        for (int k = 0; k < clouds; k++)
        {
            float a = 2.4f * k + form, up = shrub ? 0.45f : conifer ? 0.3f + 0.19f * k : k == 0 ? 0.8f : 0.52f + 0.2f * U(k, form + 60), off = conifer || shrub ? 0.05f : k == 0 ? 0f : 0.27f;
            var at = new Vector3(Mathf.Cos(a) * wide * off, High * up, Mathf.Sin(a) * wide * off);
            var size = conifer ? new Vector3(wide * (0.5f - 0.11f * k), High * 0.17f, wide * (0.5f - 0.11f * k)) : shrub ? new Vector3(wide * 0.45f, High * 0.45f, wide * 0.45f) : new Vector3(wide * (0.2f + 0.09f * U(k, form + 80)), High * (0.12f + 0.06f * U(k, form + 90)), wide * (0.2f + 0.09f * U(k, form + 95)));
            Ball(levels[0], at, size * 0.78f, 6, 4, heart, k + form * 9);
            Leaves(levels[0], at, size, 44, wide * 0.058f, k % 2 == 0 ? leaf : pale, k + form * 11);
            Leaves(levels[0], at + Vector3.up * size.y * 0.3f, size * 0.9f, 24, wide * 0.052f, pale, k + form * 11 + 50);
            Ball(levels[1], at, size * 0.92f, 5, 3, k % 2 == 0 ? leaf : heart, k + form * 9);
            Leaves(levels[1], at, size * 1.08f, 12, wide * 0.09f, pale, k + form * 11);
            if (k < 2) Ball(levels[2], new Vector3(at.x * 0.6f, High * (shrub ? 0.4f : 0.6f + 0.14f * k), at.z * 0.6f), new Vector3(wide * 0.4f, High * (shrub ? 0.4f : 0.22f), wide * 0.4f), 4, 3, leaf, k + form);
        }
        return levels;
    }

    static void Limb(Soup s, Vector3 a, Vector3 b, float ra, float rb, int sides, int look)
    {
        var y = (b - a).normalized;
        var x = Vector3.Cross(y, Mathf.Abs(y.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var z = Vector3.Cross(x, y);
        for (int i = 0; i < sides; i++)
        {
            float p = 6.2832f * i / sides, q = 6.2832f * (i + 1f) / sides;
            Vector3 np = x * Mathf.Cos(p) + z * Mathf.Sin(p), nq = x * Mathf.Cos(q) + z * Mathf.Sin(q);
            Facing(s, a + np * ra, b + np * rb, b + nq * rb, np, look);
            Facing(s, a + np * ra, b + nq * rb, a + nq * ra, nq, look);
        }
    }

    static void Facing(Soup s, Vector3 a, Vector3 b, Vector3 c, Vector3 out_, int look)
    {
        bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), out_) < 0f;
        s.Add(a, turned ? c : b, turned ? b : c, look, Soup.Curved);
    }

    static void Ball(Soup s, Vector3 at, Vector3 size, int sides, int rings, int look, int salt)
    {
        Vector3 On(int i, int j)
        {
            float a = 6.2832f * (i % sides) / sides, u = Mathf.PI * j / rings - Mathf.PI * 0.5f, r = j == 0 || j == rings ? 1f : 0.88f + 0.24f * U(i % sides + 31 * j, salt);
            return new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u)) * r;
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < rings; j++)
            {
                Vector3 a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                Vector3 W(Vector3 v) => at + Vector3.Scale(v, size);
                if (j > 0) Facing(s, W(a), W(b), W(c), a + b + c, look);
                if (j < rings - 1) Facing(s, W(a), W(c), W(d), a + c + d, look);
            }
    }

    static void Leaves(Soup s, Vector3 at, Vector3 size, int count, float leaf, int look, int salt)
    {
        for (int k = 0; k < count; k++)
        {
            float a = 6.2832f * U(k, salt), y = 2f * U(k + 300, salt) - 1f, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), deep = 0.75f + 0.33f * U(k + 600, salt);
            var way = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            var p = at + Vector3.Scale(way, size) * deep;
            var out_ = (way + Vector3.up * 0.5f + 0.9f * new Vector3(U(k + 900, salt) - 0.5f, U(k + 1200, salt) - 0.5f, U(k + 1500, salt) - 0.5f)).normalized;
            var x = Vector3.Cross(out_, Mathf.Abs(out_.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var turn = Quaternion.AngleAxis(360f * U(k + 1800, salt), out_);
            Vector3 u = turn * x * leaf, v = turn * Vector3.Cross(x, out_) * (leaf * 0.58f), folds = out_ * (leaf * (0.24f + 0.2f * U(k + 2100, salt))), bows = Vector3.down * (leaf * 0.3f);
            Facing(s, p - u, p + v - folds, p + u + bows, out_, look);
            Facing(s, p - u, p + u + bows, p - v - folds, out_, look);
        }
    }

    static void Palm(Soup[] levels, float crown, float girth, float lean, int form)
    {
        int bark = Look("palm bark", new Color(0.56f, 0.49f, 0.4f));
        Vector3 On(float s) => new Vector3(0f, High * s, lean * (1f - (1f - s) * (1f - s)));
        for (int l = 0; l < 3; l++)
        {
            int parts = l == 0 ? 7 : l == 1 ? 4 : 1;
            for (int k = 0; k < parts; k++) Limb(levels[l], On((float)k / parts), On((k + 1f) / parts), 0.2f * (1.3f - 0.6f * k / parts), 0.2f * (1.3f - 0.6f * (k + 1f) / parts), l == 0 ? 7 : 4, bark);
            int fronds = l == 0 ? 17 : l == 1 ? 12 : 6, pairs = l == 0 ? 19 : l == 1 ? 7 : 1;
            for (int f = 0; f < fronds; f++)
            {
                float a = 6.283f * f * 0.382f + form, up = Mathf.Lerp(1.2f, -0.35f, (float)f / fronds), reach = crown * (0.95f + 0.25f * U(f, form)), light = 0.8f + 0.35f * (1f - (float)f / fronds);
                int look = Look("frond", f > fronds - 2 ? new Color(0.5f, 0.4f, 0.2f) : new Color(Mathf.Round(24f * light) / 100f, Mathf.Round(42f * light) / 100f, Mathf.Round(12f * light) / 100f));
                Vector3 out_ = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-out_.z, 0f, out_.x);
                Vector3 Rib(float s) => On(1f) + out_ * (reach * (s - 0.16f * s * s)) + Vector3.up * (reach * (up * s * 0.62f - 0.86f * s * s));
                for (int k = 0; l == 0 && k < 5; k++)
                {
                    Vector3 from = Rib(k / 5f), to = Rib((k + 1f) / 5f), thick = side * (0.034f - 0.006f * k), up_ = Vector3.Cross(to - from, side).normalized;
                    if (up_.y < 0f) up_ = -up_;
                    Facing(levels[l], from - thick, from + thick, to, up_, look);
                }
                for (int k = 0; k < pairs; k++)
                {
                    float s = (l == 1 ? 0.02f : 0.08f) + 0.9f * k / pairs, each = (l == 1 ? 1.05f : 0.92f) / pairs, wide = reach * 0.27f * Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Min(1f, s * 0.92f + 0.06f), 0.8f)) + 0.05f;
                    Vector3 p = Rib(s), q = Rib(s + each * 0.85f), n = Vector3.Cross(q - p, side).normalized;
                    if (n.y < 0f) n = -n;
                    if (l < 2)
                    {
                        wide = Mathf.Max(wide, reach * 0.11f);
                        q = p + (q - p).normalized * Mathf.Min((q - p).magnitude, wide * (l == 0 ? 0.26f : 0.6f));
                    }
                    foreach (float e in new[] { -1f, 1f }) Facing(levels[l], p, q, p + side * (e * wide) + (q - p).normalized * (wide * (l == 1 ? 0.95f : 0.45f + 1.1f * s)) + Vector3.down * (wide * 0.42f), n, look);
                }
            }
        }
    }
}
