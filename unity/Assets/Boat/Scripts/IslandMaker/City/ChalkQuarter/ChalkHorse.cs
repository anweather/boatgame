using System;
using System.Collections.Generic;
using UnityEngine;

// The white horse of the chalk quarter, cut in the turf of the scarp behind the town (docs/design/cities/chalk/plan.md, "The five"): nine strokes laid by hand, each a line on the hill with a width at every point, about 115 m from tail to nose, looking toward the town. The ground reads the strokes as bare chalk (Cut) and the plan lays them as one thin skin on the hill (Skin), so she is seen as sharp from a boat as from her own back.
public static class ChalkHorse
{
    public static readonly Vector2 At = new(256f, 484f);

    static readonly (float a, float b, float half)[][] Strokes =
    {
        new[] { (-66f, 4f, 0.5f), (-57f, 14f, 1.1f), (-46f, 21f, 1.8f), (-33f, 23f, 3f), (-16f, 19f, 3.7f), (2f, 18.5f, 3.8f), (15f, 23f, 3.7f), (25f, 31f, 3.3f), (32f, 40f, 2.7f), (38f, 44f, 2.3f) },
        new[] { (37f, 44f, 2.3f), (45f, 42f, 2f), (52f, 36.5f, 1.4f), (57f, 31f, 0.7f) },
        new[] { (43f, 40f, 1f), (47f, 34f, 0.9f), (51f, 28.5f, 0.5f) },
        new[] { (34f, 45f, 0.9f), (33f, 50f, 0.8f), (36f, 54f, 0.4f) },
        new[] { (39.5f, 45.5f, 0.9f), (40.5f, 50.5f, 0.8f), (44f, 53.5f, 0.4f) },
        new[] { (13f, 21f, 2.4f), (23f, 13f, 1.8f), (35f, 11f, 1.4f), (42f, 4f, 1f), (47f, 4.5f, 0.6f) },
        new[] { (6f, 11f, 1.6f), (13f, 3f, 1.3f), (10f, -6f, 1f), (14f, -8.5f, 0.6f) },
        new[] { (-33f, 21f, 2.8f), (-38f, 11f, 2f), (-29f, 3f, 1.5f), (-33f, -7f, 1.1f), (-28f, -9f, 0.6f) },
        new[] { (-45f, 14f, 1.7f), (-53f, 7f, 1.4f), (-49f, -2f, 1.1f), (-56f, -6f, 0.6f) },
    };

    static readonly Lazy<List<(Vector2 at, float half)[]>> curves = new(() =>
    {
        var all = new List<(Vector2, float)[]>();
        foreach (var s in Strokes)
        {
            const int each = 6;
            var line = new (Vector2, float)[(s.Length - 1) * each + 1];
            for (int k = 0; k < line.Length; k++)
            {
                int i = Mathf.Min(k / each, s.Length - 2);
                float t = (k - i * each) / (float)each;
                var (a, b, c, d) = (s[Mathf.Max(0, i - 1)], s[i], s[i + 1], s[Mathf.Min(s.Length - 1, i + 2)]);
                float T(float p, float q, float r, float e) => 0.5f * (2f * q + (r - p) * t + (2f * p - 5f * q + 4f * r - e) * t * t + (3f * q - p - 3f * r + e) * t * t * t);
                line[k] = (At + new Vector2(T(a.a, b.a, c.a, d.a), T(a.b, b.b, c.b, d.b)), Mathf.Lerp(b.half, c.half, t));
            }
            all.Add(line);
        }
        return all;
    });

    public static readonly Vector2 Eye = At + new Vector2(42.4f, 43.4f);

    public static float Cut(Vector2 p)
    {
        if (p.x < At.x - 72f || p.x > At.x + 62f || p.y < At.y - 14f || p.y > At.y + 60f) return 0f;
        if (Vector2.Distance(p, Eye) < 0.7f) return 0f;
        foreach (var line in curves.Value)
            for (int i = 1; i < line.Length; i++)
            {
                var ab = line[i].at - line[i - 1].at;
                float t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1].at, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
                if (Vector2.Distance(p, line[i - 1].at + ab * t) < Mathf.Lerp(line[i - 1].half, line[i].half, t)) return 1f;
            }
        return 0f;
    }

    public static KitRecipe Skin(Func<float, float, float> height)
    {
        var r = new KitRecipe("chalk", "white horse", BuildingRole.Street, true, 1f, 1f, 1);
        var g = new Grown(r);
        foreach (var line in curves.Value)
            g.Sheet(4, line.Length - 1, (i, j) =>
            {
                var way = (line[Mathf.Min(line.Length - 1, j + 1)].at - line[Mathf.Max(0, j - 1)].at).normalized;
                var p = line[j].at + new Vector2(way.y, -way.x) * (line[j].half * (i / 2f - 1f));
                return new Vector3(p.x, height(p.x, p.y) + (i is 0 or 4 ? 0.2f : 0.36f), p.y);
            }, (_, _) => ChalkParts.White);
        return r;
    }
}
