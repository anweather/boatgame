// The path kit's stones (C172, first the hill path's, F63): small stones from a few centimetres to a hand across lying proud on the path's earth, more at its sides than down its trodden line, a few shapes turned and sized from the seed, as one faceted mesh in the frame it is asked for, as many as the ground the path crosses shows (PathEarthLook), and over a trodden area more toward its rim, that the land's shader draws as rock and that casts its shadow.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PathStones
{
    public const float Apart = 0.35f, Smallest = 0.03f, Largest = 0.16f, Sunk = 0.3f;
    const int Salt = 6301;
    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> colors = new();
    public readonly List<int> tris = new();
    public readonly List<Vector3> stones = new();

    public static PathStones Of(IReadOnlyList<WornPath> paths, Func<Vector2, float> groundAt, Vector2 frame)
    {
        if (paths == null || paths.Count == 0) return null;
        var made = new PathStones();
        foreach (var path in paths)
            if (path.Area) made.OnArea(path, groundAt, frame);
            else made.Along(path, groundAt, frame);
        return made;
    }

    void Along(WornPath path, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float share = PathEarthLook.Of(path.ground).stones;
        int k = 0;
        for (int i = 0; i + 1 < path.line.Count; i++)
        {
            var a = path.line[i];
            var b = path.line[i + 1];
            float wide = path.halfWide[i];
            float length = (b - a).magnitude;
            var side = length > 1e-4f ? new Vector2(a.y - b.y, b.x - a.x) / length : Vector2.zero;
            for (float t = 0f; t < length; t += Apart, k++)
            {
                float across = (Seeded.Unit(path.seed + Salt, k, 1) * 2f - 1f) * wide * 1.15f;
                float sides = Mathf.Abs(across) / wide;
                if (Seeded.Unit(path.seed + Salt, k, 2) > Mathf.Lerp(0.12f, 0.55f, sides) * share) continue;
                var at = a + (b - a) * (t / Mathf.Max(length, 1e-4f)) + side * across;
                if (path.From(at, out float there) > there * 1.2f) continue;
                Laid(path, k, at, groundAt, frame);
            }
        }
    }

    void OnArea(WornPath path, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float share = PathEarthLook.Of(path.ground).stones;
        float reach = path.halfWide[0];
        int k = 0;
        for (float y = -reach; y <= reach; y += Apart)
            for (float x = -reach; x <= reach; x += Apart, k++)
            {
                var offset = new Vector2(x, y) + new Vector2(Seeded.Unit(path.seed + Salt, k, 1) - 0.5f, Seeded.Unit(path.seed + Salt, k, 6) - 0.5f) * Apart;
                float sides = offset.magnitude / reach;
                if (sides > 1.1f || Seeded.Unit(path.seed + Salt, k, 2) > Mathf.Lerp(0.06f, 0.45f, sides) * share) continue;
                Laid(path, k, path.line[0] + offset, groundAt, frame);
            }
    }

    void Laid(WornPath path, int k, Vector2 at, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float u = Seeded.Unit(path.seed + Salt, k, 3);
        float size = Mathf.Lerp(Smallest, Largest, u * u);
        var local = at - frame;
        Stone(new Vector3(local.x, groundAt(local), local.y), size, Seeded.Unit(path.seed + Salt, k, 4) * 360f, Mathf.FloorToInt(Seeded.Unit(path.seed + Salt, k, 5) * 3f), k);
    }

    void Stone(Vector3 at, float size, float turn, int kind, int k)
    {
        stones.Add(at);
        int ring = 5 + kind;
        float flat = 0.45f + 0.15f * kind;
        var rot = Quaternion.Euler(0f, turn, 0f);
        var points = new Vector3[ring + 2];
        for (int j = 0; j < ring; j++)
        {
            float angle = j * Mathf.PI * 2f / ring;
            float reach = size * (0.8f + 0.4f * Seeded.Unit(Salt + kind, k, j)) * (j % 2 == 0 ? 1f : 0.85f);
            points[j] = at + rot * new Vector3(Mathf.Cos(angle) * reach, size * 0.15f, Mathf.Sin(angle) * reach * 0.75f);
        }
        points[ring] = at + rot * new Vector3(size * 0.15f, size * flat, 0f);
        points[ring + 1] = at + new Vector3(0f, -size * Sunk, 0f);
        for (int j = 0; j < ring; j++)
        {
            int next = (j + 1) % ring;
            Face(points[j], points[ring], points[next]);
            Face(points[next], points[ring + 1], points[j]);
        }
    }

    void Face(Vector3 a, Vector3 b, Vector3 c)
    {
        var normal = Vector3.Cross(b - a, c - a).normalized;
        int first = verts.Count;
        foreach (var p in new[] { a, b, c })
        {
            verts.Add(p);
            normals.Add(normal);
            colors.Add(new Color(0f, 1f, 0f, 1f));
        }
        tris.Add(first);
        tris.Add(first + 1);
        tris.Add(first + 2);
    }
}
