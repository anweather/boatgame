using System.Collections.Generic;
using UnityEngine;

// A palm as numbers (B92), the same palm for the same number (D2): which way and how far its trunk leans,
// where its crown stands over the ground, how its trunk darkens toward its foot and its fronds' undersides
// against their tops, and the shade it lays on the ground: a dark patch of earth round its foot and the
// sky's light kept off the ground under its crown. Not real shadows, only weight, so it sits in the ground.
public static class PalmPlan
{
    public const int Shapes = 5;
    public const float BarkLength = 10f, FootRise = 1.6f, FootDark = 0.42f, Underside = 0.5f;
    public const float FootReach = 2.1f, FootDeep = 0.5f, CrownDeep = 0.28f, Texel = 0.5f, Most = 1.25f;
    public const int MostTexels = 1024;
    public const float TopU = 0.25f, UndersideU = 0.75f;

    public struct Standing
    {
        public Vector2 foot, crown;
        public float footReach, crownReach;
    }

    public sealed class ShadeMap
    {
        public Vector2 corner;
        public float texel;
        public int width, height;
        public byte[] rg;

        public Vector2 Per => new Vector2(1f / (texel * width), 1f / (texel * height));

        public Vector2 At(Vector2 local)
        {
            float x = (local.x - corner.x) / texel - 0.5f, y = (local.y - corner.y) / texel - 0.5f;
            int i = Mathf.Clamp(Mathf.RoundToInt(x), 0, width - 1), j = Mathf.Clamp(Mathf.RoundToInt(y), 0, height - 1);
            int k = (j * width + i) * 2;
            return new Vector2(rg[k] / 255f, rg[k + 1] / 255f);
        }
    }

    public static float Height(int shape) => Mathf.Lerp(5.5f, 9.5f, shape / (float)(Shapes - 1));

    public static int Seed(int worldSeed, int shape) => worldSeed * 31 + shape;

    public static Vector3 LeanWay(int seed)
    {
        float way = Seeded.Unit(seed, 0) * Mathf.PI * 2f;
        return new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way));
    }

    public static float Lean(int seed, float height) => height * Mathf.Lerp(0.08f, 0.38f, Seeded.Unit(seed, 1));

    public static Vector3 Spine(int seed, float height, float t) => LeanWay(seed) * (Lean(seed, height) * (1f - (1f - t) * (1f - t))) + Vector3.up * (height * t);

    public static float CrownReach(float height) => height * 0.32f + 0.45f;

    public const int Rings = 62;

    public static float RingShade(float around, float up)
    {
        float at = up / BarkLength * Rings + 0.09f * Mathf.Sin(2f * Mathf.PI * around) + 0.05f * Mathf.Sin(6f * Mathf.PI * around + 1.3f * Mathf.Floor(up / BarkLength * Rings)), from = at - Mathf.Floor(at);
        float scar = Mathf.Clamp01(1f - Mathf.Min(from, 1f - from) / 0.13f), lip = Mathf.Clamp01(1f - Mathf.Abs(from - 0.24f) / 0.12f);
        return 1f - 0.46f * scar * scar + 0.12f * lip - 0.1f * from;
    }

    public static float TrunkShade(float up) => Mathf.Lerp(FootDark, 1f, Smooth(up / FootRise));

    public static Standing Stands(int worldSeed, int shape, Vector2 foot, float turn, float size)
    {
        float height = Height(shape);
        var top = Quaternion.Euler(0f, turn, 0f) * Spine(Seed(worldSeed, shape), height, 1f);
        return new Standing
        {
            foot = foot,
            crown = foot + new Vector2(top.x, top.z) * size,
            footReach = FootReach * size,
            crownReach = CrownReach(height) * size,
        };
    }

    public static Vector2 GroundShade(Standing palm, Vector2 at)
    {
        float foot = FootDeep * Fade((at - palm.foot).magnitude / palm.footReach);
        float crown = CrownDeep * Fade((at - palm.crown).magnitude / palm.crownReach);
        return new Vector2(foot, crown);
    }

    public static ShadeMap Map(List<Standing> palms)
    {
        if (palms.Count == 0) return null;
        Vector2 low = new Vector2(float.MaxValue, float.MaxValue), high = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in palms)
        {
            low = Vector2.Min(low, Vector2.Min(p.foot - Vector2.one * p.footReach, p.crown - Vector2.one * p.crownReach));
            high = Vector2.Max(high, Vector2.Max(p.foot + Vector2.one * p.footReach, p.crown + Vector2.one * p.crownReach));
        }
        low -= Vector2.one * Texel;
        high += Vector2.one * Texel;
        float texel = Mathf.Max(Texel, Mathf.Max(high.x - low.x, high.y - low.y) / MostTexels);
        var map = new ShadeMap { corner = low, texel = texel, width = Mathf.CeilToInt((high.x - low.x) / texel), height = Mathf.CeilToInt((high.y - low.y) / texel) };
        var foot = new float[map.width * map.height];
        var crown = new float[map.width * map.height];
        foreach (var p in palms)
        {
            var from = Vector2.Min(p.foot - Vector2.one * p.footReach, p.crown - Vector2.one * p.crownReach);
            var to = Vector2.Max(p.foot + Vector2.one * p.footReach, p.crown + Vector2.one * p.crownReach);
            int i0 = Mathf.Max(0, Mathf.FloorToInt((from.x - low.x) / texel)), i1 = Mathf.Min(map.width - 1, Mathf.CeilToInt((to.x - low.x) / texel));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((from.y - low.y) / texel)), j1 = Mathf.Min(map.height - 1, Mathf.CeilToInt((to.y - low.y) / texel));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    var shade = GroundShade(p, low + new Vector2(i + 0.5f, j + 0.5f) * texel);
                    int k = j * map.width + i;
                    foot[k] = 1f - (1f - foot[k]) * (1f - shade.x);
                    crown[k] = 1f - (1f - crown[k]) * (1f - shade.y);
                }
        }
        map.rg = new byte[foot.Length * 2];
        for (int k = 0; k < foot.Length; k++)
        {
            map.rg[k * 2] = (byte)Mathf.RoundToInt(Mathf.Min(foot[k], FootDeep * Most) * 255f);
            map.rg[k * 2 + 1] = (byte)Mathf.RoundToInt(Mathf.Min(crown[k], CrownDeep * Most) * 255f);
        }
        return map;
    }

    static float Fade(float x) => x >= 1f ? 0f : (1f - x * x) * (1f - x * x);

    static float Smooth(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }
}
