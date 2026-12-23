using System;
using System.Collections.Generic;
using UnityEngine;

// The loose bits' few shapes as triangles (TroddenBits), none past Heaviest, each in its own size and turn on the ground; Tiles lays a place's bits in square tiles, each one mesh, so near ground is a few draws and far ground none.
public sealed class TroddenTile
{
    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<int> tris = new();
    public Vector2 middle;
}

public static class TroddenShapes
{
    public const int Heaviest = 20;
    public const float TileWide = 8f, SeenTo = 18f, Pebble = 0.085f;

    public static List<TroddenTile> Tiles(TroddenBits bits, Func<Vector2, float> groundAt)
    {
        var tiles = new Dictionary<(int, int), TroddenTile>();
        foreach (var b in bits.all)
        {
            var key = (Mathf.FloorToInt(b.at.x / TileWide), Mathf.FloorToInt(b.at.y / TileWide));
            if (!tiles.TryGetValue(key, out var t)) tiles[key] = t = new TroddenTile { middle = new Vector2(key.Item1 + 0.5f, key.Item2 + 0.5f) * TileWide };
            Lay(b, groundAt, (p, q, r, n) =>
            {
                int k = t.verts.Count;
                t.verts.AddRange(new[] { p, q, r });
                for (int i = 0; i < 3; i++)
                {
                    t.normals.Add(n);
                    t.colours.Add(b.colour);
                    t.tris.Add(k + i);
                }
                if (b.shape is TroddenShape.Tuft or TroddenShape.Nettle) t.tris.AddRange(new[] { k, k + 2, k + 1 });
            });
        }
        return new List<TroddenTile>(tiles.Values);
    }

    public static void Lay(TroddenBit b, Func<Vector2, float> groundAt, Action<Vector3, Vector3, Vector3, Vector3> face)
    {
        const float e = 0.12f;
        float h = groundAt(b.at);
        var up = new Vector3(groundAt(b.at - new Vector2(e, 0f)) - groundAt(b.at + new Vector2(e, 0f)), 2f * e, groundAt(b.at - new Vector2(0f, e)) - groundAt(b.at + new Vector2(0f, e))).normalized;
        bool grows = b.shape is TroddenShape.Tuft or TroddenShape.Nettle;
        var turn = Quaternion.FromToRotation(Vector3.up, grows ? Vector3.up : up) * Quaternion.Euler(b.tilt, b.turn, b.tilt * 0.6f);
        var foot = new Vector3(b.at.x, h + b.lift, b.at.y);
        Vector3 P(float x, float y, float z) => foot + turn * new Vector3(x * b.size.x, y * b.size.y, z * b.size.z);
        float U(int k) => Seeded.Unit(b.seed, k);
        void Flat(Vector3 p, Vector3 q, Vector3 r)
        {
            var n = Vector3.Cross(q - p, r - p).normalized;
            if (n.y < -0.2f)
            {
                (q, r) = (r, q);
                n = -n;
            }
            face(p, q, r, n);
        }
        void Out(Vector3 p, Vector3 q, Vector3 r, Vector3 from)
        {
            var n = Vector3.Cross(q - p, r - p).normalized;
            if (Vector3.Dot(n, (p + q + r) / 3f - from) < 0f)
            {
                (q, r) = (r, q);
                n = -n;
            }
            face(p, q, r, n);
        }
        void Domed(int sides, float shoulder, float rise)
        {
            var mid = P(0f, 0.2f, 0f);
            for (int k = 0; k < sides; k++)
            {
                Vector3 Ring(int j, float r, float y)
                {
                    j %= sides;
                    float a = 6.2832f * j / sides, w = r * (0.42f + 0.16f * U(30 + j));
                    return P(Mathf.Cos(a) * w, y, Mathf.Sin(a) * w);
                }
                Out(Ring(k, 1f, -0.2f), Ring(k + 1, 1f, -0.2f), Ring(k + 1, shoulder, rise), mid);
                Out(Ring(k, 1f, -0.2f), Ring(k + 1, shoulder, rise), Ring(k, shoulder, rise), mid);
                Out(Ring(k, shoulder, rise), Ring(k + 1, shoulder, rise), P(0.08f, 1f, 0.04f), mid);
            }
        }
        void Boxed(float worn)
        {
            float J(int k) => 0.5f - worn * U(60 + k);
            Vector3 a = P(-J(0), 1f, -J(1)), b1 = P(J(2), 1f, -J(3)), c = P(J(4), 1f, J(5)), d = P(-J(6), 1f, J(7));
            Vector3 L(Vector3 v) => v - turn * new Vector3(0f, b.size.y * 1.4f, 0f);
            var mid = (a + c) * 0.5f - Vector3.up * (b.size.y * 0.5f);
            Out(a, b1, c, mid);
            Out(a, c, d, mid);
            foreach (var (p, q) in new[] { (a, b1), (b1, c), (c, d), (d, a) })
            {
                Out(p, q, L(q), mid);
                Out(p, L(q), L(p), mid);
            }
        }
        switch (b.shape)
        {
            case TroddenShape.Chip:
                Flat(P(-0.5f, 0.1f, -0.4f), P(0.5f, 0.3f, -0.5f), P(0.1f, 1.2f, 0.1f));
                Flat(P(0.5f, 0.3f, -0.5f), P(0.3f, 0.2f, 0.5f), P(0.1f, 1.2f, 0.1f));
                Flat(P(0.3f, 0.2f, 0.5f), P(-0.5f, 0.1f, -0.4f), P(0.1f, 1.2f, 0.1f));
                break;
            case TroddenShape.Strand:
                float bow = 2.4f * (U(1) - 0.5f);
                Flat(P(-0.5f, 1f, -0.5f), P(0.5f, 1f, -0.5f), P(bow, 1.6f, 0f));
                Flat(P(bow - 0.5f, 1.6f, 0f), P(bow + 0.5f, 1.6f, 0f), P(0f, 1f, 0.5f));
                break;
            case TroddenShape.Petal:
                Flat(P(0f, 0.2f, -0.5f), P(0.5f, 1.2f, 0f), P(0f, 0.6f, 0.5f));
                Flat(P(0f, 0.2f, -0.5f), P(0f, 0.6f, 0.5f), P(-0.5f, 1.4f, 0f));
                break;
            case TroddenShape.Stone when Mathf.Max(b.size.x, b.size.z) < Pebble:
            case TroddenShape.Lump:
                for (int k = 0; k < 4; k++)
                {
                    float a = 1.5708f * k + U(2), c = a + 1.5708f;
                    Out(P(Mathf.Cos(a) * 0.5f, 0f, Mathf.Sin(a) * 0.5f), P(Mathf.Cos(c) * 0.5f, 0f, Mathf.Sin(c) * 0.5f), P(0.1f, 1f, 0f), P(0f, 0f, 0f));
                }
                break;
            case TroddenShape.Stone:
                Domed(5, 0.62f, 0.75f);
                break;
            case TroddenShape.Float:
                Domed(5, 0.8f, 0.8f);
                break;
            case TroddenShape.Moss:
                Domed(5, 0.66f, 0.8f);
                break;
            case TroddenShape.Slab:
                Boxed(0.14f);
                break;
            case TroddenShape.Plank:
                Boxed(0.03f);
                break;
            case TroddenShape.Log:
                for (int k = 0; k < 6; k++)
                {
                    Vector3 R(int j, float z) => P(Mathf.Cos(1.0472f * j) * 0.5f, 0.42f + Mathf.Sin(1.0472f * j) * 0.5f, z);
                    Out(R(k, -0.5f), R(k + 1, -0.5f), R(k + 1, 0.5f), P(0f, 0.42f, 0f));
                    Out(R(k, -0.5f), R(k + 1, 0.5f), R(k, 0.5f), P(0f, 0.42f, 0f));
                    if (k % 3 == 0) continue;
                    foreach (float z in new[] { -0.5f, 0.5f })
                        if (k is 1 or 2 && (z < 0f) == (k == 1)) Out(R(0, z), R(2, z), R(4, z), P(0f, 0.42f, 0f));
                }
                break;
            case TroddenShape.Tuft:
                for (int k = 0; k < 7; k++)
                {
                    float a = 0.9f * k + 6f * U(3), out_ = 0.12f + 0.4f * U(4 + k), high = 0.55f + 0.6f * U(12 + k);
                    Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x);
                    Vector3 root = way * 0.08f, tip = way * (out_ * 1.5f) + Vector3.up * high;
                    Vector3 At(Vector3 v) => P(v.x, v.y, v.z);
                    face(At(root - side * 0.055f), At(root + side * 0.055f), At(tip), (Vector3.up + way * 0.4f).normalized);
                }
                break;
            case TroddenShape.Nettle:
                for (int k = 0; k < 5; k++)
                {
                    float a = 2.3f * k + 6f * U(3), y = 0.25f + 0.15f * k, r = 0.6f * (1f - 0.12f * k) * (0.7f + 0.5f * U(20 + k));
                    Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x);
                    Vector3 At(Vector3 v) => P(v.x, v.y, v.z);
                    face(At(Vector3.up * y), At(way * (r * 0.45f) + side * (r * 0.3f) + Vector3.up * (y + 0.1f)), At(way * r + Vector3.up * (y - 0.05f)), (Vector3.up + way * 0.3f).normalized);
                    face(At(Vector3.up * y), At(way * r + Vector3.up * (y - 0.05f)), At(way * (r * 0.45f) - side * (r * 0.3f) + Vector3.up * (y + 0.1f)), (Vector3.up + way * 0.3f).normalized);
                }
                break;
        }
    }
}
