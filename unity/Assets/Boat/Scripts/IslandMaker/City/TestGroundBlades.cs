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

    public static List<TestBlade> Around(Vector2 eye, float reach) => Around(eye, reach, TestGrounds.Current, (x, z, h) => TestGrounds.Current.Look(x, z, h, TestGrounds.Slope(TestGrounds.Current, x, z), TestGrounds.Hollow(TestGrounds.Current, x, z)));

    public static List<TestBlade> Around(Vector2 eye, float reach, ITestGround ground, System.Func<float, float, float, TestLook> looked)
    {
        var all = new List<TestBlade>();
        float from = 0f;
        foreach (var (to, cell, perCell, salt) in Bands)
        {
            float end = Mathf.Min(to, reach);
            if (end > from) Lay(eye, from, end, cell, perCell, salt, all, ground, looked);
            from = end;
        }
        return all;
    }

    static void Lay(Vector2 eye, float from, float to, float cell, int perCell, int salt, List<TestBlade> into, ITestGround ground, System.Func<float, float, float, TestLook> looked)
    {
        int i0 = Mathf.FloorToInt((eye.x - to) / cell), i1 = Mathf.CeilToInt((eye.x + to) / cell);
        int j0 = Mathf.FloorToInt((eye.y - to) / cell), j1 = Mathf.CeilToInt((eye.y + to) / cell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                float cx = (i + 0.5f) * cell, cz = (j + 0.5f) * cell;
                float d = Vector2.Distance(eye, new Vector2(cx, cz));
                if (d < from || d > to) continue;
                if (cx < 0f || cz < 0f || cx > ground.Size || cz > ground.Size) continue;
                float h = ground.Height(cx, cz);
                if (h < ground.Water + 0.05f) continue;
                var look = looked(cx, cz, h);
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

    public static void Shaped(List<TestBlade> list, out Vector3[] v, out Vector3[] n, out Vector2[] uv, out int[] tri)
    {
        v = new Vector3[list.Count * 5];
        n = new Vector3[list.Count * 5];
        uv = new Vector2[list.Count * 5];
        tri = new int[list.Count * 9];
        for (int b = 0; b < list.Count; b++)
        {
            var bl = list[b];
            float a = bl.turn * Mathf.Deg2Rad;
            var face = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-face.z, 0f, face.x) * bl.wide;
            var foot = bl.foot + Vector3.down * 0.02f;
            var mid = foot + face * bl.high * bl.lean * 0.35f + Vector3.up * bl.high * 0.55f;
            float high = bl.high * (1f + 0.9f * bl.seed);
            var tip = foot + face * high * bl.lean * (1f - 0.6f * bl.seed) + Vector3.up * high * (1f - 0.3f * bl.lean);
            int k = b * 5;
            v[k] = foot - side; v[k + 1] = foot + side; v[k + 2] = mid - side * 0.7f; v[k + 3] = mid + side * 0.7f; v[k + 4] = tip;
            var up = (Vector3.up + face * 0.3f).normalized;
            for (int q = 0; q < 5; q++) n[k + q] = up;
            float x = bl.seed > 0f ? 0.5f / 16f : (Mathf.Floor(bl.lush * 15.99f) + 0.5f) / 16f;
            uv[k] = uv[k + 1] = new Vector2(x, 0.07f);
            uv[k + 2] = uv[k + 3] = new Vector2(x, 0.5f);
            uv[k + 4] = new Vector2(x, bl.seed > 0f ? 1f : 0.93f);
            int t = b * 9;
            tri[t] = k; tri[t + 1] = k + 2; tri[t + 2] = k + 1;
            tri[t + 3] = k + 1; tri[t + 4] = k + 2; tri[t + 5] = k + 3;
            tri[t + 6] = k + 2; tri[t + 7] = k + 4; tri[t + 8] = k + 3;
        }
    }

    static float Unit(int i, int j, int k, int salt) => TestGround.Hash(i * 31 + k, j * 17 - k, salt) * 0.5f + 0.5f;
}
