using System.Collections.Generic;
using UnityEngine;

// The test ground's grass blades round the eye (C143's overnight round 2): every blade belongs to a cell of the ground (a tenth of a metre near the eye, a fifth farther, half a metre past 14 m) and is placed, sized, leaned and turned by a fixed hash of its cell, never a seed, so the same blade stands in the same place whichever eye asks; only where the ground is grass, taller and greener where it is lush, shorter and paler where it is dry, none on earth, mud, shingle or under the water, thinning out to the reach.
public readonly struct TestBlade
{
    public readonly Vector3 foot;
    public readonly float high, lean, turn, lush, wide, seed;

    public TestBlade(Vector3 foot, float high, float lean, float turn, float lush, float wide, float seed = 0f)
    {
        this.seed = seed;
        this.foot = foot;
        this.high = high;
        this.lean = lean;
        this.turn = turn;
        this.lush = lush;
        this.wide = wide;
    }
}

public static class TestGroundBlades
{
    public const float Fine = 0.1f;
    public static readonly (float to, float cell, int perCell, int salt)[] Bands = { (6f, 0.1f, 3, 601), (14f, 0.2f, 4, 701), (float.MaxValue, 0.5f, 4, 801) };

    public static List<TestBlade> Around(Vector2 eye, float reach)
    {
        var all = new List<TestBlade>();
        float from = 0f;
        foreach (var (to, cell, perCell, salt) in Bands)
        {
            float end = Mathf.Min(to, reach);
            if (end > from) Lay(eye, from, end, cell, perCell, salt, all);
            from = end;
        }
        return all;
    }

    static void Lay(Vector2 eye, float from, float to, float cell, int perCell, int salt, List<TestBlade> into)
    {
        var ground = TestGrounds.Current;
        int i0 = Mathf.FloorToInt((eye.x - to) / cell), i1 = Mathf.CeilToInt((eye.x + to) / cell);
        int j0 = Mathf.FloorToInt((eye.y - to) / cell), j1 = Mathf.CeilToInt((eye.y + to) / cell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                float cx = (i + 0.5f) * cell, cz = (j + 0.5f) * cell;
                float d = Vector2.Distance(eye, new Vector2(cx, cz));
                if (d < from || d > to) continue;
                if (cx < 0f || cz < 0f || cx > TestGround.Size || cz > TestGround.Size) continue;
                float h = ground.Height(cx, cz);
                if (h < ground.Water + 0.05f) continue;
                var look = ground.Look(cx, cz, h, TestGrounds.Slope(ground, cx, cz), TestGrounds.Hollow(ground, cx, cz));
                float grass = look.Grass;
                if (grass < 0.25f) continue;
                float thin = to < 20f ? 1f : 1f - Mathf.Clamp01((d - to * 0.7f) / (to * 0.3f));
                int count = Mathf.RoundToInt(perCell * grass * (0.85f + 0.15f * look.lush) * thin);
                for (int k = 0; k < count; k++)
                {
                    float u = Unit(i, j, k * 7 + 1, salt), v = Unit(i, j, k * 7 + 2, salt);
                    float x = (i + u) * cell, z = (j + v) * cell;
                    float tall = Mathf.Lerp(0.09f, 0.3f, look.lush) * (0.5f + 0.9f * Unit(i, j, k * 7 + 3, salt));
                    into.Add(new TestBlade(new Vector3(x, ground.Height(x, z), z), tall, 0.15f + 0.45f * Unit(i, j, k * 7 + 4, salt),
                        Unit(i, j, k * 7 + 5, salt) * 360f, Mathf.Clamp01(look.lush + 0.25f * (Unit(i, j, k * 7 + 6, salt) - 0.5f)), (0.006f + 0.006f * Unit(i, j, k * 7 + 7, salt)) * cell / Fine,
                        Unit(i, j, k * 7 + 8, salt) < look.seeding * 0.12f ? 1f : 0f));
                }
            }
    }

    static float Unit(int i, int j, int k, int salt) => TestGround.Hash(i * 31 + k, j * 17 - k, salt) * 0.5f + 0.5f;
}
