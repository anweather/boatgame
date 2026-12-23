using UnityEngine;

// A test ground's picture as plain sums (C143): its heights at points a step apart over its square, and its colour at each, its cover's look there blended (TestPalette.Of), a steep face darker toward its foot and at the water's mark (TestGrounds.FaceShade), a ground that says its edges are ragged read twice a few metres apart. TestGroundDrawn draws it in the test ground's scene, CapTownGround in play.
public static class TestGroundPicture
{
    public const float HollowReach = 6f, SteadyFrom = 0.8f, SteadyFull = 0.55f;
    public const int SteadyReach = 2;

    static readonly Vector2Int[] Around = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1), new(1, 1), new(-1, 1), new(1, -1), new(-1, -1) };

    public static float[] Heights(ITestGround ground, float step, int across)
    {
        var fine = new float[across * across];
        LowWork.For(0, across, j =>
        {
            for (int i = 0; i < across; i++) fine[j * across + i] = ground.Height(i * step, j * step);
        });
        return fine;
    }

    public static float At(float[] fine, int m, int i, int j) => fine[Mathf.Clamp(j, 0, m - 1) * m + Mathf.Clamp(i, 0, m - 1)];

    public static Vector2 Rises(float[] fine, int m, int i, int j, float step) => new((At(fine, m, i + 1, j) - At(fine, m, i - 1, j)) / (2f * step), (At(fine, m, i, j + 1) - At(fine, m, i, j - 1)) / (2f * step));

    public static Color Painted(ITestGround ground, TestPalette palette, float[] fine, int m, int i, int j, float step, out float slope, out float hollow)
    {
        int reach = Mathf.RoundToInt(HollowReach / step);
        float h = fine[j * m + i], x = i * step, z = j * step;
        slope = Rises(fine, m, i, j, step).magnitude;
        float around = (At(fine, m, i + reach, j) + At(fine, m, i - reach, j) + At(fine, m, i, j + reach) + At(fine, m, i, j - reach)) * 0.25f;
        hollow = around - h;
        var c = Seen(ground, palette, x, z, h, slope, hollow);
        if (slope <= TestGrounds.FaceFrom) return c;
        float highest = h, lowest = h;
        foreach (float r in TestGrounds.FaceReach)
        {
            int s = Mathf.RoundToInt(r / step);
            for (int a = 0; a < 8; a++)
            {
                float v = At(fine, m, i + Around[a].x * s, j + Around[a].y * s);
                highest = Mathf.Max(highest, v);
                lowest = Mathf.Min(lowest, v);
            }
        }
        float shade = TestGrounds.FaceShade(x, z, slope, h, highest, lowest, ground.Water);
        return new Color(c.r * shade, c.g * shade, c.b * shade, c.a);
    }

    public static Color Seen(ITestGround ground, TestPalette palette, float x, float z, float h, float slope, float hollow)
    {
        float ragged = ground.Ragged;
        if (ragged <= 0f) return palette.Of(ground.Look(x, z, h, slope, hollow));
        var a = TestGrounds.Rag(x, z, ragged, 2301);
        var b = TestGrounds.Rag(x, z, ragged, 2311);
        var one = palette.Of(ground.Look(x + a.x, z + a.y, h, slope, hollow));
        var two = palette.Of(ground.Look(x - b.x, z - b.y, h, slope, hollow));
        return new Color((one.r + two.r) * 0.5f, (one.g + two.g) * 0.5f, (one.b + two.b) * 0.5f, (one.a + two.a) * 0.5f);
    }

    public static Vector3[] Steadied(Vector3[] normals, int n)
    {
        var steadied = (Vector3[])normals.Clone();
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var own = normals[j * n + i];
                if (own.y >= SteadyFrom) continue;
                var sum = Vector3.zero;
                for (int dj = -SteadyReach; dj <= SteadyReach; dj++)
                    for (int di = -SteadyReach; di <= SteadyReach; di++)
                    {
                        int a = Mathf.Clamp(i + di, 0, n - 1), b = Mathf.Clamp(j + dj, 0, n - 1);
                        sum += normals[b * n + a];
                    }
                float steep = Mathf.Clamp01((SteadyFrom - own.y) / (SteadyFrom - SteadyFull));
                steadied[j * n + i] = Vector3.Lerp(own, sum.normalized, steep).normalized;
            }
        });
        return steadied;
    }
}
