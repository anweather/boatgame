// An island seen from above for the chart, any ground there is: its heights on a grid (tenths of a metre), and its picture from the colours it is made of, shaded by a light from the north-west, its shallows fading into the open water.
using System;
using UnityEngine;

public sealed class IslePicture
{
    public const float Finest = 2f, ClearBelow = -12f;
    public const int Fewest = 48, Most = 200;

    public readonly int n;
    public readonly float reach, cell;
    public readonly short[] heights;
    public readonly byte[] rgba;

    public static int Across(float reach, int most = Most) => Mathf.Clamp(Mathf.CeilToInt(2f * reach / Finest), Fewest, most);

    public IslePicture(float reach, int n, Func<Vector2, float> height, Func<Vector2, float, float, Color> colour)
    {
        this.reach = reach;
        this.n = n;
        cell = 2f * reach / n;
        heights = new short[n * n];
        rgba = new byte[n * n * 4];
        var h = new float[n * n];
        for (int k = 0; k < h.Length; k++)
        {
            h[k] = height(At(k));
            heights[k] = (short)Mathf.Clamp(Mathf.RoundToInt(h[k] * 10f), short.MinValue, short.MaxValue);
        }
        for (int k = 0; k < h.Length; k++)
        {
            if (h[k] < ClearBelow) continue;
            var c = colour(At(k), h[k], cell);
            float seen = 1f;
            if (h[k] < 0f)
            {
                float t = h[k] / ClearBelow;
                c = Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(t));
                seen = 0.9f * (1f - t * t);
            }
            else
            {
                float east = k % n < n - 1 ? h[k + 1] - h[k] : 0f, north = k >= n ? h[k - n] - h[k] : 0f;
                float light = Mathf.Clamp(1f + (east - north) / cell * 0.4f, 0.55f, 1.3f);
                c = new Color(c.r * light, c.g * light, c.b * light);
            }
            rgba[k * 4] = Byte(c.r);
            rgba[k * 4 + 1] = Byte(c.g);
            rgba[k * 4 + 2] = Byte(c.b);
            rgba[k * 4 + 3] = Byte(seen);
        }
    }

    public Vector2 At(int k) => new((k % n + 0.5f) * cell - reach, reach - (k / n + 0.5f) * cell);

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    public byte[] HeightBytes()
    {
        var bytes = new byte[heights.Length * 2];
        Buffer.BlockCopy(heights, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    public static IslePicture Of(IslandShape shape, int most = Most)
    {
        var biome = shape.recipe.biome;
        float reach = shape.recipe.Reach;
        return new IslePicture(reach, Across(reach, most), shape.Height, (p, h, cell) =>
        {
            var g = shape.GroundAt(p, Mathf.Max(1f, cell));
            if (g == IslandGround.Field && shape.FieldAt(p, out int crop, out bool hedge)) return hedge ? (biome.hedge ?? Biomes.Hedgerow).colour : biome.Crops[crop % biome.Crops.Length].colour;
            return biome.Look(g).colour;
        });
    }

    static readonly Color Sand = new(0.86f, 0.8f, 0.62f), Grass = new(0.3f, 0.47f, 0.2f), Bare = new(0.5f, 0.47f, 0.42f);

    public static IslePicture Of(IslandPlan plan, int most = Most)
    {
        float reach = plan.half;
        return new IslePicture(reach, Across(reach, most), p => plan.Height(plan.centre + p), (p, h, cell) =>
        {
            if (plan.made != null) return plan.made.LookAt(p);
            if (h < 1.6f) return Sand;
            float x = plan.Height(plan.centre + p + new Vector2(cell, 0f)) - h, z = plan.Height(plan.centre + p + new Vector2(0f, cell)) - h;
            return x * x + z * z > 0.5f * cell * cell ? Bare : Grass;
        });
    }
}
