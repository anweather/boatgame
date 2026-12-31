using System;
using System.Collections.Generic;
using UnityEngine;

// The few loose things that lie near the eye (#1709, -ground-underfoot): cones, twigs, stones, shells and curled leaves of a few triangles each, and fallen sprays cut from the island's own sheet of leaves. Each square of the ground holds its own few, by the world's seed and by what stands over them (UnderfootFloor), so that they lie the same each time one comes back; none on a way, on trodden ground, on a steep bank or under the sea. Round lays those within Reach of a place as one shape, its cut leaves last.
public sealed class UnderfootBits
{
    public const float Square = 2f, Reach = 14f, MovedBy = 3f, WayRoom = 0.1f, Lowest = 0.35f, Steepest = 0.75f;
    public const int Each = 6;
    public const float Caught = 0.75f, Shaded = 0.05f, SprayWide = 0.34f;

    public enum Bit { None, Cone, Twig, Stone, Shell, Leaf, Spray }

    public Func<Vector2, float> ground, crown, caught;
    public Func<Vector2, bool> sand, closed;
    public UnderfootFloor floor;
    public LeafSheet? sheet;
    public Color stone = new(0.5f, 0.48f, 0.44f);
    public int seed;

    static readonly Vector2[] beside = { new(3.4f, 1f), new(-3.4f, -1f), new(-1f, 3.4f), new(1f, -3.4f) };

    public float Crowned(Vector2 at)
    {
        float sum = 0f;
        foreach (var by in beside) sum += crown(at + by);
        return Mathf.Max(crown(at), 0.4f * sum);
    }

    public static LeafPicture? Fallen(LeafSheet sheet) => sheet switch
    {
        LeafSheet.Fells => LeafPicture.PineBough,
        LeafSheet.Jungle or LeafSheet.Warm => LeafPicture.Canopy,
        LeafSheet.Mangrove => LeafPicture.Mangle,
        LeafSheet.Downs => LeafPicture.Oak,
        LeafSheet.Dry => LeafPicture.Thorn,
        LeafSheet.Lava => LeafPicture.OhiaLeaf,
        LeafSheet.Hide => LeafPicture.ThicketLeaf,
        _ => null,
    };

    public Bit What(Vector2 at, float roll, float pick)
    {
        float under = Mathf.Clamp01(Crowned(at) / Shaded);
        bool onSand = sand(at);
        float wood = under * Mathf.Max(floor.needles, floor.leaves);
        if (onSand)
        {
            if (roll < 0.1f + 0.3f * floor.shells) return pick < 0.7f ? Bit.Shell : Bit.Twig;
            return roll > 1f - 0.4f * wood ? pick < 0.6f ? Bit.Leaf : Bit.Twig : roll > 0.9f && pick < floor.stones ? Bit.Stone : Bit.None;
        }
        if (caught != null) wood = Mathf.Max(wood, Caught * caught(at));
        if (roll < wood)
        {
            if (floor.needles > 0.5f) return pick < 0.42f ? Bit.Cone : pick < 0.8f ? Bit.Twig : pick < 0.88f ? Bit.Spray : Bit.Stone;
            return pick < 0.5f ? Bit.Leaf : pick < 0.8f ? Bit.Twig : pick < 0.9f ? Bit.Spray : Bit.Stone;
        }
        return pick < 0.3f * floor.stones ? Bit.Stone : Bit.None;
    }

    public ForestShapes.Shape Round(Vector2 eye)
    {
        var s = new ForestShapes.Shape();
        int i0 = Mathf.FloorToInt((eye.x - Reach) / Square), i1 = Mathf.FloorToInt((eye.x + Reach) / Square), j0 = Mathf.FloorToInt((eye.y - Reach) / Square), j1 = Mathf.FloorToInt((eye.y + Reach) / Square);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if ((new Vector2(i + 0.5f, j + 0.5f) * Square - eye).sqrMagnitude > Reach * Reach) continue;
                int cell = seed * 31 + i * 7919 + j * 104729;
                for (int k = 0; k < Each; k++) One(s, cell, k, new Vector2(i + Seeded.Unit(cell, k, 1), j + Seeded.Unit(cell, k, 2)) * Square);
            }
        s.CutLast();
        return s;
    }

    void One(ForestShapes.Shape s, int cell, int k, Vector2 at)
    {
        var what = What(at, Seeded.Unit(cell, k, 3), Seeded.Unit(cell, k, 4));
        if (what == Bit.None) return;
        float h = ground(at);
        if (h < Lowest || closed(at)) return;
        const float e = 0.25f;
        var up = new Vector3(ground(at - new Vector2(e, 0f)) - ground(at + new Vector2(e, 0f)), 2f * e, ground(at - new Vector2(0f, e)) - ground(at + new Vector2(0f, e))).normalized;
        if (up.y < Steepest) return;
        float U(int n) => Seeded.Unit(cell, k, n);
        var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, 360f * U(5), 0f);
        var foot = new Vector3(at.x, h, at.y);
        float tone = 0.75f + 0.5f * U(6), size = 0.75f + 0.5f * U(7);
        switch (what)
        {
            case Bit.Cone:
                Lump(s, foot, turn * Quaternion.Euler(80f, 0f, 0f), new Vector3(0.05f, 0.075f, 0.05f) * size, Toned(Color.Lerp(floor.pale, floor.earth, 0.35f), tone), 5, true, U);
                break;
            case Bit.Stone:
                Lump(s, foot, turn, new Vector3(0.1f, 0.045f, 0.08f) * (0.4f + 0.9f * U(8) * U(8)), Toned(stone, 0.85f * tone), 6, false, U);
                break;
            case Bit.Twig:
                Twig(s, foot, turn, (0.16f + 0.3f * U(8)) * size, 0.004f + 0.005f * U(9), Toned(Color.Lerp(floor.earth, floor.pale, 0.35f), tone), U);
                break;
            case Bit.Shell:
                Shell(s, foot, turn, 0.028f * size, Toned(new Color(0.86f, 0.78f, 0.68f), tone));
                break;
            case Bit.Leaf:
                Leaf(s, foot, turn, 0.075f * size, Toned(Color.Lerp(floor.litter, floor.pale, U(8)), tone), U);
                break;
            case Bit.Spray:
                if (sheet is { } on && Fallen(on) is { } picture) Spray(s, foot, turn, SprayWide * size, on, picture, U);
                break;
        }
    }

    static Color Toned(Color c, float by)
    {
        var l = c.linear;
        return new Color(l.r * by, l.g * by, l.b * by, 0f);
    }

    static int Corner(ForestShapes.Shape s, Vector3 p, Vector3 n, Color c)
    {
        s.verts.Add(p);
        s.normals.Add(n);
        s.colors.Add(c);
        s.sway.Add(Vector4.zero);
        if (s.Cut) s.cut.Add(default);
        return s.verts.Count - 1;
    }

    static void Face(ForestShapes.Shape s, Vector3 a, Vector3 b, Vector3 c, Vector3 from, Color colour)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        if (Vector3.Dot(n, (a + b + c) / 3f - from) < 0f)
        {
            (b, c) = (c, b);
            n = -n;
        }
        s.tris.Add(Corner(s, a, n, colour));
        s.tris.Add(Corner(s, b, n, colour));
        s.tris.Add(Corner(s, c, n, colour));
    }

    static void Lump(ForestShapes.Shape s, Vector3 foot, Quaternion turn, Vector3 half, Color colour, int sides, bool lying, Func<int, float> u)
    {
        var mid = foot + Vector3.up * (0.35f * Mathf.Min(half.y, half.x));
        Vector3 P(float x, float y, float z) => mid + turn * new Vector3(x * half.x, y * half.y, z * half.z);
        Vector3 Ring(int j)
        {
            j %= sides;
            float a = 6.2832f * j / sides, r = 0.8f + 0.3f * u(20 + j);
            return P(Mathf.Cos(a) * r, -0.15f + 0.35f * u(30 + j), Mathf.Sin(a) * r);
        }
        for (int j = 0; j < sides; j++)
        {
            Face(s, Ring(j), Ring(j + 1), P(0.15f, 1f, 0.1f), mid, colour);
            if (lying) Face(s, Ring(j), Ring(j + 1), P(0f, -1f, 0f), mid, colour);
        }
    }

    static void Twig(ForestShapes.Shape s, Vector3 foot, Quaternion turn, float lng, float thick, Color colour, Func<int, float> u)
    {
        float bend = (u(10) - 0.5f) * 0.5f;
        var ends = new[] { new Vector3(-0.5f * lng, thick, 0f), new Vector3(0.05f * lng, 1.6f * thick, bend * lng), new Vector3(0.5f * lng, thick, 0f) };
        for (int k = 0; k < 2; k++)
        {
            var along = (ends[k + 1] - ends[k]).normalized;
            var side = new Vector3(-along.z, 0f, along.x) * thick;
            float to = k == 0 ? 0.85f : 0.4f;
            Vector3 a = ends[k], b = ends[k + 1], lift = Vector3.up * (1.2f * thick), from = foot + turn * ((a + b) * 0.5f - Vector3.up * thick);
            Vector3 P(Vector3 v) => foot + turn * v;
            Face(s, P(a - side), P(a + lift), P(b + lift * to), from, colour);
            Face(s, P(a - side), P(b + lift * to), P(b - side * to), from, colour);
            Face(s, P(a + side), P(a + lift), P(b + lift * to), from, colour);
            Face(s, P(a + side), P(b + lift * to), P(b + side * to), from, colour);
        }
    }

    static void Shell(ForestShapes.Shape s, Vector3 foot, Quaternion turn, float wide, Color colour)
    {
        Vector3 P(float x, float y, float z) => foot + turn * (new Vector3(x, y, z) * wide);
        var top = P(0f, 0.75f, 0.1f);
        var ring = new[] { P(0f, 0.1f, -1f), P(0.75f, 0.05f, -0.2f), P(0.9f, 0f, 0.6f), P(0f, 0.05f, 1f), P(-0.9f, 0f, 0.6f), P(-0.75f, 0.05f, -0.2f) };
        for (int k = 0; k < ring.Length; k++) Face(s, ring[k], ring[(k + 1) % ring.Length], top, foot - Vector3.up * wide, k % 2 == 0 ? colour : new Color(colour.r * 0.8f, colour.g * 0.76f, colour.b * 0.72f, 0f));
    }

    static void Leaf(ForestShapes.Shape s, Vector3 foot, Quaternion turn, float lng, Color colour, Func<int, float> u)
    {
        float curl = 0.25f + 0.5f * u(11), lift = 0.12f + 0.4f * u(12), wide = 0.3f + 0.15f * u(13);
        Vector3 P(float x, float y, float z) => foot + turn * (new Vector3(x, y + 0.04f, z) * lng);
        Vector3 a = P(0f, 0.05f, -0.95f), b = P(0f, 0f, 0f), c = P(0f, lift, 1f), l = P(-wide, curl * 0.55f, -0.05f), r = P(wide, curl * 0.45f, 0.1f);
        var under = foot - Vector3.up;
        Face(s, a, b, l, under, colour);
        Face(s, b, c, l, under, colour);
        Face(s, a, b, r, under, new Color(colour.r * 0.82f, colour.g * 0.82f, colour.b * 0.82f, 0f));
        Face(s, b, c, r, under, new Color(colour.r * 0.82f, colour.g * 0.82f, colour.b * 0.82f, 0f));
    }

    void Spray(ForestShapes.Shape s, Vector3 foot, Quaternion turn, float lng, LeafSheet on, LeafPicture picture, Func<int, float> u)
    {
        while (s.cut.Count < s.verts.Count) s.cut.Add(default);
        var brown = new Color(1.5f, 0.85f, 0.45f, 0f);
        var up = turn * Vector3.up;
        for (int row = 0; row < 3; row++)
            foreach (float side in new[] { -1f, 1f })
            {
                float v = row * 0.5f, half = IslandLeaves.HalfAt(picture, v);
                s.verts.Add(foot + turn * (new Vector3(side * half, 0.06f + (row == 1 ? 0.07f : 0f) + 0.05f * side * (u(14) - 0.5f), v - 0.5f) * lng));
                s.normals.Add(up);
                s.colors.Add(brown);
                s.sway.Add(Vector4.zero);
                s.cut.Add(IslandLeaves.Corner(on, picture, 0.5f + side * half, v, 0.6f, 0f));
            }
        int f = s.verts.Count - 6;
        for (int row = 0; row < 2; row++)
        {
            int a = f + row * 2;
            s.tris.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 });
        }
    }
}
