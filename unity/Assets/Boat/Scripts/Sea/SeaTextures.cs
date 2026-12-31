using UnityEngine;

// The sea's two textures as plain sums of the seed (Sea makes the textures from them): the lace, two layers of cells whose edges are the foam's lace, and the detail, 56 small waves' slopes and height on a tile, with how much of the slope each mip level keeps (_SeaDetailKept); and the noise, whatever the seed: a number a cell, the very ones Sea.shader's GustHash gives, which its GustNoise reads four at once between and so need not work out.
public static class SeaTextures
{
    public const int Side = 256;

    public static Color[] LacePixels(int seed)
    {
        const int n = Side;
        var pixels = new Color[n * n];
        var cells = new[] { 9, 29 };
        var value = new float[2][];
        for (int layer = 0; layer < 2; layer++)
        {
            int c = cells[layer];
            var points = new Vector2[c * c];
            for (int j = 0; j < c; j++)
                for (int i = 0; i < c; i++)
                    points[j * c + i] = new Vector2(i + 0.1f + 0.8f * Unit(seed, 5000 + layer * 4000 + (j * c + i) * 2), j + 0.1f + 0.8f * Unit(seed, 5001 + layer * 4000 + (j * c + i) * 2));
            var v = value[layer] = new float[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var at = new Vector2((x + 0.5f) * c / n, (y + 0.5f) * c / n);
                    int ci = (int)at.x, cj = (int)at.y;
                    float nearest = 9f, next = 9f;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            int i = ci + di, j = cj + dj;
                            var point = points[(j + c) % c * c + (i + c) % c] + new Vector2(i - (i + c) % c, j - (j + c) % c);
                            float d = (point - at).magnitude;
                            if (d < nearest) { next = nearest; nearest = d; }
                            else if (d < next) next = d;
                        }
                    v[y * n + x] = Mathf.Clamp01((next - nearest) * 1.6f);
                }
        }
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(value[0][i], value[1][i], 0f, 1f);
        return pixels;
    }

    public static Color[] DetailPixels(int seed, out float[] kept)
    {
        const int n = Side, count = 56;
        var height = new float[n * n];
        var sx = new float[n * n];
        var sz = new float[n * n];
        var cu = new float[n];
        var su = new float[n];
        var cv = new float[n];
        var sv = new float[n];
        for (int w = 0; w < count; w++)
        {
            float angle = Unit(seed, w * 3) * Mathf.PI * 2f;
            float cycles = Mathf.Lerp(2f, 34f, Mathf.Pow(Unit(seed, w * 3 + 1), 1.4f));
            int kx = Mathf.RoundToInt(cycles * Mathf.Cos(angle)), kz = Mathf.RoundToInt(cycles * Mathf.Sin(angle));
            if (kx == 0 && kz == 0) kx = 2;
            float k = Mathf.Sqrt(kx * kx + kz * kz), a = 1f / Mathf.Pow(k, 1.6f), phase = Unit(seed, w * 3 + 2) * Mathf.PI * 2f;
            for (int i = 0; i < n; i++)
            {
                float fu = 2f * Mathf.PI * kx * i / n + phase, fv = 2f * Mathf.PI * kz * i / n;
                cu[i] = Mathf.Cos(fu);
                su[i] = Mathf.Sin(fu);
                cv[i] = Mathf.Cos(fv);
                sv[i] = Mathf.Sin(fv);
            }
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float c = cu[x] * cv[y] - su[x] * sv[y], sn = su[x] * cv[y] + cu[x] * sv[y];
                    int at = y * n + x;
                    height[at] += a * c;
                    sx[at] -= a * kx * sn;
                    sz[at] -= a * kz * sn;
                }
        }
        float low = float.MaxValue, high = float.MinValue, sumSq = 0f;
        for (int i = 0; i < height.Length; i++)
        {
            low = Mathf.Min(low, height[i]);
            high = Mathf.Max(high, height[i]);
            sumSq += sx[i] * sx[i] + sz[i] * sz[i];
        }
        float usual = Mathf.Sqrt(sumSq / height.Length);
        kept = new float[10];
        for (int level = 0; level < 9; level++)
        {
            int block = 1 << level, m = n / block;
            double sum = 0.0;
            for (int by = 0; by < m; by++)
                for (int bx = 0; bx < m; bx++)
                {
                    float ax = 0f, az = 0f;
                    for (int y = 0; y < block; y++)
                        for (int x = 0; x < block; x++)
                        {
                            int at = (by * block + y) * n + bx * block + x;
                            ax += sx[at];
                            az += sz[at];
                        }
                    ax /= block * block; az /= block * block;
                    sum += ax * ax + az * az;
                }
            kept[level] = (float)(sum / (m * m)) / (usual * usual);
        }
        var pixels = new Color[n * n];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(sx[i] / usual, sz[i] / usual, (height[i] - low) / (high - low), 1f);
        return pixels;
    }

    public static Color[] NoisePixels()
    {
        const int n = Side;
        var pixels = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++) pixels[y * n + x] = new Color(CellNumber(x, y), 0f, 0f, 1f);
        return pixels;
    }

    public static float CellNumber(float x, float y)
    {
        float a = Fraction(x * 0.1031f), b = Fraction(y * 0.1030f), c = Fraction(x * 0.0973f);
        float all = a * (b + 33.33f) + b * (c + 33.33f) + c * (a + 33.33f);
        return Fraction((a + all + b + all) * (c + all));
    }

    static float Fraction(float x) => x - Mathf.Floor(x);

    static float Unit(int seed, int i) => Seeded.Unit(seed, unchecked(i + 7918));
}
