using System.Collections.Generic;
using UnityEngine;

// What stands on an island far off, each a thing by itself (#1709): a tree a small crown over its own shade, where one height a point made of a wood one smooth blanket; a village's roofs. They are laid past the grid's own points in its far shape, so what reads the grid reads it as before, and are one draw with it.
public static class FarWoods
{
    public const int Sides = 5, FewSides = 4;
    public const float FewUnder = 3f, PalmDip = 1.9f, Lean = 1.3f;
    public const float StemsFrom = 8.5f, StemHalf = 0.65f;
    public static readonly Color Bark = new(0.11f, 0.075f, 0.05f);
    public const float TopLit = 1.16f, RimLit = 0.86f, OwnTone = 0.16f, WallTone = 0.55f;

    static float Hash(float x, float z, int salt)
    {
        unchecked
        {
            uint h = (uint)Mathf.FloorToInt(x * 8f) * 374761393u + (uint)Mathf.FloorToInt(z * 8f) * 668265263u + (uint)salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
        }
    }

    public static float[] Cover(List<ForestFar.Top> tops, int n, float step, float half)
    {
        var open = new float[n * n];
        for (int k = 0; k < open.Length; k++) open[k] = 1f;
        foreach (var t in tops)
        {
            float x = (t.tip.x + half) / step, z = (t.tip.z + half) / step, reach = t.crown / step + 0.5f, most = Mathf.Min(1f, Mathf.PI * t.crown * t.crown / (step * step));
            for (int j = Mathf.Max(0, Mathf.CeilToInt(z - reach)); j <= Mathf.Min(n - 1, Mathf.FloorToInt(z + reach)); j++)
                for (int i = Mathf.Max(0, Mathf.CeilToInt(x - reach)); i <= Mathf.Min(n - 1, Mathf.FloorToInt(x + reach)); i++)
                {
                    float d = Mathf.Sqrt((i - x) * (i - x) + (j - z) * (j - z)) / reach;
                    open[j * n + i] *= 1f - most * Mathf.Clamp01(1.5f * (1f - d));
                }
        }
        for (int k = 0; k < open.Length; k++) open[k] = 1f - open[k];
        return open;
    }

    sealed class Made
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<int> tris = new();

        public int Put(Vector3 at, Vector3 normal, Color colour)
        {
            verts.Add(at);
            normals.Add(normal);
            colour.a = 1f;
            colors.Add(colour);
            return verts.Count - 1;
        }

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
        {
            var normal = Vector3.Cross(b - a, c - a).normalized;
            int from = Put(a, normal, colour);
            Put(b, normal, colour);
            Put(c, normal, colour);
            if (d == a) tris.AddRange(new[] { from, from + 1, from + 2 });
            else
            {
                Put(d, normal, colour);
                tris.AddRange(new[] { from, from + 1, from + 2, from, from + 2, from + 3 });
            }
        }
    }

    static void Crown(Made into, ForestFar.Top t)
    {
        int sides = t.crown < FewUnder ? FewSides : Sides;
        float own = 1f + OwnTone * (2f * Hash(t.tip.x, t.tip.z, 1) - 1f), turn = Hash(t.tip.x, t.tip.z, 2) * 2f * Mathf.PI;
        int top = into.Put(t.tip, Vector3.up, t.leaf * (TopLit * own));
        for (int k = 0; k < sides; k++)
        {
            float a = turn - 2f * Mathf.PI * k / sides, wide = t.crown * (0.85f + 0.3f * Hash(t.tip.x, t.tip.z, 3 + k));
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            into.Put(t.tip + out_ * wide + Vector3.down * t.dip, (out_ * Lean + Vector3.up).normalized, t.leaf * (RimLit * own));
        }
        for (int k = 0; k < sides; k++) into.tris.AddRange(new[] { top, top + 1 + k, top + 1 + (k + 1) % sides });
    }

    static void Stem(Made into, Vector3 tip, float dip, float tall, float half)
    {
        float turn = Hash(tip.x, tip.z, 9) * Mathf.PI;
        var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * half;
        int from = into.Put(tip + Vector3.down * tall, Vector3.up, Bark);
        into.Put(tip + Vector3.down * dip * 0.4f - side, Vector3.up, Bark);
        into.Put(tip + Vector3.down * dip * 0.4f + side, Vector3.up, Bark);
        into.tris.AddRange(new[] { from, from + 1, from + 2, from, from + 2, from + 1 });
    }

    static void Dome(Made into, IslandSeen.Roof r)
    {
        const int round = 10;
        var levels = new[] { (out_: 0.5f, down: 0.14f, lit: 1.05f), (out_: 0.86f, down: 0.45f, lit: 0.85f), (out_: 1.04f, down: 0.9f, lit: 0.6f) };
        Vector3 tip = new(r.at.x, r.top, r.at.y);
        int top = into.Put(tip, Vector3.up, r.colour * 1.1f), first = into.verts.Count;
        foreach (var (out_, down, lit) in levels)
            for (int k = 0; k < round; k++)
            {
                float a = -2f * Mathf.PI * k / round, wide = r.wide * 0.5f * out_ * (0.78f + 0.4f * Hash(k, out_ * 9f, 11));
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                into.Put(tip + way * wide + Vector3.down * ((r.top - r.eaves) * down), (way * out_ + Vector3.up * 0.8f).normalized, r.colour * (lit * (0.6f + 0.8f * Hash(k, out_ * 7f, 12))));
            }
        for (int k = 0; k < round; k++)
        {
            int next = (k + 1) % round;
            into.tris.AddRange(new[] { top, first + k, first + next });
            for (int l = 0; l + 1 < levels.Length; l++)
            {
                int a = first + l * round;
                into.tris.AddRange(new[] { a + k, a + round + k, a + next, a + next, a + round + k, a + round + next });
            }
        }
    }

    static void Roof(Made into, IslandSeen.Roof r)
    {
        Vector3 along = new(Mathf.Sin(r.turn), 0f, Mathf.Cos(r.turn)), across = new(along.z, 0f, -along.x), foot = new(r.at.x, r.foot, r.at.y), eaves = Vector3.up * (r.eaves - r.foot), ridge = Vector3.up * (r.top - r.foot);
        Vector3 l = along * (r.deep * 0.5f), w = across * (r.wide * 0.5f);
        var wall = r.colour * WallTone;
        into.Face(foot + eaves - w - l, foot + eaves - w + l, foot + ridge + l * 0.8f, foot + ridge - l * 0.8f, r.colour);
        into.Face(foot + eaves + w + l, foot + eaves + w - l, foot + ridge - l * 0.8f, foot + ridge + l * 0.8f, r.colour);
        into.Face(foot + eaves + w - l, foot + eaves - w - l, foot + ridge - l * 0.8f, foot + eaves + w - l, r.colour * 0.85f);
        into.Face(foot + eaves - w + l, foot + eaves + w + l, foot + ridge + l * 0.8f, foot + eaves - w + l, r.colour * 0.85f);
        (l, w) = (l * 0.86f, w * 0.86f);
        foreach (var (a, b) in new[] { (-w - l, -w + l), (-w + l, w + l), (w + l, w - l), (w - l, -w - l) }) into.Face(foot + a, foot + b, foot + eaves + b, foot + eaves + a, wall);
    }

    public static void Stand(ForestFar.Shape on, List<ForestFar.Top> tops, List<IslandSeen.Roof> roofs)
    {
        var made = new Made();
        foreach (var t in tops)
        {
            Crown(made, t);
            if (t.stem > StemsFrom) Stem(made, t.tip, t.dip, t.stem, StemHalf);
        }
        foreach (var r in roofs)
            if (r.deep > 0f) Roof(made, r);
            else
            {
                Dome(made, r);
                Stem(made, new Vector3(r.at.x, r.top, r.at.y), 0f, r.top - r.foot, r.wide * 0.16f);
            }
        int grid = on.verts.Length, tris = on.tris.Length;
        on.standing = made.verts.Count;
        var (verts, normals, colors) = (new Vector3[grid + on.standing], new Vector3[grid + on.standing], new Color[grid + on.standing]);
        for (int k = 0; k < verts.Length; k++)
        {
            verts[k] = k < grid ? on.verts[k] : made.verts[k - grid];
            normals[k] = k < grid ? on.normals[k] : made.normals[k - grid];
            colors[k] = k < grid ? on.colors[k] : made.colors[k - grid];
            on.highest = Mathf.Max(on.highest, verts[k].y);
        }
        on.things = new int[made.tris.Count];
        for (int k = 0; k < on.things.Length; k++) on.things[k] = grid + made.tris[k];
        var all = new int[tris + on.things.Length];
        for (int k = 0; k < all.Length; k++) all[k] = k < tris ? on.tris[k] : on.things[k - tris];
        (on.verts, on.normals, on.colors, on.tris) = (verts, normals, colors, all);
    }
}
