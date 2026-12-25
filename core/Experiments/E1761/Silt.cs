// The milky water (#1761): rock ground fine by the ice runs out of the cave on the meltwater, spreads over the dark sea, is set west along the wall as the drifting ice is, and ends at a sharp line that wanders and curls. How far inside that line a place is, in metres, and how thick the milk is there.
using System.Collections.Generic;
using UnityEngine;

public sealed class Silt
{
    public const float Reach = 900f, West = 250f;
    public const int Wide = 1024;
    public const float Step = 1.25f, Most = 16f;
    public static readonly Vector2 Corner = new(-900f, -1130f);

    readonly int seed;

    public Silt(int seed) => this.seed = seed;

    public (float inside, float thick) At(Vector2 p)
    {
        float s0 = Mathf.Max(0f, -p.y), much = Mathf.Clamp01(s0 / 140f);
        Vector2 q = p;
        foreach (var (wide, by, salt) in new[] { (210f, 62f, 1), (74f, 25f, 2), (27f, 9f, 3), (10f, 2.6f, 4) })
            q += new Vector2(RockNoise.At(q.x / wide, q.y / wide, seed + 40 + salt), RockNoise.At(q.x / wide + 31f, q.y / wide - 17f, seed + 50 + salt)) * by * much;
        float s = -q.y, on = Mathf.Clamp(s, 0f, Reach) / Reach, half = 7f + 0.66f * Mathf.Clamp(s, 0f, 360f) + 0.14f * Mathf.Clamp(s - 360f, 0f, 600f), middle = -West * on * on;
        float across = half - Mathf.Abs(q.x - middle) * (q.x < middle ? 0.8f : 1f), end = (Reach - s) * 0.8f;
        float inside = -Shaping.Most(-across, -end, 90f * much + 1f);
        if (p.y > -1f) inside = Most;
        return (inside, Mathf.Lerp(1f, 0.5f, on) * (0.86f + 0.2f * RockNoise.At(q.x / 60f + 5f, q.y / 90f, seed + 60)));
    }

    public Vector2 LineAhead(float x)
    {
        for (float z = -Reach - 180f; z < 0f; z += 1f) if (At(new Vector2(x, z)).inside > 0f) return new Vector2(x, z);
        return default;
    }

    public byte[] Map()
    {
        var map = new byte[Wide * Wide * 2];
        System.Threading.Tasks.Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++)
            {
                var (inside, thick) = At(Corner + new Vector2(i + 0.5f, j + 0.5f) * Step);
                map[2 * (j * Wide + i)] = (byte)Mathf.RoundToInt(Mathf.Clamp01(0.5f + 0.5f * inside / Most) * 255f);
                map[2 * (j * Wide + i) + 1] = (byte)Mathf.RoundToInt(Mathf.Clamp01(thick) * 255f);
            }
        });
        return map;
    }
}
