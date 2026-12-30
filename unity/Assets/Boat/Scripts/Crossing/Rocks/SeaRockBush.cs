using System.Collections.Generic;
using UnityEngine;

// The one bush on a slab of rock at sea (SeaRockForm.BushSlab), bent all one way by the wind: six boughs from one root and leaves at their ends, fewer and larger the farther off it is seen, laid as the rock's own corners so that it costs no draw.
public static class SeaRockBush
{
    public delegate int BushCorner(Vector3 at, Vector3 way, byte white, byte tone, byte kind, float open);

    static readonly int[] leaves = { 520, 150, 46 };

    public static void Grow(int seed, Vector3 root, int level, BushCorner put, List<int> tris)
    {
        float U(int k) => Seeded.Unit(seed, k, 5771);
        float size = Mathf.Lerp(0.85f, 1.25f, U(1)), blown = U(2) < 0.5f ? 1f : -1f;
        Vector3 Bough(int b, float t)
        {
            float a = 6.28f * U(10 + b);
            return root + new Vector3(Mathf.Sin(a) * 0.75f * t + blown * 1.15f * t * t, 1.75f * Mathf.Pow(t, 0.75f) * (0.7f + 0.3f * U(20 + b)), Mathf.Cos(a) * 0.8f * t) * size;
        }
        const int boughs = 6;
        for (int b = 0; b < boughs && level < 2; b++)
            for (int s = 0; s < 3; s++)
                for (int side = 0; side < 3; side++)
                {
                    Vector3 p = Bough(b, s / 3f), q = Bough(b, (s + 1) / 3f), axis = (q - p).normalized, u = Vector3.Cross(axis, Vector3.forward).normalized, w = Vector3.Cross(axis, u);
                    float thick = 0.09f * size;
                    Vector3 Round(int k) => u * Mathf.Sin(k * 2.0944f) + w * Mathf.Cos(k * 2.0944f);
                    Vector3 n0 = Round(side), n1 = Round(side + 1);
                    int o = put(p + n0 * thick * (1f - s / 3.6f), n0, 0, 90, SeaRockMade.Bark, 0.6f);
                    put(p + n1 * thick * (1f - s / 3.6f), n1, 0, 90, SeaRockMade.Bark, 0.6f);
                    put(q + n0 * thick * (1f - (s + 1) / 3.6f), n0, 0, 90, SeaRockMade.Bark, 0.7f);
                    put(q + n1 * thick * (1f - (s + 1) / 3.6f), n1, 0, 90, SeaRockMade.Bark, 0.7f);
                    tris.AddRange(new[] { o, o + 1, o + 2, o + 1, o + 3, o + 2 });
                }
        float leaf = 0.15f * size * Mathf.Sqrt((float)leaves[0] / leaves[level]) * (level == 0 ? 1f : 1.12f);
        for (int k = 0; k < leaves[level]; k++)
        {
            float L(int n) => Seeded.Unit(seed, k * 7 + level, n, 5772);
            var ball = new Vector3(L(1) - 0.5f, L(2) - 0.5f, L(3) - 0.5f);
            if (ball.sqrMagnitude > 0.25f) ball = ball.normalized * 0.5f;
            var middle = Bough(k % boughs, 0.55f + 0.45f * L(4));
            var at = middle + Vector3.Scale(ball, new Vector3(1.05f, 0.62f, 1f)) * size;
            Vector3 a = new Vector3(L(5) - 0.5f + 0.5f * blown, L(6) - 0.3f, L(7) - 0.5f).normalized, c = Vector3.Cross(a, new Vector3(L(8) - 0.5f, 0.6f, L(9) - 0.5f)).normalized;
            var way = (ball * 1.6f + Vector3.up * 0.55f).normalized;
            byte tone = (byte)(255f * L(10));
            float open = Mathf.Clamp01(0.55f + ball.y * 0.9f + 0.2f * L(11));
            int o = put(at - a * leaf, way, 0, tone, SeaRockMade.Leaf, open);
            put(at + c * leaf * 0.55f, way, 0, tone, SeaRockMade.Leaf, open);
            put(at + a * leaf, way, 0, tone, SeaRockMade.Leaf, open);
            put(at - c * leaf * 0.55f, way, 0, tone, SeaRockMade.Leaf, open);
            tris.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 });
        }
    }
}
