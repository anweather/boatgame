using UnityEngine;

// The ground's layers as numbers (B93), made with an island's ground on its thread: from the heights and the side the
// weather comes from, how lush each place is (hollows), how dry (ridges, the weather side, the heights; on an island
// tall enough to make its own rain, F61, the weather slope is the lush one and the lee the dry one), its large soft
// patches and its bare worn spots from the island's seed. Land.shader reads the map (GroundLayers.hlsl) to colour the
// grass, and the grass that grows from it takes the same weights.
public static class GroundLayers
{
    public const float HollowReach = 24f, HollowDeep = 2.5f, RidgeHigh = 2.5f, Felt = 0f, FullyFacing = 0.35f;
    public const float RidgeDries = 0.45f, WeatherDries = 0.4f, HeightDries = 0.25f, HighFrom = 0.4f;
    public const float RainsFrom = 80f, RainsFull = 120f, WeatherWets = 0.85f, LeeDries = 0.5f, ShoreFrom = 6f, ShoreTo = 14f;
    public const float PatchWide = 110f, PatchNear = 38f, WornWide = 22f, WornMost = 0.8f;
    public const float WetStep = 16f, WetLushFrom = 0.6f, WetLushFull = 0.85f, WetDryFrom = 0.5f, WetDryFull = 0.3f, LeeGold = 0.7f;

    public struct Layers
    {
        public float lush, dry, patch, worn;
    }

    public sealed class Map
    {
        public Vector2 corner;
        public float texel;
        public int width, height;
        public byte[] rgba;

        public Vector2 Per => new Vector2(1f / (texel * width), 1f / (texel * height));

        public Layers At(Vector2 local)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((local.x - corner.x) / texel - 0.5f), 0, width - 1);
            int j = Mathf.Clamp(Mathf.RoundToInt((local.y - corner.y) / texel - 0.5f), 0, height - 1);
            int k = (j * width + i) * 4;
            return new Layers { lush = rgba[k] / 255f, dry = rgba[k + 1] / 255f, patch = rgba[k + 2] / 255f, worn = rgba[k + 3] / 255f };
        }
    }

    public static Vector2 WeatherFrom(int worldSeed) => -WeatherSteering.Of(worldSeed);

    public static Map Make(float[] heights, int n, float step, float half, Vector2 weatherFrom, int seed) => Make(heights, n, step, half, weatherFrom, seed, Vector2.zero);

    public static Map Make(float[] heights, int n, float step, float half, Vector2 weatherFrom, int seed, Vector2 anchorShift) => Make(heights, n, step, half, weatherFrom, seed, anchorShift, null);

    public static Map Make(float[] heights, int n, float step, float half, Vector2 weatherFrom, int seed, Vector2 anchorShift, System.Func<Vector2, Vector2> wetAt)
    {
        var wet = WetGrid(wetAt, half, out int wn);
        var ground = new float[n * n];
        float top = 0f;
        for (int k = 0; k < ground.Length; k++)
        {
            ground[k] = Mathf.Max(heights[k], 0f);
            top = Mathf.Max(top, ground[k]);
        }
        int reach = Mathf.Max(1, Mathf.RoundToInt(HollowReach * 0.5f / step));
        var around = Blur(Blur(ground, n, reach), n, reach);
        var from = weatherFrom.normalized;
        float rains = Smooth(RainsFrom, RainsFull, top);
        var wide = new Vector2(Seeded.Unit(seed, 1) * 1000f, Seeded.Unit(seed, 2) * 1000f);
        var near = new Vector2(Seeded.Unit(seed, 3) * 1000f, Seeded.Unit(seed, 4) * 1000f);
        var bare = new Vector2(Seeded.Unit(seed, 5) * 1000f, Seeded.Unit(seed, 6) * 1000f);
        var map = new Map { corner = new Vector2(-half - step * 0.5f, -half - step * 0.5f), texel = step, width = n, height = n, rgba = new byte[n * n * 4] };
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                var at = new Vector2(-half + i * step, -half + j * step);
                if (anchorShift != Vector2.zero) at -= anchorShift;
                float h = ground[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
                var downhill = -new Vector2((around[j * n + r] - around[j * n + l]) / ((r - l) * step), (around[u * n + i] - around[d * n + i]) / ((u - d) * step));
                float facing = Smooth(Felt, FullyFacing, Vector2.Dot(downhill, from));
                float inland = rains * Smooth(ShoreFrom, ShoreTo, h);
                float lush = Mathf.Max(Smooth(0f, HollowDeep, around[k] - h), WeatherWets * facing * inland);
                float ridge = Smooth(0f, RidgeHigh, h - around[k]);
                float high = top > 0f ? Smooth(HighFrom, 1f, h / top) : 0f;
                float lee = Smooth(Felt, FullyFacing, -Vector2.Dot(downhill, from));
                float dry = Mathf.Clamp01(RidgeDries * ridge + WeatherDries * facing * (1f - inland) + HeightDries * high * (1f - rains) + LeeDries * lee * inland);
                float patch = Mathf.Clamp01(0.5f + IslandPlan.Noise(at / PatchWide + wide) * 1.1f + IslandPlan.Noise(at / PatchNear + near) * 0.6f);
                if (wet != null)
                {
                    var w = WetBetween(wet, wn, (i * step) / WetStep, (j * step) / WetStep);
                    float wetLush = Smooth(WetLushFrom, WetLushFull, w.x);
                    lush = Mathf.Lerp(lush, Mathf.Max(lush, wetLush), w.y);
                    dry = Mathf.Lerp(dry, Mathf.Clamp01(dry * (1f - wetLush) + LeeGold * Smooth(WetDryFrom, WetDryFull, w.x)), w.y);
                }
                float worn = Smooth(0.12f, 0.32f, IslandPlan.Noise(at / WornWide + bare)) * Smooth(0.2f, 0.6f, dry) * WornMost;
                map.rgba[k * 4] = Byte(lush);
                map.rgba[k * 4 + 1] = Byte(dry);
                map.rgba[k * 4 + 2] = Byte(patch);
                map.rgba[k * 4 + 3] = Byte(worn);
            }
        });
        return map;
    }

    static Vector2[] WetGrid(System.Func<Vector2, Vector2> wetAt, float half, out int wn)
    {
        wn = 0;
        if (wetAt == null) return null;
        wn = Mathf.CeilToInt(2f * half / WetStep) + 2;
        var grid = new Vector2[wn * wn];
        int across = wn;
        GridRows.Each(wn, j =>
        {
            for (int i = 0; i < across; i++)
                grid[j * across + i] = wetAt(new Vector2(-half + i * WetStep, -half + j * WetStep));
        });
        return grid;
    }

    static Vector2 WetBetween(Vector2[] grid, int wn, float x, float y)
    {
        int i = Mathf.Clamp((int)x, 0, wn - 2), j = Mathf.Clamp((int)y, 0, wn - 2);
        float fx = Mathf.Clamp01(x - i), fy = Mathf.Clamp01(y - j);
        var a = Vector2.Lerp(grid[j * wn + i], grid[j * wn + i + 1], fx);
        var b = Vector2.Lerp(grid[(j + 1) * wn + i], grid[(j + 1) * wn + i + 1], fx);
        return Vector2.Lerp(a, b, fy);
    }

    static float[] Blur(float[] from, int n, int reach)
    {
        var across = new float[n * n];
        GridRows.Each(n, j =>
        {
            var sums = new float[n + 1];
            for (int i = 0; i < n; i++) sums[i + 1] = sums[i] + from[j * n + i];
            for (int i = 0; i < n; i++)
            {
                int a = Mathf.Max(i - reach, 0), b = Mathf.Min(i + reach, n - 1);
                across[j * n + i] = (sums[b + 1] - sums[a]) / (b - a + 1);
            }
        });
        var both = new float[n * n];
        GridRows.Each(n, i =>
        {
            var sums = new float[n + 1];
            for (int j = 0; j < n; j++) sums[j + 1] = sums[j] + across[j * n + i];
            for (int j = 0; j < n; j++)
            {
                int a = Mathf.Max(j - reach, 0), b = Mathf.Min(j + reach, n - 1);
                both[j * n + i] = (sums[b + 1] - sums[a]) / (b - a + 1);
            }
        });
        return both;
    }

    static byte Byte(float x) => (byte)Mathf.RoundToInt(Mathf.Clamp01(x) * 255f);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
