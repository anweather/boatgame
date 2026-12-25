// Drawn horizons by day from the raft's deck, two of the game's pixels to one: clouds that drift with the wind in every picture, and in half of them an island 20 km off, under the horizon, with its standing cloud, its smoke or its lagoon's green among them. Each is a strip of three moments two minutes apart: what drifts moves, what stands over land does not. The key is written beside.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Horizons
{
    const int W = 460, H = 130, Rows = 10;
    const float Away = 20000f, Pixel = 0.00107f * 2f, SeaAt = 0.88f, Apart = 120f, Drift = 8f;

    struct Heap
    {
        public float across, away, wide, high, foot, green, still;
        public int seed;
    }

    public static void Draw(string folder, int draw)
    {
        var sheet = new Picture(W * 3 + 12, (H + 6) * Rows);
        var key = new string[Rows];
        var lands = Enumerable.Range(0, Rows).OrderBy(r => Seeded.Unit(draw, r, 7)).Take(Rows / 2).ToList();
        for (int r = 0; r < Rows; r++)
        {
            int land = lands.IndexOf(r);
            string kind = land < 0 ? "nothing" : new[] { "standing cloud", "smoke", "standing cloud", "lagoon's green", "standing cloud and smoke" }[land];
            key[r] = $"{r + 1} {kind}";
            for (int f = 0; f < 3; f++) Moment(sheet, f * (W + 6), r * (H + 6), (int)(Seeded.Unit(draw, r, 11) * 1e6f), f * Apart, kind);
            sheet.Number(6, r * (H + 6) + 6, r + 1, 3);
        }
        sheet.Save(Path.Combine(folder, $"horizons-{draw}.png"));
        File.WriteAllLines(Path.Combine(folder, $"horizons-{draw}.key.txt"), key);
    }

    static float U(int seed, int a, int b) => Seeded.Unit(seed, a, b);

    static void Moment(Picture sheet, int x0, int y0, int seed, float seconds, string kind)
    {
        var c = new Vector3[W * H];
        float horizon = H * SeaAt;
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float up = (horizon - y) / H;
                c[y * W + x] = up < 0f ? Vector3.Lerp(new Vector3(0.36f, 0.5f, 0.6f), new Vector3(0.1f, 0.26f, 0.38f), Mathf.Clamp01(-up * 9f)) : Vector3.Lerp(new Vector3(0.78f, 0.86f, 0.91f), new Vector3(0.36f, 0.58f, 0.82f), Mathf.Pow(Mathf.Clamp01(up * 1.1f), 0.7f));
            }
        var heaps = Enumerable.Range(0, 16).Select(k => new Heap { across = Mathf.Lerp(-1f, 1f, U(seed, k, 1)) * 24000f, away = Mathf.Lerp(12000f, 42000f, U(seed, k, 2)), wide = Mathf.Lerp(700f, 2400f, U(seed, k, 3)), high = Mathf.Lerp(200f, 900f, U(seed, k, 4)), foot = LandSigns.CloudFoot, seed = seed + k * 31 }).ToList();
        float at = Mathf.Lerp(-5000f, 5000f, U(seed, 90, 1));
        if (kind.StartsWith("standing cloud")) heaps.Add(new Heap { across = at, away = Away, wide = 2100f, high = 850f, foot = LandSigns.CloudFoot, still = 1f, seed = seed + 777 });
        if (kind == "lagoon's green") heaps.Add(new Heap { across = at, away = Away, wide = 2600f, high = 420f, foot = LandSigns.CloudFoot, still = 1f, green = 1f, seed = seed + 777 });
        foreach (var h in heaps.OrderByDescending(h => h.away)) Cloud(c, h, h.across + (h.still > 0f ? 0f : Drift * seconds), horizon);
        if (kind.EndsWith("smoke")) Smoke(c, at, horizon, seconds, seed);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++) sheet.Set(x0 + x, y0 + y, c[y * W + x].x, c[y * W + x].y, c[y * W + x].z);
    }

    static float RowOf(float height, float away, float horizon) => horizon - (height - LandSigns.Hidden(2f, away, Program.Radius)) / away / Pixel;

    static void Cloud(Vector3[] c, Heap h, float across, float horizon)
    {
        float middle = W * 0.5f + across / h.away / Pixel, half = h.wide * 0.5f / h.away / Pixel, foot = RowOf(h.foot, h.away, horizon), tall = h.high / h.away / Pixel, seen = Mathf.Exp(-h.away / 45000f);
        for (int x = Mathf.Max(0, (int)(middle - half * 1.2f)); x < Mathf.Min(W, middle + half * 1.2f); x++)
        {
            float u = (x + 0.5f - middle) / half, arch = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
            float bumps = 0.68f + 0.2f * Mathf.Sin(u * 7f + h.seed % 97) + 0.12f * Mathf.Sin(u * 17f + h.seed % 53);
            float top = foot - tall * arch * bumps;
            for (int y = Mathf.Max(0, (int)top - 1); y < Mathf.Min(H, foot + 1f); y++)
            {
                float inside = Mathf.Clamp01(y + 0.5f - top) * Mathf.Clamp01(foot - y) * Mathf.Clamp01(arch * 3f), low = Mathf.Clamp01((y - top) / Mathf.Max(1f, foot - top));
                var white = Vector3.Lerp(new Vector3(1f, 0.99f, 0.97f), new Vector3(0.7f, 0.76f, 0.82f), low * low);
                if (h.green > 0f) white = Vector3.Lerp(white, new Vector3(0.52f, 0.8f, 0.7f), low * 0.8f);
                c[y * W + x] = Vector3.Lerp(c[y * W + x], white, inside * seen);
            }
        }
    }

    static void Smoke(Vector3[] c, float across, float horizon, float seconds, int seed)
    {
        float middle = W * 0.5f + across / Away / Pixel, seen = 0.55f * Mathf.Exp(-Away / 45000f);
        for (float up = LandSigns.Hidden(2f, Away, Program.Radius); up < 950f; up += 8f)
        {
            float y = RowOf(up, Away, horizon), lean = up * up * 0.0011f + 40f * Mathf.Sin(up * 0.012f + seconds * 0.05f), wide = Mathf.Max(1.1f, (60f + up * 0.22f) / Away / Pixel), x = middle + lean / Away / Pixel;
            for (int px = (int)(x - wide); px <= x + wide; px++)
                if (px >= 0 && px < W && y >= 0 && y < H)
                {
                    int k = (int)y * W + px;
                    float inside = Mathf.Clamp01(1.3f - Mathf.Abs(px + 0.5f - x) / wide) * (1f - up / 1300f);
                    c[k] = Vector3.Lerp(c[k], new Vector3(0.42f, 0.44f, 0.47f), inside * seen * 0.35f);
                }
        }
    }
}
