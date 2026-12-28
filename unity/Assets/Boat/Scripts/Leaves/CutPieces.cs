using System;
using System.Collections.Generic;
using UnityEngine;

// The few faces a cut leaf's picture is laid on (#1709, CutLeaves): a spray folded across its middle and cut close to its picture, a long leaf or a frond bent along its rib with its halves raised, a palm's feather that bows and rolls on its way out with its two combs held up at the root and hanging toward its tip, a card of a part of a picture, and a flat patch that follows the ground; each corner with its place, its normal, its two numbers for the shader and how far out it is, for the kit's skins and the islands' plants alike.
public sealed class CutPieces
{
    public readonly List<Vector3> at = new(), normals = new();
    public readonly List<Vector2> cut = new();
    public readonly List<int> triangles = new();

    static readonly int[] Folded = { 0, 1, 3, 0, 3, 2, 2, 3, 5, 2, 5, 4 }, Plain = { 0, 1, 3, 0, 3, 2 };

    public void Clear()
    {
        at.Clear();
        normals.Clear();
        cut.Clear();
        triangles.Clear();
    }

    void Corner(Vector3 p, Vector3 n, Vector2 c)
    {
        at.Add(p);
        normals.Add(n);
        cut.Add(c);
    }

    void Faces(int first, int[] faces)
    {
        foreach (int i in faces) triangles.Add(first + i);
    }

    public void Spray(LeafSpray spray, Vector3 foot, Vector3 way, Vector3 face, float length, float wide, float fold, float loose, Func<Vector3, (Vector3 n, float open)> lit, bool turned = false, bool folded = true)
    {
        way = way.normalized;
        var side = Vector3.Cross(way, face);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.Cross(way, way.y > 0.9f ? Vector3.right : Vector3.up).normalized;
        var up = Vector3.Cross(side, way);
        int first = at.Count;
        for (int j = 0; j < CutLeaves.Rows.Length; j += folded ? 1 : 2)
            foreach (float s in new[] { -1f, 1f })
            {
                float v = CutLeaves.Rows[j], half = folded ? CutLeaves.HalfWide[j] : 0.5f;
                var p = foot + way * (length * v) + side * (s * half * wide) + up * (fold * length * (1f - Mathf.Abs(2f * v - 1f)));
                var (n, open) = lit(p);
                Corner(p, n, CutLeaves.Corner(spray, 0.5f + (turned ? -s : s) * half, v, open, loose * (0.25f + 0.75f * v)));
            }
        Faces(first, folded ? Folded : Plain);
    }

    public void Strip(LeafSpray spray, float from, float to, Vector3 root, Vector3 way, float length, float wide, float bend, int parts, float raised, float open, float loose)
    {
        way = way.normalized;
        var side = Vector3.Cross(Vector3.up, way);
        side = side.sqrMagnitude < 1e-4f ? Vector3.right : side.normalized;
        int first = at.Count;
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts;
            var on = root + way * (length * t) + Vector3.down * (bend * length * t * t);
            var n = Vector3.Cross(way + Vector3.down * (2f * bend * t), side).normalized;
            if (n.y < 0f) n = -n;
            n = (n + Vector3.up * 0.4f).normalized;
            for (int k = -1; k <= 1; k++)
                Corner(on + side * (k * 0.5f * wide) + n * (Mathf.Abs(k) * raised * wide), (n - side * (k * 0.45f)).normalized, CutLeaves.Corner(spray, Mathf.Lerp(from, to, 0.5f + 0.5f * k), t, open * (0.55f + 0.45f * t), loose * t));
        }
        for (int i = 0; i < parts; i++)
            for (int k = 0; k < 2; k++)
            {
                int a = first + i * 3 + k;
                foreach (int j in new[] { a, a + 1, a + 4, a, a + 4, a + 3 }) triangles.Add(j);
            }
    }

    public void Hanging(LeafSpray spray, float from, float to, Vector3 top, Vector3 side, float length, float wide, float open, float loose)
    {
        int first = at.Count;
        var n = (Vector3.Cross(side, Vector3.up) + Vector3.up * 0.6f).normalized;
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            Corner(top + side * ((u - 0.5f) * wide) + Vector3.down * (v * length), n, CutLeaves.Corner(spray, Mathf.Lerp(from, to, u), v, open, loose * v));
        }
        Faces(first, Plain);
    }

    public void Card(LeafSpray spray, Vector4 of, Vector3 foot, Vector3 side, Vector3 up, Vector3 lit, float open, float loose)
    {
        int first = at.Count;
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            Corner(foot + side * (u - 0.5f) + up * v, lit.normalized, CutLeaves.Corner(spray, of.x + of.z * u, of.y + of.w * v, open, loose * v));
        }
        Faces(first, Plain);
    }

    public static float FeatherKept(float t) => t < 0.34f ? Mathf.Lerp(0.28f, 0.95f, t / 0.34f) : t < 0.66f ? 0.95f : Mathf.Lerp(0.95f, 0.36f, (t - 0.66f) / 0.34f);

    public void Feather(LeafSpray spray, float from, float to, Vector3 root, Vector3 way, float length, float wide, float droop, int parts, float held, float hangs, float rolled, float open, float loose)
    {
        way = way.normalized;
        var flat = Vector3.Cross(Vector3.up, way);
        flat = flat.sqrMagnitude < 1e-4f ? Vector3.right : flat.normalized;
        int first = at.Count;
        var on = root;
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts, bow = Mathf.Lerp(held, -hangs, Mathf.Clamp01(t * 1.6f)), roll = rolled * t, kept = FeatherKept(t);
            var over = Vector3.Cross(way, flat).normalized;
            var side = (flat * Mathf.Cos(roll) + over * Mathf.Sin(roll)).normalized;
            var up = Vector3.Cross(way, side).normalized;
            for (int k = -1; k <= 1; k++)
            {
                var out_ = side * (k * Mathf.Cos(bow)) + up * (Mathf.Abs(k) * Mathf.Sin(bow));
                Corner(on + out_ * (0.5f * wide * kept), (up + side * (k * 0.55f) + Vector3.up * 0.35f).normalized, CutLeaves.Corner(spray, Mathf.Lerp(from, to, 0.5f + 0.5f * k * kept), t, open * Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(t * 1.6f)), loose * t));
            }
            for (int s = 0; s < 3 && i < parts; s++)
            {
                on += way * (length / parts / 3f);
                way = (way + Vector3.down * (droop / parts / 3f * (0.7f + 0.9f * (i + s / 3f) / parts))).normalized;
            }
        }
        for (int i = 0; i < parts; i++)
            for (int k = 0; k < 2; k++)
            {
                int a = first + i * 3 + k;
                foreach (int j in new[] { a, a + 1, a + 4, a, a + 4, a + 3 }) triangles.Add(j);
            }
    }

    public void Patch(LeafSpray spray, int quarter, Vector3 middle, float turned, float wide, Func<Vector3, float> ground)
    {
        int first = at.Count;
        Vector3 along = new(Mathf.Sin(turned), 0f, Mathf.Cos(turned)), side = new(along.z, 0f, -along.x);
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            var p = middle + side * ((u - 0.5f) * wide) + along * ((v - 0.5f) * wide);
            p.y = ground(p);
            Corner(p, Vector3.up, CutLeaves.Corner(spray, 0.5f * (quarter % 2 + u), 0.5f * (quarter / 2 % 2 + v), 1f, 0f));
        }
        Faces(first, Plain);
    }
}
