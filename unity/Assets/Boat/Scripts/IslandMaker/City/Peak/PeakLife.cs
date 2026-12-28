using System;
using UnityEngine;

// The beasts and the small gatherings of things out of doors on the crown of the peak: goats with their wooden toggles, a cairn, a milking stool, a rack of cheeses, washing on its line (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md).
public static class PeakLife
{
    public static void Goat(Grown g, Vector3 foot, float degrees, int seed, bool grazes, float size = 1f)
    {
        var q = Quaternion.Euler(0f, degrees, 0f);
        float s = size * (0.86f + 0.2f * CrownParts.U(seed, 1, 9501));
        Vector3 P(float x, float y, float z) => foot + q * new Vector3(x, y, z) * s;
        string coat = (seed % 4) switch { 0 => CrownParts.Wool, 1 => CityLooks.Limewash, 2 => CityLooks.Smoked, _ => CrownParts.Cloth }, dark = seed % 3 == 0 ? CrownParts.Soot : coat;
        g.Tube(new[] { P(0f, 0.6f, -0.42f), P(0f, 0.63f, -0.3f), P(0f, 0.6f, 0f), P(0f, 0.64f, 0.27f), P(0f, 0.67f, 0.4f) }, t => s * (0.1f + 0.11f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.1f + 0.8f * t))), 9, (i, j) => j == 1 && i % 3 == 0 ? dark : coat, (a, _) => 1f + 0.12f * Mathf.Abs(Mathf.Sin(a)));
        Vector3 neck = P(0f, 0.7f, 0.36f), head = grazes ? P(0.03f, 0.16f, 0.72f) : P(0f, 1.0f, 0.56f), nose = grazes ? P(0.03f, 0.05f, 0.84f) : P(0f, 0.92f, 0.78f);
        g.Tube(new[] { neck, Vector3.Lerp(neck, head, 0.6f), head }, t => s * (0.115f - 0.045f * t), 7, (_, _) => coat);
        g.Tube(new[] { head - (nose - head) * 0.3f, head, Vector3.Lerp(head, nose, 0.6f), nose }, t => s * (0.045f + 0.045f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t + 0.25f))), 7, (_, _) => dark);
        foreach (float x in new[] { -1f, 1f })
        {
            var up = grazes ? q * new Vector3(0f, 0.3f, -0.2f) : q * new Vector3(0f, 0.3f, -0.12f);
            var root = head - (nose - head) * 0.15f + q * new Vector3(x * 0.03f, 0.06f, 0f) * s;
            g.Tube(new[] { root, root + (up * 0.6f + q * new Vector3(x * 0.05f, 0f, -0.04f)) * s, root + (up + q * new Vector3(x * 0.1f, -0.05f, -0.16f)) * s }, t => s * 0.02f * (1.1f - 0.85f * t), 5, (_, _) => CityLooks.OldBone);
            g.Facet(root, root + q * new Vector3(x * 0.15f, -0.03f, 0f) * s, root + q * new Vector3(x * 0.03f, -0.08f, 0f) * s, coat);
            foreach (float z in new[] { -0.3f, 0.28f }) g.Tube(new[] { P(x * 0.1f, 0.56f, z), P(x * 0.11f, 0.3f, z + (z < 0f ? -0.05f : 0.01f)), P(x * 0.11f, 0f, z) }, t => s * (0.055f - 0.03f * t), 5, (_, j) => j > 1 ? CrownParts.Soot : coat);
        }
        g.Facet(P(-0.03f, 0.7f, -0.42f), P(0.03f, 0.7f, -0.42f), P(0f, 0.78f, -0.54f), coat);
        g.Tube(new[] { grazes ? P(0.02f, 0.36f, 0.55f) : P(0f, 0.72f, 0.5f), grazes ? P(0.02f, 0.27f, 0.53f) : P(0f, 0.62f, 0.5f) }, t => s * (0.02f + 0.03f * t), 7, (_, _) => CrownParts.Timber);
    }

    public static void Cairn(Grown g, Vector3 foot, float high, int seed)
    {
        float y = 0f;
        for (int k = 0; y < high; k++)
        {
            float size = Mathf.Lerp(0.3f, 0.09f, y / high) * high;
            CrownParts.Boulder(g, foot + new Vector3(0.05f * (CrownParts.U(seed, k, 9511) - 0.5f), y + size * 0.4f, 0.05f * (CrownParts.U(seed, k, 9512) - 0.5f)), size * 0.75f, seed + k);
            y += size * 0.95f;
        }
    }

    public static void Washing(Grown g, Vector3 a, Vector3 b, int seed, float drop = 0.9f)
    {
        CrownParts.Line(g, a, b, 0.16f, 0.012f, 8);
        float l = Vector3.Distance(a, b);
        int n = Mathf.Max(2, Mathf.FloorToInt(l / 0.95f));
        for (int k = 0; k < n; k++)
        {
            float u0 = (k + 0.14f + 0.1f * CrownParts.U(seed, k, 9521)) / n, u1 = (k + 0.82f) / n;
            Vector3 On(float u) => Vector3.Lerp(a, b, u) - Vector3.up * (0.64f * u * (1f - u));
            CrownParts.Hung(g, On(u0), On(u1), drop * (0.6f + 0.6f * CrownParts.U(seed, k, 9522)), CrownParts.U(seed, k, 9523) < 0.2f ? CrownParts.Brown : k % 2 == 0 ? CrownParts.Cloth : CrownParts.Wool, seed + k, 0.07f);
        }
    }
}
