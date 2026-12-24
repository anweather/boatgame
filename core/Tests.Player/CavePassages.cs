using System;
using System.Collections.Generic;
using UnityEngine;

// Passages for the cave body's tests: one skin from a chamber through a passage of a given width, height, shape, bend and roughness to a second chamber, closed at both ends.
public sealed class CavePassages
{
    public enum Shape { Round, Square, Tent, Slot, Keyhole, Leaning }

    public float wide, high, bends, rises, rough;
    public Shape shape;
    public int seed;
    public const float Chamber = 2.6f, Long = 9f;
    const int Around = 28;

    public readonly List<Vector3> line = new();

    public Vector3 Middle(float s) => new(Mathf.Sin(s * 0.9f) * bends, s * rises, s);

    float Grain(int i, int k) => (Seeded.Unit(seed, i, k) - 0.5f) * 2f;

    Vector2 Ring(float a, float w, float h, float share)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a), x, y;
        float sharp = shape == Shape.Square ? 0.35f : 1f;
        x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), sharp) * w * 0.5f;
        y = Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), sharp) * h * 0.5f + h * 0.5f;
        float up = y / h;
        float narrow = shape switch { Shape.Tent => 1.35f - 0.9f * up, Shape.Slot => 0.35f + 0.9f * up, Shape.Keyhole => up < 0.45f ? 0.45f : 1.15f, _ => 1f };
        x *= Mathf.Lerp(1f, narrow, share);
        if (shape == Shape.Leaning) x += (up - 0.5f) * h * 0.45f * share;
        return new Vector2(x, y);
    }

    public CaveSkin Skin()
    {
        var rings = new List<Vector3[]>();
        const float step = 0.22f;
        for (float s = -Chamber; s <= Long + Chamber + 0.01f; s += step)
        {
            float into = Mathf.Clamp01(Mathf.Min(s + 0.4f, Long + 0.4f - s) / 0.8f), w = Mathf.Lerp(Chamber, wide, into), h = Mathf.Lerp(Chamber, high, into);
            var ring = new Vector3[Around];
            for (int k = 0; k < Around; k++)
            {
                var p = Ring((k + 0.5f) / Around * Mathf.PI * 2f, w, h, into);
                float g = rough * into;
                ring[k] = Middle(Mathf.Clamp(s, -0.4f, Long + 0.4f)) + new Vector3(p.x + Grain(rings.Count, k) * g, p.y + Grain(rings.Count, k + 100) * g, 0f);
                ring[k].z = s;
            }
            rings.Add(ring);
        }
        var all = new List<float>();
        void Tri(Vector3 a, Vector3 b, Vector3 c)
        {
            foreach (var v in new[] { a, b, c })
            {
                all.Add(v.x);
                all.Add(v.y);
                all.Add(v.z);
            }
        }
        for (int i = 0; i + 1 < rings.Count; i++)
            for (int k = 0; k < Around; k++)
            {
                int m = (k + 1) % Around;
                Tri(rings[i][k], rings[i][m], rings[i + 1][k]);
                Tri(rings[i][m], rings[i + 1][m], rings[i + 1][k]);
            }
        foreach (var ring in new[] { rings[0], rings[^1] })
        {
            var mid = Vector3.zero;
            foreach (var v in ring) mid += v / Around;
            for (int k = 0; k < Around; k++) Tri(ring[k], ring[(k + 1) % Around], mid);
        }
        return new CaveSkin(all.ToArray());
    }

    public static IEnumerable<CavePassages> Many(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float U(int k) => Seeded.Unit(4711, i, k);
            yield return new CavePassages
            {
                seed = i,
                shape = (Shape)(i % 6),
                wide = 0.2f + 2f * U(1) * U(1),
                high = 0.25f + 2.6f * U(2) * U(2),
                bends = 0.7f * U(3),
                rises = 0.5f * (U(4) - 0.5f),
                rough = U(5) * 0.05f,
            };
        }
    }

    public override string ToString() => $"{seed}: {shape} {wide:0.00} x {high:0.00}, bends {bends:0.00}, rises {rises:0.00}, rough {rough:0.00}";
}
